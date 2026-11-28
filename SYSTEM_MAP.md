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
| `Assets/Tests/EditMode/*` (asmdef `UnderPressure.Radio.Tests`) | 72 NUnit tests for the logic |

Authority: the server owns all module state (target, word, knobs, pressed direction, typed text, state, timer start). Clients send knob values (throttled), direction presses, letters, backspace and submit; the server ignores senders farther than `serverRangeMeters` from the radio. Morse playback is derived on every peer from the `signalStart` NetworkTime SyncVar. Code results and button presses are ClientRpc events; late joiners draw from SyncVars. `PlayerMotor` gained `lookLocked` (no looking while a knob is dragged).
