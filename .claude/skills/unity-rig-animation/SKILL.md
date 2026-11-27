---
name: unity-rig-animation
description: "Rig and animation work in crewout, from the Blender/Tripo/Mixamo source file to the networked Animator: FBX export and import, Humanoid/Generic avatars and retargeting, T-pose, bone roll and hand frames, clips (loop, root motion, compression), Animator layers, Avatar Masks and Write Defaults, override controllers, IK (Animation Rigging, OnAnimatorIK), grips and fingers, edit-mode sampling tools, and animation over Mirror. Use for any rig, avatar, animation, pose, grip, IK or 'the arms/hands look wrong' task, and whenever a character or clip is added. Also Turkish: rig, iskelet, kemik, animasyon, avatar, humanoid, T-poz, el/parmak tutuşu, IK, retarget, Blender export, Mixamo, Tripo, animator katmanı, maske."
argument-hint: "[symptom, character, clip or controller]"
user-invocable: true
---

> **crewout override** (read first; `AGENTS.md` and `.claude/docs/crewout-baseline.md` win over this skill):
> - Rig and animation is the part of this project that has broken most often (see `references/crewout-incidents.md`: a whole session of animation work was reverted on 2026-10-24). Diagnose before changing, change one stage at a time, and prove each change with a number or a picture.

# Rig and animation (crewout)

The pipeline has seven stages. Almost every bug lives in exactly one of them, and fixing it in a later stage
(for example IK patching what a bad avatar broke) is what made earlier attempts fight each other.

```
1 source file (Blender / Tripo / Mixamo)  →  2 FBX export  →  3 Unity import (Rig tab, Avatar)  →
4 clip import (loop, root motion, mask, compression)  →  5 Animator (layers, masks, WD, override controllers)  →
6 runtime pose code (IK, Animation Rigging, grips, HandFrame)  →  7 network (what peers and late joiners see)
```

## Step 0 — locate (no repo scan)

- `python3 .claude/project-index/kg.py find <animator|grip|hand|ik|pose|clip ...>` and `kg.py show <Script>`.
  Key nodes: `AnimationLayers` (layer order, said once), `PlayerAnimator`, `NetworkPlayerAnimation` (+`PoseStream`),
  `WeaponAnimator`, `WorkAnimator`, `CarryAnimator`, `CharacterBoneMap` (Generic rigs), `CharacterHands`, `HandFrame`,
  `WeaponHand`, `HeldPose`, `HeavySwingPose`, `CannonHands`/`HelmHands`/`CapstanHands`, `CharacterWeaponMounts`;
  editor: `LocomotionSetup`, `CombatAnimationSetup`, `WeaponAnimationImport`, `WeaponAnimationSetup`, `WeaponClipAnalysis`,
  `WeaponClipPreview`, `HoldStudio`, `FingerTuner`, `HoldPoseCheck`, `WeaponClipCheck`, `ModelSwapperWindow`, `PlayerCharacterSetup`.
- Shared controller: `Assets/ZeftarimAssets/ThirdPerson/Animations/A_Character.controller` (13 layers); each character
  plays it through its own **override controller** (`<character>/…overrideController`).
- Characters: `Assets/Characters/{turtle_final_yedek, shark_final, walrus_final, parrot_final}` (Tripo-rigged FBX,
  Humanoid), clips in `Assets/Animations/**` (Mixamo, Humanoid) and `Assets/Kevin Iglesias/Human Animations` (Humanoid pack, with Avatar Masks).
- Static audit (reads import settings and controllers, about 10 KB of output):
  `python3 .claude/skills/unity-rig-animation/scripts/rig_audit.py [paths] [--controller <path>] [--detail]`.

## Step 1 — which stage is it? (symptom → stage)

| Symptom | Most likely stage | Read |
|---|---|---|
| Arms/shoulders wrong on one character only, all clips | 3 avatar (bind pose not T-pose, wrong bone mapping) | `references/import-avatar-retarget.md` |
| One clip wrong on every character | 3/4 the clip's own avatar (per-clip avatar from a non-T-pose file) or its Generic type | same + `rig_audit.py` |
| Clip does nothing on a character | 4 Generic clip bound to other bone paths (`mixamorig:*`) | `import-avatar-retarget.md` |
| Model lies down / rotated 90° / 100× size | 2 export axes/scale | `references/blender-to-unity.md` |
| Wrist or forearm candy-wraps, hand twisted | 1 bone roll / weights, or 3 twist muscle settings | `blender-to-unity.md`, `import-avatar-retarget.md` |
| Pop at loop seam, sliding feet, body snaps back after a move | 4 loop pose / compression / root motion bake | `references/clips-root-motion-compression.md` |
| Spine frozen, chest detached from hips, legs stop while carrying | 5 mask lets too much through on an Override layer | `references/animator-layers-masks-wd.md` |
| Value or pose "sticks" after leaving a state, snaps to bind pose | 5 Write Defaults mixed in one layer | same |
| Changing one character's clips breaks another | 5 clip put in the shared controller instead of the override | same |
| Hand off the handle, arm fights the clip, elbow flips | 6 IK vs clip ownership, hint, target, order | `references/ik-rigging-hands.md` |
| Weapon angle right on one character, wrong on another | 6 hand frame differs per rig (bone roll) | same (HandFrame) |
| Looks right for the owner, wrong for others or late joiners | 7 network | `references/networked-animation.md` |
| Editor tool shows a different pose than Play Mode; Editor crash while previewing | editor sampling | `references/editor-tools-sampling.md` |

Run `rig_audit.py` on the files involved before touching anything; read `references/crewout-incidents.md` for the
same symptom — most have happened here before, with the fix that worked.

## Step 2 — fix in the right stage

- **Fix at the earliest broken stage.** A bad avatar is fixed in the avatar (or source file), not with IK; a Generic
  clip is re-imported as Humanoid, not compensated in code.
- **One change per attempt**, then verify (step 3). Keep the previous asset recoverable (git) and log importer fields
  old → new in `WORKLOG.md` (`file.fbx.meta › ModelImporter › field (old → new)`).
- **Never** put one character's clips into `A_Character.controller` directly — use that character's override controller
  (`ModelSwapperWindow` depends on it). Layer order is defined once in `AnimationLayers`; change both together.
- Re-running an editor setup (`LocomotionSetup`, `WeaponAnimationSetup`) rewrites the shared controller: list every
  layer/state it changed.
- Server-authoritative timing: gameplay results (hit frame, catch, damage) come from server clocks/state
  (`HeavyBlowClock`, SyncVars), never from a client's Animation Event.

## Step 3 — verify (numbers and pictures, more than one character)

1. `rig_audit.py` on the touched files: no new WARN.
2. In the Editor (Unity MCP or by hand): Avatar Configure shows all required bones green and no "Character not in
   T-Pose"; sample the clip **through a PlayableGraph** on each roster character (not `AnimationClip.SampleAnimation`,
   see `editor-tools-sampling.md`); pictures from the front and the side.
3. Host-check legs that already measure this (`kg.py tests sword grip pose`): e.g. `swordcrew` (4 roster characters
   Humanoid with the layers, palm-to-hilt distance), `combofilm`, `gripshot`, `helmpose`, `spinjump`; `HoldPoseCheck`,
   `WeaponClipCheck` (no weapon inside a body).
4. Two peers for anything networked (`mp-local-test`): owner, other peer, late joiner.
5. Report what could not be checked as NOT ASSESSED (for example the bind pose of an FBX nobody opened).

## Step 4 — record

`WORKLOG.md`: importer fields, avatar source, controller layers/states/masks changed (old → new), checks with
numbers, characters checked. `MAIN_GDD.md` only if what the player sees changes as a design matter.

## References (read only the one the symptom points to)

- `references/blender-to-unity.md` — armature, rest pose, bone roll, weights, FBX export settings, actions/NLA, Rigify, Tripo/Mixamo sources.
- `references/import-avatar-retarget.md` — Rig tab, Humanoid vs Generic, avatar definition, T-pose, mapping, muscles and twist, Optimize Game Objects.
- `references/clips-root-motion-compression.md` — clip import: loop, root motion bake, mirror, masks on clips, compression and foot sliding.
- `references/animator-layers-masks-wd.md` — layers, Override vs Additive, Avatar Masks, Write Defaults, override controllers.
- `references/ik-rigging-hands.md` — Animation Rigging constraints and RigBuilder, OnAnimatorIK, grips, fingers, HandFrame, two-handed items.
- `references/editor-tools-sampling.md` — sampling Humanoid clips in edit mode, AnimationMode, PlayableGraph, HumanPoseHandler, crash-safe previews.
- `references/networked-animation.md` — what to sync with Mirror, triggers, late join, pose streams, hit timing.
- `references/crewout-incidents.md` — every rig/animation failure in WORKLOG.md with cause and fix.
- `references/sources.md` — the documents and articles behind all of the above.
