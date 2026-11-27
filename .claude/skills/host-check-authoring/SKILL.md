---
name: host-check-authoring
description: "Write, run and read a crewout host-check leg (WorldHostCheck partial or a *HostCheck class) — the Play Mode, server-side automated check the project uses to prove a mechanic works. Use when a fix or feature needs proof, when a bug needs a reproduction, or when asked to 'test it in game'. Turkish: test yaz, host check, leg, oyun içinde dene, doğrula."
argument-hint: "[mechanic or bug to check]"
user-invocable: true
---

> **crewout override** (read first; `AGENTS.md` and `.claude/docs/crewout-baseline.md` win over this skill):
> - A check you have not watched fail is not a check (`.claude/rules/skill-authoring.md`): break the thing once, see FAIL, restore.

# Host-check legs

`WorldHostCheck` (about 60 partial files in `Assets/Scripts/World/Editor/`, 147 legs) starts a Host in Play Mode
(free port via `HostCheckPort`), starts the match (`ServerStartGameForTest`, retried), waits for the world, then runs
the selected legs. Feature checks (`FishingHostCheck`, `MeleeHostCheck`, …) and `ShipLab.Start("<scenario>")` follow
the same idea. Find existing legs first: `python3 .claude/project-index/kg.py tests <topic>`.

## API (WorldHostCheck)

| Call | Does |
|---|---|
| `WorldHostCheck.StartOnly("a,b")` | run only legs `a` and `b` (comma list); `Start()` runs all |
| `if (Leg("name")) yield return MyLeg();` | register a leg in `Run()` (exact name match) |
| `Check(bool ok, string what)` | appends `PASS what` / `FAIL what`; **a FAIL throws and ends the run** |
| `Note(string)` | appends `note ...` (numbers you want in the report) |
| `yield return Wait(seconds)` / `Until(() => cond, timeout)` | editor-time waits that survive Play Mode |
| `player` | the host's `NetworkPlayerController.LocalPlayer` |
| `OpenGround()`, `PlanetFrame.Up/Flatten` | helpers used by legs to stand somewhere sensible on the planet |

Results go to the result file (`ResultPath`) and the Editor log.

## Writing a leg (pattern from `WorldHostCheck.SwordCrew.cs`)

1. New file `WorldHostCheck.<Topic>.cs`, `public static partial class WorldHostCheck`, a header comment that says
   date, branch, what the leg proves, and how to run it alone.
2. `static IEnumerator <Topic>Leg()`; register it in `Run()` with `if (Leg("<topic>")) yield return <Topic>Leg();`
   (or `SessionState.GetString(OnlyKey...) == "<topic>"` for legs that must only run alone).
3. Drive the mechanic **through the real server path** (call the Command or the server method the Command calls),
   spawn other players with `NetworkServer.Spawn` when the check is about others, wait with `Until`, not fixed sleeps.
4. One `Check` per claim, with the measured number in the text: `Check(dist < 0.02f, $"left palm {dist*100:F1} cm from the hilt")`.
5. Clean up what you spawned; leave the scene as found.
6. Watch it fail: temporarily break the condition (or test on the unfixed code), see `FAIL`, restore.

## Running (Unity MCP relay of `com.unity.ai.assistant`, see `unity-editor-mcp`)

- Stop Play Mode first (`Begin` throws otherwise); recompile if code changed and wait for the reload.
- Execute `Solark.World.EditorTools.WorldHostCheck.StartOnly("<leg>")`, wait the leg's length, read the result file /
  Editor log (`tail`, grep `PASS|FAIL|note`).
- No `PASS` lines and no `FAIL` = **NOT ASSESSED** (the run did not start or the log was not found), never PASS.
- Record in `WORKLOG.md`: leg name, PASS/FAIL, the numbers.

## Unit tests instead, when

The logic has no engine dependency (rules, clocks, maths): NUnit EditMode test next to the code
(`Assets/Scripts/Multiplayer/Editor/Tests/`, or a rules assembly's `Tests/`), `Scenario_Expected` names,
Arrange-Act-Assert; `HeavyBlowClockTests` is the model. Two peers: `mp-local-test`.
