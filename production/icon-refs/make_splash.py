"""Builds the app icon and the splash picture in Assets/Art/Branding. Run from the repo root."""
import os
from PIL import Image, ImageDraw, ImageFont

REFS = "production/icon-refs"
OUT = "Assets/Art/Branding"
os.makedirs(OUT, exist_ok=True)

icon = Image.open(f"{REFS}/ikon_v1.png").convert("RGB")
icon.resize((1024, 1024), Image.LANCZOS).save(f"{OUT}/AppIcon.png")

W, H = 1800, 760
canvas = Image.new("RGB", (W, H), (0, 0, 0))
draw = ImageDraw.Draw(canvas)

# left: the studio logo, cut to its drawing
studio = Image.open(f"{REFS}/solark_studio.png").convert("RGB")
studio = studio.crop(studio.point(lambda v: 255 if v > 40 else 0).getbbox())
sw = 780
studio = studio.resize((sw, round(studio.height * sw / studio.width)), Image.LANCZOS)
canvas.paste(studio, (60, (H - studio.height) // 2))

draw.rectangle((927, 150, 930, H - 150), fill=(70, 72, 76))

# right: the small icon with the project name under it (spaced like the intro title card)
mini = 440
cx = 1360
mask = Image.new("L", (mini * 4, mini * 4), 0)
ImageDraw.Draw(mask).rounded_rectangle((0, 0, mini * 4 - 1, mini * 4 - 1), radius=44 * 4, fill=255)
top = 105
canvas.paste(icon.resize((mini, mini), Image.LANCZOS), (cx - mini // 2, top), mask.resize((mini, mini), Image.LANCZOS))

title, spacing = "PROJECT SILENT", 17
font = ImageFont.truetype("Assets/TextMesh Pro/Fonts/LiberationSans.ttf", 46)
widths = [font.getlength(ch) for ch in title]
x = cx - (sum(widths) + spacing * (len(title) - 1)) / 2
for ch, w in zip(title, widths):
    draw.text((x, top + mini + 62), ch, font=font, fill=(219, 224, 230), stroke_width=1, stroke_fill=(219, 224, 230))
    x += w + spacing

canvas.save(f"{OUT}/Splash.png")
print("ok", canvas.size)
