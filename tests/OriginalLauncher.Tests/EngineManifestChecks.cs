using System.Text.Json;
using SS14.Launcher.Models.EngineManager;
using Man = System.Collections.Generic.Dictionary<string, SS14.Launcher.Models.EngineManager.EngineManagerDynamic.VersionInfo?>;

// [DEV] engine manifest: only the android-* platforms of engine 299.2.2, and only if the catalogue already resolves
// to it. Insecure/redirect/patch from the supplied manifest, every other version and every other platform are ignored.
internal static class EngineManifestChecks
{
    private static readonly string Sha = new('a', 64);
    private static readonly string Sig = new('b', 128);
    private const string V = EngineManifestMerge.OverridableVersion;

    private static EngineManagerDynamic.BuildInfo B(string url, string? sha = null, string? sig = null, bool patch = false) => new()
    {
        Url = url,
        Sha256 = sha ?? Sha,
        Signature = sig ?? Sig,
        Patch = patch ? new EnginePatchInfo("https://s", Sha, Sig, "https://p", Sha, Sig) : null,
    };

    private static EngineManagerDynamic.VersionInfo Catalogue(bool insecure = false, string? redirect = null) =>
        new(insecure, redirect, new Dictionary<string, EngineManagerDynamic.BuildInfo>
        {
            ["android-arm64"] = B("https://cat/arm64.zip"),
            ["linux-x64"] = B("https://cat/linux.zip"),
            ["win-x64"] = B("https://cat/win.zip"),
        });

    private static Dictionary<string, EngineManagerDynamic.VersionInfo?> Dev(
        Dictionary<string, EngineManagerDynamic.BuildInfo> platforms, bool insecure = true, string? redirect = "9.9.9") =>
        new() { [V] = new(insecure, redirect, platforms) };

    private static bool Refused(Func<EngineManagerDynamic.VersionInfo> act)
    {
        try { act(); return false; }
        catch (InvalidDataException) { return true; }
    }

    public static void Run(Action<bool, string> check)
    {
        var cat = Catalogue();

        // 1. android-* entries for 299.2.2 replace/add; everything else of the catalogue and all flags stay
        var dev = Dev(new()
        {
            ["android-arm64"] = B("http://lan/arm64.zip", patch: true),
            ["android-x64"] = B("http://lan/x64.zip"),
            ["linux-x64"] = B("http://evil/linux.zip"),
            ["freebsd-x64"] = B("http://evil/bsd.zip"),
            ["androidx-arm64"] = B("http://evil/x.zip"),
        });
        var m = EngineManifestMerge.Merge(V, cat, dev);
        check(m.Platforms["android-arm64"].Url == "http://lan/arm64.zip" && m.Platforms["android-x64"].Url == "http://lan/x64.zip",
            "engine dev manifest: android-* entries replace and add");
        check(m.Platforms["android-arm64"].FromDevManifest && m.Platforms["android-x64"].FromDevManifest,
            "engine dev manifest: taken entries are marked as dev entries");
        check(m.Platforms["android-arm64"].Patch == null, "engine dev manifest: the delta-patch field is dropped");
        check(m.Platforms["linux-x64"].Url == "https://cat/linux.zip" && m.Platforms["win-x64"].Url == "https://cat/win.zip"
              && !m.Platforms["linux-x64"].FromDevManifest, "engine dev manifest: non-android catalogue entries are not replaced");
        check(!m.Platforms.ContainsKey("freebsd-x64") && !m.Platforms.ContainsKey("androidx-arm64"),
            "engine dev manifest: non-android and look-alike RIDs are ignored");
        check(!m.Insecure && m.RedirectVersion == null, "engine dev manifest: insecure and redirect from the supplied manifest are ignored");
        check(cat.Platforms["android-arm64"].Url == "https://cat/arm64.zip" && !cat.Platforms["android-arm64"].FromDevManifest,
            "engine dev manifest: the catalogue object is not mutated");

        // 2. other versions are never touched, whatever the supplied manifest holds
        foreach (var other in new[] { "299.2.1", "299.3.0", "299.2.20", "1299.2.2", "299.2.2-x", "" })
        {
            check(ReferenceEquals(EngineManifestMerge.Merge(other, cat, dev), cat), $"engine dev manifest: version '{other}' is untouched");
        }

        // 3. a version the supplied manifest lists but the caller did not resolve to is not added
        check(ReferenceEquals(EngineManifestMerge.Merge("299.2.1", cat, new Man { ["299.2.1"] = Dev(new() { ["android-arm64"] = B("http://lan/x.zip") })[V] }), cat),
            "engine dev manifest: another version in the supplied manifest is ignored");

        // 4. a catalogue entry that is insecure or a redirect is never changed (no un-revoking)
        var insecure = Catalogue(insecure: true);
        var redirect = Catalogue(redirect: "299.3.0");
        check(ReferenceEquals(EngineManifestMerge.Merge(V, insecure, dev), insecure) && insecure.Insecure,
            "engine dev manifest: an insecure catalogue entry stays insecure and unchanged");
        check(ReferenceEquals(EngineManifestMerge.Merge(V, redirect, dev), redirect) && redirect.RedirectVersion == "299.3.0",
            "engine dev manifest: a redirecting catalogue entry stays unchanged");
        check(Catalogue().Insecure == false && EngineManifestMerge.Merge(V, Catalogue(), Dev(new() { ["android-arm64"] = B("http://lan/a.zip") }, insecure: false, redirect: null)).Insecure == false,
            "engine dev manifest: flags stay the catalogue's");

        // 5. missing or empty supplied manifest is loud
        check(Refused(() => EngineManifestMerge.Merge(V, cat, null)), "engine dev manifest: null is refused");
        check(Refused(() => EngineManifestMerge.Merge(V, cat, new Man())),
            "engine dev manifest: no entry for the version is refused");
        check(Refused(() => EngineManifestMerge.Merge(V, cat, new Man { [V] = null })), "engine dev manifest: a null entry is refused");
        check(Refused(() => EngineManifestMerge.Merge(V, cat, Dev(new() { ["linux-x64"] = B("http://lan/linux.zip") }))),
            "engine dev manifest: an entry with no android-* platform is refused (not silently the catalogue build)");

        // 6. malformed android entries are refused, not skipped
        foreach (var (label, bad) in new (string, EngineManagerDynamic.BuildInfo?)[]
                 {
                     ("short sha256", B("http://lan/a.zip", sha: "abcd")),
                     ("short signature", B("http://lan/a.zip", sig: "abcd")),
                     ("non-hex sha256", B("http://lan/a.zip", sha: new string('z', 64))),
                     ("non-hex signature", B("http://lan/a.zip", sig: new string('z', 128))),
                     ("null hash", new EngineManagerDynamic.BuildInfo { Url = "http://lan/a.zip", Sha256 = null!, Signature = Sig }),
                     ("ftp url", B("ftp://lan/a.zip")),
                     ("file url", B("file:///sdcard/a.zip")),
                     ("credentials in url", B("http://user:pw@lan/a.zip")),
                     ("relative url", B("a.zip")),
                     ("null url", B(null!)),
                     ("null entry", null),
                 })
        {
            var d = Dev(new() { ["android-arm64"] = bad! });
            check(Refused(() => EngineManifestMerge.Merge(V, cat, d)), $"engine dev manifest: malformed android entry is refused ({label})");
        }

        // 7. a malformed NON-android entry is ignored as long as one good android entry exists
        var mixed = EngineManifestMerge.Merge(V, cat, Dev(new()
        {
            ["android-arm64"] = B("http://lan/ok.zip"),
            ["linux-x64"] = B("ftp://x", sha: "", sig: ""),
        }));
        check(mixed.Platforms["linux-x64"].Url == "https://cat/linux.zip" && mixed.Platforms["android-arm64"].Url == "http://lan/ok.zip",
            "engine dev manifest: a malformed non-android entry is ignored");

        // 8. https entries are fine too (the transport choice is the downloader's; the signature is checked there)
        check(EngineManifestMerge.Merge(V, cat, Dev(new() { ["android-arm64"] = B("https://lan/a.zip") })).Platforms["android-arm64"].Url == "https://lan/a.zip",
            "engine dev manifest: https entries are accepted");

        // 9. JSON: the catalogue can never produce a dev-marked entry, and the delta-patch field parses but is dropped
        var json = "{\"" + V + "\":{\"insecure\":false,\"redirect\":null,\"platforms\":{\"android-arm64\":{\"url\":\"http://lan/a.zip\","
            + "\"sha256\":\"" + Sha + "\",\"sig\":\"" + Sig + "\",\"FromDevManifest\":true,\"fromDevManifest\":true}}}}";
        var parsed = JsonSerializer.Deserialize<Dictionary<string, EngineManagerDynamic.VersionInfo?>>(json, new JsonSerializerOptions(JsonSerializerDefaults.Web))!;
        check(!parsed[V]!.Platforms["android-arm64"].FromDevManifest, "engine dev manifest: JSON cannot set the dev marker");
        check(EngineManifestMerge.Merge(V, cat, parsed).Platforms["android-arm64"].FromDevManifest, "engine dev manifest: JSON entries merge");
        check(Refused(() => EngineManifestMerge.Merge(V, cat, JsonSerializer.Deserialize<Dictionary<string, EngineManagerDynamic.VersionInfo?>>(
            "{\"" + V + "\":{\"insecure\":false,\"platforms\":{\"android-arm64\":{\"url\":\"http://lan/a.zip\"}}}}",
            new JsonSerializerOptions(JsonSerializerDefaults.Web)))), "engine dev manifest: JSON entry missing hash and signature is refused");

        // 10. URL policy
        check(EngineManifestMerge.IsPlausibleUrl("http://192.0.2.2:8099/engines.json") && EngineManifestMerge.IsPlausibleUrl("https://x/e.json"),
            "url: http and https are plausible");
        check(!EngineManifestMerge.IsPlausibleUrl("ftp://x/e.json") && !EngineManifestMerge.IsPlausibleUrl("http://u:p@x/e.json")
              && !EngineManifestMerge.IsPlausibleUrl("file:///e.json") && !EngineManifestMerge.IsPlausibleUrl("e.json") && !EngineManifestMerge.IsPlausibleUrl(null),
            "url: other schemes, credentials, relative and null are refused");
        check(EngineManifestMerge.IsAndroidRid("android-arm64") && !EngineManifestMerge.IsAndroidRid("linux-x64") && !EngineManifestMerge.IsAndroidRid("Android-arm64"),
            "rid: only android-* (case-sensitive)");
    }
}
