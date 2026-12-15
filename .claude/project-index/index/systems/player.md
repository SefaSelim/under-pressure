# Player controller, movement, animation, characters (`player`)

Index of commit `a7572c44fc` (2026-12-15).

NetworkPlayerController (one NetworkBehaviour split over about 21 partial files: Combat, Health, Inventory, Weapons, Throw, Placement, Oxygen, Satiety...), local owner movement (PlayerMovement, HullClimb), PlayerInteraction (E targets), NetworkPlayerAnimation with an unreliable pose stream, character roster and hands.

Docs: SYSTEM_MAP.md#player-health-downed-and-cpr-2026-09-18-combat-phase-1 (anchor not found) · SYSTEM_MAP.md#player-character-and-weapon-hands-2026-09-22 (anchor not found)

9 scripts, 1 networked, 1393 lines.

### CharacterShadowLight — `Assets/Scripts/Player/CharacterShadowLight.cs` (165 l, ~1884 tok, rank 0.9)
A character casts its shadow from one light only: the shadow-casting light that lights it most strongly right now (MAIN_GDD: Oyuncular ve bağlantı — karakter gölgesi).
- types: CharacterShadowLight (MonoBehaviour) · ns UnderPressure.Player
- uses: Spot
- used by: EndingRun, IntroDirector, PlayerAvatar
- docs: SYSTEM_MAP.md:395 2026-11-28: Character shadow from one light | CURRENT_STATE.md:339 2026-11-28: Revised crew model in game and intro; one shadow per character
- worklog: WORKLOG.md:944 2026-11-28 18:30 (UTC+3) — SefaSelim (Claude Code) — branch v0.15-tutorial — Revised character in game and int | WORKLOG.md:1150 2026-11-28 20:47 (UTC+3) — SefaSelim (Claude Code) — branch v0.18-merge — Merge v0.17-sonar-map-decor onto v0. | WORKLOG.md:1191 2026-11-28 21:03 (UTC+3) — SefaSelim (Claude Code) — branch v0.18-merge — Merge v0.15-periscope into v0.18-mer
- last commit: 2026-11-28

### PlayerAvatar — `Assets/Scripts/Player/PlayerAvatar.cs` (183 l, ~2167 tok, rank 1.4)
What each player looks like. The local player sees no limbs of their own (the full body still casts its shadow) and gets the crosshair HUD; the scene's Main Camera follows their eyes. The other player is drawn in full.
- types: PlayerAvatar (NetworkBehaviour) · ns UnderPressure.Player
- uses: CabinAmbience, CharacterShadowLight, CrosshairHUD, GameMusic, GameSettings, InGameSettings, PlayerCarryPose, PlayerCrouchPose, PlayerFootsteps, PlayerMotor, PlayerPeriscopePose, SubmarineDrive +1
- used by: CrewVerify, FireExtinguisherPresenter, PeriscopePresenter, PlayerInteractor, StationInteractor, WindowCulling · tools/tests: 1
- placed: prefabs Player
- docs: SYSTEM_MAP.md:22 2026-11-28 — Multiplayer and player | SYSTEM_MAP.md:605 2026-11-29 — Recorded cabin sound (PS1 pack) | SYSTEM_MAP.md:760 2026-12-13 — Fire extinguisher | CURRENT_STATE.md:44 2026-11-28 — Two-player Mirror + Steam base, first-person walking | CURRENT_STATE.md:637 2026-11-29 10:44 (UTC+3) — In-game music
- worklog: WORKLOG.md:1576 2026-11-29 08:23 (UTC+3) — SefaSelim (Claude Code) — branch v0.25-main-menu — Main menu, settings, credits; ex | WORKLOG.md:1948 2026-11-29 10:44 (UTC+3) — Turan (Claude Code) — branch v0.28-merge — In-game background music with a beat-cut | WORKLOG.md:2723 2026-12-08 19:16 (UTC+3) — Turan (Claude Code) — branch v0.35-turan_dortOyuncuLobi — merge origin/v0.34-mby_op
- last commit: 2026-12-13

### PlayerCarryPose — `Assets/Scripts/Player/PlayerCarryPose.cs` (132 l, ~1404 tok, rank 0.7)
The body pose of a player carrying a fire extinguisher (MAIN_GDD › Yangın söndürme), through the Humanoid IK pass: the right hand on the carry handle, the left hand on the nozzle.
- types: PlayerCarryPose (MonoBehaviour) · ns UnderPressure.Player
- uses: PlayerMotor
- used by: FireExtinguisherPresenter, PlayerAvatar
- docs: SYSTEM_MAP.md:760 2026-12-13 — Fire extinguisher
- worklog: WORKLOG.md:2723 2026-12-08 19:16 (UTC+3) — Turan (Claude Code) — branch v0.35-turan_dortOyuncuLobi — merge origin/v0.34-mby_op
- last commit: 2026-12-13

### PlayerCrouchPose — `Assets/Scripts/Player/PlayerCrouchPose.cs` (94 l, ~1206 tok, rank 0.7)
The crouch as the other players see it (MAIN_GDD: Oyuncular ve bağlantı — Ctrl ile çömelme): there is no crouch clip, so the walk/idle pose is bent after the Animator every frame by CrouchAmount: the hips come down, each leg is so…
- types: PlayerCrouchPose (MonoBehaviour) · ns UnderPressure.Player
- uses: PlayerMotor
- used by: PlayerAvatar
- docs: SYSTEM_MAP.md:354 2026-11-28 — Crouch, zoom, beams, seaweed | CURRENT_STATE.md:287 2026-11-28 — Coral, seaweed, searchlight beams; crouch, zoom; HUD and helm details
- worklog: WORKLOG.md:827 2026-11-28 11:23 (UTC+3) — SefaSelim (Claude Code) — branch v0.13-merge — Coral, seaweed, searchlight beams; c
- last commit: 2026-11-28

### PlayerInteractor — `Assets/Scripts/Player/PlayerInteractor.cs` (200 l, ~2139 tok, rank 0.8)
Local player's hands-free use of the helm controls (MAIN_GDD: Sürüş): the wheel, the notched speed lever and the nose lever.
- types: PlayerInteractor (NetworkBehaviour) · ns UnderPressure.Player
- uses: CrosshairHUD, DetectionAlert, HelmControlId, IHelmControl, PlayerAvatar, PlayerMotor, SubmarineDrive, SubmarineDriveSettings
- used by: EndingRun · tools/tests: 1
- placed: prefabs Player
- docs: SYSTEM_MAP.md:72 2026-11-28 — Helm drive and crosshair | SYSTEM_MAP.md:546 Ocean map rebuild (2026-11-28, branch v0.19-ocean-map) | SYSTEM_MAP.md:567 2026-11-29 — v0.21-merge notes | CURRENT_STATE.md:97 2026-11-28 — Helm wheel: left-click drag (replaces E + seat + hands) | CURRENT_STATE.md:124 2026-11-28 — Sway, banking, speed and nose levers, live helm gauges
- worklog: WORKLOG.md:1560 2026-11-29 06:52 (UTC+3) — SefaSelim (Claude Code) — branch v0.24-tutorial-torpedo-helm — Word gap, DÜMEN, han | WORKLOG.md:1789 2026-11-29 05:08 (UTC+3) — Turan (Claude Code) — branch v0.23-ps1-sound — Victory finale "Güvenli sular" | WORKLOG.md:2723 2026-12-08 19:16 (UTC+3) — Turan (Claude Code) — branch v0.35-turan_dortOyuncuLobi — merge origin/v0.34-mby_op
- last commit: 2026-12-13

### PlayerLookIK — `Assets/Scripts/Player/PlayerLookIK.cs` (67 l, ~700 tok, rank 2.5)
Turns the character's head and upper body toward where the player looks (yaw from the body, pitch from pitch), through the Humanoid look-at IK. Sits on the Body (next to the Animator); the Animator layer needs IK Pass on.
- types: PlayerLookIK (MonoBehaviour) · ns UnderPressure.Player
- authority: presentation
- uses: PlayerMotor, PlayerPeriscopePose
- used by: CrewVerify, PlayerPeriscopePose · tools/tests: 1
- placed: prefabs Player
- docs: SYSTEM_MAP.md:22 2026-11-28 — Multiplayer and player | SYSTEM_MAP.md:477 2026-11-28 — Periscope (code) | CURRENT_STATE.md:44 2026-11-28 — Two-player Mirror + Steam base, first-person walking | CURRENT_STATE.md:73 2026-11-28 — Submariner character wired into the Player
- worklog: WORKLOG.md:153 2026-11-28 02:37 (UTC+3) — Turan (Claude Code) — branch multiplayer-fps — Mirror + Steam (480) two-player base | WORKLOG.md:1166 2026-11-28 15:18 (UTC+3) — Turan (Claude Code) — branch v0.15-periscope — Periscope mechanic: one user, 360° v
- last commit: 2026-11-28

### PlayerMotor — `Assets/Scripts/Player/PlayerMotor.cs` (228 l, ~2682 tok, rank 4.2)
First-person walking and looking for the local player: Move/Look from the project-wide Input System actions, a CharacterController with gravity, Sprint (Shift) to run, Ctrl held to crouch, right mouse button held to zoom;
- types: PlayerMotor (NetworkBehaviour) · ns UnderPressure.Player
- net: SyncVar crouching, pitch
- uses: EndingRun, GameSettings, InGameSettings, InviteOverlay, OutroDirector, SteamBootstrap
- used by: CrewLockersPresenter, CrewVerify, EndingRun, FireExtinguisherPresenter, FireExtinguisherSystem, HydrophonePresenter, MandatoryEventDevKeys, PeriscopePresenter, PlayerAvatar, PlayerCarryPose, PlayerCrouchPose, PlayerFootsteps +4 · tools/tests: 1
- placed: prefabs Player
- docs: SYSTEM_MAP.md:22 2026-11-28 — Multiplayer and player | SYSTEM_MAP.md:741 2026-12-08 — Proximity voice chat | SYSTEM_MAP.md:760 2026-12-13 — Fire extinguisher | CURRENT_STATE.md:44 2026-11-28 — Two-player Mirror + Steam base, first-person walking | CURRENT_STATE.md:287 2026-11-28 — Coral, seaweed, searchlight beams; crouch, zoom; HUD and helm details
- worklog: WORKLOG.md:1576 2026-11-29 08:23 (UTC+3) — SefaSelim (Claude Code) — branch v0.25-main-menu — Main menu, settings, credits; ex | WORKLOG.md:1789 2026-11-29 05:08 (UTC+3) — Turan (Claude Code) — branch v0.23-ps1-sound — Victory finale "Güvenli sular" | WORKLOG.md:2723 2026-12-08 19:16 (UTC+3) — Turan (Claude Code) — branch v0.35-turan_dortOyuncuLobi — merge origin/v0.34-mby_op
- last commit: 2026-12-13

### PlayerPeriscopePose — `Assets/Scripts/Player/PlayerPeriscopePose.cs` (257 l, ~3159 tok, rank 2.1)
The body pose of a player using the periscope (MAIN_GDD: Periskop — the other players see the user with the eye against the eyecup and the hands on the handles), through the Humanoid IK pass: both hands on the grips, elbows out an…
- types: PlayerPeriscopePose (MonoBehaviour) · ns UnderPressure.Player
- uses: PlayerLookIK
- used by: PeriscopePresenter, PlayerAvatar, PlayerLookIK
- docs: SYSTEM_MAP.md:477 2026-11-28 — Periscope (code)
- worklog: WORKLOG.md:1166 2026-11-28 15:18 (UTC+3) — Turan (Claude Code) — branch v0.15-periscope — Periscope mechanic: one user, 360° v | WORKLOG.md:1191 2026-11-28 21:03 (UTC+3) — SefaSelim (Claude Code) — branch v0.18-merge — Merge v0.15-periscope into v0.18-mer
- last commit: 2026-11-28

### ViewKick — `Assets/Scripts/Player/ViewKick.cs` (67 l, ~700 tok, rank 7.9)
Small, local-only camera kick (pitch / roll impulses on an under-damped spring) layered on top of the look direction. Purely visual: it never changes the player's look or what the crosshair aims at after it settles.
- types: ViewKick · ns UnderPressure.Player
- used by: FireExtinguisherPresenter, OxygenPresenter, PlayerAvatar, PowerFusePresenter, TorpedoFireButton, TorpedoJoystickControl, TorpedoPresenter, WireCabinetPresenter
- docs: SYSTEM_MAP.md:227 2026-11-28 — Power cut, fuse panel and mandatory events | SYSTEM_MAP.md:527 2026-11-28 — Counter-torpedo (sonar scope + helm joystick) | CURRENT_STATE.md:189 2026-11-28 — Power-cut event and working fuse panel; mandatory-event gap | CURRENT_STATE.md:280 2026-11-28 — Merge v0.8-helm-drive + v0.12-oxygen-station (branch v0.13-merge)
- worklog: WORKLOG.md:539 2026-11-28 07:10 (UTC+3) — Turan (Claude Code) — branch v0.7-radio-morse — Power-cut event, working fuse panel | WORKLOG.md:812 2026-11-28 10:53 (UTC+3) — SefaSelim (Claude Code) — branch v0.13-merge — Merge v0.8-helm-drive with v0.12-oxy
- last commit: 2026-11-28
