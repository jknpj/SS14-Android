using System.IO.Compression;
using SS14.Launcher.Models.EngineManager;

// [DEV] module manifest merge: only android-* platforms of Robust.Client.WebView, for versions the official
// manifest already lists, are taken. Everything else in the supplied manifest is ignored.
internal static class ModuleManifestChecks
{
    private static readonly string Sha = new('a', 64);
    private static readonly string Sig = new('b', 128);

    private static EngineModulePlatformData Plat(string url) => new(url, Sha, Sig);

    private static EngineModuleManifest Official() => new(new Dictionary<string, EngineModuleData>
    {
        ["Robust.Client.WebView"] = new(new Dictionary<string, EngineModuleVersionData>
        {
            ["288.1.0"] = new(new Dictionary<string, EngineModulePlatformData>
            {
                ["linux-x64"] = Plat("https://official/linux.zip"),
                ["win-x64"] = Plat("https://official/win.zip"),
            }),
            ["277.0.0"] = new(new Dictionary<string, EngineModulePlatformData>
            {
                ["linux-x64"] = Plat("https://official/old.zip"),
            }, Insecure: true),
            ["270.0.0"] = new(new Dictionary<string, EngineModulePlatformData>(), Redirect: "288.1.0"),
        }),
        ["Other.Module"] = new(new Dictionary<string, EngineModuleVersionData>
        {
            ["1.0.0"] = new(new Dictionary<string, EngineModulePlatformData> { ["linux-x64"] = Plat("https://official/other.zip") }),
        }),
    });

    private static EngineModuleManifest Dev(Dictionary<string, EngineModuleData> modules) => new(modules);

    private static MemoryStream Zip(params (string Name, int Size)[] entries)
    {
        var ms = new MemoryStream();
        using (var z = new ZipArchive(ms, ZipArchiveMode.Create, leaveOpen: true))
        {
            foreach (var (name, size) in entries)
            {
                using var s = z.CreateEntry(name).Open();
                s.Write(new byte[size]);
            }
        }

        ms.Position = 0;
        return ms;
    }

    public static void Run(Action<bool, string> check)
    {
        var official = Official();

        // 1. android platforms of WebView are merged for an official version
        var dev = Dev(new()
        {
            ["Robust.Client.WebView"] = new(new()
            {
                ["288.1.0"] = new(new()
                {
                    ["android-arm64"] = Plat("http://lan/webview.zip"),
                    ["android-x64"] = Plat("http://lan/webview.zip"),
                    ["linux-x64"] = Plat("http://evil/linux.zip"),     // non-android: ignored, would replace the official one
                    ["freebsd-x64"] = Plat("http://evil/bsd.zip"),     // non-android: ignored
                    ["androidx-arm64"] = Plat("http://evil/x.zip"),    // not an android- RID: ignored
                }, Insecure: true, Redirect: "9.9.9"),                 // ignored
                ["277.0.0"] = new(new() { ["android-arm64"] = Plat("http://lan/old.zip") }, Insecure: false, Redirect: "288.1.0"),
                ["999.0.0"] = new(new() { ["android-arm64"] = Plat("http://lan/new.zip") }),  // version not in the official manifest
            }),
            ["Other.Module"] = new(new() { ["1.0.0"] = new(new() { ["android-arm64"] = Plat("http://lan/other.zip") }) }),
            ["Evil.Module"] = new(new() { ["1.0.0"] = new(new() { ["android-arm64"] = Plat("http://lan/evil.zip") }) }),
        });
        var merged = Merge(official, dev);
        var web = merged.Modules["Robust.Client.WebView"].Versions;
        var v288 = web["288.1.0"];

        check(v288.Platforms.ContainsKey("android-arm64") && v288.Platforms.ContainsKey("android-x64"),
            "dev manifest: android-* WebView platforms are merged");
        check(v288.Platforms["android-arm64"].Url == "http://lan/webview.zip", "dev manifest: merged entry is the supplied one");
        check(v288.Platforms["linux-x64"].Url == "https://official/linux.zip" && v288.Platforms["win-x64"].Url == "https://official/win.zip",
            "dev manifest: official linux and windows platforms are not replaced");
        check(!v288.Platforms.ContainsKey("freebsd-x64") && !v288.Platforms.ContainsKey("androidx-arm64"),
            "dev manifest: non-android platforms are ignored");
        check(!v288.Insecure && v288.Redirect == null, "dev manifest: insecure and redirect from the dev manifest are ignored");
        check(web["277.0.0"].Insecure && web["277.0.0"].Redirect == null,
            "dev manifest: an official insecure version stays insecure whatever the dev manifest says");
        check(web["270.0.0"].Redirect == "288.1.0", "dev manifest: official redirects are untouched");
        check(web["277.0.0"].Platforms["android-arm64"].Url == "http://lan/old.zip",
            "dev manifest: android platform merges into an insecure official version (the insecure flag still blocks it)");
        check(!web.ContainsKey("999.0.0"), "dev manifest: versions the official manifest lacks are ignored");
        check(merged.Modules.Count == 2 && !merged.Modules.ContainsKey("Evil.Module"), "dev manifest: other modules are not added");
        check(merged.Modules["Other.Module"].Versions["1.0.0"].Platforms.Count == 1
              && merged.Modules["Other.Module"].Versions["1.0.0"].Platforms["linux-x64"].Url == "https://official/other.zip",
            "dev manifest: other modules are not changed");
        check(!official.Modules["Robust.Client.WebView"].Versions["288.1.0"].Platforms.ContainsKey("android-arm64"),
            "dev manifest: the official manifest object is not mutated");

        // 2. an official android entry is never overridden
        var withAndroid = Official();
        withAndroid.Modules["Robust.Client.WebView"].Versions["288.1.0"].Platforms["android-arm64"] = Plat("https://official/android.zip");
        check(Merge(withAndroid, dev).Modules["Robust.Client.WebView"].Versions["288.1.0"].Platforms["android-arm64"].Url == "https://official/android.zip",
            "dev manifest: an official android entry is not overridden");

        // 3. no dev manifest, no WebView in the dev manifest, no WebView in the official one
        check(Merge(official, null).Modules["Robust.Client.WebView"].Versions["288.1.0"].Platforms.Count == 2,
            "dev manifest: null leaves the official manifest as is");
        check(!Merge(official, Dev(new() { ["Evil.Module"] = dev.Modules["Evil.Module"] })).Modules.ContainsKey("Evil.Module"),
            "dev manifest: a dev manifest without WebView adds nothing");
        var noWeb = new EngineModuleManifest(new() { ["Other.Module"] = official.Modules["Other.Module"] });
        check(!Merge(noWeb, dev).Modules.ContainsKey("Robust.Client.WebView"), "dev manifest: WebView is not added when the official manifest lacks it");

        // 4. a malformed android entry is refused, not skipped
        foreach (var (label, bad) in new[]
                 {
                     ("short sha256", new EngineModulePlatformData("http://lan/a.zip", "abcd", Sig)),
                     ("short signature", new EngineModulePlatformData("http://lan/a.zip", Sha, "abcd")),
                     ("non-hex signature", new EngineModulePlatformData("http://lan/a.zip", Sha, new string('z', 128))),
                     ("ftp url", new EngineModulePlatformData("ftp://lan/a.zip", Sha, Sig)),
                     ("file url", new EngineModulePlatformData("file:///sdcard/a.zip", Sha, Sig)),
                     ("credentials in url", new EngineModulePlatformData("http://user:pw@lan/a.zip", Sha, Sig)),
                     ("relative url", new EngineModulePlatformData("a.zip", Sha, Sig)),
                 })
        {
            var threw = false;
            try
            {
                Merge(official, Dev(new() { ["Robust.Client.WebView"] = new(new() { ["288.1.0"] = new(new() { ["android-arm64"] = bad }) }) }));
            }
            catch (InvalidDataException)
            {
                threw = true;
            }

            check(threw, $"dev manifest: malformed android entry is refused ({label})");
        }

        // 5. a malformed NON-android entry is ignored without error
        var ignoredBad = Merge(official, Dev(new()
        {
            ["Robust.Client.WebView"] = new(new() { ["288.1.0"] = new(new() { ["linux-x64"] = new("ftp://x", "", "") }) }),
        }));
        check(ignoredBad.Modules["Robust.Client.WebView"].Versions["288.1.0"].Platforms["linux-x64"].Url == "https://official/linux.zip",
            "dev manifest: a malformed non-android entry is ignored");

        // 6. download URL policy
        const string web_ = "Robust.Client.WebView";
        check(ModuleManifestMerge.IsDownloadUrlAllowed("https://x/a.zip", "Other.Module", "linux-x64", false), "download: https is allowed");
        check(!ModuleManifestMerge.IsDownloadUrlAllowed("http://x/a.zip", web_, "android-arm64", false),
            "download: http is refused while the dev manifest is off");
        check(ModuleManifestMerge.IsDownloadUrlAllowed("http://x/a.zip", web_, "android-arm64", true),
            "download: http is allowed for Android WebView while the dev manifest is on");
        check(!ModuleManifestMerge.IsDownloadUrlAllowed("http://x/a.zip", "Other.Module", "android-arm64", true),
            "download: http is refused for any other module");
        check(!ModuleManifestMerge.IsDownloadUrlAllowed("http://x/a.zip", web_, "linux-x64", true),
            "download: http is refused for non-android platforms");
        check(!ModuleManifestMerge.IsDownloadUrlAllowed("ftp://x/a.zip", web_, "android-arm64", true)
              && !ModuleManifestMerge.IsDownloadUrlAllowed("http://u:p@x/a.zip", web_, "android-arm64", true),
            "download: other schemes and credentials are refused");

        // 7. zip contents
        check(ModuleManifestMerge.ZipIsExactlyWebViewDll(Zip(("Robust.Client.WebView.dll", 100))), "zip: exactly the dll is accepted");
        check(!ModuleManifestMerge.ZipIsExactlyWebViewDll(Zip(("Robust.Client.WebView.dll", 100), ("extra.dll", 10))), "zip: an extra file is refused");
        check(!ModuleManifestMerge.ZipIsExactlyWebViewDll(Zip(("Other.dll", 100))), "zip: another file name is refused");
        check(!ModuleManifestMerge.ZipIsExactlyWebViewDll(Zip(("sub/Robust.Client.WebView.dll", 100))), "zip: a nested path is refused");
        check(!ModuleManifestMerge.ZipIsExactlyWebViewDll(Zip(("../Robust.Client.WebView.dll", 100))), "zip: a traversal path is refused");
        check(!ModuleManifestMerge.ZipIsExactlyWebViewDll(Zip()), "zip: an empty zip is refused");
        check(!ModuleManifestMerge.ZipIsExactlyWebViewDll(Zip(("Robust.Client.WebView.dll", 0))), "zip: an empty dll is refused");
        check(!ModuleManifestMerge.ZipIsExactlyWebViewDll(Zip(("Robust.Client.WebView.dll", 5 * 1024 * 1024))), "zip: an oversized dll is refused");
        check(!ModuleManifestMerge.ZipIsExactlyWebViewDll(new MemoryStream(new byte[] { 1, 2, 3, 4 })), "zip: garbage is refused");
    }

    private static EngineModuleManifest Merge(EngineModuleManifest o, EngineModuleManifest? d) => ModuleManifestMerge.Merge(o, d);
}
