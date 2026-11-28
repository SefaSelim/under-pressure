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
