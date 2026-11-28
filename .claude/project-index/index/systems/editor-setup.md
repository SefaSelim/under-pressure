# Editor setup tools and builders (`editor-setup`)

Index of commit `0b3d2908ef` (2026-11-28).

Solark/* menu items that build or rewire prefabs, scenes and assets (the *Setup classes), island builders (SkullCoveBuilder, WorldHarborSetup, WorldDemoSetup), animation import and tuning windows. They write scenes and prefabs: any change they make is a Scene/Prefab change to log in WORKLOG.md.

Docs: SYSTEM_MAP.md#existing-extension-points (anchor not found)

6 scripts, 0 networked, 1937 lines.

### UnderwaterWindowBuilder — `Assets/Environment/Underwater/Editor/UnderwaterWindowBuilder.cs` (216 l, ~2769 tok, rank 28.6)
(no summary comment; read the file header)
- types: UnderwaterWindowBuilder · ns UnderPressure.EditorTools
- menu: Tools/Under Pressure/Build Underwater Window
- docs: SYSTEM_MAP.md:11 2026-11-27 — Underwater environment | CURRENT_STATE.md:26 2026-11-28 — Underwater view through the forward glass
- worklog: WORKLOG.md:93 2026-11-28 00:46 (UTC+3) — SefaSelim (Claude Code) — branch cabin-lighting — Forward glass without reflection, | WORKLOG.md:130 2026-11-28 01:55 (UTC+3) — SefaSelim (Claude Code) — branch underwater-environment — Darker water in the Game 
- last commit: 2026-11-28

### UnderwaterWorldBuilder.Network — `Assets/Environment/Underwater/Editor/UnderwaterWorldBuilder.Network.cs` (487 l, ~7660 tok, rank 4.3)
The network as map data (also saved as an asset).
- types: UnderwaterWorldBuilder (partial), NetNode (struct), NetEdge (struct) · ns UnderPressure.EditorTools
- docs: SYSTEM_MAP.md:16 2026-11-28 — Underwater surroundings | SYSTEM_MAP.md:124 2026-11-28 — Canyon lane and route | SYSTEM_MAP.md:133 2026-11-28 — Canyon maze and minimap | CURRENT_STATE.md:33 2026-11-28 — Living underwater surroundings (environment only) | CURRENT_STATE.md:150 2026-11-28 — Canyon maze, station, hidden minimap; scraping and side-hit fixes
- worklog: WORKLOG.md:409 2026-11-28 08:31 (UTC+3) — SefaSelim (Claude Code) — branch v0.8-helm-drive — Canyon bounds, hull never inside | WORKLOG.md:418 2026-11-28 10:11 (UTC+3) — SefaSelim (Claude Code) — branch v0.8-helm-drive — Canyon maze with station and hid | WORKLOG.md:436 2026-11-28 10:29 (UTC+3) — SefaSelim (Claude Code) — branch v0.8-helm-drive — Soft distant rocks, wider passag
- last commit: 2026-11-28

### UnderwaterWorldBuilder — `Assets/Environment/Underwater/Editor/UnderwaterWorldBuilder.cs` (598 l, ~9040 tok, rank 4.3)
(no summary comment; read the file header)
- types: UnderwaterWorldBuilder (partial), Kind (enum), Piece (struct) · ns UnderPressure.EditorTools
- menu: Tools/Under Pressure/Build Underwater World
- docs: SYSTEM_MAP.md:16 2026-11-28 — Underwater surroundings | SYSTEM_MAP.md:124 2026-11-28 — Canyon lane and route | SYSTEM_MAP.md:133 2026-11-28 — Canyon maze and minimap | CURRENT_STATE.md:33 2026-11-28 — Living underwater surroundings (environment only) | CURRENT_STATE.md:86 2026-11-28 — Helm drive, no first-person limbs, marker crosshair, 1.3 km canyon
- worklog: WORKLOG.md:409 2026-11-28 08:31 (UTC+3) — SefaSelim (Claude Code) — branch v0.8-helm-drive — Canyon bounds, hull never inside | WORKLOG.md:418 2026-11-28 10:11 (UTC+3) — SefaSelim (Claude Code) — branch v0.8-helm-drive — Canyon maze with station and hid | WORKLOG.md:436 2026-11-28 10:29 (UTC+3) — SefaSelim (Claude Code) — branch v0.8-helm-drive — Soft distant rocks, wider passag
- last commit: 2026-11-28

### SteamBuildPostprocess — `Assets/Scripts/Editor/SteamBuildPostprocess.cs` (28 l, ~255 tok, rank 4.3)
Writes steam_appid.txt (the app id from SteamSettings, 480 = Spacewar) next to a built Windows exe, so the build starts Steam outside the Steam library.
- types: SteamBuildPostprocess (IPostprocessBuildWithReport) · ns UnderPressure.EditorTools
- docs: SYSTEM_MAP.md:22 2026-11-28 — Multiplayer and player | CURRENT_STATE.md:44 2026-11-28 — Two-player Mirror + Steam base, first-person walking
- worklog: WORKLOG.md:153 2026-11-28 02:37 (UTC+3) — Turan (Claude Code) — branch multiplayer-fps — Mirror + Steam (480) two-player base
- last commit: 2026-11-28

### UnderPressureSetup — `Assets/Scripts/Editor/UnderPressureSetup.cs` (479 l, ~5888 tok, rank 5.5)
Repeatable setup for the two-player FPS base: character import, arms-only mesh, Animator controller, Player prefab, network objects in the cabin scene and Steam settings.
- types: UnderPressureSetup · ns UnderPressure.EditorTools
- menu: Under Pressure/Setup/Run All, Under Pressure/Setup/1 Import Character, Under Pressure/Setup/2 Bake Arms Mesh, Under Pressure/Setup/3 Build Animator Controller, Under Pressure/Setup/4 Build Player Prefab, Under Pressure/Setup/5 Wire Scene
- docs: SYSTEM_MAP.md:22 2026-11-28 — Multiplayer and player | SYSTEM_MAP.md:62 2026-11-28 — View arms and sprint | CURRENT_STATE.md:44 2026-11-28 — Two-player Mirror + Steam base, first-person walking | CURRENT_STATE.md:73 2026-11-28 — Submariner character wired into the Player
- worklog: WORKLOG.md:321 2026-11-28 05:25 (UTC+3) — SefaSelim (Claude Code) — branch v0.7-fp-arms-sprint — Separate first-person arms,  | WORKLOG.md:331 2026-11-28 06:07 (UTC+3) — SefaSelim (Claude Code) — branch v0.8-helm-drive — Helm drive, no first-person limb | WORKLOG.md:342 2026-11-28 06:15 (UTC+3) — SefaSelim (Claude Code) — branch v0.8-helm-drive — Helm wheel: left-click drag, no 
- last commit: 2026-11-28

### ReadmeEditor — `Assets/TutorialInfo/Editor/ReadmeEditor.cs` (129 l, ~1058 tok, rank 4.3)
(no summary comment; read the file header)
- types: ReadmeEditor (Editor)
- last commit: 2026-11-27
