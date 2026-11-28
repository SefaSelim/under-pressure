# Not matched by any system pattern (`unassigned`)

Index of commit `0b3d2908ef` (2026-11-28).

Add a pattern for these in systems.json.

20 scripts, 1 networked, 2925 lines.

### CrewVerify — `Assets/Characters/Submariner/Source~/codex_up_crew_1128/CrewVerify.cs` (196 l, ~3552 tok, rank 4.3)
(no summary comment; read the file header)
- types: CrewVerify
- uses: PlayerAvatar, PlayerLookIK, PlayerMotor, UnderPressureSetup
- docs: SYSTEM_MAP.md:58 2026-11-28 — Submariner character source
- worklog: WORKLOG.md:301 2026-11-28 04:45 (UTC+3) — SefaSelim (Claude Code) — branch v0.6-submariner-character — Codex's unfinished Sub
- last commit: 2026-11-28

### CanyonMapData — `Assets/Environment/Scripts/CanyonMapData.cs` (180 l, ~1963 tok, rank 96.1)
The canyon network as data (MAIN_GDD: Kanyon ağı): passages (centre lines with a half width), clearings, junctions, dead-end bulbs and the station.
- types: CanyonMapData (ScriptableObject), NodeKind (enum), Node, Edge · ns UnderPressure.Sea
- used by: CanyonLane, CanyonMinimap, SubmarineDrive · tools/tests: 1
- docs: SYSTEM_MAP.md:133 2026-11-28 — Canyon maze and minimap | CURRENT_STATE.md:150 2026-11-28 — Canyon maze, station, hidden minimap; scraping and side-hit fixes | CURRENT_STATE.md:159 2026-11-28 — Fix: lane wall at the start/maze joint
- worklog: WORKLOG.md:418 2026-11-28 10:11 (UTC+3) — SefaSelim (Claude Code) — branch v0.8-helm-drive — Canyon maze with station and hid | WORKLOG.md:429 2026-11-28 10:17 (UTC+3) — SefaSelim (Claude Code) — branch v0.8-helm-drive — Fix: submarine stopped where the
- last commit: 2026-11-28

### FishCruisers — `Assets/Environment/Scripts/FishCruisers.cs` (79 l, ~979 tok, rank 5.3)
(no summary comment; read the file header)
- types: FishCruisers (MonoBehaviour) · ns UnderPressure.Sea
- uses: SeaLifeUtil
- used by: - · tools/tests: 2
- placed: prefabs Env_UnderwaterWorld; SampleScene via Env_UnderwaterWorld
- docs: SYSTEM_MAP.md:16 2026-11-28 — Underwater surroundings
- worklog: WORKLOG.md:117 2026-11-28 01:35 (UTC+3) — SefaSelim (Claude Code) — branch cabin-lighting — Living underwater surroundings (e | WORKLOG.md:331 2026-11-28 06:07 (UTC+3) — SefaSelim (Claude Code) — branch v0.8-helm-drive — Helm drive, no first-person limb
- last commit: 2026-11-28

### FishSchool — `Assets/Environment/Scripts/FishSchool.cs` (126 l, ~1404 tok, rank 5.3)
(no summary comment; read the file header)
- types: FishSchool (MonoBehaviour) · ns UnderPressure.Sea
- uses: SeaLifeUtil
- used by: - · tools/tests: 2
- placed: prefabs Env_UnderwaterWorld; SampleScene via Env_UnderwaterWorld
- docs: SYSTEM_MAP.md:16 2026-11-28 — Underwater surroundings | CURRENT_STATE.md:33 2026-11-28 — Living underwater surroundings (environment only)
- worklog: WORKLOG.md:117 2026-11-28 01:35 (UTC+3) — SefaSelim (Claude Code) — branch cabin-lighting — Living underwater surroundings (e | WORKLOG.md:331 2026-11-28 06:07 (UTC+3) — SefaSelim (Claude Code) — branch v0.8-helm-drive — Helm drive, no first-person limb
- last commit: 2026-11-28

### FollowTarget — `Assets/Environment/Scripts/FollowTarget.cs` (28 l, ~281 tok, rank 5.0)
(no summary comment; read the file header)
- types: FollowTarget (MonoBehaviour) · ns UnderPressure.Sea
- uses: SeaLifeUtil
- used by: - · tools/tests: 1
- placed: prefabs Env_SubExterior; SampleScene via Env_SubExterior
- docs: SYSTEM_MAP.md:16 2026-11-28 — Underwater surroundings | CURRENT_STATE.md:33 2026-11-28 — Living underwater surroundings (environment only)
- worklog: WORKLOG.md:117 2026-11-28 01:35 (UTC+3) — SefaSelim (Claude Code) — branch cabin-lighting — Living underwater surroundings (e
- last commit: 2026-11-28

### JellyfishField — `Assets/Environment/Scripts/JellyfishField.cs` (85 l, ~900 tok, rank 5.3)
(no summary comment; read the file header)
- types: JellyfishField (MonoBehaviour) · ns UnderPressure.Sea
- uses: SeaLifeUtil
- used by: - · tools/tests: 2
- placed: prefabs Env_UnderwaterWorld; SampleScene via Env_UnderwaterWorld
- docs: SYSTEM_MAP.md:16 2026-11-28 — Underwater surroundings
- worklog: WORKLOG.md:117 2026-11-28 01:35 (UTC+3) — SefaSelim (Claude Code) — branch cabin-lighting — Living underwater surroundings (e | WORKLOG.md:331 2026-11-28 06:07 (UTC+3) — SefaSelim (Claude Code) — branch v0.8-helm-drive — Helm drive, no first-person limb
- last commit: 2026-11-28

### SeaLifeUtil — `Assets/Environment/Scripts/SeaLifeUtil.cs` (73 l, ~830 tok, rank 171.4)
(no summary comment; read the file header)
- types: SeaLifeUtil · ns UnderPressure.Sea
- authority: presentation
- used by: FishCruisers, FishSchool, FollowTarget, HelmGauges, HelmLever, HelmWheel, JellyfishField, SubmarineDrive
- docs: SYSTEM_MAP.md:16 2026-11-28 — Underwater surroundings
- worklog: WORKLOG.md:117 2026-11-28 01:35 (UTC+3) — SefaSelim (Claude Code) — branch cabin-lighting — Living underwater surroundings (e | WORKLOG.md:331 2026-11-28 06:07 (UTC+3) — SefaSelim (Claude Code) — branch v0.8-helm-drive — Helm drive, no first-person limb
- last commit: 2026-11-28

### UnderwaterFog — `Assets/Environment/Scripts/UnderwaterFog.cs` (48 l, ~591 tok, rank 33.5)
Hands the underwater sky's colours to the environment shader (Lit_Env_Underwater) as globals, so distant rock, seabed and fish fade into exactly the water colour behind them (lighter above the horizon, darker below) instead of one…
- types: UnderwaterFog (MonoBehaviour) · ns UnderPressure.Sea
- used by: - · tools/tests: 1
- placed: prefabs Env_UnderwaterWorld; SampleScene via Env_UnderwaterWorld
- docs: SYSTEM_MAP.md:145 2026-11-28 — Underwater fog colours | CURRENT_STATE.md:163 2026-11-28 — Soft distant rocks, wider passages
- worklog: WORKLOG.md:436 2026-11-28 10:29 (UTC+3) — SefaSelim (Claude Code) — branch v0.8-helm-drive — Soft distant rocks, wider passag

### CanyonLane — `Assets/Scripts/Submarine/CanyonLane.cs` (54 l, ~556 tok, rank 5.2)
The space the submarine's centre may move in: the open water of the canyon network (MAIN_GDD: Kanyon ağı — ağın dışına çıkılamaz). The rock walls stop the hull where they stand;
- types: CanyonLane · ns UnderPressure.SubmarineSystems
- uses: CanyonMapData
- used by: SubmarineDrive
- docs: SYSTEM_MAP.md:124 2026-11-28 — Canyon lane and route | SYSTEM_MAP.md:133 2026-11-28 — Canyon maze and minimap | CURRENT_STATE.md:140 2026-11-28 — Canyon bounds, hull never inside rock, recoil | CURRENT_STATE.md:150 2026-11-28 — Canyon maze, station, hidden minimap; scraping and side-hit fixes
- worklog: WORKLOG.md:409 2026-11-28 08:31 (UTC+3) — SefaSelim (Claude Code) — branch v0.8-helm-drive — Canyon bounds, hull never inside | WORKLOG.md:418 2026-11-28 10:11 (UTC+3) — SefaSelim (Claude Code) — branch v0.8-helm-drive — Canyon maze with station and hid
- last commit: 2026-11-28

### CanyonMinimap — `Assets/Scripts/Submarine/CanyonMinimap.cs` (156 l, ~1752 tok, rank 4.3)
The minimap of the canyon network (MAIN_GDD: Kanyon ağı — minimap): a top-down picture of the passages, clearings and the station drawn from CanyonMapData, plus where the submarine is and where it points.
- types: CanyonMinimap (MonoBehaviour) · ns UnderPressure.SubmarineSystems
- uses: CanyonMapData, Edge, Node, SubmarineDrive
- placed: SampleScene x1 (SubmarineDrive)
- docs: SYSTEM_MAP.md:133 2026-11-28 — Canyon maze and minimap | CURRENT_STATE.md:150 2026-11-28 — Canyon maze, station, hidden minimap; scraping and side-hit fixes
- worklog: WORKLOG.md:418 2026-11-28 10:11 (UTC+3) — SefaSelim (Claude Code) — branch v0.8-helm-drive — Canyon maze with station and hid
- last commit: 2026-11-28

### HelmGauges — `Assets/Scripts/Submarine/HelmGauges.cs` (188 l, ~2246 tok, rank 4.3)
The helm console's dials come alive (MAIN_GDD: Sürüş): each needle follows the value it shows (KURS = heading, METR = depth, RUL = wheel angle, the far-left dial = speed) with a slight, constant tremble, and lags and settles like…
- types: HelmGauges (MonoBehaviour), Source (enum), Gauge · ns UnderPressure.SubmarineSystems
- uses: SeaLifeUtil, SubmarineDrive
- placed: SampleScene x1 (SubmarineDrive)
- docs: SYSTEM_MAP.md:7 2026-11-27 — Submarine art assembly | SYSTEM_MAP.md:62 2026-11-28 — View arms and sprint | SYSTEM_MAP.md:102 2026-11-28 — Helm levers, gauges, sway | CURRENT_STATE.md:7 2026-11-27 — Modular submarine | CURRENT_STATE.md:133 2026-11-28 — Nose travel, hull collision, impact sound and shake
- worklog: WORKLOG.md:377 2026-11-28 06:40 (UTC+3) — SefaSelim (Claude Code) — branch v0.8-helm-drive — Hand icon without outline, cross | WORKLOG.md:390 2026-11-28 07:04 (UTC+3) — SefaSelim (Claude Code) — branch v0.8-helm-drive — Sway and banking, speed and nose | WORKLOG.md:399 2026-11-28 07:53 (UTC+3) — SefaSelim (Claude Code) — branch v0.8-helm-drive — Nose travel, hull collision, imp
- last commit: 2026-11-28

### HelmLever — `Assets/Scripts/Submarine/HelmLever.cs` (156 l, ~1624 tok, rank 5.0)
A helm lever on the console right of the wheel (MAIN_GDD: Sürüş): SKOR is the notched speed lever (Stop / Slow / Half / Full), DIFF the nose lever (forward = nose down, back = nose up).
- types: HelmLever (MonoBehaviour) · ns UnderPressure.SubmarineSystems
- uses: HelmControlId, IHelmControl, SeaLifeUtil, SubmarineDrive, SubmarineDriveSettings
- used by: SubmarineDrive
- placed: SampleScene x2
- docs: SYSTEM_MAP.md:102 2026-11-28 — Helm levers, gauges, sway | CURRENT_STATE.md:124 2026-11-28 — Sway, banking, speed and nose levers, live helm gauges
- worklog: WORKLOG.md:390 2026-11-28 07:04 (UTC+3) — SefaSelim (Claude Code) — branch v0.8-helm-drive — Sway and banking, speed and nose
- last commit: 2026-11-28

### HelmWheel — `Assets/Scripts/Submarine/HelmWheel.cs` (167 l, ~1879 tok, rank 5.1)
Turns the helm wheel model by VisualWheel and answers where a view ray meets the wheel (MAIN_GDD: Sürüş — the wheel is grabbed anywhere with the left mouse button and dragged; no seat, no hands are drawn).
- types: HelmWheel (MonoBehaviour), Part (struct) · ns UnderPressure.SubmarineSystems
- uses: HelmControlId, IHelmControl, SeaLifeUtil, SubmarineDrive, SubmarineDriveSettings
- used by: SubmarineDrive · tools/tests: 1
- placed: SampleScene x1 (SubmarineDrive)
- docs: SYSTEM_MAP.md:41 2026-11-28 — Radio and sonar station parts (for gameplay scripts) | SYSTEM_MAP.md:72 2026-11-28 — Helm drive and crosshair | SYSTEM_MAP.md:87 2026-11-28 — Helm wheel drag | CURRENT_STATE.md:86 2026-11-28 — Helm drive, no first-person limbs, marker crosshair, 1.3 km canyon | CURRENT_STATE.md:124 2026-11-28 — Sway, banking, speed and nose levers, live helm gauges
- worklog: WORKLOG.md:331 2026-11-28 06:07 (UTC+3) — SefaSelim (Claude Code) — branch v0.8-helm-drive — Helm drive, no first-person limb | WORKLOG.md:342 2026-11-28 06:15 (UTC+3) — SefaSelim (Claude Code) — branch v0.8-helm-drive — Helm wheel: left-click drag, no  | WORKLOG.md:390 2026-11-28 07:04 (UTC+3) — SefaSelim (Claude Code) — branch v0.8-helm-drive — Sway and banking, speed and nose
- last commit: 2026-11-28

### HullImpactFeel — `Assets/Scripts/Submarine/HullImpactFeel.cs` (115 l, ~1285 tok, rank 33.4)
What every player in the cabin feels when the hull hits rock (MAIN_GDD: Sürüş — çarpma): a muffled thud through the hull and a short camera shake, both scaled by how hard the hit was.
- types: HullImpactFeel (MonoBehaviour) · ns UnderPressure.SubmarineSystems
- used by: SubmarineDrive
- placed: SampleScene x1 (SubmarineDrive)
- docs: SYSTEM_MAP.md:114 2026-11-28 — Hull collision and impact feel | SYSTEM_MAP.md:133 2026-11-28 — Canyon maze and minimap | CURRENT_STATE.md:133 2026-11-28 — Nose travel, hull collision, impact sound and shake | CURRENT_STATE.md:150 2026-11-28 — Canyon maze, station, hidden minimap; scraping and side-hit fixes
- worklog: WORKLOG.md:399 2026-11-28 07:53 (UTC+3) — SefaSelim (Claude Code) — branch v0.8-helm-drive — Nose travel, hull collision, imp | WORKLOG.md:418 2026-11-28 10:11 (UTC+3) — SefaSelim (Claude Code) — branch v0.8-helm-drive — Canyon maze with station and hid
- last commit: 2026-11-28

### IHelmControl — `Assets/Scripts/Submarine/IHelmControl.cs` (36 l, ~397 tok, rank 12.9)
The helm's grabbable controls (MAIN_GDD: Sürüş). The id is what travels in the drive's commands.
- types: HelmControlId (enum, byte), IHelmControl (interface) · ns UnderPressure.SubmarineSystems
- uses: SubmarineDriveSettings
- used by: HelmLever, HelmWheel, PlayerInteractor, SubmarineDrive
- docs: SYSTEM_MAP.md:102 2026-11-28 — Helm levers, gauges, sway | CURRENT_STATE.md:124 2026-11-28 — Sway, banking, speed and nose levers, live helm gauges
- worklog: WORKLOG.md:390 2026-11-28 07:04 (UTC+3) — SefaSelim (Claude Code) — branch v0.8-helm-drive — Sway and banking, speed and nose
- last commit: 2026-11-28

### SubmarineCollision — `Assets/Scripts/Submarine/SubmarineCollision.cs` (332 l, ~4054 tok, rank 38.1)
Keeps the submarine's hull out of the rocks and the sea floor, and inside the canyon (MAIN_GDD: Sürüş — kayalar denizaltıyı durdurur, kanyonun dışına çıkılamaz).
- types: SubmarineCollision, Result (struct) · ns UnderPressure.SubmarineSystems
- used by: SubmarineDrive
- docs: SYSTEM_MAP.md:114 2026-11-28 — Hull collision and impact feel | SYSTEM_MAP.md:124 2026-11-28 — Canyon lane and route | CURRENT_STATE.md:133 2026-11-28 — Nose travel, hull collision, impact sound and shake | CURRENT_STATE.md:140 2026-11-28 — Canyon bounds, hull never inside rock, recoil
- worklog: WORKLOG.md:399 2026-11-28 07:53 (UTC+3) — SefaSelim (Claude Code) — branch v0.8-helm-drive — Nose travel, hull collision, imp | WORKLOG.md:409 2026-11-28 08:31 (UTC+3) — SefaSelim (Claude Code) — branch v0.8-helm-drive — Canyon bounds, hull never inside
- last commit: 2026-11-28

### SubmarineDrive — `Assets/Scripts/Submarine/SubmarineDrive.cs` (616 l, ~7861 tok, rank 11.8)
The submarine's movement (MAIN_GDD: Sürüş): the notched speed lever sets the speed, the wheel turns the heading, the nose lever tilts the bow up or down so the submarine climbs or dives (between depth limits).
- types: SubmarineDrive (NetworkBehaviour) · ns UnderPressure.SubmarineSystems
- authority: presentation, server
- net: Cmd CmdGrab, CmdRelease, CmdSetControl · Rpc RpcHullImpact · SyncVar depth, heading, helmOwner, nose, noseOwner, noseTarget, position, scrape, speed, speedNotch, speedOwner, wheel
- uses: CanyonLane, CanyonMapData, HelmControlId, HelmLever, HelmWheel, HullImpactFeel, IHelmControl, Result, SeaLifeUtil, SubmarineCollision, SubmarineDriveSettings
- used by: CanyonMinimap, HelmGauges, HelmLever, HelmWheel, PlayerAvatar, PlayerInteractor
- placed: SampleScene x1 (SubmarineDrive)
- docs: SYSTEM_MAP.md:72 2026-11-28 — Helm drive and crosshair | SYSTEM_MAP.md:124 2026-11-28 — Canyon lane and route | SYSTEM_MAP.md:133 2026-11-28 — Canyon maze and minimap | CURRENT_STATE.md:86 2026-11-28 — Helm drive, no first-person limbs, marker crosshair, 1.3 km canyon | CURRENT_STATE.md:163 2026-11-28 — Soft distant rocks, wider passages
- worklog: WORKLOG.md:409 2026-11-28 08:31 (UTC+3) — SefaSelim (Claude Code) — branch v0.8-helm-drive — Canyon bounds, hull never inside | WORKLOG.md:418 2026-11-28 10:11 (UTC+3) — SefaSelim (Claude Code) — branch v0.8-helm-drive — Canyon maze with station and hid | WORKLOG.md:436 2026-11-28 10:29 (UTC+3) — SefaSelim (Claude Code) — branch v0.8-helm-drive — Soft distant rocks, wider passag
- last commit: 2026-11-28

### SubmarineDriveSettings — `Assets/Scripts/Submarine/SubmarineDriveSettings.cs` (141 l, ~1656 tok, rank 124.5)
Tuning for the submarine drive and the helm controls (MAIN_GDD: Sürüş — the wheel steers left/right, the notched speed lever sets the speed, the nose lever tilts the bow up/down to change depth;
- types: SubmarineDriveSettings (ScriptableObject) · ns UnderPressure.SubmarineSystems
- used by: HelmLever, HelmWheel, IHelmControl, PlayerInteractor, SubmarineDrive
- docs: SYSTEM_MAP.md:72 2026-11-28 — Helm drive and crosshair | CURRENT_STATE.md:86 2026-11-28 — Helm drive, no first-person limbs, marker crosshair, 1.3 km canyon
- worklog: WORKLOG.md:399 2026-11-28 07:53 (UTC+3) — SefaSelim (Claude Code) — branch v0.8-helm-drive — Nose travel, hull collision, imp | WORKLOG.md:409 2026-11-28 08:31 (UTC+3) — SefaSelim (Claude Code) — branch v0.8-helm-drive — Canyon bounds, hull never inside | WORKLOG.md:418 2026-11-28 10:11 (UTC+3) — SefaSelim (Claude Code) — branch v0.8-helm-drive — Canyon maze with station and hid
- last commit: 2026-11-28

### CrosshairHUD — `Assets/Scripts/UI/CrosshairHUD.cs` (128 l, ~1342 tok, rank 43.8)
Local player's screen overlay (MAIN_GDD: no first-person limbs; a large felt-tip-marker crosshair in the centre;
- types: CrosshairHUD (MonoBehaviour) · ns UnderPressure.UI
- used by: PlayerAvatar, PlayerInteractor
- docs: SYSTEM_MAP.md:72 2026-11-28 — Helm drive and crosshair | SYSTEM_MAP.md:87 2026-11-28 — Helm wheel drag | CURRENT_STATE.md:86 2026-11-28 — Helm drive, no first-person limbs, marker crosshair, 1.3 km canyon | CURRENT_STATE.md:114 2026-11-28 — Hand icon replaces the crosshair dot
- worklog: WORKLOG.md:351 2026-11-28 06:23 (UTC+3) — SefaSelim (Claude Code) — branch v0.8-helm-drive — Helm drag: crosshair stays centr | WORKLOG.md:357 2026-11-28 06:32 (UTC+3) — SefaSelim (Claude Code) — branch v0.8-helm-drive — Hand icon instead of the helm pr | WORKLOG.md:371 2026-11-28 06:38 (UTC+3) — SefaSelim (Claude Code) — branch v0.8-helm-drive — Hand icon replaces the crosshair
- last commit: 2026-11-28

### Readme — `Assets/TutorialInfo/Readme.cs` (21 l, ~108 tok, rank 52.9)
(no summary comment; read the file header)
- types: Readme (ScriptableObject), Section
- used by: - · tools/tests: 1
- last commit: 2026-11-27
