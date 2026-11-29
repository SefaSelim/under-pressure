"""Sunumu yayına hazır bir klasöre ve zip'e koyar (Netlify Drop gibi statik barındırmalar için).

Kullanım:  python production/jam-sunum/paket_yap.py [hedef_klasör]
Varsayılan hedef: ~/Downloads/project-silent-sunum (+ aynı adlı .zip)

Pakete yalnız index.html, notlar.html ve sayfanın kullandığı media dosyaları girer:
- index.html içinde adı geçen her media/... dosyası,
- uzantısız görsel yerleri (data-slot="AD|media/ad") için .webp/.jpg/.png/.gif'ten hangisi varsa,
- video ve ses yerleri (media/*.mp4, media/*.mp3) dosya varsa.
Referans ve çalışma dosyaları (PLAN, script'ler, ekip_isimli_referans vb.) girmez.
"""
import re
import shutil
import sys
import zipfile
from pathlib import Path

SRC = Path(__file__).resolve().parent
DEST = Path(sys.argv[1]) if len(sys.argv) > 1 else Path.home() / "Downloads" / "project-silent-sunum"
EXT = ("webp", "jpg", "png", "gif")

html = (SRC / "index.html").read_text(encoding="utf-8")
# barındırmaya özgü olmayan satır: artifact önizleme etiketi pakette gereksiz
html_out = re.sub(r'\n?<link rel="artifact-thumbnail"[^>]*>', "", html)

files = set()
for ref in re.findall(r'media/[A-Za-z0-9_.\-]+', html_out):
    p = SRC / ref
    if p.suffix and p.is_file():
        files.add(ref)
    elif not p.suffix:  # uzantısız görsel yeri
        for e in EXT:
            if (SRC / f"{ref}.{e}").is_file():
                files.add(f"{ref}.{e}")
                break

if DEST.exists():
    shutil.rmtree(DEST)
(DEST / "media").mkdir(parents=True)
(DEST / "index.html").write_text(html_out, encoding="utf-8")
shutil.copy2(SRC / "notlar.html", DEST / "notlar.html")
for f in sorted(files):
    if f.endswith(".png"):
        # PNG'ler gömülü bilgi (XMP/EXIF: araç, yazar) olmadan, kayıpsız yeniden yazılır
        from PIL import Image
        Image.open(SRC / f).save(DEST / f, optimize=True)
    else:
        shutil.copy2(SRC / f, DEST / f)

zip_path = DEST.with_suffix(".zip")
with zipfile.ZipFile(zip_path, "w", zipfile.ZIP_DEFLATED) as z:
    for p in sorted(DEST.rglob("*")):
        if p.is_file():
            z.write(p, p.relative_to(DEST).as_posix())

# Tek dosya: bütün medya data URI olarak, not sayfası da gömülü (çift tıkla açılır, internet gerekmez)
import base64
import json
import mimetypes

single = html_out
for f in sorted(files, key=len, reverse=True):
    mime = mimetypes.guess_type(f)[0] or "application/octet-stream"
    data = base64.b64encode((DEST / f).read_bytes()).decode("ascii")
    single = single.replace(f, f"data:{mime};base64,{data}")
notes = (SRC / "notlar.html").read_text(encoding="utf-8")
inject = "<script>window.NOTES_HTML=" + json.dumps(notes).replace("</", "<\\/") + ";</script>\n</body>"
single = single[::-1].replace("</body>"[::-1], inject[::-1], 1)[::-1]
single_path = DEST.parent / "ProjectSilent_Sunum.html"
single_path.write_text(single, encoding="utf-8")
print(f"{single_path}  ({single_path.stat().st_size / 1e6:.1f} MB, tek dosya)")

size = sum(p.stat().st_size for p in DEST.rglob("*") if p.is_file())
print(f"{DEST}  ({len(files) + 2} dosya, {size / 1e6:.1f} MB)")
print(f"{zip_path}  ({zip_path.stat().st_size / 1e6:.1f} MB)")
for f in sorted(files):
    print("  ", f)
