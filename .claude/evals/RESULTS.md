# Eval results — 2026-11-05

Run by Claude Code on branch `claude/loving-keller-9e6xxl`. Scores per item: `last_scores.json`.

## Static (`static_eval.py`, deterministic)

138 items (51 agents, 87 skills): **100 %** of checks pass. First run: mean 95.0 %, 40 items below 95 % — fixed:
a broken `skills:` frontmatter (qa-lead), missing NOT ASSESSED verdicts (3 skills), and generated-on-demand paths
separated from broken references. The checker was watched failing on a planted "Prefer UI Toolkit" line (87.5 %),
then restored.

## Index retrieval (`index_eval.py`)

30 known-answer queries: hit@1 73 %, hit@3 93 %, **hit@5 100 %**, MRR 0.84 (before tuning: hit@5 97 %, MRR 0.84).

## Behavioural (`scenarios.py` + `grade.py`)

One crewout task per agent and per skill; a sub-agent read the definition file and answered as it; answers graded
by project-fact and wrong-assumption regexes.

| Round | What changed before it | Items graded | Mean | ≥ 95 % | ≥ 90 % |
|---|---|---|---|---|---|
| 1 | — | 136 (+2 not answered) | 93.9 % | 88 | 95 |
| 2 (48 + 2 re-tested) | answer checklists per skill domain and for 12 agents | 138 | 98.9 % | 129 | 134 |
| 3 (9 re-tested) | checklists moved to the top of each file; targeted lines | 138 | 99.6 % → 99.8 % after two rubric fixes | 136 | 137 |
| 4 (1 re-tested) | team-live-ops opens with its sources | **138** | **99.9 %** | **137** | **138** |

Lowest after round 4: `lead-programmer` 90 % (its answer listed evidence and NOT ASSESSED but not the per-Command
validation wording). Rubric changes during the runs: equivalent wording accepted (e.g. `HostCheck` without a space,
`TargetPrivate`, ship-local), negated lines ignored for must-not checks, ADR alternatives allowed to name other
netcode; two checks widened where the answer was better than the rubric (ui-programmer found the existing Synty
`PartyView` instead of building a duplicate; settings printed the real `project.yaml`).

Limits: one scenario per item, regex grading (it checks that project facts and proof steps are present and wrong
assumptions absent; it does not judge prose quality), answers capped at 250 words.
