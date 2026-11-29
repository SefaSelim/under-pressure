# Art source of the torpedo screen (MAIN_GDD: Karşı torpido): an 80s military terminal in PS1-style pixel art.
# Drawn at 320 x 200 with a small fixed palette, ordered dithering and its own 5 x 7 font, then enlarged 4 x without
# smoothing and given scanlines. Writes to Assets/Models/Helm/Textures/ (1280 x 800):
#   T_TorpedoScreen_Ready.png / _Loading.png / _Empty.png   the three finished looks of the screen
#   T_TorpedoScreen_Layer_Background.png                    frame, panels, empty tube, empty meter
#   T_TorpedoScreen_Layer_Torpedo.png / _Ghost.png / _Arrows.png   grey or white on transparent, to tint and animate
# Run: python Assets/Models/Helm/Source~/make_torpedo_screen.py   (needs Pillow)
import pathlib

from PIL import Image, ImageChops, ImageDraw, ImageFilter

OUT = pathlib.Path(__file__).resolve().parent.parent / "Textures"
W, H, UP = 320, 200, 4

BLACK = (4, 10, 9)
BG = (8, 22, 18)
BG2 = (14, 40, 31)
LINE = (46, 100, 74)
INK = (150, 232, 180)
WHITE = (232, 255, 232)
# status ramps, dark to light
GREEN = [(14, 62, 34), (30, 128, 62), (72, 222, 104), (190, 255, 196)]
AMBER = [(78, 44, 8), (160, 96, 18), (250, 176, 44), (255, 232, 160)]
RED = [(66, 14, 12), (132, 32, 24), (232, 62, 42), (255, 170, 140)]
STEEL = [(16, 40, 34), (30, 68, 56), (56, 108, 88), (96, 160, 130)]
BODY = [(30, 74, 58), (70, 138, 104), (124, 200, 152), (206, 255, 214)]     # the green torpedo

BAYER = [[0, 8, 2, 10], [12, 4, 14, 6], [3, 11, 1, 9], [15, 7, 13, 5]]

FONT = {
    "A": ".###. #...# #...# ##### #...# #...# #...#", "B": "####. #...# #...# ####. #...# #...# ####.",
    "C": ".#### #.... #.... #.... #.... #.... .####", "D": "###.. #..#. #...# #...# #...# #..#. ###..",
    "E": "##### #.... #.... ####. #.... #.... #####", "F": "##### #.... #.... ####. #.... #.... #....",
    "G": ".#### #.... #.... #..## #...# #...# .####", "H": "#...# #...# #...# ##### #...# #...# #...#",
    "I": "##### ..#.. ..#.. ..#.. ..#.. ..#.. #####", "K": "#...# #..#. #.#.. ##... #.#.. #..#. #...#",
    "L": "#.... #.... #.... #.... #.... #.... #####", "M": "#...# ##.## #.#.# #.#.# #...# #...# #...#",
    "N": "#...# ##..# #.#.# #..## #...# #...# #...#", "O": ".###. #...# #...# #...# #...# #...# .###.",
    "P": "####. #...# #...# ####. #.... #.... #....", "R": "####. #...# #...# ####. #.#.. #..#. #...#",
    "S": ".#### #.... #.... .###. ....# ....# ####.", "T": "##### ..#.. ..#.. ..#.. ..#.. ..#.. ..#..",
    "U": "#...# #...# #...# #...# #...# #...# .###.", "Y": "#...# #...# .#.#. ..#.. ..#.. ..#.. ..#..",
    "0": ".###. #...# #..## #.#.# ##..# #...# .###.", "1": "..#.. .##.. ..#.. ..#.. ..#.. ..#.. .###.",
    "4": "...#. ..##. .#.#. #..#. ##### ...#. ...#.", "5": "##### #.... ####. ....# ....# #...# .###.",
    "7": "##### ....# ...#. ..#.. .#... .#... .#...", "8": ".###. #...# #...# .###. #...# #...# .###.",
    "9": ".###. #...# #...# .#### ....# ...#. .##..", "%": "##..# ##.#. ...#. ..#.. .#... .#.## #..##",
    "-": "..... ..... ..... ##### ..... ..... .....", ".": "..... ..... ..... ..... ..... .##.. .##..",
    " ": "..... ..... ..... ..... ..... ..... .....",
    "2": ".###. #...# ....# ...#. ..#.. .#... #####", "3": "####. ....# ....# .###. ....# ....# ####.",
    "6": "..##. .#... #.... ####. #...# #...# .###.",
}


def text_width(word, scale):
    return len(word) * 6 * scale - scale


def text(d, x, y, word, colour, scale=1, shadow=None):
    if shadow:
        text(d, x + scale, y + scale, word, shadow, scale)
    for i, ch in enumerate(word):
        for row, bits in enumerate(FONT[ch].split()):
            for col, bit in enumerate(bits):
                if bit == "#":
                    px, py = x + (i * 6 + col) * scale, y + row * scale
                    d.rectangle((px, py, px + scale - 1, py + scale - 1), fill=colour)


def dither(img, box, ramp, value):
    """Fills a box with a ramp; value(x, y) in 0..1 picks the tone, ordered dithering between neighbours."""
    px = img.load()
    x0, y0, x1, y1 = box
    for y in range(y0, y1 + 1):
        for x in range(x0, x1 + 1):
            v = max(0.0, min(0.999, value(x, y))) * (len(ramp) - 1)
            i = int(v)
            if (v - i) * 16 > BAYER[y % 4][x % 4]:
                i += 1
            px[x, y] = ramp[min(i, len(ramp) - 1)] + ((255,) if img.mode == "RGBA" else ())


def panel(img, d, box, title=None, colour=LINE):
    """A bevelled window: dark fill, lit top and left edge, shaded bottom and right, optional title tab."""
    x0, y0, x1, y1 = box
    dither(img, box, [BLACK, BG, BG2], lambda x, y: 0.62 - 0.45 * (y - y0) / max(1, y1 - y0))
    d.line((x0, y0, x1, y0), fill=colour)
    d.line((x0, y0, x0, y1), fill=colour)
    d.line((x0 + 1, y1, x1, y1), fill=(22, 52, 40))
    d.line((x1, y0 + 1, x1, y1), fill=(22, 52, 40))
    for cx, cy in ((x0, y0), (x1, y0), (x0, y1), (x1, y1)):       # cut corners
        d.point((cx, cy), fill=BLACK)
    if title:
        w = text_width(title, 1)
        d.rectangle((x0 + 3, y0 - 4, x0 + 7 + w, y0 + 4), fill=colour)
        text(d, x0 + 6, y0 - 3, title, BLACK)


def hazard(img, box, ramp):
    px = img.load()
    x0, y0, x1, y1 = box
    for y in range(y0, y1 + 1):
        for x in range(x0, x1 + 1):
            px[x, y] = ramp[2] if ((x + y) // 4) % 2 == 0 else BLACK


# ------------------------------------------------------------------ torpedo sprite

def torpedo(w, h, ramp):
    """A torpedo with its nose to the left in a w x h sprite (RGBA)."""
    img = Image.new("RGBA", (w, h), (0, 0, 0, 0))
    mid = (h - 1) / 2
    half = [0.0] * w
    for x in range(w):
        u = x / (w - 1)
        if u < 0.18:
            k = 0.70 * (1 - (1 - u / 0.18) ** 2) ** 0.5
            k = max(k, 0.14)
        elif u < 0.215:
            k = 0.80
        elif u < 0.855:
            k = 0.62
        elif u < 0.925:
            k = 0.62 + (u - 0.855) / 0.07 * 0.24
        elif u < 0.975:
            k = 0.30
        else:
            k = 0.14
        half[x] = k * mid
    solid = [[False] * w for _ in range(h)]
    for x in range(w):
        u = x / (w - 1)
        for y in range(h):
            dy = abs(y - mid)
            inside = dy <= half[x] + 0.25
            if 0.46 <= u <= 0.585:                                # diamond fins above and below
                inside |= dy <= half[x] + (mid - half[x]) * (1 - abs(u - 0.5225) / 0.0625)
            if 0.925 < u <= 0.975:                                # tail fins, swept back
                s = (u - 0.925) / 0.05
                inside |= mid * (0.34 + 0.12 * s) <= dy <= mid * (0.74 + 0.26 * s)
            solid[y][x] = inside
    px = img.load()
    big = h >= 20
    for y in range(h):
        for x in range(w):
            if not solid[y][x]:
                continue
            u = x / (w - 1)
            edge = any(not (0 <= x + i < w and 0 <= y + j < h and solid[y + j][x + i])
                       for i, j in ((1, 0), (-1, 0), (0, 1), (0, -1)))
            t = (y - mid) / max(1.0, half[x])                     # -1 top of the hull .. +1 bottom
            v = 0.50 - 0.34 * t
            if -0.62 < t < -0.34:
                v += 0.30                                         # the lit line along the top
            if 0.18 <= u < 0.215:
                v = 0.85 if (y // (2 if big else 1)) % 2 else 0.35     # warhead band
            if big and any(abs(u - s) * (w - 1) < 0.6 for s in (0.40, 0.66, 0.80)):
                v = 0.05                                          # panel seams
            if big and abs(t - 0.38) < 0.08 and 0.68 < u < 0.78 and x % 5 == 0:
                v = 0.95                                          # rivets
            i = v * 2.0                                           # the three inner tones
            i = int(i) + (1 if (i - int(i)) * 16 > BAYER[y % 4][x % 4] else 0)
            px[x, y] = (ramp[3] if edge else ramp[max(0, min(2, i))]) + (255,)
    return img


def ghost(sprite, colour, dash=3):
    """Only a dashed outline of a sprite."""
    w, h = sprite.size
    a = sprite.getchannel("A").load()
    img = Image.new("RGBA", (w, h), (0, 0, 0, 0))
    px = img.load()
    for y in range(h):
        for x in range(w):
            if a[x, y] and ((x + y) // dash) % 2 == 0 and any(
                    not (0 <= x + i < w and 0 <= y + j < h and a[x + i, y + j])
                    for i, j in ((1, 0), (-1, 0), (0, 1), (0, -1))):
                px[x, y] = colour + (255,)
    return img


# ------------------------------------------------------------------ layout (screen pixels)

TUBE = (6, 48, 313, 111)
TORPEDO_AT, TORPEDO_SIZE = (26, 64), (262, 34)
METER = (6, 116, 313, 135)
BAR_X, BAR_Y, SEG, PITCH = 40, 120, 8, 10
COUNT = (6, 143, 116, 193)
RACK = (123, 143, 313, 193)
RACK_AT, RACK_SIZE = [(132, 150 + i * 14) for i in range(3)], (148, 11)
ARROWS = (290, 151)


def background():
    img = Image.new("RGB", (W, H), BLACK)
    d = ImageDraw.Draw(img)
    dither(img, (0, 0, W - 1, H - 1), [BLACK, BG],
           lambda x, y: 1.25 - (((x - 160) / 200) ** 2 + ((y - 100) / 130) ** 2))
    d.rectangle((2, 2, W - 3, H - 3), outline=(26, 62, 47))

    d.rectangle((6, 6, 313, 17), fill=LINE)                       # title bar
    text(d, 10, 8, "TORPEDO SYSTEM", BLACK)
    text(d, 309 - text_width("SSN-417", 1), 8, "SSN-417", BLACK)
    for x in range(100, 250, 4):
        d.line((x, 9, x + 1, 9), fill=(30, 70, 52))
        d.line((x, 14, x + 1, 14), fill=(30, 70, 52))

    panel(img, d, TUBE, "LAUNCH TUBE")
    for top in (56, 101):                                         # the tube's two walls, with rivets
        dither(img, (18, top, 298, top + 5), STEEL, lambda x, y, t=top: 0.95 - (y - t) / 6)
        for x in range(24, 296, 16):
            d.rectangle((x, top + 2, x + 1, top + 3), fill=STEEL[3])
            d.point((x + 1, top + 3), fill=BLACK)
    for y in range(66, 99, 8):                                    # centring ribs behind the torpedo
        for x in range(40, 290, 40):
            d.line((x, y, x, y + 3), fill=BG2)
    dither(img, (11, 56, 18, 106), STEEL, lambda x, y: 0.9 - (x - 11) / 9)               # muzzle door
    d.rectangle((11, 78, 18, 84), fill=BLACK)
    d.rectangle((13, 80, 16, 82), fill=STEEL[2])
    d.rectangle((298, 54, 309, 107), fill=STEEL[1])               # breech with warning stripes
    hazard(img, (300, 56, 307, 105), AMBER[:2] + [AMBER[1]])

    panel(img, d, METER)
    text(d, 11, 122, "LOAD", INK)
    for i in range(20):
        x = BAR_X + i * PITCH
        d.rectangle((x, BAR_Y, x + SEG - 1, BAR_Y + 11), fill=(16, 40, 31), outline=(28, 66, 50))

    panel(img, d, COUNT, "TORPEDOES")
    text(d, 82, 175, "LEFT", INK)
    panel(img, d, RACK, "RACK")
    for x, y in RACK_AT:
        d.line((x - 3, y + RACK_SIZE[1], x + RACK_SIZE[0] + 2, y + RACK_SIZE[1]), fill=(28, 66, 50))
    d.rectangle((284, 147, 308, 190), outline=(28, 66, 50))       # the hoist
    return img


def arrows(colour_at):
    """Three upward chevrons in the hoist; colour_at(i) with 0 the top one."""
    img = Image.new("RGBA", (W, H), (0, 0, 0, 0))
    d = ImageDraw.Draw(img)
    x, y = ARROWS
    for i in range(3):
        c = colour_at(i)
        top = y + i * 13
        for k in range(7):
            d.rectangle((x + 6 - k, top + k, x + 7 - k, top + k + 3), fill=c + (255,))
            d.rectangle((x + 6 + k, top + k, x + 7 + k, top + k + 3), fill=c + (255,))
    return img


SEGMENTS = {"0": "abcdef", "8": "abcdefg", "9": "abcfgd"}


def digit(d, x, y, ch, on, off):
    bars = {"a": (2, 0, 13, 3), "b": (12, 2, 15, 14), "c": (12, 17, 15, 29), "d": (2, 28, 13, 31),
            "e": (0, 17, 3, 29), "f": (0, 2, 3, 14), "g": (2, 14, 13, 17)}
    for name, (x0, y0, x1, y1) in bars.items():
        d.rectangle((x + x0, y + y0, x + x1, y + y1), fill=on if name in SEGMENTS[ch] else off)


def screen(state, load_override=None):
    ready, loading = state == "ready", state == "loading"
    ramp = GREEN if ready else AMBER if loading else RED
    load = 1.0 if ready else 0.45 if loading else 0.0
    if load_override is not None:
        load = load_override
    left = 9 if ready else 8 if loading else 0
    img = background()
    d = ImageDraw.Draw(img)

    # status banner
    box = (6, 21, 313, 41)
    if ready:
        dither(img, box, GREEN, lambda x, y: 0.78 - (y - 21) / 60)
        ink, shadow = BLACK, None
    else:
        dither(img, box, [BLACK] + ramp[:2], lambda x, y: 0.75 - (y - 21) / 45)
        ink, shadow = ramp[3] if loading else WHITE, BLACK
    d.rectangle(box, outline=ramp[2])
    word = {"ready": "READY", "loading": "LOADING...", "empty": "NO TORPEDO"}[state]
    tx = (W - text_width(word, 2)) // 2
    text(d, tx, 25, word, ink, 2, shadow)
    for side in (0, 1):                                           # end blocks
        x0 = 10 if side == 0 else W - 10 - 44
        if state == "empty":
            hazard(img, (x0, 25, x0 + 43, 37), RED)
        else:
            for i in range(4):
                bx = x0 + i * 11 + 2
                for k in range(6):
                    off = k if side == 0 else 5 - k
                    d.rectangle((bx + off, 25 + k, bx + off + 2, 25 + k), fill=ink)
                    d.rectangle((bx + off, 37 - k, bx + off + 2, 37 - k), fill=ink)

    # the tube
    full = torpedo(*TORPEDO_SIZE, BODY if ready else AMBER)
    if ready:
        img.paste(full, TORPEDO_AT, full)
    else:
        outline = ghost(torpedo(*TORPEDO_SIZE, BODY), LINE if loading else RED[1])
        img.paste(outline, TORPEDO_AT, outline)
    if loading:
        cut = int(TORPEDO_SIZE[0] * load)
        part = full.crop((0, 0, cut, TORPEDO_SIZE[1]))
        img.paste(part, TORPEDO_AT, part)
        ex = TORPEDO_AT[0] + cut
        d.line((ex, 63, ex, 99), fill=WHITE)
        d.line((ex + 2, 66, ex + 2, 96), fill=AMBER[2])

    # load meter
    for i in range(int(round(load * 20))):
        x = BAR_X + i * PITCH
        d.rectangle((x, BAR_Y, x + SEG - 1, BAR_Y + 11), fill=ramp[2])
        d.line((x, BAR_Y, x + SEG - 1, BAR_Y), fill=ramp[3])
        d.line((x, BAR_Y + 11, x + SEG - 1, BAR_Y + 11), fill=ramp[1])
    percent = "%%%d" % round(load * 100)
    text(d, 308 - text_width(percent, 2), 119, percent, ramp[2] if left else RED[1], 2, BLACK)

    # count
    on, off = (INK, (16, 40, 31)) if left else (RED[2], RED[0])
    digit(d, 22, 154, "0", on, off)
    digit(d, 44, 154, str(left), on, off)

    # rack and hoist
    for i, (x, y) in enumerate(RACK_AT):
        if left > i:
            small = torpedo(*RACK_SIZE, AMBER if loading and i == 0 else BODY)
            img.paste(small, (x, y), small)
        else:
            for k in range(x + 4, x + RACK_SIZE[0] - 4, 10):
                d.line((k, y + 5, k + 4, y + 5), fill=RED[1])
    if loading:
        a = arrows(lambda i: (AMBER[3], AMBER[2], AMBER[1])[i])
    elif ready:
        a = arrows(lambda i: GREEN[0])
    else:
        a = arrows(lambda i: RED[0])
    img.paste(a, (0, 0), a)
    return img


def crt(img):
    """Enlarges without smoothing, then scanlines, a faint bleed and rounded dark corners."""
    big = img.resize((W * UP, H * UP), Image.NEAREST)
    bleed = big.filter(ImageFilter.GaussianBlur(7))
    big = ImageChops.screen(big, bleed.point(lambda v: int(v * 0.28)))
    lines = Image.new("L", big.size, 255)
    d = ImageDraw.Draw(lines)
    for y in range(UP - 1, H * UP, UP):
        d.line((0, y, W * UP, y), fill=168)
    big = ImageChops.multiply(big, Image.merge("RGB", (lines,) * 3))
    shade = Image.new("L", big.size, 70)
    ImageDraw.Draw(shade).rounded_rectangle((6, 6, W * UP - 7, H * UP - 7), radius=70, fill=255)
    shade = shade.filter(ImageFilter.GaussianBlur(10))
    return ImageChops.multiply(big, Image.merge("RGB", (shade,) * 3))


def layer(sprite, at=(0, 0)):
    full = Image.new("RGBA", (W, H), (0, 0, 0, 0))
    full.paste(sprite, at)
    return full.resize((W * UP, H * UP), Image.NEAREST)


def main():
    OUT.mkdir(exist_ok=True)
    for state in ("ready", "loading", "empty"):
        crt(screen(state)).save(OUT / ("T_TorpedoScreen_%s.png" % state.capitalize()))
    crt(background()).save(OUT / "T_TorpedoScreen_Layer_Background.png")
    grey = [(70, 70, 70), (140, 140, 140), (200, 200, 200), (255, 255, 255)]
    layer(torpedo(*TORPEDO_SIZE, grey), TORPEDO_AT).save(OUT / "T_TorpedoScreen_Layer_Torpedo.png")
    layer(ghost(torpedo(*TORPEDO_SIZE, grey), (255, 255, 255)), TORPEDO_AT).save(OUT / "T_TorpedoScreen_Layer_Ghost.png")
    layer(arrows(lambda i: (255, 255, 255))).save(OUT / "T_TorpedoScreen_Layer_Arrows.png")
    print("WROTE", sorted(p.name for p in OUT.glob("T_TorpedoScreen*.png")))


def frames():
    """LOADING frames 0..20 (0 %, 5 % ... 100 %): the screen shows the one for the tube's load, so the bar and the
    torpedo fill from empty after each shot (user, 2026-11-29)."""
    out = OUT / "TorpedoLoad"
    out.mkdir(exist_ok=True)
    for i in range(21):
        crt(screen("loading", i / 20)).save(out / ("T_TorpedoScreen_Loading_%02d.png" % i))
    print("WROTE 21 loading frames in", out)


import sys
if "frames" in sys.argv:
    frames()
else:
    main()
