# Research notes: lead-programmer

Researched 2026-11-05 (web search) for the crewout toolkit pass. Findings are summarised; read the source before quoting a number.

## Findings

- Unitystation PR acceptance: standards, no new warnings, test by hosting and joining; bugs often appear only with two clients.
- Unity-specific review areas: lifecycle, serialization/prefab overrides, allocations, main-thread access.

## What changed in the agent

- Added the crewout banner (points to `.claude/docs/crewout-baseline.md`).
- Added *In crewout* (real paths, systems, rules) and *Craft (researched 2026-11)* sections.

## Sources

- [Unitystation: development gotchas (PR acceptance, two-client testing)](https://unitystation.github.io/unitystation/development/Development-Gotchas-and-Common-Mistakes)
- [Unity 6.3 Manual: programming best practices](https://docs.unity3d.com/Manual/programming-best-practices.html)
