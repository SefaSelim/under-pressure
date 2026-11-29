# Handbook animation "direksiyon" (MAIN_GDD: Mürettebat el kitabı; Sürüş): the in-game helm wheel turns right to the
# lock and back, then left. The frames are recorded from the game by CaptureSteering.cs (Play Mode); this brightens
# them so they read on paper and adds the turn arrow and the word.
# Run: python Assets/Models/CrewManual/Source~/make_steering_gif.py   (reads Temp/handbook_capture,
#      writes gifs/direksiyon.gif; then run paint_handbook_pages.py)
import math, pathlib
from PIL import Image, ImageDraw, ImageFont

HERE = pathlib.Path(__file__).resolve().parent
FRAMES = HERE.parents[3] / "Temp" / "handbook_capture"
FONT = str(HERE.parent.parent.parent / "Fonts" / "Barlow_Semi_Condensed" / "BarlowSemiCondensed-Black.ttf")
W, H, SS = 512, 320, 2                      # frame size and supersampling of the overlay
RED, EDGE, CREAM = (214, 62, 46), (20, 14, 10), (238, 228, 196)
GAMMA, MS = 0.62, 80                        # brightness lift of the dim cabin; milliseconds per frame
# The wheel rim as an ellipse in the frame (centre, radii), as CaptureSteering's camera sees it.
CX, CY, RX, RY = 256, 168, 150, 128


def overlay(side):
    im = Image.new("RGBA", (W * SS, H * SS), (0, 0, 0, 0))
    if not side:
        return im.resize((W, H), Image.LANCZOS)
    d = ImageDraw.Draw(im)

    def pt(deg, grow=0.0):                  # 0 deg = 12 o'clock, positive = clockwise
        a = math.radians(deg)
        return ((CX + (RX + grow) * math.sin(a)) * SS, (CY - (RY + grow) * math.cos(a)) * SS)

    arc = [pt(side * d_) for d_ in range(16, 67, 2)]
    tip, back = pt(side * 84), side * 65
    head = [tip, pt(back, 17), pt(back, -17)]
    d.line(arc, fill=EDGE, width=13 * SS, joint="curve")
    d.polygon(head, fill=RED, outline=EDGE, width=2 * SS)
    d.line(arc, fill=RED, width=8 * SS, joint="curve")
    font = ImageFont.truetype(FONT, 46 * SS)
    xy, anchor, word = (((W - 14) * SS, (H - 12) * SS), "rs", "SAĞA") if side > 0 else ((14 * SS, (H - 12) * SS), "ls", "SOLA")
    d.text(xy, word, font=font, fill=CREAM, anchor=anchor, stroke_width=4 * SS, stroke_fill=EDGE)
    return im.resize((W, H), Image.LANCZOS)


def main():
    rows = [line.split() for line in (FRAMES / "done.txt").read_text().splitlines() if line.strip()]
    lift = [round(255 * (i / 255) ** GAMMA) for i in range(256)] * 3
    frames = []
    for index, side, _angle in rows:
        shot = Image.open(FRAMES / f"frame_{int(index):02d}.png").convert("RGB").resize((W, H), Image.LANCZOS)
        shot = shot.point(lift).convert("RGBA")
        shot.alpha_composite(overlay(int(side)))
        frames.append(shot.convert("RGB"))
    # One shared palette (a straight, a right and a left frame) so the colours do not flicker between frames.
    sample = Image.new("RGB", (W * 3, H))
    for i, n in enumerate((0, 11, 31)):
        sample.paste(frames[n], (i * W, 0))
    palette = sample.quantize(colors=256)
    q = [f.quantize(palette=palette, dither=Image.Dither.FLOYDSTEINBERG) for f in frames]
    out = HERE / "gifs"
    out.mkdir(exist_ok=True)
    q[0].save(out / "direksiyon.gif", save_all=True, append_images=q[1:], duration=MS, loop=0, optimize=False,
              disposal=1)
    print("direksiyon.gif", len(frames), "frames")


if __name__ == "__main__":
    main()
