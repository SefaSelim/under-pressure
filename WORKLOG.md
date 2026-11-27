# Work Log

Every change to this project goes here — from people and from AI tools. Git shows *what* changed inside a file; this log records *who* changed it, *why*, and *where in the Unity Editor*. That matters most for changes git explains badly: edits to scenes, prefabs, and components; ProjectSettings; and local, uncommitted experiments.

## Rules

1. Add one entry per task or work session, **at the bottom** of the Entries section, before you commit. If nothing gets committed, add the entry anyway and mark it `uncommitted`.
2. Log local and uncommitted changes too. Update your entry when they get committed or thrown away.
3. For Unity Editor changes, give the full path: `scene or prefab › GameObject › component › fields (old → new)`. Example: `Assets/Turan/Initial.unity › SM_Veh_Boat_Warship_01_Hull_Pirate_Attachments 1 › Buoyancy › buoyancy 2.2 → 3`.
4. Include component adds and removes, and every Rigidbody, collider, or physics change.
5. This log is append-only. Never edit or delete someone else's entry; to correct something, add a new entry.
6. Keep entries short and factual.

## Entry template

```
### YYYY-MM-DD — <person> (<tool: manual | Claude Code | Codex | Cursor | ...>) — branch <branch>
- Changed: <files, or scene › GameObject › component › fields>
- Why: <reason>
- Status: committed (<commit message>) | uncommitted | discarded
- Notes / risks: <optional>
```

## Entries

### 2026-09-11 — Turan (reconstructed from git history) — branch turan
- Changed: added `ShipHelm.cs`, `PlayerHelmInput.cs`, `ShipPassenger.cs`, `LocalCameraZoom.cs`; `Buoyancy.cs` gained the `Anchored` property; jump added to the input, movement, and animator code; created the `Assets/Turan` scene copies. In `Assets/Turan/Initial.unity`, the Large ship (`SM_Veh_Veh_Boat_Large_01_Hull_Attachments`) got a Buoyancy retune (samples 5×3 → 7×5, buoyancy 2.2 → 4, ballast 0.35 → 0.45, verticalDrag 2 → 4, angularDrag 0.8 → 1.2), its Y moved −4.2 → −3.35, NetworkIdentity + NetworkTransformReliable + ShipHelm added, and the spawn points re-parented onto it. Turan scenes added to EditorBuildSettings.
- Status: committed (fps camera + ship's rudder + jump added)

### 2026-09-13 — SonerK (reconstructed from git history) — branch soner

### 2026-11-27 — SefaSelim (Claude Code) — branch main
- Changed: set up the AI working environment copied from the crewout project: `.claude/` (Claude Code Game Studios toolkit 1.1.3 — agents, skills, rules, docs, scripts, hooks, evals, project-index tools), `Docs/engine-reference/unity/`, `.gitignore` (identical to crewout's), `AGENTS.md`, `CLAUDE.md`, `project.yaml`, this `WORKLOG.md`, and empty `MAIN_GDD.md`, `CURRENT_STATE.md`, `PROJECT_CONTEXT.md`, `SYSTEM_MAP.md`, `TASKS.md`. Left out crewout's own data: `.claude/agent-memory/`, `.claude/plans/`, the generated `.claude/project-index/index/`, `.claude/settings.local.json`, crewout WORKLOG entries. `.claude/docs/crewout-baseline.md` rewritten for under-pressure (file name kept because agents and skills link to it).
- Why: use the same toolkit and logging workflow as crewout.
- Status: committed (Set up Claude Code toolkit and work log from crewout)
- Notes / risks: agent and skill files still mention crewout-specific systems (Mirror, ship, islands, harbor); the baseline page and `AGENTS.md` win where they disagree. Build the project index once there is code: `python .claude/project-index/build.py --full`.

### 2026-11-27 22:51 (UTC+3) — Codex — branch main — Modular submarine model
- Asked: model the exterior and all planned cabin stations using Blender MCP, retain individually editable parts, and deliver an assembled Unity asset under Assets/Models.
- Changed: added `Assets/Models/Gemi/UnderPressure_Submarine.fbx`, its linked prefab, 20 URP material assets, 19 surface textures and corresponding Unity metadata. `Source~/` contains the packed editable Blender file and three preview images. Updated MAIN_GDD.md, PROJECT_CONTEXT.md, CURRENT_STATE.md and SYSTEM_MAP.md.
- Prefab: UnderPressure_Submarine › ModelAlignment › FBX assembly (new, bow +Z, deck at zero). Sonar_US_Waveform_Display_Layers › active (source on → initial prefab off). Independent hull plating, cabin fixtures, helm, contacts console, American receiver, illustrated manual, two-person oxygen station and propulsion assembly. Source model has 888 objects. Export has 771 individually editable meshes and 59,980 triangles.
- Physics: UnderPressure_Submarine › Interior_Collision › Floor, PortWall, StarboardWall, AftWall, BowWall, PortJamb, StarboardJamb, BulkheadLintel, Ceiling, HelmStation, SonarStation, ListeningStation, OxygenStation and ManualStation › BoxCollider (absent → one enabled solid, non-trigger collider per named object). Floor size 4.12 × 0.18 × 9.1 m. No Rigidbody. UnderPressure_Submarine › Cabin_Lights › Warm_Practical_A/B/C › Light (absent → point, range 5.25 m, intensity 2.25, shadows off). Scenes, ProjectSettings and packages had no changes.
- Checks: reopened the packed .blend over local Blender MCP, verified 19 packed maps, 61 editable texts, 37 editable curves and nine rays exiting the helm through the glass. Unity 6000.6.0f1 loaded the prefab and rendered it in an isolated project using the same settings. Confirmed 20 external material bindings, +Z alignment, 1.15 m oxygen handle spacing, 18 floor hits and nine unobstructed aisle rays. Verified delivered file hashes and Unity asset references. Play Mode with players and multiplayer were not tested; gameplay is not implemented.
- Status: uncommitted.

### 2026-11-27 23:17 (UTC+3) — SefaSelim (Claude Code) — branch cabin-lighting — Cabin lighting matched to the Blender render
- Asked: make the Unity cabin look as close as possible to the Blender Cycles render `Kabin.png`, editing the submarine prefab.
- Changed (prefab): `UnderPressure_Submarine.prefab › Cabin_Lights › Warm_Practical_A/B/C` (Point, I 2.25, R 5.25, shadows off) removed → `Practical_Down_A/B/C` (Spot, down, local (0, 2.8, −3.18 / −0.46 / 2.30), colour 1/0.936/0.821, I 12, R 7, angle 160/inner 60, Soft shadows strength 0.85, soft quality High), `Aft_Deck_Fill` (Spot, (0.5, 1.7, −4.05), I 3.5, R 7, no shadows), `Bow_Water_Skylight` (Spot, (0, 2.35, 4.62) facing aft and down, colour 0.742/0.891/0.945, I 4, R 14, angle 150, Soft shadows). Positions and directions converted from the Blender lights `Practical_down*`, `Deck_Aft_Bounce`, `Bow_Skylight`. `… › Forward_Observation_Glass › MeshRenderer › Cast Shadows On → Off`. New `Cabin_Look_Volume › Volume` (global, priority 10, profile `Assets/Models/Gemi/Settings/Cabin_Look_Profile.asset`: Tonemapping Neutral, ColorAdjustments post exposure 0.25 / contrast −8, WhiteBalance temperature 8, Bloom 0.35 threshold 0.95, Vignette 0.18).
- Changed (material): `UP_lamp › _EmissionColor 2/2/2 → 2.69/2.33/1.32` (Blender UP_lamp colour × 3).
- Changed (scene): `SampleScene › UnderPressure_Submarine` bare FBX instance (rot 0) replaced by the prefab instance at the same position, rot Y 180 (same world facing). `Lighting › Environment`: skybox Default-Skybox → none, ambient Skybox → Trilight (sky 0.28/0.27/0.22, equator 0.38/0.36/0.27, ground 0.48/0.43/0.31), reflection intensity 1 → 0.5. `Main Camera › Camera`: clear Skybox → Solid Colour (0.26/0.37/0.38), FOV 60 → 62.6, near 0.3 → 0.05, transform moved to the Blender `View_Cabin` pose. `Directional Light` active → inactive.
- Changed (project): `Assets/Settings/PC_RPAsset.asset` re-serialized by the Editor only (max additional lights stays 4; 8 produced wrong colours on the starboard wall). `Packages/manifest.json` + lock: added `com.unity.pipeline 1.0.1` so the Unity CLI can drive the open Editor.
- Added: `Source~/Previews/Unity_Kabin_Isik.png` (Unity capture from the Blender camera pose).
- Checks: Unity renders from the `View_Cabin` pose compared region by region with `Kabin.png`: overall mean 94/90/61 (Blender) vs 90/88/65 (Unity); no region off by more than 14/255. Play Mode not run. No physics changes.
- Status: committed (Match cabin lighting to the Blender render)

### 2026-11-27 23:30 (UTC+3) — SefaSelim (Claude Code) — branch cabin-lighting — Underwater environment
- Asked: a realistic, very dark underwater look like the two reference frames (dark purple overhead with ripple patches, maroon-black below), set up on the map, dark but not flat black.
- Added: `Assets/Environment/Underwater/Sky_Env_Underwater.shader` (shader path `UnderPressure/Sky_Env_Underwater`, URP skybox, no textures/keywords) and `M_Env_UnderwaterSky.mat` (deep 0.080/0/0.010, horizon 0.082/0/0.028, shallow 0.075/0.008/0.125, glow 0.060/0.020/0.110, ripple scale 4.5, patch coverage 0.56, patch darkness 0.45, ripple fade 0.45, glow strength 0.5 / tightness 4, crest 0.3, shafts 0.15).
- Changed (scene): `SampleScene › Lighting › Environment` skybox none → `M_Env_UnderwaterSky`; fog off → on, mode Exp2 → Linear, colour 0.5 grey → 0.078/0/0.014, start 0 → 8, end 300 → 50. `Main Camera › Camera` clear Solid Colour → Skybox, far clip 1000 → 70; `Main Camera › UniversalAdditionalCameraData › Dithering off → on`. Ambient (Trilight) unchanged.
- Changed (asset): `Assets/Models/Gemi/Settings/Cabin_Look_Profile.asset › ColorAdjustments › contrast −8 → 0` (it lifted the near-black water to grey-green).
- Checks: captures looking up from below the submarine, beside it, and from the Blender cabin pose. Looking up: centre ≈ 26/5/39, top ≈ 26/10/39 (references ≈ 30/10/41 and 28/2/5 toward the bottom). Cabin region averages stay within 16/255 of `Kabin.png` except the forward window, which now shows dark water on purpose. Play Mode not run; no physics changes.
- Review: unity-shader-specialist agent reviewed the shader; applied its fixes (dither moved from the shader to camera Dithering, integer lattice hash for long sessions, seamless wrapped shaft ring, ripples only above d.y 0.12 behind a screen-coherent branch, named constants, `[unroll]`).
- Not committed by this task: `Assets/VolFx/` (user-imported third-party package, untracked).
- Status: committed (Add deep underwater skybox and fog)

### 2026-11-28 00:15 (UTC+3) — SefaSelim (Claude Code) — branch cabin-lighting — VolFx ScreenFx sample compile errors
- Asked: fix `WeatherManager.cs(10,16)/(11,16): CS0246 'DirectorState' could not be found`.
- Cause: the user-imported VolFx 2.9.1 package compiles its `ScreenFx` runtime assembly only when Cinemachine is installed (`defineConstraints: CINEMACHINE_INSTALLED`). The project has no Cinemachine, so that assembly is skipped, but `Samples/ScreenFx/Scrips/` had no asmdef and compiled into Assembly-CSharp, where `ScreenFx.DirectorState` is missing.
- Changed: added `Assets/VolFx/Samples/ScreenFx/Scrips/ScreenFx.Samples.asmdef` (refs `ScreenFx`, `Unity.RenderPipelines.Core.Runtime`; same Cinemachine define constraint). The ScreenFx sample scripts now compile only together with their runtime. VolFx's own files were not edited.
- Checks: `unity recompile` → 0 errors, 0 warnings.
- Status: uncommitted (the whole `Assets/VolFx/` folder is untracked; the user decides whether to commit the package).
- Notes: to use ScreenFx (and its sample scene), add the `com.unity.cinemachine` package; the asmdef then turns on by itself.

### 2026-11-28 00:46 (UTC+3) — SefaSelim (Claude Code) — branch cabin-lighting — Forward glass without reflection, moving water outside
- Asked: the forward glass blocks the view and reflects; turn its reflection off, and make looking outside clearly read as underwater (the water should move a little).
- Added: `Assets/Environment/Underwater/Glass_Env_UnderwaterWindow.shader` + `M_Env_UnderwaterWindow.mat` (no reflection; depth-ramped world-anchored wobble 0.008, breathing colour 0.14/0.05/0.20 × 0.9; queue Transparent-499), `M_Env_MarineSnow.mat` (URP Particles/Unlit, additive), `T_Env_SoftDot.png` (generated 64 px soft dot), `Editor/UnderwaterWindowBuilder.cs` (menu Tools › Under Pressure › Build Underwater Window).
- Changed (prefab): `UnderPressure_Submarine.prefab › … › Forward_Observation_Glass › MeshRenderer › Materials[0] UP_glass → M_Env_UnderwaterWindow` (cast shadows stays Off). New `Outside_Water` › `Marine_Snow_Fine` and `Marine_Snow_Motes` › ParticleSystem (local pos (0, 1.6, 17.5); box 18 × 10 × 22 m; World simulation, Hierarchy scaling, prewarm, loop 20 s, fixed seeds 1101/2203; Fine: 75/s, max 1800, life 10–16 s, size 0.03–0.07, speed 0.02–0.10, sink −0.09…−0.03 m/s, noise 0.12 @ 0.35; Motes: 10/s, max 260, life 14–22 s, size 0.14–0.32, sink −0.04…−0.01, noise 0.08 @ 0.2; alpha fade in 0–15 % / out 80–100 %; billboard, max screen size 0.05, no shadows). No colliders or Rigidbodies.
- Changed (assets): `M_Env_UnderwaterSky.mat` shaft strength 0.15 → 0.6, glow 0.060/0.020/0.110 → 0.075/0.025/0.13. `Assets/Settings/PC_RPAsset.asset` opaque downsampling 2× Bilinear → None (sharp view through the glass).
- VolFx/Cinemachine (user installed Cinemachine 6.6.0 meanwhile): the Editor kept compiling without the new Cinemachine/Splines assemblies (no domain reload after a failed compile), so VolFx `ScreenFx` failed with CS0234/CS0246. To get a clean compile, `SCREENFX_TEMP_OFF` was added to `defineConstraints` of `Assets/VolFx/ScreenFx/Runtime/ScreenFx.Runtime.asmdef`, `Assets/VolFx/ScreenFx/Editor/ScreenFx.Editor.asmdef` and `Assets/VolFx/Samples/ScreenFx/Scrips/ScreenFx.Samples.asmdef` (the last also gained a `Unity.RenderPipelines.Universal.Runtime` reference for `WeatherSettings.cs`). ScreenFx is off until it is removed again after an Editor restart. These files are untracked (VolFx is not in git).
- Not committed (user's own changes from installing VolFx/Cinemachine): `Packages/manifest.json`, `packages-lock.json`, `Assets/Settings/PC_Renderer.asset`, `Mobile_Renderer.asset` (VolFx renderer features), `ProjectSettings/ProjectSettings.asset` (`VOL_FX` define), `PackageManagerSettings.asset`, `URPProjectSettings.asset`, `ProjectSettings/VolFx_Prefs.json`, `Assets/VolFx/`.
- Checks: recompile 0 errors; captures from the helm and the Blender cabin pose show clear glass, dark moving water and drifting specks. Play Mode and the animated wobble were not watched live.
- Status: committed (Clear forward glass and moving water outside)

### 2026-11-28 00:55 (UTC+3) — SefaSelim (Claude Code) — branch cabin-lighting — Window shader review fixes
- Changed: `Assets/Environment/Underwater/Glass_Env_UnderwaterWindow.shader` after the unity-shader-specialist review: wobble pattern anchored in object space (no longer streams across the glass when the submarine moves), eye depths valid for orthographic cameras too, no hourly time-wrap jump, 2 cm bias on the front-of-glass rejection (no edge flicker at the frame), guarded inverted near/far range. Look unchanged in the helm capture.
- Status: committed (Fix window shader review findings)

### 2026-11-28 01:05 (UTC+3) — SefaSelim (Claude Code) — branch cabin-lighting — ScreenFx back on after Editor restart
- After the user restarted Unity, `Unity.Cinemachine` and `Unity.Splines` are in the compilation. Removed the temporary `SCREENFX_TEMP_OFF` constraint from `ScreenFx.Runtime.asmdef` (now identical to VolFx's original), `ScreenFx.Editor.asmdef` and `ScreenFx.Samples.asmdef` (keeps its Cinemachine constraint and URP reference).
- Checks: compile 0 errors; `ScreenFx.dll`, `ScreenFx.Editor.dll`, `ScreenFx.Samples.dll` and `Unity.Cinemachine.dll` built.
- Status: uncommitted for the VolFx files (`Assets/VolFx/` is untracked); this log entry committed (Log ScreenFx re-enable).

### 2026-11-28 01:08 (UTC+3) — SefaSelim (manual import) + Claude Code (commit) — branch cabin-lighting — VolFx and Cinemachine committed
- Committed at the user's request: `Assets/VolFx/` (VolFx 2.9.1 with ScreenFx and samples, 2397 files, 89 MB through LFS; includes the `ScreenFx.Samples.asmdef` fix), `Packages/manifest.json` + lock (`com.unity.cinemachine` 6.6.0, Splines 2.9.0 as its dependency), `Assets/Settings/PC_Renderer.asset` and `Mobile_Renderer.asset` (VolFx renderer features: Dither, Ascii, Warp, Mask, Old Movie, Blur and others, added by the user's VolFx setup), `ProjectSettings/ProjectSettings.asset` (scripting define `VOL_FX` on Standalone), `PackageManagerSettings.asset`, `URPProjectSettings.asset`, `ProjectSettings/VolFx_Prefs.json`.
- Notes: whoever pulls this needs to let Unity resolve packages; if ScreenFx reports missing Cinemachine types, restart the Editor once (the Editor does not pick up new package assemblies after a failed compile).
- Status: committed (Add VolFx package and Cinemachine); this entry committed (Log VolFx and Cinemachine commit)

### 2026-11-28 02:37 (UTC+3) — Turan (Claude Code) — branch multiplayer-fps — Mirror + Steam (480) two-player base, first-person walking
- Asked: Mirror networking, players joining each other directly over Steam (Spacewar 480), first-person walking in the submarine; own arms only, the other player in full; Mixamo Idle/Walking from the user. Decision: no menu, the game opens in the cabin.
- Helpers: skills `mirror-netcode`, `steam-integration`, `unity-rig-animation`; agent `network-programmer` reviewed the netcode (findings fixed below).
- Packages: `Packages/manifest.json` + lock — `com.rlabrecque.steamworks.net` 2024.8.0 (git). Vendored `Assets/Mirror` (96.0.1 with the Solark patches, copied from Solark-Pirate with .meta; `Examples` and `Hosting/Edgegap` left out: Edgegap needs Newtonsoft). `steam_appid.txt` (480) at the root.
- Added scripts: `Assets/Scripts/Multiplayer/{UPNetworkManager, SteamBootstrap, SteamLobby, SteamSettings, InviteOverlay}.cs` (Steam parts ported from Solark-Pirate without Loc/LoadingScreen/GameFocus/PlayerNameStore; game key `UnderPressure`; `-nosteam`, `-connect <ip>`), `Assets/Scripts/Player/{PlayerMotor, PlayerAvatar, PlayerLookIK}.cs`, `Assets/Scripts/Editor/{UnderPressureSetup, SteamBuildPostprocess}.cs`.
- Added assets: `Assets/Characters/Sailor/` (Character_01.fbx + png from the user, `Sailor.mat`, `Sailor_Arms.asset`, `Sailor.controller` (Speed 1D blend Idle 0 / Walk 2, walk timeScale 1.48, layer 0 IK Pass on), `Animations/Sailor@Idle.fbx`, `Sailor@Walking.fbx`), `Assets/Prefabs/Player.prefab`, `Assets/Resources/SteamSettings.asset`.
- Importers: `Character_01.fbx.meta › ModelImporter` animationType Human, avatar CreateFromThisModel, globalScale 1, useFileScale on, importAnimation off, material remap → Sailor.mat. `Sailor@Idle/Walking.fbx.meta` Human, CreateFromThisModel (own avatar), loop time + loop pose, root rotation / Y / XZ baked into pose. `Character_01.png.meta` Point filter, uncompressed.
- Prefab `Player.prefab`: root NetworkIdentity; NetworkTransformReliable (syncDirection ClientToServer, position + rotation, no scale); CharacterController (height 1.75, radius 0.25, skin 0.02, step 0.25, slope 45, center (0, 0.895, 0)); PlayerMotor (walk 2, look 0.1°/px, pitch ±80, gravity −9.81, syncDirection ClientToServer, syncInterval 0.05); PlayerAvatar. `Body` (Character_01 instance, scale 0.3645 → 1.75 m; Animator controller Sailor, root motion off, Always Animate; PlayerLookIK). `Body/ArmsFP` SkinnedMeshRenderer (Sailor_Arms, body bones, off by default). `CameraPivot` (0, 1.60, 0.12). No Rigidbody.
- Scene `SampleScene`: new `Network` (UPNetworkManager max 2 connections, no online/offline scene, player prefab; KcpTransport; InviteOverlay), `Spawn_0_Sonar` (-0.6, 0, -3.9) and `Spawn_1_Manual` (0.7, 0, -2.4) with NetworkStartPosition. Main Camera unchanged (followed by the local player in LateUpdate).
- ProjectSettings: `ProjectSettings.asset` runInBackground 0 → 1; scripting defines + `STEAMWORKS_NET;MIRROR;MIRROR_89…96_OR_NEWER` (added by the packages); preloadedAssets + InputSystem_Actions (added by the build).
- Fixed during testing: (1) bones 100× long — avatar skeleton kept the old scale after changing globalScale; now import scale 1 and the Body transform is scaled. (2) Body sunk 0.6 m into the floor and the remote's legs were under the floor (seen by the user) — the clips used Character_01's avatar with mismatched units, RootT.y came out 0.007; now each clip has its own avatar (RootT.y 0.94/0.95). (3) The remote body bent over backwards and kept moving (seen by the user) — the chest was rotated by hand every LateUpdate and it accumulated; replaced by Humanoid look-at IK (`PlayerLookIK`). (4) Arms drawn tiny at knee height after a re-bake — mesh asset updated in place kept stale GPU data; the bake now recreates the asset. (5) Unfocused windows moved/rotated the player (two copies on one PC read the same input); input ignored while unfocused. (6) Port in use on one PC: the failed host logged an error (Editor Error Pause) and then `StopHost` threw a NullReferenceException (reported by the user); now a warning and a static reset.
- Review fixes (network-programmer): a join is matched to the lobby it asked for (the own lobby's LobbyEnter no longer counts as the answer, OnCreated no longer clears a pending join), 10 s join timeout, a game launched with `+connect_lobby` joins without hosting first, `ForceStopClient` shuts down a client stuck connecting, F2 list restores the previous cursor state.
- Checks: compile 0 errors. Windows dev build (scratchpad, not in the repo) 0 errors, `steam_api64.dll` and `steam_appid.txt` next to the exe. KCP on one PC: Editor host + build client (both spawned at their points; client walking seen on the host; host closed → client logged "hosting again"); build host + Editor client (connected, 2 players, 0 errors; remote stands on the floor: hips 0.98 m, head 1.50 m, feet 0.07 m). Look IK up/down and arms-only renderer captured.
- NOT ASSESSED: Steam invite/join on two PCs with two accounts (no Steam client running here), the Steam overlay, the client-side picture inside the build. First-person arms are effectively not visible: captured at 60° down none show, at 80° one arm with its cut shoulder edge (Idle/Walk keep them at the sides). Open design question for the user. `UnderPressureSetup.BuildPlayerPrefab` now reimports the arms mesh and the prefab and checks the reference (Run All → Play → arms mesh present, verified). Remote walking animation was not watched (only positions read).
- Left uncommitted, not from this task's intent: `Assets/Settings/DefaultVolumeProfile.asset`, `PC_RPAsset.asset` (shader prefilter flags), `UniversalRenderPipelineGlobalSettings.asset`, `ProjectSettings/GraphicsSettings.asset`, `Assets/VolFx/Samples/VolFx/Urp/Urp Renderer.asset` (re-serialised by the Editor/builds) and `ProjectSettings/VersionControlSettings.asset` (mode Visible Meta Files → Unity Version Control — not changed by this task; check before committing).
- Project index built for the first time (`.claude/project-index/index/`).
- Status: committed (Add Mirror + Steam two-player base and first-person walking); the settings files listed above stay uncommitted.

