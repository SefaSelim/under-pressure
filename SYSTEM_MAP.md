# System Map

Technical map of the project: systems, script index, scenes, and who owns what. Update it when scripts are added.

(no game systems yet)

## 2026-11-27 — Submarine art assembly

`Assets/Models/Gemi/UnderPressure_Submarine.prefab` links to its sibling FBX under `ModelAlignment`. `Interior_Collision` owns cabin collision and `Cabin_Lights` owns the five cabin spot lights and `Cabin_Look_Volume` the cabin colour grade (`Settings/Cabin_Look_Profile.asset`). The model groups stations separately and exposes named transforms for handles, needles, the fan, CRT traces, the helm and the propeller. The source is `Source~/UnderPressure_Submarine.blend`. Gameplay and network authority are not implemented.

## 2026-11-27 — Underwater environment

`Assets/Environment/Underwater/` holds the underwater skybox shader `Sky_Env_Underwater.shader` and its material `M_Env_UnderwaterSky.mat`, assigned as `RenderSettings.skybox` in `SampleScene` together with linear fog (8–50 m).
`Glass_Env_UnderwaterWindow.shader` + `M_Env_UnderwaterWindow.mat` is the forward glass; `M_Env_MarineSnow.mat` + `T_Env_SoftDot.png` feed the prefab's `Outside_Water` particles. `Editor/UnderwaterWindowBuilder.cs` (menu *Tools › Under Pressure › Build Underwater Window*) rebuilds all of these and the prefab wiring.

## 2026-11-28 — Underwater surroundings

- `Assets/Environment/Scripts/` (namespace `UnderPressure.Sea`, Assembly-CSharp, visual only): `FishSchool` (boids-lite, instanced draw), `FishCruisers` (large fish loops), `JellyfishField` (drifting jellies), `FollowTarget` (keeps an object on the submarine root pose), `SeaLifeUtil` (hull capsule push, `FindRoot` by scene-root name, edit-mode time step).
- `Assets/Environment/Underwater/Lit_Env_Underwater.shader` (rock, seabed, fish, jellyfish), `World/` (prefabs `Env_UnderwaterWorld`, `Env_SubExterior`, materials `M_Env_Rock/Seabed/Fish/FishLarge/Jellyfish`, generated meshes `Env_UnderwaterWorld_Meshes.asset`, VolFx profile `Env_Underwater_VolFx.asset`).
- `Editor/UnderwaterWorldBuilder.cs`: menu *Tools › Under Pressure › Build Underwater World* rebuilds all of the above and the scene wiring.

## 2026-11-28 — Multiplayer and player

Scripts (namespace `UnderPressure.*`, no asmdef, Assembly-CSharp):

| Script | Role |
|---|---|
| `Scripts/Multiplayer/UPNetworkManager.cs` | Mirror manager: auto-host on start, KCP ↔ FizzySteamworks switch (`UseSteamTransport`), `StopForJoin`, `ForceStopClient`, rehost after a lost host, host → spawn 0, friend → spawn 1, `-connect <ip>` |
| `Scripts/Multiplayer/SteamBootstrap.cs` | Steam init before the first scene, callbacks, overlay state, send-rate tuning, `-nosteam` (ported from Solark-Pirate) |
| `Scripts/Multiplayer/SteamLobby.cs` | Steam lobby host/join/leave, invites, friends list; a join is matched to the lobby it asked for and times out after 10 s |
| `Scripts/Multiplayer/SteamSettings.cs` | app id 480, `useSteam`, lobby type, game key `UnderPressure` (`Resources/SteamSettings.asset`) |
| `Scripts/Multiplayer/InviteOverlay.cs` | IMGUI status line + F2 invite list (local only) |
| `Scripts/Player/PlayerMotor.cs` | owner-only walk/look (Input System `Player/Move`, `Player/Look`), cursor lock, `pitch` SyncVar client→server; no input while unfocused |
| `Scripts/Player/PlayerAvatar.cs` | local: body shadows-only, arms on, Main Camera follows `CameraPivot`; Animator `Speed` (remote: from transform delta) |
| `Scripts/Player/PlayerLookIK.cs` | Humanoid look-at IK from `pitch` (on Body; controller layer IK Pass on) |
| `Scripts/Editor/UnderPressureSetup.cs` | menu *Under Pressure › Setup*: import, arms bake, controller, Player prefab, scene wiring |
| `Scripts/Editor/SteamBuildPostprocess.cs` | writes `steam_appid.txt` next to Windows builds |

Authority: the host owns connections, the player cap and spawning. Each player owns its own movement (NetworkTransformReliable and `pitch` are client→server); animation speed is measured locally on every peer. Players live in world space: the submarine interior is static for now.

## 2026-11-28 — Radio and sonar station parts (for gameplay scripts)

All under `Station_Soviet_Listening` inside the submarine FBX. Axes are each pivot’s local axes in Unity.

| Part | Names | How it moves |
|---|---|---|
| Sonar code screen / input screen | `Screen_Sonar_Code` (0.22 × 0.24 m), `Screen_Sonar_Input` (0.22 × 0.07 m) under `Listening_Receiver_Rack` | static quads, UV 0–1 (u right, v up) |
| Radio display | `Screen_Radio_Display` (0.57 × 0.15 m) under `Radio_Receiver` | static quad, UV 0–1 |
| Tuning knobs (left 0–100, right 100–200) | `Radio_Knob_Left_Pivot`, `Radio_Knob_Right_Pivot` | rotate about local Y from the rest rotation |
| Direction buttons | `Radio_Dir_North/East/South/West_Pivot` (labels K, D, G, B) | press along local +Y (into the panel) |
| Keyboard | `Keyboard_Assembly` › `Keyboard_Key_<A–Z>_Pivot`, `Keyboard_Key_Backspace_Pivot` (SİL), `Keyboard_Key_Enter_Pivot` (GİR) | press along local −Z; caps 4 cm |
| Feedback | `Radio_Lock_Lamp_Lens` (shares `UP_green`), `Listening_Signal_Meter_Needle_Pivot` (local Y), `Listening_Gain_Selector_Pivot` (local Y, volume) | the lamp needs a per-renderer material change |
| Torpedo picture | existing `Listening_Contact_CRT_Display_Layers` (contacts, sweep, arcs) | move the contact transforms |

Screen local axes in Unity (all three screens): the player's right is local −X, up is local +Z, the surface normal is local −Y; rotate any child canvas or text to match. Knobs: clockwise as the player sees it is a negative angle about local Y.
Knob values: the rest rotation shows the middle of the dial (left 50, right 150). Angle about local Y added to the rest rotation = −2.7° × (value − middle), so the ends are +135° (0 / 100) and −135° (100 / 200).

## 2026-11-28 — Submariner character source

The editable crew source and its packed paint panels live in `Assets/Characters/Submariner/Source~`. Run `run_codex_build.py` in background Blender to rebuild the rigged FBX, both locomotion clips, the 2048² game textures and the editable Blender file. Blender keeps the garments, mask fittings and webbing separate. Unity uses one skinned mesh and the existing URP material.

## 2026-11-28 — View arms and sprint

| Script | Role |
|---|---|
| `Scripts/Player/ViewArmsSway.cs` | local cosmetic motion of the first-person arms under CameraPivot: step bob (distance-based), run scale, look-lag sway, breathing |
| `Scripts/Player/PlayerMotor.cs` | + `runSpeed`, `IsRunning`, `Player/Sprint` |
| `Scripts/Editor/UnderPressureSetup.cs` | + `RunSpeed`, run child in the blend tree, `ViewArms` (Submariner_ViewArms.fbx) instead of `ArmsFP` |

`Assets/Characters/Submariner/Source~/build_view_arms.py` rebuilds `Submariner_ViewArms.fbx` from `Submariner.blend` (WRIST / FOREARM_DIR / HAND_DIR set the on-screen layout).

## 2026-11-28 — Helm drive and crosshair

| Script | What it does |
|---|---|
| `Scripts/Submarine/SubmarineDrive.cs` | scene NetworkBehaviour; server-owned SyncVars `heading`, `position`, `wheel`, `helmOwner`; integrates the virtual pose, applies the inverse to `Env_UnderwaterWorld`, moves world-space particles to custom space; `CmdTakeHelm` / `CmdLeaveHelm` / `CmdSteer` (no authority, owner-checked) |
| `Scripts/Submarine/SubmarineDriveSettings.cs` | ScriptableObject: speed, turn rate, wheel limits, interact distance, seat values (`Settings/Gameplay/SubmarineDriveSettings.asset`) |
| `Scripts/Submarine/HelmWheel.cs` | finds the wheel parts by name, measures rim centre/axis/radius, turns them by the visual wheel; grips, stand point, local pilot hands (`Submariner_HelmHands.fbx`), `wristOffset` |
| `Scripts/Player/PlayerInteractor.cs` | local player: helm prompt raycast, E to take/leave, mouse X → wheel, seats/unseats `PlayerMotor` |
| `Scripts/Player/PlayerHelmIK.cs` | on Body: both hand IK goals to the helm grips (wrist offset) while this player is the pilot |
| `Scripts/UI/CrosshairHUD.cs` | runtime overlay canvas: marker crosshair and prompt line |
| `Scripts/Player/PlayerMotor.cs` | + seated mode (`EnterSeat`, `ExitSeat`, `LookDeltaX`) |
| `Environment/Underwater/Editor/UnderwaterWorldBuilder.Corridor.cs` | procedural 1.3 km canyon corridor, seabed tiles, route life |

Authority: the server owns heading, position, wheel and the helm owner; the pilot sends wheel values (about 20 Hz, unreliable); every peer moves its own copy of the environment. Removed: `ViewArmsSway.cs`.

## 2026-11-28 — Helm wheel drag

| Script | What it does |
|---|---|
| `Scripts/Player/PlayerInteractor.cs` | local player: crosshair ray on the wheel plane, left mouse button grab, drag pointer (view locked), wheel angle from the swept angle, `CmdTakeHelm` / `CmdSteer` / `CmdLeaveHelm(finalWheel)` |
| `Scripts/Submarine/HelmWheel.cs` | turns the wheel parts (positive = clockwise); `TryPlanePoint`, `Radial`; no grips, hands or stand point any more |
| `Scripts/Player/PlayerMotor.cs` | `LookLocked`, `LookDelta` (seat mode removed) |
| `Scripts/UI/CrosshairHUD.cs` | + `SetCrosshairOffset` (crosshair follows the drag pointer) |

Removed: `PlayerHelmIK.cs`, `Submariner_HelmHands.fbx`. Authority unchanged: the server owns the wheel and its holder; `CmdTakeHelm` range-checks the sender; the host's null sender maps to its local player.

## 2026-11-28 — Cabin particle kill volume

`SubmarineDrive.BuildCabinKillVolume` makes the runtime trigger `UnderPressure_Submarine/Cabin_ParticleKill` from `Interior_Collision`; the streamed particle systems (`Outside_Water`, `Env_SubExterior`) kill particles that enter it. Purely local visuals on every peer.

## 2026-11-28 — Helm levers, gauges, sway

| Script | What it does |
|---|---|
| `Scripts/Submarine/IHelmControl.cs` | `HelmControlId` (Wheel, Speed, Nose) and the grab/drag interface used by PlayerInteractor |
| `Scripts/Submarine/HelmLever.cs` | a console lever: swings its `*_Arm` about X by the drive's value (speed notches / nose -1…1), aim by arm distance, drag by crosshair up/down |
| `Scripts/Submarine/HelmGauges.cs` | live dial needles about each dial's own spindle (KURS, METR, RUL, speed) with tremble and damped follow |
| `Scripts/Submarine/SubmarineDrive.cs` | + depth, speed notches, nose, bank and sway, inverse full pose on the world root, generic control commands |
| `Scripts/Player/PlayerAvatar.cs` | + camera lean against hull roll/pitch |

Authority: the server owns speed notch, nose target, wheel and each control's holder, plus the integrated pose; sway/bank are computed on every peer from synced values and the network clock.

## 2026-11-28 — Hull collision and impact feel

| Script | What it does |
|---|---|
| `Scripts/Submarine/SubmarineCollision.cs` | separate physics scene with a still collision copy of the environment and the hull shapes; pushes the simulated hull out of rock (ComputePenetration) |
| `Scripts/Submarine/HullImpactFeel.cs` | impact sound (2D AudioSource) and trauma camera shake, played on every peer |
| `Scripts/Submarine/SubmarineDrive.cs` | + collision in `Integrate`, `RpcHullImpact`, travel along the nose |

Authority: the server decides hits and sends `RpcHullImpact`; collision runs on every peer for prediction, the server's pose wins.

## 2026-11-28 — Canyon lane and route

| Script | What it does |
|---|---|
| `Environment/Scripts/CanyonRoute.cs` | the corridor centreline and widths (seed 4242), shared by `UnderwaterWorldBuilder` and the submarine |
| `Scripts/Submarine/CanyonLane.cs` | the canyon's sides and ends for the hull centre (walls measured by rays, gaps closed) |
| `Scripts/Submarine/SubmarineCollision.cs` | + hull as 19 grown boxes, rocks as ~3 m convex chunks, `Penetration`, `Tolerance` |
| `Scripts/Submarine/SubmarineDrive.cs` | + `Step(dt)`, recoil, no-deeper rule, back-off, lane clamp |

## 2026-11-28 — Canyon maze and minimap

| Script | What it does |
|---|---|
| `Environment/Scripts/CanyonMapData.cs` | ScriptableObject: the canyon network (nodes, passages, station, correct route), signed distance and nearest-inside queries, Catmull-Rom helper |
| `Environment/Underwater/Editor/UnderwaterWorldBuilder.Network.cs` | builds the maze (walls, clearing rings, station, seabed, life) and writes `Env_CanyonMap.asset` |
| `Scripts/Submarine/CanyonLane.cs` | keeps the hull centre inside the network (from CanyonMapData) |
| `Scripts/Submarine/CanyonMinimap.cs` | minimap texture and positions (submarine, station) in 0–1 map coordinates; not shown in any UI yet |
| `Scripts/Submarine/HullImpactFeel.cs` | + scraping bumps and shake from `SubmarineDrive.scrape` |

Removed: `Environment/Scripts/CanyonRoute.cs`, `UnderwaterWorldBuilder.Corridor.cs`. Authority: `scrape` is a server SyncVar; the minimap reads each peer's simulated pose.

## 2026-11-28 — Underwater fog colours

| Script | What it does |
|---|---|
| `Environment/Scripts/UnderwaterFog.cs` | pushes the underwater sky's gradient colours (linear) as shader globals `_UP_SkyHorizon/_UP_SkyShallow/_UP_SkyDeep/_UP_SkyParams`; `Lit_Env_Underwater` fades distant geometry into them |
## 2026-11-28 — Radio, Morse and sonar code module

| Script | What it does |
|---|---|
| `Assets/Scripts/Radio/Logic/*` (asmdef `UnderPressure.Radio.Logic`, no Unity references) | Rules: `MorseCode` (A–Z table, looping timeline), `RadioTarget` (frequency + direction, exact match, random targets), `WordRotation` (SOLARK first, then random, no repeat), `RadioModule` (Locked → Signal → Unlocked state machine, open timer only while Unlocked) |
| `Assets/Scripts/Radio/RadioSonarConfig.cs` | ScriptableObject with every tunable value; asset `Assets/Settings/Gameplay/RadioSonarConfig.asset` |
| `Assets/Scripts/Radio/RadioSonarStation.cs` | NetworkBehaviour on the scene object `RadioSonarStation`: the server runs `RadioModule`, SyncVars mirror it, `[Command(requiresAuthority = false)]` input with a range check, local knob prediction, C# events for the presenter |
| `Assets/Scripts/Radio/RadioSonarPresenter.cs` | World-space TMP canvases on the three screen quads (old monochrome look, VT323), Morse strip, open padlock, knob/lamp/contact display; adds `StationControl` to the parts |
| `Assets/Scripts/Radio/RadioAudio.cs` | Synthesised Morse tone (audio thread, DSP-clock aligned), static, control one-shots |
| `Assets/Scripts/Radio/StationControl.cs` | Clickable part: runtime trigger box from its meshes, press spring, hover swell |
| `Assets/Scripts/Radio/StationInteractor.cs` | On the Player prefab, local only: crosshair raycast, wheel/drag knobs, clicks on buttons and in-game keys (the real keyboard never types), IMGUI crosshair and hints |
| `Assets/Scripts/Radio/RadioStationParts.cs` | Finds the station parts by name under `Station_Soviet_Listening` |
| `Assets/Scripts/Editor/RadioSonarSetup.cs` | Menu *Under Pressure/Setup/Radio Sonar Station*: config, scene object, Player interactor, right dial 0–200, chalk chart (idempotent) |
| `Assets/Scripts/Editor/HandwrittenNotesSetup.cs` | Menu *Under Pressure/Setup/Handwritten Notes (Caveat Brush)*: hides the note text meshes (fuse door note, sonar note, wire card header and letters) and adds Caveat Brush TextMeshPro `Hand_<mesh>` under the same parent (idempotent, saves the scene) |
| `Assets/Scripts/Editor/WireCabinetIconsSetup.cs` | Menu *Under Pressure/Setup/Wire Cabinet Military Icons*: draws dog tag / medal / star / boot from SDF shapes into textures, hides the wire cabinet's shape meshes and adds `WireIcon_Note_*` (printed card) and `WireIcon_Socket_*` (brass badge) quads (idempotent, saves the scene) |
| `Assets/Tests/EditMode/*` (asmdef `UnderPressure.Radio.Tests`) | 72 NUnit tests for the logic |

Authority: the server owns all module state (target, word, knobs, pressed direction, typed text, state, timer start). Clients send knob values (throttled), direction presses, letters, backspace and submit; the server ignores senders farther than `serverRangeMeters` from the radio. Morse playback is derived on every peer from the `signalStart` NetworkTime SyncVar. Code results and button presses are ClientRpc events; late joiners draw from SyncVars. `PlayerMotor` gained `lookLocked` (no looking while a knob is dragged).

## 2026-11-28 — Fuse panel hookup (for the programmer)

Path in the submarine: `ModelAlignment/UnderPressure_Submarine/Submarine_Assembly/Station_Fuse_Box`. No scripts yet. Store each pivot's rest `localRotation` and rotate from it.

| Part | Names | What the code does |
|---|---|---|
| Door | `Fuse_Door_Pivot` (frame, panel, handle, hinges, note, lamp strip and `Fuse_Door_Light` are children) | closed = rest; open = `rest * Quaternion.Euler(0, 0, -135)` (swings toward the hatch; checked clear at 60, 90, 120, 135°) |
| Error lamps | `Fuse_Lamp_1` … `Fuse_Lamp_5` (1 = top), bezels `Fuse_Lamp_Bezel_n` | lit count = digit, colour = letter. Per renderer: `var m = lamp.material; m.EnableKeyword("_EMISSION"); m.SetColor("_BaseColor", c); m.SetColor("_EmissionColor", c * 1.2f);` off = base white, emission black. Material is the shared `UP_white`: never edit the asset |
| Fuses | `Fuse_Switch_<code>_Pivot` › `Fuse_Switch_<code>_Lever`, code = letter + digit (`Z3`) | rest = lever up; activated = `rest * Quaternion.Euler(-64, 0, 0)` (lever down). Find by name: `$"Fuse_Switch_{letter}{count}_Pivot"` |
| Per fuse, static | `Fuse_Switch_<code>_Body/_Guard/_Screw`, `Fuse_Plate_<code>`, `Fuse_Label_<code>` | labels are baked text meshes; shuffling at runtime needs runtime text in place of the label renderers and a code → pivot map |
| Note | `Fuse_Door_Note`, `Fuse_Door_Note_Text`, `Fuse_Door_Note_Tape` | static (door glass is `UP_smoked_glass`, see-through): Yeşil = Z, Mavi = S, Turuncu = A, Mor = F |
| Lights | `…/Fuse_Door_Pivot/Fuse_Door_Light`, `…/Station_Fuse_Box/Fuse_Box_Light` | prefab-added point lights, always on; switch them with the power state if the lit-cabin patch is unwanted |

Fuse layout, left to right as the player sees it: R1 `F4 F3 S1 Z1 A4`, R2 `S4 A1 F5 Z3 F1`, R3 `S2 A3 A2 Z4 S3`, R4 `Z2 F2 A5 Z5 S5`.

Power cut: turn off `Cabin_Lights` (`Practical_Down_A/B/C`, `Aft_Deck_Fill`; `Bow_Water_Skylight` is the water light), turn off emission per renderer on `Fixture_00/01/02_Diffuser` and `Aft_Lamp_Opal_Globe` (material `UP_lamp`, also used by `Fuse_Door_Lamp_Lens`, the helm cabinet's `Wire_Cabinet_Lamp_Lens` and the bow floodlight reflectors), and dim the Trilight ambient in `RenderSettings` if it should be darker (the panel stays readable with it black). Check in a build that the `_EMISSION` variant of the lamps is included.

No colliders: add one per fuse pivot (about 0.078 × 0.107 m) and one on the door for click rays. The cabin `AftWall` BoxCollider face (z −4.40) is behind the visible wall (−4.348). Two players: the error (colour, count), door, levers and power state must be synced by the server.

## 2026-11-28 — Helm wire puzzle hookup (for the programmer)

All under `ModelAlignment/UnderPressure_Submarine/Submarine_Assembly/Station_Helm`. No scripts yet.

| Part | Names | What the code does |
|---|---|---|
| Status lamp | `Helm_Status_Light/Helm_Status_Lens` (`_Post`, `_Bezel`, `_Cage` static) | white now; per renderer `m = lens.material; m.EnableKeyword("_EMISSION"); m.SetColor("_BaseColor", c); m.SetColor("_EmissionColor", c * 2f);` green = steering powered, red = fault. `UP_white` is shared: never edit the asset |
| State LEDs | `Helm_Wire_Cabinet/Wire_Led_Red`, `_Green`, `_Blue`, `_Yellow` | light one the same way (keyword already on in `UP_led_*`; set `_EmissionColor`); off = black emission |
| Cable | group `Wire_Cable_<c>` at the gland with children `Wire_<c>_Seg_00` … `_27`; c = `Orange`, `White`, `Black`, `Purple` | flat siblings, pose them from rope joints (below) |
| Plug | `Wire_Plug_<c>_Pivot` (children: sleeve, `_Collar`, `_Tip`, `_Pins`) | sits on the last joint; the pins reach 0.065 beyond the pivot |
| Socket | `Wire_Socket_<s>_Pivot`, s = `Triangle`, `Square`, `Star`, `Pentagon` (shown as dog tag, medal, star, boot by `WireIcon_Socket_*`) | faces the pilot; insertion direction = `socket.up`; connected plug position = `socket.position - socket.up * 0.065f` |
| Cover | `Wire_Cover_Pivot` (children `Wire_Cover`, `_Screws`, `_Handle`), `Wire_Cover_Closed_Pose` | lying on the deck. Closed: `pivot.SetPositionAndRotation(pose.position, pose.rotation)` and set every child's `localPosition` to zero (scene overrides moved some) |
| Card | `Helm_Wire_Cabinet/Wire_Note_*` | static; header and K/Y/M/S letters shown by `Hand_Wire_Note_*` TextMeshPro (Caveat Brush), the meshes hidden by *Handwritten Notes* setup |

**Cable model for physics.** Each cable is 29 joints, 28 segments of 0.03429 m (0.96 m), capsule radius 0.012. A segment's origin is its start joint and it extends along its local **−X**; rounded ends overlap, so bends leave no gap. The rest pose is already settled without any cable passing through another: read the starting joints from the segment positions, the last joint from the plug pivot. Farthest gland-to-connected-plug distance is 0.885 m, so the spare length lies on the cabinet floor and "extends" as the plug is pulled; no stretching is needed.

```csharp
// joints[0..28]: world space, from your rope solver. grp = Wire_Cable_<c>, cabinet = Helm_Wire_Cabinet
for (int i = 0; i < 28; i++) {
    seg[i].localPosition = grp.InverseTransformPoint(joints[i]);
    seg[i].localRotation = Quaternion.FromToRotation(Vector3.left, grp.InverseTransformDirection(joints[i + 1] - joints[i]));
}
plug.position = joints[28];
plug.localRotation = Quaternion.FromToRotation(Vector3.left, cabinet.InverseTransformDirection(plugDirection)); // socket.up when connected
```

Suggested solver: position-based rope (Verlet) with gravity; pin joint 0 (group position) and joint 1 (0.034 m toward the pilot's right) so the cable leaves the gland straight; pin the plug to the pointer while dragging; keep joint spacing 0.03429; push **segment against segment** of different cables (and non-neighbours of the same cable) to at least 0.024 apart, which is what makes them ride over and under; keep joints inside the cabinet: x −0.43 … 0.30, height 0.171 … 0.64, depth z 3.955 … 4.15 (submarine at the origin). The depth limit is for free joints only: the plug end at a connected socket sits at z 3.92 (socket z 3.985 minus the 0.065 plug), slightly in front of the console face (3.94) and inside the closed cover (z 3.909–3.931), so the cover must stay off while plugs are connected (the closed-cover overlap was checked in the rest pose only). Drag the plug on a plane near the front (z ≈ 3.98). Rigidbody chains with a `CapsuleCollider` per segment would also fit these sizes but are harder to keep stable.

Solutions (socket ← cable; only red's white → triangle and black → pentagon come from the user, the rest are placeholders; they are baked into the card mesh, so a change means re-exporting it):

| State | Triangle | Square | Star | Pentagon |
|---|---|---|---|---|
| Red | White | Purple | Orange | Black |
| Green | Orange | Black | White | Purple |
| Blue | Black | Orange | Purple | White |
| Yellow | Purple | White | Black | Orange |

Light: `Helm_Wire_Cabinet/Wire_Cabinet_Light` (prefab-added point light, always on). From about 0.4 m in front of the console the wheel hides the upper cabinet; a fixed puzzle camera about 0.9 m back would avoid it. No colliders on the new parts, and the cabin `HelmStation` BoxCollider (front face z 3.79) stands in front of the cabinet and card: reshape it or leave it out of the pointer ray. Two players: fault, lit LED, connections, cable shapes if both must see them, cover and status lamp must be synced by the server.

## 2026-11-28 — Power cut, fuse panel and mandatory events

| Script | What it does |
|---|---|
| `Assets/Scripts/Events/Logic/MandatoryEventGate.cs` (asmdef `UnderPressure.Events.Logic`, no Unity refs) | Minimum gap between mandatory-event starts: `CanBegin`, `TryBegin`, `MarkBegun`, `SecondsUntilAllowed` |
| `Assets/Scripts/Power/Logic/*` (asmdef `UnderPressure.Power.Logic`) | `FuseCode` (Z/S/A/F × 1–5, index = letter·5 + digit−1), `FusePuzzle` (Powered/Outage, random lamp mask, Flip → Correct/Wrong/Ignored, latch, PuzzleId), `OutageSchedule` (interval ± jitter, Clear, MakeDueNow) |
| `Assets/Scripts/Events/MandatoryEventDirector.cs` | Scene object `MandatoryEventDirector` (server side): static `CanBegin(id)` / `MarkBegun(id)` on `NetworkTime`; allows everything when absent |
| `Assets/Scripts/Events/MandatoryEventDevKeys.cs` | F9 / F10 / F11 dev keys (debug builds, host) |
| `Assets/Scripts/Power/PowerFuseConfig.cs` | Every tunable value; asset `Assets/Settings/Gameplay/PowerFuseConfig.asset` (lamp materials `UP_lamp_green/blue/orange/purple`) |
| `Assets/Scripts/Power/PowerFuseStation.cs` | NetworkBehaviour on scene object `PowerFuseStation` (at the panel): server timer → director → outage; Commands `CmdToggleDoor`, `CmdFlip` (range 3.5 m, door open, index, lockout); `RpcEvent` (outage/wrong/correct with the new puzzle); SyncVars for late join; server test hooks `ServerForceOutage`, `ServerMakeOutageDue`, `ServerFlip`, `ServerSetDoor`, `ServerCode` |
| `Assets/Scripts/Power/PowerFusePresenter.cs` | Door and lever springs, lamp reveal, prediction of local clicks, re-sync after 0.75 s of disagreement; adds `FuseControl` + trigger boxes (door pivot, each fuse body) |
| `Assets/Scripts/Power/ShipPower.cs` | One power level → cabin lights, `UP_lamp` emission (MPB), Trilight ambient; cut/restore/sputter sequences; `IsPowered`, `PowerLevelChanged`, `PoweredChanged` (hook for the future red emergency light) |
| `Assets/Scripts/Power/PowerAudio.cs` | Synthesised hum/crackle loop (audio thread) and one-shots |
| `Assets/Scripts/Power/FuseControl.cs`, `Assets/Scripts/Interaction/IAimTarget.cs`, `AimTriggerBox.cs` | Clickable target interface shared with `StationInteractor` (radio controls first, then `IAimTarget`); the trigger-box fit taken out of `StationControl` |
| `Assets/Scripts/Player/ViewKick.cs` | Local camera kick spring applied in `PlayerAvatar.LateUpdate` |
| `Assets/Scripts/Editor/PowerFuseSetup.cs` | Menu *Under Pressure/Setup/Power Fuse Station* (idempotent): config, lamp materials, station, director, saves the scene |
| `Assets/Tests/EditMode/Power/*` (asmdef `UnderPressure.Power.Tests`) | Gate, code, puzzle, schedule tests |

**Authority:**
- The server owns the puzzle, the schedule, the door, the latched levers and the lockout.
- Clients send door toggles and flips; the server ignores senders farther than 3.5 m from the panel.
- Events are ClientRpcs carrying the new puzzle; SyncVars serve late joiners.
- `RadioSonarStation` asks the director before its code change (`radio-code-change`) and records forced changes. `RadioModule.Tick(dt, mayRotate)` holds the timer at 0 while waiting; new server hook `ServerMakeRotationDue`.
- Nothing is held by a player, so a disconnect releases nothing.
- Radio on ship power (2026-11-28): `RadioSonarStation.power` reads `PowerFuseStation.Powered` (a SyncVar, the same on every peer). Without power the server pauses `RadioModule`, refuses radio Commands and restarts the Morse `signalStart` when power returns. The presenter (`UpdatePower`, `ApplyScreenPower`) and `RadioAudio` (`powered` flag, PowerOff/PowerOn cues) show it locally.

## 2026-11-28 — Helm wire fault (working cable puzzle)

| Script | What it does |
|---|---|
| `Assets/Scripts/Wire/Logic/*` (asmdef `UnderPressure.Wire.Logic`, no Unity refs) | `WireSolution` (enums `WireCable` Orange/White/Black/Purple, `WireSocket` Triangle/Square/Star/Pentagon = dog tag/medal/star/boot, `WireLed` Red/Green/Blue/Yellow; the card table, Turkish names), `WirePuzzle` (StartFault with a random LED, TryInsert → Correct/Solved/Wrong/ShortCircuit/Ignored, PendingReset, ResetAfterWrong with a different LED, Unplug, PlugMask 4×3 bits), `RopeSim` (`Rope` + `RopeSim.Step`: Verlet, distance constraints, segment–segment contacts between cables, cabinet box (except `Rope.BoxFreeTail` last joints while the plug is held or plugged), floor friction, grid broadphase; `System.Numerics`) |
| `Assets/Scripts/Wire/WireCabinetConfig.cs` | Every tunable value; asset `Assets/Settings/Gameplay/WireCabinetConfig.asset` (spark material `UP_wire_spark`) |
| `Assets/Scripts/Wire/WireCabinetStation.cs` | NetworkBehaviour on scene object `WireCabinetStation` (at the cabinet): two `OutageSchedule`s (first 120 ± 15 s, then 360 ± 30 s from the repair) → director (`wire-fault`) → fault, only with power; Commands `CmdGrab`, `CmdHold` (unreliable), `CmdRelease` (range 3.5 m, power, fault, holder); 2 s reset after a wrong cable; short circuit calls `PowerFuseStation.ServerShortCircuit()`; `RpcEvent`; SyncVars + SyncLists `holders`, `heldPositions` (cabinet local); test hooks `ServerForceFault`, `ServerMakeFaultDue`, `ServerInsert`, `ServerCorrectSocket`, `ServerSolution` |
| `Assets/Scripts/Wire/WireCabinetPresenter.cs` | Finds the cabinet parts by name, status lamp (own material instance, green/red/dark), lit LED (MPB emission), red badge (own material instances of `WireIcon_Socket_*`), local rope simulation of the four cables (fixed step, sleeps 3 s after the last change; pins: gland joints 0–1, plug + the joint behind it when held or plugged), plug drag on the plane of the socket mouths, short-circuit sparks/flash/kick/message; sounds through `PowerAudio` cues |
| `Assets/Scripts/Wire/WirePlugControl.cs`, `Assets/Scripts/Interaction/IAimDragTarget.cs` | A plug as a hold-and-drag crosshair target; `StationInteractor` begins the drag on the press, feeds the ray while held, ends on release |
| `Assets/Scripts/Power/PowerFuseStation.cs` › `ServerShortCircuit()` | Starts the normal outage now (skips the gap, still recorded); the next timed cut counts from the repair |
| `Assets/Scripts/Radio/StationInteractor.cs` | Also: `IAimDragTarget` drag, `HelmStation` box looked through like `ListeningStation`, static `Flash(text, hint, seconds)` warning under the crosshair |
| `Assets/Scripts/Events/MandatoryEventDevKeys.cs` | Also F8 (force the wire fault), F7 (make it due), hold C = lower the local camera 0.4 m (debug builds; test stand-in until crouching exists) |
| `Assets/Scripts/Editor/WireCabinetSetup.cs` | Menu *Under Pressure/Setup/Wire Cabinet Station* (idempotent): config, spark texture and material, station + presenter linked to `PowerFuseStation` and `PowerAudio`, saves the scene |
| `Assets/Tests/EditMode/Wire/*` (asmdef `UnderPressure.Wire.Tests`) | Solution, puzzle and rope tests |

**Authority:**
- The server owns the puzzle, the schedules, the 2 s reset timer and who holds which plug; clients only ask.
- Cable shapes are not synced: each peer simulates them from the synced pins (plugs in sockets, held positions sent at 15 Hz).
- A holder who disconnects drops the plug (checked every server frame against `NetworkServer.spawned`).
- The wire fault is a mandatory event (`wire-fault`); the short circuit's outage is recorded as `power-cut`.

## 2026-11-28 — Oxygen pressure station hookup (for the programmer)

Rules and numbers: `MAIN_GDD.md` › *Oksijen basınç istasyonu*. Model only: no scripts, input, colliders, sound, particles or alarm light yet.
All parts are under `ModelAlignment/UnderPressure_Submarine/Submarine_Assembly/Oxygen_Station`. **A** is the bow-side pump (the player's left), **B** the aft one.
One value drives everything: `p` = pressure 0…100 (server-owned). Store each pivot's rest `localRotation` / `localPosition` in `Awake`.
Preview pictures (states applied by hand, no code): `Assets/Models/Gemi/Source~/Previews/Oksijen_*.png`.

| Part | Names | What the code does |
|---|---|---|
| Gauge needle | `O2_SharedGauge/Oxygen_Gauge_Needle_Pivot` | `localRotation = rest * Quaternion.Euler(0, -2.7f * p, 0)` (rest = 0 %, sweep 270°) |
| Bar | `O2_BarSeg_01` (bottom) … `O2_BarSeg_20` | segment `i` lit when `p >= (i - 1) * 5`; per renderer `MaterialPropertyBlock` `_BaseColor` = c, `_EmissionColor` = c × 0.9; off = `SetPropertyBlock(null)`. c: 01–15 `(0.35, 0.88, 0.43)`, 16–18 `(1, 0.76, 0.15)`, 19–20 `(1, 0.22, 0.15)`. Materials `UP_o2_seg_*` already have `_EMISSION` on, emission black |
| Swelling | `O2_<s>_PressureBottle`, `_RetainingBand_0/1`, `_Buckle_0/1`, `_CylinderID_Print` (12 parts) | `SkinnedMeshRenderer` (set up in the prefab), blend shape 0 `Swell`: `w = 90 * Mathf.SmoothStep(0, 1, Mathf.InverseLerp(50, 100, p))` on all 12 (w 90 ≈ 15 % wider) |
| Heating | the two `O2_<s>_PressureBottle` renderers only (`UP_o2_tank`, `_EMISSION` on) | heat from the points (70, 0) (75, 0.22) (85, 0.72) (90, 0.88) (99, 1); `_BaseColor = Color.Lerp(Color.white, new Color(0.46f, 0.25f, 0.22f), heat)`; `_EmissionColor = new Color(0.36f, 0.12f, 0.015f) * Mathf.SmoothStep(0, 1, Mathf.InverseLerp(78, 99, p))` |
| Pumps | `Oxygen_Release_A_Pivot`, `Oxygen_Release_B_Pivot` (children: `_Stem`, `_GripCrosshead`, `_GripClampBolt_0/1`, `_GripBar`, `_GripCollar_0/1`, `_RedTGrip_0/1`, `_GripStop_0/1`, `_GripButton_0/1`) | press: `localPosition = rest + new Vector3(0, 0, -0.16f * t)`, t 0…1. While both are held, t follows the drop (`t = 1 - p / pAtStart`); let go → spring back to 0 |
| Vent (steam and "psss") | `Oxygen_Vent_A_Point`, `Oxygen_Vent_B_Point` | there is no nozzle model: the point sits on the outer face of each valve block. Particles and a 3D sound at the point; spray direction `point.TransformDirection(new Vector3(±0.85f, -0.53f, 0))`, + for A, − for B (outward, toward the player) |
| Alarm lamps (4) | pivots `Oxygen_Alarm_<L\|R>_<Yellow\|Red>_Pivot` (children `O2_Alarm_<side>_<tier>Bulb` and `…<tier>Reflector`), static lenses `O2_Alarm_<side>_<tier>Lens` (`UP_o2_glass_yellow` / `_red`, `_EMISSION` on, black). L is the player's left | yellow on for `75 <= p < 90`, red on for `p >= 90` (never both). On: spin `rest * Quaternion.Euler(0, 0, angle)` (faster from 90) and per renderer `MaterialPropertyBlock` `_EmissionColor` = c × 1.1 (lens) / c × 3 (bulb), c yellow `(1, 0.66, 0.06)`, red `(1, 0.08, 0.04)`. Off: `SetPropertyBlock(null)`. A light, if added, points along the pivot's local −Y (away from the reflector) |
| Siren | `Oxygen_Alarm_Horn_Point` (top centre of the panel, one 3D source for both sounders) | loud `AudioSource` from `p >= 75`, faster from 90, silent below 75 |

**Clicking.** `IAimTarget` has only `Click()`: holding needs an addition (press / release, e.g. an `IHoldTarget`) in `StationInteractor`.
Put an `AimTriggerBox` on each pump pivot (grip ≈ 0.35 × 0.07 × 0.07 m). The cabin `Interior_Collision/OxygenStation` BoxCollider
(front face x 1.475) encloses both grips, so the crosshair ray hits it first: skip it in `StationInteractor.Aim` the way
`ListeningStation` is skipped. One player must not hold both pumps.

**Lights.** `PC_RPAsset` allows 4 additional lights per object and the cabin already uses them: at most one small light per
unit, in the active colour only (or one shared light in front of the panel), enabled only during the alarm; check the cabin
lamps do not drop out. Do not add it to `ShipPower` (the alarm runs on battery). Gauge and pumps ignore the power cut;
whether the bar stays lit in a cut is open in the GDD.

**Events and network.** Oxygen is exempt from `MandatoryEventDirector` (do not call it). Follow the `PowerFuseStation` pattern
(scene `NetworkBehaviour`, presenter, config asset, setup menu, logic asmdef with tests). The server owns `p`, who holds which pump,
the venting state and the explosion; pressure rises only with two connected players; a disconnect must release the held pump; late
joiners draw from SyncVars. Check in a build that the `_EMISSION` variants are included.

**Model rules.** Keep the part names: the prefab's `SkinnedMeshRenderer` swaps point at the FBX parts by id, so a renamed or removed
swelling part needs the swap redone. FBX export from Blender 5.3: object types Empty + Mesh + Other, Apply Scalings = FBX Units Scale,
Forward −Z, Up Y, Use Space Transform on, Apply Transform off, Smoothing = Face, no animation (a re-export of the untouched file with
these settings matched the shipped FBX object for object).

## 2026-11-28 — Periscope hookup (for the programmer)

Rules: `MAIN_GDD.md` › *Periskop*. Model only: no scripts, input, collider, camera, sound or network yet; the binocular view is a later mechanic.
Inner parts: `Submarine_Assembly/Station_Periscope` (aft compartment, centre of the ceiling between its lamp and the passage door; moved there at the user's request, about 1.4 m aft of the outer mast).
Outer head: `Exterior_Hull/Sail_And_Deck/Periscope_Head_Train_Pivot` (children `Observation_Head`, `Optical_Glass`, `Mast_Tip` were re-parented under it, world positions unchanged).
Axes in Unity (measured on the prefab): on every periscope pivot the local **Z** axis is world up and the local **Y** axis points to the bow (`transform.up` = view direction at rest). Store rest `localRotation` / `localPosition` in `Awake`; check the turn sign once (the submarine's Y angles come in mirrored).
Preview pictures: `Assets/Models/Gemi/Source~/Previews/Periskop_*.png` (rest, aimed at, in use, from the aft door, the aft view with the propeller).

| Part | Names | What the code does |
|---|---|---|
| Train (turn) | `Periscope_Train_Pivot` | `localRotation = rest * Quaternion.Euler(0, 0, yaw)`, yaw 0…360 from the mouse; turn `Periscope_Head_Train_Pivot` by the same yaw |
| Lift (slide) | `Periscope_Lift_Pivot` (child of the train) | `localPosition = rest + new Vector3(0, 0, -drop)`: drop 0.10 while aimed at (target `Periscope_Lift_Hover`), 0.40 in use (`Periscope_Lift_InUse`, eyepiece at 1.62 m) |
| User pose | `Periscope_Eye_Point` (eyes), `Periscope_Grip_L_Point`, `Periscope_Grip_R_Point` (hands, IK targets; all under the lift), `Periscope_Stand_Point` (floor spot, under the train, turns with it) | in use: the player stands on the stand point facing the eyepiece, head to the eye point, hands on the grips; the other player sees this pose |
| View | `Periscope_View_Point` (under the outer head, in front of the glass) | camera at the point, `LookRotation(point.up, point.forward)`; full 360° |
| Fixed | `Periscope_Well_Flange`, `_Sleeve`, `_Gland`, `_Bolts`, `_Gland_Nuts`, `Periscope_Bearing_Ticks` | do not move |

**Propeller.** From the view point turned aft, the upper blades of `Propeller_Pivot` are in sight (the hub is behind the upper rudder), so the propeller must spin while the submarine moves.

**Clicking and network.** Aim target on the body (`AimTriggerBox`, about 0.5 × 0.3 × 0.3 m around `Periscope_Body` and the handles; no collider yet). Aimed at → hover drop and an E prompt; E → in use (walking locked); E or Esc → leave. Follow the `PowerFuseStation` pattern; the server owns who uses the periscope and the yaw so the other player sees the turn, the drop and the pose; a disconnect frees it; late joiners draw from SyncVars. What happens when both players try it at once is open in the GDD.

**Model rules.** Same FBX export settings as the oxygen station (Smoothing = Face). The tube stays hidden in the sleeve at full drop (tube top 2.68 m, sleeve bottom 2.62 m); do not lower it more than 0.40.

## 2026-11-28 — Oxygen pressure station (code)

| Script | What it does |
|---|---|
| `Assets/Scripts/Oxygen/Logic/OxygenPressure.cs` (asmdef `UnderPressure.Oxygen.Logic`, no Unity refs) | `OxygenRules` + `OxygenPressure`: piecewise fill, vent start/stop/finish, `NeedsRelease`, burst; `Step(dt, filling, pumpA, pumpB)` returns `OxygenStep` flags |
| `Assets/Scripts/Oxygen/OxygenConfig.cs` | Every tunable value; asset `Assets/Settings/Gameplay/OxygenConfig.asset` (made by the setup menu) |
| `Assets/Scripts/Oxygen/OxygenStation.cs` | NetworkBehaviour on scene object `OxygenPressureStation` (at the middle of `Oxygen_Station`): runs the rules on the server, SyncVars (pressure, filling, venting + start time/duration, holders, exploded), `CmdPress`/`CmdRelease`, `RpcEvent`, restart via `ServerChangeScene` of the active scene; static `DevPartner` |
| `Assets/Scripts/Oxygen/OxygenPresenter.cs` | Finds the model parts by name (SYSTEM_MAP hookup table above), adds `OxygenPumpControl` + trigger boxes on the pump pivots, client pressure prediction, needle/bar/swell/heat/alarm/pumps, steam/burst/shrapnel particles, blast light, game-over overlay (IMGUI) |
| `Assets/Scripts/Oxygen/OxygenAudio.cs` | Procedural loops (two siren wails, valve hiss) and one-shots (pump engage/locked/release, valve open/close, groans, blast, ringing) |
| `Assets/Scripts/Oxygen/OxygenPumpControl.cs` | `IAimDragTarget` on each pump: press = take hold, release = let go |
| `Assets/Scripts/Radio/StationInteractor.cs` | Also: looks through the cabin's `OxygenStation` block collider |
| `Assets/Scripts/Events/MandatoryEventDevKeys.cs` | Also F6 (oxygen pressure 74/89/98 %), F5 (stand-in partner) |
| `Assets/Scripts/Editor/OxygenStationSetup.cs` | Menu *Under Pressure/Setup/Oxygen Pressure Station*: config, `UP_o2_steam.mat` (alpha, soft dot), links `UP_wire_spark.mat` and VT323, creates/updates the station object, saves the scene |
| `Assets/Tests/EditMode/Oxygen/` (asmdef `UnderPressure.Oxygen.Tests`) | 37 rule tests (timings, vent, refusals, burst) |

**Authority:** the server owns the pressure, holders, vent and burst; clients only send press/release and draw. Pressure on a pure client is extrapolated along the same curve for up to 0.5 s between updates; a vent is drawn from its synced start time. A missed burst RPC is caught from the `exploded` SyncVar. Not a mandatory event.


Restart support (same task): `UPNetworkManager` clears `networkSceneName` in `OnServerSceneChanged` (a later joiner is not told to reload) and its `Start`/`Update` skip the duplicate copy in a reloaded scene; `MandatoryEventDirector` lets the newest instance take over `Instance`.

## 2026-11-28 — Crouch, zoom, beams, seaweed

| Script / asset | What it does |
|---|---|
| `Scripts/Player/PlayerCrouchPose.cs` | crouch body pose after the Animator from `PlayerMotor.CrouchAmount` (hips, two-bone legs, lean) |
| `Scripts/Player/PlayerMotor.cs` | + Ctrl crouch (`crouching` SyncVar, client to server), right-mouse zoom (`ZoomAmount`) |
| `Environment/Underwater/Beam_Env_Underwater.shader` | additive searchlight cone in the water |
| `Environment/Underwater/Lit_Env_Underwater.shader` | + `_SWAY` (seaweed current and wake push) |
| `Scripts/UI/CrosshairHUD.cs` | + drag-arrows icon (`SetStationHand(visible, adjusting)`) |

Authority: `crouching` is owner-written (PlayerMotor syncDirection ClientToServer); the pose is drawn locally on every peer.
## 2026-11-28 — Opening intro

| Script | What it does |
|---|---|
| `Assets/Scripts/Intro/Logic/IntroTimeline.cs` (asmdef `UnderPressure.Intro.Logic`, no Unity refs) | Shot lengths → current shot and local time, skip fade, single `Ended` event |
| `Assets/Scripts/Intro/IntroConfig.cs` | Shot lengths, medal lights and materials, screen colours and fonts, agent model/controller/scale/spots, volume, `editorStartShot` for tuning; asset `Assets/Settings/Gameplay/IntroConfig.asset` |
| `Assets/Scripts/Intro/IntroDirector.cs` | On scene object `Intro`. Plays the seven shots with its own camera (depth +50; Main Camera's culling mask is 0 meanwhile), builds the medal mesh, softbox reflection probe and two spot lights at (0, 5000, 0), the two agents, cabin lamp flicker; skip keys; restores fog, ambient, reflections, cursor and the camera mask; `DeferHost(Action)` for the network manager; statics reset on `SubsystemRegistration` (Play Mode without domain reload) |
| `Assets/Scripts/Intro/IntroScreens.cs` | Screen-space overlay (sorting 30000, 1920×1080 reference): medal title and line, dossier, map (Natural Earth chart, lon/lat projection, animated confirmed and projected tracks), sonar scope, title, letterbox, fade, glitch strips, skip hint; textures made in code |
| `Assets/Scripts/Intro/IntroAudio.cs` | Synthesised drone, medal swell and ping, ticks, CRT on, sonar ping, title hit, glitch |
| `Assets/Scripts/Multiplayer/UPNetworkManager.cs` | Also: `Start` asks `IntroDirector.DeferHost(HostNow)` before auto-hosting |
| `Assets/Scripts/Editor/IntroSetup.cs` | Menu *Under Pressure/Setup/Intro*: imports the emblem (height map → normal map), `M_IntroMedalFront/Back.mat`, config links (VT323 SDF, LiberationSans SDF, `Character_01.fbx`, `Sailor.controller`), scene object `Intro`; saves the scene |
| `Tools/Intro/make_emblem.py` | Draws `Assets/Art/Intro/Emblem_Albedo.png` and `Emblem_Height.png` (Pillow) |
| `Assets/Tests/EditMode/Intro/` (asmdef `UnderPressure.Intro.Tests`) | 7 timeline tests |

**Authority:** local only, nothing networked. Each peer plays its own intro; the host's server starts after it.

## 2026-11-28 — Tutorial

| Script | What it does |
|---|---|
| `Scripts/Tutorial/TutorialDirector.cs` | server flow of the start-of-game tutorial: lessons in order, hints on time or wrong moves, holds the events, keeps oxygen safe; SyncVars active/step/hint, RpcSay/RpcEnd |
| `Scripts/Tutorial/TutorialPresenter.cs` | dark cabin (ShipPower), spotlight per lesson, subtitles, end crackle and lights back |
| `Scripts/Tutorial/TutorialRadio.cs` | on `TwoWayRadio`: radio-filtered voice from the speaker grille, static, click; voice wire on the display, swell and tremble by loudness |
| `Scripts/Tutorial/TutorialConfig.cs` | lessons, lines (clip + subtitle), timings, look and sound |
| `Scripts/Editor/TutorialSetup.cs` | Under Pressure/Setup/Tutorial: config from TUTORIAL_LINES.md, scene objects, the radio cube |
| `Scripts/Events/MandatoryEventDirector.cs` | + `Held` (no event starts on its own) |
| `Scripts/Wire/WireCabinetStation.cs` | + `shortCircuitSuppressed` |

Authority: the server runs the tutorial; every peer draws it from the SyncVars and the line RPCs.

## 2026-11-28: Character shadow from one light

| Script | What it does |
|---|---|
| `Assets/Scripts/Player/CharacterShadowLight.cs` | On each character (added by PlayerAvatar.Awake and IntroDirector.SpawnAgents): picks the strongest shadow-casting light at the character and sets the renderers' rendering layers so only that light draws its shadow; gives every shadow light a slot (rendering layers 2-7) and custom shadow layers. Local visuals on every peer; nothing networked. |

## 2026-11-28: Seabed atmosphere

| Script | What it does |
|---|---|
| `Assets/Environment/Scripts/SeabedAtmosphere.cs` | On `Env_SeabedAtmosphere`: follows the moving underwater world's pose; fades each particle emitter by distance from the camera (22-60 m). Visual only, local on every peer. |
| `Assets/Environment/Underwater/Editor/SeabedAtmosphereBuilder.cs` | Menu Tools/Under Pressure/Build Seabed Atmosphere: builds the seep, silt and plankton emitters along the canyon map, saves the prefab and places it in the scene. |

## 2026-11-28 — Torpedo joystick hookup (for the programmer) and wire cabinet glass cover

Design delivery only: no scripts. The console layout, joystick, screen and glass cover are scene objects and overrides in `SampleScene`; model import settings (material remaps) are in the `.meta` files.

Models: `Assets/Models/Helm/Source~/build_helm_torpedo_station.py` (Blender, background) writes `Helm_Joystick.fbx` and `Helm_Wire_Cover.fbx`. Keep their hierarchies at most two levels deep: the baked-axis export turns anything deeper by 90 degrees.

**Joystick** — scene root `Helm_Torpedo_Joystick` (world (1.14, 0.987, 4.067), X 310: local +Y is the panel normal, local +Z up the slope, the player is toward local −Z). No scripts, colliders or network yet.

| Part | Names | What the code does |
|---|---|---|
| Static | `Torpedo_Joystick_Base`, `Torpedo_Joystick_Legend_Text` | module plate, box, flange, boot seat, TORPEDA plate |
| Stick | `Torpedo_Joystick_Stick` (the bellows mesh; origin = gimbal, local (0, 0.052, 0.018)) with children `Torpedo_Joystick_Grip` and `Torpedo_Joystick_Button` | tilt from the rest rotation: local X = toward/away from the player (positive = grip up the slope), local Z = left/right; about ±20 degrees (checked: no gap at the bellows' foot at 20) |
| Button | `Torpedo_Joystick_Button` (origin on the grip surface, player side) | press along local +Z by about 2–3 mm |

Grab target: the grip spans about 0.11–0.25 m along the root's local +Y. Add the collider or aim test with the gameplay script, following `IHelmControl` / `PlayerInteractor` or `StationControl`. Authority, the holder, state sync and late join come with the design.

**Wire cabinet cover** — scene root `Helm_Wire_Glass_Cover` › `Wire_Glass_Cover_Hinge` (left edge, back face, at world (−0.515, 0.465, 3.929)) › `Wire_Glass_Cover_Frame`, `_Glass`, `_Rivets`, `_Hinges`, `_Handle`. To open it later, turn the hinge about local Y (positive angles bring the free edge toward the player; not checked for clipping), add a click collider, and let plugs be grabbed only while it is open (as `PowerFuseStation` does for the fuse door). Until then it has no collider, so the wire puzzle's rays pass through. It replaces `Wire_Cover_Pivot` / `Wire_Cover_Closed_Pose` (the old pivot is inactive in `SampleScene`; it stays in the FBX).

**Torpedo screen** — scene root `Helm_Torpedo_Screen` (from `Helm_Torpedo_Screen.fbx`; world (1.14, 1.119, 4.167), X 15: on the top edge of the joystick plate, leaning back) › `Torpedo_Screen_Casing`, `Torpedo_Screen_Plate_Text`, `Torpedo_Screen_Bracket`, `Screen_Torpedo`. No script, collider or light; the three lamps are static lenses (`UP_green`, `UP_amber`, `UP_red`) and the knobs do not turn.

| What | Where |
|---|---|
| Screen quad | `Screen_Torpedo`, 0.30 x 0.1875 m, UV 0–1 (u to the player's right, v up), faces local −Z |
| Material | `Assets/Models/Helm/Materials/UP_torpedo_screen.mat` (URP Lit, the picture is the **emission map**, emission white) |
| Finished looks (1280 x 800 = 320 x 200 pixel art x 4, with scanlines) | `Assets/Models/Helm/Textures/T_TorpedoScreen_Ready` (assigned now), `_Loading` (45 %, 08), `_Empty` |
| Layers to animate (full screen) | `T_TorpedoScreen_Layer_Background` (opaque: frame, panels, empty tube and meter, with scanlines), `_Layer_Torpedo` (grey shading, tint it), `_Layer_Ghost` (dashed outline, white), `_Layer_Arrows` (the three chevrons, white) |
| Layout in 320 x 200 pixels from the top left (x 4 for texture pixels) | status banner 6,21–313,41 (word centred, 5 x 7 font at 2x); torpedo 262 x 34 at 26,64; load bar: 20 segments 8 x 12 from x 40 every 10, top 120; percentage right-aligned at 308, top 119; count digits 18 x 30 at 22,154 and 44,154; rack torpedoes 148 x 11 at x 132, tops 150 / 164 / 178; chevrons from 290,151 every 13 |
| Colours (sRGB) | ink 150,232,180; ready 72,222,104; loading 250,176,44; warning 232,62,42; panel line 46,100,74; background 8,22,18 |

For the programmer: either swap the emission map between the three looks (a per-renderer property block), or build a live screen on the quad from the layers and the layout above (as `RadioSonarPresenter` builds its screens). Percentage, count and status word are baked into the three finished pictures, so live values need the second way; the 5 x 7 font is in the art script. For a power cut, dim the emission (`ShipPower` already dims named emissive renderers); whether it goes dark is an open design question. The pictures are drawn by `Assets/Models/Helm/Source~/make_torpedo_screen.py` (art source, needs Pillow).

## 2026-11-28 — Two-way radio hookup (for the programmer)

Design delivery only: no scripts. Scene root `TwoWayRadio` (instance of `Assets/Models/TwoWayRadio/TwoWayRadio.fbx`; world (-1.6963, 0.7905, -0.482), yaw 270: local -Z is the face, toward the aisle; local +X is the player's right). The material remaps are in the FBX `.meta` (the radio's own materials are in `Assets/Models/TwoWayRadio/Materials`). Rebuild with `blender -b --factory-startup --python Assets/Models/TwoWayRadio/Source~/build_two_way_radio.py` (it also bakes the paint atlas through `paint_rust.py`), keeping every object top level. All parts are direct children named `TwoWayRadio_<part>`.

| Part | Notes for code |
|---|---|
| `Speaker_Grille` | the loudspeaker: put the 3D `AudioSource` here (origin at the grille centre, on the face) |
| `Lamp_Call` | off (`UP_led_red`); for example lit while a message plays (rule open). `Lamp_Power` is lit (`UP_lamp_green`) |
| `Screen`, `Screen_Text` | `Screen`: dark glass, unlit segments and the MGTS legend; `Screen_Text`: the lit digits 156.800 (`UP_radio_led`); hide it to draw a live readout |
| `Meter_Needle` | origin at the needle pivot; rests 28 degrees left of upright, the scale spans -50 to +50 degrees about the face normal |
| `Toggle_Power`, `Toggle_Call` | origins at each lever foot; both modelled up |
| `Knob_Channel`, `Knob_Volume`, `Knob_Squelch` | origins on the control panel at each knob axis; the axis is the face normal (leans back 10 degrees) |
| `Handset`, `Handset_Cradle`, `Handset_Cord` | separate meshes; the cord is rigid, so picking the handset up needs a runtime cord |
| `Case`, `Yoke`, `Feet`, `Supply_Leads` | static |

No colliders: add them (or aim triggers, as `AimTriggerBox` does) with the gameplay script. The lamps and digits are not in `ShipPower`'s emissive list.

## 2026-11-28 — Cabin lamps hookup (for the programmer)

Design delivery only: no scripts.

| What | How code uses it |
|---|---|
| Torpedo alarm | scene root `TorpedoAlarmLamps` › `Animator` (controller `Assets/Models/CabinDecor/Animations/TorpedoAlarm`): `animator.SetBool("Alarm", true/false)` starts and stops all five lamps together (1 s blink). The server should decide when; set the bool on every peer from synced state, so late joiners see it. Lamps are children `TorpedoAlarm_01..05` › `Light`, `Decor_AlarmLamp_Glow`; the clip binds those paths, so renaming or moving them out of the group breaks the blink |
| Atmosphere flicker | `UnderPressure_Submarine/FlickerLamp_01..03`, each an `Animator` with one looping clip (stepped `Light.m_Intensity` and glow `MeshRenderer.m_Enabled`). Runs on its own and is not synced between peers |
| Power cut | `ShipPower.lightNames` / `emissiveNames` list `FlickerLamp_Light_0N` / `FlickerLamp_Glow_0N`: `ShipPower` owns the light's `enabled` and the glow's emission, the clip owns intensity and the renderer's `enabled`. Do not animate `Practical_Down_*` or `Fixture_*` the same way: `ShipPower` writes their intensity and emission |
| Torpedo alarm in a power cut | not in `ShipPower`'s lists, so it can blink in the dark (rule open, MAIN_GDD) |

## 2026-11-28 — Helm sonar map screen

| File | Role |
|---|---|
| `Scripts/Submarine/SonarMapScreen.cs` | 3D sonar map on the helm CRT: height texture from `CanyonMinimap.DistanceField`, terrain grid, sub mark and SUB tag, offscreen camera (layer `SonarMap`) into a render texture; sets the `_Sonar*` shader globals each frame |
| `Scripts/Submarine/CanyonMinimap.cs` | now also `DistanceField(metresPerPixel, out w, out h, reach)` and `WorldMin` (shared by the minimap picture and the sonar screen) |
| `Models/Helm/Shaders/Map_Helm_Sonar.shader` | terrain / sub mark (`_SONAR_MARKER`) / SUB tag (`_SONAR_LABEL`): grid and contour lines, ping front, afterglow, echo ring, optional station ring |
| `Models/Helm/Shaders/CRT_Helm_Sonar.shader` | the tube face: barrel curve, scanlines, bloom ring, rolling band, flicker, vignette |
| `Models/Helm/Source~/build_helm_sonar_screen.py` | Blender source of `Helm_Sonar_Screen.fbx` (imports helpers from `build_helm_torpedo_station.py`) |

## 2026-11-28 — Periscope (code)

| Script / asset | What it does |
|---|---|
| `Assets/Scripts/Periscope/Logic/PeriscopeSeat.cs` (asmdef `UnderPressure.Periscope.Logic`, no Unity refs) | One user at a time (`TryUse` → Accepted / Busy / AlreadyUsing / NoPlayer), `Leave`, `Release`, user-only `SetYaw`, `Wrap` / `Delta` / `Follow` (short way round) |
| `Assets/Scripts/Periscope/PeriscopeConfig.cs` | Every tunable value; asset `Assets/Settings/Gameplay/PeriscopeConfig.asset` (hover 0.10 / use 0.40 m, yaw per pixel, sign, reach 2.4, server range 3.0, stand closer 0.2, FOV 50, tilt 22°, blink, propeller speed and axis) |
| `Assets/Scripts/Periscope/PeriscopeStation.cs` | NetworkBehaviour on scene object `PeriscopeStation` (at the inner periscope): SyncVars `user` (netId) and `yaw`; `CmdUse` (range check), `CmdLeave(finalYaw)`, `CmdSetYaw` (unreliable, user only); releases a user who left or walked away; never asks the ship's power |
| `Assets/Scripts/Periscope/PeriscopePresenter.cs` | Finds the parts by name (hookup table above), lift (SmoothDamp), train + outer head by yaw, camera anchor under `Periscope_View_Point` (tilted down), aim box `Periscope_AimBox` under the train pivot (grown down by the hover drop), local use loop (E / Esc, mouse yaw, throttled send, body on the stand point, motor lock, camera override, HUD), pose on the user's body on every peer, propeller spin, blink and hint (IMGUI) |
| `Assets/Scripts/Periscope/PeriscopeControl.cs` | `IAimTarget` on the aim box: label PERİSKOP / DOLU, hint; E itself is read by the presenter |
| `Assets/Scripts/Player/PlayerPeriscopePose.cs` | Hand IK to the grips, elbow hints, look-at into the eyecup, blend in/out; added at runtime by `PlayerAvatar` |
| `Assets/Scripts/Player/PlayerMotor.cs` | + `stationLocked` (no walk/crouch/body look, Esc does not free the cursor), `escapeConsumedFrame` |
| `Assets/Scripts/Player/PlayerAvatar.cs` | + `viewOverride` / `viewOverrideFov` / `viewOverrideNearClip` (camera from the periscope head), restores FOV and near clip |
| `Assets/Scripts/Player/PlayerLookIK.cs` | stands down while the periscope pose is active (`HasLook`, `LookPosition` for its blend) |
| `Assets/Scripts/Radio/StationInteractor.cs`, `Assets/Scripts/Player/PlayerInteractor.cs` | do nothing while `stationLocked` (their rays would start at the outer head) |
| `Assets/Scripts/Editor/PeriscopeSetup.cs` | Menu *Under Pressure/Setup/Periscope*: config asset, scene object `PeriscopeStation` (NetworkIdentity, station, presenter) at the periscope mesh centre; saves the scene |
| `Assets/Tests/EditMode/Periscope/` (asmdef `UnderPressure.Periscope.Tests`) | 20 rule tests |

**Authority:** the server owns who uses the periscope and the yaw. A client enters only after the `user` SyncVar names it (two simultaneous E presses cannot both get in); it predicts its own turn and sends it at most every 0.05 s, with the final yaw in the leave. Leaving is predicted locally (a `leavePending` flag stops a re-entry until the server clears `user`). Late joiners draw the lift, turn and pose from the two SyncVars. The local player's body is placed on the stand point every LateUpdate with the CharacterController off; NetworkTransform carries it to the others.

The intro config references `Art/Intro/Medal/ProjectSilent_Medal.fbx` and `Art/Intro/Chart/NorthAtlanticChart.png`. The Unity setup menu resolves both assets on rebuild. Editable Blender geometry and the chart generation script are in their respective `Source~` folders.

## 2026-11-28 23:14 — Crosshair label, tutorial outlines and skip

| Script | What it does |
|---|---|
| `Scripts/UI/CrosshairHUD.cs` | crosshair white/yellow (interactive), drag arrows, `SetLabel` (label above the crosshair, DOTween grow-in); `SetPrompt` = `SetLabel` |
| `Scripts/Radio/StationInteractor.cs` | no IMGUI any more; picks the one label (Flash warning > drag target > control > aim target) and sends it to the HUD |
| `Scripts/Tutorial/TutorialPresenter.cs` | + per-lesson blinking QuickOutline on `TutorialConfig.Step.outlines` (name patterns, `*`), + hold-Tab skip hint and fill bar |
| `Scripts/Tutorial/TutorialDirector.cs` | + `PlayedThisLaunch` static (no replay after the restart), `CmdSkip` (scene object, `requiresAuthority = false`), `ServerSkip` repairs forced faults |
| `Assets/QuickOutline/` (third party) | local patch: non-readable meshes use mesh normals (`_UseMeshNormals`) instead of baked smooth normals |

**Authority:** the skip is requested by any client through the scene `Tutorial` object's Command; the server validates the sender has a player and ends the tutorial for everyone (`finished`, `active` SyncVars, `RpcEnd`). `PlayedThisLaunch` lives on the host.

| Script / asset (2026-11-28 23:49) | What it does |
|---|---|
| `Scripts/Submarine/HelmWheel.cs` | + `BuildGrips`: three `Helm_Wheel_Grip` copies on the rim (red top, yellow sides), + `label`; `IHelmControl.Label` on wheel and levers feeds `CrosshairHUD.SetHelmLabel` |
| `Models/Helm/Helm_Wheel_Grip.fbx` | grip sleeve built by `Source~/build_helm_wheel_grip.py` |

## 2026-11-29 — Cabin settings (exit and volume wheels)

| Script | What it does |
|---|---|
| `Scripts/Settings/AudioLevels.cs` | volume levels per channel (PlayerPrefs) → `Resources/Audio/UP_Mixer` exposed volumes; `Route`; `AudioRouter` sends unrouted sources to SFX |
| `Scripts/Settings/CabinHandwheel.cs` | base for cabin handwheels: wheel model by name, centre/axis from the rim, aim box, turn about the centre, sounds; IAimTarget |
| `Scripts/Settings/ExitHandwheel.cs` | hold E on the aft hatch wheel → turn → quit |
| `Scripts/Settings/VolumeHandwheel.cs` | IAimDragTarget; drag like the helm wheel to set one channel's volume |
| `Scripts/Editor/CabinSettingsSetup.cs` | menu *Under Pressure/Setup/Cabin Settings Wheels*: scene root `Cabin_Settings` with the exit holder and three wheel copies |

**Authority:** none — all local to each player (their own volume and their own exit).

## 2026-11-28 — Counter-torpedo (sonar scope + helm joystick)

| Script | What it does |
|---|---|
| `Torpedo/Logic/TorpedoBattle.cs` | Pure rules (asmdef `UnderPressure.Torpedo.Logic`): contacts on the sea plane (world x/z), waves (1 torpedo → sub → 2 torpedoes → sub + torpedo), aim by stick tilt (tilt², unit disc, bow up), reload, own torpedo to the aim point + blast radius, homing with a turn limit, hull hits, sinking; `TorpedoMath` scope ↔ world. |
| `Torpedo/TorpedoStation.cs` | Scene NetworkIdentity at the joystick. Server runs the battle against `SubmarineDrive.SimPosition3/SimHeading`; `SonarLive` = radio Unlocked and powered; waves through `MandatoryEventDirector` (`torpedo-wave`). SyncVars holder/aim/stick/reloadEndsAt/hits/sunk/sunkAt/waveActive; SyncList `TorpedoContactNet` (pos, velocity, own target, stamp); Commands grab/stick/fire/release; `RpcFx(TorpedoFx, pos, value)`; restart by `ServerChangeScene`. Dev: `ServerForceWave`, `ServerForceHullHit`, `ServerTestFire`. |
| `Torpedo/TorpedoConfig.cs` | Asset `Assets/Settings/Gameplay/TorpedoConfig.asset`: battle numbers, joystick, scope colours/shader/font, helm screen textures, sound distances, end font. |
| `Torpedo/TorpedoJoystick.cs` | On `Helm_Torpedo_Joystick`: tilts `Torpedo_Joystick_Stick` (±20°, local X forward / −Z right), presses `Torpedo_Joystick_Button` (+Z), launch jolt; builds `Torpedo_Joystick_AimBox`. |
| `Torpedo/TorpedoJoystickControl.cs` | `IAimDragTarget` for `StationInteractor`: LMB held = holder, `PlayerMotor.lookLocked/zoomLocked`, mouse delta → tilt (`pixelsForFullTilt`), RMB → fire. |
| `Torpedo/SonarScopePresenter.cs` | Builds the scope quad over `Listening_Contact_CRT_Phosphor_Glass` under `..._Display_Layers` (old layer renderers off), feeds `_C/_CD/_B` arrays, sweep afterglow, lock, labels (VT323 TMP). |
| `Torpedo/TorpedoPresenter.cs` | Helm `Screen_Torpedo` emission (MPB `_EmissionMap/_EmissionColor`), `TorpedoAlarmLamps` `Alarm`, `HullImpactFeel.AddTrauma`, `ShipPower.PlayJolt`, `ViewKick`, warnings via `StationInteractor.Flash`, homing pings, BATTIK OnGUI. |
| `Torpedo/TorpedoSound.cs` | Synthesised clips (launch, dry click, button, blips, American launch, wave alert, homing ping, far boom, kill chirp, hull hit, sink). |
| `Torpedo/Shaders/CRT_Sonar_Contacts.shader` | Procedural scope (URP unlit, no textures): rings, sweep, contacts, crosshair, blasts, side panels, CRT look, power-on line. |
| `Editor/TorpedoStationSetup.cs` | *Under Pressure/Setup/Torpedo Station*: config, `TorpedoStation` root, links, `TorpedoJoystick`. Idempotent, saves the scene. |

Authority: server owns the battle; clients draw from SyncVars/SyncList and play `RpcFx` moments. Late join reads synced state. Holder released on leave/out of range (2.6 + 0.5 m flat).

- 2026-11-28 follow-up: `Torpedo/TorpedoFireButton.cs` — IAimTarget on `Helm_Torpedo_Joystick/Torpedo_Fire_Button` (built by the setup from primitives; cap `Fire_Button_Cap` moves along local −Y; MPB `_EmissionColor` glow; runtime trigger box). `TorpedoStation.CmdFire` validates range only (any player beside the joystick). Shader global `_HitDir` (xy scope direction, z age) for the hit arc; `_CD.z` of American contacts = seconds since first seen (new-contact ring). Waves: subs only.

## Ocean map rebuild (2026-11-28, branch v0.19-ocean-map)

| File | Role |
|---|---|
| `Assets/Scripts/Submarine/SonarCompass.cs` | the four K/D/G/B lamps on the helm sonar frame: `Pick(heading, before, north, south, hysteresis)` chooses the lamp, blink per colour, property blocks on the lamp renderers; dark while `PowerFuseStation.Powered` is false; every peer from `SubmarineDrive.SimHeading`, nothing networked |
| `Assets/Scripts/Submarine/SonarMapScreen.cs` | + north up by default (`headingUp` false), + `power`: `UpdatePower` drives `_PowerScale/_PowerFlash/_PowerLevel` on the tube and stops the map camera while dark |
| `Assets/Models/Helm/Shaders/CRT_Helm_Sonar.shader` | + power collapse properties |
| `Assets/Environment/Scripts/CanyonMapData.cs` | + `NodeKind.Waypoint` (a width change, opens nothing); `Station` is the exit (the open ocean) |
| `Assets/Environment/Underwater/Editor/UnderwaterWorldBuilder.Network.cs` | new NetNodes/NetEdges (all routes north, a narrowing exit corridor X1–X3, the open ocean G), `SeabedY` −6.5, `FloorHeight` (sand, ripples, talus, ridges, `OceanFall`) shared by the seabed tiles and every plant; no station is built |
| `Assets/Environment/Underwater/Editor/UnderwaterWorldBuilder.Flora.cs` | `BuildFlora`: seagrass meadows and kelp groves (combined meshes, vertex alpha = bend weight), coral variants and placement, coral lights; group `Flora` (collision skips it) |
| `Assets/Environment/Underwater/Editor/UnderwaterWorldBuilder.Features.cs` | `FeatureSpots` → ridges (`RidgeLift`) and rock arches (`BuildArches`) |
| `Assets/Environment/Underwater/Lit_Env_Underwater.shader` | + `_SWAY` (world-space current sway and hull-capsule push), `_EmissionMask`/`_GlowBreath`, `_Cull`/`_TwoSided`, `_SnapRes` PS1 vertex snap in every pass |

Scene wiring: `Helm_Sonar_Screen` › `SonarCompass`; `Sonar_Screen_Frame/Sonar_Compass` (letters under `Sonar_Compass_Labels`, listed in `ShipPower.textRootNames`); `SubmarineDrive.collisionSkipGroups` includes `Flora`.
| `Assets/Scripts/Submarine/DetectionAlert.cs` | detection-height penalty stages on the server; breaks modules through the stations' server hooks; `TorpedoVolley(int)` event for the future torpedo system; SyncVars `stage`, `lastVolley` read by `PlayerInteractor` for the HUD warning |
| `Assets/Scripts/Submarine/SubmarineDrive.cs` | + `surfacing` / `surfaced` SyncVars, `Surfaced` event (ending cutscene hook) |
| `Assets/Scripts/Submarine/HelmLeverReadout.cs` | the levers' LCD texts from the drive (display only, dark without power) |
| `Assets/Scripts/UI/CrosshairHUD.cs` | + `SetWarning(text, beepEvery)` (blinking top line, synthesised beep) |
| `Assets/Environment/Scripts/GlowPulse.cs` | breathing/blinking intensity for the glow-vine lights |
| `Assets/Environment/Underwater/Editor/UnderwaterWorldBuilder.Vines.cs` | `BuildGlowVines`: vines laid on the rock by rays (temporary colliders), berries, lights; group Flora |

## 2026-11-29 — v0.21-merge notes

| Script / asset | Change |
|---|---|
| `Scripts/Settings/ExitHandwheel.cs` | now IAimDragTarget (held with the left mouse button through StationInteractor), drives `CrosshairHUD.SetProgress` |
| `Scripts/UI/CrosshairHUD.cs` | + `SetProgress` (hold bar under the crosshair); + `SetWarning` from v0.20 (top warning + beep) |
| `Scripts/Player/PlayerInteractor.cs` | helm label + v0.20 detection warning; v0.20 helm hints not shown |
| `Audio/Tutorial/Voice/TUT_*.wav` | team recordings (Opus originals in `Source~/telsiz_rus_ogg`) |
| `Audio/Torpedo/Voice/` | five recorded torpedo lines, not used yet |

| Script (2026-11-29, event spacing) | What changed |
|---|---|
| `Scripts/Events/Logic/MandatoryEventGate.cs` | running events + random calm after the last ends |
| `Scripts/Events/MandatoryEventDirector.cs` | `SetActive(id, running)`; calm range fields; stations Power, Wire, Torpedo report running |

| Script (2026-11-29, batch) | What it does |
|---|---|
| `Scripts/Submarine/HelmAutopilot.cs` | hidden steering help during mandatory events: extra turn toward a point ahead on the nearest passage centre line |
| `Scripts/Submarine/SubmarineDrive.cs` | + `eventAssist` SyncVar (server: any mandatory event running), assist added in Integrate |
| `Scripts/Torpedo/TorpedoJoystickControl.cs` | tilt from the crosshair point on the stick's base plane (no view lock) |
| `Scripts/Tutorial/TutorialPresenter.cs` | subtitles paged by sentence (≤ 120 chars) |

**Authority:** `eventAssist` is server-written; clients use it in their own prediction so both peers turn alike.

## 2026-11-29 — Crew handbook (code)

| Script / asset | What it does |
|---|---|
| `Assets/Scripts/Handbook/CrewHandbook.cs` | on `Decor_CrewManual`: E opens/closes, page turns, arrow visibility; IAimTarget for the book |
| `Assets/Scripts/Handbook/HandbookSheet.cs` | `HandbookSheet` bends the page grid; `HandbookFace` prints a page and its sprite-sheet animation on one side |
| `Assets/Scripts/Handbook/HandbookArrow.cs` | page arrow (IAimTarget), runtime mesh and aim box |
| `Assets/Scripts/Handbook/CrewHandbookConfig.cs` | pages and tuning (`Assets/Models/CrewManual/CrewHandbookConfig.asset`) |
| `Assets/Scripts/Handbook/Logic/HandbookLogic.cs` | spreads, page-curl angle, flipbook cell (tests in `Assets/Tests/EditMode/Handbook`) |
| `Assets/Models/CrewManual/Source~/` | cover and prefab builder, page painter, in-game wheel capture and GIF composer |
| `Scripts/Radio/StationInteractor.cs` | crosshair ray now passes the `ManualStation` block box |

Authority: none; each client opens and reads its own handbook (no network state).

## 2026-11-29 — Recorded cabin sound (PS1 pack)

| Script | What it does |
|---|---|
| `Scripts/Audio/CabinSoundConfig.cs` | ScriptableObject in `Resources/Audio/UP_CabinSound`: beds, hull table (`HullSound`), ducking, power-cut, footstep and oxygen clip settings |
| `Scripts/Audio/CabinAmbience.cs` | beds + hull stress scheduler + power-cut groan; `HullSoundMessage` struct (sent by `SubmarineDrive.RpcHullSound`); paused while `MandatoryEventDirector.Held` (tutorial) |
| `Scripts/Submarine/SubmarineDrive.cs` | + `RpcHullSound(HullSoundMessage)` ClientRpc → `CabinAmbience.OnHullSound` |
| `Scripts/Audio/PlayerFootsteps.cs` | stride-based footsteps, own 2D / remote 3D |
| `Scripts/Editor/CabinSoundSetup.cs` | menu *Under Pressure/Setup/Cabin Sound*: import settings, config asset, emitter points from the scene |
| `Scripts/Oxygen/OxygenAudio.cs` | + recorded layers, leak loops, gauge ticks, `PlayLater`, `PumpPush` cue |
| `Scripts/Oxygen/OxygenPresenter.cs` | + `InitRecorded`, valve stagger, pump push on vent start, `UpdatePressureSounds` |
| `Scripts/Player/PlayerAvatar.cs` | + adds `PlayerFootsteps`; local player calls `CabinAmbience.Ensure()` |
| `Scripts/Radio/RadioAudio.cs` | + `MorseActive` |

**Authority:** the server (host) runs the hull scheduler and sends each pick as `SubmarineDrive.RpcHullSound` (ClientRpc on the scene's always-present submarine, so a peer whose ambience is not up just ignores it; a raw Mirror NetworkMessage was rejected because a client without a registered handler gets disconnected); clients only play what arrives (offline: plays directly). Beds, ducking and footsteps are local presentation from synced state (power, oxygen pressure, player movement and `crouching`).

Later the same night (levelling pass):

| Script | What it does |
|---|---|
| `Scripts/Audio/PackClips.cs` | levels a pack clip to a loudness target (loudest 50 ms RMS, peak ceiling), cached copy per clip |
| `Scripts/Power/PowerAudio.cs` | + door cues layer the recorded creak from `CabinSoundConfig` over the synth latch; pool 4 → 6 |
| `Scripts/Audio/HullFeelAudio.cs` | recorded hull layers on rock hits, grinding (looping screech), torpedo hits and sinking; on the SubmarineDrive object |
| `Scripts/Submarine/HullImpactFeel.cs` | + adds `HullFeelAudio`, forwards hits and scrape |
| `Scripts/Torpedo/TorpedoPresenter.cs` | + HullHit / Sunk call `HullFeelAudio` |

| Script (2026-11-29, tutorial lessons) | Change |
|---|---|
| `Scripts/Tutorial/TutorialConfig.cs` | Puzzle + Torpedo, Helm, ExitValves; `helmLessonWheel`; 0–3 hints |
| `Scripts/Tutorial/TutorialDirector.cs` | starts/solves the three new lessons; hint count per step; clears torpedo protection, straightens the wheel |
| `Scripts/Torpedo/Logic/TorpedoBattle.cs` | `NoHullDamage` |
| `Scripts/Torpedo/TorpedoStation.cs` | `TutorialNoDamage` (server) |
| `Audio/Tutorial/Voice/Source~/add_radio_ends.py` | radio burst at both ends of new recordings |

| Script (2026-11-29, markers and helm lock) | Change |
|---|---|
| `Scripts/UI/DangerMarkersHUD.cs` | new: local "!" markers over stations that need the crew (reads synced station state; created by `CrosshairHUD`) |
| `Scripts/Submarine/SubmarineDrive.cs` | `HelmLocked` (wire fault): wheel not grabbable, holder dropped, autopilot off (server) |
| `Scripts/Torpedo/Logic/TorpedoBattle.cs` | `ThreatsWhileSonarClosed`, `Armed` |
| `Scripts/Torpedo/TorpedoPresenter.cs` / `TorpedoSound.cs` / `TorpedoConfig.cs` | loading frames by `LoadProgress`; `Cue.Loaded` |
| `Scripts/Oxygen/OxygenStation.cs` | `AlarmYellow`, `AlarmRed`, `HasConfig` |
| `Models/CabinDecor/LidarMap/Source~/make_lidar_map.py` | paper canyon map texture with the shortest route |

| Script (2026-11-29, main menu) | What it does |
|---|---|
| `Scripts/Menu/GameFlow.cs` | menu ↔ cabin: StartGame, ReturnToMenu (network shutdown, DDOL manager destroyed), ServerEndGame (`EndGameMessage` to clients), pending Steam invite |
| `Scripts/Menu/GameSettings.cs` | player settings in PlayerPrefs and their apply (listener volume, display, exposure volume, play values read by PlayerMotor/PlayerAvatar/HullImpactFeel/subtitles/DangerMarkersHUD) |
| `Scripts/Menu/Logic/SettingsMath.cs` | pure settings rules (ranges, frame caps, resolution list, stepping); tested |
| `Scripts/Menu/MainMenuController.cs` | the menu: canvas, screens, selection/input, boot, OYNA dive, settings, credits, dialogs |
| `Scripts/Menu/MenuBackdrop.cs` | living key art layers |
| `Scripts/Menu/MenuWidgets.cs` | menu UI helpers and widgets |
| `Scripts/Menu/MenuAudio.cs` | menu sounds (procedural UI on SFX, ambient bed on Music) |
| `Scripts/Menu/MainMenuConfig.cs` | menu assets (key art, fonts, clips, credits) |
| `Scripts/Editor/MainMenuSetup.cs` | builds config, fonts, material, MainMenu scene, build order |

Network note: the end of a game is server-decided (`GameFlow.ServerEndGame`); each client returns on the message, the host 0.4 s later. A pure client that loses its host returns to the menu itself.

| Script (2026-11-29, crew buttons) | What it does |
|---|---|
| `Scripts/Menu/CrewPanel.cs` | cabin overlay in the main menu look: invite (online friends) and join (joinable friends' lobbies) lists |
| `Scripts/Menu/CrewButton.cs` | aft door push button (IAimTarget) that opens the crew panel; its cap pulses during the tutorial's Invite lesson |
| `Scripts/Editor/CrewButtonsSetup.cs` | builds the plate and the two buttons on the aft door |
| `Scripts/Multiplayer/SteamLobby.cs` | + `JoinableFriends()` |
| `Scripts/Power/ShipPower.cs` | full-power cabin light at `fullLightLevel` (0.8) |
## 2026-11-29 — Talking radio and handbook page authoring

| File | What it does |
|---|---|
| `Scripts/Tutorial/TutorialRadio.cs` | serialized `speaker`, `body`, `screen`, `digits`, `unlitSegments`, `traceMaterial` (set by *Under Pressure/Setup/Tutorial* → `TutorialSetup.SetupRadio`). At runtime hides `TwoWayRadio_Screen_Text`, paints the unlit segments with the glass material and adds a `LineRenderer` child `Voice_Trace` on the screen; `Level` (0..1) drives wire, scale and tremble |
| `Models/CrewManual/Source~/CaptureHandbook.cs` | Play Mode shot list: drives the stations and renders one animation per page into `Temp/handbook_capture` |
| `Models/CrewManual/Source~/make_handbook_gifs.py` | frames → `gifs/*.gif` with caption, click ring, hold bar |
| `BuildCrewManual.BuildPages` | rewrites only the handbook's page list (no model or prefab rebuild) |

Authority: none; the radio presentation runs on every peer from the director's `RpcSay` / `RpcEnd`. Renaming a `TwoWayRadio_*` part needs the setup run again.
## 2026-11-29 — Victory finale "Güvenli sular"

| Script | What it does |
|---|---|
| `Assets/Scripts/Intro/OutroDirector.cs` | On scene object `Outro`. Polls `SubmarineDrive.surfaced`, plays 5 shots (water line, strap, comrades, open sea, card) with `IntroTimeline` on its own camera; radio lines (subtitle-only fallback), squelch, stand-ins, Bokeh DOF volume; ends the run (server: `MandatoryEventDirector.Held`, Oxygen / Torpedo stations off; local: input, presenters, HUD canvases, other cameras, player bodies, mixer `SfxVolume`); the card stays; `PlayNow()` for checks; restores on destroy |
| `Assets/Scripts/Intro/OutroStage.cs` | The set: radial wave-grid sea, dawn skybox, sun, runoff / spray / mist particles, strap + buckle on `Listening_Receiver_Rack`, surface ↔ cabin look (hides canyon renderers, FishSchool / FishCruisers / JellyfishField / ScatterField, the underwater volume, bubbles, searchlights) |
| `Assets/Scripts/Intro/OutroScreens.cs` | Overlay (sorting 30001): cinema bars, subtitle, water veil, black PROJECT SILENT card, skip hint |
| `Assets/Scripts/Intro/OutroAudio.cs` | Synthesised wind / sea / engine beds and cues (breach, pour, wash, drip, buckle, breath, squelch, wave tail); the strap creak clip; routed to Music |
| `Assets/Scripts/Intro/OutroConfig.cs` | Shot lengths, materials, fog / ambient / sun, sea levels, cruise speed, agents, fonts, radio lines; asset `Assets/Settings/Gameplay/OutroConfig.asset` |
| `Assets/Scripts/Intro/OutroLookAt.cs` | Humanoid look-at IK on a stand-in (the glance) |
| `Assets/Scripts/Editor/OutroSetup.cs` | Menu *Under Pressure/Setup/Outro*: materials in `Assets/Art/Outro/`, config links, radio lines WIN_00–01 and LOS_00–02 (`Assets/Audio/Outro/Voice/`; `LinkVoiceOnly()` links recordings alone), scene object `Outro`; saves the scene |
| `Assets/Environment/Outro/Sea_Outro_Surface.shader` | Sea: Gerstner waves, sky reflection, sun glitter, hull collar and wake foam, underside, fog |
| `Assets/Environment/Outro/Sky_Outro_Dawn.shader` | Overcast dawn skybox with a warm horizon band |
| `Assets/Environment/Outro/Outro_LensWater.shader` | uGUI: shot 1's picture (RenderTexture) seen through sea water on the lens: refracting drops and a draining sheet (`_Drops`, `_Wash`, `_WashLine`, `_LensTime`) |

**Authority:** the trigger is the synced `surfaced` SyncVar; the presentation is local on every peer; only the run's stop (events, oxygen, torpedoes) is server-side.

## 2026-11-29 — Defeat ending "Sessizlik"

| Script | What it does |
|---|---|
| `Assets/Scripts/Intro/EndingRun.cs` | Shared by both endings: server ends the run (`MandatoryEventDirector.Held`, Oxygen / Torpedo stations off); locally frees the cursor, blanks other cameras, hides screen-space canvases, OnGUI presenters, player bodies, fades the mixer's `SfxVolume`; `SpawnStandIns`; `Restore`; static `Any` |
| `Assets/Scripts/Intro/DefeatDirector.cs` | On scene object `Defeat`. Watches `OxygenStation.Exploded` / `TorpedoStation.Sunk`; after `handover` s plays 5 shots (last moment, sinking, contact lost, no answer, card) with `IntroTimeline`; radio lines with subtitle fallback; skip; card stays; `PlayNow(bool)`; static `Pending` (the victory waits on it) |
| `Assets/Scripts/Intro/DefeatStage.cs` | Red turning alarm, steam / sparks at the oxygen cylinders (the torpedo jets exist but are unused: one film), bubbles and breach column, dying floodlights, top fill, the radio's call lamp, hides `Tutorial_Radio` for the radio shot |
| `Assets/Scripts/Intro/DefeatTrackScreen.cs` | Phosphor tracking screen (own overlay canvas, sorting 30000): empty sweep, fading last contact, SIGNAL LOST, STOLEN struck → LOST AT SEA - UNRECOVERED |
| `Assets/Scripts/Intro/DefeatAudio.cs` | PS1 hull clips via `PackClips.Loud`, synthesised rumble, muffled alarm, echo-less ping, ticks, radio static and squelch; routed to Music |
| `Assets/Scripts/Intro/DefeatConfig.cs` | Shot lengths, handover, alarm, sink speed, phosphor colours, PS1 clips, LOS_00–02; asset `Assets/Settings/Gameplay/DefeatConfig.asset` (made by *Under Pressure/Setup/Outro*) |
| `Assets/Scripts/Intro/OutroDirector.cs` | Now uses `EndingRun`; does not start while `DefeatDirector.Pending` |
| `Assets/Scripts/Events/MandatoryEventDevKeys.cs` | + F3: four hull hits (defeat) |

**Authority:** the triggers are the synced `exploded` / `sunk` SyncVars; the film is local on every peer; only stopping the run is server-side.

## 2026-11-29: window culling

| Script | What it does |
|---|---|
| `Assets/Scripts/Submarine/WindowCulling.cs` | Cabin-view portal culling: each frame, outside renderers (under `Env_UnderwaterWorld`) that no line from the eye through the bow glass reaches are set shadows-only (or off); ScatterField flora asks `SeaLifeUtil.OutsideWindow`. Off for the periscope, intro, endings. Local only, not networked. Scene root `Render_WindowCulling`. |
| `Assets/Scripts/Editor/WindowCullingSetup.cs` | Menu *Under Pressure/Setup/Window Culling*: creates `Render_WindowCulling` in SampleScene (refuses in other scenes). |

## 2026-12-08 — 4-player network and main-menu lobby

| Script | What it does |
|---|---|
| `Scripts/Multiplayer/LobbyMessages.cs` | lobby, ready, countdown, chat and spawn-request network messages |
| `Scripts/Multiplayer/UPNetworkManager.cs` | max 4; server roster, ready, ping, countdown, chat (sanitize + rate limit), spawn slots, late join; static lobby API for the UI; `-connect <ip>` |
| `Scripts/Menu/LobbyPanel.cs` | the MÜRETTEBAT lobby page (roster rows, chat field on `Keyboard.onTextInput`, buttons, countdown); talks to the menu through `ILobbyHost` |
| `Scripts/Menu/MainMenuController.cs` | + Lobby screen, dive at the countdown end, top-left back arrow on sub-pages |
| `Scripts/Editor/LobbyNetworkSetup.cs` | *Under Pressure/Setup/Lobby Network*: builds `UPNetwork.prefab`, puts it in MainMenu and SubmarineV2_Test, places Yatakhane spawns, build list |

Network note: the server owns the roster, ready flags, countdown, chat log and spawn slots; clients only send JoinLobby / SetReady / ChatSend / RequestSpawn and draw what `LobbyStateMessage` says. The session ends with the host (no host migration).

## 2026-12-08 — Lobby operation picker

| Script | What it does |
|---|---|
| `Scripts/Menu/Logic/OperationCatalog.cs` | operations in order (name, Cyrillic codename, briefing, scene) and the unlock rules on a finished count; tested |
| `Scripts/Menu/OperationProgress.cs` | this computer's finished count in PlayerPrefs, `Changed` event |
| `Scripts/Menu/LobbyOperationFolder.cs` | the lobby's operation dossier (large manila file: tabs, typed sheet from `OperationCatalog`, sepia recon photo or `MainMenuConfig.operationPhotos`, redactions, stamps, page-swap motion; look vs pick, host commits, replay dialog) |
| `Scripts/Editor/OperationProgressMenu.cs` | dev menu to reset or set the finished count |

Network note: the server owns the pick (`ServerSelectOperation`, host only, validated against the host's saved count) and sends it with `hostCompleted` in every `LobbyStateMessage`; `ServerOperationCompleted` sends `OperationCompletedMessage` to all and each client writes its own save.

## 2026-12-08 — Proximity voice chat

| Script | What it does |
|---|---|
| `Scripts/Voice/VoiceMessages.cs` | `VoiceUpMessage` (client → server) and `VoiceDownMessage` (server → others), unreliable |
| `Scripts/Voice/VoiceRelay.cs` | server check (lobby member via `IsMember`, gain ≤ 150, codec, size ≤ `NetworkMessages.MaxContentSize`, bytes/s bucket) and pass-on to every other ready player; client `Received` event; registered by `UPNetworkManager` |
| `Scripts/Voice/VoiceInput.cs` | the microphone (one per launch): Steam voice or Unity mic + ADPCM; push to talk (V) / open mic gate; `Level`, `IsTransmitting`, `LocalVoiceLevel` (noise hook), `Chunk`; users: mic test (monitor) and the game sender |
| `Scripts/Voice/VoiceCodec.cs` | IMA-ADPCM 16 kHz frames, `[ushort len][bytes]` chunk framing, level meter |
| `Scripts/Voice/VoicePlayback.cs` | per remote player at the head: jitter/ring buffer, Steam decode or ADPCM + resample, constant-1 clip + `OnAudioFilterRead`, custom rolloff, high-pass, steel reverb |
| `Scripts/Voice/VoiceChatRuntime.cs` | one per client connection (`Begin`/`End` from `UPNetworkManager`): sends gathered chunks every 40 ms with the mic level, routes incoming voice (flat `VoicePlayback.Flat` in the lobby, `VoicePlayback.For` head in the game) × per-player level, `IsSpeaking`, speaking marker HUD in the game |
| `Scripts/Voice/VoiceChatConfig.cs` | tuning (`Resources/Audio/UP_VoiceChat.asset`, defaults when missing) |
| `Scripts/Voice/VoiceChatSettings.cs` | player's mode, threshold, incoming / outgoing / per-player levels (0.5 = ×1, 1 = ×3, `ToGain`), fallback device (PlayerPrefs `up.voice.*`) |
| `Scripts/Menu/SettingsRows.cs` | settings row builders shared by the main menu and the in-game window |
| `Scripts/Menu/InGameSettings.cs` | Esc settings window in the game (opened by `PlayerMotor`, counted in `InviteOverlay.IsOpen`) |
| `Scripts/Menu/MicTestMeter.cs` | settings mic test bar |
| `Scripts/Settings/AudioLevels.cs` | + `MasterGroup` |

Network note: voice is the only unreliable traffic; ~25 packets/s per speaker while talking (Steam ~2–4 KB/s, ADPCM ~8 KB/s, server cap 16 KB/s), nothing in silence. Proximity is done by the listener's 3D audio; the server sends to all.

## 2026-12-13 — Fire extinguisher

| Script | What it does |
|---|---|
| `Scripts/Fire/Logic/ExtinguisherCharge.cs` (asmdef `UnderPressure.Fire.Logic`, no Unity refs) | places, charge over time, coughing flow at the end |
| `Scripts/Fire/FireExtinguisherSystem.cs` | networked scene object: SyncList of bottles, the four Commands, finds `FireStation` by name (bow to stern), lost carriers; `TryGetSpray` is the one read point for the fire (#9) |
| `Scripts/Fire/FireExtinguisherPresenter.cs` | per peer: where each bottle is drawn, input (left button, G), lever, hose, lamps, bar; sets `PlayerMotor.handsFull` |
| `Scripts/Fire/FireExtinguisherTarget.cs`, `Scripts/Interaction/IHandsFullTarget.cs` | crosshair target of a bottle or an empty bracket; usable with full hands |
| `Scripts/Fire/FireExtinguisherFx.cs`, `FoamBlobs.cs` | foam jet (≤ 142 particles per bottle); sticking lumps (pool 420, instanced, no colliders) |
| `Scripts/Fire/FoamSurface.cs`, `FoamSurfaceData.cs` | what foam lands on: the visible boat as triangles in a separate physics scene, asked only by the foam |
| `Scripts/Editor/FoamSurfaceBake.cs` | copies the visible meshes for it, by itself, before every build and at the first Play |
| `Scripts/Fire/FireExtinguisherAudio.cs` | gas and foam loops, handling sounds |
| `Scripts/Fire/HeldItemMotion.cs`, `SecondOrderDynamics.cs`, `ExtinguisherHose.cs` | weight in the hands, spring, hose tube |
| `Scripts/Player/PlayerCarryPose.cs` | two-hand IK, added by `PlayerAvatar` |
| `Scripts/Fire/FireExtinguisherConfig.cs` | every tunable value; asset `Settings/Gameplay/FireExtinguisherConfig.asset` |
| `Scripts/Editor/FireExtinguisherSetup.cs` | menu *Under Pressure/Setup/Fire Extinguishers*, prints PASS/FAIL per station |

Network note: the server owns everything; peers compute the charge from its stamp, so data is sent only on a change. Foam, sound and pose are local pictures of that state.

## 2026-12-13 — Captain's room of the new boat (helm)

| File | What it does |
|---|---|
| `Scripts/Interaction/Logic/` (asmdef `UnderPressure.Interaction.Logic`, no Unity refs) | `Detent` (lever notches), `EndStop` (one knock per arrival), `LampGlow` (filament warm-up and fade); shared by the room mechanics |
| `Scripts/Interaction/MechanicalSpring.cs`, `ModelPart.cs` | weight of a control, same at any frame rate; finding a model part by name |
| `Scripts/Submarine/HelmFeel.cs` | per peer: what the wheel and levers show (`Shown`), clicks and stops |
| `Scripts/Submarine/HelmAudio.cs` | gear, notch, stop, lever and engine sounds (partly made in code, 22 kHz) |
| `Scripts/Submarine/HelmFeelConfig.cs` | every feel value; asset `Settings/Gameplay/HelmFeelConfig.asset` |
| `Scripts/Editor/CaptainRoomSetup.cs` | menu *Under Pressure/Setup/Captain Room (SubmarineV2)*, prints PASS/FAIL; later captain's room mechanics are added here |

`SubmarineDrive`, `HelmWheel`, `HelmLever`, `HelmGauges`, `HelmLeverReadout` and `SonarCompass` serve both boats: their new fields default to the jam boat's behaviour, the setup menu writes the new boat's values. Tests: `Assets/Tests/EditMode/Interaction/`.

## 2026-12-15 — Radar room hydrophone, muffled sound, fire station gauge

| File | What it does |
|---|---|
| `Scripts/Hydrophone/Logic/HydrophoneRings.cs` (asmdef `UnderPressure.Hydrophone.Logic`, no Unity refs) | the five range rings, ring of a distance, wheel step, labels, listen length |
| `Scripts/Hydrophone/HydrophoneStation.cs` | networked scene object `Hydrophone`: wearer, ring, listen start, contact, last result (SyncVars); Commands wear / remove / ring; cord range; reads `TorpedoStation.Contacts` (enemy subs) and `PowerFuseStation.Powered`, both optional |
| `Scripts/Hydrophone/HydrophonePresenter.cs` | per peer: hides the hung headset while worn, builds the CRT (`Hydro_Screen`: TMP ring bar and status, LineRenderer trace) on `Sonar_US_Waveform_Phosphor_Glass`, input (E, wheel), headset sound and muffle for the local wearer |
| `Scripts/Hydrophone/HydrophoneTarget.cs` | crosshair target on a runtime trigger round `Hydro_Headset` ("KULAKLIK") |
| `Scripts/Hydrophone/HydrophoneAudio.cs` | headset sound made in code: sea bed, pings, screw, voices; flat, both ears |
| `Scripts/Audio/AudioMuffle.cs` | local low-pass on every AudioSource except the given ones (the headset); used by the hydrophone |
| `Scripts/Editor/HydrophoneSetup.cs` | menu *Under Pressure/Setup/Hydrophone*, prints PASS/FAIL; trace material `Settings/Gameplay/M_HydrophoneTrace.mat` |

Fire stations: `FireStationParts.gaugeSegments` (`FireStation_Gauge_Seg0..9`, CHARGE LED bar); `FireExtinguisherPresenter.StepGauge` lights them by the hung bottle's charge (own material copies). Hydrophone panel parts the presenter drives: `Hydro_CRT_Glass` (screen anchor), `Hydro_Range_Knob_Pivot`, `Hydro_Signal_Needle_Pivot`, `Hydro_RingLamp_0..4_Lens`, `Hydro_Power_Lens`; the jam receiver's own front parts are switched off in `PF_SubV2_Room02_Radar`. Model parts and colliders: `production/submarine-v2/MODEL_NOTLARI.md` › Oda 2. Tests: `Assets/Tests/EditMode/Hydrophone/`.

## 2026-12-15 — Crew lockers (Yatakhane)

| File | What it does |
|---|---|
| `Scripts/Interaction/Logic/DoorMask.cs` | which of up to eight doors are open, in one byte; ignores doors that are not there |
| `Scripts/Lockers/CrewLockers.cs` | networked scene object `CrewLockers`: SyncVar byte of open doors; `CmdSet(door, opened)` from any player within 3.2 m (flat) of `ST_Y_Lockers` |
| `Scripts/Lockers/CrewLockersPresenter.cs` | per peer: finds `ST_Y_Locker1..4_Door_Pivot`, swings them (`MechanicalSpring`, 92°), sounds, E key, the label with the key |
| `Scripts/Lockers/LockerDoorTarget.cs` | crosshair target on the door leaf and on its doorway (runtime trigger boxes) |
| `Scripts/Editor/CrewLockersSetup.cs` | menu *Under Pressure/Setup/Crew Lockers* for `SubmarineV2_Test`, prints PASS/FAIL |

Authority: the server owns the open doors; a late joiner reads the SyncVar; nobody holds a door, so nothing is released on disconnect. Tests: `MechanicalLogicTests` (DoorMask).
