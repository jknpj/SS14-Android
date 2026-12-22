# Compatibility

The goal is servers of the official hub and direct connections, without a list of allowed forks. To connect you need an Android build of the requested engine version, compatible native dependencies and working server content.

## Engines

5 exact versions are supported:

```text
297.0.3  297.0.4  298.0.3  299.2.2  299.3.0
```

They are downloaded from the [catalogue](https://github.com/jknpj/SS14-Android/blob/updates/engines.json) (`updates` branch) and are not bundled in the APK. The catalogue contains 3 official repair redirects that point to these versions. Versions that the official manifest marks `insecure` are never published, and the launcher refuses them even if a catalogue lists them ([revocation](updates.md#revocation)). Requests for a version that is not in the catalogue fail with "Android engine ... is not available".

Why these versions (official manifest and hub of 22 December 2026): the newest versions not marked `insecure` are 299.3.0, 299.2.2, 299.2.1, 299.2.0, 299.1.2 ...; the most populated hub servers resolve (after official redirects) to 297.0.3 (466 players, 34 servers), 297.0.4 (331), 299.2.2 (255), 289.0.10 (235), 298.0.3 (199), 299.0.1 (138) and 299.1.1 (122). The five chosen versions cover 62 of the 183 answering servers and 1,326 of 2,578 players (about 51%). Not ported yet, in order of players: 289.0.10, 299.0.1, 299.1.1, 270.1.12, 291.0.7, 294.0.7 ([snapshot](engine-versions-observed.json)).

Each version is the exact upstream tag with `patches/robust-android-platform.patch` rebased onto it ([table](../patches/README.md)). All five compile in Release mode (`-p:TargetOS=Android`) with 0 errors and were built by CI; **none of them has been started on a device or connected to a game server.** An engine build does not confirm a game round on all forks. The hub snapshot does not reflect later server changes.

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
| Device validation | Nothing from this fork has been run on a phone or an emulator; see [validation](current-validation.md) |

Environments and limits of the checks performed: [current-validation.md](current-validation.md).
