> English translation of the original Russian documentation by CibargStar. Translation only; content unchanged.

# Space Station 14 · Android

<img src="src/SS14.Android/Resources/drawable-nodpi/ss14_logo.png" width="80" alt="Space Station 14">

[![Android build](https://github.com/CibargStar/SS14-Android/actions/workflows/android-client.yml/badge.svg)](https://github.com/CibargStar/SS14-Android/actions/workflows/android-client.yml)
[![Engine builds](https://github.com/CibargStar/SS14-Android/actions/workflows/engine-versions.yml/badge.svg)](https://github.com/CibargStar/SS14-Android/actions/workflows/engine-versions.yml)

I am developing an unofficial Android port of Space Station 14 based on the **original SS14.Launcher and RobustToolbox**. I keep the platform changes in [patches](patches/README.md) against pinned upstream sources.

**Experimental alpha.** The goal is to connect to any server. 17 engine versions are currently published; support for all forks and a full game round have not yet been verified. [Compatibility](docs/compatibility.md) · [Validation results](docs/current-validation.md).

## Download

[**0.12.0-dev · APK and release notes**](https://github.com/CibargStar/SS14-Android/releases/tag/android-host-0.12.0-dev) · [Installation and controls](docs/install.md) · [Changes](CHANGELOG.md)

For ARM64 devices choose `arm64-coreclr.apk`; for x86-64 choose `x64-coreclr.apk`. The APK contains the launcher, the loader and the runtime; there are no engines inside. The engine and the server content are downloaded by the app. No separate game files or local server are needed.

## Features

- Original launcher: official hub, accounts, favourites and direct connection.
- Game client in a separate process; signature checks and the sandbox are preserved.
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
