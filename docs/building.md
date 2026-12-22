# Building from source

I build the port on Linux; CI uses GitHub Actions Ubuntu. Tool versions and commands: [.github/workflows/android-client.yml](../.github/workflows/android-client.yml).

## Tools

- .NET SDK from [global.json](../global.json): 10.0.403; Android workload 36.1.2.
- JDK 21, Android SDK platform/build-tools 36.
- Android NDK r27c, **27.2.12479018**. Do not automatically pick the newest NDK.
- Git, Python 3, OpenSSL, CMake, Ninja, make, curl, unzip and autotools for libsodium.
- About 30 GB for sources, native builds, NuGet and the APK.

```bash
git clone --recurse-submodules https://github.com/CibargStar/SS14-Android.git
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

Result: `src/SS14.Android/bin/Debug/net10.0-android/android-arm64/*-Signed.apk`. The script passes `AndroidLauncher=true` for restore and for building dependent projects.

Release APKs use the experimental CoreCLR .NET 10; `UseMonoRuntime=true` enables diagnostic Mono. AOT, the interpreter and trimming are disabled so that server DLLs can be loaded and code generated at run time.

## Building the engine separately

The APK does not require the engine to be built beforehand and does not include packages from `artifacts/engines`. The release channel key is taken from `updates/android-engine-public.pub`.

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
python3 scripts/package-android-engine.py --key .keys/local-engine.pem --version 294.0.1
```

The package, signature, public key and bundled manifest appear in `artifacts/engines`. For your own channel you must separately configure the APK's public key and the catalogue address. The release channel is described in [releasing](releasing.md).

## Another exact engine version

```bash
python3 scripts/prepare-engine-version.py 294.0.0
dotnet build engine/versions/294.0.0/Robust.Client/Robust.Client.csproj \
  -c Release -p:FullRelease=True -p:TargetOS=Android \
  -m:1 -p:BuildInParallel=false
python3 scripts/package-android-engine.py \
  --engine engine/versions/294.0.0 --version 294.0.0 \
  --key .keys/local-engine.pem
```

Preparation uses the exact upstream tag and a verified patch. If there is no suitable patch, the version must be ported. A marker in the prepared tree detects a change to the patch.
