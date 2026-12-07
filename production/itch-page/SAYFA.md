# itch.io — “Edit game” sayfası, yukarıdan aşağıya

Tema (banner, background, renkler) için: [AYARLAR.md](AYARLAR.md). Bittiğinde en alttaki **Kaydet**.

## 1. Üst bölüm

| Alan | Değer |
|---|---|
| Başlık | `Project Silent` (aynı kalır) |
| Proje URL’si | aynı kalır |
| Kısa açıklama | aşağıdaki satır |
| Sınıflandırma | Oyunlar (aynı) |
| Bu türdeki proje | İndirilebilir (aynı) |
| Yayın durumu | Yayınlanmış (aynı) |
| Fiyatlandırma | Ödeme yok (aynı) |

```text
İki kişilik çevrimiçi co-op: çalınan Amerikan sonarını eski bir denizaltıyla Sovyet sularına kaçırın.
```

## 2. Sağ sütun

| Alan | Değer |
|---|---|
| Kapak resmi | İsteğe bağlı: `cover.png` (1260×1000, banner ile uyumlu). Kırmızı ikon senin seçtiğin kimlik; kalması da olur |
| Oynanış videosu | `production/jam-sunum/media/oynanis.mp4` (1:23) dosyasını YouTube’a yükle (“Liste dışı” yeter), bağlantısını yapıştır. Yüklemeden önce bir kez izle. |
| Ekran görüntüleri | `yukle/` klasöründen şu sırayla: `5_dumen.jpg` (oyuncu gözünden), sonra `1_kabin.jpg` … `4_sonar_tarif.jpg` (iki oyuncuyu dışarıdan gösteren çekimler) |

## 3. Dosya

`project-silent.zip` kalır; yanındaki **Windows** kutusu işaretli (aynı).

## 4. Açıklama

1. Açıklama düzenleyicisinde **`<>`** (kaynak) düğmesine bas.
2. İçindeki her şeyi sil.
3. [metin/aciklama.html](metin/aciklama.html) dosyasının **tamamını** (Not Defteri’nde aç, Ctrl+A, Ctrl+C) yapıştır.
4. `<>` düğmesine tekrar bas.

İsteğe bağlı üç hareketli görüntü: imleci “A 16-page crew handbook” paragrafının üstündeki boş satıra koy, resim düğmesiyle
`yukle/gif_a_mors.gif`, `gif_b_torpido.gif`, `gif_c_oksijen.gif` dosyalarını sırayla ekle.

## 5. Tür ve etiketler

- Tür: **Puzzle** (aynı)
- Etiketler: `puzzle` etiketini sil (tür olarak zaten seçili). Listede çıkanlardan en fazla 10:
  `co-op`, `multiplayer`, `2-player`, `first-person`, `3d`, `submarine`, `cold-war`, `retro`, `low-poly`

## 6. Yapay zekâ beyanı

**Yes** ve dört kutu (Graphics, Sounds, Text & Dialog, Code) kalsın. Açıklama kutusuna (sayfa Türkçe, eski İngilizce
beyanın çevirisi + ses cümlesi):

```text
Geliştirme sırasında üretken yapay zekâ araçları yardımcı olarak kullanıldı: yapay zekâ kodlama asistanları oyun kodunun ve araçların yazılmasına ve hatalarının giderilmesine yardım etti; bazı dokular, görseller ve ses efektleri yapay zekâ yardımıyla üretildi ya da düzenlendi; oyun içi metinlerin ve el kitabının bazı bölümleri yapay zekâ ile taslak olarak hazırlandı ve ekipçe düzenlendi. Oyun tasarımı, bölüm düzeni, bulmacalar ve son kararlar ekibe aittir. Intro anlatımı yapay zekâ ile üretilmiş sestir; eğitim telsizi sesleri ekibin kendi kaydıdır.
```

Menü resmi ve ikon yapay zekâyla üretildiyse ekle: `Ana menü görseli ve uygulama ikonu yapay zekâ araçlarıyla üretildi.`

Ayrıca kontrol et: ses efektleri paketi `PS1_22k.rar`’ın kaynağı ve lisansı kayıtlı değil. Hazır paketse yapımcısını
açıklamanın Credits bölümüne ekle.

## 7. Diğer alanlar

| Alan | Değer |
|---|---|
| App store links, Özel isim | boş |
| Talimatları indirin & kurun | `<>` düğmesi → [metin/kurulum.html](metin/kurulum.html) dosyasının tamamı → `<>` |
| Topluluk | Yorumlar (aynı) |
| Görünürlük | Herkese açık (aynı) |

## 8. “Meta veriler” sekmesi

Bu sekmeyi görmedim; alan adları doğrulanmadı. Listede bulunanları seç:

| Alan | Değer |
|---|---|
| Ortalama oturum | birkaç dakika (7–10 dk) |
| Dil | Türkçe (yazı), Rusça (ses). **İngilizce seçme.** |
| Girdi | Klavye, Fare |
| Çok oyunculu | çevrimiçi, 2 oyuncu |
| Erişilebilirlik | Altyazı; ayarlanabilir seçenekler (altyazı boyutu, fare hassasiyeti, görüş alanı, kamera sarsıntısı, hareketi azalt). “Configurable controls” varsa **seçme**: tuş atama yok |
| Yapım aracı | Unity |

## Metinde bilerek olmayanlar

- Periskop bir mekanik gibi anlatılmadı (GDD: oynanışı yok); yalnız tuşu yazılı.
- Sistem gereksinimi yazılmadı (ölçülmedi).
- Kol (gamepad) yazılmadı: menüde var, kabinde yok.
