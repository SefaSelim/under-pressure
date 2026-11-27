---
name: mirror-netcode
description: "Build or fix a networked feature in crewout with Mirror 96 (vendored): server-authoritative Commands with validation, SyncVars and hooks, Sync collections, ClientRpc/TargetRpc, spawning and spawnPrefabs, scene objects, ship-relative state, late join, disconnect, PlayerScaling, FizzySteamworks/KCP. Use for any 'make it work in multiplayer', 'client sees it wrong', 'late joiner', 'desync' or new networked station/item/enemy. Turkish: ağ, multiplayer, senkron, istemci, sunucu, geç katılan, kopma, Mirror."
argument-hint: "[feature or bug]"
user-invocable: true
---

> **crewout override** (read first; `AGENTS.md` and `.claude/docs/crewout-baseline.md` win over this skill):
> - Never turn a server-authoritative operation into a client-authoritative one; architecture changes need the user's approval.

# Mirror netcode in crewout

Mirror **96.0.1**, vendored in `Assets/Mirror` (not UPM). One listen-server host (the session ends when the host
leaves — no host migration), clients over KCP (local tests) or FizzySteamworks (Steam). Manager:
`SolarkNetworkManager`. Every networked prefab is registered in the Lobby scene's NetworkManager `spawnPrefabs`
(the `*Setup` editor menus do it — e.g. `SkeletonSetup`).

## Step 1 — copy the closest mechanic

`python3 .claude/project-index/kg.py net <system>` lists every Command/Rpc/SyncVar; `kg.py find <feature>`; then
`kg.py outline <Script>`. Reference patterns in this repo:

| Need | Copy | Shape |
|---|---|---|
| shared scene item anyone can pick up | `CannonBrush`, `FishingRod`, `CarryItem` | root NetworkIdentity, server carrier SyncVar, ship-relative home, server Rigidbody, `[Command(requiresAuthority = false)]` |
| a station one player holds | `ShipHelm` | `CmdTakeHelm/CmdSteer/CmdReleaseHelm(..., NetworkConnectionToClient sender = null)`, SyncVar holder netId, server range check, release on leave/disconnect |
| server state many peers draw | `ShipHullDamage`, `DeckCleanliness` (SyncDictionary) | Sync collection holds the state; late joiners read it in `OnStartClient` |
| high-rate pose | `NetworkPlayerAnimation.PoseStream` | `[Command(channel = Channels.Unreliable)]` + Rpc, sequence number, quantised, ship-relative |
| table game with hidden info | `TableGameHost`, card tables | public state in SyncVars, a hand only by `TargetRpc` to its owner |
| enemy counts by crew size | `PlayerScaling` | `settings.count.Scale(baseCount, PlayerScaling.Players)` on the server |

## Step 2 — authority map (write it before code)

For each piece of state: owner (server / owning client), how it travels (SyncVar, Sync collection, Rpc, TargetRpc),
what a late joiner sees, what happens when its player disconnects.

## Step 3 — rules that prevent the usual bugs

- **Commands:** `[Command(requiresAuthority = false)]` is how shared scene objects accept input (100 uses here);
  add `NetworkConnectionToClient sender = null` — Mirror fills it; a value passed by the caller is ignored. On the host
  the sender can be `null` for calls from the host's own objects (Mirror issue #4058): handle it. **Validate inside every
  Command**: the sender's player exists, is close enough (`ValidPlayer`-style range), is not downed, owns/holds what it
  claims, indices are in bounds, cooldown/rate respected. Reject silently or with a TargetRpc.
- **SyncVars:** hooks take `(old, new)`; on clients the SyncVar state is applied **before** `OnStartClient`, and hooks
  are not called on the server (the host gets them as a client). Do initial drawing in `OnStartClient` from the current
  values, not only in the hook. `syncDirection` is ServerToClient except owner-driven streams (`SyncDirection.ClientToServer`
  is used twice in this repo, deliberately).
- **Sync collections:** `OnChange` (not the legacy `Callback`) fires for changes after you subscribe; the initial
  contents are already there when you subscribe, so read them yourself in `OnStartClient`.
- **Rpcs:** `ClientRpc` is for **events** (a splash, a sound); anything a late joiner must see is a SyncVar/collection.
  A ClientRpc sent in the same frame as `NetworkServer.Spawn` or to an object not spawned on that client gives
  "did not find target for sync message" — spawn first, send state through SyncVars.
- **Spawning:** instantiate on the server → set SyncVars → `NetworkServer.Spawn`; destroy with `NetworkServer.Destroy`.
  The prefab must be in `spawnPrefabs` (assetId); scene objects keep their `sceneId` (do not copy-paste networked
  scene objects between scenes without re-baking ids).
- **Teleports:** `ServerTeleport` on NetworkTransform (22 uses) instead of setting the transform on the server.
- **Time:** `NetworkTime.time` for shared clocks (408 uses); never `Time.time` for something peers compare.
- **Ships move:** positions that must agree on all peers are stored **ship-relative**; physics runs on the server
  (`ServerShipPhysics`) and clients play back (`ShipMotionPlayback`).
- **Disconnect:** `SolarkNetworkManager.OnServerDisconnect` → release helm/stations/seats, drop carried items at the
  player's last ship-relative position, clear carrier SyncVars, hand table seats to bots.
- **Scaling:** health/counts that must feel the same for 1-4 players use a `PlayerScaling` field.

## Step 4 — verify

1. Host-check leg on the server path (`host-check-authoring` skill); `kg.py impact <Script>` lists networked
   dependents and existing legs to rerun.
2. Two peers with `mp-local-test` (host, client, late join, a client leaving mid-action).
3. Real Steam/two PCs are not covered locally: report them NOT ASSESSED.
4. `WORKLOG.md`: authority map summary, prefabs registered, checks.

## Sources (researched 2026-11-05)
Mirror docs: [remote actions](https://mirror-networking.gitbook.io/docs/manual/guides/communications/remote-actions),
[SyncVars](https://mirror-networking.gitbook.io/docs/manual/guides/synchronization/syncvars),
[SyncDictionary](https://mirror-networking.gitbook.io/docs/manual/guides/synchronization/syncdictionary),
[deprecations](https://mirror-networking.gitbook.io/docs/manual/general/deprecations),
[cheating](https://mirror-networking.gitbook.io/docs/security/cheating),
[Network Transform](https://mirror-networking.gitbook.io/docs/manual/components/network-transform),
[2024 changelog](https://mirror-networking.gitbook.io/docs/manual/general/changelog/2024-change-log);
[Mirror #4058 host sender null](https://github.com/MirrorNetworking/Mirror/issues/4058);
[Unitystation SyncVar best practices](https://unitystation.github.io/unitystation/development/SyncVar-Best-Practices-for-Easy-Networking/);
"did not find target" causes: [Unity Discussions](https://forum.unity.com/threads/suggestions-on-troubleshooting-did-not-find-target-for-sync-message.527552).
