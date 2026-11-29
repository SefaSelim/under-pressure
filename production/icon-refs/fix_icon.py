"""Repaint the star onto the tower, replace the brick foam, remove the dark blob."""
import sys
import numpy as np
import cv2
from PIL import Image

src_path, out_path = sys.argv[1], sys.argv[2]
src = np.array(Image.open(src_path).convert("RGB")).astype(np.float32)
img = src.copy()
H, W = img.shape[:2]
rng = np.random.default_rng(7)
yy, xx = np.mgrid[0:H, 0:W]
R, G, B = src[..., 0], src[..., 1], src[..., 2]

def poly_mask(pts, grow=0):
    m = np.zeros((H, W), np.uint8)
    cv2.fillPoly(m, [np.round(pts).astype(np.int32)], 255)
    if grow:
        m = cv2.dilate(m, cv2.getStructuringElement(cv2.MORPH_ELLIPSE, (grow * 2 + 1,) * 2))
    return m > 0

# ---- 1. erase the sticker star (measured in a 3x crop at origin 780,640)
c = lambda x, y: (780 + x / 3, 640 + y / 3)
old = np.array([c(*p) for p in [(662, 308), (776, 548), (1042, 576), (852, 758), (902, 1024),
                                (664, 892), (426, 1024), (466, 756), (272, 576), (546, 548)]])
old_mask = poly_mask(old, 9)
ys_ref = [c(0, 0)[1], c(0, 880)[1]]
left = lambda y: np.interp(y, ys_ref, [c(382, 0)[0], c(300, 0)[0]])
right = lambda y: np.interp(y, ys_ref, [c(930, 0)[0], c(1015, 0)[0]])
for y, x in zip(*np.nonzero(old_mask)):
    l, r = left(y), right(y)
    if l <= x <= r:
        yr = int(c(0, 270)[1]) + (y % 8)
        u = (x - l) / (r - l)
        img[y, x] = src[yr, int(round(left(yr) + u * (right(yr) - left(yr))))]
    else:  # plain dark-red stripe behind both overhanging tips
        sx = int(l - 40 - (x % 9)) if x < l else int(r + 22 + (x % 9))
        img[y, x] = src[min(y, int(c(0, 640)[1])), sx]

ya, yb = int(c(0, 262)[1]), int(c(0, 1100)[1])
for y in range(ya, yb + 1):
    l, r = left(y), right(y)
    t = (y - ya) / (yb - ya)
    xs = np.arange(int(np.ceil(l)) + 4, int(r) - 4)
    u = (xs - l) / (r - l)
    a, b = ya - (y % 6), yb + (y % 6)
    xa = np.round(left(a) + u * (right(a) - left(a))).astype(int)
    xb = np.round(left(b) + u * (right(b) - left(b))).astype(int)
    img[y, xs] = src[a, xa] * (1 - t) + src[b, xb] * t

# ---- 2. paint a smaller star that follows the facets
cx, cy, rad = 999.0, 850.0, 98.0
pts = []
for i in range(10):
    a = -np.pi / 2 + i * np.pi / 5
    k = rad if i % 2 == 0 else rad * 0.43
    dx = k * np.cos(a)
    fold = 62.0                       # side facets turn away: foreshorten beyond the fold
    if abs(dx) > fold:
        dx = np.sign(dx) * (fold + (abs(dx) - fold) * 0.72)
    pts.append((cx + dx, cy + k * np.sin(a)))
pts = np.array(pts)
outer = poly_mask(pts)
inner = cv2.erode(outer.astype(np.uint8), cv2.getStructuringElement(cv2.MORPH_ELLIPSE, (15, 15))) > 0

CELL = 4                              # same texel size as the hull dithering
def blocks(lo, hi):
    n = rng.uniform(lo, hi, (H // CELL + 1, W // CELL + 1)).astype(np.float32)
    return np.kron(n, np.ones((CELL, CELL), np.float32))[:H, :W]

under = img.copy()
lum = under.mean(axis=2)
ref = np.median(lum[outer])
shade = np.clip(0.52 + 0.46 * lum / ref, 0.70, 1.08)
shade *= np.interp(yy, [cy - rad, cy + rad], [1.06, 0.86])
paint = np.zeros_like(img)
paint[outer] = (224, 202, 156)
paint[inner] = (172, 34, 26)
paint = paint * shade[..., None] * blocks(0.92, 1.07)[..., None]
bayer = np.tile(np.kron(np.array([[0, 2], [3, 1]]) / 4.0, np.ones((CELL, CELL))), (H // 8 + 1, W // 8 + 1))[:H, :W]
dark_side = np.clip((xx - (cx - 10)) / -70.0, 0, 1) + np.clip((yy - cy) / 130.0, 0, 1)
paint[(dark_side * 0.6 > bayer + 0.25)] *= 0.80
grain = cv2.resize(rng.random((H // 22, W // 22)).astype(np.float32), (W, H), interpolation=cv2.INTER_CUBIC)
wear = grain + (blocks(0, 1) - 0.5) * 0.55
edge = outer & ~(cv2.erode(inner.astype(np.uint8), np.ones((9, 9), np.uint8)) > 0)
chip = outer & ((wear > 0.93) | (edge & (wear > 0.83)))
alpha = np.where(chip, 0.12, 0.93) * outer
img = img * (1 - alpha[..., None]) + paint * alpha[..., None]
for x0, y0, length in [(962, 874, 44), (1036, 842, 30)]:   # rust runs
    for j in range(0, length, CELL):
        s = (slice(y0 + j, y0 + j + CELL), slice(x0, x0 + CELL * (2 if j < length // 2 else 1)))
        k = 0.5 * (1 - j / length) * outer[s][..., None]
        img[s] = img[s] * (1 - k) + np.array((88, 44, 30)) * k

# ---- 3. remove the brick foam and the dark blob
line = np.array([(466, 1622), (600, 1668), (805, 1712), (1000, 1694), (1200, 1646), (1350, 1596), (1497, 1534)], float)
water_y = np.interp(xx, line[:, 0], line[:, 1])
zone = poly_mask(np.array([(340, 1500), (1560, 1400), (1600, 1520), (1300, 1760), (800, 1800), (340, 1700)]))
brick = zone & (R > 105) & (G > 96) & (R - B > 12) & (G - B > 4)
brick = cv2.morphologyEx(brick.astype(np.uint8), cv2.MORPH_OPEN, np.ones((5, 5), np.uint8))
# keep only brick-sized patches: small bright rivets on the hull stay
n, lab, st, _ = cv2.connectedComponentsWithStats(brick)
brick = np.isin(lab, [i for i in range(1, n) if st[i, cv2.CC_STAT_AREA] > 300]).astype(np.uint8)
brick = cv2.dilate(brick, np.ones((13, 13), np.uint8)) > 0
in_hull = (xx >= 468) & (xx <= 1495) & (yy <= water_y)

blob_zone = poly_mask(np.array([(0, 1362), (470, 1362), (470, 1440), (462, 1640), (280, 1640), (0, 1480)]))
blob = blob_zone & (G >= R - 3) & ((R + G + B) / 3 < 47)
blob = cv2.dilate(blob.astype(np.uint8), np.ones((15, 15), np.uint8)) > 0
blob &= (G >= R - 3) & ~((xx >= 466) & (yy <= water_y))

shadow = zone & (yy > water_y - 4) & (xx > 330)
to_water = ((brick & ~in_hull) | blob | (shadow & cv2.dilate(brick.astype(np.uint8), np.ones((41, 41), np.uint8)).astype(bool) & ~in_hull))
to_hull = brick & in_hull
bad = to_water | to_hull | brick

for x in np.unique(np.nonzero(to_hull)[1]):
    ys = np.nonzero(to_hull[:, x])[0]
    top = ys.min() - 3
    for y in ys:
        d = (y - top) % 52
        d = d if d < 26 else 52 - d
        img[y, x] = src[top - d, x] * np.interp(y, [top, top + 90], [1.0, 0.72])

# water: smooth fill from the surrounding sea, then re-add faceted grain
base = img.copy()
sea = (G > R + 8) & ~bad & (yy > 1340) & ((R + G + B) / 3 > 40) & (R < 60)
hole = to_water
small = (W // 8, H // 8)
weight = cv2.resize(sea.astype(np.float32), small, interpolation=cv2.INTER_AREA)
colour = cv2.resize(base * sea[..., None], small, interpolation=cv2.INTER_AREA)
k = 61
fill = cv2.GaussianBlur(colour, (k, k), 0) / (cv2.GaussianBlur(weight, (k, k), 0)[..., None] + 1e-5)
fill = cv2.resize(fill, (W, H), interpolation=cv2.INTER_LINEAR)
facet = np.zeros((H, W), np.float32) + 1.0
for _ in range(150):
    px, py = rng.integers(0, 1700), rng.integers(1380, 1860)
    tri = np.array([(px, py), (px + rng.integers(60, 220), py + rng.integers(-25, 25)),
                    (px + rng.integers(0, 120), py + rng.integers(20, 70))])
    cv2.fillPoly(facet, [tri.astype(np.int32)], float(rng.uniform(0.93, 1.07)))
soft = cv2.GaussianBlur(hole.astype(np.float32), (21, 21), 0)
soft = np.where(hole, 1.0, soft * ~to_hull * ((yy > water_y) | (xx < 466) | (xx > 1497)) * (G >= R - 3))
# left of the hull's true edge is sea: shadow and leftover foam go
hull_left = np.interp(yy, [1360, 1475, 1505, 1640], [540, 485, 470, 469])
side = (yy > 1385) & (yy < 1645) & (xx > 330) & (xx < hull_left) & (G >= R - 6)
soft = np.maximum(soft, cv2.GaussianBlur((side | ((yy > 1400) & (yy < 1630) & (xx > 250) & (xx <= 340) & (G >= R - 6))).astype(np.float32), (41, 41), 0))
soft = np.where(side & (xx > 340), 1.0, soft * ((xx <= hull_left) | (yy > water_y) | (yy < 1385) | (xx > 1497)))
img = img * (1 - soft[..., None]) + fill * facet[..., None] * soft[..., None]

# ---- 4. new broken pixel foam along the waterline
P = 7
cream, mid, dim = np.array((226, 216, 188)), np.array((150, 164, 154)), np.array((86, 112, 112))

def cell(x, y, col):
    gx, gy = int(x) // P * P, int(y) // P * P
    img[gy:gy + P, gx:gx + P] = col * rng.uniform(0.95, 1.04)

nx = np.arange(440, 1535, P)
rough = np.interp(nx, nx[::6], rng.uniform(0.15, 1.0, len(nx[::6])))
for x, r in zip(nx, rough):
    y = np.interp(x, line[:, 0], line[:, 1])
    bow = np.exp(-((x - 805) / 230.0) ** 2)
    up = (8 + 52 * bow) * r + rng.uniform(0, 12)
    down = 10 + 22 * r + 14 * bow
    for dy in np.arange(-up, down, P):
        t = dy / down if dy > 0 else -dy / up
        if rng.random() < t * 0.65 - 0.05:
            continue
        cell(x, y + dy, cream if t < 0.55 else mid if t < 0.85 else dim)
for _ in range(240):                    # spray and wake
    x = rng.uniform(330, 1640)
    y = np.interp(x, line[:, 0], line[:, 1]) + rng.uniform(6, 80)
    if rng.random() < 0.7:
        for i in range(rng.integers(2, 6)):
            cell(x + i * P, y, dim)
    else:
        cell(x, y, mid)

# thin cream sliver left from the last brick at the stern edge
for y in range(1455, 1538):
    for x in range(1486, 1512):
        if img[y, x, 0] > 95 and img[y, x, 1] > 85:
            img[y, x] = img[y, 1514 + (x % 5)]

# shaded end of the leftmost brick, left of the hull
box = img[1575:1660, 330:440]
old_brick = cv2.dilate(((box[..., 0] > 55) & (box[..., 0] >= box[..., 1] - 6) & (box.mean(axis=2) < 190)).astype(np.uint8), np.ones((7, 7), np.uint8)) > 0
box[old_brick] = img[1575:1660, 190:300][old_brick]

Image.fromarray(np.clip(img, 0, 255).astype(np.uint8)).save(out_path)
print("ok")
