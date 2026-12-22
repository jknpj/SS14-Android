# Updates

The APK contains the original launcher, the loader, CoreCLR and the native libraries. There are no engine archives inside. Server content and the required Android engine are downloaded on connection.

## Launcher

On start-up and on returning to the hub the app checks the APK catalogue for its architecture. Repeat checks are limited to one per minute. A new compatible APK is downloaded in the background; the SHA-256, package ID, version code and the installed app's certificate are verified.

**"Установить обновление"** (Install update) opens the Android system confirmation. On the first update Android may ask for permission to install apps from this source. **"Продолжить"** (Continue) postpones the offer until the next launch. The downloaded file is reused after verification.

A fully silent install is not available to an ordinary APK: the Android confirmation remains. Manual download through a browser is not required.

## Engine

Before every connection the original EngineManager obtains the current catalogue. For the requested version, the official redirects and security restrictions are taken into account.

- No package: the required version is downloaded.
- The build signature changed for the same upstream version: the corrected Android build is downloaded.
- Same build as before: the SHA-256 of the installed file is checked, with no repeated download.
- Download, hash or signature is wrong: the connection stops; the installed file and its record are kept.

A new ZIP is verified by SHA-256 and Ed25519 and replaces the installed file only after verification. The engine and the APK are updated independently.

## Revocation

The Android catalogue replaces the official engine manifest, so the launcher also reads the official manifest
(`robust-builds.cdn.spacestation14.com/manifest.json`, cached for 15 minutes) before using an engine. If Space Wizards mark the
resolved version `insecure`, the launcher refuses it with "revoked as insecure by the official SS14 engine manifest", even when the
fork's catalogue still lists it. If the official manifest cannot be fetched (offline, blocked, timeout of 20 s), a warning is
logged and only the catalogue's own `insecure` flags apply. The catalogue generator additionally refuses to list a version that
the official manifest has revoked. Checked by `OriginalLauncher.Tests` (revoked is refused, not revoked is accepted, unreachable
only warns); not checked against a live game server.

## Trust root

Engine packages are verified with the Ed25519 key in `updates/android-engine-public.pub` (pinned in the APK), the APK catalogue with
the signer set of the installed app. Both are this fork's keys. The `updates` branch of this repository was inherited from
CibargStar/SS14-Android and, until it is replaced, still holds that author's catalogues. An app built from this tree reads that
branch and fails closed on it: a package signed by the old key fails the Ed25519 check ("Engine package signature mismatch", the
installed engine is kept and the connection stops), versions missing from the catalogue are reported as unavailable, and an APK
descriptor is ignored unless its version code is higher and its signer matches the installed certificate. Replace the catalogues
as described in [releasing](releasing.md).

## Publishing

The catalogues are in the `updates` branch of jknpj/SS14-Android: `engines.json`, `apk-android-arm64.json`, `apk-android-x64.json`, served from `https://raw.githubusercontent.com/jknpj/SS14-Android/updates/`. The addresses are pinned in [update-sources.json](../src/SS14.Android/Assets/update-sources.json).

To fix an engine, publish the package under a new GitHub tag and update the entry for the same version in the catalogue. The upstream protocol number is preserved; the APK does not need to be rebuilt. Changes to the launcher, loader, runtime or native libraries require a new APK with the same certificate and a higher version code.

[Publishing a release](releasing.md) · [Checks](testing.md).
