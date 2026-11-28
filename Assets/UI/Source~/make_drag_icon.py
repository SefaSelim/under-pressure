# Generates the "adjusting" icon shown in the crosshair's place while a radio knob is held and turned (user's sketch,
# 2026-11-28): a double-headed horizontal arrow with open chevron heads and a small ring in the middle, as solid
# off-white marker strokes in the crosshair's felt-tip look (fibres, ink pooling, soft dark halo, no outline).
# Output: Assets/Resources/UI/T_Icon_DragArrows.png (256 px, drawn at 4x and downsampled).
# Run: python Assets/UI/Source~/make_drag_icon.py
import math, pathlib, random
import numpy as np
from PIL import Image, ImageDraw, ImageFilter

HERE = pathlib.Path(__file__).resolve().parent
OUT = HERE.parents[1] / "Resources" / "UI" / "T_Icon_DragArrows.png"
OUT.parent.mkdir(parents=True, exist_ok=True)

S = 256
K = 4
W = S * K
rng = random.Random(2811)
FRAME = 500.0
FIT = 0.9

def P(x, y):
    sc = W / FRAME * FIT
    off = W * (1 - FIT) / 2
    return (off + x * sc, off + y * sc)

def line(a, b, n=None):
    n = n or max(2, int(math.hypot(b[0] - a[0], b[1] - a[1]) / 2))
    return [(a[0] + (b[0] - a[0]) * t / n, a[1] + (b[1] - a[1]) * t / n) for t in range(n + 1)]

def ring(cx, cy, r, n=90):
    return [(cx + r * math.cos(2 * math.pi * t / n), cy + r * math.sin(2 * math.pi * t / n)) for t in range(n + 1)]

STROKE = 30.0
paths = [
    line((40, 250), (190, 250)),            # left shaft
    line((310, 250), (460, 250)),           # right shaft
    line((40, 250), (115, 185)),            # left head, upper
    line((40, 250), (115, 315)),            # left head, lower
    line((460, 250), (385, 185)),           # right head, upper
    line((460, 250), (385, 315)),           # right head, lower
    ring(250, 250, 34),                     # the small ring in the middle
]

sc = W / FRAME * FIT
def stamp(draw, path, width, wobble=0.06):
    phase = rng.random() * 6.28
    for i, (x, y) in enumerate(path):
        t = i / max(1, len(path) - 1)
        r = width * 0.5 * sc * (1.0 + wobble * math.sin(t * 9 + phase))
        px, py = P(x, y)
        draw.ellipse([px - r, py - r, px + r, py + r], fill=255)

shape = Image.new("L", (W, W), 0)
d = ImageDraw.Draw(shape)
for path in paths:
    stamp(d, path, STROKE)
cover = np.asarray(shape.resize((S, S), Image.LANCZOS), np.float32) / 255

# Same ink recipe as the crosshair and the hand icon.
noise = np.random.default_rng(12).random((S, S)).astype(np.float32)
fibres = np.asarray(Image.fromarray((noise * 255).astype(np.uint8)).filter(ImageFilter.GaussianBlur(0.8)), np.float32) / 255
inner = np.asarray(Image.fromarray((cover * 255).astype(np.uint8)).filter(ImageFilter.MinFilter(5)), np.float32) / 255
pool = np.clip(cover - inner, 0, 1)
bleed = np.asarray(Image.fromarray((cover * 255).astype(np.uint8)).filter(ImageFilter.GaussianBlur(2.2)), np.float32) / 255
alpha = np.clip(cover * (0.78 + 0.22 * fibres) + bleed * 0.18 + pool * 0.12, 0, 1)
halo = np.asarray(Image.fromarray((np.clip(cover + pool, 0, 1) * 255).astype(np.uint8)).filter(ImageFilter.GaussianBlur(5)), np.float32) / 255

base = np.array([0.95, 0.93, 0.86]); pooled = np.array([0.90, 0.86, 0.76]); dark = np.array([0.06, 0.07, 0.07])
mix = np.clip(pool, 0, 1)[..., None]
inkc = base * (1 - mix) + pooled * mix
rgb = inkc * alpha[..., None] + dark * (halo * 0.55 * (1 - alpha))[..., None]
out_a = np.clip(alpha * 0.88 + halo * 0.30 * (1 - alpha), 0, 1)
col = np.where(out_a[..., None] > 1e-4, rgb / np.maximum(out_a[..., None], 1e-4), 0)
Image.fromarray((np.dstack([np.clip(col, 0, 1), out_a]) * 255).astype(np.uint8), "RGBA").save(OUT)
print("wrote", OUT)
