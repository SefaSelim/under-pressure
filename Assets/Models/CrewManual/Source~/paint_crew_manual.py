# Crew handbook textures (MAIN_GDD: Mürettebat el kitabı). The user's reference cover (ref_cover.webp) supplies the
# canvas, the flag, the submarine and the waves; our cabin design supplies the title, the stamp, the banner text,
# the palette grade, the spine, the back and the page edges.
# Run: python Assets/Models/CrewManual/Source~/paint_crew_manual.py
# Writes ../Textures/T_CrewManual_Cover.png (front, 1024²) and T_CrewManual_Binding.png (atlas, 1024²):
#   back cover  (0, 0, 768, 768)     spine (800, 0, 128, 1024), text runs top→bottom
#   page edges  (0, 784, 768, 240)   lines run along x
import pathlib, random
from PIL import Image, ImageDraw, ImageFilter, ImageFont, ImageEnhance

HERE = pathlib.Path(__file__).resolve().parent
OUT = HERE.parent / "Textures"
FONTS = HERE.parent.parent.parent / "Fonts"
BLACK = str(FONTS / "Barlow_Semi_Condensed" / "BarlowSemiCondensed-Black.ttf")
XBOLD = str(FONTS / "Barlow_Semi_Condensed" / "BarlowSemiCondensed-ExtraBold.ttf")
STENCIL = str(FONTS / "Black_Ops_One" / "BlackOpsOne-Regular.ttf")
CANVAS, CANVAS_DARK, INK, RED, CREAM, PAPER = (109, 104, 76), (74, 73, 53), (38, 39, 37), (173, 56, 44), (188, 179, 143), (213, 204, 170)
rnd = random.Random(417)


def canvas(w, h, base=CANVAS):
    """Olive linen: noise plus a faint crosshatch."""
    im = Image.new("RGB", (w, h), base)
    px = im.load()
    for y in range(h):
        for x in range(w):
            n = rnd.randint(-7, 7) + (4 if x % 4 == 0 else 0) - (4 if y % 4 == 0 else 0)
            px[x, y] = tuple(max(0, min(255, c + n)) for c in base)
    return im.filter(ImageFilter.GaussianBlur(0.6))


def fit_font(path, text, width, size):
    while size > 8:
        f = ImageFont.truetype(path, size)
        if f.getlength(text) <= width:
            return f
        size -= 2
    return ImageFont.truetype(path, size)


def worn_text(img, xy, text, font, fill, wear=0.08, anchor="mm"):
    """Text with speckles of the surface showing through (worn ink)."""
    mask = Image.new("L", img.size, 0)
    ImageDraw.Draw(mask).text(xy, text, font=font, fill=255, anchor=anchor)
    mp = mask.load()
    for _ in range(int(img.size[0] * img.size[1] * wear * 0.02)):
        x, y = rnd.randrange(img.size[0]), rnd.randrange(img.size[1])
        r = rnd.randint(1, 3)
        for dy in range(-r, r + 1):
            for dx in range(-r, r + 1):
                if 0 <= x + dx < img.size[0] and 0 <= y + dy < img.size[1]:
                    mp[x + dx, y + dy] = mp[x + dx, y + dy] // 3
    img.paste(Image.new("RGB", img.size, fill), (0, 0), mask.filter(ImageFilter.GaussianBlur(0.5)))


def stitch(img, inset, color=CREAM, dash=10, gap=6, width=3):
    d = ImageDraw.Draw(img)
    w, h = img.size
    for a, b, horiz, fixed in ((inset, w - inset, True, inset), (inset, w - inset, True, h - inset),
                               (inset, h - inset, False, inset), (inset, h - inset, False, w - inset)):
        p = a
        while p < b:
            q = min(p + dash, b)
            d.line([(p, fixed), (q, fixed)] if horiz else [(fixed, p), (fixed, q)], fill=color, width=width)
            p += dash + gap


def soft_patch(img, box, patch_src, feather=14):
    """Cover a region with fresh canvas, feathered into what is around it."""
    x0, y0, x1, y1 = box
    mask = Image.new("L", img.size, 0)
    ImageDraw.Draw(mask).rectangle(box, fill=255)
    mask = mask.filter(ImageFilter.GaussianBlur(feather))
    img.paste(patch_src, (0, 0), mask)


def brush_banner(img, box, color):
    x0, y0, x1, y1 = box
    d = ImageDraw.Draw(img)
    for i in range(140):  # dry-brush strokes with ragged ends
        y = rnd.uniform(y0, y1)
        a = x0 + rnd.uniform(-10, 40) * (1 if rnd.random() < 0.7 else 2)
        b = x1 - rnd.uniform(-10, 40) * (1 if rnd.random() < 0.7 else 2)
        c = tuple(max(0, min(255, v + rnd.randint(-14, 10))) for v in color)
        d.line([(a, y), (b, y + rnd.uniform(-2, 2))], fill=c, width=rnd.randint(2, 5))


def cover():
    ref = Image.open(HERE / "ref_cover.webp").convert("RGB").resize((1024, 1024))
    # Grade the reference toward the cabin palette: a little less saturation, warmer, slightly darker.
    ref = ImageEnhance.Color(ref).enhance(0.78)
    warm = Image.new("RGB", ref.size, (120, 108, 70))
    ref = Image.blend(ref, warm, 0.08)
    fresh = canvas(1024, 1024)
    soft_patch(ref, (78, 36, 946, 236), fresh, 10)    # old title off
    soft_patch(ref, (150, 868, 874, 968), fresh, 10)    # old banner off
    worn_text(ref, (512, 112), "CREW HANDBOOK", fit_font(BLACK, "CREW HANDBOOK", 720, 150), INK, 0.10)
    worn_text(ref, (512, 196), "SUBMARINE OPERATIONS MANUAL", fit_font(XBOLD, "SUBMARINE OPERATIONS MANUAL", 690, 64), INK, 0.06)
    banner = (190, 880, 834, 952)
    brush_banner(ref, banner, RED)
    worn_text(ref, (512, 917), "RESTRICTED · CREW USE ONLY", fit_font(STENCIL, "RESTRICTED · CREW USE ONLY", 560, 44), PAPER, 0.04)
    worn_text(ref, (512, 236), "HULL 0417  ·  ED. 1962", ImageFont.truetype(XBOLD, 26), RED, 0.03)
    return ref


def binding():
    im = canvas(1024, 1024)
    back = canvas(768, 768)
    stitch(back, 22)
    d = ImageDraw.Draw(back)
    label = Image.new("RGB", (360, 190), CREAM)          # faded property label with ruled lines
    ld = ImageDraw.Draw(label)
    ld.text((180, 34), "PROPERTY OF THE BOAT", font=ImageFont.truetype(XBOLD, 30), fill=INK, anchor="mm")
    for i in range(4):
        ld.line([(26, 76 + i * 30), (334, 76 + i * 30)], fill=(120, 112, 90), width=2)
    back.paste(Image.blend(back.crop((204, 470, 564, 660)), label, 0.55), (204, 470))
    im.paste(back, (0, 0))
    spine = canvas(128, 1024, (90, 89, 64))
    sd = ImageDraw.Draw(spine)
    for x in (8, 119):
        for y in range(0, 1024, 16):
            sd.line([(x, y), (x, y + 10)], fill=CREAM, width=3)
    sd.rectangle([14, 900, 113, 930], fill=RED)
    txt = Image.new("RGB", (900, 128), (90, 89, 64))
    txt.paste(spine.rotate(90, expand=True).crop((0, 0, 900, 128)))
    worn_text(txt, (430, 64), "CREW HANDBOOK  ·  SUBMARINE OPERATIONS", fit_font(BLACK, "CREW HANDBOOK  ·  SUBMARINE OPERATIONS", 760, 60), INK, 0.06)
    spine.paste(txt.rotate(-90, expand=True).crop((0, 0, 128, 880)).crop((14, 0, 114, 880)), (14, 0))
    im.paste(spine, (800, 0))
    pages = Image.new("RGB", (768, 240), PAPER)
    pd = ImageDraw.Draw(pages)
    y = 0
    while y < 240:
        pd.line([(0, y), (768, y)], fill=(184, 174, 138), width=1)
        y += rnd.choice((3, 3, 4))
    for i in range(8):
        pd.rectangle([0, i, 767, i], outline=(168, 158, 124))
        pd.rectangle([0, 239 - i, 767, 239 - i], outline=(168, 158, 124))
    im.paste(pages, (0, 784))
    return im


OUT.mkdir(exist_ok=True)
cover().save(OUT / "T_CrewManual_Cover.png")
binding().save(OUT / "T_CrewManual_Binding.png")
print("written", OUT)
