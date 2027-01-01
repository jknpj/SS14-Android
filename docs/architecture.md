# Architecture

```mermaid
flowchart LR
    Hub[Official hub / server address] --> Launcher["SS14.Launcher<br/>Avalonia Android"]
    Launcher --> Catalog[Android engine catalogue]
    Catalog --> Engine[Exact RobustToolbox version]
    Launcher --> Content[Server content]
    Engine --> Loader[SS14.Loader]
    Content --> Loader
    Loader --> Game["Process :game<br/>SDL3 / GLES / CoreCLR"]
```

## Sources

| Part | Location | Purpose |
| --- | --- | --- |
| SS14.Launcher | `upstream/SS14.Launcher` | XAML, ViewModels, authorisation, hub, SQLite, content and loader |
| RobustToolbox | `engine/RobustToolbox` | Rendering, input, resources, network, serialization and sandbox |
| Android host | `src/SS14.Android` | Activity, intents, native dependencies, lifecycle |
| Adaptations | `patches/` | Changes to the pinned upstream sources |
| Delivery | `scripts/`, `updates/`, `.github/workflows/` | Build, signing and publishing |
| Diagnostics | `tests/`, `probes/`, `src/RuntimeProbe.*` | Code and runtime checks |

The launcher is pinned at `18fa9830576023595bffb417b0eaeb929fee5934` (0.40.4), RobustToolbox at `160be31f57129c24c1715b873b92f14d028de8b8`. The published engines are built from their own exact tags: 294.0.1 is `cdf8d1258e8f9117b6a74fa80132143350250f16`. The base submodule includes a later Windows packaging fix. The currently supported engines (284.0.15  289.0.16  291.0.13  293.0.12  297.0.9  298.0.8  299.1.7  299.2.7  299.3.5  300.0.4) are built from their own exact tags with a per-version rebase of the base patch (`patches/engine-versions/`).

Server content is downloaded by the launcher's standard mechanism and is not part of the APK. The game runs separately from the launcher so that the game runtime is released on exit.

## Loading and updates

| Layer | Delivery and verification |
| --- | --- |
| APK | GitHub Releases; SHA-256, package ID, version code and the same certificate before the Android installer |
| Engine | Exact Android build from the HTTPS catalogue; SHA-256 and Ed25519 with a key pinned in the APK |
| Content | The launcher's standard mechanism for the chosen server |

The catalogues are kept in the `updates` branch, the binaries in Releases. Official repair redirects replace revoked versions with permitted ones, and the launcher refuses a version the official manifest marks `insecure`, failing closed when the manifest cannot be fetched and no copy younger than 7 days is saved ([revocation](updates.md#revocation)). Engine packages are signed with this fork's Ed25519 key, not with the official SS14 key ([trust model](../README.md#trust-model)). The IL verifier and sandbox are preserved, including in Debug; the host provides the runtime PE metadata to the verifier.

The experimental auto-patch applies a signed binary delta to a known official ZIP and obtains the exact bytes of the prepared Android package. New unknown versions still require porting and building.

## Input and interface

SDL's mouse synthesis from touch is disabled: the controller routes single touches to the original InputManager after gesture recognition. Windows, modal dialogs and overlays do not start the camera gesture.

The `IEye` wrapper applies zoom 1–4 and rotation to rendering and to the inverse coordinate transform. The server's EyeComponent, FOV and light are preserved; the joystick accounts for rotation.

Through the AppDomain, the host passes a snapshot of the active Android pointers (`pointer ID + 1`, as in SDL). Checking the joystick owner against the snapshot prevents movement after a lost SDL_UP. A separate callback provides the CPU/PSS/RAM of the open Debug panel. Old hosts without the callbacks keep SDL input but do not get this extra check or the Android metrics.

The `MobileUi` setting is passed through `ROBUST_ANDROID_MOBILE_UI` to the [mobile interface adapter](mobile-ui.md), which works with the server's original widgets.

The launcher uses the original Avalonia ViewModels and commands. The mobile layout is measured against the available screen; uniform scale-down remains as a fallback below 480×240. Server rows are rebuilt from the original cells, and lists keep virtualisation and their own scrolling.

The lobby, editor and guidebook are adapted with Robust's standard `ScrollContainer`, `GridContainer`, `Button` and containers. Original widgets are moved as a whole; when disabled, the parents, order and layout properties are restored. Content DLLs are not changed.

## Independent updates

The APK contains no engines. AndroidUpdates fetches the online catalogues and prepares the APK update; before every connection the original EngineManager selects the signed Android package, checks the cache and atomically installs same-version fixes. CoreCLR, the loader and the native libraries stay in the APK. [Mechanism and publishing](updates.md).
