---
name: unity-yaml-merge
description: "Merge branches that touch Unity scenes, prefabs, controllers and .meta files in crewout without losing anyone's work: UnityYAMLMerge (Smart Merge), object-by-object merges of World.unity, GUID/fileID checks, regenerated .meta files. Use for any git merge/rebase with .unity/.prefab/.asset/.controller conflicts or mass .meta changes. Turkish: merge, çakışma, sahne birleştirme, conflict, meta dosyası."
argument-hint: "[branch to merge]"
user-invocable: true
---

> **crewout override** (read first; `AGENTS.md` and `.claude/docs/crewout-baseline.md` win over this skill):
> - Never resolve a scene conflict by taking one whole side; never rewrite history on someone else's branch; ask before deleting branches.

# Merging Unity YAML in crewout

`World.unity` is about 25 MB of YAML with 16k+ objects; three teams edit it. WORKLOG 2026-11-01 records the merge
that worked: 36 conflict hunks resolved object by object.

## Before merging

- Asset Serialization must be **Force Text** and meta files visible (they are).
- Stash local Editor drift first (`git stash push -m "pre-merge editor drift"`), restore it after.
- Mass `.meta` changes in `git status` (Editor regenerated GUIDs, e.g. 3460 Synty metas): restore them from git
  before merging (`git checkout -- '<path>/*.meta'`); a changed GUID breaks every reference to that asset.

## Smart Merge (UnityYAMLMerge)

Unity ships `UnityYAMLMerge` in the Editor's `Data/Tools`; git config:
```
[merge]
    tool = unityyamlmerge
[mergetool "unityyamlmerge"]
    trustExitCode = false
    cmd = '<Editor>/Data/Tools/UnityYAMLMerge' merge -p "$BASE" "$REMOTE" "$LOCAL" "$MERGED"
```
It merges different objects automatically and leaves only same-object conflicts for a fallback tool. Route `.unity`,
`.prefab`, `.asset`, `.controller` through it; keep `.meta` under plain git (GUID identity) *(guides disagree; plain
git is the safer default)*.

## Object-by-object resolution (what crewout did)

1. Split each side into documents at `--- !u!<classId> &<fileID>`; compare base/ours/theirs per fileID.
2. Object changed on one side only → take that side. New on either side → keep. Deleted by one side and unchanged on
   the other → delete. Changed on both sides → decide per field and **list it** (crewout had one: a rotation).
3. Objects re-created by a tool (new fileIDs for the same thing, e.g. `NetSheet` re-made by the net tool) → keep the
   regenerated ones, drop the stale ones, list both.
4. After the merge: every local reference (`{fileID: N}`) in the merged scene must point at an object that exists;
   open the scene, count missing scripts and missing prefabs (crewout: 0 of 16457), run the relevant host-check legs.
5. Small conflicts in `MAIN_GDD.md`: keep the later *Son güncelleme*, keep both sides' history lines in time order;
   `CURRENT_STATE.md`/`WORKLOG.md`: keep both sides' entries (ours, then theirs).

## Record

`WORKLOG.md`: branches and commits, hunks, how many objects took each side, what was dropped and why, checks after.
Version tags for retired branches follow `AGENTS.md` (`version-tags` skill).

Sources: [Unity Smart Merge (6000.6)](https://docs.unity.com/en-us/engine/6000.6/manual/get-started/project-configuration/version-control/smart-merge),
[UnityYAMLMerge guide](https://7wolves.org/articles/unity-yaml-merge/), [scene merge conflicts in git](https://voxcub.com/articles/unity-scene-merge-conflicts-git.html).
