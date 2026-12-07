"""itch.io page images for PROJECT SILENT, built only from the game's own main-menu assets:
the menu key art (Assets/Art/MainMenu/T_MenuKeyArt.png), the menu fonts and the menu colours (MenuColors).

banner.png      1920x640, shown at 960x320 at the top of the page column (replaces the page title)
background.jpg  2560x1440, theme settings: Repeat None, Align Center, Fixed on, BG #040D10 (see AYARLAR.md)
cover.png       1260x1000 (itch cover ratio 315:250), Edit game > cover image

Run:  python production/itch-page/make_itch_images.py
"""
from pathlib import Path
from PIL import Image, ImageChops, ImageDraw, ImageEnhance, ImageFilter, ImageFont

ROOT = Path(__file__).resolve().parents[2]
OUT = Path(__file__).resolve().parent
ART = Image.open(ROOT / "Assets/Art/MainMenu/T_MenuKeyArt.png").convert("RGB")   # 2560x1440
TITLE_FONT = ROOT / "Assets/Fonts/Black_Ops_One/BlackOpsOne-Regular.ttf"
MONO_FONT = ROOT / "Assets/Fonts/PTMono/PTM55FT.ttf"

BG = (0x04, 0x0D, 0x10)      # page colour: the background image fades into it
BG2 = (0x06, 0x16, 0x1A)     # column colour (MenuColors.Ink): the banner's bottom edge fades into it
BONE = (0xE6, 0xDC, 0xC3)
BONE_DIM = (0xA9, 0xB5, 0xAE)
RED = (0xE0, 0x41, 0x2F)

# warm lights of the painting, in key-art pixels (see Assets/Art/MainMenu/Source~/make_keyart.py)
LIGHTS = [(1784, 465, 70), (1834, 462, 80), (1896, 462, 80), (1946, 472, 70), (1466, 752, 110)]


def ramp(size, stops, horizontal):
    """Greyscale mask; stops = [(position 0..1, value 0..255), ...] along x (horizontal) or y."""
    n = size[0] if horizontal else size[1]
    vals = []
    for i in range(n):
        t = i / (n - 1)
        v = stops[0][1] if t < stops[0][0] else stops[-1][1]
        for (p0, v0), (p1, v1) in zip(stops, stops[1:]):
            if p0 <= t <= p1:
                k = (t - p0) / max(p1 - p0, 1e-6)
                k = k * k * (3 - 2 * k)
                v = v0 + (v1 - v0) * k
                break
        vals.append(round(v))
    line = Image.new("L", (n, 1) if horizontal else (1, n))
    line.putdata(vals)
    return line.resize(size)


def shade(img, colour, mask):
    return Image.composite(Image.new("RGB", img.size, colour), img, mask)


def glow(img, strength):
    """Warm light bloom around the sail windows and the lamp, as the menu draws it."""
    layer = Image.new("RGB", img.size, (0, 0, 0))
    d = ImageDraw.Draw(layer)
    for x, y, r in LIGHTS:
        c = tuple(round(v * strength) for v in (255, 170, 85))
        d.ellipse([x - r * 0.45, y - r * 0.45, x + r * 0.45, y + r * 0.45], fill=c)
    return ImageChops.screen(img, layer.filter(ImageFilter.GaussianBlur(42)))


def spaced(draw, xy, text, font, fill, tracking):
    x, y = xy
    for ch in text:
        draw.text((x, y), ch, font=font, fill=fill)
        x += font.getlength(ch) + tracking
    return x - tracking - xy[0]


def spaced_width(text, font, tracking):
    return sum(font.getlength(c) for c in text) + tracking * (len(text) - 1)


def banner():
    W, H = 1920, 640
    art = glow(ART, 0.40).crop((0, 40, 2560, 40 + 853)).resize((W, H), Image.LANCZOS)
    art = ImageEnhance.Brightness(art).enhance(1.10)
    art = shade(art, BG, ramp((W, H), [(0, 205), (0.28, 150), (0.52, 0)], True))
    art = shade(art, BG2, ramp((W, H), [(0.80, 0), (1.0, 255)], False))

    title = ImageFont.truetype(str(TITLE_FONT), 168)
    mono = ImageFont.truetype(str(MONO_FONT), 38)
    small = ImageFont.truetype(str(MONO_FONT), 34)
    x = 96

    # soft shadow under the title block
    sh = Image.new("L", (W, H), 0)
    ds = ImageDraw.Draw(sh)
    spaced(ds, (x + 4, 92), "PROJECT", title, 200, 6)
    spaced(ds, (x + 4, 258), "SILENT", title, 200, 6)
    art = shade(art, (0, 0, 0), sh.filter(ImageFilter.GaussianBlur(10)))

    d = ImageDraw.Draw(art)
    d.rectangle([x + 6, 66, x + 118, 72], fill=RED)
    spaced(d, (x, 86), "PROJECT", title, BONE, 6)
    spaced(d, (x, 252), "SILENT", title, BONE, 6)
    spaced(d, (x + 8, 456), "ПРОЕКТ «ТИШИНА»", mono, BONE_DIM, 13)

    text = "СОВЕРШЕННО СЕКРЕТНО"
    tw = spaced_width(text, small, 6)
    sw, sh_ = round(tw) + 48, 66
    stamp = Image.new("RGBA", (sw, sh_), (0, 0, 0, 0))
    dd = ImageDraw.Draw(stamp)
    dd.rectangle([0, 0, sw - 1, sh_ - 1], outline=RED + (235,), width=4)
    spaced(dd, (24, 13), text, small, RED + (245,), 6)
    stamp = stamp.rotate(-3, resample=Image.BICUBIC, expand=True)
    art.paste(stamp, (x + 8, 506), stamp)
    return art


def background():
    W, H = 2560, 1440
    # canyon only: the banner already shows the submarine, a second one beside it reads as a duplicate
    canvas = Image.new("RGB", (W, H), BG)
    # open water in the middle, taken from the painting's empty left half
    water = ART.crop((0, 0, 900, 900)).resize((1500, 1440), Image.LANCZOS)
    canvas.paste(water, (530, 0), ImageChops.multiply(
        ramp(water.size, [(0.0, 0), (0.3, 255), (0.7, 255), (1.0, 0)], True),
        ramp(water.size, [(0.55, 255), (0.95, 0)], False)))

    def wall(piece, size, pos, across, light=1.0):
        """A piece of the painting's canyon wall, feathered towards the page centre and downwards."""
        piece = ImageEnhance.Brightness(piece.resize(size, Image.LANCZOS)).enhance(light)
        canvas.paste(piece, pos, ImageChops.multiply(ramp(size, across, True),
                                                     ramp(size, [(0.50, 255), (1.0, 0)], False)))

    # two different parts of the painting, both clear of the submarine, so the sides do not mirror each other
    wall(ART.crop((1960, 0, 2560, 640)).transpose(Image.FLIP_LEFT_RIGHT), (900, 960), (0, 0), [(0.45, 255), (1.0, 0)])
    wall(ART.crop((880, 0, 1480, 640)), (1000, 1067), (1560, 0), [(0.0, 0), (0.55, 255)], light=1.2)

    canvas = ImageEnhance.Brightness(canvas).enhance(1.05)
    # quiet centre behind the text column (800..1760), gutters keep the picture
    canvas = shade(canvas, BG, ramp((W, H), [(0.25, 0), (0.36, 150), (0.64, 150), (0.75, 0)], True))
    # fade the outer edges and the bottom into the page colour, so wider and taller screens show no seam
    canvas = shade(canvas, BG, ramp((W, H), [(0.0, 255), (0.12, 0), (0.88, 0), (1.0, 255)], True))
    canvas = shade(canvas, BG, ramp((W, H), [(0.66, 0), (0.98, 255)], False))
    return canvas


def cover():
    """Listing thumbnail, 315:250: the sail from the same painting with the title under it."""
    W, H = 1260, 1000
    art = glow(ART, 0.45).crop((1000, 20, 2400, 1131)).resize((W, H), Image.LANCZOS)
    art = ImageEnhance.Brightness(art).enhance(1.12)
    art = shade(art, BG, ramp((W, H), [(0.52, 0), (0.80, 215), (1.0, 245)], False))
    title = ImageFont.truetype(str(TITLE_FONT), 150)
    lines = [("PROJECT", 650), ("SILENT", 802)]
    sh = Image.new("L", (W, H), 0)
    for text, y in lines:
        spaced(ImageDraw.Draw(sh), ((W - spaced_width(text, title, 6)) / 2 + 4, y + 6), text, title, 220, 6)
    art = shade(art, (0, 0, 0), sh.filter(ImageFilter.GaussianBlur(10)))
    d = ImageDraw.Draw(art)
    d.rectangle([W / 2 - 56, 622, W / 2 + 56, 629], fill=RED)
    for text, y in lines:
        spaced(d, ((W - spaced_width(text, title, 6)) / 2, y), text, title, BONE, 6)
    return art


if __name__ == "__main__":
    banner().save(OUT / "banner.png", optimize=True)
    background().save(OUT / "background.jpg", quality=90, subsampling=0, optimize=True)
    cover().save(OUT / "cover.png", optimize=True)
    for n in ("banner.png", "background.jpg", "cover.png"):
        p = OUT / n
        print(n, Image.open(p).size, f"{p.stat().st_size / 1e6:.2f} MB")
