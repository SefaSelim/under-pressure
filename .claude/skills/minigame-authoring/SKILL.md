---
name: minigame-authoring
description: Add a new table minigame to the meeting room showcase, from rules engine to docs. Use when a new game or game set goes on the showcase or a table.
---

> **crewout override** (read first; `AGENTS.md` and `.claude/docs/crewout-baseline.md` win over this skill):
> - **Every output names** the design source (`MAIN_GDD.md`), how code was found (`kg.py`), and the proof step (numeric placement check / `PlayerScaling` / host-check leg).
> - The design source is **`MAIN_GDD.md`** (one living GDD, in Turkish). Where this skill reads `design/gdd/<system>.md`, `game-concept.md`, `game-pillars.md` or `systems-index.md`, read the matching `MAIN_GDD.md` section instead (Grep the heading, read that section only) and `PROJECT_CONTEXT.md` for the user's decisions. Where it would create or edit a GDD file, edit `MAIN_GDD.md` per `AGENTS.md` instead: Turkish, the section's status label, *Son güncelleme* from `date` (UTC+3), one *Değişiklik geçmişi* line. Never create `design/gdd/` files and never close an ❓ AÇIK question.
> - Level work follows the `AGENTS.md` level-design flow: read `.claude/agents/level-designer.md` and this skill, inspect the target scene first, plans go to `production/levels/<area>.md`, the main session does the Unity Editor work and checks numerically (downward rays: nothing floats, sinks or clips; several view angles).
> - Combat and encounters: hits are decided on the server, effects drawn on every peer by RPC, enemy health/counts through `PlayerScaling`, a host-check leg per new mechanic.
> - Find code with the project index (`python3 .claude/project-index/kg.py stale`, then `find`/`bug`/`show`), not a repo-wide scan.
> - Every change this skill makes is logged in `WORKLOG.md` (append-only template) before committing.
> - Before step 1, look at the existing games' nodes (`python3 .claude/project-index/kg.py system minigames --brief`) and copy the closest one; after adding scripts, rebuild the index (`python3 .claude/project-index/build.py`).

# Adding a table minigame

Follow the Okey table's pattern. Rules in `AGENTS.md` win over this file. Do not add a game the user has not asked for.

## Steps

1. **Rules engine.** A pure C# assembly with `noEngineReferences: true`, seeded random, no Unity types. Everything a client may do is validated here.
2. **Tests.** An EditMode assembly: rules, scoring, edge cases, and a 1000-game bot simulation that checks nothing is lost and every game ends.
3. **Definition.** A `MinigameDefinition` asset in `Assets/_Minigames/Definitions/`: id, `minigame.<id>` and `minigame.<id>.desc` keys, players. `comingSoon` on until it plays.
4. **Set item.** A `MinigameSet` prefab (Rigidbody Exclude Layers = ShipHull, `handsOnly`, `whenLost` Return), one scene instance under `Ship Items`, `home` = a slot under `MinigameShowcase/Slots`. A locked game is a `ShowcaseLockedBox` instead. Extend `MinigameShowcaseSetup` rather than placing by hand, and check placement numerically.
5. **Table.** Implement `ITableGame` on the game's server component. `TableGameHost` holds the set and does not yet check which game a set belongs to: add that check with the second working set.
6. **Network.** Moves are `[Command(requiresAuthority = false)]`, validated by the engine on the server. Public state in one SyncVar struct with no hidden information. A hand goes by `TargetRpc` to its owner alone. Hidden cards never reach a client by id.
7. **Cases.** Evaluate host, client, late join and disconnect. Scale challenge values through `PlayerScaling` when they should feel the same for any crew size.
8. **Text.** Every string through `Loc.T`, in `tr.json` and `en.json`.
9. **Test.** Add a scenario to `DevTestHook` and run it with the `mp-local-test` skill. Add a leak check: serialise what a client receives and search it for ids it may not see.
10. **Docs.** `RULES_<GAME>.md` with `VARSAYIM:` labels, a `MAIN_GDD.md` section in Turkish with a status label, `Son güncelleme` and `Değişiklik geçmişi`, then `WORKLOG.md`, `CURRENT_STATE.md`, `SYSTEM_MAP.md`.

## Done means

Rules tests and simulation pass, and a two-instance run gives `PASS` on both peers with pictures read. Report anything that did not run as not tested: real Steam and two PCs always are, unless someone tried them.

## Craft (researched 2026-11)

- Level craft (passes, metrics kit, landmarks, leading lines, light pools, composition, atmosphere recipe, pacing chart, dressing density): see *Craft* in `.claude/agents/level-designer.md`.
- Combat readability: every attack telegraphed; attack tokens limit simultaneous attackers; scale counts/health by player count deliberately (more enemies vs more health feel different).
- Narrative: environmental storytelling first; each area advances a small change; keep a codex consistent with world-builder.

Sources: `.claude/docs/research/skills/level-narrative-combat.md`.

**Verdict for the run:** PASS only when the rules tests, the simulation and the `mp-local-test` scenarios each logged success; FAIL names the failing line; a step that did not run (no Editor, MPPM client never launched, log not found) is **NOT ASSESSED** for that step, never PASS.
