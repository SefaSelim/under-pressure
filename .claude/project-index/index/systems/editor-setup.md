# Editor setup tools and builders (`editor-setup`)

Index of commit `cd8a4ef473` (2026-12-15).

Solark/* menu items that build or rewire prefabs, scenes and assets (the *Setup classes), island builders (SkullCoveBuilder, WorldHarborSetup, WorldDemoSetup), animation import and tuning windows. They write scenes and prefabs: any change they make is a Scene/Prefab change to log in WORKLOG.md.

Docs: SYSTEM_MAP.md#existing-extension-points (anchor not found)

34 scripts, 0 networked, 8345 lines.

### SeabedAtmosphereBuilder — `Assets/Environment/Underwater/Editor/SeabedAtmosphereBuilder.cs` (307 l, ~3788 tok, rank 0.6)
Menu Tools/Under Pressure/Build Seabed Atmosphere: builds the seep, silt and plankton emitters along the canyon map, saves the prefab and places it in the scene.
- types: SeabedAtmosphereBuilder · ns UnderPressure.EditorTools
- menu: Tools/Under Pressure/Build Seabed Atmosphere
- docs: SYSTEM_MAP.md:401 2026-11-28: Seabed atmosphere
- worklog: WORKLOG.md:982 2026-11-28 20:03 (UTC+3) — SefaSelim (Claude Code) — branch v0.16-light-polish — Clearer view ahead; seabed at
- last commit: 2026-11-28

### UnderwaterWindowBuilder — `Assets/Environment/Underwater/Editor/UnderwaterWindowBuilder.cs` (216 l, ~2769 tok, rank 4.0)
(no summary comment; read the file header)
- types: UnderwaterWindowBuilder · ns UnderPressure.EditorTools
- menu: Tools/Under Pressure/Build Underwater Window
- docs: SYSTEM_MAP.md:11 2026-11-27 — Underwater environment | CURRENT_STATE.md:26 2026-11-28 — Underwater view through the forward glass
- worklog: WORKLOG.md:93 2026-11-28 00:46 (UTC+3) — SefaSelim (Claude Code) — branch cabin-lighting — Forward glass without reflection, | WORKLOG.md:130 2026-11-28 01:55 (UTC+3) — SefaSelim (Claude Code) — branch underwater-environment — Darker water in the Game 
- last commit: 2026-11-28

### UnderwaterWorldBuilder.Features — `Assets/Environment/Underwater/Editor/UnderwaterWorldBuilder.Features.cs` (95 l, ~1323 tok, rank 0.6)
Resolves the feature spots on the built passages (call after the map data is built).
- types: UnderwaterWorldBuilder (partial), FeatureSpot (struct), PlacedFeature (struct) · ns UnderPressure.EditorTools
- docs: SYSTEM_MAP.md:16 2026-11-28 — Underwater surroundings | SYSTEM_MAP.md:133 2026-11-28 — Canyon maze and minimap | SYSTEM_MAP.md:546 Ocean map rebuild (2026-11-28, branch v0.19-ocean-map) | CURRENT_STATE.md:33 2026-11-28 — Living underwater surroundings (environment only) | CURRENT_STATE.md:86 2026-11-28 — Helm drive, no first-person limbs, marker crosshair, 1.3 km canyon
- worklog: WORKLOG.md:991 2026-11-28 20:11 (UTC+3) — SefaSelim (Claude Code) — branch v0.16-light-polish — White fist icon; sea life tra | WORKLOG.md:1330 2026-11-28 22:20 (UTC+3) — Mahmut Berk Yaman (Claude Code) — branch v0.19-ocean-map — New ocean map, compass l | WORKLOG.md:1347 2026-11-29 00:04 (UTC+3) — Mahmut Berk Yaman (Claude Code) — branch v0.19-ocean-map — Surfacing, detection hei
- last commit: 2026-11-29

### UnderwaterWorldBuilder.Flora — `Assets/Environment/Underwater/Editor/UnderwaterWorldBuilder.Flora.cs` (446 l, ~6799 tok, rank 0.8)
One flat-shaded triangle (own vertices, facet normal).
- types: UnderwaterWorldBuilder (partial), MeshBits · ns UnderPressure.EditorTools
- docs: SYSTEM_MAP.md:16 2026-11-28 — Underwater surroundings | SYSTEM_MAP.md:133 2026-11-28 — Canyon maze and minimap | SYSTEM_MAP.md:546 Ocean map rebuild (2026-11-28, branch v0.19-ocean-map) | CURRENT_STATE.md:33 2026-11-28 — Living underwater surroundings (environment only) | CURRENT_STATE.md:86 2026-11-28 — Helm drive, no first-person limbs, marker crosshair, 1.3 km canyon
- worklog: WORKLOG.md:991 2026-11-28 20:11 (UTC+3) — SefaSelim (Claude Code) — branch v0.16-light-polish — White fist icon; sea life tra | WORKLOG.md:1330 2026-11-28 22:20 (UTC+3) — Mahmut Berk Yaman (Claude Code) — branch v0.19-ocean-map — New ocean map, compass l | WORKLOG.md:1347 2026-11-29 00:04 (UTC+3) — Mahmut Berk Yaman (Claude Code) — branch v0.19-ocean-map — Surfacing, detection hei
- last commit: 2026-11-29

### UnderwaterWorldBuilder.Network — `Assets/Environment/Underwater/Editor/UnderwaterWorldBuilder.Network.cs` (643 l, ~10385 tok, rank 0.6)
Radius of the open ocean at the exit (the submarine is kept inside it, beyond what the fog shows).
- types: UnderwaterWorldBuilder (partial), NetNode (struct), NetEdge (struct) · ns UnderPressure.EditorTools
- authority: presentation
- docs: SYSTEM_MAP.md:16 2026-11-28 — Underwater surroundings | SYSTEM_MAP.md:133 2026-11-28 — Canyon maze and minimap | SYSTEM_MAP.md:546 Ocean map rebuild (2026-11-28, branch v0.19-ocean-map) | CURRENT_STATE.md:33 2026-11-28 — Living underwater surroundings (environment only) | CURRENT_STATE.md:498 2026-11-28 — New ocean map, compass lamps, sea floor life (branch v0.19-ocean-map, uncommi
- worklog: WORKLOG.md:991 2026-11-28 20:11 (UTC+3) — SefaSelim (Claude Code) — branch v0.16-light-polish — White fist icon; sea life tra | WORKLOG.md:1330 2026-11-28 22:20 (UTC+3) — Mahmut Berk Yaman (Claude Code) — branch v0.19-ocean-map — New ocean map, compass l | WORKLOG.md:1347 2026-11-29 00:04 (UTC+3) — Mahmut Berk Yaman (Claude Code) — branch v0.19-ocean-map — Surfacing, detection hei
- last commit: 2026-11-29

### UnderwaterWorldBuilder.Vines — `Assets/Environment/Underwater/Editor/UnderwaterWorldBuilder.Vines.cs` (160 l, ~2186 tok, rank 0.6)
A small faceted berry (octahedron), fully glowing (alpha 1).
- types: UnderwaterWorldBuilder (partial) · ns UnderPressure.EditorTools
- authority: presentation
- docs: SYSTEM_MAP.md:16 2026-11-28 — Underwater surroundings | SYSTEM_MAP.md:133 2026-11-28 — Canyon maze and minimap | SYSTEM_MAP.md:546 Ocean map rebuild (2026-11-28, branch v0.19-ocean-map) | CURRENT_STATE.md:33 2026-11-28 — Living underwater surroundings (environment only) | CURRENT_STATE.md:86 2026-11-28 — Helm drive, no first-person limbs, marker crosshair, 1.3 km canyon
- worklog: WORKLOG.md:991 2026-11-28 20:11 (UTC+3) — SefaSelim (Claude Code) — branch v0.16-light-polish — White fist icon; sea life tra | WORKLOG.md:1330 2026-11-28 22:20 (UTC+3) — Mahmut Berk Yaman (Claude Code) — branch v0.19-ocean-map — New ocean map, compass l | WORKLOG.md:1347 2026-11-29 00:04 (UTC+3) — Mahmut Berk Yaman (Claude Code) — branch v0.19-ocean-map — Surfacing, detection hei
- last commit: 2026-11-29

### UnderwaterWorldBuilder — `Assets/Environment/Underwater/Editor/UnderwaterWorldBuilder.cs` (756 l, ~11703 tok, rank 0.6)
Water ambient strength of rock, sand and plants (was 2).
- types: UnderwaterWorldBuilder (partial), Kind (enum), Piece (struct), PackedVertex (struct) · ns UnderPressure.EditorTools
- menu: Tools/Under Pressure/Build Underwater World
- docs: SYSTEM_MAP.md:16 2026-11-28 — Underwater surroundings | SYSTEM_MAP.md:124 2026-11-28 — Canyon lane and route | SYSTEM_MAP.md:133 2026-11-28 — Canyon maze and minimap | CURRENT_STATE.md:33 2026-11-28 — Living underwater surroundings (environment only) | CURRENT_STATE.md:86 2026-11-28 — Helm drive, no first-person limbs, marker crosshair, 1.3 km canyon
- worklog: WORKLOG.md:991 2026-11-28 20:11 (UTC+3) — SefaSelim (Claude Code) — branch v0.16-light-polish — White fist icon; sea life tra | WORKLOG.md:1330 2026-11-28 22:20 (UTC+3) — Mahmut Berk Yaman (Claude Code) — branch v0.19-ocean-map — New ocean map, compass l | WORKLOG.md:1347 2026-11-29 00:04 (UTC+3) — Mahmut Berk Yaman (Claude Code) — branch v0.19-ocean-map — Surfacing, detection hei
- last commit: 2026-11-29

### CabinSettingsSetup — `Assets/Scripts/Editor/CabinSettingsSetup.cs` (146 l, ~1922 tok, rank 0.6)
Menu Under Pressure/Setup/Cabin Settings Wheels (MAIN_GDD: Ayarlar): builds scene root Cabin_Settings with the exit handwheel (turns the aft hatch's own wheel) and three smaller copies of that wheel around it on the hatch door, fo…
- types: CabinSettingsSetup · ns UnderPressure.EditorTools
- menu: Under Pressure/Setup/Cabin Settings Wheels
- docs: SYSTEM_MAP.md:515 2026-11-29 — Cabin settings (exit and volume wheels)
- worklog: WORKLOG.md:1260 2026-11-29 00:12 (UTC+3) — SefaSelim (Claude Code) — branch v0.18-merge — Exit handwheel, three volume handwhe | WORKLOG.md:1367 2026-11-29 01:44 (UTC+3) — SefaSelim (Claude Code) — branch v0.21-merge — Merge v0.19 + v0.20; wheels around t
- last commit: 2026-11-29

### CabinSoundSetup — `Assets/Scripts/Editor/CabinSoundSetup.cs` (229 l, ~3252 tok, rank 0.6)
Menu Under Pressure/Setup/Cabin Sound (MAIN_GDD › Ses ve ortam): sets the import settings of the recorded PS1 pack in Assets/Audio/PS1 (3D one-shots forced to mono, long beds streamed, 22 kHz kept) and writes Assets/Resources/Audi…
- types: CabinSoundSetup · ns UnderPressure.EditorTools
- menu: Under Pressure/Setup/Cabin Sound
- docs: SYSTEM_MAP.md:605 2026-11-29 — Recorded cabin sound (PS1 pack)
- worklog: WORKLOG.md:1488 2026-11-29 03:33 (UTC+3) — Turan (Claude Code) — branch v0.21-merge — Pack levelled and remixed, fuse door cre | WORKLOG.md:1510 2026-11-29 03:47 (UTC+3) — Turan (Claude Code) — branch v0.21-merge — Footsteps +20 % | WORKLOG.md:1516 2026-11-29 04:09 (UTC+3) — SefaSelim (Claude Code) — branch v0.22-autopilot-wheel — Merge v0.23-ps1-sound
- last commit: 2026-11-29

### CaptainRoomSetup — `Assets/Scripts/Editor/CaptainRoomSetup.cs` (302 l, ~3380 tok, rank 0.6)
Repeatable setup of the captain's room mechanics in SubmarineV2_Test (MAIN_GDD › Kaptan odası). Everything goes into objects of its own in the scene; the room prefabs and the models are only read.
- types: CaptainRoomSetup · ns UnderPressure.EditorTools
- menu: Under Pressure/Setup/Captain Room (SubmarineV2)
- docs: SYSTEM_MAP.md:779 2026-12-13 — Captain's room of the new boat (helm)
- worklog: WORKLOG.md:2723 2026-12-08 19:16 (UTC+3) — Turan (Claude Code) — branch v0.35-turan_dortOyuncuLobi — merge origin/v0.34-mby_op
- last commit: 2026-12-14

### CrewButtonsSetup — `Assets/Scripts/Editor/CrewButtonsSetup.cs` (193 l, ~2660 tok, rank 0.6)
Under Pressure/Setup/Crew Buttons (MAIN_GDD › Oyuncular ve bağlantı, user 2026-11-29): one push button on the aft door's lower panel, under the volume wheels, built from the torpedo fire button's own pieces (iron base, dark bezel,…
- types: CrewButtonsSetup · ns UnderPressure.EditorTools
- menu: Under Pressure/Setup/Crew Buttons
- docs: SYSTEM_MAP.md:605 2026-11-29 — Recorded cabin sound (PS1 pack)
- worklog: WORKLOG.md:1608 2026-11-29 09:01 (UTC+3) — SefaSelim (Claude Code) — branch v0.25-main-menu — Dimmer full-power cabin light; i | WORKLOG.md:1627 2026-11-29 09:16 (UTC+3) — SefaSelim (Claude Code) — branch v0.25-main-menu — One crew button, built like the 
- last commit: 2026-11-29

### CrewLockersSetup — `Assets/Scripts/Editor/CrewLockersSetup.cs` (60 l, ~641 tok, rank 0.6)
Under Pressure › Setup › Crew Lockers: puts the networked "CrewLockers" object into the new boat's test scene and checks that the berthing room's four door pivots are found (MAIN_GDD › Dolaplar). Safe to run again.
- types: CrewLockersSetup · ns UnderPressure.EditorTools
- menu: Under Pressure/Setup/Crew Lockers
- docs: SYSTEM_MAP.md:806 2026-12-15 — Crew lockers (Yatakhane)
- worklog: WORKLOG.md:2723 2026-12-08 19:16 (UTC+3) — Turan (Claude Code) — branch v0.35-turan_dortOyuncuLobi — merge origin/v0.34-mby_op
- last commit: 2026-12-15

### EnglishLabelsSetup — `Assets/Scripts/Editor/EnglishLabelsSetup.cs` (142 l, ~1804 tok, rank 4.0)
Under Pressure/Setup/English Labels (user, 2026-11-29: the boat is American, so its own panels read English; the two Soviet radios on the desk keep their Russian).
- types: EnglishLabelsSetup · ns UnderPressure.EditorTools
- menu: Under Pressure/Setup/English Labels
- worklog: WORKLOG.md:1882 2026-11-29 09:55 (UTC+3) — SefaSelim (Claude Code) — branch v0.28-merge — The American boat's own labels in En
- last commit: 2026-11-29

### FireExtinguisherSetup — `Assets/Scripts/Editor/FireExtinguisherSetup.cs` (414 l, ~5006 tok, rank 0.6)
Repeatable setup of the fire extinguishers (MAIN_GDD › Yangın söndürme) in SubmarineV2_Test: takes the bottle out of the station's merged mesh so it can be carried, makes the foam materials and the config, and puts the one network…
- types: FireExtinguisherSetup · ns UnderPressure.EditorTools
- menu: Under Pressure/Setup/Fire Extinguishers
- docs: SYSTEM_MAP.md:760 2026-12-13 — Fire extinguisher
- worklog: WORKLOG.md:2723 2026-12-08 19:16 (UTC+3) — Turan (Claude Code) — branch v0.35-turan_dortOyuncuLobi — merge origin/v0.34-mby_op
- last commit: 2026-12-13

### FoamSurfaceBake — `Assets/Scripts/Editor/FoamSurfaceBake.cs` (207 l, ~2382 tok, rank 0.6)
Copies the visible boat into plain meshes for FoamSurface: one per room, positions only. Runs by itself, before every build and at the first Play after the boat has changed, so nobody has to bake anything after editing a room.
- types: FoamSurfaceBake (IPreprocessBuildWithReport) · ns UnderPressure.EditorTools
- docs: SYSTEM_MAP.md:760 2026-12-13 — Fire extinguisher
- worklog: WORKLOG.md:2723 2026-12-08 19:16 (UTC+3) — Turan (Claude Code) — branch v0.35-turan_dortOyuncuLobi — merge origin/v0.34-mby_op
- last commit: 2026-12-13

### HandwrittenNotesSetup — `Assets/Scripts/Editor/HandwrittenNotesSetup.cs` (148 l, ~1811 tok, rank 18.0)
Rewrites the handwritten notes of the submarine in Caveat Brush, the chalk Morse chart's font (user decision 2026-11-28): the fuse door sticky note, the sonar crew note and the helm wire cabinet's instruction paper.
- types: HandwrittenNotesSetup, Note (struct) · ns UnderPressure.EditorTools
- menu: Under Pressure/Setup/Handwritten Notes (Caveat Brush)
- docs: SYSTEM_MAP.md:150 2026-11-28 — Radio, Morse and sonar code module | SYSTEM_MAP.md:169 2026-11-28 — Fuse panel hookup (for the programmer) | CURRENT_STATE.md:233 2026-11-28 — Handwritten notes in Caveat Brush; darker wire cabinet colours
- worklog: WORKLOG.md:1882 2026-11-29 09:55 (UTC+3) — SefaSelim (Claude Code) — branch v0.28-merge — The American boat's own labels in En | WORKLOG.md:2045 2026-11-29 11:40 (UTC+3) — SefaSelim (Claude Code) — branch v0.30-window-culling — Window culling: top-down pi | WORKLOG.md:2563 2026-12-08 19:05 (UTC+3) — Turan (Claude Code) — branch v0.35-turan_dortOyuncuLobi — lobby operation picker be
- last commit: 2026-11-29

### HydrophoneSetup — `Assets/Scripts/Editor/HydrophoneSetup.cs` (83 l, ~987 tok, rank 0.6)
Under Pressure › Setup › Hydrophone: puts the networked "Hydrophone" object (station + presenter) into the new boat's test scene and checks that the radar room's headset, hook and receiver CRT are found (MAIN_GDD › Hidrofon).
- types: HydrophoneSetup · ns UnderPressure.EditorTools
- menu: Under Pressure/Setup/Hydrophone
- docs: SYSTEM_MAP.md:792 2026-12-15 — Radar room hydrophone, muffled sound, fire station gauge
- worklog: WORKLOG.md:2723 2026-12-08 19:16 (UTC+3) — Turan (Claude Code) — branch v0.35-turan_dortOyuncuLobi — merge origin/v0.34-mby_op
- last commit: 2026-12-15

### IntroSetup — `Assets/Scripts/Editor/IntroSetup.cs` (211 l, ~2617 tok, rank 0.6)
Repeatable setup for the opening intro (MAIN_GDD › Açılış introsu): emblem texture import (the height map becomes a normal map), the medal's two materials, the config asset with its links, and the scene object Intro with IntroDire…
- types: IntroSetup · ns UnderPressure.EditorTools
- menu: Under Pressure/Setup/Intro
- docs: SYSTEM_MAP.md:365 2026-11-28 — Opening intro | CURRENT_STATE.md:311 2026-11-28 — Intro agents use the current character | CURRENT_STATE.md:315 2026-11-28 — Intro voice-over and subtitles
- worklog: WORKLOG.md:862 2026-11-28 11:54 (UTC+3) — SefaSelim (Claude Code) — branch v0.13-merge — Intro agents use the current charact | WORKLOG.md:886 2026-11-28 12:25 (UTC+3) — SefaSelim (Claude Code) — branch v0.13-merge — Intro voice-over playback and Turkis | WORKLOG.md:1211 2026-11-28 23:14 (UTC+3) — SefaSelim (Claude Code) — branch v0.18-merge — Project Silent name, yellow crosshai
- last commit: 2026-11-28

### LobbyNetworkSetup — `Assets/Scripts/Editor/LobbyNetworkSetup.cs` (192 l, ~2367 tok, rank 0.8)
Under Pressure/Setup/Lobby Network (MAIN_GDD › Steam sürümü › Lobi ve bağlantı): makes the network prefab (UPNetworkManager + KCP, 4 players, players made on request after the lobby), puts one copy in the main menu (where the lobb…
- types: LobbyNetworkSetup · ns UnderPressure.EditorTools
- menu: Under Pressure/Setup/Lobby Network
- docs: SYSTEM_MAP.md:718 2026-12-08 — 4-player network and main-menu lobby
- worklog: WORKLOG.md:2045 2026-11-29 11:40 (UTC+3) — SefaSelim (Claude Code) — branch v0.30-window-culling — Window culling: top-down pi
- last commit: 2026-12-08

### MainMenuSetup — `Assets/Scripts/Editor/MainMenuSetup.cs` (166 l, ~2220 tok, rank 0.6)
Under Pressure/Setup/Main Menu (MAIN_GDD › Ana menü): makes the menu's dynamic TMP fonts (Black Ops One, Barlow Semi Condensed SemiBold / Bold / Medium;
- types: MainMenuSetup · ns UnderPressure.EditorTools
- menu: Under Pressure/Setup/Main Menu
- docs: SYSTEM_MAP.md:605 2026-11-29 — Recorded cabin sound (PS1 pack)
- worklog: WORKLOG.md:1576 2026-11-29 08:23 (UTC+3) — SefaSelim (Claude Code) — branch v0.25-main-menu — Main menu, settings, credits; ex | WORKLOG.md:1938 2026-11-29 10:31 (UTC+3) — Turan (Claude Code) — branch v0.28-merge — Main menu music | WORKLOG.md:2045 2026-11-29 11:40 (UTC+3) — SefaSelim (Claude Code) — branch v0.30-window-culling — Window culling: top-down pi
- last commit: 2026-12-08

### OperationProgressMenu — `Assets/Scripts/Editor/OperationProgressMenu.cs` (38 l, ~313 tok, rank 0.6)
Dev commands for this computer's operation progress (PlayerPrefs) while operations cannot be won yet. In the lobby the host's locks update at once; a client's own save changes too but its lobby shows the host's.
- types: OperationProgressMenu · ns UnderPressure.EditorTools
- docs: SYSTEM_MAP.md:730 2026-12-08 — Lobby operation picker
- worklog: WORKLOG.md:2045 2026-11-29 11:40 (UTC+3) — SefaSelim (Claude Code) — branch v0.30-window-culling — Window culling: top-down pi
- last commit: 2026-12-08

### OutroSetup — `Assets/Scripts/Editor/OutroSetup.cs` (285 l, ~3526 tok, rank 0.6)
Repeatable setup for the victory finale "Güvenli sular" (MAIN_GDD › Zafer finali): the sea, sky, spray, strap and buckle materials, the config asset with its links and radio lines, and the scene object Outro with OutroDirector.
- types: OutroSetup · ns UnderPressure.EditorTools
- menu: Under Pressure/Setup/Outro
- docs: SYSTEM_MAP.md:679 2026-11-29 — Victory finale "Güvenli sular"
- worklog: WORKLOG.md:1807 2026-11-29 06:11 (UTC+3) — Turan (Claude Code) — branch v0.23-ps1-sound — Finale: water on the lens instead of | WORKLOG.md:1818 2026-11-29 07:00 (UTC+3) — Turan (Claude Code) — branch v0.23-ps1-sound — Defeat ending "Sessizlik" (WIP, not  | WORKLOG.md:1916 2026-11-29 10:21 (UTC+3) — SefaSelim (Claude Code) — branch v0.28-merge — Ending radio lines: WIN_00–01 (victo
- last commit: 2026-11-29

### OxygenStationSetup — `Assets/Scripts/Editor/OxygenStationSetup.cs` (141 l, ~1661 tok, rank 0.6)
Repeatable scene setup for the oxygen pressure station (MAIN_GDD › Oksijen basınç istasyonu): config asset, the soft steam material, and the networked OxygenPressureStation at the station model. Idempotent;
- types: OxygenStationSetup · ns UnderPressure.EditorTools
- menu: Under Pressure/Setup/Oxygen Pressure Station
- docs: SYSTEM_MAP.md:334 2026-11-28 — Oxygen pressure station (code)
- worklog: WORKLOG.md:785 2026-11-28 13:33 (UTC+3) — Turan (Claude Code) — branch v0.10-helm-wires — Oxygen pressure station works (code
- last commit: 2026-11-28

### PeriscopeSetup — `Assets/Scripts/Editor/PeriscopeSetup.cs` (88 l, ~865 tok, rank 0.6)
Repeatable scene setup for the periscope (MAIN_GDD › Periskop): the config asset and the networked PeriscopeStation object at the inner periscope. Idempotent; run from the menu or the Unity CLI. Saves the scene.
- types: PeriscopeSetup · ns UnderPressure.EditorTools
- menu: Under Pressure/Setup/Periscope
- docs: SYSTEM_MAP.md:477 2026-11-28 — Periscope (code)
- worklog: WORKLOG.md:1166 2026-11-28 15:18 (UTC+3) — Turan (Claude Code) — branch v0.15-periscope — Periscope mechanic: one user, 360° v
- last commit: 2026-11-28

### PowerFuseSetup — `Assets/Scripts/Editor/PowerFuseSetup.cs` (163 l, ~1847 tok, rank 0.6)
Repeatable scene setup for the power-cut event and the fuse panel (MAIN_GDD › Sigorta kutusu, Zorunlu eventler): config asset, four lit-lamp materials, the networked PowerFuseStation at the panel and the MandatoryEventDirector.
- types: PowerFuseSetup · ns UnderPressure.EditorTools
- menu: Under Pressure/Setup/Power Fuse Station
- docs: SYSTEM_MAP.md:227 2026-11-28 — Power cut, fuse panel and mandatory events
- worklog: WORKLOG.md:539 2026-11-28 07:10 (UTC+3) — Turan (Claude Code) — branch v0.7-radio-morse — Power-cut event, working fuse panel | WORKLOG.md:607 2026-11-28 09:42 (UTC+3) — Turan (Claude Code) — branch v0.7-radio-morse — Radio and sonar die with the power 
- last commit: 2026-11-28

### RadioSonarSetup — `Assets/Scripts/Editor/RadioSonarSetup.cs` (391 l, ~5025 tok, rank 0.6)
Repeatable scene setup for the radio and sonar module (MAIN_GDD › Radyo ve sonar): config asset, the networked station object, the player's interactor, the right dial relabelled 0–200 and the chalk Morse chart on the port wall (Li…
- types: RadioSonarSetup · ns UnderPressure.EditorTools
- menu: Under Pressure/Setup/Radio Sonar Station
- docs: SYSTEM_MAP.md:150 2026-11-28 — Radio, Morse and sonar code module
- worklog: WORKLOG.md:453 2026-11-28 05:38 (UTC+3) — Turan (Claude Code) — branch v0.5-merge — Radio, Morse and sonar code module | WORKLOG.md:598 2026-11-28 09:40 (UTC+3) — Turan (Claude Code) — branch v0.7-radio-morse — Chalk Morse chart and dial labels f | WORKLOG.md:1226 2026-11-28 23:26 (UTC+3) — SefaSelim (Claude Code) — branch v0.18-merge — Morse chalk chart grouped by sign co
- last commit: 2026-11-28

### SteamBuildPostprocess — `Assets/Scripts/Editor/SteamBuildPostprocess.cs` (28 l, ~255 tok, rank 0.6)
Writes steam_appid.txt (the app id from SteamSettings, 480 = Spacewar) next to a built Windows exe, so the build starts Steam outside the Steam library.
- types: SteamBuildPostprocess (IPostprocessBuildWithReport) · ns UnderPressure.EditorTools
- docs: SYSTEM_MAP.md:22 2026-11-28 — Multiplayer and player | CURRENT_STATE.md:44 2026-11-28 — Two-player Mirror + Steam base, first-person walking
- worklog: WORKLOG.md:153 2026-11-28 02:37 (UTC+3) — Turan (Claude Code) — branch multiplayer-fps — Mirror + Steam (480) two-player base
- last commit: 2026-11-28

### TorpedoStationSetup — `Assets/Scripts/Editor/TorpedoStationSetup.cs` (211 l, ~2990 tok, rank 0.6)
Repeatable scene setup for the counter-torpedo station (MAIN_GDD › Karşı torpido): the config asset (shader, screen pictures, fonts), the networked TorpedoStation object at the helm's TORPEDA joystick (station, sonar scope present…
- types: TorpedoStationSetup · ns UnderPressure.EditorTools
- menu: Under Pressure/Setup/Torpedo Station
- docs: SYSTEM_MAP.md:527 2026-11-28 — Counter-torpedo (sonar scope + helm joystick)
- worklog: WORKLOG.md:1395 2026-11-29 02:39 (UTC+3) — SefaSelim (Claude Code) — branch v0.21-merge — Hidden event autopilot; intro voice  | WORKLOG.md:1560 2026-11-29 06:52 (UTC+3) — SefaSelim (Claude Code) — branch v0.24-tutorial-torpedo-helm — Word gap, DÜMEN, han | WORKLOG.md:1882 2026-11-29 09:55 (UTC+3) — SefaSelim (Claude Code) — branch v0.28-merge — The American boat's own labels in En
- last commit: 2026-11-29

### TutorialSetup — `Assets/Scripts/Editor/TutorialSetup.cs` (337 l, ~4932 tok, rank 0.6)
When each subtitle page after the first should appear, seconds from the start of the voice: the length-based estimate moved to the nearest pause in the recording (quiet stretches of at least 0.15 s), so the text changes where the…
- types: TutorialSetup · ns UnderPressure.EditorTools
- menu: Under Pressure/Setup/Tutorial
- docs: SYSTEM_MAP.md:381 2026-11-28 — Tutorial | SYSTEM_MAP.md:669 2026-11-29 — Talking radio and handbook page authoring | CURRENT_STATE.md:320 2026-11-28 — Start-of-game tutorial (branch v0.15-tutorial)
- worklog: WORKLOG.md:1927 2026-11-29 10:28 (UTC+3) — SefaSelim (Claude Code) — branch v0.28-merge — Tutorial: Morse chart spotlight cent | WORKLOG.md:1956 2026-11-29 10:55 (UTC+3) — SefaSelim (Claude Code) — branch v0.28-merge — Tutorial starts alone; invite lesson | WORKLOG.md:1995 2026-11-29 11:17 (UTC+3) — Turan (Claude Code) — branch v0.29-menu-music — Morse lesson "!" and light on the f
- last commit: 2026-11-29

### UnderPressureSetup — `Assets/Scripts/Editor/UnderPressureSetup.cs` (479 l, ~5888 tok, rank 0.8)
Repeatable setup for the two-player FPS base: character import, arms-only mesh, Animator controller, Player prefab, network objects in the cabin scene and Steam settings.
- types: UnderPressureSetup · ns UnderPressure.EditorTools
- menu: Under Pressure/Setup/Run All, Under Pressure/Setup/1 Import Character, Under Pressure/Setup/2 Bake Arms Mesh, Under Pressure/Setup/3 Build Animator Controller, Under Pressure/Setup/4 Build Player Prefab, Under Pressure/Setup/5 Wire Scene
- docs: SYSTEM_MAP.md:22 2026-11-28 — Multiplayer and player | SYSTEM_MAP.md:62 2026-11-28 — View arms and sprint | CURRENT_STATE.md:44 2026-11-28 — Two-player Mirror + Steam base, first-person walking | CURRENT_STATE.md:73 2026-11-28 — Submariner character wired into the Player
- worklog: WORKLOG.md:321 2026-11-28 05:25 (UTC+3) — SefaSelim (Claude Code) — branch v0.7-fp-arms-sprint — Separate first-person arms,  | WORKLOG.md:331 2026-11-28 06:07 (UTC+3) — SefaSelim (Claude Code) — branch v0.8-helm-drive — Helm drive, no first-person limb | WORKLOG.md:342 2026-11-28 06:15 (UTC+3) — SefaSelim (Claude Code) — branch v0.8-helm-drive — Helm wheel: left-click drag, no 
- last commit: 2026-11-28

### WindowCullingSetup — `Assets/Scripts/Editor/WindowCullingSetup.cs` (53 l, ~618 tok, rank 0.6)
Under Pressure/Setup/Window Culling: makes (or updates) the scene root Render_WindowCulling with WindowCulling, linked to the bow glass Forward_Observation_Glass and the outside world root Env_UnderwaterWorld.
- types: WindowCullingSetup · ns UnderPressure.EditorTools
- menu: Under Pressure/Setup/Window Culling
- docs: SYSTEM_MAP.md:711 2026-11-29: window culling
- worklog: WORKLOG.md:2016 2026-11-29 11:27 (UTC+3) — SefaSelim (Claude Code) — branch v0.30-window-culling — Window (portal) culling for
- last commit: 2026-11-29

### WireCabinetIconsSetup — `Assets/Scripts/Editor/WireCabinetIconsSetup.cs` (739 l, ~9326 tok, rank 4.0)
Replaces the helm wire cabinet's geometric shapes (triangle, square, star, pentagon) with four military icons (user decision 2026-11-28): dog tag on a ball chain, medal on a ribbon, star, combat boot.
- types: WireCabinetIconsSetup, Icon (enum), Kind (enum), Op · ns UnderPressure.EditorTools
- menu: Under Pressure/Setup/Wire Cabinet Military Icons
- docs: SYSTEM_MAP.md:150 2026-11-28 — Radio, Morse and sonar code module | CURRENT_STATE.md:239 2026-11-28 — Wire cabinet military icons
- worklog: WORKLOG.md:647 2026-11-28 11:04 (UTC+3) — Turan (Claude Code) — branch v0.9-power-notes — Wire cabinet shapes become military | WORKLOG.md:1449 2026-11-29 03:42 (UTC+3) — Mahmut Berk Yaman (Claude Code) — branch v0.21-merge — App icon and boot splash wit
- last commit: 2026-11-28

### WireCabinetSetup — `Assets/Scripts/Editor/WireCabinetSetup.cs` (147 l, ~1744 tok, rank 0.6)
Repeatable scene setup for the helm wire fault (MAIN_GDD › Dümen elektriği): config asset, the additive spark material and its soft dot texture, and the networked WireCabinetStation at the cabinet, linked to the fuse panel's power…
- types: WireCabinetSetup · ns UnderPressure.EditorTools
- menu: Under Pressure/Setup/Wire Cabinet Station
- docs: SYSTEM_MAP.md:253 2026-11-28 — Helm wire fault (working cable puzzle)
- worklog: WORKLOG.md:663 2026-11-28 12:11 (UTC+3) — Turan (Claude Code) — branch v0.10-helm-wires — Helm wire puzzle mechanic
- last commit: 2026-11-28

### ReadmeEditor — `Assets/TutorialInfo/Editor/ReadmeEditor.cs` (129 l, ~1058 tok, rank 0.6)
(no summary comment; read the file header)
- types: ReadmeEditor (Editor)
- last commit: 2026-11-27
