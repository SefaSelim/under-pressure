---
name: version-tags
description: "Branch naming and housekeeping from AGENTS.md (rules of 2026-12-07): name every NEW branch vMAJOR.MINOR-person_workName (next free version, merges numbered too), keep only main, v0.32-ps_afterJAM and active branches on GitHub, delete merged branches (no tags). Use whenever a branch is created, merged or cleaned up. Turkish: yeni branch aç, branch adı, sürüm numarası, branch temizliği, merge adı."
---

> `AGENTS.md` › *Branches* wins over this skill.

# Naming a new branch

1. `git fetch --prune origin && git branch -r`
2. Take the highest `vMAJOR.MINOR` used in any branch name (the old ones went up to v0.31; v0.32 is
   `v0.32-ps_afterJAM`, v0.33 is `v0.33-mby_submarineRebuild`) and add one MINOR (`v0.9` → `v0.10`).
3. `git checkout -b vMAJOR.MINOR-person_workName`
   - person: `mby`, `sefa`, `turan`, `soner`
   - work: camelCase, ASCII, no spaces: `v0.39-turan_ritimMekanik`
   - merge: `v0.40-merge_mbySubmarineRebuild+turanRitimMekanik`
4. Never rename or renumber a branch that is already pushed. One branch per piece of work.

# After a merge

1. Check the merged branch is contained: `git merge-base --is-ancestor origin/BRANCH HEAD`.
2. Move `main` forward to the merge result when it is a good state: `git push origin HEAD:main` (fast-forward only).
3. Delete the merged branches on GitHub — build the list with `git for-each-ref --format='%(refname:lstrip=3)'
   refs/remotes/origin` (no leading spaces) and **never put `main`, `HEAD` or `v0.32-ps_afterJAM` in it**:
   `git push origin --delete BRANCH ...`
4. Everyone: `git fetch --prune` and `git branch -D BRANCH` for their local copies.
5. Log it in `WORKLOG.md`. No version tags are made.
