using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Linq;
using System.Net;
using System.Numerics;
using Robust.Client.Graphics;
using Robust.Client.Input;
using Robust.Client.UserInterface;
using Robust.Shared.IoC;
using Robust.Shared.Log;
using Robust.Shared.Maths;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.PixelFormats;
using static Robust.Client.Input.Keyboard;

namespace Robust.Client.WebView.AndroidImpl
{
    /// <summary>
    /// Typed view of the BCL-only delegates the APK host publishes in AppDomain data "SS14_ANDROID_WEBVIEW".
    /// Android WebView backend for Robust.Client.WebView (see docs/webview-module.md). No Mono.Android reference here.
    /// </summary>
    internal sealed class HostBridge
    {
        public const string DataKey = "SS14_ANDROID_WEBVIEW";
        public const int ContractVersion = 1;

        /// <summary>
        ///     The Android backend is only valid on the engine this DLL was compiled against: the module key the launcher
        ///     installs it under (288.1.0) is requested by servers on any engine from 288 on, so the DLL compares the engine
        ///     version it references with the one running. Any other engine gets null (headless dummy), never a half-working
        ///     backend that fails with MissingMethodException at startup.
        /// </summary>
        public static HostBridge? TryGetForThisEngine()
        {
            var built = typeof(HostBridge).Assembly.GetReferencedAssemblies()
                .FirstOrDefault(a => a.Name == "Robust.Client")?.Version;
            var running = typeof(Robust.Client.GameController).Assembly.GetName().Version;
            if (built == null || running == null || built != running)
            {
                Logger.GetSawmill("web.android").Warning($"Android WebView backend disabled: built for engine {built}, running engine {running}");
                return null;
            }
            return TryGet();
        }

        public static HostBridge? TryGet()
        {
            if (AppDomain.CurrentDomain.GetData(DataKey) is not Dictionary<string, object> d)
                return null;
            if (!d.TryGetValue("version", out var v) || v is not int version || version != ContractVersion)
                return null;
            return new HostBridge(d);
        }

        public readonly Func<int, int, float, int> Create;
        public readonly Action<int> Destroy;
        public readonly Action<int, string> LoadUrl;
        public readonly Action<int, string> EvalJs;
        public readonly Action<int, int, int, float> Resize;
        public readonly Action<int, Func<string, string, bool, string, Tuple<int, string, Stream>?>?, Action<int, string, bool, bool>?, Action<int, string, int>?> SetCallbacks;
        public readonly Func<int, byte[], int[], bool> PullFrame;
        public readonly Action<int, int, float, float, int> Pointer;
        public readonly Action<int, float, float, float, float> Scroll;
        public readonly Action<int, string> CommitText;
        public readonly Action<int, int, int, int> Key;
        public readonly Action<int, bool, int> SetCapture;
        public readonly Func<int, string> Stats;
        public readonly Action<int, string, Action<string?>>? EvalJsCb;
        public readonly string Mode;

        private HostBridge(Dictionary<string, object> d)
        {
            Create = (Func<int, int, float, int>)d["create"];
            Destroy = (Action<int>)d["destroy"];
            LoadUrl = (Action<int, string>)d["loadUrl"];
            EvalJs = (Action<int, string>)d["evalJs"];
            Resize = (Action<int, int, int, float>)d["resize"];
            SetCallbacks = (Action<int, Func<string, string, bool, string, Tuple<int, string, Stream>?>?, Action<int, string, bool, bool>?, Action<int, string, int>?>)d["setCallbacks"];
            PullFrame = (Func<int, byte[], int[], bool>)d["pullFrame"];
            Pointer = (Action<int, int, float, float, int>)d["pointer"];
            Scroll = (Action<int, float, float, float, float>)d["scroll"];
            CommitText = (Action<int, string>)d["commitText"];
            Key = (Action<int, int, int, int>)d["key"];
            SetCapture = (Action<int, bool, int>)d["setCapture"];
            Stats = (Func<int, string>)d["stats"];
            EvalJsCb = d.TryGetValue("evalJsCb", out var ejc) ? ejc as Action<int, string, Action<string?>> : null;
            Mode = ((Func<string>)d["mode"])();
        }
    }

    internal sealed class WebViewManagerAndroid : IWebViewManagerImpl
    {
        private readonly HostBridge _bridge;
        private readonly ConcurrentQueue<Action> _gameQueue = new();
        private readonly List<ControlImpl> _controls = new();
        private readonly Dictionary<string, string> _mime = new();
        [Dependency] private IClyde _clyde = default!;
        private ISawmill _sawmill = default!;
        private long _lastReport;

        public WebViewManagerAndroid(HostBridge bridge) => _bridge = bridge;

        public void Initialize()
        {
            _sawmill = Logger.GetSawmill("web.android");
            _sawmill.Info($"Android WebView backend active, host mode {_bridge.Mode}, contract {HostBridge.ContractVersion}");
        }

        public void Update()
        {
            // The game-thread pump (design 5.1): everything that came from WebView threads runs here.
            var budget = 256;
            while (budget-- > 0 && _gameQueue.TryDequeue(out var a))
            {
                try { a(); }
                catch (Exception e) { _sawmill.Error($"Exception in a WebView callback: {e}"); }
            }

            var now = Stopwatch.GetTimestamp();
            foreach (var c in _controls)
                c.FrameUpdate(now);

            if (now - _lastReport > 5 * Stopwatch.Frequency)
            {
                _lastReport = now;
                foreach (var c in _controls)
                    c.Report();
            }
        }

        public void Shutdown() { }

        internal void RunOnGameThread(Action a) => _gameQueue.Enqueue(a);
        internal ISawmill Sawmill => _sawmill;
        internal HostBridge Bridge => _bridge;
        internal IClyde Clyde => _clyde;
        internal void Track(ControlImpl c) { if (!_controls.Contains(c)) _controls.Add(c); }
        internal void Untrack(ControlImpl c) => _controls.Remove(c);

        public IWebViewWindow CreateBrowserWindow(BrowserWindowCreateParameters createParams) => new DummyWindow();

        public void SetResourceMimeType(string extension, string mimeType)
        {
            lock (_mime) _mime[extension] = mimeType;
        }

        public bool TryGetResourceMimeType(string extension, [NotNullWhen(true)] out string? mimeType)
        {
            lock (_mime) return _mime.TryGetValue(extension, out mimeType);
        }

        public IWebViewControlImpl MakeControlImpl(WebViewControl owner) => new ControlImpl(this, owner);

        private sealed class DummyWindow : IWebViewWindow
        {
            public string Url { get; set; } = "about:blank";
            public bool IsLoading => false;
            public bool Closed => false;
            public void StopLoad() { }
            public void Reload() { }
            public bool GoBack() => false;
            public bool GoForward() => false;
            public void ExecuteJavaScript(string code) { }
            public void AddResourceRequestHandler(Action<IRequestHandlerContext> handler) { }
            public void RemoveResourceRequestHandler(Action<IRequestHandlerContext> handler) { }
            public void Dispose() { }
        }

        // ------------------------------------------------------------------------------------------------

        internal sealed class ControlImpl : IWebViewControlImpl
        {
            private readonly WebViewManagerAndroid _m;
            private readonly WebViewControl _owner;
            private readonly List<Action<IRequestHandlerContext>> _resourceHandlers = new();
            private readonly List<Action<IBeforeBrowseContext>> _beforeBrowse = new();

            private int _id;
            private bool _open;
            private volatile string _url = "about:blank";
            private volatile bool _loading;

            private OwnedTexture? _texture;
            private byte[] _frame = Array.Empty<byte>();
            private Image<Rgba32>? _image;
            private readonly int[] _meta = new int[3];
            private int _texW, _texH;
            private bool _dragging;
            private bool _capturing;
            private long _lastDraw;
            private long _focusCheckAt;
            private bool _textInput;
            private long _createdAt, _firstFrameLogged;
            private const int HealthySeconds = 30;
            private int _goneCount;
            private bool _refusedLogged;

            // measurements (game thread only)
            private long _uploads, _draws;
            private double _uploadMs;

            public ControlImpl(WebViewManagerAndroid m, WebViewControl owner)
            {
                _m = m;
                _owner = owner;
            }

            public bool IsOpen => _open;
            public bool IsLoading => _loading;

            public string Url
            {
                get => _url;
                set
                {
                    _url = value;
                    if (_id == 0 && _open && value != "about:blank")
                        EnsureCreated();
                    if (_id != 0)
                    {
                        _loading = true;
                        _m._bridge.LoadUrl(_id, value);
                    }
                }
            }

            public void StartBrowser()
            {
                _open = true;
                // Never draw outside the control (the shim keeps its title bar above the content area).
                _owner.RectClipContent = true;
                _m.Track(this);
                if (_url != "about:blank")
                    EnsureCreated();
            }

            // Lazy native creation (design 5.7): about:blank controls cost nothing.
            private void EnsureCreated()
            {
                if (_id != 0) return;
                var w = Math.Max(1, _owner.PixelWidth);
                var h = Math.Max(1, _owner.PixelHeight);
                if (w < 8 || h < 8) { w = 800; h = 450; }
                var scale = _owner.UIScale;
                _id = _m._bridge.Create(w, h, scale);
                if (_id == 0)
                {
                    // The host is at its live-view limit: this control stays blank (it can be retried when another closes).
                    if (!_refusedLogged) { _refusedLogged = true; _m.Sawmill.Warning("web view refused: too many live web views"); }
                    return;
                }
                _createdAt = Stopwatch.GetTimestamp();
                _m._bridge.SetCallbacks(_id, Intercept, OnNavigation, OnPage);
                _m._bridge.SetCapture(_id, true, 33);
                _capturing = true;
                _m.Sawmill.Info($"web view {_id} created {w}x{h} scale {scale} url {_url}");
                if (_url != "about:blank")
                {
                    _loading = true;
                    _m._bridge.LoadUrl(_id, _url);
                }
            }

            public void CloseBrowser()
            {
                _open = false;
                SetTextInput(false);
                _m.Untrack(this);
                if (_id != 0)
                {
                    _m._bridge.Destroy(_id);
                    _m.Sawmill.Info($"web view {_id} destroyed");
                    _id = 0;
                }
                _texture?.Dispose();
                _texture = null;
                _image?.Dispose();
                _image = null;
            }

            // -------------------------------------------------------------------------------- host callbacks

            /// <summary>WebView network thread: runs the registered handlers synchronously (same threading as CEF's IO thread).</summary>
            private Tuple<int, string, Stream>? Intercept(string url, string method, bool isMain, string referer)
            {
                Action<IRequestHandlerContext>[] handlers;
                lock (_resourceHandlers) handlers = _resourceHandlers.ToArray();
                if (handlers.Length == 0)
                    return null;

                var ctx = new RequestContext(isMain, url, method, referer);
                try
                {
                    foreach (var handler in handlers)
                    {
                        handler(ctx);
                        if (ctx.IsCancelled)
                            return Tuple.Create(403, "text/plain", (Stream)Stream.Null);
                        if (ctx.Stream != null)
                            return Tuple.Create((int)ctx.Status, ctx.ContentType, ctx.Stream);
                    }
                }
                catch (Exception e)
                {
                    _m.Sawmill.Error($"Exception in a resource handler for {url}: {e}");
                    return Tuple.Create(500, "text/plain", (Stream)Stream.Null);
                }
                return null;
            }

            /// <summary>UI thread: cancel-then-replay (design 5.4). The host already cancelled; decide on the game thread.</summary>
            private void OnNavigation(int id, string url, bool isRedirect, bool gesture)
            {
                _m.RunOnGameThread(() =>
                {
                    if (_id != id) return;
                    var ctx = new BeforeBrowseContext(url, isRedirect, gesture);
                    Action<IBeforeBrowseContext>[] handlers;
                    lock (_beforeBrowse) handlers = _beforeBrowse.ToArray();
                    foreach (var handler in handlers)
                    {
                        handler(ctx);
                        if (ctx.IsCancelled) return;
                    }

                    if (url.StartsWith("byond:", StringComparison.OrdinalIgnoreCase))
                        return; // never load it ourselves
                    _loading = true;
                    _m._bridge.LoadUrl(_id, url);
                });
            }

            private void OnPage(int id, string url, int kind)
            {
                switch (kind)
                {
                    case 0: _url = url; _loading = true; break;
                    case 1: _url = url; _loading = false; break;
                    case 2: _loading = false; _m.RunOnGameThread(() => _m.Sawmill.Warning($"web view {id} error: {url}")); break;
                    case 3: _m.RunOnGameThread(() => OnHostViewGone(id)); break;
                }
            }

            /// <summary>The host's WebView renderer died and the view was torn down: forget the id and recreate (a few tries).</summary>
            private void OnHostViewGone(int id)
            {
                if (_id != id) return;
                _id = 0;
                _capturing = false;
                _loading = false;
                FreeFrame();
                _firstFrameLogged = 0;
                // A view that ran for a good while before it died starts the count again: only quick repeats give up.
                if (_createdAt != 0 && (Stopwatch.GetTimestamp() - _createdAt) / Stopwatch.Frequency >= HealthySeconds)
                    _goneCount = 0;
                _goneCount++;
                _m.Sawmill.Warning($"web view {id} renderer died ({_goneCount})");
                if (_open && _goneCount <= 3 && _url != "about:blank")
                    EnsureCreated();
                else
                    _m.Sawmill.Error("web view not recreated after repeated renderer deaths");
            }

            private void FreeFrame()
            {
                _frame = Array.Empty<byte>();
                _image?.Dispose();
                _image = null;
            }

            // -------------------------------------------------------------------------------- drawing

            public void Draw(DrawingHandleScreen handle)
            {
                if (_id == 0)
                    return;

                _lastDraw = Stopwatch.GetTimestamp();
                if (!_capturing)
                {
                    _capturing = true;
                    _m._bridge.SetCapture(_id, true, 33);
                }

                _draws++;
                if (_frame.Length == 0)
                    _frame = new byte[1280 * 720 * 4];

                var pulled = _m._bridge.PullFrame(_id, _frame, _meta);
                if (!pulled && (long)_meta[0] * _meta[1] * 4 > _frame.Length)
                {
                    // Frame larger than our buffer: grow it and wrap again on the next pull.
                    _frame = new byte[_meta[0] * _meta[1] * 4];
                    _image?.Dispose();
                    _image = null;
                    _texW = 0;
                }

                if (pulled)
                {
                    var t0 = Stopwatch.GetTimestamp();
                    var fw = _meta[0];
                    var fh = _meta[1];
                    if (_texture == null || _image == null || fw != _texW || fh != _texH)
                    {
                        _texture?.Dispose();
                        _image?.Dispose();
                        _texW = fw; _texH = fh;
                        _texture = _m.Clyde.CreateBlankTexture<Rgba32>(new Vector2i(fw, fh));
                        _image = Image.WrapMemory<Rgba32>(_frame.AsMemory(0, fw * fh * 4), fw, fh);
                    }

                    _texture.SetSubImage(Vector2i.Zero, _image!, new UIBox2i(0, 0, fw, fh));
                    _uploadMs += (Stopwatch.GetTimestamp() - t0) * 1000.0 / Stopwatch.Frequency;
                    _uploads++;

                    if (_firstFrameLogged == 0)
                    {
                        _firstFrameLogged = Stopwatch.GetTimestamp();
                        _m.Sawmill.Info($"web view {_id} FIRST FRAME {fw}x{fh} {(_firstFrameLogged - _createdAt) * 1000.0 / Stopwatch.Frequency:F0} ms after create");
                    }
                }

                if (_texture != null)
                {
                    // Only the part inside the control: a frame larger than the control (before a resize catches up) must not
                    // spill over the window frame / title bar.
                    var dw = Math.Min(_texW, Math.Max(1, _owner.PixelWidth));
                    var dh = Math.Min(_texH, Math.Max(1, _owner.PixelHeight));
                    handle.DrawTextureRectRegion(_texture, new UIBox2(0, 0, dw, dh), new UIBox2(0, 0, dw, dh));
                }
            }

            public void FrameUpdate(long now)
            {
                if (_focusCheckAt != 0 && now >= _focusCheckAt)
                {
                    _focusCheckAt = 0;
                    CheckEditableFocus();
                }

                // Stop capturing a view nobody draws (hidden tab / minimized frame); Draw() restarts it.
                if (_id != 0 && _capturing && now - _lastDraw > Stopwatch.Frequency / 2)
                {
                    _capturing = false;
                    _m._bridge.SetCapture(_id, false, 33);
                    FreeFrame(); // hidden: drop the frame copy (the last texture stays for when it is shown again)
                }
            }

            public void Report()
            {
                if (_id == 0) return;
                _m.Sawmill.Info($"web view {_id} stats: host[{_m._bridge.Stats(_id)}] game[draws={_draws} uploads={_uploads} uploadAvg={_uploadMs / Math.Max(1, _uploads):F2}ms] url={_url}");
                _draws = _uploads = 0; _uploadMs = 0;
            }

            public void Resized()
            {
                if (_id == 0) return;
                _m._bridge.Resize(_id, Math.Max(1, _owner.PixelWidth), Math.Max(1, _owner.PixelHeight), _owner.UIScale);
            }

            // -------------------------------------------------------------------------------- input

            private float Px => _owner.UIScale;

            public void MouseMove(GUIMouseMoveEventArgs args)
            {
                if (_id == 0) return;
                _m._bridge.Pointer(_id, _dragging ? 2 : 0, args.RelativePosition.X * Px, args.RelativePosition.Y * Px, _dragging ? 1 : 0);
            }

            public void MouseExited() { }

            public void MouseWheel(GUIMouseWheelEventArgs args)
            {
                if (_id == 0) return;
                _m._bridge.Scroll(_id, args.RelativePosition.X * Px, args.RelativePosition.Y * Px, args.Delta.X, args.Delta.Y);
            }

            public bool RawKeyEvent(in GuiRawKeyEvent e)
            {
                if (_id == 0) return false;
                if (e.Key == Key.MouseLeft)
                {
                    var x = e.MouseRelative.X * Px;
                    var y = e.MouseRelative.Y * Px;
                    if (e.Action == RawKeyAction.Down) { _dragging = true; _m._bridge.Pointer(_id, 1, x, y, 1); }
                    else if (e.Action == RawKeyAction.Up)
                    {
                        _dragging = false;
                        _m._bridge.Pointer(_id, 3, x, y, 0);
                        // After a touch, ask the page whether the caret landed in something editable (never from a plain focus change).
                        _focusCheckAt = Stopwatch.GetTimestamp() + Stopwatch.Frequency * 150 / 1000;
                    }
                    return true;
                }
                if (e.Key is Key.MouseMiddle or Key.MouseRight)
                    return true;

                var code = e.Key switch
                {
                    Key.Return => 66, Key.BackSpace => 67, Key.Tab => 61, Key.Delete => 112, Key.Escape => 111,
                    Key.Left => 21, Key.Right => 22, Key.Up => 19, Key.Down => 20, Key.Home => 122, Key.End => 123,
                    _ => 0,
                };
                if (code == 0) return false;
                _m._bridge.Key(_id, code, e.Action == RawKeyAction.Up ? 1 : 0, 0);
                return true;
            }

            public void TextEntered(GUITextEnteredEventArgs args)
            {
                if (_id != 0 && args.Text.Length > 0)
                    _m._bridge.CommitText(_id, args.Text);
            }

            public void FocusEntered() { }

            public void FocusExited() => SetTextInput(false);

            private const string EditableJs = "(function(){var e=document.activeElement;if(!e)return false;var t=e.tagName;if(t==\u0027TEXTAREA\u0027||e.isContentEditable)return true;if(t==\u0027INPUT\u0027)return !/^(button|checkbox|radio|submit|range|color|file|image|reset)$/i.test(e.type||\u0027text\u0027);return false})()";

            private void CheckEditableFocus()
            {
                if (_id == 0 || _m._bridge.EvalJsCb == null) return;
                _m._bridge.EvalJsCb(_id, EditableJs, v => _m.RunOnGameThread(() => SetTextInput(v == "true")));
            }

            private void SetTextInput(bool want)
            {
                if (want == _textInput) return;
                _textInput = want;
                var window = _owner.Root?.Window;
                if (window == null) return;
                try
                {
                    if (want) window.TextInputStart(); else window.TextInputStop();
                    _m.Sawmill.Info($"web view {_id} text input {(want ? "started (editable focused)" : "stopped")}");
                }
                catch (Exception e) { _m.Sawmill.Error($"text input toggle failed: {e}"); }
            }

            // -------------------------------------------------------------------------------- misc API

            public void StopLoad() { }

            public void Reload()
            {
                if (_id != 0) _m._bridge.LoadUrl(_id, _url);
            }

            public bool GoBack() => false;
            public bool GoForward() => false;

            public void ExecuteJavaScript(string code)
            {
                if (_id == 0) EnsureCreated();
                if (_id != 0) _m._bridge.EvalJs(_id, code);
            }

            public void AddResourceRequestHandler(Action<IRequestHandlerContext> handler)
            {
                lock (_resourceHandlers) _resourceHandlers.Add(handler);
            }

            public void RemoveResourceRequestHandler(Action<IRequestHandlerContext> handler)
            {
                lock (_resourceHandlers) _resourceHandlers.Remove(handler);
            }

            public void AddBeforeBrowseHandler(Action<IBeforeBrowseContext> handler)
            {
                lock (_beforeBrowse) _beforeBrowse.Add(handler);
            }

            public void RemoveBeforeBrowseHandler(Action<IBeforeBrowseContext> handler)
            {
                lock (_beforeBrowse) _beforeBrowse.Remove(handler);
            }
        }

        private sealed class RequestContext : IRequestHandlerContext
        {
            public RequestContext(bool isNavigation, string url, string method, string referer)
            {
                IsNavigation = isNavigation;
                Url = url;
                Method = method;
                RequestInitiator = referer;
            }

            public bool IsNavigation { get; }
            public bool IsDownload => false;
            public string RequestInitiator { get; }
            public string Url { get; }
            public string Method { get; }
            public bool IsHandled { get; private set; }
            public bool IsCancelled { get; private set; }
            public Stream? Stream { get; private set; }
            public string ContentType { get; private set; } = "application/octet-stream";
            public HttpStatusCode Status { get; private set; } = HttpStatusCode.OK;

            public void DoCancel()
            {
                if (IsHandled) throw new InvalidOperationException("Request has already been handled");
                IsHandled = true;
                IsCancelled = true;
            }

            public void DoRespondStream(Stream stream, string contentType, HttpStatusCode code = HttpStatusCode.OK)
            {
                Stream = stream;
                ContentType = contentType;
                Status = code;
                IsHandled = true;
            }
        }

        private sealed class BeforeBrowseContext : IBeforeBrowseContext
        {
            public BeforeBrowseContext(string url, bool isRedirect, bool userGesture)
            {
                Url = url;
                IsRedirect = isRedirect;
                UserGesture = userGesture;
            }

            public string Url { get; }
            public string Method => "GET";
            public bool IsRedirect { get; }
            public bool UserGesture { get; }
            public bool IsCancelled { get; private set; }
            public void DoCancel() => IsCancelled = true;
        }
    }
}
