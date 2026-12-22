# Development plan

I am developing the port in three directions: server compatibility, Android client stability and verification of the full game cycle. What is done is in the [CHANGELOG](CHANGELOG.md); results are in the [validation notes](docs/current-validation.md).

## Next tasks

- Play through and record a full round: joining, character, movement, inventory, interactions, chat, death/observing, reconnecting.
- Check on devices the joystick, gestures, item selection, keyboard and full-screen restoration.
- Close the ImageSharp vulnerability while keeping compatibility and licence terms.
- Run 0.13.0 on a device or emulator: nothing from this fork has been started yet. Start with login, one server per supported engine, and the APK update through the system installer.

## Compatibility

- Port the remaining versions from the [hub snapshot](docs/engine-versions-observed.json) (next by players: 289.0.10, 299.0.1, 299.1.1, 270.1.12).
- Keep the supported list in step with the official manifest: re-check for newly `insecure` versions and new releases before every publication.
- Add reproducible checks for forks and non-standard game modules.
- Implement MIDI and a CEF/WebView replacement for Android.
- Fix SkiaSharp's 4 KB ELF alignment and check devices with 16 KB pages.
- Extend the mobile chat adapter to server widgets with a different contract.

## Stability

- Check IME, minimising, surface loss, low memory and reconnecting.
- Measure loading, memory, heating and FPS on several classes of ARM64 devices.
- Keep an off-machine backup of the release keystore and the engine key (the encrypted local copies are tied to one Windows profile) and write down a key-rotation plan.
