# Research notes: technical-artist

Researched 2026-11-05 (web search) for the crewout toolkit pass. Findings are summarised; read the source before quoting a number.

## Findings

- Transparent overdraw and Opaque Texture bandwidth are top GPU costs (Unity mobile tips); SRP Batcher vs instancing trade-off; GPU Resident Drawer in Unity 6.
- Render Graph is default from 6.3; Compatibility Mode behind URP_COMPATIBILITY_MODE.

## What changed in the agent

- Added the crewout banner (points to `.claude/docs/crewout-baseline.md`).
- Added *In crewout* (real paths, systems, rules) and *Craft (researched 2026-11)* sections.

## Sources

- [Unity: mobile optimization tips part 2 (overdraw, transparency)](https://unity.com/how-to/mobile-game-optimization-tips-part-2)
- [Unity Manual: GPU Resident Drawer](https://docs.unity3d.com/6/Documentation/Manual/urp/gpu-resident-drawer.html)
- [Unity Manual: URP Asset](https://docs.unity3d.com/6/Documentation/Manual/urp/universalrp-asset.html)
- [Unity Discussions: Render Graph updates in Unity 6.3](https://discussions.unity.com/t/render-graph-updates-in-unity-6-3/1668122)
- [Unity Manual: write a render pass with Render Graph](https://docs.unity3d.com/Manual/urp/render-graph-write-render-pass.html)
- [Unity editor extension guide (Undo, SerializedObject, AssetPostprocessor)](https://uhiyama-lab.com/en/notes/unity/unity-editor-extension-guide/)
