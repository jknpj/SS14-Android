#!/usr/bin/env bash
# Builds the unsigned Android Robust.Client.WebView module for one engine version, from the same patched engine
# sources the engine package is built from. Signing is a separate, external step (tools/package-module.py).
# Usage: scripts/build-webview-module.sh <engine-version> <output-dir>   e.g. 299.2.2 out/module
set -euo pipefail
cd "$(dirname "$0")/.."
version="${1:?engine version}"
out="$(realpath -m "${2:?output dir}")"
# WITH_SHIM=1 builds against the single-window shim variant of the engine (engine/versions/<version>-shim).
shim=()
suffix=
if [ "${WITH_SHIM:-0}" = "1" ]; then shim=(--with-shim); suffix=-shim; fi
python3 scripts/prepare-engine-version.py "$version" "${shim[@]+"${shim[@]}"}"
src="$(pwd)/engine/versions/$version$suffix"
dotnet build "$src/Robust.Client/Robust.Client.csproj" -c Release -p:FullRelease=True -p:TargetOS=Android -m:1 --nologo
client=$(find "$src" -path '*/bin/*' -name Robust.Client.dll -print -quit)
test -n "$client" || { echo 'Robust.Client.dll not found after the engine build' >&2; exit 1; }
export ROBUST_WEBVIEW_SRC="$src/Robust.Client.WebView"
export ROBUST_ENGINE_DIR="$(dirname "$client")"
mkdir -p "$out"
python3 -I tools/webview-module/build-module.py "$out"
echo "Unsigned module: $out/Robust.Client.WebView.dll"
