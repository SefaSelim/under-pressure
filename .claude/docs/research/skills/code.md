# Research notes: code skills

Researched 2026-11-05 for the crewout toolkit pass.

Skills: `code-review`, `architecture-decision`, `architecture-review`, `create-architecture`, `create-control-manifest`, `tech-debt`, `security-audit`, `perf-profile`, `team-polish`

## What changed

- A *crewout override* block after the frontmatter: review against the crewout baseline rules; ADRs in Docs/architecture; architecture changes need approval; project index; missing inputs NOT ASSESSED.
- Skill-specific notes: `code-review`, `security-audit`, `perf-profile`.
- A *Craft (researched 2026-11)* section:

  - Review checklist: compiles with no new warnings; hosted and joined (two clients when shared state changes); lifecycle and scene-load safety; serialized field changes keep data (`FormerlySerializedAs`); no per-frame allocations or Find calls; follows the closest mechanic.
  - Performance: budget 16.6 ms at 60 fps, profile builds not the Editor, ProfilerMarker over deep profiling, Profile Analyzer for before/after, overdraw and SRP Batcher compatibility on the GPU side.
  - Security: validate every Command; limit information with interest management; the listen-server host can always cheat.

## Sources

- [Unitystation: development gotchas (PR acceptance, two-client testing)](https://unitystation.github.io/unitystation/development/Development-Gotchas-and-Common-Mistakes)
- [Unity 6.3 Manual: programming best practices](https://docs.unity3d.com/Manual/programming-best-practices.html)
- [Unity: Ultimate guide to profiling Unity games (Unity 6 edition)](https://unity.com/resources/ultimate-guide-to-profiling-unity-games-unity-6)
- [Unity Manual: profiling tools](https://docs.unity3d.com/Manual/performance-profiling-tools.html)
- [Unity: mobile optimization tips part 2 (overdraw, transparency)](https://unity.com/how-to/mobile-game-optimization-tips-part-2)
- [Mirror docs: cheats and anticheats](https://mirror-networking.gitbook.io/docs/security/cheating)
- [Photon Bolt: authoritative server FAQ (co-op and listen-server caveats)](https://doc.photonengine.com/bolt/current/troubleshooting/authoritative-server-faq)
- [Unity Discussions: Render Graph updates in Unity 6.3](https://discussions.unity.com/t/render-graph-updates-in-unity-6-3/1668122)
