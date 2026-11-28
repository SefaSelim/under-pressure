# Player controller, movement, animation, characters (`player`)

Index of commit `c5b7879437` (2026-11-28).

NetworkPlayerController (one NetworkBehaviour split over about 21 partial files: Combat, Health, Inventory, Weapons, Throw, Placement, Oxygen, Satiety...), local owner movement (PlayerMovement, HullClimb), PlayerInteraction (E targets), NetworkPlayerAnimation with an unreliable pose stream, character roster and hands.

Docs: SYSTEM_MAP.md#player-health-downed-and-cpr-2026-09-18-combat-phase-1 (anchor not found) · SYSTEM_MAP.md#player-character-and-weapon-hands-2026-09-22 (anchor not found)

3 scripts, 1 networked, 268 lines.

### PlayerAvatar — `Assets/Scripts/Player/PlayerAvatar.cs` (94 l, ~867 tok, rank 12.9)
What each player looks like. The local player sees only their own arms (the full body still casts its shadow), and the scene's Main Camera follows their eyes. The other player is drawn in full. Drives the Animator's Speed;
- types: PlayerAvatar (NetworkBehaviour) · ns UnderPressure.Player
- uses: PlayerMotor
- used by: - · tools/tests: 1
- placed: prefabs Player
- docs: SYSTEM_MAP.md:16 2026-11-28 — Multiplayer and player | CURRENT_STATE.md:33 2026-11-28 — Two-player Mirror + Steam base, first-person walking

### PlayerLookIK — `Assets/Scripts/Player/PlayerLookIK.cs` (47 l, ~443 tok, rank 12.9)
Turns the character's head and upper body toward where the player looks (yaw from the body, pitch from pitch), through the Humanoid look-at IK. Sits on the Body (next to the Animator); the Animator layer needs IK Pass on.
- types: PlayerLookIK (MonoBehaviour) · ns UnderPressure.Player
- authority: presentation
- uses: PlayerMotor
- used by: - · tools/tests: 1
- placed: prefabs Player
- docs: SYSTEM_MAP.md:16 2026-11-28 — Multiplayer and player | CURRENT_STATE.md:33 2026-11-28 — Two-player Mirror + Steam base, first-person walking

### PlayerMotor — `Assets/Scripts/Player/PlayerMotor.cs` (127 l, ~1309 tok, rank 34.8)
First-person walking and looking for the local player: Move/Look from the project-wide Input System actions, a CharacterController with gravity, no jump or sprint (the design only has walk, look, interact).
- types: PlayerMotor (NetworkBehaviour) · ns UnderPressure.Player
- net: SyncVar pitch
- uses: InviteOverlay, SteamBootstrap
- used by: PlayerAvatar, PlayerLookIK · tools/tests: 1
- placed: prefabs Player
- docs: SYSTEM_MAP.md:16 2026-11-28 — Multiplayer and player | CURRENT_STATE.md:33 2026-11-28 — Two-player Mirror + Steam base, first-person walking
