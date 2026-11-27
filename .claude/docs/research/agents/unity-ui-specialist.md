# Research notes: unity-ui-specialist

Researched 2026-11-05 (web search) for the crewout toolkit pass. Findings are summarised; read the source before quoting a number.

## Findings

- Unity 6000.6 comparison: uGUI recommended for runtime, UI Toolkit alternative, actively developed.
- TMP fallback chains need care at runtime; static fonts avoid build diffs.

## What changed in the agent

- Added the crewout banner (points to `.claude/docs/crewout-baseline.md`).
- Added *In crewout* (real paths, systems, rules) and *Craft (researched 2026-11)* sections.
- Fixed: `Prefer UI Toolkit over UGUI for all new screen-space UI…` → corrected for this project.

## Sources

- [Unity 6000.6 Manual: comparison of UI systems](https://docs.unity.com/en-us/engine/6000.6/manual/uitoolkits/ui-system-compare.md)
- [Unity Discussions: TMP fallback for Chinese/Japanese](https://discussions.unity.com/t/issue-using-the-tmpro-fallback-system-to-render-chinese-or-japanese-w-specific-fonts/837526)
