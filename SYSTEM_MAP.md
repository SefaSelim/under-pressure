# System Map

Technical map of the project: systems, script index, scenes, and who owns what. Update it when scripts are added.

(no game systems yet)

## 2026-11-27 — Submarine art assembly

`Assets/Models/Gemi/UnderPressure_Submarine.prefab` links to its sibling FBX under `ModelAlignment`. `Interior_Collision` owns cabin collision and `Cabin_Lights` owns the five cabin spot lights and `Cabin_Look_Volume` the cabin colour grade (`Settings/Cabin_Look_Profile.asset`). The model groups stations separately and exposes named transforms for handles, needles, the fan, CRT traces, the helm and the propeller. The source is `Source~/UnderPressure_Submarine.blend`. Gameplay and network authority are not implemented.

## 2026-11-27 — Underwater environment

`Assets/Environment/Underwater/` holds the underwater skybox shader `Sky_Env_Underwater.shader` and its material `M_Env_UnderwaterSky.mat`, assigned as `RenderSettings.skybox` in `SampleScene` together with linear fog (8–50 m).
`Glass_Env_UnderwaterWindow.shader` + `M_Env_UnderwaterWindow.mat` is the forward glass; `M_Env_MarineSnow.mat` + `T_Env_SoftDot.png` feed the prefab's `Outside_Water` particles. `Editor/UnderwaterWindowBuilder.cs` (menu *Tools › Under Pressure › Build Underwater Window*) rebuilds all of these and the prefab wiring.

## 2026-11-28 — Underwater surroundings

- `Assets/Environment/Scripts/` (namespace `UnderPressure.Environment`, Assembly-CSharp, visual only): `FishSchool` (boids-lite, instanced draw), `FishCruisers` (large fish loops), `JellyfishField` (drifting jellies), `FollowTarget` (keeps an object on the submarine root pose), `SeaLifeUtil` (hull capsule push, `FindRoot` by scene-root name, edit-mode time step).
- `Assets/Environment/Underwater/Lit_Env_Underwater.shader` (rock, seabed, fish, jellyfish), `World/` (prefabs `Env_UnderwaterWorld`, `Env_SubExterior`, materials `M_Env_Rock/Seabed/Fish/FishLarge/Jellyfish`, generated meshes `Env_UnderwaterWorld_Meshes.asset`, VolFx profile `Env_Underwater_VolFx.asset`).
- `Editor/UnderwaterWorldBuilder.cs`: menu *Tools › Under Pressure › Build Underwater World* rebuilds all of the above and the scene wiring.
