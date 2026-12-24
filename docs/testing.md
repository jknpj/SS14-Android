# Testing

Commands are run from the root after [preparing the sources](building.md). [Results for the current release](current-validation.md).

## Automated checks

```bash
dotnet run --project tests/OriginalLauncher.Tests -p:AndroidLauncher=true -c Debug
dotnet run --project tests/AndroidDisplay.Checks -c Release
dotnet run --project tests/Thumbstick.Checks -c Release
dotnet run --project tests/CameraGesture.Checks -c Release
dotnet run --project tests/AndroidInput.Checks -c Release
python3 -m unittest discover -s tests -p 'test_*.py'
```

| Suite | Coverage |
| --- | --- |
| OriginalLauncher.Tests | App/ViewModel/SQLite, Android windows, dialogs, links/RID, engine signatures and installation, a fresh catalogue within one session, cache repair and preparation of APK updates; a headless hub with 180 local rows and five window sizes, quick favourites without expanding a row, original icons and the safe area of the system bars |
| AndroidDisplay.Checks | Scale, screen sizes, shared launcher/game settings |
| Thumbstick.Checks | Owner, dead zone, directions, release, camera accounting |
| CameraGesture.Checks | Pinch/rotate, thresholds, choice between UI and world, cancellation, presses/drags |
| AndroidInput.Checks | Pointer/finger ID matching, several fingers, release and cancellation |
| test_update_catalog.py | Official redirects, revoked targets, cycles and the catalogue |
| test_module_keys.py | Module catalogue keys the launcher merge ignores, module resolution, redirects |
| scripts/verify-release.py | Static release checks: APK certificate and v2/v3 schemes, `debuggable`, update URLs and pinned key, no old-maintainer strings (also inside the assembly store), no managed-debugger shims, aapt2 exit code, engine signatures, catalogue contents. Nothing is executed |

Checking a prepared delta covers exact bytes, version/source, corruption, limits and cancellation:

```bash
dotnet run --project tests/EnginePatch.Checks -p:AndroidLauncher=true -- \
  official.zip prepared.ss14patch android.zip 294.0.0
```

## Original client on Linux offscreen

`OriginalClient.VisualCheck` loads the signed Android engine through MobileLoader and the original Content.Client/Shared/Shared.Database. It needs the `SS14.Client.zip` matching the version, the Linux libraries SDL3/OpenAL/FreeType and Mesa EGL/GLES.

```bash
export SDL_VIDEODRIVER=offscreen EGL_PLATFORM=surfaceless ALSOFT_DRIVERS=null
export SS14_CHECK_INPUT=1 SS14_CHECK_CAMERA=1 SS14_CHECK_THUMBSTICK=1
export SS14_CHECK_HUD=1 SS14_CHECK_LOBBY=1 ROBUST_ANDROID_MOBILE_UI=true
dotnet run --project tests/OriginalClient.VisualCheck -p:AndroidLauncher=true -- \
  engine.zip SIGNATURE_HEX public.pem SS14.Client.zip native-dir artifacts/visual
```

| Area | Checks |
| --- | --- |
| Input | Native `SDL_PushEvent → Clyde → GameController → UI/InputManager`, joystick down/motion/up, lost SDL_UP, second finger, repeated pointer ID, the original Options button |
| Camera | Projection, rotation, item selection, Eye/FOV preservation, an ordinary tap without an accidental click during a gesture |
| HUD | The original DefaultGameScreen, three chat modes, corner anchoring, icons, action on down with no repeat on up/tooltips, swipe without a click, submit, draft, widget lookup/ancestor handler and UI restoration |
| Lobby and guidebook | Original panels, window/close-button bounds, narrow layout, table of contents, touch scrolling, fixed chat under the right panel, full footer, standard lobby switching, full-screen editor and original profile, section selection via native popup, width-limited fields/colours, preservation of the preview entity and rotation, character tabs, restoration of order and parents on disabling, no reset of the guide layout on an update without changes |
| Late Join | Original roles and restrictions, window/close bounds, department selection by touch, slot count, the server rebuilding the list again |
| Debug | Opening by an SDL press, FPS/CPU/memory measurement, polling stops after closing |

The map and eye are created in a fixture. A direct `UI.TouchFinger` call does not replace the native chain: it skips event subscription errors. HUD submit is checked without a network send; IME, messages and popups are additionally checked on a phone.

## Android and runtime

- `tests/OriginalClient.Smoke` checks module loading and the handshake. `scripts/stage-game-smoke.py` moves the fixture to a rooted userdebug emulator. The game Activity stays private; an ordinary phone does not need this method.
- `bash scripts/run-probe.sh` checks DynamicMethod, Expression.Compile, external DLLs of different versions and upstream NetSerializer. The Android variant is a separate APK, `src/RuntimeProbe.Android`, and `scripts/stage-android-fixtures.sh`.
- [Checklist on a device](install.md). In a report state the environment and exact version: pure .NET, Linux, emulator or phone. A check of the previous APK does not confirm the new one.
