"""Draws the original PROJECT SILENT medallion for the opening intro (MAIN_GDD › Açılış introsu).

Writes Assets/Art/Intro/Emblem_Albedo.png and Emblem_Height.png (1024 px). Unity turns the height map into a
normal map on import (IntroSetup). Layout, colours and heights follow the art-director spec of 2026-11-28:
riveted rim, "UNITED STATES NAVY" / "SILENT SONAR PROGRAM" band, navy enamel field, a submarine in side view
with fading sonar arcs ahead of the bow, two leaf branches, a brass star. No skull, wings or copied insignia.

Run:  python Tools/Intro/make_emblem.py   (needs Pillow only)
"""
import math
import os
import random

from PIL import Image, ImageDraw, ImageFilter, ImageFont

ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", ".."))
OUT = os.path.join(ROOT, "Assets", "Art", "Intro")
FONT = os.path.join(ROOT, "Assets", "TextMesh Pro", "Fonts", "LiberationSans.ttf")

FINAL = 1024
SS = 2                      # supersampling
S = FINAL * SS
C = S / 2
R = S / 2 * 0.985           # emblem radius in px (a hair inside the square)

PEWTER = (158, 161, 163)
POLISH = (204, 207, 209)
RECESS = (77, 79, 84)
NAVY = (18, 28, 56)
BRASS = (184, 148, 82)

alb = Image.new("RGB", (S, S), RECESS)
hgt = Image.new("L", (S, S), 0)
da = ImageDraw.Draw(alb)
dh = ImageDraw.Draw(hgt)


def h(v):
    return int(max(0, min(1, v)) * 255)


def P(x, y):
    """Emblem coords (centre 0,0, radius 1, y up) to pixels."""
    return (C + x * R, C - y * R)


def circle(r, colour, height):
    x0, y0 = P(-r, r)
    x1, y1 = P(r, -r)
    da.ellipse([x0, y0, x1, y1], fill=colour)
    dh.ellipse([x0, y0, x1, y1], fill=h(height))


def poly(points, colour, height):
    pts = [P(x, y) for x, y in points]
    da.polygon(pts, fill=colour)
    dh.polygon(pts, fill=h(height))


def ellipse_pts(cx, cy, a, b, rot, n=28):
    pts = []
    for i in range(n):
        t = 2 * math.pi * i / n
        x, y = a * math.cos(t), b * math.sin(t)
        pts.append((cx + x * math.cos(rot) - y * math.sin(rot), cy + x * math.sin(rot) + y * math.cos(rot)))
    return pts


def arc_band(cx, cy, r, width, a0, a1, colour, height, steps=48):
    """A thick arc between angles a0..a1 (degrees) around (cx, cy)."""
    outer, inner = [], []
    for i in range(steps + 1):
        a = math.radians(a0 + (a1 - a0) * i / steps)
        outer.append((cx + (r + width / 2) * math.cos(a), cy + (r + width / 2) * math.sin(a)))
        inner.append((cx + (r - width / 2) * math.cos(a), cy + (r - width / 2) * math.sin(a)))
    poly(outer + inner[::-1], colour, height)


# ---------------------------------------------------------------- rings
# Rim bevel: a radial gradient in height from 0.85 at the edge to a 1.0 crest.
for i in range(24):
    t = i / 23
    r = 1.0 - 0.07 * t
    circle(r, POLISH if t > 0.3 else PEWTER, 0.85 + 0.15 * math.sin(t * math.pi))
circle(0.92, RECESS, 0.55)                       # text band (recessed)
circle(0.81, POLISH, 0.90)                       # inner polished ring
circle(0.78, NAVY, 0.25)                         # enamel field

# Rivets: small domes on r 0.965.
for i in range(32):
    a = 2 * math.pi * i / 32 + math.pi / 32
    cx, cy = 0.965 * math.cos(a), 0.965 * math.sin(a)
    for k in range(6):
        rr = 0.012 * (1 - k / 6)
        x0, y0 = P(cx - rr, cy + rr)
        x1, y1 = P(cx + rr, cy - rr)
        da.ellipse([x0, y0, x1, y1], fill=POLISH)
        dh.ellipse([x0, y0, x1, y1], fill=h(0.92 + 0.08 * k / 5))

# ---------------------------------------------------------------- band text
font_px = int(0.075 * R)
font = ImageFont.truetype(FONT, font_px)


def glyph(ch):
    w = int(font.getlength(ch)) + 8
    img = Image.new("L", (w + 8, font_px + 16), 0)
    ImageDraw.Draw(img).text((4, 4), ch, font=font, fill=255, stroke_width=max(1, font_px // 22), stroke_fill=255)
    return img


def arc_text(text, centre_deg, span_deg, radius, top):
    widths = [font.getlength(ch) + font_px * 0.22 for ch in text]
    total = sum(widths)
    start = centre_deg + span_deg / 2 if top else centre_deg - span_deg / 2
    acc = 0.0
    for ch, w in zip(text, widths):
        frac = (acc + w / 2) / total
        acc += w
        if ch == " ":
            continue
        ang = start - span_deg * frac if top else start + span_deg * frac
        g = glyph(ch)
        rot = (ang - 90) if top else (ang - 270)
        g = g.rotate(rot, resample=Image.BICUBIC, expand=True)
        a = math.radians(ang)
        cx, cy = P(radius * math.cos(a), radius * math.sin(a))
        pos = (int(cx - g.width / 2), int(cy - g.height / 2))
        alb.paste(Image.new("RGB", g.size, POLISH), pos, g)
        hgt.paste(Image.new("L", g.size, h(0.80)), pos, g)


arc_text("UNITED STATES NAVY", 90, 150, 0.865, top=True)
arc_text("SILENT SONAR PROGRAM", 270, 160, 0.865, top=False)
for a in (0, 180):
    x, y = 0.865 * math.cos(math.radians(a)), 0.865 * math.sin(math.radians(a))
    circle_pts = ellipse_pts(x, y, 0.018, 0.018, 0)
    poly(circle_pts, POLISH, 0.85)

# ---------------------------------------------------------------- submarine (bow right)
HY, HH = 0.02, 0.13
hull = []
# top edge from stern point to bow cap start
for i in range(21):
    x = -0.50 + 0.25 * i / 20                       # taper -0.50 .. -0.25
    hull.append((x, HY + HH / 2 * (i / 20) ** 0.7))
hull.append((0.24, HY + HH / 2))
for i in range(1, 16):                              # bow half-ellipse cap 0.24..0.30
    t = math.pi / 2 - math.pi * i / 16
    hull.append((0.24 + 0.06 * math.cos(t), HY + HH / 2 * math.sin(t)))
hull.append((0.24, HY - HH / 2))
for i in range(20, -1, -1):
    x = -0.50 + 0.25 * i / 20
    hull.append((x, HY - HH / 2 * (i / 20) ** 0.7))
poly(hull, POLISH, 0.72)
# Dome along the centre line.
poly([(-0.40, HY + 0.012), (0.27, HY + 0.012), (0.27, HY - 0.012), (-0.40, HY - 0.012)], POLISH, 0.80)
# Sail, sail plane, rudder.
poly([(0.00, HY + HH / 2 - 0.01), (0.14, HY + HH / 2 - 0.01), (0.12, 0.17), (0.02, 0.17)], POLISH, 0.80)
poly([(0.03, 0.125), (0.11, 0.125), (0.11, 0.110), (0.03, 0.110)], POLISH, 0.84)
poly([(-0.47, HY + 0.07), (-0.43, HY + 0.07), (-0.41, HY), (-0.43, HY - 0.07), (-0.47, HY - 0.07)], POLISH, 0.75)
# A row of tiny recessed hull plates for scale.
for i in range(6):
    x = -0.30 + i * 0.09
    poly([(x, HY - 0.035), (x + 0.004, HY - 0.035), (x + 0.004, HY + 0.035), (x, HY + 0.035)], PEWTER, 0.66)

# ---------------------------------------------------------------- sonar arcs (fading = silent)
bx, by = 0.32, 0.02
arc_band(bx, by, 0.09, 0.018, -40, 40, POLISH, 0.62)
for k in range(5):
    a0 = -40 + k * 16
    arc_band(bx, by, 0.15, 0.018, a0 + 2, a0 + 12, POLISH, 0.58, 12)
for k in range(3):
    a0 = -36 + k * 27
    arc_band(bx, by, 0.21, 0.018, a0 + 4, a0 + 14, PEWTER, 0.54, 12)

# ---------------------------------------------------------------- leaf branches
def branch(a_from, a_to, sign):
    # stem
    arc_band(0, 0, 0.60, 0.014, min(a_from, a_to), max(a_from, a_to), PEWTER, 0.60, 40)
    for i in range(8):
        a = a_from + (a_to - a_from) * (i + 1.2) / 8.6
        rr = 0.60 + (0.025 if i % 2 == 0 else -0.025)
        ar = math.radians(a)
        cx, cy = rr * math.cos(ar), rr * math.sin(ar)
        tangent = ar + math.pi / 2 * sign
        tilt = tangent + math.radians(35) * (1 if i % 2 == 0 else -1) * sign
        poly(ellipse_pts(cx, cy, 0.056, 0.022, tilt), PEWTER, 0.65)
        # midrib groove
        ex, ey = 0.045 * math.cos(tilt), 0.045 * math.sin(tilt)
        rib = [(cx - ex, cy - ey), (cx + ex, cy + ey)]
        da.line([P(*rib[0]), P(*rib[1])], fill=RECESS, width=max(2, int(0.006 * R)))
        dh.line([P(*rib[0]), P(*rib[1])], fill=h(0.60), width=max(2, int(0.006 * R)))


branch(267, 200, -1)
branch(273, 340, 1)
# Bow tying the stems at the bottom.
poly(ellipse_pts(-0.03, -0.60, 0.03, 0.015, math.radians(20)), POLISH, 0.70)
poly(ellipse_pts(0.03, -0.60, 0.03, 0.015, math.radians(-20)), POLISH, 0.70)
poly(ellipse_pts(0, -0.60, 0.012, 0.012, 0), POLISH, 0.74)

# ---------------------------------------------------------------- star
star = []
for i in range(10):
    a = math.pi / 2 + i * math.pi / 5
    r = 0.08 if i % 2 == 0 else 0.032
    star.append((r * math.cos(a), 0.45 + r * math.sin(a)))
poly(star, BRASS, 0.85)

# ---------------------------------------------------------------- brushed lathe noise (concentric)
rnd = random.Random(141)
rings = [rnd.uniform(-1, 1) for _ in range(int(R) + 4)]
apx = alb.load()
hpx = hgt.load()
for y in range(S):
    dy = y - C
    for x in range(S):
        dx = x - C
        r = math.sqrt(dx * dx + dy * dy)
        if r > R:
            continue
        n = rings[int(r)]
        cr, cg, cb = apx[x, y]
        if cb > cr + 20:            # enamel stays smooth
            continue
        k = int(n * 0.03 * 255)
        apx[x, y] = (max(0, min(255, cr + k)), max(0, min(255, cg + k)), max(0, min(255, cb + k)))
        hpx[x, y] = max(0, min(255, hpx[x, y] + int(n * 0.01 * 255)))

# Outside the coin: black albedo, zero height.
mask = Image.new("L", (S, S), 0)
ImageDraw.Draw(mask).ellipse([C - R, C - R, C + R, C + R], fill=255)
alb = Image.composite(alb, Image.new("RGB", (S, S), (0, 0, 0)), mask)
hgt = Image.composite(hgt, Image.new("L", (S, S), 0), mask)

# Soft edges in the height map so the normals bevel instead of stepping.
hgt = hgt.filter(ImageFilter.GaussianBlur(SS * 1.6))

os.makedirs(OUT, exist_ok=True)
alb.resize((FINAL, FINAL), Image.LANCZOS).save(os.path.join(OUT, "Emblem_Albedo.png"))
hgt.resize((FINAL, FINAL), Image.LANCZOS).save(os.path.join(OUT, "Emblem_Height.png"))
print("wrote", OUT)
