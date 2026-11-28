# Editor setup tools and builders (`editor-setup`)

Index of commit `8ca947830d` (2026-11-28).

Solark/* menu items that build or rewire prefabs, scenes and assets (the *Setup classes), island builders (SkullCoveBuilder, WorldHarborSetup, WorldDemoSetup), animation import and tuning windows. They write scenes and prefabs: any change they make is a Scene/Prefab change to log in WORKLOG.md.

Docs: SYSTEM_MAP.md#existing-extension-points (anchor not found)

12 scripts, 0 networked, 3265 lines.

### UnderwaterWindowBuilder — `Assets/Environment/Underwater/Editor/UnderwaterWindowBuilder.cs` (216 l, ~2769 tok, rank 11.8)
(no summary comment; read the file header)
- types: UnderwaterWindowBuilder · ns UnderPressure.EditorTools
- menu: Tools/Under Pressure/Build Underwater Window
- docs: SYSTEM_MAP.md:11 2026-11-27 — Underwater environment | CURRENT_STATE.md:26 2026-11-28 — Underwater view through the forward glass
- worklog: WORKLOG.md:93 2026-11-28 00:46 (UTC+3) — SefaSelim (Claude Code) — branch cabin-lighting — Forward glass without reflection, | WORKLOG.md:130 2026-11-28 01:55 (UTC+3) — SefaSelim (Claude Code) — branch underwater-environment — Darker water in the Game 
- last commit: 2026-11-28

### UnderwaterWorldBuilder — `Assets/Environment/Underwater/Editor/UnderwaterWorldBuilder.cs` (591 l, ~8894 tok, rank 1.8)
(no summary comment; read the file header)
- types: UnderwaterWorldBuilder, Kind (enum), Piece (struct) · ns UnderPressure.EditorTools
- menu: Tools/Under Pressure/Build Underwater World
- docs: SYSTEM_MAP.md:16 2026-11-28 — Underwater surroundings | CURRENT_STATE.md:33 2026-11-28 — Living underwater surroundings (environment only)
- worklog: WORKLOG.md:136 2026-11-28 02:05 (UTC+3) — SefaSelim (Claude Code) — branch underwater-environment — Light pixelation | WORKLOG.md:142 2026-11-28 02:20 (UTC+3) — SefaSelim (Unity Editor, manual) + Claude Code — branch underwater-environment — Pi | WORKLOG.md:171 2026-11-28 03:20 (UTC+3) — SefaSelim (Claude Code) — branch v0.5-merge — Merge multiplayer-fps; versioned bran
- last commit: 2026-11-28

### HandwrittenNotesSetup — `Assets/Scripts/Editor/HandwrittenNotesSetup.cs` (148 l, ~1810 tok, rank 11.8)
Rewrites the handwritten notes of the submarine in Caveat Brush, the chalk Morse chart's font (user decision 2026-11-28): the fuse door sticky note, the sonar crew note and the helm wire cabinet's instruction paper.
- types: HandwrittenNotesSetup, Note (struct) · ns UnderPressure.EditorTools
- menu: Under Pressure/Setup/Handwritten Notes (Caveat Brush)
- docs: SYSTEM_MAP.md:58 2026-11-28 — Radio, Morse and sonar code module | SYSTEM_MAP.md:77 2026-11-28 — Fuse panel hookup (for the programmer) | CURRENT_STATE.md:132 2026-11-28 — Handwritten notes in Caveat Brush; darker wire cabinet colours
- worklog: WORKLOG.md:486 2026-11-28 10:02 (UTC+3) — Turan (Claude Code) — branch v0.7-radio-morse — Handwritten notes in Caveat Brush; 
- last commit: 2026-11-28

### IntroSetup — `Assets/Scripts/Editor/IntroSetup.cs` (165 l, ~1785 tok, rank 1.8)
Repeatable setup for the opening intro (MAIN_GDD › Açılış introsu): emblem texture import (the height map becomes a normal map), the medal's two materials, the config asset with its links, and the scene object Intro with IntroDire…
- types: IntroSetup · ns UnderPressure.EditorTools
- menu: Under Pressure/Setup/Intro
- docs: SYSTEM_MAP.md:262 2026-11-28 — Opening intro
- worklog: WORKLOG.md:668 2026-11-28 14:25 (UTC+3) — Turan (Claude Code) — branch v0.12-oxygen-station — Opening intro "PROJECT SILENT"

### OxygenStationSetup — `Assets/Scripts/Editor/OxygenStationSetup.cs` (141 l, ~1661 tok, rank 1.8)
Repeatable scene setup for the oxygen pressure station (MAIN_GDD › Oksijen basınç istasyonu): config asset, the soft steam material, and the networked OxygenPressureStation at the station model. Idempotent;
- types: OxygenStationSetup · ns UnderPressure.EditorTools
- menu: Under Pressure/Setup/Oxygen Pressure Station
- docs: SYSTEM_MAP.md:242 2026-11-28 — Oxygen pressure station (code)
- worklog: WORKLOG.md:641 2026-11-28 13:33 (UTC+3) — Turan (Claude Code) — branch v0.10-helm-wires — Oxygen pressure station works (code
- last commit: 2026-11-28

### PowerFuseSetup — `Assets/Scripts/Editor/PowerFuseSetup.cs` (163 l, ~1847 tok, rank 1.8)
Repeatable scene setup for the power-cut event and the fuse panel (MAIN_GDD › Sigorta kutusu, Zorunlu eventler): config asset, four lit-lamp materials, the networked PowerFuseStation at the panel and the MandatoryEventDirector.
- types: PowerFuseSetup · ns UnderPressure.EditorTools
- menu: Under Pressure/Setup/Power Fuse Station
- docs: SYSTEM_MAP.md:135 2026-11-28 — Power cut, fuse panel and mandatory events
- worklog: WORKLOG.md:395 2026-11-28 07:10 (UTC+3) — Turan (Claude Code) — branch v0.7-radio-morse — Power-cut event, working fuse panel | WORKLOG.md:463 2026-11-28 09:42 (UTC+3) — Turan (Claude Code) — branch v0.7-radio-morse — Radio and sonar die with the power 
- last commit: 2026-11-28

### RadioSonarSetup — `Assets/Scripts/Editor/RadioSonarSetup.cs` (380 l, ~4798 tok, rank 1.8)
Repeatable scene setup for the radio and sonar module (MAIN_GDD › Radyo ve sonar): config asset, the networked station object, the player's interactor, the right dial relabelled 0–200 and the chalk Morse chart on the port wall (Li…
- types: RadioSonarSetup · ns UnderPressure.EditorTools
- menu: Under Pressure/Setup/Radio Sonar Station
- docs: SYSTEM_MAP.md:58 2026-11-28 — Radio, Morse and sonar code module
- worklog: WORKLOG.md:309 2026-11-28 05:38 (UTC+3) — Turan (Claude Code) — branch v0.5-merge — Radio, Morse and sonar code module | WORKLOG.md:454 2026-11-28 09:40 (UTC+3) — Turan (Claude Code) — branch v0.7-radio-morse — Chalk Morse chart and dial labels f
- last commit: 2026-11-28

### SteamBuildPostprocess — `Assets/Scripts/Editor/SteamBuildPostprocess.cs` (28 l, ~255 tok, rank 1.8)
Writes steam_appid.txt (the app id from SteamSettings, 480 = Spacewar) next to a built Windows exe, so the build starts Steam outside the Steam library.
- types: SteamBuildPostprocess (IPostprocessBuildWithReport) · ns UnderPressure.EditorTools
- docs: SYSTEM_MAP.md:22 2026-11-28 — Multiplayer and player | CURRENT_STATE.md:44 2026-11-28 — Two-player Mirror + Steam base, first-person walking
- worklog: WORKLOG.md:153 2026-11-28 02:37 (UTC+3) — Turan (Claude Code) — branch multiplayer-fps — Mirror + Steam (480) two-player base
- last commit: 2026-11-28

### UnderPressureSetup — `Assets/Scripts/Editor/UnderPressureSetup.cs` (418 l, ~5054 tok, rank 1.8)
Repeatable setup for the two-player FPS base: character import, arms-only mesh, Animator controller, Player prefab, network objects in the cabin scene and Steam settings.
- types: UnderPressureSetup · ns UnderPressure.EditorTools
- menu: Under Pressure/Setup/Run All, Under Pressure/Setup/1 Import Character, Under Pressure/Setup/2 Bake Arms Mesh, Under Pressure/Setup/3 Build Animator Controller, Under Pressure/Setup/4 Build Player Prefab, Under Pressure/Setup/5 Wire Scene
- docs: SYSTEM_MAP.md:22 2026-11-28 — Multiplayer and player | CURRENT_STATE.md:44 2026-11-28 — Two-player Mirror + Steam base, first-person walking
- worklog: WORKLOG.md:153 2026-11-28 02:37 (UTC+3) — Turan (Claude Code) — branch multiplayer-fps — Mirror + Steam (480) two-player base
- last commit: 2026-11-28

### WireCabinetIconsSetup — `Assets/Scripts/Editor/WireCabinetIconsSetup.cs` (739 l, ~9326 tok, rank 11.8)
Replaces the helm wire cabinet's geometric shapes (triangle, square, star, pentagon) with four military icons (user decision 2026-11-28): dog tag on a ball chain, medal on a ribbon, star, combat boot.
- types: WireCabinetIconsSetup, Icon (enum), Kind (enum), Op · ns UnderPressure.EditorTools
- menu: Under Pressure/Setup/Wire Cabinet Military Icons
- docs: SYSTEM_MAP.md:58 2026-11-28 — Radio, Morse and sonar code module | CURRENT_STATE.md:138 2026-11-28 — Wire cabinet military icons
- worklog: WORKLOG.md:503 2026-11-28 11:04 (UTC+3) — Turan (Claude Code) — branch v0.9-power-notes — Wire cabinet shapes become military
- last commit: 2026-11-28

### WireCabinetSetup — `Assets/Scripts/Editor/WireCabinetSetup.cs` (147 l, ~1744 tok, rank 1.8)
Repeatable scene setup for the helm wire fault (MAIN_GDD › Dümen elektriği): config asset, the additive spark material and its soft dot texture, and the networked WireCabinetStation at the cabinet, linked to the fuse panel's power…
- types: WireCabinetSetup · ns UnderPressure.EditorTools
- menu: Under Pressure/Setup/Wire Cabinet Station
- docs: SYSTEM_MAP.md:161 2026-11-28 — Helm wire fault (working cable puzzle)
- worklog: WORKLOG.md:519 2026-11-28 12:11 (UTC+3) — Turan (Claude Code) — branch v0.10-helm-wires — Helm wire puzzle mechanic
- last commit: 2026-11-28

### ReadmeEditor — `Assets/TutorialInfo/Editor/ReadmeEditor.cs` (129 l, ~1058 tok, rank 1.8)
(no summary comment; read the file header)
- types: ReadmeEditor (Editor)
- last commit: 2026-11-27
