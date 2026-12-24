"""Build the Android WebView module (Robust.Client.WebView.dll) from the prepared engine sources.

Environment: ROBUST_WEBVIEW_SRC (the engine's Robust.Client.WebView source folder), ROBUST_ENGINE_DIR (built engine
assemblies). Touches only tools/webview-module/{src,obj,bin} and the output dir. The CEF code is dropped; the manager picks the
Android backend when the APK host published its bridge, and falls back to the headless dummy otherwise.
"""
import os, pathlib, shutil, subprocess, sys

here = pathlib.Path(__file__).resolve().parent
# Pristine Robust.Client.WebView sources of the engine version being built (set ROBUST_WEBVIEW_SRC).
pristine = pathlib.Path(os.environ['ROBUST_WEBVIEW_SRC'])
out = here / 'src'
if out.exists():
    shutil.rmtree(out)
out.mkdir(parents=True)
for p in pristine.rglob('*.cs'):
    rel = p.relative_to(pristine)
    if rel.parts[0] in ('Cef', 'obj', 'bin'):
        continue
    (out / rel).parent.mkdir(parents=True, exist_ok=True)
    shutil.copyfile(p, out / rel)
shutil.copytree(here / 'Android', out / 'Android')


def sub(rel, old, new):
    p = out / rel
    t = p.read_bytes().decode('utf-8')
    nl = '\r\n' if '\r\n' in t else '\n'
    old = old.replace('\n', nl)
    new = new.replace('\n', nl)
    assert t.count(old) == 1, (rel, old, t.count(old))
    p.write_bytes(t.replace(old, new).encode('utf-8'))


sub('IWebViewControl.cs', 'using Robust.Client.WebView.Cef;\n', '')
sub('WebViewManager.cs', 'using Robust.Client.WebView.Cef;\n', '')
sub('WebViewManager.cs',
    '            if (mode == GameController.DisplayMode.Headless || cfg.GetCVar(WCVars.WebHeadless))\n'
    '                _impl = new WebViewManagerHeadless();\n'
    '            else\n'
    '                _impl = new WebViewManagerCef();\n',
    '            // Android build: no CEF. Use the Android WebView backend if the APK host published its bridge\n'
    '            // (AppDomain data), otherwise the headless dummy.\n'
    '            var bridge = Robust.Client.WebView.AndroidImpl.HostBridge.TryGetForThisEngine();\n'
    '            if (mode != GameController.DisplayMode.Headless && !cfg.GetCVar(WCVars.WebHeadless) && bridge != null)\n'
    '                _impl = new Robust.Client.WebView.AndroidImpl.WebViewManagerAndroid(bridge);\n'
    '            else\n'
    '                _impl = new WebViewManagerHeadless();\n')
print('sources ok')

engine_dir = os.environ['ROBUST_ENGINE_DIR']  # directory with the built Robust.Client.dll of the same engine
if not engine_dir.endswith(('/', os.sep)):
    engine_dir += '/'
dotnet = subprocess.run(['dotnet', 'build', str(here / 'Robust.Client.WebView.csproj'), '-c', 'Release', '-o', str(pathlib.Path(sys.argv[1])),
                        f'-p:EngineDir={engine_dir}', '-p:ContinuousIntegrationBuild=true', f'-p:PathMap={here}=/webview-module'],
                        capture_output=True, text=True)
print(dotnet.stdout[-3000:])
print(dotnet.stderr[-2000:])
sys.exit(dotnet.returncode)
