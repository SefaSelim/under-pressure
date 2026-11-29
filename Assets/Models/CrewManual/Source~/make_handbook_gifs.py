# Handbook animations (MAIN_GDD: Mürettebat el kitabı) from the frames CaptureHandbook.cs records in the game: brightens
# them so they read on paper, writes the caption, rings what is clicked or held and draws the exit wheel's hold bar.
# Run: python Assets/Models/CrewManual/Source~/make_handbook_gifs.py [shot ...]
#      (reads Temp/handbook_capture/<shot>/, writes gifs/<shot>.gif; then run paint_handbook_pages.py)
import pathlib, sys
from PIL import Image, ImageDraw, ImageFont

HERE = pathlib.Path(__file__).resolve().parent
CAPTURE = HERE.parents[3] / "Temp" / "handbook_capture"
FONT = str(HERE.parent.parent.parent / "Fonts" / "Barlow_Semi_Condensed" / "BarlowSemiCondensed-Black.ttf")
W, H, SS = 384, 240, 3                      # frame size and supersampling of the overlay
RED, EDGE, CREAM, YELLOW = (226, 58, 40), (20, 14, 10), (244, 234, 202), (240, 196, 54)
GAMMA = {"periskop": 0.5, "sigorta": 0.66}                   # brightness lift per shot (default below)
DEFAULT_GAMMA = 0.8
RING = {"ses": 34, "cikis": 52, "sigorta": 13, "frekans": 15, "mors": 9, "torpido": 24, "hiz": 17, "derinlik": 17}


def overlay(shot, frame, caption, mx, my, bar):
    im = Image.new("RGBA", (W * SS, H * SS), (0, 0, 0, 0))
    d = ImageDraw.Draw(im)
    if mx >= 0:
        x, y = mx * W * SS, my * H * SS
        r = (RING.get(shot, 16) + (2 if frame % 4 < 2 else 0)) * SS     # a slow throb draws the eye
        d.ellipse([x - r, y - r, x + r, y + r], outline=EDGE, width=5 * SS)
        d.ellipse([x - r + SS, y - r + SS, x + r - SS, y + r - SS], outline=RED, width=3 * SS)
    if bar >= 0:
        x0, y0, bw = (W / 2 - 60) * SS, (H - 52) * SS, 120 * SS
        d.rectangle([x0 - 2 * SS, y0 - 2 * SS, x0 + bw + 2 * SS, y0 + 10 * SS], fill=EDGE)
        d.rectangle([x0, y0, x0 + bw * min(1.0, bar), y0 + 8 * SS], fill=YELLOW)
    if caption:
        size = 24
        while ImageFont.truetype(FONT, size * SS).getlength(caption) > (W - 20) * SS:
            size -= 1
        d.text((W / 2 * SS, (H - 9) * SS), caption, font=ImageFont.truetype(FONT, size * SS), fill=CREAM,
               anchor="ms", stroke_width=3 * SS, stroke_fill=EDGE)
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
    # One shared palette from frames across the shot, so the colours do not flicker between frames.
    picks = [frames[i * (len(frames) - 1) // 5] for i in range(6)]
    sample = Image.new("RGB", (W * len(picks), H))
    for i, f in enumerate(picks):
        sample.paste(f, (i * W, 0))
    palette = sample.quantize(colors=256)
    q = [f.quantize(palette=palette, dither=Image.Dither.NONE) for f in frames]
    out = HERE / "gifs"
    out.mkdir(exist_ok=True)
    q[0].save(out / (shot + ".gif"), save_all=True, append_images=q[1:], duration=ms, loop=0, optimize=False, disposal=1)
    print(shot + ".gif", len(frames), "frames", (out / (shot + ".gif")).stat().st_size // 1024, "KB")


if __name__ == "__main__":
    for name in sys.argv[1:] or sorted(p.parent.name for p in CAPTURE.glob("*/shot.tsv")):
        make(name)
