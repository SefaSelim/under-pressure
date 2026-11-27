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
