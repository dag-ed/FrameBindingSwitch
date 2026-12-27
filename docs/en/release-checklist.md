# Release checklist

[日本語](../release-checklist.md)

## Repository

- [ ] Inspect commit identities, full history, images, Actions logs and artifacts for unintended personal data or credentials.
- [ ] Follow the [redistribution review](licensing.md). Verify permission for the old test JSON files or exclude history containing them from publication.
- [ ] Check the source zlib notice, original test tool licenses and the ZIP's LICENSE, third-party notices and OpenVR license.
- [ ] Compare README requirements, instructions, limitations and screenshots with the release build.

## Distribution

- [ ] Check Windows build success for the target commit. Extract the ZIP and verify that FrameBindingSwitch.exe and SteamInput are adjacent.
- [ ] On physical hardware, test first launch, View + Menu, keyboard, vibration, minimizing to tray, automatic startup and restoration on exit.
- [ ] Test switching and restoration with settings from a previous installation.
- [ ] Prepare the version, changes, known issues, distribution ZIP and its SHA-256 hash.
- [ ] Verify both installer and ZIP hashes, Start menu entry, migration, settings retention, removal and real SteamVR auto-launch.
