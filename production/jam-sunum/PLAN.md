# Jam sunumu — plan (2026-11-29 güncellemesi)

**Çalışma dalı: `v0.26-handbook-sunum`** (`v0.22-autopilot-wheel` üzerinden; `v0.25-main-menu` birleştirilmedi).
İş bu dala commit edilir; push yalnız kullanıcı söyleyince.

Kaynak `index.html`. Teslim: **çalışan bir HTML linki** (video sesli oynamalı). Jam konusu: **Kontrol**.
Oyun adı **Project Silent**, stüdyo **Solark Studio**.

## Kullanıcının verdiği bilgiler

- Sunum **5 dk, en fazla 5:30**. Canlı, **tek kişi** sunar; projektör ve ses var. HTML link yeterli.
- Intro ve outro videolarını **yazılımcılar ekleyecek**; süreleri bilinmiyor. Intro Rusça sesli, Türkçe altyazılı;
  kesilip hızlandırılabileceği **kararlaştırılmadı**.
- Kazanış sonu "başka branch'lerde yapıldı; bu branch push edilince görünüp yerleştirilecek" (aşağıdaki nota bak).
- **Performans sayfası boş** kalacak (yazılımcılar dolduracak).
- **Video kayıtlarını ekip yapacak**; yerleri boş kalacak.

## Ekip

| Ad | Görev (sunumda) |
|---|---|
| Serhat Can Bakır | Ses sanatçımız |
| Sefa Selim Tura | UI/UX ve Game Developer |
| Mahmut Berk Yaman | 3D Artist and Level Designer ("Designe" yazım hatası düzeltildi) |
| Turan Akgün | Main Developer |

`media/ekip_isimli_referans.webp`: kullanıcının isimleri kırmızıyla yazdığı toplu foto (soldan sağa Serhat, Sefa,
Mahmut Berk, Turan). **Yalnız referans, sunuma konmaz.** `media/ekip_1..4.webp` dosyalarının kime ait olduğu
doğrulanmadı: kullanıcıya sorulur, yüzden tahmin edilmez.

## Logo ve ikon (kullanıcı: sunumda kullanılabilir)

| Dosya (`media/`) | Ne | Kaynak |
|---|---|---|
| `ikon.png` (1024×1024) | Oyun ikonu: kızıl zeminde kızıl yıldızlı denizaltı | `Assets/Art/Branding/AppIcon.png` |
| `logo_acilis.png` (1800×760) | Açılış ekranı: Solark Studio logosu, ikon, PROJECT SILENT | `Assets/Art/Branding/Splash.png` |
| `logo_solark.png` (500×500) | Stüdyo logosu (WASD tuşları) | `production/icon-refs/solark_studio.png` |

Üçünde de saydamlık yok; logolar siyah zeminli, açık sayfaya koyu bir kutu içinde konur ya da zemin ayıklanır.
Öneri: kapakta ikon ve oyun adı, ekip sayfasında stüdyo logosu, kapanışta açılış logosu. Ana menü arka plan resmi
`origin/v0.25-main-menu:Assets/Art/MainMenu/T_MenuKeyArt.png` de kullanılabilir (LFS olabilir).

## Akış

Kullanıcının sırası: Kapak → 1 Ekip + toplu foto → intro videosu → 2 Biz ne yaptık (konu, olaylar, konuyu nasıl
kullandık; uygun görsel) → 3 Nasıl başladı nasıl bitti + performans → 4 Gelecek, neden eğlenceli, neden satar →
5 Oyundan çözümler (GIF'li kısa mekanik anlatımı) + oyunun sonu (ölürsek / kazanırsak) → 6 Kapanış →
7 30 sn'lik kaos dolu gerçek oynanış videosu (mümkünse sesli konuşma).

**Önerilen sıra** (söylendi; kullanıcı itiraz etmedi ama onaylamadı): mekanikler ve sonlar "gelecek / neden satar"dan
önce; kaos videosu kapanıştan önce; 16 yerine 4 GIF (oksijen, sonar + torpido, frekans + mors, bir arıza).

| Sayfa (önerilen sıra) | Konuşma süresi | Not |
|---|---|---|
| Kapak | 5 sn | |
| Ekip | 20 sn | |
| *Intro videosu* | video | yazılımcılar |
| Biz ne yaptık | 30 sn | |
| Nasıl oynanır (4 GIF) | 60 sn | **video uzarsa kısalacak bölüm** |
| Oyunun sonu | 15 sn | + *outro videosu* (yazılımcılar) |
| Nereden nereye | 25 sn | `media/konsept_ilk.webp` ↔ aynı açıdan oyun görüntüsü |
| Performans | 20 sn | boş yer |
| Neden eğlenceli, gelecek | 25 sn | |
| *Kaos videosu* | 30 sn | ekip kaydedecek |
| Kapanış | 8 sn | |

Konuşma toplamı 3:48 + kaos 0:30 = 4:18. 5:30 sınırında intro + outro için **72 sn** kalır. Bu daldaki GDD'ye göre
intro ~62 sn; outro bilinmiyor. İkisi 72 sn'yi geçerse mekanik bölümü kısalır ya da intro için karar gerekir
(kayıtta sahne ve repliği birlikte çıkarmak ya da ~1,15 hızlandırmak; altyazı okunurluğu denenmeli).

## Oyun gerçekleri (kaynak: `git show origin/v0.25-main-menu:MAIN_GDD.md`, bu çalışma ağacı eski)

- Oyun ana menüyle açılır; kıç kapı çarkı ve oyun sonları ana menüye döndürür.
- Kaybetme: 4 isabette **BATTIK**; oksijen %100'de **OKSİJEN BİTTİ**; ~6 sn geri sayımla ana menü.
- Kazanış: güvenli sularda yüzeye çıkış. **2026-11-29 08:23 itibarıyla GitHub'da sinematik yalnız plan**
  (`production/cinematics/zafer-finali/`: 4 görsel, çekim planı PDF'i, promptlar; commit `9a3cc0a`); GDD'de ⬜,
  yüzeye çıkış sinyalini dinleyen kod yok. Menüde "GÖREV TAMAMLANDI" satırı hazır. Çalışan sinematik henüz
  push edilmemiş olabilir. Sunumda outro video yeri; o gelene kadar plan görselleri yer tutucu olabilir
  (`git show origin/v0.25-main-menu:production/cinematics/zafer-finali/04_acik_deniz.png`, LFS olabilir).
- Steam hâlâ Valve'ın test uygulaması (480) ile: "satışa hazır" denmez, fiyat/mağaza ima edilmez.
- Performans için ölçülmüş sayı kayıtlı değil: sayı uydurulmaz.

## Sunumun şu anki hâli (2026-11-29, üçüncü tur — kullanıcının yeni düzeni)

- 14 açılım: 1 Ekip, 2 Görsel dil, 3 Çalıntı denizaltı, 4 Kontrol iki kişide, 5 İki kişi neyi kontrol ediyoruz? (basınç,
  frekans → Mors → şifre), 6 Diğer bulmacalar (altı küçük kare), 7 1 dakikalık oynanış videosu (`media/oynanis.mp4`;
  tıklayınca tam ekran açılır, oynat'a basınca başlar, ses ayarlanır, Esc kapatır), 8 İki son (videoda biri, öbürü
  burada), 9 Ana menü, 10 Kabin arayüzü, 11 Ekip terminali / Steam co-op, 12 Co-op'ta performans, 13 Neden eğlenceli +
  geliştirmeye müsaitlik, 14 Teşekkürler. Konuşma 4:13 + video 1:00 = 5:13. Intro açılımı ve 30 sn kaos kaldırıldı.

## Önceki hâl (2026-11-29, ikinci tur)

- `index.html`: 14 açılım + kapak ve arka kapak. Sıra: 1 Ekip (adlar, görevler, iğneli kişisel portreler; toplu foto),
  2 Intro videosu, 3 Kontrol iki kişide (co-op iki kare), 4–7 mekanikler (oksijen ve torpidoda co-op polaroidi),
  8 Üç son (BATTIK / OKSİJEN BİTTİ kartları, kazanış) + outro videosu, 9 Çizimden kabine, 10 UI/UX (boş, işaretli),
  11 Performans (boş, işaretli), 12 Neden eğlenceli + Gelecek, 13 Kaos videosu, 14 Kapanış.
- Portreler (kullanıcı yanıtı): Serhat = `ekip_2` (sunumda başı düzeltilmiş `ekip_2_portre.webp`; toplu fotoğraf da `ekip_toplu_duz.webp`), Sefa = `ekip_1`, Mahmut Berk = `ekip_3`, Turan = `ekip_4`.
- Mekanik sayfaları: tek satır başlık, tek cümle, tek KONTROL satırı; GIF sağ sayfanın tamamında, kırmızı çerçevede,
  kırpılmadan.
- Tuşlar: → / boşluk ileri, ← geri, F tam ekran, V video, **N not penceresi** (`notlar.html`: sayfanın notu, süre,
  sayfa süresi çubuğu, sıradaki sayfa; tuşları sunumu çevirir), **P sunum modu** (adreste `?sunum` de açar; eksik
  görseller "СЕКРЕТНО" damgasıyla gizlenir, dosyası olmayan intro / UI/UX / performans / kaos açılımları atlanır),
  R süreyi sıfırlar. Notlar her yaprağın `data-note` alanında.
- Video yerleri: `media/intro.mp4`, `outro.mp4`, `oynanis.mp4` (tam ekran, sesli). Not penceresinden V ile açılan
  video, sunum penceresine önce bir kez tıklanmış ya da tuşa basılmışsa sesli oynar.
- Ses yerleri (Serhat): `media/ses_sayfa.mp3` (her sayfa çevirişi), `ses_kapak.mp3` (kapak açılışı), `ses_son.mp3`
  (sonlar sayfası). Dosya yoksa sessiz.
- Görsel yerleri: uzantısız ad verilir; `.webp`, `.jpg`, `.png`, `.gif` hangisi varsa o açılır.
- Çevrimdışı yedek: `production/jam-sunum/` klasörünün tamamı (videolarla birlikte) kopyalanıp `index.html`
  çift tıkla açılır.
- **Herkese açık link (kullanıcı onayı 2026-11-29): https://mbyaman.github.io/project-silent/** — kullanıcının GitHub
  hesabında herkese açık `mbyaman/project-silent` deposu (yalnız sunum paketi), GitHub Pages `main` / kök. Güncellemek:
  `paket_yap.py` çalıştır, `~/Downloads/project-silent-sunum/` içeriğini o depoya kopyala, commit (noreply e-posta,
  AI imzası yok) ve push.
- **Tek dosya:** `paket_yap.py` ayrıca `~/Downloads/ProjectSilent_Sunum.html` üretir (16 MB; bütün resimler ve not sayfası
  içine gömülü; çift tıkla açılır, internet ve giriş gerekmez). Seyirci ekranında sayaç/süre/tuş ipucu yok (kullanıcı
  kararı); süre ve sayfa yalnız N not penceresinde.
- **Paylaşım (kullanıcı kararı 2026-11-29): Claude linki değil, düz bir HTML sitesi.** `python production/jam-sunum/paket_yap.py`
  `~/Downloads/project-silent-sunum/` klasörünü ve `.zip`'ini üretir (yalnız kullanılan dosyalar; PNG gömülü bilgileri
  temizlenir; Claude/AI izi yok). Klasör https://app.netlify.com/drop sayfasına sürüklenir (Netlify hesabıyla girilirse
  link kalıcı olur). Eski Claude artifact linki kullanıcı isteğiyle silindi (2026-11-29).
- Önizleme: `.claude/launch.json` › `jam-sunum` (port 8417).

## Ekibin çekeceği kareler (oyundan ekran görüntüsü, `media/` içine)

| Dosya | Ne | Sayfa |
|---|---|---|
| `coop_kabin` | Kıçtan bakış: iki oyuncu aynı karede, biri dümende biri sonarda | 3 |
| `coop_tarif` | Sonardaki oyuncu, joystikteki arkadaşına dönmüş; karakteri görünür | 3 |
| `coop_oksijen` | İki oyuncu iki pompada yan yana, kollar basılı | 4 |
| `coop_torpido` | Joystikteki oyuncunun omzunun üstünden sonardaki arkadaşı | 6 |
| `son_battik` | BATTIK ekranı | 8 |
| `son_oksijen` | OKSİJEN BİTTİ ekranı | 8 |
| `ui_ana_menu`, `ui_oyun_ici` | Ana menü ve oyun içi arayüz (Sefa) | 10 |

## Yapılacaklar

- Ekip: yukarıdaki kareler, üç video, üç ses, UI/UX sol sayfasının metni, performans sayfası.
- Kullanıcıya sorulacak: kazanış sinematiği nerede.
- Konuşma toplamı ≈3:29 + kaos 0:30; intro + outro için ≈91 sn kalır (5:30 sınırı).
