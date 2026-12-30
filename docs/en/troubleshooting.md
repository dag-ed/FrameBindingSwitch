# Troubleshooting

[日本語](../troubleshooting.md) · [Home](../../README.md) · [User guide and settings files](usage.md)

## A black window remains after automatic startup

Double-click the tray icon to open the main window and choose **Restore and exit**. Close SteamVR and update to v0.3.1 or later. If the window still appears, check whether SteamVR is launching an older copy.

## SteamVR startup fails

Check the tray first. Startup hides the main window. If the installer could not register, start SteamVR and run `enable-startup.cmd` in the installed folder. A stale path or a path containing spaces or non-ASCII characters may prevent launch. Look for `local.frameswitch` and `LaunchFailed` in Steam's `logs/vrserver.txt`. Close SteamVR before retrying setup or removal. If registration cannot be removed, cancel removal and retry after exiting SteamVR.

## Restore the original binding

1. Check the target on Home and select **Restore original binding**. By default the app also restores the binding when SteamVR signals shutdown.
2. After a crash or disconnect, restart SteamVR and FrameBindingSwitch and try again.
3. If the original cannot be found, select it manually in SteamVR and refresh Home. Keep the settings files until recovery is complete.

## Controller buttons do nothing

- Check the target and connection on Home. The expected SteamVR location is `C:\Program Files (x86)\Steam\steamapps\common\SteamVR`.
- If Ctrl+Alt+F9 works, check input status under **Input settings** and the FrameBindingSwitch binding in SteamVR. Check the controller on Home. The defaults are View + Menu for Frame and both trackpads together for Index. For custom Index bindings assign both Chord (left) and Chord (right), or bind Next Profile directly. Assign controls manually for other devices.
- If only vibration is missing, check haptic settings and output assignments for both hands.
- To isolate input, exit the regular app, run `Setup-FrameBindingSwitch.cmd` and press Esc when done.

## One long pulse

Read the error on Home. Check that the JSON file exists, the app and controller match and Workshop is reachable. Generated profiles also need Skeleton assignments in the original binding.

## Fingers do not move in VRChat

Home reports SteamVR's binding selection. Check **Avatars Use Finger Tracking** in VRChat and the avatar's Tracking Control settings for fingers.

## Startup or connection fails

Keep `SteamInput` beside the EXE. After moving the folder, run `enable-startup.cmd` while SteamVR is running. FrameBindingSwitch uses a private local SteamVR API that may change with SteamVR updates.

When [reporting an issue](https://github.com/dag-ed/FrameBindingSwitch/issues/new/choose), include reproduction steps and versions. Redact usernames, personal paths and account IDs in logs and screenshots.
