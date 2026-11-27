# Research notes: security-engineer

Researched 2026-11-05 (web search) for the crewout toolkit pass. Findings are summarised; read the source before quoting a number.

## Findings

- Mirror: validate client input inside each [Command]; server-authoritative by default; use interest management/SyncMode to limit info.
- Photon FAQ: for co-op, the host in a listen server can bypass authority — authority protects other players.
- Unity services with analytics require an opt-out choice (community-quoted Unity guidance).

## What changed in the agent

- Added the crewout banner (points to `.claude/docs/crewout-baseline.md`).
- Added *In crewout* (real paths, systems, rules) and *Craft (researched 2026-11)* sections.

## Sources

- [Mirror docs: cheats and anticheats](https://mirror-networking.gitbook.io/docs/security/cheating)
- [Mirror docs: cheat protection stages](https://mirror-networking.gitbook.io/docs/security/cheat-protection-stages)
- [Photon Bolt: authoritative server FAQ (co-op and listen-server caveats)](https://doc.photonengine.com/bolt/current/troubleshooting/authoritative-server-faq)
- [itch.io thread quoting Unity's data-privacy opt-out requirement](https://itch.io/post/837752)
