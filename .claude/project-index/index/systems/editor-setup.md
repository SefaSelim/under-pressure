# Editor setup tools and builders (`editor-setup`)

Index of commit `cf844af8e3` (2026-11-28).

Solark/* menu items that build or rewire prefabs, scenes and assets (the *Setup classes), island builders (SkullCoveBuilder, WorldHarborSetup, WorldDemoSetup), animation import and tuning windows. They write scenes and prefabs: any change they make is a Scene/Prefab change to log in WORKLOG.md.

Docs: SYSTEM_MAP.md#existing-extension-points (anchor not found)

6 scripts, 0 networked, 1746 lines.

### UnderwaterWindowBuilder — `Assets/Environment/Underwater/Editor/UnderwaterWindowBuilder.cs` (216 l, ~2769 tok, rank 27.8)
(no summary comment; read the file header)
- types: UnderwaterWindowBuilder · ns UnderPressure.EditorTools
- menu: Tools/Under Pressure/Build Underwater Window
- docs: SYSTEM_MAP.md:11 2026-11-27 — Underwater environment | CURRENT_STATE.md:26 2026-11-28 — Underwater view through the forward glass
- worklog: WORKLOG.md:93 2026-11-28 00:46 (UTC+3) — SefaSelim (Claude Code) — branch cabin-lighting — Forward glass without reflection, | WORKLOG.md:130 2026-11-28 01:55 (UTC+3) — SefaSelim (Claude Code) — branch underwater-environment — Darker water in the Game 
- last commit: 2026-11-28

### UnderwaterWorldBuilder — `Assets/Environment/Underwater/Editor/UnderwaterWorldBuilder.cs` (591 l, ~8894 tok, rank 4.2)
(no summary comment; read the file header)
- types: UnderwaterWorldBuilder, Kind (enum), Piece (struct) · ns UnderPressure.EditorTools
- menu: Tools/Under Pressure/Build Underwater World
- docs: SYSTEM_MAP.md:16 2026-11-28 — Underwater surroundings | CURRENT_STATE.md:33 2026-11-28 — Living underwater surroundings (environment only)
- worklog: WORKLOG.md:136 2026-11-28 02:05 (UTC+3) — SefaSelim (Claude Code) — branch underwater-environment — Light pixelation | WORKLOG.md:142 2026-11-28 02:20 (UTC+3) — SefaSelim (Unity Editor, manual) + Claude Code — branch underwater-environment — Pi | WORKLOG.md:171 2026-11-28 03:20 (UTC+3) — SefaSelim (Claude Code) — branch v0.5-merge — Merge multiplayer-fps; versioned bran
- last commit: 2026-11-28

### RadioSonarSetup — `Assets/Scripts/Editor/RadioSonarSetup.cs` (364 l, ~4571 tok, rank 4.2)
Repeatable scene setup for the radio and sonar module (MAIN_GDD › Radyo ve sonar): config asset, the networked station object, the player's interactor, the right dial relabelled 0–200 and the chalk Morse chart on the port wall (Li…
- types: RadioSonarSetup · ns UnderPressure.EditorTools
- menu: Under Pressure/Setup/Radio Sonar Station
- docs: SYSTEM_MAP.md:58 2026-11-28 — Radio, Morse and sonar code module
- worklog: WORKLOG.md:309 2026-11-28 05:38 (UTC+3) — Turan (Claude Code) — branch v0.5-merge — Radio, Morse and sonar code module

### SteamBuildPostprocess — `Assets/Scripts/Editor/SteamBuildPostprocess.cs` (28 l, ~255 tok, rank 4.2)
Writes steam_appid.txt (the app id from SteamSettings, 480 = Spacewar) next to a built Windows exe, so the build starts Steam outside the Steam library.
- types: SteamBuildPostprocess (IPostprocessBuildWithReport) · ns UnderPressure.EditorTools
- docs: SYSTEM_MAP.md:22 2026-11-28 — Multiplayer and player | CURRENT_STATE.md:44 2026-11-28 — Two-player Mirror + Steam base, first-person walking
- worklog: WORKLOG.md:153 2026-11-28 02:37 (UTC+3) — Turan (Claude Code) — branch multiplayer-fps — Mirror + Steam (480) two-player base
- last commit: 2026-11-28

### UnderPressureSetup — `Assets/Scripts/Editor/UnderPressureSetup.cs` (418 l, ~5054 tok, rank 4.2)
Repeatable setup for the two-player FPS base: character import, arms-only mesh, Animator controller, Player prefab, network objects in the cabin scene and Steam settings.
- types: UnderPressureSetup · ns UnderPressure.EditorTools
- menu: Under Pressure/Setup/Run All, Under Pressure/Setup/1 Import Character, Under Pressure/Setup/2 Bake Arms Mesh, Under Pressure/Setup/3 Build Animator Controller, Under Pressure/Setup/4 Build Player Prefab, Under Pressure/Setup/5 Wire Scene
- docs: SYSTEM_MAP.md:22 2026-11-28 — Multiplayer and player | CURRENT_STATE.md:44 2026-11-28 — Two-player Mirror + Steam base, first-person walking
- worklog: WORKLOG.md:153 2026-11-28 02:37 (UTC+3) — Turan (Claude Code) — branch multiplayer-fps — Mirror + Steam (480) two-player base
- last commit: 2026-11-28

### ReadmeEditor — `Assets/TutorialInfo/Editor/ReadmeEditor.cs` (129 l, ~1058 tok, rank 4.2)
(no summary comment; read the file header)
- types: ReadmeEditor (Editor)
- last commit: 2026-11-27
