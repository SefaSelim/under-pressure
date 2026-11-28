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
