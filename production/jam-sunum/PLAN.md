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

## Sunumun şu anki hâli (2026-11-29 08:44)

- `index.html` önerilen sırayla tamamlandı: 13 açılım + kapak ve arka kapak. Kapak (ikon), 1 Ekip (adlar ve görevler
  soldan sağa, `logo_solark.png`, toplu foto), 2 Intro (video yeri), 3 Biz ne yaptık (Kontrol; görsel yeri
  `media/iki_oyuncu.jpg`), 4–7 mekanikler (oksijen, radyo-sonar, karşı torpido, dümen elektriği; her biri bir GIF),
  8 Üç son (BATTIK, OKSİJEN BİTTİ, kazanış "hazırlanıyor") + outro video yeri, 9 Nereden nereye (konsept ↔ `kamara.gif`),
  10 Performans (iki sayfa boş, işaretli), 11 Neden eğlenceli + Gelecek (yalnız GDD'deki ⬜ işler), 12 Kaos video yeri,
  13 Kapanış (`logo_acilis.png`).
- Video yerleri: `media/intro.mp4`, `media/outro.mp4`, `media/oynanis.mp4`. Dosya varsa sayfaya gelince tam ekran ve
  sesli oynar (sayfa çevirme tuşunun içinde başlar), bitince kapanır; ileri tuşu videoyu geçer, V tekrar oynatır.
  Dosya yoksa sayfada "BURAYA VİDEO GELECEK" ve dosya adı görünür. Sahte bir test klibiyle denendi, klip silindi.
- GIF'ler kırpılmadan, iki yanı film şeridi olan çerçevede durur (kullanıcı: GIF yazıları çerçeveden taşıyordu).
- Sol altta geçen süre (ilk sayfa çevrilince başlar, 5:00'ten sonra kırmızı) / 5:30; sağ altta sayfa ve planlanan
  konuşma süresi.
- `media/ekip_1..4.webp` kullanılmadı (kime ait oldukları yanıtlanmadı). `gecici_*.jpg` ve `direksiyon.gif` artık
  sunumda yok.
- Önizleme: `.claude/launch.json` › `jam-sunum` (port 8417).
- Yayın: özel artifact https://claude.ai/artifact/93wHXeUWeCyU6DrmnwsbCZ hâlâ sürüm 1 (eski sunum); bu sürüm
  yayınlanmadı. Güncellemeden önce okunur; paylaşımı sayfa sahibi Share menüsünden açar. Sınır: dosya başına 15 MB,
  bir yayında toplam 64 MB (videolar buna göre sıkıştırılır).
- Tek dosya sürümü `Downloads/ProjectSilent_Sunum.html` eski; üreten script yeniden yazılmadı.

## Yapılacaklar

- Ekip: `media/intro.mp4`, `outro.mp4`, `oynanis.mp4`, `media/iki_oyuncu.jpg` dosyalarını koymak; performans sayfası.
- Kullanıcıya sorulacak: `ekip_1..4.webp` kim; kazanış sinematiği nerede; yeni sürüm artifact'e yayınlansın mı.
- Intro + outro 72 sn'yi geçerse mekanik bölümü kısalır ya da intro için karar gerekir.
