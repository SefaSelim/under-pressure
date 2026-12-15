# SubmarineV2 — Yazılımcılar için model notları

Şimdilik oda 1 (Kaptan), oda 2 (Radar), yatakhane afişi ve dış gövde yazıldı; diğer odalar kendi Faz B turlarında eklenir.

Her model için bir dipnot: **süs mü, mekanik parçası mı**, ne için yapıldı, nerede kullanılacak, hangi parçası
döner, yanar ya da yazı gösterir. Kurallar (süreler, sayılar) burada karara bağlanmaz: `MAIN_GDD.md`'ye bakın.
Mekanikleri ekip yazar; modelciler yalnız paneli ve hareketli parçaları hazırlar.

Etiketler: **MEKANİK** = oyuncu dokunur ya da kod oynatır · **GÖSTERGE** = kod yakar, döndürür ya da yazı basar, oyuncu
dokunmaz · **SÜS** = hiçbir kod bağlanmaz.

Adlar Unity'deki adlardır: `PF_SubV2_Room01_Kaptan.prefab` › `SM_SubV2_01_Kaptan` altında. Pivot adı `_Pivot` ile biter;
ibreler ve kollar kendi pivotlarında (yerel X ya da Z ekseninde) döndürülür.
Hareketsiz parçalar performans için `MERGED_<prefab>` altında malzemeye göre birleştirilir (asıl parçanın renderer'ı kapalıdır);
adında Button, Knob, Lever, Lamp, Lens, Needle, Display, Screen, Glass, Mine, Marker, Wheel vb. geçen parçalar ve `_Pivot` altı
birleştirilmez, kod bunlara doğrudan erişir.

## Oda 1 — Kaptan (Faz B, 2026-12-11)

### Dümen masası — `JS_HelmDesk_*` (gövde) + `Jam_Station_Helm` (jam aletleri) — MEKANİK
- Keskin U: düz ön (z 21.40–21.87) ve iki düz kanat (x ±1.53–2.00). Gövde, kapaklar, plinth, lastik kenar ve tutamak
  **SÜS**tür. Çarpışma: `COL_HelmDesk` › `_Front`, `_WingPort`, `_WingStbd` (basit kutular).
- Jam aletleri jam'deki gibi çalışır, yalnız düz yüzeye oturtuldu: `Helm_Wheel_Pivot` (direksiyon),
  `Helm_Depth_Lever_Pivot`, ibreler `Helm_Heading/Depth/Rudder_Needle_Pivot`, `Helm_Fault_Reset_Selector_Pivot`,
  `Jam_Helm_Levers` (SKOR / DIFF), `Jam_Helm_Sonar_Screen`.
- **Asıl rota haritası dümendeki sonar ekranıdır** (`Jam_Helm_Sonar_Screen`), harita masası değil.
- `JS_HelmDesk_DeckBridge`: masa altındaki boşluğu kapatan zemin plakası (SÜS, yürünür).

### Otopilot paneli — `ST04_Autopilot` — MEKANİK (yalnız panel hazır)
- Yer: sancak kanadının üstü, dümenciye bakar. Kural: GDD › *Otopilot*.
- `ST04_Autopilot_Engage_Lever_Pivot`: devreye alma kolu (oyuncu çevirir).
- `ST04_Autopilot_Counter_Display_Digits`: **geri sayım** yazısı (TMP değil, mesh "20"; kod bunu
  gizleyip yerine TMP basabilir ya da mesh'i değiştirebilir). Arka plan `_Counter_Display` (UP_screen), cam
  `_Counter_Glass` (renderer kapalı: rakamı örtüyordu), etiket SECONDS. Rakam malzemesi `UP_led_counter`
  (parlayan yeşil; ortak `UP_led_green` değiştirilmedi). Sayaç **otopilotun 20 saniyelik çalışma süresini** 20'den geriye sayar (kullanıcı kararı 2026-12-11; GDD › *Otopilot*). Mesh rakam "20". HOT lambası kırmızı kalır.
- `ST04_Autopilot_Heat_Needle_Pivot`: ısı ibresi (GÖSTERGE).
- `ST04_Autopilot_Lamp_Engaged` (ON) ve `ST04_Autopilot_Lamp_Overheat` (HOT): GÖSTERGE lambaları.
- Çarpışma `COL_ST04_Autopilot`. Yazılar AUTOPILOT MK 2, bant АВТОПИЛОТ: SÜS.

### Mayın masası (eski adıyla harita masası) — `ST02_MapTable` — GÖSTERGE
- Odanın ortasında (merkez x 0, z 17.61), 1.0 × 1.4 m, yükseklik 0.88. Etrafında dolaşılır; kıç kenarı periskopun dönüş
  çemberinin (eksen z 16.05, oyuncuyla 0.80 m) dışında kalır.
- `ST02_MapTable_Relief`: kabartmalı deniz tabanı (sabit). `ST02_MapTable_Mine_00..06`: kırmızı mayınlar,
  `ST02_MapTable_SubMarker`: pirinç denizaltı işareti; ikisini de kod taşıyabilir/gösterip gizleyebilir
  (sonarcı mayın işaretleyince, GDD › *Radar odası*). Cam `ST02_MapTable_GlassTop`.
- Masa alanı: x −0.43…0.43, z 16.98…18.24 (dünya, metre). Kapaklar, yan paneller, MINEFIELD PLOT ve МИНЫ: SÜS.

### Arıza panosu — `ST03_FaultBoard` — GÖSTERGE (+ bir MEKANİK düğme)
- İskele duvarı, z 18.12; genişlik 1.40 (duvara sığdı).
- `ST03_FaultBoard_Lamp0..5`: altı oda lambası (her birinde `_Lens` yanar). `ST03_FaultBoard_Buzzer`: zil.
- `ST03_FaultBoard_Ack`: susturma/onay düğmesi (oyuncu basar).

### Ses ölçer — `ST18_NoiseMeter` — GÖSTERGE
- Dümen masası önü üstünde, iskele tarafı (x −0.75). `ST18_NoiseMeter_Dial_Needle_Pivot`: ibre (0–100).

### Periskop — `Jam_Station_Periscope` — MEKANİK (jam'deki gibi)
- Kapaktan ~2 m önde, tavanın ortasında (x 0, z 16.05), alt ucu 1.94 m: girişte başa çarpmaz.
- `Periscope_Lift_Pivot` (iniş/çıkış), `Periscope_Train_Pivot` (360° dönüş). Kural: GDD › *Periskop*.
- Tavandaki boru ve flanş (`JM_Periscope_*` yerine `periscope_tube`) SÜS.

### Konuşma borusu — `TalkTube` (PF_SubV2_TalkTube) — MEKANİK (model hazır)
- Sancak duvarı, z 19.92, dümene yakın. Kural: GDD › *Konuşma borusu istasyonu*.

### Süsler — `DEC_K_*` — SÜS (kod bağlanmaz)
| Ad | Ne | Yer |
|---|---|---|
| `DEC_K_SpareToggles` | 5 korumalı yedek şalter (SPARE, НЕ ТРОГАТЬ); kollar `_Lever_Pivot` var ama süs | iskele kanadı üstü |
| `DEC_K_Binders` | lastik bantlı iki klasör | iskele kanadı köşesi |
| `DEC_K_BuilderPlate` | pirinç tersane plakası (BUILT 1983 GROTON) | sancak kanadı yanı |
| `DEC_K_HookRail` | askılık: kaptan şapkası 3. kancada (bandı kancaya geçmiş), dürbün 1. kancada askısıyla | iskele duvarı, dümen yanı |
| `DEC_K_RegShelf` | kitap rafı (sözlük, kılavuz, УСТАВ) | iskele duvarı |
| `DEC_K_PhotoFrame` | 1985 devir teslim ekibi fotoğrafı | iskele duvarı |
| `DEC_K_WatchBill` | nöbet çizelgesi (ABD adları çizili, Rusça adlar kırmızı) | sancak duvarı |
| `DEC_K_Plaque` | IN COMMISSION levhası, ВМФ flaması | sancak duvarı, z 16.17 (kıç perdedeki RIG FOR QUIET afişiyle çakışıyordu) |
| `DEC_K_Portrait` | portre | kıç perde |
| `DEC_K_ChartHome*`, `DEC_K_FiddleRail`, `DEC_K_Thermos`, `DEC_K_DeckLog`, `DEC_K_TeaGlass`, `DEC_K_Ashtray`, `DEC_K_NoSmoking` | harita dolabı üstü ve çevresi | kıç iskele köşe |
| `PR01_ChartLocker` | harita dolabı (çekmeceler açılmaz) | kıç iskele köşe |

### Duvar giydirmesi — `DEC_K_W_*` — SÜS (kod bağlanmaz; 2026-12-11, jam yoğunluğuna çıkmak için)
| Ad | Ne | Yer |
|---|---|---|
| `DEC_K_W_LockerP`, `DEC_K_W_LockerS` | alçak çift kapılı yedek parça / batarya dolabı (asma kilitli, açılmaz) | iki duvar, periskop hizası (z 15.8–16.8); kutu çarpıştırıcısı var |
| `DEC_K_W_DCLocker`, `DEC_K_W_JacketLocker` | uzun tek kapılı hasar kontrol / can yeleği dolabı (açılmaz) | iki duvar, dümen önü (z 19.1–19.7); kutu çarpıştırıcısı var |
| `DEC_K_W_JBoxP_01`, `DEC_K_W_JBoxS_02` | buat kutusu (DANGER 440 V / 115 V), kapak açılmaz | iki duvar, harita masası hizası, diz boyu |
| `DEC_K_W_TrayP`, `DEC_K_W_TrayS` | kablo kanalı, içinde 3 kablo | iki duvar, z 0.98 (masanın yanında duvardan en çok 10 cm) |
| `DEC_K_W_SkirtP`, `DEC_K_W_SkirtS` | süpürgelik boyunca 2 boru (conduit), uçları duvara girer | iki duvar, z 0.48 |
| `DEC_K_W_ValveP`, `DEC_K_W_ValveS` | dikey hidrolik / deniz suyu hattı + kırmızı volanlı vana (HYD 3, SW 2). **Dönmez** — ileride bir vana mekaniği olursa volan `_HW_Rim` + `_HW_Spokes` | iskele dümen önü, sancak kıç köşe; kutu çarpıştırıcısı var |
| `DEC_K_W_LanternP` | savaş feneri (ışık yok, süs) | iskele kıç, harita dolabının üstü |
| `DEC_K_W_Depth`, `DEC_K_W_Clino` | derinlik saati (FEET) ve yatma göstergesi (LIST). **İbre oynamaz**; derinlik mekaniği gelirse `DEC_K_W_Depth_Dial_Needle_Pivot` döndürülebilir | sancak duvarı, harita masası hizası |
| `DEC_K_W_Grime*` | pas akıntısı, yer kiri, su lekesi, el izi çıkartmaları (`UP_k_grime_decal`, saydam, gölge yok) | iki duvar ve kıç perde |

## Oda 2 — Radar (Faz B makro, 2026-12-15)

`PF_SubV2_Room02_Radar.prefab` › `SM_SubV2_02_Radar` altında, jam aletleri oda kökünde (`Jam_*`).

### Dinleme konsolu — `Jam_Station_Soviet_Listening` — MEKANİK (jam radyo/sonar kodu bekliyor)
Jam'deki Sovyet dinleme masası, yerinde. Radyo ve sonar şifresi (frekans, yön, Mors) buraya bağlanır (GDD › *Radyo ve sonar*).

### Hidrofon — `Jam_Station_US_Stolen_Sonar` + `Hydro_*` — MEKANİK (kod yazıldı: `Assets/Scripts/Hydrophone/`)
Amerikan ACOUSTIC RECEIVER; ön yüzü koridora döndürüldü, masa sancak duvarında (x 1,26–1,99, z 10,94–12,10).
- `Hydro_Headset` (pivot kancadaki temas noktası): kulaklık; takılıyken kod gizler. Tıklama kutusu çalışma anında eklenir.
- `Hydro_Headset_Hook`: masa ön kenarının altındaki kanca; kablo boyu buradan ölçülür.
- `Hydro_Jack` (PHONES kutusu), `Hydro_Headset_Cord`, `Hydro_Jack_Lead`: süs kablolar.
- Ekran: `Sonar_US_Waveform_Phosphor_Glass` önüne kod `Hydro_Screen` kurar (halka çubuğu, ses izi, TEMAS yazısı).
- Hiçbir `Hydro_*` parçası birleştirmeye girmez (`SubV2_Perf.cs` atlama listesinde).

### Mayın sonarı — `ST07_Sonar` — MEKANİK (yazılmadı)
Ekran, iz topu, MARK düğmesi, menzil/kazanç düğmeleri (GDD › *Radar odası*).

### Raflar — `PR02_RackAft`, `PR02_RackFwd` — SÜS
Kıçta sonar kayıt cihazı (kâğıt penceresi, mürekkep izleri, sepete akan kâğıt şerit, “SONAR RECORDER”, bant “САМОПИСЕЦ”);
başta yedek lamba dolabı (“ELECTRON TUBES · SPARES”, bant “ЗИП”, üstünde 6AU6 kutuları). Kutu çarpıştırıcıları `Colliders` altında.

### Süsler — `DEC_R_*` — SÜS (kod bağlanmaz)
- `DEC_R_Pennant`: Sovyet ödül flaması “ЛУЧШИЙ АКУСТИК 1984” (yıldız, saçak, püsküller); eski boş kırmızı bez yerine.
- `DEC_R_Mat_Radar` / `_Sonar` / `_Hydro`: nervürlü kauçuk paspaslar; döşeme muayene kapağının dışında.
- `DEC_R_W_*`: sonar bant dolabı (iskele), iki buat, cihaz arkalarından duvara kablo demetleri, gövde geçiş rakoru,
  iki vana, süpürgelik boruları, imza çizelgesi “ШУМЫ ЦЕЛЕЙ”, masa defteri, savaş feneri (kıç perde), QUIET levhası
  (baş perde, bant “ТИШИНА!”), pas/kir izleri (gölge yapmaz).

### Yangın istasyonu — `FireStation` (PF_SubV2_FireStation) — MEKANİK
Pano 0,52 m'ye genişledi; tüpün sağında dikey CHARGE kadranı: `FireStation_Gauge_Float` (kırmızı şamandıra, %0'da durur)
`FireStation_Gauge_Top` boş nesnesine (%100) doğru kodla kayar. Radar odasında kara tahtadan uzağa, kıç kapıya doğru kaydı.

## Oda 3 — Yatakhane

### Kontrol afişi — `Jam_Decor_ControlsPoster` — SÜS (oyuncuya kontrolleri gösterir)
- Oyunun başladığı odada: sancak duvarı ön köşe (z 6.88–7.36), ilk yardım kutusunun yanı. Ön perde değil: açık
  kapak kanadı onu örtüyor.

### Fan şalteri — `ST09_FanSwitch` — MEKANİK (yazılmadı)
- `ST09_FanSwitch_Lever_Pivot`: döner kol, 1,22 m; yukarı = ON, 90° sağa = OFF (panelin normali etrafında).
- `ST09_FanSwitch_Pilot_Lens`: çalışma lambası. Çarpıştırıcı `COL_ST09_FanSwitch`.

### Fanlar — `ST09_Fan0`, `ST09_Fan1` — MEKANİK (yazılmadı)
- `ST09_Fan{0,1}_Rotor_Pivot`: pervane, dikey eksende döner.
- `ST09_Fan{0,1}_Telltale_Pivot_{0,1}`: ızgaraya bağlı kâğıt şeritler; fan açıkken uçuşur, kapalıyken sarkar (gösterge).

### Ekip düğmesi ve ses çarkları — `Jam_Cabin_Settings`, `Jam_Chalk_Invite` — MEKANİK (jam kodu, bu odada bağlı değil)
- Baş perdedeki `DEC_Y_W_Settings` panosunda (pano SÜS): sol üst davet düğmesi, sağ üst `Volume_Wheel_Sfx`, sol alt `Volume_Wheel_Music`,
  sağ alt `Volume_Wheel_Voice`. Merkezler 1,335 ve 1,045 m. Adlar jam ile aynı.

### El kitabı — `Jam_Decor_CrewManual` — MEKANİK (jam kodu, bu odada bağlı değil)
- Sancak ranzasının koridor yüzündeki eğik rafta (`DEC_Y_BunkS_Ledge`, 55°). Kod kitabı eline alınca aynı yere koymalı.
- `Jam_Operating_Manual` kapalı (silinmedi): kullanılıp kullanılmayacağı açık.

### Telsiz — `Jam_TwoWayRadio` — MEKANİK (jam kodu, bu odada bağlı değil)
- Duvar rafında (`ST_Y_RadioShelf`, üst yüz 1,11 m), ön yüzü odaya bakar. Önceden duvara bakıyordu.

### Oksijen ve yangın — `Jam_Oxygen_Station`, `FireStation` — MEKANİK
- Oksijen yerinde kaldı (kollar 1,42 m). `DEC_Y_Mat_Oxygen` paspası iki pompacının yeridir (çarpıştırıcısı yok).
- `FireStation` z 3,98'de, 0,30 m yukarıda; alma ve geri asma Play Mode'da denendi.

### Dolaplar — `ST_Y_Lockers` — MEKANİK (yazıldı: `CrewLockers`)
- `ST_Y_Locker{1..4}_Door_Pivot`: kapak menteşesi (FBX'te yerel Z = yukarı); 1–2 üst, 3–4 alt sıra, 1 ve 3 solda. 92° açılır: 100°'de 2 numara ranza direğindeki kepe değer.
- Kapağa bağlı her şey pivotun altındadır ve `SubV2_Perf.cs` birleştirmesinin dışında kalmalıdır. `ST_Y_Locker{n}_In_*` içindeki eşyalar SÜS'tür, alınmaz.
- Çarpıştırıcı `COL_ST_Y_Lockers` (gövde); kapakların katı çarpıştırıcısı yoktur. Nişangâh kutuları oyun başlayınca kodla kurulur.
- Yalnız numara kartı var, ad yok (kullanıcı kararı). Jam'in `Jam_Decor_Lockers` nesnesi bu odadan silindi.

### Yatak altı botlar — `DEC_Y_Bunk{P,S}_Boot*` — SÜS
- İskelede bağcıklı ABD botu, sancakta Sovyet çizmesi; deri dokusu `UP_y_boot_leather`.

### Süsler — `DEC_Y_*` — SÜS (kod bağlanmaz, asla hareket etmez)
- `DEC_Y_BunkP`, `DEC_Y_BunkS`: iki ranza; kutu çarpıştırıcıları `COL_DEC_Y_BunkP/S`. Dört yatak, isim kartı + Rusça bant.
- `DEC_Y_W_DuctP/S` (hava kanalları), `DEC_Y_W_EAB` (acil solunum hattı), `DEC_Y_W_NetP` (file raf), `DEC_Y_W_JacketHook`,
  `DEC_Y_W_Tea`, `DEC_Y_W_Oxygen` (levhalar, КИСЛОРОД bandı), `DEC_Y_W_QuietTape`, zemin ve duvar izleri.

## Oda 4 — Elektrik (Faz B, 2026-12-15)

### Sigorta kutusu — `Jam_Station_Fuse_Box` — MEKANİK (jam kodu, bu odada bağlı değil)
- Jam'deki yeri, parçaları ve adları aynı (ortası 1,53 m). Kapak pivotu `Fuse_Door_Pivot`; kapağın açılma yolu boş bırakıldı (takım panosu ve fener yolun dışında).
- Altındaki iki zırhlı kablo artık `DEC_E_Junction` buatına girer (SÜS).

### Dümen kablo dolabı — `Jam_Helm_Wire_Cabinet`, `Jam_Helm_Wire_Glass_Cover`, `Jam_Wire_Cover_Closed_Pose` — MEKANİK (jam kodu, bu odada bağlı değil)
- Hepsi birlikte **+0,80 m** yükseldi (y 0,465 → 1,265); yuvalar 1,03–1,42 m, lambalar 1,53 m. Parça adları ve aralarındaki ölçüler aynı. Dolabın çarpıştırıcısı onunla yükseldi.
- `Jam_Wire_Cover_Pivot`: sökülmüş kapak, 2S tablosuna yaslı. Kapağı takan kod `Jam_Wire_Cover_Closed_Pose` yerini kullanabilir. `Wire_Cover_Screws` kapalı; vidalar tezgâhtaki tenekede (`DEC_E_Bench_ScrewTin`).
- `Wire_Led_Letter_*`, `Wire_Note_*_Letter` ve dolabın Türkçe baskısı kapalı kalır (eski yazılar).
- `DEC_E_WireStand`: altlık, gövde ve kâğıt kapağı — SÜS.

### Yangın istasyonu, ışık şalteri, konuşma borusu — `FireStation` (+0,30 m), `LightSwitch`, `TalkTube` — MEKANİK

### Ana tablolar — `ST_E_SwbdPort` (1S), `ST_E_SwbdStbd` (2S) — SÜS
- Göstergeler, bıçak şalterler, kesiciler ve düğmeler oynamaz; yanan lamba yoktur. Bir mekanik bağlanacaksa parçalar ayrı adlıdır (`..._Meter0`, vb.) ama merge listesinden çıkarılmalıdır.

### Süsler — `DEC_E_*` — SÜS (kod bağlanmaz, asla hareket etmez)
- `TrayP/S` (kablo tavaları), `Drops` (tablolardan, sigorta kutusundan ve dolaptan tavaya çıkan kablolar), `Cond` (duvar boruları), `BandsP/S` (boru künyeleri).
- `Bench` (tezgâh, Sovyet osiloskobu, takım kutusu, mengene, havya, çekiç, turşu kavanozları), `Board` (takım panosu), `Drum` (kablo makarası).
- `AftBhd` (kurukafa levhası, eldivenler, kurtarma kancası, kasalar, `AftBhd_Samovar`), `ForeBhd` (yedek ampul dolabı, tablo defteri, tabure), `StbdWall` (tek hat şeması, ekibin kendi şeması, vana hattı), `Lantern`, `Mat*`, `FloorScuffs`, `GrimeP/S`.

## Dış gövde — `PF_SubV2_Exterior` — SÜS
- Kule (z 14.15 merkez), kule ve pruva dümenleri, direkler, güverte örtüsü, kıç kanatları, pervane, numaralar.
  Pervane göbeği/kanatları (`SM_PropHub`, `SM_PropBlade`) kodla döndürülebilir (GDD › *Periskop*: hızla döner).
  Periskop direği kulenin içinden iç periskopun tam üstüne (z 16.05) iner.
- 2026-12-11 mikro tur: kule gerçek kalınlıkta (1.9 m; önceden ince kart gibiydi), kule ve kıç dümenleri kalın kanat
  kesitli. Kıç dümenleri tek kesitten bölündü: sabit kanat `SM_SternFin_{Up,Dn,L,R}` + arkasında hareketli yüzey
  `SM_SternFin_*_Surface` (menteşe çizgisi %66 veterde; kod isterse bu yüzeyi döndürebilir, şimdilik SÜS).
- Güverte örtüsü alçak (gövdenin 0.16 m üstü) ve kubbe tabanında biter. Kapaklar (`SM_Ext_Hatch_*`) güverteye
  gömülü, çevresinde `SM_Ext_HatchRing_*`.
- Yeni SÜS: kaynak dikişi halkaları `SM_Ext_Seam_*` (3 m arayla), çinko anotlar `SM_Ext_Anode_*`, kule seyir
  fenerleri `SM_Ext_SailLight_-1` (kırmızı, iskele) / `_1` (yeşil, sancak) ve `SM_Ext_MastheadLight`, kule üstü köprü
  kapağı `SM_Ext_BridgeHatch`, sancak pruvada çapa yuvası `SM_Ext_Anchor*`, kıçta çekme gözü `SM_Ext_TowPadEye`.
  Fenerler ışık vermez (yalnız renk); ışık istenirse ekip ekler.
- Gövde dokusu `T_Hull_Exterior.png` yeniden yapıldı: eski keskin dikey akıntılar barkod gibi görünüyordu, yerine
  yumuşak lekeler ve hafif aşınma (512 px = 1 m, döşenir).

### Oda 2 — mikro tur (2026-12-15 gece)
- **MEKANİK — `Hydro_Panel`** (jam alıcısının önüne takılı yeni ön panel; jam'in eski ekranı, HEAT ibresi, ayar düğmesi, soğutma lambası ve isim plakası prefab'da kapatıldı): `Hydro_CRT_Glass` (ekran yazıları ve ses izi bunun önüne çizilir), `Hydro_Range_Knob_Pivot` (RANGE düğmesi; panelin normali etrafında döner, halka başına 50°, -100..+100), `Hydro_RingLamp_0..4_Lens` (halka lambaları 150..1000), `Hydro_Signal_Needle_Pivot` (SIGNAL ibresi, -60..+60), `Hydro_Power_Lens` (PWR). Kod hepsini adıyla bulur.
- **MEKANİK — yangın istasyonu `FireStation_Gauge_Seg0..9`**: CHARGE ışık çubuğu, alttan üste; kod dolulukla yakar. Eski `Gauge_Float` / `Gauge_Top` kalktı.
- **SÜS:** kayıt cihazı kâğıt kılavuzu `PR02_RackAft_PaperGuide`; paspaslar 16 mm dolu taban + kaburga; ışık düğmesi kutusu uzadı (1,16–1,58 m).

### Oda 1 ve 2 — göz hizası (2026-12-15)
- **Kural:** ana ekran ortası 1,40–1,55 m, düğme/kol 1,05–1,30 m, 0,90 m altında kullanılan parça yok. Yeni istasyonlar buna göre yapılır.
- **MEKANİK — `Jam_Helm_Sonar_Screen`:** artık dümen masasının üstündeki `DEC_K_SonarPod` monitöründe (yeri `DEC_K_SonarPod_Mount`). Parça adları (`Screen_Sonar`, `Sonar_Screen_Frame`) aynı.
- **SÜS — `DEC_K_SonarPod`, `DEC_K_SonarPanel`** (SONAR REPEATER; BRIGHT/FOCUS düğmeleri ve lambaları bir şeye bağlı değil).
- **SÜS — `DEC_R_W_LockerDeskA`, `DEC_R_W_LockerDeskB`, `DEC_R_W_LockerHydro`:** yükselen masaların altındaki dolaplar.
- Dinleme konsolu, alıcı, `Hydro_*`, `ST07_Sonar` ve bu iki odadaki `FireStation` 0,30 m yukarıda; adlar değişmedi.
