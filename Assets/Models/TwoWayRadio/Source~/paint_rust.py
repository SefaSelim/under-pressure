# Bakes the two-way radio's painted metal into one atlas: the cabin's paint textures (same tone and density as the rest
# of the submarine) with a light amount of rust on edges and around screws, streaks under the face screws, paint chips
# and a few scratches. Writes the albedo and a URP metallic (R) / smoothness (A) mask. Deterministic.
# Used by build_two_way_radio.py inside Blender (numpy is Blender's own), and by ../../CabinDecor's build with its
# own material, bases, atlas names, rust share and feature scale; the defaults are the radio's.
import bpy, bmesh, math, pathlib
import numpy as np

MATERIAL = "UP_radio_paint"
BASES = {"UP_olive": (0.035, 0.26), "UP_dark": (0.035, 0.26), "UP_iron": (0.43, 0.26)}   # metallic, smoothness
SIZE = 2048
RUST_SHARE = 0.050       # share of the painted surface that is solid rust: "light"
CABIN_UV = (0.92, 0.13, 0.27)      # the cabin's box projection: texels per metre, u and v offsets


def load(path):
    img = bpy.data.images.load(str(path))
    w, h = img.size
    a = np.empty(w * h * 4, dtype=np.float32)
    img.pixels.foreach_get(a)
    bpy.data.images.remove(img)
    return a.reshape(h, w, 4)[..., :3]


def sample(tex, u, v):
    h, w = tex.shape[:2]
    return tex[(np.mod(v, 1.0) * h).astype(int) % h, (np.mod(u, 1.0) * w).astype(int) % w]


def noise(p, freq):
    """3D value noise in 0..1 at points p (N x 3)."""
    q = p * freq
    i = np.floor(q).astype(np.int64)
    f = q - i
    f = f * f * (3 - 2 * f)
    out = np.zeros(len(p))
    for dx in (0, 1):
        for dy in (0, 1):
            for dz in (0, 1):
                n = ((i[:, 0] + dx) * 374761393 + (i[:, 1] + dy) * 668265263 + (i[:, 2] + dz) * 1442695041) & 0xFFFFFFFF
                n = ((n ^ (n >> 13)) * 1274126177) & 0xFFFFFFFF
                n = (n ^ (n >> 16)) & 0xFFFF
                w = (f[:, 0] if dx else 1 - f[:, 0]) * (f[:, 1] if dy else 1 - f[:, 1]) * (f[:, 2] if dz else 1 - f[:, 2])
                out += w * (n / 65535.0)
    return out


def smooth(a, b, x):
    t = np.clip((x - a) / (b - a), 0, 1)
    return t * t * (3 - 2 * t)


def mix(a, b, t):
    return a + (b - a) * t[:, None]


def assign(obj, material, paint):
    """Moves the painted faces to the one atlas material; returns each polygon's paint base (or None)."""
    me = obj.data
    names = [me.materials[p.material_index].name for p in me.polygons]
    bases = [n if n in paint else None for n in names]
    wanted = [material if b else n for n, b in zip(names, bases)]
    slots = list(dict.fromkeys(wanted))
    me.materials.clear()
    for s in slots:
        me.materials.append(bpy.data.materials.get(s) or bpy.data.materials.new(s))
    for p, n in zip(me.polygons, wanted):
        p.material_index = slots.index(n)
    return bases


def sharp_edges(obj, bases):
    bm = bmesh.new()
    bm.from_mesh(obj.data)
    bm.faces.ensure_lookup_table()
    at = np.array(obj.location)
    out = []
    for e in bm.edges:
        faces = e.link_faces
        if len(faces) == 2 and all(bases[f.index] for f in faces) and e.calc_face_angle(0.0) > math.radians(25):
            out.append([np.array(v.co) + at for v in e.verts])
    bm.free()
    return np.array(out).reshape(-1, 2, 3)


def unwrap(objects, material):
    bpy.ops.object.select_all(action='DESELECT')
    for o in objects:
        o.select_set(True)
    bpy.context.view_layer.objects.active = objects[0]
    bpy.ops.object.mode_set(mode='EDIT')
    bpy.ops.mesh.select_mode(type='FACE')
    bpy.ops.mesh.select_all(action='DESELECT')
    for o in objects:
        bm = bmesh.from_edit_mesh(o.data)
        for f in bm.faces:
            f.select_set(o.data.materials[f.material_index].name == material)
        bmesh.update_edit_mesh(o.data)
    bpy.ops.uv.smart_project(angle_limit=math.radians(60), island_margin=0.004)
    bpy.ops.object.mode_set(mode='OBJECT')


def segment_distance(p, seg):
    a, b = seg[:, 0], seg[:, 1]
    ab = b - a
    t = np.clip(((p[:, None, :] - a) * ab).sum(2) / np.maximum((ab * ab).sum(1), 1e-12), 0, 1)
    return np.linalg.norm(p[:, None, :] - (a + ab * t[..., None]), axis=2).min(1)


def bake(objects, cabin_textures, out_dir, spots=(), streaks=(), face_frame=None, material=MATERIAL, paint=BASES,
         size=SIZE, share=RUST_SHARE, names=("T_TwoWayRadio_Paint", "T_TwoWayRadio_Mask"), scale=1.0, wear=1.0):
    """spots: (world point, radius, strength). streaks: (u, height) on the radio's face.
    face_frame(points) -> (u, height, facing mask function) for points on the radio set.
    scale widens the wear for bigger objects (edge band, rust and chip patches); wear dims paint chips and scratches."""
    bases = {o.name: assign(o, material, paint) for o in objects}
    edges = {o.name: sharp_edges(o, bases[o.name]) for o in objects}
    unwrap(objects, material)

    texel = {k: [] for k in ("index", "pos", "base", "edge", "obj", "normal")}
    hits = np.zeros(size * size, dtype=np.int32)
    order = list(paint)
    for oi, o in enumerate(objects):
        me = o.data
        me.calc_loop_triangles()
        uvs = me.uv_layers.active.data
        at = np.array(o.location)
        seg = edges[o.name]
        low, high = (seg.min(1), seg.max(1)) if len(seg) else (None, None)
        for tri in me.loop_triangles:
            base = bases[o.name][tri.polygon_index]
            if not base:
                continue
            uv = np.array([uvs[i].uv for i in tri.loops]) * size
            xyz = np.array([me.vertices[i].co for i in tri.vertices]) + at
            x0, y0 = np.floor(uv.min(0) - 1).astype(int).clip(0, size - 1)
            x1, y1 = np.ceil(uv.max(0) + 1).astype(int).clip(0, size - 1)
            gx, gy = np.meshgrid(np.arange(x0, x1 + 1), np.arange(y0, y1 + 1))
            c = np.stack([gx.ravel() + 0.5, gy.ravel() + 0.5], 1)
            d = (uv[1, 1] - uv[2, 1]) * (uv[0, 0] - uv[2, 0]) + (uv[2, 0] - uv[1, 0]) * (uv[0, 1] - uv[2, 1])
            if abs(d) < 1e-9:
                continue
            w0 = ((uv[1, 1] - uv[2, 1]) * (c[:, 0] - uv[2, 0]) + (uv[2, 0] - uv[1, 0]) * (c[:, 1] - uv[2, 1])) / d
            w1 = ((uv[2, 1] - uv[0, 1]) * (c[:, 0] - uv[2, 0]) + (uv[0, 0] - uv[2, 0]) * (c[:, 1] - uv[2, 1])) / d
            bary = np.stack([w0, w1, 1 - w0 - w1], 1)
            inside = (bary > -1e-6).all(1)
            if not inside.any():
                continue
            bary, c = bary[inside], c[inside]
            index = (c[:, 1].astype(int)) * size + c[:, 0].astype(int)
            strict = (bary > 0.02).all(1)
            np.add.at(hits, index[strict], 1)
            pos = bary @ xyz
            dist = np.full(len(pos), 1.0)
            if len(seg):
                near = ((low <= xyz.max(0) + 0.012 * scale) & (high >= xyz.min(0) - 0.012 * scale)).all(1)
                if near.any():
                    dist = segment_distance(pos, seg[near])
            texel["index"].append(index)
            texel["pos"].append(pos)
            texel["base"].append(np.full(len(pos), order.index(base)))
            texel["edge"].append(dist)
            texel["obj"].append(np.full(len(pos), oi))
            texel["normal"].append(np.tile(np.array(tri.normal), (len(pos), 1)))
    index, pos, base, dist, obj, normal = (np.concatenate(texel[k]) for k in ("index", "pos", "base", "edge", "obj", "normal"))
    n = len(index)

    k, du, dv = CABIN_UV
    axis = np.abs(normal).argmax(1)
    plane = np.array([[1, 2], [0, 2], [0, 1]])[axis]
    row = np.arange(n)
    tu, tv = pos[row, plane[:, 0]] * k + du, pos[row, plane[:, 1]] * k + dv
    colour = np.zeros((n, 3))
    metal, gloss = np.zeros(n), np.zeros(n)
    for i, name in enumerate(order):
        m = base == i
        colour[m] = sample(load(cabin_textures / (name + ".png")), tu[m], tv[m])
        metal[m], gloss[m] = paint[name]

    blotch = (noise(pos, 24 / scale) * 0.62 + noise(pos + 3.1, 61 / scale) * 0.38)
    fine = noise(pos + 7.7, 210 / scale) * 0.65 + noise(pos + 1.3, 520 / scale) * 0.35
    # thin lettering-free slats and bars are all edge: soften their share
    edge_weight = np.array([0.55 if o.name.endswith("Speaker_Grille") else 1.0 for o in objects])[obj]
    edge = np.exp(-dist / (0.0042 * scale)) * edge_weight
    spot = np.zeros(n)
    for point, radius, strength in spots:
        r = np.linalg.norm(pos - np.array(point), axis=1)
        spot = np.maximum(spot, np.exp(-(r / radius) ** 2) * strength)
    score = blotch * 1.10 + fine * 0.42 + edge * 0.25 + spot * 0.40
    cut = np.quantile(score, 1 - share)
    rust = smooth(cut - 0.012, cut + 0.030, score)
    stain = smooth(cut - 0.13, cut, score)

    rust_tex = load(cabin_textures / "UP_rust.png")
    rust_colour = np.clip(sample(rust_tex, tu * 3.7, tv * 3.7) * (0.86 + 0.42 * fine[:, None]), 0, 1)
    colour = mix(colour, colour * np.array([0.93, 0.74, 0.52]), stain * 0.55)

    if face_frame is not None:
        u, height, on_face = face_frame(pos, normal)
        streak = np.zeros(n)
        for su, sh in streaks:
            wobble = (noise(pos + 11.0, 130) - 0.5) * 0.004
            drop = sh - height
            s = np.exp(-((u - su + wobble) / 0.0026) ** 2) * smooth(0.001, 0.006, drop) * (1 - smooth(0.010, 0.032, drop))
            streak = np.maximum(streak, s * (0.45 + 0.55 * fine))
        colour = mix(colour, np.tile([0.34, 0.18, 0.08], (n, 1)), np.clip(streak * on_face * 0.75, 0, 1))
    colour = mix(colour, rust_colour, rust)

    chip = smooth(0.80, 0.93, edge * 0.62 + noise(pos + 5.0, 330 / scale) * 0.55) * (1 - rust)
    colour = mix(colour, np.tile([0.55, 0.53, 0.45], (n, 1)), chip * 0.75 * wear)
    scratch = (smooth(0.80, 0.90, noise(pos * np.array([0.16, 1.0, 1.0]) + 9.0, 520 / scale))
               * smooth(0.56, 0.70, noise(pos, 17 / scale)))
    colour = mix(colour, np.clip(colour * 1.5 + 0.05, 0, 1), scratch * (1 - rust) * 0.6 * wear)

    metal = metal * (1 - rust) + 0.45 * chip * (1 - rust)
    gloss = gloss * (1 - rust) + 0.08 * rust + 0.16 * chip

    albedo = np.zeros((size * size, 4), dtype=np.float32)
    mask = np.zeros((size * size, 4), dtype=np.float32)
    albedo[index, :3], albedo[index, 3] = colour, 1
    mask[index, 0], mask[index, 3] = np.clip(metal, 0, 1), np.clip(gloss, 0, 1)
    filled = np.zeros(size * size, bool)
    filled[index] = True
    filled = filled.reshape(size, size)
    layers = [albedo.reshape(size, size, 4), mask.reshape(size, size, 4)]
    for _ in range(10):                      # pad the islands so mip maps do not bleed the background in
        grown = filled.copy()
        for shift, ax in ((1, 0), (-1, 0), (1, 1), (-1, 1)):
            take = np.roll(filled, shift, ax) & ~grown
            for layer in layers:
                layer[take] = np.roll(layer, shift, ax)[take]
            grown |= take
        filled = grown
    for layer in layers:                     # the unused rest: the average colour
        layer[~filled] = layer[filled].mean(0)
    layers[0][..., 3] = 1

    out_dir.mkdir(exist_ok=True)
    for name, layer, space in ((names[0], layers[0], 'sRGB'), (names[1], layers[1], 'Non-Color')):
        img = bpy.data.images.new(name, size, size, alpha=True)
        img.colorspace_settings.name = space
        img.alpha_mode = 'STRAIGHT'
        img.pixels.foreach_set(np.ascontiguousarray(layer, dtype=np.float32).ravel())
        img.filepath_raw = str(out_dir / (name + ".png"))
        img.file_format = 'PNG'
        img.save()
    covered = len(np.unique(index))
    print(f"PAINT {names[0]}: texels {covered} ({covered / size ** 2:.0%} of atlas), overlapping {int((hits > 1).sum())}, "
          f"solid rust {float((rust > 0.5).mean()):.1%}, stained {float((stain > 0.5).mean()):.1%}")
