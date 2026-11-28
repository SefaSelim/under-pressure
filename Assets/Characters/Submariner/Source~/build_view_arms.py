# First-person arms (viewmodel) for the Submariner, cut from Codex's character in Submariner.blend.
# Keeps only the forearm + glove geometry (vertices mostly weighted to LowerArm/Hand), places both forearms in
# front of the eye with a small linear-blend skin of two rigid transforms (forearm, hand), and exports one static
# mesh whose origin is the EYE (Unity: child of Player/CameraPivot at local zero; +Z forward).
# Run: blender -b Assets/Characters/Submariner/Source~/Submariner.blend --python build_view_arms.py
# Output: Assets/Characters/Submariner/Submariner_ViewArms.fbx  (Submariner.blend is not saved/modified)
import bpy, bmesh, pathlib
from mathutils import Vector, Quaternion, Matrix

HERE = pathlib.Path(bpy.data.filepath).resolve().parent
OUT = HERE.parent / "Submariner_ViewArms.fbx"

ARM = next(o for o in bpy.data.objects if o.type == 'ARMATURE')
ARM.animation_data.action = None
for pb in ARM.pose.bones:
    pb.matrix_basis = Matrix.Identity(4)
bpy.context.view_layer.update()
bones = ARM.data.bones

# Eye in Blender space (character faces -Y): Unity CameraPivot is (0, head.y + 0.1, 0.12) in Player space,
# Body scale 0.9907. Forward = -Y, up = +Z, character's left = +X.
BODY_SCALE = 0.9907
EYE = Vector((0.0, -0.12 / BODY_SCALE, (bones["Head"].head_local.z * BODY_SCALE + 0.1) / BODY_SCALE))

# Viewmodel layout, relative to the eye (x = outward for each side, y = -forward, z = up).
# The wrist is placed where it should appear on screen; the forearm rises to it from below/outside the frame,
# so it is seen from the side (not end-on) and the elbow stays out of view.
WRIST = Vector((0.16, -0.42, -0.20))        # 25 deg below the view centre, 21 deg to the side
FOREARM_DIR = Vector((-0.14, -0.37, 0.25))  # from the elbow: inward, forward, up
HAND_DIR = Vector((-0.05, -0.30, -0.06))    # continues forward, slightly down

def rigid(h, t, a, d):
    """Transform mapping rest segment h->t onto a new segment starting at a along direction d (length kept)."""
    q = (t - h).normalized().rotation_difference(d.normalized())
    return Matrix.Translation(a) @ q.to_matrix().to_4x4() @ Matrix.Translation(-h)

xforms = {}
for side, s in (("Left", 1.0), ("Right", -1.0)):
    lo, ha = bones[side + "LowerArm"], bones[side + "Hand"]
    flip = Vector((s, 1, 1))
    fdir = FOREARM_DIR * flip
    wrist = EYE + WRIST * flip
    elbow = wrist - fdir.normalized() * lo.length
    m_fore = rigid(lo.head_local, lo.tail_local, elbow, fdir)
    m_hand = rigid(ha.head_local, ha.tail_local, wrist, HAND_DIR * flip)
    xforms[side] = (m_fore, m_hand)

# Collect forearm/hand vertices from every skinned part (rest pose).
verts, faces, uvs, mats = [], [], [], []
mat_index = {}
for obj in [o for o in bpy.data.objects if o.type == 'MESH' and any(m.type == 'ARMATURE' for m in o.modifiers)]:
    me = obj.data
    gname = {g.index: g.name for g in obj.vertex_groups}
    keep = {}
    for v in me.vertices:
        w = {gname[g.group]: g.weight for g in v.groups if g.group in gname}
        for side in ("Left", "Right"):
            wf = w.get(side + "LowerArm", 0.0)
            wh = w.get(side + "Hand", 0.0)
            if wf + wh >= 0.5:
                keep[v.index] = (side, wh / (wf + wh))
    if not keep:
        continue
    uv_layer = me.uv_layers.active.data if me.uv_layers.active else None
    remap = {}
    for poly in me.polygons:
        if not all(vi in keep for vi in poly.vertices):
            continue
        mat = me.materials[poly.material_index] if me.materials else None
        if mat is not None and mat.name not in mat_index:
            mat_index[mat.name] = len(mat_index)
        idx = []
        for li, vi in zip(poly.loop_indices, poly.vertices):
            side, t = keep[vi]
            m_fore, m_hand = xforms[side]
            co = obj.matrix_world @ me.vertices[vi].co
            p = (m_fore @ co) * (1.0 - t) + (m_hand @ co) * t
            verts.append(p - EYE)                          # origin at the eye
            uvs.append(uv_layer[li].uv.copy() if uv_layer else (0.0, 0.0))
            idx.append(len(verts) - 1)
        faces.append(idx)
        mats.append(mat_index.get(mat.name, 0) if mat is not None else 0)

me = bpy.data.meshes.new("Submariner_ViewArms")
me.from_pydata([tuple(v) for v in verts], [], faces)
me.update()
uvl = me.uv_layers.new(name="UVMap")
for poly in me.polygons:
    for li in poly.loop_indices:
        uvl.data[li].uv = uvs[me.loops[li].vertex_index]
# One material (the atlas carries every colour, as in Codex's export).
suit = bpy.data.materials.get("Suit")
me.materials.append(suit)
bm = bmesh.new(); bm.from_mesh(me)
bmesh.ops.remove_doubles(bm, verts=bm.verts, dist=1e-5)
bm.to_mesh(me); bm.free()
for poly in me.polygons:
    poly.use_smooth = True
obj = bpy.data.objects.new("Submariner_ViewArms", me)
bpy.context.scene.collection.objects.link(obj)

bpy.ops.object.select_all(action='DESELECT')
obj.select_set(True)
bpy.context.view_layer.objects.active = obj
bpy.ops.export_scene.fbx(filepath=str(OUT), use_selection=True, object_types={'MESH'}, axis_forward='-Z', axis_up='Y',
                         global_scale=1, apply_unit_scale=True, apply_scale_options='FBX_SCALE_UNITS', bake_space_transform=True,
                         mesh_smooth_type='FACE', path_mode='STRIP', bake_anim=False)
tris = sum(len(p.vertices) - 2 for p in me.polygons)
xs = [v.co for v in me.vertices]
print("VIEWARMS", {"verts": len(me.vertices), "tris": tris, "eye": [round(c, 3) for c in EYE],
                   "min": [round(min(v[i] for v in xs), 3) for i in range(3)],
                   "max": [round(max(v[i] for v in xs), 3) for i in range(3)], "out": str(OUT)})
