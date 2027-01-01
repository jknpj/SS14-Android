# Android platform patches

I keep the Android changes as patches against the official sources pinned by the submodules.

| Patch | Base | Preparation |
| --- | --- | --- |
| `launcher-android-platform.patch` | SS14.Launcher `18fa9830576023595bffb417b0eaeb929fee5934` | `bash scripts/prepare-original-launcher.sh` |
| `robust-android-platform.patch` | RobustToolbox `160be31f57129c24c1715b873b92f14d028de8b8` | `bash scripts/prepare-engine.sh` |
| `engine-versions/286.0.2.patch` | Exact Robust `v286.0.2`, atlas/serialization API of this branch | `python3 scripts/prepare-engine-version.py 286.0.2` |
| `engine-versions/*.patch` | Families of exact upstream versions | `python3 scripts/prepare-engine-version.py VERSION` |
| `engine-versions/{284.0.15,289.0.16,291.0.13,293.0.12,297.0.9,298.0.8,299.1.7,299.2.7,299.3.5}.patch` | The nine supported versions (point releases of 1 January 2027). Each is the patch of the version it replaces with one hunk adapted: upstream rewrote the UTF-8 fast path of `Robust.Shared/Log/ConsoleLogHandler.cs`, so our Android log branch (`if (OperatingSystem.IsAndroid())`) is still in front and the fast path now calls upstream's `WriteUtf8`. Every other hunk is unchanged; `git apply --check` passes with no offsets and no fuzz | `python3 scripts/prepare-engine-version.py VERSION` |
| `engine-versions/300.0.4.patch` | The new 300 line: `299.2.7.patch` with the two `shadow-depth` shaders ported. Upstream rewrote the same degenerate-edge handling, so `shadow-depth.frag` is now upstream's and `shadow-depth.vert` keeps only our `highp` on the `fragControl` varying and the zero-length guards for `pA` and `pB` (a light centre on a vertex, where `atan(0, 0)` is undefined on GLES). Every other hunk is unchanged; `git apply --check` passes with no offsets and no fuzz | `python3 scripts/prepare-engine-version.py 300.0.4` |
| `engine-versions/{284.0.12,289.0.13,291.0.10,293.0.9,297.0.6,298.0.5,299.1.4,299.2.4,299.3.2}.patch` | The nine point releases of 25 December 2026, revoked on 1 January 2027; kept as the source of the patches above and for reference | `python3 scripts/prepare-engine-version.py VERSION` |
| `engine-versions/{284.0.11,289.0.12,291.0.9,293.0.8,297.0.5,298.0.4,299.1.3,299.2.3,299.3.1}.patch` | The nine point releases of 24 December 2026, revoked again on 25 December; kept as the source of the copies above and for reference | `python3 scripts/prepare-engine-version.py VERSION` |
| `engine-versions/{284.0.10,289.0.10,291.0.7,293.0.6,297.0.3,297.0.4,298.0.3,299.1.1,299.2.1,299.2.2,299.3.0}.patch` | The patches of the 11 versions revoked on 24 December 2026, kept as the source of the copies above and for reference; the official revocation blocks using them on Android. 297.0.3, 297.0.4, 298.0.3, 299.2.2 and 299.3.0 are `robust-android-platform.patch` rebased onto each exact tag with `git apply --3way`; 289.0.10, 291.0.7 and 293.0.6 come from it directly, 299.1.1 and 299.2.1 from the 299.3.0 patch, 284.0.10 from the 283.1.5 family patch | `python3 scripts/prepare-engine-version.py VERSION` |

Single-window shim (`engine-versions/299.2.2-single-window-shim.patch`, copied unchanged as `299.2.3-single-window-shim.patch`, `299.2.4-single-window-shim.patch`, `299.2.7-single-window-shim.patch` and `300.0.4-single-window-shim.patch`
for the point releases 299.2.3, 299.2.4, 299.2.7 and 300.0.4 (it applies on top of `300.0.4.patch` with two line offsets); the Android patches `299.2.3.patch` and `299.2.4.patch` are copies too, `299.2.7.patch` has the adapted log hunk above): applied on top of the Android patch by
`prepare-engine-version.py` for these five versions only, that is, for the versions that have a `*-single-window-shim.patch` (`--no-shim` opts out); `verify-release.py` derives the expected shim from the same files. Contracts other code relies on, so do not rename them:

- The cvar `mobile.ui_button_position` exists only in the shim engine; OpenDream's client detects a phone by that cvar.
- The console command `oswindowpos <window id> <x> <y>` is registered only while the shim is active; OpenDream checks `AvailableCommands`.
- The shim is active on Android only while an OpenDream game runs; `ROBUST_ANDROID_SINGLE_WINDOW=always|never` overrides that for development.
- Rollback: pointing the catalogue back to a 299.2.7 package without the shim fails the shim check of `verify-release.py`; pass `--rollback`. Revoked packages such as 299.2.2 cannot be used for a rollback, because the launcher refuses a version that the official manifest marks `insecure`.

Security patch (`engine-versions/security-uriopener.patch`): applied to every version by `prepare-engine-version.py`, on top of the
Android patch and the shim, with a three-way fallback; a tree that already has the change (a newer upstream tag) is left alone. The 1 January tags carry a refined form (the `AbsoluteUri` string is copied too), so the check accepts a tree in which `UriOpener` builds the plain `Uri` from `AbsoluteUri`, `DoOpen` takes the url string and `Sandbox.yml` blocks `Uri` inheritance. It is
the upstream commit `b52667a511f1c133ff63ad43b100f423c7725fe7` ("Security fixes", 2026-12-24) unchanged: `IUriOpener` builds a plain
`Uri` from `AbsoluteUri`, checks the scheme again on it and starts only that string, and `Sandbox.yml` has
`Uri: { All: True, Inherit: Block }` so content cannot subclass `Uri`. `verify-release.py` fails an engine package whose embedded
`Sandbox.yml` still has the old line (`--allow-unfixed-uri` only to inspect an old package).
`patches/engine-tests/AssemblyTypeCheckerUriTest.cs` is the matching engine test: copy it to `Robust.Shared.Tests/ContentPack/` of a
prepared engine (299.x, .NET 10) and run `dotnet test Robust.Shared.Tests --filter AssemblyTypeCheckerUriTest`. It builds a small
assembly with a class that derives from `Uri` and expects the sandbox type check to reject it.

Launcher: Avalonia single-view lifetime, Android windows/dialogs, storage, intents and updates on top of the original XAML, ViewModels and services.

Engine: SDL/GLES, shaders, touch, scale and camera gestures. The loader, API/network, IL verifier, sandbox, lighting and FOV are preserved. JNI/Activity and native library packaging are in `src/SS14.Android` and `scripts/build-native-*.sh`.

A version-family patch number denotes the base; each target version must be checked separately. The 264.0.15 patch is work material; that engine is not published. [Released versions](../docs/compatibility.md).

## Sources and licences

Initial mobile adaptation: [SolomonNumb1/space-station-14-mobile](https://github.com/SolomonNumb1/space-station-14-mobile/tree/87fe4c76c638b9fee3be9008f06cb9b94c213e62), `patches/mobile.patch`, MIT. The initial Android/native work is by SolomonNumb1; multitouch and scrolling by Ixee24. The licence is kept in [mobile-MIT-LICENSE](mobile-MIT-LICENSE).

The upstream launcher licence is kept in [launcher-upstream-LICENSE.txt](launcher-upstream-LICENSE.txt). RobustToolbox, game assets, NetSerializer and native dependencies keep their own licences in the source trees; the native build scripts copy them next to the libraries. Icon: AftrLite, CC-BY-SA-4.0, [attribution](../src/SS14.Android/Assets/ss14-icon-attribution.txt).

## Updating patches

Modify the prepared submodule, include new files via `git add -N`, export a diff against the official HEAD and verify on a clean tree. Check the narrowing of optional API context on several exact versions. [Contribution rules](../CONTRIBUTING.md).
