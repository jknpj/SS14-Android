# Development plan

I am developing the port in three directions: server compatibility, Android client stability and verification of the full game cycle. What is done is in the [CHANGELOG](CHANGELOG.md); results are in the [validation notes](docs/current-validation.md).

## Next tasks

- Play through and record a full round: joining, character, movement, inventory, interactions, chat, death/observing, reconnecting.
- Check on devices the joystick, gestures, item selection, keyboard and full-screen restoration.
- Close the ImageSharp vulnerability while keeping compatibility and licence terms.
- Check the APK update through the system installer on top of the current release.

## Compatibility

- Port the remaining versions from the [hub snapshot](docs/engine-versions-observed.json).
- Add reproducible checks for forks and non-standard game modules.
- Implement MIDI and a CEF/WebView replacement for Android.
- Fix SkiaSharp's 4 KB ELF alignment and check devices with 16 KB pages.
- Extend the mobile chat adapter to server widgets with a different contract.

## Stability

- Check IME, minimising, surface loss, low memory and reconnecting.
- Measure loading, memory, heating and FPS on several classes of ARM64 devices.
- Prepare the move from the development APK certificate to a long-term signature and describe the migration.
