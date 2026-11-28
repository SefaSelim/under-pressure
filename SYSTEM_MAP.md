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

`Assets/Characters/Submariner/Source~/run_codex_build.py` runs Codex's character scripts (`codex_up_crew_1128/base, rig, cloth, gear, head, build.py`, unchanged) in background Blender and writes `Character_01.fbx`, `Animations/Sailor@Idle.fbx`, `Animations/Sailor@Walking.fbx`, the atlas PNGs and `Source~/Submariner.blend` into `Assets/Characters/Submariner/`. `adapt_setup.py` and `CrewVerify.cs` there are Codex's unfinished Unity wiring and test; not used yet.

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
| `Assets/Scripts/Intro/IntroScreens.cs` | Screen-space overlay (sorting 30000, 1920×1080 reference): medal title and line, dossier, map (hand-drawn coastlines, plain lon/lat), sonar scope, title, letterbox, fade, glitch strips, skip hint; textures made in code |
| `Assets/Scripts/Intro/IntroAudio.cs` | Synthesised drone, medal swell and ping, ticks, CRT on, sonar ping, title hit, glitch |
| `Assets/Scripts/Multiplayer/UPNetworkManager.cs` | Also: `Start` asks `IntroDirector.DeferHost(HostNow)` before auto-hosting |
| `Assets/Scripts/Editor/IntroSetup.cs` | Menu *Under Pressure/Setup/Intro*: imports the emblem (height map → normal map), `M_IntroMedalFront/Back.mat`, config links (VT323 SDF, LiberationSans SDF, `Character_01.fbx`, `Sailor.controller`), scene object `Intro`; saves the scene |
| `Tools/Intro/make_emblem.py` | Draws `Assets/Art/Intro/Emblem_Albedo.png` and `Emblem_Height.png` (Pillow) |
| `Assets/Tests/EditMode/Intro/` (asmdef `UnderPressure.Intro.Tests`) | 7 timeline tests |

**Authority:** local only, nothing networked. Each peer plays its own intro; the host's server starts after it.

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
