> Maintained fork of [CibargStar/SS14-Android](https://github.com/CibargStar/SS14-Android) (MIT).

# Space Station 14 – Android

<img src="src/SS14.Android/Resources/drawable-nodpi/ss14_logo.png" width="80" alt="Space Station 14">

[![Android build](https://github.com/jknpj/SS14-Android/actions/workflows/android-client.yml/badge.svg)](https://github.com/jknpj/SS14-Android/actions/workflows/android-client.yml)
[![Engine builds](https://github.com/jknpj/SS14-Android/actions/workflows/engine-versions.yml/badge.svg)](https://github.com/jknpj/SS14-Android/actions/workflows/engine-versions.yml)

An unofficial Android port of Space Station 14 based on the **original SS14.Launcher and RobustToolbox**. The platform changes are kept in [patches](patches/README.md) against pinned upstream sources.

**Maintainer:** [jknpj](https://github.com/jknpj). **Original author:** [CibargStar](https://github.com/CibargStar), who wrote the port up to 0.12.0-dev; the initial mobile adaptation is by SolomonNumb1 and Ixee24 (see [patches/README.md](patches/README.md) and the [licences](#licences)). This fork updates the supported engines, replaces the signing keys with its own, and builds the APK in Release mode. It has no affiliation with Space Wizards.

**Experimental alpha.** The goal is to connect to any server. 5 engine versions are currently supported; support for all forks and a full game round have not been verified. **Nothing in this fork has been run on a physical device or emulator yet.** [Compatibility](docs/compatibility.md) · [Validation results](docs/current-validation.md).

## Download

APK builds are published on the [Releases page](https://github.com/jknpj/SS14-Android/releases) as `android-host-*` (the first release of this fork is 0.13.0) · [Installation and controls](docs/install.md) · [Changes](CHANGELOG.md)

For ARM64 devices choose `arm64-coreclr.apk`; for x86-64 choose `x64-coreclr.apk`. The APK contains the launcher, the loader and the runtime; there are no engines inside. The engine and the server content are downloaded by the app. No separate game files or local server are needed.

Check the signature before installing: `apksigner verify --print-certs` must show the SHA-256 certificate digest `16df186a4fe8b7b0702170c7d34da09313d62398dc7eb089ce4ce933b7220c7e` (also in [updates/apk-certificate-sha256.txt](updates/apk-certificate-sha256.txt)). **Builds of CibargStar/SS14-Android use a different signing key, so Android will not update them in place; uninstall the old app first (this removes its data).**

## Supported engine versions

| Engine | Why |
| --- | --- |
| 299.3.0 | Newest version not marked insecure |
| 299.2.2 | Newest-but-one; 9 servers, 255 players |
| 298.0.3 | Single most populated server (199 players) |
| 297.0.4 | 16 servers, 331 players |
| 297.0.3 | Target of the official redirects 297.0.0 to 297.0.2; 34 servers, 466 players (the most) |

Why these: the newest engine versions that Space Wizards have not marked `insecure`, plus the versions that the most-populated hub servers required on 22 December 2026 (after the official redirects). [Details](docs/compatibility.md).

## Trust model

This differs from the official launcher; read it before signing in with a main account.

- **The engine is signed by this fork, not by Space Wizards.** The official engine builds target desktop platforms, so this port runs its own Android builds of RobustToolbox. The loader verifies each engine package with an Ed25519 public key that is pinned in the APK ([updates/android-engine-public.pub](updates/android-engine-public.pub), SHA-256 of the raw 32-byte key `c05185a369510ff5df015fbecd4fa8c6bb7e1b556424405beaf8194390392f96`), not with the official SS14 key. Whoever holds the matching private key and can publish the catalogue can deliver engine code to every install without an APK update or a prompt. The engine itself is trusted code and is not sandboxed; the verifier and sandbox for *server content* (`AssemblyTypeChecker`) stay enabled.
- **Where the keys live.** The APK keystore and the engine signing key are generated locally and kept only in encrypted form outside this repository and outside GitHub (no repository secrets). CI builds development artifacts signed with throwaway keys; the maintainer verifies them and signs them locally. Only the public key and the certificate fingerprint are committed.
- **Official revocations are honoured, and the check fails closed.** The launcher fetches the official engine manifest before starting an engine and refuses a version that Space Wizards mark `insecure`, directly or through the manifest's redirects, even if the fork's catalogue still lists it. The last good copy is saved (with its fetch time) in app-private storage. If a fetch fails for any reason, the saved copy is used when it is at most 7 days old; otherwise the engine is not started and the launcher says it couldn't verify the engine against the official revocation list and to connect to the internet and retry. The catalogue generator also refuses to publish a revoked version. [Details](docs/updates.md#revocation).
- **Release build.** The APK is built in Release mode, is not debuggable and is signed with this fork's keystore (v2/v3). The key is new: CibargStar's debug-signed builds are not trusted by this fork.
- **Update source.** The app reads its catalogues from `raw.githubusercontent.com/jknpj/SS14-Android/updates/` and downloads engines and APKs from this repository's Releases, over HTTPS only. Files signed by any other key fail the signature check and the connection stops; the previously installed engine is kept.

## Features

- Original launcher: official hub, accounts, favourites and direct connection.
- Game client in a separate process; engine signature checks and the content sandbox are preserved (with the trust root described above).
- Automatic download and update of the required engine build before connecting.
- Launcher updates are downloaded in the background and installed through Android's confirmation; [how it works](docs/updates.md).
- Joystick, pinch-zoom and camera rotation gestures, full-screen mode.
- Optional [adaptation of the chat, menus, lobby, character editor, Late Join and guidebook](docs/mobile-ui.md).
- Scale setting, joystick hiding and an FPS/CPU/memory panel via the **UI** button.

## Documentation

| Task | Document |
| --- | --- |
| Install, check on a phone, collect logs | [Installation](docs/install.md) |
| Build from source | [Building](docs/building.md) |
| Understand how the port is put together | [Architecture](docs/architecture.md) |
| Run the checks | [Testing](docs/testing.md) |
| Publish a signed release | [Releasing](docs/releasing.md) |
| Contribute changes | [CONTRIBUTING](CONTRIBUTING.md) |
| See the next tasks | [ROADMAP](ROADMAP.md) |

## Licences

The integration code is [MIT](LICENSE). Upstream, assets and native libraries keep their own licences. [Sources of adaptations and authors](patches/README.md). SS14 icon: AftrLite, CC-BY-SA-4.0; [attribution](src/SS14.Android/Assets/ss14-icon-attribution.txt).
