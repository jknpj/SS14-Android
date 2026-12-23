using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Threading;
using Avalonia.VisualTree;
using Splat;
using SS14.Launcher.Models.Data;
using SS14.Launcher.Utility;
using SS14.Launcher.ViewModels.MainWindowTabs;
using SS14.Launcher.Views.MainWindowTabs;

// The [DEV] tab inputs: the manifest URL fields only take http(s) URLs, the local engine folder (the old override)
// is labelled, grouped below the URL fields, and never takes a URL.
internal static class DevTabValidationChecks
{
    public static void Run(Action<bool, string> check)
    {
        // --- pure rules
        foreach (var ok in new[] { "", "   ", "http://192.0.2.10:8099/engines.android-lan.json", "https://example.org/m.json", "HTTP://H/x" })
            check(DevelopmentTabViewModel.IsValidManifestUrl(ok), $"manifest url accepted: '{ok}'");

        foreach (var bad in new[]
                 {
                     "ftp://host/x", "192.0.2.10:8099/engines.json", "host/x", "http://", "http:/host/x", "/storage/emulated/0/x",
                     "file:///etc/x", "javascript:alert(1)", "httpx://host/x"
                 })
        {
            check(!DevelopmentTabViewModel.IsValidManifestUrl(bad), $"manifest url rejected: '{bad}'");
        }

        foreach (var url in new[]
                 {
                     "http://192.0.2.10:8099/engines.android-lan.json", "https://h/x", "http:/192.0.2.10:8099/x",
                     "  http://192.0.2.10:8099/x  ", "ftp://h/x"
                 })
        {
            check(DevelopmentTabViewModel.LooksLikeUrl(url), $"folder value looks like a URL: '{url}'");
        }

        foreach (var path in new[] { "", "/storage/emulated/0/engines", "C:\\engines", "C:/engines", "release", "/sdcard/a:b" })
            check(!DevelopmentTabViewModel.LooksLikeUrl(path), $"folder value is a path: '{path}'");

        // --- the view model on the real config
        var cfg = Locator.Current.GetRequiredService<DataManager>();
        var savedModule = cfg.GetCVar(CVars.AndroidModuleManifestUrl);
        var savedEngine = cfg.GetCVar(CVars.AndroidEngineManifestUrl);
        var savedPath = cfg.GetCVar(CVars.EngineOverridePath);
        var savedEnabled = cfg.GetCVar(CVars.EngineOverrideEnabled);
        try
        {
            cfg.SetCVar(CVars.AndroidModuleManifestUrl, "");
            cfg.SetCVar(CVars.AndroidEngineManifestUrl, "");
            cfg.SetCVar(CVars.EngineOverridePath, "");
            cfg.SetCVar(CVars.EngineOverrideEnabled, false);
            var vm = new DevelopmentTabViewModel();

            vm.AndroidEngineManifestUrl = " http://192.0.2.10:8099/engines.android-lan.json ";
            check(cfg.GetCVar(CVars.AndroidEngineManifestUrl) == "http://192.0.2.10:8099/engines.android-lan.json"
                  && vm.AndroidEngineManifestUrlError == "", "engine url: a valid value is saved, trimmed, without error");
            vm.AndroidEngineManifestUrl = "192.0.2.10:8099/engines.android-lan.json";
            check(cfg.GetCVar(CVars.AndroidEngineManifestUrl) == "http://192.0.2.10:8099/engines.android-lan.json"
                  && vm.AndroidEngineManifestUrlError != "", "engine url: an invalid value is not saved and shows an error");
            vm.AndroidEngineManifestUrl = "";
            check(cfg.GetCVar(CVars.AndroidEngineManifestUrl) == "" && vm.AndroidEngineManifestUrlError == "",
                "engine url: empty clears the setting");

            vm.AndroidModuleManifestUrl = "ftp://x/y";
            check(cfg.GetCVar(CVars.AndroidModuleManifestUrl) == "" && vm.AndroidModuleManifestUrlError != "",
                "module url: an invalid value is not saved and shows an error");
            vm.AndroidModuleManifestUrl = "https://h/m.json";
            check(cfg.GetCVar(CVars.AndroidModuleManifestUrl) == "https://h/m.json" && vm.AndroidModuleManifestUrlError == "",
                "module url: a valid value is saved and the error goes");

            vm.EngineOverridePath = "http://192.0.2.10:8099/engines.android-lan.json";
            check(cfg.GetCVar(CVars.EngineOverridePath) == "" && vm.EngineOverridePathError != "",
                "local folder: a URL is rejected and shows an error");
            vm.EngineOverridePath = "/storage/emulated/0/engines";
            check(cfg.GetCVar(CVars.EngineOverridePath) == "/storage/emulated/0/engines" && vm.EngineOverridePathError == "",
                "local folder: a real path is saved");

            // A URL saved by an earlier build is cleared, and the override turned off, when the tab starts.
            cfg.SetCVar(CVars.EngineOverridePath, "http://192.0.2.10:8099/engines.android-lan.json");
            cfg.SetCVar(CVars.EngineOverrideEnabled, true);
            var fresh = new DevelopmentTabViewModel();
            check(cfg.GetCVar(CVars.EngineOverridePath) == "" && !cfg.GetCVar(CVars.EngineOverrideEnabled)
                  && fresh.EngineOverridePathError != "", "local folder: a stored URL is cleared and the override turned off");

            // A real stored folder is left alone.
            cfg.SetCVar(CVars.EngineOverridePath, "/storage/emulated/0/engines");
            cfg.SetCVar(CVars.EngineOverrideEnabled, true);
            var untouched = new DevelopmentTabViewModel();
            check(cfg.GetCVar(CVars.EngineOverridePath) == "/storage/emulated/0/engines" && cfg.GetCVar(CVars.EngineOverrideEnabled)
                  && untouched.EngineOverridePathError == "", "local folder: a stored real folder is not touched");
            cfg.SetCVar(CVars.EngineOverrideEnabled, false);
            cfg.SetCVar(CVars.EngineOverridePath, "");

            RunLayout(check);
        }
        finally
        {
            cfg.SetCVar(CVars.AndroidModuleManifestUrl, savedModule);
            cfg.SetCVar(CVars.AndroidEngineManifestUrl, savedEngine);
            cfg.SetCVar(CVars.EngineOverridePath, savedPath);
            cfg.SetCVar(CVars.EngineOverrideEnabled, savedEnabled);
        }
    }

    private static void RunLayout(Action<bool, string> check)
    {
        var view = new DevelopmentTabView { DataContext = new DevelopmentTabViewModel() };
        var host = new Window { Width = 800, Height = 600, Content = view };
        host.Show();
        Dispatcher.UIThread.RunJobs();

        var group = view.FindControl<Border>("LocalFolderGroup");
        var module = view.FindControl<TextBox>("ModuleUrlBox");
        var engine = view.FindControl<TextBox>("EngineUrlBox");
        var folder = view.FindControl<TextBox>("LocalFolderBox");
        var enable = view.FindControl<CheckBox>("LocalFolderCheck");
        check(group != null && module != null && engine != null && folder != null && enable != null,
            "dev tab: the local engine folder group and both URL fields exist");
        if (group == null || module == null || engine == null || folder == null || enable == null)
        {
            host.Close();
            return;
        }

        double Top(Control c) => c.TranslatePoint(new Point(0, 0), view)!.Value.Y;
        check(Top(group) > Top(engine) + engine.Bounds.Height, "dev tab: the local engine folder group is below the URL fields");

        var texts = group.GetVisualDescendants().OfType<TextBlock>().Select(t => t.Text ?? "").ToList();
        check(texts.Any(t => t.Contains("Local engine folder (unsigned!)")), "dev tab: the group is labelled 'Local engine folder (unsigned!)'");
        check(texts.Any(t => t.Contains("Folder on this device") && t.Contains("NOT a URL")),
            "dev tab: the folder text box has a visible label that says it is not a URL");
        check(group.GetVisualDescendants().Contains(folder), "dev tab: the folder text box is inside the group");
        check(!group.GetVisualDescendants().Contains(module) && !group.GetVisualDescendants().Contains(engine),
            "dev tab: the URL fields are not in the group");

        // The visible label sits directly above the folder box.
        var label = group.GetVisualDescendants().OfType<TextBlock>().First(t => (t.Text ?? "").Contains("Folder on this device"));
        check(Top(label) < Top(folder) && Top(folder) - Top(label) < 60, "dev tab: the label is right above the folder box");

        // An error shows under the field it belongs to.
        var vm = (DevelopmentTabViewModel) view.DataContext!;
        var err = view.FindControl<TextBlock>("EngineUrlError")!;
        check(!err.IsVisible, "dev tab: no error shows before anything is typed");
        engine.Text = "not a url";
        Dispatcher.UIThread.RunJobs();
        check(err.IsVisible && (err.Text ?? "").Contains("http://"), "dev tab: typing a non-URL shows the error under the engine URL field");
        engine.Text = "http://192.0.2.10:8099/engines.android-lan.json";
        Dispatcher.UIThread.RunJobs();
        check(!err.IsVisible && vm.AndroidEngineManifestUrl == "http://192.0.2.10:8099/engines.android-lan.json",
            "dev tab: the error goes when a valid URL is typed, and it is saved");
        engine.Text = "";
        Dispatcher.UIThread.RunJobs();

        var oerr = view.FindControl<TextBlock>("OverrideError")!;
        folder.Text = "http://192.0.2.10:8099/engines.android-lan.json";
        Dispatcher.UIThread.RunJobs();
        check(oerr.IsVisible && (oerr.Text ?? "").Contains("not a URL"), "dev tab: a URL in the folder box shows the error under it");
        folder.Text = "";
        Dispatcher.UIThread.RunJobs();
        check(vm.EngineOverridePath == "", "dev tab: the rejected URL was not kept");
        host.Close();
    }
}
