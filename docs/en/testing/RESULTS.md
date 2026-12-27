# FrameSwitch virtual HMD test record

[日本語](../../testing/RESULTS.md)

## Valve Index (virtual controllers)

In an isolated SteamVR session, touching both pads or pressing only one did not switch profiles. Left-first, right-first and simultaneous presses each switched once. Holding, success and error haptic events, a third profile and restoration on exit passed. SteamVR's own 20 Hz click events were excluded from app feedback counts.

With a synthetic binding under the VRChat key, the gesture copy gained six index finger assignments with supplementation enabled. Tracking and disabled supplementation added zero. Physical feel and gesture recognition in VRChat remain unverified.

## Results

VRC Quick Launcher started only profile 2 in VR in the selected local world. SteamVR logs confirmed the VRChat scene connection and Frame binding load. The regular VRChat binding was copied. FrameSwitch storage and SteamVR configuration, logs and drivers were isolated.

| Test | Result |
|---|---|
| Direct call to the switching logic shared with the GUI | 4/4, restored |
| Virtual right B → SteamVR Input → FrameSwitch → VRChat binding | Two runs of 10/10, restored after each |
| Hold for 1.2 seconds | One switch on the first trial of each run |
| Regular settings | Original local binding and reference copy had matching hashes. Regular startup stayed enabled |
| Shutdown | Confirmed exit of VRChat, test FrameSwitch and virtual SteamVR |

Initially both devices connected but the left hand had no role and OpenVR input was inactive with the dashboard visible. Button tests failed. After adding a system button and distinct hand model names, disabling dashboard startup and restarting, both hands were recognized and input worked. Several variables changed together, so the cause remains uncertain.

## Second run

Times in milliseconds from starting the virtual input file write to observing URL verification in SteamVR and the GUI mode update. Polling at a requested 10 ms interval introduces uncertainty. The first run waited for button release before measuring and was excluded.

| Round trip | Finger tracking | Gestures |
|---|---:|---:|
| 1 | 217 | 220 |
| 2 | 218 | 172 |
| 3 | 218 | 189 |
| 4 | 218 | 204 |
| 5 | 188 | 189 |

Mean 203.3 ms, minimum 172 ms, maximum 220 ms. Avatar rendering and wireless latency were excluded.

## Scope

- The C# product code was compiled with a test entry point and exercised against SteamVR and VRChat. The test right B assignment stayed in the isolated environment.
- The adapted virtual Touch driver supplies a Frame input profile and simplified 31-bone data. Some touch and bumper inputs are missing.
- Finger rendering, GestureLeft / Right, expressions, Tracking Control, remote appearance and accidental hardware input were not evaluated.
- Test code was kept separate from the regular program. Lab.cs checks dedicated environment variables, the target vrserver PID and selection of base.json. Prepare-VirtualPhoto.ps1 is an upstream build helper. Additional setup was required. The test directory used only ASCII letters and digits.
