"""Turns Temp/sunum/<shot>/f_*.png frames (SunumCapture.cs) into an animated WebP for the deck, with captions.
python production/jam-sunum/unity/make_clip.py shot out_name start end "x0,y0,x1,y1" width fps [frame:caption ...]"""
import sys, glob, pathlib
from PIL import Image, ImageDraw, ImageFont
ROOT = pathlib.Path(__file__).resolve().parents[3]
FONT = str(ROOT / "Assets/Fonts/Barlow_Semi_Condensed/BarlowSemiCondensed-Black.ttf")
shot, out, start, end, crop, width, fps = sys.argv[1:8]
caps = sorted((int(c.split(':', 1)[0]), c.split(':', 1)[1]) for c in sys.argv[8:])
fs = sorted(glob.glob(str(ROOT / f"Temp/sunum/{shot}/f_*.png")) + glob.glob(str(ROOT / f"Temp/sunum/{shot}/f_*.jpg")))[int(start):int(end)]
flip = crop.startswith('F:')   # SunumFast frames: upside down, whole Editor window
crop = crop[2:] if flip else crop
box = tuple(int(v) for v in crop.split(',')) if crop != '-' else None
frames = []
for i, f in enumerate(fs):
    im = Image.open(f).convert('RGB')
    if flip: im = im.transpose(Image.FLIP_TOP_BOTTOM)
    if box: im = im.crop(box)
    w = int(width); im = im.resize((w, round(im.height * w / im.width)), Image.LANCZOS)
    text = ''
    for at, t in caps:
        if i >= at: text = t
    if text:
        d = ImageDraw.Draw(im); size = max(18, w // 22)
        font = ImageFont.truetype(FONT, size)
        d.text((w / 2, im.height - size * 0.5), text, font=font, fill=(244, 234, 202), anchor='ms', stroke_width=max(2, size // 9), stroke_fill=(20, 14, 10))
    frames.append(im)
dest = ROOT / "production/jam-sunum/media" / (out + ".webp")
frames[0].save(dest, save_all=True, append_images=frames[1:], duration=round(1000 / float(fps)), loop=0, quality=72, method=4)
print(dest.name, len(frames), "frames", dest.stat().st_size // 1024, "KB")
