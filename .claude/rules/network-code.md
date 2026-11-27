---
paths:
  - "src/networking/**"
  - "Assets/**/{Networking,networking,Network,network}/**/*.cs"
  - "Source/**/{Networking,networking,Network,network}/**/*.{h,cpp}"
  - "Assets/Scripts/Multiplayer/**/*.cs"
  - "Assets/Scripts/Environment/{Ship,Buoyancy,ServerShip,Hull,Anchor}*.cs"
  - "Assets/_Okey101/Runtime/**/*.cs"
  - "Assets/_Minigames/**/Runtime/**/*.cs"
---

# Network Code Rules

- Server is AUTHORITATIVE for all gameplay-critical state — never trust the client
- All network messages must be versioned for forward/backward compatibility
- Client predicts locally, reconciles with server — implement rollback for mispredictions
- Handle disconnection and reconnection gracefully; host migration only where the netcode supports it (crewout's Mirror listen server does not: the session ends with the host)
- crewout: Mirror `[Command]` handlers validate ownership, range, rate, state and bounds; late joiners get state from SyncVars/Sync collections, never from one-shot RPCs; a disconnect releases held items, stations and seats on the server
- Rate-limit all network logging to prevent log flooding
- All networked values must specify replication strategy: reliable/unreliable, frequency, interpolation
- Bandwidth budget: define and track per-message-type bandwidth usage
- Security: validate all incoming packet sizes and field ranges
