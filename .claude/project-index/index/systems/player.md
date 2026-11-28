# Player controller, movement, animation, characters (`player`)

Index of commit `7e580b3ca6` (2026-11-28).

NetworkPlayerController (one NetworkBehaviour split over about 21 partial files: Combat, Health, Inventory, Weapons, Throw, Placement, Oxygen, Satiety...), local owner movement (PlayerMovement, HullClimb), PlayerInteraction (E targets), NetworkPlayerAnimation with an unreliable pose stream, character roster and hands.

Docs: SYSTEM_MAP.md#player-health-downed-and-cpr-2026-09-18-combat-phase-1 (anchor not found) · SYSTEM_MAP.md#player-character-and-weapon-hands-2026-09-22 (anchor not found)

4 scripts, 1 networked, 467 lines.

### PlayerAvatar — `Assets/Scripts/Player/PlayerAvatar.cs` (114 l, ~1069 tok, rank 7.5)
What each player looks like. The local player sees no limbs of their own (the full body still casts its shadow) and gets the crosshair HUD; the scene's Main Camera follows their eyes. The other player is drawn in full.
- types: PlayerAvatar (NetworkBehaviour) · ns UnderPressure.Player
- uses: CrosshairHUD, PlayerMotor, SubmarineDrive
- used by: CrewVerify, PlayerInteractor · tools/tests: 1
- placed: prefabs Player
- docs: SYSTEM_MAP.md:22 2026-11-28 — Multiplayer and player | SYSTEM_MAP.md:102 2026-11-28 — Helm levers, gauges, sway | CURRENT_STATE.md:44 2026-11-28 — Two-player Mirror + Steam base, first-person walking | CURRENT_STATE.md:124 2026-11-28 — Sway, banking, speed and nose levers, live helm gauges
- worklog: WORKLOG.md:331 2026-11-28 06:07 (UTC+3) — SefaSelim (Claude Code) — branch v0.8-helm-drive — Helm drive, no first-person limb | WORKLOG.md:342 2026-11-28 06:15 (UTC+3) — SefaSelim (Claude Code) — branch v0.8-helm-drive — Helm wheel: left-click drag, no  | WORKLOG.md:390 2026-11-28 07:04 (UTC+3) — SefaSelim (Claude Code) — branch v0.8-helm-drive — Sway and banking, speed and nose
- last commit: 2026-11-28

### PlayerInteractor — `Assets/Scripts/Player/PlayerInteractor.cs` (167 l, ~1639 tok, rank 5.9)
Local player's hands-free use of the helm controls (MAIN_GDD: Sürüş): the wheel, the notched speed lever and the nose lever.
- types: PlayerInteractor (NetworkBehaviour) · ns UnderPressure.Player
- uses: CrosshairHUD, HelmControlId, IHelmControl, PlayerAvatar, PlayerMotor, SubmarineDrive, SubmarineDriveSettings
- used by: - · tools/tests: 1
- placed: prefabs Player
- docs: SYSTEM_MAP.md:72 2026-11-28 — Helm drive and crosshair | SYSTEM_MAP.md:87 2026-11-28 — Helm wheel drag | SYSTEM_MAP.md:102 2026-11-28 — Helm levers, gauges, sway | CURRENT_STATE.md:97 2026-11-28 — Helm wheel: left-click drag (replaces E + seat + hands) | CURRENT_STATE.md:124 2026-11-28 — Sway, banking, speed and nose levers, live helm gauges
- worklog: WORKLOG.md:357 2026-11-28 06:32 (UTC+3) — SefaSelim (Claude Code) — branch v0.8-helm-drive — Hand icon instead of the helm pr | WORKLOG.md:371 2026-11-28 06:38 (UTC+3) — SefaSelim (Claude Code) — branch v0.8-helm-drive — Hand icon replaces the crosshair | WORKLOG.md:390 2026-11-28 07:04 (UTC+3) — SefaSelim (Claude Code) — branch v0.8-helm-drive — Sway and banking, speed and nose
- last commit: 2026-11-28

### PlayerLookIK — `Assets/Scripts/Player/PlayerLookIK.cs` (47 l, ~443 tok, rank 6.9)
Turns the character's head and upper body toward where the player looks (yaw from the body, pitch from pitch), through the Humanoid look-at IK. Sits on the Body (next to the Animator); the Animator layer needs IK Pass on.
- types: PlayerLookIK (MonoBehaviour) · ns UnderPressure.Player
- authority: presentation
- uses: PlayerMotor
- used by: CrewVerify · tools/tests: 1
- placed: prefabs Player
- docs: SYSTEM_MAP.md:22 2026-11-28 — Multiplayer and player | CURRENT_STATE.md:44 2026-11-28 — Two-player Mirror + Steam base, first-person walking | CURRENT_STATE.md:73 2026-11-28 — Submariner character wired into the Player
- worklog: WORKLOG.md:153 2026-11-28 02:37 (UTC+3) — Turan (Claude Code) — branch multiplayer-fps — Mirror + Steam (480) two-player base
- last commit: 2026-11-28

### PlayerMotor — `Assets/Scripts/Player/PlayerMotor.cs` (139 l, ~1480 tok, rank 14.7)
First-person walking and looking for the local player: Move/Look from the project-wide Input System actions, a CharacterController with gravity, Sprint (Shift) to run; no jump (MAIN_GDD: Oyuncular ve baglanti).
- types: PlayerMotor (NetworkBehaviour) · ns UnderPressure.Player
- net: SyncVar pitch
- uses: InviteOverlay, SteamBootstrap
- used by: CrewVerify, PlayerAvatar, PlayerInteractor, PlayerLookIK · tools/tests: 1
- placed: prefabs Player
- docs: SYSTEM_MAP.md:22 2026-11-28 — Multiplayer and player | SYSTEM_MAP.md:72 2026-11-28 — Helm drive and crosshair | SYSTEM_MAP.md:87 2026-11-28 — Helm wheel drag | CURRENT_STATE.md:44 2026-11-28 — Two-player Mirror + Steam base, first-person walking | CURRENT_STATE.md:104 2026-11-28 — Helm wheel drag: crosshair stays centred
- worklog: WORKLOG.md:331 2026-11-28 06:07 (UTC+3) — SefaSelim (Claude Code) — branch v0.8-helm-drive — Helm drive, no first-person limb | WORKLOG.md:342 2026-11-28 06:15 (UTC+3) — SefaSelim (Claude Code) — branch v0.8-helm-drive — Helm wheel: left-click drag, no  | WORKLOG.md:351 2026-11-28 06:23 (UTC+3) — SefaSelim (Claude Code) — branch v0.8-helm-drive — Helm drag: crosshair stays centr
- last commit: 2026-11-28
