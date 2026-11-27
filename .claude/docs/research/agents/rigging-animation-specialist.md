# Research notes: rigging-animation-specialist (new agent) and unity-rig-animation (new skill)

Researched 2026-11-05 at the user's request ("rig and animation is the part that causes the most problems"):
Unity manual and scripting reference (Humanoid avatar, Rig/Model import tabs, muscles, clip import, layers, Avatar
Masks, IK, Animator, override controllers, AnimationMode/PlayableGraph, HumanPoseHandler), the Animation Rigging
package, the Blender manual and API (FBX export, bone roll, weight tools, Rigify), and practitioner sources (Tripo,
Mixamo, compression, Write Defaults, networked animation). Direct page reads of docs.unity3d.com, docs.blender.org
and discussions.unity.com were blocked by the session's network policy, so the research went through web search
over those pages; community-only points are marked *(community)* in the references.

Project side: every rig/animation entry in `WORKLOG.md` was read for symptom → cause → fix
(`.claude/skills/unity-rig-animation/references/crewout-incidents.md`), and the importer and controller YAML of the
project was audited with the new `rig_audit.py`.

All sources: `.claude/skills/unity-rig-animation/references/sources.md`.
