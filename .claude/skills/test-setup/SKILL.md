---
name: test-setup
description: "Scaffold the test framework and CI — tests/ directory, engine test runner, GitHub Actions workflow. Once, before the first sprint."
argument-hint: "[force]"
user-invocable: true
allowed-tools: Read, Glob, Grep, Bash, Write, Bash(bash "*/.claude/skills/test-setup/../../hooks/yaml-helper.sh" resolve_config *)
model: sonnet
---

> **crewout override** (read first; `AGENTS.md` and `.claude/docs/crewout-baseline.md` win over this skill):
> - **Every output names** which crewout test layer(s) apply — NUnit EditMode (`Assets/Scripts/Multiplayer/Editor/Tests/`, rules `Tests/` asmdefs), host-check legs (`WorldHostCheck` / `*HostCheck`), two-peer `mp-local-test` — and marks every layer it could not run **NOT ASSESSED**.
> - Tests already exist in crewout: NUnit EditMode in `Assets/Scripts/Multiplayer/Editor/Tests/` (no asmdef), `Assets/_Okey101/Tests/`, `Assets/_Minigames/Cards/*/Tests/`; host-check legs (`WorldHostCheck.StartOnly("<leg>")`, `*HostCheck`, `ShipLab.Start("<name>")`); two-instance `DevTestHook` scenarios via `mp-local-test`. List the relevant ones with `python3 .claude/project-index/kg.py tests <topic>`.
> - Batch-mode `Unity -runTests` cannot run while the Editor already has the project open; in a live Editor use the Test Runner window or the Unity MCP test tools (see `mp-local-test` for the traps). A layer that could not run is **NOT ASSESSED** for that layer, never PASS.
> - Do not scaffold `tests/`, `Assets/Tests/` or a CI workflow unless the user asks; results go in the task's `WORKLOG.md` entry.
> - Find code with the project index (`python3 .claude/project-index/kg.py stale`, then `find`/`bug`/`show`), not a repo-wide scan.
> - crewout already has a test framework (Unity Test Framework 1.8) and test assemblies; this skill should only add what is missing (for example a PlayMode assembly or a CI workflow) and only when the user asks.

!`bash "${CLAUDE_SKILL_DIR}/../../hooks/yaml-helper.sh" resolve_config --keys automation,workflow,qa.level`

**Automation mode**: Resolve `modes.automation` (`project.local.yaml` →
`project.yaml` → default `collaborative`). Every `AskUserQuestion` call and
every file write follows `.claude/docs/automation-modes.md`
(collaborative asks always · guided major-only · autonomous logs and proceeds;
`automation_always_ask` categories always prompt).

# Test Setup

This skill scaffolds the automated testing infrastructure for the project.
It detects the configured engine, generates the appropriate test runner
configuration, creates the standard directory layout, and wires up CI/CD
so tests run on every push.

Run this once during the Technical Setup phase, before any implementation
begins. A test framework installed at sprint start costs 30 minutes.
A test framework installed at sprint four costs 3 sprints.

**Output:** `tests/` directory structure + `.github/workflows/tests.yml`

---

## Phase 1: Detect Engine and Existing State

**Read `references/1-detect.md` now and follow it** — this phase's steps are in that file, not here. Read it again if the conversation was compacted or resumed during this phase.

## Phase 2: Present Plan

**Read `references/2-plan.md` now and follow it** — this phase's steps are in that file, not here. Read it again if the conversation was compacted or resumed during this phase.

## Phase 3: Create Directory Structure

**Read `references/3-directories.md` now and follow it** — this phase's steps are in that file, not here. Read it again if the conversation was compacted or resumed during this phase.

## Phase 4: Create CI/CD Workflow

**Read `references/4-ci.md` now and follow it** — this phase's steps are in that file, not here. Read it again if the conversation was compacted or resumed during this phase.

## Phase 5: Create Smoke Test Seed

**Read `references/5-smoke-seed.md` now and follow it** — this phase's steps are in that file, not here. Read it again if the conversation was compacted or resumed during this phase.

## Phase 6: Post-Setup Summary

**Read `references/6-summary.md` now and follow it** — this phase's steps are in that file, not here. Read it again if the conversation was compacted or resumed during this phase.

## Collaborative Protocol

- **Never overwrite existing test files** — only create files that are missing.
  If a test runner file exists, leave it as-is.
- **Always ask before creating files** — Phase 2 requires explicit approval.
- **Engine detection is non-negotiable** — if the engine is not configured,
  stop and redirect to `/setup-engine`. Do not guess.
- **`force` flag skips the "already exists" early-exit but never overwrites.**
  It means "create any missing files even if the directory already exists."
- For Unity CI, note that the `UNITY_LICENSE` secret must be configured
  manually. Do not attempt to automate license management.

## Craft (researched 2026-11)

- One behaviour per test, Arrange-Act-Assert, `Scenario_Expected` names; seeds and clocks injected; random test order (`-randomOrderSeed`, UTF 1.3.6+) exposes order dependence; test-level retry/repeat for chasing flakes instead of muting.
- Automated MPPM tests are not reliable yet (Unity staff advise mocking the connection); keep multiplayer coverage in host-check legs plus a manual two-instance run.
- Performance Testing package (`[Performance]`, `Measure.Frames/Method/ProfilerMarkers`) for hot paths; GameCI v4 if CI is ever approved.
- Bug reports: steps from a known state, expected vs actual, reproduction rate, build/commit, host/client/late-join role, evidence; severity separate from priority, defined with this game's examples.

Sources: `.claude/docs/research/skills/testing.md`.
