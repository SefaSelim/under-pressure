# IK, Animation Rigging, grips and hands

Sources: `sources.md` [U12], [U15]-[U18], [O11]-[O12].

## Who owns the bone this frame? (decide before writing code)

Evaluation order each frame: Animator state machine and layers → (Humanoid) `OnAnimatorIK` per IK-pass layer →
**Animation Rigging** (RigBuilder's PlayableGraph runs *after* the Animator, constraints applied to the pose) [U15] →
`LateUpdate` scripts → rendering. Anything written in `Update` to a bone is overwritten by the Animator.
For each bone the code touches, name one owner per state. crewout's lesson (2026-10-03): bending the off arm onto a
tool with IK *fought* the work clip; moving the **tool** to fit both hands, with no bone touched, let the clip play
as authored ("the tool moves to the hands, not the arm to the tool"). IK is for when no clip can know the target
(wheel handles, capstan bars, ladder rungs, aim), and it fades out (`× (1 − clipWeight)`) when a clip has the arms.

## Animation Rigging package (crewout uses RigBuilder, MultiAimConstraint …)

- **RigBuilder** on the Animator object lists **Rig** layers; it builds a PlayableGraph when enabled. Adding/removing
  rigs or constraints at runtime needs `RigBuilder.Build()`, which rebuilds the graph and re-binds the Animator —
  expensive: batch changes, never per frame; prefer weights (0..1) and enabling existing constraints [U16].
- Order: rigs run in RigBuilder layer order; constraints inside a rig run in hierarchy order (depth-first
  `GetComponentsInChildren`) — group constraints under parents to control order [U15].
- Constraint data that must read scene values each frame is marked `[SyncSceneToStream]` (replaced the old `sync`
  flag) [U16].
- **Two Bone IK**: Root, Mid, Tip bones; Target (position/rotation weights); **Hint** sets the bend direction (where
  the elbow/knee should point); *Maintain Target Offset* keeps the initial tip-target offset (position/rotation) [U17].
  Retargeting `data.target` at runtime produces "PropertyStreamHandle cannot be resolved" warnings unless the rig is
  rebuilt *(community)* — instead keep fixed target transforms and move them, or parent them to the weapon's grip.
- **Multi-Aim**: rotates a bone to aim at sources (aim axis, up axis, world up, limits, weights) — head/chest/arm aim.
- **Multi-Parent**: follow one of several parents without reparenting (weapon between back mount and hand) [U18].
- **Multi-Rotation/Position**, **Override Transform**, **Damped Transform** (secondary motion: tails, hair, straps),
  **Chain IK** (tails, tentacles), **Twist Correction** (spread forearm twist to twist bones), **Blend Constraint**.
- **Bone Renderer** / Rig effectors to see the rig in the Scene view.

## Animator IK (Humanoid only)

`OnAnimatorIK(layerIndex)` runs right before the Animator's IK solve, once per layer with **IK Pass** on; requires a
Humanoid avatar [U12]. Use `SetIKPosition/Rotation` + `SetIKPositionWeight/RotationWeight` (0..1, how far from the
animated pose toward the goal), `SetIKHintPosition` for elbows/knees, `SetLookAtPosition/Weight` for head/eyes. Drive
weights from an Animator curve or parameter so they fade with the clip. Arm Stretch/Leg Stretch allow small reach.

## Grips, hands, fingers in crewout

- **Item in the hand:** `HeldPose` = offset, turn and scale **against the hand's grip bone** (per item); the body
  pose comes from clips (`Grip` layer with `HandsClosed01` on the Hands mask; `Carry` postures on the Arms mask).
- **Hand frame:** rigs disagree on hand bone axes (bone roll). `HandFrame` derives a rig-independent frame from the
  avatar's T-pose rest rotation (`humanDescription.skeleton`): fingers +X, back +Y, thumb +Z, plus a fist point. Hold
  weapons by this frame, not by the raw bone axes, or a weapon tuned on one character is wrong on the next.
- **Two-handed:** the left hand's own angle (`twoHandRoll`) and grip point (`twoHandGrip`) per weapon; left palm to
  hilt distance is measured by the `swordcrew` leg (1 cm).
- **Stations:** `HelmHands`, `CapstanHands`, `CannonHands` put hands on handles with IK and take new holds hand over hand.
- **Fingers:** `CharacterHands` / `FingerTuner` (close the hand round an item and save it to the prefab);
  `HoldStudio` for hold poses, stances and masks; `HoldPoseCheck` validates every item without Play Mode.
- **Bodies are not human:** a shell or belly pushes weapons and arms through the mesh; `WeaponClipCheck` measures it
  (the automatic blade push-out was switched off on 2026-10-29 because it looked worse — tune poses/muscles instead).

## First person vs third person

crewout uses one rig for both (`CameraTargetRig` rides the head). The arms the camera sees are the body's arms, so a
pose that reads in third person can clip the camera in first person; check both views.
