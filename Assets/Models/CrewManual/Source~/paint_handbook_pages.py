# Crew handbook pages (MAIN_GDD: Mürettebat el kitabı). pages.json lists the pages in order (two per spread, the first
# one on the left): "title", "lines", and either "gif" (a file in gifs/) or "image" (a file in images/). An empty {} is
# a blank page. The page art keeps a free strip on the outer side for the page arrow.
# Run:  python Assets/Models/CrewManual/Source~/paint_handbook_pages.py
# then: unity command script run --project-path . --file "Assets/Models/CrewManual/Source~/BuildCrewManual.cs" --entry BuildCrewManual.Build
# Writes ../Textures/Pages/Page_NN.png, one sprite sheet per GIF (Gif_<name>.png) and pages_manifest.tsv.
import json, math, pathlib, random
from PIL import Image, ImageDraw, ImageFont, ImageSequence

HERE = pathlib.Path(__file__).resolve().parent
OUT = HERE.parent / "Textures" / "Pages"
FONTS = HERE.parent.parent.parent / "Fonts" / "Barlow_Semi_Condensed"
BLACK = str(FONTS / "BarlowSemiCondensed-Black.ttf")
BODY = str(FONTS / "BarlowSemiCondensed-ExtraBold.ttf")
PAPER, INK, RED, FADED = (216, 206, 172), (38, 39, 37), (150, 52, 44), (140, 130, 104)

SIZE = 1024
OUTER, INNER = 150, 80                  # side margins: the outer one holds the page arrow, the inner one the gutter
MEDIA_Y, MEDIA_ASPECT = 175, 1.6        # picture / GIF box, as wide as the text column
SHEET_MAX = 4096


def paper(seed):
    rnd = random.Random(seed)
    small = Image.new("RGB", (256, 256), PAPER)
    px = small.load()
    for y in range(256):
        for x in range(256):
            n = rnd.randint(-5, 5)
            px[x, y] = tuple(c + n for c in PAPER)
    return small.resize((SIZE, SIZE), Image.BICUBIC)


def wrap(text, font, width):
    lines, line = [], ""
    for word in text.split():
        candidate = (line + " " + word).strip()
        if line and font.getlength(candidate) > width:
            lines.append(line)
            line = word
        else:
            line = candidate
    return lines + [line]


def sheet(gif_path):
    """All frames of a GIF in a grid. Returns (file name, columns, rows, frame count, frames per second)."""
    gif = Image.open(gif_path)
    frames, durations = [], []
    for f in ImageSequence.Iterator(gif):
        durations.append(f.info.get("duration", 100) or 100)
        bg = Image.new("RGBA", gif.size, PAPER + (255,))
        bg.alpha_composite(f.convert("RGBA"))
        frames.append(bg.convert("RGB"))
    # The sheet plays at one speed: a frame the GIF holds longer takes several cells.
    tick = max(20, math.gcd(*durations))
    frames = [f for f, ms in zip(frames, durations) for _ in range(max(1, round(ms / tick)))]
    w, h = frames[0].size
    n = len(frames)
    scale = 1.0
    while True:                         # the largest frame size whose grid fits the sheet
        fw, fh = max(4, int(w * scale)), max(4, int(h * scale))
        cols = min(n, SHEET_MAX // fw)
        rows = math.ceil(n / cols) if cols else 0
        if cols and rows * fh <= SHEET_MAX:
            break
        scale *= 0.95
    out = Image.new("RGB", (cols * fw, rows * fh), PAPER)
    for i, f in enumerate(frames):
        out.paste(f.resize((fw, fh), Image.LANCZOS), ((i % cols) * fw, (i // cols) * fh))
    name = "Gif_" + gif_path.stem
    out.save(OUT / (name + ".png"))
    return name, cols, rows, n, round(1000 / tick, 3)


def media_box(left, width, aspect):
    """Pixel box (x, y, w, h) for a picture of the given aspect inside the media area."""
    area_h = int(width / MEDIA_ASPECT)
    w, h = width, int(width / aspect)
    if h > area_h:
        w, h = int(area_h * aspect), area_h
    return left + (width - w) // 2, MEDIA_Y + (area_h - h) // 2, w, h


def main():
    OUT.mkdir(parents=True, exist_ok=True)
    pages = json.loads((HERE / "pages.json").read_text(encoding="utf-8"))["pages"]
    manifest = []
    for i, page in enumerate(pages):
        is_left = i % 2 == 0
        left = OUTER if is_left else INNER
        width = SIZE - OUTER - INNER
        im = paper(100 + i)
        d = ImageDraw.Draw(im)
        entry = {"image": f"Page_{i + 1:02d}", "gif": "", "columns": 1, "rows": 1, "frames": 1, "fps": 0.0,
                 "x": 0.0, "y": 0.0, "w": 0.0, "h": 0.0}
        if page.get("title"):
            size = 92
            while ImageFont.truetype(BLACK, size).getlength(page["title"]) > width:
                size -= 4
            d.text((left, 118), page["title"], font=ImageFont.truetype(BLACK, size), fill=RED, anchor="ls")
            d.line([(left, 142), (left + width, 142)], fill=INK, width=4)
        text_y = MEDIA_Y
        if page.get("gif") or page.get("image"):
            if page.get("gif"):
                path = HERE / "gifs" / page["gif"]
                with Image.open(path) as g:
                    aspect = g.width / g.height
                box = media_box(left, width, aspect)
                name, cols, rows, n, fps = sheet(path)
                x, y, w, h = box
                entry.update(gif=name, columns=cols, rows=rows, frames=n, fps=fps,
                             x=x / SIZE, y=1 - (y + h) / SIZE, w=w / SIZE, h=h / SIZE)
            else:
                pic = Image.open(HERE / "images" / page["image"]).convert("RGB")
                box = media_box(left, width, pic.width / pic.height)
                im.paste(pic.resize(box[2:], Image.LANCZOS), box[:2])
            x, y, w, h = box
            d.rectangle([x - 6, y - 6, x + w + 5, y + h + 5], outline=INK, width=4)
            text_y = MEDIA_Y + int(width / MEDIA_ASPECT) + 30
        if page.get("lines"):
            size = 44
            while True:                 # shrink until every line fits above the bottom margin
                font = ImageFont.truetype(BODY, size)
                wrapped = [wrap(t, font, width - 30) for t in page["lines"]]
                step = int(size * 1.12)
                need = sum(len(w) * step + 8 for w in wrapped)
                if text_y + need <= SIZE - 50 or size <= 24:
                    break
                size -= 2
            y = text_y
            for block in wrapped:
                d.ellipse([left, y + size // 2 - 5, left + 12, y + size // 2 + 7], fill=RED)
                for line in block:
                    d.text((left + 30, y), line, font=font, fill=INK, anchor="la")
                    y += step
                y += 8
        # Page number in the bottom outer corner.
        d.text((60 if is_left else SIZE - 60, SIZE - 36), str(i + 1), font=ImageFont.truetype(BODY, 34),
               fill=FADED, anchor="ms")
        # Shade toward the gutter.
        shade = Image.new("L", (SIZE, 1), 0)
        for x in range(SIZE):
            dist = (SIZE - 1 - x) if is_left else x
            shade.putpixel((x, 0), int(70 * max(0.0, 1 - dist / 70) ** 2))
        im.paste(Image.new("RGB", im.size, (60, 50, 34)), (0, 0), shade.resize((SIZE, SIZE)))
        im.save(OUT / (entry["image"] + ".png"))
        manifest.append(entry)
    keys = ("image", "gif", "columns", "rows", "frames", "fps", "x", "y", "w", "h")
    (HERE / "pages_manifest.tsv").write_text(
        "".join("\t".join(str(e[k]) if e[k] != "" else "-" for k in keys) + "\n" for e in manifest), encoding="utf-8")
    print(len(manifest), "pages;", sum(1 for e in manifest if e["gif"]), "with GIF")


if __name__ == "__main__":
    main()
