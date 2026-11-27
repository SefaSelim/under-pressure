---
name: steam-integration
description: "Steam in crewout: Steamworks.NET (com.rlabrecque.steamworks.net), FizzySteamworks transport for Mirror, lobbies and friend joins (SteamJoinPanel), steam_appid.txt, names, testing without two Steam accounts (KCP, SteamLikeTransport), and what local tests cannot cover. Use for join/lobby/Steam bugs, build/Steam setup, or Steam-only behaviour. Turkish: Steam, lobi, arkadaş katıl, KATIL, steam bağlantısı."
user-invocable: true
---

> **crewout override** (read first; `AGENTS.md` and `.claude/docs/crewout-baseline.md` win over this skill):
> - Real Steam with two PCs is never covered by local tests: report it NOT ASSESSED unless the user ran it.

# Steam in crewout

- **Packages:** Steamworks.NET 2024.8.0 (git UPM) and FizzySteamworks (vendored under Mirror transports,
  `FizzySteamworks.asmdef`). Steamworks.NET does not initialise Steam for you: the project's Steam code
  (`Assets/Scripts/Multiplayer/Steam/`: `SteamBootstrap` init, `SteamLobby`, `SteamJoinPanel`, `SteamInvitePanel`) owns
  init, lobby and names; `kg.py outline SteamLobby` before reading it.
- **App id:** `steam_appid.txt` at the project root (and next to the built exe) for development; Steam must be
  running. A test app id (480) is a grey area — use the project's own id.
- **Transport:** KCP for local/Editor tests, FizzySteamworks for players; the host's SteamID is the address. Join flow
  goes through Steam lobbies (`SteamJoinPanel`: friends in a Crew Out room of the same version, KATIL joins).
- **Without Steam:** `SteamLikeTransport` (dev tool in `Multiplayer/Testing`) simulates Steam-like latency/loss for
  local tests; MPPM two-instance runs use KCP (`mp-local-test`).
- **Known history:** 2026-10-16/17 (branch sefa-steam-netfix): late-join drift, item release, and every pose stream
  made unreliable to survive Steam packet behaviour — read `SYSTEM_MAP.md` sections "Steam networking" (find with
  `kg.py bug steam join`).

## Checklist for a Steam change

1. Works in Editor over KCP (host + client, late join, disconnect).
2. Works under `SteamLikeTransport` with loss/latency.
3. Build: `steam_appid.txt` present, Steam overlay/names OK, versions must match for lobby visibility.
4. Two machines on Steam (user) — otherwise NOT ASSESSED.

Sources: [FizzySteamworks (Mirror docs)](https://mirror-networking.gitbook.io/docs/manual/transports/fizzysteamworks-transport),
[FizzySteamworks repo](https://github.com/Chykary/FizzySteamworks/).
