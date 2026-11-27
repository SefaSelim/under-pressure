# Research notes: gameplay-programmer

Researched 2026-11-05 (web search) for the crewout toolkit pass. Findings are summarised; read the source before quoting a number.

## Findings

- Awaitable is pooled, await once, avoid per-object NextFrameAsync loops at scale; allocations in hot paths are the main risk (Unity programming best practices).
- Unity 6 renames: linearVelocity, linearDamping; FindObjectOfType obsolete.

## What changed in the agent

- Added the crewout banner (points to `.claude/docs/crewout-baseline.md`).
- Added *In crewout* (real paths, systems, rules) and *Craft (researched 2026-11)* sections.

## Sources

- [Unity Manual: Awaitable introduction](https://docs.unity3d.com/6000.5/Documentation/Manual/async-awaitable-introduction.html)
- [Unity 6.3 Manual: programming best practices](https://docs.unity3d.com/Manual/programming-best-practices.html)
- [Unity 6 new-vs-old API migration guide](https://uhiyama-lab.com/en/notes/unity/unity6-api-migration-guide/)
- [Mirror PR #3820 (Unity 6 renames)](https://github.com/MirrorNetworking/Mirror/pull/3820)
