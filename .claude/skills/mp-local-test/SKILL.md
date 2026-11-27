---
name: mp-local-test
description: Run a two-instance Multiplayer Play Mode test of the Okey table or the minigame showcase on localhost, read both peers' results and pictures. Use when a table game or showcase change needs checking on host and client.
---

> **crewout override** (read first; `AGENTS.md` and `.claude/docs/crewout-baseline.md` win over this skill):
> - **Every output names** which crewout test layer(s) apply — NUnit EditMode (`Assets/Scripts/Multiplayer/Editor/Tests/`, rules `Tests/` asmdefs), host-check legs (`WorldHostCheck` / `*HostCheck`), two-peer `mp-local-test` — and marks every layer it could not run **NOT ASSESSED**.
> - Tests already exist in crewout: NUnit EditMode in `Assets/Scripts/Multiplayer/Editor/Tests/` (no asmdef), `Assets/_Okey101/Tests/`, `Assets/_Minigames/Cards/*/Tests/`; host-check legs (`WorldHostCheck.StartOnly("<leg>")`, `*HostCheck`, `ShipLab.Start("<name>")`); two-instance `DevTestHook` scenarios via `mp-local-test`. List the relevant ones with `python3 .claude/project-index/kg.py tests <topic>`.
> - Batch-mode `Unity -runTests` cannot run while the Editor already has the project open; in a live Editor use the Test Runner window or the Unity MCP test tools (see `mp-local-test` for the traps). A layer that could not run is **NOT ASSESSED** for that layer, never PASS.
> - Do not scaffold `tests/`, `Assets/Tests/` or a CI workflow unless the user asks; results go in the task's `WORKLOG.md` entry.
> - Find code with the project index (`python3 .claude/project-index/kg.py stale`, then `find`/`bug`/`show`), not a repo-wide scan.
> - To find the scenario for a feature: `python3 .claude/project-index/kg.py tests <topic>` lists DevTestHook scenarios and host-check legs.

# Local two-instance test

The main Editor hosts, MPPM Player 2 joins over KCP on localhost. Real Steam and two PCs are not covered: say so in the report.

## Scenarios

`DevTestHook` scenarios, in `Assets/_Okey101/Runtime/Testing/`:

| Scenario | What it does | Log tag |
|---|---|---|
| `physical` | a 101 hand through the real pointer path | `[Okey]` |
| `before` | both sit, two bot seats fill the table | `[Okey]` |
| `late` | the client joins a running game and watches | `[Okey]` |
| `showcase` | take, place, cancel, hold, throw, carrier disconnect | `[Showcase]` |
| `showcaselate` | the client joins with the set on the table | `[Showcase]` |
| `classic` | a whole classic match with rigged deals | `[Classic]` |
| `cards_<game>` | both peers play a card game through the screen's model, bots fill the seats (`pisti`, `blof`, `batak`, `karagorundu`; `blackjack` is off the ship table since 2026-11-07) | `[Cards]` |
| `cards_two_<game>` | the two people alone, bots off (Batak keeps its crew); also opens the guide book | `[Cards]` |
| `cards_leave_<game>` | the client disconnects mid-game, the stand-in crew plays on | `[Cards]` |

## Steps

1. `editor_stop`. If code changed, `recompile`, then wait about 30 s: the MCP link drops during the reload.
2. eval `Okey101.EditorTools.OkeyMpTest.ActivateClient("<scenario>", false)`, wait about 35 s in the background. Needed every run: an old port can stay bound.
3. eval `...ActivateClient("<scenario>")`, and at once run `Assets/_Okey101/Tools~/pass_admin.ps1` in the background with about 100 s more. It passes the client's administrator warning.
4. eval `var s = ...ClientState(); if (s == "Launched") ...Play("<scenario>"); return s;`. Any other state: the run did not start, report that.
5. Wait in the background for the scenario's length (`showcase` about 4 min, `classic` about 3.5 min).
6. Read results from both logs. Host: `Logs/Editor.log`, or `%LOCALAPPDATA%/Unity/Editor/Editor.log` depending on how the Editor was started; check which was written last. Client: `Library/VP/mppm72ee013c/Logs/Editor.log`. Use `tail -c` and grep: the logs get large.
7. Read the pictures in `Temp/okey_mp/<step>_<host|client>.png`, both sides. `Temp` is temporary.
8. `editor_stop`.

## Verdict

- `PASS`: each peer logged its `done, failed 0` line and no `FAIL`, `TIMEOUT` or exception.
- `FAIL`: any `FAIL`, `TIMEOUT` or exception. Name the line.
- `NOT ASSESSED`: a peer has no `done` line, the client never reached `Launched`, or the log could not be found. An empty grep is this, not a pass: say which peer and which log.

## Known traps

- Pass `--project-path` to every `unity` command: with the main Editor busy, the CLI silently picks the MPPM client copy instead. A log line with the same move count as the last run is stale: check its time.
- Never `run_tests` straight after Play Mode with the client still up: the command line locked for good once and the Editor had to be restarted. Deactivate the client first and use `async_tests`.
- After a forced restart Unity shows dialogs (`Administrator Privileges Detected`, `Scene Backup Detected`). Take `Keep Backups`, never `Delete`, and report the `Assets/_Recovery` folder it leaves.
- The second window has no focus: the driver uses `PlayerInteraction.Aim` and `HoldAim`, so these runs do not prove a real key press.
- Hidden information: the audits log each peer's own hand hash. For a new game, check that no card id it may not see reaches a peer.

## Craft (researched 2026-11)

- One behaviour per test, Arrange-Act-Assert, `Scenario_Expected` names; seeds and clocks injected; random test order (`-randomOrderSeed`, UTF 1.3.6+) exposes order dependence; test-level retry/repeat for chasing flakes instead of muting.
- Automated MPPM tests are not reliable yet (Unity staff advise mocking the connection); keep multiplayer coverage in host-check legs plus a manual two-instance run.
- Performance Testing package (`[Performance]`, `Measure.Frames/Method/ProfilerMarkers`) for hot paths; GameCI v4 if CI is ever approved.
- Bug reports: steps from a known state, expected vs actual, reproduction rate, build/commit, host/client/late-join role, evidence; severity separate from priority, defined with this game's examples.

Sources: `.claude/docs/research/skills/testing.md`.
