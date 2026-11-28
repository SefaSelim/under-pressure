# Generates the crosshair: a plain round felt-tip-marker dot (MAIN_GDD: large, hand-drawn marker look).
# Output: Assets/Resources/UI/T_Crosshair_Marker.png (256 px, drawn at 4x and kept large for crisp scaling).
# Run: python Assets/UI/Source~/make_crosshair.py
import math, pathlib, random
import numpy as np
from PIL import Image, ImageFilter

HERE = pathlib.Path(__file__).resolve().parent
OUT = HERE.parents[1] / "Resources" / "UI" / "T_Crosshair_Marker.png"
OUT.parent.mkdir(parents=True, exist_ok=True)

S = 256
rng = random.Random(1987)
ink = np.zeros((S, S), np.float32)          # coverage 0..1
pool = np.zeros((S, S), np.float32)         # extra density where the nib pauses

def nib(cx, cy, r, amount, field):
    y0, y1 = max(0, int(cy - r - 2)), min(S, int(cy + r + 3))
    x0, x1 = max(0, int(cx - r - 2)), min(S, int(cx + r + 3))
    yy, xx = np.mgrid[y0:y1, x0:x1]
    d = np.sqrt((xx - cx) ** 2 + (yy - cy) ** 2)
    a = np.clip((r - d) / 1.6 + 0.5, 0, 1) * amount
    field[y0:y1, x0:x1] = np.maximum(field[y0:y1, x0:x1], a)

def stroke(p0, p1, width, wobble):
    (x0, y0), (x1, y1) = p0, p1
    length = math.hypot(x1 - x0, y1 - y0)
    n = int(length * 1.5)
    nx, ny = -(y1 - y0) / length, (x1 - x0) / length
    phase = rng.random() * 6.28
    for i in range(n + 1):
        t = i / n
        w = math.sin(t * 3.1 + phase) * wobble + math.sin(t * 9.7 + phase * 2) * wobble * 0.35
        cx = x0 + (x1 - x0) * t + nx * w
        cy = y0 + (y1 - y0) * t + ny * w
        r = width * (0.88 + 0.12 * math.sin(t * 5 + phase)) * (0.92 if 0.1 < t < 0.9 else 1.0)
        nib(cx, cy, r, 0.92 + rng.random() * 0.08, ink)
    # Ink pools where the marker touches down and lifts off.
    for t in (0.0, 1.0):
        nib(x0 + (x1 - x0) * t, y0 + (y1 - y0) * t, width * 1.12, 1.0, pool)

c = S / 2
# A plain round dot (user decision): one felt-tip dab, its edge slightly uneven like marker ink on paper.
R = 34.0
for k in range(220):
    a = rng.random() * 6.2832
    rr = R * (0.55 + 0.45 * rng.random())
    nib(c + math.cos(a) * (R - rr) * 0.35, c + math.sin(a) * (R - rr) * 0.35, rr, 0.97, ink)
for k in range(48):                                   # uneven rim
    a = k / 48 * 6.2832
    rr = R + math.sin(a * 3 + 1.3) * 1.4 + math.sin(a * 7) * 0.8
    nib(c + math.cos(a) * (rr - 4.5), c + math.sin(a) * (rr - 4.5), 4.8, 1.0, ink)
    nib(c + math.cos(a) * (rr - 3.5), c + math.sin(a) * (rr - 3.5), 2.6, 0.7, pool)   # ink gathers at the edge

# Felt texture: fibrous streak noise inside the strokes, slight bleed at the edges.
noise = np.random.default_rng(7).random((S, S)).astype(np.float32)
fibres = np.asarray(Image.fromarray((noise * 255).astype(np.uint8)).filter(ImageFilter.GaussianBlur(0.8)), np.float32) / 255
cover = np.clip(ink, 0, 1)
bleed = np.asarray(Image.fromarray((cover * 255).astype(np.uint8)).filter(ImageFilter.GaussianBlur(2.2)), np.float32) / 255
alpha = np.clip(cover * (0.78 + 0.22 * fibres) + bleed * 0.18 + pool * 0.12, 0, 1)

# Colour: off-white marker ink, a touch warmer where it pools; a soft dark halo for contrast on light walls.
halo = np.asarray(Image.fromarray((np.clip(cover + pool, 0, 1) * 255).astype(np.uint8)).filter(ImageFilter.GaussianBlur(5)), np.float32) / 255
rgb = np.zeros((S, S, 3), np.float32)
base = np.array([0.95, 0.93, 0.86]); pooled = np.array([0.90, 0.86, 0.76]); dark = np.array([0.06, 0.07, 0.07])
mix = np.clip(pool, 0, 1)[..., None]
inkc = base * (1 - mix) + pooled * mix
rgb = inkc * alpha[..., None] + dark * (halo * 0.55 * (1 - alpha))[..., None]
out_a = np.clip(alpha * 0.88 + halo * 0.30 * (1 - alpha), 0, 1)
# Straight (non-premultiplied) colour for Unity.
col = np.where(out_a[..., None] > 1e-4, rgb / np.maximum(out_a[..., None], 1e-4), 0)
img = np.dstack([np.clip(col, 0, 1), out_a])
Image.fromarray((img * 255).astype(np.uint8), "RGBA").save(OUT)
print("wrote", OUT)
