# Development plan

I am developing the port in three directions: server compatibility, Android client stability and verification of the full game cycle. What is done is in the [CHANGELOG](CHANGELOG.md); results are in the [validation notes](docs/current-validation.md).

## OpenDream games

Playing SS13 servers that run on [OpenDream](https://github.com/OpenDreamProject/OpenDream) (for example vgstation13) from this client **shipped in 0.14.0**; see [Playing OpenDream games](docs/opendream.md). It has these parts: engine 300.0.1 (served with 300.0.4) with a single-window mode that is only active for OpenDream games, an Android WebView host for HTML and tgui pages (a signed module from the catalogue), the arrow-key joystick, keyboard-on-tap and a 2.5D quality cap. What is still open, with no dates promised:

- **Client changes upstream:** several OpenDream client changes that make windows behave (see the table in the OpenDream doc) are not in upstream OpenDream yet; servers need them for the full experience.
- **x86-64:** the web view module is ARM64 only, so emulators cannot join OpenDream games yet.
- **Other engines:** OpenDream support needs engine 300.0.1 (served with 300.0.4); if OpenDream moves to another engine, the single-window mode has to be ported to it.
- **Input:** the verbs, macros and click behaviour of BYOND games on touch screens need more work and feedback.
- **Performance:** more measuring on phones, especially for large maps and the 2.5D view.
- **Windows:** `can_resize` cannot be honoured because the engine cannot stop a window being resized.

## Next tasks

- Play through and record a full round: joining, character, movement, inventory, interactions, chat, death/observing, reconnecting.
- Check on devices the joystick, gestures, item selection, keyboard and full-screen restoration.
- Close the ImageSharp vulnerability while keeping compatibility and licence terms.
- Run 0.14.0 on more devices and emulators. Start with login, one server per supported engine, the APK update through the system installer, and an OpenDream game.

## Compatibility

- Port the remaining versions from the [hub snapshot](docs/engine-versions-observed.json) (next by players: 299.0.1, 270.1.12, 270.1.11, 278.0.8).
- Keep the supported list in step with the official manifest: re-check for newly `insecure` versions and new releases before every publication.
- Add reproducible checks for forks and non-standard game modules.
- Implement MIDI. A WebView replacement for Android now exists, but only for engine 300.0.1 (served with 300.0.4); the other engines still need one, and the joystick and UI-button changes of 0.14.0 are also only in 299.2.7 and 300.0.4.
- Fix SkiaSharp's 4 KB ELF alignment and check devices with 16 KB pages.
- Extend the mobile chat adapter to server widgets with a different contract.

## Stability

- Check IME, minimising, surface loss, low memory and reconnecting.
- Measure loading, memory, heating and FPS on several classes of ARM64 devices.
- Keep an off-machine backup of the release keystore and the engine key (the encrypted local copies are tied to one Windows profile) and write down a key-rotation plan.
