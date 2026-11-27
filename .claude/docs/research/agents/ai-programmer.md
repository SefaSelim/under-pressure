# Research notes: ai-programmer

Researched 2026-11-05 (web search) for the crewout toolkit pass. Findings are summarised; read the source before quoting a number.

## Findings

- Telegraphing must make incoming damage readable; projectile telegraphs are usually not animation-based.
- FSMs are ubiquitous; utility AI picks the best action from parameters; Game AI Pro is a free reference.
- AI Navigation 2.0: NavMeshSurface components, runtime BuildNavMesh, NavMeshObstacle carving; a reported runtime-bake skip on 2.0.4.

## What changed in the agent

- Added the crewout banner (points to `.claude/docs/crewout-baseline.md`).
- Added *In crewout* (real paths, systems, rules) and *Craft (researched 2026-11)* sections.

## Sources

- [Game Developer: enemy attacks and telegraphing](https://gamedeveloper.com/design/enemy-attacks-and-telegraphing)
- [UT Austin CS378 lecture: game AI state machines](https://www.cs.utexas.edu/~fussell/courses/cs378/lectures/cs378-12.pdf)
- [Unity Discussions: AI Navigation 2.0.4 on Unity 6](https://discussions.unity.com/t/ai-navigation-2-0-4-on-unity-6000-0-23f1/1549726)
