# Compatibility

The goal is servers of the official hub and direct connections, without a list of allowed forks. To connect you need an Android build of the requested engine version, compatible native dependencies and working server content.

## Engines

Ten exact versions are served (1 January 2027):

```text
284.0.15  289.0.16  291.0.13  293.0.12  297.0.9
298.0.8  299.1.7  299.2.7  299.3.5
300.0.4
```

Space Wizards fixed security issues in the engine three times and marked the previous point release of each line `insecure` every time, redirecting it to the fixed one: on 24 December 2026 the UriOpener fix, on 25 December the sandbox and writable-directory hardening (released for every line at once: 299.2.4 and the matching point releases), and on 1 January 2027 further sandbox checks and fixes (299.2.7 and the matching point releases). Each time the packages served before were revoked and replaced by newer point releases; the versions above are the current ones.

The catalogue follows the official redirects exactly, so a server that reports a revoked version, for example 299.2.2, 299.3.0, 297.0.4 or 300.0.1, is served by the current release (299.2.7, 299.3.5, 297.0.9, 300.0.4). 299.2.7 and 300.0.4 carry the single-window shim used by OpenDream (BYOND) games ([OpenDream](opendream.md)); OpenDream itself now pins 300.0.1, which the app serves with 300.0.4 through the official redirect of 300.0.0 to 300.0.3 (servers still on 299.2.2 are served with 299.2.7). 300.0.4 is the first engine of the new 300 line and has not been tested on a device yet. The WebView module has one slot and serves 300.0.4, so OpenDream servers still on 299.2.x join without web panels until they update ([WebView module](webview-module.md)). All earlier versions are revoked and no longer offered: the 11 first published (284.0.10, 289.0.10, 291.0.7, 293.0.6, 297.0.3, 297.0.4, 298.0.3, 299.1.1, 299.2.1, 299.2.2 and 299.3.0), the nine of 24 December (284.0.11, 289.0.12, 291.0.9, 293.0.8, 297.0.5, 298.0.4, 299.1.3, 299.2.3 and 299.3.1) and the nine of 25 December (284.0.12, 289.0.13, 291.0.10, 293.0.9, 297.0.6, 298.0.5, 299.1.4, 299.2.4 and 299.3.2). Their packages stay in the older releases for reference only, because the launcher refuses a version that the official manifest marks `insecure`, so they cannot be used on Android.

They are downloaded from the [catalogue](https://github.com/jknpj/SS14-Android/blob/updates/engines.json) (`updates` branch) and are not bundled in the APK. The catalogue contains 96 official repair redirects that point to these versions (for example 289.0.0 to 289.0.15 to 289.0.16 and 299.1.0 to 299.1.6 to 299.1.7, and 300.0.0 to 300.0.3 to 300.0.4). A redirect entry has no binary; the launcher follows it and installs the target, then checks the target against the official manifest. Versions that the official manifest marks `insecure` are not offered (the revoked packages were published before that and stay in their old releases), and the launcher refuses them even if a catalogue lists them ([revocation](updates.md#revocation)). Requests for a version that is not in the catalogue fail with "Android engine ... is not available".

**Servers on revoked builds.** A server that still runs a revoked build, for example one reporting 293.0.4 (Space Wizards mark 293.0.0 to 293.0.11 `insecure` and redirect them to 293.0.12), is served by the 293.0.12 engine through the official redirect, the same way the official launcher does it. This assumes that the server accepts the repaired build, which is the official behaviour. Whether a given server works depends on its engine version and its content: an engine in the list above is necessary, not a guarantee (see the limitations below).

Why these lines (official manifest and hub snapshot of 23 December 2026, 00:13 UTC; the version numbers below are those of the snapshot, before the point releases replaced them): the newest versions not marked `insecure` (299.3.0, 299.2.2, 299.2.1, 299.1.1) plus the redirect targets and populated versions that the hub servers need, chosen by players among the versions whose patch applies without conflicts. In the snapshot they resolve 99 of the 180 answering servers and 1,548 of 2,010 players (77%); the first five released engines alone resolved 62 servers and 1,237 players (61.5%). Per version (servers, players): 299.3.0 (2, 71), 299.2.2 (10, 471), 299.2.1 (3, 42), 299.1.1 (5, 53), 298.0.3 (1, 219), 297.0.4 (15, 295), 297.0.3 (34, 181), 293.0.6 (9, 59), 291.0.7 (4, 36), 289.0.10 (14, 66), 284.0.10 (2, 55).

Not ported yet, by players: 270.1.12 (5 servers, 136 players), 270.1.11 (11, 75) and 278.0.8 (2, 69) have patch conflicts that need manual resolution; 290.0.8 (1, 31), 294.0.7 (1, 27), 296.0.3 (4, 24) and 295.0.6 (10, 23) are candidates for the next batch (the patch was checked to apply without conflicts to 296.0.3 and 295.0.6 only) ([snapshot](engine-versions-observed.json), which still shows the earlier 22 December survey).

The 11 revoked versions were each the exact upstream tag with the Android patch rebased onto it ([table](../patches/README.md)): `patches/robust-android-platform.patch` for 289.0.10, 291.0.7 and 293.0.6, the 299.3.0 patch for 299.1.1 and 299.2.1, and the 283.1.5 family patch for 284.0.10. The nine current versions are the upstream point-release tags with the Android patch of the version they replace. In the 1 January releases four files that the patch also touches changed upstream (CVars, AssemblyTypeChecker, ModLoader and ConsoleLogHandler), in all nine lines. The hunks in the first three still apply unchanged. In ConsoleLogHandler upstream rewrote the UTF-8 fast path that our Android branch sits in front of, so that one hunk was adapted: the Android branch still comes first and the fast path now calls upstream's `WriteUtf8`. Each compiles in Release mode (`-p:TargetOS=Android`) with 0 errors and passed the engine tests. Versions 284 to 293 are older than the engines the base patch was written for, so a loader or API difference would only show at run time. An engine build does not confirm a game round on all forks. The hub snapshot does not reflect later server changes.

The engines of the original author (275.1.5 to 294.0.1) are all revoked upstream and are not carried over.

## Platform

Android 8 / API 26 and newer. The main architecture is ARM64; x86-64 is a separate test target. The published runtime is experimental CoreCLR .NET 10; Mono is kept for diagnostics.

## Open limitations

| Area | Status |
| --- | --- |
| Game cycle | A full round and all forks have not yet been verified |
| Native features | MIDI and a CEF/WebView replacement need implementing |
| Android lifecycle and input | Checks are needed for IME, minimising, system dialogs, low memory, external mouse/keyboard |
| APK update | The full cycle through the system installer still needs checking on a phone |
| 16 KB pages | SkiaSharp 2.88.9 has 4 KB ELF alignment; `zipalign` does not fix this |
| ImageSharp 3.1.12 | [GHSA-v76p-62qx-wwq2](https://github.com/advisories/GHSA-v76p-62qx-wwq2) is not closed for TIFF processing. Moving to 3.2.0 requires a licence key; NuGet audit is enabled |
| APK signature | This fork's own release key (certificate SHA-256 `16df186a4fe8b7b0702170c7d34da09313d62398dc7eb089ce4ce933b7220c7e`). CibargStar's 0.12.0-dev builds use a different key and cannot be updated in place |
| Device validation | Experimental pre-release; see [validation](current-validation.md) |

Environments and limits of the checks performed: [current-validation.md](current-validation.md).
