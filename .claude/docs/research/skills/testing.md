# Research notes: testing skills

Researched 2026-11-05 for the crewout toolkit pass.

Skills: `qa-plan`, `smoke-check`, `regression-suite`, `soak-test`, `test-evidence-review`, `test-flakiness`, `test-helpers`, `test-setup`, `team-qa`, `bug-report`, `bug-triage`, `playtest-report`, `mp-local-test`

## What changed

- A *crewout override* block after the frontmatter: the existing test layers and where they live; batch-mode -runTests vs an open Editor; no scaffolding unless asked; NOT ASSESSED per layer; project index.
- Skill-specific notes: `smoke-check`, `test-setup`, `bug-report`, `mp-local-test`.
- A *Craft (researched 2026-11)* section:

  - One behaviour per test, Arrange-Act-Assert, `Scenario_Expected` names; seeds and clocks injected; random test order (`-randomOrderSeed`, UTF 1.3.6+) exposes order dependence; test-level retry/repeat for chasing flakes instead of muting.
  - Automated MPPM tests are not reliable yet (Unity staff advise mocking the connection); keep multiplayer coverage in host-check legs plus a manual two-instance run.
  - Performance Testing package (`[Performance]`, `Measure.Frames/Method/ProfilerMarkers`) for hot paths; GameCI v4 if CI is ever approved.
  - Bug reports: steps from a known state, expected vs actual, reproduction rate, build/commit, host/client/late-join role, evidence; severity separate from priority, defined with this game's examples.

## Sources

- [Unity Test Framework 1.5 changelog](https://docs.unity3d.com/Packages/com.unity.test-framework@1.5/changelog/CHANGELOG.html)
- [Unity Test Framework 1.4 manual](https://docs.unity3d.com/Packages/com.unity.test-framework@1.4/manual/manual.html)
- [Unity Discussions: Multiplayer Play Mode and Play Mode tests](https://discussions.unity.com/t/multiplayer-play-mode-and-play-mode-tests/1709503)
- [Unity Discussions: Automated gameplay testing with MPPM](https://discussions.unity.com/t/automated-gameplay-testing-with-multiplayer-play-mode/1626883)
- [Mirror docs: Tests](https://mirror-networking.gitbook.io/docs/general/tests)
- [Unity Performance Testing Extension manual](https://docs.unity3d.com/Packages/com.unity.test-framework.performance@1.2/manual/index.html)
- [GameCI test runner (v4)](https://game.ci/docs/1/github/test-runner)
- [Game Developer: How to report bugs](https://www.gamedeveloper.com/design/how-to-report-bugs)
- [Bugnet: bug reporting best practices for game teams](https://bugnet.io/blog/bug-reporting-best-practices-for-game-teams)
