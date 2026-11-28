# The helm's sonar map screen (MAIN_GDD: Sonar minimap ekranı): a framed, slightly sunken octagonal CRT set into the
# sloping instrument panel between the DIFF lever and the torpedo joystick module.
# Model only: no colliders, no animation. Materials are named after the cabin's UP_* materials and remapped by name in
# the Unity import settings; the tube face uses UP_sonar_screen (the runtime sonar picture).
# Axes as in build_helm_torpedo_station.py: file origin = centre of the module plate's back face (flat on the panel),
# +Z = panel normal, +Y toward the player (down the slope), -X = Unity +X.
# Screen_Sonar UVs: 0-1 over the tube's bounding box, u to the viewer's right, v up the slope.
# Run: blender -b --factory-startup --python Assets/Models/Helm/Source~/build_helm_sonar_screen.py
import math, sys, pathlib
sys.path.insert(0, str(pathlib.Path(__file__).resolve().parent))
import bpy, bmesh
from mathutils import Vector
import build_helm_torpedo_station as h

h.PREVIEW.setdefault("UP_sonar_screen", (0.01, 0.06, 0.03))

PLATE_X, PLATE_Y, PLATE_T = 0.400, 0.330, 0.008
OUT_W, OUT_H, OUT_CUT = 0.334, 0.296, 0.078       # bezel outline (octagon: corners cut at 45 degrees)
IN_W, IN_H, IN_CUT = 0.268, 0.230, 0.060          # tube opening
BEZEL_T = 0.020                                   # bezel height above the plate
LIP = 0.006                                       # dark mask lip inside the opening, below the bezel top
GLASS_Z = PLATE_T + 0.005                         # tube face rim height: sunk ~15 mm under the bezel top
DOME = 0.004                                      # the tube bulges this much at its centre


def octagon(w, hh, cut):
    x, y, c = w / 2, hh / 2, cut
    return [(x - c, -y), (x, -y + c), (x, y - c), (x - c, y), (-x + c, y), (-x, y - c), (-x, -y + c), (-x + c, -y)]


def ring(part, outer, inner, z0, z1, mat_top, mat_in, mat_out):
    """A closed octagonal ring: flat top and bottom, outer and inner walls."""
    bm = part.bm
    ob = [bm.verts.new((x, y, z0)) for x, y in outer]
    ot = [bm.verts.new((x, y, z1)) for x, y in outer]
    ib = [bm.verts.new((x, y, z0)) for x, y in inner]
    it = [bm.verts.new((x, y, z1)) for x, y in inner]
    n = len(outer)
    top, inn, out, bot = [], [], [], []
    for k in range(n):
        j = (k + 1) % n
        top.append(bm.faces.new((ot[k], ot[j], it[j], it[k])))
        bot.append(bm.faces.new((ob[k], ib[k], ib[j], ob[j])))
        out.append(bm.faces.new((ob[k], ob[j], ot[j], ot[k])))
        inn.append(bm.faces.new((ib[k], it[k], it[j], ib[j])))
    for faces, mat in ((top, mat_top), (bot, mat_out), (out, mat_out), (inn, mat_in)):
        i = part.slot(mat)
        for f in faces:
            f.material_index = i


def grow(pts, d):
    """An octagon outline pushed out (d > 0) or in by d along each corner's bisector, roughly."""
    out = []
    for x, y in pts:
        l = math.hypot(x, y)
        out.append((x + x / l * d, y + y / l * d))
    return out


def tube(name):
    """The CRT face: concentric octagons bulging toward the viewer, planar 0-1 UVs."""
    bm = bmesh.new()
    rings = 6
    outline = octagon(IN_W - 0.001, IN_H - 0.001, IN_CUT - 0.0004)
    centre = bm.verts.new((0, 0, GLASS_Z + DOME))
    loops = []
    for r in range(1, rings + 1):
        s = r / rings
        loops.append([bm.verts.new((x * s, y * s, GLASS_Z + DOME * (1 - s * s))) for x, y in outline])
    n = len(outline)
    for k in range(n):
        bm.faces.new((centre, loops[0][k], loops[0][(k + 1) % n]))
    for a, b in zip(loops, loops[1:]):
        for k in range(n):
            j = (k + 1) % n
            bm.faces.new((a[k], b[k], b[j], a[j]))
    bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    for f in bm.faces:                      # face +Z (toward the viewer above the panel)
        f.normal_update()
    if sum(f.normal.z for f in bm.faces) < 0:
        bmesh.ops.reverse_faces(bm, faces=bm.faces)
    uv = bm.loops.layers.uv.new("UVMap")
    for f in bm.faces:
        for loop in f.loops:
            co = loop.vert.co
            loop[uv].uv = (0.5 - co.x / IN_W, 0.5 - co.y / IN_H)
    me = bpy.data.meshes.new(name)
    bm.to_mesh(me)
    bm.free()
    me.materials.append(h.material("UP_sonar_screen"))
    for p in me.polygons:
        p.use_smooth = True
    o = bpy.data.objects.new(name, me)
    bpy.context.scene.collection.objects.link(o)
    return o


def sonar_screen():
    h.clear()
    frame = h.Part()
    frame.plate(PLATE_X, PLATE_Y, 0.0, PLATE_T, 0.028, "UP_dark")
    for sx in (-1, 1):                                   # module screws in the plate's corners, as on the joystick
        for sy in (-1, 1):
            frame.cylinder((sx * 0.183, sy * 0.138, PLATE_T + 0.0015), 0.0075, 0.004, "UP_steel", segments=8)
            frame.box((sx * 0.183, sy * 0.138, PLATE_T + 0.0037), (0.010, 0.0018, 0.0008), "UP_ink")
    # olive steel bezel; its inner wall drops into the panel as the dark tube well
    outer, inner = octagon(OUT_W, OUT_H, OUT_CUT), octagon(IN_W, IN_H, IN_CUT)
    ring(frame, outer, inner, PLATE_T, PLATE_T + BEZEL_T, "UP_olive", "UP_dark", "UP_olive")
    # the dark mask lip that hugs the tube a little below the bezel top
    lip_in = octagon(IN_W - 2 * LIP, IN_H - 2 * LIP, IN_CUT - LIP * 0.6)
    ring(frame, inner, lip_in, GLASS_Z + DOME * 0.2, GLASS_Z + DOME * 0.2 + 0.003, "UP_dark", "UP_dark", "UP_dark")
    # bolts in the middle of the bezel's sides
    mid = [((a[0] + b[0]) / 2, (a[1] + b[1]) / 2) for a, b in zip(outer, inner)]
    for k in range(8):
        a, b = mid[k], mid[(k + 1) % 8]
        x, y = (a[0] + b[0]) / 2, (a[1] + b[1]) / 2   # middle of each straight side of the bezel
        if y > 0.1 and abs(x) < 0.01:
            continue                                  # the side toward the player carries the legend instead
        frame.cylinder((x, y, PLATE_T + BEZEL_T + 0.0014), 0.0062, 0.0030, "UP_steel", segments=6)
        frame.box((x, y, PLATE_T + BEZEL_T + 0.0030), (0.008, 0.0015, 0.0008), "UP_ink")
    frame.object("Sonar_Screen_Frame")
    t = h.text_mesh("Sonar_Screen_Legend_Text", "GAS-1", None, (0, OUT_H / 2 - 0.015, PLATE_T + BEZEL_T + 0.0002), 0.0105)
    t.data.materials.clear()
    t.data.materials.append(h.material("UP_paper"))
    tube("Screen_Sonar")
    h.export(h.OUT_DIR / "Helm_Sonar_Screen.fbx")


sonar_screen()
