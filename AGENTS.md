# Project Instructions

This is the Unity project **Under Pressure** (Unity 6000.6.0f1, URP 17.6, Input System). Do not redesign
existing working systems from scratch.

## Before every task

1. Read `MAIN_GDD.md` (the one living Game Design Document, in Turkish) and `PROJECT_CONTEXT.md` (the user's design decisions, in order).
2. Read `CURRENT_STATE.md` (what is actually implemented today).
3. Read the latest entries in `WORKLOG.md` (recent changes, including uncommitted and Unity Editor changes).
4. Do not propose an implementation before inspecting the relevant existing code.
5. **Pick the toolkit helpers first.** Before starting the work, scan `.claude/agents/` and `.claude/skills/`
   (their names and `description` lines) and decide which agent(s) and skill(s) fit the request. Use them
   for the task, and say in one line which ones you chose (or that none fits). Examples:
   - level, layout, dressing, encounter space → `level-rules` skill, `level-designer` agent
     (and the `team-level` skill for a whole new area); placement proof → `level-testing`
     (`placement-fixer` fixes, `level-tester` tests); small props vs gameplay → `prop-gameplay-check`;
   - mechanics and rules → `game-designer` / `systems-designer`; balance → `balance-check`, `economy-designer`;
   - gameplay code → `gameplay-programmer`; Unity APIs → `unity-specialist`; physics → `physics-programmer`;
     networking (if the game gets multiplayer) → `network-programmer`;
   - Editor automation → `unity-editor-mcp`; scene merges → `unity-yaml-merge`; closing paperwork →
     `project-docs-update`; the full list is `.claude/docs/library.md`;
   - rigs, avatars, animation clips, Animator layers/masks, IK → `rigging-animation-specialist` agent and
     `unity-rig-animation` skill;
   - VFX and game feel → `unity-vfx-game-feel` skill; shaders → `unity-shader-specialist`;
   - UI → `ui-programmer` / `unity-ui-specialist`, `ux-design`; audio → `audio-director` / `sound-designer`;
   - bugs → `bug-report`; code review → `code-review`; tests → `qa-tester`, `qa-plan`, `smoke-check`;
   - visual direction → `art-director`; story and text → `narrative-director`, `writer`.
   Agents that only read and write files (such as `level-designer`) produce the plan; the main session does
   the Unity Editor work. The rules in this file still win over anything an agent or skill suggests.

   This step is binding: actually call the chosen agents and skills; do not just name them and plan inline.
   "Work straight through", "no review needed" or "time does not matter" do not waive it. Skip a helper only
   when none fits, and say why in that same line.

Reference as needed: `SYSTEM_MAP.md` (technical map, script index) and `TASKS.md` (GDD gaps and task breakdown).

To find code, a bug's likely files or the doc section for a script, ask the project index first instead of
scanning: `python .claude/project-index/kg.py stale`, then `find` / `bug` / `show` (see
`.claude/skills/project-index/SKILL.md`). Build it with `python .claude/project-index/build.py --full` once
there is project code.

## Working rules

- The GDD (`MAIN_GDD.md`) defines the target design; `CURRENT_STATE.md` defines the current implementation.
- Do not add mechanics that are not in the GDD on your own initiative.
- Do not settle open design decisions by guessing.
- Do not implement shelved or cancelled ideas.
- Do not rewrite working systems outside the task scope.
- Follow the established architecture of the closest existing mechanic. An Editor/project lock is not a reason to substitute a different runtime architecture; preserve the intended prefab/scene pattern and resolve or report the tooling blocker.
- Propose large refactors as separate tasks.
- Implement only the approved scope of each task.
- Explicitly report every Scene, Prefab, and ProjectSettings change.
- List any manual steps the user must perform in the Unity Editor.
- Update the relevant documentation when an implementation is finished.

## Main GDD (mandatory)

- `MAIN_GDD.md` is the project's **only** GDD and it is a living document. It is never versioned as GDD2,
  GDD3 and so on, and no new GDD file is made: the same file is edited.
- **Every task that adds a new mechanic, changes how an existing mechanic works, or records a user design
  decision updates `MAIN_GDD.md` in the same task, before committing:**
  - edit the relevant section (rules, numbers, keys) and its status label (✅ / 🟡 / ⬜ / ❓ / ⛔ / 🧪);
  - set the **Son güncelleme** line at the top to the current date and time (`YYYY-MM-DD HH:MM (UTC+3)`,
    taken from the system clock, not guessed);
  - add one line at the bottom of *Değişiklik geçmişi* (date-time — who — what changed).
- Write it in Turkish, as a design document: what the player does and the rules, not script names.
- An open question (❓ AÇIK) is closed only by a user decision, never by an implementation choice.
- Bug fixes and refactors that do not change what the player experiences do not need a GDD change.

## Work log (mandatory)

- Log **every** change you make in `WORKLOG.md` (code, scenes, prefabs, components, ProjectSettings, packages, docs), in the same task, before committing. Use the template in that file.
- Log local and uncommitted changes too, and mark them `uncommitted`.
- For Unity Editor changes, write `scene or prefab › GameObject › component › fields (old → new)`. Always log Rigidbody, collider, and physics component changes.
- Append only: add your entry at the bottom; never edit or delete other entries.
- When investigating a regression, check `WORKLOG.md` and `git log` before changing code.

## Branch names start with a version (everyone, every tool)

Every new branch name begins with a version number, so the GitHub branch list shows the order branches were
started in: **`vMAJOR.MINOR-short-name`**, for example `v0.5-merge`, `v0.6-route-lamps`.

- **The next number** is one MINOR above the highest version already used in a branch name or a tag. Look first:
  `git fetch --prune origin && git branch -r && git tag -l "v*" --sort=-v:refname | head -3`.
  `v0.9` is followed by `v0.10` (numbers, not decimals).
- `short-name`: lowercase words joined by `-`, saying what the branch is for.
- One branch, one number. Never reuse or renumber a pushed branch; a branch started from another one still gets
  the next free number.
- Branches made before this rule (2026-11-28) keep their names. Their versions, in push order:
  `cabin-lighting` = v0.1, `multiplayer-fps` = v0.2, `underwater-environment` = v0.3, `mby-rebuild` = v0.4.
  `v0.5-merge` is the first branch named this way.
- When a finished branch later becomes a tag (next section), the tag is its version with `.0` added
  (`v0.5-merge` → tag `v0.5.0`); fixes pushed later to the same line raise PATCH (`v0.5.1`).

## Old branches become version tags (GitHub branch list)

GitHub keeps only `main` (the default branch, which cannot be deleted) and the branch being worked on. When a new
branch is started, every older branch on GitHub becomes a **version tag** and is deleted, so the branch list stays
short. Nothing is lost: the tag holds every commit.

- **Version:** the branch's own version from its name plus `.0` (`v0.5-merge` → `v0.5.0`); for the older
  unnumbered branches use the versions listed in the section above. Look at the latest with
  `git tag -l "v*" --sort=-v:refname | head -1`.
- **The tag is annotated** with the branch name and a one-line summary of what it changed, so `git tag -n` reads as
  a changelog.
- It deletes branches on GitHub for the whole team, so ask the user first; leave out any branch someone is still
  working on.
- Run from Git Bash, once per old branch (`BRANCH`, `VERSION` and the summary filled in):

```bash
git fetch --prune origin && git tag -a VERSION origin/BRANCH -m "VERSION (BRANCH): summary of its changes" && git push origin refs/tags/VERSION && git push origin --delete BRANCH
```

- See them: `git tag -n --sort=v:refname`. Bring one back as a branch: `git checkout -b BRANCH VERSION`
  (and `git push -u origin BRANCH` if it should be on GitHub again).
- Local branches are not touched; delete one you no longer need with `git branch -D BRANCH`.

## Claude Code Game Studios toolkit (.claude/)

`.claude/agents/`, `.claude/skills/`, `.claude/rules/`, `.claude/docs/` and `.claude/scripts/` hold the
Claude Code Game Studios toolkit (MIT, `.claude/CCGS-LICENSE`, release 1.1.3), with its Unity reference in
`Docs/engine-reference/unity/` and its config in `project.yaml`. It was brought over from the crewout project,
so some agents and skills still mention crewout systems (Mirror netcode, the ship, islands, the harbor, Steam);
those parts do not apply here unless this project adds the same systems. `.claude/docs/crewout-baseline.md`
(kept under that name because the toolkit links to it) describes **this** project. Use the agents and skills
freely, but this file wins wherever they disagree:

- `MAIN_GDD.md` stays the one GDD. Do not create the toolkit's per-system GDD files (`design/gdd/...`)
  as a second design source; put design decisions in `MAIN_GDD.md`.
- `WORKLOG.md`, `CURRENT_STATE.md` and `SYSTEM_MAP.md` stay the record of changes and state; the
  toolkit's session-state and production files are optional working notes, never a replacement.
- Never settle open design questions or add mechanics because a toolkit skill suggests it.
- The engine is Unity 6000.6 (URP). Ignore the Godot and Unreal specialists.
