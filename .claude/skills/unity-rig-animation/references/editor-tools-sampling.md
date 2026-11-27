# Editor tools: sampling poses without Play Mode

Sources: `sources.md` [U19]-[U22], [O13]-[O14].

## Sample through the Animator, not with SampleAnimation

- `AnimationClip.SampleAnimation(go, t)` writes the clip's curves directly. On Humanoid it needs both clip and avatar
  Humanoid, an active Animator overwrites it afterwards, and its root/hips handling differs from Mecanim's
  *(community)*. crewout saw both problems: `AnimationMode.SampleAnimationClip` placed a Humanoid idle "facing the
  prefab's back" (2026-10-07), and `SampleAnimation` "did not reproduce" the Humanoid pose in clip analysis
  (2026-10-28).
- **Use a PlayableGraph**, which evaluates the clip as the Animator does (retargeting, root handling):
  ```csharp
  var graph = PlayableGraph.Create("Preview");
  var output = AnimationPlayableOutput.Create(graph, "Out", animator);
  var clip = AnimationClipPlayable.Create(graph, animationClip);
  clip.SetApplyFootIK(false);
  output.SetSourcePlayable(clip);
  AnimationMode.StartAnimationMode();          // Editor: changes revert when sampling ends
  AnimationMode.BeginSampling();
  AnimationMode.SamplePlayableGraph(graph, 0, time);
  AnimationMode.EndSampling();
  // ... read bone transforms here ...
  AnimationMode.StopAnimationMode();
  graph.Destroy();                               // always, or the graph leaks
  ```
  `AnimationMode.SamplePlayableGraph` only works between `BeginSampling`/`EndSampling`; properties no longer sampled
  revert when sampling ends [U19]. crewout's `CharacterWeaponMountsEditor`, `WeaponClipAnalysis` and `WeaponClipPreview`
  already use this pattern — copy them.
- `graph.Evaluate(dt)` without AnimationMode also works for throwaway preview instances (no scene undo needed).
- Known Unity limitation: a `ScriptPlayable` feeding an animation output only updates through its first port; insert
  an `AnimationLayerMixerPlayable` (Won't Fix) *(community)*.

## Reading and writing muscles

- `HumanPoseHandler(avatar, root)` → `GetHumanPose(ref HumanPose)` gives body position/rotation and muscle values;
  `SetHumanPose` writes them — rig-independent pose comparisons between characters [U20].
- `Avatar.humanDescription.skeleton` holds the rest (T-pose) transforms (crewout `HandFrame`).
- `Animator.GetBoneTransform(HumanBodyBones.X)` maps Humanoid bones to transforms; Generic rigs need a map
  (crewout `CharacterBoneMap`).

## Crash-safe previews (crewout 2026-10-29)

Rebuilding controller layers while a preview Animator is still bound to the old layers crashed the Editor natively
(`Animator::SetupBindingsDataSet` ← `AnimationClip.SampleAnimation`). Rules:
- tear the preview instance down **before** rebuilding layers/blend trees, create a fresh one after (`GUIUtility.ExitGUI`);
- remember what the preview was bound to (layer names, masks, state machines) and rebuild the preview when it changed;
- never stop AnimationMode inside an inspector's `OnDisable` (it refreshed a disposed inspector, 2026-10-07).

## Tool hygiene (see the tools-programmer agent)

Undo-able edits (`Undo.RecordObject`/`SerializedObject`), idempotent setup menus that report what they changed,
progress bars for batch re-imports, and `AssetDatabase.StartAssetEditing/StopAssetEditing` around bulk
`ModelImporter` changes followed by one `SaveAndReimport` per file.
