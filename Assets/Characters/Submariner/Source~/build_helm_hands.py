# The pilot's own hands for the helm (MAIN_GDD: while steering the pilot sees only the hands, wrist onward,
# on the wheel). Cuts the gloves from Codex's character in Submariner.blend: vertices whose Hand weight is at
# least 0.5. Each hand becomes its own object (Hand_L, Hand_R) in a canonical grip frame:
#   fingers curled around the rim tube; origin = the tube centre line under the palm, Unity +X along the rim,
#   Unity +Z = fingers at the knuckles, Unity +Y = back of the hand  (Blender: -Y fingers, +Z back,
#   exported with bake_space_transform so the Unity nodes have identity rotation).
# Run: blender -b Assets/Characters/Submariner/Source~/Submariner.blend --python build_helm_hands.py
# Output: Assets/Characters/Submariner/Submariner_HelmHands.fbx  (Submariner.blend is not saved)
import bpy, bmesh, math, pathlib
from mathutils import Vector, Matrix

HERE = pathlib.Path(bpy.data.filepath).resolve().parent
OUT = HERE.parent / "Submariner_HelmHands.fbx"

ARM = next(o for o in bpy.data.objects if o.type == 'ARMATURE')
ARM.animation_data.action = None
for pb in ARM.pose.bones:
    pb.matrix_basis = Matrix.Identity(4)
bpy.context.view_layer.update()
bones = ARM.data.bones
PALM_ALONG = 0.42   # palm centre as a fraction of the hand bone from the wrist

def frame_for(side):
    b = bones[side + "Hand"]
    fingers = (b.tail_local - b.head_local).normalized()
    out = Vector((1, 0, 0)) if side == "Left" else Vector((-1, 0, 0))   # character's left is +X in Blender
    back = (out - fingers * out.dot(fingers)).normalized()              # A-pose: back of the hand faces outward
    side_axis = fingers.cross(back)
    rest = Matrix((side_axis, back, fingers)).transposed()              # columns: x, y(back), z(fingers)
    # Target (Blender coords for the Unity frame): fingers -> -Y, back -> +Z, x -> Unity +X = Blender -X.
    target = Matrix((Vector((-1, 0, 0)), Vector((0, 0, 1)), Vector((0, -1, 0)))).transposed()
    palm = b.head_local + fingers * (b.length * PALM_ALONG)
    rot = target @ rest.inverted()
    return palm, rot

RIM_TUBE = 0.021        # helm rim tube radius (measured in Unity), metres
KNUCKLE = 0.55          # knuckle line as a fraction of the glove length from the cuff
MAX_WRAP = 2.9          # radians the fingers wrap around the rim (about 165 degrees)

def curl_grip(verts, wrist_f):
    # Coordinates here: f = finger axis (Blender -Y), b = back of hand (Blender +Z), x unchanged.
    # The fingers beyond the knuckle line bend around a cylinder (the rim) under the palm; the result is
    # re-centred so the origin is the rim tube's centre line and the hand's X axis runs along the rim.
    fs = [-v.y for v in verts]
    f_min, f_max = min(fs), max(fs)
    k0 = f_min + KNUCKLE * (f_max - f_min)
    near = [v.z for v in verts if abs(-v.y - k0) < 0.012]
    palm_b = min(near) if near else min(v.z for v in verts)
    bc = palm_b - (RIM_TUBE + 0.002)          # wrap axis: just under the palm surface
    out = []
    for v in verts:
        f, b = -v.y, v.z
        if f > k0:
            d = b - bc
            s = f - k0
            r0 = palm_b - bc
            theta = min(s / r0, MAX_WRAP)
            extra = s - theta * r0
            nb = bc + d * math.cos(theta) - extra * math.sin(theta)
            nf = k0 + d * math.sin(theta) + extra * math.cos(theta)
            f, b = nf, nb
        out.append(Vector((v.x, -(f - k0), b - bc)))
    wrist = Vector((0.0, -(wrist_f - k0), 0.0 - bc))
    return out, wrist

made = []
for side, tag in (("Left", "Hand_L"), ("Right", "Hand_R")):
    palm, rot = frame_for(side)
    verts, faces, uvs = [], [], []
    for obj in [o for o in bpy.data.objects if o.type == 'MESH' and any(m.type == 'ARMATURE' for m in o.modifiers)]:
        me = obj.data
        gname = {g.index: g.name for g in obj.vertex_groups}
        keep = set()
        for v in me.vertices:
            w = {gname[g.group]: g.weight for g in v.groups if g.group in gname}
            if w.get(side + "Hand", 0.0) >= 0.5:
                keep.add(v.index)
        if not keep:
            continue
        uvl = me.uv_layers.active.data if me.uv_layers.active else None
        for poly in me.polygons:
            if not all(vi in keep for vi in poly.vertices):
                continue
            idx = []
            for li, vi in zip(poly.loop_indices, poly.vertices):
                p = rot @ ((obj.matrix_world @ me.vertices[vi].co) - palm)
                verts.append(p)
                uvs.append(uvl[li].uv.copy() if uvl else (0.0, 0.0))
                idx.append(len(verts) - 1)
            faces.append(idx)
    verts, wrist = curl_grip(verts, -bones[side + "Hand"].length * PALM_ALONG)
    print("WRIST", tag, [round(c, 4) for c in (-wrist.x, wrist.z, -wrist.y)], "(Unity grip frame)")
    me = bpy.data.meshes.new(tag)
    me.from_pydata([tuple(v) for v in verts], [], faces)
    me.update()
    layer = me.uv_layers.new(name="UVMap")
    for poly in me.polygons:
        for li in poly.loop_indices:
            layer.data[li].uv = uvs[me.loops[li].vertex_index]
    me.materials.append(bpy.data.materials.get("Suit"))
    bm = bmesh.new(); bm.from_mesh(me)
    bmesh.ops.remove_doubles(bm, verts=bm.verts, dist=1e-5)
    bm.to_mesh(me); bm.free()
    for poly in me.polygons:
        poly.use_smooth = True
    o = bpy.data.objects.new(tag, me)
    bpy.context.scene.collection.objects.link(o)
    made.append(o)
    xs = [v.co for v in me.vertices]
    print("HAND", tag, len(me.vertices), "verts", sum(len(p.vertices) - 2 for p in me.polygons), "tris",
          "min", [round(min(v[i] for v in xs), 3) for i in range(3)], "max", [round(max(v[i] for v in xs), 3) for i in range(3)])

bpy.ops.object.select_all(action='DESELECT')
for o in made:
    o.select_set(True)
bpy.context.view_layer.objects.active = made[0]
bpy.ops.export_scene.fbx(filepath=str(OUT), use_selection=True, object_types={'MESH'}, axis_forward='-Z', axis_up='Y',
                         global_scale=1, apply_unit_scale=True, apply_scale_options='FBX_SCALE_UNITS',
                         bake_space_transform=True, mesh_smooth_type='FACE', path_mode='STRIP', bake_anim=False)
print("WROTE", OUT)
