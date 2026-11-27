# Toolkit evals

How the agents, skills and project index are measured. All scripts are standard-library Python.

| Script | What it measures | Run |
|---|---|---|
| `static_eval.py` | Every agent and skill file against crewout's rules: frontmatter, crewout banner/override, no project-wrong advice (NGO, runtime UI Toolkit, `rb.velocity`, host migration, lowercase `docs/`, "uGUI deprecated"), referenced paths and preloaded skills exist, gating verdicts have NOT ASSESSED. Deterministic. | `python3 .claude/evals/static_eval.py` (exit 1 if any item < 95 %) |
| `index_eval.py` | Retrieval accuracy of `kg.py find` on 30 questions with known answers (hit@1/3/5, MRR). | `python3 .claude/evals/index_eval.py` |
| `scenarios.py` + `grade.py` | Behaviour: one realistic crewout task per agent and per skill; a sub-agent answers *as* that agent/skill (it reads the definition file); answers are graded by regex groups for what must appear (project facts) and what must not (wrong-project assumptions). | write answers to `<dir>/<agent|skill>-<name>.md`, then `python3 .claude/evals/grade.py <dir> --threshold 95` |

Behavioural runs cost model tokens, so they are run on demand (after changing many agents/skills), not on every
commit. A missing answer file is NOT ASSESSED, never a pass. Results of each run are recorded in `WORKLOG.md`.

Rubric rules: a check must be something the user would call wrong if missing (a project fact, a required proof step),
and accept equivalent wording; checks are never loosened to make a specific answer pass without that being true.
