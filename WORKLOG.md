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
### 2026-11-28 04:32 (UTC+3) — Turan (Claude Code, gameplay-programmer subagent) — branch v0.5-merge — EditMode tests for the radio logic
- **Asked (user):** NUnit EditMode tests for the pure radio/sonar logic in `Assets/Scripts/Radio/Logic/` (no changes to the logic files).
- Added `Assets/Tests/EditMode/UnderPressure.Radio.Tests.asmdef` (Editor only, references `UnderPressure.Radio.Logic` + test runner, `nunit.framework.dll`, `UNITY_INCLUDE_TESTS`).
- Added `Assets/Tests/EditMode/MorseCodeTests.cs`, `RadioTargetTests.cs`, `WordRotationTests.cs`, `RadioModuleTests.cs` (namespace `UnderPressure.Radio.Tests`): Morse patterns, SOLARK timeline (18 marks, LoopUnits 76 with default timing), letter/symbol gaps, MarkAt wrap and gaps, invalid words; frequency text, exact matching, seeded random targets; word rotation rules and filtering; RadioModule transitions, typing, timer only while open, rotation, knob clamping.
- Scenes, prefabs, physics, ProjectSettings and packages: none.
- Checks: compiled and run outside Unity (scratchpad .NET 9 project, NUnit 3.14, same logic + test sources): 72/72 PASS. NOT run in the Unity Test Runner yet (main session runs it via the Unity CLI). `.meta` files for the new folder/files are created by Unity on import.
- Status: committed (Add radio Morse sonar code module)

### 2026-11-28 05:38 (UTC+3) — Turan (Claude Code) — branch v0.5-merge — Radio, Morse and sonar code module
- **Asked (user):** left knob = whole part 0–100, right knob = part after the dot 0–200 (e.g. 98.176 KUZEY from Screen_Sonar_Code); after the direction button, Morse scrolls right to left on Screen_Radio_Display with matching sound and clear letter gaps; the player decodes SOLARK and types it on the sonar; later words random from five 5-letter words; timer only while the sonar is open, every 4 minutes; chalk Morse table on Lining_Bay_05/06; crosshair + typing mode; polished game feel; rerun only the tests a fix can affect.
- Helpers: `gameplay-programmer` agent (EditMode tests); skills `unity-editor-mcp` (the Unity CLI was used: the MCP relay is not connected in this session), `mirror-netcode`, `unity-vfx-game-feel`, `project-docs-update`.
- Code added: `Assets/Scripts/Radio/` (Logic/* with asmdef `UnderPressure.Radio.Logic`, RadioSonarConfig, RadioSonarStation, RadioSonarPresenter, RadioAudio, StationControl, StationInteractor, RadioStationParts), `Assets/Scripts/Editor/RadioSonarSetup.cs`. Code changed: `Assets/Scripts/Player/PlayerMotor.cs` (station flags `walkLocked`, `lookLocked`, `escapeOwnedByStation`, `escapeConsumedFrame`; Esc does not free the cursor while a station owns it). Logic fixes from the test agent's review: `RadioModule.Rotate` re-draws against the old target; `RadioTarget.Random` picks the new direction uniformly from the other three.
- Assets added: `Assets/Settings/Gameplay/RadioSonarConfig.asset` (letter gap 12, word gap 24, strip 72 units, dirButtonVolume 0.95); `Assets/TextMesh Pro/` (TMP Essential Resources imported from the ugui package); `Assets/Fonts/VT323/` (VT323-Regular.ttf + OFL.txt, downloaded from github.com/google/fonts with the user's OK, `VT323 SDF.asset`) and `Assets/Fonts/PTMono/` (PTM55FT.ttf + OFL.txt, same source, `PT Mono SDF.asset`); `Assets/Textures/Radio/Chalk_Noise.png`, `Chalk_PTMono.mat`.
- `Assets/Scenes/SampleScene.unity` (through the setup menu, saved):
  - added root `RadioSonarStation` at (−1.334, 1.215, 1.880): NetworkIdentity, RadioSonarStation (config = RadioSonarConfig), AudioSource (playOnAwake off), RadioAudio, RadioSonarPresenter (font = LiberationSans SDF);
  - added root `Radio_Dial_Right_Labels` with 7 TextMeshPro children (`Dial_Right_0/40/80/120/160/200`, `Dial_Right_Caption` "0 – 200");
  - added root `Morse_Chalk_Chart` with `Chalk_Bay_05` (A–M) and `Chalk_Bay_06` (N–Z) TextMeshPro on the port wall (x −2.054);
  - UnderPressure_Submarine instance › `Radio_Knob_Right_Number_100…200` and `Radio_Knob_Right_Label` › GameObject active 1 → 0.
- `Assets/Prefabs/Player.prefab` › root › added StationInteractor.
- Physics: no Rigidbody; no saved collider. At runtime trigger BoxColliders are added to the knob, direction, key and input-screen parts (not saved). `ListeningStation` BoxCollider unchanged.
- ProjectSettings (not intended; written when the setup saved assets, the Editor already held these values): `ProjectSettings.asset` › preloadedAssets: InputSystem_Actions removed → []; `VersionControlSettings.asset` › m_Mode: Visible Meta Files → Unity Version Control. Packages: none.
- Checks: Unity EditMode `UnderPressure.Radio.Tests` 72/72 PASS (Test Runner through the CLI). Compile 0 errors. Play Mode (host only, CLI script calls): Locked → Signal (lamp, Morse strip, 18 marks / 76 units for SOLARK) → wrong code rejected → SOLARK accepted → Unlocked (timer counting) → forced change → Locked with a new target and word (KUTUP, DALGA); crosshair hover PASS on knob, key, Enter, direction and input screen; the server rejects input from 5.9 m (range check). Found and fixed during the run: knob value not re-sent after a rejected send; TMP `<alpha>` tag drawn as text in the input field; dial labels too small and dim; missing ▶ glyph. Screenshots in `Temp/radio_*.png` (not committed).
- User feedback round (same session): open-sonar countdown and bar replaced by an open padlock icon + "U.S. NAVY / SILENT SONAR SYSTEM"; Morse letter gap 4 → 12 units, word gap 10 → 24; screen font LiberationSans → VT323, chalk and dial labels → PT Mono; new direction-button clack (snap + 105 Hz thock + latch) at its own volume 0.95 (was 0.5). Re-checked in Play Mode by screenshots (locked screen, Morse strip, padlock, chalk chart); console 0 warnings. Logic unchanged, so the EditMode tests were not re-run.
- Second feedback round: screens restyled as an old monochrome screen (config colours phosphor/phosphorDim/screenBackground/errorTint changed to dark ink on grey-green; new `highlight`, `lampColor`, `textBleed`; TMP underlay "bleed" material; scanline 0.35 → 0.10, vignette tinted; dashed divider lines; "A>" prompt); chalk chart font PT Mono → Caveat Brush (`Assets/Fonts/CaveatBrush/` CaveatBrush-Regular.ttf + OFL.txt from github.com/google/fonts at the user's request, `Caveat Brush SDF.asset`, material `Assets/Textures/Radio/Chalk_CaveatBrush.mat`; the intermediate `Chalk_PTMono.mat` and `Chalk_LiberationSans.mat` were deleted again); open padlock made symmetric and centred between the dividers.
- Fixes found while verifying: the CRT sweep turned about local Z (tilting out of the screen) → local Y; a knob turn was lost when a frame hitch outlasted the 0.6 s prediction window → a pending flag sends it anyway; RadioAudio refreshed its Morse marks only when the mark count changed → keyed on the timeline object.
- Audio evidence (Play Mode, `AudioListener.GetOutputData`): Morse mark RMS ≈ 0.15, gap ≈ 0.007, locked static ≈ 0.04; direction-button clip 160 ms, peak 1.0, volume 0.95.
- Scene check against HEAD: 56 → 103 objects, 0 removed; only the 7 active-flag overrides and the scene roots list changed on existing objects (the 139 "removed" diff lines are reordering).
- Third feedback round: screen palette dark green background (0.04, 0.17, 0.08) with pale green ink (phosphor 0.62/0.93/0.62, dim 0.32/0.58/0.36, highlight 0.88/1/0.86, error 1/0.42/0.32) in `RadioSonarConfig.cs` and the config asset; chalk chart without the "MORS" title and the "kısa / uzun" legend; padlock redrawn as a 20×23 pixel bitmap drawn as LCD dots (point filter), sized 0.34 of the screen height and centred between the dividers. Found while checking: the dial labels and chalk chart drew nothing after a reload (dynamic atlas texture empty, glyph table full) → the presenter re-renders those fonts at start and the setup saves the atlases.
- Fourth round (user decision): the real keyboard no longer types the code — typing mode, `onTextInput`, the input-screen control and the Enter/Backspace/Esc keyboard handling were removed from `StationInteractor`; only clicks on the in-game keys type. `PlayerMotor`: `walkLocked`, `escapeOwnedByStation`, `escapeConsumedFrame` and the Esc exception removed again (only `lookLocked` stays, for knob dragging); `StationControlKind.InputScreen` removed. Checked in Play Mode with queued Input System events: text "WASDwasd" → typed text stays empty; a mouse button down/up while aiming at the in-game S key → typed "S"; console 0 warnings.
- ProjectSettings: the two files above are not ours to commit; leave the decision to the user.
- Not tested: second player / late join / disconnect, sound by ear, real mouse and keyboard devices (driven by script calls and reflection), the full 4-minute timer.
- Status: committed (Add radio Morse sonar code module) on branch v0.7-radio-morse; ProjectSettings changes left uncommitted

### 2026-11-28 04:31 (UTC+3) — Mahmut Berk Yaman (Claude Code) — branch v0.5-merge — Fuse box model on the aft wall (20 push buttons)
- Asked: a 4 × 5 white-button fuse box on the aft wall beside the hatch.
- Done then: 104 `Fuse_*` objects added to the submarine `.blend` and FBX; docs updated.
- Status: discarded — the user asked to delete it and gave a new design; `.blend` and FBX restored from git (cf844af). Nothing of it remains; see the next entry.

### 2026-11-28 05:06 (UTC+3) — Mahmut Berk Yaman (Claude Code) — branch v0.5-merge — Fuse panel with door, note, lamps and 20 fuses
- Asked: delete the earlier fuse box; build a distribution panel like the reference photo with a sideways door and sticky note (Yeşil = Z, Mavi = S, Turuncu = A, Mor = F), five white lamps, 20 fuses Z/S/A/F × 1–5, faint light for the power cut; models only, with notes for the programmers.
- Changed (Blender 5.3, background; source `.blend`): new group `Station_Fuse_Box` under `Submarine_Assembly`, 169 objects (147 renderers, 7,634 tris), existing `UP_*` materials only. No existing object changed.
- Unity: `UnderPressure_Submarine.fbx` overwritten and reimported (`.meta` unchanged). `UnderPressure_Submarine.prefab` › added under the model: `Station_Fuse_Box/Fuse_Box_Light` (Light none → point, colour 1/0.82/0.58, intensity 0.30, range 1.6, no shadows) and `Station_Fuse_Box/Fuse_Door_Pivot/Fuse_Door_Light` (same, intensity 0.10, range 0.9). `SampleScene.unity` not saved or edited; materials, ProjectSettings, packages unchanged; no collider or Rigidbody.
- **Programmer note:** superseded; names for the fuse panel are in `SYSTEM_MAP.md` › *Fuse panel hookup*.
- Checks: 1035 → 1204 FBX models, none removed or changed. Blender overlaps: only the case back with `Aft_Compartment_Endplate` (sunk 1 cm); door against the submarine 0 hits at 0/60/90/120/135°, against the panel only hinge parts; levers up and down touch neither door nor guards. Unity: 997 renderers in the scene instance, 0 non-project materials, 0 dangling overrides, 38 removed / 6 added intact. Preview scenes: door open and closed, cabin spots off, ambient black; note and 20 labels readable; lit-scene views with and without the new lights compared, no light artefacts. Not tested: Play Mode, two players, build.
- Status: superseded before commit (rebuilt; see the weathered-rebuild entry below)
- Notes / risks: the lights are on in normal lighting too (warm patch above the panel, faint glow with the door closed). `Fuse_Box_Light` has no fixture and sits about 45 cm in front of the wall at y 1.92, near head height of a player using the panel, so it may leave a warm hot spot on a player's head (not tested with a player). Dark-readability preview repeated with the saved prefab lights (0.30 / 0.10): pass. The open Editor still holds unsaved `SampleScene` changes not made by this task (`OrderCard_*`) and the unsaved `QualitySettings.asset`.

### 2026-11-28 05:42 (UTC+3) — Mahmut Berk Yaman (Claude Code) — branch v0.5-merge — Helm wire cabinet; see-through fuse door, taped note, smaller switches
- Asked: a recessed cabinet in the helm console with a status lamp behind the wheel, four state LEDs, four cables, four shape sockets, the cover lying on the floor and a symbol note (Among Us style, models only, notes for the programmers); then the fuse door slightly see-through with a sticker so the note looks hung; then the fuse switches a little smaller.
- Changed (Blender 5.3, background; source `.blend`): new `Helm_Wire_Cabinet`, `Helm_Status_Light`, `Wire_Cover_Pivot`, `Wire_Cover_Closed_Pose` under `Station_Helm` (113 objects, 97 renderers, 3,242 tris). Existing objects changed: `Helm_Angled_Console` (7.5 cm recess x ±0.49, height 0.155–0.775 cut into the front face); `Fuse_Door_Panel` material `UP_dark` → `UP_smoked_glass`; all 20 `Fuse_Switch_<code>` body, guard, screw, lever and pivot scaled to 0.82 about the base of each switch (object scales stay 1); added `Fuse_Door_Note_Tape`.
- Unity: FBX overwritten and reimported; `UnderPressure_Submarine.fbx.meta` gains nine material remaps; new materials `Assets/Models/Gemi/Materials/UP_led_red`, `_green`, `_blue`, `_yellow` (URP Lit, `_EMISSION` on, emission black), `UP_wire_orange`, `_purple`, `_white`, `UP_smoked_glass` (transparent, alpha 0.55), `UP_tape` (transparent, 0.80). No change to the prefab in this task, `SampleScene.unity` not saved or edited, ProjectSettings and packages unchanged, no collider or Rigidbody.
- **Programmer note:** superseded; the cables were rebuilt as segment chains. Use `SYSTEM_MAP.md` › *Helm wire puzzle hookup* and the entry below.
- Checks: FBX 1204 → 1318 models, none removed; changed only the 100 fuse switch parts, the door panel and the console mesh. Console mesh 0 non-manifold edges. Blender overlaps: only mounted parts (frame, plate, post on the console, note on the right door) and parts that `SampleScene` moved or removed (`Helm_Wheel_Column`, `Helm_Depth_Lever_Bearing`). Switches up and down touch no guard, plate, case or door. Unity: 1095 renderers, 0 non-project materials, 0 dangling overrides, 38 removed / 6 added intact. Preview copies of the scene instance: three cables connected by the documented code and seen on their sockets in the `w_red_use` render, closed cover covers x ±0.51, y 0.13–0.80, fuse door see-through and open views rendered. Not tested: Play Mode, two players, build.
- Status: superseded before commit (rebuilt; see the weathered-rebuild entry below)
- Notes / risks: while this task ran the user moved `Wire_Cover` and `Wire_Cover_Handle` in the open scene (children of `Wire_Cover_Pivot`, local x −0.912, y 0.157; `Wire_Cover_Screws` not moved), unsaved, as are the earlier `OrderCard_*` moves and `QualitySettings.asset`; none saved or reverted here. Measured with the eye at height 1.6 looking at the cabinet: from 0.4–0.5 m in front of the console (z 3.54 and 3.45; the closest a player can stand is about 3.54) the wheel hides all four LEDs and the top (orange) cable; at about 0.7 m (z 3.25) the LEDs are partly hidden; from about 0.9 m (z 3.0) everything is visible. Not changed. Of the solution table only the red row's white → triangle and black → pentagon come from the user; orange and purple, the order and the other three rows are placeholders to confirm. The prefab still holds the middle service door that `SampleScene` removes.

### 2026-11-28 06:11 (UTC+3) — Mahmut Berk Yaman (Claude Code) — branch v0.5-merge — Weathered rebuild of the fuse panel and wire cabinet; physics-ready cables
- Asked: cables more 3D, physics based (no passing through, over and under; programmers write the physics, remodel the parts for it, deeper and more realistic); both new stations were too bright and toy-like: redesign them in the ship's 1980s, old and rusty low-poly look.
- Changed (Blender 5.3, background): `.blend` and FBX rebuilt from the committed (cf844af) model, so they replace the two superseded entries above. `Station_Fuse_Box` (153 renderers, same names, pivots, label layout; switches at 0.82; added rivets, two leads with fittings, tape). `Helm_Wire_Cabinet` + status lamp + cover (238 renderers): recess now 23 cm (x ±0.49, height 0.155–0.775) cut into `Helm_Angled_Console` (the only existing object changed), header with LEDs, glands, keyed sockets, four cables of 28 segments each settled by a script so they cross without touching, plugs, service lamp, junction box, caged status lamp, weathered card and cover.
- Unity: FBX reimported; `.meta` gains 15 material remaps. New `Materials/UP_rustpaint`, `UP_rust`, `UP_bakelite`, `UP_oldpaper`, `UP_note_white`, `UP_led_red/green/blue/yellow`, `UP_wire_orange/white/black/purple`, `UP_smoked_glass`, `UP_tape`; new `Textures/UP_rustpaint`, `UP_rust`, `UP_bakelite`, `UP_oldpaper`, `UP_grime` (.png, generated, import settings copied from `UP_sage`). Existing materials and textures unchanged. `UnderPressure_Submarine.prefab` › added `Station_Helm/Helm_Wire_Cabinet/Wire_Cabinet_Light` (Light none → point, colour 1/0.80/0.54, intensity 0.08, range 0.9, no shadows); the two fuse lights from before stay. `SampleScene.unity` not saved or edited; ProjectSettings and packages unchanged; no collider or Rigidbody.
- **Programmer note (yazılımcı için)** — tam tablo ve kod `SYSTEM_MAP.md` içinde (*Helm wire puzzle hookup*, *Fuse panel hookup*).
  - Kablo: `Wire_Cable_<renk>/Wire_<renk>_Seg_00…27` (düz kardeşler), parça boyu 0.03429, yarıçap 0.012, parça yerel −X yönünde uzar; eklem i’den parça i’nin konumu ve `FromToRotation(Vector3.left, yön)`. Fiş `Wire_Plug_<renk>_Pivot` son eklemde; yuva `Wire_Socket_<şekil>_Pivot`, takma yönü `socket.up`, fiş konumu `socket.position - socket.up * 0.065`.
  - Fizik: Verlet halat, parça-parça çarpışma (en az 0.024), dolap sınırları x −0.43…0.30, yükseklik 0.171…0.64, derinlik z 3.955…4.15 (yalnız serbest eklemler: takılı fişin ucu z 3.92’ye gelir, bu yüzden fişler takılıyken kapak kapatılamaz; kapak çakışması yalnız boştaki duruşta denendi). Boşta kalan boy tabanda durur, çekildikçe uzar.
  - Durum lambası `Helm_Status_Lens`, LED’ler `Wire_Led_<renk>`: renderer başına `material`, `_EMISSION`.
  - Sigorta: adlar ve açılar aynı (`Fuse_Door_Pivot` −135°, `Fuse_Switch_<kod>_Pivot` −64°, `Fuse_Lamp_1…5`).
  - Kapak kapalı: `Wire_Cover_Pivot` = `Wire_Cover_Closed_Pose`, çocukların `localPosition` sıfır. Collider ve kod yok.
- Checks: FBX against the committed model 1035 → 1464, none removed, only `Helm_Angled_Console` changed (0 non-manifold edges). Cables: nearest axes of different cables and of one cable 0.0248 m (diameter 0.024), no cross-colour mesh overlap, no cable in another colour’s gland or plug, 5 over/under crossings, all segments 0.0343 m. Fuse door 0 overlaps with the submarine at 0–135°; switches up and down clear; closed cover clear of the cabinet. Unity: 1240 renderers, 0 non-project materials, 0 dangling overrides. Preview copies of the scene instance: two cables posed with the documented code reach their sockets and cross without touching (nearest joints 0.0855 m); power cut with black ambient: fuse note and labels readable, cabinet readable by its light, the card beside it dark. Not tested: Play Mode, cable physics, two players, build.
- Status: committed (Add fuse panel and helm wire cabinet models)
- Notes / risks: the user's scene edits made during the work were saved afterwards (next entry). The wheel hides the upper cabinet from the closest standing spot. The prefab still holds the middle service door that `SampleScene` removes. Textures and models are stored with Git LFS.

### 2026-11-28 06:20 (UTC+3) — Mahmut Berk Yaman (manual) + Claude Code (save, log, commit, push) — branch v0.5-merge — User's micro edits in SampleScene
- Asked: save the small edits the user made, include them and push.
- Changed: `Assets/Scenes/SampleScene.unity` only, overrides on the `UnderPressure_Submarine` instance (local values, prefab/old -> new; Unity local axes on the new parts: X = world −X, Y = world +Z, Z = up):
  - `OrderCard_SteelFrame`, `_Header`, `_Clip`, `_Paper`, `_LineOne`, `_LineTwo`: pos x 0.68 -> 0.326
  - `Wire_Cover`, `Wire_Cover_Handle`: pos (0, 0, 0) -> (-0.912, 0.157, 0)
  - `Wire_Cabinet_Frame`: pos y 0 -> -0.0024
  - `Wire_Cabinet_Header`: pos (0, 0, 0) -> (0.00273, -0.00026, -0.00456); scale (1, 1, 1) -> (1.018, 1.018, 1.018)
  - `Wire_Socket_Panel`: pos y 0 -> -0.0712; scale y 1 -> 2.1122
  - `Wire_Cabinet_Lamp_Housing`, `Wire_Cabinet_Lamp_Lens`: pos z 0 -> 0.1175
  - removed (new): `Helm_Door_2_Bolt_01`, `OrderCard_Rivet.001`
- Unity: scene saved with `EditorSceneManager.SaveScene`; no other object in the scene file changed. No collider, Rigidbody or ProjectSettings change; `M_Env_MarineSnow.mat` showed as dirty and saved without a file change.
- Checks: scene file compared document by document with the last commit (only that prefab instance differs); scene clean after saving; helm and fuse views rendered. Seen, not changed: `Wire_Cover_Screws` was not moved with the cover, so its eight screws now sit alone about 2 cm above the deck at the old spot, and the moved cover reaches about 0.14 m under the console kick plinth. Not tested: Play Mode.
- Status: committed (Add fuse panel and helm wire cabinet models)

### 2026-11-28 06:30 (UTC+3) — Turan (Claude Code) — branch v0.7-radio-morse — Merge v0.5-merge (fuse panel and helm wire cabinet)
- **Asked (user):** merge the latest push of `v0.5-merge` into this branch without losing anything from either side.
- Merged `origin/v0.5-merge` cf85a34 (Mahmut Berk Yaman: fuse panel and helm wire cabinet models, 15 materials, 5 textures, FBX/.blend, `UnderPressure_Submarine.prefab` lights, scene overrides, docs) into `v0.7-radio-morse` 2d1aaa9.
- `Assets/Scenes/SampleScene.unity`: UnityYAMLMerge, 0 conflicts. Object check against base/ours/theirs: 103 objects, 47 new from ours, 0 deleted; one object changed on both sides (the UnderPressure_Submarine prefab instance): base 160 property overrides + ours 7 (right dial labels hidden) + theirs 31 (wire cabinet, cover, header positions and scales) = 198 in the merge, 0 conflicting properties, removed/added object lists merged.
- Docs: MAIN_GDD *Son güncelleme* → 06:11 (the later); *Değişiklik geçmişi* lines of both sides kept in time order; PROJECT_CONTEXT, CURRENT_STATE, SYSTEM_MAP, WORKLOG: both sides kept (ours, then theirs). Line check: no line added by either side was lost (only the older Son güncelleme line).
- Everything else (FBX, .blend, prefab, materials, textures) came only from v0.5-merge and merged automatically.
- Checks in the Editor after reimport: compile 0 errors; SampleScene 12 roots, 1290 mesh renderers, 0 missing scripts; all radio parts found in the new FBX; RadioSonarStation, chalk chart, dial labels present and the old dial meshes still hidden; Station_Fuse_Box and Helm_Wire_Cabinet present. Play Mode (host): Locked → Signal → Unlocked, console 0 warnings. EditMode tests not re-run (logic untouched by the merge).
- ProjectSettings drift stashed before the merge (`git stash` "pre-merge editor drift"), not committed.
- Status: committed (Merge v0.5-merge into v0.7-radio-morse)

### 2026-11-28 07:10 (UTC+3) — Turan (Claude Code) — branch v0.7-radio-morse — Power-cut event, working fuse panel, mandatory-event gap
- **Asked (user):** no module fault: the power cut is an event that leaves no electricity inside the ship. The player finds the right fuse to bring it back. No time limit. A wrong fuse resets the lamps to a new puzzle, and the player hears the mistake because the power crackles back for a moment and goes again. The 5 lamps light at random positions. The door is opened first, then the fuse is pulled with a left click through the crosshair (as on the radio/sonar). Polished game feel. About every 4 min (chosen: ± 30 s). Only the lights go out. Electrical hum and a camera kick chosen as extras. New general rule: after a mandatory event starts, no other one may start for at least 1 minute (the sonar code change counts). The red emergency ambience comes later.
- Helpers: `gameplay-programmer` agent (pure logic and EditMode tests); `unity-specialist` agent (code review); skills `unity-editor-mcp` (the Unity CLI was used, no MCP relay in this session), `mirror-netcode`, `unity-vfx-game-feel`, `code-review`, `project-docs-update`.
- **Code added:**
  - `Assets/Scripts/Events/` (Logic/MandatoryEventGate + asmdef `UnderPressure.Events.Logic`, MandatoryEventDirector, MandatoryEventDevKeys);
  - `Assets/Scripts/Power/` (Logic/FuseCode, FusePuzzle, OutageSchedule + asmdef `UnderPressure.Power.Logic`; PowerFuseConfig, PowerFuseStation, PowerFusePresenter, ShipPower, PowerAudio, FuseControl);
  - `Assets/Scripts/Interaction/` (IAimTarget, AimTriggerBox);
  - `Assets/Scripts/Player/ViewKick.cs`, `Assets/Scripts/Editor/PowerFuseSetup.cs`;
  - tests `Assets/Tests/EditMode/Power/` (asmdef `UnderPressure.Power.Tests`).
- **Code changed:**
  - `RadioModule.Tick(dt, mayRotate = true)` + `MakeRotationDue()`;
  - `RadioSonarStation`: the code change asks `MandatoryEventDirector`; `ServerForceRotate` records it; new `ServerMakeRotationDue`;
  - `StationControl.BuildTrigger` → `AimTriggerBox.Fit` (same box);
  - `StationInteractor`: `IAimTarget` fallback after the radio controls (same crosshair, label and click);
  - `PlayerAvatar.LateUpdate`: camera rotation × `ViewKick.Evaluate`;
  - `RadioModuleTests`: 6 tests.
- **Assets added:**
  - `Assets/Settings/Gameplay/PowerFuseConfig.asset`;
  - `Assets/Models/Gemi/Materials/UP_lamp_green.mat`, `UP_lamp_blue.mat`, `UP_lamp_orange.mat`, `UP_lamp_purple.mat`: copies of `UP_white`, URP Lit, `_EMISSION` on, Realtime emissive. Emission: green (0.35, 2.6, 0.45), blue (0.3, 0.85, 3.0), orange (3.0, 1.15, 0.12), purple (2.1, 0.35, 2.9). Existing materials unchanged.
- **`Assets/Scenes/SampleScene.unity`** (through the setup menu, saved):
  - added root `PowerFuseStation` at (1.340, 1.550, −4.348): NetworkIdentity, PowerFuseStation (config), AudioSource (playOnAwake off), ShipPower (config), PowerAudio (config, power), PowerFusePresenter (shipPower, powerAudio);
  - added root `MandatoryEventDirector`: MandatoryEventDirector (minGapSeconds 60), MandatoryEventDevKeys.
  - No existing object changed; the rest of the scene diff is Unity reordering.
- **Physics:** no Rigidbody and no saved collider. At runtime, trigger BoxColliders are added to `Fuse_Door_Pivot` (1.094 × 0.049 × 0.854) and the 20 `Fuse_Switch_<code>_Body` (0.078 × 0.063 × 0.106, enclosing the body, the guard and the lever). Runtime only: cabin lights' intensity and enabled flag, the `UP_lamp` fixtures' emission through MaterialPropertyBlock, `RenderSettings` Trilight colours, and the lamp renderers' material. All of these are restored on destroy.
- Prefabs, ProjectSettings and packages: not changed by this task.
- **Seen in `git status`, not from this task** (Editor drift, left uncommitted for the user to decide):
  - `Player.prefab` NetworkIdentity `_assetId` 0 → 554829900;
  - `Caveat Brush SDF.asset` and `PT Mono SDF.asset` dynamic atlas data;
  - `ProjectSettings.asset`, `VersionControlSettings.asset` (as before);
  - `.vscode/`, `under-pressure.slnx`.
- **Checks:**
  - EditMode 123/123 in the Unity Test Runner (CLI); compile 0 errors, 0 warnings.
  - Play Mode host via `unity command script eval` and game-view captures (`Temp/fuse_01…10_*.png`, not committed):
    - outage → lamps match the code (S2: 2 blue, F3: 3 purple, S3: lamps 1-3-5);
    - door opens;
    - wrong fuse at 0.1× time: lever down, lamps dark, lights sputtering (spot 0.58), the new pattern only after;
    - a lockout flip is ignored (puzzle 3 → 4 → 4);
    - correct fuse: lights back to 12 / 3.5 and ambient 0.28, S3 latched, next cut 231 s;
    - the latched lever released at the next cut;
    - gate: radio change at 126.1, power made due waited 60.0 s, cut at 186.1;
    - aim 105/105 from 5 spots with the door open; with it closed, the fuses are behind the door;
    - radio regression OK (knob 50→53, North, S typed, aim on 4 control kinds);
    - audio RMS: hum 0.015, outage 0.004, sputter 0.10;
    - console 0 warnings or errors.
- **Found and fixed during the run:**
  - the light search started from the FBX child that has the same name as the scene instance (no cabin lights found) → search from the scene root;
  - the ambient alpha was scaled;
  - `UP_lamp_blue` had lost its `_EMISSION` keyword in memory after creation → re-enabled, reimported, flags set to Realtime emissive in the setup.
- **Code review** (`code-review` skill + `unity-specialist` agent): no blocking defects; fixed after checking each finding against the code:
  - `ShipPower` and `PowerFusePresenter` now restore lights, ambient and lamps in `OnDisable`, and the presenter re-snaps. Mirror deactivates scene objects on disconnect or stop, so a session ending during an outage left the cabin dark. Checked in Play Mode: the station was deactivated mid-outage (light back to 12, ambient 0.28, lamps off), reactivated (snaps to the live outage), and the correct fuse still works;
  - the door hook is ignored before the first snap (it played a stray door sound on spawn);
  - `PowerFuseStation.ServerAccepts` refuses a remote connection that has no player object (only the local connection passes);
  - `ViewKick` statics reset at Play Mode start (domain reload is off);
  - `ShipPower` keeps each light's original enabled flag;
  - the fuse label is cached, and the lamp property block is dropped once the glow settles (0.8 s).
  - Left as is: the radio's `ServerAccepts` has the same no-player bypass (older code, low impact); the director logs a single waiting id (only matters once a third event exists).
- **Not tested:** two players (KCP/Steam), late join in practice, a Windows build (lamp emission variant), the sound by ear.
- Status: uncommitted

### 2026-11-28 09:40 (UTC+3) — Turan (Claude Code) — branch v0.7-radio-morse — Chalk Morse chart and dial labels fell to the floor after a reload
- **Asked (user):** the Morse code that was on the wall is gone.
- Cause: `RadioSonarSetup` put each TextMeshPro directly on a new object under a plain Transform parent. That RectTransform saves x and y only as its anchored position, which was (0, 0), so once the Editor reloaded the scene from disk (after the crash at 09:26 that left `Assets/_Recovery/0.unity`) `Chalk_Bay_05/06` sat at x 0, y 0 (mid-floor) and the six `Dial_Right_*` labels and the caption left the knob. The committed scene (2d1aaa9 and later) already held the zeros; the earlier power-cut task did not touch these objects.
- Changed: `Assets/Scripts/Editor/RadioSonarSetup.cs`: new `MakeWorldText`, a plain holder object carries the position and the TextMeshPro is a child `<name>_Text` at local zero; used by `MakeDialText` and `MakeChalk`.
- `Assets/Scenes/SampleScene.unity` (setup menu rerun, saved): `Morse_Chalk_Chart › Chalk_Bay_05`, `Chalk_Bay_06` and `Radio_Dial_Right_Labels › Dial_Right_0/40/80/120/160/200`, `Dial_Right_Caption` rebuilt as holder (Transform) + `_Text` child (TextMeshPro, same text, font, size and material). Positions after reopening the scene from disk: chalk (−2.054, 1.260, 2.960) and (−2.054, 1.260, 3.720) (were (0, 0, z)); dial labels at x −1.346 on the knob. No collider, Rigidbody, prefab or ProjectSettings change.
- Checks: compile 0 errors; scene reopened from disk with positions correct; Play Mode picture of the port wall shows the full A–M and N–Z chart (`Temp/chalk_fixed.png`, not committed).
- Not changed: `Assets/_Recovery/` (the Editor's crash backup) is left for the user to keep or delete.
- Status: uncommitted

### 2026-11-28 09:42 (UTC+3) — Turan (Claude Code) — branch v0.7-radio-morse — Radio and sonar die with the power and come back with it
- **Asked (user):** when the power is cut, the sonar and radio go off; when it returns, they come back.
- Changed:
  - `RadioSonarStation.cs`: `power` field (`PowerFuseStation`) and `Powered`; server `ServerTrackPower` (pause, shift unlockedAt, restart signalStart); `ServerAccepts` and `TurnKnob` refuse input without power; `TryGetMorse` false without power.
  - `RadioSonarPresenter.cs`: CRT power-off / warm-up per screen (`UpdatePower`, `ApplyScreenPower`); lamp, lock pop and contact display off without power.
  - `RadioAudio.cs`: static and Morse silent without power (`UpdateSignal(..., powered)`); new cues PowerOff, PowerOn.
  - `StationInteractor.cs`: dead controls without power, hint "elektrik yok".
  - `PowerFuseSetup.cs`: `LinkRadio`.
- `Assets/Scenes/SampleScene.unity` (setup rerun, saved): `RadioSonarStation › RadioSonarStation › power` None → `PowerFuseStation`. The setup also re-saved the four lamp materials and the station and director objects with the same values. No collider, Rigidbody, prefab or ProjectSettings change.
- Checks: compile 0 errors; EditMode 123/123; Play Mode host: screens off (alpha 0) in the outage; S, knob and direction input in the dark ignored; screens back and typing works after restore; Morse restarts (signalStart 120.2 → 130.5); console 0 warnings or errors. Pictures `Temp/radio_p1…p5_*.png` (not committed).
- Not tested: two players, the open-timer pause over a real outage, the sounds by ear.
- GDD: Sigorta kutusu and Radyo ve sonar updated; the "only the lights" decision replaced by the user's new one.
- Status: uncommitted

### 2026-11-28 09:50 (UTC+3) — Turan (Claude Code) — branch v0.7-radio-morse — Outage dims the sea light and darkens the chalk chart and dial numbers
- **Asked (user):** darken the chalk Morse chart and dial labels in the outage (not too dark, but the lack of light must show), and turn down the strong light from the sea while the power is cut. The user tests the darkness themself.
- Changed:
  - `Assets/Scripts/Power/ShipPower.cs`: "dim" group (sea lights and reflector emission to a floor, TextMeshPro colours under the text roots), restored on disable or destroy; lights searched scene-wide.
  - `PowerFuseConfig.cs`: new `outageSeaLight` 0.4 and `outageTextLevel` 0.3 (the asset takes the defaults).
- Runtime only (restored afterwards): light intensities of `Bow_Water_Skylight` (4 → 1.6 in the outage), `Searchlight_Port/Starboard` (22 → 8.8), `Bow_Wide_Fill` (4 → 1.6); `Light_Reflector`/`.001` emission via property block; chalk and dial text colours. Scene, prefabs, ProjectSettings, colliders and Rigidbodies: no change.
- Checks: compile 0 errors. Not checked in Play Mode: the user asked to test the darkness themself (one attempt ran before the host started and gave two "server not active" warnings from the test call, not from the code).
- Status: uncommitted

### 2026-11-28 10:02 (UTC+3) — Turan (Claude Code) — branch v0.7-radio-morse — Handwritten notes in Caveat Brush; darker wire cabinet and card colours
- **Asked (user):** the font used on the notes (fuse door note and the others) must be Caveat Brush like the chalk chart (which was already right); the wire cabinet and its instruction card, including the card's four colours, were far too bright: darker colours fitting a Soviet atmosphere.
- Helpers: `unity-editor-mcp` skill (no Unity MCP tools in this session: Editor work NOT ASSESSED), `art-director` agent (palette), `project-docs-update` rules for paperwork.
- Changed:
  - New `Assets/Scripts/Editor/HandwrittenNotesSetup.cs`: menu *Under Pressure/Setup/Handwritten Notes (Caveat Brush)*, idempotent; hides 7 FBX text meshes and adds `Hand_<mesh>` holders with a Caveat Brush TextMeshPro child under the same parent; saves the font asset and the scene. Texts read from the Blender source (`Fuse_Door_Note_Text` body; the other meshes rendered from the FBX).
  - Materials (`Assets/Models/Gemi/Materials`, `_BaseColor` and `_Color`, old → new): `UP_led_red` 0.55/0.09/0.07 → 0.42/0.08/0.06; `UP_led_green` 0.12/0.42/0.19 → 0.10/0.32/0.14; `UP_led_blue` 0.11/0.25/0.55 → 0.09/0.19/0.40; `UP_led_yellow` 0.78/0.60/0.08 → 0.58/0.44/0.07; `UP_wire_orange` 0.78/0.38/0.08 → 0.58/0.27/0.06; `UP_wire_white` 0.88/0.84/0.72 → 0.62/0.58/0.48; `UP_wire_black` 0.13/0.12/0.11 → 0.06/0.06/0.05; `UP_wire_purple` 0.47/0.21/0.52 → 0.34/0.15/0.38; `UP_note_white` 1/0.985/0.94 → 0.70/0.67/0.58; `UP_oldpaper` 1/1/1 → 0.60/0.54/0.42. These materials are used only by the wire cabinet, its card, cables and plugs, and (`UP_oldpaper`) the fuse sticky note.
  - Docs: `MAIN_GDD.md` (Sigorta kutusu, Dümen elektriği, Son güncelleme, Değişiklik geçmişi), `CURRENT_STATE.md`, `SYSTEM_MAP.md`.
- Scene / prefab / ProjectSettings: none changed by this task yet. When the user runs the menu, `SampleScene.unity` gets: `UnderPressure_Submarine` instance › `Fuse_Door_Note_Text`, `Sonar_Note_Hand`, `Wire_Note_Header`, `Wire_Note_Red/Green/Blue/Yellow_Letter` › active true → false; added `Hand_<same name>` › child `Hand_<name>_Text` › TextMeshPro (Caveat Brush SDF, colour 0.08/0.08/0.10/0.9, auto size) under `Fuse_Door_Pivot`, `Sonar_Crew_Note`, `Helm_Wire_Cabinet`. No collider or Rigidbody.
- Checks: none in Unity (no Editor link, no Blender on this machine). Caveat Brush covers the Turkish letters and • —; it has no →, so the sonar note says "DIAL -> FAN". Not checked: compile, placement and facing of the new texts, readability in the outage and under the cabinet lamp, colour separation by eye.
- Status: uncommitted

### 2026-11-28 10:20 (UTC+3) — Turan (Claude Code) — branch v0.9-power-notes — Revert accidental ProjectSettings changes
- **Asked (user):** the ProjectSettings changes pushed in 600e383 are not needed; restore them.
- Changed (restored to 0d0510f): `ProjectSettings/ProjectSettings.asset` › PlayerSettings › preloadedAssets `[]` → `[InputSystem_Actions.inputactions]`; `ProjectSettings/VersionControlSettings.asset` › m_Mode `Unity Version Control` → `Visible Meta Files` (collab setting back as before).
- Notes: the open Editor may write the same values again if it saves project settings; check `git status` before the next commit.
- Status: committed

### 2026-11-28 11:04 (UTC+3) — Turan (Claude Code) — branch v0.9-power-notes — Wire cabinet shapes become military icons
- **Asked (user):** the triangle/square/star/pentagon on the wire cabinet sockets and on the card look out of place; replace them with the dog tag, medal, star and combat boot from the reference picture, polished and fitting the game.
- Helpers: `art-director` agent (silhouettes, print and badge style), `unity-editor-mcp` skill (Editor work through the `unity` CLI), `project-docs-update` rules.
- Mapping: Triangle → dog tag (künye), Square → medal, Star → star, Pentagon → combat boot. Card colour table unchanged (colours read from the old fill meshes' materials).
- Changed:
  - New `Assets/Scripts/Editor/WireCabinetIconsSetup.cs`: menu *Under Pressure/Setup/Wire Cabinet Military Icons*, idempotent. Draws the icons from signed distance shapes into textures; card = ink plate over a misregistered (0.04, −0.03 icon units), worn cable-colour fill with paper showing through; sockets = bevelled brass rim and one brass detail over dark enamel (normal + metallic/smoothness maps). Print colours: black fill → charcoal with a paper gap, white → cool off-white, orange lifted to stay apart from purple.
  - New assets: `Assets/Models/Gemi/Textures/WireIcons/WireIcons_Card.png` (2048², 4×4), `WireIcons_Socket_Albedo/Normal/Mask.png` (2048×512), `WireCabinetIcons_Meshes.asset` (20 quads); materials `Assets/Models/Gemi/Materials/UP_wire_icons_card.mat` (URP Lit, transparent, no specular/reflections, out of depth/depth-normals/shadow passes) and `UP_wire_icons_socket.mat` (URP Lit, alpha clip 0.5, normal and metallic maps, no shadow pass).
- `Assets/Scenes/SampleScene.unity` (setup run, saved): under `UnderPressure_Submarine` instance › `Station_Helm/Helm_Wire_Cabinet`:
  - active true → false: `Wire_Note_<Red|Green|Blue|Yellow>_<Triangle|Square|Star|Pentagon>` and their `_Edge` (32), `Wire_Socket_<shape>_Shape` and `_Hole` (8);
  - added 16 `WireIcon_Note_<row>_<DogTag|Medal|Star|Boot>` (MeshFilter + MeshRenderer, `UP_wire_icons_card`, 0.054 m quad, 0.4 mm in front of the paper) and 4 `WireIcon_Socket_<icon>` (`UP_wire_icons_socket`, 0.068 m quad, 1.5 mm in front of the iron plate); shadows off, receive on.
  - No collider, Rigidbody, prefab or ProjectSettings change. Socket `_Pivot`, `_Base`, `_Plate` untouched.
- Checks: compile 0 errors; edit-mode camera renders `Temp/wireicons_wide.png`, `_card.png`, `_sockets.png`, `_outage.png` (lights ×0.1 except cabinet/fuse lamps; icons stay readable), not committed. Found and fixed: pale squares behind each card icon (URP "preserve specular" on the transparent quad) → specular and reflections off.
- Not checked: Play Mode, a real outage, Windows build, pixelation on.
- Notes: the card's columns run triangle, star, square, pentagon (dog tag, star, medal, boot) while the sockets run triangle, square, star, pentagon top to bottom; this order comes from the model and was kept. Already modified before this task and not touched: font SDF assets, `UP_lamp_green.mat`, `ProjectSettings/VersionControlSettings.asset`, `under-pressure.slnx`.
- Status: committed (Helm wire puzzle mechanic, branch v0.10-helm-wires)

### 2026-11-28 12:11 (UTC+3) — Turan (Claude Code) — branch v0.10-helm-wires — Helm wire puzzle mechanic
- **Asked (user):** make the helm wire puzzle work: first fault around the 2nd minute, the next about 6 minutes later; random LED; a wrong cable lights its badge red and the puzzle restarts 2 s later (new random LED, chosen); a second mistake is a short circuit (sparks + sound + jolt + "KISA DEVRE", chosen) that cuts the power and restarts the 4-minute power timer; the fault goes on with a new LED after the short circuit (chosen); free crosshair, no puzzle camera; a test-only way to lower the view until crouching exists.
- Helpers: `gameplay-programmer` agent (WirePuzzle/WireSolution + tests), `physics-programmer` agent (RopeSim + tests), skills `unity-vfx-game-feel` (sparks, flash, kick), `unity-editor-mcp` (the `unity` CLI drove the open Editor; no MCP relay in this session), `project-docs-update` rules.
- Changed (code):
  - New `Assets/Scripts/Wire/Logic/` (asmdef `UnderPressure.Wire.Logic`, no Unity refs): `WireSolution.cs`, `WirePuzzle.cs`, `RopeSim.cs`.
  - New `Assets/Scripts/Wire/`: `WireCabinetConfig.cs`, `WireCabinetStation.cs` (NetworkBehaviour), `WireCabinetPresenter.cs`, `WirePlugControl.cs`.
  - New `Assets/Scripts/Interaction/IAimDragTarget.cs`; new `Assets/Scripts/Editor/WireCabinetSetup.cs` (menu *Under Pressure/Setup/Wire Cabinet Station*).
  - `Assets/Scripts/Power/PowerFuseStation.cs`: new `ServerShortCircuit()` (same outage path as `ServerForceOutage`; existing behaviour unchanged).
  - `Assets/Scripts/Radio/StationInteractor.cs`: hold-and-drag for `IAimDragTarget`, `HelmStation` box looked through, static `Flash()` warning (reset at Play start, domain reload is off).
  - `Assets/Scripts/Events/MandatoryEventDevKeys.cs`: F8 force wire fault, F7 make it due, hold C lowers the local camera pivot 0.4 m (debug builds only; not a mechanic).
  - New tests `Assets/Tests/EditMode/Wire/` (asmdef `UnderPressure.Wire.Tests`): `WireSolutionTests`, `WirePuzzleTests`, `RopeSimTests`.
- Changed (assets): new `Assets/Settings/Gameplay/WireCabinetConfig.asset`; `Assets/Models/Gemi/Textures/UP_spark_dot.png` (64², soft dot); `Assets/Models/Gemi/Materials/UP_wire_spark.mat` (URP Particles/Unlit, transparent additive).
- `Assets/Scenes/SampleScene.unity` (setup run, saved): new root GameObject `WireCabinetStation` at (0, 0.465, 3.94) › NetworkIdentity (scene object), `WireCabinetStation` (config = WireCabinetConfig, power = PowerFuseStation), `WireCabinetPresenter` (powerAudio = PowerFuseStation's PowerAudio). At runtime only (not saved): trigger BoxColliders on the four `Wire_Plug_<c>_Pivot`, `WirePlugControl` on them, a spark ParticleSystem, a point light and a collision plane under `Helm_Wire_Cabinet`; material instances on `Helm_Status_Lens` and `WireIcon_Socket_*`. No Rigidbody, prefab or ProjectSettings change.
- Docs: `MAIN_GDD.md` (Dümen elektriği rules ⬜ → 🟡, timing, wrong cable, short circuit, outage; Elektrik kesintisi cross-link; open questions narrowed to time limit, steering, cover), `PROJECT_CONTEXT.md`, `CURRENT_STATE.md`, `SYSTEM_MAP.md`.
- Later in the same task: `RopeSim` got a grid broadphase (physics agent) and `Rope.BoxFreeTail` (main session): the last 6 joints of a held/plugged cable may leave the free-cable box, which ends short of the socket panel (x 0.39, z 3.92) and stretched the last segment to 11 cm. The presenter also pins the joint behind the plug so the cable leaves it straight, and the drag clamp now reaches the sockets. Config `iterations` 12 → 8 (asset too): 1.6 ms per step for the four cables in the Editor (2.5 ms at 12), only while the cables move (the simulation sleeps 3 s after the last change). Short-circuit light 7 → 3.5.
- Checks: compile 0 errors; EditMode `UnderPressure.Wire.Tests` all pass in Unity (37 puzzle/solution + 10 rope). Play Mode host through server hooks: forced fault (Yellow LED, `Temp/wire_fault_yellow.png`); wrong cable → 2 s → new LED; second wrong → short circuit, `power-cut` recorded, outage, radio off, new LED (`Temp/wire_short.png`); insert in the dark refused; correct fuse → power back, next cut 253 s; four correct → solved, next fault 354 s. Through the presenter's drag path (the same calls the crosshair makes): grab (server holder = local player), drag, release onto the dog-tag socket → judged by the server; red medal badge while pending (`Temp/wire_badge_red.png`); plugged cables leave the plugs straight (`Temp/wire_plug_side2.png`, `Temp/wire_solved2.png`); short circuit in slow motion shows the flash and "KISA DEVRE / elektrik kesildi" (`Temp/wire_sparks.png`). Console: no new warnings or errors. Pictures not committed. Project index rebuilt.
- Review fixes (same task): the server drops every held plug whenever the cabinet stops being workable (a timed power cut during a drag left the plug held for the other player); `CmdGrab`/`CmdHold` refuse NaN or positions more than 1.5 m from the cabinet; new test `BoxFreeTail_LetsTheLastJointsReachAPlugOutsideTheBox_WithoutStretch`; `MAIN_GDD.md` › Zorunlu eventler: the short-circuit outage starts at once (exception to the 1-minute gap, still recorded).
- More checks: crosshair rays from the camera pivot to all four plugs, standing and 0.4 m lower, from 0.94 m and 0.59 m in front of the console: the first hit is the plug every time (1.1–1.7 m, reach 2.2 m), nothing solid in between. Grab then forced outage → holder 0, local hold cleared. Status lamp dark / red / green captured (`Temp/wire_lamp_states.png`). EditMode: all tests pass (Wire 48).
- Not checked: a real mouse drag by a person (driven by code), the C key itself (the pivot drop was set by code), two players — NOT ASSESSED (needs a Windows build + KCP; the toolkit's MPPM scenarios are crewout's), a Windows build (emission variants), the sparks themselves.
- Status: committed (Helm wire puzzle mechanic, branch v0.10-helm-wires)

### 2026-11-28 10:34 (UTC+3) — Mahmut Berk Yaman (Claude Code) — branch v0.9-power-notes (started on v0.10-oxygen-station, which another session then deleted without commits) — Sound list for the audio teammate; tense submarine ambience recorded
- **Asked (user):** examine the project and list every sound the game should have (menu clicks, effects, music, tense submarine ambience) for the teammate doing audio, split into what Claude can produce and what must be found.
- Helpers: `audio-director` agent (sound identity, ambience layers, music proposal, mix), `sound-designer` agent (event list), `project-docs-update` skill.
- Changed: new `Docs/Ses/SES_LISTESI.md` (132 sounds: 22 existing synthesised, GDD status per row; Claude / mixed / find) and `Docs/Ses/Under_Pressure_Ses_Listesi.pdf` generated from it. `MAIN_GDD.md`: new section *Ses ve ortam* (tense ambience ⬜, main menu and music ❓), Son güncelleme, Değişiklik geçmişi. `PROJECT_CONTEXT.md`: the audio decision.
- Scene / prefab / code / ProjectSettings / packages / colliders / Rigidbodies: none. `CURRENT_STATE.md` and `SYSTEM_MAP.md` unchanged (no implementation change).
- Checks: the generator parsed every list row (unique ids, valid owner/status/priority/type values); its 22 existing sounds were matched by hand to the cues in `RadioAudio` and `PowerAudio`. Not checked: no sound was listened to; library licence notes come from a web search, not from each licence text.
- Status: uncommitted

### 2026-11-28 10:45 (UTC+3) — Mahmut Berk Yaman (Claude Code) — branch v0.9-power-notes — Oxygen pressure station: rules in the GDD, new model, programmer notes
- **Asked (user):** improve the oxygen dual-release model; paint 01-A / 02-B into the tanks; PRESSURE gauge and bar; two players push pump handles together to vent with a hiss; tanks swell and turn heated-iron red; green / yellow / red; alarm at 75 and a better placed warning; write the mechanic into the GDD with notes so teammates can continue. Five questions asked; the user accepted all recommendations.
- Helpers: `quick-design` skill (questions), `level-designer` agent (beacon and horn placement), `blender-modeler` skill, Unity CLI per the `unity-editor-mcp` skill, `project-docs-update` skill.
- Changed (Blender 5.3, background, scripted): `Source~/UnderPressure_Submarine.blend` and `UnderPressure_Submarine.fbx`. Only `Oxygen_Station` objects: removed 34 (old levers, hub nuts, pivot bosses, tank label plates, beacon and bracket, gauge ticks, unions), added 164 (pumps, hoses, nozzles, bar, gauge zones and numbers, rivets, ceiling beacon, klaxon, vent / horn / beacon empties). Rebuilt under the same names: bottles, bands, buckles, gauge, manifold, risers, tank lettering. Moved: `Oxygen_Release_A/B_Pivot` (now the pump slide, local height 1.16 → 1.42, 2.6 cm further from the board), needle pivot and `O2_SharedGauge`, release plates (+5.5 cm, text `A PUSH` / `B PUSH`), name plate (+1.8 cm), caution strip, stripes and toe rail (21.5 cm toward the aisle; text PULL → PUSH BOTH HANDLES TOGETHER); `O2_DeckPlinth` front extended to x 1.49.
- Unity: FBX reimported; `UnderPressure_Submarine.fbx.meta` gains six material remaps. New `Materials/UP_o2_tank` (copy of `UP_sage`), `UP_o2_stencil` (of `UP_ink`), `UP_o2_seg_green/yellow/red` (of `UP_led_*`), `UP_o2_beacon_glass` (of `UP_smoked_glass`); tank, bar and glass have `_EMISSION` on with black emission. `UnderPressure_Submarine.prefab` › `O2_A/B_PressureBottle`, `_RetainingBand_0/1`, `_Buckle_0/1`, `_CylinderID_Print` (12 objects) › `MeshRenderer` + `MeshFilter` → `SkinnedMeshRenderer` (blend shape `Swell` 0, local bounds +8 cm); nothing else in the prefab changed. `SampleScene` not edited or saved. ProjectSettings, packages: none. Colliders and Rigidbodies: none (`OxygenStation` box unchanged and still encloses the station below the horn).
- Added pictures `Source~/Previews/Oksijen_*.png`. Docs: `MAIN_GDD.md` (new section, three older lines, history), `PROJECT_CONTEXT.md`, `CURRENT_STATE.md`, `SYSTEM_MAP.md`, `TASKS.md`. No scripts changed, so the project index was not rebuilt.
- Checks: re-export of the untouched `.blend` matched the shipped FBX (1464 objects, 0 differences) before editing; after: 1464 → 1594, no non-oxygen object removed, added or changed. Intersection scan (rest and swollen + pressed): only mounted parts, plinth / deck, old backboard / `Frame_05_Inner_Flange`. Unity: 0 missing materials, 0 dangling overrides, scene not dirty; needle, pump and swell checked numerically and in preview pictures. Play Mode (host, entered and stopped through the CLI): weight 90 on bottle B only bulged B and its lettering in the running scene, 0 console errors afterwards (the two older error entries are unknown-command calls from the CLI). Not tested: clicking, two players, build, alarm light, sound.
- Notes / risks: another session worked in the same folder during this task (sound list; GDD *Ses ve ortam*, `Docs/Ses/`, its own log entry); its lines were not touched. An untracked `dev/` folder that was already there is left alone.
- Status: uncommitted

### 2026-11-28 11:04 (UTC+3) — Mahmut Berk Yaman (Claude Code) — branch v0.9-power-notes — Oxygen station: new pump handles, alarm on the panel corners
- **Asked (user):** (screenshot of a pump handle) the handles have problems, redesign them; the warning system ended up on the submarine's ceiling, it belongs to the oxygen panel: put it on the panel's top right and left corners, lighting yellow and red by state with a siren effect.
- Helpers: `hard-surface` skill, Unity CLI per the `unity-editor-mcp` skill, `project-docs-update` skill.
- Changed (Blender 5.3, background, rebuilt by script from the committed `.blend`): `Source~/UnderPressure_Submarine.blend`, `UnderPressure_Submarine.fbx`. Handles: brass crosshead, steel bar and rod, two ribbed red grips with hand stops (rest height 1.42 → 1.43, travel 0.16 unchanged). The pipes behind the handles are gone (valves feed straight into the board; the gauge has two short stubs). Ceiling beacon and hull klaxon removed; new `O2_Alarm_L/R_*` units with pivots `Oxygen_Alarm_L/R_Yellow/Red_Pivot`; `Oxygen_Alarm_Horn_Point` moved to the top centre of the panel; the top rivets under the units removed. Against the committed model: 39 objects removed, 210 added, no non-oxygen object touched.
- Unity: FBX reimported. `UnderPressure_Submarine.fbx.meta` › material remaps: `UP_o2_beacon_glass` out, `UP_o2_glass_yellow` and `UP_o2_glass_red` in. New `Materials/UP_o2_glass_yellow/red` (copies of `UP_smoked_glass`, `_EMISSION` on, emission black); the never-committed `UP_o2_beacon_glass.mat` deleted. Prefab not edited in this step (its 12 `SkinnedMeshRenderer` swaps still resolve). Scene, ProjectSettings, packages, Rigidbody and colliders: none.
- Previews: `Source~/Previews/Oksijen_Basinc_020.png`, `_099.png`, `Oksijen_Alarm_Yeri.png` redone, `Oksijen_Kol.png` new (lamp and gauge states applied by hand in a preview copy).
- Docs: `MAIN_GDD.md` (station model, alarm rule, open item about an aft lamp retired), `PROJECT_CONTEXT.md`, `SYSTEM_MAP.md`, `TASKS.md`, `CURRENT_STATE.md`.
- Checks: intersection scan (rest and swollen + pressed) PASS apart from mounted parts, plinth / deck and the old backboard / `Frame_05_Inner_Flange`; Unity 1,412 renderers, 0 bad materials, 0 dangling overrides, scene not dirty, 0 console errors. Not tested: Play Mode, clicking, two players, a build, lamps and siren in play (no code yet).
- Notes: the Editor asset save at 11:02 also rewrote `Assets/Fonts/CaveatBrush/Caveat Brush SDF.asset` and `PTMono/PT Mono SDF.asset` (dynamic glyph, kerning and atlas data only; both clean before this step); both restored to the committed version.
- Status: uncommitted

### 2026-11-28 11:20 (UTC+3) — Mahmut Berk Yaman (Claude Code) — branch v0.9-power-notes — Oxygen station: hose joints raised into the model
- **Asked (user):** apply the hose ferrule nudge made in the Editor to the model ("Evet, işle").
- Changed (Blender 5.3 script, rebuilt from the committed `.blend`): `Source~/UnderPressure_Submarine.blend`, `UnderPressure_Submarine.fbx`. `O2_A_HoseFerrule` z 1.0100 → 1.0180, `O2_B_HoseFerrule` z 1.0100 → 1.0162 (the values in the open scene); the start of `O2_A/B_FeedHose` raised by the same amount so hose and ferrule stay concentric. Nothing else differs from the previous export.
- Unity: FBX reimported. `SampleScene` (open, not saved) › `O2_A/B_HoseFerrule` › Transform: the two unsaved `m_LocalPosition.z` instance overrides reverted, positions unchanged. Scene file on disk not modified; prefab, ProjectSettings, colliders: none.
- Checks: FBX diff 4 objects changed, none added or removed; intersection scan unchanged; close-up renders of both joints; Unity 0 bad materials, 12 swelling parts, 205 overrides with 0 dangling. Not tested: Play Mode, a build.
- Notes: the open scene also has six unsaved removals made in the Editor, not by this task: `O2_A/B_VentNeck`, `_VentHorn`, `_VentThroat` (blow-off nozzles). Left as they are; not applied to the model.
- Status: uncommitted

### 2026-11-28 11:37 (UTC+3) — Mahmut Berk Yaman (Claude Code) — branch v0.9-power-notes — Oxygen station: blow-off nozzles removed
- **Asked (user):** remove the vent nozzles deleted in the open scene from the model too ("Evet, kaldır").
- Changed (Blender 5.3 script, rebuilt from the committed `.blend`): `Source~/UnderPressure_Submarine.blend`, `UnderPressure_Submarine.fbx`. Removed `O2_A/B_VentNeck`, `_VentHorn`, `_VentThroat`; `Oxygen_Vent_A/B_Point` moved to the outer face of each valve block (station x ∓0.6435 in Blender, y −0.1873, z 1.027). Nothing else differs from the previous export.
- Unity: `SampleScene` (open, not saved) › the six unsaved removed-GameObject entries reverted, then the FBX reimported without those parts. A copy of the open scene saved to `Temp/` is identical to the saved `SampleScene.unity` (copy deleted afterwards); the scene file on disk was not written. Prefab, ProjectSettings, colliders: none.
- Previews: the four `Source~/Previews/Oksijen_*.png` redone.
- Checks: FBX diff 6 removed, 2 moved, no non-oxygen change against the committed model; intersection scan unchanged; Unity 1,406 renderers, 0 bad materials, 12 swelling parts, 205 overrides with 0 dangling, 40 removed / 13 added as committed, 0 console errors. Not tested: Play Mode, a build.
- Status: uncommitted

### 2026-11-28 11:43 (UTC+3) — Mahmut Berk Yaman (Claude Code) — branch v0.9-power-notes — Oxygen alarm: yellow goes out at 90
- **Asked (user):** yellow lamps go out when the red ones light at 90 % ("Evet, sönsün").
- Changed: `MAIN_GDD.md` (alarm rule, open item closed, history), `PROJECT_CONTEXT.md`, `SYSTEM_MAP.md`, `TASKS.md`.
- Scene, prefab, model, ProjectSettings, Rigidbody and colliders: none.
- Checks: documentation only; not tested (no lamp code yet).
- Status: uncommitted

### 2026-11-28 12:20 (UTC+3) — Mahmut Berk Yaman (Claude Code) — branch v0.9-power-notes — Periscope: inner model, turning outer head, rules in the GDD
- **Asked (user):** a periscope at the spot on the screenshot (in front of the passage door); the outer one already exists. Above head height, aimed at → slides down a little and asks for E; in use eyes to the eyepiece and both hands on it, no walking, 360° with the mouse (bow visible too), E or Esc to leave, the other player sees it; looking aft while moving the propeller must be seen turning; binocular view is a later mechanic. Model and GDD only, programmers implement from the GDD.
- Helpers: `hard-surface` skill (model), Unity CLI per the `unity-editor-mcp` skill, `project-docs-update` skill. No design agent: the rules were dictated by the user.
- Changed (Blender 5.3, background script on the current `.blend`): `Source~/UnderPressure_Submarine.blend`, `UnderPressure_Submarine.fbx`. New collection and group `Station_Periscope` (35 objects: well flange, sleeve, gland, bolts, nuts, bearing ticks; `Periscope_Train_Pivot` > `Periscope_Lift_Pivot` > tube, collar, body, band, eyepiece ring, eye cup, lens, brow pad, pointer, ID plate, L/R handle bracket, arm, grip, knob; points `Periscope_Eye_Point`, `_Grip_L/R_Point`, `_Stand_Point`, `_Lift_Hover`, `_Lift_InUse`), column at Blender (0.45, −0.59), beside `Overhead_Fluorescent_02` (the mast line x 0 runs through that lamp). New `Periscope_Head_Train_Pivot` (0, −0.59, 6.42) and `Periscope_View_Point` under `Sail_And_Deck`; `Observation_Head`, `Optical_Glass`, `Mast_Tip` re-parented under the pivot, world transforms unchanged. Existing `UP_*` materials only.
- Unity: FBX reimported only. `UnderPressure_Submarine.fbx.meta`, prefab, `SampleScene` (already dirty from earlier unsaved Editor edits, not saved), ProjectSettings, packages: none. Rigidbody and colliders: none (no collider for the periscope yet).
- Previews: `Source~/Previews/Periskop_Kapidan.png`, `_Dinlenme.png`, `_Nisan.png`, `_Kullanimda.png`, `_Kic_Gorusu.png` (Eevee, poses set in the preview run only).
- Docs: `MAIN_GDD.md` (new section *Periskop*, Son güncelleme, history), `PROJECT_CONTEXT.md`, `CURRENT_STATE.md`, `SYSTEM_MAP.md` (hookup table), `TASKS.md`. No scripts, index not rebuilt.
- Checks: export settings confirmed first (re-export of the untouched file with Smoothing = Face matched the shipped FBX size to 16 bytes and object for object); FBX diff after: 35 added, 3 re-parented, nothing else changed. Intersection scan at 0/90/180/270° × rest / hover (−0.10) / in use (−0.40): only ceiling-mounted parts in `Crown_Sheet_03` and the tube passing up through its own flange. Line of sight from the outer head to the propeller: upper blades clear, hub behind `Tail_Stabilizer_1`. Unity: 1,455 renderers, 0 bad materials, 35 periscope transforms in the model and the prefab instance, pivot axes measured (local Z = up, local Y = bow), prefab / meta / scene files not modified, console errors only the CLI's unknown-command entries. Not tested: Play Mode, gameplay (none yet), two players, a build.
- Status: uncommitted

### 2026-11-28 13:01 (UTC+3) — Mahmut Berk Yaman (Claude Code) — branch v0.9-power-notes — Periscope moved to the aft compartment ceiling
- **Asked (user):** (screenshot with a circle) move the periscope to the aft compartment ceiling between the lamp and the passage door.
- Helpers: `hard-surface` skill (placement check), Unity CLI per the `unity-editor-mcp` skill, `project-docs-update` skill.
- Changed (Blender 5.3, background script): `Source~/UnderPressure_Submarine.blend`, `UnderPressure_Submarine.fbx`. `Station_Periscope` moved (0.45, −0.59, 0) → (0, −2.00, 0) with all its children; the six ceiling-mounted parts (flange, sleeve, gland, bolts, nuts, ticks) raised 1.5 cm because `Crown_Sheet_02` is higher there (3.00 at the centre vs 2.97). Pivot heights, travel and eye height unchanged. The outer head pivot stays on the mast. Nothing else differs from the previous export.
- Unity: FBX reimported only. Prefab, `.meta`, `SampleScene`, ProjectSettings, packages: none. Rigidbody and colliders: none.
- Previews: the five `Source~/Previews/Periskop_*.png` redone at the new spot.
- Docs: `MAIN_GDD.md` (model line, Son güncelleme, history), `PROJECT_CONTEXT.md`, `CURRENT_STATE.md`, `SYSTEM_MAP.md` (my entries from this morning updated).
- Checks: free ceiling there y −2.64 (lamp end) … −1.35 (bulkhead flange); intersection scan at 0/90/180/270° × rest / hover / in use finds only the flange in `Crown_Sheet_02` and the tube through its own flange; FBX diff: only periscope objects changed; Unity 1,455 renderers, 0 bad materials, 35 periscope transforms, prefab / meta / scene files not modified. Not tested: Play Mode, two players, a build.
- Status: uncommitted

### 2026-11-28 13:03 (UTC+3) — Mahmut Berk Yaman (Claude Code) — branch v0.9-power-notes — Periscope: open tube ends closed (see-through in Unity)
- **Asked (user):** (screenshot of the eyepiece) these parts are 2D, their back shows through in Unity.
- Cause: `Periscope_Eye_Cup`, `Periscope_Well_Sleeve` and `Periscope_Well_Gland` were tubes with one end left open, so single-sided walls showed their culled back from that side.
- Changed (Blender 5.3, background script): `Source~/UnderPressure_Submarine.blend`, `UnderPressure_Submarine.fbx`. The open end of each of the three tubes bridged with a ring of faces (open edges 32 / 40 / 40 → 0, all manifold, normals outward by signed volume); no other mesh had open edges or inverted normals. Nothing else differs from the previous export (FBX diff: face counts of the three parts only).
- Unity: FBX reimported only. Prefab, `.meta`, `SampleScene`, ProjectSettings, packages: none. Rigidbody and colliders: none.
- Previews: new `Source~/Previews/Periskop_GozKapagi.png`, `Periskop_Kilif.png` (close-ups).
- Checks: Blender close-up render shows the eye cup solid from the side; Unity 1,455 renderers, 0 bad materials, 35 periscope transforms, prefab / meta / scene files not modified. Not checked in the Unity Game view.
- Status: uncommitted

### 2026-11-28 13:09 (UTC+3) — Turan (Claude Code) — branch v0.10-helm-wires — Merge v0.11-o2-periskop into v0.10-helm-wires
- **Asked (user):** merge `v0.11-o2-periskop` into `v0.10-helm-wires` without losing either side's work (wire cabinet symbols and puzzle from v0.10, oxygen station and periscope from v0.11).
- Helpers: `unity-yaml-merge` skill (object-by-object rules, GUID checks), `unity-editor-mcp` skill (no Unity MCP tools connected in this session, so the Editor check was not run).
- Branches: ours `e69df33` (v0.10, helm wire puzzle + military icons), theirs `adbfd02` (v0.11, oxygen station + periscope models, sound list); merge base `9fcea66`.
- Overlap: only docs. No file under `Assets/` was changed on both sides: `SampleScene.unity`, scripts, wire assets come from v0.10 unchanged; `UnderPressure_Submarine.fbx/.fbx.meta/.prefab/.blend`, the `UP_o2_*` materials, previews, `Docs/Ses/*`, `TASKS.md` come from v0.11 unchanged.
- Conflicts resolved (5 files, 7 hunks, nothing dropped):
  - `MAIN_GDD.md`: *Son güncelleme* → the later one (13:01); the mandatory-event paragraph keeps v0.10's short-circuit exception and adds v0.11's "Oksijen basıncı bu kuralın dışındadır" sentence; the *Oksijen basınç istasyonu* section from v0.11 kept; *Değişiklik geçmişi* lines from both sides sorted by time.
  - `CURRENT_STATE.md`, `SYSTEM_MAP.md`, `PROJECT_CONTEXT.md`, `WORKLOG.md`: both sides' entries kept (v0.10 first, then v0.11). v0.11's WORKLOG entries still say `Status: uncommitted`; they were committed in `adbfd02` (left as written, append-only rule).
- Checks: no duplicate GUID among tracked `.meta` files; v0.11's prefab diff only adds (two empty lists replaced); v0.11's FBX change is 35 periscope objects added and 3 outer periscope head parts re-parented, none of them a wire cabinet object the scene overrides; `SampleScene` still references the submarine prefab by the same GUID.
- Not checked: the merged project in the Unity Editor (reimport, compile, missing references in `SampleScene`, wire puzzle in Play Mode). Scene, prefab, ProjectSettings, Rigidbody, collider: no change made by the merge itself.
- Status: committed (merge commit on v0.10-helm-wires)

### 2026-11-28 13:12 (UTC+3) — Turan (Claude Code) — branch v0.10-helm-wires — Brighter helm status lamp
- **Asked (user):** the red/green status lamp in front of the wheel (fault / repaired) is hard to see; make it brighter.
- Helpers: none called. A one-value tuning change; the `unity-vfx-game-feel` skill was not needed. The lamp's glow comes from the lens emission and the cabin's Bloom (`Cabin_Look_Profile`: threshold 0.95, intensity 0.35). No light was added, because the per-object additional light budget is already in use.
- Changed: `Assets/Settings/Gameplay/WireCabinetConfig.asset` › `statusEmission` 2.2 → 8; `Assets/Scripts/Wire/WireCabinetConfig.cs` default 2.2f → 8f; `Assets/Scripts/Wire/WireCabinetPresenter.cs` fallback 2.2f → 8f. Colours unchanged.
- Scene, prefab, ProjectSettings, Rigidbody, collider: none.
- Not checked: in the Editor (no Unity MCP in this session); how it looks in Play Mode (F8 forces the fault for red).
- Status: committed

### 2026-11-28 13:33 (UTC+3) — Turan (Claude Code) — branch v0.10-helm-wires — Oxygen pressure station works (code; scene setup pending)
- **Asked (user):** answers to the four open oxygen questions (bar lit in a cut, on the battery; a lone player's pump does not move and they are told a second player is needed; use the current continuous system, drop the old rule; at 100 % "oxygen gone" text and the game restarts) and build the mechanic with game feel and polish.
- Helpers: `gameplay-programmer` agent (pure rules + 37 tests), `unity-vfx-game-feel` skill (layered burst, steam, feedback timing), `network-programmer` agent (review of the netcode and the restart: 3 bugs found and fixed), `unity-yaml-merge` not needed, `unity-editor-mcp` skill (no Unity MCP tools in this session, so no Editor run), `project-docs-update` rules followed by hand.
- Changed (code):
  - New `Assets/Scripts/Oxygen/Logic/OxygenPressure.cs` + asmdef `UnderPressure.Oxygen.Logic` (no Unity refs): fill curve, vent, NeedsRelease, burst.
  - New `Assets/Scripts/Oxygen/`: `OxygenConfig.cs`, `OxygenStation.cs` (NetworkBehaviour, server rules, SyncVars, Commands, Rpc, restart via `ServerChangeScene`), `OxygenPresenter.cs` (needle, bar, swell, heat, alarm lamps, pumps, steam, burst particles, blast light, game-over overlay), `OxygenAudio.cs` (synthesised siren, hiss, groans, pump, valve, blast, ringing), `OxygenPumpControl.cs` (`IAimDragTarget`).
  - New `Assets/Scripts/Editor/OxygenStationSetup.cs`: menu *Under Pressure/Setup/Oxygen Pressure Station* (config asset, `UP_o2_steam.mat`, links spark material and VT323, creates `OxygenPressureStation` at the middle of `Oxygen_Station`, saves the scene).
  - `Assets/Scripts/Radio/StationInteractor.cs`: the crosshair looks through the `OxygenStation` block collider.
  - `Assets/Scripts/Events/MandatoryEventDevKeys.cs`: F6 oxygen pressure 74/89/98 %, F5 stand-in partner.
  - `Assets/Scripts/Multiplayer/UPNetworkManager.cs`: `OnServerSceneChanged` clears `networkSceneName`; `Start`/`Update` skip a duplicate manager. `Assets/Scripts/Events/MandatoryEventDirector.cs`: newest instance takes over (scene reload order).
  - New tests `Assets/Tests/EditMode/Oxygen/` (asmdef `UnderPressure.Oxygen.Tests`): 37.
  - .meta files for the new scripts and folders (Unity had already made the folder and asmdef ones; GUIDs checked, no duplicates).
- Scene, prefab, ProjectSettings, packages, Rigidbody, collider: none changed in this task. The setup menu, when run, adds a scene GameObject `OxygenPressureStation` (NetworkIdentity, OxygenStation, OxygenPresenter) and two assets; at runtime the presenter adds trigger BoxColliders on `Oxygen_Release_A/B_Pivot`.
- Docs: `MAIN_GDD.md` (Oksijen basınç istasyonu ⬜ → 🟡, the four decisions, feel, dev keys, the ❓ line closed, Son güncelleme, history), `PROJECT_CONTEXT.md`, `CURRENT_STATE.md`, `SYSTEM_MAP.md`; project index rebuilt.
- Checks: the new and changed C# compiled outside Unity with dotnet against the 6000.6 engine DLLs and the project's Mirror/Steam assemblies (0 errors, 0 warnings, no weaver); the open Editor also recompiled the first version with the Mirror weaver, no CS or weaver error in `Logs/Editor.log`. The 37 rule tests pass under dotnet/NUnit (not the Unity Test Runner).
- Not checked: the setup menu, Play Mode, part names found at runtime, the swelling (one earlier test saw cylinder A not bulge), how the effects and sounds look and sound, two players, the restart over Steam, a build (`_EMISSION` variants).
- Status: committed

### 2026-11-28 13:43 (UTC+3) — Turan (Claude Code) — branch v0.12-oxygen-station — Oxygen station set up in the scene (by the user), new branch
- **Asked (user):** open a new branch and push.
- The user ran *Under Pressure/Setup/Oxygen Pressure Station* in the Editor. Committed its result:
  - `Assets/Scenes/SampleScene.unity`: new root GameObject `OxygenPressureStation` (NetworkIdentity, OxygenStation › config = OxygenConfig, OxygenPresenter). No Rigidbody or collider.
  - New `Assets/Settings/Gameplay/OxygenConfig.asset`, `Assets/Models/Gemi/Materials/UP_o2_steam.mat`.
- Left out (Editor drift, not part of this task): the three font SDF assets, `UP_wire_spark.mat` (re-serialised by the Editor), `ProjectSettings/VersionControlSettings.asset`, `under-pressure.slnx`.
- Not checked: Play Mode.
- Status: committed, pushed (branch v0.12-oxygen-station)

### 2026-11-28 10:53 (UTC+3) — SefaSelim (Claude Code) — branch v0.13-merge — Merge v0.8-helm-drive with v0.12-oxygen-station
- Asked: new merge branch, merge v0.8-helm-drive without losing anything; ask on conflicts; the crosshair (and hand icon) from v0.8, everything else from the other branch.
- Branch: `v0.13-merge` from v0.8-helm-drive (53e6d27), merged `origin/v0.12-oxygen-station` (21564ea; contains v0.9-power-notes, v0.10-helm-wires, v0.11-o2-periskop). The user's own uncommitted Editor changes were stashed first (`stash@{0}`: SampleScene m_IsActive overrides, URP/Graphics settings, Build Profiles) and restored after.
- Conflicts and how they were resolved:
  - `Assets/Scenes/SampleScene.unity`: object-by-object (unity-yaml-merge): 52 objects identical, 17 only ours, 213 only theirs, 0 deleted; the only object both changed was SceneRoots → union (2 ours + 7 theirs). Dangling local references 0; NetworkIdentity sceneIds unique.
  - `Assets/Scripts/Player/PlayerAvatar.cs`: both kept (ViewKick × lean × impact shake). `PlayerMotor.cs`: both members kept.
  - `Assets/Settings/Gameplay.meta` (add/add folder meta): theirs (no asset references the folder GUID).
  - `MAIN_GDD.md`: Son güncelleme set to now; change history lines from both sides in time order. `WORKLOG.md`, `CURRENT_STATE.md`, `PROJECT_CONTEXT.md`, `SYSTEM_MAP.md`: both sides kept (ours, then theirs).
  - `.claude/project-index/index/*`: regenerated.
  - Auto-merged: `Assets/Prefabs/Player.prefab` (PlayerInteractor and StationInteractor both on the player).
- Changed for the crosshair decision: `Assets/Scripts/UI/CrosshairHUD.cs` (+ SetStationHand; hand = helm or station), `Assets/Scripts/Radio/StationInteractor.cs` (no own dot/ring; LateUpdate asks for the hand icon).
- Scene/prefab/ProjectSettings: no change beyond the merge itself.
- Checks: see CURRENT_STATE "Merge v0.8-helm-drive + v0.12-oxygen-station".
- Status: committed; pushed with branch v0.13-merge

### 2026-11-28 11:23 (UTC+3) — SefaSelim (Claude Code) — branch v0.13-merge — Coral, seaweed, searchlight beams; crouch, zoom; HUD and helm details
- Asked: soft coral lights and seaweed that sways realistically as we pass; the bow searchlights should visibly light the near water; OXYGEN OUT title red; smaller hand icon (≈ crosshair); a white double-arrow-with-ring icon (user's sketch) while turning radio knobs; deeper crouch on Ctrl that looks right in multiplayer; harsher gauge tremble; right-click zoom; a centre mark on the helm wheel; commit and push.
- Helpers: unity-rig-animation (crouch pose), unity-vfx-game-feel (beams, sway), unity-cli.
- Added: `Assets/Scripts/Player/PlayerCrouchPose.cs`, `Assets/Environment/Underwater/Beam_Env_Underwater.shader`, `Assets/Environment/Underwater/M_Env_SearchlightBeam.mat`, `World/M_Env_Coral_0..2.mat`, `World/M_Env_Seaweed.mat`, `Assets/Resources/UI/T_Icon_DragArrows.png` (+ `Assets/UI/Source~/make_drag_icon.py`; import settings copied from T_Icon_Hand).
- Changed: `PlayerMotor.cs` (crouch, zoom), `PlayerAvatar.cs` (adds PlayerCrouchPose, zoom FOV, FOV restore), `CrosshairHUD.cs` (handSize 64 → 38, drag icon), `StationInteractor.cs` (adjusting flag), `HelmGauges.cs` (+ jitterScale 2.2, flutterShare 0.8), `HelmWheel.cs` (centre mark), `SubmarineDrive.cs` (sway globals), `OxygenPresenter.cs` (GUI.color reset before the title), `MandatoryEventDevKeys.cs` (C-key crouch stand-in retired), `Lit_Env_Underwater.shader` (_SWAY), `UnderwaterWorldBuilder.cs` (AddBeam, ConeMesh), `UnderwaterWorldBuilder.Network.cs` (BuildCoralAndKelp, CoralMesh, KelpMesh). Rebuilt `Env_UnderwaterWorld.prefab`, `Env_SubExterior.prefab`, `Env_UnderwaterWorld_Meshes.asset`; the M_Env_* materials re-serialized with the new shader properties.
- Scene/ProjectSettings: no change (the wheel mark is made at runtime; SampleScene only carries the user's own overrides, not committed). Unity re-serialized two font SDF assets and three teammate materials on import; reverted, not committed.
- Checks: see CURRENT_STATE "Coral, seaweed, searchlight beams…".
- Status: committed; pushed with branch v0.13-merge

### 2026-11-28 11:32 (UTC+3) — SefaSelim (Claude Code) — branch v0.13-merge — Remove coral and seaweed
- Asked: delete the coral and the seaweed.
- Removed: `BuildCoralAndKelp`, `CoralMesh`, `KelpMesh` (UnderwaterWorldBuilder.Network.cs), `_SWAY` and its properties/globals (Lit_Env_Underwater.shader), the sway globals in `SubmarineDrive.cs`, materials `M_Env_Coral_0..2`, `M_Env_Seaweed`. Rebuilt `Env_UnderwaterWorld.prefab`, `Env_SubExterior.prefab`, `Env_UnderwaterWorld_Meshes.asset`.
- Scene/ProjectSettings: no change. Teammate assets Unity re-serialized on import were reverted, not committed.
- Checks: compile 0 errors; rebuilt world has no Coral/Seaweed groups; console clean.
- Status: committed; pushed with branch v0.13-merge
### 2026-11-28 14:25 (UTC+3) — Turan (Claude Code) — branch v0.14-intro — Opening intro "PROJECT SILENT"
- **Asked (user):** an opening intro (Cold War, two Soviet agents, stolen "Project Silent" sonar), opening with a medal that appears and turns like the reference picture; made in Unity, without the harbour scene, playing in game and skippable.
- Helpers: `art-director` agent (emblem layout, colours, heights, medal lighting, screen palette), `unity-editor-mcp` skill (the `unity` CLI drove the open Editor: recompile, setup, tests, Play Mode, captures), `project-docs-update` skill. Plan deviation: no Cinemachine/Timeline; a scripted camera is simpler and avoids a Brain on the Main Camera that `PlayerAvatar` drives.
- New: `Assets/Scripts/Intro/` (`IntroDirector`, `IntroScreens`, `IntroAudio`, `IntroConfig`, `Logic/IntroTimeline` + asmdef `UnderPressure.Intro.Logic`), `Assets/Scripts/Editor/IntroSetup.cs`, `Assets/Tests/EditMode/Intro/` (asmdef + 7 tests), `Tools/Intro/make_emblem.py`, `Assets/Art/Intro/` (`Emblem_Albedo.png`, `Emblem_Height.png` imported as a normal map, `M_IntroMedalFront.mat`, `M_IntroMedalBack.mat`), `Assets/Settings/Gameplay/IntroConfig.asset`, .meta files.
- Changed: `Assets/Scripts/Multiplayer/UPNetworkManager.cs` › `Start`: auto-host waits for `IntroDirector.DeferHost(HostNow)`.
- Scene: `Assets/Scenes/SampleScene.unity` › new root GameObject `Intro` (Transform at origin, `IntroDirector` › config = IntroConfig). Nothing else in the scene changed (46 added lines). At runtime only: intro camera, overlay canvas, medal, probe, two spot lights, two agents; cabin lamps `Practical_Down_*` dimmed for a moment and restored; RenderSettings fog/ambient/reflection and Main Camera culling mask changed and restored.
- Prefab, ProjectSettings, packages, Rigidbody, collider: none (the intro agents' colliders are removed at spawn; the model has none in practice).
- Checks: compile 0 errors; EditMode `UnderPressure.Intro.Tests` 7/7 pass in Unity; setup run twice (second run "updated", no duplicates); Play Mode: full run 49.0 s then "[Net] hosting over Steam"; captures of every shot reviewed (`Temp/intro/`, not committed); stopping Play Mode during the intro no longer tries to host. Fixed during checks: statics kept across Play Mode without domain reload (intro did not play the second time), dive camera inside the starboard canyon wall (measured: walls ~7 m from the hull), cabin camera behind the aft bulkhead, agents 4.8 m tall (now 0.36 like the player body), title over the cabin picture (now on black).
- Not checked: skip keys pressed by hand, a join during the intro, a build, non-16:9 screens, the sound by ear.
- Left out (Editor drift, not part of this task): font SDF assets, `UP_lamp_green.mat`, `UP_o2_steam.mat`, `UP_wire_spark.mat`, LiberationSans Fallback, `ProjectSettings/VersionControlSettings.asset`, `under-pressure.slnx`.
- Docs: `MAIN_GDD.md` (new *Açılış introsu* 🟡, *Oyuncular ve bağlantı* first line, Son güncelleme, history), `CURRENT_STATE.md`, `SYSTEM_MAP.md`; project index rebuilt.
- Status: committed, pushed (branch v0.14-intro, started from v0.12-oxygen-station)

### 2026-11-28 11:43 (UTC+3) — SefaSelim (Claude Code) — branch v0.13-merge — Merge v0.14-intro
- Asked: merge v0.14-intro into this branch.
- Merged `origin/v0.14-intro` (c572f93, one commit on v0.12-oxygen-station: opening intro). The user's own uncommitted Editor changes were stashed first and restored after.
- Conflicts: `SampleScene.unity` object by object (265 identical, 17 ours, 3 theirs; SceneRoots union +1 `Intro`; dangling refs 0; sceneIds unique). `MAIN_GDD.md` Son güncelleme set to now, history lines in time order; `WORKLOG.md`, `CURRENT_STATE.md`, `SYSTEM_MAP.md` both sides kept; project index regenerated. No code conflicts.
- Checks: see CURRENT_STATE "Merge v0.14-intro into v0.13-merge".
- Status: committed; pushed with branch v0.13-merge

### 2026-11-28 11:54 (UTC+3) — SefaSelim (Claude Code) — branch v0.13-merge — Intro agents use the current character
- Asked: the intro shows the old characters; use the new ones.
- Changed: `Assets/Settings/Gameplay/IntroConfig.asset` › agentModel (Sailor/Character_01.fbx → Submariner/Character_01.fbx), agentController (Sailor/Sailor.controller → Submariner/Sailor.controller), agentScale (0.36 → 0.9906598); `Assets/Scripts/Intro/IntroConfig.cs` (default scale, tooltip); `Assets/Scripts/Editor/IntroSetup.cs` (model/controller paths). No scene, prefab or ProjectSettings change.
- Checks: Play Mode, the intro's cabin shot captured: both agents are the masked submariner, 1.85 m.
- Status: committed; pushed with branch v0.13-merge

### 2026-11-28 11:59 (UTC+3) — SefaSelim (Claude Code) — branch v0.13-merge — Commit the user's own Editor changes
- Asked: push the user's own Editor changes that were kept local until now.
- Scene `Assets/Scenes/SampleScene.unity` › UnderPressure_Submarine (prefab instance) › Cabin_Lights and Outside_Water › GameObject › m_IsActive (prefab value → 1, overrides).
- Settings (Unity Editor, by the user): `Assets/Settings/DefaultVolumeProfile.asset`, `Assets/Settings/PC_RPAsset.asset`, `Assets/Settings/UniversalRenderPipelineGlobalSettings.asset`, `ProjectSettings/GraphicsSettings.asset`; added `Assets/Settings/Build Profiles/Windows.asset` (+ folder meta).
- No collider/Rigidbody change. Checks: none needed beyond the files as the user saved them.
- Status: committed; pushed with branch v0.13-merge

### 2026-11-28 12:04 (UTC+3) — SefaSelim (Claude Code) — branch v0.13-merge — Intro voice-over script and upload folder
- Asked: a Russian voice-over (agent narrating) with Turkish subtitles for the intro, as separate clips the user records; list the lines and open a folder to upload them; the system is planned later.
- Helpers: writer agent (reviewed the Russian and Turkish, fitted each line to its shot window).
- Added: `Assets/Audio/Intro/Voice/VOICE_LINES.md` (11 lines VO_01…VO_11: shot, time window, Russian, Turkish subtitle, length; file naming and format). MAIN_GDD › Açılış introsu: planned voice-over (⬜). No code, scene or settings change.
- Status: committed; pushed with branch v0.13-merge

### 2026-11-28 12:08 (UTC+3) — SefaSelim (Claude Code) — branch v0.13-merge — Intro voice lines in MiniMax format
- Asked: the user records the lines on minimax.io; the dashes and other marks in the script sometimes broke the output — follow MiniMax's rules.
- Changed: `Assets/Audio/Intro/Voice/VOICE_LINES.md`: a "MiniMax text" column per line (dashes, guillemets and stress accents removed; pauses as `<#x#>`; optional `(breath)` / `(exhale)` sound tags for speech-2.8 models), the rules with sources. Wording unchanged.
- Status: committed; pushed with branch v0.13-merge

### 2026-11-28 12:25 (UTC+3) — SefaSelim (Claude Code) — branch v0.13-merge — Intro voice-over playback and Turkish subtitles
- Asked: the user put the recordings in; voice the intro.
- Added: the user's recordings `Assets/Audio/Intro/Voice/VO_01…VO_11.wav` (mono, 32 kHz, 3.8–7.4 s; speech 3.4–7.1 s).
- Changed: `IntroConfig.cs` (+ voiceLines, voiceVolume, subtitles, subtitleFont, subtitleColor, subtitleSize, VoiceLine), `IntroDirector.cs` (voice source, UpdateVoice, skip fade, cleanup), `IntroScreens.cs` (subtitle text, SetSubtitle), `IntroSetup.cs` (VoiceTable, ApplyVoice, shot lengths); `Assets/Settings/Gameplay/IntroConfig.asset` › voiceLines (11), subtitleFont (PT Mono SDF), medalSeconds 8 → 11.8, dossierSeconds 8.5 → 10.5, mapSeconds 7.5 → 9.8, diveSeconds 8 → 8.8, cabinSeconds 7 → 10, sonarSeconds 6 → 6.5, titleSeconds 4 → 5. No scene, prefab or ProjectSettings change. Dynamic font atlases Unity grew during the test were reverted.
- Checks: see CURRENT_STATE "Intro voice-over and subtitles".
- Status: committed; pushed with branch v0.13-merge

### 2026-11-28 12:48 (UTC+3) — SefaSelim (Claude Code) — branch v0.13-merge — Intro subtitles a little lower
- Asked: move the subtitle down a little.
- Changed: `Assets/Scripts/Intro/IntroScreens.cs` › subtitle rect bottom 60 → 32 px (1080p frame). Compiles; not looked at in game.
- Status: committed; pushed with branch v0.13-merge

### 2026-11-28 12:58 (UTC+3) — SefaSelim (Claude Code) — branch v0.13-merge — Black Ops One font: Turkish letters
- Asked: make `Assets/Fonts/Black_Ops_One/BlackOpsOne-Regular SDF.asset` support Turkish characters.
- Cause: the TTF has every Turkish glyph, but the SDF asset was a static 512×512 atlas of 98 ASCII characters, already full.
- Changed (the user's new font folder, committed with it): `BlackOpsOne-Regular SDF.asset` › m_SourceFontFile (none → BlackOpsOne-Regular.ttf), multi-atlas on, + 18 characters çÇğĞıİöÖşŞüÜâÂîÎûÛ (second atlas page), population mode back to Static (no growth at runtime). 98 → 116 characters.
- Checks: HasCharacters(Turkish set) true, 0 missing; a TextMeshPro test string "ÇAĞRI İŞİ ŞÜPHELİ ÖĞÜN" resolves every letter (19/19 visible).
- Not committed: `Assets/Fonts/Barlow_Semi_Condensed/` (the user's, not part of this request).
- Status: committed; pushed with branch v0.13-merge

### 2026-11-28 13:09 (UTC+3) — SefaSelim (Claude Code) — branch v0.13-merge — Commit the user's Editor work before the new branch
- Asked: push everything before switching to a new branch.
- Committed as the user left them: `IntroConfig.asset` (title font → the user's new font, the user's own subtitle wording), `SampleScene.unity` (re-saved by the Editor: same 286 objects and names, fileIDs/order changed), `LiberationSans SDF - Fallback.asset` (TMP dynamic glyphs), `Assets/Fonts/Barlow_Semi_Condensed/` (the user's new font).
- Status: committed; pushed with branch v0.13-merge

### 2026-11-28 13:30 (UTC+3) — SefaSelim (Claude Code) — branch v0.15-tutorial — Start-of-game tutorial
- Asked: push everything and start a new branch; a radio (a cube on a table for now) that trembles and speaks in a muffled radio voice; at game start each puzzle is triggered once in turn; the cabin goes dark (not black) with a spotlight on the puzzle being taught; the voice explains with a bit of story; after 20 s or a wrong move a hint, harsher each time, three times (the last explains everything, fed up); at the end a jammer, the crew is alone from here, the radio crackles out, the lights come back; lines for two players; placeholder voice for now. Plan first and take the recommended options.
- Before: committed and pushed the user's Editor work on v0.13-merge (89b7e5b); new branch `v0.15-tutorial` from it.
- Helpers: Explore agent (puzzle start/solve/fail APIs), mirror-netcode (director authority), unity-cli.
- Added: `Assets/Scripts/Tutorial/` (TutorialConfig, TutorialDirector, TutorialPresenter, TutorialRadio), `Assets/Scripts/Editor/TutorialSetup.cs`, `Assets/Settings/Gameplay/TutorialConfig.asset`, `M_Tutorial_RadioStandIn.mat`, `Assets/Audio/Tutorial/` (18 TTS lines, 3 radio SFX, TUTORIAL_LINES.md, Source~ scripts).
- Changed (teammates' code, small hooks): `MandatoryEventDirector.cs` (+ static Held: CanBegin false while held), `WireCabinetStation.cs` (+ shortCircuitSuppressed: ShortCircuit treated as Wrong).
- Scene `SampleScene.unity`: + root `Tutorial` (NetworkIdentity sceneId 3126672006, TutorialDirector config, TutorialPresenter); + root `Tutorial_Radio` (cube, no collider, M_Tutorial_RadioStandIn, TutorialRadio). No Rigidbody, ProjectSettings or prefab change. Also committed: the user's own `IntroConfig.asset` font changes (title and subtitle font).
- Checks: see CURRENT_STATE "Start-of-game tutorial". Unity re-serialized three font atlases and a teammate material during play; reverted, not committed.
- Status: committed; pushed with branch v0.15-tutorial

### 2026-11-28 14:03 (UTC+3) — SefaSelim (Claude Code) — branch v0.15-tutorial — Tutorial: radio tuning and Morse as two lessons, sonar and chart lit
- Asked: in the Morse part the radar (left) and the Morse alphabet (right) stayed dark — light them; make the radio and the Morse two separate lessons with separate lines.
- Changed: `TutorialConfig.cs` (Puzzle.RadioTuning, Spot class, Step.spots), `TutorialDirector.cs` (RadioTuning solved when the radio leaves Locked; wrong codes count in SonarCode), `TutorialPresenter.cs` (several spotlights per lesson), `TutorialSetup.cs` (five lessons and their spots, CentreOffset for the chart), `TUTORIAL_LINES.md` (TUT_R0–R3 tuning, + TUT_M0–M3 Morse), regenerated placeholder WAVs (+ TUT_M0–M3), `TutorialConfig.asset` re-run. Scene unchanged (only config).
- Checks: see CURRENT_STATE "Tutorial: radio tuning and Morse split".
- Status: committed; pushed with branch v0.15-tutorial

### 2026-11-28 14:07 (UTC+3) — SefaSelim (Claude Code) — branch v0.15-tutorial — Morse lesson keeps the radio lit too
- Asked: keep the light on the radio in the Morse lesson as well, three lights at once.
- Changed: `TutorialSetup.cs` (SonarCode spots: + Radio_Pressed_Case), `TutorialConfig.asset` re-run. Checked in Play Mode: 3 spots on in the Morse lesson (picture).
- Status: committed; pushed with branch v0.15-tutorial

### 2026-11-28 14:07 (UTC+3) — SefaSelim (Claude Code) — branch v0.15-tutorial — Tutorial lines shorter and curter
- Asked: shorten the lines; harsh, summary-like, short and to the point.
- Changed: `TUTORIAL_LINES.md` (all 22 lines rewritten, same meaning, about half as long), placeholder WAVs regenerated (Turkish TTS), `TutorialConfig.asset` re-run (subtitles). Total placeholder speech 133 s.
- Status: committed; pushed with branch v0.15-tutorial

### 2026-11-28 17:10 (UTC+3) — Codex — branch v0.15-tutorial — Reference-based crew character revision
- Asked: revise the masked crew member against the supplied turnaround and provide a picture.
- Changed: `Assets/Characters/Submariner` model FBX, idle/walk FBXs, two runtime PNGs, generated arms mesh and editable Blender source. Updated source runner and modeling, animation and texture inputs under `Source~/codex_up_crew_1128`. Added packed equipment/fabric paint, surface fitting and UV baking, plus two Unity stills in `Source~/Previews`.
- Updated `MAIN_GDD.md`, `CURRENT_STATE.md` and `SYSTEM_MAP.md`. No changes to gameplay/network scripts, scenes, prefabs, project settings or physics components.
- Checks: Blender MCP built 154 editable parts, 83,714 triangles and 22 bones. A project copy using the current Player prefab imported the Humanoid and both looping clips, sampled foot motion and captured the cabin and studio views in Unity. No manual Editor steps.
- Status: uncommitted.

### 2026-11-28 18:30 (UTC+3) — SefaSelim (Claude Code) — branch v0.15-tutorial — Revised character in game and intro; one shadow per character
- Asked: the character was edited in `Submariner.blend`; if it differs from the current one, update the intro and in-game characters; make the characters' shadows respond to one light only.
- Helpers: `unity-rig-animation` skill (import/avatar checks), `unity-cli` skill (Editor). No agent: the export already existed and the shadow change is a small rendering script.
- Character: compared the .blend with `Character_01.fbx` in Blender: identical (154 parts = 44,284 verts / 83,714 tris; 22 bones, 0 mm rest difference); the committed FBX was the older 19,310-vertex model, same skeleton and height. Reimported `Character_01.fbx`, `Sailor@Idle.fbx`, `Sailor@Walking.fbx`, `Character_01.png`, `Character_Surface.png`, `Sailor_Arms.asset` (Humanoid avatar valid, 64,193 Unity vertices). No import setting, prefab or IntroConfig change (both already reference the FBX). Committed Codex's uncommitted character work (17:10 entry) with this.
- Added: `Assets/Scripts/Player/CharacterShadowLight.cs`. Changed: `PlayerAvatar.cs` (Awake adds it to the body), `IntroDirector.cs` (SpawnAgents adds it to each agent). At runtime it changes lights' URP additional data (renderingLayers, customShadowLayers, shadowRenderingLayers) and character renderers' renderingLayerMask; nothing saved in the scene. No scene, prefab, ProjectSettings, physics or Rigidbody change.
- Checks: see CURRENT_STATE "2026-11-28: Revised crew model … one shadow per character". Project index rebuilt (FRESH).
- Status: committed; pushed with branch v0.15-tutorial

### 2026-11-28 18:36 (UTC+3) — SefaSelim (Claude Code) — branch v0.15-tutorial — Orange hand icon; cabinet lamp and helm LED dark in the tutorial
- Asked: make the interaction hand icon light orange; when the tutorial darkens the cabin, the wire cabinet and helm LED at the bow stay lit — turn them off during the tutorial and back on when it ends.
- Helpers: none of the agents fit two small edits; `unity-cli` skill for the Play Mode check.
- Changed: `CrosshairHUD.cs` (+ handColor, hand tinted), `WireCabinetPresenter.cs` (+ forcedDark: lamps drawn unpowered), `TutorialConfig.cs` (+ darkLightNames = Wire_Cabinet_Light), `TutorialPresenter.cs` (UpdateDarkExtras: off while the tutorial runs except the HelmWires lesson, restored at the end). Kept lit in the wire lesson because the LED colour is that puzzle's clue. No scene, prefab, ProjectSettings or physics change; TutorialConfig.asset not re-saved (field default applies).
- Checks: see CURRENT_STATE "Orange hand icon; tutorial darkens the cabinet lamp and helm LED".
- Status: committed; pushed with branch v0.15-tutorial

### 2026-11-28 19:00 (UTC+3) — SefaSelim (Claude Code) — branch v0.15-tutorial — Submarine does not move during the tutorial
- Asked: the submarine must not move during the tutorial and start moving when it ends.
- Helpers: `mirror-netcode` pattern (server-set SyncVar like the other holds); `unity-cli` for the check.
- Changed: `SubmarineDrive.cs` (+ [SyncVar] engineHeld; Integrate forces notch 0 and speed 0 while held), `TutorialDirector.cs` (sets it at OnStartServer when the tutorial plays, clears it in ReleaseHolds). No scene, prefab, ProjectSettings or physics change.
- Checks: see CURRENT_STATE "Submarine held still during the tutorial".
- Status: committed; pushed with branch v0.15-tutorial

### 2026-11-28 19:04 (UTC+3) — SefaSelim (Claude Code) — branch v0.15-tutorial — Tutorial opening fully dark; fuse panel lamps off
- Asked: when the tutorial starts a spotlight falls somewhere else; remove it, it should go straight to dark.
- Changed (commit 046a2bb): `TutorialPresenter.cs` (no spotlight during the opening; dark lights per lesson), `TutorialConfig.cs` (− radioLampOffset; darkLightNames → darkLights with the lesson each stays on in; + Fuse_Box_Light, Fuse_Door_Light, which stay on in a power cut and lit the aft wall), `MAIN_GDD.md`. No scene, prefab, ProjectSettings or physics change; TutorialConfig.asset not re-saved (field defaults apply). This entry and CURRENT_STATE were added in a follow-up commit (the doc script stopped on a console encoding error).
- Checks: see CURRENT_STATE "Tutorial opening without a spotlight".
- Status: committed; pushed with branch v0.15-tutorial

### 2026-11-28 19:49 (UTC+3) — SefaSelim (Claude Code) — branch v0.16-light-polish — Wire lesson card lit; softer bow searchlights
- Asked: in the wire lesson the info card right of the cables is dark — light it; the bow searchlights are too harsh and hit the camera in the cinematic — make them a soft light hanging in the ocean; then push to a new branch.
- Helpers: `unity-vfx-game-feel` guidance (soft additive beam, near-camera fade); `unity-cli` for the Editor work. Branch: new `v0.16-light-polish` from v0.15-tutorial.
- Changed: `TutorialSetup.cs` (HelmWires: + Spot Wire_Note_Paper), re-run → `TutorialConfig.asset` (+ spot; also serialized darkLights, − radioLampOffset). `Beam_Env_Underwater.shader` (+ _NearFade, _Drift). `M_Env_SearchlightBeam.mat` › _Intensity 0.32 → 0.18, _EdgeSoftness 2 → 3, _StartFade 0.06 → 0.25, + _NearFade 5, + _Drift 0.35.
- Prefab `Env_SubExterior.prefab` › Searchlight_Port, Searchlight_Starboard › Light › Intensity (22 → 16), Inner Spot Angle (20.7 → 8).
- Scene `SampleScene.unity` › SubmarineDrive › engineHeld (new field, serialized 0); it had been saved as 1 by a test and was reset (left at 1 the sub would never move without the tutorial).
- Also committed: the user's own subtitle edit in `IntroConfig.asset` (VO_03 wording).
- Checks: see CURRENT_STATE "Wire lesson lights the info card; softer bow searchlights".
- Status: committed; pushed with branch v0.16-light-polish

### 2026-11-28 20:03 (UTC+3) — SefaSelim (Claude Code) — branch v0.16-light-polish — Clearer view ahead; seabed atmosphere
- Asked: let us see ahead a bit more easily; add a few atmosphere elements suited to the ocean floor.
- Helpers: `unity-vfx-game-feel` skill (layered particles, every module set, distance fade); `unity-cli` for the Editor. Coral and seaweed left out (the user had them removed earlier).
- View: `M_Env_Rock.mat`, `M_Env_Seabed.mat` › _AmbientStrength (1 → 2). Prefab `Env_SubExterior.prefab` › Searchlight_Port/Starboard › Light › Intensity (16 → 28), Range (40 → 52); Bow_Wide_Fill › Intensity (4 → 6.5), Range (16 → 20). `UnderwaterWorldBuilder.cs` updated to the same values (and the soft beam material values from the last entry) so a rebuild keeps them.
- Added: `SeabedAtmosphere.cs`, `SeabedAtmosphereBuilder.cs`, materials `M_Env_Silt.mat` (Particles/Unlit, alpha), `M_Env_Plankton.mat` (Particles/Unlit, additive), prefab `Assets/Environment/Underwater/World/Env_SeabedAtmosphere.prefab` (23 Seep_, 17 Silt_, 11 Plankton_ particle systems, local simulation, shadows off).
- Scene `SampleScene.unity`: + root `Env_SeabedAtmosphere` (prefab instance). No Rigidbody, collider or ProjectSettings change (the builder's temporary seabed MeshColliders are removed again).
- Checks: see CURRENT_STATE "Clearer view ahead; seabed atmosphere". Play Mode re-serialized fonts and materials reverted.
- Status: committed; pushed with branch v0.16-light-polish

### 2026-11-28 20:11 (UTC+3) — SefaSelim (Claude Code) — branch v0.16-light-polish — White fist icon; sea life travels with the submarine
- Asked: replace the hand icon with the given fist, a little bigger, flat white, no outline; effects (sea life) left behind as the sub moves should move along: still look like we pass them (jellyfish etc.), new ones appearing ahead while the ones behind go away.
- Helpers: `unity-vfx-game-feel` (fade-in instead of pop), `unity-cli`.
- Changed: `Assets/Resources/UI/T_Icon_Hand.png` (new fist silhouette, made from the user's image), `CrosshairHUD.cs` (handSize 38 → 44, handColor orange → white). `SeaLifeUtil.cs` (+ Recycle, Wrap), `FishSchool.cs`, `FishCruisers.cs`, `JellyfishField.cs` (+ travel options, fade), `UnderwaterWorldBuilder.cs` (travel on for the start-area life).
- Prefab `Env_UnderwaterWorld.prefab` › Life › School_A, School_B, School_C, School_D (FishSchool.travel false → true), Cruisers (FishCruisers.travel → true), Jellyfish (JellyfishField.travel → true); the new fields also serialized on the other life components (defaults). No scene, ProjectSettings or physics change.
- Checks: see CURRENT_STATE "White fist icon; start-area sea life travels with the submarine". Play Mode font/material re-serialization reverted.
- Status: committed; pushed with branch v0.16-light-polish

### 2026-11-28 20:41 (UTC+3) — SefaSelim (Claude Code) — branch v0.16-light-polish — Yellow fist icon, a little smaller
- Asked: make the hand yellow, its shading a slightly darker yellow, and the icon a little smaller.
- Changed: `Assets/Resources/UI/T_Icon_Hand.png` (same fist silhouette, fill (255, 206, 48), finger lines (226, 170, 22) instead of transparent gaps, 256 px), `CrosshairHUD.cs` › handSize (44 → 40 px at 1080p); handColor stays white so the texture's colours show. No scene, prefab or ProjectSettings change. Compiles; not looked at in game while aiming.
- Status: committed; pushed with branch v0.16-light-polish

### 2026-11-28 15:52 (UTC+3) — Mahmut Berk Yaman (Claude Code) — branch v0.13-merge — Torpedo joystick model, console layout, glass wire cover
- **Asked (user):** counter-torpedo station: shrink the four dials and move them left as in the paint drawing, move the speed and nose levers close to the wheel, model a joystick like the reference photo on the far right (mechanics will be written by teammates; it will fire and steer torpedoes and work with the radar); close the wire cabinet with a slightly see-through dark cover like the fuse box's.
- Helpers: `hard-surface` skill (models), `unity-editor-mcp` skill (Unity CLI; the MCP relay is bound to another project), `project-docs-update` skill. No design agent: the layout was drawn by the user.
- New: `Assets/Models/Helm/Source~/build_helm_torpedo_station.py` (Blender 5.3, background) → `Assets/Models/Helm/Helm_Joystick.fbx` (2,846 tris) and `Helm_Wire_Cover.fbx`; import: materials remapped to the cabin `UP_*` assets, Preserve Hierarchy on, no animation/cameras/lights/colliders. New material `Assets/Models/Helm/Materials/UP_wire_cover_glass.mat` (copy of `UP_smoked_glass`, no base map, base (0.025, 0.03, 0.028, 0.50), smoothness 0.35; the menu sets these only when it creates the asset). `UP_smoked_glass` unchanged. New editor script `Assets/Scripts/Editor/HelmTorpedoLayoutSetup.cs`. The submarine `.blend`, FBX and prefab are unchanged.
- Scene `SampleScene` (saved by the setup menu):
  - `Helm_Sloping_Instrument_Bed/Helm_Heading`, `Helm_Depth`, `Helm_Rudder` › every mesh part › Transform position and scale (1 → 0.72), each dial about its bezel centre on the panel; bezel centres: speed (world x −0.808, top row), KURS (−0.622, top), METR (−0.808, bottom), RUL (−0.622, bottom); rows ±0.092 up the slope.
  - `Helm_Fascia_-0.63_Bolt_00/01` › position x −0.63 → −0.47.
  - `Helm_Levers/Lever_SKOR` › position (0.80, 1.0144, 4.0675) → (0.23, 1.0031, 4.0809); `Lever_DIFF` (1.08, 1.0144, 4.0675) → (0.38, 1.0031, 4.0809).
  - New roots `Helm_Torpedo_Joystick` (1.14, 0.987, 4.0674; X 310) and `Helm_Wire_Glass_Cover` (−0.515, 0.465, 3.929); `Wire_Glass_Cover_Glass` casts no shadows.
  - `Station_Helm/Wire_Cover_Pivot` › active true → false.
  - Unity also wrote default values of fields added by earlier code on components of the `SubmarineDrive` object (`hubName`, `markDot`, `markRing`, mark materials, `jitterScale` 2.2, `flutterShare` 0.8) and re-ordered the file's blocks (large line diff, no other object changed).
- Rigidbody/collider/physics: none added or changed. ProjectSettings and packages: none.
- Reverted: TMP font atlas churn in `Caveat Brush SDF.asset` and `PT Mono SDF.asset` after the saves and Play Mode runs.
- Checks (Play Mode host through the Unity CLI): needles 0.027–0.028 m from bezel centres; aim from standing eye points speed 48/48, nose 48/48, wheel 300/300 (with crouched points 94/96, 91/96, 588/600); plug rays 8/8; plugged cables min z 3.874 vs glass inner face 3.859; LEDs never behind the cover's metal (80/80), letters 64/80, badges 72/80; pictures of rest and fault states; console: no new errors. Found and fixed during the checks: the joystick's third-level parts imported turned 90° (hierarchy flattened); the first cover's solid top and sides hid the state LEDs from a standing player (sides and top made glass, top bar slimmed). Final pass: glass opacity set to 0.50 (the fuse door's, near-black tint) after pictures with the pane on/off and a lit blue LED and red badge; the stick's bellows reach down into the box so a 20 degree tilt opens no gap (pictures and vertex heights); the maintenance card's swatches are hidden by the cover's metal only from eyes left of the cabinet (clear 33-36 of 40 eye points); a wrong decision rule removed from the GDD by the first edit (detonating a torpedo with the contact display and capped button) restored as an open question.
- Not tested: real mouse input, two players, a build, EditMode tests (no runtime code changed).
- Status: uncommitted

### 2026-11-28 16:22 (UTC+3) — Mahmut Berk Yaman (Claude Code) — branch v0.13-merge — Torpedo screen design; delivery without code
- **Asked (user):** a torpedo-ready screen above the joystick, after the user's sketch, showing the loading state (free to beautify). Then: "we are only designers, we do not write code; the programmers do the software; we push."
- Helpers: `hard-surface` skill (casing), `unity-editor-mcp` skill (Unity CLI, one-off eval from the scratchpad). A `ui-programmer` agent was started to write the screen script and stopped on the user's instruction.
- Removed (never committed): `Assets/Scripts/Torpedo/TorpedoScreen.cs`, `Assets/Scripts/Editor/HelmTorpedoLayoutSetup.cs` (+ meta files). The scene already holds the layout they applied; the previous entry's setup menu no longer exists.
- New: `Assets/Models/Helm/Helm_Torpedo_Screen.fbx` (846 tris; from `build_helm_torpedo_station.py`), `Assets/Models/Helm/Source~/make_torpedo_screen.py` (art source) → `Assets/Models/Helm/Textures/T_TorpedoScreen_{Ready,Loading,Empty,Layer_Background,Layer_Bay,Layer_Torpedo,Layer_Arrow}.png`; material `Assets/Models/Helm/Materials/UP_torpedo_screen.mat` (URP Lit, base (0.012, 0.02, 0.016), smoothness 0.25, emission map Ready, emission white). Import: materials remapped by name (`UP_screen` → `UP_torpedo_screen`), Preserve Hierarchy, no animation/cameras/lights/colliders.
- Scene `SampleScene`: new root `Helm_Torpedo_Screen` (1.14, 1.1186, 4.1674; X 15); `Screen_Torpedo` casts no shadows. **Added to the open scene and not saved by this task**: the scene held the user's unsaved removal of the 7 parts of `Interior_Architecture/Bridge_Magnetic_Handset` (the wall handset: backplate, cradle, cord, cord tail, receiver ends and grip), which is saved together with the screen when the user saves.
- Rigidbody/collider/physics: none. ProjectSettings and packages: none.
- Checks: edit-mode pictures of the three looks and the side view; screen quad normal (0, 0.259, −0.966), no colliders. Not tested: Play Mode, two players, a build.
- Status: uncommitted

### 2026-11-28 16:29 (UTC+3) — Mahmut Berk Yaman (Claude Code) — branch v0.13-merge — Two-way radio model on the port table (tutorial speaker)
- **Asked (user):** set up the radio on the table the user moved and renamed (`Station_two-way-radio`); it will be the loudspeaker that explains the game's tutorials; build it from the attached photo of a marine VHF set, somewhat improved, with a place to put the handset, matched to the game's theme.
- Helpers: `hard-surface`, `unity-editor-mcp` (Unity CLI), `project-docs-update` skills. No design agent: the user supplied the reference.
- New: `Assets/Models/TwoWayRadio/Source~/build_two_way_radio.py` (Blender 5.3, background) → `TwoWayRadio.fbx` (11,816 tris, 15 meshes). Import settings: materials remapped to `Assets/Models/Gemi/Materials/UP_*`, Preserve Hierarchy on, no animation, rig, cameras, lights or colliders. No new materials or textures.
- Scene `SampleScene`: new root `TwoWayRadio` (position (-1.6963, 0.7905, -0.482), rotation Y 270). **Added to the open scene and not saved by this task**: the open scene held other unsaved changes that are not this task's (a `Helm_Torpedo_Screen` instance, and removed parts of `Bridge_Magnetic_Handset`: `Handset_Receiver_End_0.121` and `_-0.121`, `Handset_Receiver_Grip`, `Handset_Receiver_Cradle`, `Handset_Backplate`, `Handset_Curled_Cord`, `Handset_Cord_Tail`). The scene file on disk was last written 16:14:39.
- A temporary setup script `Assets/Scripts/Editor/TwoWayRadioSetup.cs` imported and placed the model, then was deleted in the same task (design-only delivery, PROJECT_CONTEXT 2026-11-28). A temporary scene copy `Assets/zz_tworadio_compare.unity` was made to list the unsaved changes and deleted at once.
- Rigidbody/collider/physics: none added or changed. ProjectSettings and packages: none.
- Noticed, not changed: `UnderPressure_Submarine › Interior_Collision/SonarStation` BoxCollider is still at the table's old place; the table's new place has no collider.
- Checks (edit mode): compile completed with no errors after removing the script; lowest point +0.00 mm on the worktop, margins 36 / 169 / 120 / 77 mm; mesh overlap test: joints only; pictures from six viewpoints. Not tested: Play Mode, two players, a build, a power cut.
- Status: uncommitted

### 2026-11-28 16:35 (UTC+3) — Mahmut Berk Yaman (Claude Code) — branch v0.13-merge — Torpedo screen in an 80s / PS1 style
- **Asked (user):** make the screen's theme more 80s and PS1; the percentage bar overflows; the red lines were only an example, make it a proper screen design.
- Helpers: `hard-surface` skill (casing), `unity-editor-mcp` skill (one-off eval). No code added to the project; only the two art-source scripts under `Source~/` changed.
- `make_torpedo_screen.py` rewritten (320 x 200 pixel art, own 5 x 7 font, dithering, scanlines, 4x): textures `T_TorpedoScreen_{Ready,Loading,Empty,Layer_Background,Layer_Torpedo,Layer_Ghost,Layer_Arrows}.png`; `_Layer_Arrow` and `_Layer_Bay` removed (never committed). Import: max size 2048, no NPOT scaling, mip maps, high-quality compression.
- `build_helm_torpedo_station.py`: monitor casing (2,222 tris; olive shell, tube hump, dark mask, hood, lamps, `EKRAN T-1` plate, two knobs), raised to clear the panel's top edge; closed shells are forced outward before export (none needed turning). Import remaps by name to the cabin `UP_*` materials.
- Scene `SampleScene` (open, **not saved**): the `Helm_Torpedo_Screen` instance was destroyed and re-created (same position X 15), because the Editor kept drawing the old mesh's parts after the re-import.
- Correction to earlier entries: `SampleScene.unity` on disk was saved from the Editor at 16:14 by the user; the "no other object changed" statement of the 15:52 entry covers only the state at that time.
- Rigidbody/collider/physics: none. ProjectSettings and packages: none.
- Checks: edit-mode pictures (three looks, close-up, console); bracket overlap with the fascia 3.7 mm (hinge resting on it), casing clear. Not tested: Play Mode, two players, a build.
- Status: uncommitted

### 2026-11-28 16:41 (UTC+3) — Mahmut Berk Yaman (Claude Code) — branch v0.13-merge — SampleScene saved
- **Asked (user):** "yes, save" to saving the open scene, including the user's handset removal and the parallel session's radio.
- Saved `SampleScene` at 16:40 (scene only, no other asset). Written compared with the 16:14 file: new roots `Helm_Torpedo_Screen` and `TwoWayRadio`; submarine instance overrides, including the 7 removed `Bridge_Magnetic_Handset` parts and the user's table edit (`Station_two-way-radio`). The parallel radio session was still working when this was saved; its later scene changes are not covered.
- Rigidbody/collider/physics: none added or changed by this task. ProjectSettings and packages: none.
- Checks: the saved file is object-for-object the same as a copy of the open scene taken just before; the open scene is not dirty; no temporary scene left in Assets. Not tested: Play Mode, two players, a build.
- Status: uncommitted

### 2026-11-28 16:48 (UTC+3) — Mahmut Berk Yaman (Claude Code) — branch v0.13-merge — Two-way radio: 1980s look and light rust
- **Asked (user):** make the radio design more of an 1980s radio and add a little rust, light, fitting the ship's theme.
- Helpers: `hard-surface`, `materials` (the bake checked against its rules after it was made: no change needed), `unity-editor-mcp`, `project-docs-update`.
- Changed: `Assets/Models/TwoWayRadio/Source~/build_two_way_radio.py` → `TwoWayRadio.fbx` (11,816 → 14,585 tris, 15 → 18 meshes; case 0.195 → 0.21 high before the 1.12 scale): dark control panel, red star name strip, serial line, rack pulls, red seven-segment readout, signal meter (`Meter_Needle`), two toggles, knurled knobs, ivory keys, black handset.
- New: `Source~/paint_rust.py`; `Textures/T_TwoWayRadio_Paint.png`, `T_TwoWayRadio_Mask.png` (2048; mask not sRGB); `Materials/UP_radio_paint.mat` (copy of `UP_olive` with the atlas, metallic/smoothness map, smoothness 1), `UP_radio_led.mat` (copy of `UP_amber`, base (0.9, 0.16, 0.07), emission (1.5, 0.17, 0.05)). FBX material remaps redone (15).
- Scene `SampleScene`: no change by this task. It was saved at 16:40 by the parallel session (its 16:41 entry), which includes the `TwoWayRadio` root; this replaces "not saved" in this task's first entry. The instance's renderers were toggled and rebound in the Editor to clear a stale picture (scene not dirtied).
- `Assets/Models/Gemi/Materials/UP_lamp_green.mat` shows a float-rounding re-save of `_Color` (file time 16:30) that appeared during the task; no step here edits it; left as is.
- Rigidbody/collider/physics: none. ProjectSettings and packages: none.
- Checks (edit mode): atlas UV overlap 0 texels; mesh overlap test joints only (the volume and squelch knobs floated 1 mm, fixed); on the worktop +0.00 mm, margins unchanged; console 0 errors; pictures from six viewpoints. Not tested: Play Mode, two players, a build, a power cut.
- Status: uncommitted

### 2026-11-28 16:57 (UTC+3) — Mahmut Berk Yaman (Claude Code) — branch v0.13-merge — Table collider moved to the radio table
- **Asked (user):** "yes, move what needs moving and do what needs doing" to moving the collider left at the table's old place.
- Scene `SampleScene` (saved 16:56; it had no other unsaved change): `UnderPressure_Submarine › Interior_Collision/SonarStation` › Transform position ((-1.45, 0.65, -2.9) → (-1.5579, 0.4, -0.4825)); BoxCollider size ((1.02, 1.3, 0.69) → (0.9243, 0.8, 1.1756)), centre unchanged (0). Six prefab instance overrides, nothing else in the scene file changed. The name is kept.
- Rigidbody/collider/physics: only the collider above (static, not a trigger). ProjectSettings and packages: none.
- Checks (edit-mode physics queries): player capsule (r 0.25, h 1.75) cast toward the port wall stops on the box at x -0.846 for z -1.0 / -0.8 / -0.48 / -0.2 / 0.0 and reaches `PortWall` at z -3.1 / -2.9 / -2.7; 0 of 1,055 aim rays (within 2 m, standing and crouched eyes) to 40 radio and sonar keys, knobs, buttons and screens hit the box (lowest target y 0.812, box top 0.80); no spawn within 0.3 m; console 0 errors. Not tested: walking in Play Mode, two players, a build.
- Status: uncommitted

### 2026-11-28 17:21 (UTC+3) — Mahmut Berk Yaman (Claude Code) — branch v0.13-merge — Bunk bed, lockers, first aid box, warning and flicker lamps
- **Asked (user):** from screenshots and references: a two-person bunk bed by the aft door (decor); military lockers with a US military flag, magnets, girlfriend photos and similar on the door, for the second spot; a first aid box on the empty wall of the third; red warning lamps in specific corners that blink when a torpedo comes; some lamps that flicker every 15-20 s for atmosphere.
- Helpers: `level-rules`, `hard-surface`, `materials`, `unity-vfx-game-feel`, `prop-gameplay-check` (its measures done by one-off evals; its tool is crewout's), `unity-editor-mcp`, `project-docs-update`. No `level-designer` agent: the user gave the places and references.
- New assets under `Assets/Models/CabinDecor`: `Source~/build_cabin_decor.py`, `Source~/make_decor_cards.py`; `Decor_BunkBed/Lockers/FirstAid/AlarmLamp/FlickerLamp.fbx` (materials remapped, Preserve Hierarchy, no rig, cameras, lights or colliders in the import); `Textures/T_CabinDecor_Cards.png`; `Materials/UP_decor_blanket, UP_decor_duffel, UP_decor_cards, UP_lamp_alarm_glass, UP_lamp_alarm_glow, UP_lamp_flicker_glass, UP_lamp_flicker_glow` (copies of cabin materials); `Animations/TorpedoAlarm.controller` with `TorpedoAlarm_Blink/Off.anim`, `FlickerLamp_01..03.controller/.anim`.
- Scene `SampleScene` (saved 17:17; it held no other unsaved change before):
  - New roots `Decor_BunkBed` (-1.985, 0, -2.74; Y 270), `Decor_Lockers` (1.985, 0, -0.43; Y 90), `Decor_FirstAid` (2.058, 1.15, 3.57; Y 90).
  - New root `TorpedoAlarmLamps` (Animator, Always Animate): lamps at (-1.45, 2.30, -1.203) Y 180, (1.45, 2.30, -1.203) Y 180, (0, 2.62, 4.643) Y 0, (-1.00, 2.30, -4.348) Y 180, (1.45, 2.30, -1.297) Y 0; each a point `Light` (red, range 3.6, intensity 3.2, no shadows) and glow renderer, both disabled in the scene.
  - New under `UnderPressure_Submarine`: `FlickerLamp_01` (-1.52, 2.16, -1.297) Y 0, `_02` (-1.55, 1.72, -1.203) Y 180, `_03` (-1.50, 1.62, -4.348) Y 180; each an Animator, a point `Light` (warm, range 2.0, intensity 0.75, no shadows), glow child renamed `FlickerLamp_Glow_0N`.
  - `PowerFuseStation` › `ShipPower` › `lightNames` + `FlickerLamp_Light_01..03`; `emissiveNames` + `FlickerLamp_Glow_01..03`.
- **Collider changes:** new BoxColliders (static, not triggers) on `Decor_BunkBed` (centre (0, 0.925, -0.43), size (2.16, 1.85, 0.86)), `Decor_Lockers` (centre (0, 0.94, -0.225), size (1.38, 1.88, 0.45)), `Decor_FirstAid` (centre (0, 0.265, -0.078), size (0.39, 0.53, 0.155)). No Rigidbody. ProjectSettings and packages: none.
- Found and fixed during the checks: the blanket faced down (invisible); locker keepsakes covered vents and numbers; the cross showed a seam; the flicker lamp base reached 8 mm into its wall.
- Checks: see CURRENT_STATE "Cabin dressing and warning lamps". Not tested: two players, a build, a player walking by hand.
- Status: uncommitted

### 2026-11-28 18:35 (UTC+3) — Mahmut Berk Yaman (Claude Code) — branch v0.13-merge — Cabin decor: floating parts fixed, light rust, American wall pieces
- **Asked (user):** from screenshots: the duffel label and the flag hang in the air; make these objects more rustic with light rust like the other props; add story-like American things to the bare walls.
- Helpers: `level-rules`, `prop-gameplay-check` (floating check by own script on render meshes), `hard-surface`, `materials`, `level-designer` agent (wall plan: items and texts), `unity-editor-mcp`, `project-docs-update`.
- `Assets/Models/CabinDecor/Source~/build_cabin_decor.py`: bevels keep their face material; flag, tape, photos, pins, heart, footlockers and stencils seated; locker doors under the flag plain; new duffel; linen material; paint bake; three wall builders; builds only the names given after `--`. `make_decor_cards.py`: aged cards, wall atlas, cloth tiles. `TwoWayRadio/Source~/paint_rust.py`: optional material, bases, size, share, names, scale, wear (Blender's unwrap makes the radio textures vary from run to run, old and new code alike; the edited code reproduced the on-disk radio textures in one of three runs). Radio assets not rewritten.
- Assets: rebuilt `Decor_BunkBed/Lockers/FirstAid.fbx`; new `Decor_WallRadio/WallBerth/WallOxygen.fbx`; textures `T_CabinDecor_Wall/Blanket/Duffel/Linen.png`, `T_Decor_BunkBed/Lockers/FirstAid_Paint/Mask.png`; materials new `UP_decor_paint_bunkbed/lockers/firstaid, UP_decor_linen, UP_decor_wall`, changed `UP_decor_blanket, UP_decor_duffel` (new base map, white tint); import remaps updated.
- Scene `SampleScene` (saved 2026-11-28 18:31): new roots `Decor_WallRadio` (-2.058, 1.18, -0.41; Y 270), `Decor_WallBerth` (1.53, 1.30, -1.297; Y 0), `Decor_WallOxygen` (2.058, 1.00, 2.995; Y 90). The bunk instance gained children `Decor_BunkBed_Duffel`, `_DuffelTrim` from its model. Positions, lamps, `ShipPower` lists unchanged.
- Two font assets (`Assets/Fonts/CaveatBrush/Caveat Brush SDF.asset`, `PTMono/PT Mono SDF.asset`, dynamic glyph tables) were written during this session's import and scene save (18:31); cause not confirmed. Not part of this change: leave them out of a commit.
- Rigidbody, collider, physics: none changed. ProjectSettings and packages: none.
- Checks: see CURRENT_STATE "Cabin decor: seated, weathered, wall pieces". Not tested: Play Mode, two players, a build.
- Status: uncommitted

### 2026-11-28 19:30 (UTC+3) — Mahmut Berk Yaman (Claude Code) — branch v0.13-merge — Design decisions: tutorial radio waveform, helm sonar minimap
- **Asked (user):** on the tutorial radio, replace the 156.800 frequency with voice waveforms synced to the tutorial speaker, a very slight shake while he talks, and very small subtitles; on the helm console's empty spot between DIFF and the torpedo joystick, a framed 3D phosphor-green sonar minimap (2 s ping, echo-lit wireframe/contours that fade, return ring, dashed route). Asked for the architecture first, then step-by-step work.
- Helpers: `unity-vfx-game-feel` (timing, shake); advisor review. Nothing built yet.
- `MAIN_GDD.md`: Eğitim telsizi (narration is voice + small text, waveform, slight shake); Kanyon ağı minimap line (place decided); new section "Sonar minimap ekranı" (⬜ rules, ❓ route reveal, north/heading-up, power cut, radar link); Değişiklik geçmişi line.
- Scene, prefab, asset, ProjectSettings, packages, physics: none.
- Status: uncommitted

### 2026-11-28 20:05 (UTC+3) — Mahmut Berk Yaman (Claude Code) — branch v0.13-merge — Helm sonar map screen (visual + code)
- **Asked (user):** build the sonar minimap on the helm's empty spot, visuals and code included, "do the best sonar map" (after the 19:30 design).
- Helpers: `unity-vfx-game-feel`, `unity-editor-mcp`, `hard-surface` style of the helm builders, advisor review. No programmer agent: the user allowed code for this system and it was written here.
- New: `Assets/Scripts/Submarine/SonarMapScreen.cs`; `Assets/Models/Helm/Shaders/Map_Helm_Sonar.shader`, `CRT_Helm_Sonar.shader`; `Assets/Models/Helm/Helm_Sonar_Screen.fbx` (1,584 tris; Preserve Hierarchy, no colliders/animation/cameras/lights, materials remapped by name to `UP_dark`, `UP_steel`, `UP_ink`, `UP_olive`, `UP_paper`, `UP_sonar_screen`); `Assets/Models/Helm/Source~/build_helm_sonar_screen.py`; materials `Assets/Models/Helm/Materials/UP_sonar_screen.mat` (CRT, brightness 1.3, glow 0.55), `UP_sonar_map.mat` (dim 0.035, grid 9 m, front 2.5 m).
- Changed: `CanyonMinimap.cs` (distance field split out of `Draw` into `DistanceField(..., reach)`, new `WorldMin`; the minimap picture is unchanged); `build_helm_torpedo_station.py` (builders run only under `__main__`, so the sonar builder can import its helpers; outputs unchanged, not re-run).
- **ProjectSettings:** `TagManager` › layer 8 (empty → `SonarMap`).
- Scene `SampleScene` (**added to the open scene, not saved**: the scene already had unsaved changes that are not this task's): new root `Helm_Sonar_Screen` (model instance) at (0.6925, 0.987, 4.0674), rotation X 310 (the joystick's frame); `Screen_Sonar` › MeshRenderer › Cast Shadows On → Off; new component `SonarMapScreen` (minimap → `SubmarineDrive`'s CanyonMinimap, screen → `Screen_Sonar`, mapMaterial → `UP_sonar_map`, cameraZoom 0.92, rockNoise 12). Rigidbody, collider, physics: none. Runtime-only objects (`SonarMapRig`, its camera, meshes, render texture) are created in Play Mode and not saved.
- Checks: Play Mode as host; sonar texture saved at ping phases 0.11/0.30/0.62 and two eye-level shots of the console (Temp/sonar); console 0 errors; Main Camera far clip 110 m (rig at -6000 m unseen). Plate seated on the panel plane like the joystick module (same origin height and slope). Not tested: client peer, a build, low-end performance.
- Note: the Editor did not pick up the new script until it was moved away and back with `AssetDatabase.MoveAsset` (Auto Refresh off in EditorPrefs).
- Status: uncommitted

### 2026-11-28 20:16 (UTC+3) — Mahmut Berk Yaman (Claude Code) — branch v0.13-merge — Sonar map screen fixes, scene saved
- **Asked (user):** save; make the submarine recognisable (clearer shape, yellow dot, "SUB" text, retro/PS1); no dashed route to the exit, players explore, and every path should reach the exit; the green picture should fill the whole screen (frame stayed black); note in the GDD that this screen changes with the new map design (coming next); pings too white/bright and too frequent.
- Helpers: `unity-vfx-game-feel`, `unity-editor-mcp`, `project-docs-update`.
- `Map_Helm_Sonar.shader`: route variant removed, `_SONAR_LABEL` variant (pixel tag from `_LabelTex`, vertex colour) added, marker uses vertex colours, `_ZTest` property, no circular clip (fade only at the square's edge via `_SonarExtent`), green ping front `_FrontStrength` 0.45, ground fill everywhere, defaults `_Dim` 0.05, `_Decay` 0.9.
- `CRT_Helm_Sonar.shader`: barrel curve normalised so the picture reaches every edge; `_Vignette` 0.3, `_Glow` 0.4.
- `SonarMapScreen.cs`: `RouteMesh` removed; new `MarkerMesh(scale)` (hull, tail planes, tower, yellow dot), `LabelTexture`/`LabelMesh` ("SUB", 5x7 pixels, point filter), `Overlay` materials (ZTest Always, queues 2450/2460); new fields `pingReach`, `markerScale`, `labelHeight`; defaults range 110 → 160, cameraZoom → 0.42, lookAhead → 0.07, period 2 → 3.2, outwardShare 0.5 → 0.45, gridCells 190 → 220, showStation true → false.
- Materials: `UP_sonar_map` (`_Dim` 0.035 → 0.05, `_Decay` 0.55 → 0.9, `_FrontStrength` 0.45, `_ZTest` 4); `UP_sonar_screen` (`_Vignette` 0.55 → 0.3, `_Glow` 0.55 → 0.4).
- Scene `SampleScene` › `Helm_Sonar_Screen` › `SonarMapScreen`: range 110 → 160, pingReach 160, cameraZoom 0.92 → 0.42, lookAhead 0.12 → 0.07, period 2 → 3.2, outwardShare 0.5 → 0.45, gridCells 190 → 220, showStation true → false, markerScale 1.25, labelHeight 21. **Scene saved 20:16 at the user's request**; this also wrote every other change that was open in the Editor (the 19:30 and 20:05 entries noted unsaved changes that were not this task's).
- Rigidbody, collider, physics, ProjectSettings: none (layer `SonarMap` from the 20:05 entry stays).
- `MAIN_GDD.md`: Sonar minimap ekranı rewritten (fills the tube, SUB mark, 3.2 s green ping, ✅ no route / no exit mark, ⬜ new map where every path reaches the exit and the screen follows it); a line in Kanyon ağı; Değişiklik geçmişi.
- Checks: Play Mode host, sonar texture at phases 0.15/0.35/0.70 and an eye-level console shot; console 0 errors. Not tested: client peer, a build.
- Status: uncommitted

### 2026-11-28 20:36 (UTC+3) — Mahmut Berk Yaman (Claude Code) — branch v0.13-merge — Sonar map drawn by the ping, wiped by the echo
- **Asked (user):** make the echo's return 1.5 s longer, send the next ping 1.5 s after it returns; while the echo returns the green map is erased (wiped, not a sudden blackout) until only the submarine is left; the next ping lights it again; the map is made by the waves. Then: the wipe was too long, shorten it, 0.75 s of empty screen is enough.
- Helpers: `unity-vfx-game-feel`, `unity-editor-mcp`, `project-docs-update`.
- `Map_Helm_Sonar.shader`: `Glow` replaced by `Reveal` (front reveals, echo wipes with value-noise patches, pause hides), `Fronts` uses seconds; `_Dim` → `_Revealed` (0.5); new `_WipeWidth` (30 m), `_WipeGrain` (4 m); `_Decay` 0.9 → 0.6; marks unchanged.
- `SonarMapScreen.cs`: `period`/`outwardShare` → `outTime` 1.44, `backTime` 2.2, `pauseTime` 0.75 (first set to 3.26 / 1.5, then shortened at the user's request).
- Material `UP_sonar_map`: `_Dim` removed, `_Revealed` 0.5, `_Decay` 0.6, `_WipeWidth` 30, `_WipeGrain` 4.
- Scene `SampleScene` › `Helm_Sonar_Screen` › `SonarMapScreen`: period/outwardShare (removed) → outTime 1.44, backTime 2.2, pauseTime 0.75. Scene saved 20:36. Rigidbody, collider, physics, ProjectSettings: none.
- `MAIN_GDD.md`: Sonar minimap ekranı ping paragraph rewritten; Değişiklik geçmişi.
- Checks: Play Mode host, sonar texture at 0.8 / 1.7 / 2.9 / 4.0 / 5.5 s of the 6.2 s cycle (appearing, full, wiping in patches, only the sub); console 0 errors. The shortened 4.39 s cycle was compiled and saved, not re-captured.
- Status: uncommitted

### 2026-11-28 20:39 (UTC+3) — Mahmut Berk Yaman (Claude Code) — branch v0.17-sonar-map-decor — New branch, everything committed and pushed
- **Asked (user):** open a new branch with the right version number and push everything.
- Branch `v0.17-sonar-map-decor` from local `v0.13-merge` (next free version after origin `v0.16-light-polish`); one commit with all uncommitted work listed in the entries above (cabin decor, two-way radio, helm joystick/torpedo screen/wire cover models, sonar map screen, scene, docs, index), including the two font assets noted at 18:35. Branches v0.14-v0.16 on origin are not merged in.
- Status: committed, pushed

### 2026-11-28 20:47 (UTC+3) — SefaSelim (Claude Code) — branch v0.18-merge — Merge v0.17-sonar-map-decor onto v0.16-light-polish
- Asked: switch to a new branch and merge v0.17-sonar-map-decor onto this branch without losing any data.
- Helpers: `unity-yaml-merge` skill (object-by-object scene merge), `project-docs-update`, `unity-cli`.
- Branch `v0.18-merge` from v0.16-light-polish (a86432a); merged origin/v0.17-sonar-map-decor (d5c8607, Mahmut Berk Yaman). Merge base 133c074 (ours +24 commits, theirs +1). 177 files from their side; 29 conflicted files.
- `SampleScene.unity` (object by object against the base): 263 identical, 17 changed only by us, 86 changed/added only by them, roots list = union (+12 roots of theirs). Objects deleted by them and untouched by us were deleted (their decision): `Hand_Sonar_Note_Hand` and `Hand_Sonar_Note_Hand_Text` (7 YAML objects, the hand-written note on the old sonar). The submarine prefab instance (303491388), changed on both sides, was merged entry by entry: their modification list (console re-layout: gauges, levers, scales and positions) plus our two `m_IsActive = 1` overrides (target fileIDs 985053535115784183, 1822745778880979453); no entry changed on both sides. Result: 368 YAML objects, 0 dangling local references; opened in the Editor: 34 roots, 3970 objects, 0 missing scripts, 0 missing prefabs.
- Docs: MAIN_GDD (Son güncelleme the later one; history lines of both sides in time order), WORKLOG / CURRENT_STATE / SYSTEM_MAP / PROJECT_CONTEXT: both sides' new entries kept (ours, then theirs); WORKLOG 80 base + 23 ours + 14 theirs = 117 entries. Project index rebuilt after the merge.
- Taken as is from their side (no conflict): their scripts (SonarMapScreen, CanyonMinimap), shaders, models, textures, prefabs, `ProjectSettings/TagManager.asset` (+ layer SonarMap; rendering layer names Light Layer 1-7 unchanged, still used by CharacterShadowLight).
- Checks: compiles; Play Mode host: tutorial starts (dark, lesson spots), ServerSkip → the sub sails at 3 m/s; console: no game errors this session; helm picture with their new console and sonar map. Not checked: two peers; their new lamps (torpedo alarm, flicker lamps) during the tutorial darkness (they are not in ShipPower's lists); the TwoWayRadio model is placed at (-1.70, 0.79, -0.48) and is not wired as the tutorial radio (the stand-in cube still speaks).
- Status: committed (merge commit); pushed with branch v0.18-merge

### 2026-11-28 20:49 (UTC+3) — SefaSelim (Claude Code) — branch v0.18-merge — Pull v0.15-periscope; push the final state
- Asked: pull v0.15-periscope too and push the final state.
- Result: origin/v0.15-periscope points at 1ea4e3a (2026-11-28 14:59, "Commit the user's own Editor changes…"), which is already in v0.18-merge's history: nothing new to merge (no periscope commits on that branch yet). Also already contained: v0.10-helm-wires, v0.11-o2-periskop, v0.12-oxygen-station, v0.14-intro, v0.17-sonar-map-decor.
- Committed the local change left in the working copy: `Assets/Resources/UI/T_Icon_Hand.png` (saved 20:45 after the last commit, not by Claude Code; a few pixels differ in a 5×3 px area of the yellow fist).
- Status: committed; pushed with branch v0.18-merge

### 2026-11-28 15:18 (UTC+3) — Turan (Claude Code) — branch v0.15-periscope — Periscope mechanic: one user, 360° view from the outer head, pose, propeller
- **Asked (user):** build the periscope mechanic from the GDD. Decisions: two players cannot look at the same time — while one uses it the other gets a "dolu" sign and cannot use it; a power cut does not affect the view, the player keeps looking.
- Helpers: `unity-editor-mcp` and `unity:unity-cli` skills (the `unity` CLI drove the open Editor: recompile, setup, tests, Play Mode, captures), `mirror-netcode` skill (authority map), `rigging-animation-specialist` agent (wrote `PlayerPeriscopePose` and the `PlayerLookIK` hand-off), `project-docs-update` skill.
- Branch: new `v0.15-periscope` from `v0.13-merge` (1ea4e3a).
- New: `Assets/Scripts/Periscope/` (`PeriscopeStation`, `PeriscopePresenter`, `PeriscopeControl`, `PeriscopeConfig`, `Logic/PeriscopeSeat` + asmdef `UnderPressure.Periscope.Logic`), `Assets/Scripts/Player/PlayerPeriscopePose.cs`, `Assets/Scripts/Editor/PeriscopeSetup.cs`, `Assets/Tests/EditMode/Periscope/` (asmdef + 20 tests), `Assets/Settings/Gameplay/PeriscopeConfig.asset`, .meta files.
- Changed: `PlayerMotor.cs` (+ `stationLocked`, `escapeConsumedFrame`; Esc does not free the cursor while locked), `PlayerAvatar.cs` (+ camera override, near clip restore, adds `PlayerPeriscopePose`), `PlayerLookIK.cs` (stands down while the pose is active), `StationInteractor.cs` and `PlayerInteractor.cs` (idle while `stationLocked`).
- Scene: `Assets/Scenes/SampleScene.unity` › new root GameObject `PeriscopeStation` at (0, 2.513, −2.017): NetworkIdentity, PeriscopeStation (config = PeriscopeConfig), PeriscopePresenter. SceneRoots +1. Unity re-ordered the file on save (git shows ~6600 lines) and wrote two existing code defaults into the scene for the first time: helm wheel component (`hubName`, `markDot`, `markRing`, `markDotMaterial`, `markRingMaterial`) and helm gauges (`jitterScale` 2.2, `flutterShare` 0.8) — values unchanged. Semantic compare against HEAD: 5 objects added, 3 changed (those two + SceneRoots), 0 removed.
- Runtime only (not saved): `Periscope_Camera_Anchor` under `Periscope_View_Point`; `Periscope_AimBox` under `Periscope_Train_Pivot` with a trigger BoxCollider (+ PeriscopeControl); the local player's CharacterController is disabled while in use and re-enabled on leaving; `Propeller_Pivot` rotated by the presenter.
- Prefab, ProjectSettings, packages, Rigidbody: none. Collider: only the runtime trigger box above.
- Checks: compile 0 errors; EditMode `UnderPressure.Periscope.Tests` 20/20 PASS in Unity; setup menu ran (config created, station created, scene saved). Play Mode (host, one player): enter → user = own netId, body at the stand point, eyepiece 1.62 m, camera at the outer head FOV 50; yaw +90 → view along the hull's +X (starboard) and the body circled to the other side; aft capture shows the upper propeller blades over the hull (after adding the 22° tilt; without it the propeller was ~32° below the level view and out of frame); propeller direction changed between samples (spinning at 3 m/s); busy: another spawned id as user → label "PERİSKOP · DOLU", hint "diğer oyuncu bakıyor", own request refused, periscope shown lowered; a non-spawned user is released by the server at once; leave → user 0, controller on, motor unlocked, camera back at the eyes, cursor still locked, eyepiece back to 2.02 m; hover → 2.02 → 1.92 m with label "PERİSKOP / E: bak"; pose captured from the side and behind: hands on the grips, mask goggles at the eyecup after moving the body 0.2 m closer (head was 0.37 m behind the eyepiece). Console: no errors (only the old convex-mesh warnings of the canyon rocks). Captures in `Temp/periscope/` (not committed).
- Fixes after review (same task): the server range is measured along the floor (`PeriscopeStation.FlatDistanceSqr`; the station hangs at 2.5 m, so a 3D distance to the feet refused players the crosshair still reached); the bottom hint is drawn in a fixed box around the centre (some captures drew it at the left).
- More checks: real key events (Input System queue): E from 2.2 m away (edge of reach) → in use; Esc at yaw 180 → out, cursor still locked, then W walked 2.5 m (controller not stuck), periscope kept 180°. Power cut forced while looking (`ServerForceOutage`): still in use, turns, lowered; the picture gets clearly darker (world light dims) → asked the user (❓ in the GDD). The hint's new position was not re-captured.
- Not tested: two real players (host + client), late join with someone in the periscope, the oxygen-burst restart while in use, a build. The arms are bent sharply in the pose.
- Left out (Editor drift, not part of this task): `ProjectSettings/VersionControlSettings.asset`, `under-pressure.slnx`.
- Docs: `MAIN_GDD.md` (*Periskop* rules, statuses, two ❓ closed by the user's decisions, a new ❓ on outage darkness and the 22° tilt, Son güncelleme, history), `PROJECT_CONTEXT.md`, `CURRENT_STATE.md`, `SYSTEM_MAP.md`, `TASKS.md`; project index rebuilt.
- Status: uncommitted

### 2026-11-28 15:38 (UTC+3) — Turan (Claude Code) — branch v0.15-periscope — Periscope in a power cut: no special handling; hint centred
- **Asked (user):** first "keep the periscope picture bright in a power cut", then reversed: the outside light dims too, do nothing special, the power just cuts.
- Tried and reverted in the same task: a local `ShipPower.OutsideViewLit` switch set by the periscope (measured: hull region 20.56 → 20.54 during a cut with it, 20.36 → 11.67 without). `Assets/Scripts/Power/ShipPower.cs` restored from git; the periscope code no longer touches the power at all.
- Changed: `Assets/Scripts/Periscope/PeriscopePresenter.cs` — the bottom hint is placed from its measured text width (it was drawn left-aligned in its box); capture shows it centred (635 of 1280).
- Scene, prefab, ProjectSettings, collider, Rigidbody: none. Compile 0 errors.
- Docs: `MAIN_GDD.md` (*Periskop*: outage darkens the picture, the outage ❓ closed by the user; the 22° tilt ❓ stays open; Son güncelleme, history), `PROJECT_CONTEXT.md`, `CURRENT_STATE.md`.
- Status: uncommitted

### 2026-11-28 21:03 (UTC+3) — SefaSelim (Claude Code) — branch v0.18-merge — Merge v0.15-periscope into v0.18-merge
- Asked: pull v0.15-periscope again (it now has the periscope) and push the final state.
- Helpers: `unity-yaml-merge` skill, `unity-cli`.
- Merged origin/v0.15-periscope at 46c24c1 (Turan, 20:51, "PUSH"; periscope station, seat logic, player pose, config, 20 tests). Merge base 1ea4e3a. 33 conflicted files.
- `PlayerAvatar.cs`: both Awake additions kept (CharacterShadowLight and PlayerPeriscopePose).
- `SampleScene.unity` (object by object): 266 identical, 100 changed only by us, 5 added only by them (PeriscopeStation and its components), roots union (+1). Submarine prefab instance 303491388: their side only reordered two blocks of its modification list (no value changed), so ours was taken. Objects deleted on our side earlier (the old sonar hand note, from the v0.17 merge) stay deleted; they were unchanged on their side. 0 dangling local references.
- Fonts `Caveat Brush SDF`, `PT Mono SDF`, `LiberationSans SDF - Fallback` (dynamic atlases): their side had cleared the glyph tables (0 glyphs), ours had 46 / 10 / 9 runtime glyphs; ours kept (dynamic fonts add missing glyphs at runtime, nothing is lost).
- Docs: MAIN_GDD history lines merged in time order; WORKLOG 84 base + 35 ours + 2 theirs = 121 entries before this one; CURRENT_STATE, SYSTEM_MAP, PROJECT_CONTEXT both sides kept. TASKS.md, VersionControlSettings.asset, under-pressure.slnx taken from their side (no conflict). Project index rebuilt.
- Checks: compiles (0 errors); EditMode tests 235/235 passed (20 periscope tests); scene opens: 35 roots, 3971 objects, 0 missing scripts, 0 missing prefabs; Play Mode host: tutorial starts, ServerSkip → sub sails at 3 m/s, PeriscopeStation present, 0 console errors. Not checked: using the periscope in game, two peers.
- Status: committed (merge commit); pushed with branch v0.18-merge

### 2026-11-28 22:02 (UTC+3) — Codex — v0.18-merge — Submariner glove proportions
- Changed the palms, thumbs and four fingers in the two equipment source scripts. Rebuilt the editable Blender file, model and clip FBXs, two UV atlases, arms mesh, geometry report and character stills. Added a Unity glove close-up and updated CURRENT_STATE.md.
- Checks: valid Humanoid, Idle/Walking loop and foot contact sampled in Unity. No scene, prefab, ProjectSettings, physics or gameplay script changes. No manual steps.
- Status: uncommitted.

### 2026-11-28 22:05 (UTC+3) — Codex — Seat both little fingers
- Moved both little-finger roots 15 mm inward and 20 mm higher. Rebuilt equipment source, editable model, skin and clip FBXs, UV atlases, arms mesh, report and two studio stills. All root-ring vertices inside the palms (minimum 1.99 mm left, 2.32 mm right). Unity sampled both clips and rendered the hand; its optional cabin capture then crashed. Existing cabin preview retained. No scene, prefab, ProjectSettings, physics or runtime code changes.
- Status: uncommitted.

### 2026-11-28 23:14 (UTC+3) — SefaSelim (Claude Code) — branch v0.18-merge — Project Silent name, yellow crosshair, labels above, tutorial outlines/once/skip, Codex intro
- **Asked (user):** remove the hand icon and turn the crosshair yellow on usable things; blinking white QuickOutline on what each tutorial lesson needs (radio knobs, then keyboard, …); delete the white hint lines, move the green label above the crosshair with a DOTween grow-up animation for every crosshair label; the game is called Project Silent; check the hand edits in intro and game; bring Codex's intro work (medal, Atlantic chart) in; tutorial once per launch (not after a restart) and skippable.
- Helpers: `unity-cli` (Editor), `unity-yaml-merge` (Codex worktree overlay), `unity-rig-animation` checklist (hands), `mirror-netcode` pattern (scene-object Command), `project-docs-update`.
- `Assets/Scripts/UI/CrosshairHUD.cs`: hand icon removed (`T_Icon_Hand.png` stays unused in Resources); `SetHandIcon`/`SetStationHand` now tint the crosshair white → yellow (255,206,48), busy 0.35 alpha, DOTween punch on turning yellow; drag arrows tinted yellow; new `SetLabel(text, color)`: uGUI label 58 px above the crosshair, grows up from the crosshair (0.24 s, scale 0.2 → 1, OutBack) and fades out in 0.1 s; same control with a new value (knob number) updates without animation. Uses DOTween (Assets/Plugins/Demigiant, imported by the user).
- `Assets/Scripts/Radio/StationInteractor.cs`: IMGUI `OnGUI` labels and hint lines removed (HintFor, ShadowLabel, IMGUI styles and unused textures deleted); `LateUpdate` sends the one label (warning > dragged item > control > aim target) to `CrosshairHUD.SetLabel`. `Flash()` hint text is no longer shown (callers unchanged).
- Tutorial: `TutorialConfig.cs` (+ per-step `outlines` name patterns with `*`, outlineColor/Width 6/blinkPeriod 1.2/blinkMin 0.2, skipHoldSeconds 2, skipHint); `TutorialSetup.cs` writes the outline targets (Radio_Knob_Left/Right_Pivot + Radio_Dir_*_Pivot; Keyboard_Key_*_Pivot; Wire_Plug_*_Pivot; Fuse_Door_Pivot + Fuse_Switch_*_Pivot; Oxygen_Release_A/B_Pivot); `TutorialPresenter.cs` adds/removes QuickOutline `Outline` (OutlineVisible) per step with a smooth alpha pulse, clears on end/skip; top-right "TAB BASILI TUT · EĞİTİMİ ATLA" with a fill bar, hold Tab 2 s → `CmdSkip`; `TutorialDirector.cs` + static `PlayedThisLaunch` (reset on SubsystemRegistration), `[Command(requiresAuthority=false)] CmdSkip` (sender must have a player), `ServerSkip` repairs faults a lesson forced (wire via correct inserts, fuse via correct flip, oxygen to the hold pressure).
- QuickOutline (user's import, `Assets/QuickOutline`): `Outline.cs` skips smooth-normal baking for non-readable meshes (was an exception per mesh; all station meshes come from the non-readable `UnderPressure_Submarine.fbx`) and sets new `_UseMeshNormals` on `OutlineFill.shader` so it extrudes along mesh normals (a missing UV3 drew nothing).
- Name: `IntroConfig.cs` / `IntroConfig.asset` gameTitle "UNDER PRESSURE" → "PROJECT SILENT"; **ProjectSettings** `productName` under-pressure → Project Silent (window title, persistent data path; project uses no PlayerPrefs). Steam lobby key, namespaces and menus unchanged.
- Codex intro (uncommitted work from worktree `under-pressure-intro-polish`, branch `codex/intro-visual-polish`, same base 4e43c39) copied in: `IntroConfig.cs` (+medalModel, atlanticChart), `IntroDirector.cs`, `IntroScreens.cs`, `IntroSetup.cs`, `IntroConfig.asset`, new `Assets/Art/Intro/Medal/**` (ProjectSilent_Medal.fbx, Source~ blend + build_medal.py, DieFinish.png, 7 materials) and `Assets/Art/Intro/Chart/**` (NorthAtlanticChart.png, Source~/make_chart.py); its MAIN_GDD/CURRENT_STATE/SYSTEM_MAP edits applied. The Codex worktree and branch were not touched.
- Setup menus re-run: Tutorial (TutorialConfig.asset outlines; scene saved) and Intro (links ok; scene saved). Scene `SampleScene.unity` › `Tutorial_Radio` › Transform › m_LocalPosition (-1.25, 0.8755, -3.015) → (-1.373, 0.875, -0.815) (setup puts it on the sonar table; the old spot was inside the bunk bed). The rest of the scene diff is Unity re-sorting prefab-instance modification entries left by the last merge (checked: no value changes). Prefabs, Rigidbody, colliders, packages: none (DOTween/QuickOutline are the user's imports, committed with this).
- Hands: Unity's `Character_01.fbx` has 84,194 triangles (= Codex report), blend 22:03 older than FBX 22:04; intro agents (IntroConfig.agentModel) and `Player.prefab` use that FBX. Codex's uncommitted character files committed as they were.
- Checks: compile 0 errors; Play Mode host: medal front + Atlantic map captured, Codex's back-face still reviewed; crosshair yellow + label above on radio knob/direction/keyboard; radio lesson outlines on 6 pivots, keyboard lesson 28, previous cleared; `CmdSkip` → "[Tutorial] skipped", finished, engine and events released, outlines 0; oxygen restart (`ServerRestart`) → scene reloaded, tutorial not replayed, sub free; console 0 errors.
- Not tested: a real Tab key hold (queued Input System events were overridden by the device; the hold logic is untested by hand), intro skip by a real key (code unchanged by Codex), a client skipping (two peers), fuse repair on skip while the lockout is active, 16:10 framing.
- Status: committed

### 2026-11-28 23:26 (UTC+3) — SefaSelim (Claude Code) — branch v0.18-merge — Morse chalk chart grouped by sign count
- **Asked (user):** group the Morse chart by how many signs a letter has (2-, 3-, 4-sign letters as separate pieces, e.g. A N together) so letters are easier to find; put them side by side under one transform; the user does the alignment.
- `Assets/Scripts/Editor/RadioSonarSetup.cs` › `BuildChalkChart`: instead of two panels (A–M, N–Z) it builds `Morse_Groups` (one transform at (-2.054, 0.999, 2.887), facing the cabin, scale 0.724) with four chalk blocks `Chalk_Group_1..4` (1 sign: E T; 2: A I M N; 3: D G K O R S U W; 4: B C F H J L P Q V X Y Z), 0.45 local (0.326 m) apart toward the bow, fixed font size 0.7 (the old auto size), small hand-drawn tilts. It now loads the chalk font itself when run outside RunAll (without it the text fell back to LiberationSans with the chalk material and came out scrambled). `MakeChalk`, `Bay05`, `Bay06` removed (unused).
- Scene `SampleScene.unity` › `Morse_Chalk_Chart`: children `Chalk_Bay_05`, `Chalk_Bay_06` (+ `_Text`) removed → `Morse_Groups` › `Chalk_Group_1..4` (+ `_Text`, TextMeshPro, Caveat Brush SDF, Chalk_CaveatBrush). No other object changed (checked object by object). `ShipPower` finds the text under the same root name, so it still darkens in a power cut.
- Also committed: Unity's URP sync of the seven Codex medal materials (`_MainTex` = base map, colour rounding). Font atlas churn reverted.
- Prefabs, ProjectSettings, Rigidbody, colliders: none.
- Checks: compile 0 errors; Edit Mode render of the wall shows the four blocks readable (a wall rib crosses the 2-sign block; left to the user's alignment).
- Status: committed

### 2026-11-28 23:36 (UTC+3) — SefaSelim (Claude Code) — branch v0.18-merge — Helm labels and the wheel's straight-ahead band
- **Asked (user):** the green pop-up label also for the wheel ("Direksiyon"), the speed lever ("Hız kolu") and the depth lever ("Yükseklik kolu"); a mark showing the wheel's middle that does not stand out.
- `IHelmControl.cs` + `string Label`; `HelmWheel.cs` + `label = "DİREKSİYON"`, `HelmLever.cs` + `label` (empty → "HIZ KOLU" for Speed, "YÜKSEKLİK KOLU" for Nose; nothing saved in the scene). Upper case like the stations' labels.
- `CrosshairHUD.cs`: two label sources so the helm and the stations do not clear each other every frame: `SetLabel` (stations, wins) and new `SetHelmLabel` (helm); same grow-up animation. `PlayerInteractor.cs` sends the aimed or held control's label.
- `HelmWheel.cs` + `BuildTopMark`: runtime `Helm_Wheel_TopMark` (cube, no collider, no shadow) on the rim at 12 o'clock when straight, parented to the rim so it turns with the wheel; 14 mm wide, wraps the tube (×1.06); material = copy of `UP_paper` at 0.45 brightness (`topMarkWidth`, `topMarkStrength`). The existing hub dot stays. Runtime only; scene, prefabs, ProjectSettings, Rigidbody, colliders: none.
- Checks: compile 0 errors; Play Mode (host): crosshair on the wheel → yellow + "DİREKSİYON" above it (captured); camera render shows the band as a soft light strip at the top of the rim; lever `Label` values read back as HIZ KOLU / YÜKSEKLİK KOLU; console 0 errors.
- Not tested on screen: the lever labels (the Editor window lost focus, so input-driven aiming stopped; same code path as the wheel).
- Status: committed

### 2026-11-28 23:49 (UTC+3) — SefaSelim (Claude Code) — branch v0.18-merge — Wheel grips instead of the top band
- **Asked (user, with a sketch):** remove the band; make grip sleeves in Blender, red and yellow, three of them 120° apart, the red one at the top; slightly dark colours, not loud.
- New `Assets/Models/Helm/Source~/build_helm_wheel_grip.py` (Blender 5.3 CLI) → `Assets/Models/Helm/Helm_Wheel_Grip.fbx` (+ `Source~/Helm_Wheel_Grip.blend`): one ridged rubber sleeve (36° of the rim, 7 finger ridges, 4.8 mm over a 21.3 mm tube, ends rounded onto the rim; 2,328 verts), arc in local XY with its middle at +Y, made for a 0.234 m rim. Unity import bounds checked (centre y 0.232, 0.158 × 0.062 × 0.057 m).
- New materials `Assets/Models/Helm/Materials/M_Helm_Grip_Red.mat` (URP Lit, 0.40/0.085/0.07, smoothness 0.22) and `M_Helm_Grip_Yellow.mat` (0.47/0.34/0.09).
- `HelmWheel.cs`: `BuildTopMark` and its fields removed; `BuildGrips` instantiates the model three times at `gripAngles` {0, 120, -120}° around the wheel axis from 12 o'clock, parented to the rim (turns with it), scaled to the measured rim, first one red, others yellow; no colliders.
- Scene `SampleScene.unity` › `SubmarineDrive` › HelmWheel › gripModel (none → Helm_Wheel_Grip.fbx), gripTopMaterial (none → M_Helm_Grip_Red), gripSideMaterial (none → M_Helm_Grip_Yellow), gripAngles, gripRimRadius 0.234, label serialized. The save also wrote the Morse chalk texts' colour (white → 0.93/0.93/0.88/0.95, the builder's value) and TMP style hash. Prefabs, ProjectSettings, Rigidbody, colliders: none.
- Checks: compile 0 errors; Play Mode camera renders: red grip at the top, yellows at 4 and 8 o'clock; wheel turned 60° → all three turned with it; console 0 errors. Font atlas churn reverted.
- Status: committed

### 2026-11-28 23:55 (UTC+3) — SefaSelim (Claude Code) — branch v0.18-merge — Helm label times out after 2 s; labels leave the way they came
- **Asked (user):** the "Direksiyon" label should disappear after more than 2 s on the wheel (up to 2 s it may show); then: it should leave with the same animation it came with.
- `Assets/Scripts/UI/CrosshairHUD.cs`: `SetHelmLabel` remembers when the helm label last changed; after `helmLabelSeconds` (2) on the same control (looking or holding) it is cleared; looking away and back shows it again. Applies to the wheel and both levers (same path). The exit is the grow-in played backwards for every crosshair label: y 58 → 12, scale 1 → 0.2 (InBack), fade, `labelOutTime` 0.1 → 0.24 s.
- Scene, prefabs, ProjectSettings, Rigidbody, colliders: none.
- Checks: compile 0 errors; Play Mode (HUD driven directly, the Editor window was unfocused): label shown, gone after > 2 s on the same control, shown again after "away"; after an exit the label rests at y 12, scale 0.20, alpha 0 (the grow-in's start); console 0 errors. The exit motion itself was not watched frame by frame.
- Status: committed

### 2026-11-29 00:12 (UTC+3) — SefaSelim (Claude Code) — branch v0.18-merge — Exit handwheel, three volume handwheels, hold-Tab skip bars
- **Asked (user):** no UI: holding E on the aft door's wheel exits the game, the wheel turns with a turning sound; smaller copies of that wheel around it for effects, music and speech volume, used like the helm wheel; holding Tab should fill a bar at the top right and skip the intro ("trailer") when full (the tutorial's Tab bar did not fill).
- Helpers: `unity-cli` (Editor); no networking (all local).
- Audio: new mixer `Assets/Resources/Audio/UP_Mixer.mixer` (made through the Editor's AudioMixerController by script): Master › SFX, Music, Voice; exposed `SfxVolume`, `MusicVolume`, `VoiceVolume`. New `Assets/Scripts/Settings/AudioLevels.cs`: levels 0..1 in PlayerPrefs (`ps.volume.sfx/music/voice`, the project's first PlayerPrefs use), dB = 20·log10, `Route(source, channel)`; `AudioRouter` (DontDestroyOnLoad, made after scene load) routes every unrouted AudioSource to SFX every 0.25 s and on scene load, and applies the levels. Explicit routes: `IntroDirector` voice → Voice, `IntroAudio` drone + one-shots → Music, `TutorialRadio` voice → Voice.
- Wheels: `Assets/Scripts/Settings/CabinHandwheel.cs` (base: finds the wheel model, measures centre and axis from the rim mesh, fits a trigger box with `AimTriggerBox`, turns the model about its centre, turning loop/tick/stop sounds, IAimTarget), `ExitHandwheel.cs` (hold E 2.5 s while aimed → 450° turn → stop clunk → quit; Editor: stops Play Mode; spins back at 540°/s when released), `VolumeHandwheel.cs` (IAimDragTarget; drag like the helm wheel, clockwise louder, 300° = 0→100 %, tick every 5 %; label "EFEKT SESİ · %80").
- Sounds: `Assets/Audio/Submarine/Source~/make_handwheel.py` (numpy) → `SFX_Handwheel_Turn.wav` (1.45 s loop: grinding creak with stick-slip ratchet), `SFX_Handwheel_Tick.wav`, `SFX_Handwheel_Stop.wav`.
- Editor: `Assets/Scripts/Editor/CabinSettingsSetup.cs`, menu *Under Pressure/Setup/Cabin Settings Wheels* (keeps existing objects; `Run(true)` rebuilds the three).
- Scene `SampleScene.unity`: new root `Cabin_Settings` › `Exit_Handwheel` (ExitHandwheel, wheelName Aft_Hatch_Handwheel_Pivot) at the hatch wheel; `Volume_Wheel_Sfx/Music/Voice` = copies of `Aft_Hatch_Handwheel_Pivot` (rim, hub, nut, 4 spokes; child names unchanged) at scale 0.55, a column at x −1.02, y 1.66 / 1.34 / 1.02, z −4.303 (4.5 cm off the aft endplate), each with VolumeHandwheel; `Volume_Wheel_*_Shaft` = copies of `Aft_Hatch_Wheel_Shaft` scaled 0.55. Trigger BoxColliders are added at runtime only (not saved). Nothing else in the scene changed (checked object by object). Prefabs, ProjectSettings, Rigidbody: none.
- Intro: `IntroConfig.cs` + `skipHoldSeconds` 1.2, `skipHintText` "TAB BASILI TUT - GEÇ"; `IntroScreens.cs` hint moved from bottom right to top right + track and fill bars, `SetSkipProgress`; `IntroDirector.cs` holding Tab fills the bar and skips when full (Space/Enter/Esc still skip at once).
- Tutorial: `TutorialPresenter.cs` skip bar rebuilt (a "Filled" Image without a sprite never showed its fill): dim track + a fill whose width grows, 300 × 5 px.
- Checks: compile 0 errors; Play Mode: all three volume wheels and the exit wheel Ready with aim boxes; synthetic drag on the SFX wheel −90° → %70, mixer −3.1 dB, back → %100, 0 dB; sources 37: 34 SFX, 1 Voice, 2 Music; exit wheel turned 35° stays centred (render); `Leave()` → Play Mode stopped; intro bar at 50 % = 130 of 260 px; console 0 errors.
- Not tested: a real E hold and a real Tab hold (the Editor window was unfocused, so gameplay input was off), the turning sound by ear, quitting a built player, two players.
- Status: committed

### 2026-11-28 22:14 (UTC+3) — Turan (Claude Code) — branch v0.19-sonar-torpedo — Counter-torpedo: sonar crosshair moved by the helm joystick, waves, hull hits, sinking
- **Asked (user):** the American sonar (left of the radio / Morse device) shows American submarines and incoming torpedoes 360°, with a large crosshair in the middle; the other player moves it with the helm joystick and fires with its button to blow the target up. Polished, with game feel. Decisions (asked this task): the helm TORPEDA joystick; left mouse held = take the stick, right mouse = fire; bow-up scope; fire allowed anywhere; unlimited torpedoes, 4 s reload; 4 hull hits sink the boat and the game restarts like the oxygen burst; threats are mandatory-event waves that only start and move while the sonar is unlocked and powered; the "dodge torpedoes from astern by manoeuvring" rule stays; in a power cut the torpedo screen goes dark and the joystick does not fire.
- Helpers: `unity-editor-mcp` + `unity:unity-cli` skills (no MCP tools in this session; the `unity` CLI drove the open Editor: refresh, recompile, setup, tests, Play Mode, captures), `mirror-netcode` skill (authority map), `unity-vfx-game-feel` skill (timing, layered feedback, frame-rate-independent smoothing), `systems-designer` agent (numbers: crosshair 0.45 radius/s with tilt², own torpedo 80 m/s, enemy turn 12°/s, sub fire 8 s / 15 s, easier wave order), `project-docs-update` skill.
- Branch: new `v0.19-sonar-torpedo` from `v0.18-merge` (4e43c39).
- Editor state found: the open Editor still had the pre-merge SampleScene in memory (20 roots, not dirty) and the merged models were not imported (missing prefabs). Reloaded the scene from disk and refreshed the AssetDatabase (35 roots, 0 missing prefabs). No content changed by this.
- New code: `Assets/Scripts/Torpedo/` — `Logic/TorpedoBattle.cs` (+ asmdef `UnderPressure.Torpedo.Logic`, no engine refs: contacts, waves, aim, reload, blast, homing, hits, sinking), `TorpedoStation.cs` (NetworkBehaviour, server rules), `TorpedoConfig.cs`, `TorpedoJoystick.cs` (stick/button view, builds the aim box), `TorpedoJoystickControl.cs` (IAimDragTarget: hold LMB, mouse tilts, RMB fires), `SonarScopePresenter.cs` (scope quad + labels), `TorpedoPresenter.cs` (helm screen, alarm lamps, feel, homing pings, BATTIK screen), `TorpedoSound.cs` (synthesised sounds), `Shaders/CRT_Sonar_Contacts.shader`; `Assets/Scripts/Editor/TorpedoStationSetup.cs` (menu *Under Pressure/Setup/Torpedo Station*); `Assets/Tests/EditMode/Torpedo/` (asmdef + 16 tests); `Assets/Settings/Gameplay/TorpedoConfig.asset`; .meta files.
- Changed code: `PlayerMotor.cs` (+ `zoomLocked`: no right-mouse zoom while set), `ShipPower.cs` (+ `PlayJolt(strength)`: lamps stutter and return on a hull hit, only while powered, no power-state change), `HullImpactFeel.cs` (+ `AddTrauma(amount)`: shake without the rock sound), `MandatoryEventDevKeys.cs` (F12 = torpedo wave now; Shift+F12 = hull hit).
- Authority: all battle state on the server (`TorpedoBattle` against the server's simulated sub pose). SyncVars: joystick holder, crosshair, stick tilt, reload end, hits, sunk + time, wave active; SyncList of contacts with velocity (clients extrapolate ≤ 0.5 s). Commands (requiresAuthority = false): grab (range 2.6 m flat from the joystick, free or own), stick (unreliable, holder only), fire (holder only; power checked), release. One ClientRpc per moment (fired, dry fire, blast, kill, American launch, miss, hull hit, sunk, wave start/end) for sounds and flashes. Holder who leaves or walks > 3.1 m away is let go. Late joiners read the SyncVars/SyncList. Waves: mandatory event id `torpedo-wave` through `MandatoryEventDirector` (held during the tutorial).
- Scene `Assets/Scenes/SampleScene.unity` (saved by the setup menu): new root `TorpedoStation` at (1.140, 0.987, 4.067): NetworkIdentity, TorpedoStation (config = TorpedoConfig, radio = RadioSonarStation, power = PowerFuseStation, drive = SubmarineDrive), SonarScopePresenter, TorpedoPresenter. `Helm_Torpedo_Joystick` (prefab instance of Helm_Joystick.fbx) › added component TorpedoJoystick (station = TorpedoStation). SceneRoots +1. Unity rewrote the file order on save (git shows ~9200 lines); checked object by object: 8 objects added (the above), 0 removed, the submarine instance's 409 overrides only reordered (same multiset), nothing else changed.
- Runtime only (not saved): `Sonar_Scope_Picture` quad (+ five TMP labels) under `Listening_Contact_CRT_Display_Layers`; the old placeholder renderers under it (contacts, sweep, arcs, graticule) are disabled at runtime; `Torpedo_Joystick_AimBox` trigger BoxCollider under `Torpedo_Joystick_Stick`; audio sources under the scope and the joystick.
- Prefab, ProjectSettings, packages, Rigidbody: none. Collider: only the runtime trigger box above.
- Checks: compile 0 errors. EditMode `UnderPressure.Torpedo.Tests` 16/16 PASS (incl. a hard full-speed turn beating a torpedo from astern; a straight course is hit); whole EditMode suite 251, 0 failed. Play Mode, host, one player (intro skipped, tutorial skipped, sonar unlocked through the radio module): scope built 0.579 × 0.326 m on the left CRT; wave 1 started through the director; the American torpedo hit the hull after 18 s when ignored (hits 1/4, red flash); joystick through the real Commands (grab → stick → fire) killed an American torpedo; a fired shot killed an American sub; lock brackets close over a sub; 4 hits → BATTIK screen → `ServerChangeScene` after 6 s, scene rebuilt; helm screen READY → LOADING (45 %) → READY; power cut: helm screen dark, fire refused, threats frozen; console: no errors. Pictures in `Temp/torpedo/` (not committed). Fixed after looking at them: blasts and the crosshair are clipped at the scope rim, the grey grain is gone, labels larger, the BATTIK text centred by measured width.
- Not tested: two real players (host + client), late join during a wave, the joystick with a real mouse (stick feel, RMB while LMB held), sounds by ear, a build. The helm screen pictures are fixed drawings: their percentage and the 09/08 count do not change (open question in the GDD).
- Left out (Editor drift, not part of this task): `Assets/Fonts/*/... SDF.asset` (dynamic glyphs added at runtime), `under-pressure.slnx`.
- Docs: `MAIN_GDD.md` (*Karşı torpido* rewritten from the user's decisions, open questions closed by them, a new ❓ on the screen's torpedo count, 🧪 numbers, alarm and mandatory-event lines, Son güncelleme, history), `PROJECT_CONTEXT.md`, `CURRENT_STATE.md`, `SYSTEM_MAP.md`; project index rebuilt.
- Review (same task, `code-review` skill with a `unity-specialist` agent; each finding checked by reading): fixed — a client kept "holding" after the server let go (walked away / grab refused): it now drops the stick and gives the view back after 0.6 s; `CmdStick` rejects non-finite values (Infinity made the crosshair NaN for good); blasts run after the own-torpedo loop (a blast removed contacts the loop still walked); shared AudioSources no longer change pitch (it re-pitched sounds still playing); per-frame scope values and arrays are shader globals (one scope; off the SRP Batcher's per-material path); scope label strings rebuilt only on change; clips and the scope mesh destroyed on unload. Also after review: the stick is resent every 0.2 s while held (unreliable channel); homing pings stop while the threats are frozen (sonar closed or no power); contacts stay brighter between sweeps (floors 0.45 torpedo / 0.38 sub).
- Re-checked after the fixes (Play Mode, host): clean scope with a contact, a blast clipped at the rim, no grain; BATTIK centred; helm stick leans right for (1,0) and away from the player for (0,1); `TorpedoAlarmLamps` Alarm = true while an American torpedo is out; a shot through the shader globals killed a torpedo; Torpedo tests 16/16 again. Tutorial: `MarkBegun("tutorial")` runs when it ends, so the first wave waits at least the 60 s gap after it. `TorpedoStation` sceneId 1556062866.
- Not proven: the "dodge from astern" rule holds only in an obstacle-free test at full speed with a held turn; at half speed (the start notch) the sim is always hit, and the canyon walls are ~7 m away — marked 🧪 in the GDD. A "Multiple NetworkManagers" warning appears after the sinking restart (same scene reload path as the oxygen burst).
- Status: committed; pushed with branch v0.19-sonar-torpedo

### 2026-11-28 22:54 (UTC+3) — Turan (Claude Code) — branch v0.19-sonar-torpedo — Counter-torpedo: torpedoes only from subs, red fire button, readable threats
- **Asked (user, screenshot):** "we took a torpedo hit but nothing showed on the scope — where did it come from?"; "there must be no torpedo without a ship: an American torpedo only comes from an American submarine; we can shoot both the torpedo and the sub"; "not right-click to fire: put a red button to the right of the stick and fire by pressing it".
- Cause of the unseen hit: the first wave was a lone torpedo spawned at the scope's edge, drawn as a tiny dim green dot (it faded between sweeps), and nothing showed afterwards which side it came from.
- Helpers: `unity:unity-cli` (Editor: setup, recompile, tests, Play Mode, captures), `unity-vfx-game-feel` (button feedback, scope read), `project-docs-update`. No new agent (small follow-up of the same task).
- Rules (`Torpedo/Logic/TorpedoBattle.cs`): waves are submarines only, 1 → 1 → 2 (6 s apart, ≥ 90° apart); every American torpedo is launched by a sub on the scope. `subHoldRange` 75 → 95 m (its torpedo then needs ~10 s; at 75 m it hit in ~8 s, too fast to talk through). `Assets/Settings/Gameplay/TorpedoConfig.asset` › battle.subHoldRange 75 → 95.
- Scope (`CRT_Sonar_Contacts.shader`, `SonarScopePresenter.cs`): American torpedoes red (hot dot, pulsing ring, long wake), subs larger and filled, glow floors 0.8 torpedo / 0.55 sub; a ring opens around every new contact (green sub, red torpedo); after a hull hit a red arc and pointer blink on the rim at the hit's bearing for 3 s (`_HitDir`).
- Fire button: new `Torpedo/TorpedoFireButton.cs` (IAimTarget: left-click = fire, cap press on every peer through `RpcFx`, red emission pulse when loaded, ember while loading, dark without power, small view kick). `TorpedoStation.CmdFire` now accepts any player within the joystick range (was: the stick holder only). Right-click fire removed from `TorpedoJoystickControl`; the grip's small button no longer moves (decorative). `PlayerMotor.cs` restored to HEAD (the `zoomLocked` flag is no longer needed).
- Setup `Editor/TorpedoStationSetup.cs`: builds the button (rebuilt on each run) and the material `Assets/Models/Helm/Materials/UP_torpedo_fire_button.mat` (URP Lit from UP_iron, base 0.62/0.06/0.04, smoothness 0.62, emission 1/0.12/0.06).
- Scene `Assets/Scenes/SampleScene.unity` (saved by the setup menu): `Helm_Torpedo_Joystick` › new child `Torpedo_Fire_Button` at local (0.115, 0.012, −0.030) with TorpedoFireButton (station = TorpedoStation) › `Fire_Button_Base` (Unity cylinder, scale 0.038/0.0045/0.038, UP_iron), `Fire_Button_Bezel` (cylinder 0.030/0.002/0.030, UP_dark), `Fire_Button_Cap` › `Fire_Button_Cap_Body` (cylinder 0.024/0.003/0.024) + `Fire_Button_Cap_Dome` (sphere 0.024/0.008/0.024, both UP_torpedo_fire_button), `Fire_Button_Plate` (cube 0.036/0.0015/0.013, UP_paper), `Fire_Button_Label` (TextMeshPro "PUSK", PT Mono, 0.085). Primitive colliders removed. Object-by-object check against HEAD: only these and the earlier TorpedoStation objects added; the submarine instance's overrides only reordered.
- Collider: runtime only — trigger BoxCollider fitted on `Torpedo_Fire_Button` at start (not saved). Rigidbody, prefab, ProjectSettings, packages: none.
- Checks: compile 0 errors; EditMode Torpedo 17/17 (new: waves are subs only; every American torpedo is launched by a sub); whole suite 0 failed. Play Mode host: the button sits right of the stick and glows (picture `Temp/torpedo/button_ready.png`); a sub's torpedo shows red with its new-contact ring next to the sub, TEMAS turns red (`scope10_red_torpedo.png`); `TorpedoFireButton.Click()` from beside the joystick fired through the Command and destroyed a sub; clicked by a player standing about 3 m away (by the sonar) nothing was fired (range check). Not tested: the hit-direction arc in a picture (hits came faster than the captures), the click with a real mouse, two players.
- Status: committed; pushed with branch v0.19-sonar-torpedo

### 2026-11-28 23:33 (UTC+3) — Turan (Claude Code) — branch v0.19-sonar-torpedo — Bigger fire button, slower American torpedoes, longer fire gap, no hit text
- **Asked (user):** enlarge the red button; American torpedoes 70 % slower; the time to the next American launch 100 % longer; no "TORPİDO İSABETİ" text on a hit (shake and blast sound are enough).
- Code: `TorpedoBattle.cs` enemyTorpedoSpeed 9 → 2.7, subFireInterval 15 → 30, enemyTorpedoLife 45 → 100 (so a slow torpedo can still cross the scope); `TorpedoPresenter.cs` hull-hit `StationInteractor.Flash` removed; `TorpedoFireButton.cs` travel 0.0035 → 0.005; `TorpedoStationSetup.cs` button ~1.6× (base Ø 0.062, cap Ø 0.040, plate 0.052, label 0.12) at local (0.120, 0.012, −0.025); tests adjusted to the slower torpedo.
- Asset: `Assets/Settings/Gameplay/TorpedoConfig.asset` › battle.enemyTorpedoSpeed 9 → 2.7, enemyTorpedoLife 45 → 100, subFireInterval 15 → 30.
- Scene `SampleScene` (setup re-run, saved): `Helm_Torpedo_Joystick/Torpedo_Fire_Button` rebuilt with the larger parts above. No collider/Rigidbody/ProjectSettings change.
- Checks: Torpedo tests 17/17; Play Mode host: bigger button seen, a hull hit shows no text (shake only), the red hit arc shows on the scope rim. Note: at 2.7 m/s the torpedo is slower than the submarine at half speed (3 m/s), so outrunning one from astern is easy now. Not tested: two players.
- Status: committed; pushed with branch v0.19-sonar-torpedo

### 2026-11-28 23:47 (UTC+3) — Turan (Claude Code) — branch v0.19-sonar-torpedo — Our torpedo runs visibly from the boat at 3× their speed; blast sound by distance
- **Asked (user):** our shot felt like it "fell from the sky"; it should leave our boat at once and be seen running to the target; our torpedo three times the American one's speed; the blast sound of our hits should change with distance.
- Code: `TorpedoBattle.cs` ownSpeed 80 → 8.1 m/s (3 × 2.7), new `ownFuseRadius` 6 m (it also blows up next to an American contact on the way, so a head-on torpedo is met before the aim point; added to keep moving targets hittable at the slow speed); `CRT_Sonar_Contacts.shader` our torpedo has a larger head and a green wake back towards the boat; `TorpedoSound.cs` `PlayBlast(distance)` mixes a near (bright crack) and a far (muffled, deep) boom on four own sources, volume 1 → 0.28 and pitch 1.08 → 0.78 with distance; `TorpedoPresenter.cs` blast delay 0.05–0.4 s by distance. Tests: 2 new (own torpedo leaves the boat at 3× speed; meets a head-on torpedo on the way), timings adjusted.
- Asset: `Assets/Settings/Gameplay/TorpedoConfig.asset` › battle.ownSpeed 80 → 8.1, + ownFuseRadius 6. Scene, prefab, collider, Rigidbody, ProjectSettings: none.
- Checks: Torpedo tests 19/19; whole EditMode suite 0 failed. Play Mode host: our torpedo seen running from the centre to the sub (`Temp/torpedo/scope13_own_run.png`); one blast destroyed the sub and the torpedo it had just launched. Sounds not listened to by ear; two players not tested.
- Status: committed; pushed with branch v0.19-sonar-torpedo

### 2026-11-29 00:04 (UTC+3) — Turan (Claude Code) — branch v0.19-sonar-torpedo — Torpedo battle in the sonar's own frame
- **Asked (user):** while our boat moves, the crosshair's spot and where our torpedo arrives drift apart; keep the enemy subs fixed on the sonar (moving with us) so the first and last aimed spot are the same.
- Code: `TorpedoStation.cs` runs the battle with our boat fixed at the origin, bow up (`SubPos` = 0, `SubHeading` = 0); `WorldToScope` = position / range; the `drive` link (SubmarineDrive) removed; `Editor/TorpedoStationSetup.cs` no longer sets it. Logic and shader unchanged.
- Scene `SampleScene` (setup re-run, saved): `TorpedoStation` › TorpedoStation › `drive` field gone (serialized link dropped). No other scene, prefab, collider, Rigidbody or ProjectSettings change.
- Design effect: turning or speed no longer makes a torpedo miss (GDD rule marked ⛔, told to the user).
- Checks: Torpedo tests 19/19. Play Mode host: our boat sailed 13 m (31.4 → 44.5) and the American sub stayed at the same scope point (−0.730, 0.306); the crosshair stayed on it; our shot met the sub's torpedo on the way (contact fuse). Two players not tested.
- Status: committed; pushed with branch v0.19-sonar-torpedo

### 2026-11-28 22:20 (UTC+3) — Mahmut Berk Yaman (Claude Code) — branch v0.19-ocean-map — New ocean map, compass lamps, sea floor life
- Asked: a new map where every route reaches the one exit (7–10 min, the branches Claude's design); the only guidance "go north": K/G/D/B letters and small blinking lamps on the helm sonar screen frame (K green, D/B yellow = turn that way, G red); brighter but still dark ocean, sand floor, seagrass, kelp the submarine passes through, glowing corals lighting the way, rocks after real ocean photos with a PS1 mix; rebuild the map. All open questions answered "as recommended". Mid-task (user screenshot): remove the top/left/right middle bolts and the "GAS-1" legend, letters right beside their lamps.
- Helpers: `level-designer` agent (layout: production/levels/ocean-map/layout.md), `unity-editor-mcp` skill (Unity CLI), web search for canyon/coral/kelp references; advisor review. `level-rules`/`level-testing` were not loaded: their checks (contact, routes) were done with scripts below.
- Added: `Assets/Scripts/Submarine/SonarCompass.cs` (the four lamps, heading → lamp with 5° hysteresis, blink rates, dark without power); `Assets/Environment/Underwater/Editor/UnderwaterWorldBuilder.Flora.cs` (seagrass meadows, kelp groves, bamboo/tube/fan corals, 275 small cyan/green coral point lights, all in world group `Flora`); `UnderwaterWorldBuilder.Features.cs` (rock arches; ridge support kept but no ridge placed); materials `M_Env_Seagrass`, `M_Env_Kelp`, `M_Env_CoralCyan`, `M_Env_CoralGreen`, `Assets/Models/Helm/M_Helm_CompassLamp.mat`; `production/levels/ocean-map/` (layout, lamp picture).
- Changed code: `SonarMapScreen.cs` (headingUp default true → false; `power` field; tube collapses to a line and goes dark on a power cut, warms up on return; camera off while dark); `CRT_Helm_Sonar.shader` (+_PowerScale, _PowerFlash, _PowerLevel); `SubmarineDrive.cs` (collisionSkipGroups default + "Flora"); `Lit_Env_Underwater.shader` (+_SWAY seaweed sway and hull push in world space, emission mask/breathing, _Cull/_TwoSided, PS1 vertex snap _SnapRes, same in every pass); `UnderwaterWorldBuilder.cs` (water colours ×1.6, AmbientWorld 2 → 2.6, sand material 0.33/0.36/0.31 → 0.80/0.72/0.54 with greyer ambient, PS1 snap 480×270 on rock/sand/plants, searchlights 28 → 36, range 52 → 58, pitch 7° → 10°, Bow_Wide_Fill 6.5 → 8, 20 → 24 m, pitch 2° → 6°, layered rock beds in shape and tone, start trench ends at the network floor, sand ripples); `UnderwaterWorldBuilder.Network.cs` (new NetNodes/NetEdges/CorrectRoute from the layout, OW2/OE2 as small clearings r 22, 3 arches (the layout's 2 ridges dropped), SeabedY −12 → −6.5, floor mounds 0.8 → 0.5 m, clearing boulders seated on the sand and kept out of passage mouths, fish schools 3.5–9 m above the sand, shared FloorHeight, seabed tiles 2.5 → 2 m cells, station legs 3 → 4 m reaching 1 m into the sand, calls BuildFlora/BuildArches); `Assets/Models/Helm/Source~/build_helm_sonar_screen.py` + re-exported `Helm_Sonar_Screen.fbx` (bezel bolts on the four straight sides and the "GAS-1" legend removed).
- Changed settings: `Assets/Settings/Gameplay/SubmarineDriveSettings.asset` › minDepth −8 → −3.6 (the hull never grinds the raised sand; the old floor was 4 m lower).
- Corals are baked into 376 chunk meshes (40 m cells, cyan/green) instead of 3015 renderers.
- Rebuilt (Tools/Under Pressure/Build Underwater World): `Env_UnderwaterWorld.prefab`, `Env_UnderwaterWorld_Meshes.asset`, `Env_CanyonMap.asset`, `Env_SubExterior.prefab`, `M_Env_UnderwaterSky.mat`, the `M_Env_*` materials (new shader properties). Rebuilt `Env_SeabedAtmosphere.prefab` (Tools/Under Pressure/Build Seabed Atmosphere; per new map node). `Env_Underwater_VolFx.asset` and the TMP font atlases / `UP_o2_steam.mat` came out changed with no real change and were reverted.
- Scene `SampleScene.unity`: `Station_Helm/…/Helm_Sonar_Screen` › + `SonarCompass` (drive, power, lamps K D G B, northHalfAngle 35); `Helm_Sonar_Screen › SonarMapScreen` › headingUp true → false, power (none → PowerFuseStation); `Sonar_Screen_Frame` › + child `Sonar_Compass` (4 TMP letters under `Sonar_Compass_Labels`, PT Mono, cream; 4 lamp domes on M_Helm_CompassLamp, 4 dark bezels; no colliders); `Sonar_Screen_Legend_Text` gone with the FBX; `ShipPower › textRootNames` + "Sonar_Compass_Labels"; `SubmarineDrive › collisionSkipGroups` (Life, Env_Underwater_Volume → + Flora). Env_UnderwaterWorld / Env_SeabedAtmosphere instances follow their prefabs. No Rigidbody, collider or ProjectSettings change (the submarine's runtime collision scene skips `Flora`; arches and the new floor collide like rock and sand).
- Checks: compiles, shaders 0 errors. Route proof on the built map: 9 start→station routes, 1305–1453 m, no dead ends, no southward stretch (worst 53° off north), red lamp share 0. Play Mode, 60 fps replay of the real drive along all 9 routes at Half: level — all reach the station in 7.1–7.9 min, 0 touching frames, max overlap 0.000 m; deepest (−3.6) — all reach, 0 touching; highest (+5) with nose-down when blocked — all reach in 7.6–8.7 min, longest stall 1 s. The two layout ridges failed this (a deep hull wedged its stern nosing up) and were removed; boulders in passage mouths slowed the deep run and were moved out. Lamp choice per heading tested (K ≤35°/≤40° held, D/B, G ≥120°); in play the K lamp blinks green; forced power cut: tube level 0 and all lamps dark, back on return. Seating: 3015 corals (checked before baking, same placement), 164k seagrass roots, 2766 kelp roots, 34 clearing rocks — 0 floating; station legs 0.7–1.1 m into the sand; arch pillars below the floor; fish schools clear of the sand. Frame (Editor, Play): 371–551 draw calls, GPU 2.8–3.1 ms, main thread 12–18 ms (Editor overhead included); PC renderer is Forward+ (no per-object light cap). Pictures from the cabin and bow along the route. Not checked: two peers, sway/hull push by eye in motion, the intro's exterior shot with the new rock beds, a build. Helpers not used: `level-rules`/`level-testing`, `art-director`, the Blender skills (rocks and plants are generated in the builder, not modelled).
- Not done (hand-off): the "KURTULDUNUZ" end screen at the station, the tutorial compass line (text in MAIN_GDD), the handbook note (the handbook has no pages yet).
- Status: uncommitted
- Update 2026-11-28 23:09 (UTC+3) (user: no station at the end; the corridor narrows, the canyon ends in an endless ocean; the submarine then surfaces and a cutscene starts — to be made): `CanyonMapData.cs` (+ NodeKind `Waypoint`; `Station` now means the exit); `UnderwaterWorldBuilder.Network.cs` (station G replaced by waypoints X1–X3 and the ocean node G r 230 at (0, 1542); exit passages half 10 → 8 → 6.5; the ocean has no ring of rock and no station (BuildStation kept unused); `OceanFall`: the floor drops 55 m over ~70 m past the canyon's end; the arch moved from CN–G to X1–X2; everything from CM2 north moved 45 m south with the via points rescaled); `UnderwaterWorldBuilder.Flora.cs` (no corals or seagrass out on the ocean slope). Rebuilt world, map asset and seabed atmosphere; scene saved. The world prefab no longer has `Station/Station_Goal`.
- Checks after the change: route proof 9 routes, no dead ends, no southward stretch (worst 60° off north), no red; Play Mode replay to 20 m into the ocean: level 7.4–8.2 min, deepest (−3.6) 7.4–8.2, highest (+5, nose down at arches) 7.6–9.1, 0 overlap; seating 0 floating (seagrass, kelp, clearing rocks). Pictures: `production/levels/ocean-map/` (narrowing corridor, ocean exit).
- Not done (hand-off): the slow automatic surfacing in the ocean and the cutscene at the surface (they replace the "KURTULDUNUZ" screen); the tutorial compass line; the handbook note.
- Status: uncommitted

### 2026-11-29 00:04 (UTC+3) — Mahmut Berk Yaman (Claude Code) — branch v0.19-ocean-map — Surfacing, detection height, retro levers, solid canyon walls, glow vines, life along the way
- Asked: automatic, fairly fast surfacing after the narrow corridor (cutscene to programmers); a hard detection-height penalty (module, module, 4–5 torpedoes, 7–8 torpedoes, 10 s apart); lever explanations and PS1/retro levers with the fuse panel's font, no overflowing text; no gaps or one-sided walls/rocks; life all along the route, big fish crossing; glowing vines on walls and rocks that twinkle like underwater fireflies.
- Helpers: `unity-editor-mcp` skill (Unity CLI), Blender (lever and sonar-frame scripts); no other agent/skill fitted (UI and gameplay changes are small and follow the existing patterns).
- Added: `Assets/Scripts/Submarine/DetectionAlert.cs` (server; stages, module breaks via WireCabinetStation.ServerForceFault / PowerFuseStation.ServerShortCircuit / RadioSonarStation.ServerForceRotate, `TorpedoVolley(int)` event, SyncVars stage/lastVolley), `Assets/Scripts/Submarine/HelmLeverReadout.cs` (LCD readouts), `Assets/Environment/Scripts/GlowPulse.cs` (breathing/blinking lights), `Assets/Environment/Underwater/Editor/UnderwaterWorldBuilder.Vines.cs` (437 vines, ~4.4k berries, 145 lights; backface-aware rays onto the rock), materials `M_Env_GlowVine`, `Assets/Models/Helm/M_Helm_LeverScale_{Grey,Green,Amber,Red,Teal,White}.mat`, `M_Helm_LeverLCD.mat`, `M_Helm_LeverCap_{Orange,Yellow}.mat`.
- Changed code: `SubmarineDrive.cs` (+ SyncVars `surfacing`, `surfaced` with hook, `Surfaced` event; past the canyon's end by surfaceTriggerPastRim the controls are ignored, nose up, forward 1.5 m/s, rise ramps to 3.5 m/s up to surfaceHeight 34; top limit maxDepth → surfaceHeight while surfacing); `SubmarineDriveSettings.cs` (+ detection, surfacing, hint texts, notch names); `PlayerInteractor.cs` (helm hint under the crosshair while aimed/held; detection warning text per stage); `CrosshairHUD.cs` (+ blinking warning line with a synthesised beep, `SetWarning`; prompt 600×40 → 1000×80 wrapping); `CanyonMapData.cs` unchanged here; builders: `UnderwaterWorldBuilder.Network.cs` (CliffLift canyon sides up to a ~21 m rim plateau behind the rocks, CanyonGroundMesh rock/sand colouring, back rock rows dropped, more schools, passage jellyfish and 2–3 m fish), `UnderwaterWorldBuilder.cs` (rock material two-sided, start section canyon sides, 2 bow-crossing big fish groups travelling with the boat), `UnderwaterWorldBuilder.Flora.cs` unchanged except earlier; `Assets/Models/Helm/Source~/build_helm_levers.py` rewritten + `Helm_Levers.fbx` re-exported (same object names and pivots; printed words as Blender text in the fuse labels' font).
- Rebuilt: world prefab, meshes, map asset, seabed atmosphere (menus as before). Settings asset gets the new fields on next save (defaults in code).
- Scene `SampleScene.unity`: `SubmarineDrive` › + `DetectionAlert`; `Helm_Levers` › + `HelmLeverReadout` (speed/depth TMP texts); `Lever_SKOR/DIFF` › `_Base` materials (UP_rubber, UP_iron, UP_ink, scale colours, LCD), `_Arm` materials (cap, UP_iron, UP_rubber), `*_Text` meshes UP_cream, + `Readout_SKOR/DIFF` (TMP VT323); old `Lever_*_Legend_Text` gone with the FBX. No collider, Rigidbody or ProjectSettings change.
- Checks (Play Mode host, 60 fps replay): all 9 routes reach the ocean at level 7.4–8.2 min, deepest (−3.6) 7.4–8.2, highest (+5, nose down at arches) 7.9–9.1, 0 overlap with the new canyon sides. Surfacing: starts ~12 m into the ocean, at the surface (34 m) after ~11 s, `Surfaced` event fired. Detection at +4.5: stage 1 wire fault at once, stage 2 power cut +10 s, stage 3 five torpedoes, then 7–8 every 10 s; warning shown on screen (picture); back down → stage 0, warning off. Seating 0 floating; vines laid on the visible rock (picture). Wall view from the highest point: solid. Console: no errors.
- Not done (hand-off): the ending cutscene (listen to `SubmarineDrive.Surfaced`), torpedoes (listen to `DetectionAlert.TorpedoVolley`), the tutorial's compass line, the handbook note. Not checked: two peers, a build.
- Status: uncommitted

### 2026-11-29 00:52 (UTC+3) — Mahmut Berk Yaman (Claude Code) — branch v0.19-ocean-map — Crew handbook with an illustrated cover
- Asked: turn the open book on the manual shelf into a gameplay handbook with a cover picture like the user's reference (U.S. Navy operations manual), mixed with our cabin design; leave the page content for the programmers.
- Changed (new assets, `Assets/Models/CrewManual/`): `Source~/ref_cover.webp` (the user's reference), `Source~/paint_crew_manual.py` (PIL painter: reference graded to the cabin palette, old title and banner painted over with canvas, new title "CREW HANDBOOK / SUBMARINE OPERATIONS MANUAL", "HULL 0417 · ED. 1962", red "RESTRICTED · CREW USE ONLY" banner; binding atlas with back label, spine title and page edges), `Source~/BuildCrewManual.cs` (Editor builder, run with `unity command script run`; Blender is not on this machine), `Textures/T_CrewManual_Cover.png`, `Textures/T_CrewManual_Binding.png` (Clamp, 1024, mips), `Materials/UP_manual_cover.mat`, `UP_manual_binding.mat` (copies of UP_canvas, URP Lit, new base map), `Meshes/CrewManual_Meshes.asset` (6 meshes), `Decor_CrewManual.prefab` (Back_Board, Spine, Page_Block, Page_Content = blank UP_cream first page for the programmers, Cover_Hinge (pivot on the spine's top edge; rotate local Z 0 → 180 to open) › Front_Board, Corner_Caps (UP_iron)). 0.44 × 0.44 × 0.058 m. No colliders, no scripts.
- Scene `SampleScene.unity`: + `Decor_CrewManual` (prefab instance, scene root) position (1.621, 1.041, -2.020), rotation (0, 93, 0), seated on `ManualDesk_Shelf` top (y 1.041, measured); `UnderPressure_Submarine › … › Manual_and_Orders_Station › Operating_Manual` active true → false (prefab override; the old open book and its pages are kept in the model, just hidden). The Editor was in Play Mode; stopped it (user's OK) before placing. No collider, Rigidbody, ProjectSettings or package change. The scene file already held earlier uncommitted work, so its diff is large.
- Docs: `MAIN_GDD.md` (Oynanış döngüsü ve kontrol kılavuzu: the handbook's look, 🟡; Değişiklik geçmişi), `CURRENT_STATE.md`.
- Checks: book bounds inside the shelf (x 1.388–1.854 of 1.290–1.960), bottom on the shelf top; hinge at 90° lifts the cover top 1.099 → 1.531; pictures `production/props/crew-manual/shot_a_closed.png`, `shot_b_front.png`, `shot_c_close.png`. Note: an off-screen camera render right after a change shows the previous state, so render twice.
- Not done (hand-off): the page content and opening the book in play (programmers: put pages on `Page_Content`, swing `Cover_Hinge`). Not checked: two peers, a build.
- Status: uncommitted

### 2026-11-29 01:44 (UTC+3) — SefaSelim (Claude Code) — branch v0.21-merge — Merge v0.19 + v0.20; wheels around the hatch, exit by left mouse with a bar; recorded radio voices
- **Asked (user):** volume wheels turn the other way and sit around the door's middle wheel; the big wheel exits with the left mouse button held (not E) and a small progress bar shows near the crosshair; new branch, merge v0.19-sonar-torpedo then v0.20-ocean-map-handbook without data loss; replace the radio voices with the team's own recordings; test, push the branch.
- Branch: `v0.21-merge` from `v0.18-merge` (dcadf2c..f51e89d); the uncommitted wheel work was stashed before the merges and restored after.
- Merge 1, `origin/v0.19-sonar-torpedo` (2a7d9f1, Turan; base 4e43c39) → 2f8f151. Scene object by object: 354 identical, 141 ours only, 39 theirs only, 12 deleted by us (old chalk panels, unchanged by them), roots union; 0 dangling references. Code merged without conflicts. Docs: both sides kept, GDD history sorted by time. Index files: ours, rebuilt after.
- Merge 2, `origin/v0.20-ocean-map-handbook` (3757a09, Mahmut; base 4e43c39) → 566c5e6. Scene: 344 identical, 180 ours only, 77 theirs only; theirs deleted the old `Env_SeabedAtmosphere` instance (9196794833776382614) and added the rebuilt one, so the old id was also removed from SceneRoots; submarine prefab instance 303491388 taken from theirs (our side had only re-sorted its modification list: 0 entries differ from base). 603 objects, 38 roots, 0 dangling references.
  - `PlayerInteractor.cs`: kept our `SetHelmLabel` and their `UpdateWarning` (detection-height warning); their helm hint lines (`HintFor` → `SetPrompt`) are not shown (user decision 2026-11-28: no instruction lines at the crosshair); the hint strings stay in `SubmarineDriveSettings`.
  - `CrosshairHUD.cs`: kept our label/crosshair code and added their blinking top-of-screen warning with beep (`SetWarning`, `MakeBeep`).
  - `MAIN_GDD.md`: the game summary paragraph was in both versions; kept one with our name (Project Silent) and their timing (7–10 min).
- Data-loss check: every file changed only by v0.19 (39) or only by v0.20 (116) is byte-identical to that branch; every file changed only by us (156) is unchanged.
- Wheels: `VolumeHandwheel.cs` direction reversed (counter-clockwise as seen = louder, like a valve; the wheel still follows the crosshair). `CabinSettingsSetup.cs`: the three wheels sit on the hatch door around its wheel at radius 0.43 m, angles 135° / 15° / 255° (clear of the diagonal latch rods), depth from a ray onto the door (z −4.172) + 4.5 cm. `ExitHandwheel.cs` is now an IAimDragTarget: hold the left mouse button (via StationInteractor) instead of E; it fills `CrosshairHUD.SetProgress` (new: 76 × 5 px yellow bar 40 px under the crosshair on a dark track, hidden at 0).
- Scene `SampleScene.unity` › `Cabin_Settings` › `Volume_Wheel_Sfx` (−1.02, 1.66, −4.303 → −0.30, 1.38, −4.127), `Volume_Wheel_Music` (−1.02, 1.34 → 0.42, 1.19, −4.127), `Volume_Wheel_Voice` (−1.02, 1.02 → −0.11, 0.66, −4.127) and their shafts (rebuilt by `Run(true)`). No Rigidbody/collider saved (aim boxes are runtime only). Prefabs, ProjectSettings: none.
- Voices: the team's recordings (`New/telsiz_rus/…/*.ogg`) are Ogg **Opus**, which Unity cannot import (the Editor hung on `TUT_99.ogg` until the user restarted it). Converted with ffmpeg 9.0.2 to 44.1 kHz mono 16-bit WAV, loudness −16 LUFS / −1.5 dBTP, written over `Assets/Audio/Tutorial/Voice/TUT_*.wav` (same GUIDs, so `TutorialConfig` links are unchanged). User: the "- 2 / - 3 / - 4" files are continuation parts, joined in order with 0.25 s gaps: TUT_00 (+ -2) 11.5 s, TUT_M0 (+ -2, -3) 15.6 s, TUT_R0 (+ -3, -4) 21.7 s, TUT_W0 (+ -2) 12.8 s, TUT_W1 (+ -2) 9.1 s. The "mükerrer" duplicates were dropped. The Opus originals moved to `Assets/Audio/Tutorial/Voice/Source~/telsiz_rus_ogg/` (36 files, not imported); the `New/` folder was removed from Assets. Five torpedo lines ("Torpido textleri …") converted to `Assets/Audio/Torpedo/Voice/Torpido_textleri_*.wav`; nothing plays them yet.
- Checks: compile 0 errors after both merges; scene opens (38 roots, Cabin_Settings, Env_SeabedAtmosphere, Tutorial, SubmarineDrive present; torpedo scope builds). Play Mode (host): intro ends at 62.4 s; tutorial starts with the new clips (TUT_00 11.52 s, TUT_R0 21.69 s, TUT_99 13.06 s); SFX wheel from 50 %: 60° counter-clockwise → 70 %, 120° clockwise → 30 %; exit hold: bar 66 of 76 px after 2.2 s, then "[Exit] … leaving the game" and Play Mode stopped; door render shows the three wheels around the hatch wheel; console 0 errors.
- Not tested: real mouse/keyboard input (driven through the same code paths), listening to the new voices, two players (torpedo and map features from the merged branches were not played through).
- Status: committed; pushed with branch v0.21-merge

### 2026-11-29 02:21 (UTC+3) — SefaSelim (Claude Code) — branch v0.21-merge — Events spaced apart; slower American torpedoes; brief red warning
- **Asked (user):** events land on top of each other too often: keep them random within their ranges and about as frequent, but not together; the American submarine fires 1.5× less often; the red warnings stay up and beep too much (over the Morse signal): show once for 1–2 s, quieter beep.
- `Assets/Scripts/Events/Logic/MandatoryEventGate.cs`: + running events (`SetActive(id, running, now)`), + calm after the last running event ends (random `calmMin..calmMax`, drawn at every end), `CanBegin(now, id)` = start gap passed AND calm passed AND no other event running. The old start-gap behaviour is unchanged when nothing reports running.
- `Assets/Scripts/Events/MandatoryEventDirector.cs`: + `calmMinSeconds` 15, `calmMaxSeconds` 35 (scene object keeps `minGapSeconds` 60; new fields use the code defaults, not saved in the scene), + static `SetActive`. Stations report running events every server frame: `PowerFuseStation` (power out), `WireCabinetStation` (fault active), `TorpedoStation` (wave active). The radio code change stays instantaneous.
- Torpedo: `TorpedoBattle.cs` default and `Assets/Settings/Gameplay/TorpedoConfig.asset` › subFireInterval 30 → 45 s.
- `Assets/Scripts/UI/CrosshairHUD.cs` › `SetWarning`: a warning shows only when it first appears or changes, blinks for `warningShowSeconds` 2 s with one beep, then hides even if the condition lasts; beep volume 0.35 → 0.16 (`warningVolume`); no repeated beeps (the `beepEvery` argument is kept but unused). Callers unchanged (`PlayerInteractor.UpdateWarning`).
- Tests: `Assets/Tests/EditMode/Power/MandatoryEventGateTests.cs` + 5 (running event blocks others, calm after end, calm drawn in range, two running events, repeated SetActive). EditMode 259/259 passed.
- Play Mode (host): tutorial skipped, wire fault forced at 86.4 s and the power cut made due → "[Events] 'power-cut' is due but waits"; wires fixed at 99.5 s → "calm for 28 s"; the power cut started at 146.4 s (60 s after the wire fault's start). Warning: shown 2.00 s with one beep at volume 0.16, the same text sent again did not show it again. Console: no new errors.
- Scene, prefabs, ProjectSettings, Rigidbody, colliders: none.
- Not tested: a full 7–10 minute run to watch the real event mix; two players.
- Status: committed; pushed

### 2026-11-29 02:39 (UTC+3) — SefaSelim (Claude Code) — branch v0.21-merge — Hidden event autopilot; intro voice level; new subtitles; joystick like the wheel; bigger fire button; torpedo warning
- **Asked (user):** a light, hidden autopilot toward the nearest passage while an event runs, back to manual the moment it ends; the intro's Russian voice as loud as the radio; the corrected Turkish subtitles (table); the torpedo joystick should not lock the view (same logic as the wheel); the fire button twice as big, symmetric beside the joystick, with a larger base; the "TORPİDO ATEŞLENDİ" warning got stuck.
- Autopilot: new `Assets/Scripts/Submarine/HelmAutopilot.cs` (nearest passage centre line from `CanyonMapData.edges`, a point `autopilotLookAhead` 14 m ahead in the bow's direction, extra turn = heading error × `autopilotGain` 0.6, clamped to `autopilotMaxTurn` 4 °/s, scaled by speed; target refreshed every 0.2 s). `SubmarineDriveSettings.cs` + `autopilotDuringEvents`, `autopilotMaxTurn`, `autopilotGain`, `autopilotLookAhead` (code defaults; the settings asset does not list them yet). `SubmarineDrive.cs`: `[SyncVar] eventAssist` (server: `MandatoryEventDirector.AnyRunning`), the extra turn is added in `Integrate` (server and client prediction alike), not while surfacing or held; the wheel and the bank/lean do not show it; `AutopilotActive` for checks. `MandatoryEventDirector.AnyRunning` added. Scene `SampleScene.unity` › SubmarineDrive › SubmarineDrive › eventAssist (new SyncVar field, false).
- Intro voice: `Assets/Audio/Intro/Voice/VO_01–11.wav` loudness-normalised with ffmpeg (loudnorm I −16 LUFS, TP −1.5 dB, 32 kHz mono kept): −22.2…−23.8 → −15.0…−16.2 LUFS, the same as the radio lines (−15.6/−15.7).
- Subtitles: `Assets/Audio/Tutorial/Voice/TUTORIAL_LINES.md` 22 lines replaced with the user's texts (verbatim, including "solar sistemi"); `TutorialSetup` re-run → `TutorialConfig.asset` subtitles. `TutorialPresenter.cs`: long subtitles are split at sentence ends into pages of ≤ 120 characters, each shown for its share of the clip (TUT_R0: 5 pages). New `Assets/Audio/Torpedo/Voice/TORPEDO_LINES.md` with the two torpedo subtitles (lines not used yet).
- Joystick: `TorpedoJoystickControl.cs` no longer sets `lookLocked`; tilt = crosshair point on the stick's base plane relative to the grab point, along the plane's forward (bow) and right axes, ÷ `metersForFullTilt` 0.12 m (new `TorpedoConfig` field; `pixelsForFullTilt` kept, unused). `TorpedoJoystick.cs` + `BaseUp`.
- Fire button / module: `Assets/Models/Helm/Source~/build_helm_torpedo_station.py` › plate 0.34 → 0.40 m, stick, housing, flange, boot seat and TORPEDA legend moved to Blender x +0.095 (Unity −0.095), corner screws follow the plate; re-exported `Helm_Joystick.fbx` (the other two FBXs the script writes were restored from git, unchanged). `TorpedoStationSetup.cs` › button at local (0.095, 0.008, 0.018) (was 0.12, 0.012, −0.025), scale 2, base 1.3× wider, PUSK plate at −0.0475; rebuilt in the scene: `SampleScene.unity` › Helm_Torpedo_Joystick › Torpedo_Fire_Button (rebuilt; no colliders saved).
- Warning: `SubmarineDriveSettings.detectionTorpedoWarning` "TORPİDO ATEŞLENDİ ×{0}! — HEMEN DALIN" → "TORPİDO ATEŞLENDİ! — HEMEN DALIN" (the volley count changed every 10 s, so the warning and its beep came back every 10 s while high). Reproduced in Play Mode first: stages 1–8 over 70 s, warning re-shown at stages 3, 4, 6, 8.
- Checks: compile 0 errors; Play Mode (host): wheel at 0 after turning to 40°, wire fault forced → assist on, heading 39.95 → 22.35° over 25 s, after the fix assist off and heading held 22.32°; joystick 6 cm forward on its plane → tilt (0, 0.5), 20 cm right → (1, 0); TUT_R0 subtitle 5 pages (68/83/51/102/37 chars); console 0 errors. Render of the new module: stick left, button right, symmetric.
- Not tested: real input on the joystick, a full run with the autopilot near junctions, listening to the louder intro voice, the paged subtitles on screen.
- Status: committed; pushed

### 2026-11-29 03:12 (UTC+3) — SefaSelim (Claude Code) — branch v0.22-autopilot-wheel — Autopilot turns the wheel; subtitle pages timed to the voice
- **Asked (user):** on a new branch: the autopilot should move the wheel too, touching the wheel takes it out of autopilot, and it should not turn suddenly but plan the way and turn slowly toward it; also the radio subtitles run ahead of the speech.
- Branch `v0.22-autopilot-wheel` from `v0.21-merge` (1de1f67).
- `HelmAutopilot.cs` rewritten: returns a wheel goal (heading error to a point `autopilotLookAhead` 22 m ahead on the nearest passage × `autopilotGain` 2.5, clamped ±`autopilotMaxWheel` 70°); the aim point is refreshed every 0.25 s and eased (2.5/s), and the current passage is kept unless another is 2 m nearer (no jumps at junctions). `SubmarineDriveSettings.cs`: `autopilotMaxTurn` removed, + `autopilotMaxWheel`, `autopilotWheelRate` 30 °/s; gain 0.6 → 2.5, look-ahead 14 → 22 m (code defaults).
- `SubmarineDrive.cs`: the hidden extra turn in `Integrate` is gone; new server `ServerAutopilot` (before Integrate) moves the `wheel` SyncVar toward the goal at `autopilotWheelRate` while a mandatory event runs and `helmOwner == 0`; a player taking the wheel sets `autopilotCancelled` until the event ends; when the event ends the wheel eases back to 0 unless a player holds it (or took over). `eventAssist` now means "autopilot steering". Every peer sees the wheel turn (it is the synced wheel).
- Subtitles: `TutorialConfig.Line` + `pageTimes`; `TutorialConfig.SplitPages` (moved from the presenter, 120 chars); `TutorialSetup` finds pauses in each clip (20 ms RMS below 22 % of the 80th-percentile level for ≥ 0.15 s) and moves each length-based page break to the nearest pause; `TutorialPresenter` uses them. Setup re-run: 6 lines timed (e.g. TUT_R0 pages at 3.3 / 10.1 / 12.5 / 19.4 s, length-based 4.3 / 9.6 / 12.8 / 19.3). `TutorialConfig.asset` updated; scene `SampleScene.unity` only a TMP style hash re-serialised.
- Checks: compile 0 errors; Play Mode (host; the first try started during a script reload and threw in unrelated presenters — restarted cleanly, no errors): heading 35.7° with the wheel at 0 → wire fault forced → wheel −70 then easing −56, −21, −10, −5, −3 as the heading came back to −8° (the passage); `helmOwner` set → "a player took the wheel: autopilot off until the event ends", wheel left where it was, still off after letting go; event fixed → stays manual.
- Not tested: real player grab with the mouse (simulated via helmOwner), a whole run through junctions, the subtitle timing by eye.
- Status: committed; pushed (new branch)

### 2026-11-29 02:58 (UTC+3) — Mahmut Berk Yaman (Claude Code) — branch v0.21-merge — Icon and splash-logo prompt references
- Asked: screenshots and an AI image prompt (ChatGPT, Gemini) for a PS1/retro, slightly Soviet app icon (submarine seen bow-on) and a title logo for the splash screen.
- Changed (new, `production/icon-refs/`): `1_denizalti_onden.png` (bow-on render of `UnderPressure_Submarine.blend` in background Blender; the .blend was not saved), copies of `Gemi.png` (`2_denizalti_yandan.png`), `ocean-map/branch_from_cabin.png` (`3_oyun_ici_kabin.png`) and `Denizaltici.png` (`ek_sovyet_denizaltici.png`); `PROMPT.md` (icon prompt, title-logo prompt, textless fallback).
- No scene, prefab, asset or ProjectSettings change. No GDD change (no design decision yet).
- Status: uncommitted

### 2026-11-29 03:01 (UTC+3) — Mahmut Berk Yaman (Claude Code) — branch v0.21-merge — Icon prompt without the game submarine
- Asked: the generated icon copied the game submarine, whose unfinished exterior must not be the reference.
- Changed: `production/icon-refs/PROMPT.md` prompt A now uses only the user's silhouette logo, with a stronger PS1 style; the game renders in that folder are no longer used by it.
- User decision: the icon is not based on the in-game submarine model. No scene, asset or ProjectSettings change.
- Status: uncommitted

### 2026-11-29 03:10 (UTC+3) — Mahmut Berk Yaman (Claude Code) — branch v0.21-merge — Icon candidate touched up by script
- Asked: the star on the generated icon looked like a sticker; the generator also turned the foam into bricks.
- Changed (new): `production/icon-refs/ikon_v1.png` (2000x2000) from the user's latest generated image: smaller faded star painted on the tower, pixel foam instead of the bricks, dark blob left of the hull removed. Checked at 32/48/64/128 px. Source kept as `ikon_kaynak.jpg`, script `fix_icon.py` (`python fix_icon.py ikon_kaynak.jpg ikon_v1.png`); `PROMPT.md` title-logo prompts now ask for the diagonal bands instead of rays.
- Not added to Unity yet; no scene, asset or ProjectSettings change.
- Status: uncommitted

### 2026-11-29 03:13 (UTC+3) — Mahmut Berk Yaman (Claude Code) — branch v0.21-merge — Handbook opens, pages fold over, in-game steering animation
- **Asked (user):** can the book show GIFs; then: E opens the cover, faded red arrows at the page sides turn pages with a soft folding animation, a simple steering right/left GIF; mid-task: use realistic in-game footage instead of a drawing.
- Code (new): `Assets/Scripts/Handbook/` (`CrewHandbook`, `HandbookSheet`, `HandbookArrow`, `CrewHandbookConfig`, `Logic/HandbookLogic` + asmdef), `Assets/Tests/EditMode/Handbook/` (`HandbookTests.cs` + asmdef). Changed: `StationInteractor.Aim` skips the `ManualStation` collider (its top is above the open pages).
- Assets (new, `Assets/Models/CrewManual/`): `CrewHandbookConfig.asset` (6 pages), `Materials/UP_manual_page.mat` (URP Lit, emission 0.22, page picture as emission map), `UP_manual_arrow.mat` (emission 0.1), `Textures/Pages/Page_01..06.png`, `Gif_direksiyon.png` (8 x 5 sheet, 40 frames, 12.5 fps), `Source~/pages.json`, `pages_manifest.tsv`, `paint_handbook_pages.py`, `CaptureSteering.cs`, `make_steering_gif.py`, `gifs/direksiyon.gif`.
- Prefab `Decor_CrewManual.prefab` (rebuilt by `BuildCrewManual`, meshes asset rebuilt): `Page_Content` removed; `Page_Block` half height; new `Cover_Hinge/Page_Block_Left`; `Cover_Hinge` local y 0.05 → 0.029; `Front_Board`, `Corner_Caps` offset +0.021 in hinge space (closed look unchanged; open cover rests on the shelf, corner caps 1.8 mm into it); root + `CrewHandbook` (config, hinge, spine, materials, page origin (-0.22, 0.029, -0.208), page size 0.427 x 0.416). No saved colliders or Rigidbody (aim triggers are made at runtime).
- Scene: not saved or changed by this task. ProjectSettings: no intended change, see below.
- Capture: Play Mode, temporary camera; this machine's `Helm_Wheel_Grip.fbx.meta` has a new id, so the grips were assigned in memory for the recording only.
- Side effects left uncommitted for the user to decide (a `git checkout` was blocked by the permission check): `ProjectSettings.asset` (DOTween added `DOTWEEN` scripting defines for all platforms), `Fonts/CaveatBrush`, `PTMono`, `VT323` SDF assets and `Gemi/Materials/UP_o2_steam.mat` (Play Mode changes saved with the build step). None belong to this change.
- Found, not changed: 24 `.meta` files modified before this task (new ids on grips, handwheel sounds, torpedo voices, intro art, DOTween).
- Checks: compile 0 errors; EditMode 259/259 (5 new). Play Mode (host), driven by script: closed book and next arrow found by the crosshair ray from standing; open; forward and back turns photographed mid-bend; close; lowest renderer y 1.039 on the 1.041 shelf. An E press injected through the Input System did nothing with the Editor unfocused, so the real E key is NOT verified.
- Second Play Mode pass: the previous-page arrow found by the crosshair ray and clicked (turned back); picture at the real right-button zoom (FOV 26.3), taken in the dark tutorial cabin: the pages are barely readable there (open question). Test class renamed to `HandbookTests`. Pictures: `production/props/crew-manual/handbook_*.png`.
- Not tested: real keyboard/mouse, two peers, a build, performance. No page-turn sound.
- Status: uncommitted

### 2026-11-29 03:42 (UTC+3) — Mahmut Berk Yaman (Claude Code) — branch v0.21-merge — App icon and boot splash with the studio logo
- **Asked (user):** use the icon; replace the Unity logo at start-up with the studio logo on the left and the small icon with the project name under it.
- New: `Assets/Art/Branding/AppIcon.png` (default texture, no mips, uncompressed, max 1024), `Splash.png` (sprite, no mips, uncompressed, max 2048); `production/icon-refs/solark_studio.png`, `make_splash.py`.
- ProjectSettings › Player: Default Icon none → AppIcon; Splash: Show Unity Logo on → off, background #231F20 → black, animation Dolly → Static, Logos [] → [Splash, 3 s]. The file's DOTween scripting defines were already there (not from this task).
- Saved with `AssetDatabase.SaveAssets`; `QualitySettings.asset` and `PC_Renderer.asset` compared before/after: unchanged. Scenes, prefabs, physics: none. Scripts: none (index not rebuilt).
- Docs: `MAIN_GDD.md` (new section Uygulama ikonu ve açılış ekranı), `PROJECT_CONTEXT.md`, `CURRENT_STATE.md`.
- Checks: test build to the session scratchpad Succeeded (0 errors, 75 warnings); exe icon extracted and viewed; window captured at start-up: splash and window icon correct, no Unity logo. Not tested: intro after the splash, two peers.
- Warning: `.meta` files modified on this machine before this session carry new asset ids (grips, hatch-wheel sounds, torpedo voices, intro art, DOTween); restore them before the release build.
- Status: uncommitted

### 2026-11-29 04:00 (UTC+3) — SefaSelim (Claude Code) — branch v0.22-autopilot-wheel — Merge mby-merge_birleştirme_geçici (handbook pages, app icon, splash)
- **Asked (user):** merge the latest work from `mby-merge_birleştirme_geçici` (new boot logo and app icon, crew handbook physics, pages in progress) into this branch and resolve the conflicts without losing it.
- Merged `origin/mby-merge_birleştirme_geçici` (f1637db, Mahmut, "Temporary checkpoint: crew handbook pages, app icon and boot splash"; base d67d0ca) → 855c0bb. Incoming: `Assets/Scripts/Handbook/**` (CrewHandbook, CrewHandbookConfig, HandbookArrow, HandbookSheet, Logic + asmdef), `Assets/Models/CrewManual/**` (config, pages Page_01–06, gif page, materials, mesh, prefab), `Assets/Art/Branding/AppIcon.png`, `Splash.png`, `StationInteractor.cs` (+3 lines: the manual desk's box is skipped by the aim ray), handbook EditMode tests, `production/icon-refs/**`, `production/props/crew-manual/**`, ProjectSettings (splash: black, Unity logo off, own logo 3 s; app icon; `DOTWEEN` define added on every platform, the existing Standalone defines kept; productName still Project Silent).
- Conflicts only in docs (both sides kept; MAIN_GDD later Son güncelleme 03:42, history sorted) and the generated project index (ours, rebuilt). No scene conflict (they did not change the scene).
- Data-loss check: their 70 one-sided files byte-identical to their branch; our 38 one-sided files unchanged.
- Checks: compile 0 errors; EditMode 264/264 passed (incl. handbook tests); Play Mode host: intro → cabin, `CrewHandbook` on `Decor_CrewManual`, console 0 errors.
- Not tested: opening the handbook with E and turning pages by hand; the splash/icon in a build.
- Status: committed; pushed

### 2026-11-29 03:07 (UTC+3) — Turan (Claude Code) — branch v0.21-merge — PS1 sound pack: cabin ambience, hull stress, footsteps, oxygen recordings
- **Asked (user):** wire the sound effects in `PS1_22k.rar` into the game, polished, with game feel. Follow-up: are footsteps and the other sounds synced? Decision: random hull sounds synced for both players (recommended option).
- Helpers: `sound-designer` agent (mix spec: volumes, intervals, caps, ducking, footstep stride, oxygen mapping), `unity-editor-mcp` + `unity:unity-cli` skills (Editor via the Unity CLI), `project-docs-update` skill.
- Added assets: 30 WAVs (22.05 kHz, 16-bit) in `Assets/Audio/PS1/{Hull,Ambience,Player,Oxygen}/` (names as in `Docs/Ses/SES_LISTESI.md`), `Assets/Resources/Audio/UP_CabinSound.asset` (config). Import settings (set by the menu): Vorbis q 0.7, sample rate preserved; 3D clips Force To Mono; `amb_deep_pressure` / `water_outer_bed` Streaming + load in background; groans, screech, bottle hiss Compressed In Memory; the rest Decompress On Load.
- Added scripts: `Assets/Scripts/Audio/CabinSoundConfig.cs` (ScriptableObject, all clips and numbers), `Assets/Scripts/Audio/CabinAmbience.cs` (beds + hull scheduler + power-cut groan + ducking; server decides and sends each pick through `SubmarineDrive.RpcHullSound`; a raw Mirror NetworkMessage was tried first and dropped: Mirror disconnects a client that gets a message with no handler, which a peer still in its intro would be; scheduler and run clock paused while `MandatoryEventDirector.Held`, i.e. during the tutorial), `Assets/Scripts/Audio/PlayerFootsteps.cs` (stride-based steps, own 2D / remote 3D from synced movement), `Assets/Scripts/Editor/CabinSoundSetup.cs` (menu *Under Pressure/Setup/Cabin Sound*: import settings, config asset, emitter points measured from the scene).
- Changed scripts: `Submarine/SubmarineDrive.cs` (+ `RpcHullSound` ClientRpc, nothing else), `Oxygen/OxygenAudio.cs` (one-shot pool 5 → 8, a free source is preferred so a new cue never re-pitches a sounding one; recorded layers: grab, push, return, release hiss, vent gas layer, strain alternating with synth groans, explosion over the synth tail, leak loops from 50 %, gauge ticks from 70 %, `PlayLater`, `PumpPush` cue; synth fallback without the config), `Oxygen/OxygenPresenter.cs` (InitRecorded, second valve +0.08 s, pump push on vent start, `UpdatePressureSounds` each frame), `Player/PlayerAvatar.cs` (adds `PlayerFootsteps` in Awake; local player sets it 2D and calls `CabinAmbience.Ensure()`), `Radio/RadioAudio.cs` (`MorseActive` getter).
- Scene / prefab changes: none (ambience and footsteps are created at runtime). Rigidbody/collider/physics: none. ProjectSettings/packages: none by this task. NOTE: the Editor itself wrote unrelated changes during the session — `ProjectSettings/ProjectSettings.asset` (DOTween added `DOTWEEN` scripting defines for every platform) and `Assets/Fonts/PTMono/PT Mono SDF.asset` (dynamic atlas re-render); left uncommitted, not part of this task.
- Mix (sound-designer spec): deep drone 0.32 2D; water bed 0.40, blend 0.8 at the forward glass; Morse duck ×0.6, siren duck ×0.7, pre-big duck ×0.7 for 0.8 s; hull min gap 2.5 s, big gap 25 s, max 2 at once; calm 45 s (×1.3), late ≥ 240 s ×0.8, event ×0.6; power cut: beds dip in 0.25 s, groan after 1.5–2 s, recover 3 s; footsteps stride 0.75 m (crouch 0.55), volume walk 0.38 / run 0.52 / crouch 0.16, L/R pitch 0.97 / 1.025 on two separate sources. Deviation from the spec: the pump push plays when venting starts (both handles go down), not on a single press (a lone handle does not move, GDD).
- Checks (Play Mode host, Unity CLI): beds playing at 0.320 / 0.400 on the SFX mixer group, listener RMS 0.024; 6 calm hull sounds in the first 48 s; after fast-forward to 300 s big sounds play (pressure_thud, hatch_top_creak, steam_hiss…); after the sync rewrite the server → `HullSoundMessage` → host client path plays (17 sounds in 25 s after fast-forward); forced outage: deep 0.149 → groan_low → 0.320 within ~3 s; probe walking 5 m at 2 m/s: 6 steps, 3D; oxygen at 81 %: leak 0.127 both cylinders, slow siren 0.55, deep bed ducked to 0.224. No new console errors or warnings from these scripts (one error came from my own test disabling the player's CharacterController). After the RPC/tutorial/pitch fixes: tutorial run unskipped ~48 s → held, 0 hull sounds, run clock 0; after the skip and fast-forward the RPC path played 9 hull sounds in 15 s; vent start fired → 4 recorded one-shots playing at both valves and both pumps; lock, groan ×2 and blast cues fired without errors.
- NOT tested: a second player (KCP/Steam) hearing the same hull sound and the other's steps (client side of the RPC unverified), late join, the pack's licence (not stated in the archive), a build, listening by ear (all levels are starting values), the gauge tick and vent layers by ear, crouch/run step sound in the real motor path (probe used the remote path).
- Status: uncommitted

### 2026-11-29 03:23 (UTC+3) — Turan (Claude Code) — branch v0.21-merge — Footsteps were inaudible: step recordings normalised
- **Asked (user):** no footsteps heard at the start of the game.
- Cause: the footsteps did play (Play Mode, W held through the Input System: 9 steps at 2 m/s, 2D, SFX group), but `player_step_own` / `player_step_remote` peak at -24.4 / -25.5 dBFS, 10-25 dB below every other clip of the pack. At walk volume 0.38 the step peak was ~0.023, under the beds (~0.05), so it was masked.
- Fix: `Assets/Scripts/Audio/PlayerFootsteps.cs` makes a peak-normalised copy of the step clip once (GetData/SetData, gain capped at 16x) before playing it; `CabinSoundConfig.cs` + `stepNormalizePeak` (0.5; 0 = play as recorded), step volumes walk 0.38 -> 0.55, run 0.52 -> 0.7, crouch 0.16 -> 0.28 (also written into `Assets/Resources/Audio/UP_CabinSound.asset`). Step peak now ~0.28 at walk.
- Scene / prefab / physics / ProjectSettings: none.
- Checks: recompiled, Play Mode host, W held -> 10 steps counted, no errors. Listener peaks during the walk were mixed with the tutorial radio voice, so loudness was not measured cleanly; not judged by ear.
- Status: uncommitted

### 2026-11-29 03:33 (UTC+3) — Turan (Claude Code) — branch v0.21-merge — Pack levelled and remixed, fuse door creak
- **Asked (user):** footsteps still very quiet; the panel door open/close still has the old sound although we have creaks; polish the sounds and levels for game feel.
- Cause: the game's own sounds sit at about -7 / -8 dB (loudest 50 ms RMS: SFX_Hull_Impact -6.8, SFX_Handwheel_Turn -8.4, TUT_00 -8.4) and the pack clips came at very different levels (steps -30.9, strap creak -32, groan swell -26, thermal ticks -12). The first footstep fix only brought the steps to ~-17.7 and the rest of the pack mixed 6-20 dB under the game's reference. Also found: the step cache kept a clip Unity destroys when Play Mode ends (stale in the Editor).
- Added `Assets/Scripts/Audio/PackClips.cs`: one cached, levelled copy per clip (RMS of the loudest 50 ms window to a target, peak ceiling 0.97, gain <= 24x; rebuilt when Unity destroyed it). Used by footsteps (replaces their own normaliser), the hull scheduler, both beds, the oxygen recorded cues (explosion left as recorded, the loudest hit) and the door creak.
- `CabinSoundConfig.cs`: + `bedLoudnessDb`, `stepLoudnessDb` (replaces `stepNormalizePeak`), `hullLoudnessDb`, `oxyLoudnessDb`, fuse door creak fields (`doorOpenCreak` = hull_hatch_top_creak, `doorCloseCreak` = hull_strap_creak, loudness, volumes, pitch 1.22-1.32 / 1.05-1.15, synth latch under at 0.55).
- `Power/PowerAudio.cs`: DoorOpen/DoorClose play the recorded creak with the synth latch under it (both the local click and the synced change of the other player); one-shot pool 4 -> 6. `Oxygen/OxygenAudio.cs`: recorded cues through `PackClips`, strain boost 1.6 -> 1.2.
- `Editor/CabinSoundSetup.cs`: every pack clip Decompress On Load (beds no longer streamed: PackClips reads the samples; ~5 MB each), `ApplyMix` writes the mix. `Assets/Resources/Audio/UP_CabinSound.asset` rewritten by the menu.
- Effective levels now (dB, loudest 50 ms x volume): deep bed -24.4, water bed -26.0; steps walk -12.0, run -9.9, crouch -17.1; door open -12.5, close ~-18; hull: thud -11.7, screech -13.3, groan_low -13.7, rivet -14.5, steel_strain -16.0, groan_swell -16.5, pipe_creak/hatch_top -17.4, boom -17.6, pipe_knock -18.1, steam -19.1, aft hatch -21.1, thermal ticks ~-22, strap -25, bolt_tighten -26.3, bolt_tick -29.5 (short transients held by the peak ceiling).
- Scene / prefab / physics / ProjectSettings: none (import settings of the PS1 clips changed: Load Type).
- Checks (Play Mode host): beds play the levelled clips (`*_lvl`) at 0.60 / 0.50; W held -> 11 steps, speed 2.00; DoorOpen cue -> synth latch + creak at pitch 1.30 playing; no new console errors. Not judged by ear; not tested with a second player or in a build.
- Status: uncommitted

### 2026-11-29 03:45 (UTC+3) — Turan (Claude Code) — branch v0.21-merge — Pack sounds on rock hits, grinding, torpedo hits and sinking
- **Asked (user):** the crash sounds do not play on crashes; most sounds sound the same, only the oxygen, fuse door, steps and scrape creaks stand out; wasn't there a lot of sounds in the pack?
- Found: all 30 pack clips were wired (drip switched off: AÇIK), but the hull clips only played on random timers (15-200 s), and rock hits / grinding / torpedo hits used only the old synth impact. A fresh rock hit also needs 1.5 s clear of rock first (`SubmarineDriveSettings.impactRearm`, unchanged), so grinding along a wall gave no hit sound at all.
- Added `Assets/Scripts/Audio/HullFeelAudio.cs` (on the SubmarineDrive object, made by `HullImpactFeel.Awake`): rock hit < 0.45 → pipe knock + steel strain; >= 0.45 → pressure thud, steel strain +0.18 s, rivet pop (35 %, from 0.7) +0.3-0.6 s; grinding → looping metal screech, level and pitch from the synced scrape, plus a hit on the first touch (scrape rising past 0.1, 0.8 s after the last hit); torpedo hit → thud, rivet pop +0.22, steam hiss +0.45, groan swell +1.1; sink → distant boom, groan low +0.4, screech +1.2. 2D, 5-voice pool (free voice first), clips levelled by PackClips.
- Changed: `Submarine/HullImpactFeel.cs` (adds HullFeelAudio; `Play` and `SetScrape` forward to it; synth impact kept), `Torpedo/TorpedoPresenter.cs` (HullHit / Sunk also call HullFeelAudio), `Audio/CabinSoundConfig.cs` (+ impactVolume 0.9, impactHeavyFrom 0.45, impactRivetChance 0.35, grindFrom 0.2, grindVolume 0.6, torpedoHitVolume 1, intervalScale 0.55), `Audio/CabinAmbience.cs` (random hull intervals × intervalScale).
- Sync: driven by what the server already sends to every peer (RpcHullImpact, the scrape SyncVar, the torpedo station's RpcFx), so both players hear the same layers.
- Scene / prefab / physics / ProjectSettings: none.
- Checks (Play Mode host): HullImpactFeel.Play(0.9) → thud + delayed strain (2 layers); ServerForceHullHit → 4 recorded layers; a probe HullFeelAudio with scrape 0.8 → screech looping at 0.50, first-touch hit (2 layers), silent after scrape 0; no new errors. NOT tested: a real collision while driving, a second player, listening by ear.
- Status: uncommitted

### 2026-11-29 03:47 (UTC+3) — Turan (Claude Code) — branch v0.21-merge — Footsteps +20 %
- **Asked (user):** raise the footsteps by 20 %.
- `Assets/Resources/Audio/UP_CabinSound.asset` › CabinSoundConfig › walkVolume 0.63 → 0.76, runVolume 0.8 → 0.96, crouchVolume 0.35 → 0.42 (≈ +1.6 dB); same values in `Editor/CabinSoundSetup.cs` ApplyMix so a re-run keeps them.
- Scene / prefab / physics / ProjectSettings: none. Not listened to by ear.
- Status: uncommitted

### 2026-11-29 04:09 (UTC+3) — SefaSelim (Claude Code) — branch v0.22-autopilot-wheel — Merge v0.23-ps1-sound
- **Asked (user):** pull v0.23-ps1-sound onto this branch.
- Merged `origin/v0.23-ps1-sound` (efcdf29, Turan, "PS1 sound pack…"; base 1de1f67) → 928124e. Incoming: `Assets/Audio/PS1/**` (hull, oxygen, player footsteps …), `Assets/Scripts/Audio/` (CabinAmbience, CabinSoundConfig, HullFeelAudio, PackClips, PlayerFootsteps), `Assets/Resources/Audio/UP_CabinSound.asset`, `Editor/CabinSoundSetup.cs`, changes in OxygenAudio, OxygenPresenter, PlayerAvatar, PowerAudio, RadioAudio, HullImpactFeel, TorpedoPresenter, `SubmarineDrive.cs` (+ `RpcHullSound`), `Docs/Ses/SES_LISTESI.md`.
- Conflicts only in docs (both sides kept; MAIN_GDD Son güncelleme 03:45, history sorted) and the project index (ours, rebuilt). `SubmarineDrive.cs` merged automatically: their `RpcHullSound` and our `ServerAutopilot` are both present.
- Data-loss check: their 88 one-sided files byte-identical to their branch; our 77 one-sided files unchanged.
- Checks: compile 0 errors; EditMode 264/264 passed; Play Mode host: CabinAmbience running, 69 audio sources all on the mixer (66 SFX), console 0 errors. The pack's sounds therefore follow the effects volume wheel.
- Not tested: listening to the pack, two players (the synced hull sounds).
- Status: committed; pushed

### 2026-11-29 04:10 (UTC+3) — SefaSelim (Claude Code) — branch v0.22-autopilot-wheel — Morse code words cut to three letters
- **Asked (user):** make the Morse words three letters (pick them) and push.
- `Assets/Settings/Gameplay/RadioSonarConfig.asset` › words SOLARK, DALGA, KUTUP, RADAR, TAYFA, ROTOR → DAL, YOL, BOT, SIS, KUM, BUZ (first word DAL; only A–Z, which the sonar keyboard and the chalk chart have); same default in `RadioSonarConfig.cs`; comment in `WordRotation.cs`. Logic tests keep their own word lists (they test the rotation, not the game's words).
- `MAIN_GDD.md` › Radyo ve sonar: first word and the list.
- Checks: compile 0 errors; EditMode 264/264; Play Mode host: word DAL, forced system change → SIS; console 0 errors.
- Scene, prefabs, ProjectSettings: none.
- Status: committed; pushed

### 2026-11-29 04:29 (UTC+3) — Selim (Codex) — branch v0.24-final-storyboard — Güvenli sular: kazanış sinematiği ön prodüksiyonu
- Changed: `production/cinematics/zafer-finali/` içine dört ImageGen referans karesi (01_su_cizgisi, 02_amerikan_sonari, 03_iki_yoldas, 04_acik_deniz), 6 sayfalık `Guvenli_Sular_Cekim_Plani.pdf` ve `Uretim_Promptlari.txt` eklendi. Teslim kopyası `Builds/Project_Silent_Zafer_Final_Paketi.zip` yerelde, Git dışında.
- Why: Kullanıcı, kazanışta açılışın dilini sürdürecek animasyonu yapacak ekibe olay örgüsü, gerçekçi örnek kareler ve prompt istedi. `MAIN_GDD.md` kazanış sinematiği hedefini kaydeder. Çekimlerin 26 saniyelik kurgusu ve iki Rusça replik ön prodüksiyon önerisidir.
- Checks: Altı PDF sayfası render edilip incelendi, Rusça ve Türkçe metinlerin PDF’den çıkarılabildiği doğrulandı. Dört PNG 1672 × 941. ZIP açıldı, altı dosyanın SHA-256 özetleri kaynaklarla eşleşti.
- Scene, Prefab, ProjectSettings, fizik ve oyun kodu değişikliği yok. Unity Editor’da elle yapılacak işlem yok.
- Status: committed (Plan the Project Silent victory cinematic); ZIP uncommitted.

### 2026-11-29 05:28 (UTC+3) — SefaSelim (Claude Code) — branch v0.24-tutorial-torpedo-helm — Tutorial: torpedo, helm and exit/volume lessons
- **Asked (user):** new branch; add the new recordings (TOR_00–03, DUM_00–01, EXT_00) to the tutorial as three lessons with voice, subtitles (from the user's table), spotlights and outlines; 4 lines = full lesson, 1–2 = quicker / info only; subtitles must not drift; first give the new recordings the radio burst at their start and end like the others.
- User decisions: order Radio → Morse → Torpedo → Helm → Wires → Fuse → Oxygen → Exit; the torpedo lesson's American sub fires but does no damage; the helm lesson ends when the wheel is turned past 45° (the boat stays still); the exit lesson is information only.
- Branch `v0.24-tutorial-torpedo-helm` from `v0.22-autopilot-wheel` (4eae2e9).
- Recordings: new `Assets/Audio/Tutorial/Voice/Source~/add_radio_ends.py` (ffmpeg + numpy): speech trimmed (40 ms kept), loudness −16 LUFS, 44.1 kHz mono, opening and closing 0.30 s radio burst cut from TUT_F2 / TUT_O1 / TUT_R1 (in turn), 15 ms crossfades; written over `TOR_00–03.wav`, `DUM_00–01.wav`, `EXT_00.wav` (originals in `Source~/new_lines_original/`). Measured: start and end envelopes match TUT_F2's (0.094/0.049/0.006 … 0.021/0.095/0.052), −16.0…−16.5 LUFS.
- `TUTORIAL_LINES.md` + 7 rows (user's subtitles verbatim). `TutorialConfig.cs`: `Puzzle` + `Torpedo = 5`, `Helm = 6`, `ExitValves = 7`; + `helmLessonWheel` 45; hints 0–3 per step. `TutorialSetup.cs`: line regex `(TUT|TOR|DUM|EXT)_`, new `StepLines(puzzle, intro, hints, spots)`, three new lessons with spots (contact CRT + joystick module; wheel rim; aft hatch wheel) and outlines (`Torpedo_Joystick_Grip`, `Torpedo_Fire_Button`; `Helm_Bakelite_Wheel_Rim`, `Helm_Wheel_*`; `Aft_Hatch_Handwheel_Pivot`, `Volume_Wheel_*`). Setup re-run → `TutorialConfig.asset`: 29 lines, 8 steps, 12 lines with page times (new: TOR_00 7.0 s, TOR_01 5.4, TOR_02 8.1, TOR_03 4.0, DUM_00 5.1, EXT_00 4.7).
- `TutorialDirector.cs`: hint loop uses the step's hint count; Torpedo lesson sets `TorpedoStation.TutorialNoDamage` and `ServerForceWave()`, solved when the forced wave has ended; Helm solved at |wheel| ≥ 45°; ExitValves solved at once; every lesson start straightens the wheel if nobody holds it; `ReleaseHolds` clears the torpedo protection and straightens the wheel.
- Torpedo: `TorpedoBattle.NoHullDamage` (an arriving American torpedo raises the HullHit event for shake/sound but does not count: no damage, no sinking); `TorpedoStation.TutorialNoDamage` (server). New test `TorpedoBattleTests.NoHullDamage_HitIsFeltButNotCounted`.
- Scene, prefabs, ProjectSettings, Rigidbody, colliders: none (the setup re-saved the scene with no object changes).
- Checks: compile 0 errors; EditMode 265/265. Play Mode host walkthrough: radio and Morse solved through the radio module → Torpedo lesson: wave on, protection on; hints 1–3 over time; ~8 min of enemy fire, hits stayed 0, not sunk; sub hit with `ServerTestFire` → "Torpedo solved" → Helm (wheel reset to 0) → wheel 50 → solved → jump to ExitValves → solved after its line → ending; protection off, wheel 0; console 0 errors. Subtitles: TOR_00 showed page 1 at 6.9 s, page 2 at 13.1 s (break 7.0 s); EXT_00 page 2 at 7.8 s (break 4.7 s). Renders of the three lessons' spots and outlines.
- Not tested: real joystick aiming and firing by hand, the lessons with two players, listening to the spliced bursts.
- Status: committed; pushed (new branch)

### 2026-11-29 05:55 (UTC+3) — SefaSelim (Claude Code) — branch v0.24-tutorial-torpedo-helm — Subtitles of the multi-part opening lines follow the parts
- **Asked (user):** the subtitles drift at the start of the tutorial (later lines are fine).
- Cause: TUT_00, TUT_R0, TUT_M0, TUT_W0, TUT_W1 were recorded in 2–3 parts and joined (0.25 s after each part); their page changes were guessed from pauses and the text length (e.g. TUT_R0 changed at 10.1 / 19.4 s while its parts start at 6.50 / 15.81 s), and the user's part gaps in the subtitle text had been collapsed.
- `TUTORIAL_LINES.md`: `//` part marks in those five subtitles (where the user's table had the gaps) + table "part starts" (TUT_00 0, 3.677; TUT_R0 0, 6.497, 15.813; TUT_M0 0, 6.497, 11.453; TUT_W0 0, 5.817; TUT_W1 0, 4.957 — from the Opus part lengths, matching the joined lengths). `TutorialConfig.cs`: `PartMark`, `SplitParts`, `SplitPages(text, out partOf)` (a page never spans two parts; marks removed from the shown text). `TutorialSetup.cs`: reads the part starts; a page that begins a part changes exactly at its start, pages inside a part share the part's time by length; other lines keep the pause-based timing. Setup re-run → `TutorialConfig.asset`.
- Checks: compile 0 errors; page times TUT_00 3.7; TUT_R0 2.8, 6.5, 10.2, 15.8; TUT_M0 6.5, 11.5; TUT_W0 5.8; TUT_W1 5.0. Play Mode: TUT_00 page 1 at 2.9 s, page 2 at 7.9 s; TUT_R0 part-2 page at 6.9 s, page 4 at 14.2 s, last page at 21.5 s; console 0 errors.
- Status: committed; pushed

### 2026-11-29 06:52 (UTC+3) — SefaSelim (Claude Code) — branch v0.24-tutorial-torpedo-helm — Word gap, DÜMEN, handbook click, torpedo load bar, helm lock, threats with sonar down, danger markers, paper map
- **Asked (user):** Morse word gap ×1.5; re-aim the chart spot to the chart's new place (user moved it); "Direksiyon" → "Dümen"; handbook opens with left click instead of E; torpedo screen's load fills from zero after a shot, small sound when full; helm locked (no control, no autopilot) while the helm wires are faulted; Americans fire while the sonar is down; small "!" markers on screen for dangerous events at the broken part (torpedo yellow far / red near; other stations; tutorial too; "find a balance"); a paper lidar map with the shortest route left of the first aid kit.
- `Assets/Settings/Gameplay/RadioSonarConfig.asset` › wordGapUnits 24 → 36.
- `HelmWheel.cs`: label "DİREKSİYON" → "DÜMEN", "DÜMEN · KİLİTLİ" when locked. Scene `SampleScene` › helm wheel › HelmWheel › label "DİREKSİYON" → "DÜMEN".
- `CrewHandbook.cs`: E key removed; `Click()` toggles (StationInteractor already calls it on left click).
- Torpedo screen: `make_torpedo_screen.py` + digits 2/3/6 in its pixel font and a `frames` mode → 21 new textures `Assets/Models/Helm/Textures/TorpedoLoad/T_TorpedoScreen_Loading_00..20.png` (0–100 % in 5 % steps, default import). `TorpedoConfig.cs` + `screenLoadingFrames`; `TorpedoConfig.asset` › screenLoadingFrames (empty → 21 textures); `TorpedoStationSetup.cs` fills it. `TorpedoPresenter.cs`: picks the frame by `LoadProgress`; plays new procedural `TorpedoSound.Cue.Loaded` (latch clack + two-note beep, helm source) when the tube turns ready.
- Helm lock: `SubmarineDrive.cs` + `HelmLocked` (wire cabinet `FaultActive`); `CmdGrab` refuses the wheel, `ApplyControl` ignores it, server drops the holder, autopilot off while locked. `PlayerInteractor.cs`: cannot grab a locked wheel, lets go when it locks.
- Torpedo threats with the sonar down: `TorpedoBattle.cs` + `ThreatsWhileSonarClosed` and `Armed` (after the sonar has first opened); `TorpedoStation.cs` sets it and starts waves without needing a live sonar. New test `TorpedoBattleTests.ThreatsWhileSonarClosed_KeepComingOnceArmed`.
- Danger markers: new `Assets/Scripts/UI/DangerMarkersHUD.cs` (local overlay, created by `CrosshairHUD.Build`, drawn under the crosshair): torpedo joystick (yellow / red under 45 % of scope range), wire cabinet (red), fuse box (red), radio when the sonar is locked (yellow, red during a wave), oxygen pumps (yellow ≥ alarmYellow, red ≥ alarmRed); tutorial: only the current lesson's spot targets (yellow). Off-screen → screen edge; close and centred → 25 % opacity; red pulses. `OxygenStation.cs` + `HasConfig`, `AlarmYellow`, `AlarmRed`.
- Paper map: new `Assets/Models/CabinDecor/LidarMap/Source~/make_lidar_map.py` (+ `canyon.json` exported from `Env_CanyonMap.asset`) → `T_LidarMap.png` (1024×1536; all passages as a lidar print, shortest route S→C0→CM1→CM2→CN→exit in red marker, Dijkstra = `correctRoute`, 1452 m); `M_LidarMap.mat`, `M_LidarMap_Tape.mat` (URP Lit). Scene `SampleScene` › new `Decor_LidarMap` (Quad, collider removed, no shadows) at (2.054, 1.43, 4.005), rot (0, 90, 0), scale (0.34, 0.51, 1) on the starboard panel left of `Decor_FirstAid`; child `Decor_LidarMap_Tape` › `Tape_0`, `Tape_1` (quads, 7.5 × 2.2 cm).
- Chart spot: TutorialSetup re-run earlier this task (scene saved with the user's own chart edits: Morse_Groups moved, new Chalk_Group_3 (1) etc.); `TutorialSetup.cs` chart aim + (0, 0.04, −0.08); `TutorialConfig.asset` › steps[1] spot Morse_Chalk_Chart aimOffset (−2.05, 1.10, 2.63) → (−2.05, 1.14, 2.55).
- Rigidbody, colliders, ProjectSettings, packages: none (map quads have no collider).
- Checks: compile 0 errors; EditMode 266/266. Play Mode host: tutorial radio lesson 1 yellow marker, Morse lesson 3; after skip 1 (radio locked); wire fault → helmLocked, red cabinet marker, forced holder dropped within 1 s, autopilot off (eventAssist false with an event running); wires fixed → holder kept; sonar opened, relocked, wave forced → enemy torpedoes came with the sonar locked (nearest 78 → 40 → hit, hits 1), torpedo marker yellow → red when near, radio marker red during the wave; shot → screen `Loading_14` at load 0.72, `Ready` when full; console 0 errors/warnings. Renders: chart spot covers the chart; paper map beside the first aid kit.
- Not tested: hearing the loaded sound; markers on a second peer; handbook click by hand.
- Status: committed; pushed

### 2026-11-29 08:23 (UTC+3) — SefaSelim (Claude Code) — branch v0.25-main-menu — Main menu, settings, credits; exit wheel and endings return to the menu
- **Asked (user):** commit the branch, open a main-menu branch; a hyper-realistic, Soviet-themed, DOTween-animated main menu in the style of the user's reference picture with top game feel, detailed Settings and Credits; OYNA goes straight to the cabin and the intro; the leave door and game endings return to the menu; a detailed plan first; push at the end.
- Branch `v0.25-main-menu` from `v0.24-tutorial-torpedo-helm` (52af4cc, already pushed, tree clean).
- Plan `Docs/MainMenu/PLAN.md`; UX/motion/sound spec by the ux-designer agent `Docs/MainMenu/UX_SPEC.md`.
- Key art: `Assets/Art/MainMenu/Source~/menu_keyart_original.webp` (user's picture) + `make_keyart.py` → `T_MenuKeyArt.png` (top text bar cropped, 2560×1440 Lanczos + unsharp; import: no mips, max 4096, HQ compression).
- New scripts `Assets/Scripts/Menu/`: `GameFlow` (StartGame, ReturnToMenu, ServerEndGame with a Mirror `EndGameMessage`, pending Steam invite, return reason), `GameSettings` (PlayerPrefs; master volume, window/resolution/vsync/frame cap/quality/brightness via a DDOL global exposure Volume; sensitivity, invert Y, FOV, shake, subtitle size, danger markers, reduced motion), `MainMenuConfig` (+ `MenuColors`), `MenuBackdrop` (Ken Burns, parallax, window/lamp glows with flicker, light shafts, 3-depth marine snow, bubbles, fog, sonar ring, vignette, grain, fader; textures made in code), `MenuAudio` (procedural UI cues on SFX; bed amb_deep_pressure + water_outer_bed + hull creaks on Music), `MenuWidgets` (layout helpers, star, MainItem, MenuButton, SliderRow, StepperRow, ToggleRow, MenuDialog), `MainMenuController` (canvas, shared mouse/keyboard/gamepad selection, boot sequence, main, settings tabs, display keep/revert 15 s, reset confirm, credits dossier, quit confirm, OYNA dive, return toast); `Menu/Logic/SettingsMath.cs` (+ asmdef `UnderPressure.Menu.Logic`, engine-free). Shader `Assets/Art/MainMenu/UI_Additive.shader`. Editor `Assets/Scripts/Editor/MainMenuSetup.cs` (Under Pressure/Setup/Main Menu).
- Setup run → new assets: `Assets/Art/MainMenu/MainMenuConfig.asset`, `M_UIAdditive.mat`, dynamic TMP fonts `Assets/Art/MainMenu/Fonts/` (BlackOpsOne Menu SDF, Barlow SemiBold/Bold/Medium Menu SDF); new scene `Assets/Scenes/MainMenu.unity` (Main Camera: solid black, culling mask nothing, AudioListener; `MainMenu` › MainMenuController › config); **ProjectSettings/EditorBuildSettings.asset** scenes: [SampleScene] → [MainMenu, SampleScene].
- Hooks in existing code: `IntroDirector.AllowReplay` (the intro plays on every OYNA, skipped for a join); `ExitHandwheel` quit → `GameFlow.ReturnToMenu(Left)`; `OxygenStation`/`TorpedoStation.ServerRestart` → `GameFlow.ServerEndGame(OxygenBurst/Sunk)` and their end-screen line "oyun yeniden başlıyor…" → "ana menüye dönülüyor…" (`OxygenPresenter`, `TorpedoPresenter`); `UPNetworkManager`: registers the end-game message, a lost host → menu (was: rehost alone), a pending menu invite → join instead of host; `SteamLobby.JoinFromInvite` on the menu → load the cabin and join; `PlayerMotor` (sensitivity, invert Y), `PlayerAvatar` (FOV), `HullImpactFeel` (shake), `TutorialPresenter` + `IntroScreens` (subtitle size), `DangerMarkersHUD` (on/off) read `GameSettings`.
- First OYNA version preloaded the cabin with LoadSceneAsync(allowSceneActivation=false): the Editor crashed natively on activation (`FilterInstancesAndCollectScriptingObjectsJobData`, GPU Resident Drawer job; Logs/Editor.log). Changed to a normal load once the dive is black; no crash since. The user handled Unity's scene-backup dialog after the restart.
- Scene/prefab changes in SampleScene: none. Rigidbody/colliders: none. Packages: none.
- Checks: compile 0 errors; EditMode 274/274 (new `SettingsMathTests` 8). Play Mode from MainMenu: boot, main, settings (3 tabs), credits, quit dialog captured at 1920×1080; OYNA → SampleScene, intro playing, host after the intro (1 player); `ReturnToMenu(Left)` → MainMenu, network down, toast "KIÇ KAPAKTAN AYRILDIN."; OYNA again → intro replays, a fresh manager hosts; `ServerEndGame(Sunk)` → MainMenu with "DENİZALTI BATTI…"; console 0 errors/warnings.
- Not tested: a real two-player session (end-game message to a remote client, host leaving → client to menu, an invite accepted on the menu), gamepad by hand, display apply/revert in a build, the menu sounds by ear, a standalone build.
- Status: committed; pushed (new branch)

### 2026-11-29 08:39 (UTC+3) — SefaSelim (Claude Code) — branch v0.25-main-menu — Garbled UI text: dynamic TMP font atlases rebuilt
- **Asked (user):** the intro's sonar screen text came out as garbage glyphs; why?
- Cause: VT323 / PT Mono / Caveat Brush (and the new menu fonts) are dynamic TMP font assets: new letters are drawn into the atlas texture and added to the character table at runtime. Their files had been reverted with `git checkout` while the Editor was open (to drop that churn before commits), and the Editor crashed while letters were being added; the character table and the atlas texture got out of step, so letters sampled the wrong atlas cells.
- Fix: `TMP_FontAsset.ClearFontAssetData(true)` on every dynamic font in `Assets/Fonts` and `Assets/Art/MainMenu/Fonts`, saved (atlases rebuild from the TTFs on demand). Static ones (Barlow Black, Black Ops One SDF) untouched.
- `IntroConfig.asset` › editorStartShot 0 → 5 → 0 (temporary, for a check; unchanged in the end).
- Check: an edit-mode render of VT323 (Latin + Turkish), PT Mono (Cyrillic) and Caveat Brush (Turkish) reads correctly. Not re-checked: the intro sonar screen in Play Mode.
- From now on these font files are not reverted with git while the Editor is open.
- Status: committed; pushed

### 2026-11-29 08:52 (UTC+3) — SefaSelim (Claude Code) — branch v0.25-main-menu — Danger marker: dotted LED exclamation, fades as you approach looking at it
- **Asked (user):** the "!" marker should be an exclamation mark like this and turn see-through the closer you come while looking toward it; or use a VolFx effect, e.g. make it dotted.
- VolFx in the project only has full-screen camera passes (grain, scanlines, chromatic, posterize, dissolve...); none draws dots, and none reaches the screen-space overlay HUD. So the dotted look is drawn directly.
- `Assets/Scripts/UI/DangerMarkersHUD.cs`: the disc + legacy "!" text replaced by a code-made dot-matrix "!" (5×9 cells, soft round LED dots with halo), a coloured glow and a dark halo behind; dots shimmer slightly; size 34 → 66 px (1080p). Fade: alpha = lerp(1, nearAlpha 0.12, near × look), near = smoothstep 4.5 m → 1.2 m, look = how close to the view centre (0.3 × screen height), eased per frame (was: a fixed 25 % inside 2.2 m and near the centre).
- `IntroConfig.asset` › playInEditor true → false → true (temporary, for the check; unchanged).
- Checks: compile 0 errors. Play Mode host, tutorial skipped, wire fault forced: from mid-cabin a yellow dotted "!" on the radio (sonar locked) and a red one on the wire cabinet at full alpha; standing at the helm looking at the cabinet the red one fades to 0.25; the radio's marker sits on the screen edge (off screen). Not tested: on a second peer.
- Font atlas churn left unstaged (not reverted under the open Editor).
- Status: committed; pushed

### 2026-11-29 09:01 (UTC+3) — SefaSelim (Claude Code) — branch v0.25-main-menu — Dimmer full-power cabin light; invite / join buttons and crew panel in the main menu theme
- **Asked (user):** with every light on the cabin is far too bright, dim it a little; put a button by the aft door's valves that opens friend invites, the same for joining a game, with screens in the main menu's theme listing who to invite and which games to join.
- Lights: `PowerFuseConfig.cs` + `fullLightLevel` 0.8 (asset keeps the default; field not yet serialized); `ShipPower.Apply`: cabin lamps, diffusers and ambient now go to `fullLightLevel` at full power instead of 1 (outage floors and sea lights unchanged).
- New `Assets/Scripts/Menu/CrewPanel.cs` (themed overlay: invite list from `SteamLobby.OnlineFriends`, join list from new `SteamLobby.JoinableFriends`; YENİLE / STEAM PENCERESİ / KAPAT; mouse, keys, gamepad; refresh 3 s; blocks input, frees the cursor) and `CrewButton.cs` (IAimTarget push button: cap sinks, tick, opens the panel). `SteamLobby.cs` + `JoinableFriend`, `JoinableFriends()` (friends in this app with a lobby that is not ours). `InviteOverlay.cs`: `IsOpen` also true while the crew panel is open; F2 opens the crew panel (IMGUI list as fallback). `MenuAudio.cs`: `uiOnly` (no ambient bed).
- New editor `Assets/Scripts/Editor/CrewButtonsSetup.cs` (Under Pressure/Setup/Crew Buttons); materials `Assets/Models/CabinDecor/CrewButtons/M_CrewPlate, M_CrewBrass, M_CrewCapRed, M_CrewCapAmber, M_CrewBolt` (URP Lit).
- Scene `SampleScene` › Cabin_Settings › new `Crew_Buttons` at (0.290, 0.660, -4.172) (door surface): Plate (cube 0.15×0.36×0.012), 4 Bolts, `Crew_Button_Invite` (y +0.075) and `Crew_Button_Join` (y −0.105) each with Bezel, Cap (cylinders), Label (TextMeshPro, Barlow SemiBold Menu SDF), `CrewButton` (+ trigger BoxCollider made by AimTriggerBox at runtime). Primitive colliders removed: no physics colliders added. 14 GameObjects added, none removed (checked by object list).
- Checks: compile 0 errors; render of the door (plate clear of the hatch wheel, volume wheels, latch rod). Play Mode host: Invite button → panel open, input blocked, cursor free, lobby ready, 8 online friends listed; Join button → panel with the empty state (no friend in the game); console 0 errors/warnings.
- Not tested: sending an invite and joining with a real friend, gamepad by hand, the dimmer light by eye in a build.
- Font atlas churn left unstaged.
- Status: committed; pushed

### 2026-11-29 09:09 (UTC+3) — SefaSelim (Claude Code) — branch v0.25-main-menu — Crew panel restyled as a Soviet field terminal (PDA)
- **Asked (user):** drop the main-menu look for the invite / join screen; use the style of the user's reference picture (a dark olive PDA / character sheet with tabs, framed sections, lime headers, square buttons, footer bar).
- `Assets/Scripts/Menu/CrewPanel.cs` rewritten (same lists and Steam calls): rounded steel bezel (code-made 9-sliced sprite) with four screws and "ПОЛЕВОЙ ТЕРМИНАЛ ПТ-17"; dark screen with scanlines; top: player tag + two tabs (ARKADAŞ DAVET ET / OYUNA KATIL, Q/E, LB/RB; active tab lime-filled, bold dark text); left: player card (Steam medium avatar, name, rank line, Cyrillic, six session lines) and NOTLAR; right: section bar with count, rows with small Steam avatar, name, state box, square "+" (invite) / ">" (join) button; footer: clock, status, YENİLE / STEAM PENCERESİ / KAPAT, star. Opens from a line like a CRT and collapses on close. Steam avatars read with SteamUtils.GetImageRGBA (cached).
- Checks: compile 0 errors; Play Mode host: Invite button → terminal with own avatar and 7 online friends with avatars; Join tab → empty state; console 0 errors/warnings. Not tested: invite/join with a real friend.
- `IntroConfig.asset` › playInEditor true → false → true (temporary, for the check; unchanged).
- Font atlas churn left unstaged.
- Status: committed; pushed

### 2026-11-29 09:16 (UTC+3) — SefaSelim (Claude Code) — branch v0.25-main-menu — One crew button, built like the torpedo fire button, green
- **Asked (user):** make the two buttons one (both lead to the same terminal), a button like the torpedo fire button (picture), in another colour.
- `CrewButtonsSetup.cs` rewritten: copies the pieces of the scene's `Torpedo_Fire_Button` (base, bezel, cap body + dome, paper plate, TMP label; not its TorpedoFireButton behaviour) into `Cabin_Settings › Crew_Button › Model` at the fire button's world scale (2×), turned so the cap points out of the door, label "PUSK" → "EKİP" and the plate moved 3 cm below the ring; adds `Crew_Button_Mount` (dark plate, UP_dark, 0.012 thick) and four `Crew_Button_Screw` (UP_iron); cap material new `M_CrewCap.mat` (copy of the fire button's, green 0.16/0.46/0.17, slight emission). Removed: scene `Crew_Buttons` (two-button plate) and its materials `M_CrewPlate, M_CrewBrass, M_CrewCapRed, M_CrewCapAmber, M_CrewBolt`.
- `CrewButton.cs`: + `label` ("EKİP TERMİNALİ"); hover glow lights every cap child renderer.
- Scene `SampleScene` › Cabin_Settings: − Crew_Buttons (14 objects), + Crew_Button at (0.290, 0.700, -4.172) (Model + 7 pieces, Mount, 4 screws). No physics colliders (primitive colliders removed; the aim trigger is made at runtime).
- Checks: compile 0 errors; renders of the door and close-up; Play Mode host: one CrewButton, aim box 0.211×0.273×0.078 trigger, label "EKİP TERMİNALİ", pressing opens the terminal; console 0 errors/warnings.
- `IntroConfig.asset` › playInEditor true → false → true (temporary; unchanged).
### 2026-11-29 04:35 (UTC+3) — Mahmut Berk Yaman (Claude Code) — branch mby-merge_birleştirme_geçici — Jam presentation sample: interactive Soviet case file
- **Asked (user):** an interactive HTML presentation for the jury instead of a PDF/PPTX: a red archive folder with the project and team name on the cover that opens; team photos, names and roles; mechanics shown with GIFs; a sample to show the team, using the steering GIF.
- New: `production/jam-sunum/index.html` (one file, no libraries: 3D cover and page turns, arrows/space/click, F full screen); `production/jam-sunum/media/` (`direksiyon.gif` copied from `Assets/Models/CrewManual/Source~/gifs/`, the user's team portraits `ekip_1..4.webp` and `ekip_toplu.webp`, stand-in pictures `gecici_*.jpg` from the user's reference deck, marked GEÇİCİ on the page).
- New: `.claude/launch.json` (`jam-sunum`: local `python -m http.server 8417` for the preview).
- Team names and roles are placeholders (İSİM SOYİSİM / GÖREV); the oxygen, radio/sonar and canyon pictures wait for in-game recordings.
- Checked in the browser pane through the local server: cover, opening, page turns, all 9 images load (GIF 512x320). Not checked: a projector, other browsers, publishing as a link.
- Scenes, prefabs, ProjectSettings, game code: none. GDD: no change (presentation, not a mechanic).
- Status: uncommitted

### 2026-11-29 04:40 (UTC+3) — Mahmut Berk Yaman (Claude Code) — branch mby-merge_birleştirme_geçici — Jam presentation published as a private link
- **Asked (user):** make a shareable link of the sample.
- Published as a private Claude artifact: https://claude.ai/artifact/93wHXeUWeCyU6DrmnwsbCZ (version 1; page plus the 9 files in `media/`). Publish copy made without the html/head/body tags in the session scratchpad; the repo file stays a full page.
- `production/jam-sunum/index.html`: `color-scheme: dark`; F full screen ignores a refused request.
- Checked: publish succeeded, the GIF read back from the link (3,686,140 bytes, same as the source). Not checked: the page opened by a teammate; sharing is set by the owner from the page's Share menu.
- Status: uncommitted

### 2026-11-29 04:50 (UTC+3) — Mahmut Berk Yaman (Claude Code) — branch mby-merge_birleştirme_geçici — Jam presentation as one self-contained HTML file
- **Asked (user):** a simpler way than links and zips.
- Built `Downloads/ProjectSilent_Sunum.html` (8 MB): `production/jam-sunum/index.html` with its 9 pictures embedded as data URIs (script in the session scratchpad; repo files unchanged). Also made `Downloads/project-silent-sunum.zip` earlier (folder version).
- Checked through the local preview server: all 9 pictures decode (GIF 512x320). Not checked: double-click from disk, itch.io upload.
- Status: outside the repo (Downloads)

### 2026-11-29 04:53 (UTC+3) — Mahmut Berk Yaman (Claude Code) — branch v0.22-autopilot-wheel — Jam presentation: phone touch and portrait hint
- **Asked (user):** it did not run on a phone.
- `production/jam-sunum/index.html`: a sideways swipe (over 40 px) turns the page; on a phone held upright a full-screen "TELEFONU YAN ÇEVİR" screen covers the page. Rebuilt `Downloads/ProjectSilent_Sunum.html` (8 MB, 9 pictures).
- Cause noted: phones open a local .html file from WhatsApp/Files poorly or not at all (iPhone shows a preview with no scripts), so on a phone the presentation needs a web link (itch.io).
- Checked in the preview at 812x375 (cover fits) and 375x812 (hint shows). Not checked: a real phone.
- Status: uncommitted

### 2026-11-29 05:10 (UTC+3) — Mahmut Berk Yaman (Claude Code) — branch v0.22-autopilot-wheel — Jam presentation pages on the reference deck's background
- **Asked (user):** keep the reference deck's background instead of plain paper pages.
- New `production/jam-sunum/media/bg_sol.jpg`, `bg_sag.jpg`, `bg_sag_bos.jpg` (800x900 each), cut from the reference PPTX background (`Project Silent - Afis.pptx`, image1.png): left page = header bar, red corner, submarine and floor; right page = the red slanted panel with its black frame, scaled to sit inside the page; `bg_sag_bos` = right page without the panel.
- `production/jam-sunum/index.html`: book 1280x820 → 1440x810 (16:9 spread like the reference); pages use those backgrounds; text on the left page, pictures and GIF in the red frame on the right with a caption on the red; team spread = 4 portraits on the left, group photo in the frame; old running heads and page numbers hidden (the header bar replaces them); smaller headline and text sizes.
- Rebuilt `Downloads/ProjectSilent_Sunum.html` with the 3 backgrounds also embedded.
- Checked in the preview at 800x450: cover, team, mission, rudder (GIF plays in the frame), oxygen, last spread; nothing overlaps the submarine. Not checked: a real phone.
- Status: uncommitted

### 2026-11-29 05:25 (UTC+3) — Mahmut Berk Yaman (Claude Code) — branch v0.22-autopilot-wheel — Jam presentation: submarine under water, presentation plan
- **Asked (user):** the submarine on the left pages looked like a shark in the air; put it under water with the tower above, add a Soviet star. Stop editing after that; plan the page order.
- `production/jam-sunum/media/bg_sol.jpg` regenerated: water line extended left along the dark band; hull drawn faint under the surface, conning tower above it with a red star; the old submarine removed.
- New `production/jam-sunum/arkaplan_kes.py` (the script that cuts the 3 page backgrounds from the reference deck), `production/jam-sunum/media/konsept_ilk.webp` (early concept art the user sent, for the planned-vs-result page), `production/jam-sunum/PLAN.md` (page order and what still has to be recorded: intro video, control page, before/after, performance).
- Rebuilt `Downloads/ProjectSilent_Sunum.html` (8.4 MB).
- Checked in the preview at 800x450 (rudder spread). Note: the project has no intro `.mp4`; the intro is a real-time scene.
- Status: uncommitted

### 2026-11-29 05:45 (UTC+3) — Mahmut Berk Yaman (Claude Code) — branch v0.22-autopilot-wheel — Jam presentation: one text template for mechanic pages; clearer submarine
- **Asked (user):** smoother, shorter, explanatory text with one fixed pattern; the submarine under water must still read as a submarine.
- `production/jam-sunum/index.html`: mechanic pages (rudder, oxygen, radio-sonar) now follow one pattern: label, title, one-sentence intro, then three rows AMAÇ / KONTROL / RİSK (the KONTROL row answers the jam theme). Bullet lists removed. Radio-sonar text updated to the GDD: three-letter words, first word DAL (was "SOLARK").
- `production/jam-sunum/media/bg_sol.jpg` (via `arkaplan_kes.py`): submerged hull drawn clean — grey body with a light outline, round bow, stern rudder, portholes, keel line; tower and red star above the surface.
- Rebuilt `Downloads/ProjectSilent_Sunum.html`.
- Checked in the preview at 800x450 (three mechanic spreads) and the background picture. Not checked: a real phone.
- Status: uncommitted

### 2026-11-29 06:37 (UTC+3) — Mahmut Berk Yaman (Claude Code) — branch v0.22-autopilot-wheel — Talking R-48 radio; crew handbook pages 2–16 with in-game animations
- **Asked (user):** make the rest of the handbook pages with GIFs, explaining nearly everything (tutorial or not, from the exit door to the radio). Research the radio mechanic they wrote and add it; otherwise let the tutorial voice come from the radio with a speaker sound, a minimal grow/shrink and a speech wire in place of the 156 number; give it a GIF page.
- Found: MAIN_GDD › Eğitim telsizi (user decisions 11-28 16:29 and 19:30: waveform in the red display, tremble, subtitles). Voice, tremble and subtitles were coded on the stand-in cube `Tutorial_Radio`; the waveform and the hookup to the R-48 model were not.
- Code: `Tutorial/TutorialRadio.cs` (sources at the speaker, voice wire, swell, tremble horizontal only 0.0035 → 0.0012, `Cut` now stops the voice, rest restored on disable), `Tutorial/TutorialConfig.cs` (radioName default `TwoWayRadio`), `Editor/TutorialSetup.cs` (`SetupRadio` wires the R-48; stand-in cube code removed).
- Scene `SampleScene` › `TwoWayRadio` › + `TutorialRadio` (speaker = TwoWayRadio_Speaker_Grille, body = _Case, screen = _Screen, digits = _Screen_Text, unlitSegments = UP_led_red, traceMaterial = UP_radio_led, pulse 0.018, shake 0.0012). Root `Tutorial_Radio` removed: **it was already deleted but unsaved in the open Editor when the task started** (the only unsaved difference, checked against a scene copy under `_Recovery` that was then deleted); saved with this change.
- Assets: `Settings/Gameplay/TutorialConfig.asset` radioName `Tutorial_Radio` → `TwoWayRadio`; deleted `Settings/Gameplay/M_Tutorial_RadioStandIn.mat`; `Models/CrewManual/CrewHandbookConfig.asset` 6 → 16 pages; new `Textures/Pages/Page_07..16.png` and 15 `Gif_*.png`, `Page_02..06.png` repainted.
- Handbook sources: new `Source~/CaptureHandbook.cs`, `Source~/make_handbook_gifs.py`, 15 GIFs in `Source~/gifs/`; `pages.json`, `pages_manifest.tsv`; `BuildCrewManual.cs` + `BuildPages`. Docs: MAIN_GDD, CURRENT_STATE, SYSTEM_MAP, TUTORIAL_LINES.md; project index rebuilt.
- Rigidbody / collider / physics / ProjectSettings / packages: none. Play Mode churn in three font assets and `UP_o2_steam.mat` restored with git checkout.
- Checks: compile 0 errors; EditMode 264/264; Play Mode host (scripted): voice sources at the grille, level up to 0.66 → scale 1.012, wire up to ±0.012, digits hidden, after skip scale 1.0000 / position rest / wire 0; 16 pages opened and turned through all 8 spreads; 0 console errors. NOT tested: real keys and mouse by a player, listening by ear, two players, late join, build, frame rate / memory. In the first Play session the tutorial logged "skipped" without a script calling it; the player's camera had moved from (-0.60, -3.78) to (-0.95, -0.74) in that session, so someone was most likely using the Game view (Tab held); later runs were normal. The `frekans` and `mors` shots were recorded again after a forced code change so the book does not show the first code word (DAL).
- Status: uncommitted

### 2026-11-29 08:27 (UTC+3) — Mahmut Berk Yaman (Claude Code) — branch v0.22-autopilot-wheel — Jam presentation: updated plan, hand-off prompt, logo and icon
- **Asked (user):** answers about the presentation (live, one speaker, HTML link; team names and roles; intro/outro, performance and recordings left empty), a continuation prompt to paste into a new session, and the game's logo and icon for the slides.
- Rewrote `production/jam-sunum/PLAN.md` (answers, team, logos, flow and timing, game facts from `origin/v0.25-main-menu`, current deck state, to-do). New `production/jam-sunum/DEVAM_PROMPTU.md` (the prompt).
- New in `production/jam-sunum/media/`: `ekip_isimli_referans.webp` (the user's labelled team picture, reference only), copies `ikon.png`, `logo_acilis.png`, `logo_solark.png` (from `Assets/Art/Branding/` and `production/icon-refs/`).
- Checked: `git fetch`; the victory cinematic on origin is a plan only (commit 9a3cc0a), no subscriber to `Surfaced`. `index.html` not changed. Scenes, prefabs, ProjectSettings, game code: none. GDD: no change.
- Status: uncommitted

### 2026-11-29 08:32 (UTC+3) — Mahmut Berk Yaman (Claude Code) — branch v0.26-handbook-sunum — New branch for the handbook, radio and presentation work
- **Asked (user):** open a new branch with everything, next after the last branch, named handbook+sunum; the continuation prompt works from and saves to that branch.
- New branch `v0.26-handbook-sunum` from `v0.22-autopilot-wheel` (`4eae2e9`); `-` instead of `+` per AGENTS.md. `origin/v0.25-main-menu` not merged. No old branch tagged or deleted.
- One commit holds the whole working tree: the talking R-48 radio, the 16-page handbook, the jam presentation and `.claude/launch.json`. It covers the earlier entries above marked `uncommitted` for this work (those entries are left as written).
- Updated `production/jam-sunum/DEVAM_PROMPTU.md` and `PLAN.md` for the new branch; project index rebuilt.
- Left untracked on purpose: `dev/` (four Git LFS hook files written into a literal `dev/null` folder).
- Scenes, prefabs, ProjectSettings, packages: nothing new in this task. Tests not rerun (no code change since the 264/264 run above).
- Status: committed; not pushed

### 2026-11-29 08:36 (UTC+3) — Mahmut Berk Yaman (Claude Code) — branch v0.26-handbook-sunum — Pushed v0.26-handbook-sunum to GitHub
- **Asked (user):** push it.
- `git push -u origin v0.26-handbook-sunum` (`f99bedf`, `097e156`; 58 LFS objects, 52 MB), then this log line. No merge, tag or branch deletion. Files, scenes, prefabs, ProjectSettings: only this entry.
- Status: committed; pushed

### 2026-11-29 08:44 (UTC+3) — Mahmut Berk Yaman (Claude Code) — branch v0.26-handbook-sunum — Jam presentation completed to the plan
- **Asked (user):** finish `production/jam-sunum/index.html` per PLAN.md (5 min, one speaker, projector and sound): logo and icon, team names and roles, mechanics with GIFs, marked empty places for intro, outro, 30 s gameplay video and performance; videos play with sound once the files exist. Mid-task: GIF captions were cut off by the frame, needs its own design.
- `production/jam-sunum/index.html`: 13 spreads in the plan's suggested order (cover with `ikon.png`; team with names/roles left to right and `logo_solark.png`; intro; what we made; oxygen, radio-sonar, counter-torpedo, helm wiring with GIFs; three endings + outro; concept ↔ game; performance (empty, marked); why fun + future (only GDD ⬜ items); chaos video; closing with `logo_acilis.png`). Facts checked against `origin/v0.25-main-menu:MAIN_GDD.md`; fixed the old oxygen text ("oyun baştan başlar" → OKSİJEN BİTTİ, back to main menu) and dropped "1984".
- Video places `media/intro.mp4`, `outro.mp4`, `oynanis.mp4`: full-screen with sound, started inside the page-turn key; placeholder text when missing. Image place `media/iki_oyuncu.jpg` likewise. Elapsed-time clock and per-page talk time on screen.
- GIFs shown uncropped in a film-strip frame (`.win.reel`), `kamara.gif` uncropped in the split view.
- New in `media/`: `oksijen.gif`, `mors.gif`, `torpido.gif`, `kablo.gif`, `kamara.gif` (copies from `Assets/Models/CrewManual/Source~/gifs/`). `ekip_1..4.webp` not used: who is who was not answered.
- `production/jam-sunum/PLAN.md`: current state and to-do rewritten.
- Checked in the `jam-sunum` preview: all spreads forward to the back cover; a generated 3 s test clip as `media/intro.mp4` played full screen, unmuted, closed at the end (clip deleted afterwards); console only 404s for the missing video/image files. Not checked: projector, real videos, artifact (not republished).
- Scenes, prefabs, ProjectSettings, game code: none. GDD: no change.
- Status: committed; not pushed

### 2026-11-29 08:52 (UTC+3) — Mahmut Berk Yaman (Claude Code) — branch v0.26-handbook-sunum — Jam presentation: concept ↔ game page in two red frames
- **Asked (user):** the concept ↔ game page left black bars; use a double red-framed layout if needed.
- `production/jam-sunum/index.html`: spread 9's right page now uses the plain page with two stacked red frames (thin inner cream line), each picture at its own aspect ratio with no black bars: "ÖNCE · İLK KONSEPT ÇİZİMİ" and "SONRA · OYUNDAN KAYIT" (`kamara.gif`). Left-page text "Solda/sağda" → "Üstte/altta". Removed the unused split-window CSS use.
- Checked in the `jam-sunum` preview (spread 9 and the spreads after it). Scenes, prefabs, ProjectSettings, game code, GDD: none.
- Status: committed; not pushed

### 2026-11-29 08:58 (UTC+3) — Mahmut Berk Yaman (Claude Code) — branch v0.26-handbook-sunum — Jam presentation: co-op, UI/UX, portraits, presenter tools
- **Asked (user):** leave a UI/UX page (main menu UI comes later); show co-op moments where the two players see each other; apply the suggested improvements; small pinned personal portraits next to the names on the team page.
- `production/jam-sunum/index.html` (14 spreads): new UI/UX spread (empty, marked; image places `ui_ana_menu`, `ui_oyun_ici`); co-op image places `coop_kabin`, `coop_tarif` (spread 3), polaroids `coop_oksijen`, `coop_torpido` (oxygen, torpedo); ending cards `son_battik`, `son_oksijen`. Mechanic spreads: one-line title, one sentence, one KONTROL line, GIF across the right page in a red frame, uncropped. Team rows with pinned portraits: Serhat = `ekip_2`, Sefa = `ekip_1`, Mahmut Berk = `ekip_3`, Turan = `ekip_4` (user's answer).
- Presenter tools: P / `?sunum` presentation mode (missing pictures hidden, spreads with missing files skipped: intro, UI/UX, performance, chaos); N opens the new `production/jam-sunum/notlar.html` (note, clock, page-time bar, next page; its keys turn the deck); R resets the clock; per-spread `data-note`. Optional sounds `media/ses_sayfa.mp3`, `ses_kapak.mp3`, `ses_son.mp3`. Image places accept .webp/.jpg/.png/.gif.
- `production/jam-sunum/PLAN.md`: current state, shot list for the team, to-do.
- Checked in the `jam-sunum` preview: every spread forward; presentation mode visits 1,3–9,12,14 and skips back correctly; notes page gets title/note/next and its arrow keys turn the deck (tested as an iframe: the preview pane opens popups in the same tab, so the real popup window is not tested); no console errors besides 404s for files not yet added.
- Scenes, prefabs, ProjectSettings, game code, GDD: none.
- Status: committed; not pushed

### 2026-11-29 09:06 (UTC+3) — Mahmut Berk Yaman (Claude Code) — branch v0.26-handbook-sunum — Jam presentation: Serhat's portrait straightened
- **Asked (user):** Serhat Can's head looks odd on the team page; make it look like the others.
- New `production/jam-sunum/media/ekip_2_portre.webp` (1000×1000) made from `ekip_2.webp` (original kept): rotated 11.3° about the eye midpoint so the eyes are level, re-cropped so the face size and eye height match the other three portraits; the corners opened by the rotation are filled with a blurred copy of the picture's own background.
- `production/jam-sunum/index.html`: Serhat's pin uses `ekip_2_portre.webp`; the four portrait `alt` texts had lost Turkish letters (Bakir) and were rewritten with the real names.
- Checked in the `jam-sunum` preview (team spread). Scenes, prefabs, ProjectSettings, game code, GDD: none.
- Status: committed; not pushed

### 2026-11-29 09:10 (UTC+3) — Mahmut Berk Yaman (Claude Code) — branch v0.26-handbook-sunum — Jam presentation published; Serhat straightened in the group photo
- **Asked (user):** do everything, commit and push, and give a shareable HTML link to send to friends; also straighten Serhat's head in the group photo, not only in his portrait.
- New `production/jam-sunum/media/ekip_toplu_duz.webp` from `ekip_toplu.webp` (original kept): only Serhat's head is rotated 10.5° (75% of the measured 14° eye tilt) about the chin/beard point inside a soft-edged ellipse, so the neck, collar and the others stay untouched. `index.html` uses it on the team spread.
- `index.html`: link-preview picture `<link rel="artifact-thumbnail" href="media/thumb.jpg">` (new `media/thumb.jpg`, 1200×630 from `logo_acilis.png`); key hint shortened and narrowed so it no longer runs under the page counter on narrow screens.
- Published to https://claude.ai/artifact/93wHXeUWeCyU6DrmnwsbCZ (versions 2–5; the link was already set to "anyone with the link" by the owner). Checked signed-out in the browser pane: cover, team page with portraits and the straightened group photo, oxygen GIF and co-op slot load.
- Pushed `v0.26-handbook-sunum` (`f0e7ce6` before this entry; this entry's commit pushed after it).
- `production/jam-sunum/PLAN.md`: publish state. Scenes, prefabs, ProjectSettings, game code, GDD: none.
- Status: committed; pushed

### 2026-11-29 09:16 (UTC+3) — Mahmut Berk Yaman (Claude Code) — branch v0.26-handbook-sunum — Jam presentation: plain HTML package for a public link
- **Asked (user):** not a claude.ai link; a plain HTML page anyone can open, without showing it was made with AI (yesterday's way).
- Found: yesterday's session prepared `Downloads/project-silent-sunum.zip` for Netlify Drop.
- New `production/jam-sunum/paket_yap.py`: builds `~/Downloads/project-silent-sunum/` and `.zip` with only `index.html`, `notlar.html` and the media the page uses (image places resolved to the file that exists, videos/sounds if present), drops the claude-only `artifact-thumbnail` tag, re-saves PNGs without embedded metadata (the Solark logo carried Canva XMP with the author's name). Ran it: 19 files, 12.0 MB zip, replacing yesterday's zip. Checked: no Claude/Anthropic/AI/artifact text in the HTML, no XMP in PNGs, every referenced file present.
- `production/jam-sunum/PLAN.md`: sharing section. Not done: the upload itself (Netlify Drop needs the user's drag and sign-in).
- Scenes, prefabs, ProjectSettings, game code, GDD: none.
- Status: committed; pushed

### 2026-11-29 09:20 (UTC+3) — Mahmut Berk Yaman (Claude Code) — branch v0.26-handbook-sunum — Old claude.ai presentation link deleted
- **Asked (user):** delete the old claude.ai link.
- Deleted the artifact https://claude.ai/artifact/93wHXeUWeCyU6DrmnwsbCZ (link no longer works; not restorable). The deck stays in `production/jam-sunum/` and the plain HTML package in `~/Downloads/project-silent-sunum/`.
- `production/jam-sunum/PLAN.md`: sharing line updated. Scenes, prefabs, ProjectSettings, game code, GDD: none.
- Status: committed; pushed

### 2026-11-29 09:27 (UTC+3) — Mahmut Berk Yaman (Claude Code) — branch v0.26-handbook-sunum — Jam presentation: no on-screen timer; single-file HTML
- **Asked (user):** remove the clock in the lower left and the other helper text the audience does not need; give the deck as HTML without anyone signing in anywhere, like yesterday.
- Found: yesterday's no-login link was the claude.ai artifact (deleted today at the user's request) plus the single file `Downloads/ProjectSilent_Sunum.html`. The GitHub repo is private, so no public link can be made from it.
- `production/jam-sunum/index.html`: `#clock`, `#counter`, `#hint` hidden (timing and page number only in the N notes window); `openNotes` writes an embedded notes page into a blank window when `window.NOTES_HTML` exists (single-file build).
- `production/jam-sunum/paket_yap.py`: also writes `~/Downloads/ProjectSilent_Sunum.html` (16.1 MB) with all media as data URIs and `notlar.html` embedded. Ran it; checked a temporary copy in the preview (14 images, 0 broken, notes page embedded, clock/counter/hint hidden), copy deleted. No Claude/AI text in the file.
- `production/jam-sunum/PLAN.md`: single-file line. Scenes, prefabs, ProjectSettings, game code, GDD: none.
- Status: committed; pushed

### 2026-11-29 09:35 (UTC+3) — Mahmut Berk Yaman (Claude Code) — branch v0.26-handbook-sunum — Jam presentation on a public GitHub Pages link
- **Asked (user):** yes, set up a public link from their GitHub account (no Claude, no sign-in for viewers).
- Created the public repo `mbyaman/project-silent` (description "Project Silent - Solark Studio"; issues/wiki/projects off) through the GitHub API with the user's stored git credential, pushed the package from `paket_yap.py` (index.html, notlar.html, 17 media files, `.nojekyll`) as one commit "Project Silent sunumu" by Mahmut Berk Yaman with the GitHub noreply e-mail and no AI attribution (user asked for no AI traces). Enabled GitHub Pages (main, root).
- Live: https://mbyaman.github.io/project-silent/ — checked in the browser pane: 14 images, none broken; timer/counter hidden; pages turn.
- `production/jam-sunum/PLAN.md`: link and update steps. Scenes, prefabs, ProjectSettings, game code, GDD: none.
- Status: committed; pushed
### 2026-11-29 05:08 (UTC+3) — Turan (Claude Code) — branch v0.23-ps1-sound — Victory finale "Güvenli sular"
- **Asked (user):** an outro in the opening intro's style that plays when the crew reaches Soviet waters, following the shot plan `Guvenli_Sular_Cekim_Plani.pdf` (26 s: water line, strap on the American sonar, two comrades with two radio lines, open sea, PROJECT SILENT card). Decisions: after the card the game stays on the last screen (a main menu will come later); the two radio lines are not recorded yet, subtitles hold their place.
- Helpers: `unity-shader-specialist` agent (sea and sky shaders), `unity-editor-mcp` + `unity:unity-cli` skills (Editor, Play Mode checks), `unity-vfx-game-feel` skill (water runoff, spray, mist), `project-docs-update` skill (paperwork). `sound-designer` not used: the shot plan already names every cue and its moment, and the cues are synthesised like the opening's.
- Added scripts: `Assets/Scripts/Intro/OutroDirector.cs` (scene object `Outro`; polls `SubmarineDrive.surfaced` on every peer, plays 5 shots on its own camera with `IntroTimeline`, Tab-hold / Space / Enter / Esc skip to the card, radio lines with a subtitle-only fallback and squelch, stand-in agents with `OutroLookAt`, URP Bokeh DOF volume for the strap shot; ends the run: the server sets `MandatoryEventDirector.Held` and disables `OxygenStation` + `TorpedoStation`; locally it disables PlayerMotor / PlayerInteractor (local player), the Oxygen / Periscope / Torpedo presenters, InviteOverlay and TutorialPresenter, hides player renderers and screen-space canvases, blanks the other cameras' culling masks and mutes the mixer's `SfxVolume` (−80 dB; saved levels untouched, `AudioLevels.ApplyAll` on restore); the card stays), `OutroStage.cs` (radial wave-grid sea, dawn skybox, low sun, runoff / breach spray / mist particles, strap + buckle cubes on `Listening_Receiver_Rack`, surface ↔ cabin look switch that hides the canyon renderers, the script-drawn fish / jellyfish / motes, the underwater volume, bubbles and searchlights while on the surface; restores everything on destroy), `OutroScreens.cs` (cinema bars, PT Mono subtitle, water veil and drops, black card with the opening's title, skip hint), `OutroAudio.cs` (synthesised beds and cues, the PS1 strap creak, routed to Music; voice to Voice), `OutroConfig.cs`, `OutroLookAt.cs`, `Assets/Scripts/Editor/OutroSetup.cs` (menu *Under Pressure/Setup/Outro*).
- Added shaders (agent): `Assets/Environment/Outro/Sea_Outro_Surface.shader` (Gerstner waves, sky-gradient reflection, sun glitter, hull collar and wake foam, underside colour, URP fog), `Assets/Environment/Outro/Sky_Outro_Dawn.shader` (overcast stratus, warm horizon band).
- Added assets (setup menu): `Assets/Settings/Gameplay/OutroConfig.asset`, `Assets/Art/Outro/M_OutroSea.mat`, `M_OutroSky.mat`, `M_OutroSpray.mat` (URP Particles/Unlit, transparent), `M_OutroStrap.mat`, `M_OutroBuckle.mat` (URP Lit); `Assets/Audio/Outro/Voice/VOICE_LINES.md` (VO_12 / VO_13 MiniMax text, subtitles, windows).
- Scene: `Assets/Scenes/SampleScene.unity` › new root GameObject `Outro` › Transform (0,0,0) + `OutroDirector` (config → OutroConfig.asset, strapCreak → `hull_strap_creak.wav`). The Editor's scene save also rewrote one TMP `m_TextStyleHashCode` (0 → −1183493901, Editor churn). Rigidbody / collider / physics: none (the strap's primitive colliders are destroyed at creation). Prefabs / ProjectSettings / packages: none by this task (ProjectSettings.asset, the three font SDF assets, `UP_o2_steam.mat` and `under-pressure.slnx` were already modified before this task and were left alone).
- Checks (Play Mode host, Unity CLI): compile 0 errors; both shaders 0 messages; `PlayNow` and a real run (boat placed 2 m short of the exit trigger) → surfacing in ~11 s → the finale started by itself at depth 34; frames captured at 1.5, 4.5, 11.1, 16, 20.5, 22.4 and 26 s: shot 1 sail awash with runoff, shot 3 lit cabin with both stand-ins and the subtitles at 10.8 / 14.0 s, shot 4 boat with wake and no sea life, card holding; second pass after the last fixes: shot 2 live with the focus volume on (strap, buckle and sonar screen readable, softly out of focus around them), the glance at ~16.7 s (helmsman turns back over his left shoulder, sonar man turns toward him), skip from shot 3 → card with stand-ins and sea off and no errors, a forced power cut before the finale → cabin lamps lit (12.0) in shots 2–3; the card held ~90 s with oxygen disabled, events held, `SfxVolume` −80, no scene reload, no console errors. Fixed during testing: mixed-mode particle velocity curves (paused the Editor on error), emitter box axes, the tutorial keeping the cabin dark, script-drawn fish above the water, the strap hidden behind the face plate, framing of shots 2 and 4.
- NOT tested: a second player (KCP/Steam) seeing the finale, late join after surfacing, a build, listening by ear (all levels are starting values), the skip keys pressed for real (skip tested through the timeline call), skipping during shot 1.
- Status: committed (branch v0.27-endings); pushed

### 2026-11-29 05:25 (UTC+3) — Turan (Claude Code) — branch v0.23-ps1-sound — F4 dev key: jump to the exit
- **Asked (user):** a quick way to try the victory finale.
- `Assets/Scripts/Submarine/SubmarineDrive.cs` + `ServerDevJumpToExit()` (host / offline only; puts the boat 1 m past the exit's surfacing point; ignored while already surfacing). `Assets/Scripts/Events/MandatoryEventDevKeys.cs` + F4 calls it (Editor and development builds, host only, like F5-F12).
- Scene / prefab / physics / ProjectSettings: none.
- Checks (Play Mode host): jump → surfacing at depth 11.8 → 26.9 → 34.0, finale started by itself (~9 s). The key press itself was not pressed by hand (method called directly).
- Status: committed (branch v0.27-endings); pushed

### 2026-11-29 06:11 (UTC+3) — Turan (Claude Code) — branch v0.23-ps1-sound — Finale: water on the lens instead of the grey veil
- **Asked (user):** the drop transition at the start of the finale looked bad; fix it.
- Found: shot 1 opened on a flat grey-green overlay at 70 % with a tiled blob texture fading out in 0.35 s, and the second wave at ~3 s raised the same overlay. Neither is in the shot plan (it asks for a hard cut to the breach).
- Helpers: `unity-shader-specialist` agent (lens shader), `unity-editor-mcp` + `unity:unity-cli` (Play Mode frames), `unity-vfx-game-feel` (timing of spray, wash, run-off).
- Added `Assets/Environment/Outro/Outro_LensWater.shader` ("UnderPressure/Outro_LensWater", uGUI): the shot's picture refracted by drops on the glass (sparse beads of mixed size + running drops with trails, `_BeadScale` 22, `_BeadDensity` 0.3) and by a sheet of water below a wobbling line (wavy refraction, 7-tap blur, tint, meniscus highlight); exact pass-through when both are 0. Material `Assets/Art/Outro/M_OutroLens.mat` (made by the setup menu).
- Changed: `OutroScreens.cs` (veil image and drops texture removed; full-screen `Lens` RawImage under the bars with the lens material, `ShowLens` / `SetLens`), `OutroDirector.cs` (shot 1 renders into a screen-sized RenderTexture shown through the lens, other shots render straight to the screen; hard cut at 0 s; spray drops 0.2–2.7 s, the wave's sheet rises over the lens 2.85–3.12 s and drains 3.3–4.0 s, drops left behind run off by ~4.7 s with the drip; camera dips 0.16 m into the crest; texture released on restore), `OutroConfig.cs` (+ `lensMaterial`), `Editor/OutroSetup.cs` (+ `M_OutroLens.mat`).
- Scene: setup menu re-run and the scene saved: `SampleScene.unity` › `Outro` › `OutroDirector` unchanged fields (config asset gained `lensMaterial`). Prefabs / physics / ProjectSettings: none.
- Checks (Play Mode host): lens shader 0 messages, no console errors; frames at 1.3 s (scattered spray drops refracting the sail), 3.0 s (sheet over the whole lens, blurred and wavy), 4.0 s (drops running off), 4.3 s (nearly clean). A first pass with the shader's own bead density looked like rain on a window and was thinned.
- NOT tested: two players, a build, other screen sizes than the Game view (the texture follows `Screen` size), by ear.
- Status: committed (branch v0.27-endings); pushed

### 2026-11-29 07:00 (UTC+3) — Turan (Claude Code) — branch v0.23-ps1-sound — Defeat ending "Sessizlik" (WIP, not verified)
- **Asked (user):** a bad-ending version of the finale; plan approved (both losses; the card stays; shot plan proposed by Claude).
- Added: `Assets/Scripts/Intro/EndingRun.cs` (shared run-ending/restore + stand-in spawner, now used by `OutroDirector`), `DefeatDirector.cs`, `DefeatConfig.cs`, `DefeatStage.cs`, `DefeatTrackScreen.cs`, `DefeatAudio.cs`; `OutroSetup.cs` also builds `Assets/Settings/Gameplay/DefeatConfig.asset` (PS1 hull clips, VO_14-16 subtitle-only) and scene object `Defeat`; `OutroDirector` skips when a defeat is pending; `MandatoryEventDevKeys` F3 (oxygen burst via the stand-in partner) / Shift+F3 (four hull hits); `VOICE_LINES.md` rows VO_14-16 (writer agent).
- Scene: `SampleScene.unity` › new root `Defeat` › `DefeatDirector` (config → DefeatConfig.asset, shared → OutroConfig.asset). Physics / prefabs / ProjectSettings: none.
- Checks: compiles (0 errors); setup menu ran. NOT verified: the defeat has not been seen playing — in the test the oxygen pressure stayed at 25 % after `ServerSetPressure(99.5)` (cause not found yet), the torpedo path was not tried; victory not re-tested after the EndingRun refactor; GDD / CURRENT_STATE / SYSTEM_MAP not updated yet.
- Status: committed (branch v0.27-endings); pushed

### 2026-11-29 08:19 (UTC+3) — Turan (Claude Code) — branch v0.23-ps1-sound — Defeat ending "Sessizlik" finished and checked
- **Asked (user):** finish the bad ending; then: one F3 key for both deaths (Shift+F3 removed) and the same film for both, with the oxygen-cylinder cabin scene (a torpedo hit can damage the cylinders too).
- Changes since the 07:00 entry: `DefeatDirector.cs` always builds the cabin's last moment as the burst cylinders (steam, sparks, hiss); shot 2 camera moved inside the canyon corridor ahead of the bow (it was inside the rock wall: black frame); shot 4 call-lamp light 1.6 → 0.12 intensity, range 0.6 → 0.35 m, camera wider; `DefeatStage.cs` + `HideNearRadio` (hides `Tutorial_Radio`'s stand-in cube for the radio shot, restored after), top fill 30 → 220, steam alpha halved; `DefeatTrackScreen.cs` LIVE tag removed (it sat under the skip hint); `MandatoryEventDevKeys.cs` F3 = four hull hits (the oxygen path could not reach 100 %: `ServerSetPressure` clamps below the max and the fill needs two players; F3 with the stand-in partner stayed at 25 % in the test, cause not traced).
- Scene / prefab / physics / ProjectSettings: none since the 07:00 entry (`Defeat` object as logged there).
- Checks (Play Mode host): four hull hits → defeat started at +1 s; frames: cabin red alarm with steam over the cylinders and both stand-ins (3.1 s), boat sinking in the canyon with bubbles (6.7 / 10.5 s), phosphor SIGNAL LOST / STOLEN struck (16 s), radio in the dark with the amber lamp and the subtitle (21.3 / 25.1 s), card (28.5 s) held 40 s with Play Mode running; no console errors. Victory re-tested after the `EndingRun` refactor (F4 jump → surfaced → finale, SfxVolume −80, oxygen stopped, events held, no errors). One earlier run ended Play Mode right after the card with a normal shutdown in the console (transport closed); no game code was found that stops Play Mode, and the next run held; treated as a manual stop.
- NOT tested: a real oxygen burst through play (only hull hits), two players, late join, a build, listening by ear, skip during the defeat.
- Status: committed (branch v0.27-endings); pushed


### 2026-11-29 09:31 (UTC+3) — Codex — branch v0.28-merge — Sovyet temalı kontrol şeması
- Changed: production/props/kontrol-semasi.png (1536 × 1024) eklendi.
- Why: Sol tıkla etkileşimi, sağ tıkla yakınlaştırmayı, Ctrl ile çömelmeyi ve Shift ile koşmayı tek bir basılı kartta göstermek.
- Checks: Dört Türkçe etiket, farelerin taralı düğme yönleri ve tuş çizimleri görsel olarak doğrulandı. Sahne, prefab, fizik, paket ve ProjectSettings değişikliği yok.
- Status: uncommitted

### 2026-11-29 09:35 (UTC+3) — SefaSelim (Claude Code) — branch v0.28-merge — Merge v0.26-handbook-sunum and v0.27-endings; ending cards lead to the main menu
- **Asked (user):** commit and push everything; new branch; merge v0.26-handbook-sunum with no data loss, then v0.27-endings with no data loss; push the new branch.
- v0.25-main-menu: last commit 1275b65 (font atlases + the user's own Editor edits saved in the scene: Crew_Button moved to (0, 1.482, −4.172), new `Chalk_Group_3_Text (1)`), pushed.
- Branch `v0.28-merge` from v0.25-main-menu (v0.26 and v0.27 already used by the incoming branches).
- Merge 1 `1fa1b5f` (v0.26-handbook-sunum, base 4eae2e9): 32 files changed on both sides. `SampleScene` merged object by object (scratchpad `scene_merge3.py`): 10 objects ours-only, 1 theirs-only, 1 merged line by line (SceneRoots), 83 added by us, 6 added by them, 5 removed by them (the old `Tutorial_Radio` stand-in cube and its components, replaced by the talking R-48 radio), 0 conflicts. MAIN_GDD: later "Son güncelleme", history lines from both sides by time; CURRENT_STATE / SYSTEM_MAP / WORKLOG: both sides' entries kept. Project index: ours, rebuilt after.
- Merge 2 `49bf1a3` (v0.27-endings, base efcdf29): 29 files on both sides. `SampleScene`: 11 ours-only, 89 added by us, 6 added by them (`Outro`, `Defeat` with their directors), 5 objects we had removed (the stand-in radio, removed in merge 1) stay removed; one conflict, the SceneRoots list, resolved as the union (40 roots; the removed radio's id dropped; every parentless transform listed). MAIN_GDD: their ending texts replace our end-screen lines and the old "Kazanış sinematiği" placeholder (their newer design); the rest both sides.
- No-data-loss check (scratchpad `verify_merge.py`, per merge): every file changed on one side equals that side; every line either side added survives, except the superseded GDD lines above and older "Son güncelleme" stamps.
- Integration: `GameFlow.EndingCard(cardTime, reason)` (+ `CardHoldSeconds` 6): once an ending film's PROJECT SILENT card has been up 6 s (or a key/click after 1.5 s) the server ends the game for both players (EndGameMessage → menu); a client may leave early. Called from `OutroDirector` (Victory) and `DefeatDirector` (Sunk / OxygenBurst by cause). Their endings stop the oxygen/torpedo stations, so the old restart path (→ menu) only runs if a film is switched off.
- Scene, prefabs: SampleScene as merged (no manual edits). ProjectSettings, packages: none in this step.
- Checks: compile 0 errors; EditMode 274/274; merged scene: Outro, Defeat present, Tutorial_Radio gone, Crew_Button at the user's spot, 0 missing scripts, 40 roots. Play Mode host: four forced hull hits → defeat film → skipped to the card → main menu with "DENİZALTI BATTI. MÜRETTEBAT KAYIP."; OYNA → surfaced → victory film → card → main menu with "GÖREV TAMAMLANDI. YOLDAŞLAR VATANDA."; console 0 errors/warnings.
- `IntroConfig.asset` › playInEditor true → false → true (temporary; unchanged).
- Not tested: the endings and the card hand-off with two players; the handbook pages and the R-48 radio by hand after the merge.
- Status: committed; pushed (new branch)


### 2026-11-29 09:35 (UTC+3) — Codex — branch v0.28-merge — Kontrol kartındaki fare etiketleri
- Changed: production/props/kontrol-semasi.png üzerindeki “SOL TIK” ve “SAĞ TIK” yazılarının yerleri kâğıt dokusuyla dolduruldu.
- Why: Basılacak düğme fare çizimindeki taramadan okunuyor.
- Checks: İki etiket alanı dışında kartın pikselleri korundu. Sahne, prefab, fizik, paket ve ProjectSettings değişikliği yok.
- Status: uncommitted

### 2026-11-29 09:38 (UTC+3) — SefaSelim (Claude Code) — branch v0.28-merge — Danger marker more transparent
- **Asked (user):** the "!" blocks things behind it (picture: over the radio's display); make it more transparent.
- `Assets/Scripts/UI/DangerMarkersHUD.cs`: + `farAlpha` 0.75 (was full opacity); `nearAlpha` 0.12 → 0.04; `fadeStart` 4.5 → 6 m; `fadeEnd` 1.2 → 1.5 m; `lookRadius` 0.3 → 0.4; dark halo alpha 0.42 → 0.25; glow 0.38/0.26 → 0.26/0.17.
- Checks: compile 0 errors; Play Mode host: markers at 0.74–0.75 from mid-cabin. Not measured: the close-and-looked-at value (the test camera did not centre the radio).
- `IntroConfig.asset` › playInEditor true → false → true (temporary; unchanged).
- Status: committed; pushed


### 2026-11-29 09:42 (UTC+3) — Codex — branch v0.28-merge — Kanyon taraması baskı görseli
- Changed: production/props/kanyon-taramasi.png (1024 × 1536) eklendi.
- Why: Kabindeki mevcut haritadan yola çıkarak kanyon bağlantılarını, kuzeye giden kısa rotayı ve mürettebat notlarını daha okunaklı bir basılı haritada göstermek.
- Checks: Başlangıç, çıkış, merkez hattı ve iki dış döngü kaynak haritayla görsel olarak karşılaştırıldı. 100 m ölçek çubuğu iki dış açıklık arasındaki yatay uzaklığa göre ayarlandı. Görsel bağımsız bir PNG; sahne, prefab, fizik, paket ve ProjectSettings değişikliği yok.
- Status: uncommitted

### 2026-11-29 09:43 (UTC+3) — SefaSelim (Claude Code) — branch v0.28-merge — Controls poster next to the Morse chart
- **Asked (user):** hang a poster like the given picture (KONTROLLER: left click interact, right click zoom, Ctrl crouch, Shift run) in the empty space right next to the Morse chart.
- Texture: `production/props/kontrol-semasi.png` (the same poster, 1536×1024, already in the repo) copied to `Assets/Models/CabinDecor/ControlsPoster/T_ControlsPoster.png` (aniso 4, max 2048); new `M_ControlsPoster.mat` (URP Lit, base colour 0.82/0.80/0.76, smoothness 0.1).
- Scene `SampleScene` › new root `Decor_ControlsPoster` (Quad, collider removed, no shadows) at (−2.054, 1.25, 3.72), rot (0, −90, 0), scale (0.54, 0.36, 1), on the port wall panel (visible surface x −2.058) past the hull rib right of the chalk chart; children `Tape_0`, `Tape_1` (8 × 2.4 cm, existing `M_LidarMap_Tape`). No physics colliders.
- Checks: renders from the radio corner and close up (readable, flat on the wall, clear of the rib and the chart).
- Status: committed; pushed

### 2026-11-29 09:55 (UTC+3) — SefaSelim (Claude Code) — branch v0.28-merge — The American boat's own labels in English
- **Asked (user):** translate all Russian text in the submarine to English (it is an American submarine). Decision (asked): the two Soviet radios on the desk (R-4 receiver: RADIOPRIEMNIK / USILENIE; R-48: RADIOSTANTSIYA, SDELANO V SSSR, …) stay Russian.
- Found by scanning the scene texts, the code, the Source~ generators and close-up renders (Cyrillic + transliterated Russian). Not changed: spoken Russian voice lines (the Soviet handler), the main menu (outside the boat), Turkish helper words.
- New editor `Assets/Scripts/Editor/EnglishLabelsSetup.cs` (Under Pressure/Setup/English Labels): hides the Russian letters modelled into meshes and lays an English TextMeshPro (PT Mono SDF; printed-ink labels dark 0.09/0.08/0.07, cream ones keep their colour) in the same plane (thin local axis turned to the cabin), place and size: Torpedo_Joystick_Legend_Text TORPEDA→TORPEDO; Torpedo_Screen_Plate_Text EKRAN T-1→DISPLAY T-1; Lever_SKOR_Name_Text SKOR · HIZ→SPEED · HIZ; Lever_DIFF_Name_Text DIFF · DERİNLİK→TRIM · DERİNLİK; Helm_Rudder_Scale_Legend (1) RUL→SPEED (it is the speed dial); Helm_Rudder_Scale_Legend RUL→RUDDER; Helm_Heading_Scale_Legend KURS→HEADING; Helm_Depth_Scale_Legend METR→DEPTH (dial legends one fixed size 0.1); Helm_Reset_Legend RUL / SBROS→RUDDER / RESET; Helm_Bureau_Lettering POST 01 / SHCH-17→POST 01 / SSN-417; Wire_Cabinet_Junction_Print RUL 27 V→RUDDER 27 V. Scene texts: Fire_Button_Label PUSK→FIRE; Hand_Wire_Note_Header_Text POST 01 / RUL→POST 01 / RUDDER.
- Scene `SampleScene`: new root `English_Labels` (11 TextMeshPro children); the 11 label MeshRenderers above `enabled` true → false; 2 TMP texts changed. No colliders/physics.
- Textures regenerated: torpedo screen (`make_torpedo_screen.py`: TORPEDA SYSTEM→TORPEDO SYSTEM, SHCH-17→SSN-417; Ready/Loading/Empty, the layer PNGs and the 21 loading frames); paper map (`make_lidar_map.py`: Щ-17 / 1986→SSN-417 / 1986).
- Code: `CrewPanel.cs` terminal "ПОЛЕВОЙ ТЕРМИНАЛ ПТ-17"→"FIELD TERMINAL FT-17", "МАТРОС-ПОДВОДНИК"→"SUBMARINER". Sources for later rebuilds: `TorpedoStationSetup.cs` (FIRE), `HandwrittenNotesSetup.cs` (POST 01 / RUDDER), `build_helm_torpedo_station.py` (TORPEDO, DISPLAY T-1), `build_helm_levers.py` (SPEED · HIZ, TRIM · DERİNLİK) — the FBX models were not rebuilt (the overlay labels cover them).
- Checks: compile 0 errors; renders of the helm, the dials, the levers, the torpedo module and the wire cabinet (all English, readable, in place).
- Not changed (not Russian words): the hull marking K-27 outside on the sail; "POST 01" kept (English word).
- Status: committed; pushed

### 2026-11-29 10:01 (UTC+3) — SefaSelim (Claude Code) — branch v0.28-merge — No top status line; intro and tutorial skip by holding Space (bottom right, grey-white); user's canyon map
- **Asked (user):** remove the F2 / join text at the top; the intro's Tab skip at the top right goes: hold Space at the bottom right, same logic, text centred, greyish white instead of green; replace the paper map with the given picture.
- `InviteOverlay.cs`: the OnGUI status line (Steam · host · F2) removed (the F2 list fallback stays).
- `IntroDirector.cs`: Space held fills the bar (was Tab); the instant skip on Space/Enter/Esc removed. `IntroScreens.cs`: hint and bar anchored to the bottom-right corner (centre 240 px from the right, bar 26 px up), centred, grey-white 0.80/0.82/0.84 (track 0.55/0.57/0.60). `IntroConfig.cs` + `IntroConfig.asset` › skipHintText "TAB BASILI TUT - GEÇ" → "SPACE BASILI TUT · GEÇ".
- Tutorial too (same "hold Tab at the top right at the start" prompt): `TutorialPresenter.cs` Space held (was Tab), hint bottom right (−280, 34), centred over a centred 260 px bar, grey-white; `TutorialConfig.cs` + `TutorialConfig.asset` › skipHint "TAB BASILI TUT · EĞİTİMİ ATLA" → "SPACE BASILI TUT · EĞİTİMİ ATLA". Space has no other use in the cabin (no jump).
- Map: `Assets/Models/CabinDecor/LidarMap/T_LidarMap.png` replaced with the user's drawing (`production/props/kanyon-taramasi.png`, 1024×1536, lossless; the pasted copy kept as `Source~/kanyon_taramasi_user.webp`); `make_lidar_map.py` now writes only `Source~/generated_preview.png`.
- Checks: compile 0 errors; Play Mode captures: intro prompt bottom right, centred over its bar; tutorial prompt bottom right; no text at the top; render of the new map beside the first aid kit. Not tested: holding Space by hand (keyboard input not simulated).
- Status: committed; pushed

### 2026-11-29 10:13 (UTC+3) — SefaSelim (Claude Code) — branch v0.28-merge — Tutorial: last lesson points at the green crew (invite) button
- **Asked (user):** add the recorded `INV_00.wav` ("İşte burdan da diğer yoldaşınızı davet edebiliyosunuz. Deneyin tuşa basın!") as the last lesson, after the exit valves and before the end; inviting stays possible before and after; light up the green invite button and do not forget its outline.
- Helpers: `unity:unity-cli` (Editor), `project-docs-update`; no agent fits a one-step lesson addition built on the existing lesson pattern.
- `Assets/Scripts/Tutorial/TutorialConfig.cs`: `Puzzle` + `Invite = 8` (existing values unchanged).
- `Assets/Scripts/Editor/TutorialSetup.cs`: 9th lesson `Invite` (intro INV_00, no hints): spot on `Crew_Button` (offset (0, −0.03, 0), light from (0.25, 0.95, 1.4)), outlines `Crew_Button_Cap`, `Crew_Button_Bezel`, `Crew_Button_Base`, `Crew_Button_Plate`; both line regexes accept `INV_`.
- `Assets/Scripts/Tutorial/TutorialDirector.cs`: `Invite` solved at once like `ExitValves` (info only: moves on when the line ends).
- `Assets/Scripts/Menu/CrewButton.cs`: while the tutorial is active on the Invite lesson the cap emission pulses 2.5×–6× (sine, ~1.6 s period); otherwise back to 1× (3.5× on hover as before). The tutorial director is found with `FindObjectsInactive.Include` (the networked scene object is inactive until spawned; the first try found nothing).
- `Assets/Audio/Tutorial/Voice/TUTORIAL_LINES.md`: row INV_00 before TUT_99.
- `Assets/Audio/Tutorial/Voice/INV_00.wav` (user's recording, 32 kHz mono 4.06 s) processed like the other new lines: `Source~/add_radio_ends.py` list + INV_00 → trimmed speech 3.83 s, −16 LUFS, radio bursts from TUT_O1, 44.1 kHz mono 4.40 s; original kept in `Source~/new_lines_original/INV_00.wav`. The other seven lines re-ran from their kept originals byte-identical (TOR_00 md5 unchanged).
- `Assets/Settings/Gameplay/TutorialConfig.asset`: re-filled by `Under Pressure/Setup/Tutorial` (30 lines, 9 lessons). Scene: setup re-saved SampleScene, no change in the file. Prefabs, ProjectSettings, packages: none.
- Checks (Play Mode, host): log `lesson 9/9: Invite` → `Invite solved after 0 hint(s)` → `finished`; 4 outlines on the button parts; cap emission (0.13, 0.56, 0.13) ×2.5+ during the lesson, (0.05, 0.22, 0.05) after; render: spot centred on the button, cap glowing; 0 console errors. Not checked: the outline blink in the real game camera (QuickOutline does not draw in the off-screen render camera), a second player over Steam.
- Not committed: the dynamic TMP font assets (runtime glyph churn) and the user's new untracked `Assets/Audio/Outro/Voice/LOS_00–02, WIN_00–01.wav`.
- Status: committed

### 2026-11-29 10:21 (UTC+3) — SefaSelim (Claude Code) — branch v0.28-merge — Ending radio lines: WIN_00–01 (victory) and LOS_00–02 (defeat)
- **Asked (user):** put the recordings in `Assets/Audio/Outro/Voice` into the endings in step with the subtitles: WIN for the victory, LOS for the defeat, in order from 00.
- Helpers: `unity:unity-cli` (Editor), `project-docs-update`; no agent fits linking recordings to existing voice slots.
- Recordings (user's, 32 kHz mono): levelled with ffmpeg 9.0.2 loudnorm I −16 LUFS / TP −1.5 dB / LRA 11, 32 kHz mono kept, like the intro lines: WIN_00 −21.7 → −16.5, WIN_01 −24.2 → −17.3, LOS_00 −23.1 → −17.3, LOS_01 −23.2 → −16.0, LOS_02 −22.5 → −16.0 LUFS; originals in `Assets/Audio/Outro/Voice/Source~/original/`. Lead-in silence 0.12–0.16 s.
- `Assets/Scripts/Editor/OutroSetup.cs`: voice tables use the recordings' names (VO_12/13 → WIN_00/01, VO_14/15/16 → LOS_00/01/02; timings and subtitles unchanged); new `LinkVoice` (renames the config's line id by index, keeps timings, links the clip) and `LinkVoiceOnly()` (links both endings' recordings without rebuilding materials or scene objects). The full Outro setup was not re-run.
- `Assets/Settings/Gameplay/OutroConfig.asset` › voiceLines[0..1] › id VO_12/VO_13 → WIN_00/WIN_01, clip none → WIN_00/WIN_01.wav. `Assets/Settings/Gameplay/DefeatConfig.asset` › voiceLines[0..2] › id VO_14/15/16 → LOS_00/01/02, clip none → LOS_00/01/02.wav.
- `Assets/Audio/Outro/Voice/VOICE_LINES.md`: names, real lengths. Scenes, prefabs, ProjectSettings, packages: none.
- Checks (Play Mode, host): victory (surfaced): WIN_00 window 10.80–12.87 s, sampled playing 0.09 s in at 10.87 s; WIN_01 14.00–16.60 s, 0.49 s in at 14.47 s. Defeat (sunk): LOS_00 19.80–21.73 s; LOS_02 24.40–25.84 s, 0.81 s in at 25.19 s; LOS_01 linked, 22.00–23.96 s (between samples). Subtitle windows = clip lengths. No "no recording" log, 0 console errors. Not tested: two players, a build.
- Status: committed


### 2026-11-29 10:28 (UTC+3) — SefaSelim (Claude Code) — branch v0.28-merge — Tutorial: Morse chart spotlight centred and widened
- **Asked (user):** the Morse lesson's light falls a little to one side; centre it and make sure it covers the whole chart, widen it if needed.
- Helpers: `unity:unity-cli` (Editor); no agent fits a one-light fix.
- Cause: the aim point came from the bounds of every renderer under `Morse_Chalk_Chart`, and one chalk word, `Chalk_Group_3_Text (1)`, sits on the aft door at (−0.03, 1.18, −4.14), so the "centre" was (−1.01, 1.10, −0.49) instead of the chart's (−2.05, 1.10, 2.63). Also the lamp hung high, and a slanted light is brightest level with the lamp, so the top rows were lit and V–Z sat in the dim edge. (The chalk word on the door was left where it is.)
- `Assets/Scripts/Tutorial/TutorialConfig.cs`: `Spot` + `angle` (0 = the shared `spotAngle` 42°).
- `Assets/Scripts/Tutorial/TutorialPresenter.cs`: each lesson light takes its spot's own cone (inner = 0.55 × angle).
- `Assets/Scripts/Editor/TutorialSetup.cs`: new `ClusterCentreOffset` (bounds of the renderers within 1.5 m of their median); Morse chart spot aim = chart cluster centre (−2.054, 1.101, 2.630), lamp offset (1.4, 1.2, −0.2) → (1.6, 0.15, 0) (straight in front, level with the chart), cone 42° → 70°. The other two Morse lights (radio, sonar) unchanged.
- `Assets/Settings/Gameplay/TutorialConfig.asset`: re-filled by *Under Pressure/Setup/Tutorial*. Scene: setup re-saved SampleScene, no change. Prefabs, ProjectSettings, packages: none.
- Checks (Play Mode, Morse lesson): the light's ray hits the wall at (−2.01, 1.00, 2.63); renders from the cabin and from the helm side show the whole chart (E/T to R–W, A to Z) in the bright pool, centred; 0 compile errors.
- Status: committed

### 2026-11-29 10:31 (UTC+3) — Turan (Claude Code) — branch v0.28-merge — Main menu music
- **Asked (user):** add our main menu music (given .wav) so it plays nicely in the main menu.
- New `Assets/Audio/Menu/menu_theme.wav` (+ folder and file .meta; import: Vorbis, quality 0.7, Streaming, load in background, normalize off, 2D).
- `MainMenuConfig.cs`: + `music`, `musicVolume` 0.85, `musicStart` 3.3 s, `musicGap` 2.5 s, `bedUnderMusic` 0.6.
- `MenuAudio.cs`: + `MenuMusic` source (Music channel, low-pass): fades in with the bed, plays from 3.3 s, restarts 2.5 s after it ends, ducks with dialogs (×0.63), on the dive sweeps 22 kHz → 500 Hz and fades out; the bed is lowered to 60 % when music is set.
- `MainMenuSetup.cs`: the setup menu also fills `music`.
- Asset `Assets/Art/MainMenu/MainMenuConfig.asset` › `music` (none → menu_theme.wav). Scenes, prefabs, physics, ProjectSettings, packages: none.
- Checks: recompile 0 errors; Play Mode in MainMenu: `MenuMusic` playing, volume 0.85, mixer group Music, bed 0.36; track ended and restarted (t 63.9 → 9.7 s ~12 s later); OYNA → SampleScene, music gone; console 0 errors. Not tested: by ear, duck, mid-dive values, a build.
- Status: uncommitted

### 2026-11-29 10:44 (UTC+3) — Turan (Claude Code) — branch v0.28-merge — In-game background music with a beat-cut loop
- **Asked (user):** our game music ("Sovyet Chill Edit 1.wav") plays in the background all through the game, not during intros or outros, quiet but not too quiet (chill bed); the loop must start and end in a good place.
- Audio: new `Assets/Audio/Game/game_theme_intro.wav` (0–6.776 s of the source) and `game_theme_loop.wav` (6.776–72.236 s, 144 beats at 132 BPM, last beat crossfaded into the pre-loop beat); folder + file .meta (Vorbis q0.7, Compressed In Memory, preload, 2D, normalize off). Made with scratchpad scripts (`analyse.py`, `loops2.py`, `render.py`); the source file itself is not in the project.
- Code: new `Assets/Scripts/Audio/GameMusic.cs`, `GameMusicConfig.cs`; `IntroDirector.cs` + static `Active`; `PlayerAvatar.cs` calls `GameMusic.Ensure()` after `CabinAmbience.Ensure()`.
- Asset: new `Assets/Resources/Audio/UP_GameMusic.asset` (intro, loop, volume 0.3, fadeIn 6, fadeOut 2.5). Scenes, prefabs, physics, ProjectSettings, packages: none.
- Checks: compile 0 errors; Play Mode host via menu OYNA: music none during the opening, then head playing → loop at 0.00 after 6.78 s, vol 0.300, group Music; loop wrapped (t 60.17 → 16.01 over 21.3 s, exact); `OutroDirector.PlayNow()` → held, vol 0.000; console 0 errors. Project index rebuilt. Not tested: by ear, defeat, client, build.
- Status: uncommitted

### 2026-11-29 10:55 (UTC+3) — SefaSelim (Claude Code) — branch v0.28-merge — Tutorial starts alone; invite lesson first, holds until the second player is aboard
- **Asked (user):** in the build the tutorial never starts; find and fix it. Then (answer to the question): start it alone, make the invite lesson the first one, do not let the tutorial go on (or be skipped) before the other player joins; trying to skip shows red "İKİNCİ OYUNCU BEKLENİYOR".
- Helpers: `unity:unity-cli` (Editor), `mirror-netcode` rules (server-only check in the Command, SyncVar for peers), `project-docs-update`.
- Cause (Player.log of the build, `%LOCALAPPDATA%Low/DefaultCompany/Project Silent`): no `[Tutorial] started.` in either run, the host alone (`[SteamNet] no clients`). `TutorialDirector.ReadyToStart` waited for `playersToStart` (2) players; one player only started it when `Debug.isDebugBuild` (Editor, Development builds), so a release build alone waited forever; the second run's `[Tutorial] skipped.` was the user skipping the waiting tutorial.
- `Assets/Scripts/Tutorial/TutorialDirector.cs`: SyncVar `crewAboard` (server count each frame) and `WaitingForCrew`; `ReadyToStart` starts `startDelay` (3 s) after the first player (debug-build branch removed); `Invite` is solved only when the crew is complete (was: at once); `CmdSkip` is refused while `WaitingForCrew`.
- `Assets/Scripts/Tutorial/TutorialConfig.cs`: `soloStartSeconds` removed; `playersToStart` now means the crew the invite lesson waits for; + `waitingForCrewText` "İKİNCİ OYUNCU BEKLENİYOR", `waitingForCrewColor` (0.92, 0.22, 0.18).
- `Assets/Scripts/Tutorial/TutorialPresenter.cs`: holding Space while alone shows the red text in place of the skip hint for 2 s, the bar stays empty and hidden; nothing is sent.
- `Assets/Scripts/Editor/TutorialSetup.cs`: the Invite lesson moved from 9th to 1st; `RunAll` refuses to run unless SampleScene is the active scene (see below).
- `Assets/Settings/Gameplay/TutorialConfig.asset`: re-filled (9 lessons, Invite first; new text and colour; `soloStartSeconds` dropped).
- Mistake caught and undone: the first setup re-run happened with MainMenu open, so it added a `Tutorial` object (NetworkIdentity, director, presenter) to `Assets/Scenes/MainMenu.unity` and saved it (+85 lines); deleted in the Editor and saved: `git diff` of MainMenu.unity empty again. The new scene guard prevents it. Scenes, prefabs, ProjectSettings, packages: no net change.
- Checks (Play Mode from the main menu, host alone): `[Tutorial] started.` ~3 s after the intro, `lesson 1/9: Invite`, still lesson 1 after 30 s with 1 aboard; host `CmdSkip` refused (step 0, not finished); red "İKİNCİ OYUNCU BEKLENİYOR" bottom right in the game view, bar hidden; with the crew requirement set to 1 at runtime (stand-in for the second player, restored to 2, not saved) → `Invite solved` → `lesson 2/9: RadioTuning`; scene guard returns its message with MainMenu open. Not tested: a real second player over Steam joining mid-lesson, a new build.
- Status: committed

### 2026-11-29 10:56 (UTC+3) — Turan (Claude Code) — branch v0.28-merge — Game music 20 % louder
- **Asked (user):** raise the music's volume by 20 %.
- Asset `Assets/Resources/Audio/UP_GameMusic.asset` › `volume` 0.3 → 0.36. Code, scenes, prefabs, ProjectSettings: none.
- Checks: Editor reimported, config reads 0.36. Not listened to.
- Status: uncommitted

### 2026-11-29 10:58 (UTC+3) — Turan (Claude Code) — branch v0.28-merge — Game music 10 % louder again
- **Asked (user):** raise it another 10 %.
- Asset `Assets/Resources/Audio/UP_GameMusic.asset` › `volume` 0.36 → 0.396. Code, scenes, prefabs, ProjectSettings: none.
- Checks: Editor reimported, config reads 0.396. Not listened to.
- Status: uncommitted

### 2026-11-29 11:05 (UTC+3) — Turan (Claude Code) — branch v0.28-merge — Main menu: settings tabs and hint keys clickable with the mouse
- **Asked (user):** the settings tabs only change with Q/E; make them clickable, and anything else like that in the main menu.
- `Assets/Scripts/Menu/MainMenuController.cs`: tab words (SES / GÖRÜNTÜ / OYNANIŞ) hover-lit and clickable (hit on the drawn word, not the 200 px slot); "[Q] SEKME [E]" beside the tabs and the footer hint's Q, E and ESC GERİ (settings; ESC GERİ in credits) are TMP links: underlined and bright on hover, click = the key. + `PaintTabs`, `TabAt`, `Link`, `QeText`, `LinkAt`, `PrevTab`/`NextTab`, `PointerOnTabsAndHints`. Scenes, prefabs, ProjectSettings: none.
- Checks: compile 0 errors; Play Mode: clicks on each tab, the gap between tabs (no hit), [Q]/[E], footer Q/E and ESC GERİ (→ main) all as expected; user tried the tabs: works. Game music during the tutorial (user's question): measured playing at 0.396, Music mixer 0 dB, level 1.0 while the radio talks; user confirmed it plays.
- Status: uncommitted


### 2026-11-29 11:09 (UTC+3) — Turan (Claude Code) — branch v0.29-menu-music — Merge the new v0.28-merge commits into v0.29-menu-music
- **Asked (user):** pull the new pushes on v0.28-merge into this branch, keep both sides' work.
- Merged origin/v0.28-merge (07266e84; 7 commits since fe3b6b15: English labels on the American boat, Space-hold skip, tutorial invite lesson and solo start, ending radio lines, Morse spotlight). SampleScene and every other file changed on one side only: that side, merged by git.
- Conflicts: `MAIN_GDD.md` (Son güncelleme: the later one, 11:05; history lines from both sides in time order), `WORKLOG.md` and `CURRENT_STATE.md` (both sides' entries kept; WORKLOG in time order), three TMP font atlases (Caveat Brush, PT Mono, VT323 SDF: theirs, our side was only Editor atlas drift), project index (rebuilt). `IntroDirector.cs` and `M_ControlsPoster.mat` merged by git without conflict (our `Active` kept beside their Space-hold skip).
- Checks: no-data-loss script: every line either side added since fe3b6b15 is in the merge (0 lost; generated files excluded); recompile 0 errors. Not tested: Play Mode after the merge, two players.
- Status: committed; pushed

### 2026-11-29 11:17 (UTC+3) — Turan (Claude Code) — branch v0.29-menu-music — Morse lesson "!" and light on the floor; events one at a time with a minute's calm; sirens 30 % quieter
- **Asked (user):** in the online build, during the Morse lesson a "!" and a light were on the floor: find and fix. Events come back to back (torpedo, power cut, helm at once): after a ship problem no new one for 1 minute (not the tutorial); torpedo is an event too. Then: all sirens (torpedo, oxygen, …) 30 % quieter.
- Helpers: `unity:unity-cli` (Editor recompile and checks); no agent fit a three-line fix of this size (`mirror-netcode` rules followed: server-only gate).
- Cause of the floor mark: `TutorialSetup` re-run in commit a433eb3 ran with MainMenu open, so `ClusterCentreOffset("Morse_Chalk_Chart")` found nothing and wrote `aimOffset` (0,0,0). The chart's pivot is the world origin (on the floor), so the spotlight aimed at the floor. The tutorial "!" (`DangerMarkersHUD`) used the target's pivot and never the aim offset, so it sat on the floor too.
- `Assets/Settings/Gameplay/TutorialConfig.asset` › SonarCode step › spot `Morse_Chalk_Chart` › `aimOffset` (0, 0, 0) → (-2.054, 1.101, 2.630) (the value from 319c380; recomputed live in the Editor: identical).
- `Assets/Scripts/UI/DangerMarkersHUD.cs`: lesson marks go to target position + the spot's `aimOffset` (where the light aims), not the pivot.
- Cause of the pile-ups (no build log on this machine; from the code): after the tutorial every overdue timer queued and each started 15–35 s after the last one was fixed; detection-height punishments broke the helm wiring, then the power (short circuit), then the sonar every 10 s without asking the gate.
- `Assets/Scenes/SampleScene.unity` › MandatoryEventDirector › MandatoryEventDirector › `calmMinSeconds` 15 → 60, `calmMaxSeconds` 35 → 75 (code defaults in `MandatoryEventDirector.cs` changed the same). `minGapSeconds` stays 60.
- `Assets/Scripts/Submarine/DetectionAlert.cs`: stages 1–2 (module breaks) wait for `MandatoryEventDirector.CanBegin("detection")`; the stage does not advance until allowed. Torpedo waves were already gated. The wrong-wire short circuit is unchanged (cuts the power at once).
- Sirens ×0.7: `Assets/Settings/Gameplay/OxygenConfig.asset` › `sirenVolume` 0.55 → 0.385 (+ code defaults in `OxygenConfig.cs`, `OxygenAudio.cs`); `TorpedoSound.cs` WaveAlert 0.75/0.18 → 0.525/0.126; `CrosshairHUD.cs` `warningVolume` 0.16 → 0.112 (runtime-made, no serialized copy).
- Docs: `MAIN_GDD.md` (Zorunlu eventler, Tespit yüksekliği, oksijen alarmı, Son güncelleme, history), `CURRENT_STATE.md`. Prefabs, physics, ProjectSettings, packages: none.
- Checks: recompile 0 errors; Editor: config aim (-2.054, 1.101, 2.630), chart pivot (0,0,0), live cluster offset equal; director 60 / 60–75; oxygen siren 0.385. Not tested: Play Mode (marker at the Morse lesson, event spacing over a long run), by ear, a new build, two players online.
- Status: uncommitted

### 2026-11-29 11:19 (UTC+3) — Turan (Claude Code) — branch v0.29-menu-music — Calm after an event: about 45 s
- **Asked (user):** the 60–75 s calm after an event is a bit much; make it 45 s on average.
- `Assets/Scenes/SampleScene.unity` › MandatoryEventDirector › MandatoryEventDirector › `calmMinSeconds` 60 → 40, `calmMaxSeconds` 75 → 50 (code defaults in `MandatoryEventDirector.cs` the same). `minGapSeconds` stays 60 (between starts).
- Docs: `MAIN_GDD.md` (Zorunlu eventler, Son güncelleme, history), `CURRENT_STATE.md`. Prefabs, physics, ProjectSettings: none.
- Checks: recompile 0 errors; Editor reads gap 60, calm 40–50. Not tested: Play Mode, a build.
- Status: uncommitted

### 2026-11-29 11:27 (UTC+3) — SefaSelim (Claude Code) — branch v0.30-window-culling — Window (portal) culling for the cabin view
- **Asked (user):** a small, safe optimisation on a new branch: from inside the cabin, don't draw the outside world the bow window can't see; no errors, nothing broken in multiplayer, the periscope still sees everything; top-down pictures and a short technical explanation.
- Branch: `v0.30-window-culling` from `v0.28-merge` (v0.29 was taken by `v0.29-menu-music`, pushed meanwhile).
- Helpers: Explore agent (survey of cameras, world, window, URP settings), `unity:unity-cli` (Editor), `mirror-netcode` rules (nothing networked), `project-docs-update`.
- New `Assets/Scripts/Submarine/WindowCulling.cs`: every frame (`DefaultExecutionOrder(10000)` LateUpdate, after the camera and the world are placed) builds a portal frustum from the eye through the bow glass rectangle (`Forward_Observation_Glass`, 2.97 × 1.145 m at z 4.81, widened 0.3 m per side): four side planes plus the glass plane. Each of the 1851 MeshRenderers under `Env_UnderwaterWorld` whose bounds lie fully outside is set to `ShadowCastingMode.ShadowsOnly` (not drawn, its shadow kept), or `forceRenderingOff` when it casts no shadow; written only when its state flips, restored exactly. Off (everything restored) when: the eye is outside the cabin box or behind the glass plane fails, the local avatar has a `viewOverride` (periscope), `Camera.main` missing/disabled/culling mask 0 (intro, ending films), `EndingRun.Any`, or the component is disabled. Local only: no NetworkBehaviour, no Commands, no SyncVars; colliders and physics untouched.
- `Assets/Environment/Scripts/SeaLifeUtil.cs`: + `OutsideWindowTest` hook (set by the culler) and `OutsideWindow(centre, radius)`.
- `Assets/Environment/Scripts/ScatterField.cs`: + `DefaultExecutionOrder(10001)` (after the culler), a `reach` radius computed once in `Build` from its placements and mesh bounds; a flora patch fully outside the portal is not drawn. Fish, jellyfish and cruisers unchanged (their skip would also pause them).
- New `Assets/Scripts/Editor/WindowCullingSetup.cs`: menu *Under Pressure/Setup/Window Culling* (SampleScene only) creates `Render_WindowCulling`.
- Scene `Assets/Scenes/SampleScene.unity`: + root `Render_WindowCulling` › WindowCulling (glass → Forward_Observation_Glass, world → Env_UnderwaterWorld, margin 0.3, cabin box centre (0, 1.5, 0.15) size (4.3, 3.2, 9.4)). Also in this save, the user's own Editor moves (not mine): `Decor_LidarMap` › Transform position (2.054, 1.43, 4.005) → (−2.054, 1.24, 3.654), rotation y 90° → −90° with z 4.8°; `Decor_ControlsPoster` › Transform position (−2.054, 1.25, 3.72) → (−2.054, 1.507, 4.184), z −9.5°; and `Tutorial` › TutorialDirector › crewAboard serialized (0). No prefab, ProjectSettings or package changes; no physics/collider change.
- Checks (Play Mode, host): outside renderers hidden: 730–1367 of 1851 from the bunks/periscope base, 89 at the helm, 601 from the starboard side; flora patches skipped 10–107; culling off → 0 hidden. Picture: on vs off captures (time frozen) differ no more than two "on" captures do (screen grain, glass wobble): helm 6.5 vs 8.4, bunks 3.3 vs 7.6, side 7.9 vs 7.2 mean diff. Periscope (real path: RequestUse → server names the user → presenter enters): camera at (0, 6.45, −0.37), culling off, 0 hidden, 0 flora skipped; leaving → culling back (1367 hidden). Main camera mask 0 (intro state) → off; defeat film (`EndingRun.Any`) → off. Switching on/off: worst frame 12–29 ms against 9–13 ms steady (Editor), no hitch. 0 console errors. Editor frame times too noisy to give a reliable speed-up figure (the same state measured 16–1937 ms); hidden objects still cast shadows, so the saving is the colour pass (and depth/opaque copies), not the shadow pass. Not tested: two peers at once (nothing is networked: each peer culls for its own camera), a build.
- Status: committed

### 2026-11-29 11:29 (UTC+3) — Turan (Claude Code) — branch v0.29-menu-music — Merge v0.30-window-culling into v0.29-menu-music
- **Asked (user):** merge the v0.30 window culling branch into this branch without errors; leave the wrong-wire short circuit as it is (it still cuts the power at once).
- Helpers: `unity-yaml-merge` skill, `unity:unity-cli` (Editor checks).
- This branch's work committed first (b434170). Merged origin/v0.30-window-culling (cd4953b, 1 commit since 07266e8: window (portal) culling).
- `Assets/Scenes/SampleScene.unity` merged by git with no conflict (ours: MandatoryEventDirector calm 40–50; theirs: new `Render_WindowCulling` object with `WindowCulling`). `CURRENT_STATE.md` merged by git. Conflicts: `WORKLOG.md` (both sides' entries kept, in time order), project index (rebuilt with `build.py --full`).
- Checks: no-data-loss script: every line either side added since 07266e8 is in the merge (0 lost; the only hits were 3 LFS wavs, whose pointers are checked out as the real files); recompile 0 errors; SampleScene opened: 5267 objects, 0 missing scripts, director calm 40–50, Render_WindowCulling present. Not tested: Play Mode, a build, two players.
- Status: committed (merge)

### 2026-11-29 11:48 (UTC+3) — Turan (Claude Code) — branch v0.31-credits — Credits: full names, Serhat Can Bakır, special thanks
- **Asked (user):** in the credits write "Turan Akgün" for "Turan", add Serhat Can Bakır; remove the third-party section and put "Özel teşekkürler" there with Alperen Türk. Then push to a new branch.
- `Assets/Scripts/Menu/MainMenuConfig.cs`: `team` default (Sefa Selim Tura, Turan → Turan Akgün, Mahmut Berk Yaman, + Serhat Can Bakır); `thirdParty` removed, + `specialThanks` { Alperen Türk }.
- `Assets/Art/MainMenu/MainMenuConfig.asset` › `team` (same four names), `thirdParty` (6 entries) → `specialThanks` [Alperen Türk].
- `Assets/Scripts/Menu/MainMenuController.cs`: credits "ÜÇÜNCÜ TARAF" heading and two-column list replaced by "ÖZEL TEŞEKKÜRLER" and the names (item font, 34 pt, 44 px rows). Layout: fonts line ends at ~708 px, closing note at 780 (fits with four team names).
- Docs: `MAIN_GDD.md` (Ana menü › Emeği geçenler, Son güncelleme, history). Scenes, prefabs, ProjectSettings: none.
- Left out of this commit (not mine): `SampleScene.unity` lost the `Helm_Wire_Glass_Cover` prefab instance (saved 11:30 in the Editor, someone's own edit?), and Editor font-atlas drift (7 TMP SDF assets).
- Checks: recompile 0 errors; config reads the four names; item font (Barlow SemiBold Menu SDF) has every letter (ü, ı). Play Mode: credits screen opened, but the Editor stopped returning results before the texts were read: not seen on screen.
- Status: committed; pushed (v0.31-credits)
### 2026-11-29 11:40 (UTC+3) — SefaSelim (Claude Code) — branch v0.30-window-culling — Window culling: top-down pictures and write-up
- Added `Docs/Optimization/WINDOW_CULLING.md` (method, switch-off cases, multiplayer, numbers, in Turkish) and pictures: `window_culling_topdown.png` (A off / B on from the bunks at the same moment, C helm, D periscope; yellow lines = portal edges), `window_culling_cabin_same.png` (cabin view on / off), `top_a_off.png`, `top_b_bunks.png`, `top_c_helm.png`, `top_d_periscope.png`. Rendered in Play Mode by a temporary orthographic camera 150 m above the boat for one frame (fog off, no post-processing, a temporary light), all restored afterwards. Second Play Mode run: 0 console errors. No code, scene or settings change.
- Status: committed
## 2026-11-29 — Jam sunumu: yeni sayfalar ve oyundan kayıtlar (uncommitted)
- Tool: Claude Code (Mahmut Berk Yaman). Helpers: `unity-editor-mcp` skill (Unity CLI drove the open Editor in Play Mode: captures only).
- `production/jam-sunum/index.html`: 24 açılım. Stüdyo logosu iğneli; "Geliştirici Mürettebat"; intro metninden Rusça kaldırıldı; intro `media/intro.mp4` (1080p, 15 MB, kaynağı `mp4/intro.mp4` repoya eklenmez) ve önizleme karesi; video oynarken tiyatro tam ekrana alınır. Yeni: GÖRSEL DİL (PS1 · RETRO) + renk paleti (oyundaki dokuların ortalama RGB'si ↔ yaklaşık dönem tonları), ÇALINTI BİR TEKNE (dolap, ranza, telsiz duvarı), FREKANS, AMBİYANS/KIRMIZI ALARM, SİGORTA, DÜMEN, YOL BULMA, EL KİTABI, İKİ SON (eski üç son yerine), ANA MENÜ ve KABİN ARAYÜZÜ (UI/UX), PERFORMANS başlığı (boş, Sefa), eğlence listesi, GELİŞTİRMEYE MÜSAİTLİK (6 örnek), "Oyundan küçük bir kesit"; arka kapağa işlenmiş Solark logosu.
- New media: coop_kabin/tarif/oksijen/torpido.jpg (finalin yedek denizaltıcı modelleriyle sahnelendi), ic_dolap/ranza/duvar.jpg, torpido_imha.webp, ambiyans_alarm/isabet.webp, son_iyi.webp, ui_ana_menu.webp, ui_ayarlar.jpg, ui_oyun_ici.jpg, ui_ekip.jpg (arkadaş adı bulanık), elkitabi_01/05/09.webp, logo_solark_alpha.png, handbook GIF kopyaları.
- Capture tools (not in Assets): `production/jam-sunum/unity/SunumCapture.cs`, `make_clip.py`. Play Mode state only; no scene, prefab or ProjectSettings saved.
- Not done: `son_kotu` (kötü son kaydı) still a placeholder; easter egg work dropped by the user.

## 2026-11-29 — Jam sunumu: kötü son, denizaltı düzeltmesi (uncommitted)
- Tool: Claude Code (Mahmut Berk Yaman). Unity CLI Play Mode capture only; Play Mode stopped afterwards; nothing saved.
- `production/jam-sunum/media/son_kotu.webp` (kötü son "Sessizlik" filmi, 350 kare) eklendi ve İKİ SON sayfasına bağlandı.
- `production/jam-sunum/index.html`: "tekne" geçen yerler "denizaltı" oldu (ÇALINTI DENİZALTI başlığı, sonlar, notlar, geliştirme listesi; "sürtünen gövde inler"). Var olan görseller artık doğrudan dosya yoluyla bağlı (uzantı tahmini yok); iç mekân sayfasında alt kare yukarı alındı. Easter egg işi kullanıcı isteğiyle iptal.

## 2026-11-29 — Jam sunumu: kullanıcı geri bildirimi düzeltmeleri (sunum yayında)
- `production/jam-sunum/index.html`: palet sayfası ve iç mekân kareleri alt banda taşmıyor; çerçeve etiketleri resmin üstüne alındı (GIF altyazılarını örtmüyor); "KONTROL İKİ KİŞİDE" metni kullanıcının cümlesiyle değişti; ŞİFREYİ ÇÖZ'e tebeşir mors tablosu (A–Z, Caveat Brush, `media/CaveatBrush.ttf`, OFL); SİGORTA'ya kapak notu (Yeşil = Z, Mavi = S, Turuncu = A, Mor = F); YOL BULMA "birçok rota, iç güdü"; el kitabı tek büyük sayfa.
- `media/ambiyans_kesinti.webp` (yeni, Unity Play Mode kaydı: elektrik kesilir, doğru sigorta inince ışıklar geri gelir; eğitim atlandı); eski isabet klibi yerine.
- Yayın: `mbyaman/project-silent` main'e commit c849196 (kullanıcının noreply adresiyle, AI imzası yok).

## 2026-11-29 — Jam sunumu: görseller fareyle büyür (sunum yayında)
- `production/jam-sunum/index.html`: sayfadaki görsel ve GIFlerin üstüne fare gelince (0,18 sn gecikmeyle) ekranın ~%90ına büyüyen bir katman açılır, fare çıkınca, tıklayınca ya da bir tuşa basınca kapanır; tıklama yine sayfa çevirir. Yayın: `mbyaman/project-silent` main.

## 2026-11-29 — Jam sunumu: büyütme ve hizalama (sunum yayında)
- `production/jam-sunum/index.html`: fareyle büyütme artık küçük GIFleri de ekrana sığan en büyük boya çıkarır (%94 genişlik / %90 yükseklik); çerçeve etiketleri tek satır; iki resimli sayfalar biraz aşağı ve daha dar (üst banda ve alt banda değmez); "TORPİDO VURULUR" etiketi. `media/ambiyans_kesinti.webp` üstteki Steam satırı kırpılarak yeniden üretildi. Yayın: `mbyaman/project-silent` main.

## 2026-11-29 — Jam sunumu: mekanik kayıtları yüksek çözünürlükte (sunum yayında)
- New: `production/jam-sunum/unity/CaptureHandbookHD.cs` (Source~/CaptureHandbook.cs kopyası, 1280x800, Temp/handbook_hd) ve `make_handbook_hd.py` (aynı altyazı/halka kaplaması, 960x600 WebP). Oyunun el kitabı GIFleri değişmedi.
- Unity Play Mode (eğitim atlandı, hiçbir şey kaydedilmedi): 11 çekim yeniden kaydedildi. `media/hd_{oksijen,frekans,mors,torpido,sigorta,kablo,pusula,periskop,derinlik,telsiz,kamara}.webp` sunumda eski 384 px GIFlerin yerini aldı (direksiyon eski kalır).
- Yayın: `mbyaman/project-silent` main.

## 2026-11-29 — Jam sunumu: performans sayfası (sunum yayında)
- `production/jam-sunum/index.html`: 19 / PERFORMANS açılımı dolduruldu: pencere culling (portal culling) anlatımı, 1851 dış nesne, arkadan bakınca %35–74 çizilmez, görüntü farkı yok; kaynak `~/Downloads/WINDOW_CULLING.md` (branch v0.30-window-culling). Kare süresi kazancı Editorda ölçülemediği için sayı verilmedi. Yeni: `media/perf_culling_kabin.jpg`, `media/perf_culling_ustten.jpg` (kullanıcının resimleri). Açılım artık sunum modunda atlanmaz.

## 2026-11-29 — Jam sunumu: yeni sıra, bulmacalar iki sayfada, 1 dk oynanış videosu (uncommitted)
- Tool: Claude Code (Mahmut Berk Yaman). Helpers: none fits (presentation HTML, no game system).
- `production/jam-sunum/index.html`: 14 açılım (önce 22). Sıra: Ekip · Görsel dil · Çalıntı denizaltı · Kontrol iki kişide · İKİ KİŞİ NEYİ KONTROL EDİYORUZ? (basınç + frekans → Mors → şifre, üç kare) · DİĞER BULMACALAR (kör atış, kablo, sigorta, dümen, pusula, el kitabı; altı küçük kare) · 1 DAKİKA KABİNDE (`media/oynanis.mp4`) · İki son ("videoda biri, öbürü burada") · Ana menü · Kabin arayüzü (sağda oyun içi UI + çıkış çarkı) · EKİP TERMİNALİ (yeni: host, Steam davet/katıl, kopma, Mirror/Steamworks/FizzySteamworks) · CO-OP'TA PERFORMANS (culling + "süs ağdan geçmez", "kararlar host'ta") · Konuşmadan olmaz / Geliştirmeye müsaitlik · Teşekkürler. Kaldırılan açılımlar: intro videosu (açılış kaydı), ayrı mekanik sayfaları, kırmızı alarm/ambiyans, çizimden kabine, 30 sn kaos.
- Video artık kendiliğinden başlamaz: videoya sol tık (ya da V) tiyatroyu tam ekran, duraklatılmış ve oynatıcı düğmeleriyle (oynat, ses, ileri sarma) açar; video açıkken boşluk/Enter oynat-duraklat, ←/→ 5 sn, ↑/↓ ses, M sessiz, Esc kapatır; tiyatro içi tıklama sayfa çevirmez.
- Konuşma süresi toplamı 4:13 + video 1:00 = 5:13.
- Not done: `media/oynanis.mp4` (ve isteğe bağlı `oynanis_poster.jpg`) henüz yok; sunum modunda o açılım dosya gelene kadar atlanır. Yayın (`mbyaman/project-silent`) güncellenmedi.
- Yayın: `mbyaman/project-silent` main'e commit ad65639 (noreply adresi, AI imzası yok); https://mbyaman.github.io/project-silent/ yeni sırayla canlı. Video sayfası `oynanis.mp4` gelene kadar sunum modunda atlanır.

## 2026-11-29 — Jam sunumu: oyunun hikâyesi sayfası (yayında)
- `production/jam-sunum/index.html`: ekipten sonra yeni 02 / OYUNUN HİKÂYESİ açılımı ("BİZ KİMİZ?": iki Sovyet ajanı, Project Silent sonarını denizaltısıyla Norfolk'tan çaldı; AMAÇ Severomorsk / Sovyet suları, TEHDİT Amerikan donanması, ZORLUK huysuz cihaz ve arızalar), introyu izletmenin yerine 20 sn anlatım. Sonraki etiketler 03–15 oldu. Konuşma 4:33 + video 1:00 = 5:33.
- New media: `media/intro_{dosya,harita,kabin,sonar}.webp` (`media/intro.mp4`'ten ffmpeg kareleri, üstteki "TAB BASILI TUT" şeridi kırpıldı, 960 px).
- Yayın: `mbyaman/project-silent` main 7ed0dd6.

## 2026-11-29 — Jam sunumu: oynanış videosu (yayında)
- New: `production/jam-sunum/media/oynanis.mp4` (kaynak `Solark-Pirate/video.mp4`, 1:23, 1080p60, 180 MB → x264 CRF 22 + AAC 192k, 42 MB; kaynak repoya eklenmedi), `media/oynanis_poster.jpg` (36. saniye, sonar ekranı).
- `production/jam-sunum/index.html`: video yeri adı "OYNANIŞ VİDEOSU"; video bir son göstermediği için İKİ SON sayfasındaki "videoda birini gördük" cümlesi ve notu nötr yapıldı. Süre: konuşma 4:33 + video 1:23 = 5:56.
- Yayın: `mbyaman/project-silent` main 733bc0d.

## 2026-12-01 02:36 (UTC+3) — Mahmut Berk Yaman (Claude Code) — branch v0.28-merge — itch.io page banner and background
- **Asked (user):** banner and background images for the itch.io page (theme editor › Images).
- New: `production/itch-page/make_itch_images.py` (Pillow; sources: `Assets/Art/MainMenu/T_MenuKeyArt.png`, Black Ops One and PT Mono from `Assets/Fonts`, menu colours), `banner.png` (1920×640: key art, PROJECT SILENT, the Cyrillic subtitle, red secret stamp), `background.jpg` (2560×1440: canyon walls from the same painting, no submarine, quiet centre), `onizleme.jpg` (1920×1080 local mock of the page with placeholder text), `AYARLAR.md` (upload fields, theme alignment/repeat/colours/fonts, sources of the sizes).
- No Assets, scene, prefab or ProjectSettings change. MAIN_GDD unchanged (no mechanic or design decision).
- Title follows the 2026-11-28 decision (Project Silent, not Under Pressure). The in-engine submarine exterior was not used (2026-11-29: unfinished).
- Checked: local mock in headless Edge at 1920, 1366, 2560 and 500 px wide; text contrast on the column 13.4:1, links 8.3:1. Not checked: the real itch.io theme editor (upload and Save are the user's).
- Status: uncommitted

## 2026-12-01 03:05 (UTC+3) — Mahmut Berk Yaman (Claude Code) — branch v0.28-merge — itch.io page texts, cover and screenshots
- **Asked (user):** write the whole itch.io "Edit game" page as well, the best version from top to bottom.
- New: `production/itch-page/SAYFA.md` (every field, tags, AI disclosure with what is and is not backed by the repo, metadata tab), `metin/aciklama.html` and `metin/kurulum.html` (paste into the editor's source mode; English with a Turkish part), `cover.png` (1260×1000, from the menu key art), `yukle/` (five in-game screenshots and three GIFs copied from `production/jam-sunum/media/`).
- Changed: `make_itch_images.py` (+ `cover()`), `AYARLAR.md` (file table), `onizleme.jpg` (now the full page mock with the new texts, replaces the 1920×1080 one).
- Corrected against the game compared with the old page text: Turkish-only in-game text stated; periscope no longer sold as a mechanic; the exe path is `Builds/Project Silent.exe` (listed from the local `project-silent.zip`).
- Helpers: `writer` agent (copy draft, edited); `release-manager` and `release-checklist` also cover itch page prep but are release-process helpers, not copywriting. No Assets, scene, prefab or ProjectSettings change; MAIN_GDD unchanged.
- Checked: local page mock in headless Edge, HTML tags balanced. Not checked: itch.io editor itself (the user pastes and saves). Open: origin of the menu key art and icon (AI or not) and the licence of the `PS1_22k.rar` sound pack.
- Status: uncommitted

## 2026-12-01 — Mahmut Berk Yaman (Claude Code) — branch v0.28-merge — itch.io page texts switched to Turkish
- **Asked (user):** the game is mostly Turkish, make the page Turkish.
- `production/itch-page/metin/aciklama.html`, `kurulum.html`: rewritten in Turkish (replace the English drafts); `SAYFA.md`: short description and AI statement in Turkish.
- Voice language kept as the project records it (Russian voices, Turkish subtitles; GDD, `TUTORIAL_LINES.md`); the user said the voice-over is Turkish, to be confirmed. `onizleme.jpg` still shows the English draft.
- Status: uncommitted

## 2026-12-01 16:52 (UTC+3) — Mahmut Berk Yaman (Claude Code) — branch v0.28-merge — Steam development scope plan
- **Asked (user):** plan a separate development-scope presentation for an investor team (bigger living map and operations, 4 players, a new room-based submarine, harmless fun systems, Soviet atmosphere); collect the lightest, most fun mechanics into the scope.
- New: `production/steam-scope/PLAN.md` (investor requests, user decisions, nine chosen mechanics, deferred and rejected ideas, open questions, proposed deck outline).
- `MAIN_GDD.md`: new section "Steam sürümü: geliştirme kapsamı (planlanan)", all ⬜, rejected ideas ⛔, open questions ❓; Son güncelleme and Değişiklik geçmişi updated. `PROJECT_CONTEXT.md`: one decision line.
- No Assets, scene, prefab or ProjectSettings change. The deck itself is not written yet.
- Status: uncommitted

## 2026-12-01 17:05 (UTC+3) — Mahmut Berk Yaman (Claude Code) — branch v0.28-merge — Steam scope: comms, player counts, two operations
- **Asked (user):** puzzles for 1, 2 and 4 players, oxygen stays two-person; two kinds of voice (echoing proximity, pipe line heard near the mouth); show two operations; deck like the jam deck with drawings for new things.
- `production/steam-scope/PLAN.md`, `MAIN_GDD.md` (Steam scope section, Son güncelleme, Değişiklik geçmişi), `PROJECT_CONTEXT.md`: decisions recorded; answered open questions removed.
- No Assets, scene, prefab or ProjectSettings change.
- Status: uncommitted

## 2026-12-01 17:17 (UTC+3) — Mahmut Berk Yaman (Claude Code) — branch v0.28-merge — Steam scope: interactive submarine cutaway with 3D room concepts
- **Asked (user):** more 3D-ready designs and more rooms; a page where the whole submarine opens left to right with its rooms, and clicking a room name shows a detailed 3D concept of that room.
- New: `production/steam-scope/denizalti.html` (side cutaway in the jam deck's paper style, plates lift away left to right, 7 compartments, speaking pipe with moving voice, hatches, 4 players; room info panel with goal, stations, team work, result), `production/steam-scope/oda3d.js` (three.js 0.160 from unpkg, low-poly PS1-style dioramas for all 7 rooms, orbit within limits, labelled hotspots, small animations: sonar sweep, fault lamp, hoist, fan, leak, power-cut cycle).
- `.claude/launch.json`: + `steam-scope` preview server (python http.server 8418 on `production/`). `production/steam-scope/PLAN.md`: page section.
- Room layout is a proposal (stern → bow: aft torpedo, electric motor, diesel, crew, control/captain, sonar/radio, bow torpedo); MAIN_GDD unchanged (no new decision). Helpers: none called; the room list comes from the scope decisions in this conversation.
- Checked in the preview: cutaway opens, all 7 rooms render with no console errors. Not checked: offline use (three.js needs internet), phone screens.
- Status: uncommitted

## 2026-12-01 17:36 (UTC+3) — Mahmut Berk Yaman (Claude Code) — branch v0.28-merge — Steam scope page: cleaner cutaway, bridge at the bow, before/after, richer 3D
- **Asked (user):** remove the handwritten notes; richer, clearer 3D; choose the room order, with the helm facing the glass as in the game; a before/after view (jam game vs planned Steam game).
- `production/steam-scope/denizalti.html` (rewritten): handwritten notes removed; rooms reordered with the bridge (helm facing the forward glass) at the bow; room tags show a role line and role dots; JAM / STEAM switch with a real jam screenshot (`../jam-sunum/media/coop_kabin.jpg`) and a before/after table; room panel with role-tagged team steps, a flow line, numbered station list, minimap, and a "ÖNCE · JAM" inset using jam screenshots (`hd_sigorta`, `hd_oksijen`, `hd_torpido`, `hd_frekans`, `coop_kabin`).
- `production/steam-scope/oda3d.js` (rewritten): shadows, two-tone walls, ribs and stringers, colour-coded pipes, Cyrillic compartment signs, grating floor, more detailed stations for all 7 rooms, camera fly-to per station and reset.
- `production/steam-scope/PLAN.md`: update section. No Assets, scene, prefab or ProjectSettings change; MAIN_GDD unchanged (room order and role colours are proposals).
- Checked in the preview: overview, jam view and all 7 rooms render with no console errors; station focus moves the camera. Not checked: phone screens, offline (three.js from unpkg).
- Status: uncommitted

## 2026-12-01 17:42 (UTC+3) — Mahmut Berk Yaman (Claude Code) — branch v0.28-merge — Steam scope: room order and role colours approved
- **Asked (user):** keep the room order and role colours.
- `MAIN_GDD.md` (Steam scope section: 7 compartments, bridge at the bow with the helm facing the glass, role colours; Son güncelleme, Değişiklik geçmişi), `PROJECT_CONTEXT.md`, `production/steam-scope/PLAN.md`: recorded as user decisions.
- No Assets, scene, prefab or ProjectSettings change.
- Status: uncommitted

## 2026-12-01 17:49 (UTC+3) — Mahmut Berk Yaman (Claude Code) — branch v0.28-merge — Steam development-scope deck
- **Asked (user):** prepare the whole presentation, minimum pages, explain the puzzles and the system.
- New: `production/steam-scope/index.html` (9-slide deck in the jam deck's paper style: cover, before/after, operations, crew and comms, embedded interactive submarine, puzzle matrix, map/drive/atmosphere, 4-phase roadmap without dates, closing), `production/steam-scope/media/` (copied from `production/jam-sunum/media/`: coop_kabin, hd_sigorta/oksijen/torpido/frekans/mors/periskop/kablo/derinlik, ikon, logo_solark_alpha, CaveatBrush.ttf).
- Changed: `production/steam-scope/denizalti.html` (media paths now `media/`; when embedded the JAM/STEAM switch hides and ←/→ go to the deck while no room is open; aft-torpedo flow no longer gives the helm to the captain; jam row "7 sistem (el kitabı dahil)"), `PLAN.md` (deck section).
- Helpers: `game-designer` agent reviewed the puzzle matrix (counts 7 jam + 9 new, open helm role, room/role fixes); fixes applied. Jam facts checked against `CURRENT_STATE.md` (periscope works; no in-game voice).
- No Assets, scene, prefab or ProjectSettings change; MAIN_GDD unchanged (no new decision; open questions shown as open).
- Checked in the preview: all 9 slides, matrix fits, embedded submarine opens a room (12 stations, no clipping), no console errors. Not checked: projector/phone, offline (three.js from unpkg), publishing.
- Status: uncommitted

## 2026-12-01 17:57 (UTC+3) — Mahmut Berk Yaman (Claude Code) — branch v0.28-merge — Steam deck: minimal text, old ship vs new ship
- **Asked (user):** turn the map/drive/atmosphere page into "old ship / new ship" (blue new, red old, after their Paint sketch); keep every page to the minimum: what is new and how it works in one line; the team writes the details.
- `production/steam-scope/index.html` (rewritten): all slides cut to one-line items; slide 6 is now "NE YENİ GELİYOR" (9 new mechanic cards with player counts, one line of jam carry-overs); slide 7 is "GEMİ BÜYÜYOR" (SVG: red jam submarine drawn inside the blue 7-compartment submarine at scale, 2 vs 4 crew, plus one line each for map, driving, atmosphere); open questions and "öneri" flags removed from the deck (still in `PLAN.md`).
- No Assets, scene, prefab or ProjectSettings change; MAIN_GDD unchanged.
- Checked in the preview: slides 2, 3, 4, 6, 7, 8 at fit scale, no console errors.
- Status: uncommitted

## 2026-12-01 21:32 (UTC+3) — Mahmut Berk Yaman (Claude Code) — branch v0.28-merge — Steam scope deck published on GitHub Pages
- **Asked (user):** publish the deck like the jam deck.
- `mbyaman/project-silent` main 15a91aa (author Mahmut Berk YAMAN, same identity as the repo's earlier commits, no AI attribution): + `kapsam.html`, `denizalti.html`, `oda3d.js`, `media/kapsam/` (12 files); `versions.js` gains v4 "STEAM KAPSAMI" after v3. Existing decks (jam.html, index.html, revize.html) untouched.
- Live: https://mbyaman.github.io/project-silent/kapsam.html — checked in the browser pane: slides render, no broken images, version bar shows v4, embedded submarine opens the bridge with 12 stations and the jam inset, no console errors.
- `production/steam-scope/PLAN.md`: link and update steps. No Assets, scene, prefab or ProjectSettings change.
- Status: pushed (Pages repo); this repo's files uncommitted


## 2026-12-02 01:02 (UTC+3) — Mahmut Berk Yaman (Claude Code) — branch v0.28-merge — Steam scope: user's new mechanics and room list recorded
- **Asked (user):** new mechanics list (pipe room selection, fire and flooding, engine fuel pipe road, radar–torpedo grid firing, radar signal and sonar mines, electrical room, bunk room fans, silence), new 6-room order, sinking rule, handbook as how-to-play only, Claude to set the silence numbers, puzzles to be rewritten per room.
- `MAIN_GDD.md` › "Steam sürümü: geliştirme kapsamı": rewritten from "Yeni denizaltı" to the end of the section with the user's latest decisions and a numbered silence rule (noise meter 0–100, per-source values, 10 s over 60 in the orange zone → 3 depth charges); old 7-compartment order, control-room firing and the old team-job list removed; Son güncelleme and Değişiklik geçmişi updated.
- `PROJECT_CONTEXT.md`: decision line. game-designer agent consulted for ideas (read-only).
- No Assets, scene, prefab or ProjectSettings change. Deck not yet updated (waits for puzzle approval).
- Status: uncommitted

## 2026-12-02 01:11 (UTC+3) — Mahmut Berk Yaman (Claude Code) — branch v0.28-merge — Steam scope: puzzle layout and autopilot
- **Asked (user):** no 7th room; 2 station puzzles in each of the 4 work rooms plus 2/3/4-player co-op puzzles; captain autopilot.
- `MAIN_GDD.md` › Steam section: room list closed at 6, "Bulmaca düzeni" and "Otopilot" items, open question trimmed; Son güncelleme and history line. `PROJECT_CONTEXT.md`: decision line.
- Puzzle list proposed in chat, awaiting approval. No Assets, scene, prefab or ProjectSettings change.
- Status: uncommitted

## 2026-12-02 01:18 (UTC+3) — Mahmut Berk Yaman (Claude Code) — branch v0.28-merge — Steam scope: oxygen item restored
- `MAIN_GDD.md` › Steam section: restored the two-person oxygen venting item (dropped by mistake in the 01:02 rewrite); it is the 2-player co-op puzzle; its room added to the open question. Son güncelleme and history line.
- No Assets, scene, prefab or ProjectSettings change. Status: uncommitted

## 2026-12-02 01:21 (UTC+3) — Mahmut Berk Yaman (Claude Code) — branch v0.28-merge — Steam scope: battery colour-sequence puzzle
- **Asked (user):** battery failure halves engine speed; fix by a growing colour sequence on the battery panel (Among Us style).
- `MAIN_GDD.md` › Steam section: new "Akü (batarya) arızası" item; Son güncelleme and history line. No Assets, scene, prefab or ProjectSettings change. Status: uncommitted

## 2026-12-02 01:32 (UTC+3) — Mahmut Berk Yaman (Claude Code) — branch v0.28-merge — Steam scope: joystick, fire/flood role, oxygen room
- `MAIN_GDD.md` › Steam section: counter-torpedo item (mouse-guided aim on the radar map, 3 s hold fires), fire/flooding marked as basic penalty jobs not puzzles, oxygen + fans in the bunk room, open question now the 3/4-player co-op puzzles; Son güncelleme and history line. `PROJECT_CONTEXT.md`: decision line.
- No Assets, scene, prefab or ProjectSettings change. Status: uncommitted

## 2026-12-02 01:48 (UTC+3) — Mahmut Berk Yaman (Claude Code) — branch v0.28-merge — Steam scope: 3-player diesel overheating
- `MAIN_GDD.md` › Steam section: "Dizel ısınması" item; open question now only the 4-player puzzle; Son güncelleme and history line. `PROJECT_CONTEXT.md`: decision line.
- No Assets, scene, prefab or ProjectSettings change. Status: uncommitted

## 2026-12-02 02:28 (UTC+3) — Mahmut Berk Yaman (Claude Code) — branch v0.28-merge — Steam deck rebuilt on the new mechanics
- **Asked (user):** rebuild the whole deck around the newly decided mechanics. Also recorded: no separate 4-player puzzle, silence is the 4-player team job (`MAIN_GDD.md` Steam section + history line, `PROJECT_CONTEXT.md`).
- `production/steam-scope/index.html`: 13 slides — cover; jam→Steam table; operations; 6-room ship (blue) with the jam cabin (red) at the same scale; two kinds of voice with room-selecting pipes; captain's room (3D map, fault panel, autopilot); radar + torpedo grid firing and counter-torpedo; 2 stations per room; 2/3/4-player team jobs (oxygen, diesel overheating, silence); silence rule with noise values; fire, flooding and sinking; roadmap; closing. The old 9-mechanic slide and the embedded 7-compartment `denizalti.html` slide removed (that page and `oda3d.js` still show the old 7 compartments and are no longer linked).
- Checked in the preview: slides 4, 7, 8, 10, 11 at fit scale, no console errors.
- No Assets, scene, prefab or ProjectSettings change. Pages copy (kapsam.html) not yet updated.
- Status: uncommitted

## 2026-12-02 02:42 (UTC+3) — Mahmut Berk Yaman (Claude Code) — branch v0.28-merge — Steam deck: 5 clean slides + new 3D submarine with clickable systems
- **Asked (user, after team feedback "the mechanics are not understandable"):** fewer slides, professional look without decoration, a new 3D submarine for the 6-room layout where clicking a system explains its mechanic in detail, with small animations.
- New `production/steam-scope/gemi3d.js` (three.js 0.160 from unpkg): one continuous cutaway hull, 6 rooms bow to stern (Kaptan, Radar, Yatakhane, Elektrik, Torpido, Motor-Akü) with bulkheads and hatches, conning tower, animated props (forward window, helm, 3D map table, fault panel, radar/wave/grid screens, bunks, oxygen tanks, fan, fuse box, cables, torpedo rack, crane, sled, engine block, three hand pumps, fuel-line and battery panels); hotspot badges, room labels, camera fly-to, overview fitted to the view width.
- New `production/steam-scope/gemi.html`: left list of rooms and 19 systems, 3D view, right panel per system (who, summary, 2D canvas animation, numbered "Nasıl çalışır" steps, "Bedeli", linked systems). Texts follow MAIN_GDD's Steam section. Forwards arrow keys to the deck when embedded.
- `production/steam-scope/index.html` rewritten: 5 slides (cover, Jam→Steam table + two operations, embedded 3D submarine, roadmap, closing), dark flat style, no paper texture or stamps. Previous 13-slide version kept only in the scratchpad.
- Checked in the preview at 1600×900: all slides, room and system focus, all 19 animations run without errors, no console errors.
- `denizalti.html` and `oda3d.js` (old 7 compartments) no longer used. No Assets, scene, prefab or ProjectSettings change. Pages copy not updated yet.
- Status: uncommitted

## 2026-12-02 02:46 (UTC+3) — Mahmut Berk Yaman (Claude Code) — branch v0.28-merge — Steam deck v5 published on GitHub Pages
- **Asked (user):** publish the new deck.
- `mbyaman/project-silent` main: 824752a replaces `kapsam.html` (v4 in the version bar) with the 5-slide deck and adds `gemi.html` + `gemi3d.js`; 60e02ca fixes an empty 3D scene when the deck is opened straight on slide 3 (view had zero size on first resize; now guarded and watched with a ResizeObserver). Same fix in `production/steam-scope/gemi3d.js`. Old `denizalti.html`, `oda3d.js` left in the Pages repo, unlinked.
- Live check at https://mbyaman.github.io/project-silent/kapsam.html#3 (1600×900): 19 hotspots, torpedo-firing panel and animation open, no console errors.
- Status: pushed (Pages repo); this repo's files uncommitted

## 2026-12-02 03:11 (UTC+3) — Mahmut Berk Yaman (Claude Code) — branch v0.28-merge — Steam deck: jam systems as they are, operations slide, better 3D and animations
- **Asked (user):** fans off → oxygen fills 25% faster; fuse box, helm cables and radar frequency are the jam systems, not new ones; an operations slide with animations (Kaçış = jam level; Av = slip between US ships in silence, carrier on radar, fire, flee to open sea); propose Operation 3 before writing it; clearer, higher-quality animations and submarine.
- `MAIN_GDD.md` › Steam section: fan/oxygen rule, jam systems unchanged in the electrical and radar rooms, Av flow, Op 3 awaits approval; Son güncelleme + history line. `PROJECT_CONTEXT.md`: decision line.
- `production/steam-scope/gemi.html`: radar, fuse box, helm cable, oxygen and fan texts rewritten after the jam rules (98.176 KUZEY, K/D/G/B, lock lamp, chalk Morse table; colour lamps + note Z/S/A/F → Z3; LED + four cables to künye/madalya/yıldız/bot by the note); animations moved to new `gemi_anim.js` (480×270, step bar, captions for every phase, all 19 systems redrawn).
- `production/steam-scope/gemi3d.js`: bow and stern cones, propeller and fins; wall kit per room (valves, gauges, cable tray); brass speaking-pipe main with a mouth per room; jam-like stations (radio with knobs, K/D/G/B, lock lamp, chalk table; fuse panel with lamps, 4×5 labelled switches, open dark lid and note; cable cabinet with LEDs, cables and symbol slots; two oxygen tanks with T pumps and a PRESSURE dial); the selected system's objects pulse amber.
- `production/steam-scope/index.html`: new slide 3 "Operasyonlar" (tabs, phase list synced to the animation) with new `ops_anim.js` (Kaçış and Av); 6 slides.
- Checked in the preview at 1600×900: all 19 system animations run without errors, operations slide (both tabs), no console errors. No Assets, scene, prefab or ProjectSettings change. Pages not updated.
- Status: uncommitted

## 2026-12-02 03:15 (UTC+3) — Mahmut Berk Yaman (Claude Code) — branch v0.28-merge — Steam scope: Operation 3 "Buz Altı" + Pages publish
- **Asked (user):** approve Op 3 "Buz Altı", add it, publish.
- `MAIN_GDD.md` › Steam section: Buz Altı as the third operation; Son güncelleme + history line. `PROJECT_CONTEXT.md`: decision line.
- `production/steam-scope/ops_anim.js`: Buz Altı animation (ice sheet with openings, oxygen bar, listening US submarine with silence, break through at the base). `index.html`: third tab enabled, texts mention the unlock order Kaçış → Av → Buz Altı.
- `mbyaman/project-silent` main 4d9147f: `kapsam.html` (v4) updated, + `gemi_anim.js`, `ops_anim.js`; `gemi.html`, `gemi3d.js` updated. Live check at 1600×900: operations slide with all three tabs, 3D slide with 19 hotspots and the cable panel, no console errors.
- No Assets, scene, prefab or ProjectSettings change.
- Status: pushed (Pages repo); this repo's files uncommitted

## 2026-12-02 12:45 (UTC+3) — Mahmut Berk Yaman (Claude Code) — branch v0.28-merge — Separate Pages site with only v2 and v4 decks
- **Asked (user):** a new, independent copy of the v2 (publisher) and v4 (Steam scope) decks on their GitHub, so the person it is sent to does not see v1 and v3.
- New package built from `mbyaman/project-silent` main 4d9147f (scratchpad, committed locally as 6184239, remote `mbyaman/project-silent-steam`, pushed to main; Pages on (main / root), live at https://mbyaman.github.io/project-silent-steam/ and checked: all files 200, bar shows only the two decks, 3D submarine renders): `index.html` = v2 `index.html`, `steam.html` = v4 `kapsam.html`, + `gemi.html`, `gemi3d.js`, `gemi_anim.js`, `ops_anim.js`, `.nojekyll`, only the media the two decks load (59 MB, incl. `oynanis.mp4`).
- `versions.js` replaced by new `sunum.js` (same bar, two entries: 1 · YAYINCI SUNUMU, 2 · STEAM KAPSAMI; no link to `jam.html` / `revize.html`). `editor.js` (✎ DÜZENLE, uploads to the old repo) left out.
- Checked locally: every image and font loads, the bar moves between the two decks, the 3D submarine renders, no console errors.
- No Assets, scene, prefab or ProjectSettings change. The old `mbyaman/project-silent` site is unchanged.
- Status: uncommitted

## 2026-12-02 13:02 (UTC+3) — Mahmut Berk Yaman (Claude Code) — branch v0.28-merge — Steam deck roadmap: empty dates + working save
- **Asked (user):** add dates to the roadmap slide but leave them empty for the team; an edit button where the team types the dates on the site, and a save that really works (last deck's did not: it only downloaded the page file for a manual GitHub upload); research which milestones a game roadmap has.
- `mbyaman/project-silent-steam` main cb31c80 (live on Pages): `steam.html` slide 5 — a HEDEF date field on each of the four phases, and a new "ÇIKIŞA GİDEN YOL" row of 7 milestones with empty dates (Steam sayfası açılır, İlk fragman, Kapalı test, Herkese açık demo, Çıkış tarihi duyurusu, Steam çıkışı, İlk güncelleme). Next Fest left out (removed by an earlier user decision). Arrow keys no longer turn the slide while typing in a field.
- New `tarihler.json` (all empty) and `tarihler.js`: ✎ DÜZENLE / KAYDET / VAZGEÇ bottom-left; KAYDET commits `tarihler.json` through the GitHub contents API with a token the user enters once (kept in that browser's localStorage); the page reads the dates from the API so a save shows at once.
- Checked: locally (edit mode, token prompt, no slide flip) and live (page, 11 fields, API read 200). The save itself (PUT with a token) is not tested: needs the user's token.
- No Assets, scene, prefab, ProjectSettings or GDD change (roadmap dates are not a mechanic).
- Status: pushed (Pages repo); this repo's WORKLOG uncommitted

## 2026-12-02 13:06 (UTC+3) — Mahmut Berk Yaman (Claude Code) — branch v0.28-merge — Steam deck: release timeline on its own large slide
- **Asked (user):** the milestone row is too small; make it a separate, larger page and add a Steam logo.
- `mbyaman/project-silent-steam` main 507990f (live): `steam.html` — new slide 6 "05 · STEAM ÇIKIŞI / Çıkışa giden yol": the 7 milestones as a large numbered vertical timeline with a date field on each row; right panel with the Steam logo (simple-icons SVG loaded from jsDelivr as a CSS mask), the game icon and a large "ÇIKIŞ TARİHİ" field (same `cikis` value as the timeline row). Slide 5 back to the four phase cards at full height, HEDEF date larger. Deck now 7 slides.
- `tarihler.js`: inputs sharing a key mirror each other while typing.
- Checked locally (layout at 1600×900, mirroring, cancel) and live (7 slides, logo mask loads, 12 fields). Save with a token still untested.
- No Assets, scene, prefab, ProjectSettings or GDD change.
- Status: pushed (Pages repo); this repo's WORKLOG uncommitted

## 2026-12-07 07:15 (UTC+3) — Mahmut Berk Yaman (Claude Code) — branch v0.32-ps_afterJAM — After-jam base branch
- **Asked (user):** one base branch with the latest game and nothing lost, old branches deleted, main kept as the latest state.
- `v0.32-ps_afterJAM` = `origin/v0.31-credits` (already holds v0.28 and v0.29) + merge of `origin/v0.30-window-culling` (only `Docs/Optimization/` and WORKLOG; WORKLOG conflict solved by keeping both entries). Checked before: every other remote branch is contained in these two (0 unique commits each).
- Brought over the user's local work from the GitHub Desktop stash on v0.28-merge: MAIN_GDD Steam scope section and history lines (both sides kept, Son güncelleme 2026-12-02 03:13 kept), PROJECT_CONTEXT, WORKLOG entries 2026-12-01…02, `production/steam-scope/` (Steam deck + 3D ship plan source, the roadmap up to 1.0), `production/itch-page/`, `production/jam-sunum/` text and capture scripts, `.claude/launch.json`.
- `.gitignore`: `/mp4/`, `/Claude outputs/`, `/production/*.pdf`, `/production/jam-sunum/media/` stay on the presenter's machine (user decision).
- No Assets, scene, prefab or ProjectSettings change.
- Status: committed

## 2026-12-07 07:26 (UTC+3) — Mahmut Berk Yaman (Claude Code) — branch v0.33-mby_submarineRebuild — After-jam rules, progress tree, branch cleanup
- **Asked (user):** delete every old branch (nobody keeps them), main = latest state, new naming rule with the person's name and a version number, model-first production order, room by room, Blender sources outside git.
- GitHub: `main` fast-forwarded b6a8481 → eb4015d (= `v0.32-ps_afterJAM`); 34 old remote branches deleted (all were contained in v0.32, 0 unique commits each). `v0.32-ps_afterJAM` was deleted by mistake in the same command (the list had leading spaces) and pushed back at once, same commit eb4015d — nothing lost. Local merged branches deleted too.
- `AGENTS.md`: the *Branch names start with a version* and *Old branches become version tags* sections replaced by *Branches*, *Production order after the jam* (two gates, 3D requests, one owner per room), *New submarine art rules* (US-1985 look with Russian stickers, sizes for 4 players, PS1 budget measured on the jam cabin, Blender files outside git) and *Maps*.
- `.claude/skills/version-tags/SKILL.md` rewritten for the new rules (no tags; safe delete list).
- New `PROGRESS_TREE.md` (Turkish): ship, 6 rooms with the deck's 19 systems, maps, 3D requests list, list of things to buy.
- `MAIN_GDD.md`: Steam section gets the new submarine's structure and look decisions and the maps/operations decision; Son güncelleme and history line.
- No Assets, scene, prefab or ProjectSettings change.
- Status: committed

## 2026-12-07 08:20 (UTC+3) — Mahmut Berk Yaman (Claude Code) — branch v0.33-mby_submarineRebuild — New submarine rough model (Gate 1)
- **Asked (user):** rebuild the submarine from zero in Blender for 4 players, room by room, following the Steam deck.
- Blender (outside git, `C:\Users\Mbyaman\Documents\Blender\project silent\`): archive folders + `00_BENI_OKU.md`, 32 public-domain/CC reference photos with licences (`01_Referanslar/gercek_denizalti/_KAYNAKLAR.md`), design brief `06_Notlar/01_TASARIM_BRIEF.md`, scripts `02_Blender_Kaynak/scripts/sublib.py` + `build_blockout.py`, `SubmarineV2.blend`.
- Sizes: pressure hull 2.5 m inner radius, floor 4.0 m wide at y=0, single deck; rooms bow→stern Kaptan 7 m, Radar 6, Yatakhane 6, Elektrik 5, Torpido 8, Motor-Akü 8 (41.5 m inside); oval hatches 1.3 × 2.0 m, sill 0.08 m; every station from the deck's 19 systems as a box at its place.
- Unity: new `Assets/Models/SubmarineV2/Blockout/SM_SubmarineV2_Blockout.fbx` (bow +Z, starboard +X, deck at 0 — checked by measuring in the Editor); new scene `Assets/Scenes/SubmarineV2_Test.unity` › `SubmarineV2` › `Blockout` (FBX instance) + 6 point lights `TestLight_Room1..6`, `Main Camera`, `TestLight_Dir`. Jam scene not touched. Build list not changed.
- `PROGRESS_TREE.md`: hull, hatches and 6 rooms → 🟫 kaba.
- Status: committed

## 2026-12-07 07:46 (UTC+3) — Mahmut Berk Yaman (Claude Code) — branch v0.33-mby_submarineRebuild — New submarine first 3D pass: hull, exterior, 6 rooms, materials, test scene
- **Asked (user):** keep building the new submarine room by room on your own (Blender + Unity), real textures, PS1 mood.
- Blender (outside git, `02_Blender_Kaynak/scripts/`): `build_ship.py` (hull interior + exterior), `stations.py` (station helpers), `build_rooms.py` (all 6 rooms), `sublib.py` (`handwheel` moved here from build_ship; FBX export no longer copies textures), `03_Dokular/kendi_urettigimiz/make_textures.py` (25 textures: CC0 ambientCG bases + our own labels/gauges atlases). `SubmarineV2.blend` saved; FBX copies in `04_Unity_Export/`, Unity shots in `05_Ekran_Goruntuleri/2026-12-07_unity/`.
- Rooms: Kaptan (helm + yoke, autopilot, glass-case relief map table, casualty board, 5-mouth voice-tube board, periscope, chart locker), Radar (radar and sonar consoles with chairs, chalk Morse board, racks), Yatakhane (4 bunks, 2-pump oxygen station, ceiling fan + switch, locker with handbook), Elektrik (fuse box with open lid, helm-wire panel, 2 switchboards), Torpido (2 green torpedoes on a rack, loading tray with pusher, tube nest with door wheel, crane beam, aim console with fire button, joystick console), Motor-Akü (diesel on skid with heads, flywheel, heat lamp, 3 hand pumps, fuel-line panel, battery console, battery cells, shaft). EN labels + RU stickers on stations; a voice-tube mouth in every room.
- Checks (scripted in Blender): walkway ≥1.35 m free at every 0.2 m along the ship (map table, periscope and diesel moved to port for this); no station part floating (every mesh touches another, the floor or the hull); wall panels seated on the ribs; no part pokes through the outer hull. Tris: hull 22.2k, exterior 1.4k, rooms 0.7k–3.1k each, total 33.8k (budget 40k per room).
- Unity: new `Assets/Models/SubmarineV2/SM_SubV2_Hull.fbx`, `SM_SubV2_Exterior.fbx`, `SM_SubV2_01_Kaptan.fbx` … `SM_SubV2_06_Motor_Aku.fbx` (import: no cameras/lights/animation, materials remapped to the library); `Textures/` 25 PNG (point filter, 512 px, labels and hull 1024 px); new `Materials/` 25 URP Lit materials (labels/gauges alpha clip, screen and lamps emissive, glass transparent).
- `Assets/Scenes/SubmarineV2_Test.unity` › `SubmarineV2` › `Blockout` active true → false; new `Model` (8 FBX instances, static) and new `Colliders` (BoxColliders: floor, ceiling, two side walls, bow, stern, 3 boxes per bulkhead around each hatch, 33 boxes one per station below 2 m). `Main Camera` moved for the shots. Jam scene not touched; build list not changed.
- Not done yet: jam station prefabs not moved into the new rooms; no PS1 post-process volume in the test scene; bow window shows the sky.
- `PROGRESS_TREE.md`: hull, hatches, exterior, voice tubes, material library and the 6 rooms → 🟩 1. geçiş.
- Status: committed

## 2026-12-07 08:00 (UTC+3) — Mahmut Berk Yaman (Claude Code) — branch v0.33-mby_submarineRebuild — SubmarineV2: one prefab per room, real walk check, jam look
- **Asked (user):** keep building the new submarine on your own.
- Correction to the 07:46 entry: its walkway figure (≥1.35 m) was measured on mesh bounds in Blender and stopped short of the helm; it is replaced by the Unity check below. The 08:20 entry above has a clock time later than this one: its time was wrong (it was written about 07:40).
- Blender (outside git): Kaptan — periscope back on the centreline (clear of the ceiling pipes), turned so its user stands on the starboard side and the hatch in front stays free; chart locker 0.35 m aft. Motor-Akü — diesel 0.8 m forward, pumps follow it (aft pump has 1.4 m behind it), fuel panel 0.3 m forward, battery console 0.4 m forward, engine voice tube to the starboard wall. Re-exported `SM_SubV2_01_Kaptan.fbx`, `SM_SubV2_06_Motor_Aku.fbx`. Unity editor scripts kept in the archive `02_Blender_Kaynak/scripts/unity/` (`SubV2_Materials.cs`, `SubV2_Prefabs.cs`, `SubV2_WalkCheck.cs`).
- New prefabs `Assets/Prefabs/SubmarineV2/PF_SubV2_Hull.prefab` (hull model + 21 BoxColliders), `PF_SubV2_Exterior.prefab`, `PF_SubV2_Room01_Kaptan` … `PF_SubV2_Room06_Motor_Aku.prefab` (room model; `Colliders` with one BoxCollider per station from its parts below 2 m — chairs and stools get none, each bunk level gets its own thin box; `Light_Lamp0..n` warm point lights, intensity 2.2, range 5.5, no shadows, one under each ceiling lamp). Static flags on everything except parts mechanics will move.
- `SubmarineV2_Test.unity` › `SubmarineV2`: `Model` and `Colliders` (07:46) removed, replaced by `Rooms` (the 8 prefabs); `TestLight_Room1..6` and `TestLight_Dir` active true → false; new `PS1_Volume` (global Volume, profile `Settings/SampleSceneProfile.asset` referenced); Lighting: fog off → on (linear 12–85 m, jam colour), ambient Color → Trilight (jam colours × 0.55); `Main Camera` + UniversalAdditionalCameraData (post-processing on), moved for the shots.
- Check (`SubV2_WalkCheck.cs`, player capsule r 0.25 h 1.75 on a 0.1 m grid over the real colliders): helm to stern all reachable; narrowest walkway 1.50 m; every hatch passable; every wall station ≥1.48 m clear in front. Shots of all six rooms in the Game view with the jam post effects: `05_Ekran_Goruntuleri/2026-12-07_unity/p_*.png`.
- `Assets/Models/SubmarineV2/Materials/*.mat`: Unity filled `_MainTex` from `_BaseMap` on reimport (no visual change).
- `CURRENT_STATE.md`: new SubmarineV2 section.
- Status: committed

## 2026-12-07 08:05 (UTC+3) — Mahmut Berk Yaman (Claude Code) — branch v0.33-mby_submarineRebuild — Jam stations → new rooms: mapping note instead of a copy
- **Asked (user, earlier):** "Jam istasyonlarını da taşı."
- Read-only inventory (project index + the `*Setup.cs` tools): the jam stations are scene network objects in `SampleScene` whose visuals are parts of the jam submarine FBX, found by name; copying them into the test scene without the network manager and game flow would only give broken references, and wiring them is gameplay code. Not copied.
- New `production/submarine-v2/JAM_ISTASYON_ESLEME.md` (Turkish): each jam station, the part names its code looks for, its new room and station root, what the new model already has and which pivots the next model pass must add (named like the jam ones so the setup tools only need a new root).
- `PROGRESS_TREE.md`: the line about moving jam stations points to the note.
- No scene, prefab, script or ProjectSettings change; `SampleScene` and jam scripts untouched.
- Status: committed

## 2026-12-07 08:07 (UTC+3) — Mahmut Berk Yaman (Claude Code) — branch v0.33-mby_submarineRebuild — SubmarineV2 story decor; glass and emission fixed
- **Asked (user, earlier):** American 1985 look with Russian stickers the crew stuck on top; real textures, made by us where needed.
- `make_textures.py` (archive): the labels atlas grows 1024 → 1024 × 2048; the new lower half holds our own drawings: faded US flag, a red-star paper sticker, an OCTOBER 1985 wall calendar (days crossed off, "домой?" in pen), two family polaroids, a "RIG FOR QUIET — THE SEA IS LISTENING" poster, and a "НЕ ТРОГАТЬ!" crew note. No new material (still 25).
- Placed (`build_rooms.py` › `build_decor`), only on flat bulkhead faces away from the open hatch leaves: Kaptan aft bulkhead — flag with the red star taped on it, the quiet poster; Yatakhane — calendar on the forward bulkhead, the two photos on the aft bulkhead beside the bunks; Elektrik — the crew note on the port switchboard. Hull and all rooms rebuilt and re-exported (atlas UVs changed).
- Unity: `T_Labels_Atlas.png` max size 1024 → 2048; all 8 `SM_SubV2_*.fbx` updated; `MAT_Glass` had lost its transparent keywords on reimport (showed opaque cyan) and `MAT_Screen_Green`, `MAT_Lamp_Warm`, `MAT_Lamp_Red` their `_EMISSION` keyword: the materials script now lets URP set keywords and blend (`BaseShaderGUI.SetMaterialKeywords`) and turns emission on as a local keyword; checked in the files. `T_Gauges_Atlas.png` redrawn (needle angles shifted, no layout change). Room prefabs rebuilt (`PF_SubV2_Room01/03/04`), test scene updated.
- Checked: walk check unchanged (stern reached, narrowest 1.50 m, stations ≥1.48 m); Game view shots of the six rooms and the two decorated bulkheads in `05_Ekran_Goruntuleri/2026-12-07_unity/`.
- Status: committed

## 2026-12-07 08:17 (UTC+3) — Mahmut Berk Yaman (Claude Code) — branch v0.33-mby_submarineRebuild — Jam station models into the room prefabs; prefab builder keeps others' work
- **Asked (user, earlier):** "Jam istasyonlarını da taşı."
- Correction to the 08:05 entry: the station *models* could be moved after all (they are self-contained sub-trees of `UnderPressure_Submarine.prefab`; three are scene objects in `SampleScene`). Moved as reference copies; the code is still not wired.
- New archive script `scripts/unity/SubV2_JamStations.cs`: copies 8 jam station models into the room prefabs as inactive children `Jam_<name>` (renderers only: MonoBehaviours and colliders removed, static off, names and pivots unchanged, turned in 90° steps to face like the new station and centred on it): Kaptan `Jam_Station_Periscope`; Radar `Jam_Station_Soviet_Listening`, `Jam_Morse_Chalk_Chart` (its bounds are 7.2 m long: a far-away part inside, to be checked); Yatakhane `Jam_Oxygen_Station`; Elektrik `Jam_Station_Fuse_Box`, `Jam_Helm_Wire_Cabinet`; Torpido `Jam_Helm_Torpedo_Joystick`, `Jam_Torpedo_Fire_Button`. Where a copy overlaps the new model, the new model is the one shown (copies inactive). `UnderPressure_Submarine.prefab` and `SampleScene` only read (SampleScene opened additively and closed without saving; `git status` clean for both).
- `SubV2_Prefabs.cs` now edits the prefabs in place and replaces only what it owns (the `SM_SubV2_*` model instance, `Colliders`, `Light_Lamp*`), so scripts or `Jam_*` children a teammate adds survive a re-run. Static filter narrowed: torpedo room, hull cables, hatch leaves and lamps are static again; torpedoes, pusher, helm-wire cables, levers, wheels, lids and other moving parts stay non-static.
- Blender: diesel exhaust lengthened to the hull crown (z 4.0, it ended in open air at 3.25); `SM_SubV2_06_Motor_Aku.fbx` re-exported.
- Walk check now also reports the area aft of the diesel (1.60 m) and says what it does not measure (helm alcove z > 19, chairs and stools without colliders, fronts of the torpedo rack/tray/tube nest and of PR props). Result: stern reached, narrowest walkway 1.50 m, aft of the diesel 1.60 m, wall stations ≥1.48 m clear in front.
- Prefabs changed: `PF_SubV2_Hull`, `PF_SubV2_Exterior`, `PF_SubV2_Room01…06` (static flags; Room01–05 + `Jam_*`); `SubmarineV2_Test.unity` › `SubmarineV2/Rooms` re-instanced.
- `PROGRESS_TREE.md`: material line says the two budget exceptions (25 materials, labels atlas 1024 × 2048) are for the user to accept; jam line updated. `production/submarine-v2/JAM_ISTASYON_ESLEME.md`: what was moved and the choice left to the programmer.
- Status: committed

## 2026-12-07 15:40 (UTC+3) — Mahmut Berk Yaman (Claude Code) — branch v0.33-mby_submarineRebuild — SubmarineV2 interior design pass 2: all six rooms dressed
- **Asked (user):** "kalan odalarında iç tasarımına başla altısı da hazır olsun".
- Helpers: `level-designer` agent wrote the dressing plan `production/submarine-v2/IC_TASARIM_PLANI.md` (61 items, positions, supports, atlas texts, clashes found, items left out on purpose); Blender/Unity work done here.
- Blender (archive, outside git): new `scripts/dressing.py` (called from `build_rooms.py` after each room), `scripts/check_touch.py` (every part must touch something within 1.5 cm; dressing below the floor is reported), `scripts/export_rooms.py`. Built every plan item. Labels atlas: 18 new prints in the free lower strip (`make_textures.py`; earlier pixels unchanged, still 25 materials).
- Fixed on the way (floating parts found by the new check): helm speed/bow knobs, autopilot lamp, oxygen pump arms, grips and tank straps, motor pump arms, console knobs (all consoles, 2.5 cm above the desk), knife-switch blades and grips, fuse-box lid, voice-tube board, periscope sticker; cable trays got 76 wall brackets.
- Fixed clashes from the plan §11: Radar port rack 0.8 → 0.6 m and moved to y 13.05 (was over the 1-2 hatch wheel); torpedoes 5.6 → 5.0 m, cradles/uprights moved (noses were inside the joystick console); torpedo crane is now a fore-aft rail hung from the ceiling beams, hook bottom 1.72 → 2.14 m (was at head height, beam went through two pipes); first Kaptan ceiling lamp +0.43 m and first ceiling beam +0.45 m (were through the periscope); periscope tube now reaches the hull crown.
- Unity: re-exported `SM_SubV2_Hull.fbx` and all six `SM_SubV2_0*.fbx`, `T_Labels_Atlas.png`; ran `SubV2_Prefabs.cs`: `PF_SubV2_Hull`, `PF_SubV2_Exterior` (re-saved, no content change), `PF_SubV2_Room01…06` rebuilt in place (new collider boxes `COL_PR02_SpareCrate`, `COL_PR04_CableDrum`, `COL_PR06_OilDrum`; Kaptan `Light_Lamp0` follows its lamp; `Jam_*` copies kept). `SubmarineV2_Test.unity` › `SubmarineV2/Rooms` re-instanced, `Main Camera` moved for shots. No ProjectSettings change; jam scene and jam prefab untouched.
- Checks: touch check — no floating part in hull (533), stations (422), props (78), dressing (295). Walk check — stern reached, narrowest walkway 1.50 m, wall stations ≥ 1.48 m clear, no tight hatch; behind the diesel the 0.7 m strip at the stern wall is 1.00 m wide now (was 1.60, the oil drum; not a walkway, the aft pump front is clear). Tris per room 1.6k–3.9k (limit 40k), hull 23.1k. Shots: `05_Ekran_Goruntuleri/2026-12-07_ic_tasarim/`.
- Not done: no Play Mode walk with a player; the new texts (ship log, chart, posters, Russian notes, "R. COLE / КОЛЯ") are invented and wait for the user's review; battle lanterns are unlit on purpose (lighting them in a blackout would be a mechanic).
- Status: committed

## 2026-12-07 18:55 (UTC+3) — Mahmut Berk Yaman (Claude Code) — branch v0.33-mby_submarineRebuild — SubmarineV2 bow fixed: clean oval window tunnel, closed nose
- **Asked (user):** "bu ön taraf hiç olmamış gibi düzeltilmesi gerekiyor önceliğini buna ver" (screenshots: ragged hole in the nose, the inside of the hull and the Kaptan room box visible from the front).
- Cause: the nose window hole was made by deleting the hull faces inside a box (28-segment hull → ragged edge), and the four box sleeves stopped at y 24.4, short of the nose surface (25.3–26.2), so the gaps showed the hull's back faces and the room box.
- Blender (archive, outside git): new `scripts/bow.py` (`build_ext_hull`), called from `build_ship.py` in place of the old hull/sleeve code. Outer hull 28 → 48 segments, nose 8 → 16 rings; the window tunnel is an oval (3.0 × 1.35 m, same as the glass) cut with an exact boolean, its walls are part of `SM_ExtHull` (third material `MAT_Paint_Dark`); new `SM_BowCoaming` (steel oval rim on the nose, 0.14 m wide); waterline split at z 0.25 so the antifoul line is straight. `SM_BowSleeve_L/R/T/B` removed. Backup: `SubmarineV2_yedek_burun_oncesi.blend`.
- Unity: `Assets/Models/SubmarineV2/SM_SubV2_Exterior.fbx` re-exported (exterior 3.5k tris). `PF_SubV2_Exterior` follows the model (no prefab file change); no scene, prefab or ProjectSettings file changed (test scene opened for shots and closed without saving; Unity back on SampleScene).
- Checked: Game view from outside and from the helm (`05_Ekran_Goruntuleri/2026-12-07_burun/`); hull open edges only at the tunnel back behind the glass and the tail end (as before).
- Open for the user: the tunnel mouth is open to the sea (no outer glass or grille); the test scene has no water, so the window shows sky.
- Status: committed

## 2026-12-07 19:30 (UTC+3) — Mahmut Berk Yaman (Claude Code) — branch v0.33-mby_submarineRebuild — Decisions, bow glass research and tomorrow's plan (notes only)
- **Asked (user):** research the bow glass (Subnautica submarines as reference; the tunnel window is bad for cinematics and driving), write down their decisions in an md file, answer their questions; no work today.
- New `production/submarine-v2/KARARLAR_VE_PLAN_2026-12-08.md`: the user's decisions K1–K8 (material cap removed, helm like a real sub / wheel-like, crew buttons and volume wheels to the Yatakhane as the menu room, richer invented texts, later props list, new bow glass, water in the test scene, detail level must match the jam cabin), glass research (Johnson Sea Link acrylic sphere, Deep Diver ports, Subnautica Cyclops dome; options A/B/C), helm research (1980s US yoke), why the new models look boxy and the fix plan, what to bring over from SampleScene for water, tomorrow's order.
- No model, scene, prefab, ProjectSettings or rule file changed. The `AGENTS.md` material cap is removed tomorrow (K1).
- Status: committed

## 2026-12-07 21:18 (UTC+3) — Mahmut Berk Yaman (Claude Code) — branch v0.33-mby_submarineRebuild — Rebuild plan: bow glass A, jam stations moved over, everything to the jam look (notes only)
- **Asked (user):** "A seçeneği olsun. jamdeki istasyonları direkt olarak taşı yeni oyuna ve denizaltı modelinden tutup istasyon modüller ve detaylara kadar her şeyi demodaki görünüme texture'a ve modellere göre uyarlayarak baştan yapma planı çıkart."
- Helpers: none called; a planning note written directly (user preference: ideas and plans from Claude directly).
- New `production/submarine-v2/YENIDEN_YAPIM_PLANI.md`: decisions K9 (bow glass option A, framed multi-panel dome), K10 (jam stations replace my models: periscope, listening console, morse board, oxygen, fuse box, wire cabinet, torpedo button and joystick; crew buttons and volume wheels to the Yatakhane), K11 (hull, rooms, stations and details rebuilt from the jam cabin source `Assets/Models/Gemi/Source~/UnderPressure_Submarine.blend` and its shared `UP_*` materials and textures); quality gate with side-by-side "golden shots"; stages 0–7 with order, files, risks and the open questions (tris per room, helm seats, dome panels).
- `KARARLAR_VE_PLAN_2026-12-08.md`: one line at the top pointing to the new plan.
- No model, scene, prefab, ProjectSettings or rule file changed.
- Status: committed

## 2026-12-07 21:40 (UTC+3) — Mahmut Berk Yaman (Claude Code) — branch v0.33-mby_submarineRebuild — Rebuild plan timeline shortened (notes only)
- **Asked (user):** the 2-week / 5–6-day estimate is far too long; the jam demo was made in 35 hours, designs in at most ~8 hours.
- `production/submarine-v2/YENIDEN_YAPIM_PLANI.md` §5: timeline now ~8–10 hours of work (1–2 sessions), approvals as short looks between steps; order unchanged, except the jam stations come right after the inventory.
- No model, scene, prefab, ProjectSettings or rule file changed.
- Status: committed

## 2026-12-07 23:54 (UTC+3) — Mahmut Berk Yaman (Claude Code) — branch v0.33-mby_submarineRebuild — Rebuild started: water, jam stations in, 8-panel bow dome, budget rule
- **Asked (user):** tris 80–100k per room, more detail, PS1 look from graphics; one helm (3 players on the other 5 rooms, maybe more puzzles later); 8-panel dome; "başla bakalım çalışmaya şimdi başla".
- Helpers: `blender-director`, `hard-surface`, `unity-export`, `unity-editor-mcp`, `materials` skills; no agent (Editor/Blender work is done in the main session).
- Docs: `AGENTS.md` art rules: the 40k-tris / ~24-material budget replaced by 80–100k tris per room, no material cap, jam `UP_*` materials as the shared library (never edited). `MAIN_GDD.md`: new paragraph under the new submarine (8-panel dome, one-person helm, jam stations moved over, puzzle increase as an open idea), Son güncelleme and Değişiklik geçmişi. `YENIDEN_YAPIM_PLANI.md` §9 answers, §10 progress.
- Blender (archive, outside git): jam source collections appended into `SubmarineV2.blend` as `LIB_Jam` (excluded from the view layer; tris match the jam file, 84.3k). Backup `SubmarineV2_yedek_jam_oncesi.blend`. Deleted my station groups `ST_Periscope`, `ST06_Radar`, `PR02_MorseBoard`, `ST08_Oxygen`, `ST11_FuseBox`, `ST12_HelmWires`, `ST13_Aim`, `ST14_Joystick`, `ST01_Helm` and their dressing (headset, chalk, looms, orders board); moved `DEC_Y_HookRail*`, `DEC_Y_Jacket`, `DEC_Y_Towel` onto the new lining. New `scripts/jam_mounts.py` (jam-style wall lining bays at |x| 2.0 behind the stations, chalkboard, torpedo console cut from the jam helm console, periscope tube to the crown with the jam well flange) and `scripts/bow_dome.py` (8-panel dome, ribs and bolts, base frame, ceiling header, dome floor; called from `build_ship.py` after `bow.py`). Exported `SM_SubV2_Hull.fbx`, `SM_SubV2_Exterior.fbx`, `SM_SubV2_01…05.fbx`.
- Unity scripts (archive): `SubV2_Materials.cs` now remaps FBX materials `UP_*` → `Assets/Models/Gemi/Materials` and `M_Env_*` → `Assets/Environment/Underwater` (0 unresolved); `SubV2_Prefabs.cs` hull `COL_Bow` moved 21.15 → 22.05 (floor to the helm console); new `SubV2_JamPlace.cs`.
- Prefabs: `PF_SubV2_Hull`, `PF_SubV2_Exterior`, `PF_SubV2_Room01…06` rebuilt in place. Room01 › `Jam_Station_Periscope` active + `COL_`; new `Jam_Station_Helm`, `Jam_Helm_Levers`, `Jam_Helm_Sonar_Screen` (jam pose +17.46 m in z). Room02 › `Jam_Station_Soviet_Listening` active, back to x −1.99, z 11.8 + `COL_`; `Jam_Morse_Chalk_Chart` inactive. Room03 › `Jam_Oxygen_Station` active, back x −1.99 + `COL_`. Room04 › `Jam_Station_Fuse_Box` (x −1.99, z −1.4) and `Jam_Helm_Wire_Cabinet` (x 1.99, z −1.4) active + `COL_`; new `Jam_Helm_Wire_Glass_Cover`. Room05 › `Jam_Helm_Torpedo_Joystick` active on the console (x −1.77..−1.47, z −5.30..−4.90); `Jam_Torpedo_Fire_Button` inactive (the joystick copy already has its button). Jam prefab, jam materials and SampleScene only read.
- Scene `SubmarineV2_Test.unity`: copied from SampleScene `Env_UnderwaterWorld`, `Env_SeabedAtmosphere`, `Env_SubExterior` (moved to z 19.1; `Bow_Wide_Fill` z 26.6, `Bubbles_Aft` z −29.5), `Outside_Water`, `Cabin_Look_Volume`; skybox Default-Skybox → `M_Env_UnderwaterSky`; `Main Camera` moved for shots. No ProjectSettings change.
- Checked: shots `05_Ekran_Goruntuleri/2026-12-08_jam_yeniden/` (water, each station, dome from the helm, the room and outside). Dome model 35.8k tris (glass 22.1k).
- Not done / known: room shells still my old beige hull; ring ribs show in front of the lining near the floor; glass invisible from outside; morse chalk texts off; crew buttons, volume wheels, manual and US sonar not moved yet; no Play Mode walk.
- Status: committed

## 2026-12-08 00:20 (UTC+3) — Mahmut Berk Yaman (Claude Code) — branch v0.33-mby_submarineRebuild — Rebuild follow-up: stations from the demo scene, colliders, snow, docs
- Same request as the entry above (review fixes).
- `SubV2_JamPlace.cs`: station copies now come from SampleScene's demo submarine (its own on/off parts and moved pieces, e.g. the helm without the removed torpedo button/repair buttons, the fuse box and wire cabinet as in the demo), not from a fresh jam prefab; marker child `__scene`. Helm collider = the console body only (`COL_Jam_Station_Helm`, was the whole helm bounds reaching 0.95 m behind the wheel); new `COL_Jam_TorpConsole` in Room05.
- Prefabs: `PF_SubV2_Room01…05` › `Jam_*` children re-made from the scene as above.
- Scene `SubmarineV2_Test.unity` › `Outside_Water` position (0,0,0) → (0,0,17.46) (marine snow was inside the Kaptan room, now ahead of the dome).
- Checks: Unity walk check — stern reached, narrowest walkway 1.50 m, wall stations ≥ 1.48 m clear, no tight hatch (helm alcove not measured); Blender touch check — no floating part among `JM_` (222), `SM_Dome` (7), `DEC_` (305), `PR` (86), `ST` (374). Shots re-taken: helm (demo console), wire cabinet with glass cover, periscope to the crown.
- Docs: `CURRENT_STATE.md` new section; `PROGRESS_TREE.md` exterior, material library and Kaptan rows; `JAM_ISTASYON_ESLEME.md` update (copies active, boxes removed, fire button with the joystick); `YENIDEN_YAPIM_PLANI.md` §10 notes (re-running `build_rooms.py`/`dressing.py` brings the boxes back; demo scene pieces still to move; choices made; golden shots pending).
- Status: committed

## 2026-12-08 10:52 (UTC+3) — Mahmut Berk Yaman (Claude Code) — branch v0.34-mby_openToWork — Design decisions for the team push: talk tube, fire, flooding, pump, noise meter; team to-do list
- **Asked (user):** first remake the whole ship in the jam look (Phase A), push it on a new branch for the team, then review room by room together (Phase B); jam puzzle stations move as models only, the team ports the code; talk tubes must be final before the push (reference picture and spec from the user); write the mechanics we model for into the GDD so nobody re-designs them; branch name by the rules; main only weekly.
- Helpers: none for this docs step (decisions came from the user); modelling will use `blender-director`, `hard-surface`, `materials`, `unity-export`, `unity-editor-mcp`.
- `MAIN_GDD.md`: new 🟡 *Konuşma borusu istasyonu* (one per room, look, hover list, wheel select, hold E push-to-talk, lamps; open questions listed; replaces "a separate tube per room in the Kaptan room"), *Yangın söndürme* (fire starts at stations, extinguisher station in every room, carried tube drains and refills on its station; Claude numbers 8 s / 20 s), *Su alma* (hull crack, wrench hold-to-repair ~4 s, water fills as in crewout, stern drain pump hold E runs 10 s slowing; per-room vs shared water level ❓), noise meter on screen + analog meter in the Kaptan room (tube-mouth meters ❓), fault timing table last, modelling/code split; Son güncelleme and Değişiklik geçmişi.
- New `production/submarine-v2/EKIP_YAPILACAKLAR.md` (team list: 4 players, voice, talk tubes, noise meter, flooding, extinguisher, menu/operations/bunk wake-up, porting jam puzzle code; later fire, new station mechanics, timing table).
- Branch `v0.34-mby_openToWork` created from `v0.33-mby_submarineRebuild` (ab21aff).
- No model, scene, prefab or ProjectSettings change.
- Status: uncommitted

## 2026-12-08 11:20 (UTC+3) — Mahmut Berk Yaman (Claude Code) — branch v0.34-mby_openToWork — Phase A: inventory, talk tube model and prefab
- **Asked (user):** start Phase A (whole ship in the jam look before the team push); talk tubes final first, from the user's reference picture and spec.
- Helpers: `blender-director`, `hard-surface`, `materials`, `unity-export`, `unity-editor-mcp` skills; no agent (Blender/Editor work in the main session).
- Note: the entry above (10:52) says "Status: uncommitted" but it went in with eb24a1a.
- New `production/submarine-v2/TASIMA_SAYIMI.md`: inventory of the demo submarine (SampleScene roots + jam model collections): 31 groups, 9 moved, 20 to move, 2 style sources (cabin architecture, exterior hull). `EKIP_YAPILACAKLAR.md` item 1: spawn points and room bounds are the team's.
- Blender (archive, outside git): new `scripts/talk_tube.py` (`build_talk_tube()`: octagonal mustard pipe UP_brass, 2 olive wall clamps with hex bolts, faceted 90° elbow, bakelite mouth shell, olive front plate with an inset painted grille, 4 screws, LED + bezel, blank number plate + rivets; ~1.6k tris); collection `COL_TalkTube` (preview copy at x 8 in `SubmarineV2.blend`, scene `PREVIEW_TT` for pictures). New texture `UP_tube_grille.png` (from UP_olive.png, slots painted) in `03_Dokular` and `Assets/Models/SubmarineV2/Textures/`.
- Deviation from the user's spec (noted to the user): clamp bolts and mouth screws are small hex geometry, as on the jam stations; grille slots are texture only (as asked).
- Unity: new `Assets/Models/SubmarineV2/SM_SubV2_TalkTube.fbx` (UP_* remapped to the jam materials, 0 unresolved), new material `Assets/Models/SubmarineV2/Materials/UP_tube_grille.mat` (copy of UP_olive with the grille texture; jam UP_olive untouched), new prefab `Assets/Prefabs/SubmarineV2/PF_SubV2_TalkTube.prefab`: `SM_SubV2_TalkTube` (LED renderer `TT_TalkTube_LED`), `Plate_Number` (TextMeshPro, PT Mono, "BORU 00", 3.5 mm off the plate: at 0.5 mm it vanished in depth), `COL_Mouth` box collider (0.29 × 0.27 × 0.11 on the mouthpiece). Frame: wall at z 0, front +Z, pivot on the floor; mouth centre 1.38 m, top 2.78 m.
- Archive scripts: new `scripts/unity/SubV2_TalkTube.cs`; `SubV2_Materials.cs` also takes `UP_*` from `Assets/Models/SubmarineV2/Materials`.
- Scene `SubmarineV2_Test.unity`: a temporary copy was placed for pictures and the scene was reopened without saving (no change). No ProjectSettings change. Tubes are not placed in the rooms yet (they go on the new jam-style walls in the next step).
- Status: committed

## 2026-12-08 11:55 (UTC+3) — Mahmut Berk Yaman (Claude Code) — branch v0.34-mby_openToWork — Talk tube fixed: matte mustard paint, reference proportions
- **Asked (user):** "Önce boruyu düzelt" (fix the tube before the shells).
- Problem: on the jam `UP_brass` (metallic 0.62, smoothness 0.46) the pipe caught the cabin lamps and read as a glowing light tube; it was also thinner and the mouth smaller than in the reference.
- `talk_tube.py`: pipe 0.09 → 0.12 m across (axis 0.095 m off the wall), elbow radius 0.11, mouth box 0.30 × 0.28 (front 0.28 × 0.26), screws and LED moved with it, bigger plate, clamp wall plates 0.21 m wide; olive top flange replaced by a chamfered mustard top cap; pipe UVs wrap around the pipe. New material `UP_tube_mustard` (matte painted mustard, rust blotches and drips, texture `UP_tube_mustard.png` made from UP_brass.png) for the pipe and cap. ~1.6k tris.
- Unity: `SM_SubV2_TalkTube.fbx` re-exported; new `Assets/Models/SubmarineV2/Materials/UP_tube_mustard.mat` + `Textures/UP_tube_mustard.png` (copy of UP_olive, metallic 0.05, smoothness 0.26); `UP_tube_grille.mat` metallic/smoothness set the same; `PF_SubV2_TalkTube.prefab` rebuilt (`COL_Mouth` 0.32 × 0.30 × 0.11 at 1.38 m; `Plate_Number` moved to the new plate). `SubV2_TalkTube.cs` (archive) makes both new materials. Jam materials untouched; scene not saved (temporary copy for pictures only).
- Status: committed

## 2026-12-08 11:40 (UTC+3) — Mahmut Berk Yaman (Claude Code) — branch v0.34-mby_openToWork — Phase A: jam-style room shells, talk tubes in every room
- **Asked (user):** "Kabuklara geç" — remake the room shells in the jam cabin look (Phase A), talk tubes final before the push.
- Helpers: `blender-director`, `hard-surface`, `materials`, `unity-export`, `unity-editor-mcp` skills; no agent (Blender/Editor work in the main session).
- Note: the 11:55 entry above carries a wrong (future) time; the system clock said 11:40 when this entry was written.
- Blender (archive, outside git): new `scripts/jam_shell.py` builds every room's shell from the jam cabin measurements: olive lining flat to 2.30 m then a crown arc to 3.20 m (inner face |x| 2.06), olive frame webs with steel inner flanges about every 1.5 m (inner face 2.0, jam stations rest on them), olive toeboards, deck (iron centre plates ±0.99, olive side plates, dark seams, one inspection cover per room), service runs per side (cream main pipe r 0.073 at z 2.20 with olive flanges and steel bolts, iron conduit, hangers, stays), green and red crown runs with clamps, jam fluorescent fixtures (copied from the jam model, ~2.6 m apart), bow frame + annulus plate at the dome. Old beige hull pieces (ribs, cable trays, pipes, cage lamps, floor) and 205 old lining bays deleted. Fixed a bug where clamp/stay cubes kept one corner at (−0.5, −0.5, −0.5) and made big slanted planes.
- Blender room collections: periscope well (flange, gland, sleeve, bolts) lowered 0.77 m to the 3.20 crown, its tube clipped at 3.22; old per-room tube hub (`ST05_*`, 42 objects, replaced by the new talk tube) and old pipe tags (`DEC_*_Tag_*`, 64 objects, they named the old pipes) deleted; 81 `DEC_` wall items moved 0.26 m in from the old wall (2.32) onto the new lining; stand-in station boxes `ST03_FaultBoard`, `ST09_FanSwitch`, `ST15_FuelLine` moved onto the lining; `ST09_Fan` lowered 0.47 m and `ST13_Crane` beam/trolley 0.20 m under the crown.
- Talk tube: `talk_tube.py` top height is a parameter; the room tube is 2.10 m high so its cap meets the underside of the cream main pipe (the tube would cross it at 2.75); one clamp at 1.68 m, plate at 1.90 m.
- Unity: `SM_SubV2_Hull.fbx`, `SM_SubV2_01…06_*.fbx`, `SM_SubV2_TalkTube.fbx` re-exported (0 unresolved materials). `SubV2_Prefabs.cs`: `COL_Ceiling` y 3.7 → 3.3; `COL_Wall_Port`/`COL_Wall_Stbd` x ∓2.3 → ∓2.15 (inner face 2.0); room lights placed under the new fixtures. Prefabs `PF_SubV2_Hull`, `PF_SubV2_Exterior`, `PF_SubV2_Room01…06` rebuilt; `PF_SubV2_TalkTube` rebuilt (plate and `COL_Mouth` follow the model). New child `TalkTube` (PF_SubV2_TalkTube instance, `Plate_Number` text BORU 01…06) in each room prefab: Kaptan stbd z 16.50, Radar stbd 12.85, Yatakhane stbd 6.22, Elektrik stbd −2.95, Torpido stbd −5.10, Motor stbd −14.90; clash check against every other renderer of the room: clear. Scene `SubmarineV2_Test.unity` re-saved by `SubV2_Prefabs.cs` (room instances, lights). No ProjectSettings change.
- Archive scripts: new `scripts/unity/SubV2_TalkTubePlace.cs`.
- Gotcha: with the GPU Resident Drawer on (`PC_RPAsset`), game-view captures after script prefab edits can show stale instances (an old tube kept rendering where no object existed). A domain reload (`EditorUtility.RequestScriptReload()`) clears it; capture after that.
- Checked: Unity shots `05_Ekran_Goruntuleri/sh_*.png`, `tt_*.png` (no slanted planes; tubes on the wall, free of stations).
- Not done / known: bulkheads and hatches still the old style; motor block, diesel exhaust (through the crown), crane, bunks and other stand-in boxes wait for the station steps; dome glass not visible from outside; `.001` duplicates in the Motor collection.
- Status: committed

## 2026-12-08 12:05 (UTC+3) — Mahmut Berk Yaman (Claude Code) — branch v0.34-mby_openToWork — Phase A fixes: jam bulkheads and hatches, jam lighting, dome glass from outside
- **Asked (user):** "Önce düzelt" (fix what the shell checkpoint showed), then carry on to the end of Phase A without asking; questions at the very end.
- Helpers: `blender-director`, `hard-surface`, `unity-export`, `unity-editor-mcp` skills; no agent (Blender/Editor work in the main session).
- Blender (archive, outside git): new `scripts/jam_bulkheads.py` (jam passage bulkhead + jam aft pressure door look): 5 bulkheads `JS_BH_12…56_*` — olive plate following the shell profile, oval hatch (clear 1.08 × 1.96 m, sill 0.08 m, always open), steel deep jamb, sage rolled flanges with 22 iron hex bolts and 8 steel dogs on each face, open olive leaf swung back on the port side of the aft face with a sage pressed centre, iron handwheel with steel spokes, brass shaft and nut, steel latch rods, iron hinge lugs with steel pins; `JS_BH_Stern_Plate` closes the stern (y −20.6…−20.5). Old `SM_Bulkhead_*`, `SM_HatchFrame_*`, `SM_Dog_*`, `SM_HatchLeaf_*`, `SM_HatchWheel_*`, `SM_HatchHinge_*`, `SM_SternWall` deleted; signs kept. ~18k tris.
- Blender: the 15 fixture diffusers `SM_LampGlow_*` had fallen to the origin (their meshes are centred), so the Unity room lights stood at (0,0,0) and the fixtures did not glow; put back under their trays (z 3.09). Motor collection: 122 duplicate `.001` objects removed; `ST17_Diesel_Exhaust`, `ST15_FuelLine_PipeIn`, `DEC_M_Lagging3.*` clipped under the crown. New `SM_DomeGlassOut` (outward faces of the dome glass, 6 mm out, material `UP_dome_glass_out`): the jam window shader is clear on purpose and showed nothing from outside.
- Unity: new material `Assets/Models/SubmarineV2/Materials/UP_dome_glass_out.mat` (URP Lit transparent, back-culled, tint 0.36/0.52/0.55 α 0.32, smoothness 0.93; jam materials untouched). `SM_SubV2_Hull.fbx`, `SM_SubV2_01_Kaptan.fbx`, `SM_SubV2_06_Motor_Aku.fbx` re-exported (0 unresolved).
- `SubV2_Prefabs.cs` lighting now copies the jam cabin (`UnderPressure_Submarine.prefab` › `Practical_Down_*`, `Bow_Water_Skylight`; SampleScene ambient): each room prefab › `Light_Lamp*` point (1, 0.78, 0.52) 2.2 / range 5.5 / no shadows → spot straight down (1, 0.936, 0.821) 12 / range 7 / 160° (inner 60°) / soft shadows 0.85, bias 0.03, normal bias 0.3, 0.2 m under the diffuser; new `PF_SubV2_Room01_Kaptan` › `Light_LampBowWater` (spot (0.742, 0.891, 0.945) 4 / range 14 / 150°, soft shadows, at the dome looking back in); scene ambient multiplier 0.55 → 1.0 (trilight sky 0.28/0.27/0.22, equator 0.38/0.36/0.27, ground 0.48/0.43/0.31, as the jam). The interior now reads sage green-grey like the jam instead of yellow-brown. 16 shadowed spots in the ship (jam had 4): a cost to watch.
- `PF_SubV2_Room06_Motor_Aku` › `TalkTube` stbd z −14.90 → port z −15.20 (on starboard it cut the walkway beside the diesel to 1.20 m). Walk check: stern reached, narrowest walkway 1.50 m, no tight hatch, wall stations ≥ 1.48 m clear. Prefabs `PF_SubV2_Hull`, `PF_SubV2_Exterior`, `PF_SubV2_Room01…06` rebuilt; scene `SubmarineV2_Test.unity` re-saved by `SubV2_Prefabs.cs` (room instances, lights, ambient). No ProjectSettings change.
- Archive scripts: `SubV2_Prefabs.cs` (lights, ambient), new `SubV2_DomeGlassOut.cs`, `SubV2_TalkTubePlace.cs` (Motor spot).
- Checked: shots `05_Ekran_Goruntuleri/bh_radar.png`, `bh_yat.png`, `sh_kap.png`, `sh_torp.png`, `dome_out.png`.
- Status: committed

## 2026-12-08 12:16 (UTC+3) — Mahmut Berk Yaman (Claude Code) — branch v0.34-mby_openToWork — Phase A: the 20 remaining demo-boat pieces moved as models
- **Asked (user):** Phase A — every jam piece onto SubmarineV2 as models (the team ports the code); carry on without asking, questions at the end.
- Helpers: `unity-editor-mcp` skill; no agent (Editor work in the main session).
- Archive script (outside git): new `scripts/unity/SubV2_JamMove2.cs`. Reads SampleScene (closed without saving) and the jam prefab (temporary instance, destroyed); copies pieces as `Jam_<demo name>` with code and colliders stripped but TextMeshPro kept; anchored pieces keep their pose relative to the station they belong to; free pieces are pushed onto the lining (decor |x| 2.055, floor stations 1.99) and slid to the first spot that clashes with nothing in the room and no frame. Floor stations get a `COL_<name>` box collider.
- Texts: the earlier copies had lost their TextMeshPro (all MonoBehaviours were stripped): put back on `Jam_Station_Helm` (+5), `Jam_Station_Fuse_Box` (+1), `Jam_Helm_Wire_Cabinet` (+5), `Jam_Helm_Torpedo_Joystick` (+1).
- New children (all in room prefabs `Assets/Prefabs/SubmarineV2/`):
  - `PF_SubV2_Room01_Kaptan`: `Jam_Decor_LidarMap`, `Jam_Decor_ControlsPoster` (port lining, z 19.4–20.2), `Jam_EN_Helm*` / `Jam_EN_Lever*` labels with the helm, `Jam_TorpedoAlarm_01`.
  - `PF_SubV2_Room02_Radar`: `Jam_Station_US_Stolen_Sonar` (from the jam prefab; not in the demo scene) stbd z 11.23–11.97 + `COL_`; `Jam_Decor_WallRadio` port; `Jam_Radio_Dial_Right_Labels` and `Jam_Morse_Chalk_Chart` with the listening console (chalk pushed onto the lining; one piece off the wall, `Chalk_Group_3_Text (1)`, renderer disabled); `Jam_TorpedoAlarm_02`.
  - `PF_SubV2_Room03_Yatakhane`: `Jam_Cabin_Settings` (volume wheels + crew button) on the aft bulkhead's fore face, starboard of the hatch (x 0.80–1.80, y 0.52–1.59), with 0.6 m kept clear in front; `Jam_Manual_and_Orders_Station` stbd z 2.12–4.29 + `Jam_Decor_CrewManual` on it; `Jam_Decor_BunkBed` port z 1.52–3.68; `Jam_Station_two-way-radio` stbd z 4.32–5.48 + `Jam_TwoWayRadio`; `Jam_Decor_WallBerth` (aft bulkhead, over the bunk), `Jam_Decor_WallOxygen` (port, over the oxygen station), `Jam_Decor_FirstAid` (stbd, over the radio table); `Jam_TorpedoAlarm_03`.
  - `PF_SubV2_Room04_Elektrik`: `Jam_EN_Wire*` labels with the wire cabinet, `Jam_TorpedoAlarm_04`, `Jam_FlickerLamp_01` (under the port conduit).
  - `PF_SubV2_Room05_Torpido`: `Jam_Helm_Torpedo_Screen` and `Jam_EN_Torpedo*` labels with the joystick, `Jam_TorpedoAlarm_05`, `Jam_FlickerLamp_02`.
  - `PF_SubV2_Room06_Motor_Aku`: `Jam_TorpedoAlarm_06`, `Jam_FlickerLamp_03`.
  - Alarm lamps: one per room at x ±1.15 under the crown (y 2.72–2.91); flicker lamps under the port conduit (x −1.69).
- `SM_SubV2_03_Yatakhane.fbx` re-exported: stand-in bunks and locker (`ST10_BunksL/R`, `ST10_Locker`, 37 objects) and floating dressing (name card, berth lamp, chess, postcard, duffel, boot; 27 objects) removed; hook rail +0.06 m x onto the lining. Prefabs rebuilt by `SubV2_Prefabs.cs` (`PF_SubV2_Hull`, `PF_SubV2_Exterior`, `PF_SubV2_Room01…06` model instance, colliders, lights); `MAT_Lamp_Warm.mat` gained the `_EMISSION` keyword on reimport. Scene `SubmarineV2_Test.unity` re-saved by `SubV2_Prefabs.cs`. No ProjectSettings change. Jam scene, jam prefab and `UP_*` materials untouched.
- Not placed: `Decor_Lockers` — no free wall in Yatakhane, Elektrik or Torpido; in Motor it cut the walkway to 1.00 m. Left for the user (end-of-phase question). Only one jam bunk (2 berths) fits in Yatakhane.
- Checked: walk check — stern reached, narrowest walkway 1.50 m, no tight hatch, wall stations ≥ 1.48 m clear (the pump work area aft of the diesel measures 1.00 m, a separate known spot). Shots `05_Ekran_Goruntuleri/jam_yat_a.png`, `jam_yat_b.png`. `production/submarine-v2/TASIMA_SAYIMI.md`: 28 ✅, 1 ❓ (lockers), 2 🎨, 0 ⬜.
- Status: committed

## 2026-12-08 12:21 (UTC+3) — Mahmut Berk Yaman (Claude Code) — branch v0.34-mby_openToWork — Phase A: oval helm desk
- **Asked (user):** oval helm desk (approved earlier); keep the wire cabinet on it if it fits, otherwise Elektrik.
- Helpers: `blender-director`, `hard-surface`, `unity-export`, `unity-editor-mcp` skills; no agent.
- Blender (archive, outside git): new `scripts/helm_desk.py` — the jam helm console's cross-section swept ±75° around the helmsman (Unity x −0.165, z 20.55): iron kick plinth (0–0.15 m), sage body (front 0.85 m from the helmsman, 0.15–0.80 m), olive sloped instrument bed 0.82 → 1.14 m (as the jam), sage top deck with an iron back rail, iron front lip, 5 iron pilasters, 4 olive service doors with brass pulls and steel corner bolts, steel fascia bolts. 47 objects `JS_HelmDesk_*`, ~1.5k faces, in `COL_01_Kaptan`. `SM_SubV2_01_Kaptan.fbx` re-exported (0 unresolved).
- New archive script `scripts/unity/SubV2_HelmDesk.cs`. `PF_SubV2_Room01_Kaptan` › `Jam_Station_Helm`: removed the straight jam body (`Helm_Angled_Console`, `Helm_Black_Kick_Plinth`, `Helm_Door_*`, `Helm_Lower_Service_Door_*`, `Helm_Instrument_Fascia`, `Helm_Fascia_*_Bolt_*`) and the desk's own wire cabinet (`Helm_Wire_Cabinet`, `Wire_Cover_Pivot`, `Wire_Cover_Closed_Pose`): it is 1.04 m wide and rigid, does not fit a curved front, and the wire puzzle already stands in Elektrik (`Jam_Helm_Wire_Cabinet`, as in the Steam deck). 22 pieces bent onto the arc (wheel, column, status light, dials, route lamp board, legends, pivots, `Jam_Helm_Levers`, `Jam_Helm_Sonar_Screen`, `Jam_EN_Helm*`/`Jam_EN_Lever*`): left wing route lamps and dials, centre wheel, right wing levers and sonar screen; names unchanged for the code. New `COL_HelmDesk` (5 box colliders along the arc, 1.15 m high). Prefabs rebuilt by `SubV2_Prefabs.cs`; scene `SubmarineV2_Test.unity` re-saved by it. No ProjectSettings change.
- Checked: shots `05_Ekran_Goruntuleri/helmdesk_a.png` (from the helmsman), `helmdesk_b.png`. The autopilot box in front of the starboard wing is still the stand-in (new-station step).
- Status: committed

## 2026-12-08 12:28 (UTC+3) — Mahmut Berk Yaman (Claude Code) — branch v0.34-mby_openToWork — Phase A: wire cabinet on the oval helm desk, lockers in Elektrik
- **Asked (user, earlier):** keep the wire cabinet on the oval desk if it fits; no demo piece may be missing from the new boat.
- Helpers: `hard-surface`, `unity-export`, `unity-editor-mcp` skills; `advisor` review of the two previous commits (it flagged the untried cabinet fit, the missing lockers, and that a re-run of the move script would un-bend the helm labels).
- Blender (archive): `helm_desk.py` — flat centre bay (±39.5°) for the jam wire cabinet: cabinet front on the chord at 0.656 m from the helmsman, sage body stepped back behind the cabinet's back plate, iron plinth under the cabinet front; wings keep one olive door each (pilasters at the bay edges and ends). Elektrik: `DEC_E_Mat_Wires` (rubber mat for the old cabinet spot) deleted. `SM_SubV2_01_Kaptan.fbx`, `SM_SubV2_04_Elektrik.fbx` re-exported (0 unresolved).
- `SubV2_HelmDesk.cs` (archive, idempotent): new `PF_SubV2_Room01_Kaptan` children `Jam_Helm_Wire_Cabinet` (TextMeshPro kept), `Jam_Helm_Wire_Glass_Cover`, `Jam_Wire_Cover_Pivot` (floor lid, as in the demo), `Jam_Wire_Cover_Closed_Pose`, `Jam_EN_Wire_Cabinet_Junction_Print`, from the demo helm pose, centred in the bay (cabinet x −0.68…0.36, z 21.21…21.45, y 0.13–0.80); the taped rule sheet (`Wire_Note_*`, `WireIcon_Note_*`, `Hand_Wire_Note_*`) wrapped onto the starboard door face. `PF_SubV2_Room04_Elektrik`: `Jam_Helm_Wire_Cabinet`, `Jam_Helm_Wire_Glass_Cover`, `Jam_EN_Wire_Cabinet_Junction_Print` removed (one cabinet in the boat).
- `SubV2_JamMove2.cs`: leaves the helm labels alone once `COL_HelmDesk` exists; Elektrik print only when an Elektrik cabinet exists; lockers try Elektrik then Torpido. `PF_SubV2_Room04_Elektrik` › new `Jam_Decor_Lockers` stbd z −2.09…−0.71 (x 1.52–1.99) + `COL_Jam_Decor_Lockers` box collider.
- Prefabs rebuilt by `SubV2_Prefabs.cs`; scene `SubmarineV2_Test.unity` re-saved by it. No ProjectSettings change.
- Checked: walk check — stern reached, narrowest walkway 1.50 m, no tight hatch, wall stations ≥ 1.48 m clear (pump work area aft of the diesel 1.00 m, known, motor step). Shot `05_Ekran_Goruntuleri/helmdesk_cabinet.png`. `TASIMA_SAYIMI.md`: 29 ✅, 2 🎨, 0 ⬜.
- Status: committed

## 2026-12-08 12:46 (UTC+3) — Mahmut Berk Yaman (Claude Code) — branch v0.34-mby_openToWork — Phase A: new stations in the jam look, fire station in every room
- **Asked (user):** Phase A — every non-jam station modelled in the jam look (rough layout allowed), from the GDD mechanics; fire station with a wrench in every room.
- Helpers: `blender-director`, `hard-surface`, `materials`, `unity-export`, `unity-editor-mcp` skills; `advisor` (pilot station first, part lists from MAIN_GDD, pivots for moving parts, reserve wall space, measure centre-group clearances).
- Blender (archive, outside git): new `scripts/jam_kit.py` (jam parts kit: bevelled bodies, iron kick plinth + olive service door + brass pull + steel hex bolts, ivory dials with ink divisions, colour bands and a separate `*_Needle_Pivot`, caged lamps, lever switches `*_Lever_Pivot`, knobs `*_Knob_Pivot`, push buttons, real 3D text, paper labels, peeling Russian tape stickers, pipes); new `scripts/new_stations.py` builds, in place of the stand-in boxes: autopilot (Kaptan, now faces the helmsman, x 1.62 z 20.30), noise meter dial on a post on the helm desk top (new root `ST18_NoiseMeter`), fault board (6 room lamps, names, acknowledge buttons, buzzer), tactical plot table (relief under glass, two service doors), mine-avoidance sonar (scope, trackball, MARK, range/gain, lamps), two ceiling fans with rotors + wall switch (Yatakhane), torpedo room (rack with two Mk 48 torpedoes, athwartship crane beam between two lamps with trolley/chain/hook, roller tray with the ram pusher, aft tube with breech ring and open door, new root `ST13_Aim`: A–D × 1–4 lamp grid, row/column selectors, guarded FIRE switch, on the port lining at the fore end), fuel transfer panel (screen, prime handwheel, pressure gauge, brass fuel pipe), battery panel (blue/yellow/red/orange buttons and sequence lamps, volts gauge). Stand-in children deleted. `DEC_R_ContactLog_*` (Radar) moved +0.44 z, +0.15 y off the fire-station spot. New collection `COL_FireStation`: fire station board, carried extinguisher, refill lamp, hull wrench on a peg. Text curve resolution 3 (room tris: Kaptan 70k, Radar 10k, Yatakhane 6k, Torpido 17k, Motor 15k, fire station 4k).
- Unity: `SM_SubV2_01/02/03/05/06_*.fbx` re-exported; new `Assets/Models/SubmarineV2/SM_SubV2_FireStation.fbx`; new material `Assets/Models/SubmarineV2/Materials/UP_map_relief.mat` (copy of UP_olive, teal, faint emission; jam materials untouched); the plot glass uses `UP_dome_glass_out` (the jam `UP_glass` washed the relief out). `SubV2_Materials.cs` re-run: 10 FBX, 98 materials, 0 unresolved (every SubV2 FBX .meta gained the new remap). `MAT_Lamp_Warm.mat`, `MAT_Screen_Green.mat` keyword noise from reimport.
- `SubV2_Prefabs.cs`: station colliders only for station roots (direct children of the model), not for their dial/pivot groups (the new nested groups had produced 37 boxes in Kaptan). Prefabs `PF_SubV2_Hull`, `PF_SubV2_Exterior`, `PF_SubV2_Room01…06` rebuilt (colliders: Kaptan 5, Radar 4, Yatakhane 1, Elektrik 3, Torpido 4, Motor 9); scene `SubmarineV2_Test.unity` re-saved by it.
- New archive scripts `scripts/unity/SubV2_FireStations.cs`, `SubV2_NewMats.cs`. New prefab `Assets/Prefabs/SubmarineV2/PF_SubV2_FireStation.prefab` (model, `COL_Extinguisher`, `COL_Wrench`). New child `FireStation` in every room prefab, on the starboard lining, clear of frames and every other part, 0.6 m kept free in front: Kaptan z 15.00, Radar 11.00, Yatakhane 1.90, Elektrik −3.40, Torpido −4.70, Motor −14.45. No ProjectSettings change.
- Docs: `production/submarine-v2/JAM_ISTASYON_ESLEME.md` — new table of the new stations' roots and moving parts for the team.
- Checked: walk check — stern reached, narrowest walkway 1.40 m (z −14.6, battery vs diesel), no tight hatch, wall stations ≥ 1.48 m clear; torpedo room centre lane rack ↔ tray 2.28 m; autopilot front clear of the desk wing. Shots `05_Ekran_Goruntuleri/ns_*.png`.
- Not done yet: diesel block, three hand pumps and the stern drain pump (motor step); the pump work area aft of the diesel measures 1.00 m.
- Status: committed

## 2026-12-08 12:58 (UTC+3) — Mahmut Berk Yaman (Claude Code) — branch v0.34-mby_openToWork — Phase A: motor room (diesel, three hand pumps, stern drain pump)
- **Asked (user):** Phase A — the motor room in the jam look, built for the GDD's *Dizel ısınması* (three hand pumps around the block, rhythm lamp, heat gauge) and *Su alma* (stern drain pump, E held); fix the cramped work area aft of the diesel.
- Helpers: `blender-director`, `hard-surface`, `unity-export`, `unity-editor-mcp` skills; no agent.
- Blender (archive, outside git): `scripts/new_stations.py` gains `build_motor()` (in `build_all_stations()`).
  - `ST17_Diesel` (root moved −0.35 → +0.08 x, −16.40 → −16.30 z): iron skid 0.84 × 2.70 m with bolts, sage crankcase with 6 olive inspection doors and bolts, iron flange, sage cylinder block, brass maker's plate, Russian tape, 6 iron heads (`ST17_Diesel_Head0…5`) with olive rocker covers and nuts, brass injectors and fuel rail, brass petcocks with steam points `ST17_Diesel_Steam0…5` (empties), exhaust stubs and manifold (`ST17_Diesel_Manifold`), exhaust stack up to the crown with 4 canvas lagging sleeves and steel bands (`CAUTION HOT` label), flywheel with a sage guard (aft end). A heat-gauge drum hangs from the crown above the block with three dials (`ST17_Diesel_Heat_Aft/Fore/Port`, each with `_Needle_Pivot`, green/yellow/red bands, `ENGINE TEMP`) and the caged amber rhythm lamp `ST17_Diesel_Rhythm_Lamp_Lens` under it.
  - `ST17_PumpL` (port side, x −0.44), `ST17_PumpAft` (z −17.78) and `ST17_PumpFwd` (z −14.83): iron base with bolts, sage cylinder with iron bands and cap, piston rod `_Rod`, iron fulcrum post with a brass pin, steel lever with a red T grip on `_Lever_Pivot` (X axis, rest −15°), brass coolant line into the block, `COOLANT PUMP 1/2/3` labels, `НАСОС` tapes.
  - New root `ST19_DrainPump` on the stern wall, port (x −1.30): iron wall plate with bolts, sage pump casing and olive cover, red handwheel `ST19_DrainPump_Wheel_Pivot` (spins about local Y) with a crank handle, suction pipe to a floor strainer, outlet pipe up to a brass hull fitting, `FLOW` gauge (`_Needle_Pivot`), green `RUN` lamp, `HOLD TO START`, `BILGE DRAIN PUMP` label, `ОТКАЧКА` tape.
  - `PR06_Shaft` rebuilt as a stern-tube gland on the stern wall (flange, gland, short shaft, coupling, pedestal); the free-standing shaft aft of the diesel is gone.
  - Dressing moved: kettle onto the aftmost rocker cover; oil drum, rag bin and oil can to the port fore corner; old `DEC_M_Lagging*` (with three duplicates, `MAT_Fabric_White`) deleted.
- Unity: `SM_SubV2_06_Motor_Aku.fbx` re-exported (373 objects, Motor ~44k tris); `SubV2_Materials.cs` 10 FBX, 98 materials, 0 unresolved. `SubV2_Prefabs.cs` rebuilt `PF_SubV2_Hull`, `PF_SubV2_Exterior`, `PF_SubV2_Room01…06` (Motor colliders 9 → 10: new `COL_ST19_DrainPump`); `SubV2_JamMove2.cs`, `SubV2_HelmDesk.cs`, `SubV2_FireStations.cs` re-run (same results as before); scene `SubmarineV2_Test.unity` re-saved. `MAT_Lamp_Red.mat` keyword noise from reimport. No ProjectSettings change. Jam scene, jam prefab and `UP_*` materials untouched.
- `SubV2_WalkCheck.cs` (archive): the stern rows z −18.9…−20 (shaft gland, drain pump) are reported as info only; the aft pump's front is measured with the other stations.
- Checked: walk check — stern reached (z −20.2), narrowest walkway 1.40 m (z −16.6, starboard of the diesel), no tight hatch, every station ≥ 1.25 m clear in front (port pump 1.25 m, the tightest). Shots `05_Ekran_Goruntuleri/motor_v2_1.png` (fore, looking aft), `motor_v2_2.png` (stern, looking fore), `motor_v2_3.png` (drain pump).
- Status: committed

## 2026-12-08 13:05 (UTC+3) — Mahmut Berk Yaman (Claude Code) — branch v0.34-mby_openToWork — Phase A closed: docs
- **Asked (user):** finish Phase A, write the mechanics the models were built for into MAIN_GDD, push the branch for the team.
- Helpers: `project-docs-update` rules (followed inline); no agent.
- `MAIN_GDD.md`: *Son güncelleme* 2026-12-08 12:59; Steam scope lines for motor stop, battery, torpedo + radar, radar room, Elektrik, Yatakhane, diesel heating and autopilot ⬜ → 🟡 with a "model ready, mechanic not written" note and where the parts stand; silence rule and drain pump got model notes; Elektrik line records the user decision that the helm wire cabinet sits in the oval helm desk's centre bay; *Değişiklik geçmişi* line added.
- `CURRENT_STATE.md`: new section "SubmarineV2 Phase A finished". `PROGRESS_TREE.md`: rooms 1–6 → 🟨 Faz A with their contents; ship-wide line. `production/submarine-v2/JAM_ISTASYON_ESLEME.md`: diesel, three hand pumps and the drain pump rows (parts the code looks for).
- No Unity asset changed. Status: committed

## 2026-12-08 13:20 (UTC+3) — Mahmut Berk Yaman (Claude Code) — branch v0.34-mby_openToWork — Phase A: pre-push review fixes
- **Asked (user):** Phase A without checkpoints; `advisor` pre-push review found clashes the walk check could not see.
- `SubV2_WalkCheck.cs` (archive): every station's 1.2 m front volume is now also tested with `Physics.OverlapBox` (a cast misses colliders it starts inside); the desk-top noise dial is skipped like the diesel. It found three: oil drum on the fuel panel's front (after the motor dressing move), aim panel above the jam torpedo console, fuel panel collider reaching the bulkhead.
- Blender (archive) `new_stations.py`: `PR06_OilDrum` moved to the port side between the port pump and the fuel panel (z −15.85…−14.85); `ST13_Aim` moved from the port lining (over `Jam_TorpConsole`) to the fore bulkhead's starboard part, aft face (x 0.69–1.31, faces aft); `ST13_Tray` fore end −5.75 → −5.90 so the aim panel's front stays clear; `ST15_FuelLine` pipe rerouted (it ran fore into the bulkhead corner): short brass pipe to a wall fuel filter (olive canister, iron cap and bracket), drop pipe to a deck gland; coolant lines of `ST17_PumpAft`/`ST17_PumpFwd` lengthened to reach the crankcase. `SM_SubV2_05_Torpido.fbx`, `SM_SubV2_06_Motor_Aku.fbx` re-exported; pipeline re-run (0 unresolved; prefabs `PF_SubV2_Hull`, `PF_SubV2_Exterior`, `PF_SubV2_Room01…06` rebuilt, scene `SubmarineV2_Test.unity` re-saved; fire stations unchanged). No ProjectSettings change.
- Talk tubes confirmed in Unity: one `TalkTube` per room prefab, six in all.
- Docs: `MAIN_GDD.md` Elektrik line no longer says the helm wires are there; aim panel place updated. `PROGRESS_TREE.md` station 12 listed under Kaptan.
- Checked: walk check — stern reached (z −20.2), narrowest walkway 1.40 m, no tight hatch, every station ≥ 1.25 m clear with no collider inside its front volume. Shots `05_Ekran_Goruntuleri/motor_v2_4.png` (gauge and rhythm lamp from the fore pump's spot), `motor_v2_5.png` (aim panel), `motor_v2_6.png` (fuel panel and filter).
- Status: committed

## 2026-12-08 16:16 (UTC+3) — Turan Akgün (Claude Code) — branch v0.35-turan_dortOyuncuLobi — 4-player network + main-menu lobby, back arrow
- **Asked (user):** first item of the team list: 4-player network and a lobby on the main menu (names, ping, ready, host starts; late join allowed; mini chat; Soviet-file look matching the main menu). Then: a top-left back arrow on the menu's sub-pages.
- Helpers: `network-programmer` (network core), `ux-designer` + `art-director` (`Docs/MainMenu/LOBBY_SPEC.md`), `ui-programmer` (lobby panel); skills `mirror-netcode`, `steam-integration`, `project-docs-update`.
- Decisions recorded: `PROJECT_CONTEXT.md` (jam frozen, everything on SubmarineV2; lobby rules), `MAIN_GDD.md` (Lobi ve bağlantı 🟡; OYNA opens the lobby; back arrow), memory notes.
- New scripts: `Assets/Scripts/Multiplayer/LobbyMessages.cs` (lobby/chat/spawn messages), `Assets/Scripts/Menu/LobbyPanel.cs` (MÜRETTEBAT page: 4 roster rows with ping bars and HAZIR stamp, VT323 chat typed through `Keyboard.onTextInput`, AYRIL / AYARLAR / DAVET ET / HAZIR or DALIŞ BAŞLAT, 3 s ПОГРУЖЕНИЕ countdown), `Assets/Scripts/Editor/LobbyNetworkSetup.cs` (menu *Under Pressure/Setup/Lobby Network*).
- Changed scripts: `UPNetworkManager.cs` (max 4, autoCreatePlayer off, server roster, ready, ping 1/s, countdown, chat with token bucket 3 burst + 1/s and 30-line history, spawn slots 0–3, late join, menu hosting; `-connect <ip>` dev switch), `SteamLobby.cs` (menu invite joins the lobby), `GameFlow.cs` (GameScene → SubmarineV2_Test, OpenLobbyAsHost/PrepareSession), `MainMenuController.cs` (Lobby screen, dive moved to the countdown end, settings round trip from the lobby, top-left “‹ GERİ” button on Settings/Credits/Lobby, mouse only), `MenuAudio.cs` (cues Radio/Strike/Chat, optional pitch), `MenuBackdrop.cs` (`GlowTo`), `MainMenuSetup.cs` (scene paths, network prefab in the menu, build list).
- New prefab `Assets/Prefabs/Network/UPNetwork.prefab`: UPNetworkManager (maxConnections 4, autoCreatePlayer false, playerPrefab Player.prefab, dontDestroyOnLoad) + KcpTransport.
- `Assets/Scenes/MainMenu.unity`: + `UPNetwork` prefab instance.
- `Assets/Scenes/SubmarineV2_Test.unity`: + `UPNetwork` prefab instance; + `Spawns/Spawn_0…3` (NetworkStartPosition) in the Yatakhane at (−0.5,0,3.8), (0.5,0,3.8), (−0.5,0,5.0), (0.5,0,5.0), capsule check PASS ×4. Unity also reserialized some prefab-instance source lines. No Rigidbody/collider change.
- `ProjectSettings/EditorBuildSettings.asset`: MainMenu, SampleScene (enabled) → MainMenu, SubmarineV2_Test, SampleScene (disabled). No package change. Jam scene not touched. Font SDF atlas changes from Play were reverted.
- Checks: compile clean (dotnet check of all scripts, Weaver OK in Unity). Play test by the user on MainMenu: lobby opens hosted, chat typing with Turkish letters, settings round trip, countdown + cancel — work. **The dive (DALIŞ BAŞLAT → SubmarineV2_Test load) crashed the Editor at 16:20** (native crash in Unity's instance-change filter job used by the GPU Resident Drawer, right after "Unloading 237 Unused Serialized files"; the first dive ever run; Enter Play Mode Options: domain and scene reload off). Under investigation. NOT tested: several instances (`-nosteam` host + `-nosteam -connect 127.0.0.1` clients), late join, host leave, real Steam with 4 accounts; the back arrow itself not yet seen in Play.
- 16:40 follow-up: playing `SubmarineV2_Test` directly does not crash; menu → DALIŞ BAŞLAT crashed again. Fix attempt in `UPNetworkManager.cs`: network scene changes are now a plain `SceneManager.LoadScene` (overridden `ServerChangeScene`, client `SceneMessage` handler replaced), Mirror's `FinishLoadScene` runs a frame after the new scene is active, and the server loads 1.35 s after the countdown ends (after the dive goes black). Compiles; not yet re-tested in Unity.
- Status: uncommitted

## 2026-12-08 17:56 (UTC+3) — Turan Akgün (Claude Code) — branch v0.35-turan_dortOyuncuLobi — lobby operation picker
- **Asked (user):** pick the operation (KAÇIŞ / AV / BUZ ALTI) in the lobby; later ones locked until the earlier is finished; replaying a finished one warns first; polished, in the menu's look. Decisions: host's progress, recorded for everyone who finishes; only the host picks; all three load SubmarineV2_Test for now; Editor menu + dev key to mark finished.
- Helpers: `ux-designer` (LOBBY_SPEC §13 "Operation picker"); skills `mirror-netcode`, `project-docs-update`.
- New: `Assets/Scripts/Menu/Logic/OperationCatalog.cs` (order, names, briefings, unlock rules; pure), `Assets/Scripts/Menu/OperationProgress.cs` (PlayerPrefs `UP.Operations.Completed`), `Assets/Scripts/Menu/LobbyOperationFolder.cs` (the folder UI), `Assets/Scripts/Editor/OperationProgressMenu.cs` (*Under Pressure/Dev/Operasyon İlerlemesi*), `Assets/Tests/EditMode/Menu/OperationCatalogTests.cs`.
- Changed: `LobbyMessages.cs` (LobbyStateMessage + operation, hostCompleted; new OperationCompletedMessage), `UPNetworkManager.cs` (LobbyProtocol 1 → 2; server pick + host progress, `ServerSelectOperation`, `ServerOperationCompleted`, scene from the catalog, F11 dev key in Editor/dev builds), `LobbyPanel.cs` (folder in the focus list as index 5, nav, Q/E · LB/RB, Esc ladder, hints, status), `MainMenuController.cs` (`LobbyConfirm` dialog: 2-line sub, 230 px buttons), `Docs/MainMenu/LOBBY_SPEC.md` §13.
- No scene, prefab or ProjectSettings change.
- Checks: compiles (dotnet check incl. Mirror as a compiled reference). NOT run: the EditMode tests, Play test of the folder, a client's view.
- Fix after the user's first Play test (folder never appeared): a delayed fade-to-0 from `Show` ran after the first state's fade-in; `Show` now waits for the first state and `PlayIn` kills old tweens. The folder is now on the lobby's full-screen root, pinned bottom-right (−80, +88), so wide Game views keep it at the corner.
- Status: uncommitted

### 2026-12-08 19:05 (UTC+3) — Turan (Claude Code) — branch v0.35-turan_dortOyuncuLobi — lobby operation picker becomes a large dossier
- **Asked (user):** the operation screen is too small; make it bigger, a real file with a photo and more explanation.
- Helpers: `ux-designer` (LOBBY_SPEC §14 layout, states, motion) and `writer` (dossier texts, `Docs/MainMenu/OPERATION_DOSSIERS.md`).
- Changed: `Assets/Scripts/Menu/LobbyOperationFolder.cs` drawing rewritten as the 780×900 dossier pinned bottom-right (−80, +96): manila folder + tabs (front tab raised, seam patch), rotated paper sheet with file no., date, secrecy box, name, codename, HEDEF, recon photo print (Bone border, shadow, paperclip, +2.5°) and caption, GÖREV, BİLİNEN TEHDİTLER, Caveat Brush commander note, ВЫПОЛНЕНО stamp; locked = redaction bars, black photo cover + ЗАСЕКРЕЧЕНО, lock reason line; preview tape when look ≠ pick. Motion: lobby-open slide/land/typewriter/photo slap/note write/stamp thump, page swap on look or pick change with the §14.6 interruption rule, reduced-motion crossfades; sounds Page, Type, Stamp, Strike. Pick/look/commit/replay logic unchanged.
- Photo: runtime sepia copy of a key-art crop per operation (Blit → ReadPixels → luminance × #C8B28A, cached, no asset change); falls back to a tinted crop. `MainMenuConfig.operationPhotos[3]` (new field, earlier in this task) overrides with a real photo, centre-cropped.
- Fonts: Caveat Brush gets Barlow Medium as a runtime fallback for missing Turkish letters (font asset fallback list, runtime only). The date and secrecy lines use Barlow because PT Mono has no Turkish letters.
- `OperationCatalog` fields (FileNo, Date, Secrecy, Mission, Goal, Threats, Note, Caption) filled from the writer's texts; `Docs/MainMenu/LOBBY_SPEC.md` §14 added.
- No scene, prefab or ProjectSettings change. The MainMenuConfig asset needs no edit (photos optional).
- Checks: compiles (dotnet check). NOT tested: Play view, 720p legibility, Caveat Brush Turkish glyphs, a client's view, below-16:9 layout (overlaps the crew card by design flag).
- Status: uncommitted
- 19:05 follow-up (same entry, before handover): a page swap already bringing in the same operation is no longer cut when the commit arrives (click-commit, Q/E settle), so the note write and stamp still play; the extra Tab cue on Q/E steps removed (the page swap plays Page); secrecy text 20 → 22 px. Checked the lobby's own parts: all sit at x ≤ 1040, nothing is hidden under the dossier on 16:9. Compiles.

## 2026-12-08 15:55 (UTC+3) — Mahmut Berk Yaman (Claude Code) — branch v0.34-mby_openToWork — Phase A redo 1: helm desk wall to wall, wire cabinet back in Elektrik, Yatakhane re-layout
- **Asked (user, answers to the Phase A questions):** helm desk without the wire cabinet, widened so nobody can walk into the glass dome (room for more buttons later); wire cabinet to Elektrik where the lockers stood (as the Steam deck shows); Yatakhane: manual desk out, another bunk in its place with the manual on a bunk, lockers where the radio table stood, settings wheels to the opposite wall (calendar and notes moved away).
- Helpers: `prop-gameplay-check` skill (its `PlacementAudit` tool does not exist in this project: render-mesh bounds checks and the walk check stand in), `level-rules`, `blender-director`, `hard-surface`, `unity-export`, `unity-editor-mcp`; `advisor`. No agent.
- Blender (archive, outside git):
  - `scripts/helm_desk.py`: one continuous desk sweep ±88° around the helmsman (was ±75° with a flat centre bay for the cabinet); radius 0.85 over ±50° (the bent jam instruments stay on the bed), then growing smoothly so the back edge meets the walls (x ±1.985); three service doors (port, centre, starboard), 4 pilasters, 8 fascia bolt pairs. Old version kept as `helm_desk_v1_cabinet.py.bak`.
  - `scripts/new_stations.py`: `build_radio_shelf()` new root `ST_Y_RadioShelf` (Yatakhane starboard wall z 5.98–6.98, olive top at 0.85 m, iron wall plate, two arms with struts, bolts); `move_yatakhane_wall_papers()` calendar `DEC_DECOR_CALENDAR_3` and roster `DEC_Y_Roster*` from the fore bulkhead to the aft bulkhead's fore face (calendar starboard of the hatch x 0.72–1.02, roster port x −1.10…−0.74); `yatakhane_fan_switch_and_hooks()` `ST09_FanSwitch` root z 6.70 → 5.44 (aft of the frame at 5.9), `DEC_Y_HookRail`, `_Bracket`, `_Plate`, `DEC_Y_Jacket`, `DEC_Y_Towel` deleted (they went into the oxygen station).
  - `scripts/export_rooms.py`: updates the view layer before export (`export_fbx` saved and restored a stale `matrix_world`, which had undone fresh location edits).
- Unity: `SM_SubV2_01_Kaptan.fbx`, `SM_SubV2_03_Yatakhane.fbx` re-exported; pipeline re-run (`SubV2_Materials.cs` 0 unresolved, `SubV2_Prefabs.cs`, `SubV2_JamMove2.cs`, `SubV2_HelmDesk.cs`, `SubV2_FireStations.cs`); prefabs `PF_SubV2_Hull`, `PF_SubV2_Exterior`, `PF_SubV2_Room01…06` rebuilt, scene `SubmarineV2_Test.unity` re-saved. No ProjectSettings change; jam scene, jam prefab, `UP_*` materials untouched.
  - `PF_SubV2_Room01_Kaptan`: `Jam_Helm_Wire_Cabinet`, `Jam_Helm_Wire_Glass_Cover`, `Jam_Wire_Cover_Pivot`, `Jam_Wire_Cover_Closed_Pose`, `Jam_EN_Wire_Cabinet_Junction_Print` removed; `COL_HelmDesk` 5 boxes → 16 boxes along the widened arc (BoxCollider, 1.15 m high, 0.49 m deep).
  - `PF_SubV2_Room04_Elektrik`: the jam wire cabinet group (`Jam_Helm_Wire_Cabinet` with its notes, `Jam_Helm_Wire_Glass_Cover`, `Jam_Wire_Cover_Pivot`, `Jam_Wire_Cover_Closed_Pose`, `Jam_EN_Wire_*` labels) on the starboard wall z −1.92…−0.89, front facing inboard, back plate at x 1.99, new `Jam_Helm_Wire_Cabinet_Plinth` (cube, `UP_iron`, 0.13 m) under it, `COL_Jam_Helm_Wire_Cabinet` BoxCollider; `Jam_Decor_Lockers` + its collider removed.
  - `PF_SubV2_Room03_Yatakhane`: `Jam_Manual_and_Orders_Station` (+ collider) and `Jam_Station_two-way-radio` (+ collider) removed; new `Jam_Decor_BunkBed_2` (starboard z 1.52–3.68, BoxCollider); `Jam_Operating_Manual` (from the jam manual desk) and `Jam_Decor_CrewManual` lie on its lower berth; `Jam_Decor_Lockers` starboard z 3.76–5.14 (BoxCollider); `Jam_TwoWayRadio` on the radio shelf; `Jam_Decor_FirstAid` above the shelf (z 6.45–6.85, 1.30–1.83 m); `Jam_Cabin_Settings` turned 180° onto the fore bulkhead's aft face (x 0.80–1.80, z 7.26–7.37); `FireStation` moved starboard z 1.90 → port z 4.10.
- Archive scripts `SubV2_JamMove2.cs` (Yatakhane, lockers, Elektrik cabinet), `SubV2_HelmDesk.cs` (no cabinet, arc colliders), `SubV2_WalkCheck.cs` (grid to z 24.2 with the dome floor height; counts reachable cells behind the desk).
- Checked: walk check — stern reached, narrowest walkway 1.40 m, no tight hatch, every wall station ≥ 1.25 m clear with nothing in its front volume, **0 reachable cells behind the helm desk / in the dome** (furthest fore point is the helmsman's place inside the desk arc, z 21.1). Shots `05_Ekran_Goruntuleri/a2_kap.png`, `a2_yat.png`, `a2_el.png`.
- Status: committed

## 2026-12-08 16:40 (UTC+3) — Mahmut Berk Yaman (Claude Code) — branch v0.34-mby_openToWork — Phase A redo 2: torpedo room to the Steam deck
- **Asked (user):** the crane stood in the Elektrik room, there was no crane lever, the tube's loading end faced the motor room; the flow is crane takes a torpedo from the rack → lays it on the tray → a valve on the tray rams it into the tube → the tube door is opened/closed; fire from the room's starboard side; a counter-torpedo station with a small radar (incoming torpedoes, held with the mouse).
- Helpers: `level-rules`, `prop-gameplay-check` (render-mesh AABB clash pass in Blender), `blender-director`, `hard-surface`, `unity-export`, `unity-editor-mcp` skills; no agent.
- Blender (archive) `scripts/new_stations.py` new `build_torpedo_room2()` (replaces the old room builder's parts; part names kept):
  - one straight tray/tube line 16° off the ship axis: breech at (1.62, −10.35), `ST13_Tray` (root on the line, rotated 16°) from the breech 3.9 m fore-inboard to x 0.57 z −6.70, `ST13_TubeNest` (barrel through the **starboard** hull, breech ring, hinged breech door `ST13_Tube_Door_Pivot` shown open, plate `TUBE No 1 STBD`, tape), outer muzzle shutter on the starboard outer hull as its own root `EXT13_Tube_Muzzle` (`ST13_Tube_MuzzleDoor_Pivot`);
  - tray: rails, guides, 12 rollers, legs; hydraulic ram along its outboard side (`ST13_Tray_Ram_Cylinder`, mounts), pusher shoe `ST13_Tray_Pusher` with crosshead and rod (moves along the line toward the breech); new **RAM valve** `ST13_Tray_RamValve` at the tray's inboard end: post, block, brass line to the ram, red handwheel `ST13_Tray_RamValve_Wheel_Pivot`, pressure gauge, `RAM VALVE` label, `ТАРАН` tape;
  - rack `ST13_TorpedoRack` on the port wall x −1.98…−1.18, z −10.31…−6.47 (centre −8.45), two torpedoes shortened 5.6 → 3.8 m (Phase A, to fit rack and tray in a 6 m room); chalk `DEC_T_Chalk_ZaRodinu` and stencil `DEC_T_Stencil_Mk48` moved onto them;
  - crane `ST13_Crane` fixed: root back at the origin (it had been built at z ≈ 0, inside Elektrik); athwartship beam at z −8.45 over the rack centre and the tray centre, trolley at rest over the rack, chain, hook, new amber spreader bar with chains and two slings;
  - new **crane control** `ST13_CraneControl` on the port wall (z −6.36…−5.94): two levers `ST13_CraneControl_Trolley_Lever_Pivot` (IN/OUT) and `ST13_CraneControl_Hoist_Lever_Pivot` (UP/DOWN), `CRANE CONTROL`, `КРАН`;
  - new **counter-torpedo scope** `ST20_CounterScope` on the port wall above the jam torpedo joystick console (z −5.30…−4.90, 1.42–1.90 m): tilted round green radar `ST20_CounterScope_Screen` with range rings, bezel, lock/power lamps, `TORPEDO WARNING CT-2`, `ПРОТИВОТОРПЕДА`;
  - the aim panel `ST13_Aim` stays on the fore bulkhead (starboard, faces the tray's inboard end);
  - decor that clashed deleted: `DEC_T_Guitar_*` (5), `DEC_T_Shirt*` (8), `DEC_T_Lantern_*` (4, through the wall), `DEC_T_Sleep*` (3, on the rack); `DEC_T_RedStar` moved from the old tube onto the new barrel's inboard face (`torpedo_red_star_on_tube()`).
- Unity: `SM_SubV2_05_Torpido.fbx` re-exported (311 objects); pipeline re-run (`SubV2_Materials.cs` 0 unresolved, `SubV2_Prefabs.cs` — Torpido station colliders 4 → 6: new `COL_ST13_CraneControl`, `COL_ST20_CounterScope`, `COL_ST13_Tray`/`COL_ST13_TubeNest` re-measured on the new line —, `SubV2_JamMove2.cs`, `SubV2_HelmDesk.cs`, `SubV2_FireStations.cs`); prefabs `PF_SubV2_Hull`, `PF_SubV2_Exterior`, `PF_SubV2_Room01…06` rebuilt, scene `SubmarineV2_Test.unity` re-saved. No ProjectSettings change.
- `SubV2_WalkCheck.cs` (archive): the angled tray/tube line and the wall scope (its user stands at the jam console, measured there) skip the floor-front test.
- Checked: Blender render-mesh clash pass of the torpedo room — no clash between different stations; walk check — stern reached, walkway rack ↔ tray ≥ 1.46 m, narrowest 1.40 m (motor), every wall station ≥ 1.25 m clear, dome closed off. Shots `05_Ekran_Goruntuleri/a3_t1.png` (from the fore hatch), `a3_t2.png` (from the stern: tray, tube, crane), `a3_t3.png` (rack, crane control, counter-torpedo scope over the joystick console).
- Status: committed

## 2026-12-08 16:08 (UTC+3) — Mahmut Berk Yaman (Claude Code) — branch v0.34-mby_openToWork — Phase A redo 3: room lights, light switch, four alarm lamps per room, diesel sirens
- **Asked (user):** a light switch in every room for that room's lights; one main lamp per room plus small lamps only where local light is needed; four red alarm lamps per room (torpedo incoming; the same lamps yellow for water or fire); the oxygen station's siren lamps on the diesel too; the alarm lamps were mounted at a wrong angle.
- Helpers: `prop-gameplay-check` (render-bounds clash test per placed piece), `level-rules`, `blender-director`, `unity-export`, `unity-editor-mcp` skills; no agent.
- MAIN_GDD: new *Oda ışıkları ve alarm lambaları* entry (Steam scope), Son güncelleme, Değişiklik geçmişi line. Open questions written, not settled: what an unlit room does to play; whether yellow tells water from fire.
- Blender (archive, outside git):
  - `scripts/jam_shell.py`: each room shell builds one ceiling fixture `<room>_0` at `MAIN_LAMP_Y` (was several per room).
  - `scripts/new_stations.py`: `one_main_lamp_per_room()` (keeps the nearest fixture, moves it, deletes the rest), `build_lights()` small caged lamps `LMP_01_Kaptan_Helm`, `LMP_05_Torpido_Tube`, `LMP_06_Motor_Aku_Stern` (canopy, rod, holder, `_Globe`, cage), `build_light_switch()` new collection `COL_LightSwitch` (wall box, face, bolts, gate, `LightSwitch_Lever_Pivot`, knob, ON/OFF, amber `LightSwitch_Lamp`, `LIGHTS`, `СВЕТ`, conduit).
  - `scripts/dressing.py`: Radar contact-log clipboard `DEC_R_ContactLog_*` raised 1.50 → 1.78 m (it blocked the Radar fire station).
  - `scripts/export_rooms.py`: `EXPORT_HULL` flag.
- Unity (new FBX `Assets/Models/SubmarineV2/SM_SubV2_LightSwitch.fbx`; all six room FBX and `SM_SubV2_Hull.fbx` re-exported):
  - `SubV2_Prefabs.cs`: main room spot `Light_Lamp*` intensity → 22, range → 9, spot angle 165 / inner 70; new point lights `Light_LampAux_<name>` at every `LMP_*_Globe` (intensity 4, range 4.5, no shadows).
  - new `SubV2_LightSwitches.cs`: new prefab `Assets/Prefabs/SubmarineV2/PF_SubV2_LightSwitch.prefab` (model, `COL_LightSwitch` BoxCollider); child `LightSwitch` in every room prefab on the lining, clear of frames and every part, 0.6 m free in front: Kaptan stbd z 14.55, Radar port 8.40, Yatakhane stbd 5.70, Elektrik port 0.40, Torpido port −11.65, Motor port −14.50.
  - `SubV2_JamMove2.cs`: old one-per-room `Jam_TorpedoAlarm_0n` (under the crown, tilted) removed; new `Jam_TorpedoAlarm_<rr>_AftPort/AftStbd/ForePort/ForeStbd` in each room prefab (24, copies of the jam `TorpedoAlarm_0n` with their `Light`): back plate flat on the bulkhead at x ±1.45, y 2.30, lens into the room; Kaptan's fore pair on the side walls at z 20.15, y 1.90/2.05 (the bow is open to the dome); Torpido aft stbd raised to 2.45 (clear of the tube). New `Jam_DieselSiren_Stbd` / `Jam_DieselSiren_Port` in `PF_SubV2_Room06_Motor_Aku`: copies of the jam oxygen station's `O2_Alarm_L_*` siren unit (parts renamed `Siren_*`), back to back on the diesel heat-gauge box top (y 2.30–2.70), one facing each walkway.
  - `SubV2_FireStations.cs`: ignores the room's `LightSwitch` (placed after it). Radar fire station back (stbd z 11.00; it had found no room since the US sonar move).
  - prefabs `PF_SubV2_Room01…06`, `PF_SubV2_Hull`, `PF_SubV2_Exterior` rebuilt, scene `SubmarineV2_Test.unity` re-saved. No ProjectSettings change; jam scene, jam prefab and `UP_*` materials only read.
- Checked: every alarm lamp placed without touching any other part; walk check — stern reached, narrowest walkway 1.40 m, every wall station ≥ 1.25 m clear, dome closed off. Shots `05_Ekran_Goruntuleri/a4_l_rad.png`, `a4_l_rad2.png` (Radar aft bulkhead, two lamps flat beside the sign), `a4_l_mot.png` (diesel sirens), `a4_l_mot2.png` (stern bulkhead lamps), `a4_l_yat.png`, `a4_l_kap.png`.
- Status: committed

## 2026-12-08 16:14 (UTC+3) — Mahmut Berk Yaman (Claude Code) — branch v0.34-mby_openToWork — Phase A redo 4: talk tubes off the main run, eye-height mouth, no plates
- **Asked (user):** place the talk tubes where they do not block work; mouth at eye height (~1.60 m); the yellow pipe must branch properly from the cream main pipe, not look like an add-on; remove the "BORU 0X" plates.
- Helpers: `prop-gameplay-check` (render-bounds clash + free front + walkway test per candidate spot), `level-rules`, `hard-surface`, `unity-export`, `unity-editor-mcp` skills; no agent.
- Blender (archive) `scripts/talk_tube.py` (old version kept as `talk_tube_v1.py.bak`): pipe axis 0.095 → 0.17 m off the lining (= under the cream run, x ±1.89); mouth centre 1.38 → 1.60 m; mouth box back 0.215 → 0.285 m; new cast tee `TT_TalkTube_Tee` (`UP_cream`, sleeve round the run, down stub, flange) with `TT_TalkTube_TeeBolts` (`UP_steel`, sleeve bands, 6 flange bolts); `TT_TalkTube_TopCap` is now the mustard collar under the flange; one wall clamp at 1.91 m; `TT_TalkTube_Plate`, `TT_TalkTube_Rivets` and the preview text removed. `SM_SubV2_TalkTube.fbx` re-exported.
- Unity:
  - `SubV2_TalkTube.cs` (archive): no `Plate_Number` TextMeshPro; `PF_SubV2_TalkTube.prefab` rebuilt (model, `COL_Mouth` BoxCollider at 1.60 m).
  - `SubV2_TalkTubePlace.cs` (archive) rewritten: per room the first spot near a preferred z where the tee is clear of the run's bolted joints (frames ±0.17) and hangers, the tube touches nothing, a speaker's head/chest place in front (1.2–1.9 m) is free and the walkway past it stays 1.4 m, outside every work station's 1.2 m front volume (decor such as lockers, bunks, radio shelf has none). `TalkTube` child of `PF_SubV2_Room01…06` moved: Kaptan stbd z 16.50 → 16.00, Radar stbd 12.85 → 12.50, Yatakhane stbd 6.22 → 6.15 (over the radio shelf, beside the first-aid box), Elektrik stbd −2.95 → −2.75 (between the fire station and the wire cabinet), Torpido stbd −5.10 → −5.60, Motor port −15.20 → −15.10.
  - No scene or ProjectSettings change.
- Checked: walk check — stern reached, narrowest walkway 1.40 m (a first try put the motor tube beside the diesel and gave 1.10 m: hence the walkway rule), every wall station ≥ 1.25 m clear, dome closed off. Shots `05_Ekran_Goruntuleri/a5_tt_kap.png`, `a5_tt_rad.png`, `a5_tt_yat.png`, `a5_tt_el.png`, `a5_tt_tor.png`, `a5_tt_mot.png`.
- Status: committed

## 2026-12-08 16:38 (UTC+3) — Mahmut Berk Yaman (Claude Code) — branch v0.34-mby_openToWork — Phase A redo 5: 3D sea-floor map, Morse chalk, radio rack, noise-meter labels, props out, clash fixes
- **Asked (user):** a real 3D underwater map with live mines on the map table; the listening desk's radio to sit in its rack; Morse codes written in chalk on the Radar blackboard (chalk not hidden); noise-meter text and tape were floating (ss8); motor props in the jam look or removed; US map poster sticking out behind a board (ss10); Kaptan posters overlapped by ear defenders and each other (ss12); general interpenetration fixes.
- Helpers: `prop-gameplay-check` (render-bounds clash audit of every room prefab), `level-rules`, `hard-surface`, `materials`, `unity-export`, `unity-editor-mcp` skills; no agent.
- Blender (archive, outside git):
  - `scripts/new_stations.py`: `build_map_relief_3d()` — map table relief mesh 52×84 with skirt (top 0.884–0.936 m), painted texture `UP_map_seabed.png`, seven mines `ST02_MapTable_Mine_00..06` (`UP_red`) and the boat token `ST02_MapTable_SubMarker` (`UP_brass`), all children of `ST02_MapTable`; glass top material → `UP_glass`. `fix_noise_meter_labels()` — legend and 0/100 onto the dial face, new `ST18_NoiseMeter_LabelPlate` (`UP_iron`) on the post with the tape on it. `remove_low_props()` — `DEC_M_Drum/RagBin/OilCan/Kettle/Drip/Lantern`, `DEC_T_Shelf/OilCan/Mug/Rag`, `DEC_E_Drum`, `DEC_R_Crate` deleted. `move_radar_port_rack()` — `PR02_RackPort` to (1.62, 13.10), turned −90°, so the jam listening radio sits in it. `fix_cap_parts()` — Kaptan cap band, visor and cockade +0.26 m inboard onto the crown (they were inside the lining). `torpedo_red_star_on_tube()` — red star 0.04 m aft, clear of tube band 1.
- Unity:
  - new texture `Assets/Models/SubmarineV2/Textures/UP_map_seabed.png`; `SubV2_NewMats.cs`: `UP_map_relief` BaseMap + EmissionMap = that texture, base colour white, emission 0.04 (`Materials/UP_map_relief.mat` changed).
  - FBX re-exported: `SM_SubV2_01_Kaptan`, `02_Radar`, `04_Elektrik`, `05_Torpido`, `06_Motor_Aku`.
  - `SubV2_JamMove2.cs` (archive): Morse chalk text copied onto `JM_Rad_Chalkboard` (Radar), turned to face the room, scale 0.9, the crew-invite line taken out and moved to Yatakhane as `Jam_Chalk_Invite` under the crew button (1.44, 0.98, 7.30); flat posters tested as 0.24 m slabs so a poster behind a board is found (US map poster moved, ss10); Kaptan posters and ear defenders re-placed apart (ss12); `Jam_Decor_WallOxygen` keeps the Yatakhane fire-station spot free and hangs above it (bottom 1.60 m).
  - prefabs `PF_SubV2_Room01…06`, `PF_SubV2_Hull`, `PF_SubV2_Exterior` rebuilt, scene `SubmarineV2_Test.unity` re-saved. No ProjectSettings change; jam scene, jam prefab and jam `UP_*` materials only read.
- Clash audit left as is (by design): tea glass in its holder, paper rolls in the basket, manuals on bunk bedding, torpedoes on rack pads, tube through the hull, pump lines into the crankcase, wall hooks/brackets into the lining (mounting). Left for Phase B: the jam wire cabinet's cover hinge dips 0.03 m into its plinth (Elektrik).
- Checked: walk check — stern reached, narrowest walkway 1.40 m, every wall station ≥ 1.2 m clear, dome closed off. Shots `05_Ekran_Goruntuleri/a6_g_pen.png` (Radar rack), `a6_cap.png`, earlier `a6_*` map/chalk shots.
- Status: committed

## 2026-12-08 16:40 (UTC+3) — Mahmut Berk Yaman (Claude Code) — branch v0.34-mby_openToWork — Phase A redo 6: docs for the second pass
- **Asked (user):** redo Phase A from start to end following the answers, then report ready for Phase B.
- Helpers: `project-docs-update` skill; no agent.
- `MAIN_GDD.md`: talk tube (tee off the cream main pipe, mouth at eye height, no number plate); torpedo flow (rack → lever crane → valve tray → angled starboard tube) and counter-torpedo scope; Elektrik (wire cabinet back in Elektrik, reverses the "in the helm desk" line; helm desk wall to wall); Yatakhane (two bunk beds = 4 berths, radio shelf, manual desk removed); Radar/map (3D sea-floor relief, mines, boat token, fixed model for now). Son güncelleme, Değişiklik geçmişi line. No ❓ question closed.
- `CURRENT_STATE.md`: new section *SubmarineV2 Phase A second pass*. `PROGRESS_TREE.md`: room rows 1–6 and the Faz A note. `production/submarine-v2/TASIMA_SAYIMI.md`: manual desk removed, wire cabinet in Elektrik, radio shelf, two bunks, lockers in Yatakhane. `EKIP_YAPILACAKLAR.md` and `JAM_ISTASYON_ESLEME.md`: dated "changed since first push" list with the new part names.
- Blender archive (outside git): `scripts/new_stations.py` `build_all_stations()` now uses `build_torpedo_room2` and runs the second-pass steps after it.
- No Unity asset, scene, prefab or ProjectSettings change in this entry.
- Status: committed

## 2026-12-08 13:52 (UTC+3) — Mahmut Berk Yaman (Claude Code) — branch v0.34-mby_openToWork — Phase A redo 7: red star turn fix, ss11 traced, record corrections
- **Asked (user):** same Phase A redo; interpenetration fixes.
- Helpers: `prop-gameplay-check` (re-ran the clash audit, ray tests on the decal), `project-docs-update` skills; no agent.
- Blender archive `scripts/new_stations.py` `torpedo_red_star_on_tube()`: it added the tube's 16° turn on every run, so the 16:38 move left the star turned 48° and up to 7.5 cm off the barrel. Now it sets the facing absolutely (square to the barrel, face inboard) and sits on the barrel tangent (0.365 → 0.321 m off the axis): centre 2 mm, corners 22–31 mm off the curved barrel, clear of tube band 1. `SM_SubV2_05_Torpido.fbx` re-exported; `PF_SubV2_Room05_Torpido` rebuilt.
- `SubV2_JamMove2.cs` (archive): tried lifting the Elektrik wire cabinet so its cover clears the plinth; the cover is the open floor lid lying in front (hinge edge 0.16 m under the plinth), the lift floated the cabinet 0.13 m: reverted, left for Phase B with a note in the script.
- ss11 (user screenshot, two dark fabric panels next to an alarm lamp): the open linen-covered jam manual on the old Yatakhane manual desk (stbd z 3.2) beside the old `Jam_TorpedoAlarm_03`. The desk was removed in this pass (manual now on a bunk); no cloth piece hangs on any wall now (all `UP_canvas`/`UP_decor_linen` renderers listed).
- Corrections to earlier entries of today (append only, the entries above stay):
  - 16:38 entry: `move_radar_port_rack()` moved `PR02_RackPort` **clear of** the jam listening desk (they intersected); the radio does not sit in it. Fixed in CURRENT_STATE, PROGRESS_TREE, EKIP_YAPILACAKLAR, JAM_ISTASYON_ESLEME.
  - Final wall-piece positions after the last pipeline run (Unity z; fire station / talk tube / light switch): Kaptan stbd 15.00 / stbd 16.00 / stbd 14.55; Radar port 8.30 / stbd 12.45 / stbd 9.00; Yatakhane port 4.10 / stbd 6.10 / stbd 5.70; Elektrik stbd −3.40 / stbd −2.75 / stbd −3.05; Torpido stbd −4.90 / stbd −7.00 / port −11.65; Motor stbd −14.45 / stbd −17.85 / port −14.50. These replace the positions in the 16:08 and 16:14 entries (each later placer re-runs and moves around the pieces placed before it). Written into CURRENT_STATE.
  - `build_all_stations()` (16:39 entry) was only syntax-checked, not run end to end.
- SYSTEM_MAP / project index: no script under `Assets/` added or changed (placement scripts live in the Blender archive): not needed.
- Prefabs `PF_SubV2_Room01…06`, `PF_SubV2_Hull`, `PF_SubV2_Exterior` rebuilt by the pipeline, scene `SubmarineV2_Test.unity` re-saved. No ProjectSettings change.
- Checked: walk check — stern reached, narrowest walkway 1.40 m, every wall station ≥ 1.2 m clear, dome closed off. Clash audit: only the accepted items of the 16:38 entry plus the wire cover; the star's remaining hit is box-against-box with the diagonal barrel (rays: nothing in front of the decal).
- Status: committed

## 2026-12-08 15:08 (UTC+3) — Mahmut Berk Yaman (Claude Code) — branch v0.34-mby_openToWork — FPS fix: sea life searched the whole scene every frame
- **Asked (user):** urgent: SubmarineV2_Test runs at 12.7 FPS in the Editor (Stats: 78.9 ms frame, CPU main thread 89 %), the programmers cannot play-test.
- Helpers: `perf-profile`, `unity-editor-mcp` skills; no agent.
- Measured (Editor Play Mode, Game view at the torpedo room, Unity profiler 60 frames): frame 84 ms; `FishSchool.Update` 36.0 ms, `JellyfishField.Update` 13.0 ms, `FishCruisers.Update` 9.9 ms, `FollowTarget.LateUpdate` 0.5 ms; rendering about 6 ms (SRPBatcher.Flush 2.6, shadows 2.3). Cause: `SeaLifeUtil.FindHull` looks for the scene root `UnderPressure_Submarine`; the new test scene has none (root is `SubmarineV2`), so each of the 90 fish schools, 33 jellyfish fields and 26 cruiser groups ran a whole-scene search (`GameObject.Find`) every frame, before its distance cull (86 of 90 schools are culled anyway). The jam scene has the root and was not affected.
- Code: `Assets/Environment/Scripts/SeaLifeUtil.cs` `FindHull`: a failed search is retried at most once a second. `Assets/Environment/Scripts/FollowTarget.cs`: same retry limit for a missing target. No behaviour change where the submarine exists (jam scene).
- After: frame 19.6–21.3 ms (about 50 FPS, profiler recording); `FishSchool.Update` 0.47 ms. No scene, prefab or ProjectSettings change. Not tested: a player build; the jam scene (code path unchanged there).
- Left (rendering, not urgent now): 14k draw calls / 9.3k shadow casters from ~4,900 separate part renderers and 8 shadowed spot lights; merging each room's still parts per material at export would cut it.
- Status: committed

## 2026-12-08 15:09 (UTC+3) — Mahmut Berk Yaman (Claude Code) — branch v0.34-mby_openToWork — GDD: user answers (English labels, lamp hum, water and doors)
- **Asked (user):** answers to the Phase A questions: 4 players = 4 bunks (the copied bunk is identical, bags too: to be varied); no Turkish text or letters inside the boat, everything English with Russian stickers on top (e.g. the Turkish "dur / yavaşla" words change too); lamps hum slightly and add a little noise, lights off = full silence in the room; water and fire get another warning, later; water fills only one room when its doors are closed; the water-pipe part is for the programmers.
- `MAIN_GDD.md`: *Yazılar İngilizcedir* (old "Turkish helper words are kept" line struck, new decision), *Su alma* (doors closed → one room; door rule left ❓ since hatches are "always open" today), *Oda ışıkları* (lamp hum, lights off = silence; water/fire warning ❓ later), *Ses kaynakları* (lamp hum, number 🧪). Son güncelleme, Değişiklik geçmişi line.
- Not done yet: bunk variety, English-only label pass (separate step).
- Status: committed

## 2026-12-08 20:17 (UTC+3) — Mahmut Berk Yaman (Claude Code) — branch v0.34-mby_openToWork — Yatakhane: second bunk varied
- **Asked (user):** the second bunk (`Jam_Decor_BunkBed_2`) was an exact copy of the first, bags too; vary bag, blanket, pillow, name and small items; 4 players = 4 berths stays; nothing floating or inside anything.
- Helpers: `blender-director`, `prop-gameplay-check` (its `PlacementAudit` does not exist here: render-mesh rays in Blender, render-bounds clash test in Unity and the walk check stand in), `unity-editor-mcp` skills; `advisor`. No agent.
- Blender (archive, outside git): new `scripts/bunk2_kit.py` — collection `COL_Bunk2Kit`, root `Bunk2Kit`, built in boat coordinates where the copy stands (frame x 1.123..1.99, z 1.52..3.68): `DEC_Y_Bunk2_Bedding` (the jam bunk's bedding mesh imported from `CabinDecor/Decor_BunkBed.fbx`, upper berth turned end for end so its pillow is at the fore end, blankets re-assigned: upper `UP_decor_blanket_grey`, lower `UP_decor_blanket_soviet`, top faces rumpled 0–12 mm upward), sea bag `DEC_Y_Bunk2_SeaBag` (+ neck, cord, stencil "D. HAYES", "USN") and folded telnyashka on the upper berth, Walkman and headphones on the lower berth's foot, Soviet cap (`_Cap_Band`, `_Cap_Crown`, ribbons, "ФЛОТ" tally) on the fore inboard post top, footlocker `_Locker` (lid, iron bands, brass hasp, handles, "No 4", tape "МОРОЗОВ А.") and two rubber boots under the lower berth, berth card "BERTH 3-4 / HAYES / RUIZ" in a brass holder and tape "КОЙКА 3-4" on the aft inboard post, photo (copy of the jam photo quad) and tape on the lining. Every piece set by a ray on what is under it (bedding, post top, lining, floor). ~10.4k tris. `export_bunk2_kit()` writes `Assets/Models/SubmarineV2/SM_SubV2_Bunk2Kit.fbx` (+ copy in `04_Unity_Export`). Datablock note: an orphan purge during the reference import dropped five unused library materials (`MAT_Floor_Lino`, `MAT_Floor_Plate`, `MAT_Lamp_Red`, `MAT_Lamp_Warm`, `MAT_Screen_Green`); they were appended back from the saved file (fake user) before the first save.
- Unity:
  - new textures `Assets/Models/SubmarineV2/Textures/UP_decor_blanket_grey.png`, `UP_decor_blanket_soviet.png`, `UP_decor_seabag.png` (recoloured from the jam `T_CabinDecor_Blanket/Duffel.png`; jam files untouched), `UP_decor_telnyashka.png` (stripes).
  - `SubV2_NewMats.cs` (archive): new materials `Assets/Models/SubmarineV2/Materials/UP_decor_blanket_grey.mat`, `UP_decor_blanket_soviet.mat`, `UP_decor_seabag.mat`, `UP_decor_telnyashka.mat` (copies of `CabinDecor/Materials/UP_decor_blanket.mat`, BaseMap = new texture).
  - `SubV2_Materials.cs` (archive): FBX remap also binds `UP_*` from `Assets/Models/CabinDecor/Materials` (read only; the kit's `UP_decor_linen`). Result: 12 FBX, 114 materials, 0 unresolved. Every `SM_SubV2_*.fbx.meta` gained the new remap entries.
  - `SubV2_JamMove2.cs` (archive): `PF_SubV2_Room03_Yatakhane` › `Jam_Decor_BunkBed_2`: children `Decor_BunkBed_Bedding`, `Decor_BunkBed_Duffel`, `Decor_BunkBed_DuffelTrim`, `Decor_BunkBed_Gear` removed (frame kept); new child `Bunk2Kit` (model instance of `SM_SubV2_Bunk2Kit.fbx`, moved with the frame's bounds, model root rotation kept); `COL_Jam_Decor_BunkBed_2` BoxCollider re-measured with the kit; the two jam manuals are laid by a ray on `DEC_Y_Bunk2_Bedding`.
  - Pipeline re-run in order (NewMats, Materials, Prefabs, JamMove2, HelmDesk, FireStations, TalkTubePlace, LightSwitches, WalkCheck): prefabs `PF_SubV2_Hull`, `PF_SubV2_Exterior`, `PF_SubV2_Room01…06` rebuilt, scene `SubmarineV2_Test.unity` re-saved. No ProjectSettings change; jam scene, jam prefab and jam `UP_*` / `UP_decor_*` materials only read.
- Checked: render-bounds test — no kit piece touches the jam manuals or any other room piece; walk check — stern reached, narrowest walkway 1.40 m, every wall station ≥ 1.25 m clear, dome closed off. Shots `05_Ekran_Goruntuleri/b2_both.png`, `b2_side.png`, `b2_upper.png`, `b2_under.png`, `b2_cap.png`. Found while checking: in Editor renders Unity 6's GPU Resident Drawer kept drawing the old bunk parts at the second bunk right after the pipeline; toggling the boat clears it (content correct, written in CURRENT_STATE).
- Status: committed

## 2026-12-08 20:40 (UTC+3) — Mahmut Berk Yaman (Claude Code) — branch v0.34-mby_openToWork — SubmarineV2: no Turkish labels, Russian tape stickers
- **Asked (user):** no Turkish text or Turkish letters inside the boat; every label English (HIZ, DERİNLİK, DUR, YAVAŞ too), with half-peeled Russian paper/tape stickers the crew stuck on top; list every text (TMP, 3D text, text in textures) first, then change; SubmarineV2 copies only (jam scene, jam prefab, jam `UP_*` untouched).
- Helpers: `localize` skill (scan), `unity-editor-mcp`; `advisor`. No agent (the change is placement and texture work done here).
- Inventory (scene `SubmarineV2_Test` + room prefabs): 136 text meshes/TMP rendered on a contact sheet, TMP dump, every textured material opened, Blender archive scripts and jam `Source~` build scripts grepped. Turkish found: helm lever scale meshes (DUR/YAVAŞ/YARIM/TAM, DAL/DÜZ/ÇIK, `Helm_Levers.fbx`), lever name TMPs "SPEED · HIZ" / "TRIM · DERİNLİK", radar keyboard key meshes SİL/GİR, Yatakhane crew plate "EKİP", Elektrik fuse note (Yeşil/Mavi/Turuncu/Mor), wire colour letters K/Y/M/S (LED plates + handwritten notes), two jam pictures (`T_ControlsPoster.png` KONTROLLER…, `T_LidarMap.png` KANYON TARAMASI…). Everything else is English, numbers or Russian (Soviet radios stay Russian). Also found: the copies `Jam_Helm_Levers` and `Jam_Helm_Sonar_Screen` had lost their TextMeshPro (lever LCDs, compass letters rendered nothing).
- New textures (made with PIL from the jam pictures, jam files untouched; scripts archived in `02_Blender_Kaynak/scripts/textures/make_en.py`, `make_tapes.py`): `Assets/Models/SubmarineV2/Textures/UP_poster_controls_en.png` (CONTROLS / INTERACT / ZOOM / CROUCH / SPRINT), `UP_map_canyon_en.png` (CANYON SCAN, SONAR / LIDAR, SECTOR 17, EXIT, HERE, N, ROCK / OPEN WATER / ROUTE, two handwritten notes), `UP_tape_ru_labels.png` (tape atlas: СКОРОСТЬ, ГЛУБИНА, УПРАВЛЕНИЕ, КАРТА, ЭКИПАЖ, СТЕРЕТЬ, ВВОД, ПРЕДОХР.).
- New materials: `Assets/Models/SubmarineV2/Materials/UP_poster_controls_en.mat` (copy of `M_ControlsPoster`), `UP_map_canyon_en.mat` (copy of `M_LidarMap`), `UP_tape_ru_labels.mat` (copy of `UP_decor_seabag`, Cull Off, smoothness 0.15). New mesh asset `Assets/Models/SubmarineV2/SM_SubV2_RuTapes.asset` (8 tape strips, last 20 % lifted 35° = peeled end).
- New pipeline step `SubV2_EnglishText.cs` (archive `scripts/unity/`), run order now Materials → Prefabs → JamMove2 → HelmDesk → FireStations → TalkTubePlace → LightSwitches → **EnglishText** → WalkCheck. SampleScene opened read-only (closed without saving). Prefab changes:
  - `PF_SubV2_Room01_Kaptan` › `Jam_Helm_Levers/Lever_*/Readout_SKOR|DIFF`, `Jam_Helm_Sonar_Screen/…/Compass_Letter_K|D|G|B`: TextMeshPro added back (copied from the jam scene); readouts' rest text "YARIM 3.0" → "HALF 3.0", "DÜZ +0.0M" → "LEVEL +0.0M" (play-time text comes from code). Compass letters stay K/D/G/B (paired with the code's direction words, see below).
  - same prefab › `Lever_SKOR_Scale_0..3_Text`, `Lever_DIFF_Scale_0..2_Text` › MeshRenderer.enabled (true → false); new siblings `EN_Lever_*_Scale_*_Text` (TextMeshPro, PT Mono, STOP/SLOW/HALF/FULL, DIVE/LEVEL/RISE, rotation of the name label).
  - same prefab › `Jam_EN_Lever_SKOR_Name_Text` › TMP text ("SPEED · HIZ" → "SPEED"), `Jam_EN_Lever_DIFF_Name_Text` ("TRIM · DERİNLİK" → "DEPTH"); new `RU_Tape_SKOROST_…`, `RU_Tape_GLUBINA_…` beside them.
  - same prefab › `Jam_Decor_ControlsPoster`, `Jam_Decor_LidarMap` › MeshRenderer materials (`M_ControlsPoster` → `UP_poster_controls_en`, `M_LidarMap` → `UP_map_canyon_en`); new children `RU_Tape_UPRAVLENIE_…`, `RU_Tape_KARTA_…`.
  - `PF_SubV2_Room02_Radar` › `Keyboard_Key_Backspace_Label`, `Keyboard_Key_Enter_Label` › MeshRenderer.enabled (true → false); new `EN_Keyboard_Key_Backspace_Label` "DEL", `EN_Keyboard_Key_Enter_Label` "ENT" under the key pivots (move with the keys).
  - `PF_SubV2_Room03_Yatakhane` › `Jam_Cabin_Settings/Crew_Button/Model/Crew_Button_Label` › TMP text ("EKİP" → "CREW"); new `RU_Tape_EKIPAZH_Model`.
  - `PF_SubV2_Room04_Elektrik` › `Hand_Fuse_Door_Note_Text_Text` › TMP text (Turkish colour words → Green / Blue / Orange / Purple = Z / S / A / F); `Hand_Wire_Note_Red|Green|Blue|Yellow_Letter_Text` › TMP text (K/Y/M/S → R/G/B/Y); `Wire_Note_*_Letter`, `Wire_Led_Letter_*` › MeshRenderer.enabled (true → false); new `EN_Wire_Led_Letter_*` (R/G/B/Y) on the cabinet. No code reads these letters (checked).
  - Original label meshes keep their names; no collider or physics component touched.
- Full pipeline re-run in order: prefabs `PF_SubV2_Hull`, `PF_SubV2_Exterior`, `PF_SubV2_Room01…06` rebuilt, scene `SubmarineV2_Test.unity` re-saved; every `SM_SubV2_*.fbx.meta` gained the remap entries for the new `UP_` materials. No ProjectSettings change. `PT Mono SDF.asset` and `Caveat Brush SDF.asset` (dynamic glyphs added during the run) reverted.
- Checked: the step's own scan — no TMP in any SubV2 prefab with Turkish letters or the Turkish label words; the scene has no text overrides; renders from fresh prefab instances (`05_Ekran_Goruntuleri/en_labels_check.png`, `en_labels_check2.png`: levers, posters, keyboard, wire letters); walk check — stern reached, narrowest walkway 1.40 m, every wall station ≥ 1.25 m clear, dome closed off; `git status`: nothing under SampleScene, `Models/Gemi`, `Models/Helm`, `CabinDecor`, `TwoWayRadio`, `Assets/Scripts`.
- Left Turkish because code writes it (designer does not write gameplay code; row 12 in `production/submarine-v2/EKIP_YAPILACAKLAR.md`): lever LCDs in play (`HelmLeverReadout.cs:51`, `SubmarineDriveSettings.notchNames`), sonar direction words and K/D/G/B letters (`RadioDirection.cs`; the radio direction button meshes and the compass letters change together with it), radio status line (`RadioSonarPresenter.cs:514/572/578`), Morse words (`RadioSonarConfig.cs:15`, user picks the English words), HUD/crosshair texts (UI). Not checked: inside of the jam crew manual pages (UI) and the jam `.blend` text bodies (the rendered meshes were read instead).
- `MAIN_GDD.md`: *Yazılar İngilizcedir* — what was translated and what is left to code; Son güncelleme, Değişiklik geçmişi line. `CURRENT_STATE.md`, `EKIP_YAPILACAKLAR.md` (row 12) updated.
- Status: committed

### 2026-12-08 19:16 (UTC+3) — Turan (Claude Code) — branch v0.35-turan_dortOyuncuLobi — merge origin/v0.34-mby_openToWork (c4282e7) into the lobby branch
- **Asked (user):** merge mby's new pushes on v0.34-mby_openToWork into this branch, then push.
- Lobby work committed first (8747613), then merged mby's 9 commits (Phase A redo: rooms, lights, talk tubes, 3D map, FPS fix in sea life, GDD answers).
- `Assets/Scenes/SubmarineV2_Test.unity`: resolved object by object (`unity-yaml-merge` skill; Unity Smart Merge listed 6 conflicts and then stopped with no fallback tool). mby deleted the six room prefab instances (PF_SubV2_Room01…06) and put in new ones (18 objects removed, 18 added); my side had only Editor drift on the old instances (TMP font size/colour overrides, added-component entries), so those changes were dropped with the deleted objects. Kept from my side: 15 new objects (`UPNetwork` prefab instance, `Spawns` › `Spawn_0…3` with NetworkStartPosition) and the two scene roots. Result: 88 objects, 0 missing local references.
- Docs: WORKLOG and CURRENT_STATE keep both sides' entries (mine, then mby's); MAIN_GDD keeps Son güncelleme 19:05 and every history line in time order. PROGRESS_TREE and EKIP_YAPILACAKLAR merged automatically.
- No Rigidbody/collider/ProjectSettings change from the merge itself.
- NOT checked: the scene opened in the Editor; the four Yatakhane spawn points against mby's new second bunk and lockers (they may now stand inside furniture).
- Status: committed (merge commit), pushed

## 2026-12-08 20:21 (UTC+3) — Turan (Claude Code) — branch v0.36-turan_yakinSesliSohbet — proximity voice chat (EKIP_YAPILACAKLAR #2)
- **Asked (user):** item 2, near voice chat between players. User decisions: Steam voice + fallback without Steam; push to talk (V) or open mic, chosen in settings; mic device: Steam's/the system's under Steam (to be checked in the first Steam test), list on the fallback; no extra muffling between rooms (talk tubes cover rooms); voice level as a code multiplier, not a new mixer group; settings mic row + speaking marker; no lobby voice, no mute; whether the real mic voice counts as noise is left ❓.
- Helpers: `mirror-netcode`, `unity-editor-mcp`, `project-docs-update` skills; `sound-designer` agent (rolloff curve, steel reverb, 110 Hz high-pass), `network-programmer` agent (code review; findings 1-3, 5-8, 9 and the low ones fixed; 4 = mixed Steam/no-Steam now logs a warning only).
- New `Assets/Scripts/Voice/`: VoiceMessages, VoiceRelay (server checks: spawned+ready, codec, size ≤ min(MaxContentSize, batch threshold, 1000), 16 KB/s + 60 packets/s per speaker incl. header; passes on to every other ready player, unreliable), VoiceInput (Steam StartVoiceRecording/GetVoice/DecompressVoice or Unity Microphone at 16 kHz with device-rate resample and 3 s retry; V push to talk with Steam drain, open-mic threshold + 0.35 s release; SetInGameVoiceSpeaking; LocalVoiceLevel/IsTransmitting hook), VoiceCodec (IMA-ADPCM 20 ms frames, chunk framing, level), VoicePlayback (per remote player at CameraPivot: ring + 100 ms jitter buffer, new utterance resets, short bursts flushed, Steam decode ≤ 48 kHz + resample, constant-1 carrier + OnAudioFilterRead, custom rolloff 1.5/18 m, high-pass, steel reverb, rebuild on audio device change, carrier clip destroyed), VoiceChatRuntime (sender every 40 ms, routing, speaking marker HUD), VoiceChatConfig, VoiceChatSettings (PlayerPrefs up.voice.*).
- New `Assets/Scripts/Menu/MicTestMeter.cs`; new asset `Assets/Resources/Audio/UP_VoiceChat.asset` (VoiceChatConfig values; rolloff curve uses the script default).
- Changed: `UPNetworkManager.cs` (VoiceRelay register/unregister on server/client start/stop, forget bucket on disconnect), `PlayerAvatar.cs` (local player makes/destroys VoiceChatRuntime), `AudioLevels.cs` (+ MasterGroup), `MainMenuController.cs` (SES tab: SESLİ SOHBET, MİKROFON MODU, AÇIK MİKROFON EŞİĞİ, MİKROFON, mic test bar).
- No scene, prefab, Rigidbody/collider or ProjectSettings change (all voice parts are added at runtime). The pre-existing Editor changes to TMP font assets and `ProjectSettings/VersionControlSettings.asset` are not part of this work.
- Docs: MAIN_GDD (Yakın ses 🟡 with rules, ❓ noise; Son güncelleme; Değişiklik geçmişi), CURRENT_STATE, SYSTEM_MAP, PROGRESS_TREE (new row, turan), production/submarine-v2/EKIP_YAPILACAKLAR (#2 🟫 Turan), project index rebuilt.
- Checked: dotnet build of Assembly-CSharp (with the new files) 0 errors, no new warnings. Unity MCP was not connected, so no Editor console check or Play Mode. NOT tested: two instances talking (-nosteam), real Steam voice on two PCs (which mic Steam uses), late join while talking, 96 kHz devices.
- Status: uncommitted

## 2026-12-08 20:53 (UTC+3) — Turan (Claude Code) — branch v0.36-turan_yakinSesliSohbet — fix: -connect window stayed on the main menu
- **Found (user test):** a build started with `-nosteam -connect 127.0.0.1` connected to the host but stayed on the main menu (no lobby page, no HAZIR); OYNA then said "already connected". Cause: the menu's Start can run before UPNetworkManager.Start, so `Connecting` was still false when the menu decided between boot and the joining lobby.
- `UPNetworkManager.cs`: + `ConnectArgumentGiven`. `MainMenuController.cs`: a launch with `-connect` (not coming back from a game) opens the lobby in its joining state, like an invite.
- Checked: dotnet build 0 errors. Not yet re-tested in a build. No scene/prefab/ProjectSettings change.
- Status: uncommitted

## 2026-12-08 21:02 (UTC+3) — Turan (Claude Code) — branch v0.36-turan_yakinSesliSohbet — voice too quiet; diagnostics
- **Found (user test, two -nosteam builds):** voice arrives but is far quieter than the other sounds.
- `VoiceInput.cs`: automatic gain on the fallback mic path before encoding (target RMS 0.12, up to ×10, fast down / slow up, not raised below the 0.004 noise floor). Steam voice keeps Steam's own processing.
- `VoicePlayback.cs`: soft limiter (tanh above knee 0.7) after the gain. `VoiceChatConfig` + `UP_VoiceChat.asset`: playbackGain 1.4 → 3, + limiterKnee, agcTargetRms, agcMaxGain, agcNoiseFloor.
- Diagnostics (temporary, rate-limited): `[Voice]` log lines for mic start/rate, voice chat on, playback made, and every 3 s while voice moves (mic chunks, sent/received packets, decoded/played samples, peak).
- Checked: dotnet build 0 errors. Not yet re-tested in a build.
- Status: uncommitted

## 2026-12-08 21:38 (UTC+3) — Turan (Claude Code) — branch v0.36-turan_yakinSesliSohbet — voice levels, lobby voice, in-game Esc settings, DAVET ET fix
- Why: user test over Steam — voice works but is quiet and differs per mic; DAVET ET said "STEAM ARAYÜZÜ AÇILAMADI" when the exe runs without the Steam overlay; user asked for per-player levels in the lobby, lobby voice, and an Esc settings window in the game.
- Code:
  - `Menu/LobbyPanel.cs`: DAVET ET opens the jam's invite terminal (`CrewPanel`, in-game Steam friend list) instead of requiring the overlay; it closes on Dispose and when the dive count starts. Roster rows: a mouse-only voice level line under each other member's name (drag or wheel, 5 % steps, saved by name) and a blinking talk mark / green name while their voice arrives. Push-to-talk is blocked while the chat field is typing.
  - `Menu/MainMenuController.cs`: returns early while `CrewPanel` is open; settings rows now come from the new shared `Menu/SettingsRows.cs` (SES tab at 62 px pitch, nine rows; the "ses vanaları" note line dropped to fit); sets `InGameSettings.Config`.
  - New `Menu/SettingsRows.cs` (row builders shared by the menu and the in-game window), new `Menu/InGameSettings.cs` (Esc popup: dim, dossier card drop-in, staggered rows, tabs, keyboard/pad/mouse, closes on Esc / OYUNA DÖN / click outside; game does not pause; window mode/resolution only in the main menu).
  - `Player/PlayerMotor.cs`: Esc (not at a station, not consumed) opens `InGameSettings`; falls back to freeing the cursor when the menu config is missing (scene started on its own). `Multiplayer/InviteOverlay.cs`: `IsOpen` includes the settings window (blocks movement, look, stations). `Player/PlayerAvatar.cs`: base FOV follows the setting every frame (the window can change it mid-dive).
  - Voice: `VoiceChatSettings` — levels 0..1 with 0.5 = ×1 and 1 = ×3 (`ToGain`), new keys (`incoming`, `outgoing`, `player.<name>`; old `volume` key no longer read), `MicVolume`, per-player volume. `VoiceMessages`: `gain` byte (×50, ≤150) on both messages. `VoiceRelay`: speakers/listeners are lobby members (`IsMember`, set by the network manager) instead of spawned players, so voice works in the lobby; gain checked. `VoicePlayback`: `Flat()` 2D voice for the lobby; per-stream gain. `VoiceChatRuntime`: now one per client connection (`Begin`/`End` from `UPNetworkManager.OnStartClient/OnStopClient`, DontDestroyOnLoad) instead of per local player; flat voices in the lobby, positional in the game; `IsSpeaking(connId)`; HUD only in the game. `VoiceInput.PushToTalkBlocked`.
  - `Multiplayer/UPNetworkManager.cs`: `LobbyProtocol` 2 → 3 (voice message layout changed), `VoiceRelay.IsMember`, runtime Begin/End. `PlayerAvatar` no longer creates the voice runtime.
- Scenes / prefabs / ProjectSettings: none.
- Checked: dotnet build 0 errors. Not tested in a build yet. Not covered: a scene started directly in the Editor has no menu config, so Esc only frees the cursor there.
- Status: uncommitted
- Follow-up (same entry, 21:50): `Menu/GameSettings.cs` SIFIRLA on SES also resets voice chat (levels 0.5, push to talk, threshold 0.18, default mic). `Player/PlayerMotor.cs`: Esc opens the window only with the cursor locked and not during the ending films (`EndingRun.Any`, `OutroDirector.Playing`). `Intro/EndingRun.cs` and `PlayerAvatar.OnStopLocalPlayer` close the window. dotnet build 0 errors. Code review skill not run on this diff yet.

## 2026-12-08 23:25 (UTC+3) — mby (Claude Code) — branch v0.37-merge_mbyOpenToWork+turanYakinSesliSohbet — merge Turan's lobby + voice work; map out of the test scene; SubmarineV2 draw-call cut
- **Merge (commit 26a0778):** new branch `v0.37-merge_mbyOpenToWork+turanYakinSesliSohbet` from mby's `v0.34-mby_openToWork` (5d5cdd4); merged `origin/v0.36-turan_yakinSesliSohbet` (8eb8409, which already contains `v0.35-turan_dortOyuncuLobi` and an earlier merge of v0.34). `SubmarineV2_Test.unity` merged without conflict hunks: Turan's `Network` (UPNetwork prefab instance) and `Spawns` (Spawn_0..3) kept, mby's room instances kept; every local `{fileID}` in the merged scene points at an object that exists (0 dangling). Docs: both sides' entries kept (WORKLOG, CURRENT_STATE), MAIN_GDD history lines in time order, later *Son güncelleme* (21:38) kept. Editor opened after the merge: 0 compile errors. Nothing dropped.
- **Scene `SubmarineV2_Test.unity`:** root prefab instances `Env_UnderwaterWorld` (1851 renderers, 410 lights, 738k tris) and `Env_SeabedAtmosphere` (83 particle systems) removed (user: map out, water only until map design). Kept: `Outside_Water`, `Env_SubExterior`, `Cabin_Look_Volume`, skybox, `Network`, `Spawns`. Nothing in the scene referenced the two removed objects. The prefabs themselves and SampleScene are untouched.
- **New archive pipeline step `SubV2_Perf.cs`** (`.blend` archive `02_Blender_Kaynak/scripts/unity/`, run after EnglishText, before WalkCheck). Prefab changes, all in `Assets/Prefabs/SubmarineV2/`:
  - PF_SubV2_Hull › + `MERGED_PF_SubV2_Hull` (11 renderers) › 413 model part MeshRenderers enabled true → false.
  - PF_SubV2_Room01_Kaptan › + MERGED (45) › 201 parts off; Room02_Radar + 32 / 90 off; Room03_Yatakhane + 42 / 102 off; Room04_Elektrik + 20 / 54 off; Room05_Torpido + 24 / 216 off; Room06_Motor_Aku + 33 / 255 off; PF_SubV2_Exterior + 6 / 22 off; PF_SubV2_FireStation + 14 / 25 off; PF_SubV2_TalkTube + 6 / 9 off; PF_SubV2_LightSwitch none merged.
  - Every prefab: MeshRenderers under 0.2 m (largest side) › shadowCastingMode On → Off (bolts, knobs, labels, cable pieces). Nested prefab instances untouched (handled in their own prefab).
  - New assets `Assets/Models/SubmarineV2/Merged/SM_PF_SubV2_*_Merged.asset` (merged meshes, UInt32 index) and `*_merged_parts.txt` (paths of the switched-off renderers, used by a re-run).
  - Never merged: `*_Pivot` subtrees, mechanic-name parts (Button, Knob, Switch, Handle, Lever, Valve, Wheel, Door, Hatch, Cover, Screen, Display, Lamp, Glow, Light, Lens, Needle, Glass, Water, Mine, Marker, ...), jam station copies (code names), TMP, tapes, colliders. No collider, Rigidbody or physics component changed; originals keep their names and colliders.
- **Measured (SubmarineV2 root in the scene):** enabled draws 3119 → 2063, shadow casters 2977 → 531, tris unchanged (~482k), lights unchanged (40, 7 shadowed). Shared URP asset `PC_RPAsset` not touched (the jam scene uses it).
- **Checked:** WalkCheck unchanged (stern reached, walkway 1.40 m, stations 1.25 m, no tight hatch); captain's room shot from the hatch identical to the 20:42 shot. Not checked: frame time in Play Mode with 4 players; Scene-view FPS on the user's machine.
- ProjectSettings: none. Status: committed with this entry.
