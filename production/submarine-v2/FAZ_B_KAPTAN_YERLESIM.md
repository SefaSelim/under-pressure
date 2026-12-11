# Faz B — Kaptan odası (oda 1, baş) büyük yerleşim planı

Tarih: 2026-12-11 · Yazan: level-designer (Claude Code) · Dal: `v0.38-mby_kaptanPhaseB`
Girdi: kullanıcı kararları 2026-12-11 (1–7), sahnede ölçülen oda (main session'ın verdiği sayılar), `IC_TASARIM_PLANI.md` §3 ve §12,
`JAM_ISTASYON_ESLEME.md`, `MAIN_GDD.md` (Periskop, Otopilot, Sessizlik kuralı, Konuşma borusu, Radar odası).

**Kapsam:** yalnız plan. Unity ya da Blender'a dokunulmadı. Mekanik eklenmez, açık soru kapatılmaz; kodun aradığı parça
adları korunur (§9).

**Eksenler (bütün sayılar Unity, metre):** x = enine (iskele −, sancak +), **y = yukarı**, z = boyuna (baş +).
Blender'a çevirmek için: Blender (x, y, z) = Unity (x, z, y). Konum, aksi yazmadıkça öğenin **sınır kutusu**dur
(x min..max, y min..max, z min..max).

**Toolkit notu:** `level-rules` içindeki gezegen çerçevesi, asset whitelist ve demo kütüphanesi burada geçerli değildir.
Gemi Blender'da kendi `UP_*` malzemeleriyle kurulur (AGENTS.md). Uygulanan kurallar şunlardır:
- iki mutlak kural: hiçbir şey havada durmaz ve başka bir şeyin içine girmez; hiçbir şey yerin anlamını bozmaz;
- her öğe için "kim koydu, ne yapıyordu" sorusunun bir cevabı vardır;
- öğeler bağlı sahnelerde toplanır;
- yürüme yolu ve istasyon önleri boş kalır.

**Eski sayılar:** `IC_TASARIM_PLANI.md`'deki kaburga, boru, askı kirişi ve lamba sayıları eski gövdeye aittir (tavan 3.6,
duvar eşyası |x| 2.3). Burada kullanılmadı. O plandan yalnız öğe adları (K1–K11), sahneler ve §12 dışlamaları alındı.

---

## 1. Geçişler (kısa)

| Geçiş | Bu odada |
|---|---|
| 1 Niyet | Kaptan neredeyse hiç odadan çıkmaz (GDD). Önde camın dibindeki U masada direksiyonu, sonarı, ses ölçeri ve otopilotu tek adımla kullanır. Ekip odaya kapaktan girer, periskopun altından geçer, ışık altındaki mayın masasının iki yanından dolaşır ve kaptanın arkasında durur. Duygu: "dar ama düzenli bir komuta yeri; Amerikan aletleri, Sovyet sahibi". Odada geçen süre: kaptan bütün bölüm boyunca burada, ekip kısa ziyaretlerle. |
| 2 Balon diyagramı | Kapak → [periskop halkası] → [mayın masası, iki yan yol] → [enine geçit] → [U masa cebi] → cam (girilmez). Yan cepler: iskele kıç köşede kaptan köşesi (dolap), iskele duvarında arıza panosu, sancak duvarında ekip duvarı. |
| 3 Greybox ölçüleri | Kapsül 1.75 × 0.5 (r 0.25). Yol ≥ 1.4, istasyon önü ≥ 1.2, kapak yolu \|x\| ≤ 0.8 ve z 14.0..15.0 aralığında y 2.0'a kadar boş. Periskop: GDD'ye göre beklerken alt ucu y 1.94, kullanırken mercek y 1.62. Bütün çarpıştırıcılar basit kutudur. Bütün sayılar §4–§7'de. |
| 4 Deneme | §8'deki kapsül yürüyüşü ve Play Mode listesi. |
| 5 Sanat | Jam görünüşü: yeşil-zeytin gövde, demir süpürgelik, altıgen cıvatalar, fildişi kadranlar, kâğıt etiket, yarısı kalkmış Rusça bant. Dekor jam ayrıntısında yeniden yapılır (kullanıcı kararı 7). |
| 6 Dekor | §6, sahneler halinde. |
| 7 Işık | Yeni Light yoktur. Tek tavan lambası yerinde kalır ve tam mayın masasının üstüne düşer: odanın odak noktası en aydınlık yerdir. Sayaç, sonar ekranı ve lambalar yalnız emisyonla parlar. Dümen yerel lambası (`Light_LampAux_*`) NOT ASSESSED (§10). |

**Akış (oda ölçeğinde tempo):**
1. Kapakta sıkışma: 1.12 m oval geçiş.
2. Açılma: 4 m'lik oda. Göz önce ışıklı mayın masasına, arkasında camın ve dışarıdaki suyun "weenie"sine gider.
3. U masa camın önünde siluet olarak durur. Yol masanın iki yanından U'ya akar.

---

## 2. Kimlik ve sahneler

**Kimlik:** Sovyet kaptanın sahiplendiği Amerikan kontrol odası. Önde camın dibindeki U masada kaptan durur, ortada
herkesin etrafından dolaştığı ışık altındaki mayın masası, kıçta periskop vardır. Amerikan aletlerinin üstünde Rusça bant,
kaptanın çayı ve kasketi durur.

| Sahne | Dayanak | Ne yapılıyor | Parçalar |
|---|---|---|---|
| S1 Kaptan köşesi | harita dolabı (iskele kıç) | kaptanın çay molası, seyir defterine Rusça devam | K1 kenar çıtası, K2 defter + kalem, K3 çay bardağı, K4 kül tablası, K5 NO SMOKING, K10 termos, ABD bayrağı + bantlı kızıl yıldız (7 parça) |
| S2 Dümen U'su | U masanın önü | rota tutmak | direksiyon, 4 kadran, 3 düğmeli plaka, kol çifti, sonar ekranı, ses ölçer, tutamak çubuğu, lastik kenar, uyarı etiketleri, paspas (10+) |
| S3 Haberleşme kanadı | iskele kanat | kaptan gemiye sesleniyor | konuşma borusu ağzı, ölü telefon, SPARE şalter sırası + bant, K6 emir panosu, K8 dürbün, K9 kasket (6) |
| S4 Otopilot kanadı | sancak kanat | kaptan dümeni bir süre bırakıyor | otopilot paneli (kol, sayaç ekranı, ısı kadranı, ON/HOT), uyarı etiketi, tersane plakası, Rusça bant (6) |
| S5 Mayın masası | masa, lambanın altında | mayın yerlerine bakmak | kabartma, 7 mayın, pirinç denizaltı işareti, cam, pirinç köşe başlıkları, "MINEFIELD PLOT" plakası + "МИНЫ" bandı (6+) |
| S6 Ekip duvarı | sancak duvar bölmeleri | ekip gemiyi sahipleniyor | nöbet çizelgesi (Kiril isimler), yağmurluk, eve dönüş haritası K7 (3 küme, duvar boyunca) |
| S7 Gemiyi öğrenmek | iskele duvarı, periskop yanı | Sovyetler Amerikan gemisini öğreniyor | yüksek raf + İngilizce–Rusça sözlük + 2 kitap, fotoğraf çerçevesi + kartpostal, aft bölmede tersane plaketi + Sovyet flaması (5) |

---

## 3. Üstten kroki (ölçekli değil; z yukarı = baş)

```
 z            x: -2.06 (iskele)               0                 +2.06 (sancak)
21.32 ~~~~~~~~~~~~~~~~~~~~~~~~ CAM KUBBE (girilmez) ~~~~~~~~~~~~~~~~~~~~~~~~~~~
21.28  |[köşe]=========== ön yükseltme (ses ölçer x-0.65) ===========[köşe]|
21.08  |[blok]  4kadran+düğme   ( DİREKSİYON x0 )  kollar  SONAR       [blok]|
20.68  |######|---------------------- cep ön yüzü -------------------|######|
       |TT ağzı (-1.45)  ┐                                     ┌ OTOPİLOT  |
       |İSKELE KANAT     │      DÜMENCİ CEBİ  x -1.00..+1.00   │ SANCAK KANAT
       |telefon, SPARE   │      (paspas, kaptan ~x0 z20.25)    │ sayaç, kol |
19.68  |K6 pano_________ ┘                                     └ plaka______|
19.48  |  dürbün/kasket rafı (duvar, y1.5+)    ↑ dümen önü 1.2 ↑   ev haritası|
       |                                                                    |
       |  <======================= ENİNE GEÇİT 1.43 =====================>  |
18.82  |▓ARIZA                    [zemin kapağı z18.30..18.96]       yağmurluk|
18.05  |▓PANOSU  1.46  ┌────────────────┐  1.56                               |
       |▓(z17.42 ..    │  MAYIN MASASI  │      ( tavan lambası 16.76..17.84 ) |
       |▓  18.82)      │  x ±0.50       │                       nöbet çizelgesi|
16.65  |  fotoğraf     └────────────────┘                                    |
       |  raf y2.0+     .  ·  ( P )  ·  .   periskop ekseni (0, 16.00)      |
15.35  |                 kullanım halkası r 0.65                             |
15.48  |[HARİTA DOLABI]                                         YANGIN İST. |
15.00  |[ K1-K5,K10   ]        ║ KAPAK YOLU |x|<=0.8 ║          (z14.79..15.21)|
14.00  |bayrak/NO SMOKING ===== OVAL KAPAK (|x|<=0.56) ===== plaket+flama  şalter
```

**Yürüme yolları:**
- Ana yol x 0 boyunca kapaktan girer. Periskop beklerken baş üstündedir, oyuncu altından geçer.
- Masada yol ikiye ayrılır: iskele x −1.96..−0.50, sancak x 0.50..2.06.
- Yollar enine geçitte (z 18.05..19.48) birleşir ve U cebine girer.

**z bütçesi** (kıçtan başa, toplam 6.68 = 20.68 − 14.00):

| Kesim | z | Uzunluk |
|---|---|---|
| kapak yolu | 14.00–15.00 | 1.00 |
| pay | 15.00–15.35 | 0.35 |
| periskop kullanım halkası | 15.35–16.65 | 1.30 |
| mayın masası | 16.65–18.05 | 1.40 |
| enine geçit | 18.05–19.48 | 1.43 |
| dümen önü | 19.48–20.68 | 1.20; bunun 1.00'ı U cebi, 19.68–20.68 |

Bütçede fazla yoktur: bir kesim uzarsa başka bir kesim kısalmalıdır (bkz. §10, periskop kuyusu).

---

## 4. İstasyonlar ve büyük parçalar

### 4.1 Dümen masası — keskin U, x 0'a göre simetrik (karar 1, 2)

| Parça | Ne | Unity konum/boyut (y yukarı) | Dayanak | Kontrol |
|---|---|---|---|---|
| `ST01_Helm` ön | düz ön, cama paralel | x −1.97..1.97 (bugünkü masanın çerçeve ötesindeki ölçülü genişliği), z 20.68..21.28. Çalışma yüzü z 20.68..21.08, y 1.00. Yükseltme z 21.08..21.28, y 1.00..1.40; düz dikey yüzü z 21.08'de, kıça bakar | zemin (gövde yere kadar, boşluksuz) | cam z 21.32: 0.04 pay. Kubbeyi asıl kapatan kanatlardır (aşağıda) |
| İskele / sancak kanat | 90°'lik düz kanatlar | x ±1.00..±2.00, z 19.68..20.68. Çalışma yüzü x ±1.00..±1.40, y 1.00. Yükseltme x ±1.40..±2.00, y 1.00..1.40; düz dikey yüzü x ±1.40'ta, cebe bakar | zemin | kanatlar duvara kadar: bölmede kaplama ±2.06 ile 0.06, z 20.52..20.68 çerçeve flanşı ±2.02 ile 0.02 aralık (< kapsül 0.5). Ön parça kanatlara yapışık olduğu için kubbeye yol kalmaz |
| Köşe blokları | ön ile kanadın birleştiği yer | x ±1.40..±1.97, z 20.68..21.28, y 0..1.40 | zemin | üstleri dekor rafıdır (§6 D5). Cebe bakan yüzleri x ±1.40, z 20.68..21.08, y 1.00..1.40 açıktadır (D6) |
| Süpürgelik | demir tekme levhası | bütün masa çevresinde y 0..0.10, ön yüzle **aynı düzlemde** | gövde | alttaki karanlık oyuk kapanır (karar 1) |
| Lastik kenar | siyah lastik şerit | 0.03 × 0.03. Yerleri: çalışma yüzünün cebe bakan kenarları (z 20.68, x ±1.00) ve kanat uçları (z 19.68) | çalışma yüzü kenarı | dışarı 0.015 taşar; cep genişliği 2.00 → 1.97 |
| Tutamak çubuğu | pirinç tutamak | ön yükseltmenin üst kıç kenarı: x −1.30..1.30, y 1.43..1.47, z 21.10; 3 ayak | yükseltme üstü | gerçek denizaltı konsolu ayrıntısı |
| Zemin paspası | 12 mm lastik | x −0.95..0.95, z 19.75..20.65, y 0..0.012 | zemin | eşik değil (< 0.1) |

**Cep:** iç genişlik x −1.00..1.00 = **2.00** (iki kişi: kaptan ve yanında bir ekip üyesi). Derinlik z 19.68..20.68 = 1.00.
Kaptan yaklaşık (0, 20.25)'te durur.

**Kanat açısı parametresi θ** (bugün 90°, ileride yumuşak U için ~120°):
- Menteşe noktası H± = (±1.00, 20.68).
- Kanadın iç kenarı d± = (±sin(θ−90°), 0, −cos(θ−90°)) yönünde, L = 1.00 boyunca gider. Uç noktası E± = H± + L·d±.
- θ = 90° için E± = (±1.00, 19.68).
- θ = 120° için E± = (±1.50, 19.81). Cep ağzı 3.00 m olur.
- Çalışma yüzü iç kenara dik 0.40 derinliktedir, yükseltme ondan duvara kadar uzanır. Gövde, iç kenarla duvar arasını her
  zaman doldurur; duvar ±2.00'de kesilir. Böylece kubbe her açıda kapalıdır.
- 120°'de duvar eşyası yeniden kontrol edildi, hepsi geçiyor:
  - dürbün rafı y ≥ 1.50 ve yükseltme y 1.40;
  - alarm lambaları y ≥ 1.90;
  - eve dönüş haritası z ≤ 19.64 ve kanat ucu 19.81;
  - dümen önü 1.2 m, ön yüzden ölçüldüğü için değişmez (19.48).
- Otopilot paneli kanatla birlikte döner.

**Aletler** (hepsi düz bir yüzde, dik oturur; eğik ya da kıvrık yerleşim yoktur):

| Parça (kodun adı korunur) | Yeri |
|---|---|
| Jam direksiyonu (`Helm_Bakelite_Wheel_Rim` ve kolonu) | **x 0**'a alınır (bugün −0.36; açık soru 4). Kolon çalışma yüzünde z 20.85..21.05'te durur. Göbek yüksekliği bugünkü gibi kalır (NOT ASSESSED) |
| 4 kadran (2 × 2) + 3 düğmeli plaka | ön yükseltme yüzü, x −0.95..−0.35, y 1.04..1.38, z 21.075 |
| Hız / derinlik kol çifti | çalışma yüzü, x 0.32 ve 0.44, z 20.78. Kolların üstü y ~1.30; dümencinin gözünden sonara bakış çizgisi o noktada y 1.36'dadır, kollar ekranı kapatmaz |
| Sekizgen jam sonar ekranı (gerçek harita) | ön yükseltme yüzü, merkez x 0.70, y 1.21, z 21.075, ~0.35 genişlik. Ekran 0.35'ten büyükse yükseltme yalnız o bölmede y 1.50'ye çıkar |
| `ST18_NoiseMeter` (ibreli ses ölçer) | ön yükseltmenin üstünde kısa direk: taban x −0.65, z 21.13..21.23, y 1.40; kadran merkezi y 1.55, Ø 0.23, yüzü −z. Camdan düz ileri bakış açık kalır; kadran enine geçitten de görünür |

### 4.2 Otopilot — sancak kanadın paneli (karar 2)

Eski ayrı dolap (x 1.38..1.91, z 20.02..20.58) kalkar; masa köşesine 0.11 m girme sorunu da onunla biter. Kök
`ST04_Autopilot` sancak kanat yükseltmesinin yüzüne taşınır.

| Parça | Unity konum (merkez) / boyut | Not |
|---|---|---|
| Panel levhası | x 1.38..1.40, y 1.02..1.38, z 19.78..20.58 | yükseltme yüzüne vidalı, 6 altıgen cıvata |
| `ST04_Autopilot_Counter_Display` (**yeni ad**, "Display" içerir) | çerçeve x 1.36..1.38 (levha yüzünde), merkez (1.37, 1.27, 20.38); 0.14 (z) × 0.08 (y), cam 0.10 × 0.05 | 2 haneli sayısal sayaç, yeşil fosfor (emisyon). Ne saydığı açık soru 3 |
| `ST04_Autopilot_Heat_Needle_Pivot` | kadran Ø 0.12, gövdesi x 1.35..1.38, merkez (1.365, 1.21, 20.08) | ısı ibresi |
| `ST04_Autopilot_Lamp_Engaged_Lens` | (1.37, 1.33, 19.88), Ø 0.035, levha yüzünde | ON |
| `ST04_Autopilot_Lamp_Overheat_Lens` | (1.37, 1.33, 19.98), Ø 0.035, levha yüzünde | HOT. Rengi bugünkü gibi kalır; §12 kırmızı uyarısı için açık soru 7 |
| `ST04_Autopilot_Engage_Lever_Pivot` | çalışma yüzünde yarıklı kadran 0.08 × 0.04 × 0.20 (x × y × z), merkez (1.20, 1.02, 20.38) (alt yüzü y 1.00'da); kol ucu y ~1.25 | z ekseni boyunca çekilir |
| Etiketler | panelin üstünde "AUTOPILOT" kâğıt etiket ve yarısı kalkmış "АВТОПИЛОТ" bandı | |

Ön alan: panel yüzü x 1.40, çalışma yüzü kenarı x 1.00'dır. Önündeki boşluk cebin tamamı kadardır, karşı kanada 2.00 m
(≥ 1.2).

### 4.3 Konuşma borusu ağzı ve telefon — iskele kanat (karar 2; açık soru 1, 2)

**Öneri (seçenek A):** odanın **tek** konuşma borusu (`TT_TalkTube_*`, aynı model) sancak duvarından iskele kanada taşınır.
- GDD kuralı "her odada bir boru" korunur.
- Kaptan odadan çıkmadan konuşur.
- Sancak duvarındaki ağız (x 1.66) periskop halkası ve masa yolu için de engeldi (§7).

| Parça | Unity konum / boyut | Kontrol |
|---|---|---|
| Boru + ağız (aynı model, sancaktakinin aynası) | ölçülü kutu 0.40 × 0.84 × 0.30 → **x −2.06..−1.66, y 1.46..2.30, z 19.72..20.02**; ağız yüzü x −1.66, +x'e bakar; durum lambası ağzın üstünde. Model derinliği değişmez | ForePort alarm lambası (z 20.06..20.24, y 1.9..2.1) ile z'de 0.04. Dürbün rafı (z ≤ 19.66) ile 0.06. Kanat yükseltmesi (y 1.40) ile y'de 0.06. Ağız kanat izdüşümünün içinde (x ≤ −1.00), cebe taşmaz. Ağız GDD'deki 1.60'ta; kaptan x ~−0.75'ten 0.9 m uzaktadır |
| Tavana çıkış | sekizgen boru z 19.72..20.02 bandında duvar boyunca ana boruya | tavandaki ana borunun x'i NOT ASSESSED |
| `DEC_K_Phone` (dekor, **ölü**) | ses gücüyle çalışan gemi telefonu kutusu 0.10 (x) × 0.24 (y) × 0.16 (z), merkez (−1.35, 1.24, 20.02), yükseltme yüzünde; ahizesi çatalında; kıvrık kablo; etiket "SOUND POWERED TEL · JA"; üstünde Rusça bant "НЕ РАБОТАЕТ" (çalışmıyor) | ahize x ≥ −1.30, çalışma yüzü üstünde. Bant, oyuncuya "dokunma, bu bir mekanik değil" der |
| `DEC_K_SpareToggles` | 5 korumalı şalter, şerit 0.02 × 0.06 × 0.34; yükseltme yüzünde merkez (−1.39, 1.12, 20.40). Hepsi "SPARE" etiketli, üstlerinde tek Rusça bant "НЕ ТРОГАТЬ" (dokunma) | §12: işlev adı yok (TRIM, VENT, 1MC… yazılmaz) |

### 4.4 Mayın masası (karar 3)

| Parça (ad korunur) | Unity konum / boyut | Kontrol |
|---|---|---|
| `ST02_MapTable` (kök; **yeniden adlandırılmaz**) | gövde x −0.50..0.50, z 16.65..18.05, üst y 1.02. Kök merkezi (0, 0, 17.35) | yan yollar §7. Tavan lambası z 16.76..17.84 tam üstünde |
| `ST02_MapTable_Relief` | kenar içinde en çok 0.92 (x) × 1.32 (z). Bugünkü kabartma **eşit oranla** küçülür: k = min(0.92 / kabartma x, 1.32 / kabartma z). Kabartmanın gerçek ölçüsü NOT ASSESSED | jam görünüşü korunur |
| `ST02_MapTable_Mine_00..06`, `ST02_MapTable_SubMarker` | kabartmayla aynı oranda taşınır | 7 kırmızı mayın ve pirinç işaret; yerleri kabartmaya göredir |
| Cam üst, 4 pirinç köşe başlığı, lastik kenar, demir süpürgelik (aynı düzlemde) | | |
| "MINEFIELD PLOT" plakası + "МИНЫ" bandı | kıç uç yüzü z 16.65, merkez y 0.85, yüzü −z | kapaktan girene ilk görünen yüz |

**Zemin muayene kapağı** (x ±0.57, z 17.77..18.43) masanın altında yarım kalıyordu. Öneri: kapak z **18.30..18.96**'ya
taşınır (aynı ölçü, zeminle aynı düzlemde). Enine geçitte kalır, üstünde yürünür. Seçenek: kapak yerinde kalır ve masa ayaklı
olur (açık soru 8).

### 4.5 Periskop (karar 4)

| Parça | Unity konum / boyut | Kontrol |
|---|---|---|
| `Jam_Station_Periscope` (kod `Station_Periscope`'u arar; ad korunur) | eksen (x 0, z **16.00**). Beklerken en alt nokta **y ≥ 1.94** (GDD; bugün 1.83, 0.11 yükselir). Kullanırken mercek y 1.62. Kollar r 0.35 → z 15.65..16.35 | kapak yolu bitişi z 15.00, kola 0.65 pay. Kapsül 1.75 < 1.94: beklerken altından geçilir, baş çarpmaz |
| Kullanım halkası (zeminde boş tutulur) | r 0.65 (mercek eksenden ~0.40, kapsül r 0.25) → x ±0.65, z 15.35..16.65 | masanın kıç ucu 16.65'te halkaya değer, girmez. Arıza panosu önü z ≥ 17.42'de, çakışma yok |
| Tavan kuyusu bileziği | r 0.22 → x ±0.22, z 15.78..16.22, tavan y ~3.20 | tavan lambası z 16.76 ile arası 0.54 |
| `DEC_K_PeriRingMat` | 12 mm lastik halka paspas, iç r 0.20, dış r 0.65 | eşik değil. Kullanma yerini gösterir |

**Kule (dış gövde) bunu izlemeli:**
- Periskop direği z 16.00'da olur ve kulenin **en öndeki** direği olur (gerçek ABD denizaltılarında periskoplar kulenin
  önündedir).
- Direğin kule ön kenarından en az ~0.8 m geride olması için kulenin ön kenarı ≥ 16.8 olmalıdır.
- **Öneri S1:** kule bütün olarak +0.8 m öne alınır: z 9.3..16.3 → **10.1..17.1**. Öteki direkler 12–14'ten
  **12.8–14.8**'e kayar, aralarındaki açıklık aynı kalır.
- **S2:** kule yalnız öne uzatılır (9.3..17.1, 7.8 m). Oranı bozar, önermiyorum.
- GDD'ye göre periskop görüntüsü **dış periskop başından** alınır. Dış baş, yani kameranın kaynağı, direkle birlikte
  (0, ?, 16.00)'ya taşınmalıdır (kod ya da sahne referansı, NOT ASSESSED).

### 4.6 Arıza panosu (karar 5)

| Parça (ad korunur) | Unity konum / boyut | Kontrol |
|---|---|---|
| `ST03_FaultBoard` | iskele duvarı x −2.06..−1.96, **z 17.42..18.82** (1.40), y 1.15..2.45 | bölme 17.38..18.86 (1.48): iki uçta 0.04 pay, çerçeveye binmez |
| 6 bölüm: `ST03_FaultBoard_Lamp0…5_Lens`, `ST03_FaultBoard_Ack0…5_Button` | her bölüm 0.22 geniş: 2 × 0.04 kenar + 6 × 0.22 = 1.40 | önü ≥ 1.2: x −1.96 → −0.76; masa kenarı −0.50 → **1.46** |

---

## 5. Kalanlar, taşınanlar, çıkanlar

| Öğe | Karar | Yeni yer / not |
|---|---|---|
| Tavan lambası (x 0, z 16.76..17.84, y 3.06..3.20) | **kalır** | mayın masasının üstü (odak ışığı). Periskop kuyusundan 0.54 uzakta |
| Yangın istasyonu (sancak, z 14.79..15.21) | kalır | |
| Işık şalteri (sancak, z 14.45..14.65) | kalır | |
| Alarm lambaları (kıç köşeler; ön çift z 20.06..20.24, y ~1.9..2.1) | kalır | kanat yükseltmesi 1.40, arada 0.50 |
| Konuşma borusu (sancak, z 15.85..16.15) | **taşınır** (öneri A) | iskele kanat §4.3 |
| Harita dolabı + K1–K5, K10, bayrak, NO SMOKING | kalır, jam ayrıntısında yeniden | x −1.92..−1.32, z 14.23..15.48, üst y 1.19 |
| K8 dürbün + K9 kasket rafı (iskele, z 19.83..20.43) | **kıça: z 19.06..19.66**, y 1.50..1.83, derinlik ≤ 0.25 (x ≥ −1.81) | 19.02 çerçevesiyle 0.04, konuşma borusu (19.72) ile 0.06 pay. Dürbün merkezi z 19.22, kasket merkezi z 19.48 (19.35..19.61). Rafın büyük kısmı enine geçidin üstündedir; y 1.50..1.83 bandında 0.25 taşar, geçit 3.65'e iner (≥ 1.4) |
| K6 "Standing Orders" panosu | iskele kanat **uç yüzü**: pano merkezi (−1.50, 0.60, 19.6725), yüzü −z, 0.23 (x) × 0.32 (y) × 0.015 (z); arka yüzü z 19.68'de kanat ucuna değer | enine geçide bakar |
| K7 eve dönüş haritası (sancak, z 18.90..19.60, çerçeveye biniyordu) | **z 19.08..19.64**, y 1.40..1.85, x 2.03..2.06 | 19.02 çerçevesiyle 0.06, kanat ucu 19.68 ile 0.04 pay |
| K11 boru künyeleri | kalır | eski boru sayıları geçersiz; bugünkü borulara göre yerleştirilir (NOT ASSESSED) |
| "CONTROLS" afişi (iskele, z 16.59..17.21) | **çıkar → Yatakhane** (karar 6) | |
| "CANYON SCAN" haritası | **kaldırılır** (karar 6) | |
| Otopilot ayrı dolabı | **kaldırılır** | §4.2 |
| Zemin muayene kapağı | **taşınır** | z 18.30..18.96 (§4.4) |

---

## 6. Ek dekor (yalnız dekor, statik; §12'ye uygun)

Kurallar:
- Saat ya da yeni kadran yok (ses ölçerle karışır).
- Yeni kırmızı lamba yok.
- Yanan fener, söndürücü ya da el kitabı yok.
- Şalterlerde işlev adı yok.
- Duvar eşyası masa yanında ≤ 0.12 m derinliktedir ya da alt kenarı y ≥ 2.0'dadır.

| # | Ad | Ne | Unity konum / boyut | Dayanak | Neden (kim koydu) |
|---|---|---|---|---|---|
| D1 | `DEC_K_BuilderPlate` | pirinç tersane plakası "ELECTRIC BOAT DIV. · GROTON CONN. · 1983" | sancak kanat uç yüzü, merkez (1.50, 0.70, 19.675), 0.22 × 0.12 × 0.01, yüzü −z, arka yüzü z 19.68'de | kanat ucu | geminin Amerikan doğumu |
| D2 | `DEC_K_HelmCautionLabels` | sarı-siyah "CAUTION — DO NOT LEAN ON VIEWPORT" etiketleri ×2 | ön yükseltme yüzü x ±1.20, y 1.30, 0.20 × 0.05 | yükseltme | cam kubbe tehlikesi |
| D3 | `DEC_K_DymoLabels` | kabartma bant etiketler; altlarında 3 Rusça bant ("СКОРОСТЬ", "ГЛУБИНА", "СОНАР") | kadranların, kolların ve sonarın altı | aletler | Ruslar aletleri kendi dilinde etiketlemiş |
| D4 | `DEC_K_HelmBolts` | altıgen cıvatalar, panel köşeleri | bütün yükseltme levhaları | | jam ayrıntısı |
| D5 | `DEC_K_CornerBinders` | 2 cilt ("SHIP'S ORGANIZATION", "NAVSEA") lastik gergiyle bağlı | iskele köşe bloğu üstü, merkez (−1.70, 1.43, 21.00), 0.30 × 0.06 × 0.24, yatık; alt yüzü y 1.40'ta | köşe bloğu | Amerikan evrakı; seyirde her şey bağlanır |
| D6 | `DEC_K_Headset` | ses gücüyle çalışan kulaklık + göğüs plakası, kancada | sancak köşe bloğunun cebe bakan açık yüzü: x 1.36..1.40, merkez (1.38, 1.22, 20.88), yüzü −x | köşe bloğu (kanca) | ölü telefonun eşi |
| D7 | `DEC_K_RegShelf` | duvar rafı (kenar çıtalı) + 3 kitap: İngilizce–Rusça sözlük (kâğıt ayraçlı), ABD seyir kitabı, Sovyet yönetmeliği | iskele duvarı x −2.06..−1.88, y 2.00..2.25, z 15.85..16.45 | duvar, 2 konsol | Sovyetler gemiyi öğreniyor. Alt kenar 2.00 > kapsül 1.75: yolu daraltmaz |
| D8 | `DEC_K_PhotoFrame` | çerçeveli fotoğraf: ABD mürettebatının teslim günü; köşesine sıkıştırılmış Sovyet kartpostalı | iskele duvarı x −2.06..−2.03, y 1.30..1.70, z 16.62..17.02 | duvar | el değiştirme |
| D9 | `DEC_K_WatchBill` | "WATCH, QUARTER AND STATION BILL" tahtası: Amerikan isimler kalemle çizilmiş, yanlarına 4 Kiril isim yazılmış | sancak duvarı x 2.03..2.06, y 1.20..1.90, z 16.62..17.18 | duvar | yeni ekip |
| D10 | `DEC_K_FoulWeatherJacket` | "USN" yazılı lacivert yağmurluk, kancada | sancak duvarı x 1.94..2.06, y 1.00..1.85, z 18.25..18.65 | duvar kancası | su üstü günlerinden kalma |
| D11 | `DEC_K_CommissionPlaque` | ABD hizmete giriş plaketi, üstüne iğnelenmiş Sovyet flaması (вымпел) | kıç bölme yüzü, sancak tarafı x 0.95..1.75, y 1.20..1.90, z 14.00..14.06 | bölme | bayrak sahnesinin sancaktaki eşi |
| D12 | paspaslar | dümen paspası (§4.1), periskop halka paspası (§4.5) | zemin | zemin | zemin ayrıntısı, kullanma yerlerini gösterir |
| D13 | `DEC_K_FloorScuffs` | yürüme yolunda aşınma izleri (yalnız doku) | kapak → masa → U yolu | zemin | |

**Yoğunluk** (level-rules §7: 27 m² zemin, ≥ 1 grup / 8 m², ≥ 1 duvar parçası / 3 m):
- Zemin grupları: 4 (dümen paspası, halka paspas, muayene kapağı, aşınma). 27 / 8 ≈ 3.4, geçer.
- İskele duvarı (6.6 m): dolap sahnesi, D7, D8, arıza panosu, dürbün rafı, boru inişi. En büyük boşluk ≤ 1.5 m.
- Sancak duvarı: şalter, yangın istasyonu, D9, D10, K7, alarm. En büyük boşluk 15.21–16.62 = 1.41 m.
- Ayrı parça çeşidi ≥ 12.

---

## 7. Açıklık kontrolleri (sayılar)

Kapsül r 0.25. Ölçüler sabit geometri arasındadır; boşluk yalnız gövde yüksekliğinde (y 0..1.75) sayılır.

| # | Yer | Arasında | Açıklık | Eşik | Sonuç |
|---|---|---|---|---|---|
| 1 | Kapak yolu \|x\| ≤ 0.8, z 14.0..15.0, y ≤ 2.0 | dolap x −1.32, yangın ist. x 1.85, D11 x ≥ 0.95 (duvar yüzünde), periskop kolu z ≥ 15.65 | yolun içinde hiçbir şey yok | boş | GEÇER |
| 2 | z 14.0–15.48 enine | dolap −1.32 ↔ yangın ist. 1.85 (z ≤ 15.21) | 3.17 | 1.4 | GEÇER |
| 3 | Periskop, **beklerken** (z 15.35–16.65) | iskele duvarı −2.06 ↔ sancak duvarı 2.06 (taşınan boru yok) | 4.12; çerçevede (15.58–15.74) 4.04 | 1.4 | GEÇER |
| 4 | Periskop, **kullanılırken**, iskele | halka −0.65 ↔ çerçeve flanşı −2.02 / bölme −2.06 | **1.37 / 1.41** | 1.4 | SINIRDA. Açık soru 6 |
| 5 | Periskop, **kullanılırken**, sancak | halka 0.65 ↔ 2.02 / 2.06 (boru taşındıysa) | **1.37 / 1.41**. Boru kalırsa 0.65 ↔ 1.66: **1.01** | 1.4 | A ile sınırda; boru kalırsa KALIR |
| 6 | Masa, iskele, z 16.65–17.22 | masa −0.50 ↔ D8 −2.03 | 1.53 | 1.4 | GEÇER |
| 7 | Masa, iskele, z 17.22–17.38 (çerçeve) | −0.50 ↔ −2.02 | 1.52 | 1.4 | GEÇER |
| 8 | Masa, iskele, z 17.42–18.05 | −0.50 ↔ arıza panosu −1.96 | 1.46 | 1.4 | GEÇER |
| 9 | Masa, sancak, z 16.65–17.18 | 0.50 ↔ D9 2.03 | 1.53 | 1.4 | GEÇER |
| 10 | Masa, sancak, z 17.22–17.38 / 17.38–18.05 | 0.50 ↔ 2.02 / 2.06 | 1.52 / 1.56 | 1.4 | GEÇER |
| 11 | Enine geçit, z 18.05–19.48 | masa ön ucu 18.05 ↔ dümen önü 19.48 | 1.43 (boyuna) | 1.4 | GEÇER |
| 12 | Enine geçit enine | arıza panosu −1.96 ↔ D10 1.94 | 3.90 | 1.4 | GEÇER |
| 13 | Dümen önü | ön yüz z 20.68 → 19.48, x −1.00..1.00 | 1.20 boş; ilk engel masa (18.05): 2.63 | 1.2 | GEÇER |
| 14 | Kanat önleri | x −1.00 ↔ x 1.00 (lastik kenarla 1.97) | 1.97 | 1.2 | GEÇER |
| 15 | Arıza panosu önü | x −1.96 → masa −0.50 | 1.46 | 1.2 | GEÇER |
| 16 | Masa önleri (4 yan) | yan yollar 1.46–1.56; kıç uç → halka (beklerken boş, ≥ 1.2 → z 15.45) | ≥ 1.46 | 1.2 | GEÇER (kullanılırken kıç uçta 0, açık soru 6) |
| 17 | Periskop halkası | masa 16.65, kapak yolu 15.00, arıza önü z ≥ 17.42 | değer; 0.35; ayrı | çakışmasız | GEÇER |
| 18 | Periskop kuyusu ↔ tavan lambası | 16.22 ↔ 16.76 | 0.54 | > 0 | GEÇER |
| 19 | Boru ağzı (seçenek A) | ağız x ≤ −1.40, cep x ≥ −1.00 | cebe taşmaz | | GEÇER |
| 20 | Kubbe kapalı | masa ±2.00 ↔ flanş ±2.02 | 0.02 aralık | < 0.5 | GEÇER (zıplama: NOT ASSESSED) |
| 21 | Baş üstü | periskop beklerken 1.94, D7 rafı 2.00, boru dirseği yalnız kanat üstünde | ≥ 1.94 | > 1.75 kapsül | GEÇER |

---

## 8. Yapımdan sonra deneme listesi (main session / level-tester)

1. Kapsül (r 0.25, h 1.75) yürüyüşü: kapak → periskop altı → masanın iki yanı → enine geçit → U cebi → geri. Takılma ve
   0.1'den yüksek basamak olmamalı.
2. Periskopu biri kullanırken ikinci oyuncu iki yandan geçebiliyor mu (madde 4/5)?
3. Dümenci cepten sonar ekranını, ses ölçeri ve otopilot sayacını başını çevirmeden görüyor mu? Cam ileri bakışta açık mı?
4. Masaya zıplayıp kubbeye geçilebiliyor mu?
5. Ekran görüntüleri: üstten 1; göz hizasından (1.62) 4: kapaktan, masa yanından, cepten ileri, cepten kıça.
6. Yan yana kontrol: jam kabini ile ayrıntı düzeyi (kullanıcı kuralı).

---

## 9. Korunan kod adları

- `ST01_Helm`; jam dümen parçaları: `Helm_Bakelite_Wheel_Rim`, hız ve burun kolları, sonar mini harita ekranı (jam adlarıyla)
- `ST04_Autopilot` ve `ST04_Autopilot_Engage_Lever_Pivot`, `_Heat_Needle_Pivot`, `_Lamp_Engaged_Lens`, `_Lamp_Overheat_Lens`
  - **Yeni:** `ST04_Autopilot_Counter_Display`
- `ST18_NoiseMeter`, `ST18_NoiseMeter_Dial_Needle_Pivot`, `ST18_NoiseMeter_LabelPlate`
- `ST03_FaultBoard`, `ST03_FaultBoard_Lamp0…5_Lens`, `ST03_FaultBoard_Ack0…5_Button`
- `ST02_MapTable`, `ST02_MapTable_Relief`, `ST02_MapTable_Mine_00..06`, `ST02_MapTable_SubMarker` ("Mine" diye yeniden adlandırılmaz)
- `Jam_Station_Periscope` (içinde `Station_Periscope`)
- `TT_TalkTube_*` (Tee, TeeBolts, TopCap, Plate, Rivets, LED)
- `FireStation`, `PF_SubV2_LightSwitch`, `Jam_TorpedoAlarm_01_*`, `Light_Lamp*`

---

## 10. NOT ASSESSED

- **Gerçek mesh mesafeleri.** Hepsi verilen ölçülerden hesaplandı; Blender'da ve Unity'de ölçülmedi.
- **Kubbe camının biçimi.** Yalnız "cam z 21.32'den başlar" biliniyor. Yükseltme (y 1.40) ve ses ölçer (y 1.67'ye kadar)
  ile camın arası kontrol edilmedi.
- **Ölçüler.** Jam direksiyonunun çapı ve göbek yüksekliği ile sonar ekranının ölçüsü bilinmiyor.
- **Tavan.** Gövde çerçevelerinin tavandan geçip geçmediği bilinmiyor; kuyu bileziği 15.78'de, 15.74 çerçevesine 0.04
  uzakta. Geçiyorsa eksen 16.05'e alınır; o zaman masa 1.35 uzunluğa iner, enine geçit 1.43'te kalır. Tavan borularının ve
  kablo kanallarının kuyuyla çakışması da bilinmiyor.
- **Zıplama yüksekliği.** Masanın üstünden kubbeye geçilebilir mi, bilinmiyor. Geçilirse çözüm: ön ve kanatlar üstüne y 1.80'e
  kadar görünmez kutu çarpıştırıcı.
- **Periskop kodu.** İniş-kalkış yüksekliklerini mutlak mı göreli mi aldığı bilinmiyor. Dış kafa ya da kamera referansı da
  bilinmiyor.
- **Dümen yerel lambası** (`Light_LampAux_*`): şimdiki yeri ve yeni masayla ilişkisi bilinmiyor.
- **Tris ve çarpıştırıcılar** hesaplanmadı. Masa ve kanat için birer kutu öneriliyor.

---

## 11. Açık sorular (yalnız kullanıcı karar verir)

1. **Konuşma borusu.**
   - **A (önerim):** odanın tek borusu iskele kanada taşınır.
   - B: sancaktaki kalır, kanada ikinci bir ağız eklenir. GDD'deki "her odada bir boru" kuralıyla çelişir.
   - C: sancaktaki kalır, kanatta yalnız telefon olur.
2. **Telefon.** "НЕ РАБОТАЕТ" bantlı ölü dekor olarak kalsın mı, hiç konmasın mı?
3. **Otopilot sayacı.** İki hane neyi gösterir: kalan çalışma saniyesi (15–20), soğuma (30), ikisi de mi? Mekanik kararıdır;
   plan yalnız parçayı koyar.
4. **Direksiyon x 0'a mı?** Masa simetrik olduğu için öneri x 0. Dümenci elleri ve pozu da kayar.
5. **Masa yüksekliği.** Çalışma yüzü 1.00 + düz yükseltme 1.40 mı, bugünkü 1.15 mi? 1.00'ün nedeni: aletler düz dikey yüzde
   durur ve yükseltmenin üstü göz hizasının (1.62) altında kalır.
6. **Periskop.**
   - Beklerken alt ucu GDD'deki 1.94'e yükseltilsin mi (bugün 1.83)?
   - Periskop kullanılırken yan yollar 1.37–1.41 olur. 1.4 kuralı kullanım anında da geçerli mi?
7. **HOT lambasının rengi.** §12 kırmızıyı torpido alarmıyla karışmasın diye dışlıyor. Amber mi olsun?
8. **Zemin kapağı.** Kapak taşınır (önerim) ya da masa ayaklı olur.
9. **Kule.** S1 (bütün kule +0.8 m öne, önerim) mi, S2 (yalnız öne uzatma) mı?
