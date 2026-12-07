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

## Branches (everyone, every tool) — rules from 2026-12-07

GitHub keeps only `main` (always the latest good state), `v0.32-ps_afterJAM` (the after-jam base) and the
branches someone is working on. Nothing else stays on GitHub or on anyone's computer.

- **Name:** `vMAJOR.MINOR-person_workName`, for example `v0.39-turan_ritimMekanik`, `v0.33-mby_submarineRebuild`.
  ASCII only, no spaces, no Turkish letters; one `_` between the person and the work; the work in camelCase.
- **Person short names:** `mby` (Mahmut Berk Yaman), `sefa` (Sefa Selim Tura), `turan` (Turan Akgün),
  `soner` (Soner Kutlu).
- **Merges get a number too:** `vMAJOR.MINOR-merge_mbySubmarineRebuild+turanRitimMekanik` (the merged works, `+`
  between them, no spaces).
- **The next number** is one MINOR above the highest already used (`v0.9` → `v0.10`). Look first:
  `git fetch --prune origin && git branch -r`. One branch, one number; never rename a pushed branch.
- **No branch every minute:** one branch per piece of work; keep pushing to it until it is merged.
- **After a merge** the merged branches are deleted on GitHub (`git push origin --delete BRANCH`) and everyone
  removes their local copy (`git fetch --prune` and `git branch -D BRANCH`). No version tags are made.
  `main` is moved forward to the merge result.
- History: until 2026-12-07 the old branches (v0.1 … v0.31) were all merged into `v0.32-ps_afterJAM` and deleted.

## Production order after the jam (everyone) — rules from 2026-12-07

The two Steam decks are the roadmap up to 1.0: https://mbyaman.github.io/project-silent-steam/ and
`steam.html` (source: `production/steam-scope/`; the ship, its 6 rooms and 19 systems are in `gemi.html`, list
`SYS`). The game follows their order and shape; small changes are fine, big ones go to the user first.

1. **Order:** submarine (hull, rooms, doors) → each room → the parts of each room's mechanics → maps.
2. **Two gates for every mechanic:**
   - **Gate 1 — rough room (greybox):** a mechanic that lives in a room may be written only after that room's
     rough model (final sizes) is in `Assets/Models/SubmarineV2/`. Capsules and cubes are fine for the parts.
   - **Gate 2 — real model:** a mechanic is not "done" and does not go into the demo until its room and its parts
     have their real 3D model.
   - Systems with no room of their own (networking, 4 players, voice, noise meter, damage) do not wait.
3. **3D request:** whoever writes a mechanic with stand-in parts adds a line under *3D İSTEKLERİ* in
   `PROGRESS_TREE.md`: room, part, size, the points the player touches, moving parts, how many players use it,
   a reference picture if any. The designer (mby) builds from that line.
4. **Progress tree:** `PROGRESS_TREE.md` shows every piece and its state
   (⬜ yok · 🟫 kaba · 🟨 3D bekliyor · 🟩 3D hazır · ✅ bitti) and who holds it.
5. **One owner per room:** every room is its own prefab; one person works on a room prefab or a scene at a time
   and writes their name next to it in `PROGRESS_TREE.md`.

## New submarine art rules (mby + Claude) — rules from 2026-12-07

- **Story look:** a US Navy boat of 1985 stolen by a Soviet crew. American English labels, lamps, dials and
  screens; Russian paper or tape stickers the crew stuck on top (room and module names), half peeling.
  Game first: realism serves the systems and the mood; keep the jam's PS1 mood (post effects, light, palette).
- **Sizes for 4 players** (player capsule 1.75 m × 0.5 m): pressure hull about 5 m across inside, floor about 4 m wide, single deck, rooms about 6 m long,
  hatches between rooms oval, at least 1.0 m wide × 1.9 m high, sill at most 0.1 m and always open; the walkway
  at least 1.4 m wide everywhere; at least 1.2 m clear in front of every station; colliders are simple boxes.
- **Budget (user decision 2026-12-07, replaces the 40k / ~24-material rule):** 80–100k tris per room, no material
  cap; the detail level matches or passes the jam cabin (bevels, hoses, bolts, real 3D text). The PS1/retro look
  comes from the graphics (post effects, light, palette), not from low-poly models. The jam cabin's `UP_*`
  materials and textures (`Assets/Models/Gemi/`) are the shared library: never edit a shared `UP_*` material
  (it would change the jam scene); add a new `UP_` material for a new surface. Real textures, never flat colours.
- **Files:** `.blend` sources are not in git; they live in `C:\Users\Mbyaman\Documents\Blender\project silent\`
  (mby's machine). Only exports go into Unity: `Assets/Models/SubmarineV2/` (FBX, metres, +Z forward on
  import, pivot on the floor), textures in `Assets/Models/SubmarineV2/Textures/`.
- **Assets:** CC0 first (ambientCG, Poly Haven, others), then textures made by us; anything paid goes on the
  *SATIN ALINACAKLAR* list in `PROGRESS_TREE.md` for the user.

## Maps

- The jam map stays: it becomes the demo map and the test room. Each operation (Kaçış, Av, Buz Altı) gets its
  own new map scene and opening cinematic; the main menu gets an operation select. Maps are the levels, puzzles
  are the modules (Keep Talking model).
- The new submarine is built in its own scene (`Assets/Scenes/SubmarineV2_Test.unity`); the jam scene is not
  touched until the team merges them.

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
