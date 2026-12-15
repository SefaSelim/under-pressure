# Not matched by any system pattern (`unassigned`)

Index of commit `fc29d964fb` (2026-12-15).

Add a pattern for these in systems.json.

202 scripts, 12 networked, 46633 lines.

### CrewVerify — `Assets/Characters/Submariner/Source~/codex_up_crew_1128/CrewVerify.cs` (196 l, ~3552 tok, rank 0.6)
(no summary comment; read the file header)
- types: CrewVerify
- uses: PlayerAvatar, PlayerLookIK, PlayerMotor, UnderPressureSetup
- worklog: WORKLOG.md:301 2026-11-28 04:45 (UTC+3) — SefaSelim (Claude Code) — branch v0.6-submariner-character — Codex's unfinished Sub
- last commit: 2026-11-28

### CanyonMapData — `Assets/Environment/Scripts/CanyonMapData.cs` (182 l, ~2025 tok, rank 29.7)
The canyon network as data (MAIN_GDD: Kanyon ağı): passages (centre lines with a half width), clearings, junctions, dead-end bulbs and the station.
- types: CanyonMapData (ScriptableObject), NodeKind (enum), Node, Edge · ns UnderPressure.Sea
- used by: CanyonLane, CanyonMinimap, CrewPanel, HelmAutopilot, InGameSettings, LobbyOperationFolder, LobbyPanel, MainMenuController, MenuWidgets, SettingsRows, SonarMapScreen, SubmarineDrive · tools/tests: 5
- docs: SYSTEM_MAP.md:133 2026-11-28 — Canyon maze and minimap | SYSTEM_MAP.md:546 Ocean map rebuild (2026-11-28, branch v0.19-ocean-map) | CURRENT_STATE.md:150 2026-11-28 — Canyon maze, station, hidden minimap; scraping and side-hit fixes | CURRENT_STATE.md:159 2026-11-28 — Fix: lane wall at the start/maze joint
- worklog: WORKLOG.md:1347 2026-11-29 00:04 (UTC+3) — Mahmut Berk Yaman (Claude Code) — branch v0.19-ocean-map — Surfacing, detection hei | WORKLOG.md:1395 2026-11-29 02:39 (UTC+3) — SefaSelim (Claude Code) — branch v0.21-merge — Hidden event autopilot; intro voice  | WORKLOG.md:2045 2026-11-29 11:40 (UTC+3) — SefaSelim (Claude Code) — branch v0.30-window-culling — Window culling: top-down pi
- last commit: 2026-11-29

### FishCruisers — `Assets/Environment/Scripts/FishCruisers.cs` (88 l, ~1118 tok, rank 0.9)
(no summary comment; read the file header)
- types: FishCruisers (MonoBehaviour) · ns UnderPressure.Sea
- uses: SeaLifeUtil, Step
- used by: OutroStage · tools/tests: 2
- placed: prefabs Env_UnderwaterWorld; SampleScene via Env_UnderwaterWorld
- docs: SYSTEM_MAP.md:16 2026-11-28 — Underwater surroundings | SYSTEM_MAP.md:679 2026-11-29 — Victory finale "Güvenli sular" | CURRENT_STATE.md:374 2026-11-28: White fist icon; start-area sea life travels with the submarine
- worklog: WORKLOG.md:331 2026-11-28 06:07 (UTC+3) — SefaSelim (Claude Code) — branch v0.8-helm-drive — Helm drive, no first-person limb | WORKLOG.md:991 2026-11-28 20:11 (UTC+3) — SefaSelim (Claude Code) — branch v0.16-light-polish — White fist icon; sea life tra | WORKLOG.md:2563 2026-12-08 19:05 (UTC+3) — Turan (Claude Code) — branch v0.35-turan_dortOyuncuLobi — lobby operation picker be
- last commit: 2026-11-28

### FishSchool — `Assets/Environment/Scripts/FishSchool.cs` (134 l, ~1536 tok, rank 0.8)
(no summary comment; read the file header)
- types: FishSchool (MonoBehaviour) · ns UnderPressure.Sea
- uses: SeaLifeUtil, Step
- used by: OutroStage · tools/tests: 2
- placed: prefabs Env_UnderwaterWorld; SampleScene via Env_UnderwaterWorld
- docs: SYSTEM_MAP.md:16 2026-11-28 — Underwater surroundings | SYSTEM_MAP.md:679 2026-11-29 — Victory finale "Güvenli sular" | CURRENT_STATE.md:33 2026-11-28 — Living underwater surroundings (environment only) | CURRENT_STATE.md:374 2026-11-28: White fist icon; start-area sea life travels with the submarine
- worklog: WORKLOG.md:331 2026-11-28 06:07 (UTC+3) — SefaSelim (Claude Code) — branch v0.8-helm-drive — Helm drive, no first-person limb | WORKLOG.md:991 2026-11-28 20:11 (UTC+3) — SefaSelim (Claude Code) — branch v0.16-light-polish — White fist icon; sea life tra | WORKLOG.md:2563 2026-12-08 19:05 (UTC+3) — Turan (Claude Code) — branch v0.35-turan_dortOyuncuLobi — lobby operation picker be
- last commit: 2026-11-28

### FollowTarget — `Assets/Environment/Scripts/FollowTarget.cs` (31 l, ~339 tok, rank 0.7)
(no summary comment; read the file header)
- types: FollowTarget (MonoBehaviour) · ns UnderPressure.Sea
- uses: SeaLifeUtil
- used by: - · tools/tests: 1
- placed: prefabs Env_SubExterior; SampleScene via Env_SubExterior; SubmarineV2_Test via Env_SubExterior
- docs: SYSTEM_MAP.md:16 2026-11-28 — Underwater surroundings | CURRENT_STATE.md:33 2026-11-28 — Living underwater surroundings (environment only)
- worklog: WORKLOG.md:117 2026-11-28 01:35 (UTC+3) — SefaSelim (Claude Code) — branch cabin-lighting — Living underwater surroundings (e | WORKLOG.md:2563 2026-12-08 19:05 (UTC+3) — Turan (Claude Code) — branch v0.35-turan_dortOyuncuLobi — lobby operation picker be
- last commit: 2026-12-08

### GlowPulse — `Assets/Environment/Scripts/GlowPulse.cs` (38 l, ~376 tok, rank 4.5)
A soft living glow for the small lights among the glowing vines (MAIN_GDD: Kabin ve görüş › Deniz dibi): the light breathes and now and then blinks brighter, like an underwater firefly. Visual only, every peer on its own.
- types: GlowPulse (MonoBehaviour) · ns UnderPressure.Sea
- authority: presentation
- used by: - · tools/tests: 1
- placed: prefabs Env_UnderwaterWorld; SampleScene via Env_UnderwaterWorld
- docs: SYSTEM_MAP.md:546 Ocean map rebuild (2026-11-28, branch v0.19-ocean-map)
- worklog: WORKLOG.md:1347 2026-11-29 00:04 (UTC+3) — Mahmut Berk Yaman (Claude Code) — branch v0.19-ocean-map — Surfacing, detection hei
- last commit: 2026-11-29

### JellyfishField — `Assets/Environment/Scripts/JellyfishField.cs` (105 l, ~1251 tok, rank 0.8)
(no summary comment; read the file header)
- types: JellyfishField (MonoBehaviour) · ns UnderPressure.Sea
- uses: SeaLifeUtil, Step
- used by: OutroStage · tools/tests: 2
- placed: prefabs Env_UnderwaterWorld; SampleScene via Env_UnderwaterWorld
- docs: SYSTEM_MAP.md:16 2026-11-28 — Underwater surroundings | SYSTEM_MAP.md:679 2026-11-29 — Victory finale "Güvenli sular" | CURRENT_STATE.md:374 2026-11-28: White fist icon; start-area sea life travels with the submarine
- worklog: WORKLOG.md:331 2026-11-28 06:07 (UTC+3) — SefaSelim (Claude Code) — branch v0.8-helm-drive — Helm drive, no first-person limb | WORKLOG.md:991 2026-11-28 20:11 (UTC+3) — SefaSelim (Claude Code) — branch v0.16-light-polish — White fist icon; sea life tra | WORKLOG.md:2563 2026-12-08 19:05 (UTC+3) — Turan (Claude Code) — branch v0.35-turan_dortOyuncuLobi — lobby operation picker be
- last commit: 2026-11-28

### ScatterField — `Assets/Environment/Scripts/ScatterField.cs` (78 l, ~1018 tok, rank 0.9)
Draws many copies of a few small meshes (seagrass blades, corals) with GPU instancing (MAIN_GDD: Kabin ve görüş › Deniz dibi).
- types: ScatterField (MonoBehaviour) · ns UnderPressure.Sea
- authority: presentation
- uses: SeaLifeUtil
- used by: OutroStage · tools/tests: 1
- placed: prefabs Env_UnderwaterWorld; SampleScene via Env_UnderwaterWorld
- docs: SYSTEM_MAP.md:679 2026-11-29 — Victory finale "Güvenli sular" | SYSTEM_MAP.md:711 2026-11-29: window culling
- worklog: WORKLOG.md:2016 2026-11-29 11:27 (UTC+3) — SefaSelim (Claude Code) — branch v0.30-window-culling — Window (portal) culling for
- last commit: 2026-11-29

### SeaLifeUtil — `Assets/Environment/Scripts/SeaLifeUtil.cs` (109 l, ~1412 tok, rank 5.9)
Set by the cabin's window culler (UnderPressure.SubmarineSystems.WindowCulling) while it runs: true when a sphere (centre, radius) cannot be seen through the bow glass. Null otherwise (everything is drawn).
- types: SeaLifeUtil · ns UnderPressure.Sea
- authority: presentation
- uses: Step
- used by: FishCruisers, FishSchool, FollowTarget, HelmAudio, HelmGauges, HelmLever, HelmLeverReadout, HelmWheel, JellyfishField, ScatterField, SonarCompass, SubmarineDrive +1
- docs: SYSTEM_MAP.md:16 2026-11-28 — Underwater surroundings | SYSTEM_MAP.md:711 2026-11-29: window culling | CURRENT_STATE.md:374 2026-11-28: White fist icon; start-area sea life travels with the submarine
- worklog: WORKLOG.md:991 2026-11-28 20:11 (UTC+3) — SefaSelim (Claude Code) — branch v0.16-light-polish — White fist icon; sea life tra | WORKLOG.md:2016 2026-11-29 11:27 (UTC+3) — SefaSelim (Claude Code) — branch v0.30-window-culling — Window (portal) culling for | WORKLOG.md:2563 2026-12-08 19:05 (UTC+3) — Turan (Claude Code) — branch v0.35-turan_dortOyuncuLobi — lobby operation picker be
- last commit: 2026-12-08

### SeabedAtmosphere — `Assets/Environment/Scripts/SeabedAtmosphere.cs` (66 l, ~758 tok, rank 4.7)
On Env_SeabedAtmosphere: follows the moving underwater world's pose; fades each particle emitter by distance from the camera (22-60 m). Visual only, local on every peer.
- types: SeabedAtmosphere (MonoBehaviour) · ns UnderPressure.Sea
- authority: presentation
- used by: - · tools/tests: 1
- placed: prefabs Env_SeabedAtmosphere; SampleScene via Env_SeabedAtmosphere
- docs: SYSTEM_MAP.md:401 2026-11-28: Seabed atmosphere | CURRENT_STATE.md:368 2026-11-28: Clearer view ahead; seabed atmosphere
- worklog: WORKLOG.md:982 2026-11-28 20:03 (UTC+3) — SefaSelim (Claude Code) — branch v0.16-light-polish — Clearer view ahead; seabed at
- last commit: 2026-11-28

### UnderwaterFog — `Assets/Environment/Scripts/UnderwaterFog.cs` (48 l, ~591 tok, rank 4.6)
Hands the underwater sky's colours to the environment shader (Lit_Env_Underwater) as globals, so distant rock, seabed and fish fade into exactly the water colour behind them (lighter above the horizon, darker below) instead of one…
- types: UnderwaterFog (MonoBehaviour) · ns UnderPressure.Sea
- used by: - · tools/tests: 1
- placed: prefabs Env_UnderwaterWorld; SampleScene via Env_UnderwaterWorld
- docs: SYSTEM_MAP.md:145 2026-11-28 — Underwater fog colours | CURRENT_STATE.md:163 2026-11-28 — Soft distant rocks, wider passages
- worklog: WORKLOG.md:436 2026-11-28 10:29 (UTC+3) — SefaSelim (Claude Code) — branch v0.8-helm-drive — Soft distant rocks, wider passag
- last commit: 2026-11-28

### BuildCrewManual — `Assets/Models/CrewManual/Source~/BuildCrewManual.cs` (240 l, ~3734 tok, rank 0.6)
(no summary comment; read the file header)
- types: BuildCrewManual, F (enum), Part
- uses: CrewHandbook, CrewHandbookConfig, Page
- used by: SonarMapScreen · tools/tests: 3
- docs: SYSTEM_MAP.md:41 2026-11-28 — Radio and sonar station parts (for gameplay scripts) | SYSTEM_MAP.md:439 2026-11-28 — Two-way radio hookup (for the programmer) | SYSTEM_MAP.md:669 2026-11-29 — Talking radio and handbook page authoring | CURRENT_STATE.md:541 2026-11-29 03:13 — Crew handbook opens and turns pages (branch v0.21-merge, uncommitted) | CURRENT_STATE.md:605 2026-11-29 06:37 — Talking R-48 radio; handbook pages 2–16 (branch v0.22-autopilot-wheel, 
- worklog: WORKLOG.md:1358 2026-11-29 00:52 (UTC+3) — Mahmut Berk Yaman (Claude Code) — branch v0.19-ocean-map — Crew handbook with an il | WORKLOG.md:1435 2026-11-29 03:13 (UTC+3) — Mahmut Berk Yaman (Claude Code) — branch v0.21-merge — Handbook opens, pages fold o | WORKLOG.md:1687 2026-11-29 06:37 (UTC+3) — Mahmut Berk Yaman (Claude Code) — branch v0.22-autopilot-wheel — Talking R-48 radio
- last commit: 2026-11-29

### CaptureHandbook — `Assets/Models/CrewManual/Source~/CaptureHandbook.cs` (542 l, ~6686 tok, rank 2.4)
Play Mode shot list: drives the stations and renders one animation per page into Temp/handbook_capture
- types: CaptureHandbook, Shot
- uses: AudioLevels, CabinHandwheel, ContactKind, ExitHandwheel, FuseCode, HelmControlId, MandatoryEventDirector, OxygenStation, PeriscopePresenter, PeriscopeStation, PowerFuseStation, RadioDirection +9
- used by: DefeatDirector, FireExtinguisherAudio, HelmAudio, IntroDirector, IntroTimeline, IntroTimelineTests, OutroDirector
- docs: SYSTEM_MAP.md:365 2026-11-28 — Opening intro | SYSTEM_MAP.md:679 2026-11-29 — Victory finale "Güvenli sular" | SYSTEM_MAP.md:696 2026-11-29 — Defeat ending "Sessizlik" | CURRENT_STATE.md:452 2026-11-28 22:23 (UTC+3) — Opening medal and Atlantic chart | CURRENT_STATE.md:620 2026-11-29 06:11 (UTC+3) — Finale: water on the lens
- worklog: WORKLOG.md:1687 2026-11-29 06:37 (UTC+3) — Mahmut Berk Yaman (Claude Code) — branch v0.22-autopilot-wheel — Talking R-48 radio | WORKLOG.md:2045 2026-11-29 11:40 (UTC+3) — SefaSelim (Claude Code) — branch v0.30-window-culling — Window culling: top-down pi
- last commit: 2026-11-29

### CaptureSteering — `Assets/Models/CrewManual/Source~/CaptureSteering.cs` (96 l, ~1110 tok, rank 0.6)
(no summary comment; read the file header)
- types: CaptureSteering
- uses: HelmControlId, Step, SubmarineDrive
- docs: CURRENT_STATE.md:605 2026-11-29 06:37 — Talking R-48 radio; handbook pages 2–16 (branch v0.22-autopilot-wheel, 
- worklog: WORKLOG.md:1435 2026-11-29 03:13 (UTC+3) — Mahmut Berk Yaman (Claude Code) — branch v0.21-merge — Handbook opens, pages fold o
- last commit: 2026-11-29

### AudioMuffle — `Assets/Scripts/Audio/AudioMuffle.cs` (132 l, ~1232 tok, rank 0.7)
Muffles every sound of the game on this computer (MAIN_GDD › Hidrofon: while the headset is on, the crew's voices, the ship, the alarms and the music come through dull) except the sources given as exempt (the headset's own).
- types: AudioMuffle (MonoBehaviour), Entry · ns UnderPressure.Audio
- uses: Key
- used by: HydrophonePresenter
- docs: SYSTEM_MAP.md:792 2026-12-15 — Radar room hydrophone, muffled sound, fire station gauge
- worklog: WORKLOG.md:2723 2026-12-08 19:16 (UTC+3) — Turan (Claude Code) — branch v0.35-turan_dortOyuncuLobi — merge origin/v0.34-mby_op
- last commit: 2026-12-15

### CabinAmbience — `Assets/Scripts/Audio/CabinAmbience.cs` (467 l, ~4865 tok, rank 0.9)
One hull stress sound the server picked, played the same way by every peer (sent by RpcHullSound).
- types: HullSoundMessage (struct), CabinAmbience (MonoBehaviour), Queued (struct) · ns UnderPressure.Audio
- uses: CabinSoundConfig, HullAnchor, HullSound, MandatoryEventDirector, OxygenStation, PackClips, RadioAudio, ShipPower, SubmarineDrive, TorpedoStation
- used by: PlayerAvatar, SubmarineDrive
- docs: SYSTEM_MAP.md:605 2026-11-29 — Recorded cabin sound (PS1 pack) | CURRENT_STATE.md:555 2026-11-29 03:07 (UTC+3) — Recorded cabin sound (PS1 pack) | CURRENT_STATE.md:637 2026-11-29 10:44 (UTC+3) — In-game music
- worklog: WORKLOG.md:1500 2026-11-29 03:45 (UTC+3) — Turan (Claude Code) — branch v0.21-merge — Pack sounds on rock hits, grinding, torp | WORKLOG.md:1516 2026-11-29 04:09 (UTC+3) — SefaSelim (Claude Code) — branch v0.22-autopilot-wheel — Merge v0.23-ps1-sound | WORKLOG.md:1948 2026-11-29 10:44 (UTC+3) — Turan (Claude Code) — branch v0.28-merge — In-game background music with a beat-cut
- last commit: 2026-11-29

### CabinSoundConfig — `Assets/Scripts/Audio/CabinSoundConfig.cs` (205 l, ~2640 tok, rank 34.4)
Where in the cabin a hull sound comes from (points in the submarine's local space).
- types: HullAnchor (enum), HullSound, CabinSoundConfig (ScriptableObject) · ns UnderPressure.Audio
- used by: CabinAmbience, CrewLockersPresenter, FireExtinguisherAudio, HullFeelAudio, OxygenAudio, PlayerFootsteps, PowerAudio · tools/tests: 1
- docs: SYSTEM_MAP.md:605 2026-11-29 — Recorded cabin sound (PS1 pack) | CURRENT_STATE.md:555 2026-11-29 03:07 (UTC+3) — Recorded cabin sound (PS1 pack)
- worklog: WORKLOG.md:1500 2026-11-29 03:45 (UTC+3) — Turan (Claude Code) — branch v0.21-merge — Pack sounds on rock hits, grinding, torp | WORKLOG.md:1510 2026-11-29 03:47 (UTC+3) — Turan (Claude Code) — branch v0.21-merge — Footsteps +20 % | WORKLOG.md:1516 2026-11-29 04:09 (UTC+3) — SefaSelim (Claude Code) — branch v0.22-autopilot-wheel — Merge v0.23-ps1-sound
- last commit: 2026-11-29

### GameMusic — `Assets/Scripts/Audio/GameMusic.cs` (96 l, ~944 tok, rank 0.7)
The calm background music under the whole run (MAIN_GDD › Ses ve ortam), on the Music channel.
- types: GameMusic (MonoBehaviour) · ns UnderPressure.Audio
- authority: local
- uses: AudioChannel, AudioLevels, DefeatDirector, EndingRun, GameMusicConfig, IntroDirector, OutroDirector, Pending, Source
- used by: PlayerAvatar
- docs: CURRENT_STATE.md:637 2026-11-29 10:44 (UTC+3) — In-game music
- worklog: WORKLOG.md:1948 2026-11-29 10:44 (UTC+3) — Turan (Claude Code) — branch v0.28-merge — In-game background music with a beat-cut
- last commit: 2026-11-29

### GameMusicConfig — `Assets/Scripts/Audio/GameMusicConfig.cs` (30 l, ~361 tok, rank 4.9)
The in-game background music (MAIN_GDD › Ses ve ortam): the track's head, played once, and its loop body, cut on the beat so the seam cannot be heard (the body's last beat is crossfaded into the beat before the loop start).
- types: GameMusicConfig (ScriptableObject) · ns UnderPressure.Audio
- used by: GameMusic
- docs: CURRENT_STATE.md:637 2026-11-29 10:44 (UTC+3) — In-game music
- worklog: WORKLOG.md:1948 2026-11-29 10:44 (UTC+3) — Turan (Claude Code) — branch v0.28-merge — In-game background music with a beat-cut
- last commit: 2026-11-29

### HullFeelAudio — `Assets/Scripts/Audio/HullFeelAudio.cs` (192 l, ~1927 tok, rank 1.1)
The recorded hull sounds on the events that cause them (MAIN_GDD › Sürüş — çarpma, Karşı torpido, Ses ve ortam): a rock hit: light ones strain the steel and knock the pipes, hard ones land a deep thud, the steel strains after it a…
- types: HullFeelAudio (MonoBehaviour), Pending (struct) · ns UnderPressure.Audio
- uses: CabinSoundConfig, HullSound, PackClips
- used by: DefeatDirector, GameMusic, HullImpactFeel, OutroDirector, TorpedoPresenter
- docs: SYSTEM_MAP.md:605 2026-11-29 — Recorded cabin sound (PS1 pack) | SYSTEM_MAP.md:696 2026-11-29 — Defeat ending "Sessizlik" | CURRENT_STATE.md:568 2026-11-29 03:45 (UTC+3) — Recorded hull sounds on events
- worklog: WORKLOG.md:1500 2026-11-29 03:45 (UTC+3) — Turan (Claude Code) — branch v0.21-merge — Pack sounds on rock hits, grinding, torp | WORKLOG.md:1516 2026-11-29 04:09 (UTC+3) — SefaSelim (Claude Code) — branch v0.22-autopilot-wheel — Merge v0.23-ps1-sound
- last commit: 2026-11-29

### PackClips — `Assets/Scripts/Audio/PackClips.cs` (87 l, ~938 tok, rank 21.6)
Evens out the recorded PS1 pack (MAIN_GDD › Ses ve ortam): the clips came at very different levels (the steps peak at −24 dBFS, the thermal ticks at −0.4), so every one-shot is brought to the same perceived loudness once, when it…
- types: PackClips · ns UnderPressure.Audio
- used by: CabinAmbience, CrewLockersPresenter, DefeatAudio, FireExtinguisherAudio, HullFeelAudio, OxygenAudio, PlayerFootsteps, PowerAudio
- docs: SYSTEM_MAP.md:605 2026-11-29 — Recorded cabin sound (PS1 pack) | SYSTEM_MAP.md:696 2026-11-29 — Defeat ending "Sessizlik" | CURRENT_STATE.md:563 2026-11-29 03:33 (UTC+3) — Pack levelled, fuse door creak
- worklog: WORKLOG.md:1488 2026-11-29 03:33 (UTC+3) — Turan (Claude Code) — branch v0.21-merge — Pack levelled and remixed, fuse door cre | WORKLOG.md:1500 2026-11-29 03:45 (UTC+3) — Turan (Claude Code) — branch v0.21-merge — Pack sounds on rock hits, grinding, torp | WORKLOG.md:1516 2026-11-29 04:09 (UTC+3) — SefaSelim (Claude Code) — branch v0.22-autopilot-wheel — Merge v0.23-ps1-sound
- last commit: 2026-11-29

### PlayerFootsteps — `Assets/Scripts/Audio/PlayerFootsteps.cs` (120 l, ~1184 tok, rank 0.7)
Boots on the metal deck (MAIN_GDD › Ses ve ortam): a step every stride of distance walked, softer and slower when crouched, a little louder and brighter when running, alternating left/right pitch so the same recording never sounds…
- types: PlayerFootsteps (MonoBehaviour) · ns UnderPressure.Audio
- uses: CabinSoundConfig, PackClips, PlayerMotor, Step
- used by: PlayerAvatar
- docs: SYSTEM_MAP.md:605 2026-11-29 — Recorded cabin sound (PS1 pack) | CURRENT_STATE.md:555 2026-11-29 03:07 (UTC+3) — Recorded cabin sound (PS1 pack)
- worklog: WORKLOG.md:1468 2026-11-29 03:07 (UTC+3) — Turan (Claude Code) — branch v0.21-merge — PS1 sound pack: cabin ambience, hull str | WORKLOG.md:1480 2026-11-29 03:23 (UTC+3) — Turan (Claude Code) — branch v0.21-merge — Footsteps were inaudible: step recording | WORKLOG.md:1516 2026-11-29 04:09 (UTC+3) — SefaSelim (Claude Code) — branch v0.22-autopilot-wheel — Merge v0.23-ps1-sound
- last commit: 2026-11-29

### MandatoryEventGate — `Assets/Scripts/Events/Logic/MandatoryEventGate.cs` (128 l, ~1342 tok, rank 18.8)
Spacing rule for mandatory events (zorunlu event; MAIN_GDD › Zorunlu eventler): after one starts, no other may start for at least MinGapSeconds;
- types: MandatoryEventGate · ns UnderPressure.Events.Logic
- used by: MandatoryEventDirector, MandatoryEventGateTests
- docs: SYSTEM_MAP.md:227 2026-11-28 — Power cut, fuse panel and mandatory events | SYSTEM_MAP.md:567 2026-11-29 — v0.21-merge notes
- worklog: WORKLOG.md:539 2026-11-28 07:10 (UTC+3) — Turan (Claude Code) — branch v0.7-radio-morse — Power-cut event, working fuse panel | WORKLOG.md:1383 2026-11-29 02:21 (UTC+3) — SefaSelim (Claude Code) — branch v0.21-merge — Events spaced apart; slower American
- last commit: 2026-11-29

### MandatoryEventDevKeys — `Assets/Scripts/Events/MandatoryEventDevKeys.cs` (128 l, ~1562 tok, rank 0.6)
Developer keys for testing mandatory events (Editor and development builds, host only;
- types: MandatoryEventDevKeys (MonoBehaviour) · ns UnderPressure.Events
- uses: OxygenStation, PlayerMotor, PowerFuseStation, RadioSonarStation, SubmarineDrive, TorpedoStation, WireCabinetStation
- used by: - · tools/tests: 1
- placed: SampleScene x1 (MandatoryEventDirector)
- docs: SYSTEM_MAP.md:227 2026-11-28 — Power cut, fuse panel and mandatory events | SYSTEM_MAP.md:334 2026-11-28 — Oxygen pressure station (code) | SYSTEM_MAP.md:696 2026-11-29 — Defeat ending "Sessizlik"
- worklog: WORKLOG.md:1800 2026-11-29 05:25 (UTC+3) — Turan (Claude Code) — branch v0.23-ps1-sound — F4 dev key: jump to the exit | WORKLOG.md:1818 2026-11-29 07:00 (UTC+3) — Turan (Claude Code) — branch v0.23-ps1-sound — Defeat ending "Sessizlik" (WIP, not  | WORKLOG.md:1825 2026-11-29 08:19 (UTC+3) — Turan (Claude Code) — branch v0.23-ps1-sound — Defeat ending "Sessizlik" finished a
- last commit: 2026-11-29

### MandatoryEventDirector — `Assets/Scripts/Events/MandatoryEventDirector.cs` (107 l, ~1292 tok, rank 2.0)
Keeps mandatory events apart (MAIN_GDD › Zorunlu eventler): after one mandatory event starts (the power cut, the American sonar's code change, the helm wire fault, a torpedo wave), no other one may start for at least minGapSeconds…
- types: MandatoryEventDirector (MonoBehaviour) · ns UnderPressure.Events
- uses: MandatoryEventGate
- used by: CabinAmbience, CaptureHandbook, DetectionAlert, EndingRun, PowerFuseStation, RadioSonarStation, SubmarineDrive, TorpedoStation, TutorialDirector, WireCabinetStation · tools/tests: 1
- placed: SampleScene x1 (MandatoryEventDirector)
- docs: SYSTEM_MAP.md:227 2026-11-28 — Power cut, fuse panel and mandatory events | SYSTEM_MAP.md:679 2026-11-29 — Victory finale "Güvenli sular" | SYSTEM_MAP.md:696 2026-11-29 — Defeat ending "Sessizlik" | CURRENT_STATE.md:189 2026-11-28 — Power-cut event and working fuse panel; mandatory-event gap | CURRENT_STATE.md:320 2026-11-28 — Start-of-game tutorial (branch v0.15-tutorial)
- worklog: WORKLOG.md:1995 2026-11-29 11:17 (UTC+3) — Turan (Claude Code) — branch v0.29-menu-music — Morse lesson "!" and light on the f | WORKLOG.md:2009 2026-11-29 11:19 (UTC+3) — Turan (Claude Code) — branch v0.29-menu-music — Calm after an event: about 45 s | WORKLOG.md:2028 2026-11-29 11:29 (UTC+3) — Turan (Claude Code) — branch v0.29-menu-music — Merge v0.30-window-culling into v0.
- last commit: 2026-11-29

### ExtinguisherHose — `Assets/Scripts/Fire/ExtinguisherHose.cs` (102 l, ~1107 tok, rank 4.2)
The hose while a bottle is off its rest: a low-poly rubber tube along a curve from the head of the bottle to the nozzle in the hand, rebuilt every frame. The model's own hose is stiff and is hidden meanwhile.
- types: ExtinguisherHose · ns UnderPressure.Fire
- used by: FireExtinguisherPresenter
- docs: SYSTEM_MAP.md:760 2026-12-13 — Fire extinguisher
- worklog: WORKLOG.md:2723 2026-12-08 19:16 (UTC+3) — Turan (Claude Code) — branch v0.35-turan_dortOyuncuLobi — merge origin/v0.34-mby_op
- last commit: 2026-12-13

### FireExtinguisherAudio — `Assets/Scripts/Fire/FireExtinguisherAudio.cs` (265 l, ~3036 tok, rank 12.5)
The sounds of the fire extinguishers: recorded gas from the sound pack under wet foam, knocks and clicks made in code like the other stations (OxygenAudio).
- types: FireExtinguisherAudio (MonoBehaviour), Cue (enum), Voice · ns UnderPressure.Fire
- uses: AudioChannel, AudioLevels, Blast, CabinSoundConfig, FireExtinguisherConfig, PackClips, Shot, Source, Step
- used by: AudioLevels, CrewPanel, DefeatDirector, FireExtinguisherPresenter, GameSettings, InGameSettings, IntroDirector, LobbyOperationFolder, LobbyPanel, MainMenuController, MenuWidgets, MicTestMeter +18 · tools/tests: 1
- docs: SYSTEM_MAP.md:567 2026-11-29 — v0.21-merge notes | SYSTEM_MAP.md:741 2026-12-08 — Proximity voice chat | SYSTEM_MAP.md:760 2026-12-13 — Fire extinguisher | CURRENT_STATE.md:320 2026-11-28 — Start-of-game tutorial (branch v0.15-tutorial) | CURRENT_STATE.md:518 2026-11-29 01:44 (UTC+3) — v0.21-merge: torpedo + ocean map/handbook merged; wheels and vo
- worklog: WORKLOG.md:1916 2026-11-29 10:21 (UTC+3) — SefaSelim (Claude Code) — branch v0.28-merge — Ending radio lines: WIN_00–01 (victo | WORKLOG.md:2045 2026-11-29 11:40 (UTC+3) — SefaSelim (Claude Code) — branch v0.30-window-culling — Window culling: top-down pi | WORKLOG.md:2723 2026-12-08 19:16 (UTC+3) — Turan (Claude Code) — branch v0.35-turan_dortOyuncuLobi — merge origin/v0.34-mby_op
- last commit: 2026-12-13

### FireExtinguisherConfig — `Assets/Scripts/Fire/FireExtinguisherConfig.cs` (114 l, ~1481 tok, rank 26.0)
Every tunable value of the fire extinguishers (MAIN_GDD › Yangın söndürme). View offsets are in metres in the space of the eyes (x right, y up, z forward); body offsets are in the space of the player's feet.
- types: FireExtinguisherConfig (ScriptableObject) · ns UnderPressure.Fire
- used by: FireExtinguisherAudio, FireExtinguisherFx, FireExtinguisherPresenter, FireExtinguisherSystem, FoamBlobs, HeldItemMotion · tools/tests: 1
- docs: SYSTEM_MAP.md:760 2026-12-13 — Fire extinguisher
- worklog: WORKLOG.md:2723 2026-12-08 19:16 (UTC+3) — Turan (Claude Code) — branch v0.35-turan_dortOyuncuLobi — merge origin/v0.34-mby_op
- last commit: 2026-12-13

### FireExtinguisherFx — `Assets/Scripts/Fire/FireExtinguisherFx.cs` (326 l, ~3857 tok, rank 0.6)
The foam of one bottle (MAIN_GDD › Yangın söndürme): a fat first blast, a narrow wet jet that slows and swells in the air, droplets, a little mist, and the landings that leave FoamBlobs.
- types: FireExtinguisherFx · ns UnderPressure.Fire
- uses: Blast, FireExtinguisherConfig, FoamBlobs, FoamSurface, Step
- used by: FireExtinguisherPresenter
- docs: SYSTEM_MAP.md:760 2026-12-13 — Fire extinguisher
- worklog: WORKLOG.md:2723 2026-12-08 19:16 (UTC+3) — Turan (Claude Code) — branch v0.35-turan_dortOyuncuLobi — merge origin/v0.34-mby_op
- last commit: 2026-12-13

### FireExtinguisherPresenter — `Assets/Scripts/Fire/FireExtinguisherPresenter.cs` (633 l, ~7438 tok, rank 1.0)
The picture, sound and input of the fire extinguishers (MAIN_GDD › Yangın söndürme): puts every bottle where the state says (bracket, deck, in front of the carrier's eyes, in another player's hands), moves it there smoothly, drive…
- types: FireExtinguisherPresenter (MonoBehaviour), Bottle, Lamp · ns UnderPressure.Fire
- uses: Blast, Cue, EndingRun, ExtinguisherCharge, ExtinguisherHose, ExtinguisherPlace, ExtinguisherState, FireExtinguisherAudio, FireExtinguisherConfig, FireExtinguisherFx, FireExtinguisherSystem, FireExtinguisherTarget +11
- used by: FireExtinguisherTarget · tools/tests: 1
- placed: SubmarineV2_Test x1 (FireExtinguishers)
- docs: SYSTEM_MAP.md:760 2026-12-13 — Fire extinguisher | SYSTEM_MAP.md:792 2026-12-15 — Radar room hydrophone, muffled sound, fire station gauge | CURRENT_STATE.md:692 2026-12-08: SubmarineV2 Phase A second pass (test scene only, branch v0.34-mby_openToWork)
- worklog: WORKLOG.md:1330 2026-11-28 22:20 (UTC+3) — Mahmut Berk Yaman (Claude Code) — branch v0.19-ocean-map — New ocean map, compass l | WORKLOG.md:2723 2026-12-08 19:16 (UTC+3) — Turan (Claude Code) — branch v0.35-turan_dortOyuncuLobi — merge origin/v0.34-mby_op
- last commit: 2026-12-15

### FireExtinguisherSystem — `Assets/Scripts/Fire/FireExtinguisherSystem.cs` (416 l, ~4439 tok, rank 1.2)
One extinguisher as every peer knows it. The charge is the one at stamp.
- types: ExtinguisherState (struct), FireStationParts, FireExtinguisherSystem (NetworkBehaviour) · ns UnderPressure.Fire
- authority: server
- net: Cmd CmdTake, CmdPutBack, CmdSetDown, CmdSpray · Sync* bottles · [Server]x4
- uses: ExtinguisherCharge, ExtinguisherPlace, FireExtinguisherConfig, PlayerMotor
- used by: FireExtinguisherPresenter · tools/tests: 2
- placed: SubmarineV2_Test x1 (FireExtinguishers)
- docs: SYSTEM_MAP.md:760 2026-12-13 — Fire extinguisher | SYSTEM_MAP.md:792 2026-12-15 — Radar room hydrophone, muffled sound, fire station gauge
- worklog: WORKLOG.md:2723 2026-12-08 19:16 (UTC+3) — Turan (Claude Code) — branch v0.35-turan_dortOyuncuLobi — merge origin/v0.34-mby_op
- last commit: 2026-12-15

### FireExtinguisherTarget — `Assets/Scripts/Fire/FireExtinguisherTarget.cs` (48 l, ~409 tok, rank 0.7)
What the crosshair can click on (MAIN_GDD › Yangın söndürme): a bottle (hanging or on the deck) or the empty bracket of a fire station. Sits on the collider; added at runtime by FireExtinguisherPresenter.
- types: FireExtinguisherTarget (MonoBehaviour) · ns UnderPressure.Fire
- uses: FireExtinguisherPresenter, IHandsFullTarget
- used by: FireExtinguisherPresenter
- docs: SYSTEM_MAP.md:760 2026-12-13 — Fire extinguisher
- worklog: WORKLOG.md:2723 2026-12-08 19:16 (UTC+3) — Turan (Claude Code) — branch v0.35-turan_dortOyuncuLobi — merge origin/v0.34-mby_op
- last commit: 2026-12-13

### FoamBlobs — `Assets/Scripts/Fire/FoamBlobs.cs` (334 l, ~3892 tok, rank 0.8)
The foam that sticks where the jet lands (MAIN_GDD › Yangın söndürme): small round lumps that puff up, pile on one another, slide down walls, spread on the deck and shrink away after some seconds.
- types: FoamBlobs, Blob (struct), Pending (struct) · ns UnderPressure.Fire
- uses: FireExtinguisherConfig, FoamSurface
- used by: DefeatDirector, FireExtinguisherFx, FireExtinguisherPresenter, GameMusic, OutroDirector
- docs: SYSTEM_MAP.md:696 2026-11-29 — Defeat ending "Sessizlik" | SYSTEM_MAP.md:760 2026-12-13 — Fire extinguisher
- worklog: WORKLOG.md:2723 2026-12-08 19:16 (UTC+3) — Turan (Claude Code) — branch v0.35-turan_dortOyuncuLobi — merge origin/v0.34-mby_op
- last commit: 2026-12-13

### FoamSurface — `Assets/Scripts/Fire/FoamSurface.cs` (112 l, ~1161 tok, rank 1.3)
What the foam sticks to (MAIN_GDD › Yangın söndürme): the boat as it is seen, triangle by triangle, in a physics world of its own.
- types: FoamSurface (MonoBehaviour), Cook (struct, IJobParallelFor) · ns UnderPressure.Fire
- uses: FoamSurfaceData
- used by: FireExtinguisherFx, FireExtinguisherPresenter, FoamBlobs · tools/tests: 1
- docs: SYSTEM_MAP.md:760 2026-12-13 — Fire extinguisher
- worklog: WORKLOG.md:2723 2026-12-08 19:16 (UTC+3) — Turan (Claude Code) — branch v0.35-turan_dortOyuncuLobi — merge origin/v0.34-mby_op
- last commit: 2026-12-13

### FoamSurfaceData — `Assets/Scripts/Fire/FoamSurfaceData.cs` (14 l, ~112 tok, rank 12.5)
The visible boat as plain meshes, for FoamSurface. Exists only while a build is made.
- types: FoamSurfaceData (ScriptableObject) · ns UnderPressure.Fire
- used by: FoamSurface · tools/tests: 1
- docs: SYSTEM_MAP.md:760 2026-12-13 — Fire extinguisher
- worklog: WORKLOG.md:2723 2026-12-08 19:16 (UTC+3) — Turan (Claude Code) — branch v0.35-turan_dortOyuncuLobi — merge origin/v0.34-mby_op
- last commit: 2026-12-13

### HeldItemMotion — `Assets/Scripts/Fire/HeldItemMotion.cs` (79 l, ~968 tok, rank 0.6)
The weight of a thing in the player's hands: it trails behind a turning view and settles on a spring, swings with the steps, is pushed back by the foam and shivers while it sprays.
- types: HeldItemMotion · ns UnderPressure.Fire
- uses: FireExtinguisherConfig, SecondOrderDynamics3, Step
- used by: FireExtinguisherPresenter
- docs: SYSTEM_MAP.md:760 2026-12-13 — Fire extinguisher
- worklog: WORKLOG.md:2723 2026-12-08 19:16 (UTC+3) — Turan (Claude Code) — branch v0.35-turan_dortOyuncuLobi — merge origin/v0.34-mby_op
- last commit: 2026-12-13

### ExtinguisherCharge — `Assets/Scripts/Fire/Logic/ExtinguisherCharge.cs` (59 l, ~674 tok, rank 11.4)
Where a fire extinguisher is (MAIN_GDD › Yangın söndürme).
- types: ExtinguisherPlace (enum, byte), ExtinguisherCharge · ns UnderPressure.Fire.Logic
- used by: ExtinguisherChargeTests, FireExtinguisherPresenter, FireExtinguisherSystem
- docs: SYSTEM_MAP.md:760 2026-12-13 — Fire extinguisher
- worklog: WORKLOG.md:2723 2026-12-08 19:16 (UTC+3) — Turan (Claude Code) — branch v0.35-turan_dortOyuncuLobi — merge origin/v0.34-mby_op
- last commit: 2026-12-13

### SecondOrderDynamics — `Assets/Scripts/Fire/SecondOrderDynamics.cs` (98 l, ~747 tok, rank 10.2)
A spring with designer-friendly values: frequency (Hz), damping (1 = no overshoot), first response.
- types: SecondOrderDynamics, SecondOrderDynamics3 · ns UnderPressure.Fire
- used by: HeldItemMotion, MechanicalSpring
- docs: SYSTEM_MAP.md:760 2026-12-13 — Fire extinguisher
- worklog: WORKLOG.md:2723 2026-12-08 19:16 (UTC+3) — Turan (Claude Code) — branch v0.35-turan_dortOyuncuLobi — merge origin/v0.34-mby_op
- last commit: 2026-12-13

### CrewHandbook — `Assets/Scripts/Handbook/CrewHandbook.cs` (243 l, ~2522 tok, rank 1.0)
The crew handbook on the manual desk's shelf (MAIN_GDD: Mürettebat el kitabı). Crosshair on the book and E: the cover swings open onto two pages; E again closes it.
- types: CrewHandbook (MonoBehaviour) · ns UnderPressure.Handbook
- authority: local
- uses: AimTriggerBox, CrewHandbookConfig, HandbookArrow, HandbookFace, HandbookSheet, HandbookSpreads, IAimTarget, Page
- used by: BuildCrewManual, HandbookArrow
- placed: prefabs Decor_CrewManual; SampleScene via Decor_CrewManual
- docs: SYSTEM_MAP.md:591 2026-11-29 — Crew handbook (code)
- worklog: WORKLOG.md:1459 2026-11-29 04:00 (UTC+3) — SefaSelim (Claude Code) — branch v0.22-autopilot-wheel — Merge mby-merge_birleştirm | WORKLOG.md:1560 2026-11-29 06:52 (UTC+3) — SefaSelim (Claude Code) — branch v0.24-tutorial-torpedo-helm — Word gap, DÜMEN, han | WORKLOG.md:2723 2026-12-08 19:16 (UTC+3) — Turan (Claude Code) — branch v0.35-turan_dortOyuncuLobi — merge origin/v0.34-mby_op
- last commit: 2026-11-29

### CrewHandbookConfig — `Assets/Scripts/Handbook/CrewHandbookConfig.cs` (56 l, ~604 tok, rank 19.9)
Tuning and pages of the crew handbook (MAIN_GDD: Mürettebat el kitabı). The pages are filled from Source~/pages.json by BuildCrewManual (running it again overwrites the page list, not the tuning).
- types: CrewHandbookConfig (ScriptableObject), Page (struct) · ns UnderPressure.Handbook
- used by: BuildCrewManual, CrewHandbook, CrewPanel, HandbookLogic, HandbookSheet, InGameSettings, LobbyOperationFolder, MainMenuController, MenuAudio
- docs: SYSTEM_MAP.md:591 2026-11-29 — Crew handbook (code) | CURRENT_STATE.md:686 2026-12-08: lobby operation picker (branch v0.35-turan_dortOyuncuLobi)
- worklog: WORKLOG.md:1459 2026-11-29 04:00 (UTC+3) — SefaSelim (Claude Code) — branch v0.22-autopilot-wheel — Merge mby-merge_birleştirm | WORKLOG.md:1687 2026-11-29 06:37 (UTC+3) — Mahmut Berk Yaman (Claude Code) — branch v0.22-autopilot-wheel — Talking R-48 radio | WORKLOG.md:2563 2026-12-08 19:05 (UTC+3) — Turan (Claude Code) — branch v0.35-turan_dortOyuncuLobi — lobby operation picker be
- last commit: 2026-11-29

### HandbookArrow — `Assets/Scripts/Handbook/HandbookArrow.cs` (101 l, ~1028 tok, rank 0.7)
A faded red page arrow lying in a page's outer margin (MAIN_GDD: Mürettebat el kitabı): aimed with the crosshair it brightens, a left click turns the page. Built and shown by CrewHandbook.
- types: HandbookArrow (MonoBehaviour) · ns UnderPressure.Handbook
- uses: AimTriggerBox, CrewHandbook, IAimTarget
- used by: CrewHandbook
- docs: SYSTEM_MAP.md:591 2026-11-29 — Crew handbook (code)
- worklog: WORKLOG.md:1435 2026-11-29 03:13 (UTC+3) — Mahmut Berk Yaman (Claude Code) — branch v0.21-merge — Handbook opens, pages fold o | WORKLOG.md:1459 2026-11-29 04:00 (UTC+3) — SefaSelim (Claude Code) — branch v0.22-autopilot-wheel — Merge mby-merge_birleştirm
- last commit: 2026-11-29

### HandbookSheet — `Assets/Scripts/Handbook/HandbookSheet.cs` (230 l, ~2410 tok, rank 0.9)
The shape of one sheet of paper hinged at the book's gutter: a grid of points in the book's local space (x out from the gutter to the right, y up, z toward the far edge), flat or bent by PageCurl.
- types: HandbookSheet, HandbookFace · ns UnderPressure.Handbook
- uses: CrewHandbookConfig, Flipbook, Page, PageCurl
- used by: CrewHandbook
- docs: SYSTEM_MAP.md:591 2026-11-29 — Crew handbook (code)
- worklog: WORKLOG.md:1435 2026-11-29 03:13 (UTC+3) — Mahmut Berk Yaman (Claude Code) — branch v0.21-merge — Handbook opens, pages fold o | WORKLOG.md:1459 2026-11-29 04:00 (UTC+3) — SefaSelim (Claude Code) — branch v0.22-autopilot-wheel — Merge mby-merge_birleştirm
- last commit: 2026-11-29

### HandbookLogic — `Assets/Scripts/Handbook/Logic/HandbookLogic.cs` (65 l, ~794 tok, rank 1.8)
Which pages lie open (MAIN_GDD: Mürettebat el kitabı). Pages are listed in order, two per spread: page 2·s on the left and 2·s + 1 on the right. An odd page count leaves the last right side empty.
- types: HandbookSpreads, PageCurl, Flipbook · ns UnderPressure.Handbook.Logic
- uses: Page
- used by: CrewHandbook, HandbookSheet, HandbookTests
- docs: SYSTEM_MAP.md:591 2026-11-29 — Crew handbook (code)
- worklog: WORKLOG.md:1435 2026-11-29 03:13 (UTC+3) — Mahmut Berk Yaman (Claude Code) — branch v0.21-merge — Handbook opens, pages fold o
- last commit: 2026-11-29

### HydrophoneAudio — `Assets/Scripts/Hydrophone/HydrophoneAudio.cs` (137 l, ~1578 tok, rank 0.7)
What the hydrophone's headset plays (MAIN_GDD › Hidrofon), made in code like RadioAudio, no audio files: a heavy sea bed (deep rumble and hiss with a slow swell), a sonar ping every few seconds with its echo, and with a contact th…
- types: HydrophoneAudio (MonoBehaviour) · ns UnderPressure.Hydrophone
- uses: Source
- used by: HydrophonePresenter
- docs: SYSTEM_MAP.md:792 2026-12-15 — Radar room hydrophone, muffled sound, fire station gauge
- worklog: WORKLOG.md:2723 2026-12-08 19:16 (UTC+3) — Turan (Claude Code) — branch v0.35-turan_dortOyuncuLobi — merge origin/v0.34-mby_op
- last commit: 2026-12-15

### HydrophonePresenter — `Assets/Scripts/Hydrophone/HydrophonePresenter.cs` (403 l, ~4888 tok, rank 1.1)
Everything the players see and hear of the hydrophone (MAIN_GDD › Hidrofon), on every peer: the headset leaves its hook while worn;
- types: HydrophonePresenter (MonoBehaviour) · ns UnderPressure.Hydrophone
- uses: AudioMuffle, Contact, GameSettings, HydrophoneAudio, HydrophoneRings, HydrophoneStation, HydrophoneTarget, PlayerMotor, Source
- used by: HydrophoneTarget · tools/tests: 1
- placed: SubmarineV2_Test x1 (Hydrophone)
- docs: SYSTEM_MAP.md:792 2026-12-15 — Radar room hydrophone, muffled sound, fire station gauge
- worklog: WORKLOG.md:2723 2026-12-08 19:16 (UTC+3) — Turan (Claude Code) — branch v0.35-turan_dortOyuncuLobi — merge origin/v0.34-mby_op
- last commit: 2026-12-15

### HydrophoneStation — `Assets/Scripts/Hydrophone/HydrophoneStation.cs` (190 l, ~2009 tok, rank 1.1)
The radar room's hydrophone (MAIN_GDD › Hidrofon): one player puts the headset on, picks a range ring with the mouse wheel and listens;
- types: HydrophoneStation (NetworkBehaviour) · ns UnderPressure.Hydrophone
- authority: server
- net: Cmd CmdWear, CmdRemove, CmdRing · SyncVar contact, heard, listenStart, powered, ring, wearer · [Server]x1
- uses: Contact, ContactKind, HydrophoneRings, PowerFuseStation, Step, TorpedoContactNet, TorpedoStation
- used by: HydrophonePresenter · tools/tests: 1
- placed: SubmarineV2_Test x1 (Hydrophone)
- docs: SYSTEM_MAP.md:792 2026-12-15 — Radar room hydrophone, muffled sound, fire station gauge
- worklog: WORKLOG.md:2723 2026-12-08 19:16 (UTC+3) — Turan (Claude Code) — branch v0.35-turan_dortOyuncuLobi — merge origin/v0.34-mby_op
- last commit: 2026-12-15

### HydrophoneTarget — `Assets/Scripts/Hydrophone/HydrophoneTarget.cs` (29 l, ~214 tok, rank 0.7)
The hanging headset under the shared crosshair: "KULAKLIK"; a click or E puts it on.
- types: HydrophoneTarget (MonoBehaviour) · ns UnderPressure.Hydrophone
- uses: HydrophonePresenter, IAimTarget
- used by: HydrophonePresenter
- docs: SYSTEM_MAP.md:792 2026-12-15 — Radar room hydrophone, muffled sound, fire station gauge
- worklog: WORKLOG.md:2723 2026-12-08 19:16 (UTC+3) — Turan (Claude Code) — branch v0.35-turan_dortOyuncuLobi — merge origin/v0.34-mby_op
- last commit: 2026-12-15

### HydrophoneRings — `Assets/Scripts/Hydrophone/Logic/HydrophoneRings.cs` (51 l, ~542 tok, rank 1.5)
The hydrophone's range rings (MAIN_GDD › Hidrofon): 0–150, 150–250, 250–500, 500–750, 750–1000 m. The wearer picks one ring with the mouse wheel;
- types: HydrophoneRings · ns UnderPressure.Hydrophone.Logic
- uses: Step
- used by: HydrophonePresenter, HydrophoneRingsTests, HydrophoneStation
- docs: SYSTEM_MAP.md:792 2026-12-15 — Radar room hydrophone, muffled sound, fire station gauge
- worklog: WORKLOG.md:2723 2026-12-08 19:16 (UTC+3) — Turan (Claude Code) — branch v0.35-turan_dortOyuncuLobi — merge origin/v0.34-mby_op
- last commit: 2026-12-15

### AimTriggerBox — `Assets/Scripts/Interaction/AimTriggerBox.cs` (56 l, ~573 tok, rank 11.8)
Fits a runtime trigger BoxCollider on a host transform around a set of meshes, so clickable model parts need no saved colliders in the FBX or the prefab.
- types: AimTriggerBox · ns UnderPressure.Interaction
- used by: CabinHandwheel, CrewButton, CrewHandbook, CrewLockersPresenter, HandbookArrow, OxygenPresenter, PeriscopePresenter, PowerFusePresenter, StationControl, TorpedoFireButton, TorpedoJoystick, WireCabinetPresenter
- docs: SYSTEM_MAP.md:227 2026-11-28 — Power cut, fuse panel and mandatory events | SYSTEM_MAP.md:312 2026-11-28 — Periscope hookup (for the programmer) | SYSTEM_MAP.md:439 2026-11-28 — Two-way radio hookup (for the programmer)
- worklog: WORKLOG.md:539 2026-11-28 07:10 (UTC+3) — Turan (Claude Code) — branch v0.7-radio-morse — Power-cut event, working fuse panel | WORKLOG.md:1260 2026-11-29 00:12 (UTC+3) — SefaSelim (Claude Code) — branch v0.18-merge — Exit handwheel, three volume handwhe | WORKLOG.md:1608 2026-11-29 09:01 (UTC+3) — SefaSelim (Claude Code) — branch v0.25-main-menu — Dimmer full-power cabin light; i
- last commit: 2026-11-28

### IAimDragTarget — `Assets/Scripts/Interaction/IAimDragTarget.cs` (26 l, ~277 tok, rank 1.3)
An IAimTarget that is held and dragged with the left mouse button instead of clicked (the helm wire cabinet's plugs).
- types: IAimDragTarget (interface, IAimTarget) · ns UnderPressure.Interaction
- uses: IAimTarget
- used by: ExitHandwheel, OxygenPumpControl, StationInteractor, TorpedoJoystickControl, VolumeHandwheel, WirePlugControl
- docs: SYSTEM_MAP.md:253 2026-11-28 — Helm wire fault (working cable puzzle) | SYSTEM_MAP.md:527 2026-11-28 — Counter-torpedo (sonar scope + helm joystick) | SYSTEM_MAP.md:567 2026-11-29 — v0.21-merge notes
- worklog: WORKLOG.md:1260 2026-11-29 00:12 (UTC+3) — SefaSelim (Claude Code) — branch v0.18-merge — Exit handwheel, three volume handwhe | WORKLOG.md:1274 2026-11-28 22:14 (UTC+3) — Turan (Claude Code) — branch v0.19-sonar-torpedo — Counter-torpedo: sonar crosshair | WORKLOG.md:1367 2026-11-29 01:44 (UTC+3) — SefaSelim (Claude Code) — branch v0.21-merge — Merge v0.19 + v0.20; wheels around t
- last commit: 2026-11-28

### IAimTarget — `Assets/Scripts/Interaction/IAimTarget.cs` (28 l, ~256 tok, rank 26.5)
Something the local player's centre crosshair can aim at and left-click (the fuse panel's door and fuses).
- types: IAimTarget (interface) · ns UnderPressure.Interaction
- used by: CabinHandwheel, CrewButton, CrewHandbook, FuseControl, HandbookArrow, HydrophoneTarget, IAimDragTarget, IHandsFullTarget, LockerDoorTarget, PeriscopeControl, StationInteractor, TorpedoFireButton
- docs: SYSTEM_MAP.md:227 2026-11-28 — Power cut, fuse panel and mandatory events | SYSTEM_MAP.md:591 2026-11-29 — Crew handbook (code) | SYSTEM_MAP.md:605 2026-11-29 — Recorded cabin sound (PS1 pack)
- worklog: WORKLOG.md:1260 2026-11-29 00:12 (UTC+3) — SefaSelim (Claude Code) — branch v0.18-merge — Exit handwheel, three volume handwhe | WORKLOG.md:1294 2026-11-28 22:54 (UTC+3) — Turan (Claude Code) — branch v0.19-sonar-torpedo — Counter-torpedo: torpedoes only  | WORKLOG.md:1608 2026-11-29 09:01 (UTC+3) — SefaSelim (Claude Code) — branch v0.25-main-menu — Dimmer full-power cabin light; i
- last commit: 2026-11-28

### IHandsFullTarget — `Assets/Scripts/Interaction/IHandsFullTarget.cs` (11 l, ~92 tok, rank 0.9)
An IAimTarget that can still be used while the player carries something with both hands (the empty bracket of a fire station). Everything else is off then (handsFull).
- types: IHandsFullTarget (interface, IAimTarget) · ns UnderPressure.Interaction
- uses: IAimTarget
- used by: FireExtinguisherTarget, StationInteractor
- docs: SYSTEM_MAP.md:760 2026-12-13 — Fire extinguisher
- worklog: WORKLOG.md:2723 2026-12-08 19:16 (UTC+3) — Turan (Claude Code) — branch v0.35-turan_dortOyuncuLobi — merge origin/v0.34-mby_op
- last commit: 2026-12-13

### Detent — `Assets/Scripts/Interaction/Logic/Detent.cs` (21 l, ~218 tok, rank 4.2)
A lever that sits in notches: it clings to the nearest one and jumps across the middle.
- types: Detent · ns UnderPressure.Interaction.Logic
- used by: HelmFeel, MechanicalLogicTests
- docs: SYSTEM_MAP.md:779 2026-12-13 — Captain's room of the new boat (helm)
- worklog: WORKLOG.md:2723 2026-12-08 19:16 (UTC+3) — Turan (Claude Code) — branch v0.35-turan_dortOyuncuLobi — merge origin/v0.34-mby_op
- last commit: 2026-12-14

### DoorMask — `Assets/Scripts/Interaction/Logic/DoorMask.cs` (17 l, ~170 tok, rank 9.5)
Up to eight doors, open or closed, in one byte: bit n = door n (counted from 0) is open.
- types: DoorMask · ns UnderPressure.Interaction.Logic
- used by: CrewLockers, MechanicalLogicTests
- docs: SYSTEM_MAP.md:806 2026-12-15 — Crew lockers (Yatakhane)
- worklog: WORKLOG.md:2723 2026-12-08 19:16 (UTC+3) — Turan (Claude Code) — branch v0.35-turan_dortOyuncuLobi — merge origin/v0.34-mby_op
- last commit: 2026-12-15

### EndStop — `Assets/Scripts/Interaction/Logic/EndStop.cs` (33 l, ~305 tok, rank 0.6)
Tells when a control runs onto the end of its travel, once per arrival: it must come back by a margin before the stop counts again, so a hand pressing against it does not knock on and on.
- types: EndStop (struct) · ns UnderPressure.Interaction.Logic
- uses: Step
- used by: CrewLockersPresenter, HelmFeel, MechanicalLogicTests
- docs: SYSTEM_MAP.md:779 2026-12-13 — Captain's room of the new boat (helm)
- worklog: WORKLOG.md:2723 2026-12-08 19:16 (UTC+3) — Turan (Claude Code) — branch v0.35-turan_dortOyuncuLobi — merge origin/v0.34-mby_op
- last commit: 2026-12-14

### LampGlow — `Assets/Scripts/Interaction/Logic/LampGlow.cs` (20 l, ~191 tok, rank 0.8)
A small filament lamp: warms up fast, keeps a glow for a moment when it goes out.
- types: LampGlow · ns UnderPressure.Interaction.Logic
- uses: Step
- used by: MechanicalLogicTests, SonarCompass
- docs: SYSTEM_MAP.md:779 2026-12-13 — Captain's room of the new boat (helm)
- worklog: WORKLOG.md:2723 2026-12-08 19:16 (UTC+3) — Turan (Claude Code) — branch v0.35-turan_dortOyuncuLobi — merge origin/v0.34-mby_op
- last commit: 2026-12-14

### MechanicalSpring — `Assets/Scripts/Interaction/MechanicalSpring.cs` (44 l, ~373 tok, rank 0.8)
The weight of a steel control: it trails the hand a little and settles in its place. Runs in small steps, so it moves the same at 30 and 144 frames per second.
- types: MechanicalSpring · ns UnderPressure.Interaction
- uses: SecondOrderDynamics, Step
- used by: CrewLockersPresenter, HelmFeel
- docs: SYSTEM_MAP.md:779 2026-12-13 — Captain's room of the new boat (helm) | SYSTEM_MAP.md:806 2026-12-15 — Crew lockers (Yatakhane)
- worklog: WORKLOG.md:2723 2026-12-08 19:16 (UTC+3) — Turan (Claude Code) — branch v0.35-turan_dortOyuncuLobi — merge origin/v0.34-mby_op
- last commit: 2026-12-14

### ModelPart — `Assets/Scripts/Interaction/ModelPart.cs` (26 l, ~232 tok, rank 10.3)
Finds the parts a mechanic moves by their names in the model (the names are the contract with the 3D side).
- types: ModelPart · ns UnderPressure.Interaction
- used by: CrewLockers, CrewLockersPresenter, HelmAudio, HelmLever, HelmLeverReadout, SonarCompass · tools/tests: 2
- docs: SYSTEM_MAP.md:779 2026-12-13 — Captain's room of the new boat (helm)
- worklog: WORKLOG.md:2723 2026-12-08 19:16 (UTC+3) — Turan (Claude Code) — branch v0.35-turan_dortOyuncuLobi — merge origin/v0.34-mby_op
- last commit: 2026-12-14

### DefeatAudio — `Assets/Scripts/Intro/DefeatAudio.cs` (177 l, ~2000 tok, rank 0.6)
Sound of the defeat ending (MAIN_GDD › Kötü son): the PS1 pack's hull sounds for the dying boat (groans, steel strain, rivets, a distant boom, the metal screech, the steam hiss), a muffled alarm, a deep pressure rumble, the sonar'…
- types: DefeatAudio (MonoBehaviour) · ns UnderPressure.Intro
- uses: AudioChannel, AudioLevels, DefeatConfig, PackClips, Source
- used by: DefeatDirector
- docs: SYSTEM_MAP.md:696 2026-11-29 — Defeat ending "Sessizlik"
- worklog: WORKLOG.md:1818 2026-11-29 07:00 (UTC+3) — Turan (Claude Code) — branch v0.23-ps1-sound — Defeat ending "Sessizlik" (WIP, not 
- last commit: 2026-11-29

### DefeatConfig — `Assets/Scripts/Intro/DefeatConfig.cs` (49 l, ~598 tok, rank 1.9)
Tuning for the defeat ending "Sessizlik" (MAIN_GDD › Kötü son): five shots after the oxygen cylinders burst or the boat is torpedoed, then the black PROJECT SILENT card, which stays.
- types: DefeatConfig (ScriptableObject) · ns UnderPressure.Intro
- uses: IntroConfig, VoiceLine
- used by: DefeatAudio, DefeatDirector, DefeatStage, DefeatTrackScreen · tools/tests: 1
- docs: SYSTEM_MAP.md:696 2026-11-29 — Defeat ending "Sessizlik"
- worklog: WORKLOG.md:1818 2026-11-29 07:00 (UTC+3) — Turan (Claude Code) — branch v0.23-ps1-sound — Defeat ending "Sessizlik" (WIP, not  | WORKLOG.md:1916 2026-11-29 10:21 (UTC+3) — SefaSelim (Claude Code) — branch v0.28-merge — Ending radio lines: WIN_00–01 (victo
- last commit: 2026-11-29

### DefeatDirector — `Assets/Scripts/Intro/DefeatDirector.cs` (484 l, ~5565 tok, rank 0.8)
The defeat ending "Sessizlik" (MAIN_GDD › Kötü son), played on every peer when the run is lost: the oxygen cylinders burst (OxygenStation.Exploded) or the boat is torpedoed and sinks (TorpedoStation.Sunk).
- types: DefeatDirector (MonoBehaviour), ShotId (enum) · ns UnderPressure.Intro
- authority: presentation
- uses: AudioChannel, AudioLevels, Cause, Cue, DefeatAudio, DefeatConfig, DefeatStage, DefeatTrackScreen, EndingRun, GameFlow, IntroConfig, IntroTimeline +12
- used by: GameMusic, OutroDirector · tools/tests: 1
- placed: SampleScene x1 (Defeat)
- docs: SYSTEM_MAP.md:696 2026-11-29 — Defeat ending "Sessizlik" | CURRENT_STATE.md:637 2026-11-29 10:44 (UTC+3) — In-game music
- worklog: WORKLOG.md:1818 2026-11-29 07:00 (UTC+3) — Turan (Claude Code) — branch v0.23-ps1-sound — Defeat ending "Sessizlik" (WIP, not  | WORKLOG.md:1825 2026-11-29 08:19 (UTC+3) — Turan (Claude Code) — branch v0.23-ps1-sound — Defeat ending "Sessizlik" finished a | WORKLOG.md:1840 2026-11-29 09:35 (UTC+3) — SefaSelim (Claude Code) — branch v0.28-merge — Merge v0.26-handbook-sunum and v0.27
- last commit: 2026-11-29

### DefeatStage — `Assets/Scripts/Intro/DefeatStage.cs` (398 l, ~4684 tok, rank 0.7)
The defeat ending's set (MAIN_GDD › Kötü son): the cabin losing its lamps under a turning red alarm light, the cause in the cabin (oxygen: steam and sparks at the cylinders;
- types: DefeatStage (MonoBehaviour), Cause (enum) · ns UnderPressure.Intro
- authority: local
- uses: DefeatConfig, Spot
- used by: DefeatDirector
- docs: SYSTEM_MAP.md:696 2026-11-29 — Defeat ending "Sessizlik"
- worklog: WORKLOG.md:2045 2026-11-29 11:40 (UTC+3) — SefaSelim (Claude Code) — branch v0.30-window-culling — Window culling: top-down pi | WORKLOG.md:2563 2026-12-08 19:05 (UTC+3) — Turan (Claude Code) — branch v0.35-turan_dortOyuncuLobi — lobby operation picker be | WORKLOG.md:2723 2026-12-08 19:16 (UTC+3) — Turan (Claude Code) — branch v0.35-turan_dortOyuncuLobi — merge origin/v0.34-mby_op
- last commit: 2026-11-29

### DefeatTrackScreen — `Assets/Scripts/Intro/DefeatTrackScreen.cs` (283 l, ~3266 tok, rank 0.7)
Shot 3 of the defeat ending (MAIN_GDD › Kötü son): the U.S. Navy's green phosphor tracking screen, in the opening's dossier and sonar style.
- types: DefeatTrackScreen (MonoBehaviour), Typed · ns UnderPressure.Intro
- uses: DefeatConfig, Line
- used by: DefeatDirector, RadioModule, RadioModuleTests, RadioSonarPresenter, RadioSonarStation
- docs: SYSTEM_MAP.md:696 2026-11-29 — Defeat ending "Sessizlik"
- worklog: WORKLOG.md:1818 2026-11-29 07:00 (UTC+3) — Turan (Claude Code) — branch v0.23-ps1-sound — Defeat ending "Sessizlik" (WIP, not  | WORKLOG.md:1825 2026-11-29 08:19 (UTC+3) — Turan (Claude Code) — branch v0.23-ps1-sound — Defeat ending "Sessizlik" finished a
- last commit: 2026-11-29

### EndingRun — `Assets/Scripts/Intro/EndingRun.cs` (177 l, ~2095 tok, rank 1.6)
What both endings do to the running game (MAIN_GDD › Zafer finali, Kötü son): the server ends the run (forced events held, the oxygen and torpedo stations stopped, so nothing restarts the scene) and this peer puts the game away (c…
- types: EndingRun · ns UnderPressure.Intro
- uses: AudioLevels, CharacterShadowLight, InGameSettings, InviteOverlay, MandatoryEventDirector, OutroConfig, OutroLookAt, OxygenPresenter, OxygenStation, PeriscopePresenter, PlayerInteractor, PlayerMotor +3
- used by: DefeatDirector, FireExtinguisherPresenter, GameMusic, OutroDirector, PlayerMotor, WindowCulling
- docs: SYSTEM_MAP.md:696 2026-11-29 — Defeat ending "Sessizlik" | CURRENT_STATE.md:623 2026-11-29 08:19 (UTC+3) — Defeat ending "Sessizlik" | CURRENT_STATE.md:637 2026-11-29 10:44 (UTC+3) — In-game music
- worklog: WORKLOG.md:1825 2026-11-29 08:19 (UTC+3) — Turan (Claude Code) — branch v0.23-ps1-sound — Defeat ending "Sessizlik" finished a | WORKLOG.md:2016 2026-11-29 11:27 (UTC+3) — SefaSelim (Claude Code) — branch v0.30-window-culling — Window (portal) culling for | WORKLOG.md:2723 2026-12-08 19:16 (UTC+3) — Turan (Claude Code) — branch v0.35-turan_dortOyuncuLobi — merge origin/v0.34-mby_op
- last commit: 2026-12-08

### IntroAudio — `Assets/Scripts/Intro/IntroAudio.cs` (141 l, ~1636 tok, rank 0.7)
Synthesised sounds of the opening intro, made like the radio's (no audio files): a low drone, the medal's metal swell and ping, terminal ticks, the CRT power-on whine, sonar pings and the title hit. 2D, local only.
- types: IntroAudio (MonoBehaviour) · ns UnderPressure.Intro
- authority: local
- uses: AudioChannel, AudioLevels
- used by: IntroDirector
- docs: SYSTEM_MAP.md:365 2026-11-28 — Opening intro
- worklog: WORKLOG.md:842 2026-11-28 14:25 (UTC+3) — Turan (Claude Code) — branch v0.14-intro — Opening intro "PROJECT SILENT" | WORKLOG.md:1260 2026-11-29 00:12 (UTC+3) — SefaSelim (Claude Code) — branch v0.18-merge — Exit handwheel, three volume handwhe
- last commit: 2026-11-29

### IntroConfig — `Assets/Scripts/Intro/IntroConfig.cs` (99 l, ~1150 tok, rank 33.8)
Tuning and asset links for the opening intro (MAIN_GDD › Açılış introsu). Built by Under Pressure/Setup/Intro; every value can be changed in the asset.
- types: IntroConfig (ScriptableObject), VoiceLine · ns UnderPressure.Intro
- used by: DefeatConfig, DefeatDirector, IntroDirector, IntroScreens, OutroConfig, OutroDirector · tools/tests: 2
- docs: SYSTEM_MAP.md:365 2026-11-28 — Opening intro | CURRENT_STATE.md:299 2026-11-28 — Opening intro ("PROJECT SILENT") | CURRENT_STATE.md:339 2026-11-28: Revised crew model in game and intro; one shadow per character
- worklog: WORKLOG.md:1840 2026-11-29 09:35 (UTC+3) — SefaSelim (Claude Code) — branch v0.28-merge — Merge v0.26-handbook-sunum and v0.27 | WORKLOG.md:1861 2026-11-29 09:38 (UTC+3) — SefaSelim (Claude Code) — branch v0.28-merge — Danger marker more transparent | WORKLOG.md:1893 2026-11-29 10:01 (UTC+3) — SefaSelim (Claude Code) — branch v0.28-merge — No top status line; intro and tutori
- last commit: 2026-11-29

### IntroDirector — `Assets/Scripts/Intro/IntroDirector.cs` (739 l, ~8233 tok, rank 1.3)
The opening intro (MAIN_GDD › Açılış introsu), played once per launch before the game hosts: 0 medal on black, 1 dossier screen, 2 map screen, 3 the submarine outside, 4 the two agents in the cabin, 5 the sonar booting, 6 the game…
- types: IntroDirector (MonoBehaviour), ShotId (enum) · ns UnderPressure.Intro
- authority: local
- uses: AudioChannel, AudioLevels, CharacterShadowLight, IntroAudio, IntroConfig, IntroScreens, IntroTimeline, Shot, Spot, Voice, VoiceLine
- used by: GameFlow, GameMusic, UPNetworkManager · tools/tests: 1
- placed: SampleScene x1 (Intro)
- docs: SYSTEM_MAP.md:365 2026-11-28 — Opening intro | SYSTEM_MAP.md:395 2026-11-28: Character shadow from one light | CURRENT_STATE.md:306 2026-11-28 — Merge v0.14-intro into v0.13-merge | CURRENT_STATE.md:637 2026-11-29 10:44 (UTC+3) — In-game music
- worklog: WORKLOG.md:1893 2026-11-29 10:01 (UTC+3) — SefaSelim (Claude Code) — branch v0.28-merge — No top status line; intro and tutori | WORKLOG.md:1948 2026-11-29 10:44 (UTC+3) — Turan (Claude Code) — branch v0.28-merge — In-game background music with a beat-cut | WORKLOG.md:1988 2026-11-29 11:09 (UTC+3) — Turan (Claude Code) — branch v0.29-menu-music — Merge the new v0.28-merge commits i
- last commit: 2026-11-29

### IntroScreens — `Assets/Scripts/Intro/IntroScreens.cs` (856 l, ~11125 tok, rank 0.8)
The intro's screen-space overlay (MAIN_GDD › Açılış introsu): the medal title and loading line, the green phosphor dossier and map screens, the sonar boot, the game title, letterbox bars, the black fade and the skip hint.
- types: IntroScreens (MonoBehaviour), Typed · ns UnderPressure.Intro
- uses: GameSettings, IntroConfig, Line
- used by: IntroDirector, RadioModule, RadioModuleTests, RadioSonarPresenter, RadioSonarStation
- docs: SYSTEM_MAP.md:365 2026-11-28 — Opening intro | CURRENT_STATE.md:315 2026-11-28 — Intro voice-over and subtitles
- worklog: WORKLOG.md:1260 2026-11-29 00:12 (UTC+3) — SefaSelim (Claude Code) — branch v0.18-merge — Exit handwheel, three volume handwhe | WORKLOG.md:1576 2026-11-29 08:23 (UTC+3) — SefaSelim (Claude Code) — branch v0.25-main-menu — Main menu, settings, credits; ex | WORKLOG.md:1893 2026-11-29 10:01 (UTC+3) — SefaSelim (Claude Code) — branch v0.28-merge — No top status line; intro and tutori
- last commit: 2026-11-29

### IntroTimeline — `Assets/Scripts/Intro/Logic/IntroTimeline.cs` (120 l, ~1036 tok, rank 1.3)
Pure timing of the opening intro (MAIN_GDD › Açılış introsu): a row of shots with lengths, the current shot and its local time, skipping, and a single "finished" moment. No Unity references, so it is unit tested.
- types: IntroTimeline · ns UnderPressure.Intro.Logic
- uses: Shot
- used by: DefeatDirector, IntroDirector, IntroTimelineTests, OutroDirector
- docs: SYSTEM_MAP.md:365 2026-11-28 — Opening intro | SYSTEM_MAP.md:679 2026-11-29 — Victory finale "Güvenli sular" | SYSTEM_MAP.md:696 2026-11-29 — Defeat ending "Sessizlik"
- worklog: WORKLOG.md:842 2026-11-28 14:25 (UTC+3) — Turan (Claude Code) — branch v0.14-intro — Opening intro "PROJECT SILENT" | WORKLOG.md:1789 2026-11-29 05:08 (UTC+3) — Turan (Claude Code) — branch v0.23-ps1-sound — Victory finale "Güvenli sular"
- last commit: 2026-11-28

### OutroAudio — `Assets/Scripts/Intro/OutroAudio.cs` (351 l, ~3497 tok, rank 0.7)
Synthesised sound of the victory finale (MAIN_GDD › Zafer finali), made like the opening's (no audio files except the strap creak from the PS1 pack): three beds (open-air wind, near water, the engine) and the cues the shot plan na…
- types: OutroAudio (MonoBehaviour) · ns UnderPressure.Intro
- uses: AudioChannel, AudioLevels, Source
- used by: OutroDirector
- docs: SYSTEM_MAP.md:679 2026-11-29 — Victory finale "Güvenli sular"
- worklog: WORKLOG.md:1789 2026-11-29 05:08 (UTC+3) — Turan (Claude Code) — branch v0.23-ps1-sound — Victory finale "Güvenli sular"
- last commit: 2026-11-29

### OutroConfig — `Assets/Scripts/Intro/OutroConfig.cs` (94 l, ~1214 tok, rank 1.6)
Tuning and asset links for the victory finale "Güvenli sular" (MAIN_GDD › Zafer finali): four shots after the boat breaks the surface, then the black PROJECT SILENT card that stays up. Built by Under Pressure/Setup/Outro;
- types: OutroConfig (ScriptableObject) · ns UnderPressure.Intro
- uses: IntroConfig, VoiceLine
- used by: DefeatDirector, EndingRun, OutroDirector, OutroScreens, OutroStage · tools/tests: 1
- docs: SYSTEM_MAP.md:679 2026-11-29 — Victory finale "Güvenli sular" | CURRENT_STATE.md:614 2026-11-29 05:08 (UTC+3) — Victory finale "Güvenli sular"
- worklog: WORKLOG.md:1807 2026-11-29 06:11 (UTC+3) — Turan (Claude Code) — branch v0.23-ps1-sound — Finale: water on the lens instead of | WORKLOG.md:1818 2026-11-29 07:00 (UTC+3) — Turan (Claude Code) — branch v0.23-ps1-sound — Defeat ending "Sessizlik" (WIP, not  | WORKLOG.md:1916 2026-11-29 10:21 (UTC+3) — SefaSelim (Claude Code) — branch v0.28-merge — Ending radio lines: WIN_00–01 (victo
- last commit: 2026-11-29

### OutroDirector — `Assets/Scripts/Intro/OutroDirector.cs` (548 l, ~6483 tok, rank 1.3)
The victory finale "Güvenli sular" (MAIN_GDD › Zafer finali), played on every peer the moment the submarine breaks the surface in safe Soviet waters (SubmarineDrive.surfaced): 0 the water line (sail awash, the water runs off), 1 t…
- types: OutroDirector (MonoBehaviour), ShotId (enum) · ns UnderPressure.Intro
- authority: presentation
- uses: AudioChannel, AudioLevels, DefeatDirector, EndingRun, GameFlow, IntroConfig, IntroTimeline, OutroAudio, OutroConfig, OutroLookAt, OutroScreens, OutroStage +8
- used by: DefeatDirector, FireExtinguisherPresenter, GameMusic, PlayerMotor · tools/tests: 1
- placed: SampleScene x1 (Outro)
- docs: SYSTEM_MAP.md:679 2026-11-29 — Victory finale "Güvenli sular" | SYSTEM_MAP.md:696 2026-11-29 — Defeat ending "Sessizlik" | CURRENT_STATE.md:614 2026-11-29 05:08 (UTC+3) — Victory finale "Güvenli sular" | CURRENT_STATE.md:637 2026-11-29 10:44 (UTC+3) — In-game music
- worklog: WORKLOG.md:1840 2026-11-29 09:35 (UTC+3) — SefaSelim (Claude Code) — branch v0.28-merge — Merge v0.26-handbook-sunum and v0.27 | WORKLOG.md:1948 2026-11-29 10:44 (UTC+3) — Turan (Claude Code) — branch v0.28-merge — In-game background music with a beat-cut | WORKLOG.md:2723 2026-12-08 19:16 (UTC+3) — Turan (Claude Code) — branch v0.35-turan_dortOyuncuLobi — merge origin/v0.34-mby_op
- last commit: 2026-11-29

### OutroLookAt — `Assets/Scripts/Intro/OutroLookAt.cs` (31 l, ~271 tok, rank 5.4)
Turns a finale stand-in's head toward a point through the Humanoid look-at IK (shot 3 of the victory finale: the sonar man lifts his head and the two comrades look at each other). Sits next to the Animator;
- types: OutroLookAt (MonoBehaviour) · ns UnderPressure.Intro
- used by: DefeatDirector, EndingRun, OutroDirector
- docs: SYSTEM_MAP.md:679 2026-11-29 — Victory finale "Güvenli sular"
- worklog: WORKLOG.md:1789 2026-11-29 05:08 (UTC+3) — Turan (Claude Code) — branch v0.23-ps1-sound — Victory finale "Güvenli sular"
- last commit: 2026-11-29

### OutroScreens — `Assets/Scripts/Intro/OutroScreens.cs` (229 l, ~2369 tok, rank 0.7)
Screen-space overlay of the victory finale (MAIN_GDD › Zafer finali): cinema bars, the Turkish subtitle just above the bottom bar (PT Mono), the lens with sea water on it in shot 1 (the shot drawn through the lens-water material),…
- types: OutroScreens (MonoBehaviour) · ns UnderPressure.Intro
- uses: OutroConfig
- used by: DefeatDirector, OutroDirector
- docs: SYSTEM_MAP.md:679 2026-11-29 — Victory finale "Güvenli sular"
- worklog: WORKLOG.md:1789 2026-11-29 05:08 (UTC+3) — Turan (Claude Code) — branch v0.23-ps1-sound — Victory finale "Güvenli sular" | WORKLOG.md:1807 2026-11-29 06:11 (UTC+3) — Turan (Claude Code) — branch v0.23-ps1-sound — Finale: water on the lens instead of
- last commit: 2026-11-29

### OutroStage — `Assets/Scripts/Intro/OutroStage.cs` (582 l, ~7164 tok, rank 0.7)
The victory finale's set (MAIN_GDD › Zafer finali): the open sea at a leaden dawn built around the fixed submarine (a radial wave mesh, the dawn sky, a low sun), the water running off the sail, the webbing strap and buckle on the…
- types: OutroStage (MonoBehaviour) · ns UnderPressure.Intro
- authority: local
- uses: FishCruisers, FishSchool, JellyfishField, OutroConfig, ScatterField
- used by: OutroDirector
- docs: SYSTEM_MAP.md:679 2026-11-29 — Victory finale "Güvenli sular"
- worklog: WORKLOG.md:1789 2026-11-29 05:08 (UTC+3) — Turan (Claude Code) — branch v0.23-ps1-sound — Victory finale "Güvenli sular"
- last commit: 2026-11-29

### CrewLockers — `Assets/Scripts/Lockers/CrewLockers.cs` (65 l, ~708 tok, rank 1.1)
The berthing room's four personal lockers (MAIN_GDD › Dolaplar): any player opens or closes any door. There is nothing to take; it is the crew's own corner of the boat.
- types: CrewLockers (NetworkBehaviour) · ns UnderPressure.Lockers
- authority: server
- net: Cmd CmdSet · SyncVar open
- uses: DoorMask, ModelPart
- used by: CrewLockersPresenter · tools/tests: 1
- placed: SubmarineV2_Test x1 (CrewLockers)
- docs: SYSTEM_MAP.md:806 2026-12-15 — Crew lockers (Yatakhane)
- worklog: WORKLOG.md:2723 2026-12-08 19:16 (UTC+3) — Turan (Claude Code) — branch v0.35-turan_dortOyuncuLobi — merge origin/v0.34-mby_op
- last commit: 2026-12-15

### CrewLockersPresenter — `Assets/Scripts/Lockers/CrewLockersPresenter.cs` (227 l, ~2429 tok, rank 1.1)
What the players see, hear and press at the crew lockers (MAIN_GDD › Dolaplar), on every peer: E or a click opens and closes the door under the crosshair.
- types: CrewLockersPresenter (MonoBehaviour), Door · ns UnderPressure.Lockers
- uses: AimTriggerBox, CabinSoundConfig, CrewLockers, EndStop, LockerDoorTarget, MechanicalSpring, ModelPart, PackClips, PlayerMotor, Step
- used by: LockerDoorTarget · tools/tests: 1
- placed: SubmarineV2_Test x1 (CrewLockers)
- docs: SYSTEM_MAP.md:169 2026-11-28 — Fuse panel hookup (for the programmer) | SYSTEM_MAP.md:227 2026-11-28 — Power cut, fuse panel and mandatory events | SYSTEM_MAP.md:806 2026-12-15 — Crew lockers (Yatakhane) | CURRENT_STATE.md:692 2026-12-08: SubmarineV2 Phase A second pass (test scene only, branch v0.34-mby_openToWork) | CURRENT_STATE.md:756 2026-12-15: Yatakhane crew lockers open with E (branch v0.42-mby_yatakhanePhaseB)
- worklog: WORKLOG.md:2723 2026-12-08 19:16 (UTC+3) — Turan (Claude Code) — branch v0.35-turan_dortOyuncuLobi — merge origin/v0.34-mby_op
- last commit: 2026-12-15

### LockerDoorTarget — `Assets/Scripts/Lockers/LockerDoorTarget.cs` (29 l, ~234 tok, rank 0.8)
A locker under the shared crosshair: its door leaf, or the opening the closed door covers.
- types: LockerDoorTarget (MonoBehaviour) · ns UnderPressure.Lockers
- uses: CrewLockersPresenter, IAimTarget
- used by: CrewLockersPresenter
- docs: SYSTEM_MAP.md:806 2026-12-15 — Crew lockers (Yatakhane)
- worklog: WORKLOG.md:2723 2026-12-08 19:16 (UTC+3) — Turan (Claude Code) — branch v0.35-turan_dortOyuncuLobi — merge origin/v0.34-mby_op
- last commit: 2026-12-15

### CrewButton — `Assets/Scripts/Menu/CrewButton.cs` (118 l, ~1252 tok, rank 0.8)
The crew push button on the aft door, under the volume wheels (MAIN_GDD › Oyuncular ve bağlantı, user 2026-11-29: one button, built like the torpedo fire button in another colour): aim and left-click;
- types: CrewButton (MonoBehaviour) · ns UnderPressure.Menu
- authority: local
- uses: AimTriggerBox, CrewPanel, IAimTarget, MainMenuConfig, Mode, Puzzle, TutorialConfig, TutorialDirector
- used by: - · tools/tests: 1
- placed: SampleScene x1 (Crew_Button)
- docs: SYSTEM_MAP.md:605 2026-11-29 — Recorded cabin sound (PS1 pack)
- worklog: WORKLOG.md:1627 2026-11-29 09:16 (UTC+3) — SefaSelim (Claude Code) — branch v0.25-main-menu — One crew button, built like the  | WORKLOG.md:1902 2026-11-29 10:13 (UTC+3) — SefaSelim (Claude Code) — branch v0.28-merge — Tutorial: last lesson points at the  | WORKLOG.md:2723 2026-12-08 19:16 (UTC+3) — Turan (Claude Code) — branch v0.35-turan_dortOyuncuLobi — merge origin/v0.34-mby_op
- last commit: 2026-11-29

### CrewPanel — `Assets/Scripts/Menu/CrewPanel.cs` (781 l, ~9569 tok, rank 2.0)
The cabin's crew terminal (MAIN_GDD › Oyuncular ve bağlantı, user 2026-11-29): opened by the two push buttons on the aft door (or F2), styled like an old Soviet field terminal / PDA (the user's reference): a dark metal bezel with…
- types: CrewPanel (MonoBehaviour), Mode (enum), PdaTab (MenuFocusable), PdaButton (MenuFocusable), FriendRow (MenuFocusable) · ns UnderPressure.Menu
- uses: Cue, Friend, JoinableFriend, Line, MainMenuConfig, MenuAudio, MenuColors, MenuFocusable, MenuUI, Node, Page, Screen +3
- used by: CrewButton, GameSettings, InviteOverlay, LobbyPanel, MainMenuController, SettingsMathTests, SettingsRows, TutorialPresenter, VoiceChatSettings, VoiceInput · tools/tests: 1
- docs: SYSTEM_MAP.md:365 2026-11-28 — Opening intro | SYSTEM_MAP.md:605 2026-11-29 — Recorded cabin sound (PS1 pack) | SYSTEM_MAP.md:669 2026-11-29 — Talking radio and handbook page authoring | CURRENT_STATE.md:26 2026-11-28 — Underwater view through the forward glass | CURRENT_STATE.md:658 2026-12-07: new submarine (SubmarineV2), first 3D pass — test scene only
- worklog: WORKLOG.md:2045 2026-11-29 11:40 (UTC+3) — SefaSelim (Claude Code) — branch v0.30-window-culling — Window culling: top-down pi | WORKLOG.md:2563 2026-12-08 19:05 (UTC+3) — Turan (Claude Code) — branch v0.35-turan_dortOyuncuLobi — lobby operation picker be | WORKLOG.md:2723 2026-12-08 19:16 (UTC+3) — Turan (Claude Code) — branch v0.35-turan_dortOyuncuLobi — merge origin/v0.34-mby_op
- last commit: 2026-11-29

### GameFlow — `Assets/Scripts/Menu/GameFlow.cs` (225 l, ~2468 tok, rank 2.8)
Why the game sent the player back to the main menu (shown as a short line on the menu).
- types: ReturnReason (enum, byte), GameFlow, EndGameMessage (struct, NetworkMessage), EndGameDelay (MonoBehaviour) · ns UnderPressure.Menu
- uses: AudioLevels, GameSettings, IntroDirector, SteamLobby, UPNetworkManager
- used by: DefeatDirector, ExitHandwheel, MainMenuController, OutroDirector, OxygenStation, SteamLobby, TorpedoStation, UPNetworkManager
- docs: SYSTEM_MAP.md:605 2026-11-29 — Recorded cabin sound (PS1 pack)
- worklog: WORKLOG.md:1576 2026-11-29 08:23 (UTC+3) — SefaSelim (Claude Code) — branch v0.25-main-menu — Main menu, settings, credits; ex | WORKLOG.md:1840 2026-11-29 09:35 (UTC+3) — SefaSelim (Claude Code) — branch v0.28-merge — Merge v0.26-handbook-sunum and v0.27 | WORKLOG.md:2045 2026-11-29 11:40 (UTC+3) — SefaSelim (Claude Code) — branch v0.30-window-culling — Window culling: top-down pi
- last commit: 2026-12-08

### GameSettings — `Assets/Scripts/Menu/GameSettings.cs` (202 l, ~2331 tok, rank 3.2)
The player's settings from the main menu (MAIN_GDD › Ana menü › Ayarlar), saved on this computer (PlayerPrefs) and read by the systems they change: master volume (the listener), display (window mode, resolution, vsync, frame cap,…
- types: GameSettings · ns UnderPressure.Menu
- uses: AudioChannel, AudioLevels, MicMode, Mode, Screen, SettingsMath, Voice, VoiceChatSettings
- used by: DangerMarkersHUD, FireExtinguisherPresenter, GameFlow, HullImpactFeel, HydrophonePresenter, InGameSettings, IntroScreens, LobbyPanel, MainMenuController, MenuBackdrop, MenuWidgets, PlayerAvatar +3
- docs: SYSTEM_MAP.md:605 2026-11-29 — Recorded cabin sound (PS1 pack)
- worklog: WORKLOG.md:1576 2026-11-29 08:23 (UTC+3) — SefaSelim (Claude Code) — branch v0.25-main-menu — Main menu, settings, credits; ex | WORKLOG.md:2723 2026-12-08 19:16 (UTC+3) — Turan (Claude Code) — branch v0.35-turan_dortOyuncuLobi — merge origin/v0.34-mby_op
- last commit: 2026-12-08

### InGameSettings — `Assets/Scripts/Menu/InGameSettings.cs` (397 l, ~4502 tok, rank 1.4)
The settings window in the game (MAIN_GDD › Ayarlar: Esc in the dive). The same rows as the main menu's AYARLAR (SettingsRows), on a dossier card over a dimmed view; the game does not pause (the crew keeps diving).
- types: InGameSettings (MonoBehaviour) · ns UnderPressure.Menu
- uses: Cue, GameSettings, MainMenuConfig, MenuAudio, MenuButton, MenuColors, MenuFocusable, MenuUI, Node, Page, SettingRow, SettingsRows +2
- used by: EndingRun, InviteOverlay, MainMenuController, PlayerAvatar, PlayerMotor
- docs: SYSTEM_MAP.md:741 2026-12-08 — Proximity voice chat
- worklog: WORKLOG.md:2723 2026-12-08 19:16 (UTC+3) — Turan (Claude Code) — branch v0.35-turan_dortOyuncuLobi — merge origin/v0.34-mby_op
- last commit: 2026-12-08

### LobbyOperationFolder — `Assets/Scripts/Menu/LobbyOperationFolder.cs` (1141 l, ~13547 tok, rank 0.7)
The lobby's operation dossier (Docs/MainMenu/LOBBY_SPEC.md §13 rules, §14 look;
- types: LobbyOperationFolder (MenuFocusable), IOwner (interface), Tab · ns UnderPressure.Menu
- uses: Cue, MainMenuConfig, MenuAudio, MenuColors, MenuFocusable, MenuUI, Node, Note, OperationCatalog, OperationInfo, Page, UPNetworkManager
- used by: CrewPanel, InGameSettings, LobbyPanel, MainMenuController, MenuAudio
- docs: SYSTEM_MAP.md:730 2026-12-08 — Lobby operation picker
- worklog: WORKLOG.md:2045 2026-11-29 11:40 (UTC+3) — SefaSelim (Claude Code) — branch v0.30-window-culling — Window culling: top-down pi | WORKLOG.md:2563 2026-12-08 19:05 (UTC+3) — Turan (Claude Code) — branch v0.35-turan_dortOyuncuLobi — lobby operation picker be
- last commit: 2026-12-08

### LobbyPanel — `Assets/Scripts/Menu/LobbyPanel.cs` (1782 l, ~21194 tok, rank 0.7)
What the lobby page asks of the menu that owns it (the shared selection, dialogs, the other pages, the dive).
- types: ILobbyHost (interface), LobbyPanel (IOwner), Row, ChatEntry, LobbyButton (MenuFocusable), ChatField (MenuFocusable) · ns UnderPressure.Menu
- uses: ChatLineMessage, CrewPanel, Cue, GameSettings, IOwner, LobbyMember, LobbyOperationFolder, MainMenuConfig, MenuAudio, MenuBackdrop, MenuColors, MenuFocusable +10
- used by: MainMenuController
- docs: SYSTEM_MAP.md:718 2026-12-08 — 4-player network and main-menu lobby
- worklog: WORKLOG.md:2045 2026-11-29 11:40 (UTC+3) — SefaSelim (Claude Code) — branch v0.30-window-culling — Window culling: top-down pi | WORKLOG.md:2723 2026-12-08 19:16 (UTC+3) — Turan (Claude Code) — branch v0.35-turan_dortOyuncuLobi — merge origin/v0.34-mby_op
- last commit: 2026-12-08

### OperationCatalog — `Assets/Scripts/Menu/Logic/OperationCatalog.cs` (93 l, ~1447 tok, rank 2.5)
One operation (stage) the crew can pick in the lobby.
- types: OperationInfo (struct), OperationCatalog · ns UnderPressure.Menu.Logic
- uses: Note
- used by: LobbyOperationFolder, OperationCatalogTests, OperationProgress, UPNetworkManager · tools/tests: 1
- docs: SYSTEM_MAP.md:730 2026-12-08 — Lobby operation picker
- worklog: WORKLOG.md:2045 2026-11-29 11:40 (UTC+3) — SefaSelim (Claude Code) — branch v0.30-window-culling — Window culling: top-down pi | WORKLOG.md:2563 2026-12-08 19:05 (UTC+3) — Turan (Claude Code) — branch v0.35-turan_dortOyuncuLobi — lobby operation picker be
- last commit: 2026-12-08

### SettingsMath — `Assets/Scripts/Menu/Logic/SettingsMath.cs` (93 l, ~1090 tok, rank 3.4)
Pure rules of the settings screen (MAIN_GDD › Ana menü › Ayarlar): ranges and defaults, frame caps, the screen resolutions offered (one per size, the highest refresh rate kept), brightness as exposure, slider stepping.
- types: SettingsMath, Mode (struct) · ns UnderPressure.Menu.Logic
- uses: Step
- used by: CrewButton, GameSettings, InviteOverlay, LobbyPanel, MainMenuController, MenuWidgets, SettingsMathTests, SettingsRows, TutorialPresenter, VoiceChatSettings, VoiceInput · tools/tests: 1
- docs: SYSTEM_MAP.md:365 2026-11-28 — Opening intro | SYSTEM_MAP.md:605 2026-11-29 — Recorded cabin sound (PS1 pack) | SYSTEM_MAP.md:669 2026-11-29 — Talking radio and handbook page authoring | CURRENT_STATE.md:26 2026-11-28 — Underwater view through the forward glass | CURRENT_STATE.md:658 2026-12-07: new submarine (SubmarineV2), first 3D pass — test scene only
- worklog: WORKLOG.md:2045 2026-11-29 11:40 (UTC+3) — SefaSelim (Claude Code) — branch v0.30-window-culling — Window culling: top-down pi | WORKLOG.md:2563 2026-12-08 19:05 (UTC+3) — Turan (Claude Code) — branch v0.35-turan_dortOyuncuLobi — lobby operation picker be | WORKLOG.md:2723 2026-12-08 19:16 (UTC+3) — Turan (Claude Code) — branch v0.35-turan_dortOyuncuLobi — merge origin/v0.34-mby_op
- last commit: 2026-11-29

### MainMenuConfig — `Assets/Scripts/Menu/MainMenuConfig.cs` (77 l, ~1005 tok, rank 25.8)
Look, fonts and sounds of the main menu (MAIN_GDD › Ana menü). Made and filled by the setup menu (Under Pressure/Setup/Main Menu); the menu builds everything else in code.
- types: MainMenuConfig (ScriptableObject), MenuColors · ns UnderPressure.Menu
- used by: CrewButton, CrewPanel, InGameSettings, LobbyOperationFolder, LobbyPanel, MainMenuController, MenuAudio, MenuBackdrop, MenuWidgets, MicTestMeter, SettingsRows · tools/tests: 2
- docs: SYSTEM_MAP.md:605 2026-11-29 — Recorded cabin sound (PS1 pack) | SYSTEM_MAP.md:730 2026-12-08 — Lobby operation picker | CURRENT_STATE.md:633 2026-11-29 10:31 (UTC+3) — Main menu music | CURRENT_STATE.md:686 2026-12-08: lobby operation picker (branch v0.35-turan_dortOyuncuLobi)
- worklog: WORKLOG.md:1938 2026-11-29 10:31 (UTC+3) — Turan (Claude Code) — branch v0.28-merge — Main menu music | WORKLOG.md:2036 2026-11-29 11:48 (UTC+3) — Turan (Claude Code) — branch v0.31-credits — Credits: full names, Serhat Can Bakır, | WORKLOG.md:2563 2026-12-08 19:05 (UTC+3) — Turan (Claude Code) — branch v0.35-turan_dortOyuncuLobi — lobby operation picker be
- last commit: 2026-12-08

### MainMenuController — `Assets/Scripts/Menu/MainMenuController.cs` (1407 l, ~16154 tok, rank 0.7)
The main menu (MAIN_GDD › Ana menü): the living key art, the title, OYNA / AYARLAR / EMEĞİ GEÇENLER / ÇIKIŞ, the settings tabs, the credits dossier and the confirm dialogs, all built in code on a 1920×1080 frame and animated with…
- types: MainMenuController (MonoBehaviour), ScreenId (enum), ListExt · ns UnderPressure.Menu
- uses: AudioLevels, CrewPanel, Cue, GameFlow, GameSettings, ILobbyHost, InGameSettings, LobbyPanel, MainItem, MainMenuConfig, MenuAudio, MenuBackdrop +19
- used by: - · tools/tests: 1
- placed: MainMenu x1 (MainMenu)
- docs: SYSTEM_MAP.md:605 2026-11-29 — Recorded cabin sound (PS1 pack) | SYSTEM_MAP.md:718 2026-12-08 — 4-player network and main-menu lobby
- worklog: WORKLOG.md:2036 2026-11-29 11:48 (UTC+3) — Turan (Claude Code) — branch v0.31-credits — Credits: full names, Serhat Can Bakır, | WORKLOG.md:2045 2026-11-29 11:40 (UTC+3) — SefaSelim (Claude Code) — branch v0.30-window-culling — Window culling: top-down pi | WORKLOG.md:2723 2026-12-08 19:16 (UTC+3) — Turan (Claude Code) — branch v0.35-turan_dortOyuncuLobi — merge origin/v0.34-mby_op
- last commit: 2026-12-08

### MenuAudio — `Assets/Scripts/Menu/MenuAudio.cs` (382 l, ~4290 tok, rank 1.7)
Sounds of the main menu (MAIN_GDD › Ana menü; UX spec §9). UI sounds are made in code like the torpedo's (bakelite relay ticks, toggle clacks, a teletype bell, a rubber stamp, sonar pings) and play on the Effects channel;
- types: MenuAudio (MonoBehaviour), Cue (enum) · ns UnderPressure.Menu
- uses: AudioChannel, AudioLevels, MainMenuConfig, Page, Tab
- used by: CrewPanel, DefeatDirector, FireExtinguisherPresenter, InGameSettings, LobbyOperationFolder, LobbyPanel, MainMenuController, MenuWidgets, OxygenPresenter, PowerFusePresenter, RadioSonarPresenter, SonarScopePresenter +2
- docs: SYSTEM_MAP.md:605 2026-11-29 — Recorded cabin sound (PS1 pack) | CURRENT_STATE.md:633 2026-11-29 10:31 (UTC+3) — Main menu music
- worklog: WORKLOG.md:1608 2026-11-29 09:01 (UTC+3) — SefaSelim (Claude Code) — branch v0.25-main-menu — Dimmer full-power cabin light; i | WORKLOG.md:1938 2026-11-29 10:31 (UTC+3) — Turan (Claude Code) — branch v0.28-merge — Main menu music | WORKLOG.md:2045 2026-11-29 11:40 (UTC+3) — SefaSelim (Claude Code) — branch v0.30-window-culling — Window culling: top-down pi
- last commit: 2026-12-08

### MenuBackdrop — `Assets/Scripts/Menu/MenuBackdrop.cs` (579 l, ~6648 tok, rank 0.6)
The living key art behind the main menu (MAIN_GDD › Ana menü): the painting drifts slowly (Ken Burns) and leans with the mouse or stick (parallax); the sail windows and the lamp glow warm and flicker like old bulbs;
- types: MenuBackdrop (MonoBehaviour), Flake (struct), Bubble (struct) · ns UnderPressure.Menu
- uses: GameSettings, MainMenuConfig, Screen
- used by: LobbyPanel, MainMenuController
- docs: SYSTEM_MAP.md:605 2026-11-29 — Recorded cabin sound (PS1 pack)
- worklog: WORKLOG.md:1576 2026-11-29 08:23 (UTC+3) — SefaSelim (Claude Code) — branch v0.25-main-menu — Main menu, settings, credits; ex | WORKLOG.md:2045 2026-11-29 11:40 (UTC+3) — SefaSelim (Claude Code) — branch v0.30-window-culling — Window culling: top-down pi
- last commit: 2026-12-08

### MenuWidgets — `Assets/Scripts/Menu/MenuWidgets.cs` (644 l, ~7259 tok, rank 1.8)
Layout and drawing helpers of the main menu (1920×1080 reference, origin top-left like the UX spec).
- types: MenuUI, MenuFocusable, MainItem (MenuFocusable), MenuButton (MenuFocusable), SettingRow (MenuFocusable), SliderRow (SettingRow), StepperRow (SettingRow), ToggleRow (SettingRow), +1 more · ns UnderPressure.Menu
- uses: Cue, GameSettings, MainMenuConfig, MenuAudio, MenuColors, Node, SettingsMath, Step
- used by: CrewPanel, InGameSettings, LobbyOperationFolder, LobbyPanel, MainMenuController, MicTestMeter, SettingsRows
- docs: SYSTEM_MAP.md:605 2026-11-29 — Recorded cabin sound (PS1 pack)
- worklog: WORKLOG.md:1576 2026-11-29 08:23 (UTC+3) — SefaSelim (Claude Code) — branch v0.25-main-menu — Main menu, settings, credits; ex
- last commit: 2026-11-29

### MicTestMeter — `Assets/Scripts/Menu/MicTestMeter.cs` (51 l, ~476 tok, rank 0.6)
The settings' microphone test (MAIN_GDD › Ses iletişimi — yakın ses): a level bar for the player's own mic, with a mark at the open-mic threshold; the bar turns green above it.
- types: MicTestMeter (MonoBehaviour) · ns UnderPressure.Menu
- uses: MenuColors, MenuUI, Voice, VoiceChatSettings, VoiceInput
- used by: SettingsRows
- docs: SYSTEM_MAP.md:741 2026-12-08 — Proximity voice chat
- worklog: WORKLOG.md:2723 2026-12-08 19:16 (UTC+3) — Turan (Claude Code) — branch v0.35-turan_dortOyuncuLobi — merge origin/v0.34-mby_op
- last commit: 2026-12-08

### OperationProgress — `Assets/Scripts/Menu/OperationProgress.cs` (38 l, ~384 tok, rank 1.0)
This player's operation progress on this computer (PlayerPrefs): how many operations from the first are finished. The host's number decides what the lobby can pick;
- types: OperationProgress · ns UnderPressure.Menu
- uses: Key, OperationCatalog
- used by: UPNetworkManager · tools/tests: 1
- docs: SYSTEM_MAP.md:730 2026-12-08 — Lobby operation picker
- worklog: WORKLOG.md:2045 2026-11-29 11:40 (UTC+3) — SefaSelim (Claude Code) — branch v0.30-window-culling — Window culling: top-down pi
- last commit: 2026-12-08

### SettingsRows — `Assets/Scripts/Menu/SettingsRows.cs` (133 l, ~2239 tok, rank 0.8)
The settings rows both settings pages draw: the main menu's AYARLAR and the in-game window (Esc). One list, so a setting added here shows up in both.
- types: SettingsRows · ns UnderPressure.Menu
- uses: AudioChannel, AudioLevels, GameSettings, MainMenuConfig, MenuColors, MenuUI, MicMode, MicTestMeter, Mode, Node, SettingRow, SettingsMath +6
- used by: InGameSettings, MainMenuController
- docs: SYSTEM_MAP.md:741 2026-12-08 — Proximity voice chat
- worklog: WORKLOG.md:2723 2026-12-08 19:16 (UTC+3) — Turan (Claude Code) — branch v0.35-turan_dortOyuncuLobi — merge origin/v0.34-mby_op
- last commit: 2026-12-08

### OxygenPressure — `Assets/Scripts/Oxygen/Logic/OxygenPressure.cs` (277 l, ~2722 tok, rank 3.2)
What a Step call changed. One value per step (None when nothing notable happened).
- types: OxygenStep (enum), OxygenRules, OxygenPressure · ns UnderPressure.Oxygen.Logic
- uses: Step
- used by: OxygenConfig, OxygenPressureTests, OxygenStation
- docs: SYSTEM_MAP.md:334 2026-11-28 — Oxygen pressure station (code)
- worklog: WORKLOG.md:785 2026-11-28 13:33 (UTC+3) — Turan (Claude Code) — branch v0.10-helm-wires — Oxygen pressure station works (code
- last commit: 2026-11-28

### OxygenAudio — `Assets/Scripts/Oxygen/OxygenAudio.cs` (545 l, ~6571 tok, rank 0.8)
Procedural sound of the oxygen station (MAIN_GDD › Oksijen basınç istasyonu), no audio files, like PowerAudio: loops: the siren (a slow wail from 75 %, a fast harsh wail from 90 %, cross-faded), the "psss" of each valve while vent…
- types: OxygenAudio (MonoBehaviour), Cue (enum), Pending (struct) · ns UnderPressure.Oxygen
- uses: Blast, CabinSoundConfig, OxygenConfig, PackClips, Source
- used by: CrewPanel, DefeatDirector, FireExtinguisherPresenter, GameMusic, InGameSettings, LobbyOperationFolder, LobbyPanel, MainMenuController, MenuWidgets, OutroDirector, OxygenPresenter, PowerFusePresenter +4
- docs: SYSTEM_MAP.md:334 2026-11-28 — Oxygen pressure station (code) | SYSTEM_MAP.md:605 2026-11-29 — Recorded cabin sound (PS1 pack) | SYSTEM_MAP.md:696 2026-11-29 — Defeat ending "Sessizlik"
- worklog: WORKLOG.md:1488 2026-11-29 03:33 (UTC+3) — Turan (Claude Code) — branch v0.21-merge — Pack levelled and remixed, fuse door cre | WORKLOG.md:1516 2026-11-29 04:09 (UTC+3) — SefaSelim (Claude Code) — branch v0.22-autopilot-wheel — Merge v0.23-ps1-sound | WORKLOG.md:1995 2026-11-29 11:17 (UTC+3) — Turan (Claude Code) — branch v0.29-menu-music — Morse lesson "!" and light on the f
- last commit: 2026-11-29

### OxygenConfig — `Assets/Scripts/Oxygen/OxygenConfig.cs` (82 l, ~1009 tok, rank 1.5)
Every tunable value of the oxygen pressure station (MAIN_GDD › Oksijen basınç istasyonu). The pressure rules themselves (fill curve, vent duration) are fed into OxygenRules. Asset: Assets/Settings/Gameplay/OxygenConfig.asset.
- types: OxygenConfig (ScriptableObject) · ns UnderPressure.Oxygen
- uses: OxygenRules
- used by: OxygenAudio, OxygenPresenter, OxygenStation · tools/tests: 2
- docs: SYSTEM_MAP.md:334 2026-11-28 — Oxygen pressure station (code)
- worklog: WORKLOG.md:785 2026-11-28 13:33 (UTC+3) — Turan (Claude Code) — branch v0.10-helm-wires — Oxygen pressure station works (code | WORKLOG.md:803 2026-11-28 13:43 (UTC+3) — Turan (Claude Code) — branch v0.12-oxygen-station — Oxygen station set up in the sc | WORKLOG.md:1995 2026-11-29 11:17 (UTC+3) — Turan (Claude Code) — branch v0.29-menu-music — Morse lesson "!" and light on the f
- last commit: 2026-11-29

### OxygenPresenter — `Assets/Scripts/Oxygen/OxygenPresenter.cs` (934 l, ~10871 tok, rank 1.0)
Everything the players see and hear of the oxygen station (MAIN_GDD › Oksijen basınç istasyonu), on every peer, from the synced state of OxygenStation: gauge needle (sprung, trembling in the danger zone), the 20-segment bar (green…
- types: OxygenPresenter (MonoBehaviour) · ns UnderPressure.Oxygen
- uses: AimTriggerBox, Blast, Cue, OxygenAudio, OxygenConfig, OxygenEventKind, OxygenPumpControl, OxygenStation, Screen, StationInteractor, ViewKick
- used by: EndingRun, OxygenPumpControl · tools/tests: 1
- placed: SampleScene x1 (OxygenPressureStation)
- docs: SYSTEM_MAP.md:334 2026-11-28 — Oxygen pressure station (code) | SYSTEM_MAP.md:605 2026-11-29 — Recorded cabin sound (PS1 pack)
- worklog: WORKLOG.md:1468 2026-11-29 03:07 (UTC+3) — Turan (Claude Code) — branch v0.21-merge — PS1 sound pack: cabin ambience, hull str | WORKLOG.md:1516 2026-11-29 04:09 (UTC+3) — SefaSelim (Claude Code) — branch v0.22-autopilot-wheel — Merge v0.23-ps1-sound | WORKLOG.md:1576 2026-11-29 08:23 (UTC+3) — SefaSelim (Claude Code) — branch v0.25-main-menu — Main menu, settings, credits; ex
- last commit: 2026-11-29

### OxygenPumpControl — `Assets/Scripts/Oxygen/OxygenPumpControl.cs` (47 l, ~403 tok, rank 0.7)
One pump handle of the oxygen station (MAIN_GDD › Oksijen basınç istasyonu): aimed at with the crosshair and held with the left button (IAimDragTarget: press = take hold, release = let go). Its trigger box sits on the pump pivot.
- types: OxygenPumpControl (MonoBehaviour) · ns UnderPressure.Oxygen
- uses: IAimDragTarget, OxygenPresenter, OxygenStation
- used by: OxygenPresenter
- docs: SYSTEM_MAP.md:334 2026-11-28 — Oxygen pressure station (code)
- worklog: WORKLOG.md:785 2026-11-28 13:33 (UTC+3) — Turan (Claude Code) — branch v0.10-helm-wires — Oxygen pressure station works (code
- last commit: 2026-11-28

### OxygenStation — `Assets/Scripts/Oxygen/OxygenStation.cs` (291 l, ~3181 tok, rank 1.8)
The oxygen pressure station (MAIN_GDD › Oksijen basınç istasyonu): one shared pressure for both cylinders rises on its own while two players are connected (fast, then slower in the danger zone: 50 % at 40 s, the alarm at 75 % at 7…
- types: OxygenEventKind (enum, byte), OxygenStation (NetworkBehaviour) · ns UnderPressure.Oxygen
- authority: server
- net: Cmd CmdPress, CmdRelease · Rpc RpcEvent · SyncVar exploded, explodedAt, filling, holderA, holderB, pressure, ventDuration, ventStartPressure, ventStartTime, venting · [Server]x2
- uses: GameFlow, OxygenConfig, OxygenPressure, OxygenStep, ReturnReason, Step
- used by: CabinAmbience, CaptureHandbook, DangerMarkersHUD, DefeatDirector, EndingRun, MandatoryEventDevKeys, OxygenPresenter, OxygenPumpControl, TutorialDirector · tools/tests: 1
- placed: SampleScene x1 (OxygenPressureStation)
- docs: SYSTEM_MAP.md:274 2026-11-28 — Oxygen pressure station hookup (for the programmer) | SYSTEM_MAP.md:605 2026-11-29 — Recorded cabin sound (PS1 pack) | SYSTEM_MAP.md:696 2026-11-29 — Defeat ending "Sessizlik"
- worklog: WORKLOG.md:1576 2026-11-29 08:23 (UTC+3) — SefaSelim (Claude Code) — branch v0.25-main-menu — Main menu, settings, credits; ex | WORKLOG.md:1789 2026-11-29 05:08 (UTC+3) — Turan (Claude Code) — branch v0.23-ps1-sound — Victory finale "Güvenli sular" | WORKLOG.md:2723 2026-12-08 19:16 (UTC+3) — Turan (Claude Code) — branch v0.35-turan_dortOyuncuLobi — merge origin/v0.34-mby_op
- last commit: 2026-11-29

### PeriscopeSeat — `Assets/Scripts/Periscope/Logic/PeriscopeSeat.cs` (97 l, ~965 tok, rank 12.2)
Why a request to look through the periscope was turned down (or that it was accepted).
- types: PeriscopeUseResult (enum), PeriscopeSeat · ns UnderPressure.Periscope.Logic
- used by: PeriscopePresenter, PeriscopeSeatTests, PeriscopeStation
- docs: SYSTEM_MAP.md:477 2026-11-28 — Periscope (code)
- worklog: WORKLOG.md:1166 2026-11-28 15:18 (UTC+3) — Turan (Claude Code) — branch v0.15-periscope — Periscope mechanic: one user, 360° v
- last commit: 2026-11-28

### PeriscopeConfig — `Assets/Scripts/Periscope/PeriscopeConfig.cs` (61 l, ~932 tok, rank 8.1)
Every tunable value of the periscope (MAIN_GDD › Periskop). Model part names and travel limits come from SYSTEM_MAP › Periscope hookup. Asset: Assets/Settings/Gameplay/PeriscopeConfig.asset.
- types: PeriscopeConfig (ScriptableObject) · ns UnderPressure.Periscope
- used by: PeriscopePresenter, PeriscopeStation · tools/tests: 1
- docs: SYSTEM_MAP.md:477 2026-11-28 — Periscope (code)
- worklog: WORKLOG.md:1166 2026-11-28 15:18 (UTC+3) — Turan (Claude Code) — branch v0.15-periscope — Periscope mechanic: one user, 360° v
- last commit: 2026-11-28

### PeriscopeControl — `Assets/Scripts/Periscope/PeriscopeControl.cs` (36 l, ~346 tok, rank 0.7)
The periscope body as a crosshair target (MAIN_GDD › Periskop): aimed at, the periscope slides down a little and asks for E; while the other player looks through it the label says DOLU.
- types: PeriscopeControl (MonoBehaviour) · ns UnderPressure.Periscope
- uses: IAimTarget, PeriscopePresenter
- used by: PeriscopePresenter
- docs: SYSTEM_MAP.md:477 2026-11-28 — Periscope (code)
- worklog: WORKLOG.md:1166 2026-11-28 15:18 (UTC+3) — Turan (Claude Code) — branch v0.15-periscope — Periscope mechanic: one user, 360° v
- last commit: 2026-11-28

### PeriscopePresenter — `Assets/Scripts/Periscope/PeriscopePresenter.cs` (472 l, ~5186 tok, rank 1.2)
Everything the players see and do at the periscope (MAIN_GDD › Periskop), on every peer: Lift: at rest above head height; aimed at by the local player it slides down 10 cm and asks for E;
- types: PeriscopePresenter (MonoBehaviour) · ns UnderPressure.Periscope
- uses: AimTriggerBox, InviteOverlay, PeriscopeConfig, PeriscopeControl, PeriscopeSeat, PeriscopeStation, PlayerAvatar, PlayerMotor, PlayerPeriscopePose, Screen, SteamBootstrap, SubmarineDrive
- used by: CaptureHandbook, EndingRun, PeriscopeControl · tools/tests: 1
- placed: SampleScene x1 (PeriscopeStation)
- docs: SYSTEM_MAP.md:477 2026-11-28 — Periscope (code)
- worklog: WORKLOG.md:1166 2026-11-28 15:18 (UTC+3) — Turan (Claude Code) — branch v0.15-periscope — Periscope mechanic: one user, 360° v | WORKLOG.md:1183 2026-11-28 15:38 (UTC+3) — Turan (Claude Code) — branch v0.15-periscope — Periscope in a power cut: no special
- last commit: 2026-11-28

### PeriscopeStation — `Assets/Scripts/Periscope/PeriscopeStation.cs` (188 l, ~1798 tok, rank 0.9)
The periscope (MAIN_GDD › Periskop): one player at a time looks through it and turns it 360° with the mouse; the other player is refused while it is in use ("dolu", user decision 2026-11-28).
- types: PeriscopeStation (NetworkBehaviour) · ns UnderPressure.Periscope
- authority: server
- net: Cmd CmdUse, CmdLeave, CmdSetYaw · SyncVar user, yaw · [Server]x3
- uses: PeriscopeConfig, PeriscopeSeat, PeriscopeUseResult
- used by: CaptureHandbook, PeriscopePresenter · tools/tests: 1
- placed: SampleScene x1 (PeriscopeStation)
- docs: SYSTEM_MAP.md:477 2026-11-28 — Periscope (code)
- worklog: WORKLOG.md:1166 2026-11-28 15:18 (UTC+3) — Turan (Claude Code) — branch v0.15-periscope — Periscope mechanic: one user, 360° v | WORKLOG.md:1191 2026-11-28 21:03 (UTC+3) — SefaSelim (Claude Code) — branch v0.18-merge — Merge v0.15-periscope into v0.18-mer
- last commit: 2026-11-28

### FuseControl — `Assets/Scripts/Power/FuseControl.cs` (59 l, ~458 tok, rank 0.7)
One clickable part of the fuse panel: the door, or one fuse (its trigger box sits on the fuse's fixed body, so the moving lever never moves the target). Added at runtime by PowerFusePresenter.
- types: FuseControl (MonoBehaviour) · ns UnderPressure.Power
- uses: FuseCode, IAimTarget, PowerFusePresenter
- used by: PowerFusePresenter
- docs: SYSTEM_MAP.md:227 2026-11-28 — Power cut, fuse panel and mandatory events
- worklog: WORKLOG.md:539 2026-11-28 07:10 (UTC+3) — Turan (Claude Code) — branch v0.7-radio-morse — Power-cut event, working fuse panel
- last commit: 2026-11-28

### FuseCode — `Assets/Scripts/Power/Logic/FuseCode.cs` (92 l, ~860 tok, rank 25.3)
Fuse letter, from the lamp colour: Green = Z, Blue = S, Orange = A, Purple = F. MAIN_GDD › Elektrik kesintisi.
- types: FuseLetter (enum, byte), FuseCode (struct, IEquatable) · ns UnderPressure.Power.Logic
- used by: CaptureHandbook, FuseCodeTests, FuseControl, FusePuzzle, FusePuzzleTests, PowerFusePresenter, PowerFuseStation, TutorialDirector
- docs: SYSTEM_MAP.md:227 2026-11-28 — Power cut, fuse panel and mandatory events
- worklog: WORKLOG.md:539 2026-11-28 07:10 (UTC+3) — Turan (Claude Code) — branch v0.7-radio-morse — Power-cut event, working fuse panel
- last commit: 2026-11-28

### FusePuzzle — `Assets/Scripts/Power/Logic/FusePuzzle.cs` (135 l, ~1255 tok, rank 1.6)
Nothing happened: power is on, the index is out of range, or that lever is already latched.
- types: FlipResult (enum, byte), FusePuzzle · ns UnderPressure.Power.Logic
- uses: FuseCode
- used by: FusePuzzleTests, PowerFuseStation
- docs: SYSTEM_MAP.md:227 2026-11-28 — Power cut, fuse panel and mandatory events
- worklog: WORKLOG.md:539 2026-11-28 07:10 (UTC+3) — Turan (Claude Code) — branch v0.7-radio-morse — Power-cut event, working fuse panel
- last commit: 2026-11-28

### OutageSchedule — `Assets/Scripts/Power/Logic/OutageSchedule.cs` (49 l, ~525 tok, rank 10.2)
When the next power outage is due: interval plus a uniform jitter, counted from the moment power returned. MAIN_GDD › Elektrik kesintisi.
- types: OutageSchedule · ns UnderPressure.Power.Logic
- used by: OutageScheduleTests, PowerFuseStation, WireCabinetStation
- docs: SYSTEM_MAP.md:227 2026-11-28 — Power cut, fuse panel and mandatory events | SYSTEM_MAP.md:253 2026-11-28 — Helm wire fault (working cable puzzle)
- worklog: WORKLOG.md:539 2026-11-28 07:10 (UTC+3) — Turan (Claude Code) — branch v0.7-radio-morse — Power-cut event, working fuse panel
- last commit: 2026-11-28

### PowerAudio — `Assets/Scripts/Power/PowerAudio.cs` (323 l, ~3856 tok, rank 1.0)
Procedural sound of the ship's electricity and the fuse panel (MAIN_GDD › Sigorta kutusu).
- types: PowerAudio (MonoBehaviour), Cue (enum) · ns UnderPressure.Power
- uses: CabinSoundConfig, PackClips, PowerFuseConfig, ShipPower
- used by: CrewPanel, DefeatDirector, FireExtinguisherPresenter, InGameSettings, LobbyOperationFolder, LobbyPanel, MainMenuController, MenuWidgets, OxygenPresenter, PowerFusePresenter, RadioSonarPresenter, SonarScopePresenter +2 · tools/tests: 2
- placed: SampleScene x1 (PowerFuseStation)
- docs: SYSTEM_MAP.md:227 2026-11-28 — Power cut, fuse panel and mandatory events | SYSTEM_MAP.md:253 2026-11-28 — Helm wire fault (working cable puzzle) | SYSTEM_MAP.md:605 2026-11-29 — Recorded cabin sound (PS1 pack) | CURRENT_STATE.md:189 2026-11-28 — Power-cut event and working fuse panel; mandatory-event gap
- worklog: WORKLOG.md:684 2026-11-28 10:34 (UTC+3) — Mahmut Berk Yaman (Claude Code) — branch v0.9-power-notes (started on v0.10-oxygen- | WORKLOG.md:1488 2026-11-29 03:33 (UTC+3) — Turan (Claude Code) — branch v0.21-merge — Pack levelled and remixed, fuse door cre | WORKLOG.md:1516 2026-11-29 04:09 (UTC+3) — SefaSelim (Claude Code) — branch v0.22-autopilot-wheel — Merge v0.23-ps1-sound
- last commit: 2026-11-29

### PowerFuseConfig — `Assets/Scripts/Power/PowerFuseConfig.cs` (78 l, ~1032 tok, rank 19.3)
Every tunable value of the power-cut event and the fuse panel (MAIN_GDD › Sigorta kutusu, Zorunlu eventler). Asset: Assets/Settings/Gameplay/PowerFuseConfig.asset.
- types: PowerFuseConfig (ScriptableObject) · ns UnderPressure.Power
- used by: PowerAudio, PowerFusePresenter, PowerFuseStation, ShipPower · tools/tests: 1
- docs: SYSTEM_MAP.md:227 2026-11-28 — Power cut, fuse panel and mandatory events | CURRENT_STATE.md:228 2026-11-28 — Outage darkens the sea light and the scene texts
- worklog: WORKLOG.md:539 2026-11-28 07:10 (UTC+3) — Turan (Claude Code) — branch v0.7-radio-morse — Power-cut event, working fuse panel | WORKLOG.md:621 2026-11-28 09:50 (UTC+3) — Turan (Claude Code) — branch v0.7-radio-morse — Outage dims the sea light and darke | WORKLOG.md:1608 2026-11-29 09:01 (UTC+3) — SefaSelim (Claude Code) — branch v0.25-main-menu — Dimmer full-power cabin light; i
- last commit: 2026-11-29

### PowerFusePresenter — `Assets/Scripts/Power/PowerFusePresenter.cs` (585 l, ~6217 tok, rank 0.9)
Everything the players see and hear of the fuse panel and the power cut (MAIN_GDD › Sigorta kutusu): the door swinging on a spring, levers snapping down and flung back up, the five lamps lighting one after another, the ship lights…
- types: PowerFusePresenter (MonoBehaviour), LampPlan (struct) · ns UnderPressure.Power
- uses: AimTriggerBox, Cue, FuseCode, FuseControl, FuseLetter, PowerAudio, PowerEventKind, PowerFuseConfig, PowerFuseStation, ShipPower, ViewKick
- used by: FuseControl · tools/tests: 1
- placed: SampleScene x1 (PowerFuseStation)
- docs: SYSTEM_MAP.md:227 2026-11-28 — Power cut, fuse panel and mandatory events
- worklog: WORKLOG.md:539 2026-11-28 07:10 (UTC+3) — Turan (Claude Code) — branch v0.7-radio-morse — Power-cut event, working fuse panel
- last commit: 2026-11-28

### PowerFuseStation — `Assets/Scripts/Power/PowerFuseStation.cs` (268 l, ~2827 tok, rank 2.3)
The power-cut event and the fuse panel (MAIN_GDD › Sigorta kutusu): about every four minutes the ship's power cuts; the panel's five lamps light in one colour at random positions;
- types: PowerEventKind (enum, byte), PowerFuseStation (NetworkBehaviour) · ns UnderPressure.Power
- authority: server
- net: Cmd CmdToggleDoor, CmdFlip · Rpc RpcEvent · SyncVar doorOpen, lampMask, latchedMask, letter, powered, puzzleId · [Server]x6
- uses: FlipResult, FuseCode, FuseLetter, FusePuzzle, MandatoryEventDirector, OutageSchedule, PowerFuseConfig
- used by: CaptureHandbook, DangerMarkersHUD, DetectionAlert, HelmLeverReadout, HydrophoneStation, MandatoryEventDevKeys, PowerFusePresenter, RadioSonarStation, SonarCompass, SonarMapScreen, TorpedoStation, TutorialDirector +2 · tools/tests: 3
- placed: SampleScene x1 (PowerFuseStation)
- docs: SYSTEM_MAP.md:227 2026-11-28 — Power cut, fuse panel and mandatory events | SYSTEM_MAP.md:546 Ocean map rebuild (2026-11-28, branch v0.19-ocean-map) | SYSTEM_MAP.md:792 2026-12-15 — Radar room hydrophone, muffled sound, fire station gauge | CURRENT_STATE.md:189 2026-11-28 — Power-cut event and working fuse panel; mandatory-event gap | CURRENT_STATE.md:220 2026-11-28 — Radio and sonar run on the ship's power
- worklog: WORKLOG.md:1347 2026-11-29 00:04 (UTC+3) — Mahmut Berk Yaman (Claude Code) — branch v0.19-ocean-map — Surfacing, detection hei | WORKLOG.md:1383 2026-11-29 02:21 (UTC+3) — SefaSelim (Claude Code) — branch v0.21-merge — Events spaced apart; slower American | WORKLOG.md:2723 2026-12-08 19:16 (UTC+3) — Turan (Claude Code) — branch v0.35-turan_dortOyuncuLobi — merge origin/v0.34-mby_op
- last commit: 2026-11-29

### ShipPower — `Assets/Scripts/Power/ShipPower.cs` (401 l, ~4484 tok, rank 2.0)
The submarine's interior electric light (MAIN_GDD › Sigorta kutusu): one 0–1 power level drives the cabin lamps, the glowing fixture diffusers and the ambient light.
- types: ShipPower (MonoBehaviour), Seq (enum), Key (struct) · ns UnderPressure.Power
- authority: presentation
- uses: PowerFuseConfig
- used by: AudioMuffle, CabinAmbience, DefeatDirector, OperationProgress, OutroDirector, PowerAudio, PowerFusePresenter, RadioAudio, RadioSonarPresenter, StationControl, StationInteractor, TorpedoPresenter +2 · tools/tests: 4
- placed: SampleScene x1 (PowerFuseStation)
- docs: SYSTEM_MAP.md:227 2026-11-28 — Power cut, fuse panel and mandatory events | SYSTEM_MAP.md:546 Ocean map rebuild (2026-11-28, branch v0.19-ocean-map) | SYSTEM_MAP.md:605 2026-11-29 — Recorded cabin sound (PS1 pack) | CURRENT_STATE.md:228 2026-11-28 — Outage darkens the sea light and the scene texts | CURRENT_STATE.md:410 2026-11-28 — Cabin dressing and warning lamps (design only)
- worklog: WORKLOG.md:1274 2026-11-28 22:14 (UTC+3) — Turan (Claude Code) — branch v0.19-sonar-torpedo — Counter-torpedo: sonar crosshair | WORKLOG.md:1330 2026-11-28 22:20 (UTC+3) — Mahmut Berk Yaman (Claude Code) — branch v0.19-ocean-map — New ocean map, compass l | WORKLOG.md:1608 2026-11-29 09:01 (UTC+3) — SefaSelim (Claude Code) — branch v0.25-main-menu — Dimmer full-power cabin light; i
- last commit: 2026-11-29

### MorseCode — `Assets/Scripts/Radio/Logic/MorseCode.cs` (155 l, ~1388 tok, rank 21.4)
Morse timing in units. MAIN_GDD › Radyo ve sonar: letters are clearly apart.
- types: MorseTiming (struct), MorseMark (struct), MorseTimeline, MorseCode · ns UnderPressure.Radio.Logic
- used by: MorseCodeTests, RadioAudio, RadioSonarConfig, RadioSonarPresenter, RadioSonarStation, WordRotation
- docs: SYSTEM_MAP.md:150 2026-11-28 — Radio, Morse and sonar code module
- last commit: 2026-11-28

### RadioDirection — `Assets/Scripts/Radio/Logic/RadioDirection.cs` (42 l, ~324 tok, rank 32.7)
The four radio direction buttons (K, D, G, B). MAIN_GDD › Radyo ve sonar.
- types: RadioDirection (enum, byte), RadioDirectionText · ns UnderPressure.Radio.Logic
- used by: CaptureHandbook, RadioModule, RadioModuleTests, RadioSonarPresenter, RadioSonarStation, RadioStationParts, RadioTarget, RadioTargetTests, StationControl, StationInteractor
- worklog: WORKLOG.md:2563 2026-12-08 19:05 (UTC+3) — Turan (Claude Code) — branch v0.35-turan_dortOyuncuLobi — lobby operation picker be
- last commit: 2026-11-28

### RadioModule — `Assets/Scripts/Radio/Logic/RadioModule.cs` (220 l, ~2068 tok, rank 2.5)
States of the radio and sonar module. MAIN_GDD › Radyo ve sonar.
- types: RadioModuleState (enum, byte), SubmitResult (enum, byte), RadioModuleSettings (struct), RadioModule · ns UnderPressure.Radio.Logic
- uses: RadioDirection, RadioRanges, RadioTarget, Typed, WordRotation
- used by: DangerMarkersHUD, RadioAudio, RadioModuleTests, RadioSonarConfig, RadioSonarPresenter, RadioSonarStation, TorpedoStation, TutorialDirector
- docs: SYSTEM_MAP.md:150 2026-11-28 — Radio, Morse and sonar code module | SYSTEM_MAP.md:227 2026-11-28 — Power cut, fuse panel and mandatory events
- worklog: WORKLOG.md:445 2026-11-28 04:32 (UTC+3) — Turan (Claude Code, gameplay-programmer subagent) — branch v0.5-merge — EditMode te | WORKLOG.md:453 2026-11-28 05:38 (UTC+3) — Turan (Claude Code) — branch v0.5-merge — Radio, Morse and sonar code module | WORKLOG.md:539 2026-11-28 07:10 (UTC+3) — Turan (Claude Code) — branch v0.7-radio-morse — Power-cut event, working fuse panel
- last commit: 2026-11-28

### RadioTarget — `Assets/Scripts/Radio/Logic/RadioTarget.cs` (91 l, ~1029 tok, rank 2.5)
Knob limits and how far a new target must be from the old one. Values come from RadioSonarConfig.
- types: RadioRanges (struct), RadioTarget (struct, IEquatable) · ns UnderPressure.Radio.Logic
- uses: RadioDirection, RadioDirectionText
- used by: RadioModule, RadioModuleTests, RadioSonarConfig, RadioSonarPresenter, RadioSonarStation, RadioTargetTests
- docs: SYSTEM_MAP.md:150 2026-11-28 — Radio, Morse and sonar code module
- worklog: WORKLOG.md:453 2026-11-28 05:38 (UTC+3) — Turan (Claude Code) — branch v0.5-merge — Radio, Morse and sonar code module
- last commit: 2026-11-28

### WordRotation — `Assets/Scripts/Radio/Logic/WordRotation.cs` (56 l, ~505 tok, rank 1.5)
The code words the American system sends. MAIN_GDD › Radyo ve sonar: the first word is always the first in the list (DAL; it was SOLARK before the words became three letters);
- types: WordRotation · ns UnderPressure.Radio.Logic
- uses: MorseCode
- used by: RadioModule, WordRotationTests
- docs: SYSTEM_MAP.md:150 2026-11-28 — Radio, Morse and sonar code module
- worklog: WORKLOG.md:1525 2026-11-29 04:10 (UTC+3) — SefaSelim (Claude Code) — branch v0.22-autopilot-wheel — Morse code words cut to th
- last commit: 2026-11-29

### RadioAudio — `Assets/Scripts/Radio/RadioAudio.cs` (347 l, ~3974 tok, rank 0.9)
Procedural sound of the radio and sonar station (MAIN_GDD › Radyo ve sonar): the Morse tone, radio static and the clicks, beeps and buzzers of the controls. No audio files: everything is synthesised so it needs no assets.
- types: RadioAudio (MonoBehaviour), Cue (enum) · ns UnderPressure.Radio
- uses: Key, MorseTimeline, RadioModuleState, RadioSonarConfig
- used by: CabinAmbience, CrewPanel, DefeatDirector, FireExtinguisherPresenter, InGameSettings, LobbyOperationFolder, LobbyPanel, MainMenuController, MenuWidgets, OxygenPresenter, PowerFusePresenter, RadioSonarPresenter +3 · tools/tests: 1
- placed: SampleScene x1 (RadioSonarStation)
- docs: SYSTEM_MAP.md:150 2026-11-28 — Radio, Morse and sonar code module | SYSTEM_MAP.md:227 2026-11-28 — Power cut, fuse panel and mandatory events | SYSTEM_MAP.md:605 2026-11-29 — Recorded cabin sound (PS1 pack)
- worklog: WORKLOG.md:684 2026-11-28 10:34 (UTC+3) — Mahmut Berk Yaman (Claude Code) — branch v0.9-power-notes (started on v0.10-oxygen- | WORKLOG.md:1468 2026-11-29 03:07 (UTC+3) — Turan (Claude Code) — branch v0.21-merge — PS1 sound pack: cabin ambience, hull str | WORKLOG.md:1516 2026-11-29 04:09 (UTC+3) — SefaSelim (Claude Code) — branch v0.22-autopilot-wheel — Merge v0.23-ps1-sound
- last commit: 2026-11-29

### RadioSonarConfig — `Assets/Scripts/Radio/RadioSonarConfig.cs` (106 l, ~1421 tok, rank 1.1)
Every tunable value of the radio and sonar module (MAIN_GDD › Radyo ve sonar). Nothing gameplay-related is hard-coded in the station, the presenter or the audio.
- types: RadioSonarConfig (ScriptableObject) · ns UnderPressure.Radio
- uses: MorseTiming, RadioModuleSettings, RadioRanges
- used by: RadioAudio, RadioSonarPresenter, RadioSonarStation, StationInteractor · tools/tests: 1
- docs: SYSTEM_MAP.md:150 2026-11-28 — Radio, Morse and sonar code module
- worklog: WORKLOG.md:1525 2026-11-29 04:10 (UTC+3) — SefaSelim (Claude Code) — branch v0.22-autopilot-wheel — Morse code words cut to th | WORKLOG.md:1560 2026-11-29 06:52 (UTC+3) — SefaSelim (Claude Code) — branch v0.24-tutorial-torpedo-helm — Word gap, DÜMEN, han | WORKLOG.md:2563 2026-12-08 19:05 (UTC+3) — Turan (Claude Code) — branch v0.35-turan_dortOyuncuLobi — lobby operation picker be
- last commit: 2026-11-29

### RadioSonarPresenter — `Assets/Scripts/Radio/RadioSonarPresenter.cs` (917 l, ~10354 tok, rank 0.8)
Everything the players see and hear of the radio and sonar module (MAIN_GDD › Radyo ve sonar): the three phosphor screens, the scrolling Morse strip, the knobs turning, the buttons and keys moving, the lock lamp, the sonar contact…
- types: RadioSonarPresenter (MonoBehaviour), Screen · ns UnderPressure.Radio
- uses: Cue, Key, MorseMark, MorseTimeline, RadioAudio, RadioDirection, RadioDirectionText, RadioModuleState, RadioSonarConfig, RadioSonarStation, RadioStationParts, RadioTarget +3
- used by: CrewPanel, DangerMarkersHUD, GameSettings, InviteOverlay, MainMenuController, MenuBackdrop, OutroDirector, OxygenPresenter, PeriscopePresenter, TorpedoPresenter · tools/tests: 1
- placed: SampleScene x1 (RadioSonarStation)
- docs: SYSTEM_MAP.md:41 2026-11-28 — Radio and sonar station parts (for gameplay scripts) | SYSTEM_MAP.md:408 2026-11-28 — Torpedo joystick hookup (for the programmer) and wire cabinet glass cover | SYSTEM_MAP.md:439 2026-11-28 — Two-way radio hookup (for the programmer) | CURRENT_STATE.md:692 2026-12-08: SubmarineV2 Phase A second pass (test scene only, branch v0.34-mby_openToWork)
- worklog: WORKLOG.md:1807 2026-11-29 06:11 (UTC+3) — Turan (Claude Code) — branch v0.23-ps1-sound — Finale: water on the lens instead of | WORKLOG.md:2563 2026-12-08 19:05 (UTC+3) — Turan (Claude Code) — branch v0.35-turan_dortOyuncuLobi — lobby operation picker be | WORKLOG.md:2723 2026-12-08 19:16 (UTC+3) — Turan (Claude Code) — branch v0.35-turan_dortOyuncuLobi — merge origin/v0.34-mby_op
- last commit: 2026-11-28

### RadioSonarStation — `Assets/Scripts/Radio/RadioSonarStation.cs` (477 l, ~4888 tok, rank 1.8)
The radio and sonar module (MAIN_GDD › Radyo ve sonar): the sonar screen asks for a frequency and direction, the player tunes the two knobs, presses the direction, decodes the Morse word on the radio and types it on the sonar keyb…
- types: RadioSonarStation (NetworkBehaviour) · ns UnderPressure.Radio
- authority: server
- net: Cmd CmdSetKnob, CmdPressDirection, CmdTypeLetter, CmdBackspace, CmdSubmit · Rpc RpcPartPressed, RpcCodeJudged · SyncVar left, pressed, right, signalStart, state, systemIndex, targetDir, targetFrac, targetWhole, typed, unlockedAt, word · [Server]x4
- uses: MandatoryEventDirector, MorseCode, MorseTimeline, PowerFuseStation, RadioDirection, RadioModule, RadioModuleState, RadioSonarConfig, RadioTarget, SubmitResult, Typed
- used by: CaptureHandbook, DangerMarkersHUD, DetectionAlert, MandatoryEventDevKeys, RadioSonarPresenter, StationControl, StationInteractor, TorpedoStation, TutorialDirector · tools/tests: 3
- placed: SampleScene x1 (RadioSonarStation)
- docs: SYSTEM_MAP.md:150 2026-11-28 — Radio, Morse and sonar code module | SYSTEM_MAP.md:227 2026-11-28 — Power cut, fuse panel and mandatory events | CURRENT_STATE.md:169 2026-11-28 — Radio, Morse and sonar code module | CURRENT_STATE.md:220 2026-11-28 — Radio and sonar run on the ship's power
- worklog: WORKLOG.md:607 2026-11-28 09:42 (UTC+3) — Turan (Claude Code) — branch v0.7-radio-morse — Radio and sonar die with the power  | WORKLOG.md:1274 2026-11-28 22:14 (UTC+3) — Turan (Claude Code) — branch v0.19-sonar-torpedo — Counter-torpedo: sonar crosshair | WORKLOG.md:1347 2026-11-29 00:04 (UTC+3) — Mahmut Berk Yaman (Claude Code) — branch v0.19-ocean-map — Surfacing, detection hei
- last commit: 2026-11-28

### RadioStationParts — `Assets/Scripts/Radio/RadioStationParts.cs` (89 l, ~1047 tok, rank 0.8)
Finds the radio and sonar parts of the submarine model by name (SYSTEM_MAP › Radio and sonar station parts). Everything sits under Station_Soviet_Listening in the submarine FBX.
- types: RadioStationParts · ns UnderPressure.Radio
- uses: RadioDirection
- used by: RadioSonarPresenter · tools/tests: 1
- docs: SYSTEM_MAP.md:150 2026-11-28 — Radio, Morse and sonar code module
- worklog: WORKLOG.md:453 2026-11-28 05:38 (UTC+3) — Turan (Claude Code) — branch v0.5-merge — Radio, Morse and sonar code module
- last commit: 2026-11-28

### StationControl — `Assets/Scripts/Radio/StationControl.cs` (125 l, ~1180 tok, rank 0.9)
One clickable part of the radio and sonar station (a knob, a direction button or a key). Added at runtime by RadioSonarPresenter; builds its own trigger box from the part's meshes so the FBX and the prefab get no colliders.
- types: StationControlKind (enum, byte), StationControl (MonoBehaviour) · ns UnderPressure.Radio
- uses: AimTriggerBox, Key, RadioDirection, RadioSonarStation
- used by: RadioSonarPresenter, StationInteractor
- docs: SYSTEM_MAP.md:150 2026-11-28 — Radio, Morse and sonar code module | SYSTEM_MAP.md:227 2026-11-28 — Power cut, fuse panel and mandatory events | SYSTEM_MAP.md:408 2026-11-28 — Torpedo joystick hookup (for the programmer) and wire cabinet glass cover
- worklog: WORKLOG.md:453 2026-11-28 05:38 (UTC+3) — Turan (Claude Code) — branch v0.5-merge — Radio, Morse and sonar code module | WORKLOG.md:539 2026-11-28 07:10 (UTC+3) — Turan (Claude Code) — branch v0.7-radio-morse — Power-cut event, working fuse panel
- last commit: 2026-11-28

### StationInteractor — `Assets/Scripts/Radio/StationInteractor.cs` (358 l, ~3527 tok, rank 0.8)
Local player's hands on the radio and sonar station (MAIN_GDD › Radyo ve sonar): a centre crosshair aims at a StationControl; the wheel or a left-drag turns a knob and a click presses a button or a key of the sonar keyboard.
- types: StationInteractor (MonoBehaviour) · ns UnderPressure.Radio
- uses: CrosshairHUD, IAimDragTarget, IAimTarget, IHandsFullTarget, InviteOverlay, Key, PlayerAvatar, PlayerMotor, RadioDirectionText, RadioSonarConfig, RadioSonarStation, StationControl +2
- used by: OxygenPresenter, TorpedoPresenter, WireCabinetPresenter · tools/tests: 1
- placed: prefabs Player
- docs: SYSTEM_MAP.md:150 2026-11-28 — Radio, Morse and sonar code module | SYSTEM_MAP.md:567 2026-11-29 — v0.21-merge notes | SYSTEM_MAP.md:591 2026-11-29 — Crew handbook (code) | CURRENT_STATE.md:280 2026-11-28 — Merge v0.8-helm-drive + v0.12-oxygen-station (branch v0.13-merge) | CURRENT_STATE.md:287 2026-11-28 — Coral, seaweed, searchlight beams; crouch, zoom; HUD and helm details
- worklog: WORKLOG.md:1459 2026-11-29 04:00 (UTC+3) — SefaSelim (Claude Code) — branch v0.22-autopilot-wheel — Merge mby-merge_birleştirm | WORKLOG.md:1560 2026-11-29 06:52 (UTC+3) — SefaSelim (Claude Code) — branch v0.24-tutorial-torpedo-helm — Word gap, DÜMEN, han | WORKLOG.md:2723 2026-12-08 19:16 (UTC+3) — Turan (Claude Code) — branch v0.35-turan_dortOyuncuLobi — merge origin/v0.34-mby_op
- last commit: 2026-12-13

### AudioLevels — `Assets/Scripts/Settings/AudioLevels.cs` (183 l, ~1662 tok, rank 9.8)
The three volume channels the cabin's small handwheels turn (MAIN_GDD: Ayarlar — ses çarkları).
- types: AudioChannel (enum), AudioLevels, AudioRouter (MonoBehaviour) · ns UnderPressure.Settings
- authority: local
- uses: Voice
- used by: CabinHandwheel, CaptureHandbook, DefeatAudio, DefeatDirector, EndingRun, ExitHandwheel, FireExtinguisherAudio, GameFlow, GameMusic, GameSettings, HelmAudio, IntroAudio +9 · tools/tests: 1
- docs: SYSTEM_MAP.md:515 2026-11-29 — Cabin settings (exit and volume wheels) | SYSTEM_MAP.md:741 2026-12-08 — Proximity voice chat
- worklog: WORKLOG.md:1260 2026-11-29 00:12 (UTC+3) — SefaSelim (Claude Code) — branch v0.18-merge — Exit handwheel, three volume handwhe | WORKLOG.md:1789 2026-11-29 05:08 (UTC+3) — Turan (Claude Code) — branch v0.23-ps1-sound — Victory finale "Güvenli sular" | WORKLOG.md:2723 2026-12-08 19:16 (UTC+3) — Turan (Claude Code) — branch v0.35-turan_dortOyuncuLobi — merge origin/v0.34-mby_op
- last commit: 2026-12-08

### CabinHandwheel — `Assets/Scripts/Settings/CabinHandwheel.cs` (152 l, ~1536 tok, rank 0.9)
Shared part of the cabin's steel handwheels (the aft hatch's wheel and the three small volume wheels;
- types: CabinHandwheel (MonoBehaviour) · ns UnderPressure.Settings
- authority: local
- uses: AimTriggerBox, AudioChannel, AudioLevels, IAimTarget, InviteOverlay
- used by: CaptureHandbook, ExitHandwheel, VolumeHandwheel
- docs: SYSTEM_MAP.md:515 2026-11-29 — Cabin settings (exit and volume wheels)
- worklog: WORKLOG.md:1260 2026-11-29 00:12 (UTC+3) — SefaSelim (Claude Code) — branch v0.18-merge — Exit handwheel, three volume handwhe
- last commit: 2026-11-29

### ExitHandwheel — `Assets/Scripts/Settings/ExitHandwheel.cs` (99 l, ~919 tok, rank 0.8)
The aft hatch's handwheel is the way out of the game (MAIN_GDD: Ayarlar — çıkış çarkı;
- types: ExitHandwheel (CabinHandwheel) · ns UnderPressure.Settings
- uses: AudioLevels, CabinHandwheel, CrosshairHUD, GameFlow, IAimDragTarget, ReturnReason
- used by: CaptureHandbook · tools/tests: 1
- placed: SampleScene x1 (Exit_Handwheel)
- docs: SYSTEM_MAP.md:515 2026-11-29 — Cabin settings (exit and volume wheels) | SYSTEM_MAP.md:567 2026-11-29 — v0.21-merge notes
- worklog: WORKLOG.md:1260 2026-11-29 00:12 (UTC+3) — SefaSelim (Claude Code) — branch v0.18-merge — Exit handwheel, three volume handwhe | WORKLOG.md:1367 2026-11-29 01:44 (UTC+3) — SefaSelim (Claude Code) — branch v0.21-merge — Merge v0.19 + v0.20; wheels around t | WORKLOG.md:1576 2026-11-29 08:23 (UTC+3) — SefaSelim (Claude Code) — branch v0.25-main-menu — Main menu, settings, credits; ex
- last commit: 2026-11-29

### VolumeHandwheel — `Assets/Scripts/Settings/VolumeHandwheel.cs` (97 l, ~903 tok, rank 0.9)
A small steel handwheel by the aft hatch that sets one volume (MAIN_GDD: Ayarlar — ses çarkları): effects, music or speech. Used like the helm wheel: hold the left mouse button on it and turn it with the view;
- types: VolumeHandwheel (CabinHandwheel) · ns UnderPressure.Settings
- authority: local
- uses: AudioChannel, AudioLevels, CabinHandwheel, IAimDragTarget
- used by: CaptureHandbook · tools/tests: 1
- placed: SampleScene x3 (Volume_Wheel_Voice, Volume_Wheel_Music, Volume_Wheel_Sfx)
- docs: SYSTEM_MAP.md:515 2026-11-29 — Cabin settings (exit and volume wheels)
- worklog: WORKLOG.md:1260 2026-11-29 00:12 (UTC+3) — SefaSelim (Claude Code) — branch v0.18-merge — Exit handwheel, three volume handwhe | WORKLOG.md:1367 2026-11-29 01:44 (UTC+3) — SefaSelim (Claude Code) — branch v0.21-merge — Merge v0.19 + v0.20; wheels around t
- last commit: 2026-11-29

### CanyonLane — `Assets/Scripts/Submarine/CanyonLane.cs` (54 l, ~556 tok, rank 0.8)
The space the submarine's centre may move in: the open water of the canyon network (MAIN_GDD: Kanyon ağı — ağın dışına çıkılamaz). The rock walls stop the hull where they stand;
- types: CanyonLane · ns UnderPressure.SubmarineSystems
- uses: CanyonMapData
- used by: SubmarineDrive
- docs: SYSTEM_MAP.md:124 2026-11-28 — Canyon lane and route | SYSTEM_MAP.md:133 2026-11-28 — Canyon maze and minimap | CURRENT_STATE.md:140 2026-11-28 — Canyon bounds, hull never inside rock, recoil | CURRENT_STATE.md:150 2026-11-28 — Canyon maze, station, hidden minimap; scraping and side-hit fixes
- worklog: WORKLOG.md:409 2026-11-28 08:31 (UTC+3) — SefaSelim (Claude Code) — branch v0.8-helm-drive — Canyon bounds, hull never inside | WORKLOG.md:418 2026-11-28 10:11 (UTC+3) — SefaSelim (Claude Code) — branch v0.8-helm-drive — Canyon maze with station and hid
- last commit: 2026-11-28

### CanyonMinimap — `Assets/Scripts/Submarine/CanyonMinimap.cs` (173 l, ~1981 tok, rank 0.7)
The minimap of the canyon network (MAIN_GDD: Kanyon ağı — minimap): a top-down picture of the passages, clearings and the station drawn from CanyonMapData, plus where the submarine is and where it points.
- types: CanyonMinimap (MonoBehaviour) · ns UnderPressure.SubmarineSystems
- uses: CanyonMapData, Edge, Node, SubmarineDrive
- used by: SonarMapScreen
- placed: SampleScene x1 (SubmarineDrive)
- docs: SYSTEM_MAP.md:133 2026-11-28 — Canyon maze and minimap | SYSTEM_MAP.md:467 2026-11-28 — Helm sonar map screen | CURRENT_STATE.md:150 2026-11-28 — Canyon maze, station, hidden minimap; scraping and side-hit fixes | CURRENT_STATE.md:425 2026-11-28 — Helm sonar map screen (working, scene not saved)
- worklog: WORKLOG.md:418 2026-11-28 10:11 (UTC+3) — SefaSelim (Claude Code) — branch v0.8-helm-drive — Canyon maze with station and hid | WORKLOG.md:1110 2026-11-28 20:05 (UTC+3) — Mahmut Berk Yaman (Claude Code) — branch v0.13-merge — Helm sonar map screen (visua | WORKLOG.md:1150 2026-11-28 20:47 (UTC+3) — SefaSelim (Claude Code) — branch v0.18-merge — Merge v0.17-sonar-map-decor onto v0.
- last commit: 2026-11-28

### DetectionAlert — `Assets/Scripts/Submarine/DetectionAlert.cs` (113 l, ~1236 tok, rank 0.7)
Detection height (MAIN_GDD: Sürüş › Tespit yüksekliği, user decision 2026-11-28): above detectionDepth the boat can be heard from the surface, and staying there is punished harder and harder to force the crew back down: stage 1 (a…
- types: DetectionAlert (NetworkBehaviour) · ns UnderPressure.SubmarineSystems
- authority: server
- net: SyncVar lastVolley, stage · [Server]x1
- uses: MandatoryEventDirector, PowerFuseStation, RadioSonarStation, Step, SubmarineDrive, SubmarineDriveSettings, WireCabinetStation
- used by: PlayerInteractor
- placed: SampleScene x1 (SubmarineDrive)
- docs: SYSTEM_MAP.md:546 Ocean map rebuild (2026-11-28, branch v0.19-ocean-map) | CURRENT_STATE.md:507 2026-11-29 — Surfacing, detection height, retro levers, solid walls, glow vines (branch v0 | CURRENT_STATE.md:524 2026-11-29 02:21 (UTC+3) — Event spacing, torpedo rate, brief warnings
- worklog: WORKLOG.md:1347 2026-11-29 00:04 (UTC+3) — Mahmut Berk Yaman (Claude Code) — branch v0.19-ocean-map — Surfacing, detection hei | WORKLOG.md:1995 2026-11-29 11:17 (UTC+3) — Turan (Claude Code) — branch v0.29-menu-music — Morse lesson "!" and light on the f
- last commit: 2026-11-29

### HelmAudio — `Assets/Scripts/Submarine/HelmAudio.cs` (256 l, ~2664 tok, rank 0.7)
The sounds of the new boat's helm: the wheel's gear, the levers' notches and stops, and the engine's hum through the hull. Recorded handwheel sounds where the project has them, the rest made in code at the PS1 pack's 22 kHz.
- types: HelmAudio (MonoBehaviour) · ns UnderPressure.SubmarineSystems
- uses: AudioChannel, AudioLevels, HelmControlId, HelmFeelConfig, ModelPart, SeaLifeUtil, Shot, Source, Step, SubmarineDrive, SubmarineDriveSettings
- used by: HelmFeel
- docs: SYSTEM_MAP.md:779 2026-12-13 — Captain's room of the new boat (helm) | CURRENT_STATE.md:730 2026-12-13: Captain's room, helm (branch v0.40-turan_kaptanMekanikleri)
- worklog: WORKLOG.md:2723 2026-12-08 19:16 (UTC+3) — Turan (Claude Code) — branch v0.35-turan_dortOyuncuLobi — merge origin/v0.34-mby_op
- last commit: 2026-12-14

### HelmAutopilot — `Assets/Scripts/Submarine/HelmAutopilot.cs` (128 l, ~1511 tok, rank 0.8)
Steering help while a mandatory event runs (MAIN_GDD: Sürüş — event sırasında otopilot;
- types: HelmAutopilot · ns UnderPressure.SubmarineSystems
- uses: CanyonMapData, SubmarineDriveSettings
- used by: SubmarineDrive
- docs: SYSTEM_MAP.md:567 2026-11-29 — v0.21-merge notes
- worklog: WORKLOG.md:1395 2026-11-29 02:39 (UTC+3) — SefaSelim (Claude Code) — branch v0.21-merge — Hidden event autopilot; intro voice  | WORKLOG.md:1407 2026-11-29 03:12 (UTC+3) — SefaSelim (Claude Code) — branch v0.22-autopilot-wheel — Autopilot turns the wheel;
- last commit: 2026-11-29

### HelmFeel — `Assets/Scripts/Submarine/HelmFeel.cs` (172 l, ~1747 tok, rank 0.8)
The weight of the helm (MAIN_GDD › Sürüş): the wheel and the levers trail the hand a little, the speed lever falls into its notches, and every control knocks on its stop.
- types: HelmFeel (MonoBehaviour) · ns UnderPressure.SubmarineSystems
- authority: presentation
- uses: Detent, EndStop, HelmAudio, HelmControlId, HelmFeelConfig, HelmWheel, MechanicalSpring, Step, SubmarineDrive, SubmarineDriveSettings
- used by: HelmLever, HelmWheel · tools/tests: 1
- placed: SubmarineV2_Test x1 (HelmSystem)
- docs: SYSTEM_MAP.md:779 2026-12-13 — Captain's room of the new boat (helm) | CURRENT_STATE.md:730 2026-12-13: Captain's room, helm (branch v0.40-turan_kaptanMekanikleri)
- worklog: WORKLOG.md:2723 2026-12-08 19:16 (UTC+3) — Turan (Claude Code) — branch v0.35-turan_dortOyuncuLobi — merge origin/v0.34-mby_op
- last commit: 2026-12-14

### HelmFeelConfig — `Assets/Scripts/Submarine/HelmFeelConfig.cs` (62 l, ~826 tok, rank 5.3)
How the helm of the new boat feels and sounds (MAIN_GDD › Sürüş): heavy, worn steel. Presentation only: nothing here changes how the boat turns, dives or speeds up. Asset: Assets/Settings/Gameplay/HelmFeelConfig.asset.
- types: HelmFeelConfig (ScriptableObject) · ns UnderPressure.SubmarineSystems
- authority: presentation
- used by: HelmAudio, HelmFeel · tools/tests: 1
- docs: SYSTEM_MAP.md:779 2026-12-13 — Captain's room of the new boat (helm) | CURRENT_STATE.md:730 2026-12-13: Captain's room, helm (branch v0.40-turan_kaptanMekanikleri)
- worklog: WORKLOG.md:2723 2026-12-08 19:16 (UTC+3) — Turan (Claude Code) — branch v0.35-turan_dortOyuncuLobi — merge origin/v0.34-mby_op
- last commit: 2026-12-14

### HelmGauges — `Assets/Scripts/Submarine/HelmGauges.cs` (194 l, ~2373 tok, rank 2.6)
The helm console's dials come alive (MAIN_GDD: Sürüş): each needle follows the value it shows (KURS = heading, METR = depth, RUL = wheel angle, the far-left dial = speed) with a slight, constant tremble, and lags and settles like…
- types: HelmGauges (MonoBehaviour), Source (enum), Gauge · ns UnderPressure.SubmarineSystems
- uses: SeaLifeUtil, SubmarineDrive
- used by: DefeatAudio, FireExtinguisherAudio, GameMusic, HelmAudio, HydrophoneAudio, HydrophonePresenter, OutroAudio, OxygenAudio, TorpedoSound, TutorialRadio · tools/tests: 2
- placed: SampleScene x1 (SubmarineDrive); SubmarineV2_Test x1 (HelmSystem)
- docs: SYSTEM_MAP.md:7 2026-11-27 — Submarine art assembly | SYSTEM_MAP.md:669 2026-11-29 — Talking radio and handbook page authoring | SYSTEM_MAP.md:779 2026-12-13 — Captain's room of the new boat (helm) | CURRENT_STATE.md:7 2026-11-27 — Modular submarine | CURRENT_STATE.md:541 2026-11-29 03:13 — Crew handbook opens and turns pages (branch v0.21-merge, uncommitted)
- worklog: WORKLOG.md:2045 2026-11-29 11:40 (UTC+3) — SefaSelim (Claude Code) — branch v0.30-window-culling — Window culling: top-down pi | WORKLOG.md:2563 2026-12-08 19:05 (UTC+3) — Turan (Claude Code) — branch v0.35-turan_dortOyuncuLobi — lobby operation picker be | WORKLOG.md:2723 2026-12-08 19:16 (UTC+3) — Turan (Claude Code) — branch v0.35-turan_dortOyuncuLobi — merge origin/v0.34-mby_op
- last commit: 2026-12-14

### HelmLever — `Assets/Scripts/Submarine/HelmLever.cs` (171 l, ~1853 tok, rank 0.8)
A helm lever on the console right of the wheel (MAIN_GDD: Sürüş): SKOR is the notched speed lever (Stop / Slow / Half / Full), DIFF the nose lever (forward = nose down, back = nose up).
- types: HelmLever (MonoBehaviour) · ns UnderPressure.SubmarineSystems
- uses: HelmControlId, HelmFeel, IHelmControl, ModelPart, SeaLifeUtil, SubmarineDrive, SubmarineDriveSettings
- used by: SubmarineDrive · tools/tests: 1
- placed: SampleScene x2; SubmarineV2_Test x2 (Lever_Nose, Lever_Speed)
- docs: SYSTEM_MAP.md:102 2026-11-28 — Helm levers, gauges, sway | SYSTEM_MAP.md:779 2026-12-13 — Captain's room of the new boat (helm) | CURRENT_STATE.md:124 2026-11-28 — Sway, banking, speed and nose levers, live helm gauges
- worklog: WORKLOG.md:390 2026-11-28 07:04 (UTC+3) — SefaSelim (Claude Code) — branch v0.8-helm-drive — Sway and banking, speed and nose | WORKLOG.md:1235 2026-11-28 23:36 (UTC+3) — SefaSelim (Claude Code) — branch v0.18-merge — Helm labels and the wheel's straight | WORKLOG.md:2723 2026-12-08 19:16 (UTC+3) — Turan (Claude Code) — branch v0.35-turan_dortOyuncuLobi — merge origin/v0.34-mby_op
- last commit: 2026-12-14

### HelmLeverReadout — `Assets/Scripts/Submarine/HelmLeverReadout.cs` (83 l, ~927 tok, rank 0.6)
The small green LCD windows on the helm levers (MAIN_GDD: Sürüş › Kollar): SKOR shows the notch and the real speed ("YARIM 2.8"), DIFF shows which way the nose points and the depth from the start height ("DAL -1.8M").
- types: HelmLeverReadout (MonoBehaviour) · ns UnderPressure.SubmarineSystems
- uses: HelmControlId, ModelPart, PowerFuseStation, SeaLifeUtil, SubmarineDrive
- used by: - · tools/tests: 1
- placed: SampleScene x1; SubmarineV2_Test x1 (HelmSystem)
- docs: SYSTEM_MAP.md:546 Ocean map rebuild (2026-11-28, branch v0.19-ocean-map) | SYSTEM_MAP.md:779 2026-12-13 — Captain's room of the new boat (helm) | CURRENT_STATE.md:507 2026-11-29 — Surfacing, detection height, retro levers, solid walls, glow vines (branch v0
- worklog: WORKLOG.md:1347 2026-11-29 00:04 (UTC+3) — Mahmut Berk Yaman (Claude Code) — branch v0.19-ocean-map — Surfacing, detection hei | WORKLOG.md:2563 2026-12-08 19:05 (UTC+3) — Turan (Claude Code) — branch v0.35-turan_dortOyuncuLobi — lobby operation picker be | WORKLOG.md:2723 2026-12-08 19:16 (UTC+3) — Turan (Claude Code) — branch v0.35-turan_dortOyuncuLobi — merge origin/v0.34-mby_op
- last commit: 2026-12-14

### HelmWheel — `Assets/Scripts/Submarine/HelmWheel.cs` (298 l, ~3840 tok, rank 0.9)
Turns the helm wheel model by VisualWheel and answers where a view ray meets the wheel (MAIN_GDD: Sürüş — the wheel is grabbed anywhere with the left mouse button and dragged; no seat, no hands are drawn).
- types: HelmWheel (MonoBehaviour), Part (struct) · ns UnderPressure.SubmarineSystems
- authority: presentation
- uses: HelmControlId, HelmFeel, IHelmControl, SeaLifeUtil, SubmarineDrive, SubmarineDriveSettings
- used by: HelmFeel, SonarMapScreen, SubmarineDrive · tools/tests: 4
- placed: SampleScene x1 (SubmarineDrive); SubmarineV2_Test x1 (HelmSystem)
- docs: SYSTEM_MAP.md:41 2026-11-28 — Radio and sonar station parts (for gameplay scripts) | SYSTEM_MAP.md:498 2026-11-28 23:14 — Crosshair label, tutorial outlines and skip | SYSTEM_MAP.md:779 2026-12-13 — Captain's room of the new boat (helm) | CURRENT_STATE.md:86 2026-11-28 — Helm drive, no first-person limbs, marker crosshair, 1.3 km canyon | CURRENT_STATE.md:287 2026-11-28 — Coral, seaweed, searchlight beams; crouch, zoom; HUD and helm details
- worklog: WORKLOG.md:1244 2026-11-28 23:49 (UTC+3) — SefaSelim (Claude Code) — branch v0.18-merge — Wheel grips instead of the top band | WORKLOG.md:1560 2026-11-29 06:52 (UTC+3) — SefaSelim (Claude Code) — branch v0.24-tutorial-torpedo-helm — Word gap, DÜMEN, han | WORKLOG.md:2723 2026-12-08 19:16 (UTC+3) — Turan (Claude Code) — branch v0.35-turan_dortOyuncuLobi — merge origin/v0.34-mby_op
- last commit: 2026-12-14

### HullImpactFeel — `Assets/Scripts/Submarine/HullImpactFeel.cs` (132 l, ~1501 tok, rank 0.8)
What every player in the cabin feels when the hull hits rock (MAIN_GDD: Sürüş — çarpma): a muffled thud through the hull and a short camera shake, both scaled by how hard the hit was.
- types: HullImpactFeel (MonoBehaviour) · ns UnderPressure.SubmarineSystems
- uses: GameSettings, HullFeelAudio
- used by: SubmarineDrive, TorpedoPresenter · tools/tests: 1
- placed: SampleScene x1 (SubmarineDrive); SubmarineV2_Test x1 (HelmSystem)
- docs: SYSTEM_MAP.md:114 2026-11-28 — Hull collision and impact feel | SYSTEM_MAP.md:527 2026-11-28 — Counter-torpedo (sonar scope + helm joystick) | SYSTEM_MAP.md:605 2026-11-29 — Recorded cabin sound (PS1 pack) | CURRENT_STATE.md:133 2026-11-28 — Nose travel, hull collision, impact sound and shake | CURRENT_STATE.md:150 2026-11-28 — Canyon maze, station, hidden minimap; scraping and side-hit fixes
- worklog: WORKLOG.md:1516 2026-11-29 04:09 (UTC+3) — SefaSelim (Claude Code) — branch v0.22-autopilot-wheel — Merge v0.23-ps1-sound | WORKLOG.md:1576 2026-11-29 08:23 (UTC+3) — SefaSelim (Claude Code) — branch v0.25-main-menu — Main menu, settings, credits; ex | WORKLOG.md:2723 2026-12-08 19:16 (UTC+3) — Turan (Claude Code) — branch v0.35-turan_dortOyuncuLobi — merge origin/v0.34-mby_op
- last commit: 2026-11-29

### IHelmControl — `Assets/Scripts/Submarine/IHelmControl.cs` (39 l, ~433 tok, rank 3.1)
The helm's grabbable controls (MAIN_GDD: Sürüş). The id is what travels in the drive's commands.
- types: HelmControlId (enum, byte), IHelmControl (interface) · ns UnderPressure.SubmarineSystems
- uses: SubmarineDriveSettings
- used by: CaptureHandbook, CaptureSteering, HelmAudio, HelmFeel, HelmLever, HelmLeverReadout, HelmWheel, PlayerInteractor, SubmarineDrive · tools/tests: 1
- docs: SYSTEM_MAP.md:102 2026-11-28 — Helm levers, gauges, sway | SYSTEM_MAP.md:408 2026-11-28 — Torpedo joystick hookup (for the programmer) and wire cabinet glass cover | SYSTEM_MAP.md:498 2026-11-28 23:14 — Crosshair label, tutorial outlines and skip | CURRENT_STATE.md:124 2026-11-28 — Sway, banking, speed and nose levers, live helm gauges
- worklog: WORKLOG.md:390 2026-11-28 07:04 (UTC+3) — SefaSelim (Claude Code) — branch v0.8-helm-drive — Sway and banking, speed and nose | WORKLOG.md:1235 2026-11-28 23:36 (UTC+3) — SefaSelim (Claude Code) — branch v0.18-merge — Helm labels and the wheel's straight
- last commit: 2026-11-28

### SonarCompass — `Assets/Scripts/Submarine/SonarCompass.cs` (130 l, ~1703 tok, rank 0.6)
The four small compass lamps on the helm sonar screen's frame (MAIN_GDD: Sonar minimap ekranı › Pusula): K (kuzey, north) at the top, G (güney) at the bottom, D (doğu) on the right, B (batı) on the left.
- types: SonarCompass (MonoBehaviour), Lamp (enum) · ns UnderPressure.SubmarineSystems
- uses: LampGlow, ModelPart, PowerFuseStation, SeaLifeUtil, Step, SubmarineDrive
- used by: - · tools/tests: 1
- placed: SampleScene x1; SubmarineV2_Test x1 (HelmSystem)
- docs: SYSTEM_MAP.md:546 Ocean map rebuild (2026-11-28, branch v0.19-ocean-map) | SYSTEM_MAP.md:779 2026-12-13 — Captain's room of the new boat (helm) | CURRENT_STATE.md:498 2026-11-28 — New ocean map, compass lamps, sea floor life (branch v0.19-ocean-map, uncommi | CURRENT_STATE.md:692 2026-12-08: SubmarineV2 Phase A second pass (test scene only, branch v0.34-mby_openToWork)
- worklog: WORKLOG.md:1330 2026-11-28 22:20 (UTC+3) — Mahmut Berk Yaman (Claude Code) — branch v0.19-ocean-map — New ocean map, compass l | WORKLOG.md:2723 2026-12-08 19:16 (UTC+3) — Turan (Claude Code) — branch v0.35-turan_dortOyuncuLobi — merge origin/v0.34-mby_op
- last commit: 2026-12-14

### SonarMapScreen — `Assets/Scripts/Submarine/SonarMapScreen.cs` (508 l, ~6445 tok, rank 0.6)
The helm's sonar map screen (MAIN_GDD: Sonar minimap ekranı): a 3D, phosphor-green picture of the canyon round the submarine on the octagonal CRT between the DIFF lever and the torpedo joystick.
- types: SonarMapScreen (MonoBehaviour) · ns UnderPressure.SubmarineSystems
- uses: CanyonMapData, CanyonMinimap, Part, PowerFuseStation, SubmarineDrive
- placed: SampleScene x1
- docs: SYSTEM_MAP.md:467 2026-11-28 — Helm sonar map screen | SYSTEM_MAP.md:546 Ocean map rebuild (2026-11-28, branch v0.19-ocean-map) | CURRENT_STATE.md:425 2026-11-28 — Helm sonar map screen (working, scene not saved) | CURRENT_STATE.md:438 2026-11-28 — Sonar map: drawn by the ping, wiped by the echo (scene saved 20:36)
- worklog: WORKLOG.md:1134 2026-11-28 20:36 (UTC+3) — Mahmut Berk Yaman (Claude Code) — branch v0.13-merge — Sonar map drawn by the ping, | WORKLOG.md:1150 2026-11-28 20:47 (UTC+3) — SefaSelim (Claude Code) — branch v0.18-merge — Merge v0.17-sonar-map-decor onto v0. | WORKLOG.md:1330 2026-11-28 22:20 (UTC+3) — Mahmut Berk Yaman (Claude Code) — branch v0.19-ocean-map — New ocean map, compass l
- last commit: 2026-11-29

### SubmarineCollision — `Assets/Scripts/Submarine/SubmarineCollision.cs` (332 l, ~4054 tok, rank 6.3)
Keeps the submarine's hull out of the rocks and the sea floor, and inside the canyon (MAIN_GDD: Sürüş — kayalar denizaltıyı durdurur, kanyonun dışına çıkılamaz).
- types: SubmarineCollision, Result (struct) · ns UnderPressure.SubmarineSystems
- used by: SubmarineDrive
- docs: SYSTEM_MAP.md:114 2026-11-28 — Hull collision and impact feel | SYSTEM_MAP.md:124 2026-11-28 — Canyon lane and route | CURRENT_STATE.md:133 2026-11-28 — Nose travel, hull collision, impact sound and shake | CURRENT_STATE.md:140 2026-11-28 — Canyon bounds, hull never inside rock, recoil
- worklog: WORKLOG.md:2045 2026-11-29 11:40 (UTC+3) — SefaSelim (Claude Code) — branch v0.30-window-culling — Window culling: top-down pi | WORKLOG.md:2563 2026-12-08 19:05 (UTC+3) — Turan (Claude Code) — branch v0.35-turan_dortOyuncuLobi — lobby operation picker be | WORKLOG.md:2723 2026-12-08 19:16 (UTC+3) — Turan (Claude Code) — branch v0.35-turan_dortOyuncuLobi — merge origin/v0.34-mby_op
- last commit: 2026-11-28

### SubmarineDrive — `Assets/Scripts/Submarine/SubmarineDrive.cs` (771 l, ~9936 tok, rank 3.8)
The submarine's movement (MAIN_GDD: Sürüş): the notched speed lever sets the speed, the wheel turns the heading, the nose lever tilts the bow up or down so the submarine climbs or dives (between depth limits).
- types: SubmarineDrive (NetworkBehaviour) · ns UnderPressure.SubmarineSystems
- authority: presentation, server
- net: Cmd CmdGrab, CmdRelease, CmdSetControl · Rpc RpcHullImpact, RpcHullSound · SyncVar depth, engineHeld, eventAssist, heading, helmOwner, nose, noseOwner, noseTarget, position, scrape, speed, speedNotch
- uses: CabinAmbience, CanyonLane, CanyonMapData, HelmAutopilot, HelmControlId, HelmLever, HelmWheel, HullImpactFeel, HullSoundMessage, IHelmControl, MandatoryEventDirector, Node +6
- used by: CabinAmbience, CanyonMinimap, CaptureHandbook, CaptureSteering, DetectionAlert, HelmAudio, HelmFeel, HelmGauges, HelmLever, HelmLeverReadout, HelmWheel, MandatoryEventDevKeys +8 · tools/tests: 1
- placed: SampleScene x1 (SubmarineDrive); SubmarineV2_Test x1 (HelmSystem)
- docs: SYSTEM_MAP.md:72 2026-11-28 — Helm drive and crosshair | SYSTEM_MAP.md:679 2026-11-29 — Victory finale "Güvenli sular" | SYSTEM_MAP.md:779 2026-12-13 — Captain's room of the new boat (helm) | CURRENT_STATE.md:86 2026-11-28 — Helm drive, no first-person limbs, marker crosshair, 1.3 km canyon | CURRENT_STATE.md:614 2026-11-29 05:08 (UTC+3) — Victory finale "Güvenli sular"
- worklog: WORKLOG.md:1789 2026-11-29 05:08 (UTC+3) — Turan (Claude Code) — branch v0.23-ps1-sound — Victory finale "Güvenli sular" | WORKLOG.md:1800 2026-11-29 05:25 (UTC+3) — Turan (Claude Code) — branch v0.23-ps1-sound — F4 dev key: jump to the exit | WORKLOG.md:2723 2026-12-08 19:16 (UTC+3) — Turan (Claude Code) — branch v0.35-turan_dortOyuncuLobi — merge origin/v0.34-mby_op
- last commit: 2026-12-14

### SubmarineDriveSettings — `Assets/Scripts/Submarine/SubmarineDriveSettings.cs` (185 l, ~2494 tok, rank 28.8)
Tuning for the submarine drive and the helm controls (MAIN_GDD: Sürüş — the wheel steers left/right, the notched speed lever sets the speed, the nose lever tilts the bow up/down to change depth;
- types: SubmarineDriveSettings (ScriptableObject) · ns UnderPressure.SubmarineSystems
- used by: DetectionAlert, HelmAudio, HelmAutopilot, HelmFeel, HelmLever, HelmWheel, IHelmControl, PlayerInteractor, SubmarineDrive · tools/tests: 1
- docs: SYSTEM_MAP.md:72 2026-11-28 — Helm drive and crosshair | CURRENT_STATE.md:86 2026-11-28 — Helm drive, no first-person limbs, marker crosshair, 1.3 km canyon | CURRENT_STATE.md:498 2026-11-28 — New ocean map, compass lamps, sea floor life (branch v0.19-ocean-map, uncommi
- worklog: WORKLOG.md:1407 2026-11-29 03:12 (UTC+3) — SefaSelim (Claude Code) — branch v0.22-autopilot-wheel — Autopilot turns the wheel; | WORKLOG.md:1500 2026-11-29 03:45 (UTC+3) — Turan (Claude Code) — branch v0.21-merge — Pack sounds on rock hits, grinding, torp | WORKLOG.md:2563 2026-12-08 19:05 (UTC+3) — Turan (Claude Code) — branch v0.35-turan_dortOyuncuLobi — lobby operation picker be
- last commit: 2026-11-29

### WindowCulling — `Assets/Scripts/Submarine/WindowCulling.cs` (187 l, ~2066 tok, rank 1.1)
Window (portal) culling for the cabin view: from inside the cabin the outside world can only be seen through the bow glass, so outside objects that no line from the eye through the glass can reach are not drawn (user, 2026-11-29:…
- types: WindowCulling (MonoBehaviour) · ns UnderPressure.SubmarineSystems
- authority: local
- uses: EndingRun, PlayerAvatar, SeaLifeUtil
- used by: - · tools/tests: 1
- placed: SampleScene x1 (Render_WindowCulling)
- docs: SYSTEM_MAP.md:711 2026-11-29: window culling
- worklog: WORKLOG.md:2016 2026-11-29 11:27 (UTC+3) — SefaSelim (Claude Code) — branch v0.30-window-culling — Window (portal) culling for | WORKLOG.md:2028 2026-11-29 11:29 (UTC+3) — Turan (Claude Code) — branch v0.29-menu-music — Merge v0.30-window-culling into v0.
- last commit: 2026-11-29

### TorpedoBattle — `Assets/Scripts/Torpedo/Logic/TorpedoBattle.cs` (508 l, ~5492 tok, rank 28.2)
A 2D point or direction on the sea plane (x = east, y = north, i.e. world x / world z), metres.
- types: Vec2 (struct), ContactKind (enum, byte), Contact, BattleEventKind (enum, byte), BattleEvent (struct), TorpedoSettings, TorpedoBattle, PendingSpawn (struct), +1 more · ns UnderPressure.Torpedo.Logic
- used by: CaptureHandbook, DangerMarkersHUD, HydrophonePresenter, HydrophoneStation, RopeSimTests, SonarScopePresenter, TorpedoBattleTests, TorpedoConfig, TorpedoPresenter, TorpedoStation
- docs: SYSTEM_MAP.md:527 2026-11-28 — Counter-torpedo (sonar scope + helm joystick) | SYSTEM_MAP.md:605 2026-11-29 — Recorded cabin sound (PS1 pack)
- worklog: WORKLOG.md:1383 2026-11-29 02:21 (UTC+3) — SefaSelim (Claude Code) — branch v0.21-merge — Events spaced apart; slower American | WORKLOG.md:1540 2026-11-29 05:28 (UTC+3) — SefaSelim (Claude Code) — branch v0.24-tutorial-torpedo-helm — Tutorial: torpedo, h | WORKLOG.md:1560 2026-11-29 06:52 (UTC+3) — SefaSelim (Claude Code) — branch v0.24-tutorial-torpedo-helm — Word gap, DÜMEN, han
- last commit: 2026-11-29

### SonarScopePresenter — `Assets/Scripts/Torpedo/SonarScopePresenter.cs` (364 l, ~4602 tok, rank 1.0)
Draws the counter-torpedo battle on the American sonar's contact CRT (MAIN_GDD › Karşı torpido), on every peer: a bow-up 360° scope whose sweep makes the American submarines and torpedoes glow, the large crosshair the helm's joyst…
- types: SonarScopePresenter (MonoBehaviour), Blast (struct) · ns UnderPressure.Torpedo
- uses: ContactKind, Cue, TorpedoConfig, TorpedoContactNet, TorpedoFx, TorpedoSettings, TorpedoSound, TorpedoStation
- used by: FireExtinguisherAudio, FireExtinguisherFx, FireExtinguisherPresenter, OxygenAudio, OxygenPresenter, TorpedoPresenter · tools/tests: 1
- placed: SampleScene x1 (TorpedoStation)
- docs: SYSTEM_MAP.md:527 2026-11-28 — Counter-torpedo (sonar scope + helm joystick)
- worklog: WORKLOG.md:1274 2026-11-28 22:14 (UTC+3) — Turan (Claude Code) — branch v0.19-sonar-torpedo — Counter-torpedo: sonar crosshair | WORKLOG.md:1294 2026-11-28 22:54 (UTC+3) — Turan (Claude Code) — branch v0.19-sonar-torpedo — Counter-torpedo: torpedoes only 
- last commit: 2026-11-29

### TorpedoConfig — `Assets/Scripts/Torpedo/TorpedoConfig.cs` (73 l, ~984 tok, rank 1.3)
Every tunable value of the counter-torpedo station (MAIN_GDD › Karşı torpido): the battle rules, the joystick, the sonar scope and the helm torpedo screen. Asset: Assets/Settings/Gameplay/TorpedoConfig.asset.
- types: TorpedoConfig (ScriptableObject) · ns UnderPressure.Torpedo
- uses: TorpedoSettings
- used by: SonarScopePresenter, TorpedoJoystick, TorpedoJoystickControl, TorpedoPresenter, TorpedoStation · tools/tests: 1
- docs: SYSTEM_MAP.md:527 2026-11-28 — Counter-torpedo (sonar scope + helm joystick) | SYSTEM_MAP.md:605 2026-11-29 — Recorded cabin sound (PS1 pack)
- worklog: WORKLOG.md:1383 2026-11-29 02:21 (UTC+3) — SefaSelim (Claude Code) — branch v0.21-merge — Events spaced apart; slower American | WORKLOG.md:1395 2026-11-29 02:39 (UTC+3) — SefaSelim (Claude Code) — branch v0.21-merge — Hidden event autopilot; intro voice  | WORKLOG.md:1560 2026-11-29 06:52 (UTC+3) — SefaSelim (Claude Code) — branch v0.24-tutorial-torpedo-helm — Word gap, DÜMEN, han
- last commit: 2026-11-29

### TorpedoFireButton — `Assets/Scripts/Torpedo/TorpedoFireButton.cs` (136 l, ~1441 tok, rank 0.7)
The red fire button to the right of the TORPEDA joystick (MAIN_GDD › Karşı torpido, user decision 2026-11-28): aim at it with the crosshair and left-click to launch a torpedo at the sonar's crosshair.
- types: TorpedoFireButton (MonoBehaviour) · ns UnderPressure.Torpedo
- uses: AimTriggerBox, IAimTarget, TorpedoFx, TorpedoStation, ViewKick
- used by: CaptureHandbook · tools/tests: 1
- placed: SampleScene x1 (Torpedo_Fire_Button)
- docs: SYSTEM_MAP.md:527 2026-11-28 — Counter-torpedo (sonar scope + helm joystick)
- worklog: WORKLOG.md:1294 2026-11-28 22:54 (UTC+3) — Turan (Claude Code) — branch v0.19-sonar-torpedo — Counter-torpedo: torpedoes only  | WORKLOG.md:1307 2026-11-28 23:33 (UTC+3) — Turan (Claude Code) — branch v0.19-sonar-torpedo — Bigger fire button, slower Ameri | WORKLOG.md:1627 2026-11-29 09:16 (UTC+3) — SefaSelim (Claude Code) — branch v0.25-main-menu — One crew button, built like the 
- last commit: 2026-11-29

### TorpedoJoystick — `Assets/Scripts/Torpedo/TorpedoJoystick.cs` (113 l, ~1139 tok, rank 0.8)
The TORPEDA joystick on the helm console (MAIN_GDD › Karşı torpido), drawn on every peer: the stick tilts with the holder's hand (the local holder sees their own tilt at once, the others the synced tilt), springs back to the centr…
- types: TorpedoJoystick (MonoBehaviour) · ns UnderPressure.Torpedo
- uses: AimTriggerBox, TorpedoConfig, TorpedoFx, TorpedoJoystickControl, TorpedoStation
- used by: TorpedoJoystickControl · tools/tests: 1
- placed: SampleScene x1
- docs: SYSTEM_MAP.md:527 2026-11-28 — Counter-torpedo (sonar scope + helm joystick)
- worklog: WORKLOG.md:1274 2026-11-28 22:14 (UTC+3) — Turan (Claude Code) — branch v0.19-sonar-torpedo — Counter-torpedo: sonar crosshair | WORKLOG.md:1395 2026-11-29 02:39 (UTC+3) — SefaSelim (Claude Code) — branch v0.21-merge — Hidden event autopilot; intro voice 
- last commit: 2026-11-29

### TorpedoJoystickControl — `Assets/Scripts/Torpedo/TorpedoJoystickControl.cs` (162 l, ~1585 tok, rank 0.7)
The joystick's aim target for the local player's crosshair (StationInteractor): hold the left mouse button on the grip to take the stick.
- types: TorpedoJoystickControl (MonoBehaviour) · ns UnderPressure.Torpedo
- uses: IAimDragTarget, TorpedoConfig, TorpedoJoystick, TorpedoStation, ViewKick
- used by: TorpedoJoystick
- docs: SYSTEM_MAP.md:527 2026-11-28 — Counter-torpedo (sonar scope + helm joystick) | SYSTEM_MAP.md:567 2026-11-29 — v0.21-merge notes
- worklog: WORKLOG.md:1274 2026-11-28 22:14 (UTC+3) — Turan (Claude Code) — branch v0.19-sonar-torpedo — Counter-torpedo: sonar crosshair | WORKLOG.md:1294 2026-11-28 22:54 (UTC+3) — Turan (Claude Code) — branch v0.19-sonar-torpedo — Counter-torpedo: torpedoes only  | WORKLOG.md:1395 2026-11-29 02:39 (UTC+3) — SefaSelim (Claude Code) — branch v0.21-merge — Hidden event autopilot; intro voice 
- last commit: 2026-11-29

### TorpedoPresenter — `Assets/Scripts/Torpedo/TorpedoPresenter.cs` (361 l, ~4028 tok, rank 0.7)
Everything the counter-torpedo battle shows and plays outside the sonar scope (MAIN_GDD › Karşı torpido), on every peer: the helm's torpedo screen (READY / LOADING, dark without power), the red torpedo alarm lamps while an America…
- types: TorpedoPresenter (MonoBehaviour) · ns UnderPressure.Torpedo
- uses: ContactKind, Cue, HullFeelAudio, HullImpactFeel, Screen, ShipPower, SonarScopePresenter, StationInteractor, SubmarineDrive, TorpedoConfig, TorpedoContactNet, TorpedoFx +3
- used by: EndingRun · tools/tests: 1
- placed: SampleScene x1 (TorpedoStation)
- docs: SYSTEM_MAP.md:527 2026-11-28 — Counter-torpedo (sonar scope + helm joystick) | SYSTEM_MAP.md:605 2026-11-29 — Recorded cabin sound (PS1 pack)
- worklog: WORKLOG.md:1516 2026-11-29 04:09 (UTC+3) — SefaSelim (Claude Code) — branch v0.22-autopilot-wheel — Merge v0.23-ps1-sound | WORKLOG.md:1560 2026-11-29 06:52 (UTC+3) — SefaSelim (Claude Code) — branch v0.24-tutorial-torpedo-helm — Word gap, DÜMEN, han | WORKLOG.md:1576 2026-11-29 08:23 (UTC+3) — SefaSelim (Claude Code) — branch v0.25-main-menu — Main menu, settings, credits; ex
- last commit: 2026-11-29

### TorpedoSound — `Assets/Scripts/Torpedo/TorpedoSound.cs` (367 l, ~4214 tok, rank 0.9)
Procedural sounds of the counter-torpedo battle (MAIN_GDD › Karşı torpido), no audio files, like OxygenAudio: the launch (a deep tube thump, compressed air, the tube door), the dry click of an empty tube, the button's click, the s…
- types: TorpedoSound (MonoBehaviour), Cue (enum) · ns UnderPressure.Torpedo
- uses: Source
- used by: CrewPanel, DefeatDirector, FireExtinguisherPresenter, InGameSettings, LobbyOperationFolder, LobbyPanel, MainMenuController, MenuWidgets, OxygenPresenter, PowerFusePresenter, RadioSonarPresenter, SonarScopePresenter +2
- docs: SYSTEM_MAP.md:527 2026-11-28 — Counter-torpedo (sonar scope + helm joystick) | SYSTEM_MAP.md:605 2026-11-29 — Recorded cabin sound (PS1 pack)
- worklog: WORKLOG.md:1315 2026-11-28 23:47 (UTC+3) — Turan (Claude Code) — branch v0.19-sonar-torpedo — Our torpedo runs visibly from th | WORKLOG.md:1560 2026-11-29 06:52 (UTC+3) — SefaSelim (Claude Code) — branch v0.24-tutorial-torpedo-helm — Word gap, DÜMEN, han | WORKLOG.md:1995 2026-11-29 11:17 (UTC+3) — Turan (Claude Code) — branch v0.29-menu-music — Morse lesson "!" and light on the f
- last commit: 2026-11-29

### TorpedoStation — `Assets/Scripts/Torpedo/TorpedoStation.cs` (404 l, ~4416 tok, rank 2.8)
What a peer should show or play for one moment of the battle (sent with RpcFx).
- types: TorpedoFx (enum, byte), TorpedoContactNet (struct), TorpedoStation (NetworkBehaviour) · ns UnderPressure.Torpedo
- authority: server
- net: Cmd CmdGrab, CmdStick, CmdFire, CmdRelease · Rpc RpcFx · SyncVar aim, hits, holder, reloadEndsAt, stick, sunk, sunkAt, waveActive · Sync* Contacts, contacts · [Server]x4
- uses: BattleEvent, BattleEventKind, Contact, ContactKind, GameFlow, MandatoryEventDirector, PowerFuseStation, RadioModuleState, RadioSonarStation, ReturnReason, TorpedoBattle, TorpedoConfig +3
- used by: CabinAmbience, CaptureHandbook, DangerMarkersHUD, DefeatDirector, EndingRun, HydrophoneStation, MandatoryEventDevKeys, SonarScopePresenter, TorpedoFireButton, TorpedoJoystick, TorpedoJoystickControl, TorpedoPresenter +1 · tools/tests: 1
- placed: SampleScene x1 (TorpedoStation)
- docs: SYSTEM_MAP.md:527 2026-11-28 — Counter-torpedo (sonar scope + helm joystick) | SYSTEM_MAP.md:696 2026-11-29 — Defeat ending "Sessizlik" | SYSTEM_MAP.md:792 2026-12-15 — Radar room hydrophone, muffled sound, fire station gauge
- worklog: WORKLOG.md:1576 2026-11-29 08:23 (UTC+3) — SefaSelim (Claude Code) — branch v0.25-main-menu — Main menu, settings, credits; ex | WORKLOG.md:1789 2026-11-29 05:08 (UTC+3) — Turan (Claude Code) — branch v0.23-ps1-sound — Victory finale "Güvenli sular" | WORKLOG.md:2723 2026-12-08 19:16 (UTC+3) — Turan (Claude Code) — branch v0.35-turan_dortOyuncuLobi — merge origin/v0.34-mby_op
- last commit: 2026-11-29

### TutorialConfig — `Assets/Scripts/Tutorial/TutorialConfig.cs` (202 l, ~2535 tok, rank 115.0)
Tuning and lines for the start-of-game tutorial (MAIN_GDD › Başlangıç eğitimi): the radio voice teaches each puzzle once, in order, in a darkened cabin with a spotlight on the puzzle;
- types: TutorialConfig (ScriptableObject), Puzzle (enum), Spot, Line, Step, DarkLight · ns UnderPressure.Tutorial
- used by: CaptureSteering, CharacterShadowLight, CrewButton, CrewLockersPresenter, CrewPanel, DangerMarkersHUD, DefeatStage, DefeatTrackScreen, DetectionAlert, EndStop, FireExtinguisherAudio, FireExtinguisherFx +31 · tools/tests: 7
- docs: SYSTEM_MAP.md:124 2026-11-28 — Canyon lane and route | SYSTEM_MAP.md:498 2026-11-28 23:14 — Crosshair label, tutorial outlines and skip | SYSTEM_MAP.md:605 2026-11-29 — Recorded cabin sound (PS1 pack) | CURRENT_STATE.md:140 2026-11-28 — Canyon bounds, hull never inside rock, recoil | CURRENT_STATE.md:356 2026-11-28: Tutorial opening without a spotlight; fuse panel lamps dark too
- worklog: WORKLOG.md:1956 2026-11-29 10:55 (UTC+3) — SefaSelim (Claude Code) — branch v0.28-merge — Tutorial starts alone; invite lesson | WORKLOG.md:1995 2026-11-29 11:17 (UTC+3) — Turan (Claude Code) — branch v0.29-menu-music — Morse lesson "!" and light on the f | WORKLOG.md:2045 2026-11-29 11:40 (UTC+3) — SefaSelim (Claude Code) — branch v0.30-window-culling — Window culling: top-down pi
- last commit: 2026-11-29

### TutorialDirector — `Assets/Scripts/Tutorial/TutorialDirector.cs` (391 l, ~4398 tok, rank 1.1)
The start-of-game tutorial (MAIN_GDD › Başlangıç eğitimi), server side.
- types: TutorialDirector (NetworkBehaviour), Phase (enum) · ns UnderPressure.Tutorial
- net: Cmd CmdSkip · Rpc RpcSay, RpcEnd · SyncVar active, crewAboard, finished, hint, step · [Server]x1
- uses: FuseCode, FuseLetter, MandatoryEventDirector, OxygenEventKind, OxygenStation, PowerEventKind, PowerFuseStation, Puzzle, RadioModuleState, RadioSonarStation, Step, SubmarineDrive +6
- used by: CaptureHandbook, CrewButton, DangerMarkersHUD, TutorialPresenter · tools/tests: 1
- placed: SampleScene x1 (Tutorial)
- docs: SYSTEM_MAP.md:381 2026-11-28 — Tutorial | SYSTEM_MAP.md:498 2026-11-28 23:14 — Crosshair label, tutorial outlines and skip | SYSTEM_MAP.md:605 2026-11-29 — Recorded cabin sound (PS1 pack) | CURRENT_STATE.md:320 2026-11-28 — Start-of-game tutorial (branch v0.15-tutorial) | CURRENT_STATE.md:692 2026-12-08: SubmarineV2 Phase A second pass (test scene only, branch v0.34-mby_openToWork)
- worklog: WORKLOG.md:2045 2026-11-29 11:40 (UTC+3) — SefaSelim (Claude Code) — branch v0.30-window-culling — Window culling: top-down pi | WORKLOG.md:2563 2026-12-08 19:05 (UTC+3) — Turan (Claude Code) — branch v0.35-turan_dortOyuncuLobi — lobby operation picker be | WORKLOG.md:2723 2026-12-08 19:16 (UTC+3) — Turan (Claude Code) — branch v0.35-turan_dortOyuncuLobi — merge origin/v0.34-mby_op
- last commit: 2026-11-29

### TutorialPresenter — `Assets/Scripts/Tutorial/TutorialPresenter.cs` (459 l, ~5149 tok, rank 0.7)
What every player sees and hears of the tutorial (MAIN_GDD › Başlangıç eğitimi): the cabin lights go down (the power-cut look of ShipPower, dark but not black) while it runs, a warm spotlight from the ceiling falls on the puzzle b…
- types: TutorialPresenter (MonoBehaviour) · ns UnderPressure.Tutorial
- uses: DarkLight, GameSettings, InviteOverlay, Line, Mode, PowerFuseStation, Puzzle, ShipPower, Spot, Step, TutorialConfig, TutorialDirector +2
- used by: EndingRun · tools/tests: 1
- placed: SampleScene x1 (Tutorial)
- docs: SYSTEM_MAP.md:381 2026-11-28 — Tutorial | SYSTEM_MAP.md:498 2026-11-28 23:14 — Crosshair label, tutorial outlines and skip | SYSTEM_MAP.md:567 2026-11-29 — v0.21-merge notes | CURRENT_STATE.md:320 2026-11-28 — Start-of-game tutorial (branch v0.15-tutorial) | CURRENT_STATE.md:346 2026-11-28: Orange hand icon; tutorial darkens the cabinet lamp and helm LED
- worklog: WORKLOG.md:1893 2026-11-29 10:01 (UTC+3) — SefaSelim (Claude Code) — branch v0.28-merge — No top status line; intro and tutori | WORKLOG.md:1927 2026-11-29 10:28 (UTC+3) — SefaSelim (Claude Code) — branch v0.28-merge — Tutorial: Morse chart spotlight cent | WORKLOG.md:1956 2026-11-29 10:55 (UTC+3) — SefaSelim (Claude Code) — branch v0.28-merge — Tutorial starts alone; invite lesson
- last commit: 2026-11-29

### TutorialRadio — `Assets/Scripts/Tutorial/TutorialRadio.cs` (247 l, ~2622 tok, rank 0.8)
The R-48 radio the tutorial voice speaks from (MAIN_GDD › Eğitim telsizi).
- types: TutorialRadio (MonoBehaviour) · ns UnderPressure.Tutorial
- uses: AudioChannel, AudioLevels, Source, Voice
- used by: CaptureHandbook, TutorialPresenter · tools/tests: 1
- placed: SampleScene x1
- docs: SYSTEM_MAP.md:381 2026-11-28 — Tutorial | SYSTEM_MAP.md:669 2026-11-29 — Talking radio and handbook page authoring | CURRENT_STATE.md:320 2026-11-28 — Start-of-game tutorial (branch v0.15-tutorial)
- worklog: WORKLOG.md:911 2026-11-28 13:30 (UTC+3) — SefaSelim (Claude Code) — branch v0.15-tutorial — Start-of-game tutorial | WORKLOG.md:1260 2026-11-29 00:12 (UTC+3) — SefaSelim (Claude Code) — branch v0.18-merge — Exit handwheel, three volume handwhe | WORKLOG.md:1687 2026-11-29 06:37 (UTC+3) — Mahmut Berk Yaman (Claude Code) — branch v0.22-autopilot-wheel — Talking R-48 radio
- last commit: 2026-11-29

### CrosshairHUD — `Assets/Scripts/UI/CrosshairHUD.cs` (429 l, ~4749 tok, rank 0.9)
Local player's screen overlay (MAIN_GDD: no first-person limbs; a large felt-tip-marker crosshair in the centre that turns yellow while it is on something that can be used, faded yellow when someone else holds it;
- types: CrosshairHUD (MonoBehaviour) · ns UnderPressure.UI
- uses: DangerMarkersHUD
- used by: ExitHandwheel, PlayerAvatar, PlayerInteractor, StationInteractor
- docs: SYSTEM_MAP.md:72 2026-11-28 — Helm drive and crosshair | SYSTEM_MAP.md:567 2026-11-29 — v0.21-merge notes | SYSTEM_MAP.md:605 2026-11-29 — Recorded cabin sound (PS1 pack) | CURRENT_STATE.md:86 2026-11-28 — Helm drive, no first-person limbs, marker crosshair, 1.3 km canyon | CURRENT_STATE.md:374 2026-11-28: White fist icon; start-area sea life travels with the submarine
- worklog: WORKLOG.md:1383 2026-11-29 02:21 (UTC+3) — SefaSelim (Claude Code) — branch v0.21-merge — Events spaced apart; slower American | WORKLOG.md:1560 2026-11-29 06:52 (UTC+3) — SefaSelim (Claude Code) — branch v0.24-tutorial-torpedo-helm — Word gap, DÜMEN, han | WORKLOG.md:1995 2026-11-29 11:17 (UTC+3) — Turan (Claude Code) — branch v0.29-menu-music — Morse lesson "!" and light on the f
- last commit: 2026-11-29

### DangerMarkersHUD — `Assets/Scripts/UI/DangerMarkersHUD.cs` (294 l, ~3856 tok, rank 1.4)
Small "!" markers on the local player's screen over the part that needs the crew right now (MAIN_GDD › Arayüz › Tehlike işaretleri, user 2026-11-29): the torpedo controls during a torpedo attack (yellow while the American torpedoe…
- types: DangerMarkersHUD (MonoBehaviour), Want (struct), Marker · ns UnderPressure.UI
- uses: ContactKind, GameSettings, OxygenStation, PowerFuseStation, RadioModuleState, RadioSonarStation, Screen, Spot, Step, TorpedoContactNet, TorpedoStation, TutorialConfig +2
- used by: CrosshairHUD
- docs: SYSTEM_MAP.md:605 2026-11-29 — Recorded cabin sound (PS1 pack) | CURRENT_STATE.md:692 2026-12-08: SubmarineV2 Phase A second pass (test scene only, branch v0.34-mby_openToWork)
- worklog: WORKLOG.md:1861 2026-11-29 09:38 (UTC+3) — SefaSelim (Claude Code) — branch v0.28-merge — Danger marker more transparent | WORKLOG.md:1995 2026-11-29 11:17 (UTC+3) — Turan (Claude Code) — branch v0.29-menu-music — Morse lesson "!" and light on the f | WORKLOG.md:2723 2026-12-08 19:16 (UTC+3) — Turan (Claude Code) — branch v0.35-turan_dortOyuncuLobi — merge origin/v0.34-mby_op
- last commit: 2026-11-29

### VoiceChatConfig — `Assets/Scripts/Voice/VoiceChatConfig.cs` (90 l, ~1111 tok, rank 1.0)
Tuning for the proximity voice chat (MAIN_GDD › Ses iletişimi — yakın ses). Lives at Resources/Audio/UP_VoiceChat.asset; when the asset is missing the defaults below are used.
- types: VoiceChatConfig (ScriptableObject) · ns UnderPressure.Voice
- uses: Voice
- used by: VoiceChatRuntime, VoiceInput, VoicePlayback, VoiceRelay
- docs: SYSTEM_MAP.md:741 2026-12-08 — Proximity voice chat
- worklog: WORKLOG.md:2723 2026-12-08 19:16 (UTC+3) — Turan (Claude Code) — branch v0.35-turan_dortOyuncuLobi — merge origin/v0.34-mby_op
- last commit: 2026-12-08

### VoiceChatRuntime — `Assets/Scripts/Voice/VoiceChatRuntime.cs` (307 l, ~3203 tok, rank 0.7)
Voice chat for as long as this computer is connected to a room (MAIN_GDD › Ses iletişimi — yakın ses): made by the network manager when the client starts, gone when it stops.
- types: VoiceChatRuntime (MonoBehaviour) · ns UnderPressure.Voice
- uses: Key, Line, LobbyMember, UPNetworkManager, Voice, VoiceChatConfig, VoiceChatSettings, VoiceCodec, VoiceCodecId, VoiceDownMessage, VoiceInput, VoicePlayback +2
- used by: LobbyPanel, UPNetworkManager
- docs: SYSTEM_MAP.md:741 2026-12-08 — Proximity voice chat
- worklog: WORKLOG.md:2723 2026-12-08 19:16 (UTC+3) — Turan (Claude Code) — branch v0.35-turan_dortOyuncuLobi — merge origin/v0.34-mby_op
- last commit: 2026-12-08

### VoiceChatSettings — `Assets/Scripts/Voice/VoiceChatSettings.cs` (84 l, ~945 tok, rank 1.7)
How the microphone opens (MAIN_GDD › Ses iletişimi — yakın ses).
- types: MicMode (enum), VoiceChatSettings · ns UnderPressure.Voice
- uses: Mode, Voice
- used by: GameSettings, LobbyPanel, MicTestMeter, SettingsRows, VoiceChatRuntime, VoiceInput, VoicePlayback
- docs: SYSTEM_MAP.md:741 2026-12-08 — Proximity voice chat
- worklog: WORKLOG.md:2723 2026-12-08 19:16 (UTC+3) — Turan (Claude Code) — branch v0.35-turan_dortOyuncuLobi — merge origin/v0.34-mby_op
- last commit: 2026-12-08

### VoiceCodec — `Assets/Scripts/Voice/VoiceCodec.cs` (158 l, ~1770 tok, rank 1.3)
Which codec a voice chunk was made with.
- types: VoiceCodecId (enum, byte), VoiceCodec · ns UnderPressure.Voice
- uses: Voice
- used by: VoiceChatRuntime, VoiceInput, VoicePlayback, VoiceRelay
- docs: SYSTEM_MAP.md:741 2026-12-08 — Proximity voice chat
- worklog: WORKLOG.md:2723 2026-12-08 19:16 (UTC+3) — Turan (Claude Code) — branch v0.35-turan_dortOyuncuLobi — merge origin/v0.34-mby_op
- last commit: 2026-12-08

### VoiceInput — `Assets/Scripts/Voice/VoiceInput.cs` (388 l, ~4049 tok, rank 0.9)
The player's microphone (MAIN_GDD › Ses iletişimi — yakın ses). One per launch. Steam running: Steam voice (Steam picks the microphone, Opus inside).
- types: VoiceInput (MonoBehaviour) · ns UnderPressure.Voice
- uses: MicMode, Mode, SteamBootstrap, Voice, VoiceChatConfig, VoiceChatSettings, VoiceCodec, VoiceCodecId
- used by: LobbyPanel, MicTestMeter, SettingsRows, VoiceChatRuntime
- docs: SYSTEM_MAP.md:741 2026-12-08 — Proximity voice chat | CURRENT_STATE.md:704 2026-12-08: proximity voice chat (branch v0.36-turan_yakinSesliSohbet)
- worklog: WORKLOG.md:2723 2026-12-08 19:16 (UTC+3) — Turan (Claude Code) — branch v0.35-turan_dortOyuncuLobi — merge origin/v0.34-mby_op
- last commit: 2026-12-08

### VoiceMessages — `Assets/Scripts/Voice/VoiceMessages.cs` (37 l, ~369 tok, rank 1.1)
A speaker's voice, client → server, on Unreliable about every 40 ms while they talk. data is a run of chunks (WriteChunk). The server never trusts who the speaker is: it takes that from the connection.
- types: VoiceUpMessage (struct, NetworkMessage), VoiceDownMessage (struct, NetworkMessage) · ns UnderPressure.Voice
- uses: Voice
- used by: VoiceChatRuntime, VoiceRelay
- docs: SYSTEM_MAP.md:741 2026-12-08 — Proximity voice chat
- worklog: WORKLOG.md:2723 2026-12-08 19:16 (UTC+3) — Turan (Claude Code) — branch v0.35-turan_dortOyuncuLobi — merge origin/v0.34-mby_op
- last commit: 2026-12-08

### VoicePlayback — `Assets/Scripts/Voice/VoicePlayback.cs` (425 l, ~4341 tok, rank 0.7)
Another player's voice, heard from their mouth (MAIN_GDD › Ses iletişimi — yakın ses): it fades with distance (custom rolloff, 🧪 full to 1.5 m, silent at 18 m) and echoes like a steel compartment (reverb).
- types: VoicePlayback (MonoBehaviour) · ns UnderPressure.Voice
- authority: local
- uses: AudioLevels, PlayerMotor, SteamBootstrap, Voice, VoiceChatConfig, VoiceChatSettings, VoiceCodec, VoiceCodecId
- used by: VoiceChatRuntime
- docs: SYSTEM_MAP.md:741 2026-12-08 — Proximity voice chat
- worklog: WORKLOG.md:2723 2026-12-08 19:16 (UTC+3) — Turan (Claude Code) — branch v0.35-turan_dortOyuncuLobi — merge origin/v0.34-mby_op
- last commit: 2026-12-08

### VoiceRelay — `Assets/Scripts/Voice/VoiceRelay.cs` (152 l, ~1603 tok, rank 0.8)
Carries proximity voice over Mirror (MAIN_GDD › Ses iletişimi — yakın ses). The server checks each packet (a spawned player, a known codec, size, a bytes-per-second cap) and passes it to every other ready player;
- types: VoiceRelay, Bucket · ns UnderPressure.Voice
- uses: Voice, VoiceChatConfig, VoiceCodecId, VoiceDownMessage, VoiceUpMessage
- used by: UPNetworkManager, VoiceChatRuntime
- docs: SYSTEM_MAP.md:741 2026-12-08 — Proximity voice chat
- worklog: WORKLOG.md:2723 2026-12-08 19:16 (UTC+3) — Turan (Claude Code) — branch v0.35-turan_dortOyuncuLobi — merge origin/v0.34-mby_op
- last commit: 2026-12-08

### RopeSim — `Assets/Scripts/Wire/Logic/RopeSim.cs` (505 l, ~6220 tok, rank 0.9)
One cable: a chain of joints kept Spacing apart.
- types: Rope, RopeBox (struct), RopeSim · ns UnderPressure.Wire.Logic
- uses: Step
- used by: RopeSimTests, WireCabinetPresenter
- docs: SYSTEM_MAP.md:253 2026-11-28 — Helm wire fault (working cable puzzle)
- worklog: WORKLOG.md:663 2026-11-28 12:11 (UTC+3) — Turan (Claude Code) — branch v0.10-helm-wires — Helm wire puzzle mechanic
- last commit: 2026-11-28

### WirePuzzle — `Assets/Scripts/Wire/Logic/WirePuzzle.cs` (201 l, ~2050 tok, rank 1.1)
Nothing happened: no fault, waiting for a reset, cable already plugged, socket taken, or bad value.
- types: InsertResult (enum, byte), WirePuzzle · ns UnderPressure.Wire.Logic
- uses: WireCable, WireLed, WireSocket, WireSolution
- used by: WireCabinetStation, WirePuzzleTests
- docs: SYSTEM_MAP.md:253 2026-11-28 — Helm wire fault (working cable puzzle)
- worklog: WORKLOG.md:663 2026-11-28 12:11 (UTC+3) — Turan (Claude Code) — branch v0.10-helm-wires — Helm wire puzzle mechanic
- last commit: 2026-11-28

### WireSolution — `Assets/Scripts/Wire/Logic/WireSolution.cs` (126 l, ~1158 tok, rank 22.0)
The four cables hanging in the helm wire cabinet.
- types: WireCable (enum, byte), WireSocket (enum, byte), WireLed (enum, byte), WireSolution · ns UnderPressure.Wire.Logic
- used by: TutorialDirector, WireCabinetPresenter, WireCabinetStation, WirePlugControl, WirePuzzle, WirePuzzleTests, WireSolutionTests
- docs: SYSTEM_MAP.md:253 2026-11-28 — Helm wire fault (working cable puzzle)
- worklog: WORKLOG.md:663 2026-11-28 12:11 (UTC+3) — Turan (Claude Code) — branch v0.10-helm-wires — Helm wire puzzle mechanic
- last commit: 2026-11-28

### WireCabinetConfig — `Assets/Scripts/Wire/WireCabinetConfig.cs` (70 l, ~948 tok, rank 6.3)
Every tunable value of the helm wire fault and the wire cabinet (MAIN_GDD › Dümen elektriği). Asset: Assets/Settings/Gameplay/WireCabinetConfig.asset.
- types: WireCabinetConfig (ScriptableObject) · ns UnderPressure.Wire
- used by: WireCabinetPresenter, WireCabinetStation · tools/tests: 1
- docs: SYSTEM_MAP.md:253 2026-11-28 — Helm wire fault (working cable puzzle)
- worklog: WORKLOG.md:663 2026-11-28 12:11 (UTC+3) — Turan (Claude Code) — branch v0.10-helm-wires — Helm wire puzzle mechanic | WORKLOG.md:777 2026-11-28 13:12 (UTC+3) — Turan (Claude Code) — branch v0.10-helm-wires — Brighter helm status lamp
- last commit: 2026-11-28

### WireCabinetPresenter — `Assets/Scripts/Wire/WireCabinetPresenter.cs` (762 l, ~7977 tok, rank 0.9)
Everything the players see and hear of the helm wire cabinet (MAIN_GDD › Dümen elektriği): the status lamp behind the wheel (green = steering powered, red = fault, dark without ship power), the lit state LED, the badge of a wrong…
- types: WireCabinetPresenter (MonoBehaviour), Cable · ns UnderPressure.Wire
- uses: AimTriggerBox, Cue, PowerAudio, Rope, RopeBox, RopeSim, StationInteractor, Step, ViewKick, WireCabinetConfig, WireCabinetStation, WireEventKind +4
- used by: TutorialPresenter, WirePlugControl · tools/tests: 1
- placed: SampleScene x1 (WireCabinetStation)
- docs: SYSTEM_MAP.md:188 2026-11-28 — Helm wire puzzle hookup (for the programmer) | SYSTEM_MAP.md:253 2026-11-28 — Helm wire fault (working cable puzzle) | CURRENT_STATE.md:346 2026-11-28: Orange hand icon; tutorial darkens the cabinet lamp and helm LED
- worklog: WORKLOG.md:663 2026-11-28 12:11 (UTC+3) — Turan (Claude Code) — branch v0.10-helm-wires — Helm wire puzzle mechanic | WORKLOG.md:777 2026-11-28 13:12 (UTC+3) — Turan (Claude Code) — branch v0.10-helm-wires — Brighter helm status lamp | WORKLOG.md:952 2026-11-28 18:36 (UTC+3) — SefaSelim (Claude Code) — branch v0.15-tutorial — Orange hand icon; cabinet lamp an
- last commit: 2026-11-28

### WireCabinetStation — `Assets/Scripts/Wire/WireCabinetStation.cs` (424 l, ~4780 tok, rank 1.6)
The helm wire fault (MAIN_GDD › Dümen elektriği): about two minutes into the game, and about six minutes after every repair, the steering power fails: the status lamp behind the wheel turns red and one of the cabinet's four LEDs l…
- types: WireEventKind (enum, byte), WireCabinetStation (NetworkBehaviour) · ns UnderPressure.Wire
- authority: server
- net: Cmd CmdGrab, CmdHold, CmdRelease · Rpc RpcEvent · SyncVar faultActive, led, pendingReset, plugMask, puzzleId, wrongSocket · Sync* heldPositions, holders · [Server]x5
- uses: InsertResult, MandatoryEventDirector, OutageSchedule, PowerFuseStation, WireCabinetConfig, WireCable, WireLed, WirePuzzle, WireSocket, WireSolution
- used by: CaptureHandbook, DangerMarkersHUD, DetectionAlert, MandatoryEventDevKeys, SubmarineDrive, TutorialDirector, WireCabinetPresenter, WirePlugControl · tools/tests: 1
- placed: SampleScene x1 (WireCabinetStation)
- docs: SYSTEM_MAP.md:253 2026-11-28 — Helm wire fault (working cable puzzle) | SYSTEM_MAP.md:381 2026-11-28 — Tutorial | CURRENT_STATE.md:242 2026-11-28 — Helm wire fault works | CURRENT_STATE.md:320 2026-11-28 — Start-of-game tutorial (branch v0.15-tutorial)
- worklog: WORKLOG.md:911 2026-11-28 13:30 (UTC+3) — SefaSelim (Claude Code) — branch v0.15-tutorial — Start-of-game tutorial | WORKLOG.md:1347 2026-11-29 00:04 (UTC+3) — Mahmut Berk Yaman (Claude Code) — branch v0.19-ocean-map — Surfacing, detection hei | WORKLOG.md:1383 2026-11-29 02:21 (UTC+3) — SefaSelim (Claude Code) — branch v0.21-merge — Events spaced apart; slower American
- last commit: 2026-11-29

### WirePlugControl — `Assets/Scripts/Wire/WirePlugControl.cs` (65 l, ~567 tok, rank 0.7)
One plug of the helm wire cabinet: aimed at with the crosshair, held with the left button and dragged to a badge socket (MAIN_GDD › Dümen elektriği). Its trigger box sits on the plug pivot, so it moves with the plug.
- types: WirePlugControl (MonoBehaviour) · ns UnderPressure.Wire
- uses: IAimDragTarget, WireCabinetPresenter, WireCabinetStation, WireCable, WireSolution
- used by: WireCabinetPresenter
- docs: SYSTEM_MAP.md:253 2026-11-28 — Helm wire fault (working cable puzzle)
- worklog: WORKLOG.md:663 2026-11-28 12:11 (UTC+3) — Turan (Claude Code) — branch v0.10-helm-wires — Helm wire puzzle mechanic
- last commit: 2026-11-28

### ExtinguisherChargeTests — `Assets/Tests/EditMode/Fire/ExtinguisherChargeTests.cs` (78 l, ~751 tok, rank 0.6)
(no summary comment; read the file header)
- types: ExtinguisherChargeTests · ns UnderPressure.Fire.Tests
- uses: ExtinguisherCharge, ExtinguisherPlace
- last commit: 2026-12-13

### HandbookTests — `Assets/Tests/EditMode/Handbook/HandbookTests.cs` (70 l, ~691 tok, rank 0.6)
(no summary comment; read the file header)
- types: HandbookTests · ns UnderPressure.Handbook.Tests
- uses: Flipbook, HandbookSpreads, PageCurl
- worklog: WORKLOG.md:1435 2026-11-29 03:13 (UTC+3) — Mahmut Berk Yaman (Claude Code) — branch v0.21-merge — Handbook opens, pages fold o
- last commit: 2026-11-29

### HydrophoneRingsTests — `Assets/Tests/EditMode/Hydrophone/HydrophoneRingsTests.cs` (43 l, ~364 tok, rank 0.6)
(no summary comment; read the file header)
- types: HydrophoneRingsTests · ns UnderPressure.Hydrophone.Tests
- uses: HydrophoneRings, Step
- last commit: 2026-12-15

### MechanicalLogicTests — `Assets/Tests/EditMode/Interaction/MechanicalLogicTests.cs` (97 l, ~892 tok, rank 0.6)
(no summary comment; read the file header)
- types: MechanicalLogicTests · ns UnderPressure.Interaction.Tests
- uses: Detent, DoorMask, EndStop, LampGlow, Step
- docs: SYSTEM_MAP.md:806 2026-12-15 — Crew lockers (Yatakhane)
- worklog: WORKLOG.md:2723 2026-12-08 19:16 (UTC+3) — Turan (Claude Code) — branch v0.35-turan_dortOyuncuLobi — merge origin/v0.34-mby_op
- last commit: 2026-12-15

### IntroTimelineTests — `Assets/Tests/EditMode/Intro/IntroTimelineTests.cs` (86 l, ~594 tok, rank 0.6)
(no summary comment; read the file header)
- types: IntroTimelineTests · ns UnderPressure.Intro.Tests
- uses: IntroTimeline, Shot
- last commit: 2026-11-28

### OperationCatalogTests — `Assets/Tests/EditMode/Menu/OperationCatalogTests.cs` (51 l, ~440 tok, rank 0.6)
(no summary comment; read the file header)
- types: OperationCatalogTests · ns UnderPressure.Menu.Tests
- uses: OperationCatalog
- worklog: WORKLOG.md:2045 2026-11-29 11:40 (UTC+3) — SefaSelim (Claude Code) — branch v0.30-window-culling — Window culling: top-down pi
- last commit: 2026-12-08

### SettingsMathTests — `Assets/Tests/EditMode/Menu/SettingsMathTests.cs` (83 l, ~908 tok, rank 0.6)
(no summary comment; read the file header)
- types: SettingsMathTests · ns UnderPressure.Menu.Tests
- uses: Mode, SettingsMath, Step
- worklog: WORKLOG.md:1576 2026-11-29 08:23 (UTC+3) — SefaSelim (Claude Code) — branch v0.25-main-menu — Main menu, settings, credits; ex
- last commit: 2026-11-29

### MorseCodeTests — `Assets/Tests/EditMode/MorseCodeTests.cs` (180 l, ~1584 tok, rank 0.6)
MorseCode / MorseTimeline. MAIN_GDD › Radyo ve sonar.
- types: MorseCodeTests · ns UnderPressure.Radio.Tests
- uses: MorseCode, MorseMark, MorseTimeline, MorseTiming
- worklog: WORKLOG.md:445 2026-11-28 04:32 (UTC+3) — Turan (Claude Code, gameplay-programmer subagent) — branch v0.5-merge — EditMode te
- last commit: 2026-11-28

### OxygenPressureTests — `Assets/Tests/EditMode/Oxygen/OxygenPressureTests.cs` (565 l, ~5032 tok, rank 0.6)
Oxygen pressure station rules. MAIN_GDD › Oksijen basınç istasyonu.
- types: OxygenPressureTests · ns UnderPressure.Oxygen.Tests
- uses: OxygenPressure, OxygenRules, OxygenStep, Step
- last commit: 2026-11-28

### PeriscopeSeatTests — `Assets/Tests/EditMode/Periscope/PeriscopeSeatTests.cs` (141 l, ~1161 tok, rank 0.6)
MAIN_GDD › Periskop: one user at a time ("dolu" for the other), 360° turn, only the user turns it.
- types: PeriscopeSeatTests · ns UnderPressure.Periscope.Tests
- uses: PeriscopeSeat, PeriscopeUseResult
- last commit: 2026-11-28

### FuseCodeTests — `Assets/Tests/EditMode/Power/FuseCodeTests.cs` (97 l, ~785 tok, rank 0.6)
Fuse labels Z1..F5. MAIN_GDD › Elektrik kesintisi.
- types: FuseCodeTests · ns UnderPressure.Power.Tests
- uses: FuseCode, FuseLetter
- last commit: 2026-11-28

### FusePuzzleTests — `Assets/Tests/EditMode/Power/FusePuzzleTests.cs` (233 l, ~1981 tok, rank 0.6)
Fuse-box power outage rules. MAIN_GDD › Elektrik kesintisi.
- types: FusePuzzleTests · ns UnderPressure.Power.Tests
- uses: FlipResult, FuseCode, FusePuzzle
- last commit: 2026-11-28

### MandatoryEventGateTests — `Assets/Tests/EditMode/Power/MandatoryEventGateTests.cs` (165 l, ~1468 tok, rank 0.6)
Mandatory event spacing rule. MAIN_GDD › Zorunlu eventler.
- types: MandatoryEventGateTests · ns UnderPressure.Power.Tests
- uses: MandatoryEventGate
- worklog: WORKLOG.md:1383 2026-11-29 02:21 (UTC+3) — SefaSelim (Claude Code) — branch v0.21-merge — Events spaced apart; slower American
- last commit: 2026-11-29

### OutageScheduleTests — `Assets/Tests/EditMode/Power/OutageScheduleTests.cs` (87 l, ~706 tok, rank 0.6)
When the next power outage is due. MAIN_GDD › Elektrik kesintisi.
- types: OutageScheduleTests · ns UnderPressure.Power.Tests
- uses: OutageSchedule
- last commit: 2026-11-28

### RadioModuleTests — `Assets/Tests/EditMode/RadioModuleTests.cs` (432 l, ~3617 tok, rank 0.6)
RadioModule state machine. MAIN_GDD › Radyo ve sonar.
- types: RadioModuleTests · ns UnderPressure.Radio.Tests
- uses: RadioDirection, RadioModule, RadioModuleSettings, RadioModuleState, RadioRanges, RadioTarget, SubmitResult, Typed
- worklog: WORKLOG.md:445 2026-11-28 04:32 (UTC+3) — Turan (Claude Code, gameplay-programmer subagent) — branch v0.5-merge — EditMode te | WORKLOG.md:539 2026-11-28 07:10 (UTC+3) — Turan (Claude Code) — branch v0.7-radio-morse — Power-cut event, working fuse panel
- last commit: 2026-11-28

### RadioTargetTests — `Assets/Tests/EditMode/RadioTargetTests.cs` (106 l, ~1033 tok, rank 0.6)
RadioTarget / RadioRanges. MAIN_GDD › Radyo ve sonar.
- types: RadioTargetTests · ns UnderPressure.Radio.Tests
- uses: RadioDirection, RadioRanges, RadioTarget
- worklog: WORKLOG.md:445 2026-11-28 04:32 (UTC+3) — Turan (Claude Code, gameplay-programmer subagent) — branch v0.5-merge — EditMode te
- last commit: 2026-11-28

### TorpedoBattleTests — `Assets/Tests/EditMode/Torpedo/TorpedoBattleTests.cs` (369 l, ~3635 tok, rank 0.6)
(no summary comment; read the file header)
- types: TorpedoBattleTests · ns UnderPressure.Torpedo.Tests
- uses: BattleEvent, BattleEventKind, Contact, ContactKind, TorpedoBattle, TorpedoMath, TorpedoSettings, Vec2
- worklog: WORKLOG.md:1540 2026-11-29 05:28 (UTC+3) — SefaSelim (Claude Code) — branch v0.24-tutorial-torpedo-helm — Tutorial: torpedo, h | WORKLOG.md:1560 2026-11-29 06:52 (UTC+3) — SefaSelim (Claude Code) — branch v0.24-tutorial-torpedo-helm — Word gap, DÜMEN, han
- last commit: 2026-11-29

### RopeSimTests — `Assets/Tests/EditMode/Wire/RopeSimTests.cs` (411 l, ~4703 tok, rank 0.6)
A rope laid along straight runs (direction, segment count), last run cut or padded to 28 segments. The cabinet is 0.73 m wide and the cable 0.96 m long, so cabinet ropes need a bend.
- types: RopeSimTests · ns UnderPressure.Wire.Tests
- uses: Contact, Line, Rope, RopeBox, RopeSim, Step
- worklog: WORKLOG.md:663 2026-11-28 12:11 (UTC+3) — Turan (Claude Code) — branch v0.10-helm-wires — Helm wire puzzle mechanic
- last commit: 2026-11-28

### WirePuzzleTests — `Assets/Tests/EditMode/Wire/WirePuzzleTests.cs` (450 l, ~4259 tok, rank 0.6)
Helm wire cabinet fault rules. MAIN_GDD › Dümen kablo dolabı.
- types: WirePuzzleTests · ns UnderPressure.Wire.Tests
- uses: InsertResult, WireCable, WireLed, WirePuzzle, WireSocket, WireSolution
- worklog: WORKLOG.md:663 2026-11-28 12:11 (UTC+3) — Turan (Claude Code) — branch v0.10-helm-wires — Helm wire puzzle mechanic
- last commit: 2026-11-28

### WireSolutionTests — `Assets/Tests/EditMode/Wire/WireSolutionTests.cs` (109 l, ~1199 tok, rank 0.6)
Helm wire cabinet solution card. MAIN_GDD › Dümen kablo dolabı.
- types: WireSolutionTests · ns UnderPressure.Wire.Tests
- uses: WireCable, WireLed, WireSocket, WireSolution
- worklog: WORKLOG.md:663 2026-11-28 12:11 (UTC+3) — Turan (Claude Code) — branch v0.10-helm-wires — Helm wire puzzle mechanic
- last commit: 2026-11-28

### WordRotationTests — `Assets/Tests/EditMode/WordRotationTests.cs` (79 l, ~686 tok, rank 0.6)
WordRotation. MAIN_GDD › Radyo ve sonar: first word SOLARK, then never the same twice in a row.
- types: WordRotationTests · ns UnderPressure.Radio.Tests
- uses: WordRotation
- worklog: WORKLOG.md:445 2026-11-28 04:32 (UTC+3) — Turan (Claude Code, gameplay-programmer subagent) — branch v0.5-merge — EditMode te
- last commit: 2026-11-28

### Readme — `Assets/TutorialInfo/Readme.cs` (21 l, ~108 tok, rank 7.4)
(no summary comment; read the file header)
- types: Readme (ScriptableObject), Section
- used by: - · tools/tests: 1
- last commit: 2026-11-27
