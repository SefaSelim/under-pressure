# Not matched by any system pattern (`unassigned`)

Index of commit `7e580b3ca6` (2026-11-28).

Add a pattern for these in systems.json.

14 scripts, 1 networked, 1818 lines.

### CrewVerify — `Assets/Characters/Submariner/Source~/codex_up_crew_1128/CrewVerify.cs` (196 l, ~3552 tok, rank 5.2)
(no summary comment; read the file header)
- types: CrewVerify
- uses: PlayerAvatar, PlayerLookIK, PlayerMotor, Sample, UnderPressureSetup
- docs: SYSTEM_MAP.md:58 2026-11-28 — Submariner character source
- worklog: WORKLOG.md:301 2026-11-28 04:45 (UTC+3) — SefaSelim (Claude Code) — branch v0.6-submariner-character — Codex's unfinished Sub
- last commit: 2026-11-28

### FishCruisers — `Assets/Environment/Scripts/FishCruisers.cs` (79 l, ~979 tok, rank 7.7)
(no summary comment; read the file header)
- types: FishCruisers (MonoBehaviour) · ns UnderPressure.Sea
- uses: SeaLifeUtil
- used by: - · tools/tests: 2
- placed: prefabs Env_UnderwaterWorld; SampleScene via Env_UnderwaterWorld
- docs: SYSTEM_MAP.md:16 2026-11-28 — Underwater surroundings
- worklog: WORKLOG.md:117 2026-11-28 01:35 (UTC+3) — SefaSelim (Claude Code) — branch cabin-lighting — Living underwater surroundings (e | WORKLOG.md:331 2026-11-28 06:07 (UTC+3) — SefaSelim (Claude Code) — branch v0.8-helm-drive — Helm drive, no first-person limb
- last commit: 2026-11-28

### FishSchool — `Assets/Environment/Scripts/FishSchool.cs` (126 l, ~1404 tok, rank 7.7)
(no summary comment; read the file header)
- types: FishSchool (MonoBehaviour) · ns UnderPressure.Sea
- uses: SeaLifeUtil
- used by: - · tools/tests: 2
- placed: prefabs Env_UnderwaterWorld; SampleScene via Env_UnderwaterWorld
- docs: SYSTEM_MAP.md:16 2026-11-28 — Underwater surroundings | CURRENT_STATE.md:33 2026-11-28 — Living underwater surroundings (environment only)
- worklog: WORKLOG.md:117 2026-11-28 01:35 (UTC+3) — SefaSelim (Claude Code) — branch cabin-lighting — Living underwater surroundings (e | WORKLOG.md:331 2026-11-28 06:07 (UTC+3) — SefaSelim (Claude Code) — branch v0.8-helm-drive — Helm drive, no first-person limb
- last commit: 2026-11-28

### FollowTarget — `Assets/Environment/Scripts/FollowTarget.cs` (28 l, ~281 tok, rank 6.3)
(no summary comment; read the file header)
- types: FollowTarget (MonoBehaviour) · ns UnderPressure.Sea
- uses: SeaLifeUtil
- used by: - · tools/tests: 1
- placed: prefabs Env_SubExterior; SampleScene via Env_SubExterior
- docs: SYSTEM_MAP.md:16 2026-11-28 — Underwater surroundings | CURRENT_STATE.md:33 2026-11-28 — Living underwater surroundings (environment only)
- worklog: WORKLOG.md:117 2026-11-28 01:35 (UTC+3) — SefaSelim (Claude Code) — branch cabin-lighting — Living underwater surroundings (e
- last commit: 2026-11-28

### JellyfishField — `Assets/Environment/Scripts/JellyfishField.cs` (85 l, ~900 tok, rank 7.7)
(no summary comment; read the file header)
- types: JellyfishField (MonoBehaviour) · ns UnderPressure.Sea
- uses: SeaLifeUtil
- used by: - · tools/tests: 2
- placed: prefabs Env_UnderwaterWorld; SampleScene via Env_UnderwaterWorld
- docs: SYSTEM_MAP.md:16 2026-11-28 — Underwater surroundings
- worklog: WORKLOG.md:117 2026-11-28 01:35 (UTC+3) — SefaSelim (Claude Code) — branch cabin-lighting — Living underwater surroundings (e | WORKLOG.md:331 2026-11-28 06:07 (UTC+3) — SefaSelim (Claude Code) — branch v0.8-helm-drive — Helm drive, no first-person limb
- last commit: 2026-11-28

### SeaLifeUtil — `Assets/Environment/Scripts/SeaLifeUtil.cs` (73 l, ~830 tok, rank 234.4)
(no summary comment; read the file header)
- types: SeaLifeUtil · ns UnderPressure.Sea
- authority: presentation
- used by: FishCruisers, FishSchool, FollowTarget, HelmGauges, HelmLever, HelmWheel, JellyfishField, SubmarineDrive
- docs: SYSTEM_MAP.md:16 2026-11-28 — Underwater surroundings
- worklog: WORKLOG.md:117 2026-11-28 01:35 (UTC+3) — SefaSelim (Claude Code) — branch cabin-lighting — Living underwater surroundings (e | WORKLOG.md:331 2026-11-28 06:07 (UTC+3) — SefaSelim (Claude Code) — branch v0.8-helm-drive — Helm drive, no first-person limb
- last commit: 2026-11-28

### HelmGauges — `Assets/Scripts/Submarine/HelmGauges.cs` (188 l, ~2246 tok, rank 5.2)
The helm console's dials come alive (MAIN_GDD: Sürüş): each needle follows the value it shows (KURS = heading, METR = depth, RUL = wheel angle, the far-left dial = speed) with a slight, constant tremble, and lags and settles like…
- types: HelmGauges (MonoBehaviour), Source (enum), Gauge · ns UnderPressure.SubmarineSystems
- uses: SeaLifeUtil, SubmarineDrive
- placed: SampleScene x1 (SubmarineDrive)
- docs: SYSTEM_MAP.md:7 2026-11-27 — Submarine art assembly | SYSTEM_MAP.md:62 2026-11-28 — View arms and sprint | SYSTEM_MAP.md:102 2026-11-28 — Helm levers, gauges, sway | CURRENT_STATE.md:7 2026-11-27 — Modular submarine | CURRENT_STATE.md:124 2026-11-28 — Sway, banking, speed and nose levers, live helm gauges
- worklog: WORKLOG.md:371 2026-11-28 06:38 (UTC+3) — SefaSelim (Claude Code) — branch v0.8-helm-drive — Hand icon replaces the crosshair | WORKLOG.md:377 2026-11-28 06:40 (UTC+3) — SefaSelim (Claude Code) — branch v0.8-helm-drive — Hand icon without outline, cross | WORKLOG.md:390 2026-11-28 07:04 (UTC+3) — SefaSelim (Claude Code) — branch v0.8-helm-drive — Sway and banking, speed and nose

### HelmLever — `Assets/Scripts/Submarine/HelmLever.cs` (156 l, ~1624 tok, rank 6.4)
A helm lever on the console right of the wheel (MAIN_GDD: Sürüş): SKOR is the notched speed lever (Stop / Slow / Half / Full), DIFF the nose lever (forward = nose down, back = nose up).
- types: HelmLever (MonoBehaviour) · ns UnderPressure.SubmarineSystems
- uses: HelmControlId, IHelmControl, SeaLifeUtil, SubmarineDrive, SubmarineDriveSettings
- used by: SubmarineDrive
- placed: SampleScene x2
- docs: SYSTEM_MAP.md:102 2026-11-28 — Helm levers, gauges, sway | CURRENT_STATE.md:124 2026-11-28 — Sway, banking, speed and nose levers, live helm gauges
- worklog: WORKLOG.md:390 2026-11-28 07:04 (UTC+3) — SefaSelim (Claude Code) — branch v0.8-helm-drive — Sway and banking, speed and nose

### HelmWheel — `Assets/Scripts/Submarine/HelmWheel.cs` (167 l, ~1879 tok, rank 6.4)
Turns the helm wheel model by VisualWheel and answers where a view ray meets the wheel (MAIN_GDD: Sürüş — the wheel is grabbed anywhere with the left mouse button and dragged; no seat, no hands are drawn).
- types: HelmWheel (MonoBehaviour), Part (struct) · ns UnderPressure.SubmarineSystems
- uses: HelmControlId, IHelmControl, SeaLifeUtil, SubmarineDrive, SubmarineDriveSettings
- used by: SubmarineDrive
- placed: SampleScene x1 (SubmarineDrive)
- docs: SYSTEM_MAP.md:41 2026-11-28 — Radio and sonar station parts (for gameplay scripts) | SYSTEM_MAP.md:72 2026-11-28 — Helm drive and crosshair | SYSTEM_MAP.md:87 2026-11-28 — Helm wheel drag | CURRENT_STATE.md:86 2026-11-28 — Helm drive, no first-person limbs, marker crosshair, 1.3 km canyon | CURRENT_STATE.md:124 2026-11-28 — Sway, banking, speed and nose levers, live helm gauges
- worklog: WORKLOG.md:331 2026-11-28 06:07 (UTC+3) — SefaSelim (Claude Code) — branch v0.8-helm-drive — Helm drive, no first-person limb | WORKLOG.md:342 2026-11-28 06:15 (UTC+3) — SefaSelim (Claude Code) — branch v0.8-helm-drive — Helm wheel: left-click drag, no  | WORKLOG.md:390 2026-11-28 07:04 (UTC+3) — SefaSelim (Claude Code) — branch v0.8-helm-drive — Sway and banking, speed and nose
- last commit: 2026-11-28

### IHelmControl — `Assets/Scripts/Submarine/IHelmControl.cs` (36 l, ~397 tok, rank 17.6)
The helm's grabbable controls (MAIN_GDD: Sürüş). The id is what travels in the drive's commands.
- types: HelmControlId (enum, byte), IHelmControl (interface) · ns UnderPressure.SubmarineSystems
- uses: SubmarineDriveSettings
- used by: HelmLever, HelmWheel, PlayerInteractor, SubmarineDrive
- docs: SYSTEM_MAP.md:102 2026-11-28 — Helm levers, gauges, sway | CURRENT_STATE.md:124 2026-11-28 — Sway, banking, speed and nose levers, live helm gauges
- worklog: WORKLOG.md:390 2026-11-28 07:04 (UTC+3) — SefaSelim (Claude Code) — branch v0.8-helm-drive — Sway and banking, speed and nose

### SubmarineDrive — `Assets/Scripts/Submarine/SubmarineDrive.cs` (426 l, ~4973 tok, rank 12.9)
The submarine's movement (MAIN_GDD: Sürüş): the notched speed lever sets the speed, the wheel turns the heading, the nose lever tilts the bow up or down so the submarine climbs or dives (between depth limits).
- types: SubmarineDrive (NetworkBehaviour) · ns UnderPressure.SubmarineSystems
- authority: presentation, server
- net: Cmd CmdGrab, CmdRelease, CmdSetControl · SyncVar depth, heading, helmOwner, nose, noseOwner, noseTarget, position, speed, speedNotch, speedOwner, wheel
- uses: HelmControlId, HelmLever, HelmWheel, IHelmControl, SeaLifeUtil, SubmarineDriveSettings
- used by: HelmGauges, HelmLever, HelmWheel, PlayerAvatar, PlayerInteractor
- placed: SampleScene x1 (SubmarineDrive)
- docs: SYSTEM_MAP.md:72 2026-11-28 — Helm drive and crosshair | SYSTEM_MAP.md:98 2026-11-28 — Cabin particle kill volume | SYSTEM_MAP.md:102 2026-11-28 — Helm levers, gauges, sway | CURRENT_STATE.md:86 2026-11-28 — Helm drive, no first-person limbs, marker crosshair, 1.3 km canyon | CURRENT_STATE.md:124 2026-11-28 — Sway, banking, speed and nose levers, live helm gauges
- worklog: WORKLOG.md:342 2026-11-28 06:15 (UTC+3) — SefaSelim (Claude Code) — branch v0.8-helm-drive — Helm wheel: left-click drag, no  | WORKLOG.md:383 2026-11-28 06:43 (UTC+3) — SefaSelim (Claude Code) — branch v0.8-helm-drive — Outside particles kept out of th | WORKLOG.md:390 2026-11-28 07:04 (UTC+3) — SefaSelim (Claude Code) — branch v0.8-helm-drive — Sway and banking, speed and nose
- last commit: 2026-11-28

### SubmarineDriveSettings — `Assets/Scripts/Submarine/SubmarineDriveSettings.cs` (109 l, ~1173 tok, rank 164.3)
Tuning for the submarine drive and the helm controls (MAIN_GDD: Sürüş — the wheel steers left/right, the notched speed lever sets the speed, the nose lever tilts the bow up/down to change depth;
- types: SubmarineDriveSettings (ScriptableObject) · ns UnderPressure.SubmarineSystems
- used by: HelmLever, HelmWheel, IHelmControl, PlayerInteractor, SubmarineDrive
- docs: SYSTEM_MAP.md:72 2026-11-28 — Helm drive and crosshair | CURRENT_STATE.md:86 2026-11-28 — Helm drive, no first-person limbs, marker crosshair, 1.3 km canyon
- worklog: WORKLOG.md:342 2026-11-28 06:15 (UTC+3) — SefaSelim (Claude Code) — branch v0.8-helm-drive — Helm wheel: left-click drag, no  | WORKLOG.md:351 2026-11-28 06:23 (UTC+3) — SefaSelim (Claude Code) — branch v0.8-helm-drive — Helm drag: crosshair stays centr | WORKLOG.md:390 2026-11-28 07:04 (UTC+3) — SefaSelim (Claude Code) — branch v0.8-helm-drive — Sway and banking, speed and nose
- last commit: 2026-11-28

### CrosshairHUD — `Assets/Scripts/UI/CrosshairHUD.cs` (128 l, ~1342 tok, rank 52.8)
Local player's screen overlay (MAIN_GDD: no first-person limbs; a large felt-tip-marker crosshair in the centre;
- types: CrosshairHUD (MonoBehaviour) · ns UnderPressure.UI
- used by: PlayerAvatar, PlayerInteractor
- docs: SYSTEM_MAP.md:72 2026-11-28 — Helm drive and crosshair | SYSTEM_MAP.md:87 2026-11-28 — Helm wheel drag | CURRENT_STATE.md:86 2026-11-28 — Helm drive, no first-person limbs, marker crosshair, 1.3 km canyon | CURRENT_STATE.md:114 2026-11-28 — Hand icon replaces the crosshair dot
- worklog: WORKLOG.md:351 2026-11-28 06:23 (UTC+3) — SefaSelim (Claude Code) — branch v0.8-helm-drive — Helm drag: crosshair stays centr | WORKLOG.md:357 2026-11-28 06:32 (UTC+3) — SefaSelim (Claude Code) — branch v0.8-helm-drive — Hand icon instead of the helm pr | WORKLOG.md:371 2026-11-28 06:38 (UTC+3) — SefaSelim (Claude Code) — branch v0.8-helm-drive — Hand icon replaces the crosshair
- last commit: 2026-11-28

### Readme — `Assets/TutorialInfo/Readme.cs` (21 l, ~108 tok, rank 63.8)
(no summary comment; read the file header)
- types: Readme (ScriptableObject), Section
- used by: - · tools/tests: 1
- last commit: 2026-11-27
