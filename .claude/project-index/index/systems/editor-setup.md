# Editor setup tools and builders (`editor-setup`)

Index of commit `4e43c3921c` (2026-11-28).

Solark/* menu items that build or rewire prefabs, scenes and assets (the *Setup classes), island builders (SkullCoveBuilder, WorldHarborSetup, WorldDemoSetup), animation import and tuning windows. They write scenes and prefabs: any change they make is a Scene/Prefab change to log in WORKLOG.md.

Docs: SYSTEM_MAP.md#existing-extension-points (anchor not found)

17 scripts, 0 networked, 4696 lines.

### SeabedAtmosphereBuilder — `Assets/Environment/Underwater/Editor/SeabedAtmosphereBuilder.cs` (307 l, ~3788 tok, rank 1.2)
Menu Tools/Under Pressure/Build Seabed Atmosphere: builds the seep, silt and plankton emitters along the canyon map, saves the prefab and places it in the scene.
- types: SeabedAtmosphereBuilder · ns UnderPressure.EditorTools
- menu: Tools/Under Pressure/Build Seabed Atmosphere
- docs: SYSTEM_MAP.md:401 2026-11-28: Seabed atmosphere
- worklog: WORKLOG.md:982 2026-11-28 20:03 (UTC+3) — SefaSelim (Claude Code) — branch v0.16-light-polish — Clearer view ahead; seabed at
- last commit: 2026-11-28

### UnderwaterWindowBuilder — `Assets/Environment/Underwater/Editor/UnderwaterWindowBuilder.cs` (216 l, ~2769 tok, rank 7.7)
(no summary comment; read the file header)
- types: UnderwaterWindowBuilder · ns UnderPressure.EditorTools
- menu: Tools/Under Pressure/Build Underwater Window
- docs: SYSTEM_MAP.md:11 2026-11-27 — Underwater environment | CURRENT_STATE.md:26 2026-11-28 — Underwater view through the forward glass
- worklog: WORKLOG.md:93 2026-11-28 00:46 (UTC+3) — SefaSelim (Claude Code) — branch cabin-lighting — Forward glass without reflection, | WORKLOG.md:130 2026-11-28 01:55 (UTC+3) — SefaSelim (Claude Code) — branch underwater-environment — Darker water in the Game 
- last commit: 2026-11-28

### UnderwaterWorldBuilder.Network — `Assets/Environment/Underwater/Editor/UnderwaterWorldBuilder.Network.cs` (487 l, ~7660 tok, rank 1.2)
The network as map data (also saved as an asset).
- types: UnderwaterWorldBuilder (partial), NetNode (struct), NetEdge (struct) · ns UnderPressure.EditorTools
- docs: SYSTEM_MAP.md:16 2026-11-28 — Underwater surroundings | SYSTEM_MAP.md:124 2026-11-28 — Canyon lane and route | SYSTEM_MAP.md:133 2026-11-28 — Canyon maze and minimap | CURRENT_STATE.md:33 2026-11-28 — Living underwater surroundings (environment only) | CURRENT_STATE.md:150 2026-11-28 — Canyon maze, station, hidden minimap; scraping and side-hit fixes
- worklog: WORKLOG.md:836 2026-11-28 11:32 (UTC+3) — SefaSelim (Claude Code) — branch v0.13-merge — Remove coral and seaweed | WORKLOG.md:982 2026-11-28 20:03 (UTC+3) — SefaSelim (Claude Code) — branch v0.16-light-polish — Clearer view ahead; seabed at | WORKLOG.md:991 2026-11-28 20:11 (UTC+3) — SefaSelim (Claude Code) — branch v0.16-light-polish — White fist icon; sea life tra
- last commit: 2026-11-28

### UnderwaterWorldBuilder — `Assets/Environment/Underwater/Editor/UnderwaterWorldBuilder.cs` (661 l, ~9980 tok, rank 1.2)
Open cone along +Z: apex at the origin, rim of radius 1 at z = 1; uv.y = distance share.
- types: UnderwaterWorldBuilder (partial), Kind (enum), Piece (struct) · ns UnderPressure.EditorTools
- menu: Tools/Under Pressure/Build Underwater World
- docs: SYSTEM_MAP.md:16 2026-11-28 — Underwater surroundings | SYSTEM_MAP.md:124 2026-11-28 — Canyon lane and route | SYSTEM_MAP.md:133 2026-11-28 — Canyon maze and minimap | CURRENT_STATE.md:33 2026-11-28 — Living underwater surroundings (environment only) | CURRENT_STATE.md:86 2026-11-28 — Helm drive, no first-person limbs, marker crosshair, 1.3 km canyon
- worklog: WORKLOG.md:827 2026-11-28 11:23 (UTC+3) — SefaSelim (Claude Code) — branch v0.13-merge — Coral, seaweed, searchlight beams; c | WORKLOG.md:982 2026-11-28 20:03 (UTC+3) — SefaSelim (Claude Code) — branch v0.16-light-polish — Clearer view ahead; seabed at | WORKLOG.md:991 2026-11-28 20:11 (UTC+3) — SefaSelim (Claude Code) — branch v0.16-light-polish — White fist icon; sea life tra
- last commit: 2026-11-28

### HandwrittenNotesSetup — `Assets/Scripts/Editor/HandwrittenNotesSetup.cs` (148 l, ~1810 tok, rank 7.7)
Rewrites the handwritten notes of the submarine in Caveat Brush, the chalk Morse chart's font (user decision 2026-11-28): the fuse door sticky note, the sonar crew note and the helm wire cabinet's instruction paper.
- types: HandwrittenNotesSetup, Note (struct) · ns UnderPressure.EditorTools
- menu: Under Pressure/Setup/Handwritten Notes (Caveat Brush)
- docs: SYSTEM_MAP.md:150 2026-11-28 — Radio, Morse and sonar code module | SYSTEM_MAP.md:169 2026-11-28 — Fuse panel hookup (for the programmer) | CURRENT_STATE.md:233 2026-11-28 — Handwritten notes in Caveat Brush; darker wire cabinet colours
- worklog: WORKLOG.md:630 2026-11-28 10:02 (UTC+3) — Turan (Claude Code) — branch v0.7-radio-morse — Handwritten notes in Caveat Brush;  | WORKLOG.md:1110 2026-11-28 20:05 (UTC+3) — Mahmut Berk Yaman (Claude Code) — branch v0.13-merge — Helm sonar map screen (visua | WORKLOG.md:1235 2026-11-28 23:33 (UTC+3) — Turan (Claude Code) — branch v0.19-sonar-torpedo — Bigger fire button, slower Ameri
- last commit: 2026-11-28

### IntroSetup — `Assets/Scripts/Editor/IntroSetup.cs` (207 l, ~2521 tok, rank 1.2)
Repeatable setup for the opening intro (MAIN_GDD › Açılış introsu): emblem texture import (the height map becomes a normal map), the medal's two materials, the config asset with its links, and the scene object Intro with IntroDire…
- types: IntroSetup · ns UnderPressure.EditorTools
- menu: Under Pressure/Setup/Intro
- docs: SYSTEM_MAP.md:365 2026-11-28 — Opening intro | CURRENT_STATE.md:311 2026-11-28 — Intro agents use the current character | CURRENT_STATE.md:315 2026-11-28 — Intro voice-over and subtitles
- worklog: WORKLOG.md:842 2026-11-28 14:25 (UTC+3) — Turan (Claude Code) — branch v0.14-intro — Opening intro "PROJECT SILENT" | WORKLOG.md:862 2026-11-28 11:54 (UTC+3) — SefaSelim (Claude Code) — branch v0.13-merge — Intro agents use the current charact | WORKLOG.md:886 2026-11-28 12:25 (UTC+3) — SefaSelim (Claude Code) — branch v0.13-merge — Intro voice-over playback and Turkis
- last commit: 2026-11-28

### OxygenStationSetup — `Assets/Scripts/Editor/OxygenStationSetup.cs` (141 l, ~1661 tok, rank 1.2)
Repeatable scene setup for the oxygen pressure station (MAIN_GDD › Oksijen basınç istasyonu): config asset, the soft steam material, and the networked OxygenPressureStation at the station model. Idempotent;
- types: OxygenStationSetup · ns UnderPressure.EditorTools
- menu: Under Pressure/Setup/Oxygen Pressure Station
- docs: SYSTEM_MAP.md:334 2026-11-28 — Oxygen pressure station (code)
- worklog: WORKLOG.md:785 2026-11-28 13:33 (UTC+3) — Turan (Claude Code) — branch v0.10-helm-wires — Oxygen pressure station works (code
- last commit: 2026-11-28

### PeriscopeSetup — `Assets/Scripts/Editor/PeriscopeSetup.cs` (88 l, ~865 tok, rank 1.2)
Repeatable scene setup for the periscope (MAIN_GDD › Periskop): the config asset and the networked PeriscopeStation object at the inner periscope. Idempotent; run from the menu or the Unity CLI. Saves the scene.
- types: PeriscopeSetup · ns UnderPressure.EditorTools
- menu: Under Pressure/Setup/Periscope
- docs: SYSTEM_MAP.md:477 2026-11-28 — Periscope (code)
- worklog: WORKLOG.md:1166 2026-11-28 15:18 (UTC+3) — Turan (Claude Code) — branch v0.15-periscope — Periscope mechanic: one user, 360° v
- last commit: 2026-11-28

### PowerFuseSetup — `Assets/Scripts/Editor/PowerFuseSetup.cs` (163 l, ~1847 tok, rank 1.2)
Repeatable scene setup for the power-cut event and the fuse panel (MAIN_GDD › Sigorta kutusu, Zorunlu eventler): config asset, four lit-lamp materials, the networked PowerFuseStation at the panel and the MandatoryEventDirector.
- types: PowerFuseSetup · ns UnderPressure.EditorTools
- menu: Under Pressure/Setup/Power Fuse Station
- docs: SYSTEM_MAP.md:227 2026-11-28 — Power cut, fuse panel and mandatory events
- worklog: WORKLOG.md:539 2026-11-28 07:10 (UTC+3) — Turan (Claude Code) — branch v0.7-radio-morse — Power-cut event, working fuse panel | WORKLOG.md:607 2026-11-28 09:42 (UTC+3) — Turan (Claude Code) — branch v0.7-radio-morse — Radio and sonar die with the power 
- last commit: 2026-11-28

### RadioSonarSetup — `Assets/Scripts/Editor/RadioSonarSetup.cs` (380 l, ~4798 tok, rank 1.2)
Repeatable scene setup for the radio and sonar module (MAIN_GDD › Radyo ve sonar): config asset, the networked station object, the player's interactor, the right dial relabelled 0–200 and the chalk Morse chart on the port wall (Li…
- types: RadioSonarSetup · ns UnderPressure.EditorTools
- menu: Under Pressure/Setup/Radio Sonar Station
- docs: SYSTEM_MAP.md:150 2026-11-28 — Radio, Morse and sonar code module
- worklog: WORKLOG.md:453 2026-11-28 05:38 (UTC+3) — Turan (Claude Code) — branch v0.5-merge — Radio, Morse and sonar code module | WORKLOG.md:598 2026-11-28 09:40 (UTC+3) — Turan (Claude Code) — branch v0.7-radio-morse — Chalk Morse chart and dial labels f
- last commit: 2026-11-28

### SteamBuildPostprocess — `Assets/Scripts/Editor/SteamBuildPostprocess.cs` (28 l, ~255 tok, rank 1.2)
Writes steam_appid.txt (the app id from SteamSettings, 480 = Spacewar) next to a built Windows exe, so the build starts Steam outside the Steam library.
- types: SteamBuildPostprocess (IPostprocessBuildWithReport) · ns UnderPressure.EditorTools
- docs: SYSTEM_MAP.md:22 2026-11-28 — Multiplayer and player | CURRENT_STATE.md:44 2026-11-28 — Two-player Mirror + Steam base, first-person walking
- worklog: WORKLOG.md:153 2026-11-28 02:37 (UTC+3) — Turan (Claude Code) — branch multiplayer-fps — Mirror + Steam (480) two-player base
- last commit: 2026-11-28

### TorpedoStationSetup — `Assets/Scripts/Editor/TorpedoStationSetup.cs` (195 l, ~2736 tok, rank 1.2)
Repeatable scene setup for the counter-torpedo station (MAIN_GDD › Karşı torpido): the config asset (shader, screen pictures, fonts), the networked TorpedoStation object at the helm's TORPEDA joystick (station, sonar scope present…
- types: TorpedoStationSetup · ns UnderPressure.EditorTools
- menu: Under Pressure/Setup/Torpedo Station
- docs: SYSTEM_MAP.md:496 2026-11-28 — Counter-torpedo (sonar scope + helm joystick)
- worklog: WORKLOG.md:1222 2026-11-28 22:54 (UTC+3) — Turan (Claude Code) — branch v0.19-sonar-torpedo — Counter-torpedo: torpedoes only  | WORKLOG.md:1235 2026-11-28 23:33 (UTC+3) — Turan (Claude Code) — branch v0.19-sonar-torpedo — Bigger fire button, slower Ameri | WORKLOG.md:1250 2026-11-29 00:04 (UTC+3) — Turan (Claude Code) — branch v0.19-sonar-torpedo — Torpedo battle in the sonar's ow

### TutorialSetup — `Assets/Scripts/Editor/TutorialSetup.cs` (181 l, ~2427 tok, rank 1.2)
From an object's position to the middle of what it draws (for roots that sit at the origin).
- types: TutorialSetup · ns UnderPressure.EditorTools
- menu: Under Pressure/Setup/Tutorial
- docs: SYSTEM_MAP.md:381 2026-11-28 — Tutorial | CURRENT_STATE.md:320 2026-11-28 — Start-of-game tutorial (branch v0.15-tutorial)
- worklog: WORKLOG.md:921 2026-11-28 14:03 (UTC+3) — SefaSelim (Claude Code) — branch v0.15-tutorial — Tutorial: radio tuning and Morse  | WORKLOG.md:927 2026-11-28 14:07 (UTC+3) — SefaSelim (Claude Code) — branch v0.15-tutorial — Morse lesson keeps the radio lit  | WORKLOG.md:972 2026-11-28 19:49 (UTC+3) — SefaSelim (Claude Code) — branch v0.16-light-polish — Wire lesson card lit; softer 
- last commit: 2026-11-28

### UnderPressureSetup — `Assets/Scripts/Editor/UnderPressureSetup.cs` (479 l, ~5888 tok, rank 1.5)
Repeatable setup for the two-player FPS base: character import, arms-only mesh, Animator controller, Player prefab, network objects in the cabin scene and Steam settings.
- types: UnderPressureSetup · ns UnderPressure.EditorTools
- menu: Under Pressure/Setup/Run All, Under Pressure/Setup/1 Import Character, Under Pressure/Setup/2 Bake Arms Mesh, Under Pressure/Setup/3 Build Animator Controller, Under Pressure/Setup/4 Build Player Prefab, Under Pressure/Setup/5 Wire Scene
- docs: SYSTEM_MAP.md:22 2026-11-28 — Multiplayer and player | SYSTEM_MAP.md:62 2026-11-28 — View arms and sprint | CURRENT_STATE.md:44 2026-11-28 — Two-player Mirror + Steam base, first-person walking | CURRENT_STATE.md:73 2026-11-28 — Submariner character wired into the Player
- worklog: WORKLOG.md:321 2026-11-28 05:25 (UTC+3) — SefaSelim (Claude Code) — branch v0.7-fp-arms-sprint — Separate first-person arms,  | WORKLOG.md:331 2026-11-28 06:07 (UTC+3) — SefaSelim (Claude Code) — branch v0.8-helm-drive — Helm drive, no first-person limb | WORKLOG.md:342 2026-11-28 06:15 (UTC+3) — SefaSelim (Claude Code) — branch v0.8-helm-drive — Helm wheel: left-click drag, no 
- last commit: 2026-11-28

### WireCabinetIconsSetup — `Assets/Scripts/Editor/WireCabinetIconsSetup.cs` (739 l, ~9326 tok, rank 7.7)
Replaces the helm wire cabinet's geometric shapes (triangle, square, star, pentagon) with four military icons (user decision 2026-11-28): dog tag on a ball chain, medal on a ribbon, star, combat boot.
- types: WireCabinetIconsSetup, Icon (enum), Kind (enum), Op · ns UnderPressure.EditorTools
- menu: Under Pressure/Setup/Wire Cabinet Military Icons
- docs: SYSTEM_MAP.md:150 2026-11-28 — Radio, Morse and sonar code module | CURRENT_STATE.md:239 2026-11-28 — Wire cabinet military icons
- worklog: WORKLOG.md:647 2026-11-28 11:04 (UTC+3) — Turan (Claude Code) — branch v0.9-power-notes — Wire cabinet shapes become military
- last commit: 2026-11-28

### WireCabinetSetup — `Assets/Scripts/Editor/WireCabinetSetup.cs` (147 l, ~1744 tok, rank 1.2)
Repeatable scene setup for the helm wire fault (MAIN_GDD › Dümen elektriği): config asset, the additive spark material and its soft dot texture, and the networked WireCabinetStation at the cabinet, linked to the fuse panel's power…
- types: WireCabinetSetup · ns UnderPressure.EditorTools
- menu: Under Pressure/Setup/Wire Cabinet Station
- docs: SYSTEM_MAP.md:253 2026-11-28 — Helm wire fault (working cable puzzle)
- worklog: WORKLOG.md:663 2026-11-28 12:11 (UTC+3) — Turan (Claude Code) — branch v0.10-helm-wires — Helm wire puzzle mechanic
- last commit: 2026-11-28

### ReadmeEditor — `Assets/TutorialInfo/Editor/ReadmeEditor.cs` (129 l, ~1058 tok, rank 1.2)
(no summary comment; read the file header)
- types: ReadmeEditor (Editor)
- last commit: 2026-11-27
