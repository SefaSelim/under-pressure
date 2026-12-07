# Presentation copy of Assets/Models/CrewManual/Source~/make_handbook_gifs.py: reads Temp/handbook_hd/<shot>/ (CaptureHandbookHD.cs)
# and writes production/jam-sunum/media/hd_<shot>.webp at 960x600 with the same caption, ring and hold bar overlay.
import pathlib, sys
from PIL import Image, ImageDraw, ImageFont

ROOT = pathlib.Path(__file__).resolve().parents[3]
CAPTURE = ROOT / "Temp" / "handbook_hd"
OUT = ROOT / "production" / "jam-sunum" / "media"
FONT = str(ROOT / "Assets/Fonts/Barlow_Semi_Condensed/BarlowSemiCondensed-Black.ttf")
W, H, SS, K = 960, 600, 2, 2.5            # frame size, overlay supersampling, scale against the 384x240 handbook GIFs
RED, EDGE, CREAM, YELLOW = (226, 58, 40), (20, 14, 10), (244, 234, 202), (240, 196, 54)
GAMMA = {"periskop": 0.5, "sigorta": 0.66}
DEFAULT_GAMMA = 0.8
RING = {"ses": 34, "cikis": 52, "sigorta": 13, "frekans": 15, "mors": 9, "torpido": 24, "hiz": 17, "derinlik": 17}


def overlay(shot, frame, caption, mx, my, bar):
    im = Image.new("RGBA", (W * SS, H * SS), (0, 0, 0, 0))
    d = ImageDraw.Draw(im)
    s = SS * K
    if mx >= 0:
        x, y = mx * W * SS, my * H * SS
        r = (RING.get(shot, 16) + (2 if frame % 4 < 2 else 0)) * s
        d.ellipse([x - r, y - r, x + r, y + r], outline=EDGE, width=int(5 * s))
        d.ellipse([x - r + s, y - r + s, x + r - s, y + r - s], outline=RED, width=int(3 * s))
    if bar >= 0:
        bw = 120 * s; x0, y0 = W * SS / 2 - bw / 2, (H - 52 * K) * SS
        d.rectangle([x0 - 2 * s, y0 - 2 * s, x0 + bw + 2 * s, y0 + 10 * s], fill=EDGE)
        d.rectangle([x0, y0, x0 + bw * min(1.0, bar), y0 + 8 * s], fill=YELLOW)
    if caption:
        size = int(24 * K)
        while ImageFont.truetype(FONT, size * SS).getlength(caption) > (W - 40) * SS:
            size -= 1
        d.text((W / 2 * SS, (H - 9 * K) * SS), caption, font=ImageFont.truetype(FONT, size * SS), fill=CREAM,
               anchor="ms", stroke_width=int(3 * s), stroke_fill=EDGE)
    return im.resize((W, H), Image.LANCZOS)


def make(shot):
    lines = (CAPTURE / shot / "shot.tsv").read_text(encoding="utf-8").splitlines()
    ms = int(lines[0])
    lift = [round(255 * (i / 255) ** GAMMA.get(shot, DEFAULT_GAMMA)) for i in range(256)] * 3
    frames = []
    for line in lines[1:]:
        index, caption, mx, my, bar = line.split("\t")
        im = Image.open(CAPTURE / shot / f"frame_{int(index):02d}.png").convert("RGB").resize((W, H), Image.LANCZOS)
        im = im.point(lift).convert("RGBA")
        im.alpha_composite(overlay(shot, int(index), caption, float(mx), float(my), float(bar)))
        frames.append(im.convert("RGB"))
    dest = OUT / f"hd_{shot}.webp"
    frames[0].save(dest, save_all=True, append_images=frames[1:], duration=ms, loop=0, quality=80, method=4)
    print(dest.name, len(frames), "frames", dest.stat().st_size // 1024, "KB")


if __name__ == "__main__":
    for name in sys.argv[1:] or sorted(p.parent.name for p in CAPTURE.glob("*/shot.tsv")):
        make(name)
