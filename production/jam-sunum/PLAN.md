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

## Sunumun şu anki hâli

- `index.html`: kırmızı "ЛИЧНОЕ ДЕЛО" dosyası, 1440x810 açılımlar, referans sunumun arka planları
  (`arkaplan_kes.py`; kaynak `Downloads/Project Silent - Afis.pptx`). Ok / boşluk / Enter / PageDown (sunum
  kumandası) ile sayfa, F tam ekran. Sayfalar: ekip (isimler boş), görev, dümen (GIF), oksijen ve radyo-sonar
  (geçici görsel), son. Mekanik sayfa kalıbı: etiket, başlık, tek cümle, AMAÇ / KONTROL / RİSK.
- GIF'ler hazır: `Assets/Models/CrewManual/Source~/gifs/` (16 dosya, bu dalda commit edildi); `media/` içine kopyalanacak.
  Bir kısmı kayıt için ayarlanarak çekildi (normal oynanış değil). `cikis.gif` eski davranışı (oyun kapanır) anlatır.
- Önizleme: `.claude/launch.json` › `jam-sunum` (port 8417).
- Yayın: özel artifact https://claude.ai/artifact/93wHXeUWeCyU6DrmnwsbCZ (sürüm 1). Güncellemeden önce okunur;
  paylaşımı sayfa sahibi Share menüsünden açar. Karşı tarafın giriş yapmadan açıp açamadığı doğrulanmadı.
  Sınır: dosya başına 15 MB, bir yayında toplam 64 MB (videolar buna göre sıkıştırılır).
- Tek dosya sürümü `Downloads/ProjectSilent_Sunum.html`; üreten script eski oturumun geçici klasöründeydi,
  yeniden yazılıp bu klasöre konmalı.

## Yapılacaklar

- Ekip adları ve görevleri; "Biz ne yaptık", "Nereden nereye", mekanik, sonlar, gelecek, kapanış sayfaları.
- Üç video yeri (`media/intro.mp4`, `media/outro.mp4`, `media/oynanis.mp4`): dosya konunca oynar, yoksa
  "BURAYA ... GELECEK" yer tutucusu görünür. Oynatma sayfa çevirme tuşunun içinde başlatılır, yoksa tarayıcı sesi keser.
- Performans: boş, işaretli yer.
- "Biz ne yaptık" görseli: kabinde iki oyuncunun iki istasyonda göründüğü oyun içi görüntü.
