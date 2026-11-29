import sys
from PIL import Image, ImageDraw, ImageOps, ImageFilter, ImageStat
src = Image.open(sys.argv[1]).convert('RGB'); out = sys.argv[2]
W, H = src.size  # 1600x900

# panel polygon in the reference (red slanted panel incl. frame)
poly = [(676, 163), (1558, 112), (1558, 734), (672, 758)]
grow = [(636, 130), (1600, 76), (1600, 770), (632, 800)]

# clean paper patch, mirrored into a big sheet
patch = src.crop((190, 118, 676, 700))
pw, ph = patch.size
sheet = Image.new('RGB', (pw * 4, ph * 2))
for i in range(4):
    p = patch if i % 2 == 0 else ImageOps.mirror(patch)
    sheet.paste(p, (i * pw, 0)); sheet.paste(ImageOps.flip(p), (i * pw, ph))

clean = src.copy()
mask = Image.new('L', (W, H), 0); ImageDraw.Draw(mask).polygon(grow, fill=255)
fill = Image.new('RGB', (W, H)); fill.paste(sheet.crop((0, 0, W - 600, H)), (600, 0))
ref = ImageStat.Stat(src.crop((540, 200, 650, 690))).mean
got = ImageStat.Stat(sheet.crop((0, 0, 800, 600))).mean
fill = Image.merge('RGB', [b.point(lambda v, k=r/g: min(255, round(v * k))) for b, r, g in zip(fill.split(), ref, got)])
mask = mask.filter(ImageFilter.GaussianBlur(14))
clean.paste(fill, (0, 0), mask)
# put back the untouched header bar, floor and outer frame
keep = Image.new('L', (W, H), 255); ImageDraw.Draw(keep).polygon([(600,103),(1600,103),(1600,737),(600,775)], fill=0)
keep = keep.filter(ImageFilter.GaussianBlur(1.5))
clean.paste(src, (0, 0), keep)
# the right outer frame line (x≈1575) lives inside the panel band: restore that strip
clean.paste(src.crop((1566, 0, 1600, H)), (1566, 0))

# --- submarine: hull under water, conning tower above, red star on the tower ---
import math
from PIL import ImageChops
def wl(x): return 785 + (523 - x) * 0.0426          # water surface = top of the dark band, extended left
DY = 40
sub = Image.new('L', (W, H), 0); sp = sub.load(); s0 = src.load()
for y in range(700, 801):
    for x in range(44, 526):
        r, g, b = s0[x, y]
        if r + g + b < 240: sp[x, y + DY] = 255
sub = sub.filter(ImageFilter.MaxFilter(3)).filter(ImageFilter.MinFilter(3))
# paper above the new waterline, dark band below it
# paper above the new waterline: the clean paper rows just above, shifted down (same columns, so no tone seam)
paper = src.crop((26, 570, 640, 700))
pmk = Image.new('L', paper.size, 0)
pmk.putdata([min(255, max(0, (y - 2) * 14)) * min(255, max(0, (600 - 26 - x) * 6)) // 255 for y in range(paper.height) for x in range(paper.width)])
clean.paste(paper, (26, 680), pmk)
band_tex = src.crop((660, 796, 1276, 852))
band = Image.new('RGB', (W, H)); band.paste(band_tex, (44, 797)); band.paste(band_tex.crop((0, 0, 616, 20)), (44, 777))
bm = Image.new('L', (W, H), 0); ImageDraw.Draw(bm).polygon([(44, wl(44)), (660, wl(660)), (660, 853), (44, 853)], fill=255)
fade = Image.new('L', (80, H)); fade.putdata([round(255 * (1 - (i % 80) / 79)) for i in range(80 * H)])
fm = Image.new('L', (W, H), 255); fm.paste(fade, (580, 0)); fm.paste(0, (660, 0, W, H))
bm = ImageChops.multiply(bm, fm)
clean.paste(band, (0, 0), bm)
above = Image.new('L', (W, H), 0); ImageDraw.Draw(above).polygon([(0, 0), (W, 0), (W, wl(W)), (0, wl(0))], fill=255)
tm = Image.new('L', (W, H), 0); ImageDraw.Draw(tm).rectangle((245, 0, 320, H), fill=255)
tower = ImageChops.multiply(ImageChops.multiply(sub, above), tm); hull = ImageChops.subtract(sub, above)
clean.paste((35, 36, 31), (0, 0), tower)
# submerged hull, drawn clean so it reads as a submarine under the surface (4x supersampled)
K = 4; hl = Image.new('L', (W * K, H * K), 0); ol = Image.new('L', (W * K, H * K), 0)
def hull_poly(grow=0):
    top, bot, x0, x1 = 810 - grow, 840 + grow, 96 - grow, 520 + grow
    cy, ry = (top + bot) / 2, (bot - top) / 2
    pts = [(x0, cy - 5), (150, top + 3), (430, top)]
    pts += [(430 + (x1 - 430) * math.cos(th), cy + ry * math.sin(th)) for th in [(-90 + 9 * a) * math.pi / 180 for a in range(21)]]
    pts += [(150, bot - 2), (x0, cy + 5)]
    return [(x * K, y * K) for x, y in pts]
fins = [[(100, 819), (62, 806), (72, 825), (62, 845), (100, 831)]]   # stern rudder
dh = ImageDraw.Draw(hl); do = ImageDraw.Draw(ol)
do.polygon(hull_poly(2), fill=255); dh.polygon(hull_poly(0), fill=255)
for f in fins:
    do.polygon([(x * K, y * K) for x, y in f], fill=255)
    dh.polygon([((x + (2 if x < 90 else 0)) * K, y * K) for x, y in f], fill=255)
dh.rectangle((259 * K, int(wl(259)) * K, 300 * K, 812 * K), fill=255)   # tower stem under the surface
hl = hl.resize((W, H), Image.LANCZOS); ol = ol.resize((W, H), Image.LANCZOS)
clean.paste((196, 184, 146), (0, 0), ol)          # light outline
clean.paste((84, 88, 76), (0, 0), hl)             # hull body
d2 = ImageDraw.Draw(clean)
for x in range(180, 430, 42):                     # portholes
    d2.ellipse((x - 3, 820, x + 3, 826), fill=(196, 184, 146))
d2.line([(150, 833), (470, 833)], fill=(64, 67, 58), width=2)   # keel line
# star on the tower body (tower body is x 257..302, y 736..755 before the shift)
cx, cy, R = 280, 736 + DY + 9, 8.5
pts = [(cx + (R if i % 2 == 0 else R * .42) * math.sin(i * math.pi / 5), cy - (R if i % 2 == 0 else R * .42) * math.cos(i * math.pi / 5)) for i in range(10)]
ImageDraw.Draw(clean).polygon(pts, fill=(201, 59, 45))
# a few surface ripples
d = ImageDraw.Draw(clean)
for x0, x1 in ((90, 200), (330, 470), (230, 300)):
    d.line([(x0, wl(x0) + 1), (x1, wl(x1) + 1)], fill=(190, 178, 140), width=1)

left = clean.crop((0, 0, 800, H))
right_plain = clean.crop((800, 0, 1600, H))

# panel cut out with its own shape, scaled to fit the right page
bx = (666, 108, 1560, 762)
pm = Image.new('L', (W, H), 0); ImageDraw.Draw(pm).polygon(poly, fill=255)
panel = src.crop(bx); pmask = pm.crop(bx)
s = 700 / panel.width
size = (700, round(panel.height * s))
panel = panel.resize(size, Image.LANCZOS); pmask = pmask.resize(size, Image.LANCZOS)
right = right_plain.copy(); right.paste(panel, (57, 136), pmask)
print('window on right page (src px):',
      [round(57 + (x - bx[0]) * s) for x in (712, 1508)], [round(136 + (y - bx[1]) * s) for y in (210, 660)])

for name, im in (('bg_sol', left), ('bg_sag', right), ('bg_sag_bos', right_plain)):
    im.save(f'{out}/{name}.jpg', quality=88)
