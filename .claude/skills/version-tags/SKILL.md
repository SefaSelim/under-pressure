---
name: version-tags
description: "crewout's branch housekeeping from AGENTS.md: turn finished GitHub branches into annotated version tags (vMAJOR.MINOR.PATCH) and delete them, keep only main and the working branch, restore a tag as a branch. Use when starting a new branch, when asked to clean up branches, or to find an old version. Turkish: branch temizliği, tag, sürüm etiketi, eski branch."
user-invocable: true
---

> **crewout override** (read first; `AGENTS.md` and `.claude/docs/crewout-baseline.md` win over this skill):
> - Deleting a GitHub branch affects the whole team: **ask the user first**, and skip any branch someone is still working on.

# Branches → version tags

1. Latest version: `git fetch --prune origin && git tag -l "v*" --sort=-v:refname | head -1`.
2. For each finished branch, in the order they were finished: MINOR+1 if it added/changed a mechanic or content,
   PATCH+1 if only fixes, docs or tooling.
3. Check it is fully contained where it should be (`git branch -r --contains origin/<branch>` or merged into main).
4. With the user's approval, per branch (Git Bash):
   ```bash
   git tag -a VERSION origin/BRANCH -m "VERSION (BRANCH): summary of its changes" && git push origin refs/tags/VERSION && git push origin --delete BRANCH
   ```
5. Update the "Done so far" lines in `AGENTS.md` and log it in `WORKLOG.md`.

- See them: `git tag -n --sort=v:refname`. Restore: `git checkout -b BRANCH VERSION` (+ `git push -u origin BRANCH`).
- Local branches are not touched; delete a local one only when the user says so.
