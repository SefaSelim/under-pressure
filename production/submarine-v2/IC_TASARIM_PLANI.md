# SubmarineV2 — İç tasarım 2. geçiş (set dressing) planı

Tarih: 2026-12-07 · Yazan: level-designer (Claude Code) · Dal: `v0.33-mby_submarineRebuild`
Kaynaklar: `02_Blender_Kaynak/scripts/build_rooms.py`, `stations.py`, `sublib.py`, `build_ship.py`,
`03_Dokular/oyun_dokulari/T_Labels_Atlas_uv.py` ve `T_Labels_Atlas.png`, `MAIN_GDD.md` (kabin dekoru, yangın/su, gürültü).

**Kapsam:** yalnız dekor: sahne, duvar eşyası, hikâye ayrıntısı. Yeni mekanik eklenmez, istasyonların yeri değişmez,
açık tasarım soruları kapatılmaz. Her öğe statiktir: oyuncu tutamaz, açamaz, fizik nesnesi değildir.

**Toolkit notu:** `level-rules` içindeki gezegen çerçevesi, asset whitelist ve demo kütüphanesi burada geçmez
(AGENTS.md: gemi Blender'da kendi 25 malzemesiyle kurulur). Uygulanan kurallar: iki mutlak kural (hiçbir şey havada
değil, hiçbir şey başka bir şeyin içinde değil; hiçbir şey yerin anlamını bozmaz), her öğenin bir "kim koydu, ne
yapıyordu" cevabı, öğelerin 2–4 bağlı sahnede toplanması, yürüme yolu ve ön alanların boş kalması.
**Geçişler:** niyet, oda dizilimi ve greybox 1. geçişte yapıldı ve kilitli (istasyon yerleri değişmez). Kapsül
yürüyüşü 4568cb7'de yapıldı. Bu belge sanat ve dekor geçişidir. Işık değişmez: yeni Light yoktur, ranza lambaları
yalnız emisyondur.

**Yapım durumu (2026-12-07 15:40):** bütün öğeler kuruldu (`02_Blender_Kaynak/scripts/dressing.py`), §9'daki 18 atlas parçası
basıldı, §11'deki beş çakışma düzeltildi (WORKLOG 15:40). Kurulumda küçük sapmalar: torpido şiltesinin kayışları ve
kablo makarasının duvar halkası konmadı; yerdeki büyük üç öğe `PR02_SpareCrate`, `PR04_CableDrum`, `PR06_OilDrum`
gruplarıdır (kutu collider). Ölçüm: hiçbir parça havada değil (`check_touch.py`), Unity kapsül yürüyüşü geçti.

---

## 1. Nasıl kontrol edildi (her öğe için)

Hiçbir şey Blender'da ya da Unity'de ölçülmedi. Bütün sayılar kaynak koddaki konumlardan hesaplandı (bkz. §11).

**Dönüşüm.** Grup yerel ekseninde ön yüz −Y'dir.
- `TO_PORT` (+90°) için dünya = (x0 − ly, y0 + lx).
- `TO_STBD` (−90°) için dünya = (x0 + ly, y0 − lx).
- `snap_wall` kullanan grupların x'i yeniden hesaplandı: x = ±(√(2.38² − dz²) − 0.02 − back).

**Kaçınılan alanlar (keep-out), her odanın tablosunda ayrıca listelenir:**
1. **İstasyon ön alanı.** İstasyonun ön yüzünden 1.2 m, istasyonun eni boyunca. Yerde hiçbir şey yoktur. Tek
   istisna: istasyonun önündeki 12 mm'lik lastik paspas (eşik değil, < 0.1 m).
2. **Kapak kanadı.** `build_ship.py` 119–122'ye göre kanat merkezi x = −1.37'dir. x −2.0..−0.75, z 0.1..2.05
   arasındadır ve odanın baş duvarından 0.09–0.16 m kıça doğru durur. El çarkı duvardan 0.22 m geridedir (r 0.2).
   Odalar 2–6'da kaçınılan alan **x −2.0..−0.6, y (baş duvar − 0.5)..baş duvar, z 0..2.1**'dir. Oda 1'de kanat yoktur.
3. **Kapak yolu.** Her bölmenin iki yanında 1.0 m boyunca |x| ≤ 0.8 (çerçeve 0.7, mandallar 0.82'ye kadar). Bölme
   yüzündeki düz eşyalar |x| ≥ 0.9'dadır. Kapak üstünde z 2.31–2.51'de oda tabelası ve Rusça şerit zaten vardır,
   oraya bir şey konmaz.
4. **Yürüme yolu.** Bugünkü en dar yer 1.50 m. Yerdeki her yeni öğe için, öğenin y'sinde iki engel arasında kalan
   açıklık tabloda yazılıdır. Hiçbiri 1.50'nin altına inmez.
5. **Duvar bandı kuralı.** Zemin kutusu |x| ≤ 1.85'tir, kenar şeritleri 1.84–2.0 arasında ve üstleri z 0.02'dedir.
   Gövde yukarı doğru dışa açıldığı için duvara asılı eşya, iç yüzü |x| ≥ 1.85'te kaldıkça zemin planına girmez ve
   yolu daraltamaz. Bantlar:
   - **Bant A** (z 1.1–1.9): arka yüz |x| = 2.32, en fazla 0.47 derinlik.
   - **Bant B** (z 0.8–2.2): arka yüz 2.25, en fazla 0.40 derinlik.
   - **Bant C** (z 1.9–2.5): arka yüz 2.14, en fazla 0.29 derinlik.
6. **Tutturma.** Kaburganın iç yüzü r 2.39'dadır. Kaburgalar arasında sac r 2.5'tedir. Duvar eşyası bir kaburganın
   y'sinde ortalanır ve arka yüzü ile kaburga arasındaki 0.04–0.07 m boşluğu bir **MAT_Steel konsol** kapatır.
   Kaburgaya denk gelmeyen uç, saca uzanan bir arka levhayla tutturulur. Kâğıt işler yalnız düz yüzlere konur:
   bölme duvarı, istasyon gövdesi, dolap kapağı, pano tahtası. Eğri gövdeye kâğıt konmaz.
7. **Yerdeki eşya** |x| ≤ 1.83'te kalır (kenar şeridine binmez). Gövdeye bir kayış ya da bant ile bağlanır.
   Gerçekçi bir sebebi var (seyirde her şey bağlanır) ve GDD'deki "düşen eşya +20 gürültü" ile tutarlıdır: hiçbir
   şey düşecekmiş gibi durmaz.
8. **Tavan.** Yürüme yolu üstündeki eşyanın alt kenarı z ≥ 2.0'dır. Lambalar x 0'da, z 3.38–3.63'tedir. Askı
   kirişleri (z 3.33, x ±1.65) y0 + 1, +3, +5, +7'dedir. Kablo kanalları |x| 1.55–1.89, z 2.62'dedir. Borular
   x ±0.82 / 1.05 / 1.27 / 1.45, z 3.24 / 3.12 / 2.98 / 2.84'tedir.

**Kaburga y'leri** (duvar eşyası bunlara bağlanır):

| Oda | Kaburga y'leri |
|---|---|
| 1 | 14.875, 15.750, 16.625, 17.500, 18.375, 19.250, 20.125 |
| 2 | 8.557, 9.414, 10.271, 11.129, 11.986, 12.843 |
| 3 | 2.257, 3.114, 3.971, 4.829, 5.686, 6.543 |
| 4 | −3.067, −2.233, −1.400, −0.567, 0.267 |
| 5 | −11.311, −10.422, −9.533, −8.644, −7.756, −6.867, −5.978, −5.089 |
| 6 | −19.611, −18.722, −17.833, −16.944, −16.056, −15.167, −14.278, −13.389 |

**Lamba y'leri:**

| Oda | Lamba y'leri |
|---|---|
| 1 | 15.17, 17.50, 19.83 |
| 2 | 9.2, 12.2 |
| 3 | 2.9, 5.9 |
| 4 | −2.65, −0.15 |
| 5 | −10.87, −8.2, −5.53 |
| 6 | −19.17, −16.5, −13.83 |

**Askı kirişi y'leri:**

| Oda | Askı kirişi y'leri |
|---|---|
| 1 | 15, 17, 19 |
| 2 | 8.7, 10.7, 12.7 |
| 3 | 2.4, 4.4, 6.4 |
| 4 | −2.9, −0.9 |
| 5 | −11.2, −9.2, −7.2, −5.2 |
| 6 | −19.5, −17.5, −15.5, −13.5 |

**Yazı tablosu kuralı.** Konum her yerde öğenin **merkezi**dir (x, y, z), boyut dünya eksenlerinde (x, y, z)'dir.
Düz atlas kartı (`quad_uv`) varsayılan olarak −Y'ye bakar. Yönler:

| Bakış yönü | Dönüş | Kullanıldığı yer |
|---|---|---|
| +Y | (0, 0, π) | kıç duvarlar |
| −X | (0, 0, −π/2) | sancak duvarı ve sancak eşyası |
| +X | (0, 0, π/2) | iskele duvarı ve iskele eşyası |
| +Z (yukarı) | (−π/2, 0, 0) | masa üstü |

Bölme yüzündeki kâğıtlar yüzeyden 0.006 m açıkta durur (mevcut dekorla aynı).

---

## 2. Ortak öğe: boru etiketleri (her odada bir takım)

Tavandaki dört renkli boruya, mevcut atlas etiketleriyle birer kelepçeli künye takılır. Üç odada künyelerin ikisine
yarım soyulmuş Rusça şerit yapıştırılır (yeni atlas A18). Amaç okunabilirlik: oyuncu ilk odada boru renklerini
öğrenir, sonra her odada aynı renkleri görür.

| Boru (mevcut) | x, z, r | Etiket (yeniden kullanım) | Künye merkezi z | Rusça şerit |
|---|---|---|---|---|
| yeşil `MAT_Paint_Green` | ±1.05, 3.12, 0.07 | `SEAWATER` "SEA WATER" | 3.02 | `RU_PIPE_WATER` "ВОДА" |
| sarı `MAT_Paint_Yellow` | ±1.27, 2.98, 0.05 | `FUEL` "DIESEL FUEL" | 2.90 | `RU_PIPE_FUEL` "ТОПЛИВО" |
| kırmızı `MAT_Paint_Red` | ±1.45, 2.84, 0.06 | `FIREMAIN` "FIRE MAIN" | 2.75 | `RU_PIPE_FIRE` "ПОЖАРНАЯ" |
| çelik `MAT_Steel` | ±0.82, 3.24, 0.045 | `AIR` "LP AIR" | 3.165 | `RU_PIPE_AIR` "ВОЗДУХ" |

**Parçalar (her künye için):**
- Kelepçe: `MAT_Steel` silindir, r = boru r + 0.01, 0.03 boyunda, Y ekseni, 8 dilim.
- Bağ: `MAT_Steel` 0.01 × 0.01 × 0.02.
- Künye kartı: 0.22 × 0.041, kelepçenin altında. Oda merkezine bakar (sancakta −X, iskelede +X).
- Rusça şerit: 0.112 × 0.04, künyenin üstüne ±4° eğik.

**Kontrol:** künyelerin alt kenarı z ≥ 2.73. Kablo kanalının üstü 2.645, askı kirişleri 3.30–3.36'dır. Künye y'leri
askı kirişi ve lamba y'lerinden en az 0.3 m uzaktadır. Yaklaşık 140 tris.

**Not:** dört isim yalnız etikettir, boru mekaniği değildir. Yakıt hattı ya da su alma mekaniği ileride borulara anlam
verirse etiket anahtarları değiştirilir.

---

## 3. Oda 1 — Kaptan (y 14.0..21.0)

**Kimlik:** Sovyet kaptanın sahiplendiği Amerikan kontrol odası. Amerikan emirleri ve aletleri yerinde duruyor;
üstlerinde kaptanın çayı, sigarası, kurşun kalem notları ve duvara iğnelenmiş "eve dönüş" haritası var.

**Sahneler:**
- (a) Harita dolabı üstünde kaptanın köşesi: K1–K5, K10.
- (b) Dümenin iskele yanı ve iskele baş köşe: K6, K8, K9.
- (c) Sancak duvarında eve dönüş haritası: K7.
- Borular: K11.

**Kaçınılan alanlar:**

| Engel | Alan |
|---|---|
| Dümen ön alanı | x −1..1, y 18.75..19.95 |
| Otopilot ön alanı | x 1.1..1.8, y 18.8..20.0 |
| Harita masası | x −1.2..0.1, y 15.45..17.35; ön alanı x 0.1..1.3 |
| Arıza panosu ön alanı | x −1.9..−0.7, y 17.35..19.05 |
| Konuşma boruları ön alanı | x 0.67..1.87, y 16.9..18.3 |
| Periskop | (0, 15.0); okuyucu alanı x 0.24..1.44, y 14.8..15.2; kol dönüşü r 0.35 |
| Kapak yolu | |x| ≤ 0.8, y 14.0..15.0 |
| Baş camı | x −1.5..1.5, z > 1.05; cıvatalar |x| ≤ 1.70 |

| # | Ad | Ne | Konum (merkez) | Boyut | Dayanak | Malzeme | Neden |
|---|---|---|---|---|---|---|---|
| K1 | `DEC_K_FiddleRail` | Dolap üstü kenar çıtası: ön çubuk ve iki uç çubuk | ön (−1.335, 14.85, 1.21); uçlar (−1.62, 14.24 / 15.46, 1.21) | ön 0.02×1.20×0.04; uç 0.55×0.02×0.04 | `PR01_ChartLocker` üstü (z 1.19) | Brass | Gemide eşya kaymaz; üstteki her şeyin dayanağı |
| K2 | `DEC_K_DeckLog` | Açık seyir defteri ve yanında kurşun kalem | defter (−1.62, 14.60, 1.20); sayfa kartı z 1.211, yukarı bakar; kalem (−1.49, 14.62, 1.20) | 0.22×0.30×0.02; sayfa 0.20×0.28; kalem r 0.005 × 0.15, Y yönünde yatık | dolap üstü | Paint_Navy, Labels (A1), Paint_Yellow | Amerikan defterine Rusça devam edilmiş: el değiştirme bir bakışta okunur |
| K3 | `DEC_K_TeaGlass` | Pirinç kulplu tutacak (podstakannik) içinde çay bardağı | (−1.50, 15.20, 1.245) | tutacak r 0.04 h 0.09; cam r 0.034 h 0.10; kulp 0.015×0.02×0.06 (x −1.45); çay diski r 0.032 (z 1.27) | dolap üstü | Brass, Glass, Wood (çay) | Sovyet kaptanın işareti |
| K4 | `DEC_K_Ashtray` | Kül tablası, 3 izmarit | (−1.75, 15.25, 1.20) | r 0.06 h 0.02; izmarit r 0.006 × 0.035, yatık | dolap üstü | Brass, Fabric_White | K5'in hemen altında: kural çiğnenmiş |
| K5 | `DEC_K_NoSmoking` | Amerikan "NO SMOKING" plakası | (−1.35, 14.006, 1.42), dönüş (0, 0, π) | 0.32×0.06 | kıç bölme yüzü; bayrağın altında (bayrak z 1.56+), dolabın üstünde | Labels (`NOSMOKE`, yeniden kullanım) | K4 ile neden-sonuç çifti |
| K6 | `DEC_K_Clipboard_Orders` | Kancaya asılı "Standing Orders" panosu | pano (−1.008, 20.25, 0.55); kıskaç (−1.018, 20.25, 0.70); kanca (−1.01, 20.25, 0.725); kâğıt x −1.016, −X'e bakar | 0.015×0.23×0.32; kıskaç 0.02×0.08×0.03; kâğıt 0.21×0.29 | `ST01_Helm` gövdesinin iskele yan yüzü (x −1.0); ön yüz −Y'de olduğu için ön alana girmez | Wood, Steel, Labels (A2) | ABD emirleri üstüne kırmızı Rusça "ТИШИНА!" |
| K7 | `DEC_K_ChartBoard_Home` | Tahta pano üstünde iğneli kâğıt harita | pano (2.31, 19.25, 1.55); harita x 2.298, −X'e bakar; 4 iğne; 2 konsol (2.355, 19.25, 1.40 / 1.70) | pano 0.02×0.70×0.50; harita 0.60×0.40; iğne r 0.008; konsol 0.07×0.04×0.06 | sancak duvarı, kaburga 19.25 (Bant A) | Wood, Labels (A3), Brass, Steel | Takvimdeki "домой?" ile aynı hikâye: kurşun kalemle çizilmiş eve dönüş çizgisi |
| K8 | `DEC_K_HookRail_Binoculars` | Askı çıtası ve kayışla asılı Amerikan dürbünü | çıta (−2.305, 20.125, 1.80); dürbün (−2.25, 19.95, 1.58) | çıta 0.03×0.60×0.06; dürbün 0.07×0.17×0.15 (2 tüp r 0.035); kayış 0.01×0.01×0.20 | iskele duvarı, kaburga 20.125 (Bant A); konsol 0.06 | Wood, Steel, Bakelite, Fabric_Olive | Su üstü günlerinden kalma ABD eşyası |
| K9 | `DEC_K_SovietCap` | Aynı çıtada asılı Sovyet subay kasketi | (−2.22, 20.30, 1.66) | 0.14×0.26×0.26 (tepe r 0.13 h 0.05; bant r 0.11 h 0.05; siper; kokart r 0.012) | K8'in ikinci kancası | Paint_Dark, Bakelite, Brass | Dürbünün yanında kasket: yeni sahip |
| K10 | `DEC_K_Thermos` | Kayışla çıtaya bağlı termos | (−1.42, 14.35, 1.35) | r 0.05 h 0.32, kapak r 0.052 h 0.06; kayış 0.02 genişliğinde | dolap üstü; kayış K1 uç çubuğuna | Paint_Green, Steel, Fabric_Olive | Kaptanın çayı burada ısınır |
| K11 | `DEC_K_PipeTags` | §2 boru künyeleri, sancak; 2 Rusça şerit | y 16.0 | §2 | sancak boruları | §2 | Boru renklerinin ilk öğrenildiği yer |

**Kontrol:**
- Yerde yeni öğe yok; yürüme yolu değişmez.
- Dolap üstündeki öğelerin hepsi dolap tablasının (x −1.92..−1.32, y 14.225..15.475) içinde ve birbirine
  değmeden durur:
  - termos x −1.47..−1.37, y 14.30..14.40;
  - defter x −1.73..−1.51, y 14.45..14.75;
  - çay x −1.54..−1.43, y 15.16..15.24;
  - kül tablası x −1.81..−1.69, y 15.19..15.31.
- Periskop okuyucu alanı ile dolap arasında bir şey yok.
- K6 dümenin yan yüzünde 1.5 cm kalınlıktadır; iskele köşesi boş kalır.
- K7 otopilotun (y ≥ 20.0) ve boruların (y ≤ 18.3) arasında, iç yüzü x 2.30'da (> 1.85) kalır.
- K8/K9 arıza panosunun bittiği y 19.05'ten sonra, dümen gövdesinden (x ≥ −1.0) 1.2 m uzaktadır.

**Tris:** yaklaşık 0.85k.

---

## 4. Oda 2 — Radar (y 7.7..13.7)

**Kimlik:** Amerikan konsollarında kulaklıkla oturan Sovyet dinleyicilerin odası. Duvarda ABD'nin "düşmanını tanı"
afişi asılı; Sovyet denizaltılarının altına "НАШИ" (bizimkiler) yazılmış.

**Sahneler:**
- (a) Kıç bölmede afiş ve çeviri notu: R1, R6. Önünde bağlı yedek parça sandığı: R10.
- (b) Dinleme konsolları: R2, R7, R8.
- (c) Sancak duvarında kayıt panosu ve flama: R3, R9.
- (d) Mors tahtası ile raf üstü: R4, R5.
- Borular: R11.

**Kaçınılan alanlar:**

| Engel | Alan |
|---|---|
| Radar ön alanı | x −1.245..−0.045, y 10.9..12.7 |
| Mors tahtası ön alanı | x −2.1..−0.9, y 8.55..10.05 |
| Sonar ön alanı | x 0.045..1.245, y 9.1..10.9 |
| Sancak rafı | x 1.365..1.915, y 7.9..8.9; ön alanı x 0.165..1.365 |
| İskele rafı | x −1.875..−1.325, y 12.75..13.55 |
| Kanat | x −2.0..−0.6, y 13.2..13.7 |
| Kapak yolları | |x| ≤ 0.8, y 7.7..8.7 ve 12.7..13.7 |

| # | Ad | Ne | Konum (merkez) | Boyut | Dayanak | Malzeme | Neden |
|---|---|---|---|---|---|---|---|
| R1 | `DEC_R_Poster_KnowYourEnemy` | ABD tanıma afişi: Sovyet denizaltıları, Rusça "НАШИ" | (−1.40, 7.706, 1.55), dönüş π | 0.40×0.50 | kıç bölme yüzü, iskele yanı | Labels (A4) | Odanın ana hikâye anı; kıça gidişte göz hizasında |
| R2 | `DEC_R_Headset_Spare` | Kancaya asılı yedek kulaklık ve kablosu | kanca (−1.78, 10.895, 1.45); kulaklık (−1.78, 10.87, 1.33) | 0.18×0.05×0.20 (2 kulaklık r 0.045 × 0.03; kablo r 0.006 × 0.4) | `ST06_Radar` üst gövdesinin kıç yan yüzü (y 10.9), x −1.895..−1.675 | Steel, Bakelite | Dinleme odası olduğu ilk bakışta okunur |
| R3 | `DEC_R_Clipboard_ContactLog` | "Sonar Contact Log" panosu, iple bağlı kırmızı yağlı kalem | pano (2.31, 11.129, 1.50); kalem (2.30, 11.27, 1.30) | 0.015×0.23×0.32; kâğıt 0.21×0.29; kalem r 0.006 × 0.12 | sancak duvarı, kaburga 11.129 (Bant A); kanca konsolu 0.07 | Wood, Steel, Labels (A5), Paint_Red | ABD formuna Rusça notlar |
| R4 | `DEC_R_Chalk_Rag` | Tebeşirlikte 3 tebeşir, bez ve silgi | tebeşirler (−2.16, 9.05 / 9.15 / 9.25, 1.063); bez (−2.16, 9.60, 1.065); silgi (−2.16, 9.85, 1.07) | tebeşir r 0.008 × 0.08, Y yönünde yatık; bez 0.08×0.14×0.02; silgi 0.05×0.12×0.03 | `PR02_MorseBoard` tebeşirliği (üstü z 1.055, x −2.209..−2.109) | Fabric_White, Wood | Tahta kullanılıyor. Tahtaya yazı **yazılmaz**: o doku mekaniğe aittir |
| R5 | `DEC_R_RecorderPaper` | Tel sepette 3 kayıt kâğıdı rulosu, kayışla bağlı | sepet (1.64, 8.40, 1.93); rulolar y 8.15 / 8.40 / 8.65, z 1.975 | sepet 0.45×0.80×0.06; rulo r 0.07 × 0.30 (X yönünde yatık); kayış 0.47×0.03×0.02 | `PR02_RackStbd` üstü (z 1.90) | Steel, Fabric_White, Fabric_Olive | Sonar kâğıdı: raf bir cihaz deposu olarak okunur |
| R6 | `DEC_R_CribNote` | Rusça–İngilizce kopya kâğıdı, bantlı | (0.98, 7.706, 1.55), dönüş π | 0.14×0.187 | kıç bölme yüzü, sancak, kapak mandallarının (|x| ≤ 0.82) dışında | Labels (A6) | Sovyetler ABD gemisini öğreniyor |
| R7 | `DEC_R_CableLoom` | 3 kablolu demet ve 2 kelepçe, radar konsolundan kablo kanalına | kablolar x −1.80, y 12.26 / 12.30 / 12.34, z 1.57..2.60 (merkez 2.085); kelepçeler z 1.9, 2.3 | kablo r 0.02 × 1.03; kelepçe 0.06×0.14×0.03 | alt uç konsol üstünde (z 1.57), üst uç kanalın altında (z 2.595) | Bakelite, Steel | Konsol gemiye bağlı görünür, havada duran kutu gibi değil |
| R8 | `DEC_R_RubberMats` | İki koltuğun altında lastik paspas (koltuk ayağının çevresinde 4 parça, 0.42'lik kare boşluk) | radar (−0.84, 11.80, 0.006); sonar (0.84, 10.00, 0.006) | 0.80×1.00×0.012 | zemin | Bakelite | Sessizlik ve oturma yerinin okunması. 12 mm, eşik değil |
| R9 | `DEC_R_Pennant` | Kancadan iple asılı Sovyet hatıra flaması (vımpel) | kanca (2.33, 11.986, 1.85); flama (2.31, 11.986, 1.65) | 0.01×0.14×0.22; pirinç saçak 0.012×0.14×0.02 | sancak duvarı, kaburga 11.986 (Bant A) | Paint_Red, Brass, Steel | Küçük Sovyet sahiplenme işareti |
| R10 | `DEC_R_SpareCrate` | Kayışla bölmeye bağlı ABD yedek parça sandığı | (−1.50, 8.05, 0.225); etiket (−1.198, 8.05, 0.30), +X'e bakar; bölme halkası (−1.50, 7.72, 0.40) | 0.60×0.50×0.45; 2 sap; kayış 0.03 genişliğinde | zemin; kayış kıç bölmedeki halkaya | Paint_Olive, Steel, Fabric_Olive, Labels (`SONAR`, yeniden kullanım) | Kıç köşe dolar. Basit kutu collider |
| R11 | `DEC_R_PipeTags` | §2, iskele, Rusça şerit yok | y 9.7 | §2 | iskele boruları | §2 | Tekrar, okunabilirlik |

**Kontrol:**
- **R10 (tek yer öğesi):** x −1.80..−1.20, y 7.80..8.30. Mors tahtasının ön alanı y 8.55'te başlar, kapak yolu
  |x| ≤ 0.8'dir. y 8.05'te açıklık −1.20'den sancak rafına (1.365) 2.57 m.
- **R8:** paspas ön alanların içinde, 12 mm yüksekliğindedir.
- **R2:** kulaklık konsolun kıç yan yüzündedir, radar ön alanı (x ≥ −1.245) dışında kalır.
- **R3 ve R9:** iç yüzleri x ≥ 2.29'dadır.
- **R5:** en üst nokta z 2.045. Gövde z 2.05'te x 2.32'dedir; sepet x ≤ 1.865.

**Tris:** yaklaşık 0.95k.

---

## 5. Oda 3 — Yatakhane (y 1.4..7.4)

**Kimlik:** Amerikan ranzalarında uyuyan Sovyet tayfanın kamarası. Cole'un adı hâlâ ranzada; Amerikan nöbet
çizelgesinin üstüne Rusça vardiya kâğıdı bantlanmış. Yarım kalmış bir satranç oyunu, ranzanın altında bağlı
torbalar ve botlar var.

**Sahneler:**
- (a) Sancak alt ranzada satranç ve ranza lambası: Y8, Y9. Altında botlar ve torba: Y3, Y4.
- (b) İskele ranzada "COLE / КОЛЯ" kartı ve torba: Y1, Y3. Ranza ile oksijen arasında havlu ve ceket askısı: Y5.
- (c) Baş bölmede takvimin yanında vardiya çizelgesi ve "QUIET!" tabelası: Y2, Y6. Dolap kapağında Moskova
  kartpostalı: Y7.
- Borular: Y10.

**Kaçınılan alanlar:**

| Engel | Alan |
|---|---|
| Ranzalar | x ±1.14..±1.96, y 1.75..3.95; merdivenler x ±1.13, y 2.0; perdeler |
| Oksijen ön alanı | x −1.5..−0.3, y 4.7..6.7 |
| Fan anahtarı ön alanı | x 0.93..2.13, y 6.475..6.925 |
| Dolap ön alanı | x 0.165..1.365, y 4.65..5.55 |
| Fan | (0, 4.45), r 0.38, z 3.33+ |
| Kanat | x −2.0..−0.6, y 6.9..7.4 |
| Kapak yolları | |x| ≤ 0.8 |

| # | Ad | Ne | Konum (merkez) | Boyut | Dayanak | Malzeme | Neden |
|---|---|---|---|---|---|---|---|
| Y1 | `DEC_Y_NameCard_Cole` | Yazılı "R. COLE MM2" kartı, yarısına Rusça "КОЛЯ" bandı (Cole → Kolya) | (−1.138, 2.60, 0.42), +X'e bakar | 0.12×0.05 | iskele alt ranza çerçevesinin iç yüzü (x −1.14, z 0.395..0.445) | Labels (A8) | Jam'deki R. Cole sürekliliği; yatak el değiştirmiş |
| Y2 | `DEC_Y_DutyRoster` | Tahta üstünde, ABD çizelgesine bantlanmış Rusça "ВАХТА" kâğıdı | tahta (1.80, 7.3925, 1.55); kâğıt y 7.384, −Y'ye bakar; 4 vida | tahta 0.37×0.015×0.47; kâğıt 0.35×0.45 | baş bölme yüzü, sancak, takvimin (x 1.2..1.5) sağında; tahta x 1.615..1.985 | Wood, Labels (A7), Brass | Görev yerini kim aldı |
| Y3 | `DEC_Y_Duffels` | İki deniz torbası, kayışlı | iskele (−1.55, 2.60, 0.15); sancak (1.55, 3.20, 0.15) | r 0.15 × 0.70, Y yönünde yatık | zemin, alt ranzanın altında (çerçeve altı z 0.395) | Fabric_Olive | Ranza altı stowage |
| Y4 | `DEC_Y_Boots` | Bir çift bot | (1.45, 2.20, 0.125); botlar x 1.39 ve 1.51 | toplam 0.22×0.28×0.25 (taban, ayak, konç kutuları) | zemin, sancak alt ranzanın altında | Bakelite | Birisi yatıyor |
| Y5 | `DEC_Y_HookRail_Towel_Jacket` | Askı çıtası, havlu ve ABD güverte ceketi | çıta (−2.315, 4.30, 1.85); havlu (−2.29, 4.10, 1.62); ceket (−2.25, 4.45, 1.52); arka levha (−2.40, 4.60, 1.85) | çıta 0.03×0.64×0.06; havlu 0.02×0.25×0.45; ceket 0.10×0.40×0.65; levha 0.15×0.04×0.06 | iskele duvarı; konsol kaburga 3.971'e, öbür uç levhayla saca | Wood, Steel, Fabric_White, Fabric_Olive | Ranza ile oksijen arasındaki boş duvar dolar |
| Y6 | `DEC_Y_Sign_QuietSleeping` | "QUIET! MEN SLEEPING" levhası | levha (1.45, 7.395, 2.00); yazı y 7.389 | levha 0.52×0.01×0.14; yazı 0.50×0.12 | baş bölme yüzü, takvim ve çizelgenin üstünde (z ≥ 1.94) | Paint_Cream, Labels (A9) | Odanın adı ve havası; jam sürekliliği |
| Y7 | `DEC_Y_Postcard_Moscow` | Mıknatısla tutturulmuş Moskova kartpostalı | (1.348, 5.30, 1.30), −X'e bakar; mıknatıs r 0.012 | 0.15×0.10 | `ST10_Locker` sol kapağı (x 1.35) | Labels (A10), Paint_Red | Sovyet tayfanın evi |
| Y8 | `DEC_Y_BerthLamps` | Üst ranza çerçevesinin altında iki okuma lambası (yalnız emisyon, Light yok) | sancak (1.75, 3.80, 1.25); iskele (−1.75, 3.80, 1.25) | gövde r 0.05 h 0.06 (z 1.235..1.295); ışık diski r 0.04 h 0.02 | üst çerçevenin alt yüzü (z 1.295) | Steel, Lamp_Warm | Ranzalar yaşanmış görünür; sıcak ışık, alarm kırmızısı değil |
| Y9 | `DEC_Y_ChessGame` | Yarım kalmış satranç: tahta, 32 koyu kare, 8 taş, yanda 2 yatık taş | tahta (1.55, 3.30, 0.575); kareler z 0.5855 | tahta 0.30×0.30×0.02; kare 0.0375; taş r 0.012 h 0.035 | sancak alt ranza şiltesi (üstü z 0.565; battaniye y ≤ 3.0, yastık y ≥ 3.54) | Paint_Cream, Bakelite | Güçlü Sovyet gündelik hayat anı |
| Y10 | `DEC_Y_PipeTags` | §2, sancak, 2 Rusça şerit | y 5.4 | §2 | sancak boruları | §2 | Tekrar |

**Kontrol:**
- Yerdeki öğeler (Y3, Y4) ranza ayak izinin (|x| ≥ 1.14) içindedir, yürüme yolu 2.26 m kalır. Merdivenlere (x ±1.13,
  y 2.0) değmezler.
- Y5 oksijen panosunun bittiği y 4.7'den önce (y ≤ 4.62) biter.
- Y2 ve Y6 baş bölmede sancak tarafındadır; kanat iskelededir. Fan anahtarı sancak duvarında y ≤ 6.925'tedir.
- Y7 dolap kapağında düzdür; dolabın ön alanını daraltmaz.

**Tris:** yaklaşık 0.9k.

---

## 6. Oda 4 — Elektrik (y −3.9..1.1)

**Kimlik:** Sovyet elektrikçilerin hiçbir Amerikan şalterine güvenmediği "geminin kalbi". Lastik paspaslar,
kırmızı ABD tehlike künyeleri, aletleri dizilmiş bir pano ve her iki şaltere bir "НЕ ТРОГАТЬ!".

**Sahneler:**
- (a) Sigorta kutusu tarafında elektrikçinin köşesi: E1, E3, E6, E7.
- (b) Sancak tablosunda kilitli şalter: E2, E5.
- (c) Kıç köşede kablo makarası ve 440 V uyarısı: E4, E9.
- Borular: E8.

**Kaçınılan alanlar:**

| Engel | Alan |
|---|---|
| Sigorta kutusu ön alanı | x −2.0..−0.8, y −1.95..−0.85; açık kapak x −0.95'e kadar |
| Dümen kabloları ön alanı | x 0.85..2.05, y −1.9..−0.9 |
| İskele tablosu | x −1.87..−1.27, y −3.65..−2.35; bıçaklar x −1.12'ye kadar |
| Sancak tablosu | x 1.27..1.87, y −0.35..0.95; bıçaklar x 1.12'ye kadar |
| Konuşma borusu ön alanı | x 0.67..1.87, y −3.65..−3.15 |
| Kanat | x −2.0..−0.6, y 0.6..1.1 |
| Kapak yolları | |x| ≤ 0.8 |

| # | Ad | Ne | Konum (merkez) | Boyut | Dayanak | Malzeme | Neden |
|---|---|---|---|---|---|---|---|
| E1 | `DEC_E_RubberMats` | Sigorta kutusu ve dümen kabloları önünde lastik paspas | (−1.40, −1.40, 0.006); (1.40, −1.40, 0.006) | 0.80×1.10×0.012; 0.80×1.00×0.012 | zemin (|x| ≤ 1.80, kenar şeridine binmez) | Bakelite | Gerçek uygulama; iki elektrik istasyonunun "burada durulur" yeri okunur |
| E2 | `DEC_E_DangerTag` | İple bıçak şalter koluna asılı kırmızı ABD "DO NOT OPERATE" künyesi | künye (1.11, 0.30, 1.065), −X'e bakar; ip z 1.11..1.17 | 0.05×0.09; ip 0.004×0.004×0.06 | `PR04_SwbdStbd` ortadaki bıçak kolu (1.12, 0.30, 1.22) | Labels (A11), Fabric_White | Amerikan tagout; prop tablonun kullanılmadığını söyler |
| E3 | `DEC_E_ToolBoard` | Alet panosu: anahtar, tornavida, yalıtımlı pense, lastik eldiven, bakır tel makarası | pano (−2.31, −0.15, 1.45); aletler x −2.27..−2.29, y −0.45 / −0.30 / −0.15 / 0.05 / 0.20 | pano 0.02×0.90×0.60; tümü 0.08×0.90×0.60 | iskele duvarı, kaburgalar −0.567 ve 0.267 (Bant A); konsol 0.06 | Wood, Steel, Bakelite, Paint_Red (pense sapları), Brass (tel) | Elektrikçinin işi; boş iskele duvarı dolar |
| E4 | `DEC_E_CableDrum` | Kablo makarası (iki tahta flanş, sarılı kablo), kayışla kaburgaya bağlı | (1.68, −2.60, 0.25); halka kaburga −2.233'te, z 0.6 | r 0.25, eni 0.30 (X ekseni): x 1.53..1.83, y −2.85..−2.35 | zemin, sancak kıç köşe | Wood, Bakelite, Fabric_Olive, Steel | Bakım odası; basit kutu collider |
| E5 | `DEC_E_DontTouch_2` | İkinci "НЕ ТРОГАТЬ!" bandı | (1.264, 0.70, 0.62), −X'e bakar, ±3° eğik | 0.25×0.11 | `PR04_SwbdStbd` gövdesi (iskeledekinin aynası) | Labels (`RU_DONTTOUCH`, yeniden kullanım) | "Her şaltere bir not" |
| E6 | `DEC_E_Toolbox_Tester` | Alet çantası ve üstünde Sovyet Ц4342 ölçü aleti | çanta (−1.65, −0.25, 0.10); alet (−1.65, −0.40, 0.225) | çanta 0.20×0.45×0.20 (sap kısaltılmış: 0.14); alet 0.12×0.14×0.05, kadranı yukarı bakar | zemin, alet panosunun (E3) altında | Paint_Olive, Steel, Bakelite, Gauges (hücre 2) | Sovyet aleti Amerikan çantasında; E3 ile tek sahne |
| E7 | `DEC_E_CableLooms` | İki kablo demeti: sigorta kutusundan ve dümen kablolarından kanala | iskele: dikey x −2.10, y −1.60, z 1.90..2.40 → yatay z 2.42, x −2.10..−1.72 → dikey x −1.72, z 2.42..2.595; sancak aynası x 2.17 → 1.72 | 3 kablo r 0.018; dirseklerde kelepçe | alt uç kutu üstü (z 1.90 / 1.75), üst uç kanal altı | Bakelite, Steel | Kutular gemiye bağlı okunur |
| E8 | `DEC_E_PipeTags` | §2, iskele, 2 Rusça şerit | y −1.9 | §2 | iskele boruları | §2 | Tekrar |
| E9 | `DEC_E_Plate440_Kills` | "DANGER 440 V" plakası ve yanına Rusça "УБЬЁТ!" bandı | plaka (1.40, −3.894, 1.90); bant (1.46, −3.892, 1.83), dönüş (0, 0.08, π) | 0.30×0.056; 0.20×0.048 | kıç bölme yüzü, sancak | Labels (`HIGHVOLT` yeniden kullanım, A12) | Okunabilirlik ve mizah |

**Kontrol:**
- **E4:** y −2.6'da açıklık iskele bıçaklarından (−1.12) makaraya (1.53) 2.65 m. Konuşma borusu ön alanı
  y ≤ −3.15'te biter (makara −2.85'ten başlar). Dümen kabloları ön alanı y −1.9'dan başlar.
- **E6:** y −0.25'te açıklık −1.45'ten sancak bıçaklarına (1.12) 2.57 m. Kanat alanı y ≥ 0.6, sigorta ön alanı
  y ≤ −0.85'tir.
- **E3:** pano y −0.60..0.30, iç yüzü x −2.25'tir.
- **E7:** sancak demeti x 2.17'dedir, çünkü z 2.40'ta kaburga yüzü 2.214'tür (x 2.20 dışarı taşardı).

**Tris:** yaklaşık 0.9k.

---

## 7. Oda 5 — Torpido (y −12.2..−4.2)

**Kimlik:** Sovyet torpidocuların Amerikan Mk 48'lerin üstüne tebeşirle "ЗА РОДИНУ!" yazdığı, torpido rafında
uyuduğu ve gitarını duvara astığı silah odası.

**Sahneler:**
- (a) Torpido rafı yatak olmuş: T1, T2, T3.
- (b) İskele duvarında tayfanın köşesi: T4, T9.
- (c) Kıç bölmede, yuvanın üstünde yağ rafı ve yuvaya yapıştırılmış kızıl yıldız: T5, T7.
- (d) Sancakta söndürülmüş savaş feneri: T8.
- Borular: T6.

**Kaçınılan alanlar:**

| Engel | Alan |
|---|---|
| Torpido rafı | x −1.85..−1.19, y −11.83..−5.1, z ≤ 1.28 |
| Kızak | x 1.135..1.625, y −10.9..−5.57 |
| Tüp yuvası | x 0.78..1.98, y −12.15..−11.13 |
| Vinç kirişi | z 3.11..3.29, y −8.47..−8.33 |
| Kanca hattı | x −0.6, y −8.4; r 0.3 |
| Nişan ön alanı | x 0.02..1.22, y −5.5..−4.4 |
| Joystick ön alanı | x −1.22..−0.02, y −5.6..−4.6 |
| İskele konuşma borusu ön alanı | x −1.54..−0.34, y −12.05..−11.55 |
| Kanat | x −2.0..−0.6, y −4.7..−4.2 |
| Kapak yolları | |x| ≤ 0.8 |

| # | Ad | Ne | Konum (merkez) | Boyut | Dayanak | Malzeme | Neden |
|---|---|---|---|---|---|---|---|
| T1 | `DEC_T_Chalk_ZaRodinu` | Tebeşirle "ЗА РОДИНУ!" | (−1.188, −7.40, 1.02), +X'e bakar | 0.50×0.10 | üst torpido T2'nin yan yüzü (r 0.26; kenar boşluğu 5 mm) | Labels (A13) | Silahı sahiplenme |
| T2 | `DEC_T_Stencil_Mk48` | ABD şablon yazısı "MK 48 — WARSHOT — DO NOT DROP" | (−1.188, −9.80, 0.42), +X'e bakar | 0.50×0.064 | alt torpido T1'in yan yüzü | Labels (A14) | Amerikan aslı; T1 ile çift |
| T3 | `DEC_T_SleepingMat` | Üst torpidoda şilte, yastık, katlı battaniye ve 2 kayış | şilte (−1.45, −9.30, 1.32); yastık (−1.45, −8.55, 1.40); battaniye (−1.45, −9.90, 1.38); kayışlar y −9.9 ve −8.8 | şilte 0.50×1.80×0.08; yastık 0.40×0.30×0.08; battaniye 0.45×0.35×0.04; kayış: x −1.73 ve −1.165'te inen U, 0.03 genişliğinde | T2'nin üst çizgisi (z 1.28); kayışlar torpidoyu sarar | Fabric_Olive, Fabric_White | Torpido rafında yatmak gerçek denizaltı hayatı |
| T4 | `DEC_T_Guitar` | Sapından kancaya asılı gitar | gövde (−2.19, −7.756, 1.62); sap (−2.20, −7.756, 2.00); kanca z 2.15 | gövde 0.10×0.36×0.45; sap 0.04×0.05×0.40; tel şeridi | iskele duvarı, kaburga −7.756 (Bant B) | Wood, Steel | Sovyet donanmasının gitarı; tayfanın köşesi |
| T5 | `DEC_T_Shelf_Oil` | Raf: iki konsol, kenar çubuğu, sarı yağdanlık, emaye kupa, bez | raf (1.30, −12.10, 2.20); konsollar x 1.05 ve 1.55, z 2.115; çubuk y −12.005, z 2.235; yağdanlık (1.12, −12.10, 2.28); kupa (1.40, −12.10, 2.255); bez (1.55, −12.10, 2.225) | raf 0.60×0.20×0.02; konsol 0.02×0.18×0.15; yağdanlık r 0.05 h 0.14; kupa r 0.04 h 0.09; bez 0.12×0.14×0.03 | kıç bölme yüzü, sancak, yuvanın (üstü z 1.90) üstünde | Wood, Steel, Paint_Yellow, Paint_Cream, Fabric_White | Bakım işi; kıç bölme boş kalmaz |
| T6 | `DEC_T_PipeTags` | §2, iskele, 2 Rusça şerit | y −6.5 | §2 | iskele boruları | §2 | Tekrar |
| T7 | `DEC_T_RedStar` | Kızıl yıldız bandı | (0.776, −11.75, 1.45), −X'e bakar | 0.24×0.24 | `ST13_TubeNest` iskele yan yüzü (x 0.78) | Labels (`DECOR_STAR_RU`, yeniden kullanım) | Motordan gelenin ilk gördüğü Sovyet işareti |
| T8 | `DEC_T_BattleLantern` | ABD savaş feneri, **yanmaz** (cam, emisyon yok) | (2.21, −9.533, 2.00); cam x 2.13 | 0.14×0.18×0.20; cam r 0.06 × 0.03 (X ekseni); sap ve konsol | sancak duvarı, kaburga −9.533 (Bant A/C) | Paint_Yellow, Glass, Steel | 1985 ABD gemisinin imzası |
| T9 | `DEC_T_Telnyashka` | Tel askıda kuruyan çizgili Sovyet denizci fanilası | (−2.25, −6.867, 1.62); kanca z 1.95 | 0.04×0.50×0.60; 6 lacivert şerit 0.042×0.50×0.03; askı 0.01×0.40×0.02 | iskele duvarı, kaburga −6.867 (Bant A) | Fabric_White, Paint_Navy, Steel | Tayfa burada yaşıyor; T4 ile tek sahne |

**Kontrol:**
- Yerde yeni öğe yok.
- T3 rafın ayak izi içinde kalır. Kayışların dış yüzü x −1.165'tir: torpidodan 2.5 cm dışarı taşar, yolda
  değildir (kızak öbür yandadır).
- T4 ve T9'un alt uçları z ≥ 1.32'dedir; T2'nin üstü 1.28'dir. Dikmelerden (y −10.8 ve −6.0) uzaktadırlar.
- T5 kıç bölmede sancaktadır. Konuşma borusu iskeledeki y −11.8'dedir; rafın üstü kablo kanalının (z 2.595)
  altında kalır.

**Tris:** yaklaşık 0.75k.

---

## 8. Oda 6 — Motor-Akü (y −20.5..−12.5)

**Kimlik:** Sovyet motorcuların Amerikan dizelini kendi yağı, bezleri ve motorun üstünde ısınan çaydanlığıyla
ayakta tuttuğu sıcak, gürültülü oda. ABD'nin kulak koruma levhasına "ОЧЕНЬ ШУМНО" bantlanmış.

**Sahneler:**
- (a) Kıç iskele köşede yağ fıçısı, damlama tavası ve bez kovası: M1, M2.
- (b) Dizel üstünde çaydanlık, kızakta yağdanlık, egzozda sargı: M6, M8, M11.
- (c) Sancak yolunda kulak koruma levhası ve asılı kulaklık: M3, M4.
- (d) İskelede makine defteri ve savaş feneri: M5, M7.
- (e) Akülerin üstünde "NO SMOKING": M9.
- Borular: M10.

**Kaçınılan alanlar:**

| Engel | Alan |
|---|---|
| Dizel kızağı | x −1.1..0.4, y −18.1..−14.7 |
| Volan | y −18.15..−17.95, x −0.85..0.15 |
| Egzoz | (0.07, −15.15), r 0.12, z 1.15..4.0 |
| Sol pompa | (−1.33, −16.4); ön alanı x −1.6..−1.05, y −18.1..−16.4 |
| Baş pompa ön alanı | x −0.6..−0.1, y −14.0..−12.8 |
| Kıç pompa ön alanı | x −0.6..−0.1, y −19.95..−18.75 |
| Yakıt hattı ön alanı | x −2.1..−0.9, y −13.9..−12.7 |
| Akü konsolu ön alanı | x 0.07..1.27, y −14.0..−12.8 |
| Akü hücreleri | x 1.32..1.72, y −20.44..−19.26 |
| Şaft ve yatak | x ±0.25, y −20.3..−18.9 |
| Konuşma borusu ön alanı | x 0.67..1.87, y −14.7..−14.2 |
| Kanat | x −2.0..−0.6, y −13.0..−12.5 |
| Sancak yürüme yolu | x 0.4..1.85, y −18.1..−14.7; yerde hiçbir şey yok |

| # | Ad | Ne | Konum (merkez) | Boyut | Dayanak | Malzeme | Neden |
|---|---|---|---|---|---|---|---|
| M1 | `DEC_M_OilDrum` | Damlama tavası üstünde yağ fıçısı, çelik bantla kıç duvara bağlı, ABD+RU yazılı | tava (−1.48, −19.85, 0.02); fıçı (−1.48, −19.85, 0.48); yazı (−1.48, −19.558, 0.55), +Y'ye bakar; halka (−1.48, −20.49, 0.70) | tava 0.70×0.70×0.04; fıçı r 0.29 h 0.88 (z 0.04..0.92), 2 çember r 0.30; yazı 0.20×0.20 (kenar boşluğu 17 mm) | zemin → tava → fıçı; bant kıç duvara | Steel, Paint_Olive, Labels (A15) | Motor yağ ister; ABD varilinde Sovyet yağı. Kutu collider |
| M2 | `DEC_M_RagBin` | Bez kovası, kenarından bez sarkıyor | (−0.97, −20.25, 0.175) | r 0.15 h 0.35; bez 0.18×0.12×0.06, kenara yaslı | zemin | Paint_Dark, Fabric_White | M1 ile tek sahne |
| M3 | `DEC_M_Sign_Hearing` | "HEARING PROTECTION REQUIRED" levhası ve Rusça "ОЧЕНЬ ШУМНО" bandı | levha (2.315, −16.056, 1.65); yazı x 2.309, −X'e bakar | levha 0.01×0.42×0.17; yazı 0.40×0.15; konsol 0.06 | sancak duvarı, kaburga −16.056 (Bant A) | Paint_Cream, Labels (A16), Steel | Motor gürültüsünü görsel olarak söyler (gürültü göstergesi **değildir**) |
| M4 | `DEC_M_EarDefenders` | Kancaya asılı sarı kulak koruyucu | (2.26, −16.056, 1.38); kanca z 1.50 | 0.08×0.18×0.20 | M3'ün konsolundaki kanca | Paint_Yellow, Steel | M3'ün cevabı |
| M5 | `DEC_M_Clipboard_EngineLog` | "Main Engine Log" panosu, iple bağlı kalem | (−2.31, −14.278, 1.50), +X'e bakar | 0.015×0.23×0.32; kâğıt 0.21×0.29 | iskele duvarı, kaburga −14.278 (Bant A) | Wood, Steel, Labels (A17), Paint_Yellow | ABD formunda Rusça değerler |
| M6 | `DEC_M_OilCan` | Uzun ağızlı pirinç yağdanlık | (−1.00, −15.30, 0.27) | r 0.06 h 0.14; ağız r 0.008 × 0.22, +Y'ye 45° | dizel kızağının iskele payı (x −1.1..−0.9, üstü z 0.20) | Brass, Steel | Dizeli yağlayan el |
| M7 | `DEC_M_BattleLantern` | Savaş feneri, **yanmaz** | (−2.21, −16.944, 2.00); cam x −2.13 | T8 ile aynı | iskele duvarı, kaburga −16.944 | Paint_Yellow, Glass, Steel | T8 ile tutarlı |
| M8 | `DEC_M_ExhaustLagging` | Egzozda 3 yalıtım sargısı ve "CAUTION" künyesi | sargılar (0.07, −15.15, 2.2 / 2.8 / 3.4); künye (0.207, −15.15, 2.20), +X'e bakar | sargı r 0.135 h 0.15; künye 0.20×0.037 | `ST17_Diesel_Exhaust` (r 0.12) | Fabric_White, Labels (`CAUTION`, yeniden kullanım) | Sıcak boru okunur; sargılar z ≥ 2.0'dadır |
| M9 | `DEC_M_NoSmoking_Battery` | "NO SMOKING" plakası, akülerin üstünde | (1.50, −20.494, 1.35), dönüş π | 0.32×0.06 | kıç duvar (yüzü y −20.5 varsayıldı, bkz. §11); hücrelerin üstü z 1.0 | Labels (`NOSMOKE`, yeniden kullanım) | Akü gazı uyarısı; kaptandaki K4/K5 şakasının ciddi eşi |
| M10 | `DEC_M_PipeTags` | §2, sancak, Rusça şerit yok | y −17.0 | §2 | sancak boruları | §2 | Sarı yakıt borusu burada en anlamlı |
| M11 | `DEC_M_Kettle` | Dizel silindir kapağında ısınan çaydanlık | (−0.48, −17.60, 1.40) | gövde r 0.08 h 0.11 (z 1.345..1.455); kapak, topuz, ağız r 0.012 × 0.10, sap | `ST17_Diesel_Head0` üstü (x −0.6..−0.1, y −17.79..−17.41, üstü z 1.345); enjektör x −0.2'de, değmez | Steel, Bakelite | En güçlü yaşanmışlık anı; ısı lambasından (y −15.8) uzak |

**Kontrol:**
- **M1 ve M2:** x −1.83..−0.82, y −20.4..−19.5. Kıç pompa ön alanı x ≥ −0.6, yatak x ≥ −0.25'tir. Tava
  x −1.83'te, kenar şeridinin dışındadır.
- **M6 ve M11:** dizelin kendi ayak izi üstündedir.
- **M3, M4 ve M7:** iç yüzleri x ≥ 2.13'tür (> 1.85); sancak yolunu daraltmazlar.
- **M8:** sargılar askı kirişinden (y −15.5) 0.2 m uzaktadır.

**Tris:** yaklaşık 0.95k.

---

## 9. Labels atlası (`T_Labels_Atlas.png`, 1024 × 2048)

**Boş yer.** Mevcut UV dosyasına ve PNG'ye göre (görsel olarak bakıldı) en alt şerit boştur:
- **S bölgesi:** x 0..1024, y 1690..2048 (resim koordinatı, üst sol köşe 0). v 0..0.1748.
- **B bölgesi:** x 700..1024, y 1570..1690. Poster'in sağı, "НЕ ТРОГАТЬ!" bandının altı.

**Yoğunluk.** Mevcut kâğıtlar yaklaşık 500–670 px/m'dir; yenileri 500–600 px/m.

**UV formülü:** u0 = x/1024, u1 = (x + w)/1024, v0 = 1 − (y + h)/2048, v1 = 1 − y/2048.
Yeni anahtarlar `T_Labels_Atlas_uv.py` › `LABELS` sözlüğüne eklenir.

**Yeniden kullanılanlar (yeni piksel yok):**

| Anahtar | Kullanıldığı öğeler |
|---|---|
| `NOSMOKE` | K5, M9 |
| `SONAR` | R10 |
| `HIGHVOLT` | E9 |
| `RU_DONTTOUCH` | E5 |
| `DECOR_STAR_RU` | T7 |
| `CAUTION` | M8 |
| `SEAWATER`, `FUEL`, `FIREMAIN`, `AIR` | §2 boru künyeleri |

**Yeni atlas parçaları:**

| No | Anahtar | Metin (İngilizce aslı; Rusça → anlamı) | Boyut (m) | px dikdörtgeni (x, y, w, h) | UV (u0, v0, u1, v1) |
|---|---|---|---|---|---|
| A1 | `DECOR_LOG_PAGE` | Daktilo: "DECK LOG — USS SILENT (SSN-417) — 14 OCT 1985", 6 satır saat/derinlik/rota. Son üçte biri karalanmış, kurşun kalemle devam: "ВАХТЕННЫЙ ЖУРНАЛ" (vardiya defteri), "глубина 150" (derinlik 150) | 0.20×0.28 | 764, 1694, 120, 168 | 0.746094, 0.090820, 0.863281, 0.172852 |
| A2 | `DECOR_ORDERS_CLIP` | "COMMANDING OFFICER'S STANDING ORDERS — 1. CALL ME FOR ANY CONTACT. 2. RIG FOR QUIET BELOW 400 FT. 3. NO UNSECURED GEAR." Kırmızı kalemle çapraz: "ТИШИНА!" (sessizlik!) | 0.21×0.29 | 888, 1694, 126, 174 | 0.867188, 0.087891, 0.990234, 0.172852 |
| A3 | `DECOR_CHART_HOME` | "DMA CHART — 1985 — NOT FOR NAVIGATION", ızgara ve isimsiz kıyı çizgisi, kurşun kalemle rota ve sonunda çarpı: "ДОМОЙ" (eve) | 0.60×0.40 | 246, 1694, 300, 200 | 0.240234, 0.075195, 0.533203, 0.172852 |
| A4 | `DECOR_POSTER_SUBS` | "KNOW YOUR ENEMY — SOVIET SUBMARINES — U.S. NAVY", 3 siluet "VICTOR", "ALFA", "TYPHOON". El yazısı ok: "НАШИ" (bizimkiler) | 0.40×0.50 | 2, 1694, 240, 300 | 0.001953, 0.026367, 0.236328, 0.172852 |
| A5 | `DECOR_CONTACT_LOG` | "SONAR CONTACT LOG" tablosu: TIME / BRG / CLASS; alt satırlarda kurşun kalem "шум винта?" (pervane sesi?). Rakamlar anlamsızdır, ipucu vermez | 0.21×0.29 | 764, 1866, 126, 174 | 0.746094, 0.003906, 0.869141, 0.088867 |
| A6 | `DECOR_CRIB_NOTE` | El yazısı liste: "PORT = ЛЕВО / STARBOARD = ПРАВО / FWD = НОС / AFT = КОРМА / DEPTH = ГЛУБИНА" | 0.14×0.187 | 808, 1574, 84, 112 | 0.789063, 0.176758, 0.871094, 0.231445 |
| A7 | `DECOR_DUTY_ROSTER` | Kenarlarda basılı "WATCH, QUARTER AND STATION BILL", üstte bantlı Rusça kâğıt: "ВАХТА" (vardiya), "1 смена / 2 смена / 3 смена" (1./2./3. vardiya), harf kısaltmaları, isim yok | 0.35×0.45 | 550, 1694, 210, 270 | 0.537109, 0.041016, 0.742188, 0.172852 |
| A8 | `DECOR_NAME_COLE` | Daktilo "R. COLE  MM2", yarısına bant: "КОЛЯ" (Kolya) | 0.12×0.05 | 896, 1640, 72, 30 | 0.875000, 0.184570, 0.945313, 0.199219 |
| A9 | `DECOR_SIGN_QUIET_SLEEP` | "QUIET! MEN SLEEPING" | 0.50×0.12 | 246, 1898, 250, 60 | 0.240234, 0.043945, 0.484375, 0.073242 |
| A10 | `DECOR_POSTCARD_MOSCOW` | Kremlin silueti, "МОСКВА 1985" | 0.15×0.10 | 896, 1574, 90, 60 | 0.875000, 0.202148, 0.962891, 0.231445 |
| A11 | `DECOR_TAG_DANGER` | Kırmızı ABD künyesi: "DANGER — DO NOT OPERATE", imza satırı | 0.05×0.09 | 502, 1900, 40, 72 | 0.490234, 0.037109, 0.529297, 0.072266 |
| A12 | `RU_KILLS` | Bant: "УБЬЁТ!" (öldürür!) | 0.20×0.048 | 2, 2022, 100, 24 | 0.001953, 0.000977, 0.099609, 0.012695 |
| A13 | `DECOR_CHALK_RODINA` | Kaba beyaz tebeşir: "ЗА РОДИНУ!" (vatan için!) | 0.50×0.10 | 246, 1962, 250, 50 | 0.240234, 0.017578, 0.484375, 0.041992 |
| A14 | `DECOR_STENCIL_MK48` | Beyaz şablon yazı: "MK 48 — WARSHOT — DO NOT DROP" | 0.50×0.064 | 246, 2014, 250, 32 | 0.240234, 0.000977, 0.484375, 0.016602 |
| A15 | `DECOR_DRUM_OIL` | Şablon yazı "LUBE OIL 2190 TEP — U.S. NAVY", bant: "МАСЛО" (yağ) | 0.20×0.20 | 704, 1576, 100, 100 | 0.687500, 0.181641, 0.785156, 0.230469 |
| A16 | `DECOR_HEARING` | Sarı-siyah "HEARING PROTECTION REQUIRED", bant: "ОЧЕНЬ ШУМНО" (çok gürültülü) | 0.40×0.15 | 552, 1970, 200, 75 | 0.539063, 0.001465, 0.734375, 0.038086 |
| A17 | `DECOR_ENGINE_LOG` | "MAIN ENGINE LOG — DIESEL No. 1" formu; kurşun kalem rakamlar ve "масло долить" (yağ ekle). Yakıt hattı bulmacasına ipucu vermez | 0.21×0.29 | 894, 1872, 126, 174 | 0.873047, 0.000977, 0.996094, 0.085938 |
| A18 | `RU_PIPE_WATER`, `RU_PIPE_FUEL`, `RU_PIPE_FIRE`, `RU_PIPE_AIR` | "ВОДА" (su), "ТОПЛИВО" (yakıt), "ПОЖАРНАЯ" (yangın hattı), "ВОЗДУХ" (hava) | her biri 0.112×0.04 | (2 / 60 / 118 / 176), 2000, 56, 20 | u: 0.001953–0.056641 / 0.058594–0.113281 / 0.115234–0.169922 / 0.171875–0.226563; v 0.013672–0.023438 |

**Stil:** ABD baskıları mevcut tabelalar gibi temiz yazı ve sararmış kâğıt olur. Rusça yazılar mevcut şeritler gibi
el yazısıdır, uçları kıvrık bantlıdır. Bütün parçalar birbirinin ve mevcut parçaların dışında kalır (yukarıdaki
dikdörtgenlerle kontrol edildi). S bölgesinde x 942..1024, y 1694..1824 ve birkaç küçük boşluk yedek olarak kalır.

---

## 10. Toplam ve bütçe

| Oda | Öğe | Yeni tris (yaklaşık) | Bugün | Sonra | Sınır |
|---|---|---|---|---|---|
| 1 Kaptan | 11 | 0.85k | 0.7–3.1k aralığında | < 4k | 40k |
| 2 Radar | 11 | 0.95k | " | < 4k | 40k |
| 3 Yatakhane | 10 | 0.9k | " | < 4k | 40k |
| 4 Elektrik | 9 | 0.9k | " | < 4k | 40k |
| 5 Torpido | 9 | 0.75k | " | < 4k | 40k |
| 6 Motor-Akü | 11 | 0.95k | " | < 4k | 40k |

**Hedef karşılaştırması:** tahminler, istenen +1.5–4k'nın **altında** kalır (8–10 dilimli silindirlerle hesaplandı).
Fark için iki yol var:
1. Fıçı, makara, termos, rulolar, kulaklık ve fener silindirleri 12–16 dilime çıkarılabilir (oda başına
   yaklaşık +0.3k).
2. Yedek öğeler eklenebilir. Yedekler henüz yerleştirilmedi; kullanıcı isterse aynı kurallarla konur:
   - Kaptan: ABD bayrağının yanına eski Amerikan kaptanın çerçeveli resmî fotoğrafı (atlas), üstüne Rusça bant.
   - Radar: sancak duvarında ikinci bir kulaklık askısı.
   - Yatakhane: ranza perdelerine iliştirilmiş iki fotoğraf.
   - Elektrik: tablonun üstünde yedek ampul kutusu (sigorta değil).
   - Torpido: torpido kızağının yanında tahta takozlar.
   - Motor: akü hücreleri üstünde kauçuk eldiven.

**Malzeme:** yalnız mevcut malzemeler kullanılır; yeni malzeme ya da doku yoktur (atlas aynı dosyadır).

**Collider:** yerdeki büyük öğelere basit kutu collider verilir (R10, E4, M1). Gerisine collider verilmez: hepsi
duvar, raf ya da ranza içindedir.

---

## 11. Mevcut yerleşimde bulunanlar (bu planın konusu değil; düzeltilmedi, kullanıcıya rapor)

Kaynak koddan hesaplandı, sahnede ölçülmedi.

1. **Radar iskele rafı ve 1-2 kapağı.** `PR02_RackPort` x −1.875..−1.325, y 12.75..13.55, z 0..1.9'dadır. 1-2
   kapağının el çarkı (x −1.37, y 13.48, r 0.2, z 0.88..1.28) rafın içinde kalır. Kanat (y 13.54..13.61) rafa
   yaklaşık 1 cm biner.
2. **Torpido: joystick ile torpido burunları.** `ST14_Joystick` gövdesi x −1.82..−1.22, y −5.6..−4.6, z 0..0.85.
   Üst gövdesi x −1.82..−1.60, z 0.85..1.45. Torpido burunları (x −1.71..−1.19, y −5.6..−5.1) iki gövdeye de girer.
3. **Torpido: vinç kancası.** `ST13_Crane_Hook` alt ucu z 1.72'dedir, yürüme yolunun ortasındadır (x −0.6).
   Oyuncu kapsülü 1.75 m'dir: baş çarpması.
4. **Torpido: vinç kirişi ve borular.** Vinç kirişi (y −8.47..−8.33, z 3.11..3.29, x ±1.7) yeşil (z 3.05..3.19) ve
   çelik (z 3.195..3.285) tavan borularının içinden geçer.
5. **Kaptan: tavan lambası ve periskop.** İlk tavan lambası (0, 15.17, z 3.38..3.63; kafes r 0.26) periskop
   borusuyla (0, 15.0, r 0.15, z 1.1..3.6) ve kuyu halkasıyla (z 3.65) üst üste biner.

---

## 12. Bilerek konmayanlar (bir mekaniği önceden belirler; karar kullanıcının)

- **Yangın söndürücü, sızıntı tıpası, hasar kontrol dolabı:** yangın ve su alma ⬜ planlı. Oyuncunun neyle
  düzelteceği açık; duvarda söndürücü görmek o kararı verir.
- **Gürültü göstergesi gibi duran kadranlar** (Kaptan ve boru ağızlarının yanı): ⬜ sessizlik kuralı. Bu yüzden
  Kaptan'a saat ya da kadran konmadı.
- **Kırmızı lambalar:** torpido alarmıyla karışır. Ranza lambaları sıcak renktir ve Light yoktur.
- **Savaş fenerleri (T8, M7) yanmaz.** Elektrik kesintisinde yanmaları bir mekanik olur; kullanıcı kararıdır.
- **Ekip düğmeleri, ses çarkları, çıkış çarkı** (jam): yerleri kullanıcı kararı (`JAM_ISTASYON_ESLEME.md`).
- **Mors tahtasına yazı, ikinci bir el kitabı, torpido yükleme talimatı, sapan veya halat:** ilgili mekaniklerin
  (Mors, el kitabı, 13 yeni torpido yükleme) içeriğine aittir.

---

## 13. NOT ASSESSED (bu planda ölçülmedi)

- **Gerçek mesh mesafeleri.** Bütün açıklıklar kaynak koddaki kutu ve silindir ölçülerinden hesaplandı.
  Blender'da ve Unity'de (kapsül r 0.25 h 1.75 yürüyüşü) ölçülmedi.
- **Kaburga, lamba ve askı kirişi y'leri.** `build_ship.py` formüllerinden hesaplandı, sahnede okunmadı.
- **Kıç duvar yüzü.** `bulkhead("SM_SternWall", y=STERN_Y)` için duvarın hangi yöne kalınlaştığı okunmadı. M1 ve M9
  yüzün y −20.5'te olduğunu varsayar.
- **Kapak kanadının ekseni.** Kanadın XZ düzleminde ve y'de 0.07 kalın olduğu `ellipse_disc` + translate'ten
  çıkarıldı, ölçülmedi.
- **Atlas.** Yeni parçaların PNG'ye nasıl basılacağı (atlası üreten araç ya da betik) okunmadı. Yerleri yalnız UV
  dosyası ve PNG'nin görüntüsüyle kontrol edildi.
- **Jam kopyaları.** Kapalı (inactive) `Jam_*` kopyaları ile çakışma kontrol edilmedi. Açılırlarsa dekorla üst üste
  binebilirler.
- **Tris.** Sayılar tahmindir; `tri_count` ile ölçülmedi.
- **Ekran görüntüleri ve oyun içi deneme** yapılmadı.

---

## 14. Yapım notu (main session / Blender)

- **Nereye eklenir.** Öğeler `build_rooms.py` › `build_decor(n, c)` içine oda oda eklenir. Mevcut yardımcılar
  kullanılır: `group`, `B`, `C`, `Q`, `quad_uv`, `label`, `snap_wall`. Mümkün olduğunda öğe, dayandığı istasyon
  grubuna parent edilir (`DEC_*` adı korunur). Sonra FBX ve prefab yeniden üretilir.
- **Ölçüm ve görüntü.** Her odadan sonra `tri_count` alınır ve 4 göz hizası görüntüsü çekilir (1.7 m).
- **Unity.** Kapsül yürüyüşü yeniden çalıştırılır.
- **Kayıt.** Her yapım adımı `WORKLOG.md`'ye (sahne, prefab, FBX, atlas) ve `PROGRESS_TREE.md` oda durumuna yazılır.
  Bu belge `WORKLOG.md`'ye ve `MAIN_GDD.md`'ye dokunmadı. Dekor oyuncu deneyimini değiştirmediği için GDD
  değişikliği gerekmez; kullanıcı isterse "Kabin dekorları" bölümüne yeni gemi için bir satır eklenir.
