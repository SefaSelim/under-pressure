# itch.io sayfa görselleri — PROJECT SILENT

| Dosya | Boyut | Yükleneceği yer |
|---|---|---|
| `banner.png` | 1920×640, 0,65 MB (sayfada 960×320 görünür) | Edit theme › Images › **Banner** |
| `background.jpg` | 2560×1440, 0,14 MB | Edit theme › Images › **Background** |
| `cover.png` | 1260×1000, 0,69 MB | Edit game › kapak resmi (bkz. [SAYFA.md](SAYFA.md)) |
| `onizleme.jpg` | 1366×3300 | yüklenmez; yeni metinlerle yerel sayfa maketi |

Yeniden üretmek için: `python production/itch-page/make_itch_images.py`

## Edit theme ayarları

Görseller

| Ayar | Değer |
|---|---|
| Banner › Align | **Center** |
| Background › Repeat | **None** |
| Background › Align | **Center** |
| Background › Fixed | **işaretli** |

Renkler (`BG 2 Alpha`, `Headers` ve `Buttons` renk bölümündeki **More options** altındadır)

| Ayar | Değer |
|---|---|
| BG | `#040D10` (görselin kenarları bu renge söner; başka renk dikiş gösterir) |
| BG 2 | `#06161A` |
| BG 2 Alpha | %92 |
| Text | `#E6DCC3` |
| Link | `#E3A24A` |
| Headers | `#E6DCC3` |
| Buttons | `#B8281E` |

Diğerleri

| Ayar | Değer |
|---|---|
| Text › Font | **PT Sans** (Türkçe ve Kiril var); listede yoksa varsayılan kalsın |
| Header font (More options) | **PT Mono** (oyun menüsündeki yazı tipi); isteğe bağlı |
| Layout › Screenshots | **Auto** |

Sonra **Save**.

Metin karşıtlığı (sütun rengi %92 opak): yazı 13,4:1, bağlantı 8,3:1, düğme yazısı 6,2:1. Sütunun arkasında bembeyaz
bir şey olsa bile yazı 11,0:1 kalır.

## Ölçülerin kaynağı (2026-12-01'de bakıldı)

- Sayfa sütunu 960 px, açıklama metni 553 px: <https://itch.io/docs/creators/css-guide>; yönetici yanıtı:
  <https://itch.io/t/358996/what-size-for-the-games-site-banner-and-background>
- Banner sayfa başlığının yerine geçer: <https://itch.io/docs/creators/design>
- Resmî belgelerde banner/background ölçüsü ve dosya sınırı **yazmıyor**. itch.io'nun kendi betiklerinden okunan:
  yükleme en fazla **3840×2160** (`static.itch.io/theme_editor.min.js`); banner sütuna sığacak şekilde küçültülür
  (`game.css`); Repeat / Align / Fixed seçenekleri aynı düzenleyici betiğinden.
- Dosya boyutu sınırı betikte sunucudan geliyor, giriş yapmadan görülemiyor. Topluluk rehberi 3 MB diyor
  (<https://hedgiespresso.itch.io/itch-page-image-templates>); iki dosya da bunun çok altında.

## Kaynak görsel ve ad

- Resim oyunun ana menü görseli (`Assets/Art/MainMenu/T_MenuKeyArt.png`), yazı tipleri ve renkler ana menününkiler.
  Oyunun 3B denizaltı modelinin dışı kullanılmadı (2026-11-29 kararı: modelin dışı özensiz, ikonda kullanılmadı).
- Ad **PROJECT SILENT** (2026-11-28 kararı; Under Pressure değil).
