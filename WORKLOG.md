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

### 2026-11-27 23:17 (UTC+3) — Mahmut Berk Yaman (Claude Code) — branch main — Blender skills and FBX exporter
- Asked: find and add Claude skills, MCP servers and Blender add-ons for mesh editing, AI-model cleanup and Unity export.
- Changed (project): no project files except this log. The 13 skills from `arjun988/blender-skills` (MIT, v1.3.0, markdown only, no scripts) — `blender-director`, `blender-modeler`, `hard-surface`, `vehicle-artist`, `retopology`, `uv-workflow`, `materials`, `asset-optimization`, `lod-pipeline`, `collision-proxy`, `unity-export`, `export-pipeline`, `qa-review`, plus the shared `.claude/skills/references/` folder and `.claude/BLENDER-SKILLS-LICENSE` — were prepared as `blender-skills-for-under-pressure.zip` but NOT installed: remote tools cannot write into `.claude/`. They are not in the project yet; add a new entry once they are extracted. The zip's `unity-export/SKILL.md` and `export-pipeline/SKILL.md` carry a project override block at the top (FBX not glTF; Apply Scalings = FBX Units Scale, Forward -Z, Up Y, Apply Unit on, Use Space Transform on, Apply Transform off, Bake Axis Conversion on in Unity; bow +Z, deck at zero; Blender Lab MCP).
- Blender (outside the project): installed and enabled the extension `BatchForge: Batch Export Tool` 2.8.0 (GPL-3.0, extensions.blender.org) in Blender 5.1.2 at `%APPDATA%\Blender Foundation\Blender\5.1\extensions\blender_org\batchforge_batch_export`. No scene, prefab, ProjectSettings or package changes. The open Blender scene was not touched or saved.
- Status: uncommitted (this log only; skills pending manual extraction).
- Notes / risks: the skills were written for ahujasid's blender-mcp; this machine uses the Blender Lab MCP, so tool names may differ (override block says so). `blender-director` is an orchestrator that triggers on any Blender task and may overlap `unity-rig-animation` and `asset-spec`; the override and AGENTS.md win. Toolkit helper check: none of the project agents/skills fits tool installation. MAIN_GDD.md unchanged (no mechanic or decision changed).

### 2026-11-27 23:22 (UTC+3) — Mahmut Berk Yaman (Claude Code) — branch main — Blender skills installed
- Changed: the user extracted `blender-skills-for-under-pressure.zip` into the project root (see the previous entry for the contents): 13 skills (`blender-director`, `blender-modeler`, `hard-surface`, `vehicle-artist`, `retopology`, `uv-workflow`, `materials`, `asset-optimization`, `lod-pipeline`, `collision-proxy`, `unity-export`, `export-pipeline`, `qa-review`), `.claude/skills/references/` (9 files) and `.claude/BLENDER-SKILLS-LICENSE`. Verified over the file listing: `blender-director` and `unity-export` (with the project override block) are present. No existing file was overwritten; no scene, prefab, ProjectSettings or package changes.
- Why: Blender asset cleanup, retopology, UV and Unity FBX export workflow for the AI-generated models.
- Status: uncommitted
- Notes / risks: not yet run against the Blender Lab MCP; test with `unity-export` on one small asset first.

### 2026-11-28 00:17 (UTC+3) — Mahmut Berk Yaman (Claude Code) — branch mby_blender_update — Blender modeling extensions
- Changed (Blender, outside the project): installed and enabled four free extensions from extensions.blender.org in Blender 5.1.2: Bool Tool 2.1.0, LoopTools 4.7.7, EdgeFlow 1.1.2, UniV 4.0.0 (all GPL, Blender 4.2+/4.5+). No scene, prefab, ProjectSettings or package changes; the open Blender scene was not touched or saved. Project files for this branch: the Blender skills and `.claude/BLENDER-SKILLS-LICENSE` from the two entries above, and this log.
- Why: boolean cuts, hole fixing, edge flow and UV cleanup for AI-generated models.
- Status: uncommitted (to be committed and pushed as branch `mby_blender_update`)
- Notes / risks: UniV changes UV editor shortcuts; disable it in Edit > Preferences > Get Extensions if it gets in the way.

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

### 2026-11-28 03:20 (UTC+3) — SefaSelim (Claude Code) — branch v0.5-merge — Merge multiplayer-fps; versioned branch names
- Asked: open a new branch `merge`, merge `multiplayer-fps` into it and push; from now on branch names start with a version so the order is clear, written where Claude Code reads it.
- Branch: `v0.5-merge`, started from `underwater-environment` (968d66a); merged `origin/multiplayer-fps` (0de315c, Turan). Not merged: `mby-rebuild` (not asked).
- `Assets/Scenes/SampleScene.unity`: merged with UnityYAMLMerge (0 conflicts), then checked object by object against base/ours/theirs: 31 objects; 2 added by ours (Env_UnderwaterWorld, Env_SubExterior prefab instances), 11 added by theirs (Network with UPNetworkManager/KcpTransport/InviteOverlay, Spawn_0_Sonar, Spawn_1_Manual), none deleted; the only object changed on both sides is SceneRoots (union of both lists, 9 roots); 0 dangling local references. In the Editor: 0 missing scripts, 0 missing prefabs; fog, skybox and camera far clip from ours kept.
- Docs (MAIN_GDD.md, PROJECT_CONTEXT.md, SYSTEM_MAP.md, CURRENT_STATE.md, WORKLOG.md): both sides kept, ours then theirs; MAIN_GDD *Son güncelleme* kept at the later 02:29. `Packages/manifest.json`, `packages-lock.json`, `ProjectSettings/ProjectSettings.asset` merged automatically (defines now `VOL_FX;STEAMWORKS_NET;MIRROR;…`).
- Fix found after the merge: our namespace `UnderPressure.Environment` hid `System.Environment` in Turan's `UnderPressure.*` scripts (`Environment.GetCommandLineArgs` → CS0234 in SteamLobby, SteamBootstrap, UPNetworkManager). Renamed ours to `UnderPressure.Sea` in `Assets/Environment/Scripts/*.cs` and `Editor/UnderwaterWorldBuilder.cs`; Turan's files untouched. Components keep their script GUIDs, so prefabs are unaffected.
- Editor: Steamworks.NET (git package) was not downloaded until `Client.Resolve()` was run; compile is now 0 errors, 0 warnings.
- Rule: `AGENTS.md` new section *Branch names start with a version* (`vMAJOR.MINOR-short-name`, next free version; older branches: cabin-lighting v0.1, multiplayer-fps v0.2, underwater-environment v0.3, mby-rebuild v0.4); tag versions now come from the branch version (`v0.5-merge` → `v0.5.0`). `.claude/skills/version-tags/SKILL.md` (+ naming steps) and `.claude/docs/library.md` updated. Existing branches were not renamed (that would delete them on GitHub for everyone).
- Not checked: Play Mode / two-player run after the merge.
- Status: committed (Merge multiplayer-fps into v0.5-merge)

### 2026-11-28 01:12 (UTC+3) — Mahmut Berk Yaman (Claude Code) — branch mby_blender_update — Merge cabin-lighting
- Changed: merged `origin/cabin-lighting` (423c044: cabin lighting, deep underwater sky/fog, window shader fixes, VolFx 2.9.1 and Cinemachine) into `mby_blender_update` (63eba87: Blender skills, `.claude/BLENDER-SKILLS-LICENSE`, Blender extensions log). The only conflict was `WORKLOG.md` (both sides appended entries); resolved by keeping every entry from both sides unchanged. No scene, prefab, ProjectSettings or package file was edited in the merge; they come unchanged from `cabin-lighting`.
- Why: continue the model-to-game work on one branch that has the lighting work and the Blender toolkit; `mby-rebuild` starts from this merge.
- Status: committed (Merge origin/cabin-lighting into mby_blender_update)
- Notes / risks: whoever pulls needs Git LFS for `Assets/VolFx/` and must let Unity resolve packages (see the VolFx entry). The Blender skills entries above still say `uncommitted`; they are now committed on this branch.

### 2026-11-28 01:31 (UTC+3) — Mahmut Berk Yaman (Claude Code) — branch mby-rebuild — Blender version and submarine axis decisions
- Asked: audit the submarine model read-only, then settle the Blender version and the Unity axis setup.
- Changed (docs only): `PROJECT_CONTEXT.md` (two user decisions: edit/save the submarine `.blend` in Blender 5.3; keep the current axis setup) and the Under Pressure override block in `.claude/skills/unity-export/SKILL.md` and `.claude/skills/export-pipeline/SKILL.md` (it said Bake Axis Conversion on gives 0,0,0 rotation, which is not true for this model). No Blender file, FBX, prefab, scene, ProjectSettings or package changes.
- Checks (all outside the project, in a temporary folder): the `.blend` is file version 5.3.31 and Blender 5.1.2 warns on load; a 5.1.2 re-export with the documented settings matched the shipped FBX (888 models; parents, material names, local transforms, vertices, polygon indices, normals, UVs). Throwaway Unity 6000.6.0f1 project: shipped settings + Y 180 place 771/771 meshes within 5 mm of Blender; Bake Axis Conversion on places 771/771 without the 180 but `Submarine_Assembly` keeps a 90° X, rotations stay and pivot local X and Z flip; with Blender Apply Transform no mesh matched at an extra yaw of 0 or 180 and nested rotated groups moved (e.g. `Sonar_Fan_Rotor_Pivot`).
- Status: committed (Add radio and sonar station to the submarine)
- Notes / risks: Blender 5.3 is not installed on this machine yet; the Blender Lab MCP add-on and the installed extensions are not tested on 5.3. `MAIN_GDD.md` unchanged (tooling decisions, no mechanic). `.claude/skills/unity-rig-animation/references/blender-to-unity.md` still describes Bake Axis Conversion for characters and was not re-checked.

### 2026-11-28 01:59 (UTC+3) — Mahmut Berk Yaman (Claude Code) — branch mby-rebuild — Gameplay loop recorded, puzzle design started
- Asked: make the submarine interior fit a two-player, manual-driven puzzle game; propose puzzles and the modelling they need.
- Changed (docs only): `MAIN_GDD.md` new section *Oynanış döngüsü ve kontrol kılavuzu* (user statements as ⬜, the two examples as ❓ AÇIK), Son güncelleme and history line; `PROJECT_CONTEXT.md` one decision. No scene, prefab, Blender, ProjectSettings or package changes.
- Checks: documentation only. Puzzle proposals are drafted in chat by the `game-designer` agent and are not in the GDD until approved.
- Status: committed (Add radio and sonar station to the submarine)

### 2026-11-28 02:25 (UTC+3) — Mahmut Berk Yaman (Claude Code) — branch mby-rebuild — Radio and sonar module flow recorded
- Asked: design the first module (radio frequency, code, sonar login, live torpedo positions, 2-minute change) from a sketch, simple for everyone.
- Changed (docs only): `MAIN_GDD.md` new section *Radyo ve sonar* (user flow as ⬜, details ❓), shortened example (1), Son güncelleme and history line; `PROJECT_CONTEXT.md` one decision. No scene, prefab, Blender, ProjectSettings or package changes.
- Checks: documentation only; the proposed screens, tables and timings are in chat (`game-designer` agent), not in the GDD, and untested.
- Status: committed (Add radio and sonar station to the submarine)

### 2026-11-28 02:54 (UTC+3) — Mahmut Berk Yaman (Claude Code) — branch mby-rebuild — Radio and sonar station model
- Asked: per a sketch, model a code radio beside the sonar console with code screens, a mouse-clickable keyboard and suitable desks, and add them to the Unity submarine. Programmers do code and physics.
- Changed (Blender 5.3, background; `Assets/Models/Gemi/Source~/UnderPressure_Submarine.blend`): added 135 objects (99 renderers, 4,435 tris, existing `UP_*` materials only): `Radio_Receiver` group (case, header, lock lamp, display, two knob pivots with ticks and MIN/MAKS labels, four direction button pivots), `Screen_Sonar_Code`, `Screen_Sonar_Input` and frames, `Keyboard_Assembly` (tray, 2 brackets, 28 key pivots with caps and labels), `Listening_Steel_Desk_Leg_20/21`.
- Changed (existing parts): `Listening_Steel_Desk_Worktop` and `_Back_Stretcher` lengthened toward the bow (end y 1.38 → 2.58); `_Leg_10/11` and `_Side_Stretcher_1` moved +1.2 m; `Listening_Signal_Meter` (with needle), `Listening_Gain_Selector_Pivot` and `Listening_Gain_Caption` moved from the console to `Radio_Receiver` (parent and position changed, names kept). Nothing deleted or renamed.
- Unity: `UnderPressure_Submarine.fbx` overwritten and reimported; `.meta`, prefab, scene, materials, ProjectSettings and packages unchanged; no collider or Rigidbody added or edited. The open `SampleScene` already had unsaved Editor changes and was neither saved nor reloaded.
- Checks: before the edit, a 5.3 re-export of the untouched `.blend` matched the shipped FBX. After: 888 → 1023 models, none removed, only the listed existing models differ, no new material names, 11 mesh intersections, all between mounted parts (bolts, meter, lamp, case plate, keyboard brackets). Unity preview scene: 870 mesh renderers, 0 missing materials, glass override and hidden waveform intact, screen normals and UVs correct, console 0 errors. Not tested: Play Mode, clicking, collisions.
- Status: committed (Add radio and sonar station to the submarine)
- Notes / risks: `ListeningStation` collider not resized (see CURRENT_STATE). Knob meaning (MIN/MAKS) and the letter set are assumptions to confirm. The Blender MCP add-on is not connected in 5.3; the live Blender window was not touched.

### 2026-11-28 03:00 (UTC+3) — Mahmut Berk Yaman (Claude Code) — branch mby-rebuild — Numbered radio dials
- Asked: make the frequency readable on the radio: left knob 0–100, right knob 100–200.
- Changed (Blender 5.3, background; source `.blend`): added `Radio_Knob_Left_Number_000…100` and `Radio_Knob_Right_Number_100…200` (12 text meshes, `UP_paper`); `Radio_Knob_Left/Right_Ticks` rebuilt (long every 20, short every 10); `_Label` text MIN/MAKS → `0 – 100` / `100 – 200`; knob groups moved 2 cm apart (left y 1.72 → 1.70, right 2.18 → 2.20); `Listening_Gain_Selector_Pivot` and `_Caption` moved 2 cm toward the bow.
- Unity: `UnderPressure_Submarine.fbx` overwritten and reimported; `.meta`, prefab, scene, ProjectSettings and packages unchanged; no colliders. Open scene not saved.
- Checks: 1023 → 1035 FBX models, none removed, only the listed ones differ; numbers intersect nothing; Unity preview scene 882 mesh renderers, 0 missing materials, console 0 errors; dial read from a rendered picture. Not tested: Play Mode.
- Status: committed (Add radio and sonar station to the submarine)
- Notes / risks: if left = lower and right = upper bound, every target range must contain 100 (open question in `MAIN_GDD.md`).

### 2026-11-28 03:35 (UTC+3) — SefaSelim (Claude Code) — branch v0.5-merge — Merge mby-rebuild
- Asked: merge `mby-rebuild` on top of `v0.5-merge` and push.
- Merged `origin/mby-rebuild` (bd767c1, Mahmut Berk Yaman: Blender skills and `.claude/BLENDER-SKILLS-LICENSE`, radio and sonar station in `Assets/Models/Gemi/UnderPressure_Submarine.fbx` and `Source~/UnderPressure_Submarine.blend`, GDD gameplay loop and radio/sonar sections). Binary FBX/.blend taken from mby-rebuild (only that side changed them).
- Conflicts: only the docs (MAIN_GDD.md, PROJECT_CONTEXT.md, SYSTEM_MAP.md, CURRENT_STATE.md, WORKLOG.md), all additions on both sides; both kept. MAIN_GDD *Son güncelleme* → 03:00 (the later), *Değişiklik geçmişi* sorted by time. Scene and prefabs merged without conflicts.
- Checks in the Editor after reimport: compile 0 errors, 0 warnings; `UnderPressure_Submarine.prefab` 0 missing scripts, 0 dangling prefab modifications, 5 cabin lights, `Forward_Observation_Glass` still uses `M_Env_UnderwaterWindow` (shadows off), new `Radio_*` parts present; SampleScene 9 roots, 0 missing scripts.
- Not checked: Play Mode / two-player run; whether the new radio/sonar geometry needs the canyon clearance re-measured (hull bounds unchanged in the import).
- Status: committed (Merge mby-rebuild into v0.5-merge)

### 2026-11-28 03:22 (UTC+3) — Mahmut Berk Yaman (manual) + Claude Code (save, log, commit) — branch mby-rebuild — Helm and listening station scene edits
- Asked: save the edits the user made on the submarine in the Editor and push them.
- Changed: `Assets/Scenes/SampleScene.unity` only, overrides on the `UnderPressure_Submarine` instance (local values, old -> new):
  - moved: Helm_Bureau_Lettering: pos (0.15, -0.024, -0.137) -> (-0.373, -0.014, -0.137)
  - moved: Helm_Depth_Bezel_Rim: pos (0, 0, 0) -> (-0.4, 0, 0)
  - moved: Helm_Depth_Ivory_Dial: pos (0, -0.015, 0) -> (-0.4, -0.015, 0)
  - moved: Helm_Depth_Needle: pos (0, 0, 0) -> (-0.343, 0, 0.206)
  - moved: Helm_Depth_Printed_Divisions: pos (0, 0, 0) -> (-0.4, 0, 0)
  - moved: Helm_Depth_Scale_Legend: pos (0, -0.023, -0.055) -> (-0.4, -0.023, -0.055)
  - moved: Helm_Depth_Spindle: pos (0, -0.029, 0) -> (-0.4, -0.029, 0)
  - moved: Helm_Heading_Bezel_Rim: pos (0, 0, 0) -> (0.179, 0, 0)
  - moved: Helm_Heading_Ivory_Dial: pos (0, -0.015, 0) -> (0.179, -0.015, 0)
  - moved: Helm_Heading_Needle: pos (0, 0, 0) -> (0.165, 0, 0.07)
  - moved: Helm_Heading_Printed_Divisions: pos (0, 0, 0) -> (0.179, 0, 0)
  - moved: Helm_Heading_Scale_Legend: pos (0, -0.023, -0.055) -> (0.179, -0.023, -0.055)
  - moved: Helm_Heading_Spindle: pos (0, -0.029, 0) -> (0.179, -0.029, 0)
  - moved: Helm_Reset_Legend: pos (1.04, -0.026, -0.11) -> (1.187, -0.026, -0.093)
  - moved: Route_Enamel_Plate: pos (0, 0, 0) -> (0.147, 0, -0.053); scale (1, 1, 1) -> (0.654, 0.852, 0.852)
  - moved: Route_Marker_02_Lens: pos (0.068, -0.029, -0.008) -> (0.286, -0.029, -0.044)
  - moved: Route_Marker_02_Mount: pos (0.068, -0.016, -0.008) -> (0.286, -0.016, -0.044)
  - moved: Route_Marker_03_Lens: pos (-0.068, -0.029, -0.008) -> (0.15, -0.029, -0.044)
  - moved: Route_Marker_03_Mount: pos (-0.068, -0.016, -0.008) -> (0.15, -0.016, -0.044)
  - moved: Route_Marker_04_Lens: pos (-0.204, -0.029, -0.008) -> (0.014, -0.029, -0.044)
  - moved: Route_Marker_04_Mount: pos (-0.204, -0.016, -0.008) -> (0.014, -0.016, -0.044)
  - moved: Route_Number_01: pos (0.204, -0.012, -0.057) -> (0.282, -0.012, -0.093)
  - moved: Route_Number_02: pos (0.068, -0.012, -0.057) -> (0.146, -0.012, -0.093)
  - moved: Route_Number_03: pos (-0.068, -0.012, -0.057) -> (0.008, -0.012, -0.093)
  - moved: Helm_Rudder_Bezel_Rim: pos (0, 0, 0) -> (-0.4, 0, 0)
  - moved: Helm_Rudder_Ivory_Dial: pos (0, -0.015, 0) -> (-0.4, -0.015, 0)
  - moved: Helm_Rudder_Needle: pos (0, 0, 0) -> (-0.396, 0, 0.055)
  - moved: Helm_Rudder_Printed_Divisions: pos (0, 0, 0) -> (-0.4, 0, 0)
  - moved: Helm_Rudder_Scale_Legend: pos (0, -0.023, -0.055) -> (-0.4, -0.023, -0.055)
  - moved: Helm_Rudder_Spindle: pos (0, -0.029, 0) -> (-0.4, -0.029, 0)
  - moved: Helm_Wheel_Column: pos (0.31, -0.28, 0.71) -> (0.162, -0.135, 1.025); rot (89.98, 0, 0) -> (45, 0, 0)
  - moved: Helm_Bakelite_Wheel_Rim: pos (0, 0, 0) -> (-0.148, 0.18, 0.399); rot (89.98, 0, 0) -> (45, 0, 0)
  - moved: Helm_Wheel_Boss: pos (0, 0, 0) -> (-0.148, 0.18, 0.399); rot (89.98, 0, 0) -> (45, 0, 0)
  - moved: Helm_Wheel_Hub_Cap: pos (0, -0.041, 0) -> (-0.148, 0.151, 0.428); rot (89.98, 0, 0) -> (45, 0, 0)
  - moved: Helm_Wheel_Spoke_0: pos (-0.092, 0, 0.092) -> (-0.24, 0.245, 0.464); rot (0, 315, 270) -> (330, 305.264, 305.264)
  - moved: Helm_Wheel_Spoke_1: pos (-0.092, 0, -0.092) -> (-0.24, 0.115, 0.333); rot (0, 225, 270) -> (30, 234.736, 305.264)
  - moved: Helm_Wheel_Spoke_2: pos (0.092, 0, -0.092) -> (-0.055, 0.115, 0.333); rot (0, 135, 90) -> (30, 125.264, 54.736)
  - moved: Helm_Wheel_Spoke_3: pos (0.092, 0, 0.092) -> (-0.055, 0.245, 0.464); rot (0, 45, 90) -> (330, 54.736, 54.736)
  - moved: Keyboard_Assembly: pos (0.055, -0.314, 0.052) -> (-0.188, -0.314, 0.072)
  - moved: Listening_Steel_Desk_Worktop: pos (0, 0, 0.743) -> (0, -0.102, 0.743); scale (1, 1, 1) -> (1, 1.318, 1)
  - moved: Listening_Signal_Meter_Bezel_Rim: pos (0, 0, 0) -> (0.049, 0, 0)
  - moved: Listening_Signal_Meter_Ivory_Dial: pos (0, -0.015, 0) -> (0.049, -0.015, 0)
  - moved: Listening_Signal_Meter_Needle: pos (0, 0, 0) -> (0.041, 0, 0.026)
  - moved: Listening_Signal_Meter_Printed_Divisions: pos (0, 0, 0) -> (0.049, 0, 0)
  - moved: Listening_Signal_Meter_Scale_Legend: pos (0, -0.023, -0.041) -> (0.049, -0.023, -0.041)
  - moved: Listening_Signal_Meter_Spindle: pos (0, -0.029, 0) -> (0.049, -0.029, 0)
  - added: Helm_Rudder_Bezel_Rim (1) under Helm_Rudder pos (0.959, 0, -0.004) rot (89.98, 0, 0) scale (1, 1, 1)
  - added: Helm_Rudder_Ivory_Dial (1) under Helm_Rudder pos (0.959, -0.015, -0.004) rot (89.98, 0, 0) scale (1, 1, 1)
  - added: Helm_Rudder_Needle under Helm_Rudder pos (0.959, -0.025, -0.005) rot (0, 352, 0) scale (1, 1, 1)
  - added: Helm_Rudder_Printed_Divisions (1) under Helm_Rudder pos (0.959, 0, -0.004) rot (0, 0, 0) scale (1, 1, 1)
  - added: Helm_Rudder_Scale_Legend (1) under Helm_Rudder pos (0.959, -0.023, -0.059) rot (89.98, 0, 0) scale (1, 1, 1)
  - added: Helm_Rudder_Spindle (1) under Helm_Rudder pos (0.959, -0.029, -0.004) rot (89.98, 0, 0) scale (1, 1, 1)
  - removed (38): Helm_Depth_Lever_Bearing, Helm_Door_1_Bolt_00, Helm_Door_1_Bolt_01, Helm_Door_1_Bolt_10, Helm_Door_1_Bolt_11, Helm_Door_Pull_1, Helm_Lower_Service_Door_1, Helm_Depth_Lever_Grip, Helm_Depth_Lever_Link, Intercept_Arcade_Trigger_Plunger, Intercept_Arcade_Trigger_Socket, Intercept_Guard_Axle, Intercept_Ready_Status_Lens, Intercept_Ready_Status_Mount, Intercept_Repair_Button_0_Plunger, Intercept_Repair_Button_0_Socket, Intercept_Repair_Button_1_Plunger, Intercept_Repair_Button_1_Socket, Intercept_Repair_Key_0, Intercept_Repair_Key_1, Intercept_Repair_Legend, Intercept_Station_Legend, Helm_Fault_Reset_Selector_Escutcheon, Helm_Fault_Reset_Selector_Grip, Helm_Fault_Reset_Selector_Index, Route_Label, Route_Marker_01_Lens, Route_Marker_01_Mount, Route_Number_04, Intercept_Guard_Edge_Pull, Intercept_Guard_Folding_Lid, Helm_Wheel_Spinner, Listening_Handle_BaseA_0, Listening_Handle_BaseA_1, Listening_Handle_BaseB_0, Listening_Handle_BaseB_1, Listening_Handle_Grip_0, Listening_Handle_Grip_1
- Physics: no collider or Rigidbody change. Prefab, FBX, ProjectSettings and packages unchanged. Unsaved Editor changes to `ProjectSettings/QualitySettings.asset`, `Assets/Settings/PC_Renderer.asset` and `M_Env_MarineSnow.mat` were left unsaved.
- Checks: the saved scene re-read in a preview scene has 38 removed and 6 added objects, 850 mesh renderers; helm and station views rendered; console 0 errors. Not tested: Play Mode.
- Status: committed (Save helm and listening station scene edits)
- Notes / risks: moved needles and wheel parts no longer sit on their pivots (see CURRENT_STATE). `origin/multiplayer-fps` and `origin/underwater-environment` also change `SampleScene`; merge with Unity Smart Merge.

### 2026-11-28 03:45 (UTC+3) — SefaSelim (Claude Code) — branch v0.5-merge — Merge mby-rebuild again (helm and listening station scene edits)
- Asked: pull `mby-rebuild` again and push.
- Merged `origin/mby-rebuild` 8e5f10d (Mahmut: helm and listening station edits in `SampleScene`, docs).
- `Assets/Scenes/SampleScene.unity`: UnityYAMLMerge, 0 conflicts; object check against base/ours/theirs: 56 objects, 25 new from mby-rebuild, 13 new from ours, none changed on both sides, none deleted, 0 dangling local references. Editor: 9 roots, 0 missing scripts, 0 missing prefabs, water fog and sky kept; 0 console errors.
- `WORKLOG.md`: both new entries kept. MAIN_GDD.md and CURRENT_STATE.md merged automatically.
- Not checked: Play Mode / two-player run.
- Status: committed (Merge mby-rebuild helm and listening station edits)

### 2026-11-28 04:45 (UTC+3) — SefaSelim (Claude Code) — branch v0.6-submariner-character — Codex's unfinished Submariner character brought into the project (not wired)
- Asked: find the character Codex left unfinished, open a new branch, copy Codex's work into the project without touching Codex's own work, and try running it.
- Found: Codex (session 2026-11-28 04:09, task "replace the character and animations, keep the network code") stopped at 04:14 on its usage limit. Its work folder `C:\Users\Selim\AppData\Local\Temp\up_crew_1128` held build scripts (base, rig, cloth, gear, head, build, adapt_setup, make_character_atlas, mcp_client .py), `CrewVerify.cs`, `stage.ps1`, `Character_01.png` and `Character_Surface.png`; no .blend or .fbx had ever been produced.
- Copied unchanged into `Assets/Characters/Submariner/Source~/codex_up_crew_1128/` (byte-identical to the originals; the original folder's 14 files have the same SHA-256 before and after, nothing was added there).
- Added `Assets/Characters/Submariner/Source~/run_codex_build.py`: runs Codex's scripts in order (base, rig, cloth, gear, head, build) with Blender 5.3 in background mode, without editing them: (1) input/output paths in base.py swapped in memory to the copy folder and `Assets/Characters/Submariner`; (2) a scene/collection context override, since the scripts were written for an interactive Blender where `bpy.context.collection` exists; (3) a runtime fix for one bug in Codex's code: `gear.py` `block()` passes a single weight dict per part (boot sole cleats) while `base.py` `surface()` expects one per vertex and asserted ("Left boot sole cleat"); a single dict is now expanded to every vertex.
- Output: `Assets/Characters/Submariner/Character_01.fbx` (1 skinned mesh, 125 source parts, 19,310 verts / 36,046 tris, 22 bones, 1.86 m), `Animations/Sailor@Idle.fbx` (3.80 s), `Animations/Sailor@Walking.fbx` (0.73 s), `Character_01.png`, `Character_Surface.png`, `Source~/Submariner.blend` (editable, pieces kept in collections). Unity imported them with default import settings (Generic, not Humanoid yet).
- Not done: Codex's `adapt_setup.py` (Humanoid import, Player prefab/arms rewiring) was not run, so the game still uses Turan's `Assets/Characters/Sailor`; `CrewVerify.cs` (two-player check) is unfinished; no scene or prefab changed. File names (`Character_01`, `Sailor@…`) kept as Codex wrote them, so they repeat Turan's names in a different folder.
- Not committed: `Assets/Scenes/SampleScene.unity` local change (two redundant `m_IsActive: 1` overrides on the submarine's `Cabin_Lights` and `Outside_Water`, made in the Editor; no visible effect).
- Status: committed (Add Codex's Submariner character build, not wired)

### 2026-11-28 04:48 (UTC+3) — SefaSelim (Claude Code) — branch v0.6-submariner-character — Submariner wired into the Player
- Asked: wire Codex's character into the player.
- `Assets/Scripts/Editor/UnderPressureSetup.cs`: patched with Codex's `adapt_setup.py` (run unchanged through the new `Assets/Characters/Submariner/Source~/apply_codex_setup_patch.py`, which only points it at this file); result is identical to Codex's patched Stage copy except `Folder` "Assets/Characters/Sailor" → "Assets/Characters/Submariner". Codex's changes: Humanoid avatar from a straightened (T) copy of the A-pose bind, clips copy that avatar, URP Lit material with the surface map, arms bone names for the new rig, controller/arms assets updated in place, body turned 180° if the toes point backward.
- Ran setup steps 1–4 only (ImportCharacter, BakeArmsMesh, BuildController, BuildPlayerPrefab); step 5 (WireScene) not run, the scene already points at `Player.prefab`.
- Bug found and fixed (in `run_codex_build.py`, Codex's files unchanged): the Idle/Walk FBXs were exported armature-only, so Unity collapsed the root (`Sailor@Idle > Hips`, -90° X) while the model is `Character_01 > CrewRig > Hips`; with the copied avatar the Humanoid root went to y ≈ -336 m. Both clips are now re-exported with the skin selected (same hierarchy); RootT.y at frame 0 = 0.959 m.
- New/changed assets: `Assets/Characters/Submariner/Sailor.mat`, `Sailor.controller`, `Sailor_Arms.asset` (new); `Character_01.fbx`, `Animations/Sailor@Idle.fbx`, `Sailor@Walking.fbx`, their `.meta` (Humanoid import), PNG `.meta` (bilinear, mipmaps, uncompressed; surface map linear), `Source~/Submariner.blend` (rebuilt). `Assets/Prefabs/Player.prefab` › Body: model → Submariner `Character_01` (scale 0.9907), Animator controller → Submariner `Sailor.controller`, avatar → Submariner; `Body/ArmsFP` mesh → Submariner `Sailor_Arms`; `CameraPivot` eye 1.62 m. No colliders, Rigidbodies or network components changed. Turan's `Assets/Characters/Sailor` unchanged.
- Checks: compile 0 errors; avatar valid + human; idle/walk sampled on a Player instance in the Editor (feet 0.001–0.005 m); cabin captures. Not checked: Play Mode, two players, first-person arms view.
- Not committed: `Assets/Scenes/SampleScene.unity` redundant `m_IsActive` overrides (local Editor change, not mine).
- Status: committed (Wire the Submariner character into the Player)

### 2026-11-28 05:25 (UTC+3) — SefaSelim (Claude Code) — branch v0.7-fp-arms-sprint — Separate first-person arms, always on screen with sway; sprint
- Asked: cut the arms out in Blender and add them separately (they looked odd), keep them always on screen with a light sway while walking, add running by speeding up the same animation.
- Added: `Assets/Characters/Submariner/Source~/build_view_arms.py` → `Assets/Characters/Submariner/Submariner_ViewArms.fbx` (forearm + glove geometry from Codex's character, vertices with LowerArm+Hand weight ≥ 0.5, placed with two rigid transforms in eye space: wrist at eye + (±0.16 side, 0.42 forward, -0.20 down), forearm rising from below/outside the frame; 1,790 verts / 3,380 tris; exported with `bake_space_transform=True` so Unity gets +Z forward, +Y up, identity node). Import: no animation, no materials, file scale. `Assets/Scripts/Player/ViewArmsSway.cs` (new).
- Changed: `Assets/Scripts/Player/PlayerMotor.cs` (+ `runSpeed` 4, `IsRunning`, reads `Player/Sprint`; network code unchanged), `Assets/Scripts/Player/PlayerAvatar.cs` (comments only), `Assets/Scripts/Editor/UnderPressureSetup.cs` (+ `RunSpeed` 4, `ViewArmsPath`; blend tree third child Walking@4 m/s timeScale 2; `BuildPlayerPrefab` builds `CameraPivot/ViewArms` › `Submariner_ViewArms` (MeshRenderer, Sailor.mat, shadows off, disabled until local) + `ViewArmsSway`, sets `PlayerAvatar.armsRenderer` to it, no longer creates `Body/ArmsFP`).
- Rebuilt: `Assets/Characters/Submariner/Sailor.controller` (run child), `Assets/Prefabs/Player.prefab` (› PlayerMotor runSpeed 0 → 4; › CameraPivot › ViewArms (new) › Submariner_ViewArms (new, MeshRenderer) + ViewArmsSway; › Body › ArmsFP removed; PlayerAvatar.armsRenderer → ViewArms renderer). No collider, Rigidbody or network component changed.
- Iterations: first exports landed behind the camera / lying down (FBX axis conversion on the node); fixed by baking the axis conversion into the mesh. Layout moved from end-on forearms to wrists placed on screen.
- Checks: compile 0 errors; first-person captures at three cabin spots. Not checked: Play Mode feel, two players.
- Not committed (user's own Editor/Build Profile changes): `Assets/Scenes/SampleScene.unity`, `Assets/Settings/DefaultVolumeProfile.asset`, `Assets/Settings/PC_RPAsset.asset`, `Assets/Settings/UniversalRenderPipelineGlobalSettings.asset`, `ProjectSettings/GraphicsSettings.asset`, `Assets/Settings/Build Profiles/`.
- Status: committed (Add first-person view arms with sway and sprint)

### 2026-11-28 06:07 (UTC+3) — SefaSelim (Claude Code) — branch v0.8-helm-drive — Helm drive, no first-person limbs, marker crosshair, 1.3 km canyon
- Asked: remove all first-person limbs; big felt-tip crosshair (plain round); helm: constant 3 m/s forward, E + mouse to steer left/right; extend the map forward; the pilot sees only hands on the wheel, the other player sees the full body with the hands at the same grips; keep sprint.
- Removed: `Assets/Scripts/Player/ViewArmsSway.cs`, `Assets/Characters/Submariner/Submariner_ViewArms.fbx`, `Source~/build_view_arms.py`.
- Added: `Assets/Scripts/Submarine/SubmarineDrive.cs`, `HelmWheel.cs`, `SubmarineDriveSettings.cs`; `Assets/Settings/Gameplay/SubmarineDriveSettings.asset` (defaults); `Assets/Scripts/Player/PlayerInteractor.cs`, `PlayerHelmIK.cs`; `Assets/Scripts/UI/CrosshairHUD.cs`; `Assets/UI/Source~/make_crosshair.py` → `Assets/Resources/UI/T_Crosshair_Marker.png` (import: Default, alpha is transparency, mipmaps, clamp, uncompressed); `Assets/Characters/Submariner/Source~/build_helm_hands.py` → `Submariner_HelmHands.fbx` (Hand_L/Hand_R, 394 verts each, fingers curled around a 21 mm rim tube, origin on the tube; import: no animation, no materials, file scale); `Assets/Environment/Underwater/Editor/UnderwaterWorldBuilder.Corridor.cs`.
- Changed: `PlayerMotor.cs` (seated mode), `PlayerAvatar.cs` (arms removed, creates CrosshairHUD for the local player, ignores seat snaps in remote speed), `UnderPressureSetup.cs` (no ViewArms; adds PlayerInteractor and PlayerHelmIK), `FishSchool.cs` (local-space simulation, culling), `FishCruisers.cs` / `JellyfishField.cs` / `SeaLifeUtil.cs` (distance culling), `Sky_Env_Underwater.shader` (global `_UP_WorldYaw`), `UnderwaterWorldBuilder.cs` (partial class; corridor call; no static flags; start layout: `T_Turn` removed, `Sh_Slab` y 4.75 → 11.5, `Sh_Lip` y 3.6 → 10.3).
- Rebuilt: `Env_UnderwaterWorld.prefab` + `Env_UnderwaterWorld_Meshes.asset` (5.6 → 20.8 MB) + `Env_Underwater_VolFx.asset` + `Env_SubExterior.prefab` (builder output); `Assets/Prefabs/Player.prefab` (› CameraPivot › ViewArms removed; › Player + PlayerInteractor; › Body + PlayerHelmIK (motor = PlayerMotor)). No collider or Rigidbody changes.
- Scene `Assets/Scenes/SampleScene.unity`: + root `SubmarineDrive` (NetworkIdentity sceneId 2858747476; SubmarineDrive settings = SubmarineDriveSettings.asset, worldRoot = Env_UnderwaterWorld; HelmWheel drive, handsModel = Submariner_HelmHands, handsMaterial = Sailor.mat); the `Env_UnderwaterWorld` instance re-placed by the builder. ProjectSettings/packages: none.
- Checks: compile 0 errors; route clearance 0 rocks within 5 m; Play Mode host: 3 m/s, wheel 90° → 6.667°/s; hands on the rim and remote-body IK (wrist error 0.000 m) captured. Not checked: two peers, late join, mouse feel, a full run.
- Not committed (user's own Editor/Build Profile changes): `SampleScene.unity` `m_IsActive` overrides on Cabin_Lights / Outside_Water (left in the working tree), `Assets/Settings/DefaultVolumeProfile.asset`, `PC_RPAsset.asset`, `UniversalRenderPipelineGlobalSettings.asset`, `ProjectSettings/GraphicsSettings.asset`, `Assets/Settings/Build Profiles/`.
- Status: committed (Add helm drive, marker crosshair, hands on the wheel and 1.3 km canyon)

### 2026-11-28 06:15 (UTC+3) — SefaSelim (Claude Code) — branch v0.8-helm-drive — Helm wheel: left-click drag, no hands, no seat
- Asked: drop the hands on the wheel and the E/seat helm; no body parts visible at all; the wheel is grabbed anywhere with the left mouse button and dragged, turning toward the mouse.
- Removed: `Assets/Scripts/Player/PlayerHelmIK.cs`, `Assets/Characters/Submariner/Submariner_HelmHands.fbx`, `Source~/build_helm_hands.py`.
- Changed: `PlayerInteractor.cs` (rewritten: hover prompt, LMB grab, pointer drag, swept-angle steering, release with final angle), `HelmWheel.cs` (grips/hands/stand point removed; `TryPlanePoint`, `Radial`; rotation sign fixed so positive wheel = clockwise), `SubmarineDrive.cs` (host null sender → local player; `CmdTakeHelm` range check; `CmdLeaveHelm(float finalWheel)`), `SubmarineDriveSettings.cs` (− wheelPerPixel, seatedPitch, standBehindWheel; + grabReach 1.25, minGrabRadius 0.03, pointerSensitivity 1, releaseDistance 3), `PlayerMotor.cs` (seat mode → `LookLocked` / `LookDelta`), `CrosshairHUD.cs` (+ `SetCrosshairOffset`), `PlayerAvatar.cs` (comments), `UnderPressureSetup.cs` (no PlayerHelmIK).
- Rebuilt/saved: `Assets/Prefabs/Player.prefab` (› Body › PlayerHelmIK removed), `Assets/Settings/Gameplay/SubmarineDriveSettings.asset` (fields above), `Assets/Scenes/SampleScene.unity` › SubmarineDrive › HelmWheel (gripAngle, fingerWrap, handsModel, wristOffset, handsMaterial removed). No collider, Rigidbody or ProjectSettings change.
- Checks: compile 0 errors; Play Mode host drag through the code path: +60.0° / -60.0° as expected, grabbed point 0.0° off the pointer, final angle reaches the server. Not checked: real mouse (Editor unfocused), two peers.
- Not committed (user's own changes): `SampleScene.unity` `m_IsActive` overrides on Cabin_Lights / Outside_Water, `Assets/Settings/DefaultVolumeProfile.asset`, `PC_RPAsset.asset`, `UniversalRenderPipelineGlobalSettings.asset`, `ProjectSettings/GraphicsSettings.asset`, `Assets/Settings/Build Profiles/`.
- Status: committed (Steer the helm wheel by left-click drag; drop helm hands and seat)

### 2026-11-28 06:23 (UTC+3) — SefaSelim (Claude Code) — branch v0.8-helm-drive — Helm drag: crosshair stays centred, view turns
- Asked: the crosshair stays fixed in the centre; while turning the wheel the view turns too.
- Changed: `PlayerInteractor.cs` (drag uses the camera's centre ray; no pointer, no view lock), `PlayerMotor.cs` (− `LookLocked`, `LookDelta`), `CrosshairHUD.cs` (− `SetCrosshairOffset`), `SubmarineDriveSettings.cs` (− `pointerSensitivity`); `Assets/Settings/Gameplay/SubmarineDriveSettings.asset` › pointerSensitivity removed. No scene, prefab, collider or ProjectSettings change.
- Checks: compile 0 errors; Play Mode host drag by turning the view: +60.0° / -60.0°, grabbed point 0.0° off the crosshair, final angle on the server. Not checked: real mouse, two peers.
- Status: committed (Keep the crosshair centred while dragging the helm wheel)

### 2026-11-28 06:32 (UTC+3) — SefaSelim (Claude Code) — branch v0.8-helm-drive — Hand icon instead of the helm prompt text
- Asked: a hand icon instead of "Sol tık basılı tut", same logic; then push everything.
- Added: `Assets/UI/Source~/make_hand_icon.py` → `Assets/Resources/UI/T_Icon_Hand.png` (import: Default, alpha is transparency, mipmaps, clamp, uncompressed).
- Changed: `CrosshairHUD.cs` (+ HandIcon RawImage, `SetHandIcon`, `handSize` 64, `handBusyAlpha` 0.35), `PlayerInteractor.cs` (hand icon instead of the prompt texts). No scene, prefab, collider or ProjectSettings change.
- Checks: compile 0 errors; Play Mode HUD capture with the hand under the crosshair on the rim; drag still +60.0° / -60.0°. Not checked: real mouse, two peers.
- Not committed (user's own changes): `SampleScene.unity` `m_IsActive` overrides on Cabin_Lights / Outside_Water, `Assets/Settings/DefaultVolumeProfile.asset`, `PC_RPAsset.asset`, `UniversalRenderPipelineGlobalSettings.asset`, `ProjectSettings/GraphicsSettings.asset`, `Assets/Settings/Build Profiles/`.
- Status: committed (Show a hand icon on the helm wheel instead of prompt text); pushed with branch v0.8-helm-drive

### 2026-11-28 06:35 (UTC+3) — SefaSelim (Claude Code) — branch v0.8-helm-drive — Hand icon redrawn as an outlined grabbing fist
- Asked: the open-hand icon was not liked; make it like the reference image (thick outline, closed fist).
- Changed: `Assets/UI/Source~/make_hand_icon.py` (rewritten: one thick off-white marker outline, four knuckles, thumb on the left, round palm; same ink/halo recipe) → `Assets/Resources/UI/T_Icon_Hand.png` regenerated (same file and import settings). No code, scene, prefab or ProjectSettings change.
- Checks: preview and Play Mode HUD capture with the crosshair on the rim.
- Status: committed (Redraw the helm hand icon as an outlined grabbing fist); pushed with branch v0.8-helm-drive

### 2026-11-28 06:38 (UTC+3) — SefaSelim (Claude Code) — branch v0.8-helm-drive — Hand icon replaces the crosshair dot, filled white
- Asked: the dot disappears and the hand icon comes in its place; fill the hand white inside.
- Changed: `Assets/UI/Source~/make_hand_icon.py` (dark outline, white flood-filled inside, soft shadow) → `Assets/Resources/UI/T_Icon_Hand.png`; `CrosshairHUD.cs` (hand centred in the dot's place, dot hidden while the hand shows); `PlayerInteractor.cs` (hand stays while dragging). No scene, prefab or ProjectSettings change.
- Checks: compile 0 errors; Play Mode HUD capture on the rim. Not checked: real mouse, two peers.
- Status: committed (Put the hand icon in place of the crosshair dot, filled white); pushed with branch v0.8-helm-drive

### 2026-11-28 06:40 (UTC+3) — SefaSelim (Claude Code) — branch v0.8-helm-drive — Hand icon without outline, crosshair look
- Asked: remove the hand icon's outer outline; its outside should look like the crosshair.
- Changed: `Assets/UI/Source~/make_hand_icon.py` (solid silhouette in the crosshair's ink recipe: off-white, fibres, edge pooling, bleed, soft dark halo; thin dark lines only for the finger gaps and thumb) → `Assets/Resources/UI/T_Icon_Hand.png`. No code, scene, prefab or ProjectSettings change.
- Checks: preview next to the crosshair; Play Mode HUD capture on the rim.
- Status: committed (Draw the helm hand icon in the crosshair's look, no outline); pushed with branch v0.8-helm-drive

### 2026-11-28 06:43 (UTC+3) — SefaSelim (Claude Code) — branch v0.8-helm-drive — Outside particles kept out of the cabin
- Asked: the water particles show up inside the submarine once it moves; fix it.
- Cause: the streamed particle systems simulate on the moving environment root, so particles pass through the static cabin.
- Changed: `Assets/Scripts/Submarine/SubmarineDrive.cs` (+ `submarineName`, `cabinCollidersName`, `cabinKillMargin`; runtime trigger `Cabin_ParticleKill` (BoxCollider, isTrigger, layer Ignore Raycast) under `UnderPressure_Submarine`, sized from `Interior_Collision`; Trigger module enter/inside = Kill on Marine_Snow_Motes, Marine_Snow_Fine, Bubbles_BowPort, Bubbles_BowStarboard, Bubbles_Aft at runtime). No saved scene, prefab or ProjectSettings change (all runtime).
- Checks: compile 0 errors; Play Mode: 57 particles inside the cabin with triggers off vs 0 with them on.
- Status: committed (Kill outside particles that drift into the cabin); pushed with branch v0.8-helm-drive

### 2026-11-28 07:04 (UTC+3) — SefaSelim (Claude Code) — branch v0.8-helm-drive — Sway and banking, speed and nose levers, live helm gauges
- Asked: gentle side-to-side roll while moving, lean into turns, gauges beside the wheel jitter and follow their values, two levers right of the wheel (speed, nose up/down). Decisions: notched speed lever Stop/Slow/Half/Full; the far-left RUL dial shows speed.
- Added: `Assets/Scripts/Submarine/IHelmControl.cs`, `HelmLever.cs`, `HelmGauges.cs`; `Assets/Models/Helm/Source~/build_helm_levers.py` → `Assets/Models/Helm/Helm_Levers.fbx` (import: no animation, no materials, file scale).
- Changed: `SubmarineDrive.cs` (depth/speed/nose/notch/nose target SyncVars, three holders, `CmdGrab`/`CmdSetControl`/`CmdRelease` instead of `CmdTakeHelm`/`CmdSteer`/`CmdLeaveHelm`, bank and sway, full inverse pose), `SubmarineDriveSettings.cs` (− forwardSpeed; + speedNotches, startNotch, speedChangeRate, referenceSpeed, maxNoseAngle, noseChangeRate, minDepth, maxDepth, maxBank, bankResponse, swayRoll, swayPitch, swayAtRest, cameraLean, leverGrabRadius, leverDragGain) and its asset, `HelmWheel.cs` (implements IHelmControl; drag math moved in), `PlayerInteractor.cs` (any control), `PlayerAvatar.cs` (camera lean).
- Scene `Assets/Scenes/SampleScene.unity`: + root `Helm_Levers` (Helm_Levers.fbx instance; Lever_SKOR at (0.80, 1.014, 4.068) and Lever_DIFF at (1.08, 1.014, 4.068), rotation 310° X; renderers: UP_iron / UP_rubber / UP_paper / UP_ink; + HelmLever Speed / Nose); `SubmarineDrive` › SubmarineDrive speedLever, noseLever (new) › + HelmGauges (4 gauges, KURS 360° compass). No collider, Rigidbody or ProjectSettings change; the submarine prefab is untouched.
- Checks: see CURRENT_STATE 2026-11-28 "Sway, banking…" (all through the code path in Play Mode host). Not checked: real mouse, two peers.
- Not committed (user's own changes): `SampleScene.unity` `m_IsActive` overrides on Cabin_Lights / Outside_Water, `Assets/Settings/DefaultVolumeProfile.asset`, `PC_RPAsset.asset`, `UniversalRenderPipelineGlobalSettings.asset`, `ProjectSettings/GraphicsSettings.asset`, `Assets/Settings/Build Profiles/`.
- Status: committed (Add sway and banking, speed and nose levers, live helm gauges); pushed with branch v0.8-helm-drive

### 2026-11-28 07:53 (UTC+3) — SefaSelim (Claude Code) — branch v0.8-helm-drive — Nose travel, hull collision, impact sound and shake
- Asked: the nose lever had no visible effect, the sub should go where its nose points; rocks and objects should block it (colliders); a muffled impact sound and screen shake for all players on a hit.
- Cause of "no effect": depth limits -8…+3 m (top reached in seconds) and the camera hid 60 % of the pitch.
- Added: `Assets/Scripts/Submarine/SubmarineCollision.cs`, `HullImpactFeel.cs`; `Assets/Audio/Submarine/SFX_Hull_Impact.wav` (+ `Source~/make_hull_impact.py`; import: Decompress On Load, Force To Mono).
- Changed: `SubmarineDrive.cs` (travel along the nose, collision resolve, `RpcHullImpact`, impactFeel/collisionSkipGroups fields, turning while against rock), `SubmarineDriveSettings.cs` (+ cameraPitchLean, hullMargin, impactMinSpeed, impactCooldown, impactRearm; minDepth -8 → -40, maxDepth 3 → 15) and its asset (minDepth -8 → -40, maxDepth 3 → 15), `PlayerAvatar.cs` (pitch lean from cameraPitchLean, impact shake).
- Scene `SampleScene.unity` › SubmarineDrive: + AudioSource (play on awake off, 2D), + HullImpactFeel (clip SFX_Hull_Impact); SubmarineDrive › impactFeel (new), collisionSkipGroups (new: Life, Env_Underwater_Volume). Physics: no collider added to the game scene; at runtime a separate local physics scene gets 918 MeshColliders plus the hull capsule/box. No Rigidbody, ProjectSettings or prefab change.
- Checks: see CURRENT_STATE 2026-11-28 "Nose travel, hull collision…". Not checked: listening in game, two peers.
- Not committed (user's own changes): SampleScene `m_IsActive` overrides, DefaultVolumeProfile, PC_RPAsset, UniversalRenderPipelineGlobalSettings, GraphicsSettings, Build Profiles.
- Status: committed; pushed with branch v0.8-helm-drive

### 2026-11-28 08:31 (UTC+3) — SefaSelim (Claude Code) — branch v0.8-helm-drive — Canyon bounds, hull never inside rock, recoil
- Asked: limit how far up and down the sub can go; it must not leave the walls; on hits it went into the walls — make sure it never can; a hard hit should knock it back a little (no reverse gear, so it cannot get stuck).
- Causes: the hull capsule left the bow's upper plates and window corners outside it; concave rock meshes let the bow slip through fins and hook into nooks; the wall rows have gaps and the start's rear was open.
- Added: `Assets/Environment/Scripts/CanyonRoute.cs` (centreline moved from the Editor builder), `Assets/Scripts/Submarine/CanyonLane.cs`.
- Changed: `UnderwaterWorldBuilder.Corridor.cs` (uses CanyonRoute; same output, not rebuilt), `SubmarineCollision.cs` (box hull, convex chunks, tolerance), `SubmarineDrive.cs` (`Step`, recoil, solver rules, lane, `collisionFloorGroups`), `SubmarineDriveSettings.cs` (hullMargin 0.1 → 0.15, impactRearm 0.5 → 1.5, + recoilMinSpeed, recoilBase, recoilPerSpeed, recoilDamping, wedgeBackSpeed; minDepth -40 → -8, maxDepth 15 → 5) and its asset (minDepth -40 → -8, maxDepth 15 → 5).
- Physics: game scene unchanged; the separate runtime physics scene now holds 37,754 convex chunk colliders + the seabed meshes + 19 hull boxes. No scene, prefab or ProjectSettings change (SampleScene only carries the user's own overrides, not committed).
- Checks: see CURRENT_STATE 2026-11-28 "Canyon bounds…". Not checked: real mouse, two peers.
- Status: committed; pushed with branch v0.8-helm-drive

### 2026-11-28 10:11 (UTC+3) — SefaSelim (Claude Code) — branch v0.8-helm-drive — Canyon maze with station and hidden minimap; scraping and side-hit fixes
- Asked: shake/sound should keep going while grinding along a wall; head-on sometimes barely knocks back; a side hit should throw the sub to the other side. Make the map a braided maze like the user's drawing (many connected routes, clearings joined by several paths, exactly one right place with a station; no rescue logic yet) and a minimap system in the world that is shown nowhere.
- Helpers: level-designer agent (network plan), mirror-netcode (scrape SyncVar), unity-vfx-game-feel (scrape shake), unity-cli.
- Added: `Assets/Environment/Scripts/CanyonMapData.cs`, `Assets/Environment/Underwater/Editor/UnderwaterWorldBuilder.Network.cs`, `Assets/Scripts/Submarine/CanyonMinimap.cs`, `Assets/Environment/Underwater/World/Env_CanyonMap.asset`, materials `M_Env_StationHull`, `M_Env_StationDark`, `M_Env_StationLight`.
- Removed: `Assets/Environment/Scripts/CanyonRoute.cs`, `UnderwaterWorldBuilder.Corridor.cs`.
- Changed: `UnderwaterWorldBuilder.cs` (calls BuildNetwork), `CanyonLane.cs` (map-based), `SubmarineDrive.cs` (scrape SyncVar, recoil by speed into rock and hull speed, yaw kick, keeps along-rock speed, contact memory 1 s, canyonMap field, SimPosition3), `HullImpactFeel.cs` (scraping bumps), `SubmarineDriveSettings.cs` (recoilMinSpeed 0.5 → 1, recoilBase 0.6 → 0.8, recoilPerSpeed 0.35 → 0.6, + recoilYaw 14). Rebuilt `Env_UnderwaterWorld.prefab` and `Env_UnderwaterWorld_Meshes.asset` (Tools/Under Pressure/Build Underwater World); the start section is unchanged; `Env_Underwater_VolFx.asset` rebuild was identical and reverted.
- Scene `SampleScene.unity` › SubmarineDrive: SubmarineDrive › canyonMap (none → Env_CanyonMap), collisionFloorGroups (serialized: Seabed); + CanyonMinimap (map, drive). No collider/Rigidbody/ProjectSettings change in the game scene (runtime collision scene only).
- Checks: see CURRENT_STATE 2026-11-28 "Canyon maze…". The Editor hung "compiling" for ~1 h before; the user restarted it.
- Not committed (user's own changes): SampleScene `m_IsActive` overrides, DefaultVolumeProfile, PC_RPAsset, UniversalRenderPipelineGlobalSettings, GraphicsSettings, Build Profiles.
- Status: committed; pushed with branch v0.8-helm-drive

### 2026-11-28 10:17 (UTC+3) — SefaSelim (Claude Code) — branch v0.8-helm-drive — Fix: submarine stopped where the start section meets the maze
- Asked: at the start the submarine got stuck as if something were in front.
- Cause: `CanyonMapData.SignedDistance` skipped every other passage once the point was inside the first one (its quick box test compared a box distance of 0 against a negative distance), so the end of the start passage (z ≈ 101) acted as a wall for the lane.
- Fixed: the quick test now uses a true lower bound (box distance outside the grown box, −half inside). `Assets/Environment/Scripts/CanyonMapData.cs` only; no scene, prefab or settings change.
- Checks (Play Mode host, 60 fps replay from the real start (0, 0)): straight ahead at Half/Full now runs on into the maze (stops only at the rock between the two branches at J1); the four autopilot routes from the start all reach their ends (correct route 231 s), max overlap 0.000 m, 0 bound violations.
- Status: committed; pushed with branch v0.8-helm-drive

### 2026-11-28 10:29 (UTC+3) — SefaSelim (Claude Code) — branch v0.8-helm-drive — Soft distant rocks, wider passages
- Asked: rocks appear with hard edges at first sight — render them earlier and softer; make the space between the rocks a bit wider, same map.
- Cause: far rocks faded into one flat fog colour, darker than the sky gradient behind them, so they showed as dark hard-edged silhouettes.
- Added: `Assets/Environment/Scripts/UnderwaterFog.cs` (on the world prefab root).
- Changed: `Lit_Env_Underwater.shader` (WaterFog: eased linear fog toward the sky colour per view direction), `UnderwaterWorldBuilder.cs` (FogEnd 70 → 85, FarClip 90 → 110, adds UnderwaterFog), `UnderwaterWorldBuilder.Network.cs` (PassageWiden 2.5, ClearingWiden 2, URP light data on station lights); rebuilt `Env_UnderwaterWorld.prefab`, `Env_UnderwaterWorld_Meshes.asset`, `Env_CanyonMap.asset` (VolFx profile rebuild identical, reverted).
- Scene `SampleScene.unity`: RenderSettings › m_LinearFogEnd (70 → 85); Main Camera › Camera › far clip plane (90 → 110); SubmarineDrive › SubmarineDrive heading/position/wheel/speedNotch reset to defaults (a test had written 8 / (0,30) / 25 / 3 in edit mode, never committed). No collider/Rigidbody/ProjectSettings change.
- Checks: see CURRENT_STATE "Soft distant rocks, wider passages".
- Not committed (user's own changes): SampleScene `m_IsActive` overrides, DefaultVolumeProfile, PC_RPAsset, UniversalRenderPipelineGlobalSettings, GraphicsSettings, Build Profiles.
- Status: committed; pushed with branch v0.8-helm-drive
