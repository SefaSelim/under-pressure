# Player controller, movement, animation, characters (`player`)

Index of commit `8ca947830d` (2026-11-28).

NetworkPlayerController (one NetworkBehaviour split over about 21 partial files: Combat, Health, Inventory, Weapons, Throw, Placement, Oxygen, Satiety...), local owner movement (PlayerMovement, HullClimb), PlayerInteraction (E targets), NetworkPlayerAnimation with an unreliable pose stream, character roster and hands.

Docs: SYSTEM_MAP.md#player-health-downed-and-cpr-2026-09-18-combat-phase-1 (anchor not found) · SYSTEM_MAP.md#player-character-and-weapon-hands-2026-09-22 (anchor not found)

4 scripts, 1 networked, 339 lines.

### PlayerAvatar — `Assets/Scripts/Player/PlayerAvatar.cs` (95 l, ~881 tok, rank 2.0)
What each player looks like. The local player sees only their own arms (the full body still casts its shadow), and the scene's Main Camera follows their eyes. The other player is drawn in full. Drives the Animator's Speed;
- types: PlayerAvatar (NetworkBehaviour) · ns UnderPressure.Player
- uses: PlayerMotor, ViewKick
- used by: - · tools/tests: 1
- placed: prefabs Player
- docs: SYSTEM_MAP.md:22 2026-11-28 — Multiplayer and player | SYSTEM_MAP.md:135 2026-11-28 — Power cut, fuse panel and mandatory events | CURRENT_STATE.md:44 2026-11-28 — Two-player Mirror + Steam base, first-person walking | CURRENT_STATE.md:88 2026-11-28 — Power-cut event and working fuse panel; mandatory-event gap
- worklog: WORKLOG.md:153 2026-11-28 02:37 (UTC+3) — Turan (Claude Code) — branch multiplayer-fps — Mirror + Steam (480) two-player base | WORKLOG.md:395 2026-11-28 07:10 (UTC+3) — Turan (Claude Code) — branch v0.7-radio-morse — Power-cut event, working fuse panel | WORKLOG.md:668 2026-11-28 14:25 (UTC+3) — Turan (Claude Code) — branch v0.12-oxygen-station — Opening intro "PROJECT SILENT"
- last commit: 2026-11-28

### PlayerLookIK — `Assets/Scripts/Player/PlayerLookIK.cs` (47 l, ~443 tok, rank 2.0)
Turns the character's head and upper body toward where the player looks (yaw from the body, pitch from pitch), through the Humanoid look-at IK. Sits on the Body (next to the Animator); the Animator layer needs IK Pass on.
- types: PlayerLookIK (MonoBehaviour) · ns UnderPressure.Player
- authority: presentation
- uses: PlayerMotor
- used by: - · tools/tests: 1
- placed: prefabs Player
- docs: SYSTEM_MAP.md:22 2026-11-28 — Multiplayer and player | CURRENT_STATE.md:44 2026-11-28 — Two-player Mirror + Steam base, first-person walking
- worklog: WORKLOG.md:153 2026-11-28 02:37 (UTC+3) — Turan (Claude Code) — branch multiplayer-fps — Mirror + Steam (480) two-player base
- last commit: 2026-11-28

### PlayerMotor — `Assets/Scripts/Player/PlayerMotor.cs` (130 l, ~1349 tok, rank 4.9)
First-person walking and looking for the local player: Move/Look from the project-wide Input System actions, a CharacterController with gravity, no jump or sprint (the design only has walk, look, interact).
- types: PlayerMotor (NetworkBehaviour) · ns UnderPressure.Player
- net: SyncVar pitch
- uses: InviteOverlay, SteamBootstrap
- used by: MandatoryEventDevKeys, PlayerAvatar, PlayerLookIK, StationInteractor · tools/tests: 1
- placed: prefabs Player
- docs: SYSTEM_MAP.md:22 2026-11-28 — Multiplayer and player | SYSTEM_MAP.md:58 2026-11-28 — Radio, Morse and sonar code module | CURRENT_STATE.md:44 2026-11-28 — Two-player Mirror + Steam base, first-person walking
- worklog: WORKLOG.md:153 2026-11-28 02:37 (UTC+3) — Turan (Claude Code) — branch multiplayer-fps — Mirror + Steam (480) two-player base | WORKLOG.md:309 2026-11-28 05:38 (UTC+3) — Turan (Claude Code) — branch v0.5-merge — Radio, Morse and sonar code module
- last commit: 2026-11-28

### ViewKick — `Assets/Scripts/Player/ViewKick.cs` (67 l, ~700 tok, rank 21.9)
Small, local-only camera kick (pitch / roll impulses on an under-damped spring) layered on top of the look direction. Purely visual: it never changes the player's look or what the crosshair aims at after it settles.
- types: ViewKick · ns UnderPressure.Player
- used by: OxygenPresenter, PlayerAvatar, PowerFusePresenter, WireCabinetPresenter
- docs: SYSTEM_MAP.md:135 2026-11-28 — Power cut, fuse panel and mandatory events | CURRENT_STATE.md:88 2026-11-28 — Power-cut event and working fuse panel; mandatory-event gap
- worklog: WORKLOG.md:395 2026-11-28 07:10 (UTC+3) — Turan (Claude Code) — branch v0.7-radio-morse — Power-cut event, working fuse panel
- last commit: 2026-11-28
