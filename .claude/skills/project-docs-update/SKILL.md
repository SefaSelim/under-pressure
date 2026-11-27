---
name: project-docs-update
description: "Finish a crewout task's paperwork correctly before committing: WORKLOG.md entry (template, Editor paths old → new), MAIN_GDD.md update in Turkish (section, status label, Son güncelleme from the clock, Değişiklik geçmişi line) only when a mechanic or decision changed, CURRENT_STATE.md and SYSTEM_MAP.md sections, the project index rebuild. Use at the end of every task that changes files. Turkish: worklog, GDD güncelle, dokümantasyon, kayıt."
user-invocable: true
---

> **crewout override** (read first; `AGENTS.md` and `.claude/docs/crewout-baseline.md` win over this skill):
> - `WORKLOG.md` and `MAIN_GDD.md` are append-only in their history parts: never edit or delete someone else's entry.

# Task paperwork (in this order)

## 1. WORKLOG.md — always

Append at the bottom (template at the top of the file):
```
### YYYY-MM-DD HH:MM (UTC+3) — <person> (<tool>) — branch <branch> — <one-line title>
- **Asked (user):** ...
- <what changed>: files; Editor changes as `scene or prefab › GameObject › component › fields (old → new)`
- Rigidbody/collider/physics changes always listed; ProjectSettings and packages listed or "none"
- Checks: legs/tests with PASS/FAIL and numbers; what was NOT tested
- Status: committed | uncommitted | discarded
```
Time from the clock: `TZ=Europe/Istanbul date "+%Y-%m-%d %H:%M"`. Your own entry may be updated in the same task;
others' never.

## 2. MAIN_GDD.md — only when the player experience or a user decision changed

- Write in **Turkish**, as design (what the player does, rules, numbers, keys), not script names.
- Edit the relevant section and its status label: ✅ done · 🟡 partial · ⬜ not started · ❓ AÇIK open question ·
  ⛔ cancelled/shelved · 🧪 test/prototype.
- Update line 3: `**Son güncelleme: YYYY-MM-DD HH:MM (UTC+3)**` from the clock, not guessed.
- Append one line to *Değişiklik geçmişi* at the bottom: `- YYYY-MM-DD HH:MM (UTC+3) — Claude Code (<kişi>) — <ne değişti>`.
- Never close a ❓ AÇIK question by implementation; never create another GDD file.
- Bug fixes and refactors that the player does not experience need no GDD change.

## 3. CURRENT_STATE.md and SYSTEM_MAP.md — when implementation changed

- `CURRENT_STATE.md`: a dated section `## YYYY-MM-DD: <title>` with what now works, what does not, what was not tested.
- `SYSTEM_MAP.md`: new scripts in a `| Script | What it does |` table under a dated section, plus the network authority
  note (who owns the state). Find the right section with `kg.py show <Script>` (it lists existing doc refs).

## 4. Project index — when scripts were added, removed, renamed or re-commented

`python3 .claude/project-index/build.py` then `build.py --check` → FRESH; commit `index/` with the change.

## 5. Report to the user

Scene/Prefab/ProjectSettings changes listed explicitly, manual Editor steps listed, host/client/late-join/disconnect
status stated (AGENTS.md).

## Checklist (all must be true before `git commit`)

- [ ] WORKLOG entry appended, time from the clock, status set
- [ ] MAIN_GDD touched only if the design changed; Son güncelleme + history line if touched
- [ ] CURRENT_STATE / SYSTEM_MAP updated if implementation changed
- [ ] index rebuilt and `--check` FRESH if scripts changed
- [ ] no mass `.meta` churn or `_Recovery` files staged (`git status`)

If a step could not be done (no clock access, the index build failed, a doc was locked by a merge), say **NOT ASSESSED — <step>** in the report instead of ticking it.
