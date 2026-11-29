# Network manager, lobby, Steam, player scaling (`network-core`)

Index of commit `393352caba` (2026-11-29).

SolarkNetworkManager (Mirror NetworkManager subclass: scenes, capacity, late join, spawn), lobby messages, Steam lobby and FizzySteamworks transport, PlayerScaling (1-4 player multipliers, PlayerScaling.Players on the server), InteractionTarget base for all E-interactions, GameFocus.

Docs: SYSTEM_MAP.md#startup-and-dependency-flow (anchor not found) · SYSTEM_MAP.md#network-authority-and-data-contracts (anchor not found) · SYSTEM_MAP.md#scaling-by-player-count-2026-09-22 (anchor not found)

5 scripts, 0 networked, 1020 lines.

### InviteOverlay — `Assets/Scripts/Multiplayer/InviteOverlay.cs` (128 l, ~1329 tok, rank 2.5)
The F2 friend invite list (fallback when the crew terminal cannot open); the old status line at the top is gone.
- types: InviteOverlay (MonoBehaviour) · ns UnderPressure.Multiplayer
- authority: local
- uses: CrewPanel, Friend, Mode, Screen, SteamBootstrap, SteamLobby
- used by: CabinHandwheel, EndingRun, PeriscopePresenter, PlayerMotor, StationInteractor, TutorialPresenter · tools/tests: 1
- placed: SampleScene x1 (Network)
- docs: SYSTEM_MAP.md:22 2026-11-28 — Multiplayer and player | CURRENT_STATE.md:44 2026-11-28 — Two-player Mirror + Steam base, first-person walking
- worklog: WORKLOG.md:1608 2026-11-29 09:01 (UTC+3) — SefaSelim (Claude Code) — branch v0.25-main-menu — Dimmer full-power cabin light; i | WORKLOG.md:1789 2026-11-29 05:08 (UTC+3) — Turan (Claude Code) — branch v0.23-ps1-sound — Victory finale "Güvenli sular" | WORKLOG.md:1893 2026-11-29 10:01 (UTC+3) — SefaSelim (Claude Code) — branch v0.28-merge — No top status line; intro and tutori
- last commit: 2026-11-29

### SteamBootstrap — `Assets/Scripts/Multiplayer/SteamBootstrap.cs` (192 l, ~1921 tok, rank 4.4)
Starts Steam when the game starts, runs its callbacks every frame and shuts it down at the end. Without a Steam client (or with useSteam off, or the -nosteam switch) it stays off and the game hosts and joins over IP (KCP).
- types: SteamBootstrap (MonoBehaviour) · ns UnderPressure.Multiplayer
- uses: SteamLobby, SteamSettings
- used by: CrewPanel, InviteOverlay, MainMenuController, PeriscopePresenter, PlayerMotor, StationInteractor, SteamLobby, UPNetworkManager
- docs: SYSTEM_MAP.md:22 2026-11-28 — Multiplayer and player
- worklog: WORKLOG.md:153 2026-11-28 02:37 (UTC+3) — Turan (Claude Code) — branch multiplayer-fps — Mirror + Steam (480) two-player base | WORKLOG.md:171 2026-11-28 03:20 (UTC+3) — SefaSelim (Claude Code) — branch v0.5-merge — Merge multiplayer-fps; versioned bran
- last commit: 2026-11-28

### SteamLobby — `Assets/Scripts/Multiplayer/SteamLobby.cs` (400 l, ~4229 tok, rank 5.0)
A room over Steam: the host opens a Steam lobby next to its Mirror host, a friend is invited to it, and accepting an invite (or "Join game" in the friends list) joins the lobby and connects to the host's Steam ID through FizzyStea…
- types: SteamLobby (MonoBehaviour), Friend (struct), JoinableFriend (struct) · ns UnderPressure.Multiplayer
- uses: GameFlow, SteamBootstrap, SteamSettings, UPNetworkManager
- used by: CrewPanel, GameFlow, InviteOverlay, MainMenuController, SteamBootstrap, UPNetworkManager
- docs: SYSTEM_MAP.md:22 2026-11-28 — Multiplayer and player | SYSTEM_MAP.md:605 2026-11-29 — Recorded cabin sound (PS1 pack)
- worklog: WORKLOG.md:171 2026-11-28 03:20 (UTC+3) — SefaSelim (Claude Code) — branch v0.5-merge — Merge multiplayer-fps; versioned bran | WORKLOG.md:1576 2026-11-29 08:23 (UTC+3) — SefaSelim (Claude Code) — branch v0.25-main-menu — Main menu, settings, credits; ex | WORKLOG.md:1608 2026-11-29 09:01 (UTC+3) — SefaSelim (Claude Code) — branch v0.25-main-menu — Dimmer full-power cabin light; i
- last commit: 2026-11-29

### SteamSettings — `Assets/Scripts/Multiplayer/SteamSettings.cs` (48 l, ~478 tok, rank 30.4)
How the game talks to Steam (Assets/Resources/SteamSettings.asset; defaults when it is missing). Ported from the team's Solark-Pirate project.
- types: SteamSettings (ScriptableObject) · ns UnderPressure.Multiplayer
- used by: SteamBootstrap, SteamLobby · tools/tests: 2
- docs: SYSTEM_MAP.md:22 2026-11-28 — Multiplayer and player
- worklog: WORKLOG.md:153 2026-11-28 02:37 (UTC+3) — Turan (Claude Code) — branch multiplayer-fps — Mirror + Steam (480) two-player base
- last commit: 2026-11-28

### UPNetworkManager — `Assets/Scripts/Multiplayer/UPNetworkManager.cs` (252 l, ~2553 tok, rank 2.3)
The game's Mirror manager. Two players, one scene (the cabin), no online/offline scenes.
- types: UPNetworkManager (NetworkManager) · ns UnderPressure.Multiplayer
- uses: GameFlow, IntroDirector, ReturnReason, SteamBootstrap, SteamLobby
- used by: SteamLobby · tools/tests: 1
- placed: SampleScene x1 (Network)
- docs: SYSTEM_MAP.md:22 2026-11-28 — Multiplayer and player | SYSTEM_MAP.md:334 2026-11-28 — Oxygen pressure station (code) | SYSTEM_MAP.md:365 2026-11-28 — Opening intro | CURRENT_STATE.md:44 2026-11-28 — Two-player Mirror + Steam base, first-person walking | CURRENT_STATE.md:299 2026-11-28 — Opening intro ("PROJECT SILENT")
- worklog: WORKLOG.md:785 2026-11-28 13:33 (UTC+3) — Turan (Claude Code) — branch v0.10-helm-wires — Oxygen pressure station works (code | WORKLOG.md:842 2026-11-28 14:25 (UTC+3) — Turan (Claude Code) — branch v0.14-intro — Opening intro "PROJECT SILENT" | WORKLOG.md:1576 2026-11-29 08:23 (UTC+3) — SefaSelim (Claude Code) — branch v0.25-main-menu — Main menu, settings, credits; ex
- last commit: 2026-11-29
