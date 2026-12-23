# Contributing

## Report a bug

Use the [issue form](https://github.com/jknpj/SS14-Android/issues/new/choose). State the APK version, the device and Android version, the server and engine, the steps, the expected result and the log. Check the bug on the current release; remove tokens and personal data from attachments.

## Make a change

1. Prepare the environment following the [build instructions](docs/building.md).
2. Change the Android host in `src/SS14.Android`, or the upstream code in the relevant submodule.
3. Export submodule changes as a **patch**, keeping the pointer to the official commit. For new files run `git add -N -- path/to/file` before `git diff --binary`.
4. Check the patch on a clean upstream and re-run `scripts/prepare-*.sh`. Carry general fixes over to the supported version-family patches.
5. Run the [checks](docs/testing.md) relevant to the change. Input and rendering need a test bench with the original client.
6. In the PR describe the problem, the resulting behaviour, the checks and the limitations.

The project preserves the original launcher, the API and protocol of each version, signature checks, the IL verifier, the sandbox and the server FOV/light settings. State the version build and the in-game check on a server separately.

## Repository contents

`Bleeding-Edge` (the default branch) holds the sources, patches, scripts, tests, workflows, documentation and public keys. Binaries are published in Releases, catalogues in the `updates` branch. Build output, downloaded content and private keys are not added to Git. Licences and dependency attribution are preserved.
