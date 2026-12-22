#!/usr/bin/env bash
set -euo pipefail
cd "$(dirname "$0")/.."
bash scripts/prepare-original-launcher.sh
# Release by default (not debuggable). Set SS14_BUILD_CONFIGURATION=Debug only for emulator fixtures.
dotnet build src/SS14.Android -c "${SS14_BUILD_CONFIGURATION:-Release}" -p:AndroidLauncher=true -t:SignAndroidPackage "$@"
