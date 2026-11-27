# Research notes: qa-tester

Researched 2026-11-05 (web search) for the crewout toolkit pass. Findings are summarised; read the source before quoting a number.

## Findings

- UTF 1.5.1 (Feb 2025) became an embedded package; 1.3.6 added `-randomOrderSeed` and test-level retry/repeat; 1.4.x added `[ParametrizedIgnore]`.
- Unity staff discourage automated MPPM tests for now; Mirror's own suite is mostly Edit Mode with `MirrorEditModeTest`/`MirrorPlayModeTest` bases.
- Performance Testing package: `[Performance]`, `Measure.Frames/Method/Scope/ProfilerMarkers/Custom`, results to JSON for comparison.
- Bug report consensus: separate severity and priority, reproduction rate, build number, evidence; define severity with this game's own examples.

## What changed in the agent

- Added the crewout banner (points to `.claude/docs/crewout-baseline.md`).
- Added *In crewout* (real paths, systems, rules) and *Craft (researched 2026-11)* sections.

## Sources

- [Unity Test Framework 1.5 changelog](https://docs.unity3d.com/Packages/com.unity.test-framework@1.5/changelog/CHANGELOG.html)
- [Unity Test Framework 1.4 manual](https://docs.unity3d.com/Packages/com.unity.test-framework@1.4/manual/manual.html)
- [Unity Discussions: Multiplayer Play Mode and Play Mode tests](https://discussions.unity.com/t/multiplayer-play-mode-and-play-mode-tests/1709503)
- [Unity Discussions: Automated gameplay testing with MPPM](https://discussions.unity.com/t/automated-gameplay-testing-with-multiplayer-play-mode/1626883)
- [Mirror docs: Tests](https://mirror-networking.gitbook.io/docs/general/tests)
- [Unity Performance Testing Extension manual](https://docs.unity3d.com/Packages/com.unity.test-framework.performance@1.2/manual/index.html)
- [Game Developer: How to report bugs](https://www.gamedeveloper.com/design/how-to-report-bugs)
- [Bugnet: bug reporting best practices for game teams](https://bugnet.io/blog/bug-reporting-best-practices-for-game-teams)
- [Unitystation: development gotchas (PR acceptance, two-client testing)](https://unitystation.github.io/unitystation/development/Development-Gotchas-and-Common-Mistakes)
