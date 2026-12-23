using System.IO.Compression;
using System.Text;
using SS14.Launcher.Models.EngineManager;

/// <summary>Zip fixtures shaped like the Android engine packages (and like things that aren't).</summary>
internal static class EngineZips
{
    public static string Metadata(string version, string platform = "Android", string hostAbi = "1") =>
        "{\"version\":\"" + version + "\",\"upstream\":\"0000000\",\"runtime\":\"net10.0\",\"platform\":\"" + platform
        + "\",\"host_abi\":" + hostAbi + "}";

    public static byte[] Build(string? metadataJson, params (string Name, byte[] Data)[] files)
    {
        using var ms = new MemoryStream();
        using (var z = new ZipArchive(ms, ZipArchiveMode.Create, leaveOpen: true))
        {
            foreach (var (name, data) in files)
            {
                using var s = z.CreateEntry(name).Open();
                s.Write(data);
            }

            if (metadataJson != null)
            {
                using var s = z.CreateEntry(EngineZipBinding.MetadataEntry).Open();
                s.Write(Encoding.UTF8.GetBytes(metadataJson));
            }
        }

        return ms.ToArray();
    }

    public static byte[] Valid(string version, string note, bool clientDll = true) =>
        Build(Metadata(version),
            clientDll ? [(EngineZipBinding.ClientDll, Encoding.UTF8.GetBytes("MZ " + note)), ("Resources/a.txt", [1, 2, 3])]
                      : [("Resources/a.txt", Encoding.UTF8.GetBytes(note))]);

    /// <summary>A signed module zip: exactly one root entry, the WebView dll, and no engine metadata.</summary>
    public static byte[] ModuleLike() => Build(null, ("Robust.Client.WebView.dll", Encoding.UTF8.GetBytes("MZ module")));
}

// D1: a signed engine package must itself say it is the requested engine (version, platform, host ABI) and carry
// Robust.Client.dll, because one key signs engines and modules alike.
internal static class EngineZipBindingChecks
{
    private static bool Refused(byte[] zip, string version = "299.2.2")
    {
        try { EngineZipBinding.Verify(new MemoryStream(zip), version); return false; }
        catch (InvalidDataException) { return true; }
    }

    private static bool Accepted(byte[] zip, string version = "299.2.2")
    {
        try { EngineZipBinding.Verify(new MemoryStream(zip), version); return true; }
        catch (InvalidDataException) { return false; }
    }

    private static readonly byte[] Dll = Encoding.UTF8.GetBytes("MZ dll");

    public static void Run(Action<bool, string> check)
    {
        check(Accepted(EngineZips.Valid("299.2.2", "ok")), "binding: a matching engine package is accepted");

        // version
        check(Refused(EngineZips.Valid("299.2.1", "x")), "binding: another engine version is refused");
        check(Refused(EngineZips.Valid("299.2.20", "x")) && Refused(EngineZips.Valid("299.2", "x"))
              && Refused(EngineZips.Valid("299.2.2 ", "x")) && Refused(EngineZips.Valid("V299.2.2", "x")),
            "binding: version must match exactly (prefix, suffix, case)");
        check(Refused(EngineZips.Build("{\"platform\":\"Android\",\"host_abi\":1}", (EngineZipBinding.ClientDll, Dll))),
            "binding: missing version is refused");
        check(Refused(EngineZips.Build("{\"version\":299,\"platform\":\"Android\",\"host_abi\":1}", (EngineZipBinding.ClientDll, Dll))),
            "binding: a non-string version is refused");

        // platform
        check(Refused(EngineZips.Build(EngineZips.Metadata("299.2.2", platform: "Linux"), (EngineZipBinding.ClientDll, Dll)))
              && Refused(EngineZips.Build(EngineZips.Metadata("299.2.2", platform: "android"), (EngineZipBinding.ClientDll, Dll))),
            "binding: another platform is refused (case-sensitive)");
        check(Refused(EngineZips.Build("{\"version\":\"299.2.2\",\"host_abi\":1}", (EngineZipBinding.ClientDll, Dll))),
            "binding: missing platform is refused");

        // host abi
        foreach (var abi in new[] { "0", "2", "\"1\"", "1.5", "true", "null", "[1]" })
        {
            check(Refused(EngineZips.Build(EngineZips.Metadata("299.2.2", hostAbi: abi), (EngineZipBinding.ClientDll, Dll))),
                $"binding: host_abi {abi} is refused");
        }

        check(Refused(EngineZips.Build("{\"version\":\"299.2.2\",\"platform\":\"Android\"}", (EngineZipBinding.ClientDll, Dll))),
            "binding: missing host_abi is refused");

        // metadata itself
        check(Refused(EngineZips.Build(null, (EngineZipBinding.ClientDll, Dll))), "binding: a package without android-engine.json is refused");
        check(Refused(EngineZips.ModuleLike()), "binding: a signed module zip is not an engine");
        check(Refused(EngineZips.Build("not json", (EngineZipBinding.ClientDll, Dll))), "binding: malformed metadata is refused");
        check(Refused(EngineZips.Build("[]", (EngineZipBinding.ClientDll, Dll))) && Refused(EngineZips.Build("null", (EngineZipBinding.ClientDll, Dll))),
            "binding: metadata that is not an object is refused");
        check(Refused(EngineZips.Build(EngineZips.Metadata("299.2.2") + new string(' ', 70 * 1024), (EngineZipBinding.ClientDll, Dll))),
            "binding: oversized metadata is refused");
        check(Refused(EngineZips.Build(null, (EngineZipBinding.ClientDll, Dll),
                      (EngineZipBinding.MetadataEntry, Encoding.UTF8.GetBytes(EngineZips.Metadata("299.2.2"))),
                      (EngineZipBinding.MetadataEntry, Encoding.UTF8.GetBytes(EngineZips.Metadata("1.0.0"))))),
            "binding: two android-engine.json entries are refused (no first-wins)");
        check(Refused(EngineZips.Build(EngineZips.Metadata("299.2.2"), (EngineZipBinding.ClientDll, Dll), ("sub/" + EngineZipBinding.MetadataEntry, Dll)))
              == false, "binding: a nested file of the same name is just another file");

        // Robust.Client.dll
        check(Refused(EngineZips.Valid("299.2.2", "x", clientDll: false)), "binding: a package without Robust.Client.dll is refused");
        check(Refused(EngineZips.Build(EngineZips.Metadata("299.2.2"), ("bin/" + EngineZipBinding.ClientDll, Dll))),
            "binding: Robust.Client.dll must be at the root");
        check(Refused(EngineZips.Build(EngineZips.Metadata("299.2.2"), (EngineZipBinding.ClientDll, []))),
            "binding: an empty Robust.Client.dll is refused");
        check(Refused(EngineZips.Build(EngineZips.Metadata("299.2.2"), (EngineZipBinding.ClientDll, Dll), (EngineZipBinding.ClientDll, Dll))),
            "binding: two Robust.Client.dll entries are refused");

        // not a zip at all
        check(Refused("signed engine fixture"u8.ToArray()) && Refused([]), "binding: bytes that are not a zip are refused");

        // the stream is left open for the caller
        var open = new MemoryStream(EngineZips.Valid("299.2.2", "ok"));
        EngineZipBinding.Verify(open, "299.2.2");
        check(open.CanRead, "binding: the caller's stream is not closed");
    }
}
