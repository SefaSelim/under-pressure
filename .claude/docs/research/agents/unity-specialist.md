# Research notes: unity-specialist

Researched 2026-11-05 (web search) for the crewout toolkit pass. Findings are summarised; read the source before quoting a number.

## Findings

- Unity 6 renames confirmed by Mirror PR #3820 and by this repo compiling with them.
- Awaitable guidance; programming best practices on allocations and Update counts.
- uGUI recommended for runtime UI in 6000.6.

## What changed in the agent

- Added the crewout banner (points to `.claude/docs/crewout-baseline.md`).
- Added *In crewout* (real paths, systems, rules) and *Craft (researched 2026-11)* sections.
- Fixed: `Never use `Find()`, `FindObjectOfType()`, or `SendMessage()` in production code — inject d…` → corrected for this project.

## Sources

- [Mirror PR #3820 (Unity 6 renames)](https://github.com/MirrorNetworking/Mirror/pull/3820)
- [Unity 6 new-vs-old API migration guide](https://uhiyama-lab.com/en/notes/unity/unity6-api-migration-guide/)
- [Unity Manual: Awaitable introduction](https://docs.unity3d.com/6000.5/Documentation/Manual/async-awaitable-introduction.html)
- [Unity 6.3 Manual: programming best practices](https://docs.unity3d.com/Manual/programming-best-practices.html)
- [Unity 6000.6 Manual: comparison of UI systems](https://docs.unity.com/en-us/engine/6000.6/manual/uitoolkits/ui-system-compare.md)
- [Unity Discussions: Render Graph updates in Unity 6.3](https://discussions.unity.com/t/render-graph-updates-in-unity-6-3/1668122)
