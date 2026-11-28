# Generates the "can be grabbed" hand icon shown under the crosshair when it is on something the player can hold
# (MAIN_GDD: the helm wheel). Same felt-tip marker look as the crosshair: off-white ink, slightly uneven edges,
# fibre texture, a soft dark halo for contrast.
# Output: Assets/Resources/UI/T_Icon_Hand.png (256 px, drawn at 4x and downsampled).
# Run: python Assets/UI/Source~/make_hand_icon.py
import math, pathlib, random
import numpy as np
from PIL import Image, ImageDraw, ImageFilter

HERE = pathlib.Path(__file__).resolve().parent
OUT = HERE.parents[1] / "Resources" / "UI" / "T_Icon_Hand.png"
OUT.parent.mkdir(parents=True, exist_ok=True)

S = 256
K = 4                     # supersampling
W = S * K
rng = random.Random(1128)

def capsule(draw, p0, p1, r):
    (x0, y0), (x1, y1) = p0, p1
    n = max(2, int(math.hypot(x1 - x0, y1 - y0) / (r * 0.25)))
    for i in range(n + 1):
        t = i / n
        cx, cy = x0 + (x1 - x0) * t, y0 + (y1 - y0) * t
        rr = r * (1.0 + 0.04 * math.sin(t * 7 + rng.random()))      # a marker never holds a perfect width
        draw.ellipse([cx - rr, cy - rr, cx + rr, cy + rr], fill=255)

# An open hand, palm toward the viewer, fingers up, thumb out to the left (reads as "grab").
mask = Image.new("L", (W, W), 0)
d = ImageDraw.Draw(mask)
u = W / 256.0
# palm
d.rounded_rectangle([86 * u, 112 * u, 176 * u, 200 * u], radius=30 * u, fill=255)
d.ellipse([84 * u, 150 * u, 178 * u, 222 * u], fill=255)
# fingers fanned out a little (base x, base y, tip x, tip y, radius)
for bx, by, tx, ty, r in ((100, 128, 84, 62, 10), (122, 120, 116, 40, 10.5), (144, 120, 150, 44, 10.5), (165, 132, 184, 72, 9.5)):
    capsule(d, (bx * u, by * u), (tx * u, ty * u), r * u)
# thumb
capsule(d, (98 * u, 176 * u), (58 * u, 128 * u), 12 * u)
# wrist cuff stub
d.rounded_rectangle([100 * u, 200 * u, 166 * u, 230 * u], radius=10 * u, fill=255)

cover = np.asarray(mask, np.float32) / 255

# Down to 256 px.
cover = np.asarray(Image.fromarray((cover * 255).astype(np.uint8)).resize((S, S), Image.LANCZOS), np.float32) / 255

# Felt texture, ink pooling along the edge, slight bleed, dark halo (same recipe as the crosshair).
noise = np.random.default_rng(11).random((S, S)).astype(np.float32)
fibres = np.asarray(Image.fromarray((noise * 255).astype(np.uint8)).filter(ImageFilter.GaussianBlur(0.8)), np.float32) / 255
inner = np.asarray(Image.fromarray((cover * 255).astype(np.uint8)).filter(ImageFilter.MinFilter(5)), np.float32) / 255
pool = np.clip(cover - inner, 0, 1)
bleed = np.asarray(Image.fromarray((cover * 255).astype(np.uint8)).filter(ImageFilter.GaussianBlur(2.0)), np.float32) / 255
alpha = np.clip(cover * (0.80 + 0.20 * fibres) + bleed * 0.15 + pool * 0.10, 0, 1)
halo = np.asarray(Image.fromarray((cover * 255).astype(np.uint8)).filter(ImageFilter.GaussianBlur(5)), np.float32) / 255

base = np.array([0.95, 0.93, 0.86]); pooled = np.array([0.88, 0.84, 0.74]); dark = np.array([0.06, 0.07, 0.07])
mix = pool[..., None]
inkc = base * (1 - mix) + pooled * mix
rgb = inkc * alpha[..., None] + dark * (halo * 0.6 * (1 - alpha))[..., None]
out_a = np.clip(alpha * 0.9 + halo * 0.35 * (1 - alpha), 0, 1)
col = np.where(out_a[..., None] > 1e-4, rgb / np.maximum(out_a[..., None], 1e-4), 0)
Image.fromarray((np.dstack([np.clip(col, 0, 1), out_a]) * 255).astype(np.uint8), "RGBA").save(OUT)
print("wrote", OUT)
