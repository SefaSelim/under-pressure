# Network manager, lobby, Steam, player scaling (`network-core`)

Index of commit `c5b7879437` (2026-11-28).

SolarkNetworkManager (Mirror NetworkManager subclass: scenes, capacity, late join, spawn), lobby messages, Steam lobby and FizzySteamworks transport, PlayerScaling (1-4 player multipliers, PlayerScaling.Players on the server), InteractionTarget base for all E-interactions, GameFocus.

Docs: SYSTEM_MAP.md#startup-and-dependency-flow (anchor not found) · SYSTEM_MAP.md#network-authority-and-data-contracts (anchor not found) · SYSTEM_MAP.md#scaling-by-player-count-2026-09-22 (anchor not found)

5 scripts, 0 networked, 946 lines.

### InviteOverlay — `Assets/Scripts/Multiplayer/InviteOverlay.cs` (128 l, ~1282 tok, rank 28.2)
A small status line (Steam name, host/connected, players) and the F2 friend invite list.
- types: InviteOverlay (MonoBehaviour) · ns UnderPressure.Multiplayer
- authority: local
- uses: Friend, SteamBootstrap, SteamLobby
- used by: PlayerMotor · tools/tests: 1
- placed: SampleScene x1 (Network)
- docs: SYSTEM_MAP.md:16 2026-11-28 — Multiplayer and player | CURRENT_STATE.md:33 2026-11-28 — Two-player Mirror + Steam base, first-person walking

### SteamBootstrap — `Assets/Scripts/Multiplayer/SteamBootstrap.cs` (192 l, ~1921 tok, rank 70.1)
Starts Steam when the game starts, runs its callbacks every frame and shuts it down at the end. Without a Steam client (or with useSteam off, or the -nosteam switch) it stays off and the game hosts and joins over IP (KCP).
- types: SteamBootstrap (MonoBehaviour) · ns UnderPressure.Multiplayer
- uses: SteamLobby, SteamSettings
- used by: InviteOverlay, PlayerMotor, SteamLobby, UPNetworkManager
- docs: SYSTEM_MAP.md:16 2026-11-28 — Multiplayer and player

### SteamLobby — `Assets/Scripts/Multiplayer/SteamLobby.cs` (356 l, ~3700 tok, rank 72.4)
A room over Steam: the host opens a Steam lobby next to its Mirror host, a friend is invited to it, and accepting an invite (or "Join game" in the friends list) joins the lobby and connects to the host's Steam ID through FizzyStea…
- types: SteamLobby (MonoBehaviour), Friend (struct) · ns UnderPressure.Multiplayer
- uses: SteamBootstrap, SteamSettings, UPNetworkManager
- used by: InviteOverlay, SteamBootstrap, UPNetworkManager
- docs: SYSTEM_MAP.md:16 2026-11-28 — Multiplayer and player

### SteamSettings — `Assets/Scripts/Multiplayer/SteamSettings.cs` (48 l, ~478 tok, rank 477.9)
How the game talks to Steam (Assets/Resources/SteamSettings.asset; defaults when it is missing). Ported from the team's Solark-Pirate project.
- types: SteamSettings (ScriptableObject) · ns UnderPressure.Multiplayer
- used by: SteamBootstrap, SteamLobby · tools/tests: 2
- docs: SYSTEM_MAP.md:16 2026-11-28 — Multiplayer and player

### UPNetworkManager — `Assets/Scripts/Multiplayer/UPNetworkManager.cs` (222 l, ~2112 tok, rank 36.9)
The game's Mirror manager. Two players, one scene (the cabin), no online/offline scenes.
- types: UPNetworkManager (NetworkManager) · ns UnderPressure.Multiplayer
- uses: SteamBootstrap, SteamLobby
- used by: SteamLobby · tools/tests: 1
- placed: SampleScene x1 (Network)
- docs: SYSTEM_MAP.md:16 2026-11-28 — Multiplayer and player | CURRENT_STATE.md:33 2026-11-28 — Two-player Mirror + Steam base, first-person walking
