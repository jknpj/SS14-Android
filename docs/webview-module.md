# Android WebView module

OpenDream mode needs `Robust.Client.WebView`. The official engine has no
Android build of it, so the app ships its own: an Android backend that draws
an off-screen `android.webkit.WebView` into a texture.

## Pieces

- **Host glue (in the APK):** `AndroidWebViewHost.cs`. Renders each view in a
  VirtualDisplay + Presentation into an ImageReader, injects input (one-finger
  drag scrolls, tap clicks), and publishes delegates through
  `AppDomain.SetData("SS14_ANDROID_WEBVIEW")`.
- **Module (downloaded):** `tools/webview-module/`. A BCL-only
  `Robust.Client.WebView.dll` built from pristine engine sources plus
  `Android/WebViewManagerAndroid.cs`. It talks to the host only through those
  delegates. It starts text input only when the page's focused element is
  editable.
- Build: `scripts/build-webview-module.sh <engine-version> <outdir>` (CI:
  the "Build Android WebView module" workflow) prepares the engine sources
  like the engine build, builds the engine, and runs
  `tools/webview-module/build-module.py` with `ROBUST_WEBVIEW_SRC` (the
  engine's `Robust.Client.WebView` sources) and `ROBUST_ENGINE_DIR` (the
  built assemblies it compiles against). It builds against the engine tree that is shipped (the shim is applied by default). `tools/package-module.py` zips and signs it (Ed25519, the pinned
  engine key; the key comes from an environment variable, never from disk). A release module is built from this recipe
  (`scripts/build-webview-module.sh`, also run by the `build-webview-module.yml` workflow) and signed locally with the engine key,
  the same way as the engine packages.

## How the module reaches users

### Development builds today

In a build with `DEVELOPMENT` code, the [DEV] tab has a module manifest URL.
`GetEngineModuleManifest` fetches it over http(s) and merges only the
`android-*` entries of `Robust.Client.WebView` for versions the official
manifest already lists. Plain http is allowed for that one package. 

### Public builds

`update-sources.json` has a `moduleManifest` address (HTTPS only). On Android,
`GetEngineModuleManifest` fetches it and merges it with the same narrow rules:

- only `android-*` platform entries of `Robust.Client.WebView`;
- only for versions the official `modules.json` lists;
- URLs must be HTTPS; `insecure` and `redirect` stay the official values;
- the zip must hold exactly `Robust.Client.WebView.dll`;
- the bytes are verified against the pinned Ed25519 key.

If the catalogue is missing, invalid or times out, the official manifest is used
and a warning is logged. A server that requires the module then fails with
"no module for platform"; the game itself still starts.

### What the catalogue needs

A `modules.json` in the `updates` branch, next to `engines.json`:

```json
{
  "modules": {
    "Robust.Client.WebView": {
      "versions": {
        "<version key the engine requests>": {
          "platforms": {
            "android-arm64": { "url": "https://.../Robust.Client.WebView_android-arm64-N.zip",
                               "sha256": "<64 hex>", "sig": "<128 hex>" },
            "android-x64":   { "url": "...", "sha256": "...", "sig": "..." }
          }
        }
      }
    }
  }
}
```

- The package files need a stable HTTPS home (for example release assets).
- A new module build may keep the version key: the launcher records the
  installed package hash and reinstalls when the catalogue hash differs. Use a
  new file name per build.
- The module must be published under a key that the official `modules.json` lists. The launcher
  merge ignores any other key without an error, so the module is never installed.
- `288.1.0` is the single slot for the Android module. It serves whichever engine OpenDream
  currently gets (now 300.0.4), so a new OpenDream engine needs a rebuilt module and a catalogue
  update of that entry. Older shim engines (299.2.7) keep working but without web pages.
- The module disables itself on any other engine than the one it was built for (see below).
- Nothing here is published by the repository build; publishing is a
  separate, explicit step.

## Safety rules built in

- **One engine only.** The module key (`288.1.0`) is requested by servers on any
  engine from 288, but the DLL is compiled against one engine. At startup it
  compares the `Robust.Client` version it references with the running one; on
  any other engine it logs a warning and uses the headless dummy.
- **Dead renderer.** When Android kills the WebView renderer, the host removes
  and tears down that view and tells the module, which recreates the control (up
  to 3 times). A dead WebView is never used again.
- **Log cap.** `wvhost.log` is written by a background thread and rotated to
  `wvhost.log.1` at 1 MiB; page console output is limited to 200 lines per view.
- **View cap.** At most 8 live web views. Beyond that creation is refused, a
  warning is logged and the control stays blank. A view nobody draws stops
  capturing and releases its frame copy.
