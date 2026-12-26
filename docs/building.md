# Building from source

The APK is built by GitHub Actions on Ubuntu (the native libraries are built by bash scripts). Engines and the launcher checks can also be built on a Windows host, as the maintainer does; see [Windows host notes](#windows-host-notes). Tool versions and commands: [.github/workflows/android-client.yml](../.github/workflows/android-client.yml).

## Tools

- .NET SDK from [global.json](../global.json): 10.0.403; Android workload 36.1.2.
- JDK 21, Android SDK platform/build-tools 36.
- Android NDK r27c, **27.2.12479018**. Do not automatically pick the newest NDK.
- Git, Python 3, OpenSSL, CMake, Ninja, make, curl, unzip and autotools for libsodium.
- About 30 GB for sources, native builds, NuGet and the APK.

```bash
git clone --recurse-submodules https://github.com/jknpj/SS14-Android.git
cd SS14-Android
dotnet workload install android --skip-manifest-update
export ANDROID_HOME=/absolute/path/android-sdk
export JAVA_HOME=/absolute/path/jdk-21
export ANDROID_NDK_HOME="$ANDROID_HOME/ndk/27.2.12479018"
export SS14_ANDROID_ABI=arm64-v8a
```

The SDK platform, build-tools and NDK must be installed via `sdkmanager`. For x64 use `SS14_ANDROID_ABI=x86_64` and `RuntimeIdentifier=android-x64` below.

## Native libraries for the APK

```bash
bash scripts/prepare-original-launcher.sh
bash scripts/build-native-sdl.sh
bash scripts/build-native-libraries.sh
bash scripts/build-native-sodium.sh
```

The scripts use the pinned native sources and the RobustToolbox patch. A repeat run recognises an applied patch; foreign changes in the submodule are kept.

## APK

```bash
bash scripts/build-original-launcher.sh \
  -p:AndroidSdkDirectory="$ANDROID_HOME" \
  -p:JavaSdkDirectory="$JAVA_HOME" \
  -p:RuntimeIdentifier=android-arm64 -p:UseMonoRuntime=false
```

Result: `src/SS14.Android/bin/Release/net10.0-android/android-arm64/*-Signed.apk`. The script builds in **Release** by default (not debuggable); set `SS14_BUILD_CONFIGURATION=Debug` only for the emulator fixtures in [testing](testing.md). The script passes `AndroidLauncher=true` for restore and for building dependent projects.

The `-Signed.apk` of a Release build is signed with the throwaway Android debug certificate of the build machine. It is a development artifact: re-sign it with the release keystore as described in [releasing](releasing.md). Verify it with `python scripts/verify-release.py` (certificate, v2/v3 schemes, `debuggable`, strings).

Release APKs use the experimental CoreCLR .NET 10; `UseMonoRuntime=true` enables diagnostic Mono. AOT, ReadyToRun, the interpreter and trimming are disabled so that server DLLs can be loaded and code generated at run time (ReadyToRun is off because the Android assembly pipeline cannot rewrite R2R images in a CoreCLR Release build).

## Building the engine separately

The APK does not require the engine to be built beforehand and does not include packages from `artifacts/engines`. The engine channel key pinned in the APK is `updates/android-engine-public.pub` (this fork's key; its private half is not in the repository).

```bash
bash scripts/build-engine.sh
```

For a local build, create your own Ed25519 key in a new file. The private key is not added to Git.

```bash
mkdir -p .keys
chmod 700 .keys
test ! -e .keys/local-engine.pem && \
  openssl genpkey -algorithm ED25519 -out .keys/local-engine.pem
chmod 600 .keys/local-engine.pem
python3 scripts/package-android-engine.py --key .keys/local-engine.pem --version 299.3.2
```

The package, signature, public key and bundled manifest appear in `artifacts/engines`. For your own channel you must separately configure the APK's public key and the catalogue address. The release channel is described in [releasing](releasing.md).

## Another exact engine version

```bash
python3 scripts/prepare-engine-version.py 299.3.2
dotnet build engine/versions/299.3.2/Robust.Client/Robust.Client.csproj \
  -c Release -p:FullRelease=True -p:TargetOS=Android \
  -m:1 -p:BuildInParallel=false
python3 scripts/package-android-engine.py \
  --engine engine/versions/299.3.2 --version 299.3.2 \
  --key .keys/local-engine.pem
```

Preparation uses the exact upstream tag and a verified patch: `patches/engine-versions/<version>.patch` first, then the family patches. If there is no suitable patch, the version must be ported. A marker in the prepared tree detects a change to the patch.

To add a version, rebase the base patch onto the tag and keep the result as its own file:

```bash
git -C engine/RobustToolbox fetch origin tag vX.Y.Z --no-tags
git -C engine/RobustToolbox worktree add --detach /path/to/wt vX.Y.Z
git -C /path/to/wt apply --3way patches/robust-android-platform.patch   # resolve conflicts, if any
git -C /path/to/wt diff HEAD --binary --output="$PWD/patches/engine-versions/X.Y.Z.patch"
git -C /path/to/wt reset --hard && git -C /path/to/wt apply --check "$PWD/patches/engine-versions/X.Y.Z.patch"
```

Then build it as above. Add the version to the `recent` list in `.github/workflows/engine-versions.yml`.

## Windows host notes

What was actually used to prepare this fork (nothing is installed to the system drive; every variable is set per process, not machine-wide):

- .NET SDK 10.0.403 via `dotnet-install` into its own directory (`DOTNET_ROOT`, `DOTNET_CLI_HOME`, `NUGET_PACKAGES`, `NUGET_HTTP_CACHE_PATH` and `TEMP`/`TMP` on a data drive).
- Temurin JDK 21 (zip), Android command-line tools and `sdkmanager "build-tools;36.0.0"` for `apksigner`, `zipalign` and `aapt2` (`ANDROID_HOME`, `ANDROID_USER_HOME` on the data drive).
- Python 3 with the `cryptography` package and OpenSSL (the one shipped with Git for Windows).
- Engines: `python scripts/prepare-engine-version.py VERSION` and `dotnet build ... -c Release -p:TargetOS=Android` work on Windows and were used to check that every rebased patch compiles. The launcher and its tests build with `dotnet run --project tests/OriginalLauncher.Tests -p:AndroidLauncher=true -c Debug` (197 checks).
- Not done locally: the native libraries and the APK. They need the NDK and bash scripts and were built by GitHub Actions.

