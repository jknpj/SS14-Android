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

## Publishing

The catalogues are in the `updates` branch: `engines.json`, `apk-android-arm64.json`, `apk-android-x64.json`. The addresses are pinned in [update-sources.json](../src/SS14.Android/Assets/update-sources.json).

To fix an engine, I publish the package under a new GitHub tag and update the entry for the same version in the catalogue. The upstream protocol number is preserved; the APK does not need to be rebuilt. Changes to the launcher, loader, runtime or native libraries require a new APK with the same certificate and a higher version code.

[Publishing a release](releasing.md) · [Checks](testing.md).
