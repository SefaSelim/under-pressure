# Research notes: network-programmer

Researched 2026-11-05 (web search) for the crewout toolkit pass. Findings are summarised; read the source before quoting a number.

## Findings

- SyncVar hooks fire for late-joining clients (forum, version-dependent; check the changelog).
- Custom interest management must call RebuildAll(); Match/Team IM overhauled in 2024; SyncVar supports arrays (2024).
- NetworkTransform Reliable vs Unreliable trade-off; ServerTeleport added 2024; Unity 6 compatible since 2024-10.
- Mirror lag compensation V1 exists, aimed at shooters.
- Validate inputs inside every [Command]; server authority is Mirror's default.

## What changed in the agent

- Added the crewout banner (points to `.claude/docs/crewout-baseline.md`).
- Added *In crewout* (real paths, systems, rules) and *Craft (researched 2026-11)* sections.
- Fixed: `Network code must handle disconnection, reconnection, and migration gracefully…` → corrected for this project.

## Sources

- [Unity Discussions: Mirror's SyncVar behaviour (late join hooks)](https://discussions.unity.com/t/mirrors-syncvar-behavior/825311)
- [Mirror docs: custom interest management](https://mirror-networking.gitbook.io/docs/manual/interest-management/custom)
- [Mirror 2024 change log](https://mirror-networking.gitbook.io/docs/manual/general/changelog/2024-change-log)
- [Mirror docs: Network Transform](https://mirror-networking.gitbook.io/docs/manual/components/network-transform)
- [Mirror docs: lag compensation](https://mirror-networking.gitbook.io/docs/manual/general/lag-compensation)
- [Mirror docs: attributes](https://mirror-networking.gitbook.io/docs/manual/guides/attributes)
- [Mirror docs: cheats and anticheats](https://mirror-networking.gitbook.io/docs/security/cheating)
