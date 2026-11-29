"""Main menu key art (user's reference painting, 2026-11-29): crop the thin text bar on the top edge, upscale to
2560x1440 (headroom for the slow zoom) with Lanczos and a mild unsharp mask, and write T_MenuKeyArt.png.
Prints where the warm lights sit in the output (UV 0-1, origin bottom-left) for the glow sprites."""
from pathlib import Path
from PIL import Image, ImageFilter, ImageEnhance

HERE = Path(__file__).resolve().parent
src = Image.open(HERE / "menu_keyart_original.webp").convert("RGB")
w, h = src.size
top = 7
crop = src.crop((0, top, w, h))
cw, ch = crop.size
# fill 16:9: the source is about 16:8.9 after the crop; scale to cover 2560x1440 and centre-crop
W, H = 2560, 1440
k = max(W / cw, H / ch)
big = crop.resize((round(cw * k), round(ch * k)), Image.LANCZOS)
ox, oy = (big.width - W) // 2, (big.height - H) // 2
big = big.crop((ox, oy, ox + W, oy + H))
big = big.filter(ImageFilter.UnsharpMask(radius=2.2, percent=55, threshold=2))
big = ImageEnhance.Contrast(big).enhance(1.04)
big.save(HERE.parent / "T_MenuKeyArt.png", optimize=True)


def uv(x, y):
    X, Y = (x * k) - ox, ((y - top) * k) - oy
    return round(X / W, 4), round(1 - Y / H, 4)


for name, p in {"window_1": (826, 218), "window_2": (853, 218), "window_3": (880, 218), "window_4": (905, 223),
                "lamp": (683, 354), "star": (787, 293), "hull_vents": (790, 468), "keel_mist": (520, 560)}.items():
    print(name, uv(*p))
print("scale", k, "offset", ox, oy)
