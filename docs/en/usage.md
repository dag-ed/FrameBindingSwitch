# User guide

[日本語](../usage.md) · [Home](../../README.md) · [Troubleshooting](troubleshooting.md)

## Install, update or remove (v0.3.0 and later)

**Installer (recommended)**

1. Run SteamVR once to create its configuration, then exit it. Close any running copy with **Restore and exit**.
2. Run the Setup EXE. It installs for the current user under `%LOCALAPPDATA%\Programs\FrameBindingSwitch` and adds a Start menu shortcut.
3. Select the optional SteamVR startup task to register this copy and replace an existing registration for the same app. Leave it unchecked to keep the current setting. After starting SteamVR, check the system tray. If needed, open the Start menu shortcut and enable **Settings → Start with SteamVR**.
4. To update, run the new installer after closing both apps. To uninstall, exit both and remove FrameBindingSwitch under **Windows Settings → Apps → Installed apps**. Setup removes its own registration and leaves personal profiles and settings intact.

**Portable ZIP**

Extract the entire ZIP to a stable folder. Keep `SteamInput` next to `FrameBindingSwitch.exe`. For the best chance of automatic startup, use a short path without spaces or non-ASCII characters. With SteamVR running, run `enable-startup.cmd` from that folder after moving it. To remove it, disable startup in Settings, restore and exit, then delete the extracted files.

Both editions share settings and the same SteamVR app key. Use only one at a time. Before returning to portable, uninstall the installed copy and register the portable one. Moving to Setup does not delete the old portable folder.

## Upgrading from FrameSwitch

Choose **元に戻して終了** (Restore and exit) in the old version. Extract the new build into the same folder and run `FrameBindingSwitch.exe`. Update desktop shortcuts to point to the new EXE. The SteamVR key `local.frameswitch`, manifest name `frameswitch.vrmanifest` and settings folder remain unchanged to preserve bindings and preferences. If you move the folder, run `enable-startup.cmd` while SteamVR is running.

## Display language (v0.2.0)

Go to **Settings → Appearance → Language** (設定 → 外観 → 表示言語). **Automatic** follows the Windows display language at launch, using Japanese for Japanese Windows and English otherwise. Choose **日本語** or **English** to override it immediately. The choice is saved across restarts.

New preset names follow the interface. Custom labels and names saved in v0.1.0 stay unchanged. Windows dialogs, system errors and SteamVR may use their own language.

## Getting around

- Launching FrameBindingSwitch manually opens the main window. Automatic startup with SteamVR goes straight to the system tray without showing the main window. Click the tray icon for the quick panel, double-click for the main window or right-click for exit options.
- The target (**Target app**) defaults to VRChat. Click its name to search. Choosing a result switches immediately. For manual entry, type a Steam App ID such as `438100` or an app key such as `steam.app.438100` and select **Apply**.
- Only one target is active. Launching or focusing a game does not change it. If a managed binding is still selected for the old target, FrameBindingSwitch restores it before saving the new target. The choice persists across restarts.
- Select a profile card on Home. Use the bottom-right refresh button to read the current selection, or wait about ten seconds for automatic refresh. Home reports SteamVR's selection. Check the game separately for visual results.
- **Restore original binding** restores the binding selected before switching. By default, × hides the window in the tray. **Restore and exit** restores the binding and exits.
- In **Settings**, configure SteamVR startup, the close button, restoration on exit and the light theme. Changing startup requires a SteamVR connection. Run `enable-startup.cmd` again after moving the folder.

![Settings](../images/en-settings.png)

## Controller selection (v0.3.0)

Select the controller next to the target app on Home or Profiles.

- **Automatic** (default) selects a matching pair of hands once after startup. Until then, the last target is shown, initially Steam Frame. A managed binding keeps the previous target in place. Select Automatic again to detect a different pair during the same session.
- Choose a specific controller to pin it across restarts. For unlisted devices, enter the `controller_type` from a binding JSON as recognized by SteamVR. Only one controller type can be targeted at a time.
- Changing controller restores any binding still managed by the app and preserves external selections. Each app and controller combination has separate profiles.

![Controller selection](../images/en-controller.png)

## VRChat presets

Available on Steam Frame and Valve Index (experimental). Other controllers start with an empty list. Add an existing SteamVR binding first.

1. **Gestures** disables Skeleton output on both hands.
2. **Finger tracking** enables Skeleton output on both hands.

Enable **Controls → Avatars Use Finger Tracking** in VRChat. Both presets copy the binding selected when you start switching. By default they preserve all other settings, including unassigned Grip Touch, buttons and Disable Gesture Tracked. Avatar Tracking Control can also affect finger movement.

On Valve Index, enable **Input settings → VRChat · Valve Index → Add missing index finger gestures** if needed (off by default). The next switch to Gestures adds Trigger Touch → Gesture Activator (Index Finger) per hand in Global, Action Menu and One Hand where the trigger already drives Gesture Trigger Axis. If Gestures is active, switch away and back. Existing touch and index finger assignments, Grip Touch, the tracking copy and the original file remain unchanged.

## Editing profiles

1. Select **Edit** on Home or open **Profiles** and click a name. Set the label and icon, then choose **Save**. Older entries without icons get one based on their type.
2. Choose **New profile** or an existing entry, then **Existing SteamVR binding**. Select a binding in SteamVR and click **Use current binding**, browse to a JSON file or enter a Workshop ID or SteamVR binding URL.
3. Drag the left edge or use **…** to move entries up or down. Reordering and deletion save immediately. When duplicating, choose another target binding and name. Direct shortcuts select the first two entries. Removing an entry leaves the source file intact.
4. Use **Add finger tracking presets** to recreate missing generated entries. New targets other than VRChat start empty. Targets with legacy restoration data retain their original two entries.

Existing bindings are referenced by file or URL and applied as supplied. Use distinct paths for different local files. Workshop references resolve at switch time. Each binding must match the target app and the selected controller type. Existing bindings work without Skeleton actions. To use generated presets in another app, the original binding must have valid Skeleton assignments.

![Profile editor](../images/en-editor.png)

## Controller and keyboard

Press **left View + right Menu** on Steam Frame or **both trackpads** on Valve Index in either order. Touch alone does not count. For other devices use keyboard shortcuts or assign buttons and haptics in SteamVR. The profile advances once when both buttons are down. Holding them does not repeat. Controller shortcuts for profiles 1 and 2 start unassigned.

Both controllers pulse briefly on success. One pulse indicates profile 1, two indicate profile 2 and three indicate any later profile. One long pulse indicates failure. Refreshing or reselecting the same binding produces no feedback. In custom bindings, assign **Profile feedback** to both haptic outputs.

Select FrameBindingSwitch in SteamVR's binding manager. Existing assignments still work because action IDs are unchanged. SteamVR action names are shared across apps. Profile labels and destinations are specific to each target.

Under **Input settings**, toggle vibration, adjust strength or click a shortcut field to enter a combination using Ctrl, Alt or Shift.

| Default shortcut | Action |
|---|---|
| Ctrl+Alt+F9 | Cycle profiles, starting at the first if the current binding is unlisted |
| Ctrl+Alt+F10 | Select profile 1 |
| Ctrl+Alt+F11 | Select profile 2 |
| Ctrl+Alt+F12 | Restore and exit |

Inputs during a switch are combined into a final selection. Exit takes priority. Conflicting shortcuts individually fall back to Ctrl+Shift+F5 through F8. Check the screen for actual assignments. To test inputs alone, exit the regular app, run `Setup-FrameBindingSwitch.cmd` and press Esc to finish.

![Input settings](../images/en-input.png)

## Settings files

For Steam Frame, VRChat files live directly under `%LOCALAPPDATA%\FrameFingerSwitch`. Other apps have their own folders under `profiles`. Other controllers use separate folders under `controllers` for each app and controller pair.

| File | Contents |
|---|---|
| `controller.txt` | Automatic or pinned selection and last controller |
| `target.txt` | Last selected app |
| `desktop.json` | Language, appearance, haptics and shortcuts |
| `profiles.json` | Labels, icons and destinations |
| `original.txt` / `selected.txt` | Restoration and selected binding URLs |
| `normal.json` / `fingers.json` | Generated copies |

FrameBindingSwitch leaves source files untouched. Avoid overwriting the generated copies when saving changes in SteamVR.
