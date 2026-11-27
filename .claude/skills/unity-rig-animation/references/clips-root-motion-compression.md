# Clip import: loop, root motion, masks, compression

Sources: `sources.md` [U5], [U9]-[U11], [O3]-[O5].

## Loop

- **Loop Time** repeats the clip; **Loop Pose** blends the end into the start for a seamless loop. Trim so the first
  and last frames match; the clip inspector's loop-match lights show it [U5]. `rig_audit.py` lists looping clips
  without Loop Pose (a pop at the seam unless the frames already match).
- **Cycle Offset** shifts where a loop starts (useful to desync crowds).

## Root motion (per clip: Root Transform Rotation / Position Y / Position XZ)

| Option | Meaning |
|---|---|
| Bake Into Pose | the motion stays in the bones; the GameObject does not move/turn from it |
| not baked | the motion is extracted as root motion (applied only if *Apply Root Motion* is on or `OnAnimatorMove` handles it) |
| Based Upon (rotation) | *Original* (as authored) or *Body Orientation* (keeps the upper body facing forward) |
| Based Upon (Y) | *Original*, *Center of Mass*, *Feet* (Feet keeps feet planted on the ground) |
| Offset | constant correction (e.g. a clip that drifts a few degrees) |

crewout's player controller moves the character itself (no Apply Root Motion for locomotion). So:
- locomotion clips: *In Place* sources, or bake rotation, Y and XZ;
- one-shots (blows, kicks): **bake XZ** (crewout did this on the great sword clips) or the body steps forward and snaps
  back when the clip ends; `rig_audit.py` reports one-shots that keep XZ;
- a Humanoid clip that slowly veers: fix *Root Transform Rotation* Based Upon/Offset, or the root motion node *(community)*.
For Generic clips, root motion needs the *Root node* set on the Rig tab.

## Mirror, Additive reference pose, mask on a clip, curves, events

- **Mirror** swaps left/right on a Humanoid clip (a left-handed swing from a right-handed one).
- **Additive Reference Pose** picks the frame an additive clip is measured against.
- **Mask** on the clip: *Humanoid* body map, *Transform* bones, or *Copy From Other Mask* (a `.mask` asset) [U10].
  Mask at import strips curves for good; a layer mask (Animator) is usually the better place.
- **Curves** expose float curves to the Animator as parameters (e.g. a "GripWeight" curve that fades IK).
- **Events** call functions at a frame. They can be skipped when a clip is sped up or the frame rate drops
  *(community)*, and `normalizedTime` misreports when state speed ≠ 1 *(community)*. Use events for cosmetic work
  only (sounds, dust); gameplay timing comes from code clocks (`HeavyBlowClock`) on the server.

## Compression and foot sliding

- *Animation Compression*: Off, Keyframe Reduction, Optimal (Unity chooses keyframe reduction or dense per curve).
  Rotation/Position/Scale *Error* apply only with reduction/Optimal; a key is removed when the error stays under the
  tolerance (position default 0.5 %) [U9].
- Planted feet slide and hands drift off handles when tolerances are loose. Lower Position/Rotation Error on contact
  clips (walk, run, idle with feet planted, two-handed holds) or turn compression off on those clips; measure drift
  against an uncompressed copy before/after [O3][O4].
- Mixamo: download with *Keyframe Reduction: none* and let Unity compress.
- crewout's character FBXs use Keyframe Reduction with 0.5 errors today (`rig_audit.py --detail`).

## Speed and timing

- A state's *Speed* (or a speed multiplier parameter) changes playback; transitions with *Has Exit Time* leave at a
  normalized time — after a clip set changes, re-check exit times (crewout 2026-10-03: the jump landing cut off at 0.45
  because the times were tuned for another clip set).
