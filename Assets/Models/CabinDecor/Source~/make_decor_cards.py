# Paints the flat decorations of the crew lockers into one atlas (../Textures/T_CabinDecor_Cards.png): an aged United
# States flag, five snapshot portraits (invented faces, drawn here), a postcard, a handwritten note, a sticker and a
# pennant. Rectangles are mirrored in build_cabin_decor.py (CARDS). Also paints the wall decorations
# (T_CabinDecor_Wall.png, WALL in the build) and the stained cloth tiles for blanket, duffel and linen.
# Deterministic. Needs Pillow.
# Run: python Assets/Models/CabinDecor/Source~/make_decor_cards.py
import math, pathlib, random
from PIL import Image, ImageDraw, ImageFilter, ImageFont

HERE = pathlib.Path(__file__).resolve().parent
OUT = HERE.parent / "Textures" / "T_CabinDecor_Cards.png"
FONT = HERE.parents[2] / "Fonts" / "CaveatBrush"
SIZE = 1024
S = 4                                    # supersampling
rng = random.Random(1984)


def font(px):
    files = sorted(FONT.glob("*.ttf")) or sorted((HERE.parents[2] / "Fonts").rglob("Caveat*.ttf"))
    return ImageFont.truetype(str(files[0]), px)


def star(d, cx, cy, r, fill):
    pts = []
    for i in range(10):
        a = -math.pi / 2 + i * math.pi / 5
        k = r if i % 2 == 0 else r * 0.42
        pts.append((cx + k * math.cos(a), cy + k * math.sin(a)))
    d.polygon(pts, fill=fill)


def age(img, grain=9, warm=(1.0, 0.97, 0.9), fade=14):
    """Faded print: lifted blacks, warm cast, grain and a soft vignette."""
    w, h = img.size
    px = img.load()
    for y in range(h):
        for x in range(w):
            r, g, b = px[x, y][:3]
            n = rng.randint(-grain, grain)
            vx, vy = (x / w - 0.5), (y / h - 0.5)
            v = 1.0 - 0.28 * (vx * vx + vy * vy) * 2
            px[x, y] = tuple(max(0, min(255, int((fade + c * (255 - fade) / 255) * k * v + n))) for c, k in zip((r, g, b), warm))
    return img


def flag(w, h):
    img = Image.new("RGB", (w * S, h * S), (216, 207, 182))
    d = ImageDraw.Draw(img)
    stripe = h * S / 13
    for i in range(0, 13, 2):
        d.rectangle([0, i * stripe, w * S, (i + 1) * stripe], fill=(138, 42, 38))
    cw, ch = w * S * 0.40, stripe * 7
    d.rectangle([0, 0, cw, ch], fill=(38, 45, 74))
    for row in range(9):
        count = 6 if row % 2 == 0 else 5
        for col in range(count):
            star(d, cw * ((col * 2 + 1 + row % 2) / 12), ch * ((row + 1) / 10), ch * 0.037, (214, 206, 186))
    d.rectangle([0, 0, w * S - 1, h * S - 1], outline=(120, 105, 80), width=3 * S)
    img = img.resize((w, h), Image.LANCZOS)
    stain = Image.new("L", (w, h), 0)                      # a few yellow-brown stains and creases
    sd = ImageDraw.Draw(stain)
    for _ in range(14):
        x, y, r = rng.randint(0, w), rng.randint(0, h), rng.randint(14, 60)
        sd.ellipse([x - r, y - r * 0.7, x + r, y + r * 0.7], fill=rng.randint(30, 80))
    for x in (w * 0.33, w * 0.66):
        sd.line([(x, 0), (x + 6, h)], fill=70, width=3)
    img = Image.composite(Image.new("RGB", (w, h), (104, 80, 48)), img, stain.filter(ImageFilter.GaussianBlur(9)))
    return age(img, grain=7, fade=20)


def portrait(w, h, look):
    """A head and shoulders snapshot of an invented woman: flat painted shapes, softened and faded like old film."""
    W, H = w * S, h * S
    bg_top, bg_low, hair, skin, top, style = look
    img = Image.new("RGB", (W, H))
    d = ImageDraw.Draw(img)
    for y in range(H):
        t = y / H
        d.line([(0, y), (W, y)], fill=tuple(int(a + (b - a) * t) for a, b in zip(bg_top, bg_low)))
    cx, cy = W * 0.5, H * 0.43
    rx, ry = W * 0.185, H * 0.205
    shade = tuple(int(c * 0.82) for c in skin)
    hair_dark = tuple(int(c * 0.72) for c in hair)

    def oval(x, y, a, b, fill):
        d.ellipse([x - a, y - b, x + a, y + b], fill=fill)

    # hair behind the head
    if style == "long":
        oval(cx, cy + ry * 0.05, rx * 1.55, ry * 1.35, hair_dark)
        d.polygon([(cx - rx * 1.5, cy), (cx + rx * 1.5, cy), (cx + rx * 1.75, H * 0.88), (cx - rx * 1.75, H * 0.88)], fill=hair_dark)
    elif style == "bob":
        oval(cx, cy + ry * 0.05, rx * 1.45, ry * 1.28, hair_dark)
        d.rectangle([cx - rx * 1.45, cy, cx + rx * 1.45, cy + ry * 0.85], fill=hair_dark)
    elif style == "curls":
        for i in range(22):
            a = i * math.tau / 22
            oval(cx + rx * 1.28 * math.cos(a), cy + ry * 0.98 * math.sin(a), rx * 0.42, rx * 0.42, hair_dark if i % 2 else hair)
        oval(cx, cy, rx * 1.35, ry * 1.1, hair_dark)
    elif style == "updo":
        oval(cx + rx * 0.2, cy - ry * 1.15, rx * 0.8, ry * 0.5, hair_dark)
        oval(cx, cy - ry * 0.1, rx * 1.22, ry * 1.15, hair_dark)
    else:  # ponytail
        oval(cx + rx * 1.3, cy + ry * 0.35, rx * 0.5, ry * 0.95, hair_dark)
        oval(cx, cy - ry * 0.1, rx * 1.22, ry * 1.15, hair_dark)
    # shoulders, neck, face
    d.polygon([(cx - rx * 2.5, H), (cx - rx * 2.2, H * 0.82), (cx - rx * 0.9, H * 0.72), (cx + rx * 0.9, H * 0.72),
               (cx + rx * 2.2, H * 0.82), (cx + rx * 2.5, H)], fill=top)
    d.rectangle([cx - rx * 0.42, cy + ry * 0.6, cx + rx * 0.42, H * 0.75], fill=shade)
    d.polygon([(cx - rx * 0.75, H * 0.725), (cx + rx * 0.75, H * 0.725), (cx, H * 0.84)], fill=skin)
    oval(cx, cy, rx, ry, skin)
    for side in (-1, 1):
        ex = cx + side * rx * 0.43
        oval(ex, cy - ry * 0.02, rx * 0.17, ry * 0.075, (236, 226, 214))
        oval(ex, cy - ry * 0.02, rx * 0.085, ry * 0.073, (58, 42, 34))
        d.arc([ex - rx * 0.24, cy - ry * 0.16, ex + rx * 0.24, cy + ry * 0.12], 200, 340, fill=(50, 34, 28), width=int(2.2 * S))
        d.arc([ex - rx * 0.27, cy - ry * 0.34, ex + rx * 0.27, cy - ry * 0.02], 215, 325, fill=hair_dark, width=int(2.0 * S))
        blush = Image.new("L", (W, H), 0)
        ImageDraw.Draw(blush).ellipse([ex - rx * 0.25, cy + ry * 0.16, ex + rx * 0.25, cy + ry * 0.42], fill=90)
        img.paste((204, 106, 92), (0, 0), blush.filter(ImageFilter.GaussianBlur(5 * S)))
        d = ImageDraw.Draw(img)
    d.arc([cx - rx * 0.16, cy + ry * 0.06, cx + rx * 0.16, cy + ry * 0.34], 20, 160, fill=shade, width=int(2 * S))
    d.chord([cx - rx * 0.36, cy + ry * 0.30, cx + rx * 0.36, cy + ry * 0.66], 12, 168, fill=(162, 52, 50))
    d.line([(cx - rx * 0.33, cy + ry * 0.51), (cx + rx * 0.33, cy + ry * 0.51)], fill=(236, 220, 208), width=int(2 * S))
    # fringe over the forehead
    if style in ("long", "bob"):
        d.chord([cx - rx * 1.12, cy - ry * 1.2, cx + rx * 1.12, cy - ry * 0.12], 180, 360, fill=hair)
        d.polygon([(cx - rx * 1.1, cy - ry * 0.7), (cx + rx * 0.45, cy - ry * 0.95), (cx - rx * 0.9, cy - ry * 0.1)], fill=hair)
    elif style == "curls":
        for i in range(7):
            oval(cx - rx * 0.9 + i * rx * 0.3, cy - ry * 0.88 + (i % 2) * ry * 0.1, rx * 0.27, rx * 0.27, hair)
    else:
        d.chord([cx - rx * 1.08, cy - ry * 1.22, cx + rx * 1.08, cy - ry * 0.3], 180, 360, fill=hair)
        d.polygon([(cx - rx * 1.05, cy - ry * 0.75), (cx - rx * 0.2, cy - ry * 0.92), (cx - rx * 0.98, cy - ry * 0.22)], fill=hair)
    img = img.filter(ImageFilter.GaussianBlur(1.1 * S)).resize((w, h), Image.LANCZOS)
    return age(img, grain=11, warm=(1.03, 0.95, 0.82), fade=30)


def snapshot(w, h, look, caption):
    img = age(Image.new("RGB", (w, h), (232, 224, 204)), grain=5, fade=10)
    photo = portrait(w - 20, h - 58, look)
    img.paste(photo, (10, 10))
    d = ImageDraw.Draw(img)
    f = font(30)
    d.text((w / 2, h - 25), caption, font=f, fill=(44, 40, 52), anchor="mm")
    return img


def postcard(w, h):
    img = Image.new("RGB", (w, h), (232, 224, 204))
    d = ImageDraw.Draw(img)
    for y in range(8, h - 8):
        t = (y - 8) / (h - 16)
        sky = (int(232 - 40 * t), int(150 + 40 * t), int(118 + 70 * t))
        d.line([(8, y), (w - 9, y)], fill=sky if t < 0.55 else (int(52 + 30 * t), int(104 + 20 * t), 120))
    d.ellipse([w * 0.62, h * 0.30, w * 0.78, h * 0.54], fill=(244, 206, 128))
    d.rectangle([8, h * 0.56, w - 9, h * 0.62], fill=(60, 108, 124))
    d.polygon([(8, h - 9), (8, h * 0.72), (w * 0.55, h - 9)], fill=(206, 178, 126))
    d.line([(w * 0.2, h * 0.80), (w * 0.24, h * 0.34)], fill=(70, 48, 30), width=7)
    for dx, dy in ((-44, 6), (-30, -24), (6, -34), (36, -16), (44, 12)):
        d.line([(w * 0.24, h * 0.34), (w * 0.24 + dx, h * 0.34 + dy)], fill=(42, 82, 48), width=9)
    d.text((w * 0.66, h * 0.16), "San Diego", font=font(38), fill=(250, 240, 214), anchor="mm")
    return age(img, grain=8)


def note(w, h):
    img = Image.new("RGB", (w, h), (226, 214, 176))
    d = ImageDraw.Draw(img)
    for y in range(40, h - 10, 34):
        d.line([(10, y), (w - 10, y)], fill=(150, 160, 170), width=1)
    for i, line in enumerate(("Come home safe.", "I am counting days.", "All my love, June")):
        d.text((22, 38 + i * 48), line, font=font(36), fill=(38, 44, 88), anchor="lm")
    d.polygon([(w - 60, h - 46), (w - 46, h - 60), (w - 34, h - 48), (w - 22, h - 60), (w - 10, h - 46), (w - 34, h - 16)],
              fill=(160, 44, 44))
    return age(img, grain=6)


def sticker(w, h):
    img = Image.new("RGB", (w * S, h * S), (36, 44, 68))
    d = ImageDraw.Draw(img)
    c = w * S / 2
    d.ellipse([6 * S, 6 * S, w * S - 6 * S, h * S - 6 * S], outline=(214, 182, 104), width=7 * S)
    star(d, c, c - 6 * S, w * S * 0.26, (214, 204, 180))
    d.text((c, h * S - 36 * S), "U.S. NAVY", font=font(30 * S), fill=(214, 182, 104), anchor="mm")
    return age(img.resize((w, h), Image.LANCZOS), grain=7)


def pennant(w, h):
    img = Image.new("RGB", (w, h), (128, 38, 36))
    d = ImageDraw.Draw(img)
    d.rectangle([0, 0, 16, h], fill=(214, 182, 104))
    d.text((w * 0.40, h * 0.5), "TIGERS", font=font(52), fill=(232, 222, 196), anchor="mm")
    return age(img, grain=7)


LOOKS = [
    ((196, 168, 132), (112, 92, 76), (150, 92, 44), (226, 178, 144), (84, 108, 132), "long"),
    ((150, 168, 160), (84, 96, 90), (52, 36, 30), (214, 162, 128), (168, 62, 58), "bob"),
    ((208, 190, 150), (140, 112, 80), (196, 152, 80), (232, 188, 156), (222, 212, 188), "curls"),
    ((128, 140, 158), (70, 74, 88), (40, 28, 24), (160, 112, 84), (208, 170, 92), "updo"),
    ((190, 150, 128), (120, 84, 72), (112, 56, 32), (230, 184, 150), (74, 104, 84), "tail"),
]
CAPTIONS = ["Mary", "love, Sue", "Betty '83", "for Joe x", "Linda"]

def blots(size, seed, cells, low, high):
    """A soft mask of blotches that repeats seamlessly: random values on a cells x cells grid, stretched."""
    r = random.Random(seed)
    small = Image.new("L", (cells, cells))
    small.putdata([r.randint(0, 255) for _ in range(cells * cells)])
    tiled = Image.new("L", (cells * 3, cells * 3))
    for x in range(3):
        for y in range(3):
            tiled.paste(small, (x * cells, y * cells))
    w, h = size
    big = tiled.resize((w * 3, h * 3), Image.BICUBIC).crop((w, h, w * 2, h * 2))
    return big.point(lambda v: max(0, min(255, int((v - low) * 255 / (high - low)))))


def stain(img, mask, colour, strength):
    return Image.composite(Image.new("RGB", img.size, colour), img, mask.point(lambda v: int(v * strength)))


def worn(img, seed, edge=0.55, spots=0.5):
    """Handled paper or enamel: grubby edges, brown spots, a crease or two."""
    r = random.Random(seed)
    w, h = img.size
    rim = Image.new("L", (w, h), 255)
    ImageDraw.Draw(rim).rectangle([7, 7, w - 8, h - 8], fill=0)
    rim = rim.filter(ImageFilter.GaussianBlur(6))
    img = stain(img, Image.composite(rim, Image.new("L", (w, h), 0), blots((w, h), seed, 14, 40, 190)), (96, 62, 34), edge)
    dots = Image.new("L", (w, h), 0)
    d = ImageDraw.Draw(dots)
    for _ in range(max(6, w * h // 2600)):
        x, y, s = r.randint(0, w), r.randint(0, h), r.choice((1, 1, 1, 2, 2, 3, 5))
        d.ellipse([x - s, y - s, x + s, y + s], fill=r.randint(60, 220))
    img = stain(img, dots.filter(ImageFilter.GaussianBlur(0.7)), (112, 68, 30), spots)
    img = stain(img, blots((w, h), seed + 1, 5, 120, 240), (140, 104, 62), 0.30)
    crease = Image.new("L", (w, h), 0)
    c = ImageDraw.Draw(crease)
    y = r.randint(h // 4, h * 3 // 4)
    c.line([(0, y), (w, y + r.randint(-14, 14))], fill=110, width=1)
    return stain(img, crease.filter(ImageFilter.GaussianBlur(0.8)), (238, 228, 206), 0.7)


atlas = Image.new("RGB", (SIZE, SIZE), (90, 80, 64))
atlas.paste(worn(flag(760, 400), 1, edge=0.8, spots=0.55), (0, 0))
for i, (look, caption) in enumerate(zip(LOOKS, CAPTIONS)):
    atlas.paste(worn(snapshot(200, 244, look, caption), 10 + i), (i * 204, 420))
atlas.paste(worn(postcard(300, 200), 21), (0, 680))
atlas.paste(worn(note(300, 200), 22), (320, 680))
atlas.paste(worn(sticker(200, 200), 23, edge=0.7, spots=0.7), (790, 0))
atlas.paste(worn(pennant(224, 110), 24, edge=0.75), (790, 220))
OUT.parent.mkdir(exist_ok=True)
atlas.save(OUT)
print("WROTE", OUT)


# ------------------------------------------------------------------------------------------------- wall decorations
def words(d, xy, text, px, fill, widest=None):
    f = font(px)
    while widest and f.getlength(text) > widest and px > 10:
        px -= 2
        f = font(px)
    d.text(xy, text, font=f, fill=fill, anchor="mm", stroke_width=1 if px > 40 else 0, stroke_fill=fill)


CREAM, NAVY, RED, INK = (226, 214, 180), (36, 46, 76), (140, 42, 36), (40, 34, 30)


def poster(w, h):
    img = Image.new("RGB", (w, h), CREAM)
    d = ImageDraw.Draw(img)
    d.rectangle([12, 12, w - 13, h - 13], fill=NAVY)
    for i in range(9):
        d.rectangle([12, h * 0.60 + i * 17, w - 13, h * 0.60 + i * 17 + 8], fill=RED if i % 2 == 0 else CREAM)
    d.rectangle([12, h * 0.60 + 150, w - 13, h - 13], fill=NAVY)
    cx, cy = w / 2, h * 0.466
    d.ellipse([cx - 84, cy - 84, cx + 84, cy + 84], outline=CREAM, width=7)
    star(d, cx, cy, 72, CREAM)
    # a submarine's silhouette running across the stripes
    d.rounded_rectangle([46, h * 0.665, w - 46, h * 0.665 + 44], 22, fill=INK)
    d.polygon([(w * 0.42, h * 0.668), (w * 0.45, h * 0.615), (w * 0.57, h * 0.615), (w * 0.58, h * 0.668)], fill=INK)
    d.line([(w * 0.50, h * 0.617), (w * 0.50, h * 0.575)], fill=INK, width=5)
    words(d, (cx, 56), "THE SILENT", 58, CREAM, w - 50)
    words(d, (cx, 112), "SERVICE", 66, CREAM, w - 50)
    words(d, (cx, h - 44), "QUIET BOATS COME HOME", 34, CREAM, w - 44)
    return worn(img, 31, edge=0.8, spots=0.6)


def sea_map(w, h):
    img = Image.new("RGB", (w, h), (214, 200, 160))
    d = ImageDraw.Draw(img)
    for x in range(30, w, 70):
        d.line([(x, 0), (x, h)], fill=(168, 164, 140), width=1)
    for y in range(40, h, 62):
        d.line([(0, y), (w, y)], fill=(168, 164, 140), width=1)
    # a hand-drawn outline of the lower forty-eight states
    usa = [(40, 118), (62, 96), (150, 108), (262, 112), (322, 126), (350, 148), (382, 132), (398, 152), (432, 142),
           (470, 112), (522, 92), (538, 112), (508, 148), (512, 172), (488, 192), (496, 214), (462, 250), (446, 274),
           (466, 322), (448, 330), (424, 292), (390, 286), (352, 292), (316, 298), (296, 332), (268, 308), (236, 280),
           (190, 280), (148, 262), (96, 256), (70, 232), (48, 196), (36, 150)]
    d.polygon(usa, fill=(166, 150, 100), outline=INK)
    d.line(usa + usa[:1], fill=INK, width=3)
    for seg in (((118, 108), (126, 256)), ((205, 112), (198, 280)), ((290, 118), (292, 296)), ((372, 140), (366, 290)),
                ((60, 180), (292, 188)), ((205, 232), (470, 226))):
        d.line(seg, fill=(112, 96, 66), width=1)
    d.rectangle([0, 0, w, 62], fill=(196, 178, 134))
    words(d, (w / 2, 32), "THE UNITED STATES", 46, INK, w - 40)
    d.line([(72, 232), (24, 300), (30, 346)], fill=RED, width=3)
    d.rectangle([18, 322, 118, 368], fill=(238, 230, 206), outline=INK, width=2)
    words(d, (68, 344), "SUE", 40, RED)
    d.ellipse([w - 98, h - 98, w - 26, h - 26], outline=INK, width=2)
    star(d, w - 62, h - 62, 34, INK)
    words(d, (w - 62, h - 108), "N", 26, INK)
    for x in (w * 0.34, w * 0.67):
        d.line([(x, 0), (x - 4, h)], fill=(240, 232, 208), width=2)
        d.line([(x + 3, 0), (x - 1, h)], fill=(150, 126, 90), width=1)
    return worn(img, 32, edge=0.9, spots=0.55)


def calendar(w, h):
    img = Image.new("RGB", (w, h), (232, 222, 192))
    d = ImageDraw.Draw(img)
    d.rectangle([0, 0, w, 82], fill=RED)
    words(d, (w / 2, 46), "MAY 1985", 52, CREAM, w - 24)
    left, top, cw, ch = 10, 100, (w - 20) / 7, 44
    for i, day in enumerate("SMTWTFS"):
        words(d, (left + cw * (i + 0.5), top + 12), day, 28, RED if i == 0 else INK)
    for n in range(1, 32):                                   # 1 May 1985 was a Wednesday
        col, row = (n + 2) % 7, (n + 2) // 7
        x, y = left + cw * (col + 0.5), top + 50 + ch * row
        words(d, (x, y), str(n), 28, RED if col == 0 else INK)
        if n == 12:
            d.ellipse([x - 21, y - 19, x + 21, y + 19], outline=RED, width=4)
    return worn(img, 33)


def enamel(w, h, lines, ground, ink, seed):
    img = Image.new("RGB", (w, h), ground)
    d = ImageDraw.Draw(img)
    d.rounded_rectangle([9, 9, w - 10, h - 10], 16, outline=ink, width=6)
    for i, (text, px) in enumerate(lines):
        words(d, (w / 2, h * (i + 1) / (len(lines) + 1) + (i - (len(lines) - 1) / 2) * 6), text, px, ink, w - 48)
    img = worn(img, seed, edge=0.55, spots=0.45)
    r = random.Random(seed + 7)                              # chips down to the rusty iron
    chips = Image.new("L", (w, h), 0)
    c = ImageDraw.Draw(chips)
    for x, y in [(22, 22), (w - 22, 22), (22, h - 22), (w - 22, h - 22)] + \
            [(r.choice((r.randint(0, 14), r.randint(w - 14, w))), r.randint(0, h)) for _ in range(5)] + \
            [(r.randint(0, w), r.choice((r.randint(0, 12), r.randint(h - 12, h)))) for _ in range(5)]:
        for _ in range(14):
            s = r.randint(2, 7)
            ox, oy = x + r.randint(-9, 9), y + r.randint(-9, 9)
            c.ellipse([ox - s, oy - s, ox + s, oy + s], fill=235)
    img = stain(img, chips.filter(ImageFilter.GaussianBlur(3.5)), (150, 82, 34), 0.75)
    return stain(img, chips.filter(ImageFilter.GaussianBlur(0.6)).point(lambda v: 255 if v > 200 else 0), (82, 44, 24), 0.9)


def chalkboard(w, h):
    img = Image.new("RGB", (w, h), (38, 52, 46))
    img = stain(img, blots((w, h), 41, 7, 90, 220), (150, 158, 148), 0.28)
    d = ImageDraw.Draw(img)
    chalk = (222, 222, 208)
    words(d, (w / 2, 48), "GALLEY DUTY", 56, chalk, w - 30)
    d.line([(60, 84), (w - 60, 80)], fill=chalk, width=3)
    for i, name in enumerate(("COLE", "JOE", "COLE?!")):
        words(d, (w * 0.5, 128 + i * 62), name, 52, (226, 196, 120) if i == 2 else chalk)
    d.line([(w * 0.5 - 52, 194), (w * 0.5 + 52, 184)], fill=chalk, width=3)
    return img


def paper(w, h, lines, ground, seed, ink=INK):
    img = Image.new("RGB", (w, h), ground)
    d = ImageDraw.Draw(img)
    for i, (text, px) in enumerate(lines):
        words(d, (w / 2, h * (i + 1) / (len(lines) + 1) + (i - (len(lines) - 1) / 2) * 4), text, px, ink, w - 20)
    return worn(img, seed, edge=0.75)


wall = Image.new("RGB", (2048, 512), (96, 84, 66))
for image, at in ((poster(360, 500), (0, 0)), (sea_map(580, 380), (370, 0)), (calendar(260, 360), (960, 0)),
                  (enamel(440, 180, (("QUIET!", 70), ("MEN SLEEPING", 48)), (222, 210, 176), RED, 34), (1230, 0)),
                  (chalkboard(460, 300), (1230, 190)),
                  (enamel(300, 220, (("NO SMOKING", 52), ("OXYGEN", 62)), (208, 172, 66), INK, 35), (1700, 0)),
                  (paper(280, 180, (("JOE QUITS", 54), ("(AGAIN)", 46)), (158, 122, 80), 36), (1700, 230)),
                  (paper(220, 110, (("CALL MOM", 42), ("SUNDAY", 36)), (232, 224, 196), 37, NAVY), (370, 390)),
                  (paper(170, 120, (("IOU $5", 46), ("JOE", 36)), (214, 200, 160), 38), (600, 390))):
    wall.paste(image, at)
wall.save(OUT.parent / "T_CabinDecor_Wall.png")

canvas = Image.open(HERE.parents[1] / "Gemi" / "Textures" / "UP_canvas.png").convert("RGB")


def cloth(name, tint, seed, grime, faded, dirt=1.0):
    w, h = canvas.size
    img = Image.merge("RGB", [band.point(lambda v, k=k: min(255, int(v * k))) for band, k in zip(canvas.split(), tint)])
    img = stain(img, blots((w, h), seed, 5, 135, 235), grime, 0.55 * dirt)
    img = stain(img, blots((w, h), seed + 1, 17, 160, 245), grime, 0.45 * dirt)
    img = stain(img, blots((w, h), seed + 2, 4, 130, 240), faded, 0.30)
    img = stain(img, blots((w, h), seed + 3, 90, 185, 255), grime, 0.35 * dirt)
    img.save(OUT.parent / f"T_CabinDecor_{name}.png")


cloth("Blanket", (0.50, 0.66, 0.40), 51, (42, 34, 18), (128, 128, 86))
cloth("Duffel", (0.66, 0.78, 0.52), 61, (58, 42, 22), (170, 160, 112))
cloth("Linen", (2.35, 2.45, 2.25), 71, (122, 94, 52), (196, 186, 152), dirt=0.55)
print("WROTE wall atlas and cloth tiles")
