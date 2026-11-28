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
