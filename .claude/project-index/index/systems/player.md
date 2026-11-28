# Player controller, movement, animation, characters (`player`)

Index of commit `a86432a4ca` (2026-11-28).

NetworkPlayerController (one NetworkBehaviour split over about 21 partial files: Combat, Health, Inventory, Weapons, Throw, Placement, Oxygen, Satiety...), local owner movement (PlayerMovement, HullClimb), PlayerInteraction (E targets), NetworkPlayerAnimation with an unreliable pose stream, character roster and hands.

Docs: SYSTEM_MAP.md#player-health-downed-and-cpr-2026-09-18-combat-phase-1 (anchor not found) · SYSTEM_MAP.md#player-character-and-weapon-hands-2026-09-22 (anchor not found)

7 scripts, 1 networked, 864 lines.

### CharacterShadowLight — `Assets/Scripts/Player/CharacterShadowLight.cs` (165 l, ~1884 tok, rank 1.9)
A character casts its shadow from one light only: the shadow-casting light that lights it most strongly right now (MAIN_GDD: Oyuncular ve bağlantı — karakter gölgesi).
- types: CharacterShadowLight (MonoBehaviour) · ns UnderPressure.Player
- uses: Spot
- used by: IntroDirector, PlayerAvatar
- docs: SYSTEM_MAP.md:395 2026-11-28: Character shadow from one light | CURRENT_STATE.md:339 2026-11-28: Revised crew model in game and intro; one shadow per character
- worklog: WORKLOG.md:944 2026-11-28 18:30 (UTC+3) — SefaSelim (Claude Code) — branch v0.15-tutorial — Revised character in game and int
- last commit: 2026-11-28

### PlayerAvatar — `Assets/Scripts/Player/PlayerAvatar.cs` (131 l, ~1377 tok, rank 2.0)
What each player looks like. The local player sees no limbs of their own (the full body still casts its shadow) and gets the crosshair HUD; the scene's Main Camera follows their eyes. The other player is drawn in full.
- types: PlayerAvatar (NetworkBehaviour) · ns UnderPressure.Player
- uses: CharacterShadowLight, CrosshairHUD, PlayerCrouchPose, PlayerMotor, SubmarineDrive, ViewKick
- used by: CrewVerify, PlayerInteractor, StationInteractor · tools/tests: 1
- placed: prefabs Player
- docs: SYSTEM_MAP.md:22 2026-11-28 — Multiplayer and player | SYSTEM_MAP.md:227 2026-11-28 — Power cut, fuse panel and mandatory events | SYSTEM_MAP.md:395 2026-11-28: Character shadow from one light | CURRENT_STATE.md:44 2026-11-28 — Two-player Mirror + Steam base, first-person walking | CURRENT_STATE.md:339 2026-11-28: Revised crew model in game and intro; one shadow per character
- worklog: WORKLOG.md:827 2026-11-28 11:23 (UTC+3) — SefaSelim (Claude Code) — branch v0.13-merge — Coral, seaweed, searchlight beams; c | WORKLOG.md:842 2026-11-28 14:25 (UTC+3) — Turan (Claude Code) — branch v0.14-intro — Opening intro "PROJECT SILENT" | WORKLOG.md:944 2026-11-28 18:30 (UTC+3) — SefaSelim (Claude Code) — branch v0.15-tutorial — Revised character in game and int
- last commit: 2026-11-28

### PlayerCrouchPose — `Assets/Scripts/Player/PlayerCrouchPose.cs` (94 l, ~1206 tok, rank 1.7)
The crouch as the other players see it (MAIN_GDD: Oyuncular ve bağlantı — Ctrl ile çömelme): there is no crouch clip, so the walk/idle pose is bent after the Animator every frame by CrouchAmount: the hips come down, each leg is so…
- types: PlayerCrouchPose (MonoBehaviour) · ns UnderPressure.Player
- uses: PlayerMotor
- used by: PlayerAvatar
- docs: SYSTEM_MAP.md:354 2026-11-28 — Crouch, zoom, beams, seaweed | CURRENT_STATE.md:287 2026-11-28 — Coral, seaweed, searchlight beams; crouch, zoom; HUD and helm details
- worklog: WORKLOG.md:827 2026-11-28 11:23 (UTC+3) — SefaSelim (Claude Code) — branch v0.13-merge — Coral, seaweed, searchlight beams; c
- last commit: 2026-11-28

### PlayerInteractor — `Assets/Scripts/Player/PlayerInteractor.cs` (167 l, ~1639 tok, rank 1.5)
Local player's hands-free use of the helm controls (MAIN_GDD: Sürüş): the wheel, the notched speed lever and the nose lever.
- types: PlayerInteractor (NetworkBehaviour) · ns UnderPressure.Player
- uses: CrosshairHUD, HelmControlId, IHelmControl, PlayerAvatar, PlayerMotor, SubmarineDrive, SubmarineDriveSettings
- used by: - · tools/tests: 1
- placed: prefabs Player
- docs: SYSTEM_MAP.md:72 2026-11-28 — Helm drive and crosshair | SYSTEM_MAP.md:102 2026-11-28 — Helm levers, gauges, sway | SYSTEM_MAP.md:408 2026-11-28 — Torpedo joystick hookup (for the programmer) and wire cabinet glass cover | CURRENT_STATE.md:97 2026-11-28 — Helm wheel: left-click drag (replaces E + seat + hands) | CURRENT_STATE.md:124 2026-11-28 — Sway, banking, speed and nose levers, live helm gauges
- worklog: WORKLOG.md:371 2026-11-28 06:38 (UTC+3) — SefaSelim (Claude Code) — branch v0.8-helm-drive — Hand icon replaces the crosshair | WORKLOG.md:390 2026-11-28 07:04 (UTC+3) — SefaSelim (Claude Code) — branch v0.8-helm-drive — Sway and banking, speed and nose | WORKLOG.md:812 2026-11-28 10:53 (UTC+3) — SefaSelim (Claude Code) — branch v0.13-merge — Merge v0.8-helm-drive with v0.12-oxy
- last commit: 2026-11-28

### PlayerLookIK — `Assets/Scripts/Player/PlayerLookIK.cs` (47 l, ~443 tok, rank 1.8)
Turns the character's head and upper body toward where the player looks (yaw from the body, pitch from pitch), through the Humanoid look-at IK. Sits on the Body (next to the Animator); the Animator layer needs IK Pass on.
- types: PlayerLookIK (MonoBehaviour) · ns UnderPressure.Player
- authority: presentation
- uses: PlayerMotor
- used by: CrewVerify · tools/tests: 1
- placed: prefabs Player
- docs: SYSTEM_MAP.md:22 2026-11-28 — Multiplayer and player | CURRENT_STATE.md:44 2026-11-28 — Two-player Mirror + Steam base, first-person walking | CURRENT_STATE.md:73 2026-11-28 — Submariner character wired into the Player
- worklog: WORKLOG.md:153 2026-11-28 02:37 (UTC+3) — Turan (Claude Code) — branch multiplayer-fps — Mirror + Steam (480) two-player base
- last commit: 2026-11-28

### PlayerMotor — `Assets/Scripts/Player/PlayerMotor.cs` (193 l, ~2183 tok, rank 5.4)
First-person walking and looking for the local player: Move/Look from the project-wide Input System actions, a CharacterController with gravity, Sprint (Shift) to run, Ctrl held to crouch, right mouse button held to zoom;
- types: PlayerMotor (NetworkBehaviour) · ns UnderPressure.Player
- net: SyncVar crouching, pitch
- uses: InviteOverlay, SteamBootstrap
- used by: CrewVerify, MandatoryEventDevKeys, PlayerAvatar, PlayerCrouchPose, PlayerInteractor, PlayerLookIK, StationInteractor · tools/tests: 1
- placed: prefabs Player
- docs: SYSTEM_MAP.md:22 2026-11-28 — Multiplayer and player | SYSTEM_MAP.md:150 2026-11-28 — Radio, Morse and sonar code module | SYSTEM_MAP.md:354 2026-11-28 — Crouch, zoom, beams, seaweed | CURRENT_STATE.md:44 2026-11-28 — Two-player Mirror + Steam base, first-person walking | CURRENT_STATE.md:287 2026-11-28 — Coral, seaweed, searchlight beams; crouch, zoom; HUD and helm details
- worklog: WORKLOG.md:453 2026-11-28 05:38 (UTC+3) — Turan (Claude Code) — branch v0.5-merge — Radio, Morse and sonar code module | WORKLOG.md:812 2026-11-28 10:53 (UTC+3) — SefaSelim (Claude Code) — branch v0.13-merge — Merge v0.8-helm-drive with v0.12-oxy | WORKLOG.md:827 2026-11-28 11:23 (UTC+3) — SefaSelim (Claude Code) — branch v0.13-merge — Coral, seaweed, searchlight beams; c
- last commit: 2026-11-28

### ViewKick — `Assets/Scripts/Player/ViewKick.cs` (67 l, ~700 tok, rank 13.9)
Small, local-only camera kick (pitch / roll impulses on an under-damped spring) layered on top of the look direction. Purely visual: it never changes the player's look or what the crosshair aims at after it settles.
- types: ViewKick · ns UnderPressure.Player
- used by: OxygenPresenter, PlayerAvatar, PowerFusePresenter, WireCabinetPresenter
- docs: SYSTEM_MAP.md:227 2026-11-28 — Power cut, fuse panel and mandatory events | CURRENT_STATE.md:189 2026-11-28 — Power-cut event and working fuse panel; mandatory-event gap | CURRENT_STATE.md:280 2026-11-28 — Merge v0.8-helm-drive + v0.12-oxygen-station (branch v0.13-merge)
- worklog: WORKLOG.md:539 2026-11-28 07:10 (UTC+3) — Turan (Claude Code) — branch v0.7-radio-morse — Power-cut event, working fuse panel | WORKLOG.md:812 2026-11-28 10:53 (UTC+3) — SefaSelim (Claude Code) — branch v0.13-merge — Merge v0.8-helm-drive with v0.12-oxy
- last commit: 2026-11-28
