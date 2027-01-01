English | [Português (Brasil)](pt-BR/install.md) | [Русский](ru/install.md) | [Українська](uk/install.md) | [Polski](pl/install.md) | [Deutsch](de/install.md) | [Español](es/install.md) | [简体中文](zh-CN/install.md) | [Français](fr/install.md)

# Installation and controls

> **Status:** this fork's APK has been verified statically (signature, manifest, contents). The checklist at the end of this page is still to be done.

Requirements: Android 8 / API 26+, ARM64 or x86-64, internet access and free space for engines and content. The amount depends on the server. OpenDream (BYOND) games need an ARM64 phone and app 0.14.0 or later: [Playing OpenDream games](opendream.md). [Platform limitations](compatibility.md).

## Installation

1. Open [Releases](https://github.com/jknpj/SS14-Android/releases?q=android-host&expanded=true) and choose the latest `android-host-*`.
2. Download `arm64-coreclr.apk` for ARM64 or `x64-coreclr.apk` for x86-64.
3. Optionally check the signature: `apksigner verify --print-certs` must report the certificate SHA-256 digest `16df186a4fe8b7b0702170c7d34da09313d62398dc7eb089ce4ce933b7220c7e`. Allow installation from the browser/file manager and install the APK. A release with the same signature installs over the previous one. If Android reports a signature conflict with an older package, uninstall that package first (this deletes its data).
4. Open Space Station 14, sign in to your account, choose a server from the hub or enter an address.
5. Wait for the engine and content to download. There are no engines in the APK; on re-entry only changed packages are downloaded. A separate game archive and a local server are not needed.

If the engine version has not been ported yet, state the server and the requested version in an [issue](https://github.com/jknpj/SS14-Android/issues/new/choose).

## Updates

The launcher automatically checks for and downloads a new APK. Press **"Install update"** and confirm the installation in Android. **"Continue"** lets you postpone the update. Before every connection the required engine is checked and, if necessary, updated, including fixes to the same version. [Details](updates.md).

## Controls

- **Joystick:** available in the game; hidden in the lobby. Eight directions; on release or loss of focus the movement stops. Through **UI** you can change the scale and hide the joystick.
- **Moving the joystick (0.14.0; servers on engine 299.2.2 (served with 299.2.7), 299.2.7, 300.0.1 (served with 300.0.4) or 300.0.4, SS14 included):** rest a finger on the joystick without steering for about 0.6 seconds, until it turns gold, then drag it where you want it and lift your finger. The place is kept. SS14 servers and OpenDream games each remember their own place.
- **The UI button (0.14.0; engine 299.2.2 (served with 299.2.7), 299.2.7, 300.0.1 (served with 300.0.4) or 300.0.4):** a tap opens the display settings; dragging moves the button, and its place is kept. By default it is at the top centre on SS14 servers (where it has always been) and at the top left of the map in OpenDream games.
- **Reset positions (engine 299.2.2 (served with 299.2.7), 299.2.7, 300.0.1 (served with 300.0.4) or 300.0.4):** the display settings (the **UI** button) have a **"Reset joystick and UI button positions"** button (in Portuguese, "Restaurar as posições do direcional e do botão UI") that puts both back to their default places.
- **Camera:** two fingers on the free game field: pinch to zoom 1–4×, twist to rotate. The joystick accounts for the rotation, item selection accounts for the camera position. The server's visibility area is preserved.
- **Mobile interface:** the **"Mobile game interface"** checkbox in the launcher enables the [adaptation of the chat, menus, lobby, character editor and guidebook](mobile-ui.md). Turning it off restores the server's original UI the next time the game starts.
- **Full screen:** the system bars are hidden; after a swipe from the edge Android may show them temporarily.

The camera gesture starts outside windows, the HUD and buttons, as long as the first finger has not begun a game hold or drag. Hiding the joystick does not disable the gestures. The interface scale is also available in the launcher's section "In-game display and controls".

## Debug

Open **UI → Debug**. The panel shows FPS, average frame time, CPU of the game process, process memory (PSS), managed .NET memory and free/total RAM. It updates once a second, only while it is open.

CPU is normalised by core count: one busy core out of eight is about 12.5%. .NET memory is part of process memory; do not add it to PSS. The launcher runs as a separate process.

## Checking a new release

1. The hub works in full-screen mode; the system bars are hidden and the server rows are single-line. Check the account and favourites.
2. The game loads. The joystick stops the character on release, including while a second finger is held.
3. Debug updates its readings, closes and opens again.
4. The camera zooms and rotates; after rotating, movement and item selection work.
5. The guide fits the screen, closes and scrolls. In the lobby the chat is pinned to the bottom of the right column, flush with its edges and not hidden; actions, information and the character are available on tabs, and Credits and the track are not cut off. In the editor check section selection, colours, preview rotation, saving and reset; the form does not need horizontal scrolling.
6. Late Join fits the screen, departments switch, roles and restrictions are shown. The in-round chat switches between hidden, minimal and full modes. The menu collapses, icons are centred, buttons respond from the first touch. History, channels, filters, sending and the keyboard work.
7. After turning off the mobile UI and restarting the game, the server's original layout returns.
8. When minimised during movement, the character stops; after returning, full screen is restored. The keyboard opens and closes.

## Logs

A [report](https://github.com/jknpj/SS14-Android/issues/new/choose) needs the APK version, the device/Android, the server, the engine version, the steps and, optionally, a log. In the launcher open Options and use "Open log directory". Since 0.14.0 this opens a **"Share logs"** dialog that lists the optional extras (crash traces, the phone log, the web page log) before anything is built; then it builds a zip and opens the Android share sheet. [What is in the zip](share-logs.md). On an Android crash, `adb logcat` is also useful. **The zip always contains your SS14 account name and the server addresses (no password), and issues are public:** attach it only if you are fine with that, and remove personal data and addresses of private servers. Reports in Portuguese are welcome; see [Portuguese version](pt-BR/install.md).
