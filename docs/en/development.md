# Development and testing

[日本語](../development.md) · [README](../../README.md) · [Contributor instructions (Japanese)](../../AGENTS.md) · [Release checklist](release-checklist.md) · [Licensing](licensing.md)

## Requirements

On Windows x64, install Visual Studio 2022 or Build Tools with the .NET desktop development workload and the .NET Framework 4.7.1 targeting pack. No additional NuGet packages are required. Standard builds and mock tests run without SteamVR or an HMD.

Open [FrameBindingSwitch.sln](../../FrameBindingSwitch.sln), set FrameBindingSwitch as the startup project and select x64. Each project builds to `bin/x64/Debug/` or `bin/x64/Release/`.

## Commands

Run PowerShell from the repository root. Release is the default.

| Command | Result |
|---|---|
| `.\build.ps1` | Build the app and tests, then update root executables after tests pass |
| `.\build.ps1 -Lab -NoDeploy` | Also build the virtual HMD runner and leave root executables untouched |
| `.\build.ps1 -Configuration Debug -NoDeploy` | Build and test in Debug |
| `.\package.ps1` | Build and test Release, create `dist/FrameBindingSwitch-win-x64.zip` and verify every file using SHA-256 |

Use `-NoDeploy` while running the app. If SteamVR launches the root EXE, close it before running `.\build.ps1` to update it. Tests have their own executable. After deployment, run a single fixture with `.\TestRunner.exe --test tests\FrameBindingSwitch.Tests\Fixtures\synthetic-with-pose.json`.

## Layout

| Directory | Purpose |
|---|---|
| [src/FrameBindingSwitch](../../src/FrameBindingSwitch) | WPF app with entry point in Program.cs |
| [UI](../../src/FrameBindingSwitch/UI) | Windows, editor, preferences, previews and embedded theme |
| [Profiles](../../src/FrameBindingSwitch/Profiles) | Profile discovery, storage, restoration and Skeleton changes |
| [SteamVR](../../src/FrameBindingSwitch/SteamVR) | Local API, OpenVR input and haptics |
| [SteamInput](../../SteamInput) | Runtime manifests and default bindings kept at the root for startup compatibility |
| [tests/FrameBindingSwitch.Tests](../../tests/FrameBindingSwitch.Tests) | Mock tests using temporary folders and two synthetic JSON fixtures |
| [tests/FrameBindingSwitch.VirtualHmd](../../tests/FrameBindingSwitch.VirtualHmd) | Virtual HMD runner, driver and test data |
| [tests/Shared](../../tests/Shared) | Shared UI automation and waits |
| [mockup](../mockup) | Design HTML and mockups. Current WPF screenshots live in [images](../images) |

Tests use private members of partial classes. All three projects share product sources through [FrameBindingSwitch.projitems](../../src/FrameBindingSwitch/FrameBindingSwitch.projitems). Only automated tests define `TEST_RUNNER` for mock communication. Update the shared items when adding source directories.

## Validation

- Automated tests cover restoration, profile editing, timeouts, layout sizes, hidden startup, opening the quick panel before the first reveal and returning to the tray. Review the sample PNGs generated at the root by `--preview` before copying selected images to `docs/images/`.
- Run the virtual HMD executable only in the [isolated environment](testing/RESULTS.md) with the test vrserver PID and `chord` or `desktop`. The [regression report](testing/Regression.md) records historical results.
- Verify perceived haptic strength, in-game behavior and control conflicts on physical hardware.

## Controller tests

Detection uses OpenVR hand roles and controller type. Mock tests cover restoration on controller changes, mismatched bindings and existing bindings without Skeleton. Verify detection, chords, haptics and in-game behavior separately on each physical device.

## Localization

Keep keys and format placeholders in `UI/Strings-en.xaml` and `UI/Strings-ja.xaml` aligned. These WPF dictionaries are embedded in the EXE. Use `T(key)` for application text and leave user data unchanged. Tests cover both languages and the automatic fallback.

## Versioning

Use [Semantic Versioning](https://semver.org/) starting at 0.1.0. During initial development, increment the patch for compatible fixes and the minor for new features or breaking changes. Document any migration for saved profiles, binding IDs or launch commands. Reserve 1.0.0 for a stable compatibility contract.

Update `Core` in [AssemblyInfo.cs](../../src/FrameBindingSwitch/AssemblyInfo.cs). The EXE product version is `X.Y.Z` and Windows file and assembly versions are `X.Y.Z.0`. Tag releases as `vX.Y.Z`. Packaging checks the tag against the EXE. Keep the Actions ZIP name stable and name release downloads `FrameBindingSwitch-vX.Y.Z-win-x64.zip`.

For isolated Index tests, set `FBS_TEST_INDEX=1` only in the test processes before starting SteamVR and Lab. The driver reports two knuckles devices. Column 14 in each hand row means released (0), pressed (1) or touched (2). For the `chord` test select a synthetic base.json for the VRChat key with Skeleton off and Gesture Trigger Axis on both triggers in Global, Action Menu and One Hand. Supply a separate external.json. Keep the normal SteamVR settings and user bindings outside the test.

## Packaging

Run `.\scripts\get-inno.ps1` once to download the pinned [Inno Setup](https://jrsoftware.org/inno-setup/downloads) compiler into the ignored build directory and verify its SHA-256. Alternatively pass `-Compiler` with the path to ISCC.exe. Run `.\package.ps1` to build the portable ZIP and `dist/FrameBindingSwitch-Setup-win-x64.exe` from the verified ZIP contents. Use `-PortableOnly` for an offline ZIP build without Inno Setup.

Setup uses the current user's account. Its optional registration step runs with SteamVR stopped and updates manifest_paths in appconfig.json and autolaunch in the app's vrappconfig. Replaced files have a .FrameBindingSwitch.bak backup. Interactive settings use OpenVR. The installer test requires a clean GitHub-hosted Windows runner and synthetic SteamVR settings.

## GitHub Actions

[Windows build](../../.github/workflows/build.yml) runs manually or on pushes of tags beginning with `v`. Successful ZIP and Setup EXE artifacts are retained for 14 days. Publishing releases and changing visibility are manual steps.
