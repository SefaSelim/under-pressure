# Unity import: Rig tab, Avatar, retargeting

Sources: `sources.md` [U1]-[U8]. Unity manual facts are cited; *(community)* marks forum/guide knowledge.

## Animation Type (Rig tab)

| Type | What it is | Use in crewout |
|---|---|---|
| None | no rig | props |
| Legacy | old `Animation` component | do not use |
| Generic | curves bind to **transform paths** of this rig; needs a *Root node* for root motion | non-bipeds; the old monkey; anything Humanoid cannot map |
| Humanoid | curves become **muscles** through an Avatar, so any Humanoid clip plays on any Humanoid character (retargeting); enables Animator IK and Humanoid masks | the four roster characters and every player clip |

A Generic clip made on Mixamo's rig binds to `mixamorig:*` paths and silently does nothing on a character whose
bones have other names — this is exactly the crewout 2026-10-28 failure. Retargeting needs Humanoid on **both** the
character and the clip. Generic loses built-in look-at/IK [U7].

## Avatar Definition

- *Create From This Model* builds the avatar from this file's skeleton **in its bind pose**.
- *Copy From Other Avatar* reuses an avatar set up on another model with an identical rig — use it for every
  animation-only file of the same source rig (one verified avatar instead of N guesses) [U2].
- A per-clip avatar built from a file whose bind pose is not a clean T-pose retargets with wrong arms/shoulders.
  `rig_audit.py` lists animation files that build their own avatar.

## Configure Avatar (Mapping tab)

- Required bones (green): Hips, spine chain, head, upper/lower arms and legs, hands, feet; Chest is often needed for a
  stable mapping (*community*: add it when Automap fails). Unity occasionally misses bones (fingers especially):
  always check the mapping by hand.
- *Pose* menu: **Sample Bind-Pose**, **Automap**, **Enforce T-Pose**, **Reset**. The recommended order is
  sample bind pose → automap → enforce T-pose, before finalising [U1]. "Character not in T-Pose" with correct bones
  means fix the pose (Enforce T-Pose or rotate bones), not the mapping.
- A-pose sources against T-pose avatars (or the reverse) produce shoulder/arm errors; verify shoulder and upper-arm
  assignments when auto-mapping gives odd rotations *(community)*.

## Muscles & Settings (Additional Settings)

| Setting | Effect |
|---|---|
| Upper Arm Twist / Lower Arm Twist / Upper Leg Twist / Lower Leg Twist (`armTwist`, `foreArmTwist`, `upperLegTwist`, `legTwist`, default 0.5) | how a limb's roll is shared between its two joints; Lower Arm Twist low = hand turns alone (wrist wraps), higher = forearm follows. Typical stylised values 0.2-0.5, tune by eye on a wrist-turn clip [U4] |
| Arm Stretch / Leg Stretch (default 0.05) | how much a limb may lengthen to reach an IK goal [U4] |
| Feet Spacing | minimum distance between the feet |
| Translation DoF (`hasTranslationDoF`) | allows animated translation on Chest, UpperChest, Neck, Upper Legs, Shoulders; costs performance; only if the clips really translate those bones [U4] |
| Per-muscle ranges | limit how far a stylised body (short arms, big belly/shell) may rotate before it clips |

Stylised animals (turtle shell, walrus belly, short arms) clip into themselves with human clips: tighten muscle
ranges and twist values per character before reaching for IK. crewout has `WeaponClipCheck` to measure blades inside
bodies.

## Other Rig/Model options

- **Optimize Game Objects:** removes the bone GameObjects (stored in the Animator); only *Extra Transforms to Expose*
  remain [U2]. crewout's code finds bones (`CharacterBoneMap`, grips, IK targets, Animation Rigging constraints) — keep
  it **off**, or expose every bone code touches.
- **Skin Weights:** Standard (4 bones) is recommended for performance; Custom up to 32 costs more [U2].
- **Scale Factor / Convert Units / Use File Scale / Bake Axis Conversion:** keep every character at the same real-world
  height; turtle uses `globalScale 0.4` today — a later re-export at the right size is cleaner than per-import scaling.
- `HumanDescription.skeleton` holds the avatar's rest pose; crewout's `HandFrame` reads the hand's T-pose rotation from
  it to get a rig-independent hand frame (fingers +X, back +Y, thumb +Z).

## Checklist for a new character

1. Source in T-pose, transforms applied, deform-only, ≤4 weights (see `blender-to-unity.md`).
2. Import Humanoid, *Create From This Model*; Configure: all required bones green, no T-pose warning; fingers mapped.
3. Muscles: twist and ranges tuned on a wrist-turn, a crouch and a two-handed swing.
4. Same height as the others; Bake Axis Conversion decided consistently with the other characters.
5. Character tool (`PlayerCharacterSetup` / `ModelSwapperWindow`): bone map, grips, mounts, override controller.
6. `rig_audit.py Assets/Characters/<name>`; host legs `swordcrew`, `gripshot`; pictures front and side.
