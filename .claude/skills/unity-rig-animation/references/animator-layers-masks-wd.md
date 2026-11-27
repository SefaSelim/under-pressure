# Animator: layers, Avatar Masks, Write Defaults, override controllers

Sources: `sources.md` [U10]-[U14], [O6]-[O8].

## Layers

- **Override** (default): this layer's result replaces the layers below for every bone its mask lets through, in
  proportion to its weight. At weight 1 it *replaces*, it does not blend — a single-frame carry pose on an Override
  layer freezes every bone the mask passes [U11]. (crewout 2026-10-03: the carry pose on an upper-body mask froze the
  spine, chest and neck — "the bodybuilder walk".)
- **Additive**: adds this layer's motion on top; meant for additive clips; additive blending of non-additive clips
  gives "very strange" results [U11].
- **Weight**: crewout drives layer weights from code (`AnimationLayers`, `WeaponAnimator`, `WorkAnimator`,
  `CarryAnimator`); the controller's default weights are mostly 0. Two scripts writing one layer's weight is a bug
  (WORKLOG 2026-10-03 noted it).
- **IK Pass**: required for `OnAnimatorIK` on that layer (Humanoid only) [U12].
- **Sync**: reuse another layer's state machine with different clips; *Timing* balances durations by weight [U11].
- Order matters: later layers win. crewout's order is defined once in `AnimationLayers.Order` (Base, Sit, Grip, Carry,
  WeaponStance, WeaponStanceUpper, Jump, Kick, Work, UpperBody, WeaponAttack, WeaponAttack2); a mask variant layer
  `layer~mask` sits right above its layer (`AnimationLayerOrder.Sort`). Keep the controller and that list identical.

## Avatar Masks

- **Humanoid** body map: Root, Body, Head, Left/Right Arm, Left/Right Hand (fingers), Left/Right Leg, and IK goals for
  hands and feet (whether IK curves are included) [U10].
- **Transform** masks: per bone, from an imported skeleton; for Generic rigs and non-muscle bones (props, tails,
  weapon bones) [U10].
- Kevin Iglesias pack masks, decoded in crewout (WORKLOG 2026-10-03):
  `Human Body Upper Mask` = Body, Head, arms, fingers, hand IK (moves the **spine**);
  `Human Arms Mask` = arms, fingers, hand IK (spine stays with the legs);
  `Human Hands Mask` = fingers only.
  Use the narrowest mask that does the job: a held posture → Arms; a stance that leans → Upper Body; a grip → Hands.
- The mask on a layer is shared by every state on it; a stance that needs a different mask needs its own layer
  (crewout: `WeaponStanceUpper~One Handed Sword`).

## Write Defaults (per state)

Official docs say little; the behaviour below is consistent across community sources [O6]-[O8] — verify on 6000.6:
- WD **on**: when the state plays, every property animated anywhere in the controller but not by this state is written
  back to its default value (the value captured at bind time).
- WD **off**: properties this state does not animate keep their last written value.
- **Mixing on and off within one layer** is the classic cause of values that stick, or of a layer snapping a body
  part to the default pose; choose one per layer. Additive layers and direct blend trees are normally WD on.
- An empty state (no motion) with WD off holds whatever was last written.
- crewout today: Base Layer all on; most upper layers all off; `Grip` and `Carry` have an `Empty` state with WD on and
  the rest off (`rig_audit.py` flags it). It is harmless only while code keeps those layers' weight at 0 whenever
  `Empty` is active.

## Override controllers (per character clips)

- One base controller (`A_Character.controller`), one `AnimatorOverrideController` per character. Overrides are
  keyed by the **base controller's original clip**; a clip added directly to the base controller has no entry until
  the override is updated [U13].
- At runtime use `GetOverrides(list)` → change entries → `ApplyOverrides(list)`; pre-size the list with
  `overridesCount` to avoid allocations; prefer `ApplyOverrides` when changing more than two clips in a frame (the
  string indexer reallocates bindings each call); `clips`/`AnimationClipPair` are deprecated [U13].
  Swapping to an override built from the same base keeps the current state.
- crewout rule: the model swap tool (`ModelSwapperWindow`) relies on overrides; putting one character's clips into the
  shared controller "works today and quietly breaks the next model swap" (WORKLOG 2026-10-03).

## Animator component

- **Update Mode**: Normal (per frame), **Animate Physics** (in the physics step: use for characters standing on
  physics-driven moving ships if they jitter against the deck), Unscaled Time [U14][O9].
- **Culling Mode**: Always Animate, Cull Update Transforms, Cull Completely — remote players off screen can cull, but
  anything whose bones gameplay reads (grips, aim) must keep updating.
- **Apply Root Motion** off for the player (code moves the body).
- `Animator.Rebind()` re-binds after the hierarchy or controller changes (costly; not per frame).
- Unity has announced a new animation system for the Unity 6 cycle that will coexist with Mecanim; nothing to adopt yet [O10].
