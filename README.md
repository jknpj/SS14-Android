English | [Português (Brasil)](README.pt-BR.md) | [Русский](README.ru.md) | [Українська](README.uk.md) | [Polski](README.pl.md) | [Deutsch](README.de.md) | [Español](README.es.md) | [简体中文](README.zh-CN.md) | [Français](README.fr.md)

> Maintained fork of [CibargStar/SS14-Android](https://github.com/CibargStar/SS14-Android) (MIT).

# Space Station 14 – Android

<img src="src/SS14.Android/Resources/drawable-nodpi/ss14_logo.png" width="80" alt="Space Station 14">

[![Android build](https://github.com/jknpj/SS14-Android/actions/workflows/android-client.yml/badge.svg)](https://github.com/jknpj/SS14-Android/actions/workflows/android-client.yml)
[![Engine builds](https://github.com/jknpj/SS14-Android/actions/workflows/engine-versions.yml/badge.svg)](https://github.com/jknpj/SS14-Android/actions/workflows/engine-versions.yml)

An unofficial Android port of Space Station 14 based on the **original SS14.Launcher and RobustToolbox**. The platform changes are kept in [patches](patches/README.md) against pinned upstream sources.

**Maintainer:** [jknpj](https://github.com/jknpj). **Original author:** [CibargStar](https://github.com/CibargStar), who wrote the port up to 0.12.0-dev; the initial mobile adaptation is by SolomonNumb1 and Ixee24 (see [patches/README.md](patches/README.md) and the [licences](#licences)). This fork updates the supported engines, replaces the signing keys with its own, and builds the APK in Release mode. It has no affiliation with Space Wizards.

**Experimental alpha.** The goal is to connect to any server. Engine 299.2.4 is currently served (upstream revoked the other eight packages again on 25 December 2026, see [Compatibility](docs/compatibility.md)); support for all forks and a full game round have not been verified. Reports from testers are welcome (see [Try it](#try-it-testers-wanted)). [Compatibility](docs/compatibility.md) · [Validation results](docs/current-validation.md).

**New in 0.14.0: OpenDream games.** You can now play BYOND games that run on [OpenDream](https://github.com/OpenDreamProject/OpenDream) servers (such as vgstation13). It needs an ARM64 phone, app 0.14.0 or later and engine 299.2.2 (the app serves it with the fixed 299.2.4), and it works best on servers that carry some OpenDream client changes that are not upstream yet. [Playing OpenDream games](docs/opendream.md). On any server that runs engine 299.2.2 (served with 299.2.4) or 299.2.4 (SS14 servers included) the joystick and the **UI** button can also be moved; other engines do not have this yet. The log sharing is clearer ([what is in the zip](docs/share-logs.md)). See the [ROADMAP](ROADMAP.md) for what is next.

## Try it (testers wanted)

This is a **pre-release** and it needs testers.

1. Download the APK from the [0.14.0 release](https://github.com/jknpj/SS14-Android/releases/tag/android-host-0.14.0): `SS14-Android-0.14.0-arm64-coreclr.apk` for almost all phones, or `SS14-Android-0.14.0-x64-coreclr.apk` for emulators (OpenDream games need ARM64). If Android reports a signature conflict with an older package, uninstall that package first. Allow installing from your browser or file manager when Android asks. [Installation details](docs/install.md).
2. Open the app, sign in and pick a server from the hub as usual.

What to expect: the first connection downloads the engine for that server and then its content, which can take a while (servers based on Goob content are large). Later connections reuse them.

Known issue: on some Mali GPUs, some custom shaders may render plainly. A shader that does not compile no longer stops the game: the engine retries it once and otherwise draws it as a plain sprite. This fix is in all 9 engines.

To report how it went, open a [device report](https://github.com/jknpj/SS14-Android/issues/new?template=device-report.yml) (Portuguese is welcome). To attach a log, open Options in the app and use "Open log directory": it opens a "Share logs" dialog that lists the optional extras, builds a zip and opens the share sheet ([what is in the zip](docs/share-logs.md)). **The zip always contains your SS14 account name and the server addresses (no password), and issues are public**, so attach it only if you are fine with that. Engine coverage and limits: [Compatibility](docs/compatibility.md).

Other languages are listed in the first line of this page.

## Download

APK builds are published on the [Releases page](https://github.com/jknpj/SS14-Android/releases) as `android-host-*` (the first release of this fork was 0.13.0; the current one is 0.14.0) · [Installation and controls](docs/install.md) · [Changes](CHANGELOG.md)

For ARM64 devices choose `arm64-coreclr.apk`; for x86-64 choose `x64-coreclr.apk`. The APK contains the launcher, the loader and the runtime; there are no engines inside. The engine and the server content are downloaded by the app. No separate game files or local server are needed.

Check the signature before installing: `apksigner verify --print-certs` must show the SHA-256 certificate digest `16df186a4fe8b7b0702170c7d34da09313d62398dc7eb089ce4ce933b7220c7e` (also in [updates/apk-certificate-sha256.txt](updates/apk-certificate-sha256.txt)).

## Supported engine versions

Servers and players are from one hub snapshot (23 December 2026, 00:13 UTC), after resolving the official redirects; player counts change constantly. The engines listed are the fixed point releases of 24 December 2026, except 299.2.4 (26 December); upstream revoked all the others again on 25 December, so only the 299.2.4 row is served now. The counts are the figures of that snapshot for the versions that were published before (now served by these fixed releases); the catalogue also redirects further versions of each line to them (such as 284.0.0 to 284.0.9, 289.0.11, 291.0.8, 293.0.7, 298.0.0 to 298.0.2, 299.1.2 and 299.2.0), so the real coverage is somewhat higher.

| Engine | Replaces | Servers | Players |
| --- | --- | --- | --- |
| 299.3.1 | 299.3.0 | 2 | 71 |
| 299.2.4 | 299.2.0 to 299.2.3 | 13 | 513 |
| 299.1.3 | 299.1.0 to 299.1.2 | 5 | 53 |
| 298.0.4 | 298.0.0 to 298.0.3 | 1 | 219 |
| 297.0.5 | 297.0.0 to 297.0.4 | 49 | 476 |
| 293.0.8 | 293.0.0 to 293.0.7 | 9 | 59 |
| 291.0.9 | 291.0.0 to 291.0.8 | 4 | 36 |
| 289.0.12 | 289.0.0 to 289.0.11 | 14 | 66 |
| 284.0.11 | 284.0.0 to 284.0.10 | 2 | 55 |

Together these resolve 99 of the 180 answering hub servers and 1,548 of 2,010 players (77%) in that snapshot. That is a count of requested engine versions, not a statement that those servers are playable. The biggest versions not ported yet are 270.1.12 and 270.1.11 (16 servers, 211 players) and 278.0.8 (2 servers, 69 players); their patches need manual conflict resolution. [Details](docs/compatibility.md).

**Servers on revoked builds are served through the official redirect.** On 24 December 2026 Space Wizards marked the previous point release of each line `insecure` (a security fix) and redirected it to the fixed point release, so a server that reports a revoked version (for example 299.2.2, 299.3.0 or 297.0.4) gets the fixed engine (299.2.4, 299.3.1 or 297.0.5; the last two were revoked again on 25 December), as it does in the official launcher. The revoked binaries are no longer offered, and the launcher still checks the target against the official manifest ([revocation](docs/updates.md#revocation)). This assumes the server is compatible with the repaired build, which is the official behaviour. Whether a given server works depends on its engine version and its content; see [compatibility](docs/compatibility.md).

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
- A joystick you can move (rest a finger on it for about 0.6 s until it turns gold, then drag) and a draggable **UI** button, with a reset button in the display settings, on servers that run engine 299.2.2 (served with 299.2.4) or 299.2.4. See [Installation and controls](docs/install.md).
- OpenDream (BYOND) games: single-window mode with movable, minimisable panels, a WebView host for HTML/tgui pages, the keyboard only when you tap a text field, and a joystick that presses the arrow keys. [Playing OpenDream games](docs/opendream.md).
- A "Share logs" dialog that lists what is included before the zip is built: [what is in the zip](docs/share-logs.md).

## Documentation

| Task | Document |
| --- | --- |
| Install, check on a phone, collect logs | [Installation](docs/install.md) |
| Play OpenDream (BYOND) games | [Playing OpenDream games](docs/opendream.md) |
| Know what the log zip contains | [Share logs](docs/share-logs.md) |
| Build from source | [Building](docs/building.md) |
| Understand how the port is put together | [Architecture](docs/architecture.md) |
| Run the checks | [Testing](docs/testing.md) |
| Publish a signed release | [Releasing](docs/releasing.md) |
| Contribute changes | [CONTRIBUTING](CONTRIBUTING.md) |
| See the next tasks | [ROADMAP](ROADMAP.md) |
| Read in another language | The first line of each page lists the translations: `README.<lang>.md` and `docs/<lang>/` for pt-BR, ru, uk, pl, de, es, zh-CN and fr |

English is the source of truth. The translated files (`README.<lang>.md`, `docs/<lang>/`) must be updated in the same change as their English originals.

## Licences

The integration code is [MIT](LICENSE). Upstream, assets and native libraries keep their own licences. [Sources of adaptations and authors](patches/README.md). SS14 icon: AftrLite, CC-BY-SA-4.0; [attribution](src/SS14.Android/Assets/ss14-icon-attribution.txt).
