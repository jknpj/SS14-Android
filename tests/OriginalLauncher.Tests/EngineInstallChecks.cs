using System.Net;
using System.Security.Cryptography;
using System.Text.Json;
using System.Text;
using NSec.Cryptography;
using Splat;
using SS14.Launcher;
using SS14.Launcher.Models;
using SS14.Launcher.Models.EngineManager;
using SS14.Launcher.Utility;

internal static class EngineInstallChecks
{
    private static HttpResponseMessage OfficialJson(object manifest) => new(HttpStatusCode.OK)
        { Content = new StringContent(JsonSerializer.Serialize(manifest), Encoding.UTF8, "application/json") };

    public static async Task Run(IEngineManager manager, Action<bool, string> check)
    {
        using var key = Key.Create(SignatureAlgorithm.Ed25519);
        // Android engine packages bind themselves to their version (EngineZipBinding), so fixtures are real packages.
        var payload = EngineZips.Valid("0.0.1001", "signed engine fixture");
        var signature = Convert.ToHexString(SignatureAlgorithm.Ed25519.Sign(key, payload));
        Directory.CreateDirectory(Path.GetDirectoryName(LauncherPaths.PathPublicKey)!);
        await File.WriteAllBytesAsync(LauncherPaths.PathPublicKey, key.PublicKey.Export(KeyBlobFormat.PkixPublicKeyText));
        var hash = Convert.ToHexString(SHA256.HashData(payload));
        var rid = System.Runtime.InteropServices.RuntimeInformation.RuntimeIdentifier;
        object Version(string digest, string sig) => new { insecure = false,
            platforms = new Dictionary<string, object> { [rid] = new { url = "memory://engine", sha256 = digest, sig } } };
        var manifest = JsonSerializer.SerializeToUtf8Bytes(new Dictionary<string, object>
        {
            ["0.0.1001"] = Version(hash, signature),
            ["0.0.1002"] = Version(new string('0', 64), signature),
            ["0.0.1003"] = Version(hash, new string('0', 128)),
            ["obsolete-alias"] = new { insecure = true, redirect = "0.0.1001", platforms = new { } },
            ["revoked-target"] = new { insecure = true, platforms = new { } },
            ["unsafe-alias"] = new { insecure = true, redirect = "revoked-target", platforms = new { } },
            ["loop-a"] = new { redirect = "loop-b", platforms = new { } },
            ["loop-b"] = new { redirect = "loop-a", platforms = new { } },
            ["missing-target"] = new { redirect = "not-published", platforms = new { } },
            ["wrong-platform"] = new { insecure = false, platforms = new Dictionary<string, object>
                { [rid == "win-x64" ? "osx-arm64" : "win-x64"] = new { url = "memory://desktop", sha256 = hash, sig = signature } } }
        });
        var downloads = 0;
        var manifestRequests = 0;
        // The official revocation manifest comes through the production HTTP path (UrlFallbackSet); scripted here.
        OfflineHandler.Override = (_, _) => Task.FromResult(OfficialJson(new Dictionary<string, object>()));
        LauncherMobile.OpenEngineManifest = _ => { manifestRequests++; return Task.FromResult<Stream>(new MemoryStream(manifest)); };
        LauncherMobile.OpenEnginePayload = (_, _) =>
        {
            downloads++;
            return Task.FromResult<Stream>(new MemoryStream(payload));
        };
        var first = await manager.DownloadEngineIfNecessary("0.0.1001");
        check(first.Changed && File.Exists(manager.GetEnginePath("0.0.1001")), "signed engine installed atomically");
        var second = await manager.DownloadEngineIfNecessary("0.0.1001");
        check(!second.Changed && downloads == 1, "installed engine reused without downloading again");
        check(manifestRequests == 2, "each connection refreshes the catalog while reusing unchanged engine bytes");
        var redirected = await manager.DownloadEngineIfNecessary("obsolete-alias");
        check(redirected.Version == "0.0.1001" && !redirected.Changed && downloads == 1,
            "official redirect from a revoked old binary uses the signed safe target");
        var unsafeRedirectRejected = false;
        try { await manager.DownloadEngineIfNecessary("unsafe-alias"); }
        catch (UpdateException) { unsafeRedirectRejected = true; }
        check(unsafeRedirectRejected && downloads == 1, "redirect cannot make a revoked target executable");
        foreach (var version in new[] { "0.0.1002", "0.0.1003" })
        {
            var rejected = false;
            try { await manager.DownloadEngineIfNecessary(version); }
            catch (CryptographicException) { rejected = true; }
            check(rejected && !File.Exists(Path.Combine(LauncherPaths.DirEngineInstallations, version + ".zip")),
                "invalid hash/signature rejected before engine installation: " + version);
        }
        check(!Directory.EnumerateFiles(LauncherPaths.DirEngineInstallations, "*.tmp").Any(),
            "failed download left no temporary package");
        var loopRejected = false;
        try { await manager.DownloadEngineIfNecessary("loop-a"); }
        catch (InvalidDataException) { loopRejected = true; }
        check(loopRejected, "redirect cycle rejected");
        foreach (var unavailable in new[] { "294.0.0", "missing-target", "wrong-platform" })
        {
            var previousDownloads = downloads;
            AndroidEngineUnavailableException? failure = null;
            try { await manager.DownloadEngineIfNecessary(unavailable); }
            catch (AndroidEngineUnavailableException e) { failure = e; }
            check(failure?.Version == unavailable && downloads == previousDownloads,
                "missing Android engine reports requested version without downloading desktop code: " + unavailable);
        }
        // D1: a validly signed package that doesn't say it is this engine is never installed.
        var savedManifest = LauncherMobile.OpenEngineManifest;
        var savedPayload = LauncherMobile.OpenEnginePayload;
        var bound = new Dictionary<string, byte[]>
        {
            ["0.0.1010"] = EngineZips.Valid("0.0.1999", "a signed engine of another version"),
            ["0.0.1011"] = EngineZips.ModuleLike(),
            ["0.0.1012"] = EngineZips.Valid("0.0.1012", "no client dll", clientDll: false),
            ["0.0.1013"] = EngineZips.Valid("0.0.1013", "bound engine"),
        };
        object Signed(byte[] bytes) => Version(Convert.ToHexString(SHA256.HashData(bytes)),
            Convert.ToHexString(SignatureAlgorithm.Ed25519.Sign(key, bytes)));
        var requested = "";
        LauncherMobile.OpenEngineManifest = _ => Task.FromResult<Stream>(new MemoryStream(
            JsonSerializer.SerializeToUtf8Bytes(bound.ToDictionary(kv => kv.Key, kv => Signed(kv.Value)))));
        LauncherMobile.OpenEnginePayload = (_, _) => Task.FromResult<Stream>(new MemoryStream(bound[requested]));
        foreach (var wrong in new[] { "0.0.1010", "0.0.1011", "0.0.1012" })
        {
            requested = wrong;
            UpdateException? bindingFailure = null;
            try { await manager.DownloadEngineIfNecessary(wrong); }
            catch (UpdateException e) { bindingFailure = e; }
            check(bindingFailure != null && bindingFailure.Message.Contains(wrong)
                  && !File.Exists(Path.Combine(LauncherPaths.DirEngineInstallations, wrong + ".zip"))
                  && !Directory.EnumerateFiles(LauncherPaths.DirEngineInstallations, "*.tmp").Any(),
                "signed package that is not this engine is refused and nothing is installed: " + wrong);
        }

        requested = "0.0.1013";
        var boundInstall = await manager.DownloadEngineIfNecessary("0.0.1013");
        check(boundInstall.Changed && File.ReadAllBytes(manager.GetEnginePath("0.0.1013")).SequenceEqual(bound["0.0.1013"]),
            "a package that names its own version installs");
        var boundSignature = manager.GetEngineSignature("0.0.1013");
        // The same version name, now served with another engine's validly signed package: the working one stays.
        var swapped = EngineZips.Valid("0.0.1999", "swapped");
        LauncherMobile.OpenEngineManifest = _ => Task.FromResult<Stream>(new MemoryStream(JsonSerializer.SerializeToUtf8Bytes(
            new Dictionary<string, object> { ["0.0.1013"] = Signed(swapped) })));
        LauncherMobile.OpenEnginePayload = (_, _) => Task.FromResult<Stream>(new MemoryStream(swapped));
        var swapRefused = false;
        try { await manager.DownloadEngineIfNecessary("0.0.1013"); } catch (UpdateException) { swapRefused = true; }
        check(swapRefused && File.ReadAllBytes(manager.GetEnginePath("0.0.1013")).SequenceEqual(bound["0.0.1013"])
              && manager.GetEngineSignature("0.0.1013") == boundSignature,
            "another engine's signed package cannot replace an installed engine");
        LauncherMobile.OpenEngineManifest = savedManifest;
        LauncherMobile.OpenEnginePayload = savedPayload;

        var enginePath = manager.GetEnginePath("0.0.1001");
        var previous = Environment.GetEnvironmentVariable("SS14_DISABLE_SIGNING");
        try
        {
            Environment.SetEnvironmentVariable("SS14_DISABLE_SIGNING", "true");
            var result = SS14.Loader.MobileLoader.Run([enginePath, new string('0', 128), LauncherPaths.PathPublicKey],
                Path.GetDirectoryName(enginePath)!, (_, _) => { });
            check(result == 2, "Android loader enforces signatures even if desktop debug bypass is set");
        }
        finally { Environment.SetEnvironmentVariable("SS14_DISABLE_SIGNING", previous); }
        await File.WriteAllBytesAsync(enginePath, "damaged cached engine"u8.ToArray());
        var beforeRepair = downloads;
        var cacheRepair = await manager.DownloadEngineIfNecessary("0.0.1001");
        check(cacheRepair.Changed && downloads == beforeRepair + 1 && File.ReadAllBytes(enginePath).SequenceEqual(payload),
            "corrupt cached engine is verified and repaired before connection");
        var updatedPayload = EngineZips.Valid("0.0.1001", "signed Android platform repair");
        var updatedSignature = Convert.ToHexString(SignatureAlgorithm.Ed25519.Sign(key, updatedPayload));
        var updatedHash = Convert.ToHexString(SHA256.HashData(updatedPayload));
        byte[] UpdatedManifest(string digest) => JsonSerializer.SerializeToUtf8Bytes(new Dictionary<string, object>
        { ["0.0.1001"] = Version(digest, updatedSignature) });
        LauncherMobile.OpenEngineManifest = _ => Task.FromResult<Stream>(new MemoryStream(UpdatedManifest(updatedHash)));
        LauncherMobile.OpenEnginePayload = (_, _) => Task.FromResult<Stream>(new MemoryStream(updatedPayload));
        var repairedManager = manager;
        var repaired = await repairedManager.DownloadEngineIfNecessary("0.0.1001");
        check(repaired.Changed && File.ReadAllBytes(enginePath).SequenceEqual(updatedPayload) &&
              repairedManager.GetEngineSignature("0.0.1001") == updatedSignature,
            "signed platform repair replaces the same upstream engine version");
        var nextPayload = EngineZips.Valid("0.0.1001", "next signed Android platform repair");
        var nextSignature = Convert.ToHexString(SignatureAlgorithm.Ed25519.Sign(key, nextPayload));
        var nextHash = Convert.ToHexString(SHA256.HashData(nextPayload));
        var nextManifest = JsonSerializer.SerializeToUtf8Bytes(new Dictionary<string, object>
        { ["0.0.1001"] = Version(nextHash, nextSignature) });
        // Advertise a new signed revision, but return the wrong download bytes.
        LauncherMobile.OpenEngineManifest = _ => Task.FromResult<Stream>(new MemoryStream(nextManifest));
        var repairRejected = false;
        try { await repairedManager.DownloadEngineIfNecessary("0.0.1001"); }
        catch (CryptographicException) { repairRejected = true; }
        check(repairRejected && File.ReadAllBytes(enginePath).SequenceEqual(updatedPayload) &&
              repairedManager.GetEngineSignature("0.0.1001") == updatedSignature,
            "corrupt platform repair preserves the working engine and stored signature");
        LauncherMobile.OpenEngineManifest = _ => Task.FromResult<Stream>(new MemoryStream(JsonSerializer.SerializeToUtf8Bytes(
            new Dictionary<string, object> { ["0.0.1001"] = new { insecure = true, platforms = new { } } })));
        var revocationRejected = false;
        try { await manager.DownloadEngineIfNecessary("0.0.1001"); } catch (UpdateException) { revocationRejected = true; }
        check(revocationRejected && File.ReadAllBytes(enginePath).SequenceEqual(updatedPayload),
            "new revocation blocks an installed engine in the same launcher session");
        LauncherMobile.OpenEngineManifest = _ => Task.FromResult<Stream>(new MemoryStream("{}"u8.ToArray()));
        var removedRejected = false;
        try { await manager.DownloadEngineIfNecessary("0.0.1001"); } catch (AndroidEngineUnavailableException) { removedRejected = true; }
        check(removedRejected, "removed catalog version cannot bypass the fresh check through installed cache");
        // Official revocation policy (fail closed), driven through the real fetch path: UrlFallbackSet ->
        // HappyEyeballsHttp -> HttpClient -> scripted handler.
        LauncherMobile.OpenEngineManifest = _ => Task.FromResult<Stream>(new MemoryStream(UpdatedManifest(updatedHash)));
        LauncherMobile.OpenEnginePayload = (_, _) => Task.FromResult<Stream>(new MemoryStream(updatedPayload));
        var cachePath = EngineManagerDynamic.OfficialManifestCachePath;
        object Official(string version, bool insecure, string? redirect = null) => new Dictionary<string, object>
            { [version] = new { insecure, redirect, platforms = new { } } };
        void ClearCache() { if (File.Exists(cachePath)) File.Delete(cachePath); }
        void WriteCache(TimeSpan age, object manifest) =>
            File.WriteAllText(cachePath, JsonSerializer.Serialize(new { fetchedAt = DateTimeOffset.UtcNow - age, manifest }));
        void Scripted(Func<Task<HttpResponseMessage>> response) => OfflineHandler.Override = (_, _) => response();
        void Down() => Scripted(() => Task.FromResult(new HttpResponseMessage(HttpStatusCode.ServiceUnavailable)));
        async Task<string> Attempt()
        {
            try { return (await new EngineManagerDynamic().DownloadEngineIfNecessary("0.0.1001")).Version; }
            catch (UpdateException e) { return "UpdateException: " + e.Message; }
        }
        var contacted = 0;

        ClearCache();
        Scripted(() => { contacted++; return Task.FromResult(OfficialJson(Official("0.0.1001", true))); });
        var firstAttempt = await Attempt();
        check(contacted > 0 && firstAttempt.Contains("revoked") && File.Exists(cachePath),
            "official fetch ok + insecure: engine refused through the real fetch path, copy saved");

        ClearCache();
        Scripted(() => Task.FromResult(OfficialJson(Official("0.0.1001", false))));
        check(await Attempt() == "0.0.1001" && File.Exists(cachePath) &&
              JsonDocument.Parse(File.ReadAllText(cachePath)).RootElement.TryGetProperty("fetchedAt", out _),
            "official fetch ok + not insecure: engine allowed, last good copy saved with its fetch time");

        WriteCache(TimeSpan.FromDays(1), Official("0.0.1001", true));
        Down();
        check((await Attempt()).Contains("revoked"), "fetch fails + fresh saved copy marking it insecure: refused");

        WriteCache(TimeSpan.FromDays(3), Official("0.0.1001", false));
        Down();
        check(await Attempt() == "0.0.1001", "fetch fails + fresh saved copy, not insecure: allowed");

        WriteCache(TimeSpan.FromDays(8), Official("0.0.1001", false));
        Down();
        var stale = await Attempt();
        check(stale.StartsWith("UpdateException") && stale.Contains("verify the engine against the official revocation list"),
            "fetch fails + stale saved copy (8 days): refused with a clear message");

        ClearCache();
        Down();
        check((await Attempt()).Contains(EngineManagerDynamic.RevocationUnverifiableMessage),
            "fetch fails + no saved copy: refused with a clear message");

        ClearCache();
        Scripted(() => throw new AggregateException(new HttpRequestException("all hosts failed")));
        check((await Attempt()).Contains("revocation list"), "AggregateException is treated as a fetch failure (no copy: refused)");
        WriteCache(TimeSpan.FromHours(1), Official("0.0.1001", false));
        check(await Attempt() == "0.0.1001", "AggregateException + fresh saved copy: allowed");

        ClearCache();
        Scripted(() => Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK)
            { Content = new StringContent("null", Encoding.UTF8, "application/json") }));
        check((await Attempt()).Contains("revocation list"), "null body is a fetch failure (no copy: refused)");
        Scripted(() => Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK)
            { Content = new StringContent("not json", Encoding.UTF8, "application/json") }));
        check((await Attempt()).Contains("revocation list"), "malformed body is a fetch failure (no copy: refused)");
        WriteCache(TimeSpan.FromHours(1), Official("0.0.1001", true));
        check((await Attempt()).Contains("revoked"), "null/bad body + fresh copy marking it insecure: refused");

        ClearCache();
        var previousTimeout = EngineManagerDynamic.OfficialFetchTimeout;
        EngineManagerDynamic.OfficialFetchTimeout = TimeSpan.FromMilliseconds(300);
        OfflineHandler.Override = async (_, token) => { await Task.Delay(Timeout.Infinite, token); return new HttpResponseMessage(); };
        check((await Attempt()).Contains("revocation list"), "timeout is a fetch failure (no copy: refused)");
        EngineManagerDynamic.OfficialFetchTimeout = previousTimeout;

        ClearCache();
        Scripted(() => Task.FromResult(OfficialJson(new Dictionary<string, object>
        {
            ["0.0.1001"] = new { insecure = false, redirect = "0.0.9999", platforms = new { } },
            ["0.0.9999"] = new { insecure = true, platforms = new { } }
        })));
        check((await Attempt()).Contains("0.0.9999") && (await Attempt()).Contains("revoked"),
            "official redirect to an insecure target: refused");

        ClearCache();
        OfflineHandler.Override = (_, _) => Task.FromResult(OfficialJson(new Dictionary<string, object>()));
        var cfg = Locator.Current.GetRequiredService<SS14.Launcher.Models.Data.DataManager>();
        cfg.SetCVar(SS14.Launcher.Models.Data.CVars.AndroidEnginePatching, true);
        var originalPayload = "authentic original desktop engine fixture"u8.ToArray();
        var originalHash = Convert.ToHexString(SHA256.HashData(originalPayload));
        var originalSignature = Convert.ToHexString(SignatureAlgorithm.Ed25519.Sign(key, originalPayload));
        var patchedPayload = EngineZips.Valid("0.0.1004", "authentic Android port fixture");
        var patchedHash = Convert.ToHexString(SHA256.HashData(patchedPayload));
        var patchedSignature = Convert.ToHexString(SignatureAlgorithm.Ed25519.Sign(key, patchedPayload));
        foreach (var (patchVersion, badSource, badDelta) in new[] {
                     ("0.0.1004", false, false), ("0.0.1005", true, false), ("0.0.1006", false, true) })
        {
            using var deltaOutput = new MemoryStream();
            using (var writer = new BinaryWriter(deltaOutput, Encoding.UTF8, true))
            {
                var header = JsonSerializer.SerializeToUtf8Bytes(new { format = 1, version = patchVersion,
                    sourceSha256 = originalHash, targetSha256 = patchedHash, targetLength = patchedPayload.Length });
                writer.Write("SS14DP01"u8);
                writer.Write(header.Length);
                writer.Write(header);
                writer.Write((byte)1);
                writer.Write((long)patchedPayload.Length);
                writer.Write(patchedPayload);
                writer.Write((byte)255);
            }
            var deltaBytes = deltaOutput.ToArray();
            var deltaHash = Convert.ToHexString(SHA256.HashData(deltaBytes));
            var deltaSignature = Convert.ToHexString(SignatureAlgorithm.Ed25519.Sign(key, deltaBytes));
            var patchInfo = new EnginePatchInfo("https://fixture/original", originalHash,
                badSource ? new string('0', 128) : originalSignature, "https://fixture/delta", deltaHash,
                badDelta ? new string('0', 128) : deltaSignature);
            var patchedManifest = JsonSerializer.SerializeToUtf8Bytes(new Dictionary<string, object> {
                [patchVersion] = new { insecure = false, platforms = new Dictionary<string, object> {
                    [rid] = new { url = "https://fixture/full", sha256 = patchedHash, sig = patchedSignature, patch = patchInfo } } } });
            LauncherMobile.OpenEngineManifest = _ => Task.FromResult<Stream>(new MemoryStream(patchedManifest));
            LauncherMobile.OpenEnginePayload = (url, _) => Task.FromResult<Stream>(new MemoryStream(url switch {
                "https://fixture/original" => originalPayload,
                "https://fixture/delta" => deltaBytes,
                _ => throw new Exception("Experimental patch unexpectedly downloaded the full Android package.") }));
            var patchManager = new EngineManagerDynamic();
            var rejected = false;
            try { await patchManager.DownloadEngineIfNecessary(patchVersion); }
            catch (CryptographicException) { rejected = true; }
            if (badSource || badDelta)
                check(rejected && !File.Exists(Path.Combine(LauncherPaths.DirEngineInstallations, patchVersion + ".zip")),
                    "patch installer rejects unauthenticated " + (badSource ? "original engine" : "Android patch"));
            else
                check(!rejected && File.ReadAllBytes(patchManager.GetEnginePath(patchVersion)).SequenceEqual(patchedPayload) &&
                      patchManager.GetEngineSignature(patchVersion) == patchedSignature,
                    "original signed engine + signed patch installs exact signed Android engine");
        }
        cfg.SetCVar(SS14.Launcher.Models.Data.CVars.AndroidEnginePatching, false);
        check(!Directory.EnumerateFiles(LauncherPaths.DirEngineInstallations, "*.tmp").Any(),
            "failed experimental patches leave no temporary engine installation");
        LauncherMobile.OpenEngineManifest = null;
        LauncherMobile.OpenEnginePayload = null;
        OfflineHandler.Override = null;
    }
}
