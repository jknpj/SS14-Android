# Update catalogue for SS14 Android (jknpj fork)

This branch holds the files that the SS14 Android app fetches at run time
from https://raw.githubusercontent.com/jknpj/SS14-Android/updates/. It is
data only; the code is on [Bleeding-Edge](https://github.com/jknpj/SS14-Android/tree/Bleeding-Edge).

| File | Purpose |
| --- | --- |
| engines.json | Android engine builds (download URL, size, SHA-256) and the official repair redirects |
| modules.json | Signed runtime modules (the Android WebView module for OpenDream games) |
| apk-android-arm64.json | Current APK for ARM64 (application id, version code, URL, SHA-256, min SDK) |
| apk-android-x64.json | Current APK for x86-64 |

The URLs point at [Releases](https://github.com/jknpj/SS14-Android/releases):
engines in `android-engines-*`, modules in `android-modules-*`, APKs in `android-host-*`.

## Trust model

- Engine packages are signed with this fork's Ed25519 key. The launcher
  checks every package against the public key built into the APK
  (`updates/android-engine-public.pub` in the main tree) and refuses a
  package that does not verify.
- APKs are signed with this fork's certificate; Android refuses an update
  signed by a different key.
- The catalogue files themselves are NOT signed. They are protected only by
  HTTPS and by who has write access to this branch.
- The launcher also reads the official SS14 engine manifest and refuses an
  engine version that it marks insecure (see docs/updates.md in the main tree).

Builds from CibargStar/SS14-Android use a different key and are not accepted
by this catalogue. This fork is based on that project (MIT); thanks to
CibargStar.

More: [updates](https://github.com/jknpj/SS14-Android/blob/Bleeding-Edge/docs/updates.md),
[releasing](https://github.com/jknpj/SS14-Android/blob/Bleeding-Edge/docs/releasing.md),
[compatibility](https://github.com/jknpj/SS14-Android/blob/Bleeding-Edge/docs/compatibility.md).