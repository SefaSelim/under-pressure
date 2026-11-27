# Blender → FBX → Unity (source file and export)

Sources: `sources.md` [B1]-[B9]. Points marked *(community)* come from practitioner guides, not the Blender/Unity manuals;
test them on one model before relying on them.

## Before export (in Blender)

- **Rest pose:** model and armature in a T-pose (arms horizontal, palms down, thumbs forward) is what Unity's Humanoid
  avatar expects; an A-pose rest gives "Character not in T-Pose" and shoulder/arm errors on retarget. Blender can make
  the current pose the new rest pose (*Pose › Apply › Apply Pose as Rest Pose*); re-check weights afterwards.
- **Apply object transforms** on the mesh and armature (*Object › Apply › All Transforms*, Ctrl+A) so Scale is 1 and
  rotation 0 before skinning/export. Non-unit armature scale is a common cause of wrong animation speed and size
  *(community)*. Blender may not apply transforms to objects deeper than two parents *(community)*: keep the
  hierarchy flat (Armature → meshes).
- **Bone roll:** each bone's local Z (roll) defines its twist axis. Inconsistent roll between left and right, or
  between wrist and forearm, shows up as twisted hands and as different "hand frames" per character. *Armature ›
  Bone Roll › Recalculate Roll* (Shift+N, edit mode) with *Global* axis orients each selected bone's Z toward a world
  axis; *Shortest Rotation* keeps |roll| < 90°. Do arms symmetrically (recalculate one side, then symmetrize).
- **Deform bones:** only bones with *Deform* on should influence the mesh and be exported; control/IK/helper bones off
  (*Only Deform Bones* on export). Rigify: only the `DEF-` bones deform, but they sit in separate chains per module,
  which Unity Humanoid rejects; either use a game-ready rig, a converter (e.g. Rigify-To-Unity), or keep Rigify for
  animating and bake onto a clean Unity-friendly skeleton *(community)*.
- **Weights for real-time:** at most 4 influences per vertex (Unity's *Skin Weights: Standard*). Recommended order
  *(community)*: *Limit Total* 4 → *Normalize All* → *Clean* (limit about 0.001, *Keep Single*) → *Normalize All*
  again. Blender manual: Limit Total removes the lowest weights first; Normalize All makes each vertex's deform
  weights sum to 1 (locked groups excepted); Clean removes weights below the limit.
- **Twist:** a wrist that candy-wraps needs a forearm twist bone (or weight spread) in the source; Unity's
  *Lower Arm Twist* muscle setting only redistributes roll across the joints it has [U4].
- **Shape keys** export as blend shapes (Unity *Import BlendShapes*).

## FBX export settings (rigged, animated character)

| Setting | Use | Why |
|---|---|---|
| Limit to | Selected Objects (armature + its meshes) | one character per FBX; several animated objects in one FBX can lose animation *(community)* |
| Object Types | Armature, Mesh | no cameras/lights/empties in character files |
| Apply Scalings | *FBX Units Scale* or *FBX All* — pick one and keep it for every file | *All Local* bakes unit scale into object transforms → scale 100 in Unity *(community)*; guides disagree between the two, so test once and record the choice |
| Forward / Up | -Z Forward, Y Up | Blender is Z-up, Unity Y-up; otherwise the root arrives rotated -90° on X |
| Apply Transform (experimental) | **off** for rigs | guides agree it is unsafe with armatures/parents *(community)* |
| Use Space Transform | on | default |
| Primary / Secondary Bone Axis | Y / X (Blender convention) | bones point along local Y in Blender [B2] |
| Armature FBXNode Type | Null | |
| Only Deform Bones | on | no control/MCH bones in Unity's hierarchy and avatar mapping |
| Add Leaf Bones | **off** | leaf bones are for Maya round-trips and add `_end` bones that clutter the avatar *(community)* |
| Bake Animation | on for animation files | |
| Key All Bones | on | every bone keyed, so missing keys do not fall back to bind pose |
| NLA Strips / All Actions | one method, not both | All Actions bakes *every* action onto every armature (extra clips); NLA Strips exports each un-muted strip as its own take *(community)* |
| Force Start/End Keying | on | |
| Sampling Rate / Simplify | 1.0 / 0 to 1.0 (lower Simplify keeps more keys) | Unity applies its own compression later |

Clip names arrive as `Armature|ActionName` (the take name); rename on import or name actions clearly.

## Unity side of the round trip

- *Model tab:* Scale Factor 1 with *Convert Units* on; **Bake Axis Conversion** moves the -90° X out of the root
  transform into the data so the root reads (0,0,0) [U3]. crewout's character FBXs have it **off** today — changing
  it moves every child transform, so do it only together with re-checking grips and mounts.
- If an extra `Armature` root appears, it is the armature object itself; *Preserve Hierarchy* keeps it. Humanoid
  mapping does not need it, Generic root motion uses it as the *Root node*.

## AI and library sources

- **Tripo** (crewout's current characters, `*_tripoRig.fbx`): Tripo itself says a rig that previews correctly can still
  fail Humanoid mapping because of hierarchy or bone-count differences, and that non-bipeds should be Generic; check the
  avatar mapping by hand (generic bone names make auto-mapping guess) and the bind pose [O1]. A Unity bug (Won't Fix)
  makes Humanoid auto-mapping fail on some FBX files with a skinned mesh [U8]: map by hand when Automap gives up.
- **Mixamo:** *FBX for Unity*, 30 fps, *Keyframe Reduction: none*; first clip *With Skin* (it carries a T-pose bind pose
  to build/compare the avatar), the rest *Without Skin*; *In Place* for code-driven locomotion [O2]. Import as Humanoid
  and point *Avatar Definition* at one shared, verified avatar (`Copy From Other Avatar`).
- **Packs** (Kevin Iglesias Human Animations): Humanoid, ship their own Avatar Masks; their root-motion `[RM]` variants
  are not used because the player controller moves the character.
