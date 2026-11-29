# Two helm levers for the console right of the wheel (MAIN_GDD: Sürüş): SKOR = notched speed lever, DIFF = nose
# (dive / climb) lever.
# 2026-11-28 (user: "more modern, PS1 / retro"): chunky low-poly housings with a raised gate, a coloured scale
# strip beside the slot (flat colour blocks), tick bars at the notches, a small dark LCD window at the player's end
# (the live readout is a text drawn on it in Unity), an eight-sided arm with a rubber boot and a faceted knob with a
# coloured cap (SKOR orange, DIFF yellow). The words on the scales are added in Unity (TextMeshPro), not here.
# Each lever: an empty root "Lever_<NAME>" (origin = bottom centre of the base plate, sits on the console),
# "Lever_<NAME>_Base" (static mesh) and "Lever_<NAME>_Arm" (origin = the pivot; the arm stands up along +Z and
# swings about X; the knob is part of the arm mesh). Same names and pivots as before, so HelmLever keeps working.
# Material slots (assigned in the scene): Base 0 metal, 1 slot/rubber, 2 LCD glass, 3 ink, 4-7 scale colours;
# Arm 0 metal, 1 rubber/bakelite, 2 cap colour.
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
M_LCD = material("Lever_LCD", (0.02, 0.06, 0.03), 0.2)
M_INK = material("Lever_Ink", (0.05, 0.05, 0.05), 0.7)
M_S0 = material("Lever_Scale_0", (0.5, 0.5, 0.5))
M_S1 = material("Lever_Scale_1", (0.2, 0.6, 0.2))
M_S2 = material("Lever_Scale_2", (0.8, 0.6, 0.1))
M_S3 = material("Lever_Scale_3", (0.7, 0.15, 0.1))
M_BAKELITE = material("Lever_Bakelite", (0.02, 0.02, 0.02), 0.35)
M_CAP = material("Lever_Cap", (0.8, 0.3, 0.1), 0.4)
M_CREAM = material("Lever_Cream", (0.86, 0.82, 0.70), 0.5)

PLATE = (0.124, 0.198, 0.012)      # x, y (along the swing), z  (2026-11-28: wider for the scale's label strip, longer for the name plate)
PLATE_X = -0.016                   # plate centre: shifted toward the scale side (Blender -X = Unity +X)
PLATE_Y = 0.024                    # plate centre (shifted toward the player for the LCD window and the name plate)
PIVOT_Z = 0.032                    # pivot height above the console
ARM_LEN = 0.112
ARM_R = 0.0072
KNOB_R = 0.020
KNOB_H = 0.030
MAX_ANGLE = 35.0                   # HelmLever.maxAngle
SLOT_HALF = 0.052                  # slot half length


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


def add_prism(bm, cz0, cz1, r0, r1, segs, mat_index, rot=0.0):
    """A faceted (low poly) cylinder / cone along Z, capped."""
    res = bmesh.ops.create_cone(bm, cap_ends=True, segments=segs, radius1=r0, radius2=r1, depth=cz1 - cz0)
    for v in res["verts"]:
        if rot:
            x, y = v.co.x, v.co.y
            v.co.x, v.co.y = x * math.cos(rot) - y * math.sin(rot), x * math.sin(rot) + y * math.cos(rot)
        v.co.z += (cz0 + cz1) * 0.5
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


def slot_y(angle_deg):
    """Where along the slot the arm stands at a lever angle (forward = -Y)."""
    return -math.sin(math.radians(angle_deg)) / math.sin(math.radians(MAX_ANGLE)) * SLOT_HALF * 0.92


def lever(name, x, notched):
    root = bpy.data.objects.new("Lever_" + name, None)
    bpy.context.scene.collection.objects.link(root)
    root.location = (x, 0, 0)
    sx, sy, sz = PLATE

    def base(bm):
        add_box(bm, PLATE_X, PLATE_Y, sz / 2, sx, sy, sz, 0, bevel=0.003)                 # housing plate
        add_box(bm, 0.0135, -0.004, sz + 0.003, 0.007, 0.124, 0.006, 0, bevel=0.0015)     # raised gate rails
        add_box(bm, -0.0135, -0.004, sz + 0.003, 0.007, 0.124, 0.006, 0, bevel=0.0015)
        add_box(bm, 0, -0.004, sz + 0.0008, 0.020, 0.118, 0.0016, 1)                      # dark slot between them
        add_box(bm, 0, 0, sz + 0.011, 0.034, 0.026, 0.020, 0, bevel=0.003)                # pivot block
        for s in (1, -1):                                                                 # hex bolt heads on its sides
            add_prism(bm, -0.004, 0.004, 0.0055, 0.0055, 6, 0)
        # (bolt heads: move the last two prisms onto the block sides)
        if notched:
            angles = [-MAX_ANGLE + 2 * MAX_ANGLE * k / 3 for k in range(4)]               # DUR, YAVAŞ, YARIM, TAM
            for k, a in enumerate(angles):
                y = slot_y(a)
                add_box(bm, 0.0135, y, sz + 0.0062, 0.0075, 0.007, 0.0014, 1)             # gate notch cut into the right rail
                add_box(bm, 0.030, y, sz + 0.0009, 0.012, 0.0028, 0.0018, 3)              # tick bar
                add_box(bm, -0.030, y, sz + 0.0009, 0.012, 0.020 if k in (1, 2) else 0.016, 0.0018, 4 + k)   # colour block
        else:
            add_box(bm, 0.030, slot_y(0), sz + 0.0009, 0.016, 0.0034, 0.0018, 3)             # centre (level) tick
            for k, a in enumerate((-MAX_ANGLE, -MAX_ANGLE / 2, MAX_ANGLE / 2, MAX_ANGLE)):
                add_box(bm, 0.030, slot_y(a), sz + 0.0009, 0.009, 0.0024, 0.0018, 3)        # small ticks
            add_box(bm, -0.030, slot_y(MAX_ANGLE * 0.5), sz + 0.0009, 0.012, 0.046, 0.0018, 4)   # forward half: dive
            add_box(bm, -0.030, slot_y(-MAX_ANGLE * 0.5), sz + 0.0009, 0.012, 0.046, 0.0018, 5)  # back half: climb
            add_box(bm, -0.030, slot_y(0), sz + 0.0009, 0.014, 0.004, 0.0020, 6)                  # level mark
        # LCD window at the player's end: frame and dark glass
        add_box(bm, 0, 0.074, sz + 0.002, 0.074, 0.028, 0.004, 0, bevel=0.001)
        add_box(bm, 0, 0.074, sz + 0.0042, 0.066, 0.021, 0.0006, 2)
        for i in range(4):                                                                # screw heads at the corners
            add_prism(bm, sz, sz + 0.0016, 0.0032, 0.0032, 6, 3)
    b = mesh_object("Lever_" + name + "_Base", base, [M_METAL, M_SLOT, M_LCD, M_INK, M_S0, M_S1, M_S2, M_S3], parent=root)
    # place the prisms that were built at the origin: bolt heads (2) then corner screws (4), in creation order
    me = b.data
    bm = bmesh.new(); bm.from_mesh(me)
    islands = []
    seen = set()
    for v in bm.verts:
        if v.index in seen:
            continue
        stack, isl = [v], []
        while stack:
            w = stack.pop()
            if w.index in seen:
                continue
            seen.add(w.index); isl.append(w)
            for e in w.link_edges:
                stack.append(e.other_vert(w))
        islands.append(isl)
    small = [isl for isl in islands if max(abs(w.co.x) for w in isl) < 0.0057 and max(abs(w.co.y) for w in isl) < 0.0057]
    spots = [("side", 0.0172, 0.0), ("side", -0.0172, 0.0),
             ("top", PLATE_X + 0.054, PLATE_Y - 0.091), ("top", PLATE_X - 0.054, PLATE_Y - 0.091), ("top", PLATE_X + 0.054, PLATE_Y + 0.091), ("top", PLATE_X - 0.054, PLATE_Y + 0.091)]
    for isl, (kind, px, py) in zip(small, spots):
        for w in isl:
            if kind == "side":   # turn the hex head to face sideways (axis along X) on the pivot block's side
                x, z = w.co.x, w.co.z
                w.co.x, w.co.z = px + z * (1 if px > 0 else -1), sz + 0.011 + x
                w.co.y += py
            else:
                w.co.x += px; w.co.y += py
    bm.to_mesh(me); bm.free()

    def arm(bm):
        add_prism(bm, -0.010, ARM_LEN, ARM_R, ARM_R * 0.85, 8, 0, rot=math.pi / 8)          # eight-sided steel arm
        add_prism(bm, -0.004, 0.022, 0.015, 0.009, 8, 1, rot=math.pi / 8)                  # rubber boot over the pivot
        add_prism(bm, ARM_LEN, ARM_LEN + KNOB_H, KNOB_R * 0.92, KNOB_R, 8, 1, rot=math.pi / 8)   # faceted knob
        add_prism(bm, ARM_LEN + KNOB_H, ARM_LEN + KNOB_H + 0.006, KNOB_R, KNOB_R * 0.8, 8, 2, rot=math.pi / 8)   # coloured cap
        add_prism(bm, -0.009, 0.009, 0.010, 0.010, 8, 0)                                   # pivot hub (rotated below)
    a = mesh_object("Lever_" + name + "_Arm", arm, [M_METAL, M_BAKELITE, M_CAP], parent=root, location=(0, 0, PIVOT_Z))
    # The hub is the last prism: lay it across the pivot axis (along X).
    me = a.data
    bm = bmesh.new(); bm.from_mesh(me)
    hub = [v for v in bm.verts if abs(v.co.z) <= 0.0091 and abs(math.hypot(v.co.x, v.co.y) - 0.010) < 2e-4]
    for v in hub:
        x, y, z = v.co.x, v.co.y, v.co.z
        v.co.x, v.co.z = z * 1.9, x
    bm.to_mesh(me); bm.free()
    # Printed words in the same Blender font and cream paint as the fuse panel's labels and the console's
    # "POST 01" (2026-11-28, user: the fonts should match): the scale beside the colour blocks and the name below.
    if notched:
        for k, word in enumerate(["DUR", "YAVAŞ", "YARIM", "TAM"]):
            text_mesh(word, root, name + "_Scale_" + str(k), (-0.060, slot_y(-MAX_ANGLE + 2 * MAX_ANGLE * k / 3), sz + 0.0002), 0.0088)
    else:
        for k, (word, a) in enumerate((("DAL", MAX_ANGLE * 0.68), ("DÜZ", 0.0), ("ÇIK", -MAX_ANGLE * 0.68))):
            text_mesh(word, root, name + "_Scale_" + str(k), (-0.060, slot_y(a), sz + 0.0002), 0.0088)   # ASCII object names
    text_mesh(("SPEED · HIZ" if notched else "TRIM · DERİNLİK"), root, name + "_Name", (PLATE_X, 0.106, sz + 0.0002), 0.0100)
    return root


def text_mesh(word, parent, suffix, location, size):
    bpy.ops.object.text_add(location=(0, 0, 0))
    t = bpy.context.object
    t.data.body = word
    t.data.size = size
    t.data.align_x = 'CENTER'
    t.data.align_y = 'CENTER'
    t.data.extrude = 0.0003
    t.data.resolution_u = 2      # low poly letters (PS1), like the other printed labels' facets
    bpy.ops.object.convert(target='MESH')
    t = bpy.context.object
    t.name = "Lever_" + suffix + "_Text"
    t.data.materials.clear()
    t.data.materials.append(M_CREAM)
    # Read by the player standing on the +Y side looking toward -Y: text runs along -X, its top toward -Y.
    t.rotation_euler = (0, 0, math.pi)
    t.location = location
    t.parent = parent
    return t


roots = [lever("SKOR", 0.0, True), lever("DIFF", -0.30, False)]   # Blender -X = Unity +X: DIFF sits right of SKOR

bpy.context.view_layer.update()
bpy.ops.object.select_all(action='DESELECT')
for o in bpy.context.scene.objects:
    o.select_set(True)
bpy.ops.export_scene.fbx(filepath=str(OUT), use_selection=True, object_types={'MESH', 'EMPTY'}, axis_forward='-Z', axis_up='Y',
                         global_scale=1, apply_unit_scale=True, apply_scale_options='FBX_SCALE_UNITS',
                         bake_space_transform=True, mesh_smooth_type='FACE', path_mode='STRIP', bake_anim=False)
for o in bpy.context.scene.objects:
    if o.type == 'MESH':
        print("OBJ", o.name, len(o.data.vertices), "verts", len(o.data.polygons), "faces", "slots", len(o.data.materials))
print("WROTE", OUT)
