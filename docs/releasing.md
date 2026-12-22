# Publishing a test release

I publish releases in GitHub Releases and the catalogues in the `updates` branch. Engines are signed with a permanent Ed25519 key, the APK with the same certificate as before. Private keys are kept outside Git and Actions.

## 1. Pin the sources

Update the version code/display version, the patches, the CHANGELOG and the check results. Verify the patches on a clean upstream and save the source SHA of the CI runs. For input changes, [OriginalClient.VisualCheck](testing.md) on the final signed package is mandatory: `SS14_CHECK_INPUT=1`, `SS14_CHECK_CAMERA=1`, `SS14_CHECK_THUMBSTICK=1`, `SS14_CHECK_HUD=1`, `SS14_CHECK_LOBBY=1`, `ROBUST_ANDROID_MOBILE_UI=true`. Events must pass through native SDL.

Run `engine-versions.yml` with a CSV of exact versions, and `android-client.yml` for `android-arm64` and `android-x64`, `runtime=coreclr` and a new `version_code`.

The host and the engines can be built in parallel. The APK contains no engines; their catalogue is published separately.

## 2. Verify and sign the engines

For each artifact save the ID, SHA-256, source SHA and upstream tag. Check the tag's commit against the official RobustToolbox. Import sequentially into a shared output:

```bash
python3 scripts/import-engine-artifact.py downloaded-artifact.zip \
  --artifact-sha256 GITHUB_ARTIFACT_SHA256 \
  --version VERSION --upstream UPSTREAM_COMMIT \
  --key /private/channel-key.pem --output artifacts/release-engines
```

The import verifies the hashes, the temporary CI signature and the provenance, then signs the package with the permanent key. The public part must match `updates/android-engine-public.pub`.

Optionally create a delta for a known official ZIP:

```bash
python3 scripts/create-engine-patch.py --source official.zip \
  --target artifacts/release-engines/Robust.Client.Android-VERSION.zip \
  --version VERSION --output artifacts/release-engines/Robust.Client.Android-VERSION.ss14patch \
  --key /private/channel-key.pem
```

Check the delta with `tests/EnginePatch.Checks`: it only fits the specified source ZIP.

## 3. Publish the engines

Prepare a temporary `engine-staging` branch: the signed ZIPs/deltas and `.sig` files, `payloads.json` with the SHA-256 of each file, and `notes.md` with sources and checks. Run `publish-signed-engines.yml` with a **new** immutable tag. The workflow checks the hashes and signatures with the pinned public key.

After publishing, compare the sizes and SHA-256 of all release assets with the local files. Only then build the catalogue:

```bash
python3 scripts/create-update-catalog.py --official official-manifest.json \
  --engines artifacts/release-engines \
  --release-base https://github.com/CibargStar/SS14-Android/releases/download/NEW_ENGINE_TAG \
  --output engines.json
```

The official manifest is obtained from `https://robust-builds.cdn.spacestation14.com/manifest.json`. The generator rejects revoked binaries and keeps only the official redirects to a published, permitted target.

## 4. Prepare the APK

Compare the SHA-256 of the downloaded CI artifact with GitHub. Sign the APK with the same certificate as before, keeping the CI contents:

```bash
zipalign -P 16 -f 4 host-from-ci.apk aligned.apk
apksigner sign --ks /private/channel.keystore --out signed.apk aligned.apk
apksigner verify --print-certs-pem signed.apk
python3 scripts/check-bootstrap-apk.py --apk signed.apk --abi arm64-v8a
```

The SHA-256 of the DER certificate must match `updates/apk-certificate-sha256.txt`. Check the package ID `io.ss14.android`, version code, ABI, CoreCLR, the pinned engine key and the original icon. There must be no `assets/engines/` in the APK; all entries outside the signatures must match CI. `zipalign -P 16` does not fix the ELF alignment of dependencies.

## 5. Publish the APK and the catalogue

The `publish-test-host.yml` workflow reads the temporary `host-staging` branch. It contains `notes.md`, APK parts of up to 40 MiB and `apks.json`: an array of objects `{name, sha256, chunks: [{name, sha256}]}`. The workflow reassembles the APK and checks the hash, the certificate and the pinned engine key before publishing.

If a proxy limits the push size, upload the blobs in groups to temporary orphan branches and assemble a common tree/commit through the Git Data API.

Run the workflow with a new `android-host-*` tag. After checking the published digests/sizes, update `engines.json` and `apk-android-{arm64,x64}.json` in the `updates` branch; read them back over raw HTTPS. The APK descriptor contains `applicationId`, `versionCode`, `url`, `sha256`, `minSdk`.

Delete the temporary staging/upload branches only after the workflow has finished and the release has been checked. Keep published binaries unchanged: a fix is released under a new tag.
