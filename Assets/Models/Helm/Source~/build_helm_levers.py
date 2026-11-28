# Two helm levers for the console right of the wheel (MAIN_GDD: Sürüş): SKOR = notched speed lever, DIFF = nose
# (trim) lever. Low poly, matching the cabin's console: a steel base plate with a dark slot, a pivot block, a thin
# steel arm and a black bakelite ball knob, and a small enamel legend plate with the name in front.
# Each lever: an empty root "Lever_<NAME>" (origin = bottom centre of the base plate, sits on the console),
# "Lever_<NAME>_Base" (static mesh) and "Lever_<NAME>_Arm" (origin = the pivot; the arm stands up along +Z and
# swings about X; the knob is part of the arm mesh).
# Blender axes: +Z up, -Y toward the bow (forward), the player stands on the +Y side. Exported with the axis
# conversion baked (Unity +Y up, +Z forward, identity node rotations).
# Run: blender -b --factory-startup --python Assets/Models/Helm/Source~/build_helm_levers.py
# Output: Assets/Models/Helm/Helm_Levers.fbx
import bpy, bmesh, math, pathlib

HERE = pathlib.Path(__file__).resolve().parent
OUT = HERE.parent / "Helm_Levers.fbx"

for o in list(bpy.data.objects):
    bpy.data.objects.remove(o, do_unlink=True)

def material(name, rgb, rough=0.6, metal=0.0):
    m = bpy.data.materials.get(name) or bpy.data.materials.new(name)
    m.use_nodes = True
    p = m.node_tree.nodes.get("Principled BSDF")
    p.inputs["Base Color"].default_value = (*rgb, 1)
    p.inputs["Roughness"].default_value = rough
    p.inputs["Metallic"].default_value = metal
    return m

M_METAL = material("Lever_Metal", (0.32, 0.34, 0.31), 0.45, 0.6)
M_SLOT = material("Lever_Slot", (0.03, 0.03, 0.03), 0.8)
M_BAKELITE = material("Lever_Bakelite", (0.02, 0.02, 0.02), 0.35)
M_ENAMEL = material("Lever_Enamel", (0.86, 0.82, 0.70), 0.5)
M_INK = material("Lever_Ink", (0.05, 0.05, 0.05), 0.7)

PLATE = (0.070, 0.140, 0.012)      # x, y (along the swing), z
PIVOT_Z = 0.030                    # pivot height above the console
ARM_LEN = 0.120
ARM_R = 0.0065
KNOB_R = 0.022

def add_box(bm, cx, cy, cz, sx, sy, sz, mat_index, bevel=0.0):
    r = bmesh.ops.create_cube(bm, size=1.0)
    verts = r["verts"]
    for v in verts:
        v.co.x = cx + v.co.x * sx
        v.co.y = cy + v.co.y * sy
        v.co.z = cz + v.co.z * sz
    faces = {f for v in verts for f in v.link_faces}
    for f in faces:
        f.material_index = mat_index
    if bevel > 0:
        edges = list({e for v in verts for e in v.link_edges})
        bmesh.ops.bevel(bm, geom=edges, offset=bevel, segments=1, affect='EDGES')

def add_cylinder(bm, cz0, cz1, r, segs, mat_index):
    res = bmesh.ops.create_cone(bm, cap_ends=True, segments=segs, radius1=r, radius2=r, depth=cz1 - cz0)
    for v in res["verts"]:
        v.co.z += (cz0 + cz1) * 0.5
    for f in {f for v in res["verts"] for f in v.link_faces}:
        f.material_index = mat_index

def add_sphere(bm, cz, r, mat_index):
    res = bmesh.ops.create_uvsphere(bm, u_segments=12, v_segments=8, radius=r)
    for v in res["verts"]:
        v.co.z += cz
    for f in {f for v in res["verts"] for f in v.link_faces}:
        f.material_index = mat_index

def mesh_object(name, build, mats, parent=None, location=(0, 0, 0)):
    me = bpy.data.meshes.new(name)
    bm = bmesh.new()
    build(bm)
    bm.to_mesh(me)
    bm.free()
    for m in mats:
        me.materials.append(m)
    for p in me.polygons:
        p.use_smooth = False
    o = bpy.data.objects.new(name, me)
    bpy.context.scene.collection.objects.link(o)
    o.parent = parent
    o.location = location
    return o

def text_mesh(word, parent, location, size):
    bpy.ops.object.text_add(location=(0, 0, 0))
    t = bpy.context.object
    t.data.body = word
    t.data.size = size
    t.data.align_x = 'CENTER'
    t.data.align_y = 'CENTER'
    t.data.extrude = 0.0004
    bpy.ops.object.convert(target='MESH')
    t = bpy.context.object
    t.name = parent.name + "_Legend_Text"
    t.data.materials.clear()
    t.data.materials.append(M_INK)
    # Read by the player standing on the +Y side looking toward -Y: text runs along -X, its top toward -Y.
    t.rotation_euler = (0, 0, math.pi)
    t.location = location
    t.parent = parent
    return t

def lever(name, x):
    root = bpy.data.objects.new("Lever_" + name, None)
    bpy.context.scene.collection.objects.link(root)
    root.location = (x, 0, 0)

    def base(bm):
        sx, sy, sz = PLATE
        add_box(bm, 0, 0, sz / 2, sx, sy, sz, 0, bevel=0.002)                      # plate
        add_box(bm, 0, 0, sz + 0.0008, 0.014, 0.105, 0.0016, 1)                     # slot (dark)
        add_box(bm, 0, 0, sz + 0.010, 0.030, 0.026, 0.020, 0, bevel=0.002)           # pivot block
        add_box(bm, 0.022, 0, sz + 0.010, 0.006, 0.010, 0.010, 0)                    # pivot bolt heads
        add_box(bm, -0.022, 0, sz + 0.010, 0.006, 0.010, 0.010, 0)
        add_box(bm, 0, 0.088, 0.003, 0.066, 0.026, 0.006, 2, bevel=0.001)            # enamel legend plate
        for i in range(4):                                                          # screw heads at the corners
            add_box(bm, (0.028 if i % 2 else -0.028), (0.058 if i < 2 else -0.058), sz + 0.0007, 0.006, 0.006, 0.0014, 0)
    b = mesh_object("Lever_" + name + "_Base", base, [M_METAL, M_SLOT, M_ENAMEL], parent=root)

    def arm(bm):
        add_cylinder(bm, -0.010, ARM_LEN, ARM_R, 10, 0)                             # steel arm from the pivot
        add_sphere(bm, ARM_LEN + KNOB_R * 0.7, KNOB_R, 1)                            # bakelite knob
        add_cylinder(bm, -0.008, 0.008, 0.009, 10, 0)                               # pivot hub (rotates with the arm)
    a = mesh_object("Lever_" + name + "_Arm", arm, [M_METAL, M_BAKELITE], parent=root, location=(0, 0, PIVOT_Z))
    # The hub is a short cylinder along X: rotate those verts so the hub lies across the pivot axis.
    me = a.data
    bm = bmesh.new(); bm.from_mesh(me)
    hub = [v for v in bm.verts if abs(v.co.z) <= 0.0085 and math.hypot(v.co.x, v.co.y) > ARM_R + 1e-4]
    for v in hub:
        x, y, z = v.co.x, v.co.y, v.co.z
        v.co.x, v.co.z = z * 1.8, x
    bm.to_mesh(me); bm.free()

    text_mesh(name, root, (0, 0.088, 0.0062), 0.016)
    return root

roots = [lever("SKOR", 0.0), lever("DIFF", -0.30)]   # Blender -X = Unity +X: DIFF sits right of SKOR

bpy.context.view_layer.update()
bpy.ops.object.select_all(action='DESELECT')
for o in bpy.context.scene.objects:
    o.select_set(True)
bpy.ops.export_scene.fbx(filepath=str(OUT), use_selection=True, object_types={'MESH', 'EMPTY'}, axis_forward='-Z', axis_up='Y',
                         global_scale=1, apply_unit_scale=True, apply_scale_options='FBX_SCALE_UNITS',
                         bake_space_transform=True, mesh_smooth_type='FACE', path_mode='STRIP', bake_anim=False)
for o in bpy.context.scene.objects:
    if o.type == 'MESH':
        print("OBJ", o.name, len(o.data.vertices), "verts", len(o.data.polygons), "faces")
print("WROTE", OUT)
