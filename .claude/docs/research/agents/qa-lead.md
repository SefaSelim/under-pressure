# Research notes: qa-lead

Researched 2026-11-05 (web search) for the crewout toolkit pass. Findings are summarised; read the source before quoting a number.

## Findings

- Multiplayer automated testing via MPPM is immature (Unity staff); single-process host tests plus manual multi-instance runs are the practical layering.
- Severity vs priority must be separate fields; define severity with game-specific examples to stop recurring disputes.
- GameCI v4 test runner posts results as checks and needs a license secret.

## What changed in the agent

- Added the crewout banner (points to `.claude/docs/crewout-baseline.md`).
- Added *In crewout* (real paths, systems, rules) and *Craft (researched 2026-11)* sections.

## Sources

- [Unity Discussions: Multiplayer Play Mode and Play Mode tests](https://discussions.unity.com/t/multiplayer-play-mode-and-play-mode-tests/1709503)
- [Bugnet: bug reporting best practices for game teams](https://bugnet.io/blog/bug-reporting-best-practices-for-game-teams)
- [Game Developer: How to report bugs](https://www.gamedeveloper.com/design/how-to-report-bugs)
- [GameCI test runner (v4)](https://game.ci/docs/1/github/test-runner)
- [Unity Test Framework 1.5 changelog](https://docs.unity3d.com/Packages/com.unity.test-framework@1.5/changelog/CHANGELOG.html)
