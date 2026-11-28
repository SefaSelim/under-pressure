# Generates the "can be grabbed" hand icon that takes the crosshair dot's place when the crosshair is on something
# the player can hold (MAIN_GDD: the helm wheel). A closed, grabbing fist (four knuckles on top, the thumb folded
# across on the left, a round palm below) as a solid off-white shape in the crosshair's felt-tip marker look (fibre
# texture, ink pooling at the edge, a soft dark halo, no outline); only the finger gaps and the thumb's inner edge
# are drawn as thin dark marker lines.
# Output: Assets/Resources/UI/T_Icon_Hand.png (256 px, drawn at 4x and downsampled).
# Run: python Assets/UI/Source~/make_hand_icon.py
import math, pathlib, random
import numpy as np
from PIL import Image, ImageDraw, ImageFilter

HERE = pathlib.Path(__file__).resolve().parent
OUT = HERE.parents[1] / "Resources" / "UI" / "T_Icon_Hand.png"
OUT.parent.mkdir(parents=True, exist_ok=True)

S = 256
K = 4
W = S * K
rng = random.Random(1128)

# Shape authored in a 500 x 500 frame, then fitted into the canvas with a margin.
FRAME = 500.0
FIT = 0.86
def P(x, y):
    sc = W / FRAME * FIT
    off = W * (1 - FIT) / 2
    return (off + x * sc, off + y * sc)

STROKE = 34.0          # stroke width in frame units

def line(a, b, n=None):
    n = n or max(2, int(math.hypot(b[0] - a[0], b[1] - a[1]) / 2))
    return [(a[0] + (b[0] - a[0]) * t / n, a[1] + (b[1] - a[1]) * t / n) for t in range(n + 1)]

def arc(cx, cy, rx, ry, a0, a1, n=80):
    # degrees, 0 = +x, 90 = +y (down); goes from a0 to a1
    return [(cx + rx * math.cos(math.radians(a0 + (a1 - a0) * t / n)),
             cy + ry * math.sin(math.radians(a0 + (a1 - a0) * t / n))) for t in range(n + 1)]

paths = []
# Knuckles: three fingers with round tops, a lower fourth on the right.
for cx in (150, 218, 286):
    paths.append(arc(cx, 75, 34, 34, 180, 360))
paths.append(arc(360, 108, 38, 38, 180, 360))
# Finger separators (short lines down from where two knuckles meet).
for x in (184, 252):
    paths.append(line((x, 75), (x, 142)))
paths.append(line((320, 75), (321, 142)))   # third/fourth: the fourth knuckle starts lower on this line
# Index finger's left edge, continuing down as the inner end of the thumb.
paths.append(line((116, 75), (116, 232)))
# Right edge of the little finger down to the palm.
paths.append(line((398, 108), (398, 270)))
# Round palm: from the right side under and round to the left side.
paths.append(arc(222, 270, 176, 182, 0, 180, 160))
# Left side up to the thumb's rounded top, then across to the index finger.
paths.append(line((46, 270), (46, 196)))
paths.append(arc(96, 196, 50, 50, 180, 270, 40))
paths.append(line((96, 146), (116, 143)))

sc = W / FRAME * FIT
def stamp(draw, path, width, wobble=0.05):
    phase = rng.random() * 6.28
    for i, (x, y) in enumerate(path):
        t = i / max(1, len(path) - 1)
        r = width * 0.5 * sc * (1.0 + wobble * math.sin(t * 9 + phase))   # marker pressure varies a little
        px, py = P(x, y)
        draw.ellipse([px - r, py - r, px + r, py + r], fill=255)

# Silhouette: the outline strokes plus everything they enclose (flood-filled from the palm).
outline = Image.new("L", (W, W), 0)
d = ImageDraw.Draw(outline)
for path in paths:
    stamp(d, path, STROKE)
filled = outline.copy()
ImageDraw.floodfill(filled, (int(P(222, 300)[0]), int(P(222, 300)[1])), 128)
silhouette = Image.fromarray(((np.asarray(filled) > 0) * 255).astype(np.uint8))

# Inner detail lines (finger gaps, thumb's inner edge), thinner and dark.
detail = Image.new("L", (W, W), 0)
dd = ImageDraw.Draw(detail)
for x in (184, 252):
    stamp(dd, line((x, 96), (x, 146)), 15, 0.08)
stamp(dd, line((320, 100), (321, 146)), 15, 0.08)
stamp(dd, line((116, 156), (116, 236)), 15, 0.08)

cover = np.asarray(silhouette.resize((S, S), Image.LANCZOS), np.float32) / 255
lines = np.asarray(detail.resize((S, S), Image.LANCZOS), np.float32) / 255 * cover

# Same ink recipe as the crosshair: off-white marker ink, fibres, pooling at the edge, light bleed, dark halo.
noise = np.random.default_rng(11).random((S, S)).astype(np.float32)
fibres = np.asarray(Image.fromarray((noise * 255).astype(np.uint8)).filter(ImageFilter.GaussianBlur(0.8)), np.float32) / 255
inner = np.asarray(Image.fromarray((cover * 255).astype(np.uint8)).filter(ImageFilter.MinFilter(5)), np.float32) / 255
pool = np.clip(cover - inner, 0, 1)
bleed = np.asarray(Image.fromarray((cover * 255).astype(np.uint8)).filter(ImageFilter.GaussianBlur(2.2)), np.float32) / 255
alpha = np.clip(cover * (0.78 + 0.22 * fibres) + bleed * 0.18 + pool * 0.12, 0, 1)
halo = np.asarray(Image.fromarray((np.clip(cover + pool, 0, 1) * 255).astype(np.uint8)).filter(ImageFilter.GaussianBlur(5)), np.float32) / 255

base = np.array([0.95, 0.93, 0.86]); pooled = np.array([0.90, 0.86, 0.76]); dark = np.array([0.06, 0.07, 0.07])
mix = np.clip(pool, 0, 1)[..., None]
inkc = base * (1 - mix) + pooled * mix
L = lines[..., None] * 0.85
inkc = inkc * (1 - L) + dark * L
rgb = inkc * alpha[..., None] + dark * (halo * 0.55 * (1 - alpha))[..., None]
out_a = np.clip(alpha * 0.88 + halo * 0.30 * (1 - alpha), 0, 1)
col = np.where(out_a[..., None] > 1e-4, rgb / np.maximum(out_a[..., None], 1e-4), 0)
Image.fromarray((np.dstack([np.clip(col, 0, 1), out_a]) * 255).astype(np.uint8), "RGBA").save(OUT)
print("wrote", OUT)
