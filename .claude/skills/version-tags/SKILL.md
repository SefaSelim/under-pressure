---
name: version-tags
description: "Branch naming and housekeeping from AGENTS.md: name every NEW branch vMAJOR.MINOR-short-name (next free version), and turn finished GitHub branches into annotated version tags (vMAJOR.MINOR.0) and delete them, keep only main and the working branch, restore a tag as a branch. Use whenever a branch is created, when asked to clean up branches, or to find an old version. Turkish: yeni branch aç, branch adı, sürüm numarası, branch temizliği, tag, sürüm etiketi, eski branch."
user-invocable: true
---

> **crewout override** (read first; `AGENTS.md` and `.claude/docs/crewout-baseline.md` win over this skill):
> - Deleting a GitHub branch affects the whole team: **ask the user first**, and skip any branch someone is still working on.

# Naming a new branch

1. `git fetch --prune origin && git branch -r && git tag -l "v*" --sort=-v:refname | head -3`
2. Take the highest version used in any branch name or tag (older unnumbered branches: `cabin-lighting` v0.1,
   `multiplayer-fps` v0.2, `underwater-environment` v0.3, `mby-rebuild` v0.4) and add one MINOR
   (`v0.9` → `v0.10`).
3. `git checkout -b vMAJOR.MINOR-short-name` (lowercase, `-` between words), e.g. `v0.6-route-lamps`.
4. Never rename or renumber a branch that is already pushed.

# Branches → version tags

1. Latest version: `git fetch --prune origin && git tag -l "v*" --sort=-v:refname | head -1`.
2. For each finished branch: the tag is its branch version plus `.0` (`v0.5-merge` → `v0.5.0`); older unnumbered
   branches use the versions listed above. Later fixes on the same line raise PATCH.
3. Check it is fully contained where it should be (`git branch -r --contains origin/<branch>` or merged into main).
4. With the user's approval, per branch (Git Bash):
   ```bash
   git tag -a VERSION origin/BRANCH -m "VERSION (BRANCH): summary of its changes" && git push origin refs/tags/VERSION && git push origin --delete BRANCH
   ```
5. Update the "Done so far" lines in `AGENTS.md` and log it in `WORKLOG.md`.

- See them: `git tag -n --sort=v:refname`. Restore: `git checkout -b BRANCH VERSION` (+ `git push -u origin BRANCH`).
- Local branches are not touched; delete a local one only when the user says so.
