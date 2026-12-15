# Faz B — Radar odası (oda 2) büyük yerleşim planı (TASLAK)

Tarih: 2026-12-14 · Yazan: level-designer (Claude Code) · Dal: `v0.40-turan_kaptanMekanikleri` · Durum: **taslak, kullanıcı onayı bekler**
Girdi: `Temp/radar_dump.txt` (ölçülü hiyerarşi), göz hizası resimleri `Temp/radar_a…h.png`, `FAZ_B_KAPTAN_YERLESIM.md` (biçim ve
ayrıntı düzeyi), `MODEL_NOTLARI.md` (`DEC_K_W_*`), `MAIN_GDD.md` (*Radyo ve sonar*, *Karşı torpido*, *Radar odası* satırı),
`production/steam-scope/gemi.html` (`radar`, `mayin`).

**Kapsam:** yalnız plan. Unity ya da Blender'a dokunulmadı. Mekanik eklenmez, ❓ AÇIK soru kapatılmaz. Hidrofon kulaklığı
**kullanıcının yeni fikridir, GDD'de yoktur**; bu plan yalnız parçalarına yer açar, GDD'ye yazılmaz.

**Eksenler (Unity, metre):** x = enine (iskele −, sancak +), **y = yukarı**, z = boyuna (baş +). Blender (x, y, z) = Unity (x, z, y).
Konum, aksi yazmadıkça **sınır kutusu**dur. Oda: kıç perde z 7.70 (Yatakhane), baş perde z 13.70 (Kaptan odası), duvarlar x ±2.06,
zemin y 0. Zemin ≈ 4.12 × 6.00 = 24.7 m².

**Toolkit notu:** `level-rules` içindeki gezegen çerçevesi, asset whitelist ve demo kütüphanesi burada geçmez (gemi Blender'da
`UP_*` malzemeleriyle kurulur). Geçen kurallar: hiçbir şey havada durmaz ve başka bir şeyin içine girmez; hiçbir şey yerin anlamını
bozmaz; her öğenin "kim koydu, ne yapıyordu" cevabı vardır; öğeler bağlı sahnelerdedir; yol ≥ 1.4, istasyon önü ≥ 1.2.

**Tür etiketleri:** **MEKANİK** (kod bağlanır ya da bağlanacak), **GÖSTERGE** (oyuncuya bilgi verir, kod gerekmeyebilir),
**SÜS** (statik dekor).

**Bir ölçüm farkı:** brief, ACOUSTIC RECEIVER'ın ön yüzünün kıça (−z) baktığını söylüyor. Döküm ise ön paneli, isim plakasını ve
düğmeleri z 11.82–11.92'de, yani **+z (baş) tarafında** gösteriyor (`Sonar_Removable_Front_Panel` z 11.82..11.85,
`Sonar_English_Nameplate` z 11.86); `radar_a` resmi de onu başa bakar gösteriyor. Plan dökümü esas aldı. Hangisi olursa olsun
hedef aynıdır: ön yüz yürüme yoluna (−x) bakar.

---

## 1. Geçişler (kısa)

| Geçiş | Bu odada |
|---|---|
| 1 Niyet | Geminin "kulağı". İskelede radyocu frekansı tutar, Mors'u tebeşir tablosundan çözer ve radarı açar; sancakta sonarcı mayın işaretler; yeni fikirde üçüncü oyuncu çalıntı Amerikan alıcısının kulaklığını takıp düşman denizaltısı dinler. Duygu: "dar, sıcak, vızıldayan bir dinleme odası; Amerikan aletleri, üstlerinde Rusça bant". Ekip kıç kapaktan (Yatakhane) girer, ortadaki yoldan baş kapağa (Kaptan) geçer. Süre: radyocu ve sonarcı uzun süre burada, öteki ekip geçerken. |
| 2 Balon | Kıç kapak → [yangın istasyonu · kayıt rafı] → [tebeşir tablosu ‖ mayın sonarı] → [dinleme masası ‖ hidrofon] → [konuşma borusu · ЗИП dolabı] → baş kapak. Bütün istasyonlar duvarda, yol ortada düz bir koridordur. |
| 3 Greybox | Kapsül 1.75 × 0.5 (r 0.25). Yol ≥ 1.4, istasyon önü ≥ 1.2, kapak yolları \|x\| ≤ 0.8 (kıçta z 7.70..8.70, başta z 12.70..13.70, y 2.0'a kadar boş). Eşik ≤ 0.1, paspaslar 0.012. Çarpıştırıcılar basit kutu. Sayılar §5'te. |
| 4 Deneme | §8. |
| 5 Sanat | Jam görünüşü: zeytin gövde, bej rafler, fildişi kadran, kâğıt etiket, yarısı kalkmış Rusça bant. Yeni parçalar jam kabini ayrıntısında (pah, cıvata, gerçek 3D yazı). |
| 6 Dekor | §4 ve §4.5. |
| 7 Işık | Yeni Light yok. Tek tavan lambası (`Light_Lamp0`) kalır; ekranlar, kilit lambası ve sonar lambaları yalnız emisyonla parlar. Savaş feneri süstür, ışık vermez. |

**Tempo (oda ölçeğinde):** kıç kapaktan girince göz önce yeşil parlayan iki ekrana (iskelede dinleme masası, sancakta mayın sonarı)
gider; yol ikisinin arasından baş kapağa ve onun ardındaki Kaptan odasının cam kubbesine akar.

---

## 2. Kimlik ve sahneler

**Kimlik:** Sovyet ekibin Amerikan dinleme odasını kendi dinleme postasına çevirdiği yer: Amerikan alıcıları ve kayıt rafları,
üstlerinde Rusça bant, duvarda tebeşirle Mors tablosu ve en iyi sonarcının ödül flaması.

| Sahne | Dayanak | Ne yapılıyor | Parçalar |
|---|---|---|---|
| R1 Radyo ve Mors | iskele dinleme masası + tebeşir tablosu | frekansı tut, Mors'u tablodan çöz, kelimeyi gir | temas CRT, radyo, klavye, tebeşir tablosu + tebeşir tepsisi, Mors kelime defteri, afiş üçlüsü, kablo demetleri, buat (9) |
| R2 Mayın sonarı | sancak ST07 | yolu tara, mayını işaretle | ST07, iz topu, MARK, nervürlü paspas, ABD ses imi tablosu (5) |
| R3 Dinleme postası (yeni fikir) | sancak hidrofon masası | kulaklığı tak, menzil kademelerini dinle | alıcı (döndürülmüş), dar masa, kulaklık + kanca + kıvrık kablo, temas defteri, ödül flaması, gövde geçiş rakoru, buat, paspas (9) |
| R4 Kayıt | kıç sancak raf | Amerikan seslerini kâğıda yazdırmak | kayıt rafı (kâğıt penceresi), üstte kâğıt rulo sepeti, altında "SONAR TAPES" dolabı (iskele, tablonun altı), kablo inişi (4) |
| R5 Yedek ve hat | baş sancak + baş iskele köşe | gemiyi ayakta tutmak | ЗИП dolabı + tüp kutuları, iki vana hattı, süpürgelik boruları (5) |
| R6 Sessizlik | perdeler | "burada ses yapma" | QUIET levhası + "ТИШИНА", KNOW YOUR ENEMY afişi, kopya notu, savaş feneri (4) |

---

## 3. Üstten kroki (ölçekli değil; z yukarı = baş)

```
 z        x: -2.06 (iskele)                    0                    +2.06 (sancak)
13.70 ===[kapak kanadı?]======= OVAL KAPAK → KAPTAN ===== QUIET levhası ======== 
13.20 |VANA-P (13.10..13.30)        ║ kapak yolu |x|<=0.8 ║        VANA-S (13.44..13.64)|
12.98 |┌ DİNLEME MASASI ┐                                  ┌ ЗИП DOLABI  z12.80..13.40|
      |│ radyo R-4      │                                  └ (eski RackPort)          |
12.30 |│ (z11.90..12.90)│                                     KONUŞMA BORUSU 12.30..12.60|
12.22 |│ x -1.99..-1.15 │ [paspas]          ·          [paspas] ┌ HİDROFON (ön -x)    |
      |│ temas CRT      │ -1.13..-0.33              0.40..1.30 │ dar masa x1.44..2.04  |
11.06 |│ (z10.66..11.74)│                                      └ z 11.06..12.22  flama |
10.80 |└ afişler y1.47+ ┘                                       KULAKLIK + kanca, buat  |
10.62 |┌ TEBEŞİR TABLOSU (TAŞINIR) z 9.04..10.52 ┐               ┌ MAYIN SONARI ST07    |
      |│ altında SONAR TAPES dolabı 9.15..10.40  │  [paspas]      │ z 9.38..10.62        |
 9.04 |└─────────────────────────────────────────┘ 0.35..1.15    └ ses imi tablosu (üst)|
 8.51 |YANGIN İST. (yerinde 8.09..8.51)                           ışık şalteri 8.90..9.10|
 7.90 |                              ║ kapak yolu ║               ┌ KAYIT RAFI 7.90..8.90|
 7.70 ===KNOW YOUR ENEMY========== OVAL KAPAK ← YATAKHANE ===== kopya notu · FENER ====
```

**Yol:** tek düz koridor, x ≈ −1.15..1.19 arası; en dar sabit yer dinleme masası ↔ hidrofon (2.56).

---

## 4. Makro liste (öğe öğe)

Karar sözcükleri: **KALIR / TAŞI / KALDIR / YENİDEN YAP / EKLE.** Bütün kökler **çarpıştırıcı çocuklarıyla (`COL_*`) birlikte**
taşınır. `MERGED_PF_SubV2_Room02_Radar` statik birleşik mesh olduğu için her taşımadan sonra **yeniden birleştirilir** (commit
5024012'deki yöntem).

### 4.1 İskele duvarı

| # | Öğe | Karar | Hedef (x / y / z) | Neden | Tür |
|---|---|---|---|---|---|
| P1 | `FireStation` | **KALIR** | x −2.06..−1.85, y 0.55..1.55, z 8.09..8.51 | P2 tabloyu başa aldığı için yangın istasyonu yerinde kalır; arası 0.53 olur | MEKANİK |
| P2 | Tebeşir tablosu: `JM_Rad_Chalkboard`, `JM_Rad_ChalkFrameA/B/Top/Bot`, `JM_Rad_ChalkTray` + ayrı kök **`Jam_Morse_Chalk_Chart`** (onunla birlikte) | **TAŞI**, z **+0.53** | çerçeve x −1.99..−1.94, y 1.01..2.09, **z 9.04..10.52**; tahta z 9.08..10.48; tepsi x −1.99..−1.89, y 0.98..1.01, z 9.13..10.43; Mors yazıları z 9.30..10.26 | (1) yangın istasyonu ile çerçeve arasında bugün 0 boşluk var → 0.53. (2) GDD: tablo "radyonun yanında"; radyocunun yerinden (göz −0.6, 1.62, 12.4) tablo merkezine uzaklık ≈ 3.4 → ≈ 2.9 m. **Ama:** bu bakışta temas CRT kasası (x ≤ −1.43, y ≤ 1.40, z 10.66..11.74) tablonun baş yarısında **y ≈ 1.26 altını** saklar (bugün de 4. grubun en alt satırları sınırda). Taşınırsa 4. grup (bugün y 0.98..1.58) y ≥ 1.30'a çıkarılmalı (MİKRO 3) ya da oyuncu 0.3 m geri adım atar. Bu yüzden P2 ile P2-alt **eşit seçenektir** (açık soru 5). (3) Tepsi ucu 10.43, dinleme masası tablası 10.62 (y 0.77, tepsi y 0.98'de): 0.19 pay; cihaz kasası 10.66: çerçeveyle 0.14 | MEKANİK (okuma) |
| P2-alt | (seçenek) tablo yerinde, yangın istasyonu kıça | — | `FireStation` z 7.94..8.36 (−0.15), arası 0.15 | daha az iş, ama okuma mesafesi aynı kalır ve kıç perdenin çerçevesine yaklaşır (NOT ASSESSED) | — |
| P3 | Afiş şeridi `Jam_Decor_WallRadio` (Silent Service, ABD haritası, Mayıs 1985 takvimi, "Call Mom" notu) | **TAŞI**, y **+0.25** | x −2.06..−2.04, **y 1.47..2.02**, z 10.80..12.10 (aynı) | cihaz kasaları y 1.40'a kadar çıkıyor ve x −1.91'e kadar duvardan çıkıyor; bugün yalnız y 1.40..1.77 görünüyor. Göz (−0.8, y 1.62)'den afiş altına (x −2.06, y 1.47) bakış çizgisi kasa ön üst kenarında (x −1.43) y ≈ 1.55'tedir > 1.40: afişin tamamı görünür. Üst sınır: bilinen güvenli yükseklik tebeşir çerçevesi üstü 2.09; duvar borusunun alt yüzü NOT ASSESSED | SÜS |
| P4 | `Jam_Station_Soviet_Listening` (temas CRT + radyo + klavye + çelik masa) | **KALIR** | x −1.99..−1.15, y 0..1.40, z 10.62..12.98 | mekaniğin kendisi; kod adları ve TutorialSetup noktaları bu köke göre (§9) | MEKANİK |
| P5 | `DEC_R_Mat_Radar` | **YENİDEN YAP** (nervürlü lastik) ve **TAŞI** | x **−1.13..−0.33**, y 0..0.012, z **11.20..12.40** | bugün x −1.24'ten başlıyor, masa önünün (−1.15) altına 0.09 giriyor; düz siyah kare zemin kapağı gibi okunuyor. Yeni: 12 mm, boyuna 6 mm aralıklı kabarık nervür, pahlı ve hafif kalkık köşeler, koyu yeşil-gri lastik, yürüme yerinde açık aşınma. Kaptan odasındaki dümen paspasıyla aynı aile | GÖSTERGE (durulacak yer) |

### 4.2 Sancak duvarı

| # | Öğe | Karar | Hedef (x / y / z) | Neden | Tür |
|---|---|---|---|---|---|
| S1 | `PR02_RackStbd` (kıç raf) → adı **`PR02_RackAft`** (`COL_PR02_RackStbd` → `COL_PR02_RackAft`) | **YENİDEN YAP** (kimlik) + **TAŞI** (duvara) | x **1.45..2.04**, y 0..1.90, z 7.90..8.90 | iki raf birebir aynı (variety kuralına aykırı) ve duvardan 0.14 açıkta duruyor. Yeni kimlik: **SONAR KAYIT RAFI**. Orta bölmede cam pencere arkasında basılı ses çizgisi kâğıdı (kayan şelale çizgileri, statik doku), yazıcı kolu, iki küçük düğme; alt çekmece yerine tel kâğıt tutucu ve içine sarkan kâğıt şeridi; ABD etiketi "SONAR RECORDER" ve Rusça bant "САМОПИСЕЦ". Üstteki kâğıt rulo sepeti (`DEC_R_PaperBasket`, `_Strap`, `DEC_R_PaperRoll0..2`) rafla birlikte **x +0.12** taşınır (sepet x 1.54..1.99, kayış 1.53..2.00; yerinde kalırsa raf önünden 0.07 taşar): yedek kâğıt. Kadran ve üçlü düğme sıraları kalkar (istasyon gibi okunmasın) | SÜS |
| S2 | `PR02_RackPort` (baş raf, yanlış adlı, sancakta) → adı **`PR02_RackFwd`** (`COL_PR02_RackPort` → `COL_PR02_RackFwd`) | **YENİDEN YAP** (kimlik) + **TAŞI** (duvara) | x **1.45..2.04**, y 0..1.90, z 12.80..13.40 | Yeni kimlik: **ЗИП (yedek parça) dolabı.** İki kapak, asma kilitli kilit dili (açılmaz), ABD şablon yazısı "ELECTRON TUBES · SPARES", üstünde Rusça bant "ЗИП". Kadran yok. Üstünde `DEC_R_W_TubeCartons` (§4.5). `.cs` dosyalarında `PR02_` araması sonuç vermedi; yeniden adlandırma güvenli görünüyor (prefab/sahne referansları NOT ASSESSED) | SÜS |
| S3 | `LightSwitch` | **KALIR** (varsayılan) | x 1.92..2.06, y 1.18..2.05, z 8.90..9.10 | raf duvara alınınca (S1) şalter raf önünden 0.6 değil 0.47 m içeride kalır. Seçenek: z 9.12..9.32'ye taşımak; ama resim d'de şalterin hemen başında bir gövde çerçevesi şeridi var (z ≈ 9.15, NOT ASSESSED) ve raf–ST07 arası 0.48 m'lik yuva kapsülden dar. Açık soru 9 | MEKANİK |
| S4 | `ST07_Sonar` (mayın sonarı) | **KALIR** | x 1.19..1.90, y 0..1.47, z 9.38..10.62 | yola bakıyor, GDD *Radar odası* | MEKANİK |
| S5 | `DEC_R_Mat_Sonar` | **YENİDEN YAP** (nervürlü) + küçük **TAŞI** | x **0.35..1.15**, y 0..0.012, z **9.45..10.55** | bugün masa kenarı (1.19) altına giriyor; P5 ile aynı model, 180° döndürülmüş varyant | GÖSTERGE |
| S6 | `Jam_Station_US_Stolen_Sonar` (ACOUSTIC RECEIVER) — **hidrofon dinleme postası** | **TAŞI** (döndür) + masa **YENİDEN YAP** | kök **−90° yaw** (+z → −x; fanlı uç kıça, kayış ucu başa döner). **Masa** `Sonar_Field_Table_*`: tabla x **1.44..2.04**, y 0.74..0.79, z **11.06..12.22**; arka ayaklar x 1.92..1.97 (süpürgelik borusu duvarda 2.00..2.06), ön ayaklar x 1.48..1.53. **Alıcı** `US_Sonar_Receiver`: kasa x 1.50..1.98, ön panel yüzü x 1.47, düğmeler x ≥ 1.41; y 0.85..1.45; z 11.12..12.16 (fan ucu 11.08). Çarpıştırıcı kutu x 1.44..2.04, y 0..1.45, z 11.06..12.22 | bugün ön yüz yola değil başa bakıyor, masa 1.16 × 0.73 ve yola x 0.83'e kadar çıkıyor. Mevcut masa döndürülürse ön kenar x ≈ 1.25 olur ve iki istasyon önü üst üste biner (§5 #13); bu yüzden masa 0.60 derinliğe indirilir. Kasa 0.48 derin, 0.04 pay | MEKANİK (yeni fikir, GDD'de yok) |
| S6a | `Hydro_Headset` (**EKLE**) | kulak üstü kulaklık: iki kapalı kap Ø 0.09, çelik bant, deri yastık, ABD etiket "PHONES"; kancada asılı | x 1.86..2.04, y 1.16..1.50, z **10.80..11.00** | ST07 (10.62) ile 0.18, masa (11.06) ile 0.06 pay; yoldan elle alınır. Oyuncu E ile takar (kullanıcı fikri). **Sorun:** 0.44 m'lik yuvada; kullanma yerinden (≈ 0.8, 11.6) alıcının kıç köşesi onu saklar ve resim d'ye göre z ≈ 10.7'de bir çerçeve şeridi var (NOT ASSESSED). **Seçenek B (görünür):** masanın ön-kıç köşesinde, tabla altına vidalı beşik kanca; kulaklık x 1.36..1.46, y 0.48..0.76, z 11.10..11.30. O zaman en dar yol 2.51, hidrofon ön alanı 0.16'ya iner (dinleme alanıyla arası 0.11). Açık soru 2 | MEKANİK |
| S6b | `Hydro_Headset_Hook` (**EKLE**) | duvar J-kancası, 2 vida | x 1.96..2.06, y 1.46..1.52, z 10.86..10.94 | kulaklığın taşıyıcısı (Hang) | MEKANİK (kulaklığın yuvası) |
| S6c | `Hydro_Headset_Cord` + `Hydro_Jack` (**EKLE**) | kıvrık siyah kablo; jak ön panelin kıç ucunda (1.47, 0.95, 11.20) | kablo jaktan kulaklığa sarkık halka, en alçak nokta y ≈ 0.90, iki ucu bağlı | kablo kulaklığı alıcıya bağlar, "bu kulaklık bu cihazın" der. Uzunluk ve oyuncuyu bağlayıp bağlamadığı açık soru 2 | MEKANİK |
| S6d | Menzil seçici: mevcut `Sonar_Manual_Tuning_Pivot` + `Sonar_Detent_1..3` | **KALIR**, yalnız etiket **YENİDEN YAP** | panelde (döndürülmüş yerinde) | "menzil halkalarında adım adım dinleme" için var olan 3 kademeli düğme kullanılabilir; etiket "RANGE" + bant "ДАЛЬНОСТЬ". Kademe sayısı açık soru 2 | MEKANİK (aday) |
| S6e | `Sonar_US_Waveform` (ekran katmanları bugün KAPALI) | **KALIR** | panelde | dinlerken dalga biçimi gösterebilir; açılıp açılmayacağı açık soru 2 | GÖSTERGE (aday) |
| S6f | `Sonar_Cooling_*`, `Sonar_Temperature`, `Sonar_Coolant_Amber_Lamp_*`, fan | **KALIR, dokunulmaz** | kökle birlikte döner | GDD *Radyo ve sonar* ❓ AÇIK (kıç cihaz soğutma bulmacası) bunlara bağlı; plan bu soruyu kapatmaz | MEKANİK (açık) |
| S6g | `Sonar_Crew_Note` ("DIAL -> FAN", `HandwrittenNotesSetup` adıyla arar) | **TAŞI** (yeni oturma yeri) | döndükten sonra panelin önünde x ≈ 1.35..1.49'a düşer, masa ön kenarı 1.44: 0.09 havada kalır. Yeni yer: kasa üstü, fanlı uca yakın, yatık: x 1.60..1.86, y 1.38..1.39, z 11.14..11.28 (taşıma tutamağı ayakları z ≥ 11.4) | masa derinleştirilirse (ön ≈ 1.32) iki ön alan 0.08 üst üste biner; not taşınır | SÜS (açık soruya bağlı) |
| S7 | `DEC_R_ContactLog_*` (temas defteri, pano) | **KALIR** | x 2.03..2.06, y 1.60..1.97, z 11.01..11.26 | artık tam hidrofonun kıç ucunun üstünde: sonarcının duyduğunu yazdığı defter. Alıcı üstü y 1.45, defter altı 1.60 | SÜS |
| S8 | `DEC_R_Pennant` (düz kırmızı dikdörtgen) | **YENİDEN YAP** (önerim) | x 2.03..2.06, y **1.56..1.90**, z **11.88..12.08** (aynı yer) | bugün hiçbir şey olarak okunmuyor. Yeni: Sovyet sosyalist yarış ödül flaması, sivri beşgen 0.20 × 0.30, kırmızı kadife, alt kenarlarda altın saçak, altın yıldız ve 3D yazı "ЛУЧШИЙ АКУСТИК" (en iyi akustikçi), iki püsküllü kordon, duvar kancasında (Hang). Kaptan odasındaki hizmet flamasından farklı (ödül, kişisel gurur). Alıcı üstü 1.45 ile 0.11, konuşma borusu 12.30 ile 0.22 pay. Seçenek: **KALDIR** (açık soru 3) | SÜS |
| S9 | `TalkTube` | **KALIR** | x 1.66..2.06, y 1.46..2.30, z 12.30..12.60 | GDD her odada bir boru | MEKANİK |
| S10 | `PR02_SpareCrate` (renderer yok) | **KALDIR** | — | boş nesne; `.cs`'te adı geçmiyor | — |

### 4.3 Zemin

| # | Öğe | Karar | Hedef | Neden | Tür |
|---|---|---|---|---|---|
| F1 | `DEC_R_Mat_Hydro` | **EKLE** (P5 modeli) | x **0.40..1.30**, y 0..0.012, z **11.15..12.15** | hidrofonda durulacak yer. Dinleme paspasıyla arasında 0.73 çıplak zemin kalır: iki ayrı istasyon okunur | GÖSTERGE |
| F2 | Zemin muayene kapağı (`radar_b`, `radar_f`'te görünen, gövde mesh'inde) | **KALIR** | yeri NOT ASSESSED | paspaslar ona binmemeli; bina eden kapak sınırını ölçüp F1/P5/S5 ile çakışmayı kontrol eder. Kapak Kaptan odasındaki gibi x ±0.57 ise ve paspasların z aralığına düşüyorsa yedek genişlikler: P5 x −1.13..−0.62, S5 x 0.62..1.15, F1 x 0.62..1.30 | SÜS |
| F3 | `DEC_R_W_FloorScuffs` | **EKLE** | kıç kapak → baş kapak koridoru; istasyon önlerinde koyu aşınma | yalnız doku (decal), gölge yok | SÜS |

### 4.4 Perdeler

| # | Öğe | Karar | Hedef | Neden | Tür |
|---|---|---|---|---|---|
| B1 | `DEC_R_Poster_Subs` (KNOW YOUR ENEMY, kıç perde) | **KALIR** | x −1.60..−1.20, y 1.30..1.80, z 7.71 | ABD afişi Sovyet denizaltılarını gösteriyor; W11 tersi (Sovyet elinden ABD denizaltıları) | SÜS |
| B2 | `DEC_R_CribNote` | **KALIR** | x 0.91..1.05, y 1.45..1.65, z 7.71 | | SÜS |
| B3 | `DEC_R_W_Lantern` | **EKLE** | savaş feneri (sarı gövde, kalın cam, braket), ışık yok; x 0.98..1.22, y 1.86..2.12, z 7.70..7.92 (kıç perde, sancak) | gerçek denizaltıda her bölmede var. Kopya notu ile 0.21, kıç alarm lambası (x ≥ 1.36, y ≥ 2.21) ile ayrı. Kapak çerçevesinin x genişliği NOT ASSESSED (kapak \|x\| ≤ 0.56) | SÜS |
| B4 | `DEC_R_W_QuietSign` | **EKLE** | pirinç levha "QUIET — SONAR WATCH IN PROGRESS" + yarısı kalkmış bant "ТИШИНА"; x 0.85..1.25, y 1.50..1.80, z 13.68..13.70 (baş perde, sancak, yüzü −z) | dinleme odasının kuralı; Kaptan'a geçerken görülür. Açık kapak kanadı iskele tarafında (resim c); kanat sınırı NOT ASSESSED | SÜS |

### 4.5 Duvar giydirmesi — `DEC_R_W_*` (yalnız süs, statik)

Kaptan §6 kuralları geçer: istasyon yanında duvardan derinlik ≤ 0.12 ya da alt kenar y ≥ 2.0; şalter/vana etiketinde işlev adı yok;
yeni kırmızı lamba yok; yeni ibreli kadran yok (sinyal ibresi ve sıcaklık kadranıyla karışmasın). Kaptan setinin kopyası değil:
burada konu **kablolar ve dinleme**.

| # | Ad | Ne | Unity sınır kutusu | Dayanak | Neden (kim koydu) |
|---|---|---|---|---|---|
| W1 | `DEC_R_W_SkirtP` | süpürgelik boyunca 2 boru (conduit) Ø 0.04, kelepçeli; iki parça: W9 dolabının iki yanına rakorla girer, uçları kıç perdeye ve duvara kıvrılarak girer | x −2.06..−2.00, y 0.40..0.50, z **7.80..9.13** ve **10.42..13.08** (W7 hattı 13.16'da; boru ondan önce duvara kıvrılır) | duvar | elektrik hattı. Yangın panosu y ≥ 0.55, masa ayakları x ≥ −1.96, arka kiriş y ≤ 0.18: çakışma yok |
| W2 | `DEC_R_W_SkirtS` | aynı, sancak; raflara ve W4 buatına rakorla girer | x 2.00..2.06, y 0.40..0.50, z 8.90..12.80 | duvar | rafların ve alıcının beslemesi. Masa arka ayağı x ≤ 1.97 |
| W3 | `DEC_R_W_JBoxP` | buat kutusu, "DANGER 115 V" etiketi, 4 cıvata | x −2.06..−1.97, y 0.28..0.58, z 11.25..11.55 | duvar, masa altı | dinleme masası cihazlarının beslemesi. Ayak (z 11.81) ve kiriş (y ≤ 0.18) ile çakışmaz |
| W4 | `DEC_R_W_JBoxS` | buat kutusu, "DANGER 115 V" | x 1.97..2.06, y 0.30..0.58, z 10.70..10.94 | duvar, kulaklığın altı | alıcının güç kablosu (`Sonar_Rear_Power_Lead`, döndükten sonra duvar tarafında) ve ST07 kablosu buraya girer. Çerçeve z ≈ 10.7'deyse buat 10.76..11.00'e kayar |
| W5 | `DEC_R_W_CablesP` | 2 kablo demeti Ø 0.025, her 0.25 m'de duvar kelepçesi | temas CRT kasası arkası (−1.91, 1.00, 11.00) ve radyo kasası arkası (−1.91, 1.00, 12.40) → duvar x −2.04 → tabla ile duvar arasındaki 0.07 aralıktan aşağı → W3 | kasa arkası, duvar | "cihazdan duvara kablo yok" eksiği |
| W6 | `DEC_R_W_HullGland` | kalın zırhlı kablo Ø 0.04 alıcı arkasından (1.98, 1.20, 11.60) duvara, aşağı inip gövde geçiş rakoruna; rakor plakası "HULL PENETRATION · SONAR" | rakor x 1.96..2.06, y 0.10..0.30, z 11.50..11.70 (masa altı, ayaklar arasında) | duvar | çalıntı Amerikan alıcısı gerçekten gövdeye bağlanmış: hidrofon fikrinin hikâyesi |
| W7 | `DEC_R_W_ValveP` | dikey deniz suyu hattı Ø 0.08 + kırmızı volanlı vana (Ø 0.20, y 1.15, yüzü +x), künye "SW 4"; **dönmez** | hat x −2.02..−1.94, y 0..2.10, z 13.16..13.24; volan x −1.93..−1.90, z 13.10..13.30 | zemin + duvar | gerçek hat. Dinleme masası (12.98) ile 0.12. Açık kapak kanadı ile çakışma NOT ASSESSED |
| W8 | `DEC_R_W_ValveS` | aynı, "HYD 4", siyah volan | hat x 1.94..2.02, y 0..2.10, z 13.50..13.58; volan x 1.90..1.93, z 13.44..13.64 | zemin + duvar | ЗИП dolabı (13.40) ile 0.04; baş perde flanşı NOT ASSESSED. Flanş sığdırmazsa W8 düşer |
| W9 | `DEC_R_W_LockerP` | alçak çift kapılı dolap, şablon "SONAR TAPES", Rusça bant "ЛЕНТЫ", asma kilit (açılmaz); kutu çarpıştırıcı | x −2.06..−1.81, y 0..0.85, z 9.15..10.40 | zemin + duvar, tablonun altı | kayıt rafının kasetleri (R4); tablonun altındaki çıplak alt duvarı doldurur. Üstü 0.85 < tepsi 0.98 |
| W10 | `DEC_R_W_TubeCartons` | 3 karton tüp kutusu (0.18 × 0.12 × 0.10), lastik gergiyle bağlı | x 1.55..1.95, y 1.90..2.02, z 12.88..13.32 | ЗИП dolabı üstü (Stack) | yedek tüpler. Gövde eğriliğiyle çakışma NOT ASSESSED |
| W11 | `DEC_R_W_SigChart` | Kiril el yazısıyla ABD denizaltı ses imi tablosu (Los Angeles, Sturgeon, Permit siluetleri, pervane notları), raptiyeli kâğıt | x 2.04..2.06, y 1.60..2.00, z 9.55..10.35 | sancak duvarı, ST07 üstü | KNOW YOUR ENEMY afişinin Sovyet karşılığı; ST07 üstü y 1.47 |
| W12 | `DEC_R_W_DeskLog` | açık Rusça defter + kalem, Mors kelimeleri yazılı (DAL…), yatık | x −1.34..−1.16, y 0.77..0.79, z 12.60..12.90 | dinleme masası tablası (Stack/Lying) | radyocunun defteri. Kazanç düğmesi y ≥ 0.91, eli engellemez. Defter yalnız süs, mekanik değil |
| W13 | `DEC_R_W_RackCables` | her rafın üst arka köşesinden gövdeye kısa esnek kablo demeti | raf üstü (1.98, 1.90) → duvar y ≈ 2.05 | raf üstü + duvar | raflar havada "takılı değil" görünmesin. Eğrilikte nereye girdiği NOT ASSESSED |
| W14 | `DEC_R_W_Grime*` | pas akıntısı (boru kelepçeleri altı), el izi (dinleme masası yanı, raf kapakları), su lekesi (kıç perde, afiş altı), ayakkabı izi (ST07 ve masa ayak dibi); `UP_k_grime_decal`, saydam, gölge yok | iki duvar, iki perde | yüzey | jam yoğunluğu |
| F3 | `DEC_R_W_FloorScuffs` | §4.3 | | | |

**Yoğunluk** (level-rules §7: 24.7 m², ≥ 1 grup / 8 m², duvarda ≥ 1 parça / 3 m):
- Zemin grupları: 3 paspas + muayene kapağı + aşınma = 5 ≥ 3.1. GEÇER.
- İskele duvarı (6.0 m): yangın ist., tablo + dolap, afişler, dinleme masası + kablolar + buat, vana, süpürgelik boruları. En büyük
  boşluk (alt duvar) yok; üst duvarda tablo ile afiş arası 0.28.
- Sancak duvarı: kayıt rafı, şalter, ST07 + ses imi tablosu, kulaklık + buat, hidrofon + defter + flama + rakor, boru, ЗИП dolabı,
  vana, süpürgelik. En büyük boşluk ≤ 0.25.
- Ayrı parça çeşidi ≥ 12 (yeni olarak 14 `DEC_R_W_*` ve 4 `Hydro_*`).

---

## 5. Açıklık kontrolleri (sayılar)

Kapsül r 0.25. Sabit geometri arası, gövde yüksekliğinde (y 0..1.75). Hepsi plan sınır kutularından hesaplandı.

| # | Yer | Arasında | Açıklık | Eşik | Sonuç |
|---|---|---|---|---|---|
| 1 | Kıç kapak yolu \|x\| ≤ 0.8, z 7.70..8.70, y ≤ 2.0 | yangın −1.85, kayıt rafı 1.45, fener x ≥ 0.98 (perde yüzünde) | içinde bir şey yok | boş | GEÇER |
| 2 | z 7.70–8.90 | yangın −1.85 ↔ kayıt rafı 1.45 | 3.30 | 1.4 | GEÇER |
| 3 | z 8.90–9.15 | yangın/tepsi ≤ −1.85 ↔ şalter 1.92 (yerinde) | 3.77 | 1.4 | GEÇER |
| 4 | z 9.15–10.40 | tape dolabı −1.81 ↔ ST07 kenarı 1.19 | 3.00 | 1.4 | GEÇER |
| 5 | z 10.40–10.62 | tepsi −1.89 ↔ ST07 1.19 | 3.08 | 1.4 | GEÇER |
| 6 | z 10.62–11.06 | dinleme masası −1.15 ↔ kulaklık 1.86 | 3.01 | 1.4 | GEÇER |
| 7 | z 11.06–12.22 (**en dar**) | dinleme masası −1.15 ↔ hidrofon düğmeleri 1.41 | **2.56** | 1.4 | GEÇER |
| 8 | z 12.22–12.80 | −1.15 ↔ boru ağzı 1.66 | 2.81 | 1.4 | GEÇER |
| 9 | z 12.80–13.40 | masa (≤ 12.98) / vana −1.90 ↔ ЗИП 1.45 | 2.60 | 1.4 | GEÇER |
| 10 | Baş kapak yolu \|x\| ≤ 0.8, z 12.70..13.70 | masa −1.15, ЗИП 1.45, vanalar \|x\| ≥ 1.90, QUIET levhası x ≥ 0.85 (perde yüzünde) | içinde bir şey yok | boş | GEÇER (kapak kanadı NOT ASSESSED) |
| 11 | Dinleme masası önü | −1.15 → 0.05; ilk engel hidrofon 1.41 | 2.56 | 1.2 | GEÇER |
| 12 | Hidrofon önü | 1.41 → 0.21; ilk engel masa −1.15 | 2.56 | 1.2 | GEÇER |
| 13 | **İkisi aynı anda kullanılırken** | ön alanlar [−1.15, 0.05] ve [0.21, 1.41], aradaki boşluk | **0.16** | 1.4 | **SINIRDA** (Kaptan periskopundaki durumun aynısı). Masa döndürülüp eski derinlikte kalsaydı ön kenar ≈ 1.25, alanlar −0.04 üst üste binerdi. Açık soru 1 |
| 14 | ST07 önü | 1.19 → −0.01; ilk engel tape dolabı −1.81 | 3.00 | 1.2 | GEÇER |
| 15 | Tebeşir tablosu okuma | −1.89 → −0.69; ST07 alanı −0.01'e kadar | 0.68 boşluk (z 9.38..10.40) | 1.4 (ikisi kullanılırken) | SINIRDA; bugün de böyle. Tablo okunurken kısa süreli, kabul önerilir |
| 16 | Yangın istasyonu önü | −1.85 → −0.65 | boş | 1.2 | GEÇER |
| 17 | Işık şalteri önü | 1.92 → 0.72 (yerinde, raf yanı) | boş | 1.2 | GEÇER (taşınırsa 0.48 m yuvada: SINIRDA) |
| 18 | Konuşma borusu önü | 1.66 → 0.46; masa −1.15 | 2.81 | 1.2 | GEÇER |
| 19 | Baş üstü | yol üstünde 1.75 altında hiçbir şey yok; fener ve levha perdede, raf üstü kutular x ≥ 1.55 | — | > 1.75 | GEÇER |
| 20 | Eşikler | paspaslar 0.012 | < 0.1 | 0.1 | GEÇER |

---

## 6. Tris bütçesi (oda 80–100k)

Odanın bugünkü tris sayısı **NOT ASSESSED** (main session ölçmeli: `MERGED_PF_SubV2_Room02_Radar` + hareketli parçalar). Eklenenlerin
tahmini: kulaklık + kablo + kanca + jak ≈ 5k; kayıt rafı penceresi/yazıcı ≈ 2.5k; ЗИП kilit + tüp kutuları ≈ 2k; flama (saçak,
püskül, 3D yazı) ≈ 2k; 3 paspas (nervür) ≈ 2k; 2 vana ≈ 5k; fener ≈ 2k; 2 buat + rakor ≈ 2.5k; kablolar ≈ 4k; süpürgelik boruları
≈ 3k; tape dolabı ≈ 2k; levha, tablolar, defter ≈ 1.5k. **Toplam ≈ +33k.** Rafların kadranları ve düğme sıraları kalkınca ≈ −2k.
Bugünkü sayı 67k'yı geçiyorsa öncelik sırası: vanalardan biri (W8), raf kabloları (W13), tüp kutuları (W10) düşer.

---

## 7. MİKRO listesi (ayrı tur, makro bittikten sonra)

1. `DEC_R_ContactLog_Hook` x 2.14'e, `DEC_R_Pennant_Hook` x 2.11'e uzanıyor; duvar 2.06. Kanca yalnız vida/ayak kısmıyla girmeli;
   duvar arkasından görünüyorsa kısalt.
2. Tebeşir çerçevesi arkası x −1.99, duvar −2.06: 0.07 havada. Çerçeve duvara otursun ya da 2 konsol eklensin.
3. `Chalk_Group_4_Text (2)` y 0.98'den başlıyor, tahta altı 1.05: yazı tahtadan taşıyor (tepsiye iniyor). Yukarı al.
4. "Call Mom" notu afiş taşınınca takvimin alt kenarına ya da radyo kasasının üst kenarına iliştirilsin, havada kalmasın.
5. Dinleme masası ve hidrofon masası ayakları: zemine oturma, ayak pabuçları (y 0..0.01).
6. Alıcı döndükten sonra `Sonar_Field_Tie_Down` kayışları yeni masa kenarına göre (kayış masaya bağlanmalı, havada değil).
7. `Sonar_Rear_Power_Lead` döndükten sonra W4 buatına giden yola uzatılsın.
8. Raflar duvara alınınca ışık şalterinin borusu (`LightSwitch_Conduit`, y 1.50..2.05) rafla çakışmıyor mu (raf z ≤ 8.90, şalter ≥ 9.12).
9. Paspas köşeleri: zemin dikişleriyle z-fight yok (y 0.001 kaldır).
10. Afiş şeridi y 2.02 üstü ile duvar borusu kelepçeleri arası.
11. Bütün yeni Rusça bantlar: yarısı kalkmış kıvrım, gerçek 3D kalınlık (0.5 mm), z-fight yok.
12. Fener braketi ve levha vidaları perdeye otursun; kanat menteşesi yakınında çakışma kontrolü.
13. Kablo demetleri kelepçe noktaları dışında duvara değmesin/girmesin (≤ 0.02).
14. Yan yana kontrol: jam kabini ile ayrıntı düzeyi (kullanıcı kuralı).

---

## 8. Yapımdan sonra deneme listesi

1. Kapsül (r 0.25, h 1.75) yürüyüşü: kıç kapak → koridor → baş kapak → geri; takılma ve 0.1'den yüksek basamak yok.
2. Radyocu masada, hidrofoncu kulaklıkla dururken üçüncü oyuncu geçebiliyor mu (§5 #13)?
3. Radyocunun durduğu yerden tebeşir tablosu başını çevirince okunuyor mu (Caveat Brush yazı, 2.9 m)?
4. Kulaklık yoldan görünüyor ve E ile alınabilecek yerde mi; kablo sarkması bir şeye girmiyor mu?
5. Paspaslar artık "kapak" gibi değil paspas gibi okunuyor mu (iki kişiye sor)?
6. Ekran görüntüleri: üstten 1; göz hizasından (1.62) 4: kıç kapaktan, baş kapaktan, iskele duvarı, sancak duvarı.
7. Tutorial ve handbook çekimleri (`TutorialSetup`, `CaptureHandbook`) dinleme masasını hâlâ doğru çerçeveliyor mu (masa taşınmadı).

---

## 9. Korunan adlar ve yapan için notlar

- Kodun aradığı adlar (grep, `.cs`): `Radio_Knob_Left/Right_Pivot`, `Radio_Dir_*_Pivot`, `Radio_Lock_Lamp_Lens`, `Radio_Pressed_Case`,
  `Radio_Knob_Right_Number_*`, `Radio_Knob_Right_Label`, `Radio_Dial_Right_Labels`, `Keyboard_Key_*_Pivot`,
  `Keyboard_Key_Backspace/Enter_Pivot`, `Screen_Sonar_Code`, `Screen_Sonar_Input`, `Screen_Radio_Display`,
  `Listening_Receiver_Rack`, `Listening_Pressed_Case`, `Listening_Escutcheon`, `Listening_Contact_CRT_Display_Layers`,
  `Listening_Contact_CRT_Phosphor_Glass`, `Morse_Chalk_Chart` (`ShipPower.textRootNames`), `Sonar_Note_Hand` / `Sonar_Note_Paper`
  (`HandwrittenNotesSetup`), `FireStation`, `TT_TalkTube_*`, `PF_SubV2_LightSwitch`, `Jam_TorpedoAlarm_02_*`, `Light_Lamp0`.
- `ST07_*`, `Sonar_Cooling_*`, `US_Sonar_Receiver`, `PR02_*`, `DEC_R_*` için `.cs` araması sonuç vermedi (prefab ve sahne içi
  referanslar NOT ASSESSED).
- Kökler `COL_*` çocuklarıyla taşınır; yeniden adlandırılan raflarda `COL_PR02_*` de yeniden adlandırılır.
- Taşımadan sonra `MERGED_PF_SubV2_Room02_Radar` yeniden birleştirilir.
- Yeni mekanik parça adları (`Hydro_Headset`, `Hydro_Headset_Hook`, `Hydro_Headset_Cord`, `Hydro_Jack`) öneridir; kodu yazacak kişi
  değiştirebilir. Her model için `MODEL_NOTLARI.md`'ye süs/mekanik notu yazılmalı (bu plan o dosyaya dokunmadı).

---

## 10. NOT ASSESSED

- **Gövde çerçevelerinin z yeri ve flanş derinliği.** Resim c'de tablonun arkasından ve afişlerin yanından, resim d'de şalterin başında
  (z ≈ 9.15) ve ST07 ile temas defteri arasında (z ≈ 10.7) koyu dikey şeritler var. Kulaklık kancası (A), W4 buatı ve W9 dolabı
  bunlara göre kaydırılabilir. Tablonun z 9.04..10.52'ye taşınması, vanalar, buatlar ve dolap bunlara göre kontrol edilmeli. Bir çerçeve çakışırsa öğe en
  yakın çerçeve aralığına kaydırılır (tablo için en çok ±0.10).
- **Zemin muayene kapağının sınırı** (resim b, f): paspaslarla çakışma.
- **Baş perdedeki açık kapak kanadı** (iskele tarafı, resim c): W7 vanası ve QUIET levhasıyla çakışma.
- **Duvar borusunun alt yüzü** (y ≈ 2.1–2.2 sanılıyor): afişlerin, fenerin ve raf üstü kutuların üst sınırı.
- **Gövde eğriliği** y 1.9 üstünde: raflar duvara yaslanabilir mi (x 2.04), raf üstü kutular ve kablolar sığar mı.
- **Odanın bugünkü tris sayısı** (§6).
- **Kapak çerçevelerinin x genişliği** (fener x 0.98, levha x 0.85).
- **Hidrofon mekaniğinin ölçüleri** (kablo uzunluğu, kademe sayısı): kullanıcı kararı bekliyor.
- Gerçek mesh mesafeleri: hepsi dökümdeki sınır kutularından hesaplandı.

---

## 11. Açık sorular (yalnız kullanıcı karar verir)

**Kullanıcı kararları (2026-12-15):**
- Flama (#3) ve paspaslar (#4): **yeniden yapılır**, jam demosunun detay seviyesine göre yeniden modellenir.
- Hidrofon (#2, kısmen): menzil **halkalıdır** (0–150, 150–250, 250–500, 500–750, 750–1000 m); ekranda dikey bir çubukta halkalar sıralı, oyuncu fare tekerleğiyle halkaya gelir, o halka 4–5 sn dinlenir. Elektrik kesilince kapanır. Kuralları `MAIN_GDD.md` › *Hidrofon*. Kodu mby/Claude yazar.
- Yangın istasyonu: tüpün sağına dikey doluluk kadranı (her istasyonda); tüp yazısında yüzde yok. Kodu mby/Claude yazar.
- Hâlâ açık: #1, #2'nin kalanı (kulaklığın yeri, kablo), #5, #6, #7, #8, #9; kulaklık takılıyken sesler boğuk mu (GDD ❓).


1. **Hidrofonun yeri.** İki istasyon aynı anda kullanılırken aradan geçiş 0.16 m (§5 #13).
   - **A (önerim):** dar masa (0.60) ile z 11.06..12.22, dinleme masasının karşısı. "Dinleme sırası" bir arada kalır; Kaptan periskopundaki
     gibi kullanım anında sınırda.
   - B: hidrofon kıç rafın yerine (z 7.90..8.90, karşısı yangın istasyonu); kayıt rafı z 11.1..12.2'ye geçer. Geçiş rahat, ama hidrofon
     kıç kapak yoluna yaklaşır ve temas defteri/flama da taşınır.
   - C: mevcut geniş masa yalnız döndürülür (ön kenar ≈ 1.25). Ön alanlar üst üste biner; önermiyorum.
2. **Kulaklık mekaniği (GDD'de yok, ayrı görev).** Kulaklık nerede asılı: A duvar kancası (z 10.80..11.00, yoldan alınır ama kullanma
   yerinden görünmez) mı, B masanın ön-kıç köşesindeki beşik kanca (görünür, en dar yol 2.51) mı? Kablo uzunluğu? Kulaklık takılıyken oyuncu kabloyla masaya bağlı mı kalır?
   "Menzil halkaları" panodaki 3 kademeli düğme mi (bugünkü `Sonar_Detent_1..3`), yoksa başka bir şey mi; kaç kademe? Kapalı dalga
   ekranı (`Sonar_US_Waveform`) açılsın mı?
3. **Flama:** "ЛУЧШИЙ АКУСТИК" ödül flaması olarak yeniden mi yapılsın (önerim), kaldırılsın mı?
4. **Paspaslar:** nervürlü lastik olarak yeniden mi yapılsın (önerim), kaldırılsın mı?
5. **Yangın istasyonu / tablo (eşit seçenekler):** tablo +0.53 başa (0.53 boşluk, okuma 2.9 m, ama CRT kasası tablonun baş yarısında
   y < 1.26'yı saklar; 4. grup yukarı alınır) mı, yangın istasyonu −0.15 kıça (0.15 boşluk, tablo ve okuma aynı) mı?
6. **Raf kimlikleri:** kıç = sonar kayıt rafı, baş = ЗИП yedek dolabı (önerim); ikisi `PR02_RackAft` / `PR02_RackFwd` diye yeniden
   adlandırılsın mı?
7. **"GIDROFON / POST 02" yazısı:** dinleme masasındaki temas CRT'nin başlığı Rusça "hidrofon" diyor. Hidrofon yeni istasyona geçerse
   bu başlık karışıklık yaratır; "KONTAKT / POST 02" gibi bir başlığa mı değişsin, böyle mi kalsın?
8. **Soğutma parçaları:** alıcı hidrofon olunca üstündeki soğutma anahtarı, sıcaklık kadranı ve "DIAL -> FAN" notu ne olacak? (GDD
   *Radyo ve sonar* ❓ AÇIK; plan dokunmaz.)
9. **Işık şalteri** yerinde mi kalsın (önerim; raf duvara alınınca daha görünür), raf ile ST07 arasına (z 9.12..9.32, çerçeve ve dar
   yuva riski) mı taşınsın?
