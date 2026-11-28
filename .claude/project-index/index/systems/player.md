# Player controller, movement, animation, characters (`player`)

Index of commit `387ac598b6` (2026-11-28).

NetworkPlayerController (one NetworkBehaviour split over about 21 partial files: Combat, Health, Inventory, Weapons, Throw, Placement, Oxygen, Satiety...), local owner movement (PlayerMovement, HullClimb), PlayerInteraction (E targets), NetworkPlayerAnimation with an unreliable pose stream, character roster and hands.

Docs: SYSTEM_MAP.md#player-health-downed-and-cpr-2026-09-18-combat-phase-1 (anchor not found) · SYSTEM_MAP.md#player-character-and-weapon-hands-2026-09-22 (anchor not found)

5 scripts, 1 networked, 538 lines.

### PlayerAvatar — `Assets/Scripts/Player/PlayerAvatar.cs` (100 l, ~881 tok, rank 8.5)
What each player looks like. The local player sees no limbs of their own (the full body still casts its shadow) and gets the crosshair HUD; the scene's Main Camera follows their eyes. The other player is drawn in full.
- types: PlayerAvatar (NetworkBehaviour) · ns UnderPressure.Player
- uses: CrosshairHUD, PlayerMotor
- used by: CrewVerify, PlayerInteractor · tools/tests: 1
- placed: prefabs Player
- docs: SYSTEM_MAP.md:22 2026-11-28 — Multiplayer and player | CURRENT_STATE.md:44 2026-11-28 — Two-player Mirror + Steam base, first-person walking | CURRENT_STATE.md:73 2026-11-28 — Submariner character wired into the Player
- worklog: WORKLOG.md:153 2026-11-28 02:37 (UTC+3) — Turan (Claude Code) — branch multiplayer-fps — Mirror + Steam (480) two-player base | WORKLOG.md:321 2026-11-28 05:25 (UTC+3) — SefaSelim (Claude Code) — branch v0.7-fp-arms-sprint — Separate first-person arms,  | WORKLOG.md:331 2026-11-28 06:07 (UTC+3) — SefaSelim (Claude Code) — branch v0.8-helm-drive — Helm drive, no first-person limb
- last commit: 2026-11-28

### PlayerHelmIK — `Assets/Scripts/Player/PlayerHelmIK.cs` (85 l, ~886 tok, rank 6.2)
Puts both hands of a player's body on the helm wheel grips while that player steers (MAIN_GDD: the other player sees the pilot's full body with the hands on the wheel, at the same grips where the pilot sees their own hands).
- types: PlayerHelmIK (MonoBehaviour) · ns UnderPressure.Player
- uses: HelmWheel, PlayerMotor, SubmarineDrive
- used by: - · tools/tests: 1
- placed: prefabs Player
- docs: SYSTEM_MAP.md:72 2026-11-28 — Helm drive and crosshair | CURRENT_STATE.md:86 2026-11-28 — Helm drive, no first-person limbs, marker crosshair, 1.3 km canyon
- worklog: WORKLOG.md:331 2026-11-28 06:07 (UTC+3) — SefaSelim (Claude Code) — branch v0.8-helm-drive — Helm drive, no first-person limb

### PlayerInteractor — `Assets/Scripts/Player/PlayerInteractor.cs` (118 l, ~1143 tok, rank 6.2)
Local player's use of the helm (MAIN_GDD: Sürüş): look at the helm through the crosshair and press E to take it; while steering, horizontal mouse movement turns the wheel; E again leaves.
- types: PlayerInteractor (NetworkBehaviour) · ns UnderPressure.Player
- uses: CrosshairHUD, HelmWheel, PlayerAvatar, PlayerMotor, SubmarineDrive
- used by: - · tools/tests: 1
- placed: prefabs Player
- docs: SYSTEM_MAP.md:72 2026-11-28 — Helm drive and crosshair
- worklog: WORKLOG.md:331 2026-11-28 06:07 (UTC+3) — SefaSelim (Claude Code) — branch v0.8-helm-drive — Helm drive, no first-person limb

### PlayerLookIK — `Assets/Scripts/Player/PlayerLookIK.cs` (47 l, ~443 tok, rank 7.3)
Turns the character's head and upper body toward where the player looks (yaw from the body, pitch from pitch), through the Humanoid look-at IK. Sits on the Body (next to the Animator); the Animator layer needs IK Pass on.
- types: PlayerLookIK (MonoBehaviour) · ns UnderPressure.Player
- authority: presentation
- uses: PlayerMotor
- used by: CrewVerify · tools/tests: 1
- placed: prefabs Player
- docs: SYSTEM_MAP.md:22 2026-11-28 — Multiplayer and player | CURRENT_STATE.md:44 2026-11-28 — Two-player Mirror + Steam base, first-person walking | CURRENT_STATE.md:73 2026-11-28 — Submariner character wired into the Player
- worklog: WORKLOG.md:153 2026-11-28 02:37 (UTC+3) — Turan (Claude Code) — branch multiplayer-fps — Mirror + Steam (480) two-player base
- last commit: 2026-11-28

### PlayerMotor — `Assets/Scripts/Player/PlayerMotor.cs` (188 l, ~1987 tok, rank 18.7)
First-person walking and looking for the local player: Move/Look from the project-wide Input System actions, a CharacterController with gravity, Sprint (Shift) to run; no jump (MAIN_GDD: Oyuncular ve baglanti).
- types: PlayerMotor (NetworkBehaviour) · ns UnderPressure.Player
- net: SyncVar pitch
- uses: InviteOverlay, SteamBootstrap
- used by: CrewVerify, PlayerAvatar, PlayerHelmIK, PlayerInteractor, PlayerLookIK · tools/tests: 1
- placed: prefabs Player
- docs: SYSTEM_MAP.md:22 2026-11-28 — Multiplayer and player | SYSTEM_MAP.md:62 2026-11-28 — View arms and sprint | SYSTEM_MAP.md:72 2026-11-28 — Helm drive and crosshair | CURRENT_STATE.md:44 2026-11-28 — Two-player Mirror + Steam base, first-person walking | CURRENT_STATE.md:79 2026-11-28 — First-person view arms and sprint
- worklog: WORKLOG.md:153 2026-11-28 02:37 (UTC+3) — Turan (Claude Code) — branch multiplayer-fps — Mirror + Steam (480) two-player base | WORKLOG.md:321 2026-11-28 05:25 (UTC+3) — SefaSelim (Claude Code) — branch v0.7-fp-arms-sprint — Separate first-person arms,  | WORKLOG.md:331 2026-11-28 06:07 (UTC+3) — SefaSelim (Claude Code) — branch v0.8-helm-drive — Helm drive, no first-person limb
- last commit: 2026-11-28
