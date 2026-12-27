# Licensing and redistribution review

[日本語](../licensing.md) · [Release checklist](release-checklist.md) · [Third-party notices](../../THIRD_PARTY_NOTICES.md)

## Application and distribution ZIP

The [zlib License](../../LICENSE) covers the application and original project configurations. It allows commercial use, modification and redistribution. Represent the origin accurately, clearly mark modified source versions and preserve the notice unchanged in source distributions. See the [license text](https://opensource.org/license/zlib).

- The [packaging script](../../package.ps1) includes three JSON files, the [action definitions](../../SteamInput/actions.json) and original [Frame](../../SteamInput/frame.json) and [Index](../../SteamInput/index.json) bindings. Together with the [manifest](../../SteamInput/frameswitch.vrmanifest), these configure View + Menu, both trackpads together and haptics for this app. The ZIP contains no VRChat default bindings or Workshop submissions.
- VRChat presets are generated locally from the user's binding. Check the original author's or distributor's terms before sharing generated copies or external JSON.
- The ZIP includes the [OpenVR license](https://github.com/ValveSoftware/openvr/blob/master/LICENSE). When redistributing OpenVR source or binaries, retain the copyright, conditions and disclaimer. Do not use Valve or contributor names to endorse or promote derived products without permission.

## Source and history

- Current [automated fixtures](../../tests/FrameBindingSwitch.Tests/Fixtures) are original minimal examples. The [virtual HMD](../../tests/FrameBindingSwitch.VirtualHmd) files sample.json, sample-binding.json and sample.vrmanifest target the test app. Driver changes are marked and the original license is retained. These files are excluded from the product ZIP.
- **Resolve before publishing history.** Each former fixture, Frame-Quest.json and Frame-Quest-NoPose.json, had 14 source entries matching the installed VRChat bindings_oculus_touch.json when compared within action sets, ignoring object key order. Matching entries alone do not establish copying. The origin and redistribution rights of the old files remain unverified. Neither the [VRChat terms](https://hello.vrchat.com/legal) nor [section 6 of the Steam Subscriber Agreement](https://store.steampowered.com/subscriber_agreement/) provided clear permission to redistribute those files on GitHub.
- Deleted files remain in earlier commits. Confirm permission or publish a reviewed snapshot in a new repository without importing old history. Keep the original history private. Update GitHub links in the README and guides if the destination changes.
