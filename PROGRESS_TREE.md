# İlerleme ağacı — Steam sürümü (Erken Erişim'e kadar)

Kurallar: `AGENTS.md` › *Production order after the jam*. Yol haritası: Steam sunumu (`production/steam-scope/`).
Durum işaretleri: ⬜ yok · 🟫 kaba (gri kutu, son ölçüler) · 🟨 3D bekliyor · 🟩 3D hazır · ✅ bitti (mekanik + 3D, demoya girebilir)

**Kapı 1:** bir odanın mekaniği, o odanın kaba modeli 🟫 olmadan yazılmaz.
**Kapı 2:** bir mekanik, odası ve parçaları 🟩 olmadan ✅ olmaz ve demoya girmez.
Odası olmayan sistemler (ağ, 4 oyuncu, ses, gürültü, hasar) beklemez.

Sahip sütunu: o an kimin üzerinde çalıştığı (aynı anda tek kişi).

## 0. Denizaltı (gövde)

| Parça | Durum | Sahip | Not |
|---|---|---|---|
| Basınç gövdesi, zemin, tavan, kaburgalar | 🟩 1. geçiş | mby | tek kat, iç çap ~5 m, zemin ~4 m; borular, kablo kanalı, kafesli lambalar, EN tabela + RU etiket |
| Odalar arası oval kapaklar (5 adet) | 🟩 1. geçiş | mby | 1,3 × 2,0 m, eşik 0,08 m, hep açık (kapak kanadı iskelede açık durur) |
| Dış gövde (sinematik, menü, dış kamera) | 🟩 2. geçiş | mby | baş camı A: 8 panelli kaburgalı kubbe (2026-12-08), kule, pervane, dümenler, SSN-417 |
| Konuşma boruları ağı (tüm odalar) | 🟩 1. geçiş | mby | kaptan odasında 5 ağızlı pano, her odada bir ağız; borular duvara girer (tavan hattı ayrıca yok) |
| Ortak malzeme kütüphanesi (PS1) | 🟩 | mby | 2026-12-08: sınır kalktı, oda başına 80–100k üçgen; jam `UP_*` malzemeleri ortak kütüphane (değiştirilmez). Eski: 25 malzeme, 512 px; dış gövde 1024 px; etiket + dekor atlası 1024 × 2048 (kural 1024: kullanıcı kararı); nokta filtre; `Assets/Models/SubmarineV2/Materials/` |

## 1–6. Odalar (baştan kıça, tasarım sırası da bu)

| # | Oda | Oda modeli | İstasyonlar (sunumdaki numara) | Mekanik durumu |
|---|---|---|---|---|
| 1 | Kaptan | 🟨 Faz A (2026-12-08): jam kabuğu, duvardan duvara dümen masası (kubbe kapalı), periskop, otopilot, 3D deniz tabanlı harita masası (mayınlar, denizaltı işareti), arıza panosu, ses ölçer, konuşma borusu, yangın istasyonu. **Faz B makro (2026-12-11, mby):** keskin U dümen masası (altı kapalı), otopilot paneli + 20 sn sayaç ekranı, mayın masası ortada ve küçük, arıza panosu duvara sığdı, periskop kapaktan uzak (1,94 m), konuşma borusu dümen yanında, yeni süsler (yedek şalterler, raf, fotoğraf, nöbet çizelgesi, levha), kontrol afişi yatakhanede, kanyon haritası yok, dış görünüş yeni. **Mikro tur 1 (2026-12-11 20:14):** askılık/şapka/dürbün, raf, defter, levha oturtuldu; telefon kaldırıldı; dış gövde kalınlık, kıç dümenleri, güverte örtüsü, detay ve doku düzeltildi (notlar: `production/submarine-v2/MODEL_NOTLARI.md`). **Duvar giydirmesi (2026-12-11):** jam kabiniyle yan yana kontrolde duvarlar boş kaldı; 4 dolap, 2 buat, kablo kanalları, süpürgelik boruları, 2 vana, savaş feneri, derinlik ve yatma saati, pas/kir izleri eklendi | 1 dümen + ön cam · 2 3D harita · 3 arıza panosu · 4 otopilot · 5 konuşma boruları · periskop · pusula | **Sahip (mekanik): turan**, `v0.40-turan_kaptanMekanikleri`. Dümen, kollar, kadranlar, pusula 🟨 yeni gemide çalışıyor, his onayı bekliyor; sırada periskop, ışık şalteri, ses ölçer, arıza panosu lambaları; otopilot, konuşma borusu ve pano düğmeleri karar bekliyor; mayın masası Radar odasını bekliyor. Sahne: yalnız yeni kök nesneler (`HelmSystem`, `Env_UnderwaterWorld`), oda prefab'ı değişmedi. **mby'ye:** dümen, kol, ibre, lamba ve düğme parçaları `SubV2_Perf.cs` birleştirmesinin dışında kalmalı |
| 2 | Radar | 🟨 Faz A: jam dinleme konsolu (raf yanından alındı), tebeşirle Mors tablosu, ABD sonarı, mayın sonarı, yangın istasyonu. **Faz B makro (2026-12-15, mby):** iki yeni raf (sonar kayıt cihazı, yedek lamba dolabı), ödül flaması ve paspaslar yeniden yapıldı, duvar giydirmesi (dolap, buatlar, kablolar, vanalar, çizelge, QUIET levhası, fener, kir izleri), afişler cihazların üstüne kaldı, yangın istasyonu kara tahtadan ayrıldı, ABD alıcısı koridora döndü + kulaklık takımı (notlar: `MODEL_NOTLARI.md`). Mikro tur ayrı yapılacak | 6 radar (jam: frekans + Mors) · 7 mayın işaretleme (sonar) · hidrofon | 6 jam'de var; 7 ⬜; hidrofon 🟨 kodu yazıldı (mby), his ve ses onayı bekliyor; torpido savaşı bu sahneye gelince gerçek temas duyar |
| 3 | Yatakhane | 🟨 Faz A: jam oksijen, iki ranza (4 yatak), dolaplar, telsiz rafı, el kitabı ranzada, ses çarkları, iki fan + şalter, yangın istasyonu. **Faz B makro + mikro (2026-12-15, mby):** iki yeni ABD ranzası, eğik el kitabı rafı, ekip düğmesi + ses çarkları panosu, döner fan şalteri, fan şeritleri, hava kanalları, acil solunum hattı, paspas; istasyonlar ayakta kullanım yüksekliğinde; dört geniş dolap (E ile açılır, içleri kişisel) ve yatak altı botlar yeniden modellendi (2026-12-15); kullanıcı onayı bekliyor (notlar: `MODEL_NOTLARI.md`) | 8 oksijen (2 kişi) · 9 fanlar · 10 ranzalar + el kitabı | 8, 10 jam'de var; 9 ⬜; dolap kapakları 🟨 çalışıyor, his onayı bekliyor |
| 4 | Elektrik | 🟨 Faz A: jam sigorta kutusu, jam dümen kablo dolabı, yangın istasyonu. **Faz B makro + mikro (2026-12-15, mby):** kablo dolabı altlıkla 0,80 m yükseldi, iki ana tablo, kablo tavaları ve inişler, tezgâh + takım panosu, buat, makara, semaver, levhalar, paspaslar; havada duran parça 0; 95.152 üçgen; kullanıcı onayı bekliyor (notlar: `MODEL_NOTLARI.md`, plan: `FAZ_B_ELEKTRIK_PLAN.md`) | 11 sigorta kutusu · 12 dümen kabloları | ikisi de jam'de var |
| 5 | Torpido | 🟨 Faz A: jam joystick, raf + 2 torpido, kol kumandalı vinç, valfli kızak, sancakta eğik kovan, nişangâh, karşı torpido gözetleme ekranı, yangın istasyonu | 13 torpido ateşleme (vinç, kızak, tüp, ızgara) · 14 karşı torpido (joystick) | 14 jam'de var; 13'ün yeni hali ⬜ |
| 6 | Motor · Akü | 🟨 Faz A: dizel + 3 el pompası, yakıt paneli, akü paneli, kıçta tahliye pompası, şaft salmastrası, dizelde iki siren lambası, yangın istasyonu | 15 yakıt hattı · 16 akü renk sırası · 17 dizel ısınması (3 kişi) | hepsi ⬜ |

Odaların 2. geçişi (iç tasarım, 2026-12-07): her odaya dekor eklendi (`production/submarine-v2/IC_TASARIM_PLANI.md`, 61 öğe; ekip eşyaları, Rusça notlu ABD kâğıtları, boru künyeleri), mekanik yok. Odaların 1. geçiş modeli: istasyonlar yerinde ve oyuncunun dokunduğu parçalarıyla (kol, düğme, kadran, pompa) modellendi; mekanik yazılırken ölçü değişirse 3D İSTEKLERİ'ne satır eklenir. Jam istasyon modelleri oda prefab'larında kapalı `Jam_*` kopya olarak duruyor; kodlarının bağlanması ⬜: hangi jam istasyonunun hangi yeni köke gideceği ve modelde eksik pivotlar `production/submarine-v2/JAM_ISTASYON_ESLEME.md`'de.

## Odası olmayan sistemler

| Parça | Durum | Sahip | Not |
|---|---|---|---|
| 4 oyunculu ağ + ana menü lobisi (isim, ms, hazır, sohbet, davet), oyun içi katılım | 🟫 yazılıyor | turan | `v0.35-turan_dortOyuncuLobi`; `SubmarineV2_Test`'e yalnız ağ nesnesi ve yatakhanede 4 doğma noktası eklenir (sahne mby'de, haber verildi) |
| Yakın sesli sohbet (bas-konuş V / açık mikrofon, uzaklık, çelik yankı, konuşan göstergesi, ayarlarda mikrofon) | 🟫 yazılıyor | turan | `v0.36-turan_yakinSesliSohbet`; derleniyor, iki kişilik test ve Steam testi bekliyor; sahne/prefab değişikliği yok |
| Yangın tüpü (taşıma, köpük sıkma, yere bırakma, istasyonda dolma) | 🟫 yazılıyor | turan | `v0.39-turan_yanginTupu`; oyunda ve iki oyuncuyla yerel ağda çalışıyor; ses ve his denemesi bekliyor. Dokunduğu dosyalar: `PF_SubV2_FireStation`, `PF_SubV2_Room03_Yatakhane` (yalnız yangın istasyonu), `SM_PF_SubV2_Room03_Yatakhane_Merged` (içindeki ikinci istasyon çıkarıldı), `SubmarineV2_Test` (+1 ağ nesnesi). **mby'ye:** `SubV2_Perf.cs`'in birleştirme dışı listesine `Extinguisher` ve `Wrench` eklenmeli |

Gemi geneli: 18 sessizlik (4 kişi, gürültü göstergesi) · 19 yangın / su alma — mekanik ⬜, odası beklenmez; modeller (ses ölçer, yangın istasyonları, İngiliz anahtarı, tahliye pompası) 🟨 Faz A.

Faz A (2026-12-08, `v0.34-mby_openToWork`, ikinci geçiş aynı gün: her odada ışık şalteri, bir ana lamba, dört alarm lambası, borular göz hizasında): gemi baştan kıça jam görünüşünde; 🟨 = jam görünüşünde model var, gerçek oda incelemesi (Faz B, kaptandan başlayarak) ve kod bekliyor. Kodun arayacağı parça adları `production/submarine-v2/JAM_ISTASYON_ESLEME.md`'de.

## Haritalar

| Harita | Durum | Not |
|---|---|---|
| Jam haritası → demo haritası + test odası | ⬜ | playtest geri bildirimiyle düzenlenecek |
| Operasyon 1 · Kaçış | ⬜ | jam haritasından geliştirilir, ayrı sahne |
| Operasyon 2 · Av | ⬜ | açılış sinematiği + ana menüde operasyon seçimi |
| Operasyon 3 · Buz Altı | ⬜ | |

## 3D İSTEKLERİ

Mekaniği gri kutuyla yazan kişi buraya bir satır ekler: oda · parça · boyut · oyuncunun dokunduğu noktalar ·
hareketli parçalar · kaç kişi kullanır · referans görsel.

| Tarih | İsteyen | Oda | Parça | Ayrıntı | Durum |
|---|---|---|---|---|---|
| 2026-12-13 | turan | hepsi | Yangın tüpü hortumu (taşırken) | Modeldeki hortum tüpün yanına sabit; taşırken kod aynı çapta (yarıçap 1,15 cm) eğri bir boru çiziyor. İstenirse: kemikli ya da ayrı parça hortum, uçları tüp başı ve ağızlık; hareketli parça hortum + ağızlık; bir oyuncu kullanır | ⬜ |
| 2026-12-13 | turan | Kaptan / dış gövde | Periskopun dış başı | Şu an yalnız `SM_Mast_PeriHead` / `SM_Mast_PeriWindow` var. Gerekli: dönen `Periscope_Head_Train_Pivot` (dikey eksen direğin ortasında, baş ve cam bunun çocuğu) ve camın ortasında ileri bakan boş nesne `Periscope_View_Point`; birleştirme dışında; bir oyuncu kullanır. O güne kadar geçici nesne kullanılacak. Ölçü: bugünkü baş ve camın ölçüsü kalır; oyuncu dokunmaz | ⬜ |
| 2026-12-13 | turan | dış gövde | Pervane pivotu | `SM_PropHub` ve `SM_PropBlade_0..6` için mil ekseninde `Propeller_Pivot` (kanatlar çocuğu, birleştirme dışında); periskoptan bakınca hızla döner. Ölçü: bugünkü pervanenin ölçüsü kalır; oyuncu dokunmaz | ⬜ |

## SATIN ALINACAKLAR

Ücretsiz karşılığı bulunamayan ve satın alınması gereken asset'ler (kullanıcı karar verir).

| Ne | Neden | Bağlantı | Fiyat |
|---|---|---|---|
