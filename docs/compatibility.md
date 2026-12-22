# Compatibility

The goal is servers of the official hub and direct connections, without a list of allowed forks. To connect you need an Android build of the requested engine version, compatible native dependencies and working server content.

## Engines

17 exact versions are published:

```text
275.1.5  275.2.5  276.0.4  277.0.4  277.2.3  278.0.2
283.1.5  286.0.2  288.0.3  288.1.2  289.0.5  290.0.2
291.0.2  292.0.1  293.0.1  294.0.0  294.0.1
```

294.0.0 and 294.0.1 are bundled in the APK; the rest are downloaded from the [catalogue](https://github.com/CibargStar/SS14-Android/blob/updates/engines.json). The catalogue contains 42 official repair redirects. In particular, requests for **286.0.0 and 286.0.1 → 286.0.2**: the revoked binaries are not published, and the APK does not need updating for this download.

[Hub snapshot of 28 October 2026](engine-versions-observed.json): 180 entries, 179 responses, 41 requested versions and 30 final versions after redirects. 17 are ported, 13 remain. The snapshot does not reflect later server changes; an engine build does not confirm a game round on all forks.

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
| APK signature | A permanent development certificate is used; switching to another one will need a migration plan |

Environments and limits of the checks performed: [current-validation.md](current-validation.md).
