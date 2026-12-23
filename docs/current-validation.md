# Validation results

## 0.13.0, 22 December 2026 (this fork)

**Device testing so far: one phone (Poco X7 Pro, Mali-G720) and one server (Dumont Station, Brazil), which reached the lobby with the hotfixed 293.0.6 engine.** Nothing else has been run on a device or an emulator. Everything in the table below is static or CI evidence.

| Check | Result |
| --- | --- |
| Launcher unit checks (Windows, .NET 10.0.403) | `OriginalLauncher.Tests`: 197 checks pass, including 13 official-revocation checks that drive the real fetch path (fail-closed policy, see [updates](updates.md#revocation)) |
| CI: launcher, display, joystick, camera and Android pointer checks | Ran in [run 51190610883](https://github.com/jknpj/SS14-Android/actions/runs/51190610883) (ARM64) and [run 51190607331](https://github.com/jknpj/SS14-Android/actions/runs/51190607331) (x64): all steps passed (197 launcher checks, display, joystick, camera and pointer checks, bootstrap-APK check, aapt2 not-debuggable and no-debugger-shim checks) |
| Engines | The 11 patches apply to their exact upstream tags and build in Release mode with 0 errors (see [compatibility](compatibility.md)); the first five were built in [run 51169504602](https://github.com/jknpj/SS14-Android/actions/runs/51169504602) (and locally). Packages were verified against the CI artifact SHA-256 and re-signed locally |
| APK (static) | `scripts/verify-release.py`: aapt2 succeeds, signer certificate equals `16df186a4fe8b7b0702170c7d34da09313d62398dc7eb089ce4ce933b7220c7e`, v2 and v3 schemes, `debuggable` absent, engine key and update URLs pinned to this fork, no bundled engine, no CibargStar string or old key in any file or assembly |
| Engine packages (static) | Ed25519 signatures verify with `updates/android-engine-public.pub`; no CibargStar string in any package; the catalogue lists only the 11 versions and their 27 official redirects |
| Not done | Anything beyond the single lobby check above: other devices, GPUs and engines, other servers, the APK self-update, a game round, the visual checks in [testing](testing.md) on the final signed package |

Static verification output and hashes are in the release notes.

## Results inherited from 0.12.0-dev (original author, 29 October 2026)

These were reported by CibargStar for the previous engines and APK. They were **not** re-run for this fork, except for the launcher checks above.

**0.12.0-dev (original author) · 29 October 2026.** The results apply to the stated environments and versions.

| Environment | Result |
| --- | --- |
| Pure .NET / CI | 184 launcher checks, 7 Android pointer, 70 screen/settings, 36 joystick, 28 camera gestures |
| Avalonia headless/Skia | Hub with 180 local servers: 600×260, 780×360, 1040×480, 960×540, 480×320. Window bounds, navigation, connecting, search, filters and favourites directly in the server row were checked |
| Linux offscreen, signed 294.0.1 | 9 SDL input, 9 camera, 8 stick, 37 HUD, 90 lobby/guide/character/latejoin, 2 Debug; original Content.Client/Shared/Shared.Database and the sandbox |
| Delta 294.0.0 | 11 checks of exact bytes, wrong source/version, corruption, limits and cancellation |
| Android CI | CoreCLR ARM64/x64 and 17 exact engines; SHA-256, Ed25519, ABI, version code 14, certificate and the original icon |

**Tested on a Samsung S25 Ultra:** signing in through the hub and loading the game on early builds. APK 0.12.0-dev has not yet been checked on a physical device.

## Coverage and limits

- Input passes through `SDL_PushEvent → Clyde → GameController → UI/InputManager`. Checked: joystick release, a lost SDL_UP, a second finger, reuse of a pointer ID and cancellation. The Android MotionEvent is covered by the host compile and the pointer tests; Linux uses the finger snapshot from the fixture.
- HUD: three in-game chat modes, button order, corner anchoring, icons, touch/hold, history, draft and UI restoration. Submit is checked with a whitespace string, without sending a message to the network.
- Lobby and guide: original panels, window/close bounds, narrow layout, table of contents, scrolling, character tabs and restoration of parents/action order. A repeated adapter refresh keeps a valid guide layout. The original HumanoidCharacterProfile is loaded into the editor via SetProfile: checked were the live preview entity after rebinding, rotation with the original button, the native sections popup, standard lobby switching, the fixed chat under the right panel, an intact footer, and the width of fields and colours at automatic and manual scale. The test bench uses local data; server-side saving of preferences and in-round actions need checking in the game.
- Updates: a fresh catalogue before every connection, a same-version engine fix by a single EngineManager, repair of a corrupted cache, newly revoked/removed versions. For the APK checked were the metadata, a fresh HTTP request, download, SHA-256, cache reuse, corruption, a failure of the signature-check adapter and cancellation. Android PackageManager and the system installer need checking on a device.
- Late Join uses real JobButtons and a local station: checked were the window/closing, department selection by touch, slot count update and rebuilding of the list. The check does not execute the network role-selection command.
- Debug receives FPS/CPU/memory and stops polling after closing. Linux uses RSS; Android PSS, system RAM, IME, live messages and popups need checking on a device.
- The previous Android emulator loaded the main menu, 3200 RSIs, 918 textures and passed the transport/serializer handshake with an internal 294.0.1 server. A full round and all forks have not yet been verified.

Serialization hash of the original content: `8E31801C357F2F7DB888F10EDC878803DAA3CD678D7E5DBA912584BDCD3C9AEC`.

## Sources and artifacts

Host: `70b150fe179eaed918c25bb64221e63ecc433a56`. [ARM64](https://github.com/CibargStar/SS14-Android/actions/runs/40941728768) · [x64](https://github.com/CibargStar/SS14-Android/actions/runs/40941744308).

Engines: `fa8169d53e6ff7d53ab832cfc32097b49ed6bbfc`. [Matrix of 17 versions](https://github.com/CibargStar/SS14-Android/actions/runs/40939168738). All patches were verified on clean upstream tags.

Publishing: [APK](https://github.com/CibargStar/SS14-Android/actions/runs/40943583183) · [Engines](https://github.com/CibargStar/SS14-Android/actions/runs/40942787906). The sizes and SHA-256 of all 40 published files matched the local ones.

In both APKs all 649 entries outside the signatures match the corresponding CI APK byte for byte. There are no bundled engines; the same APK certificate and the permanent Ed25519 engine key are kept.

The catalogue contains **17 exact versions and 42 redirects**, including the official 286.0.0/286.0.1 → 286.0.2. Launching 286.0.2 through MobileLoader with `--help` was previously checked on .NET 10/Linux; a game round on this version has not been verified.

[Release 0.12.0-dev](https://github.com/CibargStar/SS14-Android/releases/tag/android-host-0.12.0-dev) · [Engines](https://github.com/CibargStar/SS14-Android/releases/tag/android-engines-20261029-14) · [Check commands](testing.md) · [Checklist on a phone](install.md) · [Limitations](compatibility.md).
