# Research notes: tools-programmer

Researched 2026-11-05 (web search) for the crewout toolkit pass. Findings are summarised; read the source before quoting a number.

## Findings

- Undo.RecordObject/SerializedObject for undo and prefab overrides; AssetPostprocessor for import settings, idempotent; progress bars for long ops; UI Toolkit vs IMGUI cannot mix in one drawer.

## What changed in the agent

- Added the crewout banner (points to `.claude/docs/crewout-baseline.md`).
- Added *In crewout* (real paths, systems, rules) and *Craft (researched 2026-11)* sections.

## Sources

- [Unity editor extension guide (Undo, SerializedObject, AssetPostprocessor)](https://uhiyama-lab.com/en/notes/unity/unity-editor-extension-guide/)
