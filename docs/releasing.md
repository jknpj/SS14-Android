# Publishing a release

Releases are published in GitHub Releases and the catalogues in the `updates` branch. Engines are signed with the fork's Ed25519 key, the APK with the fork's keystore. **Private keys are never in Git, in GitHub Actions or in repository secrets.** CI builds development artifacts signed with throwaway keys; the maintainer verifies them and signs them locally.

## Keys and where they live

| Secret | Public counterpart in the repository |
| --- | --- |
| APK keystore (PKCS12, RSA 4096, alias `ss14-android`) and its password | `updates/apk-certificate.pem`, `updates/apk-certificate-sha256.txt` (`16df186a4fe8b7b0702170c7d34da09313d62398dc7eb089ce4ce933b7220c7e`) |
| Engine Ed25519 private key (PKCS8 PEM) | `updates/android-engine-public.pub` |

On the maintainer's Windows machine every secret is stored only encrypted with DPAPI (current user) in a directory outside the repository, plus one extra encrypted backup copy. A signing step decrypts a secret in memory and passes it to the signing process through an environment variable that exists only for that call; nothing is printed or logged. Two cases need a short-lived file: `apksigner` can only read a keystore from a file, so the (password-protected) PKCS12 file is written to a private temporary directory for the duration of the call, then overwritten and deleted; its password is passed as `env:` and never appears on a command line. Engine signing uses `--key-env` and writes no key file at all.

DPAPI blobs can be decrypted only by the same Windows user on the same machine. Keep an off-machine backup of the keystore and the engine key: if the APK key is lost, installed apps can no longer be updated.

## 1. Pin the sources

Update the version code/display version, the patches, the CHANGELOG and the check results. Verify the patches on a clean upstream (`git apply --check` on the exact tag) and note the source SHA of the CI runs. For input changes, [OriginalClient.VisualCheck](testing.md) on the final signed package is mandatory: `SS14_CHECK_INPUT=1`, `SS14_CHECK_CAMERA=1`, `SS14_CHECK_THUMBSTICK=1`, `SS14_CHECK_HUD=1`, `SS14_CHECK_LOBBY=1`, `ROBUST_ANDROID_MOBILE_UI=true`. Events must pass through native SDL.

Before choosing the engine list, fetch the official manifest and the hub: take the newest versions that are not `insecure`, and the versions the most populated servers need after the official redirects ([snapshot format](engine-versions-observed.json)). Keep the list small.

Run `engine-versions.yml` (it also runs on a push that touches `patches/engine-versions/`; scope `recent` builds every concrete version in the live `engines.json`; for new versions pass `versions=`), and `android-client.yml` for `android-arm64` and `android-x64`, `runtime=coreclr` and a new `version_code`. The host and the engines can be built in parallel. The APK contains no engines; their catalogue is published separately.

## 2. Verify and sign the engines

For each artifact save the ID, SHA-256 (the `digest` field of the artifact in the GitHub API), source SHA and upstream tag. Check the tag's commit against the official RobustToolbox. Import sequentially into a shared output; the key comes from an environment variable that holds the PEM:

```bash
python3 scripts/import-engine-artifact.py downloaded-artifact.zip \
  --artifact-sha256 GITHUB_ARTIFACT_SHA256 \
  --version VERSION --upstream UPSTREAM_COMMIT \
  --key-env SS14_ENGINE_KEY_PEM --output artifacts/release-engines
```

(`--key /path/to/key.pem` works too, for a key file.) The import verifies the hashes, the temporary CI signature and the provenance, then signs the package with the permanent key. The public part must match `updates/android-engine-public.pub`.

Optionally create a delta for a known official ZIP with `scripts/create-engine-patch.py` (the opt-in feature; the official delta source host has been unreachable, so it is not used for the current release). Check the delta with `tests/EnginePatch.Checks`: it only fits the specified source ZIP.

## 3. Publish the engines

Prepare a temporary `engine-staging` branch: the signed ZIPs and `.sig` files, `payloads.json` with the SHA-256 of each file, and `notes.md` with sources and checks. Run `publish-signed-engines.yml` with a **new** immutable tag (for example `android-engines-20270101-2`). The workflow checks the hashes and signatures with the pinned public key and uploads the files.

After publishing, compare the sizes and SHA-256 of all release assets with the local files. Only then build the catalogue (the `--release-base` must name the tag you just published):

```bash
curl -fsSL https://robust-builds.cdn.spacestation14.com/manifest.json -o official-manifest.json
python3 scripts/create-update-catalog.py --official official-manifest.json \
  --engines artifacts/release-engines \
  --release-base https://github.com/jknpj/SS14-Android/releases/download/android-engines-20270101-2 \
  --output engines.json
```

The generator rejects revoked binaries and keeps only the official redirects to a published, permitted target. Run it again right before publishing the catalogue: the official manifest changes.

When upstream changes a file that the Android patch touches in the same place, `git apply --check` fails (no fuzz is accepted). Rebase that one hunk against the exact tag (apply the old patch without that file, edit the file, `git diff`), keep the patch-to-patch diff for review and check that nothing else changed (on 1 January this was the `ConsoleLogHandler.cs` hunk). `prepare-engine-version.py` applies `security-uriopener.patch` only to trees that lack the UriOpener fix; the upstream tags now carry it, and a tree with the refined upstream form is accepted as it is.

## 4. Prepare the APK

Compare the SHA-256 of the downloaded CI artifact with GitHub. Align and sign it with the release keystore, keeping the CI contents (v1 is off: the minimum SDK is 26):

```bash
zipalign -P 16 -f 4 host-from-ci.apk aligned.apk
apksigner sign --ks release.p12 --ks-key-alias ss14-android \
  --ks-pass env:SS14_KS_PASS --key-pass env:SS14_KS_PASS \
  --v1-signing-enabled false --v2-signing-enabled true --v3-signing-enabled true \
  --out signed.apk aligned.apk
apksigner verify --verbose --print-certs signed.apk
python3 scripts/check-bootstrap-apk.py --apk signed.apk --abi arm64-v8a
```

Then run the static verification of everything that will be published:

```bash
python3 scripts/verify-release.py --apk signed.apk --engines artifacts/release-engines \
  --catalog engines.json --official official-manifest.json \
  --allow-version 284.0.15 --allow-version 289.0.16 --allow-version 291.0.13 \
  --allow-version 293.0.12 --allow-version 297.0.9 --allow-version 298.0.8 \
  --allow-version 299.1.7 --allow-version 299.2.7 --allow-version 299.3.5 \
  --allow-version 300.0.4
```

When a module is published, check the module catalogue as well. Fetch the official `modules.json` from `https://robust-builds.cdn.spacestation14.com/modules.json` and pass it with the live or staged `modules.json`, the module packages and `engines.json`:

```bash
python3 scripts/verify-release.py --modules artifacts/release-modules --module-catalog modules.json \
  --official-modules official-modules.json --catalog engines.json
```

It fails when the catalogue has a `Robust.Client.WebView` key that the official file does not list (the launcher merge ignores such a key, so the module is never installed), and when the module that the newest engine with the single-window shim resolves to was not built for that exact engine version (the module then disables itself and web pages stay blank). The single `288.1.0` slot serves one engine's module at a time, so older shim engines (299.2.7 after 300.0.4) are reported as INFO ("no Robust.Client.WebView module: the slot serves <newest>"), not FAIL; `engine_watch.py` check (d) follows the same rule.

The SHA-256 of the DER certificate must match `updates/apk-certificate-sha256.txt`. The script also checks `debuggable` is absent, the package ID, the pinned engine key and update URLs, that no engine is bundled and that no old-maintainer string or key appears in any file or assembly. `zipalign -P 16` does not fix the ELF alignment of dependencies.

## 5. Publish the APK and the catalogue

The `publish-test-host.yml` workflow reads the temporary `host-staging` branch. It contains `notes.md`, APK parts of up to 40 MiB and `apks.json`: an array of objects `{name, sha256, chunks: [{name, sha256}]}`. The workflow reassembles the APK and checks the hash, the certificate and the pinned engine key before publishing.

If a proxy limits the push size, upload the blobs in groups to temporary orphan branches and assemble a common tree/commit through the Git Data API.

Run the workflow with a new `android-host-*` tag (for example `android-host-0.13.0`). After checking the published digests/sizes, update the `updates` branch: `engines.json`, `apk-android-arm64.json` and `apk-android-x64.json` at its root; read them back over raw HTTPS. The APK descriptor contains `applicationId`, `versionCode`, `url`, `sha256`, `minSdk`. Candidates for these files are kept in `updates/catalog/` in this tree.

**Publish the `updates` catalogue in the same step as the releases.** An app without a matching catalogue cannot get any engine: the catalogue inherited from CibargStar/SS14-Android lists revoked engines signed with a key this fork does not trust, so a new APK fails closed on it (safe, but unusable). Re-run `create-update-catalog.py` against a fresh official manifest right before the push. The first fork APK has no installed base, so going live early is harmless; for later releases, publish the engines first, then the catalogue, so that a catalogue never points at an asset that does not exist yet.

Delete the temporary staging/upload branches only after the workflow has finished and the release has been checked. Keep published binaries unchanged: a fix is released under a new tag.

## Engine watch

`engine-watch.yml` runs every 3 hours (and on demand) and compares the live `updates` catalogues with upstream's `manifest.json` and `modules.json` and the hub server list. It is read-only: it signs and publishes nothing. It reports, in one issue labelled `engine-watch`:

- **a** a build the catalogue serves that upstream has marked `insecure`, with the version upstream points at instead;
- **b** an official redirect inside a line we serve that the catalogue does not mirror exactly;
- **c** an engine version that hub servers request (server and player counts) and the catalogue cannot resolve to a non-insecure build. Counts come from the hub's `api/servers/info` (the launcher's call) for at most 250 servers, 8 at a time. Only versions on a major.minor line the catalogue already serves count as findings; versions on lines we never served are listed as info only (with counts) and never open the issue or trigger a pre-build;
- **d** the checks of `verify-release.py --official-modules`: every module key is in the official `modules.json`, and the module each single-window-shim engine resolves to was built for that exact version. The module packages are downloaded and read, never run.

The issue is updated in place, and closed with a comment when everything is clean. When the suggested build list changes, the workflow also calls `engine-versions.yml` with `versions=<list>` (at most 12), so unsigned artifacts (throwaway key) and the patch apply check wait for you. Then follow this document: import, sign on your PC, publish. Locally: `python3 scripts/engine_watch.py` (exit 1 means findings, 2 an unreadable source).
Pre-builds in CI (a call from engine-watch, or a manual dispatch) pass `--fallback-previous` to `prepare-engine-version.py`: a version without its own patch is built from the patch (and shim patch) of the closest lower point release on the same `major.minor` line, which must apply without fuzz. The job summary names the base, and the artifact carries `patch-copies/<version>.patch` ready to commit. Local runs and releases never use the flag: a missing exact patch is an error that names the flag, and no generic or family patch is tried in its place. The shim falls back only when the plain patch did.
