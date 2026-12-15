# Faz B — Yatakhane (oda 3, КУБРИК) makro/mikro planı (TASLAK)

Tarih: 2026-12-15 · Yazan: level-designer (Claude Code) · Dal: `v0.41-mby_radarPhaseB` · Durum: **uygulandı (2026-12-15, `v0.42-mby_yatakhanePhaseB`), önerilen varsayılanlarla; kablo tavaları (C5) ve komşu oda plakası (B5) yapılmadı**
Girdi: brief'teki Unity ölçüleri (2026-12-15), 8 resim `production/submarine-v2/oda3_onizleme/r3_*.png`, `FAZ_B_RADAR_YERLESIM.md`
(biçim), `MODEL_NOTLARI.md`, `PROGRESS_TREE.md` satır 3, `gemi.html` (`oksijen`, `fan`, `elkitabi`), `MAIN_GDD.md` (oksijen, fan, dekor).

**Kapsam:** yalnız plan. Unity/Blender'a dokunulmadı. Mekanik eklenmez, ❓ AÇIK soru kapatılmaz (§9'da varsayılanla sorulur).
**Eksenler (Unity, metre):** x enine (iskele −, sancak +), y yukarı, z boyuna (baş +). Oda z 1.40 (kıç perde, ELECTRICAL) .. 7.40
(baş perde, RADAR/SONAR), duvarlar x ±2.06, zemin y 0. Zemin ≈ 4.12 × 6.00 = 24.7 m². Konumlar **sınır kutusu**dur.
**Toolkit notu:** gezegen çerçevesi, asset whitelist ve demo kütüphanesi burada geçmez (gemi Blender'da `UP_*` ile kurulur). Geçenler:
hiçbir şey havada durmaz, hiçbir şey başka bir şeyin içine girmez; her öğenin "kim koydu, ne yapıyordu" cevabı vardır; yol ≥ 1.4,
istasyon önü ≥ 1.2, kapak yolları |x| ≤ 0.8 ve 1 m derin (kıç z 1.40..2.40, baş z 6.40..7.40), y 2.0'a kadar boş.
**Tür etiketleri:** **MEKANİK** (kod bağlı ya da bağlanacak; kullanıcı kuralı 2026-12-15: **küçük boşta hareketi olur**, oyuncu onu
süsten ayırsın), **GÖSTERGE** (bilgi verir), **SÜS** (statik; **asla kıpırdamaz**).

---

> **Kullanıcı kararı 2026-12-15 — göz hizası:** bu odadaki her kullanılan parça baştan ayakta kullanım yüksekliğinde yapılır: ekran/gösterge ortası 1,40–1,55 m, düğme/kol 1,05–1,30 m, 0,90 m altında kullanılan parça yok. Odadaki iki yangın istasyonu da +0,30 m yükselir. Aşağıdaki sayılarla çelişirse bu kural geçerlidir.

## 1. Geçişler

| Geçiş | Bu odada |
|---|---|
| 1 Niyet | Oyunun başladığı oda. Dört kişi ranzaların önünde uyanır, el kitabına ve kontrol afişine bakar, ayarları yapar. Sonra oda iki işe döner: iki oyuncu oksijeni birlikte boşaltır, biri sessizlikte fanları kapatır. Duygu: "dar, sıcak, uyuyan adamların kokusu; Amerikan ranzaları, Sovyet kiracılar". |
| 2 Balon | Kıç kapak → [iki ranza ‖ uyanış] → [yangın ist. · oksijen (iskele) ‖ dolaplar · fan + ışık şalteri (sancak)] → [telsiz rafı · konuşma borusu · ilk yardım · kontrol afişi] → [ayar çarkları + davet düğmesi] → baş kapak. Fanlar tavanda kıç uçta. |
| 3 Greybox | Kapsül 1.75 × 0.5 (r 0.25). Sayılar §8'de. |
| 4 Deneme | §10. |
| 5 Sanat | Jam görünüşü; yeni parçalar jam kabini ayrıntısında (pah, cıvata, gerçek 3D yazı). ABD etiketleri, üstlerinde yarısı kalkmış Rusça bant. |
| 6 Dekor | §4. |
| 7 Işık | Yeni Light yok. Ranza okuma lambaları yalnız emisyon (beyaz-sıcak). Yeni kırmızı/sarı lamba yok (oksijen ve torpido alarmıyla karışmasın). |

**Tempo:** baş kapaktan girince göz önce iskeledeki oksijen panosuna (ibre + LED çubuk) gider; tavandaki fan ızgaraları ve dönen
kanatlar yolun sonunu, ELECTRICAL kapağını çerçeveler.

---

## 2. Kimlik ve sahneler

**Kimlik:** Amerikan mürettebatın kubriği; Sovyet ekip ranzalara yerleşmiş, Amerikalıların eşyası üstüne kendininkini bantlamış.

| Sahne | Dayanak | Ne yapılıyor | Parçalar |
|---|---|---|---|
| Y1 Uyanış | iki ranza | uyanmak, el kitabını açmak | ranzalar, perdeler (toplanmış), okuma lambaları, el kitabı, isim kartları + Rusça bant, sandıklar, botlar (8–10) |
| Y2 Oksijen | iskele oksijen panosu | iki pompayı birlikte basılı tutmak | pano, NO SMOKING, JOE QUITS, nervürlü paspas, "КИСЛОРОД" bandı (5) |
| Y3 Havalandırma | tavan fanları + şalter | sessizlikte fanı kapatmak | 2 fan, kanal + 2 menfez, kâğıt şerit göstergeleri, şalter + "ВЕНТИЛЯЦИЯ" bandı (6) |
| Y4 Kişisel eşya | sancak dolapları | Amerikalıların eşyası, Sovyetlerin üstüne yapıştırdıkları | 6 dolap, bayrak, fotoğraflar, üstüne bantlanmış Sovyet kartpostalı, isim bandı, askılı ceket (6) |
| Y5 Telsiz köşesi | sancak telsiz rafı | eğitim telsizi, boru ile haberleşme | R-48 telsiz, konuşma borusu, ilk yardım, bardak altlıklı çay bardağı (podstakannik) (4) |
| Y6 Kurallar ve ayarlar | baş perde + sancak ön köşe | ayarlar, davet, kontrol afişi | ayar çarkları + etiketler, davet düğmesi, QUIET! MEN SLEEPING + "ТИХО, СПЯТ", kontrol afişi (5) |

---

## 3. Resimlerde ne yanlış / zayıf

| Resim | Bulgu |
|---|---|
| `r3_aft` (kıça) | Fanlar tavanda kıç uçta, ama oda boyunca hava kanalı yok: fanlar "nereye hava veriyor" okunmuyor. Üst duvarlar (krem borunun üstü) ve tavan çıplak. Sancak alt ranza şiltesi **pas kahverengi**. Sancak ranza ön direğinin tepesinde beyaz lamba. Yürüme şeridi düz gri, paspas yok. "VENT FANS" kutusu ışık şalterinin yanında, ikisi neredeyse aynı (karışır). |
| `r3_fore` (başa) | İskele ön köşede açık kapak kanadı oksijen panosuna çok yakın (aralık NOT ASSESSED). Sağda ayar çarkları + telsiz rafı + konuşma borusu + ilk yardım + afiş tek köşede: oda başında kalabalık, ortası boş. Yine ranza direğinde lamba. |
| `r3_stbd` | Ayar çarkları etiketsiz: vana gibi okunuyor. İlk yardım, boru ızgarası, şalter kutuları duvarda dağınık, bağ yok. Alt ranzada açık büyük kitap (`Jam_Operating_Manual`) ve el kitabı üst üste; kitap ranzaya göre iri, tahta gibi. Dolap ile ranza arası 0. Üst duvar (y > 2.0) boş. |
| `r3_port` | **Yangın istasyonu ranzanın ayak ucuna yapışık** (bunk ucu ~3.80, pano 3.84); öbür yanında oksijen alarm lambası ve çerçeve şeridi. Ranza üstü duvar boş. Sandıklar iyi. |
| `r3_floor` | Yalnız gri şerit + muayene kapağı. Kir, iz, paspas yok. Yan zeminler boş. |
| `r3_fore_bulkhead` | Davet düğmesi ve "invite" tebeşir yazısı aynı siyah plakada (yazı plakanın üstünde, içinde değil; z-fight mikro turda bakılır). Üç çark perdeye tek tek, plakasız, etiketsiz; alt çark telsiz rafının ucuna 0.1 m kadar yakın (el çarpar). Üstteki çerçeveli levha kesik görünüyor (ne olduğu NOT ASSESSED). |
| `r3_port_fire_bunk` | Yangın panosu bir yanda ranza direğine, öbür yanda gövde çerçeve şeridine değiyor: **iki yandan sıkışık**. Alt ranza şiltesinin üstünde beyaz çarşaf kalıp gibi duruyor, yatağa oturmuyor. |
| `r3_stbd_bunk_top` | Okuma lambasının **ayağı şiltenin içine giriyor**; beyaz battaniye **yan korkuluktan geçiyor**; iki yastık/battaniye üst üste giriyor. Lamba ranza direğinin tepesine konmuş, kelepçesi yok. |

---

## 4. Makro liste

Karar: **KALIR / TAŞI / KALDIR / YENİDEN YAP / EKLE.** Kökler `COL_*` çocuklarıyla taşınır; odada birleşik mesh varsa taşımadan sonra
yeniden birleştirilir (commit 5024012 yöntemi). Ranza ve fan ölçüleri brief'te yok: **önce döküm** (§7 adım 0).

### 4.1 İskele duvarı

| # | Öğe | Karar | Hedef (x / y / z) | Neden | Tür |
|---|---|---|---|---|---|
| P1 | `Jam_Decor_BunkBed` (iskele) | **YENİDEN YAP** (soru 1) | x −2.04..−1.10, y 0..1.75, **z 1.45..3.50** (2.05 m) | jam ranzası ~2.35 m; ABD rafı 1.93 m yatak + çerçeve. 0.30 kazanılır, yangın istasyonu nefes alır. GDD'deki tarif (iki kat, merdiven, korkuluk, torba) korunur | SÜS (doğma yeri) |
| P2 | `FireStation` | **TAŞI** | x −2.06..−1.85, y 0.55..1.55, **z 3.72..4.24** | ranzaya 0.22, oksijen tabanına 0.25. P1 yapılmazsa: z 3.88..4.40 (0.08 / 0.09), soru 2 | MEKANİK |
| P3 | NO SMOKING + JOE QUITS | **TAŞI** (P2 ile) | panonun üstü, y ≥ 1.62, z P2 ile aynı ortada | panoyla birlikte okunur | SÜS |
| P4 | `Jam_Oxygen_Station` | **KALIR** + bant | x −1.99..−1.49, z 4.49..6.91 | 2 kişilik ana iş. Başlığa "КИСЛОРОД" bandı | MEKANİK |
| P5 | Kafesli sarı lamba (iskele) | **soru 10** (varsayılan: eklenmez) | eklenirse x −2.06..−1.94, ranza üstü, z 2.40..2.60, krem borunun **altında** | GDD'deki üç lamba jam kabini için; burada torpido alarm lambalarına benzer | SÜS |
| P6 | `DEC_Y_W_NetP` | **EKLE** | file raf, içinde katlı tulum ve terlik; x −2.06..−1.92, y 1.78..1.98, z 1.70..2.40 | ranza üstü boş duvar; üst kat yolcusunun eşyası | SÜS |

### 4.2 Sancak duvarı

| # | Öğe | Karar | Hedef | Neden | Tür |
|---|---|---|---|---|---|
| S1 | `Jam_Decor_BunkBed_2` | **YENİDEN YAP** (P1 ile aynı aile, ayna değil) | x 1.10..2.04, y 0..1.75, z 1.45..3.50 | alt şilte kahverengi; battaniye korkuluktan geçiyor; yastıklar iç içe; lamba şiltede. Alt yatak gri-mavi yün battaniye (çeşit), üst yeşil | SÜS (doğma yeri) |
| S2 | Okuma lambası (direk üstündeki) | **YENİDEN YAP** + **TAŞI** | her yatağa bir küçük kelepçeli lamba, ranza iç çerçevesine kelepçe, baş ucunda (kıç uç), y yatak + 0.35 | şilteye giren ayak gider; lamba çerçeveye tutunur (Mount). Emisyon, Light yok | SÜS |
| S3 | `Jam_Decor_Lockers` | **KALIR**; P1/S1 kısalırsa **TAŞI** z −0.10 | x ..2.06, z 3.68..5.02 | ranza ile 0.18 boşluk, ceket askısı oraya (S4) | SÜS |
| S4 | `DEC_Y_W_JacketHook` + ceket (Hang) | **EKLE** | kanca x 2.00..2.06, y 1.62..1.70, z 3.56..3.62; ceket x 1.92..2.06, y 0.95..1.66, z 3.52..3.66 | dolap–ranza arası; WORKLOG'da silinen `DEC_Y_Jacket`'in yeni, çakışmasız yeri | SÜS |
| S5 | `ST09_FanSwitch` (= resimdeki "VENT FANS" kutusu, z 5.44, kanıt: WORKLOG) | **KALIR**, **YENİDEN YAP** (görünüm) | x 1.92..2.06, y 1.10..1.60, z 5.20..5.45 | ışık şalterinden ayrılsın: döner kollu şalter, yeşil pilot lamba, ABD "VENT FANS · SUPPLY/EXHAUST" + bant "ВЕНТИЛЯЦИЯ". Brief'te ayrı "VENT FANS" kutusu varsa ikisinden biri **KALDIR** (soru 3) | MEKANİK |
| S6 | `LightSwitch` | **KALIR** | z 5.60..5.80 | S5 ile 0.15 aralık, z 5.9'da çerçeve | MEKANİK |
| S7 | `Jam_TwoWayRadio` (R-48, jam'de eğitim telsizi `TwoWayRadio`: `TutorialSetup`, `DefeatStage`) | **KALIR**, parça adlarına dokunulmaz | x 1.47..2.01, z 5.99..6.97 | jam kodu kökü adla bulur; SubV2 bağlantısı NOT ASSESSED | MEKANİK |
| S8 | `DEC_Y_W_TeaGlass` | **EKLE** | podstakannikli çay bardağı, raf üstü (Stack), x 1.85..1.93, z 6.80..6.88 | Sovyet nöbetçinin bardağı; telsize ve çarka değmez | SÜS |
| S9 | Kafesli lamba (telsiz üstü) | **soru 10** | P5 ile aynı kural; z 6.40..6.60 | | SÜS |
| S10 | `TalkTube`, `FirstAid`, `Jam_Decor_ControlsPoster`, `WallOxygen`, `Jam_Decor_WallBerth`, 4 torpido alarm lambası | **KALIR** | yerinde | afiş (z 6.88..7.36) ile raf (≤ 6.97) y'de ayrı mı: mikro 6 | MEKANİK / SÜS / GÖSTERGE |

### 4.3 Perdeler

| # | Öğe | Karar | Hedef | Neden | Tür |
|---|---|---|---|---|---|
| B1 | `Jam_Cabin_Settings` (sahne kökü `Cabin_Settings`) | **KALIR** + **EKLE** plaka | 3 çarkın arkasına tek pirinç plaka x 0.82..1.78, y yerinde; her çarkın altına 3D etiket ("MASTER", "VOICE", "SFX" — gerçek adlar kodda, NOT ASSESSED) + bant | etiketsiz çark vana gibi okunuyor. Alt çark telsiz rafından en az 0.15 uzak olmalı; değilse çark y +0.10 | MEKANİK |
| B2 | `Jam_Chalk_Invite` + davet düğmesi (`Crew_Button`) | **KALIR** | düğme plakasında; tebeşir plakanın yüzünde +0.001 | brief'teki çakışma resimde plaka üstünde okunuyor; içine girme mikro turda ölçülür | MEKANİK |
| B3 | QUIET! MEN SLEEPING | **KALIR** + bant "ТИХО, СПЯТ" | yerinde | kimlik | SÜS |
| B4 | Kıç perde: takvim (x 0.72..1.02), nöbet çizelgesi (x −1.10..−0.74) | **KALIR** | yerinde (WORKLOG) | | SÜS |
| B5 | `DEC_Y_W_RoomPlate` | **EKLE** (komşu odalarda) | "CREW BERTHING" + bant "КУБРИК", radar odası kıç perdesi ile elektrik odası baş perdesinin **kapak üstüne** (bu odanın kapak üstlerinde ELECTRICAL ve RADAR/SONAR plakaları zaten var) | oda adı kapıdan girerken okunsun; o odaların sahibine haber verilir | SÜS |

### 4.4 Tavan ve üst duvar

| # | Öğe | Karar | Hedef | Neden | Tür |
|---|---|---|---|---|---|
| C1 | `ST09_Fan` ×2 | **KALIR**; kanat ayrı pivot | yerinde (kıç uç tavan) | dönen kanat = boşta hareket | MEKANİK |
| C2 | `ST09_Fan_Telltale` ×2 | **EKLE** | her ızgaraya 2 kâğıt şerit, 0.03 × 0.15 | fan açıkken dalgalanır, kapalıyken sarkar: "fan açık mı" uzaktan okunur (soru 6) | GÖSTERGE |
| C3 | `DEC_Y_W_Duct` | **EKLE** | iki kol: her fandan bir dikdörtgen kanal 0.25 × 0.15, tavan ortasının **iki yanında** (x ≈ ±0.55, tavan lambası ortada kalır), z ≈ 2.2..5.8, alt yüzü y ≥ 2.20; kol başına 1 menfez | fanların havası gemiye gidiyor. Lamba, renkli tavan boruları ve tavan eğrisi NOT ASSESSED | SÜS |
| C4 | `DEC_Y_W_EABManifold` | **EKLE** | acil solunum hattı: boru Ø 0.03 + 4 hızlı bağlantı ağzı, "EAB" etiket; iskele, krem borunun **üstünde** (y adım 0'da), z 4.6..6.8 | ABD denizaltısı her bölmede vardır; oksijenle aynı hikâye. Vana volanı yok | SÜS |
| C5 | `DEC_Y_W_CableTray` ×2 | **EKLE** | iki duvar, krem borunun üstündeki boş şerit, tam boy | jam yoğunluğu | SÜS |

### 4.5 Zemin

| # | Öğe | Karar | Hedef | Neden | Tür |
|---|---|---|---|---|---|
| F1 | `DEC_Y_Mat_Oxygen` | **EKLE** (radar paspas modeli) | x −1.45..−0.45, y 0..0.016, z 4.70..6.70 | iki pompacının yeri. Muayene kapağı x ≈ −0.55'ten başlıyor gibi (resim `r3_floor`): binerse yedek x −1.45..−0.62 | GÖSTERGE |
| F2 | `DEC_Y_Boots` ×2 çift | **EKLE** | ranza altları, x ≤ −1.15 ve ≥ 1.15, z 2.6..2.9 (Deck) | kim koydu: uyuyanlar | SÜS |
| F3 | `DEC_Y_W_FloorScuffs` | **EKLE** | yol boyunca, ranza önleri ve oksijen önü koyu | decal, gölge yok | SÜS |
| F4 | Muayene kapağı | **KALIR** | gövde mesh'i | paspas ona binmez | SÜS |

### 4.6 Dolap katmanı (Y4) ve ranza ayrıntısı

- `DEC_Y_W_LockerSoviet`: bir dolabın Amerikan fotoğrafının üstüne bantlı Sovyet kartpostalı; bir isim plakasının üstüne bant "СОКОЛОВ".
- Ranza isim kartları: ABD künye kartı + üstünde Rusça bant (4 adet). Perde rayı ve toplanmış perdeler (kıç uçta, 0.20 bant).
- **Yasak** (radar §4.5 gibi): süs çark/vana volanı (ayar çarklarıyla karışır), yeni kırmızı/sarı lamba, ibreli kadran, süs şalter kutusu.

---

## 5. MEKANİK mi SÜS mü (boşta hareket önerisi)

| Öğe | Tür | Boşta hareket (öneri; kodu kimin yazacağı soru 7) |
|---|---|---|
Kural: durum bildiren ışık ve ibreler (oksijen LED'i, CHARGE çubuğu, telsiz çağrı lambası) boşta **kıpırdatılmaz**: yanlış sinyal
verir. Boşta hareket durum taşımayan bir parçadadır (künye, zincir, kablo, şerit).

| Öğe | Tür | Boşta hareket (öneri) |
|---|---|---|
| Oksijen istasyonu | MEKANİK | pompa kollarındaki künye etiketleri gemi salınımıyla sallanır. Jam'de başka hareket varsa KALIR (NOT ASSESSED) |
| Fanlar + şalter | MEKANİK | açıkken kanat döner, şeritler dalgalanır; kapatınca kanat 2 sn'de durur |
| El kitabı (`Decor_CrewManual`, `CrewHandbook`) | MEKANİK | ayraç şeridi hafif sallanır |
| Yangın istasyonu | MEKANİK | tüpün emniyet pimi zinciri sallanır |
| Konuşma borusu | MEKANİK | kapağın zinciri sallanır |
| Işık şalteri | MEKANİK | kolundaki künye sallanır |
| Ayar çarkları + davet düğmesi | MEKANİK | çarklara asılı küçük karton etiketler sallanır |
| R-48 telsiz | MEKANİK | sarmal mikrofon kablosu hafif sallanır |
| Ranzalar, dolaplar, sandıklar, lambalar, levhalar, kanal, EAB | SÜS | **hiç** (GDD titreyen kafesli lambalar hariç: o GDD kuralı) |
| `Jam_Operating_Manual` | SÜS? | `.cs`'te adı yok; prefab referansı NOT ASSESSED (soru 5) |
| Fan şeritleri, oksijen paspası | GÖSTERGE | şerit fanla birlikte; paspas hiç |

Her hareketli parça adlı bir pivotla gelir ve statik birleştirmeye girmez (`SubV2_Perf` atlama listesi).

---

## 6. 3D istekleri (mby)

| # | Parça | Ölçü | Dokunma noktası | Hareketli parça | Oyuncu |
|---|---|---|---|---|---|
| 1 | ABD ranza seti ×2 (2 kat, 4 yatak) | 2.05 × 0.94 × 1.75; yatak 1.93 × 0.76; korkuluk, merdiven, perde rayı, toplanmış perde, kelepçeli okuma lambası, isim kartı yuvası | yok (doğma yeri) | yok | 4 |
| 2 | Battaniye/yastık seti | yeşil + gri-mavi yün, katlı ve açık; şilte üstüne oturur, korkuluğun **içinde** kalır | — | — | — |
| 3 | Fan şalteri `ST09_FanSwitch` | 0.14 × 0.50 × 0.25 kutu; döner kol Ø 0.06 | kol | `ST09_FanSwitch_Lever_Pivot` (2 konum, 90°), `_Pilot_Lens` | 1 |
| 4 | Fan kanadı + şeritler | ızgara içi kanat; şerit 0.03 × 0.15 | — | `ST09_Fan_Blade_Pivot` ×2, `ST09_Fan_Telltale_*` | — |
| 5 | Kanal + 2 menfez | 0.30 × 0.18 × ~4.0 | — | — | — |
| 6 | EAB hattı | Ø 0.03 × 2.2, 4 ağız | — | — | — |
| 7 | Ayar plakası + 3 etiket | 0.96 × ~0.6 × 0.01 | çarklar (var) | çarklar (var) | 1 |
| 8 | Küçükler | çay bardağı, botlar, file raf, ceket + kanca, oda plakası, Rusça bant seti | — | — | — |

---

## 7. Yarın için sıra (jam hızı)

**Adım 0 (20 dk):** oda dökümü (sınır kutuları): ranzalar, fanlar, `ST09_FanSwitch`, kapak kanadı, muayene kapağı, çerçeveler, turan'ın 4 doğma
noktası, tavan yüksekliği ve tavan lambası, krem duvar borusunun y bandı ve kelepçeleri, tris. §10'daki NOT ASSESSED'ler kapanır; bir sayı tutmazsa en yakın boşluğa kayar.

**Makro (≈ 5 sa):**
1. Ranza seti Blender + yerleştirme, eski iki ranzanın yerine (P1, S1, S2, isim kartları, perdeler; 3D #1–2) — 2 sa
2. Yangın istasyonu + iki levha (P2, P3), dolap kayması + ceket (S3, S4) — 20 dk
3. Fan şalteri, kanat pivotu, şeritler (S5, C1, C2; 3D #3–4) — 45 dk
4. Ayar plakası ve etiketler (B1), QUIET bandı (B3) — 30 dk
5. Kanal, EAB, kablo tavaları (C3–C5); soru 10'a göre lambalar — 40 dk
6. Küçükler: paspas, botlar, zemin izi, file raf, çay bardağı, dolap katmanı, Rusça bant seti (F1–F3, P6, S8, §4.6) — 35 dk
7. Birleştir, 5 resim (2 uç, 2 duvar, üst), yürüyüş — 15 dk
(B5 komşu odalardadır: o odaların sahibine bırakılır.)

**Mikro (≈ 2 sa)** — ayrı tur:
1. Şilte/battaniye/yastık: hiçbiri korkuluğa ya da birbirine girmez (≤ 0.02).
2. Okuma lambaları: kelepçe çerçeveye oturur, ayak şilteye girmez.
3. El kitabı yatağa oturur; `Jam_Operating_Manual` küçülmez (ölçek tekdüze), yeri soru 5'e göre.
4. "invite" tebeşiri: plaka yüzünde, z-fight yok.
5. Yangın panosu kenarı çerçeve şeridine değmez (≥ 0.02).
6. Kontrol afişi ↔ telsiz rafı ↔ ilk yardım: üst üste binme yok.
7. Oksijen alarm kafesi ↔ JOE QUITS levhası arası.
8. Bütün Rusça bantlar: yarısı kalkmış kıvrım, 0.5 mm kalınlık, z-fight yok.
9. Paspas köşeleri ve zemin dikişleri (y +0.001).
10. Yan yana: jam kabiniyle ayrıntı karşılaştırması (kullanıcı kuralı).

**Toplam ≈ 7.5 sa** (≤ 8). Zaman kısalırsa ilk düşenler: EAB (C4), kablo tavaları (C5), dolap katmanı (4.6).

---

## 8. Açıklık kontrolleri (sayılar)

Kapsül r 0.25. y 0..1.75. Plan sınır kutularından.

| # | Yer | Arasında | Açıklık | Eşik | Sonuç |
|---|---|---|---|---|---|
| 1 | Kıç kapak yolu \|x\| ≤ 0.8, z 1.40..2.40 | ranzalar ±1.10 | boş | boş | GEÇER |
| 2 | z 1.45..3.50 | ranza ↔ ranza | 2.20 (bugün 2.09) | 1.4 | GEÇER |
| 3 | z 3.72..4.24 | yangın −1.85 ↔ dolap (önü, NOT ASSESSED ≈ 1.51) | ≈ 3.36 | 1.4 | GEÇER |
| 4 | z 4.49..5.02 | oksijen −1.49 ↔ dolap ≈ 1.51 | 3.00 | 1.4 | GEÇER |
| 5 | z 5.20..5.80 | oksijen −1.49 ↔ şalterler 1.92 | 3.41 | 1.4 | GEÇER |
| 6 | z 5.99..6.91 (**en dar sabit**) | oksijen −1.49 ↔ telsiz rafı 1.47 | 2.96 (ölçülen 2.9) | 1.4 | GEÇER |
| 7 | Baş kapak yolu \|x\| ≤ 0.8, z 6.40..7.40 | oksijen −1.49, raf 1.47, ayar plakası x ≥ 0.82 (perdede) | boş | boş | GEÇER (kanat NOT ASSESSED) |
| 8 | Oksijen önü | −1.49 → −0.29 | 1.20, karşı engel dolap/raf | 1.2 | GEÇER |
| 9 | **2 pompacı + 1 fancı aynı anda** | oksijen alanı ≤ −0.29 ↔ şalter alanı ≥ 0.72 (z 5.20..5.80) | **1.01** | 1.4 | **SINIRDA**: dördüncü oyuncu geçerken omuz değer. Kabul önerilir (an kısa); değilse şalter z 5.20'de kalır ve pompacılar z 4.6..5.1 / 6.0..6.8 aralığında durur, o zaman geçiş açılır (soru 4) |
| 10 | Telsiz önü | 1.47 → 0.27 | oksijen alanı −0.29: 0.56 | 1.4 (ikisi birlikte) | SINIRDA; telsiz yalnız eğitimde, oksijen eğitimde tehlikeye çıkmaz (GDD): kabul |
| 11 | Ayar plakası önü (perde, −z) | z 7.40 → 6.20, x 0.82..1.78 | kapak yoluna 0.02 komşu; telsiz alanıyla binişir | 1.2 | SINIRDA; ikisi oyunun ilk dakikası, aynı kişi. Kabul |
| 12 | Yangın önü | −1.85 → −0.65 | boş | 1.2 | GEÇER |
| 13 | Şalter önü | 1.92 → 0.72 | boş | 1.2 | GEÇER |
| 14 | Baş üstü | kanal y ≥ 2.20, lambalar duvarda, EAB 2.15 | — | > 1.75 | GEÇER |
| 15 | Eşik | paspas 0.016, botlar ranza altında | < 0.1 | 0.1 | GEÇER |
| 16 | Doğma noktaları | 4 nokta (turan) | NOT ASSESSED | hiçbir EKLE üstüne gelmez | Adım 0'da bakılır; noktalar **taşınmaz** |

---

## 9. Açık sorular (yalnız kullanıcı karar verir)

1. **Ranzalar:** ABD rafı olarak 2.05 m yeniden yapılsın mı (**önerim**: kahverengi şilte, lamba, battaniye çakışması ve yangın sıkışması
   tek işte biter), yoksa jam ranzası kalsın, yalnız malzeme ve yatak takımı düzelsin mi?
2. **Yangın istasyonu:** ranza kısalırsa z 3.72..4.24 (**önerim**); kısalmazsa z 3.88..4.40 (her yanda < 0.1, yine sıkışık) mı, ya da
   oksijen panosu başa kaydırılsın mı (açık kanatla aralık NOT ASSESSED)?
3. **Fan şalteri:** brief'teki `ST09_FanSwitch` ile "VENT FANS" kutusu tek nesne mi? İki ayrıysa hangisi kalsın (**önerim**: `ST09`, yeni
   görünümle; öbürü kalkar)?
4. **Aynı anda üç kişi** (§8 #9, 1.01 m): kabul mü (**önerim**), şalter başka yere mi?
5. **İki kitap:** `Decor_CrewManual` (el kitabı, kodlu) alt ranzada kalsın (**önerim**); `Jam_Operating_Manual` kalksın mı, kapalı olarak
   telsiz rafına mı?
6. **Fan şeritleri** gösterge olarak eklensin mi (**önerim**: evet, kod yalnız salınım)?
7. **Boşta hareketlerin kodu** kimde (mby/Claude mı, sistemin sahibi mi)? Plan yalnız pivotları ister.
8. **Doğuş:** oyuncular yatakta mı uyanır (yatma pozu, kalkma), ranzanın önünde ayakta mı (**önerim**: ayakta, turan'ın noktaları)?
9. **Ayar çarkı etiketleri:** hangi çark hangi ses (kodda `Cabin_Settings`), İngilizce + Rusça bant mı?
10. **Kafesli sarı lambalar** (GDD'de jam kabini için üç tane, titreyen): bu odaya gelsin mi? **Önerim: hayır** (torpido alarm
    lambalarıyla karışır; ranza okuma lambaları yeter). Gelirse krem borunun altında, P5/S9 yerinde.

---

## 10. Korunan adlar, NOT ASSESSED

- **Kodun aradığı adlar** (jam sahnesinin kökleri; SubV2'deki `Jam_*` kopyalarına bağlanıp bağlanmadığı NOT ASSESSED): `Cabin_Settings`, `Crew_Button`, `TwoWayRadio` ve `TwoWayRadio_*` (`TutorialSetup`, `DefeatStage`,
  `CaptureHandbook`), `Decor_CrewManual` parçaları (`CrewHandbook`), `FireStation`, `TT_TalkTube_*`, `PF_SubV2_LightSwitch`,
  `Jam_TorpedoAlarm_*`, oksijen istasyonu alt adları (jam kodu, NOT ASSESSED). `ST09_*`, `Jam_Operating_Manual`, `Jam_Chalk_Invite`
  için `.cs` sonucu yok (prefab/sahne referansları NOT ASSESSED).
- **NOT ASSESSED:** ranzaların gerçek sınırı; fanların ve tavanın yüksekliği; açık kapak kanadının alanı; muayene kapağının sınırı;
  gövde çerçevelerinin z yerleri (sancak z 5.9 biliniyor, iskelede yangın panosunun baş kenarında bir şerit görünüyor); dolap önü x;
  4 doğma noktası; odanın tris sayısı (bütçe 80–100k; eklenenler ≈ +25k, ranza seti ≈ +12k); oksijen istasyonunun jam'deki boşta
  hareketi; ayar çarklarının ses kanalları. Hepsi resimlerden ve brief'ten; hiçbir mesh mesafesi ölçülmedi.
- Bu plan `WORKLOG.md`, `MODEL_NOTLARI.md` ve `PROGRESS_TREE.md`'ye dokunmadı; yapım sonrası ana oturum yazar.
