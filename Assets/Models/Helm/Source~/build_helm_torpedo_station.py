# Three low-poly helm console parts (MAIN_GDD: Karşı torpido, Dümen elektriği):
#   Helm_Joystick.fbx   - the torpedo fire/steering joystick for the right end of the instrument panel
#   Helm_Wire_Cover.fbx - the smoked-glass cover that closes the helm wire cabinet (like the fuse box door)
#   Helm_Torpedo_Screen.fbx - the torpedo status screen standing on the joystick module's top edge
# Models only: no animation, no colliders. Materials are named after the cabin's UP_* materials and remapped to them
# by name in each model's Unity import settings. UVs are box-projected at the cabin's texel
# density, so the shared grime textures look like the rest of the console.
# Blender axes as in build_helm_levers.py: +Z up, +Y toward the player, -X = Unity +X. Exported with the axis
# conversion baked (Unity +Y up, +Z forward, identity node rotations).
# Run: blender -b --factory-startup --python Assets/Models/Helm/Source~/build_helm_torpedo_station.py
import bpy, bmesh, math, pathlib
from mathutils import Matrix, Vector

HERE = pathlib.Path(__file__).resolve().parent
OUT_DIR = HERE.parent
UV_PER_METRE = 0.92

PREVIEW = {  # viewport colours only; Unity uses the real materials
    "UP_dark": (0.05, 0.055, 0.05), "UP_iron": (0.09, 0.09, 0.085), "UP_rubber": (0.015, 0.015, 0.015),
    "UP_steel": (0.35, 0.35, 0.33), "UP_brass": (0.45, 0.30, 0.10), "UP_paper": (0.75, 0.70, 0.55),
    "UP_cream": (0.70, 0.65, 0.48), "UP_ink": (0.01, 0.01, 0.01), "UP_rustpaint": (0.18, 0.17, 0.09),
    "UP_rust": (0.16, 0.07, 0.03), "UP_wire_cover_glass": (0.02, 0.025, 0.02), "UP_screen": (0.01, 0.04, 0.02),
    "UP_olive": (0.16, 0.18, 0.10), "UP_green": (0.05, 0.40, 0.10), "UP_amber": (0.60, 0.30, 0.02),
    "UP_red": (0.45, 0.03, 0.02),
}


def material(name):
    m = bpy.data.materials.get(name)
    if m is None:
        m = bpy.data.materials.new(name)
        m.use_nodes = True
        p = m.node_tree.nodes.get("Principled BSDF")
        p.inputs["Base Color"].default_value = (*PREVIEW[name], 1)
    return m


def clear():
    for o in list(bpy.data.objects):
        bpy.data.objects.remove(o, do_unlink=True)


def empty(name, parent=None, location=(0, 0, 0)):
    o = bpy.data.objects.new(name, None)
    bpy.context.scene.collection.objects.link(o)
    o.parent = parent
    o.location = location
    return o


def outward(bm):
    """Turns every closed shell with a negative volume inside out (Blender's recalculation leaves some of the small,
    overlapping ones facing inward, which Unity then does not draw). Returns how many were turned."""
    seen, turned = set(), 0
    for first in bm.faces:
        if first in seen:
            continue
        shell, todo = [], [first]
        seen.add(first)
        while todo:
            f = todo.pop()
            shell.append(f)
            for e in f.edges:
                for g in e.link_faces:
                    if g not in seen:
                        seen.add(g)
                        todo.append(g)
        volume = 0.0
        for f in shell:
            a = f.verts[0].co
            for i in range(1, len(f.verts) - 1):
                volume += a.dot(f.verts[i].co.cross(f.verts[i + 1].co))
        if volume < 0:
            bmesh.ops.reverse_faces(bm, faces=shell)
            turned += 1
    return turned


class Part:
    """One mesh object with several materials."""

    def __init__(self):
        self.bm = bmesh.new()
        self.mats = []

    def slot(self, name):
        if name not in self.mats:
            self.mats.append(name)
        return self.mats.index(name)

    def _paint(self, verts, mat):
        i = self.slot(mat)
        for f in {f for v in verts for f in v.link_faces}:
            f.material_index = i

    def box(self, centre, size, mat, bevel=0.0):
        verts = bmesh.ops.create_cube(self.bm, size=1.0)["verts"]
        for v in verts:
            v.co = Vector((centre[i] + v.co[i] * size[i] for i in range(3)))
        self._paint(verts, mat)
        if bevel > 0:
            edges = list({e for v in verts for e in v.link_edges})
            bmesh.ops.bevel(self.bm, geom=edges, offset=bevel, segments=1, affect='EDGES')

    def cylinder(self, centre, radius, length, mat, axis='Z', segments=10, radius2=None):
        turn = {'Z': Matrix.Identity(4), 'X': Matrix.Rotation(math.pi / 2, 4, 'Y'),
                'Y': Matrix.Rotation(-math.pi / 2, 4, 'X')}[axis]
        verts = bmesh.ops.create_cone(self.bm, cap_ends=True, segments=segments, radius1=radius,
                                      radius2=radius if radius2 is None else radius2, depth=length,
                                      matrix=Matrix.Translation(centre) @ turn)["verts"]
        self._paint(verts, mat)

    def lathe(self, profile, mat, segments=12):
        """Revolve (radius, z) points about Z; the ends are capped (a radius of 0 closes to a point)."""
        rings = []
        for r, z in profile:
            if r <= 1e-6:
                rings.append([self.bm.verts.new((0, 0, z))])
            else:
                rings.append([self.bm.verts.new((r * math.cos(2 * math.pi * (k + 0.5) / segments),
                                                 r * math.sin(2 * math.pi * (k + 0.5) / segments), z))
                              for k in range(segments)])
        faces = []
        for a, b in zip(rings, rings[1:]):
            for k in range(segments):
                j = (k + 1) % segments
                if len(b) == 1:
                    faces.append(self.bm.faces.new((a[k], a[j], b[0])))
                elif len(a) == 1:
                    faces.append(self.bm.faces.new((a[0], b[j], b[k])))
                else:
                    faces.append(self.bm.faces.new((a[k], a[j], b[j], b[k])))
        if len(rings[0]) > 1:
            faces.append(self.bm.faces.new(list(reversed(rings[0]))))
        if len(rings[-1]) > 1:
            faces.append(self.bm.faces.new(rings[-1]))
        i = self.slot(mat)
        for f in faces:
            f.material_index = i

    def plate(self, size_x, size_y, z0, z1, chamfer, mat):
        """A flat plate with cut corners (reads as rounded in low poly)."""
        hx, hy, c = size_x / 2, size_y / 2, chamfer
        outline = [(-hx + c, -hy), (hx - c, -hy), (hx, -hy + c), (hx, hy - c),
                   (hx - c, hy), (-hx + c, hy), (-hx, hy - c), (-hx, -hy + c)]
        low = [self.bm.verts.new((x, y, z0)) for x, y in outline]
        high = [self.bm.verts.new((x, y, z1)) for x, y in outline]
        faces = [self.bm.faces.new(list(reversed(low))), self.bm.faces.new(high)]
        for k in range(8):
            j = (k + 1) % 8
            faces.append(self.bm.faces.new((low[k], low[j], high[j], high[k])))
        i = self.slot(mat)
        for f in faces:
            f.material_index = i

    def object(self, name, parent=None, location=(0, 0, 0)):
        bmesh.ops.recalc_face_normals(self.bm, faces=self.bm.faces)
        flipped = outward(self.bm)
        if flipped:
            print("TURNED OUTWARD", name, flipped, "shells")
        uv = self.bm.loops.layers.uv.new("UVMap")
        self.bm.normal_update()
        for f in self.bm.faces:
            n = f.normal
            axis = max(range(3), key=lambda i: abs(n[i]))
            u, v = [i for i in range(3) if i != axis]
            for loop in f.loops:
                p = loop.vert.co + Vector(location)
                loop[uv].uv = (p[u] * UV_PER_METRE + 0.13, p[v] * UV_PER_METRE + 0.27)
        me = bpy.data.meshes.new(name)
        self.bm.to_mesh(me)
        self.bm.free()
        for m in self.mats:
            me.materials.append(material(m))
        for p in me.polygons:
            p.use_smooth = False
        o = bpy.data.objects.new(name, me)
        bpy.context.scene.collection.objects.link(o)
        o.parent = parent
        o.location = location
        return o


def text_mesh(name, word, parent, location, size):
    bpy.ops.object.text_add(location=(0, 0, 0))
    t = bpy.context.object
    t.data.body = word
    t.data.size = size
    t.data.align_x = 'CENTER'
    t.data.align_y = 'CENTER'
    t.data.extrude = 0.0004
    bpy.ops.object.convert(target='MESH')
    t = bpy.context.object
    t.name = name
    t.data.materials.clear()
    t.data.materials.append(material("UP_ink"))
    # Read by the player on the +Y side looking toward -Y: text runs along -X, its top toward -Y.
    t.rotation_euler = (0, 0, math.pi)
    t.location = location
    t.parent = parent
    return t


def export(path):
    bpy.context.view_layer.update()
    bpy.ops.object.select_all(action='DESELECT')
    for o in bpy.context.scene.objects:
        o.select_set(True)
    bpy.ops.export_scene.fbx(filepath=str(path), use_selection=True, object_types={'MESH', 'EMPTY'},
                             axis_forward='-Z', axis_up='Y', global_scale=1, apply_unit_scale=True,
                             apply_scale_options='FBX_SCALE_UNITS', bake_space_transform=True,
                             mesh_smooth_type='FACE', path_mode='STRIP', bake_anim=False)
    tris = 0
    for o in bpy.context.scene.objects:
        if o.type == 'MESH':
            o.data.calc_loop_triangles()
            tris += len(o.data.loop_triangles)
    print("WROTE", path, "objects", len(bpy.context.scene.objects), "tris", tris)


# ---------------------------------------------------------------------------------------------- torpedo joystick
# File origin = centre of the module plate's back face (it sits flat on the instrument panel), +Z = panel normal.
# Plate widened 0.34 -> 0.40 and the stick moved to one side (user, 2026-11-29): the red fire button (built in Unity,
# twice its first size) sits on the other side, mirrored about the plate's centre. JOY_X is in Blender X (Unity -X).
PLATE_X, PLATE_Y, PLATE_T = 0.400, 0.330, 0.008
JOY_X = 0.095
BOX = 0.104            # square housing under the flange
BOX_H = 0.034
FLANGE = 0.142
FLANGE_T = 0.006
PIVOT_Z = PLATE_T + BOX_H + FLANGE_T + 0.004   # gimbal point: the stick tilts about it
BOX_Y = -0.018         # a little up the slope, leaving room for the legend in front


def joystick():
    clear()
    base = Part()
    base.plate(PLATE_X, PLATE_Y, 0.0, PLATE_T, 0.028, "UP_dark")
    for sx in (-1, 1):                                   # module screws in the plate's corners
        for sy in (-1, 1):
            base.cylinder((sx * (PLATE_X / 2 - 0.027), sy * 0.138, PLATE_T + 0.0015), 0.0075, 0.004, "UP_steel", segments=8)
            base.box((sx * (PLATE_X / 2 - 0.027), sy * 0.138, PLATE_T + 0.0037), (0.010, 0.0018, 0.0008), "UP_ink")
    base.box((JOY_X, BOX_Y, PLATE_T + BOX_H / 2), (BOX, BOX, BOX_H), "UP_iron", bevel=0.004)
    base.cylinder((JOY_X, BOX_Y + BOX / 2 + 0.001, PLATE_T + BOX_H * 0.48), 0.0105, 0.003, "UP_cream", axis='Y', segments=10)
    base.cylinder((JOY_X, BOX_Y + BOX / 2 + 0.0028, PLATE_T + BOX_H * 0.48), 0.0035, 0.001, "UP_ink", axis='Y', segments=8)
    top = PLATE_T + BOX_H
    base.box((JOY_X, BOX_Y, top + FLANGE_T / 2), (FLANGE, FLANGE, FLANGE_T), "UP_dark", bevel=0.0018)
    for sx in (-1, 1):                                   # flange screws
        for sy in (-1, 1):
            base.cylinder((JOY_X + sx * 0.057, BOX_Y + sy * 0.057, top + FLANGE_T + 0.0016), 0.0062, 0.0034, "UP_steel", segments=8)
            base.cylinder((JOY_X + sx * 0.057, BOX_Y + sy * 0.057, top + FLANGE_T + 0.0036), 0.0022, 0.001, "UP_ink", segments=6)
    # Boot seat: a low ring that hides the boot's foot while the stick tilts.
    base.cylinder((JOY_X, BOX_Y, top + FLANGE_T + 0.003), 0.052, 0.006, "UP_iron", segments=16)
    # Legend plate toward the player, under the stick.
    base.box((JOY_X, 0.108, PLATE_T + 0.0025), (0.128, 0.034, 0.005), "UP_paper", bevel=0.001)
    for sx in (-1, 1):
        base.cylinder((JOY_X + sx * 0.056, 0.108, PLATE_T + 0.0054), 0.0028, 0.0014, "UP_steel", segments=6)
    base.object("Torpedo_Joystick_Base")
    text_mesh("Torpedo_Joystick_Legend_Text", "TORPEDO", None, (JOY_X, 0.108, PLATE_T + 0.0054), 0.019)

    # The tilting stick: its origin is the gimbal point. No root empty and no empty pivots: the baked-axis export
    # turns objects a quarter from the third level of a hierarchy down.
    boot = Part()                                        # accordion bellows
    # The first ring reaches down into the box: tilting the stick (about 20 degrees) never opens a gap at the foot.
    boot.lathe([(0.040, -0.022), (0.046, -0.003), (0.047, 0.003), (0.033, 0.010), (0.041, 0.017), (0.029, 0.024), (0.035, 0.031),
                (0.024, 0.038), (0.029, 0.045), (0.019, 0.052), (0.019, 0.058)], "UP_rubber")
    stick = boot.object("Torpedo_Joystick_Stick", location=(JOY_X, BOX_Y, PIVOT_Z))

    grip = Part()
    grip.lathe([(0.0215, 0.055), (0.0215, 0.062)], "UP_iron")                              # clamp collar
    grip.lathe([(0.0240, 0.062), (0.0290, 0.066), (0.0290, 0.082), (0.0255, 0.085)], "UP_rubber")   # button band
    grip.lathe([(0.0255, 0.085), (0.0272, 0.092), (0.0256, 0.122), (0.0266, 0.150), (0.0292, 0.170),
                (0.0286, 0.180), (0.0235, 0.188), (0.0110, 0.192), (0.0, 0.193)], "UP_rubber")      # hand grip
    for z in (0.100, 0.115, 0.130):                       # finger grooves
        grip.lathe([(0.0270, z - 0.0012), (0.0275, z), (0.0270, z + 0.0012)], "UP_ink")
    grip.object("Torpedo_Joystick_Grip", parent=stick)

    # The small button on the grip's lower band, facing the player. Its origin is on the grip surface.
    button = Part()
    button.cylinder((0, 0.0016, 0), 0.0078, 0.0032, "UP_steel", axis='Y', segments=10)
    button.cylinder((0, 0.0040, 0), 0.0048, 0.0024, "UP_ink", axis='Y', segments=8)
    button.object("Torpedo_Joystick_Button", parent=stick, location=(0, 0.0278, 0.074))

    export(OUT_DIR / "Helm_Joystick.fbx")


# ---------------------------------------------------------------------------------------------- wire cabinet cover
# Root origin = the hinge: left edge of the cabinet frame, mid height, back face. The cover extends toward Blender -X
# (Unity +X) and toward the player (+Y). It stands 7 cm proud so plugged cables (6 cm out of the console face) fit.
COVER_W, COVER_H = 1.030, 0.670
SIDE_DEPTH = 0.070
FRONT_T = 0.008
BAR = 0.032
POST = 0.008           # corner posts and back flange, square section
FLANGE_D = 0.008
PANE = 0.003
TOP_BAR = 0.010        # slim, so the LEDs' letters are not hidden from above


def wire_cover():
    clear()
    hinge = empty("Wire_Glass_Cover_Hinge")
    w, hh = COVER_W, COVER_H / 2

    # A thin steel flange on the console, a front frame ring and four corner posts; everything between is glass,
    # so the state LEDs in the cabinet's header can be seen through the top from a standing player's view.
    frame = Part()
    front_y = SIDE_DEPTH + FRONT_T / 2
    for sz, bar in ((1, TOP_BAR), (-1, BAR)):            # top and bottom bars: front and back
        frame.box((-w / 2, front_y, sz * (hh - bar / 2)), (w, FRONT_T, bar), "UP_rustpaint", bevel=0.0018)
        frame.box((-w / 2, FLANGE_D / 2, sz * (hh - POST / 2)), (w, FLANGE_D, POST), "UP_rustpaint")
    for x in (-BAR / 2, -w + BAR / 2):                   # left and right front bars
        frame.box((x, front_y, (BAR - TOP_BAR) / 2), (BAR, FRONT_T, COVER_H - BAR - TOP_BAR), "UP_rustpaint",
                  bevel=0.0018)
    for x in (-POST / 2, -w + POST / 2):                 # back flange sides and corner posts
        frame.box((x, FLANGE_D / 2, 0), (POST, FLANGE_D, COVER_H - 2 * POST), "UP_rustpaint")
        for sz in (-1, 1):
            frame.box((x, SIDE_DEPTH / 2, sz * (hh - POST / 2)), (POST, SIDE_DEPTH, POST), "UP_rustpaint")
    frame.object("Wire_Glass_Cover_Frame", parent=hinge)

    glass = Part()                                       # the front pane laps 6 mm under the front bars
    glass.box((-w / 2, SIDE_DEPTH + PANE / 2, (BAR - TOP_BAR) / 2),
              (w - 2 * BAR + 0.012, PANE, COVER_H - BAR - TOP_BAR + 0.012), "UP_wire_cover_glass")
    side_y, side_d = (FLANGE_D + SIDE_DEPTH) / 2, SIDE_DEPTH - FLANGE_D
    for sz in (-1, 1):                                   # top and bottom panes
        glass.box((-w / 2, side_y, sz * (hh - PANE / 2)), (w - 2 * POST, side_d, PANE), "UP_wire_cover_glass")
    for x in (-PANE / 2, -w + PANE / 2):                 # side panes
        glass.box((x, side_y, 0), (PANE, side_d, COVER_H - 2 * POST), "UP_wire_cover_glass")
    glass.object("Wire_Glass_Cover_Glass", parent=hinge)

    rivets = Part()
    face = SIDE_DEPTH + FRONT_T
    xs = [-BAR / 2 - i * (w - BAR) / 6 for i in range(7)]
    for x in xs:
        rivets.cylinder((x, face + 0.001, -(hh - BAR / 2)), 0.0065, 0.003, "UP_rust", axis='Y', segments=8)
    for x in (-BAR / 2, -w + BAR / 2):
        for z in (-0.17, 0.17):
            rivets.cylinder((x, face + 0.001, z), 0.0065, 0.003, "UP_rust", axis='Y', segments=8)
    rivets.object("Wire_Glass_Cover_Rivets", parent=hinge)

    hinges = Part()
    for z in (-0.21, 0.21):
        hinges.cylinder((0.0085, 0.006, z), 0.0085, 0.120, "UP_rust", axis='Z', segments=10)
        hinges.box((-0.006, 0.0025, z), (0.018, 0.004, 0.100), "UP_rust")
    hinges.object("Wire_Glass_Cover_Hinges", parent=hinge)

    handle = Part()                                      # brass pull, like the fuse door's
    hx = -w + BAR / 2
    for z in (-0.062, 0.062):
        handle.box((hx, face + 0.008, z), (0.014, 0.016, 0.014), "UP_brass", bevel=0.001)
    handle.box((hx, face + 0.020, 0), (0.020, 0.010, 0.150), "UP_brass", bevel=0.002)
    handle.object("Wire_Glass_Cover_Handle", parent=hinge)

    export(OUT_DIR / "Helm_Wire_Cover.fbx")


# ---------------------------------------------------------------------------------------------- torpedo screen
# File origin = the hinge on the top edge of the joystick's module plate; +Z up the screen, +Y toward the player. The
# scene leans it back. Screen_Torpedo is a flat quad with 0-1 UVs (u to the viewer's right, v up) for the runtime UI.
GLASS_W, GLASS_H = 0.300, 0.1875     # 1.6 : 1
CASE_W = 0.350
RIM_TOP, RIM_BOTTOM = 0.017, 0.046   # the lower rim carries the lamps, the unit plate and the knobs
CASE_H = RIM_TOP + GLASS_H + RIM_BOTTOM
CASE_Z = 0.030                       # the casing starts above the hinge, clear of the panel's top edge
CASE_BACK, GLASS_Y, BEZEL_Y = -0.030, 0.006, 0.015


def screen_quad(name, centre_z):
    w, h = GLASS_W / 2, GLASS_H / 2
    # bottom left, bottom right, top right, top left as the player sees it (the viewer's right is Blender -X)
    corners = [(w, GLASS_Y, centre_z - h), (-w, GLASS_Y, centre_z - h),
               (-w, GLASS_Y, centre_z + h), (w, GLASS_Y, centre_z + h)]
    me = bpy.data.meshes.new(name)
    me.from_pydata(corners, [], [(0, 1, 2, 3)])
    uv = me.uv_layers.new(name="UVMap")
    for loop, st in zip(uv.data, ((0, 0), (1, 0), (1, 1), (0, 1))):
        loop.uv = st
    me.materials.append(material("UP_screen"))
    o = bpy.data.objects.new(name, me)
    bpy.context.scene.collection.objects.link(o)
    return o


def torpedo_screen():
    """A chunky 1980s military monitor: olive steel shell, dark stepped mask round the tube, lamps, plate, knobs."""
    clear()
    top = CASE_Z + CASE_H
    glass_z = CASE_Z + RIM_BOTTOM + GLASS_H / 2
    side = (CASE_W - GLASS_W) / 2
    mid = CASE_Z + CASE_H / 2

    case = Part()
    case.box((0, (CASE_BACK + 0.002) / 2, mid), (CASE_W - 0.006, 0.002 - CASE_BACK, CASE_H - 0.006), "UP_olive",
             bevel=0.010)
    # the tube's hump at the back
    case.box((0, CASE_BACK - 0.012, glass_z), (0.240, 0.026, 0.150), "UP_olive", bevel=0.011)
    case.box((0, CASE_BACK - 0.031, glass_z), (0.130, 0.014, 0.085), "UP_dark", bevel=0.006)
    for i in range(4):                                   # cooling slots on both shoulders
        for sx in (-1, 1):
            case.box((sx * 0.147, CASE_BACK - 0.0004, glass_z - 0.036 + i * 0.024), (0.036, 0.0014, 0.007), "UP_ink")
    # front frame: one thick bar per side
    front = (BEZEL_Y - 0.001) / 2 + 0.001
    depth = BEZEL_Y - 0.001
    case.box((0, front, top - RIM_TOP / 2), (CASE_W, depth, RIM_TOP), "UP_olive", bevel=0.004)
    case.box((0, front, CASE_Z + RIM_BOTTOM / 2), (CASE_W, depth, RIM_BOTTOM), "UP_olive", bevel=0.004)
    for sx in (-1, 1):
        case.box((sx * (CASE_W - side) / 2, front, glass_z), (side, depth, GLASS_H), "UP_olive", bevel=0.004)
    # the dark mask: a raised ring hugging the glass
    ring, ry, rd = 0.0075, BEZEL_Y + 0.0012, 0.0032
    for sz in (-1, 1):
        case.box((0, ry, glass_z + sz * (GLASS_H + ring) / 2), (GLASS_W + 2 * ring, rd, ring), "UP_dark", bevel=0.0012)
    for sx in (-1, 1):
        case.box((sx * (GLASS_W + ring) / 2, ry, glass_z), (ring, rd, GLASS_H), "UP_dark", bevel=0.0012)
    for sx in (-1, 1):                                   # brass screws in the corners
        for z in (top - 0.008, CASE_Z + 0.009):
            x = sx * (CASE_W / 2 - 0.0085)
            case.cylinder((x, BEZEL_Y + 0.0012, z), 0.0046, 0.003, "UP_brass", axis='Y', segments=8)
            case.box((x, BEZEL_Y + 0.0029, z), (0.0062, 0.0006, 0.0012), "UP_ink")
    low = CASE_Z + 0.0195                                # centre line of the lower rim's fittings
    for x, lens in ((0.134, "UP_green"), (0.108, "UP_amber"), (0.082, "UP_red")):    # viewer's left
        case.cylinder((x, BEZEL_Y + 0.0015, low), 0.0095, 0.004, "UP_iron", axis='Y', segments=10)
        case.cylinder((x, BEZEL_Y + 0.0048, low), 0.0060, 0.004, lens, axis='Y', segments=8, radius2=None)
    case.box((-0.004, BEZEL_Y + 0.0012, low), (0.092, 0.0026, 0.022), "UP_paper", bevel=0.0008)       # unit plate
    for x, angle in ((-0.092, 0.6), (-0.132, -0.9)):     # two bakelite knobs with a pointer line
        case.cylinder((x, BEZEL_Y + 0.0012, low), 0.0148, 0.0028, "UP_steel", axis='Y', segments=14)
        case.cylinder((x, BEZEL_Y + 0.0090, low), 0.0112, 0.013, "UP_rubber", axis='Y', segments=10)
        for k in (0.35, 0.62, 0.89):
            case.box((x + math.sin(angle) * 0.0112 * k, BEZEL_Y + 0.0158, low + math.cos(angle) * 0.0112 * k),
                     (0.0028, 0.0008, 0.0028), "UP_paper")
    # a deep hood with cheeks, to keep the cabin light off the tube
    case.box((0, 0.015, top + 0.003), (CASE_W + 0.010, 0.040, 0.007), "UP_iron", bevel=0.0022)
    for sx in (-1, 1):
        case.box((sx * (CASE_W / 2 + 0.0015), 0.022, top - 0.020), (0.006, 0.020, 0.046), "UP_iron", bevel=0.0018)
    case.object("Torpedo_Screen_Casing")
    plate = text_mesh("Torpedo_Screen_Plate_Text", "DISPLAY T-1", None, (-0.004, BEZEL_Y + 0.0028, low), 0.0135)
    plate.rotation_euler = (math.pi / 2, 0, math.pi)     # upright on the front face, read from +Y

    bracket = Part()                                     # two hinge knuckles holding it on the module plate
    for sx in (-1, 1):
        x = sx * 0.108
        bracket.cylinder((x, -0.004, 0.003), 0.0095, 0.052, "UP_iron", axis='X', segments=10)
        for ex in (-0.029, 0.029):
            bracket.cylinder((x + ex, -0.004, 0.003), 0.0055, 0.006, "UP_steel", axis='X', segments=8)
        bracket.box((x, -0.008, (CASE_Z + 0.008) / 2 + 0.002), (0.034, 0.012, CASE_Z + 0.004), "UP_iron", bevel=0.0015)
    bracket.object("Torpedo_Screen_Bracket")

    screen_quad("Screen_Torpedo", glass_z)
    export(OUT_DIR / "Helm_Torpedo_Screen.fbx")


if __name__ == "__main__":   # build_helm_sonar_screen.py imports the helpers above without building these
    joystick()
    wire_cover()
    torpedo_screen()
