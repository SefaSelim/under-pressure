#!/usr/bin/env python3
"""Static rig and animation audit for crewout — reads Unity YAML, never opens the Editor.

    python3 .claude/skills/unity-rig-animation/scripts/rig_audit.py                  # default roots
    python3 .claude/skills/unity-rig-animation/scripts/rig_audit.py Assets/Characters/shark_final
    python3 .claude/skills/unity-rig-animation/scripts/rig_audit.py --detail Assets/Characters   # + per-model and per-layer tables
    python3 .claude/skills/unity-rig-animation/scripts/rig_audit.py --controller Assets/ZeftarimAssets/ThirdPerson/Animations/A_Character.controller

What it reads:
  * every *.fbx.meta (ModelImporter) under the given roots: rig type, avatar source, scale, axis
    conversion, Optimize Game Objects, skin weights, compression, and per clip loop/root-motion/mask/mirror;
  * every *.controller: layers (blending, mask, weight, IK pass, sync) and each state's Write Defaults.
What it cannot know (reported as NOT ASSESSED, never as OK): the bind pose in the FBX, bone roll,
weights, whether a clip looks right. Those need the Editor (see SKILL.md, step 5).

Exit code: 0 no FAIL findings, 1 at least one FAIL, 2 nothing could be read.
Standard library only.
"""
import re
import sys
from pathlib import Path

REPO = Path(__file__).resolve().parents[4]
DEFAULT_ROOTS = ["Assets/Characters", "Assets/Animations", "Assets/Kevin Iglesias", "Assets/ZeftarimAssets",
                 "Assets/Prefabs/Network/Combat"]

ANIM_TYPE = {"0": "None", "1": "Legacy", "2": "Generic", "3": "Humanoid"}
AVATAR_SETUP = {"0": "No Avatar", "1": "Create From This Model", "2": "Copy From Other Avatar"}
COMPRESSION = {"0": "Off", "1": "Keyframe Reduction", "2": "Keyframe Reduction + Compression", "3": "Optimal"}
MASK_TYPE = {"0": "Create From This Model", "1": "Copy From Other Mask", "3": "None"}
BLEND = {"0": "Override", "1": "Additive"}

findings = []   # (level, file, message)
DETAIL = "--detail" in sys.argv


def out(*a):
    if DETAIL:
        print(*a)

OWN_AVATAR = {}      # folder -> animation files that build their own avatar
GROUPED = {}         # (kind, folder) -> clip names
AVATAR_SOURCES = set()  # guids other files copy their avatar from


def meta_guid(meta):
    m = re.search(r"^guid:\s*([0-9a-f]{32})", meta.read_text(encoding="utf-8", errors="replace")[:300], re.M)
    return m.group(1) if m else ""


def collect_avatar_sources(metas):
    for meta in metas:
        t = meta.read_text(encoding="utf-8", errors="replace")
        m = re.search(r"sourceAvatar:\s*\{fileID:\s*-?\d+,\s*guid:\s*([0-9a-f]{32})", t)
        if m:
            AVATAR_SOURCES.add(m.group(1))


def add(level, f, msg):
    findings.append((level, f, msg))


def field(text, name, default=""):
    m = re.search(r"^\s*" + re.escape(name) + r":\s*(.*)$", text, re.M)
    return m.group(1).strip() if m else default


def guid_index():
    idx = {}
    for meta in (REPO / "Assets").rglob("*.meta"):
        p = str(meta)
        if not p.endswith((".mask.meta", ".fbx.meta", ".FBX.meta", ".asset.meta", ".controller.meta", ".overrideController.meta")):
            continue
        try:
            head = meta.read_text(encoding="utf-8", errors="replace")[:400]
        except OSError:
            continue
        m = re.search(r"^guid:\s*([0-9a-f]{32})", head, re.M)
        if m:
            idx[m.group(1)] = meta.relative_to(REPO).as_posix()[:-5]
    return idx


def audit_model(meta: Path, guids):
    rel = meta.relative_to(REPO).as_posix()[:-5]
    t = meta.read_text(encoding="utf-8", errors="replace")
    atype = ANIM_TYPE.get(field(t, "animationType"), "?")
    setup = AVATAR_SETUP.get(field(t, "avatarSetup"), "?")
    src = re.search(r"sourceAvatar:\s*\{fileID:\s*-?\d+(?:,\s*guid:\s*([0-9a-f]{32}))?", t)
    src_path = guids.get(src.group(1), src.group(1)) if src and src.group(1) else ""
    scale = field(t, "globalScale", "1")
    use_file_scale = field(t, "useFileScale", "1")
    bake_axis = field(t, "bakeAxisConversion", "0")
    optimize = field(t, "optimizeGameObjects", "0")
    max_bones = field(t, "maxBonesPerVertex", "4")
    comp = COMPRESSION.get(field(t, "animationCompression"), "?")
    rot_err, pos_err = field(t, "animationRotationError"), field(t, "animationPositionError")
    import_anim = field(t, "importAnimation", "1")
    clips = re.findall(r"- serializedVersion: \d+\n\s+name: (.*)\n(?:.*\n)*?\s+additiveReferencePoseFrame:", t)
    clip_blocks = re.split(r"\n\s+- serializedVersion: \d+\n\s+name: ", t.split("clipAnimations:", 1)[1]) if "clipAnimations:" in t else []
    out(f"\n## {rel}")
    out(f"- rig: {atype}; avatar: {setup}" + (f" (source: {src_path})" if src_path else "")
          + f"; scale {scale} (file scale {'on' if use_file_scale == '1' else 'off'}); bake axis conversion {'on' if bake_axis == '1' else 'off'}"
          + f"; optimize GOs {'on' if optimize == '1' else 'off'}; max bones/vertex {max_bones}")
    if import_anim == "1":
        out(f"- compression: {comp} (rotation error {rot_err}, position error {pos_err})")
    in_anim_folder = "/Animations/" in rel or "@" in Path(rel).name
    if atype == "Humanoid" and setup == "Create From This Model" and in_anim_folder and meta_guid(meta) not in AVATAR_SOURCES:
        OWN_AVATAR.setdefault(str(Path(rel).parent), []).append(Path(rel).name)
    if atype == "Generic" and in_anim_folder:
        add("WARN", rel, "Generic animation file: its curves bind to bone PATHS of the rig it was made on (e.g. mixamorig:*). On a character with "
                         "other bone names it does nothing (crewout 2026-10-28). Use Humanoid on both sides to retarget.")
    if atype == "Legacy":
        add("INFO", rel, "Legacy rig: only for the old Animation component, not the Animator.")
    if scale not in ("1", "1.0"):
        add("INFO", rel, f"Scale Factor {scale}: fine if deliberate, but every character should end at the same real height; "
                         "fix scale at the source (Blender Apply Scale / export units) rather than per import when possible.")
    if optimize == "1":
        add("INFO", rel, "Optimize Game Objects is on: bones not in Extra Transforms to Expose are not GameObjects — grips, IK targets, "
                         "CharacterBoneMap lookups and Animation Rigging constraints on hidden bones will fail.")
    if max_bones not in ("4", ""):
        add("INFO", rel, f"Max bones per vertex {max_bones} (Standard is 4).")
    n_clips = 0
    no_loop_pose, xz_kept = [], []
    for blk in clip_blocks[1:]:
        name = blk.split("\n", 1)[0].strip()
        n_clips += 1
        g = lambda k: field(blk, k)
        loop, loop_pose = g("loopTime") == "1", g("loopBlend") == "1"
        bake_rot, bake_y, bake_xz = g("loopBlendOrientation") == "1", g("loopBlendPositionY") == "1", g("loopBlendPositionXZ") == "1"
        orig_rot, orig_y, orig_xz = g("keepOriginalOrientation") == "1", g("keepOriginalPositionY") == "1", g("keepOriginalPositionXZ") == "1"
        mask = MASK_TYPE.get(g("maskType"), g("maskType"))
        mirror = g("mirror") == "1"
        out(f"  - clip `{name}` frames {g('firstFrame')}-{g('lastFrame')}: loop {'on' if loop else 'off'}"
              + (f", loop pose {'on' if loop_pose else 'off'}" if loop else "")
              + f"; bake rot {'Y' if bake_rot else 'n'}({'orig' if orig_rot else 'body'}) Y {'Y' if bake_y else 'n'}({'orig' if orig_y else 'cm/feet'}) "
              + f"XZ {'Y' if bake_xz else 'n'}({'orig' if orig_xz else 'cm'}); mask {mask}" + ("; MIRROR" if mirror else ""))
        if loop and not loop_pose and re.search(r"(?i)idle|walk|run|strafe|loop|swim|crouch", name):
            no_loop_pose.append(name)
        if atype == "Humanoid" and not bake_xz and re.search(r"(?i)attack|swing|blow|kick|hit|slash|stab", name):
            xz_kept.append(name)
    folder = "/".join(Path(rel).parts[:3])  # group by pack/folder root, not leaf folder
    if no_loop_pose:
        GROUPED.setdefault(("loop", folder), []).extend(f"{Path(rel).stem}:{c}" for c in no_loop_pose)
    if xz_kept:
        GROUPED.setdefault(("xz", folder), []).extend(f"{Path(rel).stem}:{c}" for c in xz_kept)
    if import_anim == "1" and n_clips == 0 and in_anim_folder:
        add("INFO", rel, "no clip settings stored (clipAnimations: []): Unity uses the file's takes with default import settings.")
    return True


def audit_controller(ctrl: Path, guids):
    rel = ctrl.relative_to(REPO).as_posix()
    t = ctrl.read_text(encoding="utf-8", errors="replace")
    docs = {}
    for m in re.finditer(r"^--- !u!(\d+) &(-?\d+)\n(.*?)(?=^--- |\Z)", t, re.M | re.S):
        docs[m.group(2)] = (m.group(1), m.group(3))
    def name_of(body):
        return field(body, "m_Name")
    sm_states = {}
    for fid, (cls, body) in docs.items():
        if cls == "1107":  # AnimatorStateMachine
            states = re.findall(r"m_State:\s*\{fileID:\s*(-?\d+)\}", body)
            subs = re.findall(r"m_StateMachine:\s*\{fileID:\s*(-?\d+)\}", body)
            sm_states[fid] = (states, subs)
    def all_states(sm, seen=None):
        seen = seen or set()
        if sm in seen or sm not in sm_states:
            return []
        seen.add(sm)
        st, subs = sm_states[sm]
        out = list(st)
        for s in subs:
            out += all_states(s, seen)
        return out
    ctrl_doc = next((b for c, b in docs.values() if c == "91"), "")
    layers = re.findall(r"- serializedVersion: \d+\n\s+m_Name: (.*)\n\s+m_StateMachine: \{fileID: (-?\d+)\}\n\s+m_Mask: \{fileID: (-?\d+)(?:, guid: ([0-9a-f]{32}))?[^}]*\}"
                        r"(?:.*\n)*?\s+m_BlendingMode: (\d)\n\s+m_SyncedLayerIndex: (-?\d+)\n\s+m_DefaultWeight: ([\d.]+)\n\s+m_IKPass: (\d)", ctrl_doc)
    out(f"\n## {rel}")
    if not layers:
        add("NOT ASSESSED", rel, "could not parse the layer list (format changed?)")
        return False
    out("Weights are the controller defaults; crewout sets most layer weights at runtime (`AnimationLayers`, `WeaponAnimator`, `WorkAnimator`).\n")
    out("| # | layer | blending | mask | weight | IK pass | synced | states WD on/off |")
    out("|---|---|---|---|---|---|---|---|")
    for i, (lname, sm, mfid, mguid, blend, synced, weight, ik) in enumerate(layers):
        states = all_states(sm)
        wd = [field(docs[s][1], "m_WriteDefaultValues") for s in states if s in docs]
        on, off = wd.count("1"), wd.count("0")
        mask = guids.get(mguid, mguid) if mguid else ("none" if mfid == "0" else "embedded")
        out(f"| {i} | {lname} | {BLEND.get(blend, blend)} | {Path(mask).stem if mask not in ('none', 'embedded') else mask} | {weight} | "
              f"{'on' if ik == '1' else 'off'} | {synced if synced != '-1' else '-'} | {on}/{off} |")
        if on and off:
            names_on = [name_of(docs[s][1]) for s in states if s in docs and field(docs[s][1], 'm_WriteDefaultValues') == '1']
            add("WARN", rel, f"layer `{lname}` mixes Write Defaults (on: {', '.join(names_on[:6])}; off: {off} states). Mixed WD in one layer is the "
                             "classic cause of values sticking or snapping to the default pose when a state is left; pick one per layer. "
                             "(Harmless only while code keeps the layer weight at 0 whenever the WD-on state is active — check the script that sets it.)")
        if blend == "1" and off:
            add("WARN", rel, f"additive layer `{lname}` has {off} Write Defaults OFF states; additive layers are normally WD on.")
        for s in states:
            if s in docs:
                b = docs[s][1]
                if field(b, "m_WriteDefaultValues") == "0" and re.search(r"m_Motion:\s*\{fileID:\s*0\}", b):
                    if lname != "Base Layer":
                        continue  # empty WD-off states on upper layers are the usual 'pass-through' idiom
                    add("INFO", rel, f"`{lname}` state `{name_of(b)}` has no motion and WD off: it holds whatever pose was last written.")
        if i > 0 and blend == "0" and mask == "none" and float(weight) >= 1.0:
            add("INFO", rel, f"override layer `{lname}` at weight {weight} with no mask replaces EVERY bone of the layers under it while a "
                             "clip plays on it (intended for whole-body moves only).")
    return True


def main(argv):
    guids = guid_index()
    targets = [a for i, a in enumerate(argv) if not a.startswith("--") and (i == 0 or argv[i - 1] != "--controller")]
    ctrls = [Path(REPO / argv[i + 1]) for i, a in enumerate(argv) if a == "--controller" and i + 1 < len(argv)]
    targets = [t for t in targets if not any(str(c).endswith(t) for c in ctrls)]
    roots = [REPO / t for t in (targets or ([] if ctrls else DEFAULT_ROOTS))]
    read = 0
    print("# Rig and animation audit")
    all_metas = [m for r in roots if r.is_dir() for m in list(r.rglob("*.fbx.meta")) + list(r.rglob("*.FBX.meta"))]
    collect_avatar_sources(all_metas)
    for root in roots:
        if not root.exists():
            add("NOT ASSESSED", root.relative_to(REPO).as_posix(), "path does not exist")
            continue
        metas = [root] if root.is_file() else sorted(list(root.rglob("*.fbx.meta")) + list(root.rglob("*.FBX.meta")))
        for meta in metas:
            if meta.name.endswith((".fbx.meta", ".FBX.meta")):
                read += audit_model(meta, guids)
        if not ctrls and root.is_dir():
            for c in sorted(root.rglob("*.controller")):
                read += audit_controller(c, guids)
    for c in ctrls:
        read += audit_controller(c, guids)
    for (kind, folder), names in sorted(GROUPED.items()):
        if kind == "loop":
            add("INFO", folder, f"{len(names)} looping clip(s) without Loop Pose (e.g. {', '.join(names[:3])}): a pop at the seam unless the "
                                "first and last frames already match. --detail lists them.")
        else:
            add("INFO", folder, f"{len(names)} one-shot clip(s) keep XZ root motion (e.g. {', '.join(names[:3])}): the player controller does "
                                "not apply root motion, so the body snaps back at the end unless XZ is baked (crewout bakes XZ on one-shots).")
    for folder, files in sorted(OWN_AVATAR.items()):
        add("WARN", folder, f"{len(files)} animation-only Humanoid file(s) build their OWN avatar ({', '.join(sorted(files)[:5])}"
                            + (" …" if len(files) > 5 else "") + "). Each such avatar is only right if that file's first frame/bind pose is a clean "
                            "T-pose; otherwise arms and hands retarget wrong (crewout 2026-10-28 great sword clips, fixed by Copy From Other Avatar = Remy). "
                            "Check these clips on a character, or point them at the source rig's avatar.")
    print(f"Read {read} model/controller file(s). Findings only; add --detail for the per-model and per-layer tables.")
    print("\n## Findings\n")
    order = {"FAIL": 0, "WARN": 1, "NOT ASSESSED": 2, "INFO": 3}
    for lvl, f, msg in sorted(findings, key=lambda x: (order[x[0]], x[1])):
        print(f"- **{lvl}** `{f}`: {msg}")
    print("\nNOT ASSESSED by this script (needs the Editor): bind/T-pose of each FBX, bone roll and hand frames, skin weights, "
          "avatar mapping colours, how clips look on each character.")
    if not read:
        return 2
    return 1 if any(l == "FAIL" for l, _, _ in findings) else 0


if __name__ == "__main__":
    import signal
    if hasattr(signal, "SIGPIPE"):
        signal.signal(signal.SIGPIPE, signal.SIG_DFL)
    sys.exit(main(sys.argv[1:]))
