English | [Português (Brasil)](pt-BR/opendream.md) | [Русский](ru/opendream.md) | [Українська](uk/opendream.md) | [Polski](pl/opendream.md) | [Deutsch](de/opendream.md) | [Español](es/opendream.md) | [简体中文](zh-CN/opendream.md) | [Français](fr/opendream.md)

# Playing OpenDream games

Since 0.14.0 the app can join BYOND games that run on [OpenDream](https://github.com/OpenDreamProject/OpenDream) servers, for example vgstation13. This is unofficial and not affiliated with OpenDream, BYOND or Space Wizards. OpenDream itself is still developing, so some games or features may not work.

## What you need

- **App 0.14.0 or later.** Older apps stop with "This server requires additional functionality that is not yet supported on your current platform".
- **An ARM64 phone.** The web page module is built for ARM64 only, so x86-64 builds (emulators) cannot join OpenDream games.
- **A server on engine 300.0.1 (OpenDream's pin).** Since 1 January the app serves it with the fixed 300.0.4, which has the same single-window shim and a rebuilt web view module. The app downloads it automatically. [Supported engines](compatibility.md).
- Internet access. The first connection downloads engine 300.0.4, then the web view module, then the game content. This can take a while.

## How to play

1. Open the app, sign in as usual and choose the server (from the hub or by address).
2. Wait for the downloads. Nothing needs switching on: the app notices that the game is an OpenDream game and turns on the mode described below.
3. Play with the joystick, taps and the keyboard. Windows of the game's interface open as panels (see below).

## What is different in an OpenDream game

- **One window.** Android shows one window, so the game's pop-up windows (the `browse()` windows, the game's own panels, tgui windows) open as panels on top of the game. A panel can be moved by its title bar, resized by its edges, closed, or **minimised**: a minimised panel goes to a tab bar at the bottom of the screen, and tapping its tab brings it back. A panel is never larger than 90% of the screen, even if the game asks for more. A panel always keeps its bar, even if the game asked for a window without a title bar, because on a phone the bar is the only way to move, minimise or close it.
- **Web pages.** HTML and tgui pages are drawn by Android's WebView, through a small module that the app downloads and verifies (see [how it works](webview-module.md)). One finger scrolls, a tap clicks. At most 8 pages are open at once; if Android reclaims a page's renderer, the page is rebuilt (up to 3 times).
- **Keyboard.** The soft keyboard opens only when you tap a text field (the chat bar, a form field on a page). When the game moves keyboard focus by itself, for example after a click on the map, the keyboard stays closed.
- **Joystick.** The joystick presses the **arrow keys**, which is what BYOND games move on (W/A/S/D only work in their "hotkey mode"). Its default place is the bottom left corner of the map. Two arrows are held for a diagonal.
- **2.5D view.** On servers that have a 2.5D view, drawing is limited on phones so it stays playable; see the table below.

## Server-side changes

A lot of this depends on the OpenDream **client** code that the server sends to players, so only the server's operator can add it. The OpenDream client changes mentioned here are not in upstream OpenDream yet. The app still connects and plays against a server that lacks them, with these differences:

| Feature | Without the client changes | With them |
| --- | --- | --- |
| Moving a window with `winset pos` | Popups open centred and cascaded. You can still move a panel by its bar. | The position is applied (a command of the Android engine), so the game can place windows. |
| Dragging tgui windows by their own header | Does not work: `winget` keeps answering the skin's position, so tgui never moves on from it. Use the panel bar instead. | Works: `winget` returns the stored position. |
| `browse()` `titlebar` option | Ignored. A tgui window with its own title bar also gets the panel bar with a caption. | The window is made without a title bar; the panel still keeps its slim bar, with no caption. |
| `browse()` `can_resize` option | Ignored. Every panel can be resized. | Also ignored: the engine cannot stop a window being resized, so every panel can be resized. |
| `cef_to_byond` (how tgui sends calls) | tgui still works through `byond://` links, but calls that arrive in quick succession can replace each other, and very long ones (2048 characters or more) can be cut off, so some UI actions may be dropped. | Calls are sent one after another, in order, and none is lost. |
| Alert dialogs | They appear, but can be cramped (text cut off at the edge) or hard to read in a dark skin. | Measured in the skin's font and painted with the skin's background. |
| Page titles of `browse()` windows | The panel bar shows no page title. | The bar shows the page's title (a title from the skin or a `winset` still wins). |
| 2.5D view quality cap | The 2.5D view draws at full scale, which can be too slow on a phone. | On phones it is drawn at no more than 1 pixel per icon pixel. The setting is `opendream.view3d_max_scale`; 0 means no limit. |

If a window behaves oddly on your server, ask its staff whether the server has the OpenDream client changes.

## Known limits

- Only engine 299.2.7 or 300.0.4 and only ARM64 (see above). Servers on other engines show the usual "not available" message or work without web pages. Servers still on 299.2.x join without web panels until they update: the web view module is now built for 300.0.4.
- Everything in an OpenDream game depends on the server's code. Report problems with a [device report](https://github.com/jknpj/SS14-Android/issues/new?template=device-report.yml) or a [bug report](https://github.com/jknpj/SS14-Android/issues/new/choose), and read [Share logs](share-logs.md) before attaching a log.
- The movable joystick and UI button of 0.14.0 are in engine 299.2.7 or 300.0.4, so they work on every server that uses one of them, SS14 servers included; see [Installation and controls](install.md).
