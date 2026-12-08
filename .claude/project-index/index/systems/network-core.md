# Network manager, lobby, Steam, player scaling (`network-core`)

Index of commit `ae0d428ba9` (2026-12-08).

SolarkNetworkManager (Mirror NetworkManager subclass: scenes, capacity, late join, spawn), lobby messages, Steam lobby and FizzySteamworks transport, PlayerScaling (1-4 player multipliers, PlayerScaling.Players on the server), InteractionTarget base for all E-interactions, GameFocus.

Docs: SYSTEM_MAP.md#startup-and-dependency-flow (anchor not found) · SYSTEM_MAP.md#network-authority-and-data-contracts (anchor not found) · SYSTEM_MAP.md#scaling-by-player-count-2026-09-22 (anchor not found)

6 scripts, 0 networked, 2045 lines.

### InviteOverlay — `Assets/Scripts/Multiplayer/InviteOverlay.cs` (128 l, ~1337 tok, rank 2.1)
The F2 friend invite list (fallback when the crew terminal cannot open); the old status line at the top is gone.
- types: InviteOverlay (MonoBehaviour) · ns UnderPressure.Multiplayer
- authority: local
- uses: CrewPanel, Friend, InGameSettings, Mode, Screen, SteamBootstrap, SteamLobby
- used by: CabinHandwheel, EndingRun, PeriscopePresenter, PlayerMotor, StationInteractor, TutorialPresenter · tools/tests: 1
- placed: SampleScene x1 (Network)
- docs: SYSTEM_MAP.md:22 2026-11-28 — Multiplayer and player | SYSTEM_MAP.md:741 2026-12-08 — Proximity voice chat | CURRENT_STATE.md:44 2026-11-28 — Two-player Mirror + Steam base, first-person walking
- worklog: WORKLOG.md:1789 2026-11-29 05:08 (UTC+3) — Turan (Claude Code) — branch v0.23-ps1-sound — Victory finale "Güvenli sular" | WORKLOG.md:1893 2026-11-29 10:01 (UTC+3) — SefaSelim (Claude Code) — branch v0.28-merge — No top status line; intro and tutori | WORKLOG.md:2689 2026-12-08 19:16 (UTC+3) — Turan (Claude Code) — branch v0.35-turan_dortOyuncuLobi — merge origin/v0.34-mby_op
- last commit: 2026-11-29

### LobbyMessages — `Assets/Scripts/Multiplayer/LobbyMessages.cs` (84 l, ~906 tok, rank 15.5)
One entry of the lobby roster as the server sends it to every client.
- types: LobbyMember (struct), JoinLobbyMessage (struct, NetworkMessage), SetReadyMessage (struct, NetworkMessage), LobbyStateMessage (struct, NetworkMessage), OperationCompletedMessage (struct, NetworkMessage), LobbyCountdownMessage (struct, NetworkMessage), RequestSpawnMessage (struct, NetworkMessage), ChatSendMessage (struct, NetworkMessage), +1 more · ns UnderPressure.Multiplayer
- used by: LobbyPanel, UPNetworkManager, VoiceChatRuntime
- docs: SYSTEM_MAP.md:718 2026-12-08 — 4-player network and main-menu lobby | SYSTEM_MAP.md:730 2026-12-08 — Lobby operation picker
- worklog: WORKLOG.md:2045 2026-11-29 11:40 (UTC+3) — SefaSelim (Claude Code) — branch v0.30-window-culling — Window culling: top-down pi
- last commit: 2026-12-08

### SteamBootstrap — `Assets/Scripts/Multiplayer/SteamBootstrap.cs` (192 l, ~1921 tok, rank 3.5)
Starts Steam when the game starts, runs its callbacks every frame and shuts it down at the end. Without a Steam client (or with useSteam off, or the -nosteam switch) it stays off and the game hosts and joins over IP (KCP).
- types: SteamBootstrap (MonoBehaviour) · ns UnderPressure.Multiplayer
- uses: SteamLobby, SteamSettings
- used by: CrewPanel, InviteOverlay, LobbyPanel, MainMenuController, PeriscopePresenter, PlayerMotor, StationInteractor, SteamLobby, UPNetworkManager, VoiceInput, VoicePlayback
- docs: SYSTEM_MAP.md:22 2026-11-28 — Multiplayer and player
- worklog: WORKLOG.md:153 2026-11-28 02:37 (UTC+3) — Turan (Claude Code) — branch multiplayer-fps — Mirror + Steam (480) two-player base | WORKLOG.md:171 2026-11-28 03:20 (UTC+3) — SefaSelim (Claude Code) — branch v0.5-merge — Merge multiplayer-fps; versioned bran
- last commit: 2026-11-28

### SteamLobby — `Assets/Scripts/Multiplayer/SteamLobby.cs` (425 l, ~4646 tok, rank 3.8)
A room over Steam: the host opens a Steam lobby next to its Mirror host, a friend is invited to it, and accepting an invite (or "Join game" in the friends list) joins the lobby and connects to the host's Steam ID through FizzyStea…
- types: SteamLobby (MonoBehaviour), Friend (struct), JoinableFriend (struct) · ns UnderPressure.Multiplayer
- uses: GameFlow, ReturnReason, SteamBootstrap, SteamSettings, UPNetworkManager
- used by: CrewPanel, GameFlow, InviteOverlay, LobbyPanel, MainMenuController, SteamBootstrap, UPNetworkManager
- docs: SYSTEM_MAP.md:22 2026-11-28 — Multiplayer and player | SYSTEM_MAP.md:605 2026-11-29 — Recorded cabin sound (PS1 pack)
- worklog: WORKLOG.md:1576 2026-11-29 08:23 (UTC+3) — SefaSelim (Claude Code) — branch v0.25-main-menu — Main menu, settings, credits; ex | WORKLOG.md:1608 2026-11-29 09:01 (UTC+3) — SefaSelim (Claude Code) — branch v0.25-main-menu — Dimmer full-power cabin light; i | WORKLOG.md:2045 2026-11-29 11:40 (UTC+3) — SefaSelim (Claude Code) — branch v0.30-window-culling — Window culling: top-down pi
- last commit: 2026-12-08

### SteamSettings — `Assets/Scripts/Multiplayer/SteamSettings.cs` (48 l, ~478 tok, rank 24.5)
How the game talks to Steam (Assets/Resources/SteamSettings.asset; defaults when it is missing). Ported from the team's Solark-Pirate project.
- types: SteamSettings (ScriptableObject) · ns UnderPressure.Multiplayer
- used by: SteamBootstrap, SteamLobby · tools/tests: 2
- docs: SYSTEM_MAP.md:22 2026-11-28 — Multiplayer and player
- worklog: WORKLOG.md:153 2026-11-28 02:37 (UTC+3) — Turan (Claude Code) — branch multiplayer-fps — Mirror + Steam (480) two-player base
- last commit: 2026-11-28

### UPNetworkManager — `Assets/Scripts/Multiplayer/UPNetworkManager.cs` (1168 l, ~12814 tok, rank 3.5)
The game's Mirror manager: a lobby of up to four players on the main menu, then a server-driven scene change into the game scene where every connection gets a player at its own start position (MAIN_GDD › Steam sürümü › Lobi ve bağ…
- types: UPNetworkManager (NetworkManager), Bucket (struct) · ns UnderPressure.Multiplayer
- uses: ChatLineMessage, ChatSendMessage, GameFlow, IntroDirector, JoinLobbyMessage, LobbyCountdownMessage, LobbyMember, LobbyStateMessage, OperationCatalog, OperationCompletedMessage, OperationProgress, RequestSpawnMessage +6
- used by: GameFlow, LobbyOperationFolder, LobbyPanel, MainMenuController, SteamLobby, VoiceChatRuntime · tools/tests: 2
- placed: prefabs UPNetwork; SampleScene x1 (Network); MainMenu via UPNetwork; SubmarineV2_Test via UPNetwork
- docs: SYSTEM_MAP.md:22 2026-11-28 — Multiplayer and player | SYSTEM_MAP.md:718 2026-12-08 — 4-player network and main-menu lobby | SYSTEM_MAP.md:741 2026-12-08 — Proximity voice chat | CURRENT_STATE.md:44 2026-11-28 — Two-player Mirror + Steam base, first-person walking | CURRENT_STATE.md:299 2026-11-28 — Opening intro ("PROJECT SILENT")
- worklog: WORKLOG.md:1576 2026-11-29 08:23 (UTC+3) — SefaSelim (Claude Code) — branch v0.25-main-menu — Main menu, settings, credits; ex | WORKLOG.md:2045 2026-11-29 11:40 (UTC+3) — SefaSelim (Claude Code) — branch v0.30-window-culling — Window culling: top-down pi | WORKLOG.md:2689 2026-12-08 19:16 (UTC+3) — Turan (Claude Code) — branch v0.35-turan_dortOyuncuLobi — merge origin/v0.34-mby_op
- last commit: 2026-12-08
