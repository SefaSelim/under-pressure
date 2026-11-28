# Cabin dressing after the user's references (MAIN_GDD: Kabin dekorları ve lambalar), one FBX each:
#   Decor_BunkBed      two-tier steel military bunk with blankets, pillows, a ladder, a duffel bag and two footlockers
#   Decor_Lockers      two tiers of three crew lockers with a flag, snapshots, magnets and keepsakes
#   Decor_FirstAid     wall first aid box with a white cross and a brass name plate
#   Decor_AlarmLamp    red torpedo alarm lamp (dim glass; a separate _Glow shell that a clip switches on)
#   Decor_FlickerLamp  caged bulkhead lamp for the atmosphere flicker (same dim glass + _Glow shell)
#   Decor_WallRadio    poster, taped map, calendar and a card for the bare wall above the two-way radio
#   Decor_WallBerth    enamel sign, galley chalkboard and an IOU for the bulkhead by the crew instructions
#   Decor_WallOxygen   no-smoking sign and a cardboard note between the oxygen station and the first aid box
# Models only: no colliders. Materials are named after the cabin's UP_* materials, or UP_decor_* / UP_lamp_* of this
# folder (../Materials), and remapped in each FBX's import settings. UVs are box-projected at the cabin's texel
# density; the cards use ../Textures/T_CabinDecor_Cards.png (make_decor_cards.py).
# Every object is top level. Coordinates here are "design" coordinates: u = the viewer's right, y = out of the wall
# toward the viewer, z = up; B() turns them into Blender's. Unity: local +X = u, local -Z = y.
# Origins: back face against the wall at floor level (bunk, lockers), box bottom (first aid), mounting face (lamps).
# Painted metal is baked into one atlas per model with light rust by ../../TwoWayRadio/Source~/paint_rust.py.
# Everything must touch what holds it: photos, magnets, tape, labels and lettering sit on their surface.
# Run: blender -b --factory-startup --python Assets/Models/CabinDecor/Source~/build_cabin_decor.py [-- Decor_Name ...]
import bpy, bmesh, math, pathlib, random, sys
from mathutils import Matrix, Vector, noise
from mathutils.bvhtree import BVHTree

OUT = pathlib.Path(__file__).resolve().parent.parent
sys.path.append(str(OUT.parent / "TwoWayRadio" / "Source~"))
sys.dont_write_bytecode = True
import paint_rust
UV_PER_METRE = 0.92
ATLAS = 1024
CARDS = {  # pixel rectangles (left, top, width, height) in the cards atlas, as make_decor_cards.py paints them
    "flag": (0, 0, 760, 400), "mary": (0, 420, 200, 244), "sue": (204, 420, 200, 244), "betty": (408, 420, 200, 244),
    "joe": (612, 420, 200, 244), "linda": (816, 420, 200, 244), "postcard": (0, 680, 300, 200),
    "note": (320, 680, 300, 200), "sticker": (790, 0, 200, 200), "pennant": (790, 220, 224, 110),
}
WALL_ATLAS = (2048, 512)
WALL = {  # rectangles in the wall atlas, as make_decor_cards.py paints them
    "poster": (0, 0, 360, 500), "map": (370, 0, 580, 380), "calendar": (960, 0, 260, 360), "quiet": (1230, 0, 440, 180),
    "chalk": (1230, 190, 460, 300), "nosmoke": (1700, 0, 300, 220), "joe": (1700, 230, 280, 180),
    "callmom": (370, 390, 220, 110), "iou": (600, 390, 170, 120),
}
PREVIEW = {
    "UP_olive": (0.13, 0.14, 0.07), "UP_sage": (0.25, 0.28, 0.19), "UP_dark": (0.05, 0.05, 0.047),
    "UP_iron": (0.1, 0.11, 0.1), "UP_rubber": (0.035, 0.035, 0.03), "UP_steel": (0.18, 0.17, 0.15),
    "UP_brass": (0.4, 0.27, 0.1), "UP_cream": (0.5, 0.45, 0.28), "UP_paper": (0.66, 0.6, 0.4),
    "UP_ink": (0.02, 0.022, 0.018), "UP_red": (0.42, 0.04, 0.025), "UP_rust": (0.16, 0.07, 0.03),
    "UP_rustpaint": (0.18, 0.17, 0.09), "UP_white": (0.72, 0.7, 0.55), "UP_canvas": (0.25, 0.22, 0.13),
    "UP_amber": (0.74, 0.36, 0.05), "UP_bakelite": (0.032, 0.017, 0.012), "UP_wire_orange": (0.23, 0.045, 0.003),
    "UP_decor_wall": (0.6, 0.5, 0.35), "UP_decor_linen": (0.62, 0.55, 0.4), "UP_decor_blanket": (0.07, 0.09, 0.035), "UP_decor_duffel": (0.09, 0.11, 0.05), "UP_decor_cards": (0.5, 0.4, 0.3),
    "UP_lamp_alarm_glass": (0.12, 0.004, 0.003), "UP_lamp_alarm_glow": (1.0, 0.05, 0.02),
    "UP_lamp_flicker_glass": (0.2, 0.13, 0.05), "UP_lamp_flicker_glow": (1.0, 0.7, 0.3),
}


def B(u, y, z):
    return Vector((-u, y, z))


def material(name):
    m = bpy.data.materials.get(name)
    if m is None:
        m = bpy.data.materials.new(name)
        m.use_nodes = True
        m.node_tree.nodes.get("Principled BSDF").inputs["Base Color"].default_value = (*PREVIEW[name], 1)
    return m


class Part:
    """One mesh object with several materials. Primitives take design coordinates."""

    def __init__(self, smooth=False):
        self.bm = bmesh.new()
        self.mats = []
        self.open = []          # open faces (lettering, cards, cloth) that keep their own winding
        self.mapped = {}        # face -> list of uv per loop (the cards)
        self.smooth = smooth

    def slot(self, name):
        if name not in self.mats:
            self.mats.append(name)
        return self.mats.index(name)

    def paint(self, faces, mat):
        i = self.slot(mat)
        for f in faces:
            f.material_index = i

    def box(self, centre, size, mat, bevel=0.0, segments=1, turn=0.0):
        """size is (along u, along y, along z); turn rotates it about the viewing axis."""
        verts = bmesh.ops.create_cube(self.bm, size=1.0)["verts"]
        c = B(*centre)
        spin = Matrix.Rotation(turn, 3, 'Y')
        for v in verts:
            v.co = c + spin @ Vector((v.co[0] * size[0], v.co[1] * size[1], v.co[2] * size[2]))
        self.paint({f for v in verts for f in v.link_faces}, mat)
        if bevel > 0:
            edges = list({e for v in verts for e in v.link_edges})
            bmesh.ops.bevel(self.bm, geom=edges, offset=bevel, segments=segments, affect='EDGES', profile=0.5,
                            material=-1)

    def cylinder(self, centre, radius, length, mat, axis='z', segments=12, radius2=None):
        d = {'u': B(1, 0, 0), 'y': B(0, 1, 0), 'z': B(0, 0, 1)}[axis]
        turn = Vector((0, 0, 1)).rotation_difference(d).to_matrix().to_4x4()
        verts = bmesh.ops.create_cone(self.bm, cap_ends=True, segments=segments, radius1=radius,
                                      radius2=radius if radius2 is None else radius2, depth=length,
                                      matrix=Matrix.Translation(B(*centre)) @ turn)["verts"]
        self.paint({f for v in verts for f in v.link_faces}, mat)

    def tube(self, points, radius, mat, segments=8):
        pts = [B(*p) for p in points]
        side, rings = None, []
        for i, p in enumerate(pts):
            tangent = (pts[min(i + 1, len(pts) - 1)] - pts[max(i - 1, 0)]).normalized()
            if side is None:
                side = tangent.orthogonal()
            side = (side - tangent * side.dot(tangent)).normalized()
            other = side.cross(tangent).normalized()
            rings.append([self.bm.verts.new(p + (side * math.cos(a) + other * math.sin(a)) * radius)
                          for a in (math.tau * (k + 0.5) / segments for k in range(segments))])
        faces = [self.bm.faces.new(list(reversed(rings[0]))), self.bm.faces.new(rings[-1])]
        for a, b in zip(rings, rings[1:]):
            for k in range(segments):
                j = (k + 1) % segments
                faces.append(self.bm.faces.new((a[k], a[j], b[j], b[k])))
        self.paint(faces, mat)

    def prism(self, outline, y0, y1, mat):
        """A flat plate of any outline (u, height) standing out from y0 to y1."""
        low = [self.bm.verts.new(B(u, y0, z)) for u, z in outline]
        high = [self.bm.verts.new(B(u, y1, z)) for u, z in outline]
        faces = [self.bm.faces.new(list(reversed(low))), self.bm.faces.new(high)]
        n = len(outline)
        faces += [self.bm.faces.new((low[i], low[(i + 1) % n], high[(i + 1) % n], high[i])) for i in range(n)]
        self.paint(faces, mat)

    def dome(self, centre, ru, rz, depth, mat, segments=16, rings=5):
        """Half an ellipsoid bulging out of the wall toward the viewer, closed at the back."""
        loops = []
        for i in range(rings):
            a = i / rings * math.pi / 2
            loops.append([self.bm.verts.new(B(centre[0] + ru * math.cos(a) * math.cos(t), centre[1] + depth * math.sin(a),
                                              centre[2] + rz * math.cos(a) * math.sin(t)))
                          for t in (math.tau * k / segments for k in range(segments))])
        tip = self.bm.verts.new(B(centre[0], centre[1] + depth, centre[2]))
        faces = [self.bm.faces.new(loops[0])]
        for a, b in zip(loops, loops[1:]):
            for k in range(segments):
                j = (k + 1) % segments
                faces.append(self.bm.faces.new((a[k], a[j], b[j], b[k])))
        for k in range(segments):
            faces.append(self.bm.faces.new((loops[-1][k], loops[-1][(k + 1) % segments], tip)))
        self.paint(faces, mat)

    def grid(self, nu, nv, at, mat, uv=None):
        """An open sheet: at(s, t) in 0..1 gives a design point; seen from the viewer / from above."""
        verts = [[self.bm.verts.new(B(*at(i / nu, j / nv))) for i in range(nu + 1)] for j in range(nv + 1)]
        faces = []
        for j in range(nv):
            for i in range(nu):
                corners = [(i, j), (i + 1, j), (i + 1, j + 1), (i, j + 1)]
                f = self.bm.faces.new([verts[b][a] for a, b in corners])
                faces.append(f)
                if uv is not None:
                    self.mapped[f] = [uv(a / nu, b / nv) for a, b in corners]
        self.paint(faces, mat)
        self.open += faces

    def card(self, name, centre, width, turn=0.0, wave=None, cells=(1, 1)):
        """A picture from the atlas, width wide, facing the viewer; turned by turn radians."""
        left, top, w, h = CARDS[name]
        height = width * h / w
        c, s = math.cos(turn), math.sin(turn)

        def at(a, b):
            x, z = (a - 0.5) * width, (b - 0.5) * height
            lift = wave(a, b) if wave else 0.0
            return (centre[0] + x * c - z * s, centre[1] + lift, centre[2] + x * s + z * c)

        def uv(a, b):
            return ((left + a * w) / ATLAS, 1 - (top + (1 - b) * h) / ATLAS)

        self.grid(cells[0], cells[1], at, "UP_decor_cards", uv)

    def text(self, word, centre, size, mat, extrude=0.0, onto=None, lift=0.0016):
        """onto: a BVHTree; every point of the lettering is then laid `lift` in front of that surface."""
        curve = bpy.data.curves.new("t", 'FONT')
        curve.body, curve.size, curve.align_x, curve.align_y = word, size, 'CENTER', 'CENTER'
        curve.resolution_u, curve.offset, curve.extrude = 2, size * 0.014, extrude
        obj = bpy.data.objects.new("t", curve)
        bpy.context.scene.collection.objects.link(obj)
        mesh = obj.evaluated_get(bpy.context.evaluated_depsgraph_get()).to_mesh()
        place = Matrix.Translation(B(*centre)) @ Matrix.Rotation(math.pi, 4, 'Z') @ Matrix.Rotation(math.pi / 2, 4, 'X')
        letters = bmesh.new()
        flat = [letters.verts.new(place @ v.co) for v in mesh.vertices]
        for p in mesh.polygons:
            letters.faces.new([flat[i] for i in p.vertices])
        if onto is not None:
            bmesh.ops.triangulate(letters, faces=letters.faces[:])
            bmesh.ops.subdivide_edges(letters, edges=letters.edges[:], cuts=3, use_grid_fill=True)
            for v in letters.verts:
                hit = onto.ray_cast(Vector((v.co.x, v.co.y + 0.4, v.co.z)), Vector((0, -1, 0)), 0.8)[0]
                if hit is not None:
                    v.co.y = hit.y + lift
        copy = {v: self.bm.verts.new(v.co) for v in letters.verts}
        faces = [self.bm.faces.new([copy[v] for v in f.verts]) for f in letters.faces]
        letters.free()
        self.paint(faces, mat)
        self.open += faces
        bpy.data.objects.remove(obj, do_unlink=True)

    def object(self, name):
        keep = set(self.open)
        bmesh.ops.recalc_face_normals(self.bm, faces=[f for f in self.bm.faces if f not in keep])
        uv = self.bm.loops.layers.uv.new("UVMap")
        self.bm.normal_update()
        for f in self.bm.faces:
            if f in self.mapped:
                for loop, st in zip(f.loops, self.mapped[f]):
                    loop[uv].uv = st
                continue
            axis = max(range(3), key=lambda i: abs(f.normal[i]))
            a, b = [i for i in range(3) if i != axis]
            for loop in f.loops:
                loop[uv].uv = (loop.vert.co[a] * UV_PER_METRE + 0.13, loop.vert.co[b] * UV_PER_METRE + 0.27)
        me = bpy.data.meshes.new(name)
        self.bm.to_mesh(me)
        self.bm.free()
        for m in self.mats:
            me.materials.append(material(m))
        for p in me.polygons:
            p.use_smooth = self.smooth
        o = bpy.data.objects.new(name, me)
        bpy.context.scene.collection.objects.link(o)
        return o


def smooth01(a, b, x):
    t = min(1.0, max(0.0, (x - a) / (b - a)))
    return t * t * (3 - 2 * t)


# ------------------------------------------------------------------------------------------------------------ bunk bed
BL, BD, BH = 2.14, 0.80, 1.82          # length along the wall, depth, post height
DECKS = (0.40, 1.28)                   # height of each bed frame


def mattress(bed, bedding, z, mess, seed, blanket_to):
    """Mattress, sheet, wrinkled olive blanket hanging over the front, a folded-down band and a pillow."""
    rnd = random.Random(seed)
    top = z + 0.135
    bed.box((0, BD / 2, z + 0.075), (BL - 0.10, BD - 0.07, 0.12), "UP_decor_linen", bevel=0.035, segments=2)
    left, right = -BL / 2 + 0.06, blanket_to
    front = BD - 0.03

    def cloth(s, t):
        u = left + (right - left) * s
        wrinkle = noise.noise(Vector((u * 5.3 + seed, t * 7.1, mess * 3.0))) * 0.014 * mess
        if t < 0.72:                                                      # the top of the mattress
            y = 0.045 + (front - 0.045) * (t / 0.72)
            return (u, y, top + 0.012 + wrinkle + 0.004 * math.sin(u * 19 + t * 6) * mess)
        drop = (t - 0.72) / 0.28                                          # the part hanging in front
        hang = 0.115 + 0.035 * mess * noise.noise(Vector((u * 3.1, seed, 0.3)))
        return (u, front + 0.008 + 0.010 * math.sin(u * 15 + seed) * drop * mess,
                top + 0.012 - drop * hang + wrinkle * (1 - drop))

    bedding.grid(36, 14, lambda s, t: cloth(1 - s, t), "UP_decor_blanket")      # reversed: it faces up and out
    bedding.box((right - 0.055, BD / 2 + 0.003, top + 0.022), (0.12, BD - 0.075, 0.018), "UP_decor_linen", bevel=0.007)
    bedding.box((right - 0.055, front + 0.010, top - 0.028), (0.12, 0.012, 0.105), "UP_decor_linen", bevel=0.004)
    px = BL / 2 - 0.27 + rnd.uniform(-0.02, 0.02)
    verts = bmesh.ops.create_icosphere(bedding.bm, subdivisions=3, radius=1.0)["verts"]
    for v in verts:                                                       # a squashed, squared-off pillow
        x, y, zz = v.co
        sx = math.copysign(abs(x) ** 0.55, x)
        sy = math.copysign(abs(y) ** 0.55, y)
        dent = 1.0 - 0.35 * mess * math.exp(-((sx * 1.4) ** 2 + (sy * 1.4) ** 2))
        v.co = B(px + sx * 0.185, BD / 2 + sy * 0.27, top + 0.045 + zz * 0.052 * (dent if zz > 0 else 1.0))
    bedding.paint({f for v in verts for f in v.link_faces}, "UP_decor_linen")


def duffel(du, dy):
    """A canvas sea bag hung from the end rail: gathered neck, pleats, seams, a carry strap and a stencilled name."""
    bag, trim = Part(smooth=True), Part()
    low, high, rest = 0.60, 1.215, BD - 0.0075          # rest: the front of the end post it lies against
    profile = ((0.0, 0.004), (0.015, 0.075), (0.055, 0.118), (0.17, 0.134), (0.45, 0.128), (0.68, 0.121), (0.82, 0.103),
               (0.91, 0.068), (0.96, 0.040), (1.0, 0.030))
    segments, rings = 40, 34

    def radius(t):
        for (a, ra), (b, rb) in zip(profile, profile[1:]):
            if t <= b:
                return ra + (rb - ra) * (t - a) / (b - a)
        return profile[-1][1]

    loops = []
    for j in range(rings + 1):
        t = j / rings
        loop = []
        for i in range(segments):
            a = math.tau * i / segments
            n = noise.noise(Vector((math.cos(a) * 1.9, math.sin(a) * 1.9, t * 6.5)))
            slump = noise.noise(Vector((a * 1.1, t * 17.0, 4.0))) * smooth01(0.04, 0.2, t) * (1 - smooth01(0.3, 0.55, t))
            pleat = math.sin(a * 9 + t * 4) * 0.16 * smooth01(0.66, 0.9, t)
            r = radius(t) * (1.0 + 0.085 * n + 0.07 * slump + pleat)
            x = du + r * math.cos(a)
            y = max(rest, dy + r * 0.76 * math.sin(a))
            z = low + t * (high - low) + 0.006 * n * smooth01(0.02, 0.15, t)
            loop.append(bag.bm.verts.new(B(x, y, z)))
        loops.append(loop)
    faces = [bag.bm.faces.new(list(reversed(loops[0]))), bag.bm.faces.new(loops[-1])]
    for a, b in zip(loops, loops[1:]):
        for i in range(segments):
            k = (i + 1) % segments
            faces.append(bag.bm.faces.new((a[i], a[k], b[k], b[i])))
    bag.paint(faces, "UP_decor_duffel")
    bag.bm.normal_update()
    surface = BVHTree.FromBMesh(bag.bm)

    def front(u, z, lift):
        hit = surface.ray_cast(B(u, dy + 0.4, z), Vector((0, -1, 0)), 0.8)[0]
        return (u, hit.y + lift, z)

    def seam(t, mat, thick):
        j = round(t * rings)
        pts = [Vector((-v.co.x, v.co.y, v.co.z)) for v in loops[j]]
        trim.tube([tuple(p) for p in pts + pts[:1]], thick, mat, segments=5)

    seam(0.09, "UP_dark", 0.0030)
    seam(0.80, "UP_dark", 0.0022)
    frill = []                                                    # the gathered mouth above the cord
    for z, r in ((high - 0.004, 0.030), (high + 0.022, 0.034), (high + 0.050, 0.050)):
        frill.append([trim.bm.verts.new(B(du + r * (1 + (0.22 if i % 2 else -0.12) * smooth01(high, high + 0.05, z)) *
                                          math.cos(math.tau * i / 20),
                                          dy + r * 0.85 * math.sin(math.tau * i / 20),
                                          z + (0.006 * math.sin(i * 2.7) if z > high + 0.03 else 0.0))) for i in range(20)])
    cloth = []
    for a, b in zip(frill, frill[1:]):
        cloth += [trim.bm.faces.new((a[i], a[(i + 1) % 20], b[(i + 1) % 20], b[i])) for i in range(20)]
    cloth.append(trim.bm.faces.new(frill[-1]))
    trim.paint(cloth, "UP_decor_duffel")
    trim.tube([(du + 0.034 * math.cos(a), dy + 0.030 * math.sin(a), high + 0.008) for a in
               (math.tau * k / 16 for k in range(17))], 0.0056, "UP_canvas", segments=6)
    rail = DECKS[1] + 0.34
    trim.tube([(du - 0.030, dy, high + 0.008), (-BL / 2 + 0.040, BD + 0.004, rail + 0.010),
               (-BL / 2 + 0.022, BD - 0.030, rail + 0.019), (-BL / 2 + 0.012, BD - 0.012, rail + 0.006),
               (du + 0.030, dy, high + 0.008)], 0.0068, "UP_canvas", segments=6)
    carry = [front(du + 0.074 - 0.006 * math.sin(math.pi * k / 10), 0.775 + 0.030 * k, 0.0035) for k in range(11)]
    trim.tube(carry, 0.0048, "UP_canvas", segments=6)
    for u, y, z in (carry[0], carry[-1]):
        trim.cylinder((u, y - 0.0015, z), 0.012, 0.0045, "UP_dark", axis='y', segments=8)
    for word, size, z in (("R. COLE", 0.030, 0.940), ("U.S. NAVY", 0.022, 0.895), ("0417", 0.019, 0.857)):
        trim.text(word, (du - 0.002, dy, z), size, "UP_ink", onto=surface)
    bag.object("Decor_BunkBed_Duffel")
    trim.object("Decor_BunkBed_DuffelTrim")


def bunk_bed():
    frame, bedding, extras = Part(), Part(smooth=False), Part()
    ends = (-(BL / 2 - 0.022), BL / 2 - 0.022)
    for u in ends:
        for y in (0.028, BD - 0.028):
            frame.cylinder((u, y, BH / 2), 0.021, BH, "UP_iron", segments=10)
            frame.cylinder((u, y, BH + 0.012), 0.027, 0.026, "UP_steel", segments=10, radius2=0.012)
            frame.cylinder((u, y, 0.010), 0.034, 0.020, "UP_rust", segments=10)
        for z in DECKS:                                                    # end guard: a rail and upright bars
            frame.tube([(u, 0.028, z + 0.34), (u, BD - 0.028, z + 0.34)], 0.014, "UP_iron")
            for i in range(1, 5):
                y = 0.028 + (BD - 0.056) * i / 5
                frame.cylinder((u, y, z + 0.17), 0.0085, 0.34, "UP_steel", segments=8)
        frame.tube([(u, 0.028, BH - 0.04), (u, BD - 0.028, BH - 0.04)], 0.013, "UP_iron")
    for z in DECKS:
        for y in (0.028, BD - 0.028):
            frame.box((0, y, z), (BL - 0.06, 0.030, 0.055), "UP_rustpaint", bevel=0.004)
            for u in ends:
                frame.cylinder((u, y + (0.024 if y > 0.1 else -0.0), z), 0.0085, 0.006, "UP_rust", axis='y', segments=6)
        for u in ends:
            frame.box((u, BD / 2, z), (0.030, BD - 0.06, 0.055), "UP_rustpaint", bevel=0.004)
        for i in range(9):                                                 # the straps under the mattress
            frame.box((-BL / 2 + 0.16 + i * (BL - 0.32) / 8, BD / 2, z + 0.006), (0.075, BD - 0.07, 0.007), "UP_steel")
    # Upper safety rail along the front, on the pillow half; the ladder climbs the other half.
    z = DECKS[1] + 0.27
    frame.tube([(0.10, BD - 0.028, DECKS[1]), (0.12, BD - 0.020, z), (0.90, BD - 0.020, z), (0.92, BD - 0.028, DECKS[1])],
               0.012, "UP_iron")
    for u in (-0.62, -0.36):
        frame.tube([(u, BD + 0.040, 0.012), (u, BD + 0.026, DECKS[1] + 0.02), (u, BD + 0.012, DECKS[1] + 0.31),
                    (u, BD - 0.030, DECKS[1] + 0.34)], 0.013, "UP_iron")
        frame.cylinder((u, BD + 0.040, 0.010), 0.021, 0.020, "UP_rubber", segments=8)
    for z in (0.22, 0.56, 0.90, 1.20):
        frame.tube([(-0.62, BD + 0.033, z), (-0.36, BD + 0.033, z)], 0.011, "UP_steel")

    mattress(frame, bedding, DECKS[0] + 0.012, 1.0, 3, 0.46)
    mattress(frame, bedding, DECKS[1] + 0.012, 0.45, 11, 0.50)

    duffel(-BL / 2 + 0.13, BD + 0.078)

    # Two footlockers pushed under the lower bunk.
    for n, (u, turn) in enumerate(((0.02, 0.0), (0.66, 0.0))):
        y = BD - 0.215 + (0.035 if n == 0 else 0.0)
        extras.box((u, y, 0.1215), (0.60, 0.40, 0.235), "UP_dark", bevel=0.012)
        extras.box((u, y, 0.2535), (0.615, 0.415, 0.045), "UP_dark", bevel=0.010)
        extras.box((u, y, 0.2275), (0.605, 0.405, 0.008), "UP_ink")
        for su in (-1, 1):
            extras.box((u + su * 0.19, y + 0.206, 0.2235), (0.045, 0.014, 0.075), "UP_brass", bevel=0.003)
            extras.cylinder((u + su * 0.19, y + 0.2155, 0.2065), 0.008, 0.007, "UP_rust", axis='y', segments=8)
            for z in (0.0222, 0.2535):
                extras.box((u + su * 0.292, y + 0.199, z), (0.034, 0.014, 0.045), "UP_rustpaint", bevel=0.003)
        extras.tube([(u - 0.065, y + 0.201, 0.1465), (u - 0.055, y + 0.228, 0.1415), (u + 0.055, y + 0.228, 0.1415),
                     (u + 0.065, y + 0.201, 0.1465)], 0.007, "UP_steel")
        extras.text(("US  0417", "US  1962")[n], (u, y + 0.2007, 0.082), 0.046, "UP_cream")
    frame.object("Decor_BunkBed_Frame")
    bedding.object("Decor_BunkBed_Bedding")
    extras.object("Decor_BunkBed_Gear")


# ------------------------------------------------------------------------------------------------------------- lockers
COLUMN, TIER, LD = 0.452, 0.905, 0.42
PLINTH = 0.055


def lockers():
    body, doors, trim, keepsakes = Part(), Part(), Part(), Part()
    width = 3 * COLUMN + 0.012
    height = PLINTH + 2 * TIER
    body.box((0, LD / 2 - 0.012, PLINTH / 2), (width - 0.03, LD - 0.05, PLINTH), "UP_rustpaint", bevel=0.004)
    body.box((0, (LD - 0.022) / 2, PLINTH + TIER), (width, LD - 0.022, 2 * TIER), "UP_sage", bevel=0.006)
    body.box((0, (LD - 0.01) / 2, height + 0.008), (width + 0.014, LD - 0.006, 0.016), "UP_sage", bevel=0.004)
    face = LD - 0.004                                                     # the doors' front
    for tier in range(2):
        z0 = PLINTH + tier * TIER
        body.box((0, LD - 0.021, z0 + TIER / 2), (width - 0.014, 0.004, TIER - 0.008), "UP_ink")   # shadow gaps
        for col in range(3):
            u = (col - 1) * COLUMN
            doors.box((u, face - 0.009, z0 + TIER / 2), (COLUMN - 0.016, 0.018, TIER - 0.022), "UP_sage", bevel=0.004)
            flagged = tier == 1 and col < 2                                # under the flag: flat sheet metal
            for zv in (z0 + 0.115,) if flagged else (z0 + TIER - 0.115, z0 + 0.115):      # pressed vent louvres
                for i in range(3):
                    z = zv + (i - 1) * 0.033
                    trim.box((u, face + 0.0012, z - 0.007), (0.150, 0.004, 0.009), "UP_ink", bevel=0.001)
                    trim.box((u, face + 0.0050, z + 0.002), (0.162, 0.011, 0.011), "UP_sage", bevel=0.004)
            zl = z0 + TIER - 0.235
            if not flagged:
                trim.box((u, face + 0.002, zl), (0.108, 0.005, 0.056), "UP_steel", bevel=0.0016)
                trim.box((u, face + 0.005, zl), (0.088, 0.002, 0.038), "UP_paper")
                trim.text(str(61 + col + 3 * (1 - tier)), (u, face + 0.0066, zl), 0.032, "UP_ink")
            zh = z0 + TIER * 0.43                                          # the lever handle and keyhole
            for su in (-0.055, 0.055):
                trim.cylinder((u + su, face + 0.011, zh), 0.0105, 0.024, "UP_steel", axis='y', segments=10)
            trim.tube([(u - 0.074, face + 0.026, zh), (u + 0.074, face + 0.026, zh)], 0.0085, "UP_steel")
            trim.cylinder((u + 0.135, face + 0.002, zh), 0.012, 0.006, "UP_brass", axis='y', segments=12)
            trim.box((u + 0.135, face + 0.0055, zh), (0.003, 0.0015, 0.013), "UP_ink")
            for zk in (z0 + 0.16,) if flagged and col == 1 else (z0 + 0.16, z0 + TIER - 0.16):
                trim.cylinder((u - COLUMN / 2 + 0.012, face + 0.001, zk), 0.0065, 0.075, "UP_rustpaint", segments=8)

    upper = PLINTH + TIER
    col = lambda i: (i - 1) * COLUMN

    # The flag is taped flat to the left two upper doors: it lies on the metal with a few low creases, hem frayed.
    fw, fh = 0.70, 0.70 * 400 / 760
    fu, fz = -0.255, height - 0.020 - fh / 2
    left, top, w, h = CARDS["flag"]

    def cloth(a, b):
        """a, b: 0..1 across and up. Returns the design point of the flag."""
        loose = smooth01(0.0, 0.35, 1 - b) * smooth01(0.0, 0.2, min(a, 1 - a) + (1 - b) * 0.3)
        crease = max(0.0, math.sin(a * 19.0 + b * 3.0)) * 0.0035 + max(0.0, noise.noise(Vector((a * 7, b * 5, 1.0)))) * 0.003
        fray_x = 0.007 * noise.noise(Vector((b * 38.0, 2.0, 0.0))) * smooth01(0.93, 1.0, a)
        fray_z = 0.008 * noise.noise(Vector((a * 46.0, 7.0, 0.0))) * smooth01(0.90, 1.0, 1 - b)
        x, z = (a - 0.5) * (fw - abs(fray_x)), (b - 0.5) * fh + abs(fray_z)
        tilt = -0.012
        return (fu + x * math.cos(tilt) - z * math.sin(tilt), face + 0.0012 + crease * loose,
                fz + x * math.sin(tilt) + z * math.cos(tilt))

    keepsakes.grid(64, 30, cloth, "UP_decor_cards", lambda a, b: ((left + a * w) / ATLAS, 1 - (top + (1 - b) * h) / ATLAS))
    for a, b, lean in ((0.015, 0.985, -0.75), (0.985, 0.985, 0.75), (0.012, 0.03, 0.70)):
        u, y, z = cloth(a, b)
        keepsakes.box((u, face + 0.0024, z), (0.070, 0.0016, 0.026), "UP_cream", turn=lean)

    def pin(u, z, colour, on=0.0, r=0.013):
        """A magnet or push pin lying on the surface `on` metres in front of the door."""
        trim.cylinder((u, face + on + 0.0038, z), r, 0.008, colour, axis='y', segments=12)
        trim.cylinder((u, face + on + 0.0093, z), r * 0.55, 0.004, colour, axis='y', segments=12, radius2=r * 0.25)

    def photo(name, u, z, size, turn, colour):
        keepsakes.card(name, (u, face + 0.0008, z), size, turn=turn)
        h = size * CARDS[name][3] / CARDS[name][2]
        pin(u - math.sin(turn) * (h / 2 - 0.012), z + math.cos(turn) * (h / 2 - 0.012), colour, on=0.0008, r=0.0105)

    # Upper tier: the door under the flag keeps two snapshots below it; the right door is the busy one.
    photo("sue", col(0) - 0.065, upper + 0.255, 0.100, 0.09, "UP_red")
    photo("joe", col(0) + 0.080, upper + 0.268, 0.092, -0.11, "UP_amber")
    photo("mary", col(2) - 0.080, upper + 0.520, 0.118, 0.07, "UP_red")
    photo("betty", col(2) + 0.095, upper + 0.485, 0.105, -0.12, "UP_cream")
    keepsakes.card("note", (col(2) + 0.020, face + 0.0008, upper + 0.235), 0.175, turn=0.055)
    pin(col(2) + 0.080, upper + 0.278, "UP_amber", on=0.0008)
    keepsakes.card("sticker", (col(1) - 0.085, face + 0.0007, upper + 0.265), 0.095, turn=-0.14)
    # Lower tier.
    photo("linda", col(0) + 0.015, 0.335, 0.115, -0.06, "UP_amber")
    keepsakes.card("postcard", (col(1) - 0.030, face + 0.0008, 0.340), 0.165, turn=0.085)
    pin(col(1) - 0.088, 0.380, "UP_red", on=0.0008)
    keepsakes.card("pennant", (col(2) + 0.005, face + 0.0008, 0.335), 0.230, turn=-0.16)
    pin(col(2) - 0.095, 0.352, "UP_cream", on=0.0008, r=0.009)
    for u, z, colour in ((col(1) + 0.150, 0.600, "UP_wire_orange"), (col(0) - 0.140, upper + 0.330, "UP_cream"),
                         (col(2) - 0.150, 0.660, "UP_red"), (col(1) + 0.150, upper + 0.180, "UP_amber")):
        pin(u, z, colour)
    heart = [(col(2) + 0.150 + 0.0021 * 16 * math.sin(t) ** 3,
              upper + 0.305 + 0.0021 * (13 * math.cos(t) - 5 * math.cos(2 * t) - 2 * math.cos(3 * t) - math.cos(4 * t)))
             for t in (math.tau * i / 22 for i in range(22))]
    face_loop = [keepsakes.bm.verts.new(B(u, face + 0.007, z)) for u, z in heart]
    back_loop = [keepsakes.bm.verts.new(B(u, face - 0.0003, z)) for u, z in heart]
    sides = [keepsakes.bm.faces.new((face_loop[i], face_loop[(i + 1) % 22], back_loop[(i + 1) % 22], back_loop[i]))
             for i in range(22)]
    keepsakes.paint([keepsakes.bm.faces.new(face_loop)] + sides, "UP_red")
    # Dog tags on the middle upper handle.
    hu, hz = col(1) + 0.035, upper + TIER * 0.43
    for k, (du, drop, lean) in enumerate(((-0.012, 0.115, 0.14), (0.014, 0.140, -0.10))):
        trim.tube([(hu, face + 0.030, hz + 0.008), (hu + du * 0.5, face + 0.036, hz - drop * 0.5),
                   (hu + du, face + 0.034, hz - drop)], 0.0016, "UP_steel", segments=5)
        trim.box((hu + du + math.sin(lean) * 0.026, face + 0.034 + k * 0.003, hz - drop - 0.026), (0.034, 0.003, 0.056),
                 "UP_steel", bevel=0.012, turn=lean)
    body.object("Decor_Lockers_Body")
    doors.object("Decor_Lockers_Doors")
    trim.object("Decor_Lockers_Fittings")
    keepsakes.object("Decor_Lockers_Keepsakes")


# ------------------------------------------------------------------------------------------------------ wall pieces
# Origins: on the wall face, middle of the free rectangle's bottom edge. One image is 1 cm = 10 atlas pixels.
class Wall:
    def __init__(self):
        self.art, self.hard = Part(), Part()

    def sheet(self, name, u, z, turn=0.0, lift=0.0012, curl=0.0035):
        """A picture lying on the wall (its middle at u, z); returns at(a, b) for tape and pins."""
        left, top, w, h = WALL[name]
        width, height = w / 1000, h / 1000
        c, s = math.cos(turn), math.sin(turn)

        def at(a, b):
            x, zz = (a - 0.5) * width, (b - 0.5) * height
            loose = curl * max(0.0, 1 - 2.4 * math.hypot(min(a, 1 - a), b) )          # lower corners curl off
            ripple = 0.0012 * max(0.0, math.sin(a * 11 + b * 7))
            return (u + x * c - zz * s, lift + loose + ripple, z + x * s + zz * c)

        self.art.grid(20, 16, at, "UP_decor_wall",
                      lambda a, b: ((left + a * w) / WALL_ATLAS[0], 1 - (top + (1 - b) * h) / WALL_ATLAS[1]))
        return at

    def tape(self, at, a, b, turn):
        u, y, z = at(a, b)
        self.hard.box((u, y + 0.0008, z), (0.060, 0.0014, 0.022), "UP_cream", turn=turn)

    def pin(self, at, a, b, colour, r=0.010):
        u, y, z = at(a, b)
        self.hard.cylinder((u, y + 0.0035, z), r, 0.008, colour, axis='y', segments=10)
        self.hard.cylinder((u, y + 0.009, z), r * 0.55, 0.004, colour, axis='y', segments=10, radius2=r * 0.25)

    def plate(self, name, u, z, thick, mat, rim=0.0, screws=True, turn=0.0):
        """A board or sign standing on the wall with the picture on its front."""
        left, top, w, h = WALL[name]
        width, height = w / 1000, h / 1000
        self.hard.box((u, thick / 2, z), (width + 2 * rim, thick, height + 2 * rim), mat, bevel=0.0015, turn=turn)
        self.sheet(name, u, z, turn=turn, lift=thick + 0.0007, curl=0.0)
        if screws:
            c, s = math.cos(turn), math.sin(turn)
            for a in (-1, 1):
                for b in (-1, 1):
                    x, zz = a * (width / 2 - 0.016 + rim), b * (height / 2 - 0.016 + rim)
                    self.hard.cylinder((u + x * c - zz * s, thick + 0.0025, z + x * s + zz * c), 0.0075, 0.005, "UP_rust",
                                       axis='y', segments=8)

    def done(self, name):
        self.art.object(name + "_Art")
        self.hard.object(name + "_Fittings")


def wall_radio():
    w = Wall()
    at = w.sheet("poster", -0.495, 0.325, turn=0.022)
    for a, b, lean in ((0.06, 0.97, -0.7), (0.94, 0.97, 0.7)):
        w.tape(at, a, b, lean)
    w.pin(at, 0.08, 0.04, "UP_rust")
    at = w.sheet("map", 0.012, 0.345, turn=-0.014)
    for a, b, lean in ((0.03, 0.96, -0.75), (0.97, 0.96, 0.75), (0.03, 0.05, 0.75), (0.97, 0.05, -0.75)):
        w.tape(at, a, b, lean)
    w.pin(at, 0.125, 0.40, "UP_red", r=0.012)                                  # San Diego
    for dz in (0.0,):
        at = w.sheet("calendar", 0.475, 0.380 + dz, turn=0.010)
    left, y, z = at(0.5, 0.985)
    w.hard.box((left, y + 0.002, z), (0.268, 0.004, 0.016), "UP_iron", bevel=0.001, turn=0.010)
    w.hard.cylinder((left, y + 0.008, z), 0.006, 0.010, "UP_rust", axis='y', segments=8)
    at = w.sheet("callmom", 0.485, 0.100, turn=-0.075)
    w.pin(at, 0.5, 0.88, "UP_amber", r=0.009)
    w.done("Decor_WallRadio")


def wall_berth():
    w = Wall()
    w.plate("quiet", 0.0, 0.625, 0.004, "UP_cream", turn=0.012)
    w.plate("chalk", -0.005, 0.330, 0.012, "UP_bakelite", rim=0.024, turn=-0.016)
    w.hard.box((0.06, 0.017, 0.163), (0.050, 0.011, 0.011), "UP_white", bevel=0.003)       # the chalk on the frame
    w.hard.box((-0.005, 0.014, 0.151), (0.40, 0.028, 0.012), "UP_bakelite", bevel=0.002)   # its ledge
    at = w.sheet("iou", 0.165, 0.065, turn=0.105)
    w.pin(at, 0.5, 0.86, "UP_red", r=0.009)
    w.done("Decor_WallBerth")


def wall_oxygen():
    w = Wall()
    w.plate("nosmoke", 0.0, 0.625, 0.004, "UP_rustpaint", turn=-0.018)
    at = w.sheet("joe", 0.004, 0.340, turn=0.045)
    for a, b, lean in ((0.07, 0.94, -0.75), (0.93, 0.94, 0.75), (0.5, 0.04, 0.05)):
        w.tape(at, a, b, lean)
    w.done("Decor_WallOxygen")


# ------------------------------------------------------------------------------------------------------------ first aid
def first_aid():
    box, fittings = Part(), Part()
    w, h, d = 0.36, 0.46, 0.14
    box.box((0, 0.004, h / 2), (w + 0.03, 0.008, h - 0.06), "UP_iron", bevel=0.002)              # wall plate
    box.box((0, 0.008 + (d - 0.03) / 2, h / 2), (w, d - 0.03, h), "UP_olive", bevel=0.008)       # case
    box.box((0, d - 0.021, h / 2), (w - 0.004, 0.004, h - 0.004), "UP_ink")                      # lid seam
    box.box((0, d - 0.008, h / 2), (w, 0.022, h), "UP_olive", bevel=0.007)                       # lid
    face = d + 0.003
    a, b, mid = 0.033, 0.1075, h * 0.605
    cross = [(-a, b), (a, b), (a, a), (b, a), (b, -a), (a, -a), (a, -b), (-a, -b), (-a, -a), (-b, -a), (-b, a), (-a, a)]
    fittings.prism([(u, mid + z) for u, z in cross], face - 0.0005, face + 0.0035, "UP_white")
    for du, dz in ((-0.021, 0.094), (0.021, 0.094), (-0.021, -0.094), (0.021, -0.094), (-0.094, 0.021), (-0.094, -0.021),
                   (0.094, 0.021), (0.094, -0.021)):
        fittings.cylinder((du, face + 0.0048, h * 0.605 + dz), 0.0050, 0.0035, "UP_cream", axis='y', segments=10)
    fittings.box((0, face + 0.002, h * 0.175), (0.262, 0.005, 0.072), "UP_brass", bevel=0.0018)
    for du in (-0.119, 0.119):
        for dz in (-0.024, 0.024):
            fittings.cylinder((du, face + 0.0055, h * 0.175 + dz), 0.0048, 0.0035, "UP_rust", axis='y', segments=8)
    fittings.text("FIRST AID", (0, face + 0.0058, h * 0.175), 0.040, "UP_cream", extrude=0.0012)
    fittings.tube([(-0.072, d * 0.55, h - 0.004), (-0.070, d * 0.55, h + 0.050), (-0.058, d * 0.55, h + 0.062),
                   (0.058, d * 0.55, h + 0.062), (0.070, d * 0.55, h + 0.050), (0.072, d * 0.55, h - 0.004)],
                  0.0068, "UP_steel")
    for du in (-0.125, 0.125):                                                                    # top latches
        fittings.box((du, d - 0.022, h + 0.005), (0.050, 0.046, 0.010), "UP_steel", bevel=0.002)
        fittings.cylinder((du, d - 0.022, h + 0.013), 0.0075, 0.050, "UP_rustpaint", axis='u', segments=8)
    fittings.box((w / 2 + 0.003, d - 0.030, h * 0.52), (0.007, 0.030, 0.062), "UP_brass", bevel=0.0016)   # side catch
    for z in (h * 0.2, h * 0.8):
        fittings.cylinder((-w / 2 - 0.003, d - 0.021, z), 0.0065, 0.070, "UP_rustpaint", segments=8)
    for du in (-0.19, 0.19):
        for z in (0.07, h - 0.07):
            fittings.cylinder((du, 0.010, z), 0.0058, 0.006, "UP_rust", axis='y', segments=8)
    box.object("Decor_FirstAid_Case")
    fittings.object("Decor_FirstAid_Fittings")


# ---------------------------------------------------------------------------------------------------------------- lamps
def alarm_lamp():
    body, glass, glow = Part(), Part(), Part()
    body.cylinder((0, 0.012, 0), 0.092, 0.024, "UP_rustpaint", axis='y', segments=20)
    body.cylinder((0, 0.033, 0), 0.075, 0.020, "UP_dark", axis='y', segments=20)
    for i in range(4):
        a = math.pi / 4 + i * math.pi / 2
        body.cylinder((0.079 * math.cos(a), 0.0265, 0.079 * math.sin(a)), 0.0075, 0.008, "UP_rust", axis='y', segments=8)
    glass.dome((0, 0.042, 0), 0.056, 0.056, 0.082, "UP_lamp_alarm_glass", segments=16, rings=5)
    glow.dome((0, 0.0425, 0), 0.0568, 0.0568, 0.0830, "UP_lamp_alarm_glow", segments=16, rings=5)
    for i in range(4):                                                    # the wire cage over the dome
        a = i * math.pi / 4
        pts = [(0.068 * math.cos(t) * math.cos(a), 0.042 + 0.096 * math.sin(t), 0.068 * math.cos(t) * math.sin(a))
               for t in (math.pi * k / 12 for k in range(13))]
        body.tube(pts, 0.0036, "UP_iron", segments=6)
    for radius, depth in ((0.068, 0.043), (0.048, 0.109)):
        body.tube([(radius * math.cos(t), depth, radius * math.sin(t)) for t in (math.tau * k / 24 for k in range(25))],
                  0.0034, "UP_iron", segments=6)
    body.object("Decor_AlarmLamp_Body")
    glass.object("Decor_AlarmLamp_Glass")
    glow.object("Decor_AlarmLamp_Glow")


def flicker_lamp():
    body, glass, glow = Part(), Part(), Part()
    def plate(w, h, cut):
        a, b = w / 2, h / 2
        return [(-a + cut, -b), (a - cut, -b), (a, -b + cut), (a, b - cut), (a - cut, b), (-a + cut, b), (-a, b - cut),
                (-a, -b + cut)]

    body.prism(plate(0.250, 0.140, 0.032), 0.0, 0.022, "UP_rustpaint")
    body.prism(plate(0.205, 0.100, 0.022), 0.021, 0.035, "UP_iron")
    for du in (-0.108, 0.108):
        body.cylinder((du, 0.025, 0), 0.0072, 0.008, "UP_rust", axis='y', segments=8)
    glass.dome((0, 0.034, 0), 0.082, 0.038, 0.048, "UP_lamp_flicker_glass", segments=18, rings=4)
    glow.dome((0, 0.0345, 0), 0.0828, 0.0388, 0.0488, "UP_lamp_flicker_glow", segments=18, rings=4)
    for dz in (-0.017, 0.017):
        body.tube([(0.094 * math.cos(t), 0.032 + 0.056 * math.sin(t), dz) for t in (math.pi * k / 14 for k in range(15))],
                  0.0034, "UP_iron", segments=6)
    for du in (-0.045, 0.0, 0.045):
        reach = 0.052 * math.sqrt(max(0.0, 1 - (du / 0.094) ** 2)) + 0.004
        body.tube([(du, 0.032 + reach * math.sin(t), 0.047 * math.cos(t)) for t in (math.pi * k / 10 for k in range(11))],
                  0.0032, "UP_iron", segments=6)
    body.object("Decor_FlickerLamp_Body")
    glass.object("Decor_FlickerLamp_Glass")
    glow.object("Decor_FlickerLamp_Glow")


def export(name):
    bpy.context.view_layer.update()
    bpy.ops.object.select_all(action='DESELECT')
    for o in bpy.context.scene.objects:
        o.select_set(True)
    bpy.ops.export_scene.fbx(filepath=str(OUT / (name + ".fbx")), use_selection=True, object_types={'MESH'},
                             axis_forward='-Z', axis_up='Y', global_scale=1, apply_unit_scale=True,
                             apply_scale_options='FBX_SCALE_UNITS', bake_space_transform=True,
                             mesh_smooth_type='FACE', path_mode='STRIP', bake_anim=False)
    tris, low, high = 0, Vector((9, 9, 9)), Vector((-9, -9, -9))
    for o in bpy.context.scene.objects:
        o.data.calc_loop_triangles()
        tris += len(o.data.loop_triangles)
        for v in o.data.vertices:
            p = o.matrix_world @ v.co
            low, high = Vector(map(min, low, p)), Vector(map(max, high, p))
    print(f"MODEL {name:18} objects {len(bpy.context.scene.objects)} tris {tris:6} u {-high.x:.3f}..{-low.x:.3f} "
          f"y {low.y:.3f}..{high.y:.3f} z {low.z:.3f}..{high.z:.3f}")


# name: (builder, what holds it, paint bake or None). Paint: painted materials (metallic, smoothness), atlas size,
# solid rust share, wear scale.
METAL = {"UP_iron": (0.43, 0.26), "UP_steel": (0.43, 0.26), "UP_rustpaint": (0.0, 0.25), "UP_dark": (0.035, 0.26)}
BUILDERS = {
    "Decor_BunkBed": (bunk_bed, ("floor",), (METAL, 2048, 0.060, 1.7)),
    "Decor_Lockers": (lockers, ("floor",),
                      ({"UP_sage": (0.035, 0.26), "UP_rustpaint": (0.0, 0.25), "UP_steel": (0.43, 0.26)}, 2048, 0.040, 1.4)),
    "Decor_FirstAid": (first_aid, ("wall",),
                       ({**METAL, "UP_olive": (0.035, 0.26), "UP_white": (0.035, 0.26)}, 1024, 0.070, 1.0)),
    "Decor_AlarmLamp": (alarm_lamp, ("wall",), None),
    "Decor_FlickerLamp": (flicker_lamp, ("wall",), None),
    "Decor_WallRadio": (wall_radio, ("wall",), None),
    "Decor_WallBerth": (wall_berth, ("wall",), None),
    "Decor_WallOxygen": (wall_oxygen, ("wall",), None),
}


def bake_paint(name, paint, size, share, scale):
    objects = [o for o in bpy.context.scene.objects
               if any(m.name in paint for m in o.data.materials)]
    random.seed(name)
    feet = [((x, y, 0.0), 0.16, 0.55) for x in (-1.0, -0.5, 0.0, 0.5, 1.0) for y in (0.05, 0.75)] \
        if name != "Decor_FirstAid" else [((x, 0.14, 0.01), 0.09, 0.6) for x in (-0.18, 0.18)]
    short = name.split("_")[1]
    paint_rust.bake(objects, OUT.parent / "Gemi" / "Textures", OUT / "Textures", spots=feet,
                    material="UP_decor_paint_" + short.lower(), paint=paint, size=size, share=share, scale=scale,
                    names=(f"T_Decor_{short}_Paint", f"T_Decor_{short}_Mask"), wear=0.3)


def main(wanted):
    for name in wanted or BUILDERS:
        build, _, paint = BUILDERS[name]
        for o in list(bpy.data.objects):
            bpy.data.objects.remove(o, do_unlink=True)
        build()
        bpy.context.view_layer.update()
        if paint:
            bake_paint(name, *paint)
        export(name)


if __name__ == "__main__":
    main(sys.argv[sys.argv.index("--") + 1:] if "--" in sys.argv else [])
