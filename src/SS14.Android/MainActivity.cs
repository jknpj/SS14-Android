using Android.App;
using Android.Content;
using Android.Content.PM;
using Android.OS;
using Android.Views;
using Avalonia;
using Avalonia.Android;
using SS14.Launcher;
using Splat;
using SS14.Launcher.Utility;
using System.IO.Compression;
using System.Text.Json;
using SS14.Launcher.Models;

[assembly: UsesPermission(Android.Manifest.Permission.Internet)]
[assembly: UsesPermission(Android.Manifest.Permission.AccessNetworkState)]
[assembly: UsesPermission(Android.Manifest.Permission.RequestInstallPackages)]
[assembly: Application(UsesCleartextTraffic = true, AllowBackup = false, LargeHeap = true, Label = "Space Station 14")]

namespace SS14.Android;

[Activity(Name = "io.ss14.android.MainActivity", Label = "Space Station 14",
    Theme = "@style/SS14LauncherTheme",
    MainLauncher = true, Exported = true, LaunchMode = LaunchMode.SingleTask,
    ConfigurationChanges = ConfigChanges.Orientation | ConfigChanges.ScreenSize | ConfigChanges.UiMode,
    ScreenOrientation = ScreenOrientation.SensorLandscape)]
[IntentFilter(new[] { Intent.ActionView }, Categories = new[] { Intent.CategoryDefault, Intent.CategoryBrowsable },
    DataSchemes = new[] { "ss14", "ss14s" })]
public sealed class MainActivity : AvaloniaMainActivity
{
    private const int GameRequestCode = 1401;
    private static AndroidClientProcess? _gameProcess;
    private static string? _pendingRequest;
    private AndroidUpdates? _updates;
    protected override void OnCreate(Bundle? savedInstanceState)
    {
        var root = FilesDir!.AbsolutePath;
        LauncherMobile.DataRoot = root;
        LauncherMobile.Exit = Finish;
        LauncherMobile.OpenLogs = () => RunOnUiThread(ShareLogs);
#if !FULL_RELEASE
        LauncherMobile.OpenWebViewSpike = () => RunOnUiThread(() => StartActivity(new Intent(this, typeof(WebViewSpikeActivity))));
#endif
        LauncherMobile.StartGame = StartGame;
        var displaySettings = new GameDisplaySettingsStore(root);
        LauncherMobile.ReadGameDisplaySettings = displaySettings.Read;
        LauncherMobile.WriteGameDisplaySettings = displaySettings.Write;
        LauncherMobile.OpenUri = uri => RunOnUiThread(() =>
        {
            var intent = new Intent(Intent.ActionView, global::Android.Net.Uri.Parse(uri));
            StartActivity(intent);
        });
        var install = Path.Combine(root, "install");
        Directory.CreateDirectory(install);
        using (var key = Assets!.Open("signing_key"))
        using (var destination = File.Create(Path.Combine(install, "signing_key")))
            key.CopyTo(destination);
        var androidKey = Path.Combine(install, "android_signing_key");
        using (var key = Assets!.Open("android_signing_key"))
        using (var destination = File.Create(androidKey)) key.CopyTo(destination);
        LauncherMobile.EnginePublicKeyPath = androidKey;
        _updates = new AndroidUpdates(this);
        _updates.Initialize();
        LauncherMobile.OpenEngineManifest = _updates.OpenEngineManifest;
        LauncherMobile.OpenModuleCatalog = _updates.OpenModuleCatalog;
        LauncherMobile.OpenEnginePayload = _updates.OpenEnginePayload;
        LauncherMobile.CheckLauncherUpdate = _updates.CheckLauncherUpdate;
        LauncherMobile.InstallLauncherUpdate = _updates.InstallLauncherUpdate;
        base.OnCreate(savedInstanceState);
        AndroidFullscreen.Apply(Window);
#if DEBUG
        LauncherMobile.Root?.AddHandler(Avalonia.Input.InputElement.PointerPressedEvent, (_, e) =>
        {
            var point = e.GetPosition(LauncherMobile.Root);
            global::Android.Util.Log.Debug("SS14.Input", $"Avalonia {e.Pointer.Type} {point} {e.Source?.GetType().Name}");
        }, Avalonia.Interactivity.RoutingStrategies.Tunnel, handledEventsToo: true);
#endif
        HandleConnectIntent(Intent);
    }

#if DEBUG
    public override bool DispatchTouchEvent(MotionEvent? ev)
    {
        if (ev != null) global::Android.Util.Log.Debug("SS14.Input", $"Native {ev.Action} {ev.GetX()},{ev.GetY()}");
        return base.DispatchTouchEvent(ev);
    }
#endif

    protected override async void OnResume()
    {
        base.OnResume();
        AndroidFullscreen.Apply(Window);
        Window?.DecorView.Post(() => AndroidFullscreen.Apply(Window));
        LauncherMobile.RefreshGameDisplaySettings?.Invoke();
        try
        {
            if (_updates != null) await _updates.ResumePendingInstall();
            if (LauncherMobile.RefreshLauncherUpdate is { } refresh) await refresh();
        }
        catch (Exception e)
        {
            global::Android.Util.Log.Error("SS14.Update", e.ToString());
            global::Android.Widget.Toast.MakeText(this, e.Message, global::Android.Widget.ToastLength.Long)!.Show();
        }
    }

    public override void OnWindowFocusChanged(bool hasFocus)
    {
        base.OnWindowFocusChanged(hasFocus);
        if (hasFocus) AndroidFullscreen.Apply(Window);
    }

    protected override void OnStop()
    {
        Locator.Current.GetService<SS14.Launcher.Models.Data.DataManager>()?.CommitConfig();
        base.OnStop();
    }

    private async Task<IClientProcess> StartGame(MobileGameLaunch launch)
    {
        if (_gameProcess is { HasExited: false })
            throw new InvalidOperationException("A game session is already running.");
        var process = new AndroidClientProcess();
        _gameProcess = process;
        var directory = Path.Combine(FilesDir!.AbsolutePath, "launches");
        var path = Path.Combine(directory, Guid.NewGuid().ToString("N") + ".json");
        _pendingRequest = path;
        try
        {
            Directory.CreateDirectory(directory);
            await File.WriteAllTextAsync(path, JsonSerializer.Serialize(launch));
#pragma warning disable CS0618, CA1422 // Activity results also report native process crashes.
            StartActivityForResult(new Intent(this, typeof(GameActivity)).PutExtra("launch_request", path), GameRequestCode);
#pragma warning restore CS0618, CA1422
            return process;
        }
        catch
        {
            if (File.Exists(path)) File.Delete(path);
            _pendingRequest = null;
            process.Exited(1);
            throw;
        }
    }

#pragma warning disable CS0672, CS0618, CA1422
    protected override void OnActivityResult(int requestCode, Result resultCode, Intent? data)
    {
        if (requestCode == GameRequestCode)
        {
            var exitCode = data?.GetIntExtra("exit_code", resultCode == Result.Ok ? 0 : 1) ?? (resultCode == Result.Ok ? 0 : 1);
            LogGameExit(resultCode, exitCode, data != null);
            new Handler(Looper.MainLooper!).PostDelayed(LogLastGameProcessExit, 1500);
            _gameProcess?.Exited(exitCode);
            if (_pendingRequest != null && File.Exists(_pendingRequest)) File.Delete(_pendingRequest);
            _pendingRequest = null;
        }
        base.OnActivityResult(requestCode, resultCode, data);
    }
#pragma warning restore CS0672, CS0618, CA1422

    /// <summary>The launcher log used to say nothing about how the game ended. Records the activity result, the exit
    /// code, and Android's own reason for the last :game process exit (crash/signal/kill) so a death is visible in the log zip.</summary>
    private static void LogGameExit(Result result, int exitCode, bool hadData)
    {
        try
        {
            Serilog.Log.Information("[WV] game activity result {Result}, exit_code {Code}, result data present: {Data} (no data = the :game process died before it could report)", result, exitCode, hadData);
        }
        catch { }
    }

    private void LogLastGameProcessExit()
    {
#pragma warning disable CA1416
        try
        {
            if (!OperatingSystem.IsAndroidVersionAtLeast(30)) return;
            var am = (ActivityManager)GetSystemService(ActivityService)!;
            foreach (var e in am.GetHistoricalProcessExitReasons(PackageName, 0, 4) ?? new List<ApplicationExitInfo>())
            {
                if (e.ProcessName?.EndsWith(":game") != true) continue;
                Serilog.Log.Information("[WV] last :game exit: t={Time} reason={Reason} (CRASH=4, CRASH_NATIVE=5, ANR=6, SIGNALED=2, LOW_MEMORY=3, EXIT_SELF=1) status={Status} importance={Importance} pss={Pss}kB rss={Rss}kB desc={Desc}",
                    DateTimeOffset.FromUnixTimeMilliseconds(e.Timestamp).ToLocalTime().ToString("yyyy-MM-dd HH:mm:ss"), e.Reason, e.Status, e.Importance, e.Pss, e.Rss, e.Description);
                break;
            }
        }
        catch (Exception ex) { Serilog.Log.Warning(ex, "[WV] could not read exit info"); }
#pragma warning restore CA1416
    }
    /// <summary>What the player can choose to add to the shared log zip. The launcher and game logs are always in it
    /// (they name the server address and the account name); these are the extras, each shown to the player first.</summary>
    [Flags]
    internal enum LogExtras
    {
        None = 0,
        /// <summary>Why Android says each process last exited, plus its crash or ANR trace (a trace can contain memory snippets).</summary>
        ExitInfo = 1,
        /// <summary>This app's own recent logcat. Android shows an app no other app's entries.</summary>
        Logcat = 2,
        /// <summary>The web view host log: page addresses, titles and the pages' console output.</summary>
        WebViewLog = 4,
        All = ExitInfo | Logcat | WebViewLog,
    }

    /// <summary>Adds what the game log can't say after a native death, as far as the player agreed to it.</summary>
    private void WriteDiagnostics(ZipArchive zip, LogExtras extras)
    {
        if ((extras & LogExtras.ExitInfo) != 0) WriteExitInfo(zip);
        if ((extras & LogExtras.Logcat) != 0) WriteLogcat(zip);
        if ((extras & LogExtras.WebViewLog) != 0) WriteWebViewLogs(zip);
    }

    private void WriteExitInfo(ZipArchive zip)
    {
#pragma warning disable CA1416 // guarded by IsAndroidVersionAtLeast(30) below
        try
        {
            if (!OperatingSystem.IsAndroidVersionAtLeast(30)) throw new NotSupportedException("needs API 30");
            var sb = new System.Text.StringBuilder();
            var am = (ActivityManager)GetSystemService(ActivityService)!;
            var exits = am.GetHistoricalProcessExitReasons(PackageName, 0, 8);
            var n = 0;
            foreach (var e in exits ?? new List<ApplicationExitInfo>())
            {
                sb.AppendLine($"exit[{n}] t={DateTimeOffset.FromUnixTimeMilliseconds(e.Timestamp).ToLocalTime():yyyy-MM-dd HH:mm:ss} process={e.ProcessName} reason={e.Reason} status={e.Status} importance={e.Importance} pss={e.Pss}kB rss={e.Rss}kB desc={e.Description}");
                try
                {
                    if (e.TraceInputStream is { } ts)
                    {
                        using var buf = new MemoryStream();
                        var tmp = new byte[8192]; int r; var total = 0;
                        while (total < 400_000 && (r = ts.Read(tmp, 0, tmp.Length)) > 0) { buf.Write(tmp, 0, r); total += r; }
                        using var o = zip.CreateEntry($"client/exit-trace-{n}.bin", CompressionLevel.Fastest).Open();
                        buf.Position = 0; buf.CopyTo(o);
                    }
                }
                catch (Exception ex) { sb.AppendLine("  trace failed: " + ex.Message); }
                n++;
            }
            using (var o = new StreamWriter(zip.CreateEntry("client/exit-info.txt", CompressionLevel.Fastest).Open()))
                o.Write(sb.ToString());
        }
        catch (Exception ex)
        {
            using var o = new StreamWriter(zip.CreateEntry("client/exit-info.txt", CompressionLevel.Fastest).Open());
            o.Write("exit info failed: " + ex);
        }

#pragma warning restore CA1416
    }

    private static void WriteLogcat(ZipArchive zip)
    {
        try
        {
            var p = Java.Lang.Runtime.GetRuntime()!.Exec(new[] { "logcat", "-d", "-t", "6000" })!;
            using var reader = new StreamReader(p.InputStream!);
            var text = reader.ReadToEnd();
            using var o = new StreamWriter(zip.CreateEntry("client/logcat.txt", CompressionLevel.Fastest).Open());
            o.Write(text);
        }
        catch (Exception ex)
        {
            using var o = new StreamWriter(zip.CreateEntry("client/logcat.txt", CompressionLevel.Fastest).Open());
            o.Write("logcat failed: " + ex);
        }

    }

    private void WriteWebViewLogs(ZipArchive zip)
    {
        foreach (var name in new[] { "wvhost.log" })
        {
            try
            {
                var path = Path.Combine(FilesDir!.AbsolutePath, "client", name);
                if (!File.Exists(path)) continue;
                using var input = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
                using var o = zip.CreateEntry("client/" + name, CompressionLevel.Fastest).Open();
                input.CopyTo(o);
            }
            catch { }
        }
    }
    private void ShareLogs()
    {
        // Say what goes in before it is built: players post these zips in public.
        var labels = new[]
        {
            GetString(Resource.String.share_logs_exit_info)!,
            GetString(Resource.String.share_logs_logcat)!,
            GetString(Resource.String.share_logs_webview)!,
        };
        var chosen = new[] { true, true, true };
        new global::Android.App.AlertDialog.Builder(this)!
            .SetTitle(GetString(Resource.String.share_logs_title))!
            .SetMultiChoiceItems(labels, chosen, (_, args) => chosen[args.Which] = args.IsChecked)!
            .SetPositiveButton(GetString(Resource.String.share_logs_share), (_, _) => ShareLogs((chosen[0] ? LogExtras.ExitInfo : 0)
                | (chosen[1] ? LogExtras.Logcat : 0) | (chosen[2] ? LogExtras.WebViewLog : 0)))!
            .SetNegativeButton(GetString(Resource.String.share_logs_cancel), (_, _) => { })!
            .SetNeutralButton(GetString(Resource.String.share_logs_always), (_, _) => global::Android.Widget.Toast.MakeText(this,
                GetString(Resource.String.share_logs_always_text),
                global::Android.Widget.ToastLength.Long)!.Show())!
            .Show();
    }

    private async void ShareLogs(LogExtras extras)
    {
        try
        {
            var directory = Path.Combine(CacheDir!.AbsolutePath, "exports");
            Directory.CreateDirectory(directory);
            var archive = Path.Combine(directory, $"ss14-logs-{DateTime.UtcNow:yyyyMMdd-HHmmss}-{Guid.NewGuid():N}.zip");
            await Task.Run(() =>
            {
                using var zip = ZipFile.Open(archive, ZipArchiveMode.Create);
                var logs = Directory.EnumerateFiles(LauncherPaths.DirLogs)
                    .Select(path => (Path: path, Entry: "launcher/" + Path.GetFileName(path)))
                    .Concat(new[] { "client.log", "crash.log" }
                        .Select(name => (Path: Path.Combine(FilesDir!.AbsolutePath, "client", name), Entry: "client/" + name))
                        .Where(file => File.Exists(file.Path)));
                WriteDiagnostics(zip, extras);
                foreach (var (path, entry) in logs)
                {
                    using var input = new FileStream(path, FileMode.Open, FileAccess.Read,
                        FileShare.ReadWrite | FileShare.Delete);
                    using var output = zip.CreateEntry(entry, CompressionLevel.Fastest).Open();
                    input.CopyTo(output);
                }
            });
            var uri = AndroidX.Core.Content.FileProvider.GetUriForFile(this, "io.ss14.android.files", new Java.IO.File(archive));
            var share = new Intent(Intent.ActionSend);
            share.SetType("application/zip");
            share.PutExtra(Intent.ExtraStream, uri);
            share.AddFlags(ActivityFlags.GrantReadUriPermission);
            StartActivity(Intent.CreateChooser(share, "SS14 logs"));
        }
        catch (Exception e)
        {
            global::Android.Widget.Toast.MakeText(this, e.Message, global::Android.Widget.ToastLength.Long)!.Show();
        }
    }

    protected override void OnNewIntent(Intent? intent)
    {
        base.OnNewIntent(intent);
        HandleConnectIntent(intent);
    }

    private static void HandleConnectIntent(Intent? intent)
    {
        if (intent?.DataString is not { } address || !UriHelper.TryParseSs14Uri(address, out var uri)) return;
        var commands = Locator.Current.GetRequiredService<LauncherCommands>();
        var reason = intent.GetStringExtra("redial_reason");
        if (reason != null) Serilog.Log.Information("[WV] redial/disconnect reason from the game: {Reason}", reason);
        _ = commands.QueueCommand(reason == null ? LauncherCommands.BlankReasonCommand :
            "R" + Convert.ToHexString(System.Text.Encoding.UTF8.GetBytes(reason))).AsTask();
        _ = commands.QueueCommand(LauncherCommands.ConstructConnectCommand(uri)).AsTask();
    }

#pragma warning disable CS0672, CS0618, CA1422 // Required legacy back callback for API 26+.
    public override void OnBackPressed()
    {
        if (!LauncherMobile.CloseTopDialog()) base.OnBackPressed();
    }
#pragma warning restore CS0672, CS0618, CA1422

    protected override AppBuilder CreateAppBuilder() => Program.BuildForAndroid().UseAndroid();
}
