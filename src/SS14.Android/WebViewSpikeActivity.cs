using System.Collections.Concurrent;
using Stopwatch = System.Diagnostics.Stopwatch;
using Stream = System.IO.Stream;
using Path = System.IO.Path;
using System.Text;
using Android.App;
using Android.Content;
using Android.Content.PM;
using Android.Graphics;
using Android.OS;
using Android.Views;
using Android.Widget;
using Java.Nio;
using AWebView = Android.Webkit.WebView;

namespace SS14.Android;

/// <summary>
/// [DEV] "WV Spike" launcher entry: measures the off-screen WebView backend on the device without OpenDream or a PC.
/// The test code only uses the BCL delegates published in AppDomain data (what the engine module will use), from a
/// plain background thread standing in for the game thread.
/// </summary>
[Activity(Name = "io.ss14.android.WebViewSpikeActivity", Label = "WV Spike", Exported = true, Process = ":game",
    Theme = "@android:style/Theme.DeviceDefault.NoActionBar",
    ConfigurationChanges = ConfigChanges.Orientation | ConfigChanges.ScreenSize | ConfigChanges.KeyboardHidden | ConfigChanges.UiMode)]
[IntentFilter(new[] { Intent.ActionMain }, Categories = new[] { Intent.CategoryLauncher })]
public sealed class WebViewSpikeActivity : Activity
{
    private TextView _out = null!;
    private ScrollView _scroll = null!;
    private ImageView _preview = null!;
    private Button _runButton = null!;
    private readonly StringBuilder _summary = new();
    private Bridge _b = null!;
    private int _previewId;
    private volatile bool _previewOn;

    protected override void OnCreate(Bundle? savedInstanceState)
    {
        base.OnCreate(savedInstanceState);
        if (OperatingSystem.IsAndroidVersionAtLeast(28))
            AWebView.SetDataDirectorySuffix("spike");
        AndroidWebViewHost.Register(this);
        _b = new Bridge();

        var root = new LinearLayout(this) { Orientation = Orientation.Vertical };
        var row = new LinearLayout(this) { Orientation = Orientation.Horizontal };
        _runButton = new Button(this) { Text = "Run all tests" };
        _runButton.Click += (_, _) => StartTests();
        var inter = new Button(this) { Text = "Interactive" };
        inter.Click += (_, _) => StartInteractive();
        row.AddView(_runButton);
        row.AddView(inter);
        root.AddView(row);
        _preview = new ImageView(this);
        _preview.SetScaleType(ImageView.ScaleType.FitStart);
        root.AddView(_preview, new LinearLayout.LayoutParams(ViewGroup.LayoutParams.MatchParent, 0, 1f));
        _scroll = new ScrollView(this);
        _out = new TextView(this) { TextSize = 10, Typeface = Typeface.Monospace };
        _out.SetTextIsSelectable(true);
        _scroll.AddView(_out);
        root.AddView(_scroll, new LinearLayout.LayoutParams(ViewGroup.LayoutParams.MatchParent, 0, 1.4f));
        SetContentView(root);
        Say("WV Spike. Tap 'Run all tests' (takes ~1-2 min), then screenshot or send FilesDir/client/wvspike-result.txt.");
        _preview.Touch += OnPreviewTouch;
    }

    private void Say(string text)
    {
        AndroidWebViewHost.Log(text);
        lock (_summary) _summary.AppendLine(text);
        RunOnUiThread(() =>
        {
            _out.Append(text + "\n");
            _scroll.Post(() => _scroll.FullScroll(FocusSearchDirection.Down));
        });
    }

    private void StartTests()
    {
        _runButton.Enabled = false;
        _previewOn = false;
        new Thread(() =>
        {
            try { RunAll(); }
            catch (Exception e) { Say("SPIKE CRASHED: " + e); }
            RunOnUiThread(() => _runButton.Enabled = true);
        }) { IsBackground = true, Name = "spike-game-thread" }.Start();
    }

    // ------------------------------------------------------------------------------------------ test pages

    private const string Style = "<style>body{margin:0;background:#fff;font:16px sans-serif}.b{position:absolute;top:0;width:100px;height:100px}</style>";
    private const string Blocks = "<div class=b style='left:0;background:#f00'></div><div class=b style='left:100px;background:#0f0'></div><div class=b style='left:200px;background:#00f'></div>";

    private static string Page(string name) => name switch
    {
        "/static.html" => "<!doctype html><title>static</title>" + Style + Blocks +
            "<h1 style='margin-top:120px'>Static page</h1><p>HTML + CSS from a fake 127.0.0.1 origin.</p>" +
            "<script crossorigin src='/s.js'></script><link rel=stylesheet crossorigin href='/s.css'>",
        "/anim.html" => "<!doctype html><title>anim</title>" + Style + Blocks +
            "<div id=sq style='position:absolute;top:200px;left:0;width:60px;height:60px;background:#f80'></div>" +
            "<div id=c style='position:absolute;top:300px;left:10px;font-size:40px'>0</div>" +
            "<script>var n=0,x=0;function f(){n++;x=(x+6)%700;sq.style.left=x+'px';c.textContent=n;requestAnimationFrame(f)}requestAnimationFrame(f)</script>",
        "/next.html" => "<!doctype html><title>next</title>" + Style + Blocks + "<h1 style='margin-top:120px'>Replayed page</h1>",
        "/links.html" => "<!doctype html><title>links</title>" + Style + Blocks + "<script>" +
            "function go(u){location.href=u}window.run=function(step){" +
            "if(step==='double'){go('byond://a?n=1');go('byond://a?n=2')}" +
            "if(step==='empty'){go('byond://?x=1')}" +
            "if(step==='query'){go('?src=1;action=2')}" +
            "if(step==='burst'){for(var i=0;i<10;i++)setTimeout((function(i){return function(){go('byond://burst?n='+i)}})(i),0)}" +
            "if(step==='spaced'){for(var i=0;i<10;i++)setTimeout((function(i){return function(){go('byond://spaced?n='+i)}})(i),i*30)}" +
            "if(step==='replay'){go('/next.html')}};</script>",
        "/fetch.html" => "<!doctype html><title>fetch</title>" + Style + Blocks + "<script>" +
            "var r={};function rep(){location.href='byond://fetchres?'+Object.keys(r).map(function(k){return k+'='+encodeURIComponent(r[k])}).join('&')}" +
            "window.run=function(){Promise.all([fetch('/data.json').then(function(x){return x.json()}).then(function(j){r.fetch=j.v}).catch(function(e){r.fetch='ERR '+e})," +
            "new Promise(function(ok){var x=new XMLHttpRequest();x.open('GET','/data.json?'+new Array(2300).join('q'));x.onload=function(){r.xhrlong=x.status+' '+x.responseText.length;ok()};x.onerror=function(){r.xhrlong='ERR';ok()};x.send()})," +
            "fetch('/opendream-byond/key/winset?id=a').then(function(x){r.byondfetch=x.status}).catch(function(e){r.byondfetch='ERR'})])" +
            ".then(function(){r.script=window.__s||0;r.css=getComputedStyle(document.body).getPropertyValue('--s')||'0';r.ua=navigator.userAgent.match(/Chrome\\/(\\d+)/)[1];r.nav=!!window.navigation;r.sel=CSS.supports('selector(::picker(select))');r.host=location.hostname;rep()})};" +
            "</script><script crossorigin src='/s.js'></script><link rel=stylesheet crossorigin href='/s.css'>",
        "/input.html" => "<!doctype html><title>input</title>" + Style + "<div id=t style='position:absolute;left:0;top:0;width:800px;height:450px;background:#ddf'>input area</div><script>" +
            "var c={down:0,move:0,up:0,click:0,trusted:0,mouse:0,buttons:0};" +
            "['mousedown','mousemove','mouseup','click'].forEach(function(n){document.addEventListener(n,function(e){var k=n=='mousedown'?'down':n=='mousemove'?'move':n=='mouseup'?'up':'click';c[k]++;if(e.isTrusted)c.trusted++;if(e.buttons)c.buttons++;if(e.pointerType=='mouse')c.mouse++})});" +
            "document.addEventListener('pointerdown',function(e){c.ptype=e.pointerType});" +
            "window.report=function(){location.href='byond://input?'+Object.keys(c).map(function(k){return k+'='+c[k]}).join('&')};</script>",
        "/interactive.html" => "<!doctype html><title>i</title>" + Style + Blocks +
            "<div id=sq style='position:absolute;top:200px;left:0;width:60px;height:60px;background:#f80'></div>" +
            "<div id=c style='position:absolute;top:300px;left:10px;font-size:30px'>taps 0, moves 0</div>" +
            "<a href='byond://tap' style='position:absolute;top:130px;left:10px;font-size:30px'>byond link</a>" +
            "<div style='position:absolute;top:380px;left:0;width:800px;height:70px;overflow:auto'><div style='height:600px'>scroll me<br>line<br>line<br>line<br>line<br>line<br>line<br>line</div></div>" +
            "<script>var n=0,m=0,x=0;document.addEventListener('click',function(){n++});document.addEventListener('mousemove',function(){m++});" +
            "function f(){x=(x+4)%700;sq.style.left=x+'px';c.textContent='taps '+n+', moves '+m;requestAnimationFrame(f)}requestAnimationFrame(f)</script>",
        _ => "",
    };

    private readonly ConcurrentQueue<string> _requests = new();

    private Tuple<int, string, Stream>? Serve(string url, string method, bool isMain, string referer)
    {
        Uri u;
        try { u = new Uri(url); } catch { return null; }
        if (u.Host != "127.0.0.1") return null;
        _requests.Enqueue($"{method} {(url.Length > 90 ? url[..90] + "...(" + url.Length + ")" : url)}{(isMain ? " [main]" : "")}");
        var path = u.AbsolutePath;
        string? body = path switch
        {
            "/data.json" => "{\"v\":\"served-by-module\"}",
            "/s.js" => "window.__s=1;",
            "/s.css" => "body{--s:1}",
            _ => null,
        };
        if (body != null)
        {
            var mime = path.EndsWith(".json") ? "application/json" : path.EndsWith(".js") ? "application/javascript" : "text/css";
            return Tuple.Create(200, mime, (Stream)new MemoryStream(Encoding.UTF8.GetBytes(body)));
        }
        var html = Page(path);
        if (html.Length > 0)
            return Tuple.Create(200, "text/html", (Stream)new MemoryStream(Encoding.UTF8.GetBytes(html)));
        return Tuple.Create(404, "text/plain", (Stream)new MemoryStream());
    }

    // ------------------------------------------------------------------------------------------ host events

    private readonly ConcurrentQueue<(long Ticks, string Url, bool Redirect, bool Gesture)> _navs = new();
    private readonly ConcurrentQueue<(long Ticks, string Url, int Kind)> _pages = new();

    private void OnNav(int id, string url, bool redirect, bool gesture)
    {
        _navs.Enqueue((Stopwatch.GetTimestamp(), url, redirect, gesture));
        // Stand-in for the module's game-thread pump: byond:// is "handled" (cancelled); anything else is replayed.
        if (!url.StartsWith("byond:", StringComparison.Ordinal) && !url.Contains("?src="))
            _b.LoadUrl(id, url);
    }

    private void OnPage(int id, string url, int kind) => _pages.Enqueue((Stopwatch.GetTimestamp(), url, kind));

    private static double Ms(long a, long b) => (b - a) * 1000.0 / Stopwatch.Frequency;

    private bool WaitPage(string contains, int kind, int timeoutMs, out long ticks)
    {
        var end = Stopwatch.GetTimestamp() + timeoutMs * Stopwatch.Frequency / 1000;
        while (Stopwatch.GetTimestamp() < end)
        {
            while (_pages.TryDequeue(out var p))
                if (p.Kind == kind && p.Url.Contains(contains)) { ticks = p.Ticks; return true; }
            Thread.Sleep(5);
        }
        ticks = 0;
        return false;
    }

    private List<(long Ticks, string Url, bool Redirect, bool Gesture)> DrainNavs(int waitMs)
    {
        Thread.Sleep(waitMs);
        var l = new List<(long, string, bool, bool)>();
        while (_navs.TryDequeue(out var n)) l.Add(n);
        return l;
    }

    private static string Pct(List<double> v, double p)
    {
        if (v.Count == 0) return "n/a";
        v.Sort();
        return v[Math.Min(v.Count - 1, (int)(p * v.Count))].ToString("F1");
    }

    // ------------------------------------------------------------------------------------------ the tests

    private sealed record ModeResult(string Mode, bool Renders, bool Input, double CostMs, double Fps);

    private void RunAll()
    {
        _requests.Clear(); _navs.Clear(); _pages.Clear();
        AndroidWebViewHost.GesturesEnabled = false; // the input test sends raw down/move/up and checks for a click
        var results = new List<ModeResult>();
        try
        {
            var pkg = AWebView.CurrentWebViewPackage;
            Say($"== WV SPIKE {DateTime.Now:yyyy-MM-dd HH:mm:ss} apk 0.13.1-wv.9 (code 29)");
            Say($"device {Build.Manufacturer} {Build.Model} android {Build.VERSION.Release} sdk {(int)Build.VERSION.SdkInt} abi {Build.SupportedAbis?.FirstOrDefault()}");
            Say($"webview {pkg?.PackageName} {pkg?.VersionName}");
        }
        catch (Exception e) { Say("webview info failed: " + e.Message); }
        Say("MEM start: " + AndroidWebViewHost.MemorySnapshot(this));

        foreach (var mode in new[] { "V" })
        {
            try { results.Add(RunMode(mode)); }
            catch (Exception e) { Say($"[{mode}] FAILED: {e}"); results.Add(new ModeResult(mode, false, false, 0, 0)); }
        }

        var best = results.Where(r => r.Renders && r.Input).OrderBy(r => r.CostMs).FirstOrDefault()
                   ?? results.Where(r => r.Renders).OrderBy(r => r.CostMs).FirstOrDefault();
        Say("== MODE SUMMARY: " + string.Join(" | ", results.Select(r => $"{r.Mode}: renders={r.Renders} input={r.Input} cost={r.CostMs:F1}ms animFps={r.Fps:F1}")));
        if (best == null) { Say("VERDICT: NO-GO (no mode rendered non-blank)"); Persist(); return; }
        Say($"VERDICT: GO, best mode {best.Mode}");
        Say($"VERDICT V3: mode {best.Mode}, input variant {_inputWinner} => " + (_inputWinner >= 0 ? "GO" : "NO-GO (input)"));
        ScaleTest(best.Mode);
        BigTest(best.Mode);
        Say("MEM end: " + AndroidWebViewHost.MemorySnapshot(this));
        AndroidWebViewHost.GesturesEnabled = true;
        Say("== DONE");
        Persist();
    }

    private void Persist()
    {
        try { lock (_summary) File.WriteAllText(Path.Combine(FilesDir!.AbsolutePath, "client", "wvspike-result.txt"), _summary.ToString()); } catch { }
    }

    private ModeResult RunMode(string mode)
    {
        Say($"---- mode {mode} ({(mode == "U" ? "unattached software draw" : mode == "A" ? "attached off-screen software draw" : "VirtualDisplay+ImageReader")})");
        var memBefore = AndroidWebViewHost.MemorySnapshot(this);
        Say($"[{mode}] MEM before: {memBefore}");
        var tCreate = Stopwatch.GetTimestamp();
        var id = _b.Create(800, 450, 1f);
        _b.SetCallbacks(id, Serve, OnNav, OnPage);
        for (var i = 0; i < 400 && (AndroidWebViewHost.Get(id)?.View == null) && AndroidWebViewHost.Get(id)?.Failure == null; i++) Thread.Sleep(25);
        var state = AndroidWebViewHost.Get(id)!;
        if (state.View == null) { Say($"[{mode}] create failed: {state.Failure}"); return new ModeResult(mode, false, false, 0, 0); }
        Say($"[{mode}] create {Ms(tCreate, Stopwatch.GetTimestamp()):F0} ms (first view includes WebView engine startup)");
        _b.SetCapture(id, true, 33);

        // 1) static page: blank check + fake origin
        _pages.Clear();
        var t0 = Stopwatch.GetTimestamp();
        _b.LoadUrl(id, "http://127.0.0.1/static.html");
        var ok = WaitPage("static.html", 1, 10000, out var tf);
        Say($"[{mode}] static.html finished={ok} in {(ok ? Ms(t0, tf) : -1):F0} ms (served from fake 127.0.0.1 via shouldInterceptRequest, cleartext)");
        Thread.Sleep(900);
        var an = state.Analyze();
        var renders = an.Contains("p(50,50)=ff0000") && an.Contains("p(150,50)=00ff00") && an.Contains("p(250,50)=0000ff");
        Say($"[{mode}] frame check: {an} => {(renders ? "RENDERS (not blank)" : "BLANK/WRONG")}");
        Say($"[{mode}] intercepted so far: {string.Join("; ", _requests)}");
        _requests.Clear();

        // 2) animation: fps + capture cost
        _b.LoadUrl(id, "http://127.0.0.1/anim.html");
        WaitPage("anim.html", 1, 10000, out _);
        Thread.Sleep(500);
        state.ResetStats();
        Thread.Sleep(5000);
        var statsLine = state.StatsLine();
        Say($"[{mode}] ANIM 800x450 @33ms timer: {statsLine}");
        var secs = (Stopwatch.GetTimestamp() - state.StatsStartTicks) / (double)Stopwatch.Frequency;
        var fps = state.Changed / secs;
        var cost = (state.DrawMsTotal + state.CopyMsTotal) / Math.Max(1, state.Captures);
        Say($"[{mode}] MEM during anim: {AndroidWebViewHost.MemorySnapshot(this)}");

        // 3) evaluateJavascript round trip + JS->native navigation round trip
        var lat = new List<double>();
        for (var i = 0; i < 50; i++)
        {
            using var done = new ManualResetEventSlim();
            var s = Stopwatch.GetTimestamp(); long e = 0; string? val = null;
            _b.EvalJsCb(id, "1+1", v => { e = Stopwatch.GetTimestamp(); val = v; done.Set(); });
            if (done.Wait(2000) && val == "2") lat.Add(Ms(s, e));
        }
        Say($"[{mode}] evaluateJavascript round trip ({lat.Count}/50 ok) min {Pct(lat, 0)} median {Pct(lat, .5)} p95 {Pct(lat, .95)} ms");
        _navs.Clear();
        lat.Clear();
        for (var i = 0; i < 30; i++)
        {
            var s = Stopwatch.GetTimestamp();
            _b.EvalJs(id, $"location.href='byond://pong?n={i}'");
            var end = s + 2 * Stopwatch.Frequency;
            while (Stopwatch.GetTimestamp() < end)
            {
                if (_navs.TryDequeue(out var n) && n.Url.StartsWith("byond://pong")) { lat.Add(Ms(s, n.Ticks)); break; }
                Thread.Sleep(1);
            }
        }
        Say($"[{mode}] native->JS->byond:// navigation seen by shouldOverrideUrlLoading ({lat.Count}/30) min {Pct(lat, 0)} median {Pct(lat, .5)} p95 {Pct(lat, .95)} ms");

        // 4) links page: coalescing, empty host, same-path query, burst, replay
        _pages.Clear();
        _b.LoadUrl(id, "http://127.0.0.1/links.html");
        WaitPage("links.html", 1, 10000, out _);
        _navs.Clear();
        foreach (var step in new[] { "double", "empty", "query", "burst", "spaced" })
        {
            _b.EvalJs(id, $"run('{step}')");
            var got = DrainNavs(step == "spaced" ? 700 : 400);
            Say($"[{mode}] links '{step}': {got.Count} navigation(s) seen: {string.Join(" ", got.Select(g => g.Url.Replace("http://127.0.0.1", "")))}");
        }
        _pages.Clear();
        var tr = Stopwatch.GetTimestamp();
        _b.EvalJs(id, "run('replay')");
        var okr = WaitPage("next.html", 1, 5000, out var trf);
        var navs = DrainNavs(50);
        Say($"[{mode}] cancel-then-replay: /next.html loaded={okr} in {(okr ? Ms(tr, trf) : -1):F0} ms; shouldOverride saw {navs.Count} (gesture={navs.FirstOrDefault().Gesture})");

        // 5) fetch/XHR/script/css interception, byond-style fetch, long URL, UA
        _requests.Clear(); _navs.Clear(); _pages.Clear();
        _b.LoadUrl(id, "http://127.0.0.1/fetch.html");
        WaitPage("fetch.html", 1, 10000, out _);
        _b.EvalJs(id, "run()");
        var fetchNav = DrainNavs(1200).FirstOrDefault(n => n.Url.StartsWith("byond://fetchres"));
        Say($"[{mode}] fetch page result: {(fetchNav.Url == null ? "NO REPORT" : Uri.UnescapeDataString(fetchNav.Url.Replace("byond://fetchres?", "")))}");
        Say($"[{mode}] intercepted: {string.Join("; ", _requests)}");

        // 6) input: mouse-source MotionEvents
        _navs.Clear(); _pages.Clear();
        _b.LoadUrl(id, "http://127.0.0.1/input.html");
        WaitPage("input.html", 1, 10000, out _);
        Thread.Sleep(200);
        var inputOk = false;
        var inputWinner = -1;
        for (var variant = 2; variant < 3; variant++)
        {
            _navs.Clear();
            _b.EvalJs(id, "for(var k in c)c[k]=0");
            Thread.Sleep(100);
            _b.Pointer(id, 0, 100, 100, 0); _b.Pointer(id, 0, 110, 100, 0);
            _b.Pointer(id, 1, 120, 100, 1);
            for (var i = 1; i <= 5; i++) { _b.Pointer(id, 2, 120 + i * 10, 100 + i * 5, 1); Thread.Sleep(16); }
            _b.Pointer(id, 3, 120, 100, 0);
            Thread.Sleep(300);
            _b.EvalJs(id, "report()");
            var inNav = DrainNavs(500).FirstOrDefault(n => n.Url.StartsWith("byond://input"));
            var inputText = inNav.Url == null ? "NO REPORT" : inNav.Url.Replace("byond://input?", "");
            var okV = inputText.Contains("down=1") && inputText.Contains("up=1") && inputText.Contains("click=1");
            Say($"[{mode}] input variant {variant}: {inputText} => CLICK FIRED: {(okV ? "PASS" : "FAIL")}");
            if (okV && inputWinner < 0) { inputWinner = variant; inputOk = true; }
        }
        if (inputOk) _inputWinner = inputWinner;
        Say($"[{mode}] INPUT RESULT: {(inputOk ? "PASS variant " + inputWinner : "FAIL (no variant produced up+click)")}");
        Say($"[{mode}] MEM after: {AndroidWebViewHost.MemorySnapshot(this)}");
        _b.Destroy(id);
        Thread.Sleep(500);
        return new ModeResult(mode, renders, inputOk, cost, fps);
    }

    private void ScaleTest(string mode)
    {
        Say($"---- memory scale test, mode {mode}: N static views 800x450");
        var ids = new List<int>();
        foreach (var n in new[] { 1, 3, 6 })
        {
            while (ids.Count < n)
            {
                var id = _b.Create(800, 450, 1f);
                _b.SetCallbacks(id, Serve, OnNav, OnPage);
                for (var i = 0; i < 400 && AndroidWebViewHost.Get(id)?.View == null; i++) Thread.Sleep(25);
                _b.LoadUrl(id, "http://127.0.0.1/static.html");
                _b.SetCapture(id, true, 100);
                ids.Add(id);
            }
            Thread.Sleep(2500);
            Say($"[{mode}] {n} live view(s): {AndroidWebViewHost.MemorySnapshot(this)}");
        }
        foreach (var id in ids) _b.Destroy(id);
        Thread.Sleep(1500);
        Say($"[{mode}] after destroy: {AndroidWebViewHost.MemorySnapshot(this)}");
    }

    private void BigTest(string mode)
    {
        Say($"---- 1280x720 animation capture, mode {mode}");
        var id = _b.Create(1280, 720, 1f);
        _b.SetCallbacks(id, Serve, OnNav, OnPage);
        for (var i = 0; i < 400 && AndroidWebViewHost.Get(id)?.View == null; i++) Thread.Sleep(25);
        _pages.Clear();
        _b.LoadUrl(id, "http://127.0.0.1/anim.html");
        WaitPage("anim.html", 1, 10000, out _);
        _b.SetCapture(id, true, 16);
        Thread.Sleep(500);
        var s = AndroidWebViewHost.Get(id)!;
        s.ResetStats();
        Thread.Sleep(4000);
        Say($"[{mode}] 1280x720 @16ms timer: {s.StatsLine()}");
        _b.Destroy(id);
    }

    // ------------------------------------------------------------------------------------------ interactive

    private void StartInteractive()
    {
        if (_previewOn) { _previewOn = false; return; }
        _previewOn = true;
        new Thread(() =>
        {
            var id = _b.Create(800, 450, 1f);
            _previewId = id;
            _b.SetCallbacks(id, Serve, (i, url, r, g) =>
            {
                Say($"nav: {url}");
                if (!url.StartsWith("byond:", StringComparison.Ordinal)) _b.LoadUrl(i, url);
            }, OnPage);
            for (var i = 0; i < 400 && AndroidWebViewHost.Get(id)?.View == null; i++) Thread.Sleep(25);
            _b.SetCapture(id, true, 33);
            _b.LoadUrl(id, "http://127.0.0.1/interactive.html");
            Say($"interactive: mode {AndroidWebViewHost.Mode}; touch the preview (tap, drag, link 'byond link', scroll box). Button again to stop.");
            var bytes = new byte[800 * 450 * 4];
            var meta = new int[3];
            Bitmap? bmp = null;
            while (_previewOn)
            {
                if (_b.PullFrame(id, bytes, meta))
                {
                    var data = bytes;
                    RunOnUiThread(() =>
                    {
                        bmp ??= Bitmap.CreateBitmap(800, 450, Bitmap.Config.Argb8888!)!;
                        bmp.CopyPixelsFromBuffer(ByteBuffer.Wrap(data));
                        _preview.SetImageBitmap(bmp);
                    });
                }
                Thread.Sleep(33);
            }
            _b.Destroy(id);
            _previewId = 0;
        }) { IsBackground = true, Name = "spike-interactive" }.Start();
    }

    private bool _down;
    private int _inputWinner = -1;

    private void OnPreviewTouch(object? sender, View.TouchEventArgs e)
    {
        var ev = e.Event;
        if (ev == null || _previewId == 0 || sender is not ImageView iv) return;
        // FitStart: image 800x450 scaled by view width.
        var scale = iv.Width / 800f;
        var x = ev.GetX() / scale;
        var y = ev.GetY() / scale;
        switch (ev.ActionMasked)
        {
            case MotionEventActions.Down: _down = true; _b.Pointer(_previewId, 1, x, y, 1); break;
            case MotionEventActions.Move: _b.Pointer(_previewId, _down ? 2 : 0, x, y, _down ? 1 : 0); break;
            case MotionEventActions.Up:
            case MotionEventActions.Cancel: _down = false; _b.Pointer(_previewId, 3, x, y, 0); break;
        }
        e.Handled = true;
    }
}

/// <summary>Typed wrapper over the AppDomain-data delegates: the same surface the engine module consumes.</summary>
internal sealed class Bridge
{
    private readonly Dictionary<string, object> _d;

    public Bridge() => _d = (Dictionary<string, object>)AppDomain.CurrentDomain.GetData(AndroidWebViewHost.DataKey)!;

    private T F<T>(string k) where T : Delegate => (T)_d[k];

    public int Create(int w, int h, float s) => F<Func<int, int, float, int>>("create")(w, h, s);
    public void Destroy(int id) => F<Action<int>>("destroy")(id);
    public void LoadUrl(int id, string url) => F<Action<int, string>>("loadUrl")(id, url);
    public void EvalJs(int id, string js) => F<Action<int, string>>("evalJs")(id, js);
    public void EvalJsCb(int id, string js, Action<string?> cb) => F<Action<int, string, Action<string?>>>("evalJsCb")(id, js, cb);
    public void SetCallbacks(int id, Func<string, string, bool, string, Tuple<int, string, Stream>?> i, Action<int, string, bool, bool> n, Action<int, string, int> p) =>
        F<Action<int, Func<string, string, bool, string, Tuple<int, string, Stream>?>?, Action<int, string, bool, bool>?, Action<int, string, int>?>>("setCallbacks")(id, i, n, p);
    public bool PullFrame(int id, byte[] dst, int[] meta) => F<Func<int, byte[], int[], bool>>("pullFrame")(id, dst, meta);
    public void Pointer(int id, int kind, float x, float y, int buttons) => F<Action<int, int, float, float, int>>("pointer")(id, kind, x, y, buttons);
    public void SetCapture(int id, bool on, int ms) => F<Action<int, bool, int>>("setCapture")(id, on, ms);
}
