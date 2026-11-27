---
name: project-index
description: "Find where something lives in crewout without scanning the repo: the node index of systems, scripts, Mirror RPCs/SyncVars, prefabs, scenes, doc sections and WORKLOG entries. Use FIRST before grepping Assets/ or reading SYSTEM_MAP.md / WORKLOG.md / CURRENT_STATE.md — when locating code for a task, debugging a bug or regression, onboarding, planning a change, or checking what a script touches. Also: 'nerede', 'hangi script', 'bu hata nereden'."
argument-hint: "[find|bug|show|usedby|where|system|net|tests|stale] [words]"
user-invocable: true
---

> **crewout override** (read first; `AGENTS.md` and `.claude/docs/crewout-baseline.md` win over this skill):
> - **Every answer shows the commands used** (`kg.py stale`, then `find`/`bug`, `show`/`outline`/`sym`, `impact`) and the `file:line` it read.
> - crewout runs this toolkit with no hooks wired (no `.claude/settings.json`) and with the engine pinned in `project.yaml` (`engine:` Unity 6000.6). `AGENTS.md` wins over any toolkit default.

# Project index (token-saving map of the codebase)

The index lives in `.claude/project-index/`. It is generated from the code (`build.py`, stdlib Python,
about 5 s) and committed, so it can be read even where Python is missing. One node per system
(19, from `systems.json`), per project script (738), per project prefab and scene.

A script node holds: one-line purpose (from its `/// <summary>`), types and base classes, partial-class
family, Mirror surface (Commands, ClientRpcs, TargetRpcs, SyncVars, Sync collections, `[Server]`
count), public methods, `Solark/...` menu items, host-check legs and DevTestHook scenarios, the project
types it names (`uses`) and that name it (`used by`, runtime vs tools/tests), the prefabs it is on, the
scene objects it is on (with names), the scenes it reaches through a prefab, the `SYSTEM_MAP.md` /
`CURRENT_STATE.md` / `TASKS.md` sections that mention it (`file:line`), the latest 3 `WORKLOG.md`
entries that name it, and its last commit date.

## Protocol (do this instead of a broad search)

1. **Freshness:** `python3 .claude/project-index/kg.py stale`.
   - `FRESH` → trust the nodes.
   - `NOT FRESH` → the listed files changed since the index commit. Rebuild
     (`python3 .claude/project-index/build.py`) if Python is available; otherwise treat the nodes of the
     listed files as possibly wrong and open those files directly.
   - `NOT ASSESSED` → git or the index is missing; say so and fall back to Grep.
2. **Locate:** pick the command that matches the question.

   | Question | Command |
   |---|---|
   | Where is X done? | `kg.py find <words>` (or `kg.py paths <words>` for paths only) |
   | Why does this bug happen? | `kg.py bug "<symptom in plain words>"` → candidates, doc sections, recent WORKLOG entries, host-check legs |
   | What is this script, what touches it? | `kg.py show <Script>` (`usedby`, `uses` for the edges) |
   | What is on this prefab or scene? | `kg.py where <NetworkPlayer>` |
   | What is the network surface of a feature? | `kg.py net <Script or system id>` |
   | How do I test it? | `kg.py tests <words>` |
   | What does a whole system contain? | `kg.py system <id> --brief`, or read `index/systems/<id>.md` |
   | Overview within a token budget | `kg.py map --budget 1200 [--focus <words or Script>]` (aider-style ranked map) |
   | What is in this file, without reading it? | `kg.py outline <Script>` (signatures, line ranges, attributes) |
   | Read only one method/property | `kg.py sym <Type.Member> --body` (or Read with offset/limit from the outline) |
   | Who calls this? | `kg.py refs <Name> [--in <system>]` (file:line, comments/strings ignored) |
   | What must I retest after changing X? | `kg.py impact <Script>` (dependents, networked ones, tests and legs) |

   Without Python: read `index/ROOT.md` (one screen), then `index/systems/<id>.md` and search it for the
   name (`Grep` in that one file). `index/assets.md` maps prefabs and scenes to scripts.
3. **Read the smallest unit:** outline before file, `sym --body` before a whole class; every result shows its cost
   (`~N tok`) so you can choose. For edits, open the file around the lines `outline`/`sym` gave you.
4. **Read only what the node names:** open the 2-5 files it points to, and the doc sections by
   `file:line` (Read with offset/limit around that line), not the whole doc.
5. **Fall back honestly:** if `find` says `NO MATCH`, use Grep on `Assets/Scripts` and say the index had
   no node for it. The search is keyword-ranked, not semantic: try synonyms and class-name words before
   concluding something does not exist.

## Rules

- Never read `index/nodes.jsonl` directly (about 1.6 MB); it is the query tool's input.
- The index is a map, not the truth: before editing, confirm in the source file. Line numbers in
  `types:` and doc refs are as of the index commit.
- When a task adds, renames or moves scripts, run `build.py` before committing so the committed index
  matches. `build.py --check` exits 1 when the committed index is out of date.
- A new top-level `Assets/` code folder shows up in the build report ("code roots"); a script that no
  system pattern matches lands in the `unassigned` system and is listed by the build — add a pattern to
  `systems.json` rather than leaving it there.
- Log index rebuilds that go into a commit in `WORKLOG.md` like any other change.
