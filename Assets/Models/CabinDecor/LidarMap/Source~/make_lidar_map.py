"""Paper print of the canyon's lidar/sonar scan with the shortest way out drawn on it (user, 2026-11-29).

Hangs on the cabin wall left of the first aid kit. Every passage of the canyon is on the paper (the crew can see the
other ways also reach the exit), and the shortest route is drawn over it by hand in red marker.

Input: canyon.json exported from Env_CanyonMap.asset (nodes, edges with centre lines and half widths, correctRoute).
Output: generated_preview.png. The in-game T_LidarMap.png is now the user's own drawing (kanyon_taramasi_user.webp,
2026-11-29); this script only makes a preview from the map data.

    python make_lidar_map.py <canyon.json>
"""
import heapq
import json
import math
import sys
from pathlib import Path

import numpy as np
from PIL import Image, ImageDraw, ImageFilter, ImageFont

HERE = Path(__file__).resolve().parent
FONTS = HERE.parents[3] / "Fonts"
HAND = str(FONTS / "CaveatBrush" / "CaveatBrush-Regular.ttf")
MONO = str(FONTS / "PTMono" / "PTM55FT.ttf")

W, H = 1024, 1536
WX0, WX1, WY0, WY1 = -290.0, 300.0, -60.0, 1350.0   # world window (x east, y north), metres
MAP_L, MAP_T, MAP_H = 52, 168, 1310
S = MAP_H / (WY1 - WY0)                               # px per metre
MAP_W = int(round((WX1 - WX0) * S))

INK = np.array([38, 52, 58], float)       # dark teal-grey print ink
PAPER = np.array([226, 216, 190], float)
RED = (176, 28, 22)

rng = np.random.default_rng(29)


def to_px(x, y):
    return MAP_L + (x - WX0) * S, MAP_T + (WY1 - y) * S


def signed_distance(data):
    """Metres from each map pixel to the open water (negative inside a passage or clearing)."""
    xs = WX0 + (np.arange(MAP_W) + 0.5) / S
    ys = WY1 - (np.arange(MAP_H) + 0.5) / S
    X, Y = np.meshgrid(xs, ys)
    best = np.full(X.shape, 1e9)
    reach = 60.0
    for e in data["edges"]:
        pts = np.array(e["pts"], float)
        half = e["half"]
        for i in range(len(pts) - 1):
            a, b = pts[i], pts[i + 1]
            x0, x1 = min(a[0], b[0]) - half - reach, max(a[0], b[0]) + half + reach
            y0, y1 = min(a[1], b[1]) - half - reach, max(a[1], b[1]) + half + reach
            c0 = max(0, int((x0 - WX0) * S)); c1 = min(MAP_W, int((x1 - WX0) * S) + 1)
            r0 = max(0, int((WY1 - y1) * S)); r1 = min(MAP_H, int((WY1 - y0) * S) + 1)
            if c0 >= c1 or r0 >= r1:
                continue
            px, py = X[r0:r1, c0:c1], Y[r0:r1, c0:c1]
            ab = b - a
            L = ab @ ab
            t = np.clip(((px - a[0]) * ab[0] + (py - a[1]) * ab[1]) / L, 0, 1) if L > 0 else 0
            d = np.hypot(px - (a[0] + ab[0] * t), py - (a[1] + ab[1] * t)) - half
            np.minimum(best[r0:r1, c0:c1], d, out=best[r0:r1, c0:c1])
    for n in data["nodes"]:
        if n["r"] > 0:
            np.minimum(best, np.hypot(X - n["x"], Y - n["y"]) - n["r"], out=best)
    return best


def shortest_route(data):
    """Node ids of the shortest way from the start to the exit, by passage length (checks correctRoute)."""
    g = {}
    for e in data["edges"]:
        pts = np.array(e["pts"], float)
        length = float(np.sum(np.hypot(*np.diff(pts, axis=0).T)))
        g.setdefault(e["a"], []).append((e["b"], length))
        g.setdefault(e["b"], []).append((e["a"], length))
    start = next(n["id"] for n in data["nodes"] if n["kind"] == "Start")
    goal = next(n["id"] for n in data["nodes"] if n["kind"] == "Station")
    dist, prev, q = {start: 0.0}, {}, [(0.0, start)]
    while q:
        d, u = heapq.heappop(q)
        if u == goal:
            break
        if d > dist.get(u, 1e18):
            continue
        for v, w in g.get(u, []):
            if d + w < dist.get(v, 1e18):
                dist[v], prev[v] = d + w, u
                heapq.heappush(q, (d + w, v))
    path = [goal]
    while path[-1] != start:
        path.append(prev[path[-1]])
    return path[::-1], dist[goal]


def route_points(data, ids):
    out = []
    for a, b in zip(ids, ids[1:]):
        e = next(e for e in data["edges"] if (e["a"], e["b"]) in ((a, b), (b, a)))
        pts = e["pts"] if e["a"] == a else e["pts"][::-1]
        out.extend(pts if not out else pts[1:])
    return out


def paper_base():
    # warm aged paper: low-frequency blotches, fibre noise, darker edges
    low = rng.normal(0, 1, (H // 32, W // 32))
    low = np.array(Image.fromarray(((low - low.min()) / np.ptp(low) * 255).astype(np.uint8)).resize((W, H), Image.BICUBIC),
                   float) / 255 - 0.5
    fibre = rng.normal(0, 1, (H, W)) * 0.5
    yy, xx = np.mgrid[0:H, 0:W]
    edge = np.minimum(np.minimum(xx, W - 1 - xx), np.minimum(yy, H - 1 - yy)) / 60.0
    vign = np.clip(edge, 0, 1) ** 0.5
    img = PAPER[None, None, :] * (0.93 + 0.07 * vign[..., None]) + low[..., None] * 14 + fibre[..., None] * 4
    return img


def lidar_layer(sd):
    """Ink density of the scan inside the map frame (0 = paper, 1 = full ink)."""
    hh, ww = sd.shape
    rock = sd > 0
    # rock: the scan's height shading (darker toward the walls' tops), horizontal scan swaths and stipple
    depth = np.clip(sd / 45.0, 0, 1)
    swath = (np.arange(hh) % 4 < 2)[:, None].astype(float)
    stipple = rng.random((hh, ww))
    rock_ink = (0.30 + 0.38 * depth) * (0.72 + 0.28 * swath)
    rock_ink *= stipple < (0.55 + 0.4 * depth)
    # contours: a thin line every 8 m of distance from the water, and the wall line itself heavier
    contour = (np.abs(((sd + 1000) % 8.0) - 4.0) > 3.55) & rock & (sd < 70)
    wall = np.abs(sd) < 0.9
    # water: sparse sea-floor returns, a bit denser near the walls
    water_dots = (stipple < 0.05 + 0.12 * np.clip(1 + sd / 8.0, 0, 1)) & ~rock
    ink = np.where(rock, rock_ink, 0.0)
    ink = np.maximum(ink, contour * 0.85)
    ink = np.maximum(ink, water_dots * 0.38)
    ink = np.maximum(ink, wall * 1.0)
    return ink


def hand_line(draw, pts, width, color, wobble=1.6, dash=None):
    # a marker stroke: slight wobble, round ends, optional dashes (length, gap) in px
    jit = [(x + rng.normal(0, wobble), y + rng.normal(0, wobble)) for x, y in pts]
    sm = []
    for i in range(len(jit)):
        a = jit[max(0, i - 2):i + 3]
        sm.append((sum(p[0] for p in a) / len(a), sum(p[1] for p in a) / len(a)))
    if dash is None:
        draw.line(sm, fill=color, width=width, joint="curve")
        for p in (sm[0], sm[-1]):
            draw.ellipse([p[0] - width / 2, p[1] - width / 2, p[0] + width / 2, p[1] + width / 2], fill=color)
        return sm
    on, gap = dash
    acc, drawing, seg = 0.0, True, [sm[0]]
    for a, b in zip(sm, sm[1:]):
        acc += math.dist(a, b)
        seg.append(b)
        if acc >= (on if drawing else gap):
            if drawing and len(seg) > 1:
                draw.line(seg, fill=color, width=width, joint="curve")
            drawing, acc, seg = not drawing, 0.0, [b]
    if drawing and len(seg) > 1:
        draw.line(seg, fill=color, width=width, joint="curve")
    return sm


def arrow_head(draw, tip, back, size, color, width):
    ang = math.atan2(tip[1] - back[1], tip[0] - back[0])
    for s in (-1, 1):
        a = ang + math.pi + s * 0.5
        draw.line([tip, (tip[0] + size * math.cos(a), tip[1] + size * math.sin(a))], fill=color, width=width)


def main():
    data = json.load(open(sys.argv[1], encoding="utf-8"))
    path, length = shortest_route(data)
    given = data.get("route") or []
    print("shortest:", ",".join(path), "%.0f m" % length, "| correctRoute:", ",".join(given),
          "(same)" if path == given else "(DIFFERENT: drawing the shortest)")

    img = paper_base()
    sd = signed_distance(data)
    ink = lidar_layer(sd)
    region = img[MAP_T:MAP_T + MAP_H, MAP_L:MAP_L + MAP_W]
    region[:] = region * (1 - ink[..., None] * 0.82) + INK * ink[..., None] * 0.82
    im = Image.fromarray(np.clip(img, 0, 255).astype(np.uint8)).convert("RGB")
    im = im.filter(ImageFilter.GaussianBlur(0.45))   # printed, not pixel-sharp
    d = ImageDraw.Draw(im)

    ink_c = tuple(int(v) for v in INK)
    mono = lambda n: ImageFont.truetype(MONO, n)
    hand = lambda n: ImageFont.truetype(HAND, n)

    # frame, tick marks and grid labels (100 m)
    d.rectangle([MAP_L - 3, MAP_T - 3, MAP_L + MAP_W + 3, MAP_T + MAP_H + 3], outline=ink_c, width=3)
    for gx in range(-200, 301, 100):
        x, _ = to_px(gx, 0)
        d.line([x, MAP_T - 12, x, MAP_T - 3], fill=ink_c, width=2)
        d.line([x, MAP_T + MAP_H + 3, x, MAP_T + MAP_H + 12], fill=ink_c, width=2)
    for gy in range(0, 1301, 100):
        _, y = to_px(0, gy)
        d.line([MAP_L - 12, y, MAP_L - 3, y], fill=ink_c, width=2)
        d.text((MAP_L - 16, y), "%d" % (gy // 100), font=mono(14), fill=ink_c, anchor="rm")

    # header
    d.text((MAP_L - 4, 52), "KANYON TARAMASI", font=mono(46), fill=ink_c, anchor="lm")
    d.text((MAP_L - 4, 98), "SONAR / LİDAR  ·  SEKTÖR 17  ·  ÖLÇEK 1:5000", font=mono(19), fill=ink_c, anchor="lm")
    d.line([MAP_L - 4, 124, W - 46, 124], fill=ink_c, width=3)
    d.line([MAP_L - 4, 131, W - 46, 131], fill=ink_c, width=1)

    # right column: legend and notes
    cx = MAP_L + MAP_W + 44
    y = MAP_T + 6
    d.text((cx, y), "AÇIKLAMA", font=mono(24), fill=ink_c); y += 46
    sw = 44
    d.rectangle([cx, y, cx + sw, y + 26], fill=(150, 150, 140), outline=ink_c, width=2)
    d.text((cx + sw + 14, y + 13), "KAYA", font=mono(19), fill=ink_c, anchor="lm"); y += 46
    d.rectangle([cx, y, cx + sw, y + 26], fill=(220, 210, 184), outline=ink_c, width=2)
    d.text((cx + sw + 14, y + 13), "AÇIK SU", font=mono(19), fill=ink_c, anchor="lm"); y += 46
    d.line([cx, y + 13, cx + sw, y + 13], fill=ink_c, width=1)
    d.text((cx + sw + 14, y + 13), "EŞ YÜKSELTİ 8 m", font=mono(17), fill=ink_c, anchor="lm"); y += 46
    hand_line(d, [(cx + i * 4.4, y + 13) for i in range(11)], 7, RED, wobble=0.6)
    d.text((cx + sw + 14, y + 13), "ROTA", font=mono(19), fill=ink_c, anchor="lm"); y += 70
    # scale bar 100 m
    bar = 100 * S
    d.rectangle([cx, y, cx + bar, y + 10], outline=ink_c, width=2)
    d.rectangle([cx, y, cx + bar / 2, y + 10], fill=ink_c)
    d.text((cx, y + 22), "0", font=mono(15), fill=ink_c)
    d.text((cx + bar, y + 22), "100 m", font=mono(15), fill=ink_c, anchor="ma"); y += 80
    # north arrow
    nx, ny = cx + 40, y + 70
    d.polygon([(nx, ny - 60), (nx - 18, ny + 10), (nx, ny - 6)], fill=ink_c)
    d.polygon([(nx, ny - 60), (nx + 18, ny + 10), (nx, ny - 6)], outline=ink_c, width=2)
    d.text((nx, ny + 30), "K", font=mono(26), fill=ink_c, anchor="mm")
    y += 170
    # handwritten notes in red
    for line in ("En kısa yol", "bu! Ortadan", "dümdüz kuzeye.", "", "Yan yollar da", "çıkar ama uzun."):
        d.text((cx - 4, y), line, font=hand(34), fill=RED)
        y += 40
    y += 30
    d.text((cx, y), "SSN-417 / 1986", font=mono(16), fill=ink_c)

    # the route in red marker, arrows along it, start circle and exit cross
    rp = route_points(data, path)
    goal = next(n for n in data["nodes"] if n["kind"] == "Station")
    pts = [to_px(x, yv) for x, yv in rp]
    pts = [p for p in pts if p[1] > MAP_T + 70] + [to_px(goal["x"], 1290 + 34)]   # stop under the frame's top
    sm = hand_line(d, pts, 13, RED, wobble=1.3)
    step = max(1, len(sm) // 7)
    for i in range(step, len(sm) - 4, step):
        arrow_head(d, sm[i], sm[i - 3], 34, RED, 9)
    sx, sy = to_px(*next((n["x"], n["y"]) for n in data["nodes"] if n["kind"] == "Start"))
    for r, wdt in ((24, 5), (30, 3)):
        d.ellipse([sx - r, sy - r, sx + r, sy + r], outline=RED, width=wdt)
    d.text((sx + 40, sy + 4), "BİZ", font=hand(42), fill=RED, anchor="lm")
    ex, ey = sm[-1]
    d.line([ex - 22, ey - 22, ex + 22, ey + 22], fill=RED, width=7)
    d.line([ex - 22, ey + 22, ex + 22, ey - 22], fill=RED, width=7)
    d.text((ex + 34, ey + 6), "ÇIKIŞ", font=hand(40), fill=RED, anchor="lm")

    # fold creases and a faint coffee ring
    arr = np.array(im, float)
    for fx in (W // 2,):
        arr[:, fx - 1:fx + 2] *= 0.94
    arr[H // 2 - 1:H // 2 + 2, :] *= 0.95
    yy, xx = np.mgrid[0:H, 0:W]
    ring = np.abs(np.hypot(xx - 830, yy - 1340) - 78)
    arr *= (1 - 0.10 * np.exp(-(ring / 4.0) ** 2))[..., None]
    out = HERE / "generated_preview.png"   # the in-game map is now the user's drawing (kanyon_taramasi_user.webp, 2026-11-29)
    Image.fromarray(np.clip(arr, 0, 255).astype(np.uint8)).save(out)
    print("WROTE", out)


if __name__ == "__main__":
    main()
