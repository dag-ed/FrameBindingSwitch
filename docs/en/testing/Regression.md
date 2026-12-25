# FrameSwitch regression tests, 2026-12-25

[日本語](../../testing/Regression.md)

## After the WPF migration

- Ran `build.ps1 -Lab` with two JSON inputs. Checked profile persistence, ordering, icons, target changes, restoration, timeout recovery and desktop preference reload. Checked four pages at window widths of 680, 820 and 1000 and generated WPF previews.
- With isolated SteamVR and virtual controllers, `chord` covered individual buttons, press order, simultaneous presses, holds, reselection, failure, profile 3, haptic events on both hands and restoration.
- `desktop` covered hidden startup, the quick panel, reopening the main window, closing to tray, changing and restoring startup settings, card selection and restoration on exit. Fixed double closing of the quick panel and a startup preference that failed to apply when registering an existing manifest again. Three consecutive runs passed after the fixes. Both tests also passed on the final build.
- The test binding returned to base.json and test SteamVR exited normally. Regular startup stayed enabled. This pass did not launch VRChat or evaluate physical buttons, actual vibration or in-game results.

## Additional View + Menu and haptic tests

Isolated SteamVR targeted VRChat without launching the game. Column 14 on each virtual driver input row represented left View or right Menu. The test FrameSwitch.exe received the vrserver PID and `chord`. Selected URLs and bilateral events in `hands.txt.haptics` were compared.

- SteamVR initially ignored the chord because input sources were missing. Adding both buttons to sources fixed it. A single button had no effect. Either order, simultaneous presses and a 1.2-second hold each triggered one switch.
- Two commands arrived together despite OpenVR start delays. The input timer now spaces commands. Profiles 1–3 produced one to three 55 ms pulses per hand.
- A missing file left the URL unchanged and triggered one 300 ms pulse per hand. Reselection and refresh were silent. The original URL was restored.
- Perceived vibration and conflicts with VRChat controls remain unverified.

## Earlier coverage

VRC Quick Launcher launched profile 2 in VR in a local world. The test used separate settings, logs, drivers and bindings with regular SteamVR stopped. FrameSwitch sources were compiled with a test entry point. Alternating virtual right B and left stick clicks produced matching UI states and SteamVR URLs. The regular VRChat binding matched the original copy by hash, regular startup stayed enabled and test SteamVR exited normally.

### Fixes and retests

| Case | Before | Retest |
|---|---|---|
| C05 Immediate repeat during a switch | Second press lost, two presses changed on to off | Pending inputs combined. Two presses returned to on and six rapid virtual presses preserved the starting state |
| E04, E08 SteamVR exited first | Forced termination five seconds after notification left tracking selected | Handled OpenVR quit. Original loaded in 87 ms, process disconnected in 153 ms, normal shutdown |
| E10 Damaged restore target | Invalid string accepted | Checked URL, app and device. Rejected bad URL, wrong app and corrupt JSON. Restored after repair and tested valid local and Workshop targets |
| G08 Simulated 200% scaling | Bottom of screen out of view | Enabled scrolling. Automated checks of control bounds and button widths at equivalent 125%, 150% and 200% without changing OS scaling |

### Results by case

| Cases | Results and limits |
|---|---|
| F01–04 Basics and reselection | Two runs of 100 passed with VRChat running. Reselecting either mode preserved it. A receiver app confirmed both hands stopped and resumed |
| F05–06 Movement and grabbing | Switched during lateral virtual stick input and held grip. Continued in-game movement and pickup retention unverified |
| F07–08, V01–08 | World and avatar changes, expressions, finger rendering, Tracking Control, Gesture Toggle and remote synchronization unverified. Some touch sensors missing |
| C01–06 | Single presses on either hand, a roughly 1.2 s hold, short press rejection and long press acceptance on a hold binding, double clicks, rapid presses and alternating hands passed |
| C07–09 | Switched twice after reconnecting the virtual right hand. Remapped right B to gestures at runtime and selected gestures twice. Right B did not switch with the dashboard visible |
| A01–03, A06 | Mocked VRChat default, other ID, saved files and previous binding restoration. Tested actual input in another OpenVR app. Process restart after changing target unverified |
| A04–05 | Simulated missing Skeleton, invalid key and failed fetch. No incorrect application, recovered on refresh |
| A07–09 | Refresh detected external changes and restoration preserved them. Local and Workshop switching and restoration passed |
| G01–03 | Direct GUI operations, matching controller state and URL, and refresh after external changes passed |
| G04–06 | Close hid the window and reopen restored it. Physical tray double-click untested. Startup preference round trip and launch after restart passed |
| G07 | Another thread confirmed contention on a same-name test mutex. Duplicate launch dialog untested |
| E01–05 | Automatic startup with dashboard enabled, manual startup otherwise. Switched before VRChat launch and after restart. HMD reconnection unverified |
| E06–08 | Normal exit restored. After skipping restoration, the next launch read and restored the selection. See SteamVR-first shutdown above |
| E09–10 | UI responded during simulated API delays and timeouts. Refresh recovered from unknown state. Live server disconnect untested |

### Measurements

[All 200 samples](../../testing/latency.csv) cover the start of the virtual input file write through observation of SteamVR URL verification and GUI mode update. They include approximately 10 ms polling intervals and exclude rendering and physical wireless latency. P95 is the 95th sorted value per run.

| Run of 100 | Mean | Minimum | P95 | Maximum |
|---|---:|---:|---:|---:|
| After rapid input fix | 199.59 ms | 171 ms | 233 ms | 239 ms |
| After quit handling | 201.65 ms | 170 ms | 233 ms | 237 ms |

Idle CPU time was about 547 ms over 12 seconds, roughly 0.28% across 16 logical processors. Working set sampled every ten switches in the second run was about 79–89 MiB. This short sample cannot establish eight-hour stability, absence of leaks or isolated detection latency.

### Finger input in another app

Sample.cpp used distinct action names for each hand. With right grip at 0.8, the z rotation component of right bone 7 was 0.426 and the left was 0. Gesture mode deactivated both hands. Re-enabling tracking restored 0.426 and 0. Releasing the grip yielded zero on both sides. The VRChat binding stayed unchanged. This measured OpenVR input only. Avatar joints and expressions were outside scope.

### Historical test setup

- The standard build.ps1 performed mock tests and GUI builds without controlling SteamVR or VRChat.
- Lab.cs was compiled separately with product sources using `/main:FrameSwitch.Lab`. Use only the [isolated environment](RESULTS.md) with the test vrserver PID, a copied base.json and dedicated assignments.
- Repeated trials mapped right B and left stick click to toggle. In advanced mode a right B hold enabled tracking, a double click selected gestures and left stick click toggled. These were test-only assignments. Negative grip values were reserved for virtual disconnect tests.
- The Sample.cpp receiver required OpenVR headers and an import library. sample.json, sample-binding.json and sample.vrmanifest were colocated in the test directory. Startup, shutdown and configuration required separate preparation.
