# Not matched by any system pattern (`unassigned`)

Index of commit `8bb9b51175` (2026-11-28).

Add a pattern for these in systems.json.

11 scripts, 1 networked, 1068 lines.

### CrewVerify — `Assets/Characters/Submariner/Source~/codex_up_crew_1128/CrewVerify.cs` (196 l, ~3552 tok, rank 5.8)
(no summary comment; read the file header)
- types: CrewVerify
- uses: PlayerAvatar, PlayerLookIK, PlayerMotor, Sample, UnderPressureSetup
- docs: SYSTEM_MAP.md:58 2026-11-28 — Submariner character source
- worklog: WORKLOG.md:301 2026-11-28 04:45 (UTC+3) — SefaSelim (Claude Code) — branch v0.6-submariner-character — Codex's unfinished Sub
- last commit: 2026-11-28

### FishCruisers — `Assets/Environment/Scripts/FishCruisers.cs` (79 l, ~979 tok, rank 8.6)
(no summary comment; read the file header)
- types: FishCruisers (MonoBehaviour) · ns UnderPressure.Sea
- uses: SeaLifeUtil
- used by: - · tools/tests: 2
- placed: prefabs Env_UnderwaterWorld; SampleScene via Env_UnderwaterWorld
- docs: SYSTEM_MAP.md:16 2026-11-28 — Underwater surroundings
- worklog: WORKLOG.md:117 2026-11-28 01:35 (UTC+3) — SefaSelim (Claude Code) — branch cabin-lighting — Living underwater surroundings (e | WORKLOG.md:331 2026-11-28 06:07 (UTC+3) — SefaSelim (Claude Code) — branch v0.8-helm-drive — Helm drive, no first-person limb
- last commit: 2026-11-28

### FishSchool — `Assets/Environment/Scripts/FishSchool.cs` (126 l, ~1404 tok, rank 8.6)
(no summary comment; read the file header)
- types: FishSchool (MonoBehaviour) · ns UnderPressure.Sea
- uses: SeaLifeUtil
- used by: - · tools/tests: 2
- placed: prefabs Env_UnderwaterWorld; SampleScene via Env_UnderwaterWorld
- docs: SYSTEM_MAP.md:16 2026-11-28 — Underwater surroundings | CURRENT_STATE.md:33 2026-11-28 — Living underwater surroundings (environment only)
- worklog: WORKLOG.md:117 2026-11-28 01:35 (UTC+3) — SefaSelim (Claude Code) — branch cabin-lighting — Living underwater surroundings (e | WORKLOG.md:331 2026-11-28 06:07 (UTC+3) — SefaSelim (Claude Code) — branch v0.8-helm-drive — Helm drive, no first-person limb
- last commit: 2026-11-28

### FollowTarget — `Assets/Environment/Scripts/FollowTarget.cs` (28 l, ~281 tok, rank 7.1)
(no summary comment; read the file header)
- types: FollowTarget (MonoBehaviour) · ns UnderPressure.Sea
- uses: SeaLifeUtil
- used by: - · tools/tests: 1
- placed: prefabs Env_SubExterior; SampleScene via Env_SubExterior
- docs: SYSTEM_MAP.md:16 2026-11-28 — Underwater surroundings | CURRENT_STATE.md:33 2026-11-28 — Living underwater surroundings (environment only)
- worklog: WORKLOG.md:117 2026-11-28 01:35 (UTC+3) — SefaSelim (Claude Code) — branch cabin-lighting — Living underwater surroundings (e
- last commit: 2026-11-28

### JellyfishField — `Assets/Environment/Scripts/JellyfishField.cs` (85 l, ~900 tok, rank 8.6)
(no summary comment; read the file header)
- types: JellyfishField (MonoBehaviour) · ns UnderPressure.Sea
- uses: SeaLifeUtil
- used by: - · tools/tests: 2
- placed: prefabs Env_UnderwaterWorld; SampleScene via Env_UnderwaterWorld
- docs: SYSTEM_MAP.md:16 2026-11-28 — Underwater surroundings
- worklog: WORKLOG.md:117 2026-11-28 01:35 (UTC+3) — SefaSelim (Claude Code) — branch cabin-lighting — Living underwater surroundings (e | WORKLOG.md:331 2026-11-28 06:07 (UTC+3) — SefaSelim (Claude Code) — branch v0.8-helm-drive — Helm drive, no first-person limb
- last commit: 2026-11-28

### SeaLifeUtil — `Assets/Environment/Scripts/SeaLifeUtil.cs` (73 l, ~830 tok, rank 274.5)
(no summary comment; read the file header)
- types: SeaLifeUtil · ns UnderPressure.Sea
- authority: presentation
- used by: FishCruisers, FishSchool, FollowTarget, HelmWheel, JellyfishField, SubmarineDrive
- docs: SYSTEM_MAP.md:16 2026-11-28 — Underwater surroundings
- worklog: WORKLOG.md:117 2026-11-28 01:35 (UTC+3) — SefaSelim (Claude Code) — branch cabin-lighting — Living underwater surroundings (e | WORKLOG.md:331 2026-11-28 06:07 (UTC+3) — SefaSelim (Claude Code) — branch v0.8-helm-drive — Helm drive, no first-person limb
- last commit: 2026-11-28

### HelmWheel — `Assets/Scripts/Submarine/HelmWheel.cs` (127 l, ~1423 tok, rank 10.4)
Turns the helm wheel model by VisualWheel and answers where a view ray meets the wheel (MAIN_GDD: Sürüş — the wheel is grabbed anywhere with the left mouse button and dragged; no seat, no hands are drawn).
- types: HelmWheel (MonoBehaviour), Part (struct) · ns UnderPressure.SubmarineSystems
- uses: SeaLifeUtil, SubmarineDrive
- used by: PlayerInteractor, SubmarineDrive
- placed: SampleScene x1 (SubmarineDrive)
- docs: SYSTEM_MAP.md:41 2026-11-28 — Radio and sonar station parts (for gameplay scripts) | SYSTEM_MAP.md:72 2026-11-28 — Helm drive and crosshair | SYSTEM_MAP.md:87 2026-11-28 — Helm wheel drag | CURRENT_STATE.md:86 2026-11-28 — Helm drive, no first-person limbs, marker crosshair, 1.3 km canyon | CURRENT_STATE.md:97 2026-11-28 — Helm wheel: left-click drag (replaces E + seat + hands)
- worklog: WORKLOG.md:331 2026-11-28 06:07 (UTC+3) — SefaSelim (Claude Code) — branch v0.8-helm-drive — Helm drive, no first-person limb | WORKLOG.md:342 2026-11-28 06:15 (UTC+3) — SefaSelim (Claude Code) — branch v0.8-helm-drive — Helm wheel: left-click drag, no 
- last commit: 2026-11-28

### SubmarineDrive — `Assets/Scripts/Submarine/SubmarineDrive.cs` (202 l, ~2240 tok, rank 11.9)
The submarine's movement (MAIN_GDD: Sürüş): constant forward speed, heading changed by the helm wheel. Server-authoritative: the server integrates heading and position from the wheel;
- types: SubmarineDrive (NetworkBehaviour) · ns UnderPressure.SubmarineSystems
- authority: server
- net: Cmd CmdTakeHelm, CmdLeaveHelm, CmdSteer · SyncVar heading, helmOwner, position, wheel
- uses: HelmWheel, SeaLifeUtil, SubmarineDriveSettings
- used by: HelmWheel, PlayerInteractor
- placed: SampleScene x1 (SubmarineDrive)
- docs: SYSTEM_MAP.md:72 2026-11-28 — Helm drive and crosshair | CURRENT_STATE.md:86 2026-11-28 — Helm drive, no first-person limbs, marker crosshair, 1.3 km canyon
- worklog: WORKLOG.md:331 2026-11-28 06:07 (UTC+3) — SefaSelim (Claude Code) — branch v0.8-helm-drive — Helm drive, no first-person limb | WORKLOG.md:342 2026-11-28 06:15 (UTC+3) — SefaSelim (Claude Code) — branch v0.8-helm-drive — Helm wheel: left-click drag, no 
- last commit: 2026-11-28

### SubmarineDriveSettings — `Assets/Scripts/Submarine/SubmarineDriveSettings.cs` (44 l, ~466 tok, rank 63.7)
Tuning for the submarine drive and the helm (MAIN_GDD: Sürüş — constant forward speed, the wheel steers left/right; depth and speed control come later). Asset: Assets/Settings/Gameplay/SubmarineDriveSettings.asset.
- types: SubmarineDriveSettings (ScriptableObject) · ns UnderPressure.SubmarineSystems
- used by: PlayerInteractor, SubmarineDrive
- docs: SYSTEM_MAP.md:72 2026-11-28 — Helm drive and crosshair | CURRENT_STATE.md:86 2026-11-28 — Helm drive, no first-person limbs, marker crosshair, 1.3 km canyon
- worklog: WORKLOG.md:331 2026-11-28 06:07 (UTC+3) — SefaSelim (Claude Code) — branch v0.8-helm-drive — Helm drive, no first-person limb | WORKLOG.md:342 2026-11-28 06:15 (UTC+3) — SefaSelim (Claude Code) — branch v0.8-helm-drive — Helm wheel: left-click drag, no  | WORKLOG.md:351 2026-11-28 06:23 (UTC+3) — SefaSelim (Claude Code) — branch v0.8-helm-drive — Helm drag: crosshair stays centr
- last commit: 2026-11-28

### CrosshairHUD — `Assets/Scripts/UI/CrosshairHUD.cs` (87 l, ~871 tok, rank 71.5)
Local player's screen overlay (MAIN_GDD: no first-person limbs; a large felt-tip-marker crosshair in the centre and a short marker-style prompt under it when something can be used).
- types: CrosshairHUD (MonoBehaviour) · ns UnderPressure.UI
- used by: PlayerAvatar, PlayerInteractor
- docs: SYSTEM_MAP.md:72 2026-11-28 — Helm drive and crosshair | SYSTEM_MAP.md:87 2026-11-28 — Helm wheel drag | CURRENT_STATE.md:86 2026-11-28 — Helm drive, no first-person limbs, marker crosshair, 1.3 km canyon | CURRENT_STATE.md:104 2026-11-28 — Helm wheel drag: crosshair stays centred
- worklog: WORKLOG.md:331 2026-11-28 06:07 (UTC+3) — SefaSelim (Claude Code) — branch v0.8-helm-drive — Helm drive, no first-person limb | WORKLOG.md:342 2026-11-28 06:15 (UTC+3) — SefaSelim (Claude Code) — branch v0.8-helm-drive — Helm wheel: left-click drag, no  | WORKLOG.md:351 2026-11-28 06:23 (UTC+3) — SefaSelim (Claude Code) — branch v0.8-helm-drive — Helm drag: crosshair stays centr
- last commit: 2026-11-28

### Readme — `Assets/TutorialInfo/Readme.cs` (21 l, ~108 tok, rank 71.2)
(no summary comment; read the file header)
- types: Readme (ScriptableObject), Section
- used by: - · tools/tests: 1
- last commit: 2026-11-27
