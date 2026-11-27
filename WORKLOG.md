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

### 2026-11-28 01:35 (UTC+3) — SefaSelim (Claude Code) — branch cabin-lighting — Living underwater surroundings (environment only)
- Asked: following PLAN.md, build a living, convincing underwater surrounding (fish and similar), may use VolFx; water back to blue-green; environment only — no driving/player code, nothing that touches teammates' work.
- Helpers: level-designer agent (42-piece canyon layout), unity-vfx-game-feel skill (life/bubbles), unity-shader-specialist agent (shader review).
- Added: `Assets/Environment/Scripts/{FishSchool,FishCruisers,JellyfishField,FollowTarget,SeaLifeUtil}.cs`; `Assets/Environment/Underwater/Lit_Env_Underwater.shader`; `Assets/Environment/Underwater/Editor/UnderwaterWorldBuilder.cs` (menu Tools › Under Pressure › Build Underwater World); `Assets/Environment/Underwater/World/` — `Env_UnderwaterWorld.prefab`, `Env_SubExterior.prefab`, `Env_UnderwaterWorld_Meshes.asset` (generated rock/seabed/fish/jelly meshes), `Env_Underwater_VolFx.asset`, `M_Env_Rock/Seabed/Fish/FishLarge/Jellyfish.mat`.
- Changed (scene `SampleScene`): new roots `Env_UnderwaterWorld` (0,0,0) and `Env_SubExterior` (0,0,0; FollowTarget keeps it on the submarine root). `Lighting › Environment` fog colour 0.078/0/0.014 → 0.070/0.237/0.258 (gamma), fog start 8 → 12, end 50 → 70. `Main Camera › Camera › far clip 70 → 90`. Nothing else in the scene changed; `UnderPressure_Submarine.prefab` untouched.
- Changed (materials): `M_Env_UnderwaterSky` deep/horizon/shallow/glow → blue-green (linear 0.004/0.030/0.036, 0.006/0.050/0.060, 0.010/0.095/0.115, 0.020/0.110/0.120); `M_Env_UnderwaterWindow` breath colour → 0.03/0.16/0.17; `M_Env_MarineSnow` base colour → 0.80/0.95/0.95.
- Changed (renderer): `Assets/Settings/PC_Renderer.asset › VolFx feature › _format` ARGB32 → DefaultHDR.
- Prefab contents: `Env_UnderwaterWorld` › Seabed (SB_Main, SB_TalusL/R), Canyon_Walls (L01–L07, R01–R07), Opening (B_L, B_Lfoot, B_R, B_Rfoot), Shelf (Sh_Wall, Sh_Slab, Sh_Lip, Sh_LeftWall, T_Turn), Boulders (Bo01–Bo12), Silhouettes (S1, S2, S3_Back, S4_Back) — MeshRenderers only, static, no colliders; Life › School_A–D, Cruisers, Jellyfish; Env_Underwater_Volume › Volume (global, priority 5; GrainVol 0.12 @ 24 fps thin, ChromaticVol radial 0.012). `Env_SubExterior` › FollowTarget; Searchlight_Port (spot 46°, I 22, R 40, soft shadows), Searchlight_Starboard (same, no shadows), Bow_Wide_Fill (spot 130°, I 4, R 16); Bubbles_BowPort/BowStarboard/Aft particle systems (world space, trickle + bursts). No Rigidbody or collider anywhere.
- Fix during the task: `GameObject.Find("UnderPressure_Submarine")` returned the prefab's inner model child (same name, rotated 180°), which turned the searchlights backward; lookups now use `SeaLifeUtil.FindRoot` (scene roots first).
- Shader review (unity-shader-specialist) applied: fish sway phase now hashed from the fixed per-fish scale (position made it pop while swimming); `_ADDITIONAL_LIGHTS_VERTEX` variant removed; `_LIGHT_COOKIES` added; DepthNormals packs octahedral normals when `_GBUFFER_NORMALS_OCT` is on; same object→world→clip path in all passes (depth priming); `#pragma target 4.5`.
- Checks: compile 0 errors; nearest rock vertex 3.74 m from the hull bounds (0 within 3 m); all 12 boulders resting on the seabed; 0 colliders in the environment; captures from the helm, the Blender cabin pose, beside, below and behind the submarine. Play Mode entered without errors, but the unfocused Editor did not advance frames, so sea-life motion was not watched live.
- Status: committed (Add living underwater surroundings)

### 2026-11-28 01:55 (UTC+3) — SefaSelim (Claude Code) — branch underwater-environment — Darker water in the Game view
- Asked: the Game view looks too bright outside; make the atmosphere darker.
- Changed (via `Editor/UnderwaterWorldBuilder.cs` constants, rebuilt): `M_Env_UnderwaterSky` deep/horizon/shallow/glow ×≈0.33 (linear 0.0013/0.010/0.012, 0.002/0.016/0.0195, 0.0033/0.031/0.038, 0.0065/0.036/0.039); `SampleScene › Lighting › fog colour` 0.070/0.237/0.258 → 0.026/0.128/0.141 (gamma); `M_Env_UnderwaterWindow` breath colour 0.03/0.16/0.17 → 0.012/0.055/0.06, breath strength 0.9 → 0.35 (this teal haze over the whole window was the main brightener); `M_Env_MarineSnow` base colour 0.80/0.95/0.95 → 0.55/0.70/0.72; `M_Env_Rock/Seabed/Fish/FishLarge/Jellyfish` ambient top 0.10/0.36/0.38 → 0.05/0.18/0.20, bottom 0.02/0.06/0.065 → 0.012/0.035/0.04. `Editor/UnderwaterWindowBuilder.cs` window defaults updated to the same teal so a re-run does not bring the old purple back. Cabin unchanged.
- Checks: helm capture, window area average 15/51/55 → 8/30/33; canyon walls, jellyfish and bubbles still readable.
- Status: committed (Darken underwater atmosphere)

### 2026-11-28 02:05 (UTC+3) — SefaSelim (Claude Code) — branch underwater-environment — Light pixelation
- Asked: add a light pixelation.
- Changed: `Assets/Environment/Underwater/World/Env_Underwater_VolFx.asset` (rebuilt by `Editor/UnderwaterWorldBuilder.cs`) + VolFx `PixelationVol`: scale 0.98 (≈317 square-pixel rows, resolution-independent), roundness 0, grid 1 (no gaps). Constant `PixelationScale` in the builder (0.95 ≈ 249 rows, 0.99 ≈ 341, 1 = off). Applies to the whole Game view, cabin included.
- Checks: compile 0 errors; helm capture: gauges, wheel and the canyon still readable, small labels softer.
- Status: committed (Add light VolFx pixelation)

### 2026-11-28 02:20 (UTC+3) — SefaSelim (Unity Editor, manual) + Claude Code — branch underwater-environment — Pixelation switched off
- Changed by the user in the Inspector: `Assets/Environment/Underwater/World/Env_Underwater_VolFx.asset › PixelationVol` scale 0.98 → 0.99, component active on → off. `Assets/Settings/SampleSceneProfile.asset` gained a `PixelationVol` (no overrides, scale 1, so it does nothing).
- Changed by Claude Code to match: `Editor/UnderwaterWorldBuilder.cs` `PixelationScale` 0.98 → 0.99 and new `PixelationOn = false` (a rebuild keeps it off); MAIN_GDD.md and CURRENT_STATE.md say pixelation is currently off.
- Status: committed (Keep pixelation off as set in the Editor)

### 2026-11-28 02:57 (UTC+3) — SefaSelim (Claude Code) — branch underwater-environment — PS1 hazmat sailor character (discarded)
- Asked: model the supplied hazmat/gas-mask Soviet sailor reference in Blender as a PS1-style game character, show it before putting it in Unity.
- Tried: a bpy build script (low-poly parts, 128 px point-filtered palette texture, 21-bone Humanoid rig, A-pose, 1,814 tris) exported to `Assets/Models/Characters/Sailor_Hazmat.fbx` with `T_Sailor_Hazmat.png` and `M_Sailor_Hazmat.mat`; the avatar imported valid and human. Blender MCP's background mode could not find Blender (`BLENDER_PATH` not set), so the same script ran through the Blender command line.
- Outcome: the user did not like it; `Assets/Models/Characters/` (model, texture, material, .blend and the build script) was deleted. Never placed in a scene.
- Status: discarded
