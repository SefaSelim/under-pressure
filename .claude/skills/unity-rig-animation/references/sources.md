# Sources (researched 2026-11-05)

The session's network policy blocked direct reads of docs.unity3d.com, docs.blender.org and discussions.unity.com,
so these were researched through web search over those pages; points marked *(community)* in the references come
from forum/guide sources, not the manuals. Re-read a page before quoting an exact default.

## Unity (manual / scripting reference)
- [U1] Configuring the Avatar / Humanoid Avatar — https://docs.unity3d.com/Manual/AvatarCreationandSetup.html , https://learn.unity.com/course/introduction-to-3d-animation-systems/unit/working-with-assets/tutorial/2-9-configuring-humanoid-rigs
- [U2] FBX Importer, Rig tab — https://docs.unity3d.com/Manual/FBXImporter-Rig.html
- [U3] FBX Importer, Model tab (Bake Axis Conversion) — https://docs.unity3d.com/Manual/FBXImporter-Model.html
- [U4] Avatar Muscle & Settings tab; HumanDescription — https://docs.unity3d.com/Manual/MuscleDefinitions.html , https://docs.unity3d.com/ScriptReference/HumanDescription.html
- [U5] Animation clip import (loop, root motion) — https://docs.unity3d.com/Manual/class-AnimationClip.html
- [U7] Generic vs Humanoid (cookbook summary) — https://www.packtpub.com/en-us/product/unity-5-x-animation-cookbook-1-9781785883910/chapter/working-with-animations/configuring-generic-and-humanoid-rigs
- [U8] Issue tracker: Humanoid auto-mapping fails with skinned mesh (Won't Fix) — https://issuetracker.unity3d.com/issues/auto-mapping-fails-for-humanoid-avatar-when-fbx-file-has-skinned-mesh
- [U9] Animation compression (error tolerances) — https://docs.unity3d.com/ru/2021.1/Manual/class-AnimationClip.html
- [U10] Avatar Mask; masking imported clips — https://docs.unity3d.com/Manual/class-AvatarMask.html , https://docs.unity3d.com/Manual/AnimationMaskOnImportedClips.html
- [U11] Animation Layers — https://docs.unity3d.com/2018.3/Documentation/Manual/AnimationLayers.html , https://learn.unity.com/tutorial/3-7-creating-and-configuring-animator-layers
- [U12] Inverse Kinematics; OnAnimatorIK; SetIKPositionWeight — https://docs.unity3d.com/Manual/InverseKinematics.html , https://docs.unity3d.com/ScriptReference/MonoBehaviour.OnAnimatorIK.html
- [U13] AnimatorOverrideController, GetOverrides/ApplyOverrides — https://docs.unity3d.com/ScriptReference/AnimatorOverrideController.html , https://docs.unity3d.com/6000.2/Documentation/ScriptReference/AnimatorOverrideController.ApplyOverrides.html
- [U14] Animator.AnimatePhysics — https://docs.unity.com/zh-cn/engine/6000.3/script-reference/unityengine/animator/animatephysics
- [U15] Animation Rigging: rigging workflow — https://docs.unity3d.com/Packages/com.unity.animation.rigging@1.1/manual/RiggingWorkflow.html
- [U16] Animation Rigging changelog ([SyncSceneToStream]); runtime rebuild — https://docs.unity3d.com/Packages/com.unity.animation.rigging@1.4/changelog/CHANGELOG.html
- [U17] Two Bone IK constraint — https://docs.unity3d.com/Packages/com.unity.animation.rigging@1.1/manual/constraints/TwoBoneIKConstraint.html
- [U18] Multi-Parent constraint — https://docs.unity.cn/Packages/com.unity.animation.rigging@1.1/manual/constraints/MultiParentConstraint.html
- [U19] AnimationMode.SamplePlayableGraph — https://docs.unity.com/en-us/engine/7000.0/script-reference/unityeditor/animationmode/sampleplayablegraph ; AnimationMode.SampleAnimationClip — https://docs.unity3d.com/cn/2023.1/ScriptReference/AnimationMode.SampleAnimationClip.html
- [U20] HumanPoseHandler — https://docs.unity3d.com/ScriptReference/HumanPoseHandler.html
- [U21] Unity 6 Awaitable/ programming best practices (tool code) — https://docs.unity3d.com/Manual/programming-best-practices.html

## Blender
- [B1] FBX export options (operator reference) — https://docs.blender.org/api/current/bpy.ops.export_scene.html , https://docs.blender.org/manual/en/2.80/addons/io_scene_fbx.html
- [B2] Bone Roll — https://docs.blender.org/manual/en/latest/animation/armatures/bones/editing/bone_roll.html
- [B3] Weight paint editing (Limit Total, Normalize All, Clean) — https://docs.blender.org/manual/en/latest/sculpt_paint/weight_paint/editing.html
- [B4] Blender to Unity export checklist (2026) *(community)* — https://app.cinevva.com/guides/blender-to-unity-export-checklist
- [B5] Weight painting problems *(community)* — https://app.cinevva.com/guides/blender-weight-painting-problems
- [B6] Rigify to Unity: Blender bug T57536, Rigify-To-Unity, CG Cookie thread *(community)* — https://developer.blender.org/T57536 , https://github.com/vignedev/Rigify-To-Unity , https://cgcookie.com/community/4448-blender-rigify-to-unity-humanoid-best-practices
- [B7] NLA / actions export *(community)* — https://blenderartists.org/t/how-can-i-export-this-file-with-three-armatures-and-preserve-the-animation-of-each/1569372 , https://rustycruiselabs.com/devlogs/generic/2024-10-19-blender-to-unity-settings/
- [B8] Candy-wrap twist fix *(community)* — https://jessyleite.dev/posts/blender-candy-wrap-twist-deformation/
- [B9] Kodeco: reusable characters with Blender and Unity — https://www.kodeco.com/31539225-creating-reusable-characters-with-blender-and-unity

## Other
- [O1] Tripo: exporting rigged AI characters for Unity — https://www.tripo3d.ai/blog/export-a-rigged-ai-generated-character-with-skeleton-and
- [O2] Ready Player Me: Mixamo animations in Unity — https://docs.readyplayer.me/ready-player-me/integration-guides/unity/animations/loading-mixamo-animations
- [O3] Nicholas Frechette: animation compression in Unity — https://nfrechette.github.io/2017/01/30/anim_compression_unity5
- [O4] ClipBudget docs (foot slide vs compression) — https://superhivemarket.com/products/clipbudget/docs
- [O5] Animation events and server-side timing — https://mocaponline.com/blogs/mocap-news/animation-events-notifies-guide , https://forum.unity.com/threads/need-feedback-on-how-to-synchronize-attack-animation-and-hit-detection-in-melee-combat.1007909/
- [O6] Write Defaults explained — https://vrc.school/docs/Unity-Animations/Write-Defaults/ , https://vrcfury.com/technical/wd/
- [O7] Unity Discussions: Write Defaults off on multiple layers — https://discussions.unity.com/t/unexpected-behavior-when-animating-object-properties-on-multiple-layers-with-write-defaults-off/581030
- [O8] Write Defaults "do not mix" in depth — https://note.com/petoriko_ru_/n/n6d9ff208dcf1?hl=en
- [O9] Catlike Coding: moving the ground (Animate Physics) — https://catlikecoding.com/unity/tutorials/movement/moving-the-ground/
- [O10] Unity animation status updates 2024-2025 — https://discussions.unity.com/t/animation-status-update-summer-2025/1672386
- [O11] Two Bone IK tip offset; runtime target swap warnings — https://discussions.unity.com/t/two-bone-ik-constraint-tip-is-offset-from-target/919846 , https://discussions.unity.com/t/changing-two-bone-ik-target-at-runtime-gives-many-warnings/809241
- [O12] Opsive IK / first-person arms — https://opsive.com/support/documentation/ultimate-character-controller/inverse-kinematics/
- [O13] SampleAnimation for Humanoid clips — https://discussions.unity.com/t/animationclip-sampleanimation-for-humanoid-clips/691153
- [O14] ScriptPlayable first-port bug (Won't Fix) — https://github.com/zdirtywork/WillNotFix_Unity-Bug-Report-Playable-IN-39561

## Networking
- [N1] Mirror Network Animator — https://mirror-networking.gitbook.io/docs/manual/components/network-animator
- [N2] NGO NetworkAnimator (late join behaviour, for comparison) — https://docs.unity3d.com/Packages/com.unity.netcode.gameobjects@2.8/manual/components/helper/networkanimator.html
- [N3] Mirror Network Transform — https://mirror-networking.gitbook.io/docs/manual/components/network-transform
