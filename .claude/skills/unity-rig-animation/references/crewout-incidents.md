# crewout rig and animation incidents (from WORKLOG.md)

Read the entry by line (Read with offset/limit) for details. Line numbers as of 2026-11-05.

| When (WORKLOG line) | Symptom | Cause | What fixed it / lesson |
|---|---|---|---|
| 2026-10-03 (3889) | carrying a tool: arms swing empty, off arm dragged to the handle | body clips knew nothing about held items; IK added afterwards | carry postures as clips on their own layer; layer order said once (`AnimationLayers`) |
| 2026-10-03 (3977) | "bodybuilder walk", spine frozen while carrying; jump landing cut off | carry pose (single frame, Override, weight 1) on the Upper Body mask also replaced spine/chest/neck; jump state speeds/exit time tuned for another clip set | Arms mask for postures, Hands mask + `HandsClosed01` for grip; speeds 1 and exit 0.85 for the pack's jump |
| 2026-10-03 (4035) | off arm fights the chopping clip | IK pulled the arm off the path the clip drew | move the tool to fit both hands (no bone touched); IK only where no clip knows the target |
| 2026-10-03 (4076) | Mixamo clips wanted back without losing the new structure | clip sets were baked into the shared controller | clip set as a choice (`LocomotionSetup` Original / Pack); per-character clips through the **override controller** only |
| 2026-10-07 (5082) | weapons placed in the editor hang in front of the turtle | `AnimationMode.SampleAnimationClip` put the Humanoid body facing the prefab's back; `StopAnimationMode` in `OnDisable` hit a disposed inspector | sample through a PlayableGraph (`AnimationMode.SamplePlayableGraph`); never stop AnimationMode in `OnDisable` |
| 2026-10-07 (4962, 5142) | new characters (turtle, shark, walrus, parrot) | Tripo-rigged Humanoid FBX baked into one prefab each (bone map, grips, rigs, override controller); turtle imported at scale 0.4 | one prefab per character; a character cannot be swapped at runtime |
| 2026-10-24 (7977) | user rejected a whole session of animation work (movesets, Humanoid clip assignments, grips, clearance, IK prototype) | too many stages changed at once, not accepted visually | everything after one message reverted; this skill's "one stage, one change, prove it" rule |
| 2026-10-28 (8152) | "the rig does not work" for the great sword clips; arms wrong | clips imported **Generic** (bound to `mixamorig` paths the animal rigs lack); then per-clip avatars built from non-T-pose files | re-import Humanoid; *Copy From Other Avatar* = Remy.fbx; root rotation/Y baked, XZ baked on one-shots; clip analysis through PlayableGraph |
| 2026-10-28 (8235) | sword angle in the hand wrong in attacks; snap turn on a blow | raw hand bone axes differ per rig; rotation set directly | `HandFrame` from the avatar's T-pose rest; turn rate limit instead of setting rotation |
| 2026-10-29 (8413) | two-handed weapon left hand wrong | one roll for both hands | per-weapon `twoHandRoll`, left hand's own angle |
| 2026-10-29 (8443) | Unity crashed pressing "add this mask's layer" in Hold Studio | preview Animator still bound to layers the setup had just rebuilt, then `SampleAnimation` → native crash | tear down preview before rebuild, re-create after; track bound layers |
| 2026-10-29 | blade push-out looked worse | automatic clearance fought the pose | switched off; measure with `WeaponClipCheck`, fix poses/muscles |
| 2026-11-22 | grips never sat right on four characters after 11 attempts | four different Tripo skeletons (missing/merged fingers, mixed rolls) patched by code offsets and Hold Studio | CrewRig shared skeleton + `Prop.R/L`; grips authored in Blender, code tuning removed (`production/rig/`) |
| 2026-11-22 | Humanoid clip lost its Prop bone curves | clip import mask had no Prop transforms | write `m_ClipAnimations.transformMask` (CreateFromThisModel) with Prop.R/L |
| 2026-11-22 | re-exported CrewGrip clips played with bodies lying down | single-root FBX folded the Armature -90° X into the root | `preserveHierarchy = true` on the clip importer |
| 2026-11-22 | turtle Prop curves wrong | import globalScale 0.4 scaled the Prop curves | unify import scale to 1 (export compensates; height unchanged) |
| 2026-10-17 | remote crewmates stop and snap under packet loss | reliable pose stream queued behind loss | every pose stream unreliable, sequenced |

Current static state (`rig_audit.py`, 2026-11-05): `A_Character.controller` layers `Grip` and `Carry` mix Write
Defaults (an `Empty` state on, the rest off); many Mixamo animation-only files build their own avatar
(`Assets/Animations/BossMixamo`, `Player/GreatSword`, `Player/Rifle`, `Player/Sword`, `Skeleton`, `Pirate`); two
Generic animation files remain (`Player/GreatSword/X Bot.fbx`, `ZeftarimAssets/.../Swimming To Edge.fbx`).
These are findings to check, not changes made.
