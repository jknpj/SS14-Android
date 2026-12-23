using Stopwatch = System.Diagnostics.Stopwatch;
using Stream = System.IO.Stream;
using Path = System.IO.Path;
using System.Collections.Concurrent;
using System.Runtime.InteropServices;
using Android.App;
using Android.Content;
using Android.Graphics;
using Android.Hardware.Display;
using Android.Media;
using Android.OS;
using Android.Runtime;
using Android.Views;
using Android.Webkit;
using Java.Nio;
using AWebView = Android.Webkit.WebView;

namespace SS14.Android;

/// <summary>
/// The Android WebView backend host glue. Everything Java-facing lives
/// here (it has to be in the APK: managed subclasses of Java classes need build-time callable wrappers). The engine
/// module talks to it only through BCL delegates in AppDomain data "SS14_ANDROID_WEBVIEW".
/// All delegates are callable from any thread; WebView work is posted to the UI thread.
/// </summary>
public static class AndroidWebViewHost
{
    public const int ContractVersion = 1;
    public const string DataKey = "SS14_ANDROID_WEBVIEW";

    /// <summary>The render sink: a VirtualDisplay + Presentation draws the WebView into an ImageReader (the only sink that kept the
    /// WebView rendering and animating while off-screen on the target devices; software draws of an unattached view came out blank).</summary>
    public const string Mode = "V";
    /// <summary>Touch gesture layer (drag = scroll, tap = click).</summary>
    public static bool GesturesEnabled = true;

    private static Activity? _activity;
    private static Handler? _ui;
    private static readonly Dictionary<int, ViewState> Views = new();
    private static int _nextId;
    private static bool _refusalLogged;
    private static string _logPath = "";
    // wvhost.log is written by one background thread (never the UI thread) and capped: past MaxLogBytes it is rotated to
    // wvhost.log.1 (one generation), so a page that logs in a loop cannot fill the app's storage.
    private const long MaxLogBytes = 1024 * 1024;
    private static readonly BlockingCollection<string> LogQueue = new(2048);
    private static Thread? _logThread;

    public static string? WebViewPackage;

    public static void Log(string text)
    {
        global::Android.Util.Log.Info("SS14.WV", text);
        if (_logPath.Length > 0)
            LogQueue.TryAdd($"{DateTime.Now:HH:mm:ss.fff} {text}"); // full queue: the line is dropped, never blocks
    }

    private static void LogLoop()
    {
        long size = 0;
        try { if (File.Exists(_logPath)) size = new FileInfo(_logPath).Length; } catch { }
        foreach (var line in LogQueue.GetConsumingEnumerable())
        {
            try
            {
                if (size > MaxLogBytes) { File.Move(_logPath, _logPath + ".1", true); size = 0; }
                File.AppendAllText(_logPath, line + "\n");
                size += line.Length + 1;
            }
            catch { /* logging must never throw */ }
        }
    }

    public static void Register(Activity activity)
    {
        _activity = activity;
        _ui = new Handler(Looper.MainLooper!);
        var dir = Path.Combine(activity.FilesDir!.AbsolutePath, "client");
        Directory.CreateDirectory(dir);
        _logPath = Path.Combine(dir, "wvhost.log");
        if (_logThread == null)
        {
            _logThread = new Thread(LogLoop) { IsBackground = true, Name = "wvhost-log" };
            _logThread.Start();
        }
        var d = new Dictionary<string, object>
        {
            ["version"] = ContractVersion,
            ["mode"] = (Func<string>)(() => Mode),
            ["create"] = (Func<int, int, float, int>)Create,
            ["destroy"] = (Action<int>)Destroy,
            ["loadUrl"] = (Action<int, string>)((id, url) => Post(id, v => v.LoadUrl(url))),
            ["evalJs"] = (Action<int, string>)((id, js) => Post(id, v => v.EvaluateJavascript(js, null))),
            ["evalJsCb"] = (Action<int, string, Action<string?>>)EvalJsCb,
            ["resize"] = (Action<int, int, int, float>)Resize,
            ["setCallbacks"] = (Action<int, Func<string, string, bool, string, Tuple<int, string, Stream>?>?, Action<int, string, bool, bool>?, Action<int, string, int>?>)SetCallbacks,
            ["pullFrame"] = (Func<int, byte[], int[], bool>)PullFrame,
            ["pointer"] = (Action<int, int, float, float, int>)Pointer,
            ["scroll"] = (Action<int, float, float, float, float>)Scroll,
            ["commitText"] = (Action<int, string>)((id, t) => Post(id, v => v.CommitText(t))),
            ["key"] = (Action<int, int, int, int>)((id, code, action, meta) => Post(id, v => v.SendKey(code, action, meta))),
            ["setCapture"] = (Action<int, bool, int>)SetCapture,
            ["stats"] = (Func<int, string>)Stats,
        };
        AppDomain.CurrentDomain.SetData(DataKey, d);
        Log($"host registered, mode {Mode}, contract {ContractVersion}");
    }

    public static IReadOnlyDictionary<int, ViewState> AllViews => Views;

    private static void Post(int id, Action<GameWebView> action)
    {
        _ui!.Post(() =>
        {
            ViewState? s;
            lock (Views) Views.TryGetValue(id, out s);
            if (s?.View == null) return;
            try { action(s.View); } catch (Exception e) { Log($"view {id} action failed: {e}"); }
        });
    }

    /// <summary>The WebView's renderer died. The view must never be used again: drop it, tear it down on the UI thread and tell the module (kind 3), which recreates it.</summary>
    public static void ViewGone(ViewState s)
    {
        s.Dead = true;
        s.Capturing = false;
        lock (Views) Views.Remove(s.Id);
        try { s.OnPage?.Invoke(s.Id, "", 3); } catch (Exception e) { Log($"onPage(gone) failed: {e.Message}"); }
        _ui!.Post(() => { try { s.Teardown(); } catch (Exception e) { Log($"view {s.Id} teardown after render-gone failed: {e}"); } });
    }

    public static ViewState? Get(int id)
    {
        lock (Views) return Views.TryGetValue(id, out var s) ? s : null;
    }

    // ------------------------------------------------------------------------------------------ lifecycle

    /// <summary>Live views allowed at once (each holds ImageReader buffers, a VirtualDisplay and a renderer). Past it Create returns 0.</summary>
    public const int MaxLiveViews = 8;

    private static int Create(int w, int h, float scale)
    {
        lock (Views)
        {
            if (Views.Count >= MaxLiveViews)
            {
                if (!_refusalLogged)
                {
                    _refusalLogged = true; // once, until a view goes away again
                    Log($"create refused: {Views.Count} web views are already live (max {MaxLiveViews})");
                }
                return 0;
            }
        }
        var id = Interlocked.Increment(ref _nextId);
        var state = new ViewState(id, Math.Max(1, w), Math.Max(1, h), scale <= 0 ? 1 : scale);
        lock (Views) Views[id] = state;
        _ui!.Post(() =>
        {
            try { state.Build(_activity!); }
            catch (Exception e) { Log($"view {id} create failed: {e}"); state.Failure = e.ToString(); }
        });
        return id;
    }

    private static void Destroy(int id)
    {
        ViewState? s;
        lock (Views) { Views.Remove(id, out s); }
        if (s == null) return;
        _ui!.Post(() => { try { s.Teardown(); } catch (Exception e) { Log($"view {id} destroy failed: {e}"); } });
    }

    private static void Resize(int id, int w, int h, float scale)
    {
        var s = Get(id);
        if (s == null) return;
        _ui!.Post(() => { try { s.Resize(Math.Max(1, w), Math.Max(1, h), scale <= 0 ? 1 : scale); } catch (Exception e) { Log($"resize failed: {e}"); } });
    }

    private static void SetCallbacks(int id,
        Func<string, string, bool, string, Tuple<int, string, Stream>?>? intercept,
        Action<int, string, bool, bool>? onNav,
        Action<int, string, int>? onPage)
    {
        var s = Get(id);
        if (s == null) return;
        s.Intercept = intercept;
        s.OnNav = onNav;
        s.OnPage = onPage;
    }

    private static void SetCapture(int id, bool on, int intervalMs)
    {
        var s = Get(id);
        if (s == null) return;
        s.CaptureInterval = Math.Max(8, intervalMs);
        if (on == s.Capturing) return;
        s.Capturing = on;
        if (!on) s.ReleaseFrame(); // nobody is drawing it: free the frame copy
        if (on) _ui!.Post(s.CaptureTick);
    }

    private static string Stats(int id) => Get(id)?.StatsLine() ?? "no view";

    private static void EvalJsCb(int id, string js, Action<string?> done)
    {
        var s = Get(id);
        if (s == null) { done(null); return; }
        _ui!.Post(() =>
        {
            try { s.View!.EvaluateJavascript(js, new JsCallback(done)); }
            catch (Exception e) { Log($"evalJsCb failed: {e}"); done(null); }
        });
    }

    private static bool PullFrame(int id, byte[] dst, int[] meta)
    {
        var s = Get(id);
        if (s == null) return false;
        lock (s.FrameLock)
        {
            meta[0] = s.FrameW;
            meta[1] = s.FrameH;
            meta[2] = (int)s.FrameNo;
            if (s.FrameBytes == null || dst.Length < s.FrameBytes.Length || s.FrameNo == s.PulledNo)
                return false;
            System.Buffer.BlockCopy(s.FrameBytes, 0, dst, 0, s.FrameW * s.FrameH * 4);
            s.PulledNo = s.FrameNo;
            return true;
        }
    }

    // ------------------------------------------------------------------------------------------ input

    private static void Pointer(int id, int kind, float x, float y, int buttons)
    {
        var s = Get(id);
        if (s == null) return;
        var t = SystemClock.UptimeMillis();
        _ui!.Post(() =>
        {
            try { s.InjectPointer(kind, x, y, buttons, t); } catch (Exception e) { Log($"pointer failed: {e}"); }
        });
    }

    private static void Scroll(int id, float x, float y, float dx, float dy)
    {
        var s = Get(id);
        if (s == null) return;
        var t = SystemClock.UptimeMillis();
        _ui!.Post(() =>
        {
            try { s.InjectScroll(x, y, dx, dy, t); } catch (Exception e) { Log($"scroll failed: {e}"); }
        });
    }

    // ------------------------------------------------------------------------------------------ memory

    /// <summary>PSS (kB) of every process of this app, by process name; a WebView renderer shows up as a sandboxed process when visible to us.</summary>
    public static string MemorySnapshot(Context ctx)
    {
        var parts = new List<string>();
        try
        {
            var am = (ActivityManager)ctx.GetSystemService(Context.ActivityService)!;
            var procs = am.RunningAppProcesses ?? new List<ActivityManager.RunningAppProcessInfo>();
            var pids = procs.Select(p => p.Pid).ToArray();
            var infos = am.GetProcessMemoryInfo(pids)!;
            long total = 0;
            for (var i = 0; i < pids.Length; i++)
            {
                total += infos[i].TotalPss;
                parts.Add($"{procs[i].ProcessName}={infos[i].TotalPss}kB");
            }
            parts.Add($"sum={total}kB");
        }
        catch (Exception e) { parts.Add("procs-err:" + e.GetType().Name); }
        try
        {
            using var mi = new Debug.MemoryInfo();
            Debug.GetMemoryInfo(mi);
            parts.Add($"self={mi.TotalPss}kB(native {mi.NativePss}, dalvik {mi.DalvikPss}, graphics {mi.GetMemoryStat("summary.graphics")})");
        }
        catch (Exception e) { parts.Add("self-err:" + e.GetType().Name); }
        try
        {
            foreach (var line in File.ReadLines("/proc/meminfo"))
                if (line.StartsWith("MemAvailable")) { parts.Add("sysAvail=" + line.Split(':')[1].Trim()); break; }
        }
        catch { }
        return string.Join(" ", parts);
    }
}

// ============================================================================================== view state

public sealed class ViewState
{
    public readonly int Id;
    public int W, H;
    public float Scale;
    public static string Mode => AndroidWebViewHost.Mode;
    public GameWebView? View;
    public string? Failure;
    /// <summary>Set when the renderer process died: the view is torn down and must not be touched.</summary>
    public volatile bool Dead;
    public int JsLogged;

    public Func<string, string, bool, string, Tuple<int, string, Stream>?>? Intercept;
    public Action<int, string, bool, bool>? OnNav;
    public Action<int, string, int>? OnPage;

    private ImageReader? _reader;
    private VirtualDisplay? _display;
    private Presentation? _presentation;

    public readonly object FrameLock = new();
    public byte[]? FrameBytes;
    public int FrameW, FrameH;
    public long FrameNo, PulledNo;
    private ulong _lastSum;

    // stats (UI thread writes, anyone reads)
    public bool Capturing;
    public int CaptureInterval = 33;
    public long Captures, Changed, CaptureErrors, TicksRun;
    private Handler? _tickHandler;
    public double DrawMsTotal, CopyMsTotal, DrawMsMax;
    public long StatsStartTicks = Stopwatch.GetTimestamp();
    public long LastChangeTicks;

    public ViewState(int id, int w, int h, float scale)
    {
        Id = id; W = w; H = h; Scale = scale;
    }

    public string StatsLine()
    {
        var secs = Math.Max(0.001, (Stopwatch.GetTimestamp() - StatsStartTicks) / (double)Stopwatch.Frequency);
        var n = Math.Max(1, Captures);
        return $"mode={Mode} {W}x{H} captures={Captures} ({Captures / secs:F1}/s) changed={Changed} ({Changed / secs:F1}/s) " +
               $"drawAvg={DrawMsTotal / n:F2}ms drawMax={DrawMsMax:F1}ms copyAvg={CopyMsTotal / n:F2}ms ticks={TicksRun} errors={CaptureErrors}";
    }

    public void ReleaseFrame()
    {
        lock (FrameLock) { FrameBytes = null; PulledNo = FrameNo; }
    }

    public void ResetStats()
    {
        Captures = Changed = 0; DrawMsTotal = CopyMsTotal = DrawMsMax = 0;
        StatsStartTicks = Stopwatch.GetTimestamp();
    }

    // -------------------------------------------------------------------------------------- build (UI thread)

    public void Build(Activity activity)
    {
        _reader = ImageReader.NewInstance(W, H, (ImageFormatType)1 /* RGBA_8888 */, 3);
        var dm = (DisplayManager)activity.GetSystemService(Context.DisplayService)!;
        _display = dm.CreateVirtualDisplay("ss14wv" + Id, W, H, (int)(160 * Scale), _reader.Surface,
            VirtualDisplayFlags.Presentation | VirtualDisplayFlags.OwnContentOnly)!;
        _presentation = new Presentation(activity, _display.Display);

        View = new GameWebView(_presentation.Context!, this);
        Harden(View);
        View.SetWebViewClient(new GameWebViewClient(this));
        View.SetWebChromeClient(new GameChromeClient(this));
        View.SetBackgroundColor(Color.White);
        // Always-visible scrollbars: the popup pages are often taller than the panel and the user must see there is more.
        try
        {
            View.VerticalScrollBarEnabled = true;
            View.HorizontalScrollBarEnabled = true;
            View.ScrollbarFadingEnabled = false;
            View.ScrollBarStyle = ScrollbarStyles.OutsideOverlay;
            View.ScrollBarSize = Math.Max(6, (int)(6 * Scale * 2));
        }
        catch (Exception e) { AndroidWebViewHost.Log($"scrollbar setup failed: {e.Message}"); }

        // The parent is a FrameLayout: its children need MarginLayoutParams (a plain ViewGroup.LayoutParams crashes in measure).
        _presentation.SetContentView(View, new FrameLayout.LayoutParams(W, H));
        _presentation.Show();
        AndroidWebViewHost.Log($"view {Id} built {W}x{H} scale {Scale}");
    }
    private int _pendW, _pendH, _resizeGen;
    private float _pendScale;

    private void ApplyVResize()
    {
        if (View == null || (_pendW == W && _pendH == H && _pendScale == Scale)) return;
        ImageReader? newReader = null;
        try
        {
            AndroidWebViewHost.Log($"view {Id} V resize {W}x{H} -> {_pendW}x{_pendH} scale {_pendScale}");
            newReader = ImageReader.NewInstance(_pendW, _pendH, (ImageFormatType)1, 3);
            _display!.Resize(_pendW, _pendH, (int)(160 * _pendScale));
            _display.Surface = newReader.Surface;
            var old = _reader;
            _reader = newReader;
            W = _pendW; H = _pendH; Scale = _pendScale;
            if (old != null)
            {
                // Frames may still be in flight to the old surface; close it later, not under the producer.
                _tickHandler ??= new Handler(Looper.MainLooper!);
                _tickHandler.PostDelayed(() => { try { old.Close(); } catch (Exception e) { AndroidWebViewHost.Log($"old reader close failed: {e.Message}"); } }, 2000);
            }
            View.LayoutParameters = new FrameLayout.LayoutParams(W, H); // must be a MarginLayoutParams subtype: the parent is a FrameLayout (a plain ViewGroup.LayoutParams crashed the :game process in measure)
            _presentation?.Window?.SetLayout(W, H);
            AndroidWebViewHost.Log($"view {Id} V resized ok");
        }
        catch (Exception e)
        {
            AndroidWebViewHost.Log($"V resize failed: {e}");
            if (newReader != null && newReader != _reader) { try { newReader.Close(); } catch { } }
        }
    }
    public void Resize(int w, int h, float scale)
    {
        if (View == null || (w == W && h == H && scale == Scale)) return;
        // Hidden/collapsed controls report tiny sizes; keep the last sane size instead.
        if (w < 64 || h < 64) { AndroidWebViewHost.Log($"view {Id} ignoring tiny resize {w}x{h}"); return; }
        // Debounced: layout fires many Resized() calls; recreating the reader/display each time is expensive and racy.
        _pendW = w; _pendH = h; _pendScale = scale;
        var gen = ++_resizeGen;
        _tickHandler ??= new Handler(Looper.MainLooper!);
        _tickHandler.PostDelayed(() => { if (gen == _resizeGen) ApplyVResize(); }, 300);
    }
    public void Teardown()
    {
        Capturing = false;
        if (View != null)
        {
            if (!Dead) View.LoadUrl("about:blank");
            (View.Parent as ViewGroup)?.RemoveView(View);
            View.Destroy();
            View = null;
        }
        _presentation?.Dismiss(); _presentation = null;
        _display?.Release(); _display = null;
        _reader?.Close(); _reader = null;
    }
    private static void Harden(AWebView v)
    {
        var s = v.Settings;
        s.JavaScriptEnabled = true;
        s.DomStorageEnabled = true;
        s.AllowFileAccess = false;
        s.AllowContentAccess = false;
        s.AllowFileAccessFromFileURLs = false;
        s.AllowUniversalAccessFromFileURLs = false;
        s.SetSupportMultipleWindows(false);
        s.JavaScriptCanOpenWindowsAutomatically = false;
        s.MediaPlaybackRequiresUserGesture = false;
        s.SetSupportZoom(false);
        s.BuiltInZoomControls = false;
        s.UseWideViewPort = false;
        s.LoadWithOverviewMode = false;
        s.TextZoom = 100;
        s.MixedContentMode = MixedContentHandling.NeverAllow;
        s.CacheMode = CacheModes.Default;
        AWebView.SetWebContentsDebuggingEnabled(false);
        CookieManager.Instance!.SetAcceptCookie(true);
    }

    // -------------------------------------------------------------------------------------- capture (UI thread)

    public void CaptureTick()
    {
        if (!Capturing || View == null) return;
        TicksRun++;
        try { Capture(); }
        catch (Exception e)
        {
            if (CaptureErrors++ < 3) AndroidWebViewHost.Log($"capture failed: {e}");
        }
        // Plain main-looper handler: View.PostDelayed on a view inside a VirtualDisplay Presentation stopped firing.
        _tickHandler ??= new Handler(Looper.MainLooper!);
        if (Capturing && View != null)
            _tickHandler.PostDelayed(CaptureTick, CaptureInterval);
    }

    private void Capture()
    {
        var t0 = Stopwatch.GetTimestamp();
        // Image.Dispose() only releases the Java peer; the image must be close()d or ImageReader runs out of maxImages
        // ("maxImages has already been acquired") and every later acquire throws.
        var image = _reader!.AcquireLatestImage();
        if (image == null) { Captures++; return; }
        Image.Plane? plane = null;
        Java.Nio.ByteBuffer? buf = null;
        try
        {
            plane = image.GetPlanes()![0];
            buf = plane.Buffer!;
            var rowStride = plane.RowStride;
            // The raw handle is used by native code: the managed peers must stay reachable (and so their JNI refs valid)
            // until Publish has finished copying, or a GC/finalizer on another thread can delete the ref mid-call (SIGSEGV).
            var addr = JNIEnv.GetDirectBufferAddress(buf.Handle);
            if (addr != IntPtr.Zero)
                Publish(addr, rowStride, _reader.Width, _reader.Height);
            GC.KeepAlive(buf);
            GC.KeepAlive(plane);
            GC.KeepAlive(image);
        }
        finally
        {
            image.Close();
            buf?.Dispose();
            plane?.Dispose();
            image.Dispose();
        }
        var copyMs = (Stopwatch.GetTimestamp() - t0) * 1000.0 / Stopwatch.Frequency;
        Captures++;
        CopyMsTotal += copyMs;
    }
    private void Publish(IntPtr address, int rowStride, int w, int h)
    {
        lock (FrameLock)
        {
            var need = w * h * 4;
            if (FrameBytes == null || FrameBytes.Length != need) FrameBytes = new byte[need];
            if (rowStride == w * 4)
                Marshal.Copy(address, FrameBytes, 0, need);
            else
                for (var y = 0; y < h; y++)
                    Marshal.Copy(address + y * rowStride, FrameBytes, y * w * 4, w * 4);
            FrameW = w; FrameH = h;

            // Cheap content checksum so unchanged frames are not re-uploaded.
            ulong sum = 1469598103934665603UL;
            var words = MemoryMarshal.Cast<byte, ulong>(FrameBytes.AsSpan(0, need & ~7));
            for (var i = 0; i < words.Length; i += 3) sum = (sum ^ words[i]) * 1099511628211UL;
            if (sum != _lastSum || FrameNo == 0)
            {
                _lastSum = sum;
                FrameNo++;
                Changed++;
                LastChangeTicks = Stopwatch.GetTimestamp();
            }
        }
    }

    /// <summary>Analysis of the latest frame for the blank check: fraction of non-white pixels and three probe colours.</summary>
    public string Analyze()
    {
        lock (FrameLock)
        {
            if (FrameBytes == null) return "no-frame";
            long nonWhite = 0, total = (long)FrameW * FrameH;
            for (var i = 0; i < total; i += 7)
            {
                var o = i * 4;
                if (FrameBytes[o] < 250 || FrameBytes[o + 1] < 250 || FrameBytes[o + 2] < 250) nonWhite++;
            }
            string Px(int x, int y)
            {
                if (x >= FrameW || y >= FrameH) return "oob";
                var o = (y * FrameW + x) * 4;
                return $"{FrameBytes[o]:x2}{FrameBytes[o + 1]:x2}{FrameBytes[o + 2]:x2}";
            }
            return $"nonWhite={nonWhite * 7.0 / Math.Max(1, total):P1} p(50,50)={Px(50, 50)} p(150,50)={Px(150, 50)} p(250,50)={Px(250, 50)}";
        }
    }

    // -------------------------------------------------------------------------------------- input (UI thread)

    private static readonly MotionEventButtonState NoButtons = (MotionEventButtonState)0;
    private long _downTime;

    private static void SetActionButton(MotionEvent e, int button)
    {
        try
        {
            var m = Java.Lang.Class.FromType(typeof(MotionEvent)).GetDeclaredMethod("setActionButton", Java.Lang.Integer.Type!);
            if (m == null) return;
            m.Accessible = true;
            m.Invoke(e, Java.Lang.Integer.ValueOf(button)!);
        }
        catch (Exception ex)
        {
            if (!_actionButtonWarned) { _actionButtonWarned = true; AndroidWebViewHost.Log("setActionButton unavailable: " + ex.Message); }
        }
    }

    private static bool _actionButtonWarned;
    private static int _actionButtonState; // 0 unknown, 1 works, 2 broken
    private bool _activeFinger;

    private static bool ActionButtonWorks()
    {
        if (_actionButtonState != 0) return _actionButtonState == 1;
        try
        {
            var m = Java.Lang.Class.FromType(typeof(MotionEvent)).GetDeclaredMethod("setActionButton", Java.Lang.Integer.Type!);
            m!.Accessible = true;
            _actionButtonState = 1;
        }
        catch (Exception e)
        {
            _actionButtonState = 2;
            AndroidWebViewHost.Log("setActionButton NOT usable, falling back to finger taps: " + e.Message);
        }
        return _actionButtonState == 1;
    }

    // ---- touch gesture layer: a one-finger drag scrolls the page; taps click; drags that start on a draggable control go to the page
    private bool _gDown;
    private int _gMode; // 0 undecided, 1 scroll, 2 page drag
    private int _gHit = -1; // -1 unknown, 0 scroll, 1 the page wants the drag
    private float _gStartX, _gStartY, _gLastX, _gLastY;
    private long _gDownAt;
    private int _gScrollEvents;
    private float _gScrollSum;
    private float _scrollFactor;
    private const string DragHitTest = "(function(x,y){var r=window.devicePixelRatio||1;var e=document.elementFromPoint(x/r,y/r);for(var n=e;n&&n.nodeType==1;n=n.parentElement){var t=n.tagName;if(t=='INPUT'||t=='TEXTAREA'||t=='SELECT'||t=='CANVAS'||n.draggable||n.isContentEditable)return 1;var c=getComputedStyle(n).cursor;if(/grab|move|resize|all-scroll|crosshair/.test(c))return 1}return 0})({X},{Y})";

    public void InjectPointer(int kind, float x, float y, int buttons, long time)
    {
        if (View == null) return;
        if (!AndroidWebViewHost.GesturesEnabled) { InjectRaw(kind, x, y, buttons, time); return; }
        var slop = Math.Max(8f, 6f * Scale);
        switch (kind)
        {
            case 0:
                InjectRaw(0, x, y, 0, time);
                return;
            case 1:
                _gDown = true; _gMode = 0; _gHit = -1;
                _gStartX = _gLastX = x; _gStartY = _gLastY = y;
                _gDownAt = time; _gScrollEvents = 0; _gScrollSum = 0;
                InjectRaw(0, x, y, 0, time); // hover first so the page sees the pointer before any click
                try
                {
                    var js = DragHitTest.Replace("{X}", ((int)x).ToString()).Replace("{Y}", ((int)y).ToString());
                    View.EvaluateJavascript(js, new JsCallback(v => { if (_gDown) _gHit = v == "1" ? 1 : 0; }));
                }
                catch (Exception e) { _gHit = 0; AndroidWebViewHost.Log($"view {Id} hit-test failed: {e.Message}"); }
                return;
            case 2:
                if (!_gDown) { InjectRaw(2, x, y, buttons, time); return; }
                if (_gMode == 0)
                {
                    var dist = MathF.Sqrt((x - _gStartX) * (x - _gStartX) + (y - _gStartY) * (y - _gStartY));
                    if (dist < slop) return;
                    if (_gHit == -1 && time - _gDownAt < 150) return; // wait briefly for the draggable-control hit test
                    if (_gHit == 1)
                    {
                        _gMode = 2;
                        AndroidWebViewHost.Log($"view {Id} gesture: page drag (started on a draggable control)");
                        InjectRaw(1, _gStartX, _gStartY, 1, time);
                    }
                    else
                    {
                        _gMode = 1;
                        AndroidWebViewHost.Log($"view {Id} gesture: scroll start at {_gStartX:F0},{_gStartY:F0} (hit={_gHit})");
                    }
                    _gLastX = _gStartX; _gLastY = _gStartY;
                }
                if (_gMode == 2) { InjectRaw(2, x, y, 1, time); return; }
                // scroll: finger moves down -> content moves down -> wheel up (positive AXIS_VSCROLL); same idea horizontally
                if (_scrollFactor <= 0)
                {
                    try { _scrollFactor = global::Android.Views.ViewConfiguration.Get(View.Context!)!.ScaledVerticalScrollFactor; } catch { }
                    if (_scrollFactor <= 0) _scrollFactor = 64f;
                }
                var dy = y - _gLastY;
                var dx = _gLastX - x;
                _gLastX = x; _gLastY = y;
                InjectScroll(x, y, dx / _scrollFactor, dy / _scrollFactor, time);
                _gScrollEvents++; _gScrollSum += dy;
                return;
            case 3:
                if (!_gDown) { InjectRaw(3, x, y, 0, time); return; }
                _gDown = false;
                if (_gMode == 0)
                {
                    // a tap: press and release at the start position
                    InjectRaw(1, _gStartX, _gStartY, 1, time);
                    InjectRaw(3, _gStartX, _gStartY, 0, time);
                    AndroidWebViewHost.Log($"view {Id} gesture: tap at {_gStartX:F0},{_gStartY:F0}");
                }
                else if (_gMode == 2) InjectRaw(3, x, y, 0, time);
                else AndroidWebViewHost.Log($"view {Id} gesture: scroll end events={_gScrollEvents} totalDy={_gScrollSum:F0}px");
                _gMode = 0;
                return;
        }
    }

    private void InjectRaw(int kind, float x, float y, int buttons, long time)
    {
        if (View == null) return;
        // kind: 0 hover move, 1 down, 2 drag move, 3 up
        // Mouse source with BUTTON_PRIMARY as the action button (Chromium needs it to see the release). If the hidden
        // setActionButton is unavailable the gesture is sent as a finger tap instead; decided at pointer-down, kept until up.
        if (kind == 1) _activeFinger = !ActionButtonWorks();
        var finger = _activeFinger && kind != 0;
        var props = new[] { new MotionEvent.PointerProperties { Id = 0, ToolType = finger ? MotionEventToolType.Finger : MotionEventToolType.Mouse } };
        var coords = new[] { new MotionEvent.PointerCoords { X = x, Y = y, Pressure = kind is 1 or 2 ? 1f : 0f, Size = 1f } };
        var pressed = !finger && kind is 1 or 2;
        var primary = MotionEventButtonState.Primary;
        var source = finger ? InputSourceType.Touchscreen : InputSourceType.Mouse;

        MotionEvent Make(MotionEventActions a, MotionEventButtonState b, bool actionButton = false)
        {
            var e = MotionEvent.Obtain(_downTime == 0 ? time : _downTime, time, a, 1, props, coords, MetaKeyStates.None, b, 1f, 1f, 0, 0,
                source, MotionEventFlags.None)!;
            if (actionButton) SetActionButton(e, 1 /* BUTTON_PRIMARY */);
            return e;
        }

        switch (kind)
        {
            case 0:
                using (var e = Make(MotionEventActions.HoverMove, NoButtons)) View.DispatchGenericMotionEvent(e);
                break;
            case 1:
                _downTime = time;
                using (var e = Make(MotionEventActions.Down, pressed ? primary : NoButtons)) View.DispatchTouchEvent(e);
                if (!finger)
                    using (var e = Make(MotionEventActions.ButtonPress, primary, true)) View.DispatchGenericMotionEvent(e);
                break;
            case 2:
                using (var e = Make(MotionEventActions.Move, pressed ? primary : NoButtons)) View.DispatchTouchEvent(e);
                break;
            case 3:
                if (!finger)
                    using (var e = Make(MotionEventActions.ButtonRelease, NoButtons, true)) View.DispatchGenericMotionEvent(e);
                using (var e = Make(MotionEventActions.Up, NoButtons)) View.DispatchTouchEvent(e);
                _downTime = 0;
                break;
        }
    }
    public void InjectScroll(float x, float y, float dx, float dy, long time)
    {
        if (View == null) return;
        var props = new[] { new MotionEvent.PointerProperties { Id = 0, ToolType = MotionEventToolType.Mouse } };
        var c = new MotionEvent.PointerCoords { X = x, Y = y, Size = 1f };
        c.SetAxisValue(Axis.Hscroll, dx);
        c.SetAxisValue(Axis.Vscroll, dy);
        using var e = MotionEvent.Obtain(time, time, MotionEventActions.Scroll, 1, props, new[] { c }, MetaKeyStates.None,
            NoButtons, 1f, 1f, 0, 0, InputSourceType.Mouse, MotionEventFlags.None)!;
        View.DispatchGenericMotionEvent(e);
    }
}

// ============================================================================================== Java-facing classes

public sealed class GameWebView : AWebView
{
    private readonly ViewState _state;

    public GameWebView(Context context, ViewState state) : base(context) => _state = state;

    public void CommitText(string text)
    {
        var info = new global::Android.Views.InputMethods.EditorInfo();
        using var ic = OnCreateInputConnection(info);
        ic?.CommitText(new Java.Lang.String(text), 1);
    }

    public void SendKey(int keyCode, int action, int meta)
    {
        using var e = new KeyEvent(SystemClock.UptimeMillis(), SystemClock.UptimeMillis(), (KeyEventActions)action, (Keycode)keyCode, 0,
            (MetaKeyStates)meta);
        DispatchKeyEvent(e);
    }
}

public sealed class GameChromeClient : WebChromeClient
{
    private readonly ViewState _s;
    public GameChromeClient(ViewState s) => _s = s;

    public override void OnReceivedTitle(AWebView? view, string? title)
    {
        base.OnReceivedTitle(view, title);
        try { AndroidWebViewHost.Log($"view {_s.Id} page title: \"{title}\""); } catch { }
    }

    public override bool OnConsoleMessage(ConsoleMessage? m)
    {
        try { if (m != null && _s.JsLogged++ < 200) AndroidWebViewHost.Log($"js[{_s.Id}] {m.InvokeMessageLevel()}: {m.Message()} ({m.SourceId()}:{m.LineNumber()})"); }
        catch { }
        return true;
    }
}

public sealed class GameWebViewClient : WebViewClient
{
    private readonly ViewState _s;
    public GameWebViewClient(ViewState s) => _s = s;

    // Runs on a WebView network thread and must answer synchronously (design 5.3).
    public override WebResourceResponse? ShouldInterceptRequest(AWebView? view, IWebResourceRequest? request)
    {
        var uri = request?.Url;
        if (uri == null) return null;
        var url = uri.ToString() ?? "";
        var scheme = uri.Scheme ?? "";
        if (scheme is "file" or "content")
            return Blocked(403);
        try
        {
            var hook = _s.Intercept;
            if (hook == null) return null;
            var referer = request!.RequestHeaders != null && request.RequestHeaders.TryGetValue("Referer", out var r) ? r : "";
            var result = hook(url, request.Method ?? "GET", request.IsForMainFrame, referer);
            if (result == null) return null;
            var mime = result.Item2;
            var enc = mime.StartsWith("text/") || mime.Contains("javascript") || mime.Contains("json") || mime.Contains("svg") ? "utf-8" : null;
            var headers = new Dictionary<string, string> { ["Cache-Control"] = "no-store" };
            return new WebResourceResponse(mime, enc, result.Item1, result.Item1 == 200 ? "OK" : "Error", headers, result.Item3);
        }
        catch (Exception e)
        {
            AndroidWebViewHost.Log($"intercept failed for {url}: {e}");
            return Blocked(500);
        }
    }

    private static WebResourceResponse Blocked(int status) =>
        new("text/plain", "utf-8", status, "Blocked", new Dictionary<string, string>(), new MemoryStream());

    // Cancel-then-replay (design 5.4): everything on the main frame is cancelled and reported; the module replays.
    public override bool ShouldOverrideUrlLoading(AWebView? view, IWebResourceRequest? request)
    {
        var url = request?.Url?.ToString() ?? "";
        if (request == null) return true;
        var scheme = request.Url?.Scheme ?? "";
        if (!request.IsForMainFrame)
        {
            // A byond:// link inside an iframe is still a game link: report it instead of dropping it silently.
            if (scheme == "byond")
            {
                try { _s.OnNav?.Invoke(_s.Id, url, false, request.HasGesture); }
                catch (Exception e) { AndroidWebViewHost.Log($"onNav(iframe) failed: {e}"); }
            }
            return scheme == "byond" || scheme is not ("http" or "https" or "about");
        }
        try { _s.OnNav?.Invoke(_s.Id, url, request.IsRedirect, request.HasGesture); }
        catch (Exception e) { AndroidWebViewHost.Log($"onNav failed: {e}"); }
        return true;
    }

    public override void OnPageStarted(AWebView? view, string? url, Bitmap? favicon)
    {
        base.OnPageStarted(view, url, favicon);
        try { _s.OnPage?.Invoke(_s.Id, url ?? "", 0); } catch (Exception e) { AndroidWebViewHost.Log($"onPage(started) failed: {e.Message}"); }
    }

    public override void OnPageFinished(AWebView? view, string? url)
    {
        base.OnPageFinished(view, url);
        try { _s.OnPage?.Invoke(_s.Id, url ?? "", 1); } catch (Exception e) { AndroidWebViewHost.Log($"onPage(finished) failed: {e.Message}"); }
    }

    public override void OnReceivedError(AWebView? view, IWebResourceRequest? request, WebResourceError? error)
    {
        base.OnReceivedError(view, request, error);
        try
        {
            if (request?.IsForMainFrame == true)
                _s.OnPage?.Invoke(_s.Id, $"{request.Url} -> {error?.ErrorCode} {error?.Description}", 2);
        }
        catch (Exception e) { AndroidWebViewHost.Log($"onPage(error) failed: {e.Message}"); }
    }

    public override bool OnRenderProcessGone(AWebView? view, RenderProcessGoneDetail? detail)
    {
        AndroidWebViewHost.Log($"view {_s.Id} render process gone (crash={detail?.DidCrash()}); tearing the view down");
        AndroidWebViewHost.ViewGone(_s);
        return true; // handled: the app survives, the dead view is never used again
    }
}

public sealed class JsCallback : Java.Lang.Object, IValueCallback
{
    private readonly Action<string?> _done;
    public JsCallback(Action<string?> done) => _done = done;

    public void OnReceiveValue(Java.Lang.Object? value)
    {
        try { _done(value?.ToString()); }
        catch (Exception e) { AndroidWebViewHost.Log($"evalJs callback failed: {e.Message}"); }
    }
}
