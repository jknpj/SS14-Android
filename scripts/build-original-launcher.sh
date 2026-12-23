#!/usr/bin/env bash
set -euo pipefail
cd "$(dirname "$0")/.."
bash scripts/prepare-original-launcher.sh
# Public APKs are FullRelease builds: the launcher's DEVELOPMENT-only code (Development tab, engine override,
# [DEV] pointers) is compiled out. A test APK has to opt out explicitly: pass --dev (or set SS14_DEV_BUILD=1).
dev="${SS14_DEV_BUILD:-0}"
passthrough=()
for argument in "$@"; do
  if [ "$argument" = "--dev" ]; then dev=1; else passthrough+=("$argument"); fi
done
if [ "$dev" = "1" ]; then
  echo 'DEV build: DEVELOPMENT code is compiled in. Do not publish this APK.' >&2
  flavour="-p:FullRelease=False"
else
  flavour="-p:FullRelease=True"
fi
# Release by default (not debuggable). Set SS14_BUILD_CONFIGURATION=Debug only for emulator fixtures.
dotnet build src/SS14.Android -c "${SS14_BUILD_CONFIGURATION:-Release}" -p:AndroidLauncher=true "$flavour" \
  -p:ContinuousIntegrationBuild=true "-p:PathMap=$(pwd)=/src" \
  -t:SignAndroidPackage ${passthrough[@]+"${passthrough[@]}"}
