# Helm wheel grip (user, 2026-11-28): a ridged rubber hand grip that wraps the bakelite rim, like the grip
# sleeves on an old ship's wheel. One mesh; the game places three copies 120 degrees apart (dark red at the top,
# two dark yellow), coloured by Unity materials.
#
# Frame (Blender): the wheel axis is Blender Y, the wheel centre is the origin, the grip's middle sits at +Z
# (12 o'clock) on the rim's tube centre line at radius RIM_RADIUS. Exported like the other helm models
# (-Z forward, Y up, baked), so in Unity the arc lies in the XY plane with its middle at +Y.
#
# Run: blender --background --factory-startup --python build_helm_wheel_grip.py
import math
from pathlib import Path

import bmesh
import bpy

HERE = Path(__file__).resolve().parent
OUT = HERE.parent / "Helm_Wheel_Grip.fbx"
BLEND = HERE / "Helm_Wheel_Grip.blend"

RIM_RADIUS = 0.234      # rim tube centre line, metres (measured in Unity: HelmWheel.Radius)
RIM_TUBE = 0.0213       # rim tube radius, metres (half the rim's thin size, 0.0425 measured in Unity)
SPAN_DEG = 36.0         # how much of the rim one grip covers
WRAP = 0.0048           # grip thickness over the rim
RIDGES = 7              # finger ridges along the grip
RIDGE_H = 0.0026        # ridge height
END = 0.14              # share of the length at each end that rounds down onto the rim
ALONG = 96              # segments along the arc
AROUND = 24             # segments around the tube


def radius_at(t):
    """Tube radius at t (0..1 along the grip): base wrap + sharp-ish ridges, rounded down at both ends."""
    ridge = 0.5 - 0.5 * math.cos(2.0 * math.pi * RIDGES * t)
    ridge = ridge ** 2.2
    body = RIM_TUBE + WRAP + RIDGE_H * ridge
    e = min(t, 1.0 - t) / END
    e = 1.0 if e >= 1.0 else (3 * e * e - 2 * e * e * e)
    low = RIM_TUBE + 0.0008
    return low + (body - low) * e


def build():
    bpy.ops.wm.read_factory_settings(use_empty=True)
    me = bpy.data.meshes.new("Helm_Wheel_Grip")
    ob = bpy.data.objects.new("Helm_Wheel_Grip", me)
    bpy.context.scene.collection.objects.link(ob)
    bm = bmesh.new()
    span = math.radians(SPAN_DEG)
    rings = []
    for i in range(ALONG + 1):
        t = i / ALONG
        a = -span * 0.5 + span * t                    # 0 = top (+Z), positive toward +X
        c = (RIM_RADIUS * math.sin(a), 0.0, RIM_RADIUS * math.cos(a))
        out = (math.sin(a), 0.0, math.cos(a))         # radial direction
        ax = (0.0, 1.0, 0.0)                          # wheel axis
        r = radius_at(t)
        ring = []
        for j in range(AROUND):
            b = 2 * math.pi * j / AROUND
            d = [out[k] * math.cos(b) + ax[k] * math.sin(b) for k in range(3)]
            ring.append(bm.verts.new((c[0] + d[0] * r, c[1] + d[1] * r, c[2] + d[2] * r)))
        rings.append(ring)
    for i in range(ALONG):
        for j in range(AROUND):
            j2 = (j + 1) % AROUND
            bm.faces.new((rings[i][j], rings[i][j2], rings[i + 1][j2], rings[i + 1][j]))
    # Close both ends (they sit just over the rim, so the caps are hidden; closed for clean shading).
    bm.faces.new(list(reversed(rings[0])))
    bm.faces.new(rings[-1])
    bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    bm.to_mesh(me)
    bm.free()
    for p in me.polygons:
        p.use_smooth = True
    mat = bpy.data.materials.new("Helm_Wheel_Grip")
    me.materials.append(mat)
    return ob


ob = build()
bpy.ops.object.select_all(action="DESELECT")
ob.select_set(True)
bpy.context.view_layer.objects.active = ob
bpy.ops.wm.save_as_mainfile(filepath=str(BLEND))
bpy.ops.export_scene.fbx(filepath=str(OUT), use_selection=True, object_types={'MESH'}, axis_forward='-Z', axis_up='Y',
                         global_scale=1, apply_unit_scale=True, apply_scale_options='FBX_SCALE_UNITS',
                         bake_space_transform=True, mesh_smooth_type='FACE', path_mode='STRIP', bake_anim=False)
print("GRIP_DONE", OUT, len(ob.data.vertices), len(ob.data.polygons))
