# Mobile game interface

The **"Мобильный интерфейс игры"** (Mobile game interface) checkbox in the launcher is on by default. On the next game start it replaces the layout of recognised server widgets. Turning it off restores the original UI; the joystick and the **UI** button are available regardless of the checkbox.

## Controls

In a round the chat is pinned flush against the top right corner. Three modes are available:

| Mode | Display |
| --- | --- |
| Hidden | Only the button to bring it back, in the corner |
| Minimal | A short history and the input line |
| Full | An enlarged history and the input line |

The expand button is on the left, the hide button on the right. The speech-bubble icon hides the chat and brings it back in the last visible mode, keeping the draft. The expand icon switches between the minimal and full modes. The history scrolls with one finger; a swipe does not activate links, and an ordinary touch fires on release. Channels, filters and sending use the server's standard handlers.

The arrow of the top menu collapses and expands the original buttons. Icons are centred with their proportions kept, and the key labels are hidden. The chat/menu toggle buttons act on touch, without hover tooltips. The overlay controls contain only the joystick and **UI** for the scale, hiding the joystick and Debug.

## Lobby and guidebook

- The lobby uses the server's original panels: on a wide screen they sit side by side, on a narrow one the "Lobby" and "Server" buttons are available.
- The lobby chat is pinned to the bottom of the right panel, flush with its edges and with no gap. On a narrow screen it continues the selected panel. Its size is constant; hiding and switching modes are not available. Channels, filters, input and sending stay original.
- Server actions, information and the character preview are split into tabs. AHelp, voting, settings and exit are available without scrolling the common block. Long server text scrolls inside the information tab. Credits and the music information take the height of their content.
- The character list and the editor open as separate tabs. The editor takes the whole game area; the profile, the original tabs, colours, randomisation and files are chosen in the list of sections. The preview and the save/reset buttons stay visible, and the form has no horizontal scroll. The original fields, roles, equipment and handlers are preserved.
- The guidebook takes the available area with a small margin. "Sections" toggles the table of contents; on a narrow screen it opens separately from the article. History, search and links stay server-side.
- Late Join fits the screen. Choosing a department filters the original categories; on a wide screen two columns are available. Icons, role restrictions, slot count, station selection and the manifest keep the server's handlers.
- The joystick is hidden in the lobby, and the UI button remains. Game windows and popups overlap the touch controls and receive their own touches.
- The checkbox in the launcher turns off the adaptation of all the listed screens on the next game start.

## How the adapter works

`MobileServerUiAdapter` in RobustToolbox works with the loaded widgets without changing the Content DLLs:

- The original `ChatBox` is placed in a mobile frame inside `UIScreen`. The registration is updated via `RemoveWidget` / `AddWidgetDirect`.
- The widget lookup and the `ChatWindowPanel → ChatBox` chain are preserved: links to characters find `IEntityLinkClickHandler` among the parents.
- The menu uses the original `MenuButton`s, textures and callbacks.
- The editor keeps the original fields, tabs and preview. After rebinding, the preview is refreshed through the original public `LoadPreview`: its `ExitedTree` removes the previous entity. Profile state and callbacks stay server-side.
- When the screen is disabled or unloaded, the parents, sizes, margins and labels are restored.

Contract: `ChatBox` / `ChatWindowPanel` with the original input, channels and filters; `GameTopMenuBar` / `MenuButton`. The fork's namespace is not pinned. Fully rewritten widgets need a separate adapter. For the lobby, `LobbyGui` / `LeftSide` / `RightSide` are recognised; for the editor, `CharacterSetupGui` / `CharEditor` and `HumanoidProfileEditor`; for the guidebook, `GuidebookWindow` / `TreeBox` / `SplitContainer`; for late join, `LateJoinGui` and the original `JobButton`s. On disabling, the original parents, order, sizes and styles are returned. Inventory, the PDA and other windows are not rebuilt by this setting.

[Automated checks](testing.md) · [Results and unverified scenarios](current-validation.md).
