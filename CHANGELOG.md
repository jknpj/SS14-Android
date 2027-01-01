# Changes

## 2027-01-01 (second update): engine 300.0.4 (engines only)

No app version bump and no new APK. The engines are downloaded from the catalogue, so the app picks up the new one on the next connection.

- Space Wizards released the new 300 line and marked 300.0.0 to 300.0.3 `insecure`, redirecting them to 300.0.4. OpenDream now pins 300.0.1, so OpenDream servers get 300.0.4 through the official redirect. 300.0.4 is served for the first time ([android-engines-20270101-3](https://github.com/jknpj/SS14-Android/releases/tag/android-engines-20270101-3)): the exact upstream tag with the Android patch and the single-window shim. It was compiled in Release mode and tested with the engine tests.
- The Android patch is the 299.2.7 patch with the two `shadow-depth` shaders ported: `shadow-depth.frag` is now upstream's, and `shadow-depth.vert` keeps our `highp` on the `fragControl` varying and the zero-length guards for the shadow edge ends (a light centre on a vertex, where `atan(0, 0)` is undefined on GLES). The shim applies unchanged.
- The WebView module was rebuilt for 300.0.4 ([android-modules-20270101-2](https://github.com/jknpj/SS14-Android/releases/tag/android-modules-20270101-2)) and is served in the `288.1.0` module slot, which serves one engine at a time. OpenDream servers still on 299.2.x keep working but join without web panels until they update; 299.2.7 stays served.
- The catalogue follows the official redirects exactly: 106 entries, ten of them packages and 96 redirects.
- `verify-release.py` and `engine_watch.py` now require the WebView module only for the newest engine with the single-window shim; older shim engines are reported as INFO.
- Not tested on a device: the shader port, the new 300 sandbox rules against OpenDream's client and the GL teardown change.

## 2027-01-01: point-release engine update (engines only)

No app version bump and no new APK. The engines are downloaded from the catalogue, so the app picks up the new ones on the next connection.

- On 1 January 2027 Space Wizards released 299.2.7 and the matching point releases of every other line (further sandbox checks and fixes) and marked the previous point release of each line `insecure` again, redirecting it to the new one. All nine engines served since 26 December were affected, so every server was blocked on Android until the new versions were served.
- Nine engines are served: 284.0.15, 289.0.16, 291.0.13, 293.0.12, 297.0.9, 298.0.8, 299.1.7, 299.2.7 and 299.3.5. Each is the exact upstream tag with the Android patch of the version it replaces; 299.2.7 carries the single-window shim ([android-engines-20270101-1](https://github.com/jknpj/SS14-Android/releases/tag/android-engines-20270101-1); the other eight are in [android-engines-20270101-2](https://github.com/jknpj/SS14-Android/releases/tag/android-engines-20270101-2)). They were compiled in Release mode and tested with the engine tests. The WebView module was rebuilt for 299.2.7 ([android-modules-20270101-1](https://github.com/jknpj/SS14-Android/releases/tag/android-modules-20270101-1)) and is served in the `288.1.0` module slot, so OpenDream games work on 299.2.7.
- Upstream rewrote the UTF-8 fast path of the console log handler, which our Android log hunk sits in front of. That one hunk of the Android patch was adapted (the Android branch still comes first, the fast path calls upstream's `WriteUtf8`); every other hunk is unchanged.
- The new upstream tags already contain the UriOpener fix in a refined form, so `prepare-engine-version.py` now accepts a tree that has it instead of applying `security-uriopener.patch`.
- The catalogue follows the official redirects exactly: 101 entries, nine of them packages and 92 redirects. A server that reports any earlier version of these lines is served by the current engine. The packages of the revoked versions stay in the older releases for reference, but the launcher refuses a version that the official manifest marks `insecure` ([revocation](docs/updates.md#revocation)).
- [Compatibility](docs/compatibility.md), the README tables and the patch table now name these versions.

## 2026-12-26: sandbox hardening engine update (engines only)

No app version bump and no new APK. The engines are downloaded from the catalogue, so the app picks up the new ones on the next connection.

- On 25 December Space Wizards released 299.2.4 and the matching point releases of every other line (sandbox and writable-directory hardening) and marked the previous point release of each line `insecure` again, redirecting it to the new one. All nine engines published on 24 December were affected, so every server was blocked on Android until the new versions were served.
- Nine engines are served: 284.0.12, 289.0.13, 291.0.10, 293.0.9, 297.0.6, 298.0.5, 299.1.4, 299.2.4 and 299.3.2. Each is the exact upstream tag with the Android patch of the version it replaces; 299.2.4 carries the single-window shim. They were compiled in Release mode and tested with the engine tests. The WebView module was rebuilt for 299.2.4 (release `android-modules-20261226-1`) and is served in the `288.1.0` module slot, so OpenDream games work on 299.2.4.
- The catalogue follows the official redirects exactly: 74 entries, nine of them packages and 65 redirects. A server that reports any earlier version of these lines is served by the current engine. The packages of the revoked versions stay in the older releases for reference, but the launcher refuses a version that the official manifest marks `insecure` ([revocation](docs/updates.md#revocation)).
- [Compatibility](docs/compatibility.md), the README tables and the patch table now name these versions.

## 2026-12-24: security engine update (engines only)

No app version bump and no new APK. The engines are downloaded from the catalogue, so the app picks up the fixed ones on the next connection.

- Space Wizards fixed a security issue in `IUriOpener` (content could subclass `Uri` in the sandbox) and marked the previous point release of each line `insecure`, redirecting it to a fixed point release. All 11 engine versions published so far were affected. [Patch details](patches/README.md).
- Nine engines are published: 284.0.11, 289.0.12, 291.0.9, 293.0.8, 297.0.5, 298.0.4, 299.1.3, 299.2.3 and 299.3.1. 299.2.3 carries the single-window shim of 299.2.2. The WebView module was rebuilt for 299.2.3 (release `android-modules-20261224-1`) and is served in the `288.1.0` module slot, so OpenDream games work on 299.2.3. Each engine is the exact upstream tag with the Android patch of the version it replaces, compiled in Release mode and tested with the engine tests. The security fix is already in each of the nine upstream tags, so the shared security patch is detected as applied and changes nothing.
- The catalogue follows the official redirects: every earlier version of these lines, including the 11 revoked ones, redirects to its fixed release. A server that reports a revoked version is served by the fixed engine. The packages of the revoked versions stay in the older releases as the source of the copies and for reference, but they are no longer offered and cannot be used: the launcher refuses a version that the official manifest marks `insecure` ([revocation](docs/updates.md#revocation)).
- [Compatibility](docs/compatibility.md), the README tables and the OpenDream and installation pages now name the fixed versions.

## [0.14.0](https://github.com/jknpj/SS14-Android/releases/tag/android-host-0.14.0)

Version code 30. OpenDream support, so this is an APK release and also changes engine 299.2.2. Requirements for OpenDream games: ARM64, engine 299.2.2, app 0.14.0 or later. [Playing OpenDream games](docs/opendream.md).

**OpenDream (BYOND) games**

- You can play BYOND games that run on OpenDream servers, for example vgstation13.
- Android WebView host for HTML and tgui pages: the APK draws pages through an off-screen WebView, and a small module (`Robust.Client.WebView.dll`) is downloaded from the catalogue. It is signed with the fork's engine key, checked for its SHA-256 and signature, and must hold exactly that one file. It is built for ARM64 and works only with engine 299.2.2; on any other engine the dummy WebView is used. At most 8 pages are open at once, and a page whose renderer Android reclaims is rebuilt (up to 3 times).
- Single-window mode, active only for OpenDream games (engine 299.2.2): the game's extra windows open as movable, resizable, closable and minimisable panels inside the game, with a tab bar at the bottom for minimised ones. A panel keeps its bar even if the game asked for no title bar, and is at most 90% of the screen.
- The soft keyboard opens only when you tap a text field. Focus that the game moves by itself no longer brings the keyboard up.
- The joystick presses the arrow keys (OpenDream games move on them) and sits at the bottom left of the map by default.
- 2.5D quality cap on phones (needs the server's OpenDream client changes; see the doc above for which features depend on them and what happens without them).

**Engine 299.2.2 (all servers that use it, SS14 included)**

- The joystick can be moved: rest a finger on it for about 0.6 s until it turns gold, then drag. The **UI** button can be dragged. Both places are kept, one for SS14 servers and one for OpenDream games. A **"Reset joystick and UI button positions"** button is in the display settings (English and Brazilian Portuguese texts).
- On SS14 servers nothing else changes: real windows, the keyboard rules, W/A/S/D on the joystick and the default place of the **UI** button (top centre) stay as they were. The engine package for 299.2.2 is rebuilt and signed again, so an installed 299.2.2 is replaced on the next connect.

**App, all servers**

- "Share logs": **Options → "Open log directory"** now opens a dialog that lists the optional extras (crash traces and exit reasons, the phone log, the web page log) before the zip is built (English and Brazilian Portuguese, following the phone's language). The launcher and game logs are always included. [What is in the zip](docs/share-logs.md).
- Public APKs are always built as full release builds: development-only code (the Development tab, the engine override, the DEV pointers) is compiled out, and the release check fails if it is found.
- An engine package is bound to the version it was requested as: the launcher requires that the package says the same version, platform and host ABI before it is installed, so a package cannot stand in for another version or for a module.
- Documentation in English and Brazilian Portuguese for the new features.

## Engine hotfix 2: the shader fail-soft in the other 10 engines ([android-engines-20261223-3](https://github.com/jknpj/SS14-Android/releases/tag/android-engines-20261223-3))

No APK change.

- The same Android shader fail-soft as hotfix 1 (retry once with array constructor initialisers expanded, otherwise fall back to the default sprite shader; engine-internal shaders under `/Shaders/Internal/` never get the fallback) is now in the other 10 engines: 284.0.10, 289.0.10, 291.0.7, 297.0.3, 297.0.4, 298.0.3, 299.1.1, 299.2.1, 299.2.2 and 299.3.0. All 11 engines carry it now.
- The packages are rebuilt from the exact official tags with the patches of commit `9883a24` and signed with the fork's key. The catalogue (`updates` commit `24aeb86`) points them at the new release. An installed engine is replaced on the next connect because its signature changed; 293.0.6 and the 27 redirects are unchanged.

## Engine hotfix 1: 293.0.6 rebuilt ([android-engines-20261223-2](https://github.com/jknpj/SS14-Android/releases/tag/android-engines-20261223-2))

No APK change.

- On Android, a content shader that does not compile on the phone's GPU no longer ends the game start. The engine logs the error, retries once with array constructor initialisers expanded into element assignments, and otherwise falls back to the default sprite shader, which renders as a plain sprite. The log names the shader and the path taken. The trigger was a Goobstation-derived shader rejected by an ARM Mali GLES driver.
- Engine-internal shaders under `/Shaders/Internal/` (field of view, lighting, walls) are excluded: they never get the fallback and still fail loudly.
- 293.0.6 is rebuilt and signed again, and its catalogue entry points at the new release. An installed 293.0.6 is replaced on the next connect because its signature changed. The other 10 engines were unchanged in this release (rolled out to the other 10 in hotfix 2 below); the patch change is in all 11 per-version patches and in the base patch.

## Engine catalogue update, 23 December 2026 ([android-engines-20261223-1](https://github.com/jknpj/SS14-Android/releases/tag/android-engines-20261223-1))

No APK change: the 0.13.0 app reads the catalogue at run time.

- Six more engines are published, signed with the fork's key: 284.0.10, 289.0.10, 291.0.7, 293.0.6, 299.1.1 and 299.2.1 (11 in total). In a hub snapshot they raise the resolved servers from 62 to 99 and the players from 1,237 to 1,548 of 2,010; see [compatibility](docs/compatibility.md).
- The catalogue now has 27 official redirects. Servers on revoked builds such as 293.0.0 to 293.0.5 are served through the official redirect to 293.0.6; the revoked binaries are not built or published.
- `create-update-catalog.py` accepts `--version-base VERSION=URL` so that earlier engines keep their release URL. `prepare-engine-version.py` runs `git submodule sync`, which engines up to 293 need on CI because their NetSerializer submodule moved repositories.

## [0.13.0](https://github.com/jknpj/SS14-Android/releases/tag/android-host-0.13.0)

First release of the jknpj fork; see [validation](docs/current-validation.md).

- Supported engines are now 297.0.3  297.0.4  298.0.3  299.2.2  299.3.0 (exact upstream tags with the Android patch rebased onto each). The 17 engines of 0.12.0-dev are revoked upstream and are no longer published.
- New trust root: the engine channel Ed25519 key and the APK signing certificate were replaced by this fork's own (certificate SHA-256 `16df186a4fe8b7b0702170c7d34da09313d62398dc7eb089ce4ce933b7220c7e`). A package signed with a different key cannot be updated in place.
- The launcher refuses an engine version that the official engine manifest marks `insecure` (redirects included) and fails closed: the last good copy of the official manifest is saved, used for up to 7 days when a fetch fails, and without a usable copy the engine does not start.
- Update and catalogue URLs point at jknpj/SS14-Android (`updates` branch and Releases).
- The APK is built in Release mode (`debuggable` is false), as a plain APK without profiled AOT, signed with the fork's keystore (v2/v3). Version code 15.
- YamlDotNet 13.0.2 (GHSA-r5w3-c3gf-w53h) was replaced by 18.1.2 in the launcher patch.
- Added `scripts/verify-release.py` (static release checks, including the aapt2 exit code) and `--key-env` for signing engines without a key file. The managed-debugger shims (`libmscordbi.so`, `libmscordaccore.so`) are no longer packaged in Release APKs.
- The hub snapshot of engine versions was refreshed (22 December 2026).

## [0.12.0-dev](https://github.com/CibargStar/SS14-Android/releases/tag/android-host-0.12.0-dev)

- The APK contains the launcher, the loader and the runtime, with no bundled engines. The required version is downloaded on connection.
- The catalogue is refreshed before every connection: fixes to the same engine version are installed automatically, and the cache is checked by SHA-256. A failed download keeps the installed file.
- The APK update is checked on start-up and on returning to the hub, downloaded in the background and installed through the Android system confirmation. The update can be postponed.
- The lobby chat continues the right panel from the bottom, matches it in width and stays static.
- The launcher runs in full-screen mode; servers are shown as compact single-line rows.

## [0.11.0-dev](https://github.com/CibargStar/SS14-Android/releases/tag/android-host-0.11.0-dev)

- Compact search and server rows in the hub, an aligned account button, accounting for Android system bars and cutouts.
- The character editor is moved out of the lobby columns and takes the screen on the standard state switch.
- The lobby chat is pinned to the bottom without hiding or resizing; the in-game chat keeps its three modes.
- Actions, server information and the character preview are split into tabs. Credits and the music information are measured by their content without outer scrolling.
- Late Join: a window sized to the screen, original roles, department selection and two columns on a wide screen.

## [0.10.0-dev](https://github.com/CibargStar/SS14-Android/releases/tag/android-host-0.10.0-dev)

- The character editor takes the whole game area. The form's outer scroll is removed; long lists scroll inside their own sections.
- The original tabs, profile, colours, randomisation and files are available through section selection. The preview and save/reset stay visible.
- The character model is restored after the widgets are moved; rotation and profile changes use the original handlers.
- Lobby: a central block with the server name and readiness, separate server actions and chat, original panels and background.
- Hub: server rows on the original corner panels, quick favourites buttons, a full-size filter area and wrapping of actions on the home page.
- Fixed extra header height of the hidden standard tabs.

## [0.9.0-dev](https://github.com/CibargStar/SS14-Android/releases/tag/android-host-0.9.0-dev)

- The chat expand and hide buttons are swapped: expand on the left, hide on the right.
- The guidebook fits the screen; the table of contents collapses, and the document and the tree scroll by finger.
- Lobby: independent panels with scrolling, navigation on a narrow screen and the original server actions in a grid. The joystick is hidden, UI is available.
- The character list and the original editor are split into tabs; fields, roles and equipment are preserved.
- Launcher: a compact header, server rows with a large connect button, search at the top, filters and sign-in forms with scrolling.
- The **"Мобильный интерфейс игры"** (Mobile game interface) setting turns off the adaptation of the chat, menu, lobby and guidebook.
- Windows and popups are shown above the joystick; its touch area accounts for the selected scale.
- Unchanged sizes of the guide, lobby and joystick no longer trigger a layout recalculation.

## [0.8.1-dev](https://github.com/CibargStar/SS14-Android/releases/tag/android-host-0.8.1-dev)

- The chat is pinned flush against the top right corner, with no outer margins.
- Three chat modes: hidden (only the button to bring it back), minimal and full. On expanding, the last visible mode and the draft are kept.
- The original menu icons are centred on both axes, keeping proportions and button handlers.
- The chat and menu-collapse buttons fire on touch; hover tooltips for them are disabled.

## [0.8.0-dev](https://github.com/CibargStar/SS14-Android/releases/tag/android-host-0.8.0-dev)

- SS14-style mobile chat: compact/expanded modes, hiding, finger scrolling and a send button through the standard message handler. Channels, filters and history come from the server's original client.
- The overlay controls are reduced to the joystick and UI for settings/Debug.
- The original menu panel collapses; keyboard labels are hidden, icons and the original actions are preserved.
- The **"Мобильный чат и панель меню"** (Mobile chat and menu panel) checkbox enables the adaptation of supported server widgets; turning it off restores the original layout.

## [0.7.0-dev](https://github.com/CibargStar/SS14-Android/releases/tag/android-host-0.7.0-dev)

- The joystick returns to the centre and releases movement on release, cancellation and loss of the SDL_UP event: Android passes the list of fingers actually held.
- The original launcher fits the screen as a whole by uniform scaling; the window's outer scroll is removed, and lists keep their own scrolling.
- A Debug button is added to the UI menu: FPS, average frame time, game CPU, process and .NET memory, free device RAM. Metrics are collected only while the panel is open.

## [0.6.1-dev](https://github.com/CibargStar/SS14-Android/releases/tag/android-host-0.6.1-dev)

- Fixed a break between SDL touch events and the interface handler: in 0.6.0 it blocked all touches in the game, including the joystick.
- The integration check now sends real events through SDL_PushEvent and the standard GameController; it checks the joystick, the original settings button and camera gestures.

## [0.6.0-dev](https://github.com/CibargStar/SS14-Android/releases/tag/android-host-0.6.0-dev)

- Pinch and rotate of the camera with two fingers on the free game field.
- Gestures do not press items; UI and dragging keep their separate handling.
- The joystick accounts for camera rotation.
- Full-screen game mode on start and on focus restoration.
- The unused experimental hub is removed.

## [0.5.0-dev](https://github.com/CibargStar/SS14-Android/releases/tag/android-host-0.5.0-dev)

- A robust joystick: one finger, eight directions, a dead zone, releasing movement on loss of focus/capture.
- 16 exact versions of the Android engine and the official repair redirects in the catalogue.

## [0.4.0-dev](https://github.com/CibargStar/SS14-Android/releases/tag/android-host-0.4.0-dev)

- Automatic and manual interface scale, separate size and hiding of the touch buttons.
- Fixed DPI and pixel coordinates.
- The original SS14 icon for the APK.
