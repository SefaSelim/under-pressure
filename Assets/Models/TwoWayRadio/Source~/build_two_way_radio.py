# The two-way radio on the port table (MAIN_GDD: Eğitim telsizi): a 1980s Soviet naval VHF set after the user's
# reference photo, with its carry/mounting yoke, rack pulls, loudspeaker louvres, red segment frequency readout, signal
# meter, toggles, knurled knobs and keypad, a black handset resting in a desk cradle, its coiled cord and the supply
# leads into a small terminal box. The painted metal is baked with light rust by paint_rust.py (../Textures).
# Model only: no animation, no colliders. Materials are named after the cabin's UP_* materials and remapped to them in
# the FBX's import settings (its .meta); UP_radio_paint and UP_radio_led are the radio's own (../Materials). UVs are
# box-projected at the cabin's texel density except on the baked paint, which has its own atlas.
# Every object is top level (the baked-axis export turns objects a quarter from the third level of a hierarchy down).
#
# Coordinates in this file are "design" coordinates (u = the viewer's right, y = toward the viewer, z = up), turned into
# Blender's by B(). File origin = under the case's back-bottom edge, on the table top, between case and handset.
# Run: blender -b --factory-startup --python Assets/Models/TwoWayRadio/Source~/build_two_way_radio.py
import bpy, bmesh, math, pathlib, sys
from mathutils import Matrix, Vector

HERE = pathlib.Path(__file__).resolve().parent
OUT = HERE.parent / "TwoWayRadio.fbx"
CABIN_TEXTURES = HERE.parent.parent / "Gemi" / "Textures"
sys.path.append(str(HERE))
sys.dont_write_bytecode = True
import paint_rust
UV_PER_METRE = 0.92
PREFIX = "TwoWayRadio_"
SCALE = 1.12        # larger than the real set, so the lettering reads from where a player stands

PREVIEW = {  # viewport colours only; Unity uses the real materials
    "UP_olive": (0.13, 0.14, 0.07), "UP_dark": (0.05, 0.05, 0.047), "UP_iron": (0.1, 0.11, 0.1),
    "UP_rubber": (0.035, 0.035, 0.03), "UP_steel": (0.18, 0.17, 0.15), "UP_brass": (0.4, 0.27, 0.1),
    "UP_cream": (0.5, 0.45, 0.28), "UP_paper": (0.66, 0.6, 0.4), "UP_ink": (0.02, 0.022, 0.018),
    "UP_bakelite": (0.032, 0.017, 0.012), "UP_red": (0.42, 0.04, 0.025), "UP_screen": (0.016, 0.037, 0.021),
    "UP_green": (0.19, 0.46, 0.12), "UP_amber": (0.74, 0.36, 0.05), "UP_wire_orange": (0.23, 0.045, 0.003),
    "UP_wire_black": (0.005, 0.004, 0.003), "UP_led_red": (0.11, 0.006, 0.004), "UP_lamp_green": (0.1, 0.6, 0.15),
    "UP_rust": (0.16, 0.07, 0.03), "UP_radio_led": (1.0, 0.12, 0.03),
}

# Case, in its own frame: u from CASE_U - W/2 to CASE_U + W/2, y from 0 (back) to F (face), z from 0 to H.
CASE_U, W, H, D = -0.130, 0.500, 0.210, 0.230
F = D + 0.012                       # the front panel's face
P = F + 0.0016                      # the face of the dark control panel laid on it
SCREWS = [(u, h) for u in (-0.229, 0.229) for h in (0.013, 0.193)]      # on the front panel
PULLS = [(u, h) for u in (-0.2415, 0.2415) for h in (0.050, 0.160)]     # the rack pulls' feet
FOOT, TILT = 0.008, math.radians(10)   # rear feet height; the face leans back, its lower edge raised on taller feet
CASE_M = Matrix.Translation((0, 0, FOOT)) @ Matrix.Rotation(TILT, 4, 'X')
# Handset cradle: centre on the table and the direction earpiece -> mouthpiece, turned from the viewer's right.
CRADLE_U, CRADLE_Y, CRADLE_TURN = 0.300, 0.130, math.radians(50)
HANDSET_Z = 0.012                   # the cups hang this far above the table
FORK_X = 0.052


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

    def __init__(self, matrix=None, smooth=False):
        self.bm = bmesh.new()
        self.mats = []
        self.flat = []      # open faces (lettering) that must keep their winding
        self.matrix = matrix
        self.smooth = smooth

    def slot(self, name):
        if name not in self.mats:
            self.mats.append(name)
        return self.mats.index(name)

    def _paint(self, faces, mat):
        i = self.slot(mat)
        for f in faces:
            f.material_index = i

    def box(self, centre, size, mat, bevel=0.0):
        verts = bmesh.ops.create_cube(self.bm, size=1.0)["verts"]
        c = B(*centre)
        for v in verts:
            v.co = Vector((c[i] + v.co[i] * size[i] for i in range(3)))
        self._paint({f for v in verts for f in v.link_faces}, mat)
        if bevel > 0:
            edges = list({e for v in verts for e in v.link_edges})
            bmesh.ops.bevel(self.bm, geom=edges, offset=bevel, segments=1, affect='EDGES')

    def hexahedron(self, low, high, mat):
        """Two matching quads of design points, joined into a closed solid (the wedge feet)."""
        a = [self.bm.verts.new(B(*p)) for p in low]
        b = [self.bm.verts.new(B(*p)) for p in high]
        faces = [self.bm.faces.new(a), self.bm.faces.new(b)]
        for k in range(4):
            j = (k + 1) % 4
            faces.append(self.bm.faces.new((a[k], a[j], b[j], b[k])))
        self._paint(faces, mat)

    def cylinder(self, centre, radius, length, mat, axis='z', segments=12, radius2=None):
        d = {'u': B(1, 0, 0), 'y': B(0, 1, 0), 'z': B(0, 0, 1)}[axis] if isinstance(axis, str) else B(*axis).normalized()
        turn = Vector((0, 0, 1)).rotation_difference(d).to_matrix().to_4x4()
        verts = bmesh.ops.create_cone(self.bm, cap_ends=True, segments=segments, radius1=radius,
                                      radius2=radius if radius2 is None else radius2, depth=length,
                                      matrix=Matrix.Translation(B(*centre)) @ turn)["verts"]
        self._paint({f for v in verts for f in v.link_faces}, mat)

    def lathe(self, centre, profile, mat, segments=16):
        """Revolve (radius, height) points about a vertical axis through centre; both ends are capped."""
        c = B(*centre)
        rings = [[self.bm.verts.new(c + Vector((r * math.cos(2 * math.pi * (k + 0.5) / segments),
                                                r * math.sin(2 * math.pi * (k + 0.5) / segments), z)))
                  for k in range(segments)] for r, z in profile]
        faces = [self.bm.faces.new(list(reversed(rings[0]))), self.bm.faces.new(rings[-1])]
        for a, b in zip(rings, rings[1:]):
            for k in range(segments):
                j = (k + 1) % segments
                faces.append(self.bm.faces.new((a[k], a[j], b[j], b[k])))
        self._paint(faces, mat)

    def tube(self, points, rx, mat, ry=None, segments=8, up=(0, 0, 1)):
        """A capped sweep along design points: an ellipse rx (sideways) by ry (toward up); 4 segments = a bar."""
        ry = rx if ry is None else ry
        pts = [B(*p) for p in points]
        side = None
        rings = []
        for i, p in enumerate(pts):
            tangent = (pts[min(i + 1, len(pts) - 1)] - pts[max(i - 1, 0)]).normalized()
            guide = B(*up) if side is None else side
            if side is None:
                side = tangent.cross(guide)
                if side.length < 1e-4:
                    side = tangent.cross(B(0, 1, 0))
            side = (side - tangent * side.dot(tangent)).normalized()     # carried along: no twisting
            other = side.cross(tangent).normalized()
            ring = []
            for k in range(segments):
                a = 2 * math.pi * (k + 0.5) / segments
                s = math.sqrt(2) if segments == 4 else 1.0               # a bar's rx, ry are half widths
                ring.append(self.bm.verts.new(p + side * (rx * s * math.cos(a)) + other * (ry * s * math.sin(a))))
            rings.append(ring)
        faces = [self.bm.faces.new(list(reversed(rings[0]))), self.bm.faces.new(rings[-1])]
        for a, b in zip(rings, rings[1:]):
            for k in range(segments):
                j = (k + 1) % segments
                faces.append(self.bm.faces.new((a[k], a[j], b[j], b[k])))
        self._paint(faces, mat)

    def poly(self, points, y, mat):
        """A flat shape on a face that looks at the viewer; points are (u, height), in either winding."""
        area = sum(a[0] * b[1] - b[0] * a[1] for a, b in zip(points, points[1:] + points[:1]))
        pts = points if area > 0 else points[::-1]
        face = self.bm.faces.new([self.bm.verts.new(B(u, y, h)) for u, h in pts])
        self._paint([face], mat)
        self.flat.append(face)

    def line(self, a, b, width, y, mat):
        """A straight painted stroke between two (u, height) points."""
        dx, dz = b[0] - a[0], b[1] - a[1]
        k = width / 2 / math.hypot(dx, dz)
        nx, nz = -dz * k, dx * k
        self.poly([(a[0] + nx, a[1] + nz), (b[0] + nx, b[1] + nz), (b[0] - nx, b[1] - nz), (a[0] - nx, a[1] - nz)], y, mat)

    def text(self, word, centre, size, mat):
        """Flat lettering on a face that looks at the viewer."""
        curve = bpy.data.curves.new("t", 'FONT')
        curve.body, curve.size, curve.align_x, curve.align_y = word, size, 'CENTER', 'CENTER'
        curve.resolution_u = 2
        curve.offset = size * 0.012      # a little bolder, so it holds up at standing distance
        obj = bpy.data.objects.new("t", curve)
        bpy.context.scene.collection.objects.link(obj)
        mesh = obj.evaluated_get(bpy.context.evaluated_depsgraph_get()).to_mesh()
        place = Matrix.Translation(B(*centre)) @ Matrix.Rotation(math.pi, 4, 'Z') @ Matrix.Rotation(math.pi / 2, 4, 'X')
        verts = [self.bm.verts.new(place @ v.co) for v in mesh.vertices]
        faces = [self.bm.faces.new([verts[i] for i in p.vertices]) for p in mesh.polygons]
        self._paint(faces, mat)
        self.flat += faces
        bpy.data.objects.remove(obj, do_unlink=True)

    def object(self, name, pivot=(0, 0, 0)):
        flat = set(self.flat)
        bmesh.ops.recalc_face_normals(self.bm, faces=[f for f in self.bm.faces if f not in flat])
        if self.matrix is not None:
            bmesh.ops.transform(self.bm, matrix=self.matrix, verts=self.bm.verts)
        uv = self.bm.loops.layers.uv.new("UVMap")
        self.bm.normal_update()
        for f in self.bm.faces:
            axis = max(range(3), key=lambda i: abs(f.normal[i]))
            u, v = [i for i in range(3) if i != axis]
            for loop in f.loops:
                loop[uv].uv = (loop.vert.co[u] * UV_PER_METRE + 0.13, loop.vert.co[v] * UV_PER_METRE + 0.27)
        bmesh.ops.scale(self.bm, vec=(SCALE,) * 3, verts=self.bm.verts)
        origin = (self.matrix or Matrix.Identity(4)) @ B(*pivot) * SCALE
        bmesh.ops.translate(self.bm, vec=-origin, verts=self.bm.verts)
        me = bpy.data.meshes.new(PREFIX + name)
        self.bm.to_mesh(me)
        self.bm.free()
        for m in self.mats:
            me.materials.append(material(m))
        for p in me.polygons:
            p.use_smooth = self.smooth
        o = bpy.data.objects.new(PREFIX + name, me)
        bpy.context.scene.collection.objects.link(o)
        o.location = origin
        return o


def cu(u):
    """A position across the case, measured from its middle."""
    return CASE_U + u


def screw(part, u, h, radius=0.0055, mat="UP_steel"):
    part.cylinder((u, F + 0.0036, h), radius, 0.0028, mat, axis='y', segments=8)
    part.box((u, F + 0.0053, h), (radius * 1.4, 0.0007, radius * 0.26), "UP_ink")


# ------------------------------------------------------------------------------------------------------------ the set
def case():
    p = Part(CASE_M)
    p.box((cu(0), D / 2, H / 2), (W - 0.012, D, H - 0.010), "UP_olive", bevel=0.012)
    p.box((cu(0), D - 0.004, H / 2), (W - 0.006, 0.008, H - 0.004), "UP_rubber", bevel=0.002)     # seal behind panel
    p.box((cu(0), D + 0.006, H / 2), (W, 0.012, H), "UP_olive", bevel=0.0035)                      # front panel
    p.box((cu(0), F + 0.0008, 0.1040), (0.462, 0.0016, 0.145), "UP_dark", bevel=0.0007)            # control panel
    for i in range(11):                                                                          # heat sink
        u = cu(-0.180 + i * 0.036)
        p.box((u, -0.011, H * 0.66), (0.007, 0.026, H * 0.74), "UP_iron", bevel=0.0012)
    p.box((cu(0), -0.002, H * 0.35), (0.400, 0.008, 0.020), "UP_iron", bevel=0.0012)
    for i in range(7):                                                                           # top cooling slots
        p.box((cu(-0.105 + i * 0.035), 0.115, H - 0.0052), (0.012, 0.085, 0.0016), "UP_ink")
    for z in (0.050, 0.078):                                                                     # supply glands
        p.cylinder((cu(0.222), -0.006, z), 0.010, 0.016, "UP_dark", axis='y', segments=8)
    p.cylinder((cu(W / 2 + 0.002), 0.187, 0.055), 0.017, 0.012, "UP_steel", axis='u', segments=10)  # handset socket
    p.cylinder((cu(W / 2 + 0.013), 0.187, 0.055), 0.012, 0.016, "UP_rubber", axis='u', segments=10)

    # Aged name strip with a red star, stamped maker's line under the panel, screws and the two rack pulls.
    p.box((cu(0), F + 0.0012, 0.1928), (0.430, 0.0024, 0.0215), "UP_paper", bevel=0.0008)
    star = [(cu(-0.196) + r * math.sin(i * math.pi / 5), 0.1928 + r * math.cos(i * math.pi / 5))
            for i, r in enumerate([0.0082, 0.0034] * 5)]
    p.poly(star, F + 0.0027, "UP_red")
    p.text("RADIOSTANTSIYA  R-48", (cu(-0.094), F + 0.0028, 0.1928), 0.0128, "UP_ink")
    p.text("SVYAZ / POST 03", (cu(0.132), F + 0.0028, 0.1928), 0.0128, "UP_ink")
    p.text("ZAV. No 0417     1984", (cu(-0.118), F + 0.0006, 0.0170), 0.0092, "UP_paper")
    p.text("SDELANO V SSSR", (cu(0.130), F + 0.0006, 0.0170), 0.0092, "UP_paper")
    for i, (u, h) in enumerate(SCREWS):
        screw(p, cu(u), h, 0.0052, "UP_rust" if i in (0, 3) else "UP_steel")
    for u in (-0.2415, 0.2415):
        for h in (0.050, 0.160):
            p.cylinder((cu(u), F + 0.0105, h), 0.0042, 0.021, "UP_steel", axis='y', segments=8)
            p.cylinder((cu(u), F + 0.0012, h), 0.0070, 0.0024, "UP_rust", axis='y', segments=8)
        p.cylinder((cu(u), F + 0.021, 0.105), 0.0048, 0.122, "UP_steel", axis='z', segments=10)

    for u in (-0.095, 0.0745):                                                                    # printed zone lines
        p.line((cu(u), 0.040), (cu(u), 0.170), 0.0013, P + 0.0003, "UP_paper")

    # Readout bezel and the signal meter's fixed parts.
    p.box((cu(-0.010), P + 0.0022, 0.1500), (0.156, 0.0044, 0.037), "UP_steel", bevel=0.0016)
    mu, pivot_h = cu(-0.048), 0.0845
    p.box((mu, P + 0.0022, 0.1015), (0.082, 0.0044, 0.050), "UP_steel", bevel=0.0016)
    p.box((mu, P + 0.0046, 0.1015), (0.072, 0.0014, 0.041), "UP_paper")
    face = P + 0.0056
    for i in range(11):
        a = math.radians(-50 + i * 10)
        r0, r1 = 0.0262, 0.0318 if i % 5 == 0 else 0.0298
        p.line((mu + r0 * math.sin(a), pivot_h + r0 * math.cos(a)), (mu + r1 * math.sin(a), pivot_h + r1 * math.cos(a)),
               0.0010, face, "UP_red" if i >= 8 else "UP_ink")
        if i < 10:
            b = a + math.radians(10)
            p.line((mu + r0 * math.sin(a), pivot_h + r0 * math.cos(a)), (mu + r0 * math.sin(b), pivot_h + r0 * math.cos(b)),
                   0.0008, face, "UP_red" if i >= 7 else "UP_ink")
    p.text("SIGNAL", (mu, face, 0.0985), 0.0068, "UP_ink")

    # Keypad: ivory keys, black digits, small red second functions, a red emergency channel.
    keys = [("1", "SKAN"), ("2", "ZAP"), ("3", "STER"), ("4", "VYZ"), ("5", "VREM"), ("6", "DVA"),
            ("7", "SVET"), ("8", "PAM"), ("9", "MOSCH"), ("0", ""), ("SDVIG", ""), ("16", "")]
    for i, (digit_, legend) in enumerate(keys):
        u = cu(0.102 + (i % 3) * 0.049)
        h = 0.153 - (i // 3) * 0.032
        cap = {"16": "UP_red", "SDVIG": "UP_wire_orange"}.get(digit_, "UP_cream")
        p.box((u, P + 0.0012, h), (0.044, 0.0024, 0.029), "UP_ink", bevel=0.0008)       # key well
        p.box((u, P + 0.0055, h), (0.039, 0.008, 0.0245), cap, bevel=0.0028)
        top = P + 0.0100
        if legend:
            p.text(legend, (u - 0.0042, top, h + 0.0058), 0.0070, "UP_red")
        ink = "UP_paper" if digit_ == "16" else "UP_ink"
        size = 0.0092 if digit_ == "SDVIG" else 0.0150 if legend else 0.0185
        p.text(digit_, (u + (0.0060 if legend else 0), top, h - (0.0032 if legend else 0)), size, ink)

    p.text("SHUM", (cu(-0.071), P + 0.0006, 0.0714), 0.0082, "UP_paper")
    p.text("GROM", (cu(-0.026), P + 0.0006, 0.0714), 0.0082, "UP_paper")
    p.text("SET", (cu(0.021), P + 0.0006, 0.0835), 0.0078, "UP_paper")
    p.text("VYZOV", (cu(0.053), P + 0.0006, 0.0835), 0.0078, "UP_paper")
    for u in (0.021, 0.053):                                                                      # lamp collars
        p.cylinder((cu(u), P + 0.0025, 0.1205), 0.0092, 0.005, "UP_steel", axis='y', segments=12)
    p.cylinder((cu(0.044), P + 0.001, 0.052), 0.0255, 0.002, "UP_steel", axis='y', segments=24)   # dial escutcheon
    for i in range(9):
        a = math.radians(-120 + i * 30)
        p.line((cu(0.044) + 0.0225 * math.sin(a), 0.052 + 0.0225 * math.cos(a)),
               (cu(0.044) + 0.0250 * math.sin(a), 0.052 + 0.0250 * math.cos(a)), 0.0009, P + 0.0023, "UP_ink")
    p.object("Case")


def speaker():
    p = Part(CASE_M)
    u = cu(-0.162)
    p.box((u, P + 0.0006, 0.1040), (0.114, 0.0012, 0.128), "UP_ink")
    for i in range(9):
        p.box((u, P + 0.0035, 0.0485 + i * 0.01385), (0.112, 0.0062, 0.0064), "UP_olive", bevel=0.0018)
    for side in (-1, 1):
        p.box((u + side * 0.0595, P + 0.0037, 0.1040), (0.0072, 0.0070, 0.134), "UP_olive", bevel=0.0018)
        p.box((u, P + 0.0037, 0.1040 + side * 0.0668), (0.120, 0.0070, 0.0060), "UP_olive", bevel=0.0018)
    p.object("Speaker_Grille", pivot=(u, P, 0.1040))


SEGMENTS = {"0": "abcdef", "1": "bc", "5": "acdfg", "6": "acdefg", "8": "abcdefg"}


def digit(lit, dark, char, u, h, y):
    """A slanted seven segment digit: lit segments into one part, the dim rest into the other."""
    w, hh, t, lean = 0.0052, 0.0100, 0.0026, 0.12
    ends = {"a": ((-w, hh), (w, hh)), "b": ((w, hh), (w, 0)), "c": ((w, 0), (w, -hh)), "d": ((-w, -hh), (w, -hh)),
            "e": ((-w, 0), (-w, -hh)), "f": ((-w, hh), (-w, 0)), "g": ((-w, 0), (w, 0))}
    for name, (a, b) in ends.items():
        dx, dz = b[0] - a[0], b[1] - a[1]
        length = math.hypot(dx, dz)
        ax, az = dx / length, dz / length
        nx, nz = -az * t / 2, ax * t / 2
        a0 = (a[0] + ax * 0.0004, a[1] + az * 0.0004)
        b0 = (b[0] - ax * 0.0004, b[1] - az * 0.0004)
        a1 = (a0[0] + ax * t / 2, a0[1] + az * t / 2)
        b1 = (b0[0] - ax * t / 2, b0[1] - az * t / 2)
        shape = [a0, (a1[0] + nx, a1[1] + nz), (b1[0] + nx, b1[1] + nz), b0, (b1[0] - nx, b1[1] - nz),
                 (a1[0] - nx, a1[1] - nz)]
        on = name in SEGMENTS[char]
        (lit if on else dark).poly([(u + x + z * lean, h + z) for x, z in shape], y,
                                   "UP_radio_led" if on else "UP_led_red")


def screen():
    glass, lit = Part(CASE_M), Part(CASE_M)
    h, y = 0.1500, P + 0.0056
    glass.box((cu(-0.010), P + 0.0046, h), (0.146, 0.0012, 0.029), "UP_ink")
    for char, u in zip("156800", (-0.067, -0.0505, -0.034, -0.0125, 0.004, 0.0205)):
        digit(lit, glass, char, cu(u), h, y)
    lit.poly([(cu(-0.0245) + 0.0017 * math.cos(i * math.pi / 3), h - 0.0098 + 0.0017 * math.sin(i * math.pi / 3))
              for i in range(6)], y, "UP_radio_led")
    glass.text("MGTS", (cu(0.046), y, h - 0.0062), 0.0078, "UP_paper")
    glass.object("Screen", pivot=(cu(-0.010), P + 0.005, h))
    lit.object("Screen_Text", pivot=(cu(-0.010), P + 0.005, h))


def meter_needle():
    p = Part(CASE_M)
    u, h, a = cu(-0.048), 0.0845, math.radians(-28)
    tip = (u + 0.0305 * math.sin(a), h + 0.0305 * math.cos(a))
    p.line((u, h), tip, 0.0012, P + 0.0066, "UP_red")
    p.cylinder((u, P + 0.0067, h), 0.0038, 0.0024, "UP_ink", axis='y', segments=10)
    p.object("Meter_Needle", pivot=(u, P + 0.0066, h))


def knob(name, u, h, radius, length):
    """A knurled black knob with a turned metal cap and a pointer line."""
    p = Part(CASE_M)
    u = cu(u)
    p.cylinder((u, P + 0.0019, h), radius * 1.10, 0.004, "UP_steel", axis='y', segments=18)
    p.cylinder((u, P + 0.005 + length / 2, h), radius * 0.93, length, "UP_rubber", axis='y', segments=18)
    for i in range(18):
        a = (i + 0.5) * math.tau / 18
        p.box((u + radius * 0.93 * math.cos(a), P + 0.005 + length * 0.46, h + radius * 0.93 * math.sin(a)),
              (radius * 0.17, length * 0.84, radius * 0.17), "UP_rubber")
    face = P + 0.005 + length
    p.cylinder((u, face + 0.0009, h), radius * 0.72, 0.0022, "UP_steel", axis='y', segments=18)
    p.line((u, h + radius * 0.10), (u, h + radius * 0.68), radius * 0.15, face + 0.0022, "UP_ink")
    p.object(name, pivot=(u, P, h))


def toggle(name, u, h, up):
    p = Part(CASE_M)
    u = cu(u)
    p.cylinder((u, P + 0.0020, h), 0.0072, 0.0040, "UP_steel", axis='y', segments=6)
    p.cylinder((u, P + 0.0052, h), 0.0042, 0.0030, "UP_steel", axis='y', segments=10)
    tip = (u, P + 0.0205, h + (0.0068 if up else -0.0068))
    p.tube([(u, P + 0.0055, h), tip], 0.0022, "UP_steel", segments=8)
    p.cylinder(tip, 0.0036, 0.0050, "UP_steel", axis='y', segments=10, radius2=0.0022)
    p.object(name, pivot=(u, P + 0.005, h))


def lamp(name, u, h, mat):
    p = Part(CASE_M)
    p.cylinder((cu(u), P + 0.0068, h), 0.0064, 0.004, mat, axis='y', segments=12)
    p.cylinder((cu(u), P + 0.0097, h), 0.0064, 0.0022, mat, axis='y', segments=12, radius2=0.0030)
    p.object(name, pivot=(cu(u), P, h))


def yoke():
    """The black mounting yoke of the reference: it pivots on the sides and doubles as the carry handle."""
    p = Part(CASE_M)
    arm = W / 2 + 0.010
    top = H + 0.050
    for s in (-1, 1):
        u = cu(s * arm)
        p.tube([(u, 0.128, 0.083), (u, 0.116, 0.108), (u, 0.062, top - 0.014), (u, 0.050, top)],
               0.0042, "UP_dark", ry=0.021, segments=4, up=(0, 1, 0))
        p.cylinder((u, 0.125, 0.095), 0.024, 0.010, "UP_dark", axis='u', segments=14)
        p.cylinder((cu(s * (arm + 0.014)), 0.125, 0.095), 0.0185, 0.020, "UP_rubber", axis='u', segments=8)
        p.cylinder((cu(s * (W / 2 - 0.001)), 0.125, 0.095), 0.016, 0.012, "UP_iron", axis='u', segments=10)
    p.box((cu(0), 0.050, top), (2 * arm + 0.009, 0.043, 0.009), "UP_dark", bevel=0.0022)
    for s in (-1, 1):
        p.cylinder((cu(s * 0.205), 0.050, top + 0.0055), 0.0058, 0.003, "UP_steel", segments=8)
    p.object("Yoke")


def feet():
    """Wedge feet standing on the table, their tops on the leaning underside."""
    p = Part()
    for s in (-1, 1):
        for y0, y1 in ((0.014, 0.052), (D - 0.060, D - 0.014)):
            u0, u1 = sorted((cu(s * 0.175), cu(s * 0.222)))
            top = []
            for u, y in ((u0, y0), (u1, y0), (u1, y1), (u0, y1)):
                v = CASE_M @ B(u, y, 0.007)        # a little inside the rounded underside
                top.append((u, v.y, v.z))
            p.hexahedron([(u, y, 0.0) for u, y, _ in top], top, "UP_rubber")
    p.object("Feet")


# ----------------------------------------------------------------------------------------------------- handset side
def handset_matrix(z):
    return Matrix.Translation(B(CRADLE_U, CRADLE_Y, z)) @ Matrix.Rotation(-CRADLE_TURN, 4, 'Z')


def grip_height(x):
    return 0.040 + 0.028 * max(0.0, 1 - (x / 0.095) ** 2)


def cradle():
    p = Part(handset_matrix(0.0))
    p.box((0, 0, 0.004), (0.124, 0.092, 0.008), "UP_dark", bevel=0.0025)
    for sx in (-1, 1):
        for sy in (-1, 1):
            p.cylinder((sx * 0.046, sy * 0.033, 0.0092), 0.0052, 0.0028, "UP_rust", segments=8)
    p.box((0, 0, 0.017), (0.088, 0.028, 0.020), "UP_olive", bevel=0.003)
    saddle = HANDSET_Z + grip_height(FORK_X) - 0.013          # the grip's underside rests on it
    for s in (-1, 1):
        x = s * FORK_X
        p.box((x * 0.82, 0, (0.024 + saddle - 0.006) / 2), (0.014, 0.018, saddle - 0.006 - 0.022), "UP_iron", bevel=0.002)
        p.box((x * 0.90, 0, saddle - 0.0045), (0.022, 0.056, 0.009), "UP_iron", bevel=0.002)
        for sy in (-1, 1):
            p.box((x, sy * 0.0238, saddle + 0.010), (0.012, 0.0075, 0.024), "UP_iron", bevel=0.0022)
            p.box((x, sy * 0.0222, saddle + 0.0035), (0.010, 0.0050, 0.009), "UP_rubber", bevel=0.001)
    p.object("Handset_Cradle")


def handset():
    p = Part(handset_matrix(HANDSET_Z))
    for s in (-1, 1):
        x = s * 0.105
        p.lathe((x, 0, 0), [(0.031, 0.000), (0.040, 0.004), (0.040, 0.014), (0.0355, 0.018),
                            (0.0295, 0.040), (0.021, 0.050), (0.010, 0.0525)], "UP_rubber")
        p.lathe((x, 0, 0), [(0.0402, 0.0145), (0.0385, 0.0175)], "UP_steel")
        p.cylinder((x, 0, -0.0004), 0.026, 0.0016, "UP_dark", segments=16)
        for k in range(7):                                        # sound holes
            a = k * math.pi / 3
            r = 0.0 if k == 6 else 0.013
            p.cylinder((x + r * math.cos(a), r * math.sin(a), -0.0014), 0.0028, 0.0008, "UP_ink", segments=6)
    xs = [-0.100 + i * 0.0125 for i in range(17)]
    p.tube([(x, 0, grip_height(x)) for x in xs], 0.0185, "UP_rubber", ry=0.013, segments=12)
    x = 0.026                                                     # press-to-talk bar
    slope = math.atan((grip_height(x + 0.02) - grip_height(x - 0.02)) / 0.04)
    path = [(x + t * math.cos(slope), 0, grip_height(x + t) + 0.0138) for t in (-0.024, -0.012, 0.0, 0.012, 0.024)]
    p.tube(path, 0.0085, "UP_red", ry=0.0036, segments=8)
    p.cylinder((0.146, 0, 0.011), 0.0085, 0.022, "UP_rubber", axis='u', segments=8)   # cord boot
    p.object("Handset", pivot=(0, 0, grip_height(0)))


def catmull(points, per_span=24):
    pts = [Vector(p) for p in points]
    pts = [pts[0] * 2 - pts[1]] + pts + [pts[-1] * 2 - pts[-2]]
    out = []
    for a, b, c, d in zip(pts, pts[1:], pts[2:], pts[3:]):
        for i in range(per_span):
            t = i / per_span
            out.append(0.5 * ((2 * b) + (c - a) * t + (2 * a - 5 * b + 4 * c - d) * t * t
                              + (3 * b - a - 3 * c + d) * t * t * t))
    out.append(pts[-2])
    return out


def cord_ends():
    """Where the coiled cord leaves the radio's socket and enters the handset's boot (design coordinates)."""
    s = CASE_M @ B(cu(W / 2 + 0.020), 0.187, 0.055)
    m = handset_matrix(HANDSET_Z) @ B(0.155, 0, 0.011)
    return (-s.x, s.y, s.z), (-m.x, m.y, m.z)


def cord():
    coil, wire, pitch, per_turn = 0.0108, 0.0029, 0.0098, 7
    floor = coil + wire + 0.0001
    socket, boot = cord_ends()
    way = [socket, (socket[0] + 0.030, socket[1] + 0.004, socket[2] - 0.010), (0.188, 0.205, 0.045),
           (0.196, 0.262, floor), (0.245, 0.340, floor), (0.335, 0.372, floor), (0.418, 0.340, floor),
           (0.440, 0.292, floor + 0.002), (boot[0] + 0.016, boot[1] + 0.018, boot[2]), boot]
    line = catmull(way)
    length = [0.0]
    for a, b in zip(line, line[1:]):
        length.append(length[-1] + (b - a).length)
    total = length[-1]
    count = int(total / pitch * per_turn)
    path, j, side = [], 0, None
    for i in range(count + 1):
        s = total * i / count
        while j < len(line) - 2 and length[j + 1] < s:
            j += 1
        t = (s - length[j]) / max(length[j + 1] - length[j], 1e-9)
        c = line[j].lerp(line[j + 1], t)
        tangent = (line[j + 1] - line[j]).normalized()
        side = tangent.orthogonal() if side is None else side
        side = (side - tangent * side.dot(tangent)).normalized()
        ramp = max(0.0, min(1.0, s / 0.022, (total - s) / 0.022))     # straight leads at both ends
        a = 2 * math.pi * s / pitch
        v = c + (side * math.cos(a) + tangent.cross(side) * math.sin(a)) * (coil * ramp)
        v.z = max(v.z, wire)                                          # never through the table top
        path.append(tuple(v))
    p = Part(smooth=True)
    p.tube(path, wire, "UP_wire_black", segments=5)
    p.object("Handset_Cord")


def supply():
    """Red and black supply leads from the back of the case into a terminal box screwed to the table."""
    p = Part()
    bu, by = 0.178, -0.072
    p.box((bu, by, 0.017), (0.064, 0.040, 0.034), "UP_dark", bevel=0.004)
    p.box((bu, by, 0.0352), (0.046, 0.026, 0.003), "UP_steel", bevel=0.0008)
    for su in (-1, 1):
        p.cylinder((bu + su * 0.016, by, 0.0376), 0.0045, 0.0025, "UP_brass", segments=8)
    for z, mat, dy, into in ((0.078, "UP_red", -0.010, 0.027), (0.050, "UP_wire_black", 0.008, 0.016)):
        g = CASE_M @ B(cu(0.222), -0.012, z)
        start = (-g.x, g.y, g.z)
        way = [start, (start[0] + 0.004, start[1] - 0.022, start[2] - 0.006),
               (0.118, by + dy - 0.006, into + 0.012), (bu - 0.047, by + dy, into), (bu - 0.028, by + dy, into)]
        p.tube([tuple(v) for v in catmull(way, 8)], 0.0042, mat, segments=6)
        p.cylinder((bu - 0.035, by + dy, into), 0.0068, 0.008, "UP_rubber", axis='u', segments=8)
    p.object("Supply_Leads")


def rust_paint():
    """Bakes the painted metal with light rust: heaviest around screws, pivots, pull feet and the case's low corners."""
    def at(u, y, h):
        return tuple((CASE_M @ B(cu(u), y, h)) * SCALE)

    spots = [(at(u, F, h), 0.014, 1.0) for u, h in SCREWS]
    spots += [(at(u, F, h), 0.014, 0.8) for u, h in PULLS]
    spots += [(at(s * (W / 2 + 0.012), 0.125, 0.095), 0.030, 0.9) for s in (-1, 1)]      # yoke pivots
    spots += [(at(s * (W / 2 + 0.010), 0.052, H + 0.048), 0.028, 0.7) for s in (-1, 1)]  # yoke corners
    spots += [(at(s * W / 2, y, 0.010), 0.045, 0.7) for s in (-1, 1) for y in (0.02, D)]  # low corners
    for sx in (-1, 1):
        for sy in (-1, 1):
            spots.append((tuple((handset_matrix(0.0) @ B(sx * 0.046, sy * 0.033, 0.009)) * SCALE), 0.012, 0.8))

    back = CASE_M.inverted()
    np = paint_rust.np

    def face_frame(points, normals):
        local = np.array(back)
        q = (points / SCALE) @ local[:3, :3].T + local[:3, 3]
        u, y, h = -q[:, 0] - CASE_U, q[:, 1], q[:, 2]
        ahead = np.array(CASE_M.to_3x3() @ Vector((0, 1, 0)))
        facing = (normals @ ahead > 0.8) & (y > D) & (y < P + 0.004)
        return u, h, facing

    painted = [bpy.data.objects[PREFIX + n] for n in ("Case", "Speaker_Grille", "Yoke", "Handset_Cradle", "Supply_Leads")]
    paint_rust.bake(painted, CABIN_TEXTURES, HERE.parent / "Textures", spots, SCREWS + PULLS, face_frame)


def export():
    bpy.context.view_layer.update()
    bpy.ops.object.select_all(action='DESELECT')
    for o in bpy.context.scene.objects:
        o.select_set(True)
    bpy.ops.export_scene.fbx(filepath=str(OUT), use_selection=True, object_types={'MESH'},
                             axis_forward='-Z', axis_up='Y', global_scale=1, apply_unit_scale=True,
                             apply_scale_options='FBX_SCALE_UNITS', bake_space_transform=True,
                             mesh_smooth_type='FACE', path_mode='STRIP', bake_anim=False)
    tris, low, high = 0, Vector((9, 9, 9)), Vector((-9, -9, -9))
    for o in bpy.context.scene.objects:
        o.data.calc_loop_triangles()
        n = len(o.data.loop_triangles)
        tris += n
        zs = [o.matrix_world @ v.co for v in o.data.vertices]
        for v in zs:
            low = Vector(map(min, low, v))
            high = Vector(map(max, high, v))
        print(f"  {o.name:28} tris {n:5}  z {min(v.z for v in zs):.4f} .. {max(v.z for v in zs):.4f}")
    print("WROTE", OUT, "objects", len(bpy.context.scene.objects), "tris", tris)
    print("design bounds u", round(-high.x, 4), round(-low.x, 4), "y", round(low.y, 4), round(high.y, 4),
          "z", round(low.z, 4), round(high.z, 4))


for o in list(bpy.data.objects):
    bpy.data.objects.remove(o, do_unlink=True)
case()
speaker()
screen()
meter_needle()
knob("Knob_Squelch", -0.071, 0.0520, 0.0130, 0.015)
knob("Knob_Volume", -0.026, 0.0520, 0.0130, 0.015)
knob("Knob_Channel", 0.044, 0.0520, 0.0205, 0.021)
toggle("Toggle_Power", 0.021, 0.1005, True)
toggle("Toggle_Call", 0.053, 0.1005, True)
lamp("Lamp_Power", 0.021, 0.1205, "UP_lamp_green")
lamp("Lamp_Call", 0.053, 0.1205, "UP_led_red")
yoke()
feet()
cradle()
handset()
cord()
supply()
rust_paint()
export()
