# Jam istasyonları → yeni denizaltı (SubmarineV2) eşleme notu

Tarih: 2026-12-07 · Yazan: mby (Claude Code) · Dal: `v0.33-mby_submarineRebuild`

Kullanıcı isteği: "Jam istasyonlarını da taşı." Bu not, taşımanın neden şu an doğrudan kopyalama ile yapılmadığını
ve programcının neyi nereye bağlayacağını söyler.

## İlk gönderimden sonra değişenler (2026-12-08 ikinci geçiş, `v0.34-mby_openToWork`)

Parça adları korundu; aşağıdakiler yeni ya da yer değiştirdi:
- **Dümen kablo dolabı** (`Jam_Helm_Wire_Cabinet`) kaptan masasından **Elektrik odasına** geri döndü (kullanıcı kararı). Dümen masası duvardan duvara; cam kubbeye girilmez.
- **Işık:** her odada `LightSwitch` (prefab `PF_SubV2_LightSwitch`, kol `LightSwitch_Lever_Pivot`, lamba `LightSwitch_Lamp`); tavanda bir ana lamba (`Light_Lamp*`), yerel küçük lambalar `Light_LampAux_*`; her odada dört alarm lambası `Jam_TorpedoAlarm_<rr>_AftPort/AftStbd/ForePort/ForeStbd` (kendi `Light`'larıyla); dizelde `Jam_DieselSiren_Stbd/Port`.
- **Konuşma borusu:** `TT_TalkTube_Tee` ana borudan iner, ağız 1,60 m, `Plate_Number` yok; odalardaki yerleri değişti.
- **Harita masası:** `ST02_MapTable_Mine_00..06` (mayınlar), `ST02_MapTable_SubMarker` (denizaltı işareti), `ST02_MapTable` altında.
- **Torpido:** `ST13_CraneControl_*_Lever_Pivot` (vinç kolları), `ST13_Tray_RamValve_Wheel_Pivot` (kızak itme valfi), `EXT13_Tube_Muzzle` (dışarıdaki kovan ağzı), `ST20_CounterScope_Screen` (karşı torpido gözetleme ekranı).
- **Yatakhane:** `Jam_Decor_BunkBed_2` (ikinci ranza, 4 yatak), `ST_Y_RadioShelf` (telsiz rafı), `Jam_Operating_Manual` (el kitabı ranzada; el kitabı masası kalktı).
- **Radar:** `PR02_RackPort` rafı jam dinleme masasının içine giriyordu; raf yana alındı (Blender 1.62, 13.10, −90°). Mors tablosu tebeşirle karatahtada (`JM_Rad_Chalkboard`).

## Ne taşındı (2026-12-07 08:17)

Jam istasyonlarının **modelleri** yeni oda prefab'larına `Jam_<isim>` adıyla, **kapalı** (inactive) başvuru kopyası
olarak kondu: yalnız görseller (script ve collider'lar çıkarıldı), parça isimleri ve pivotlar jam'deki gibi, yeni
istasyonun yerine ve yönüne çevrilmiş. Açılırsa yeni modelle üst üste biner; şu an görünen yeni model.

| Kopya | Oda prefab'ı | Yeni istasyon |
|---|---|---|
| `Jam_Station_Periscope` | `PF_SubV2_Room01_Kaptan` | `ST_Periscope` |
| `Jam_Station_Soviet_Listening` | `PF_SubV2_Room02_Radar` | `ST06_Radar` |
| `Jam_Morse_Chalk_Chart` | `PF_SubV2_Room02_Radar` | `PR02_MorseBoard` (kopyanın sınırı 7,2 m çıktı: içinde uzak bir parça var, bakılmalı) |
| `Jam_Oxygen_Station` | `PF_SubV2_Room03_Yatakhane` | `ST08_Oxygen` |
| `Jam_Station_Fuse_Box` | `PF_SubV2_Room04_Elektrik` | `ST11_FuseBox` |
| `Jam_Helm_Wire_Cabinet` | `PF_SubV2_Room04_Elektrik` | `ST12_HelmWires` |
| `Jam_Helm_Torpedo_Joystick` | `PF_SubV2_Room05_Torpido` | `ST14_Joystick` |
| `Jam_Torpedo_Fire_Button` | `PF_SubV2_Room05_Torpido` | `ST13_Aim` |

Yeniden üretmek: `02_Blender_Kaynak/scripts/unity/SubV2_JamStations.cs` (jam prefab'ı ve `SampleScene` yalnız okunur,
kaydedilmez). `SubV2_Prefabs.cs` bu kopyalara dokunmaz.

Programcı için seçim: ya jam kopyası açılıp yeni model parçası kapatılır (jam kodu isimleri hemen bulur), ya da yeni
model kalır ve eksik pivotlar 2. geçişte jam adlarıyla modele eklenir (aşağıdaki tablo).

## Kodun neden kopyalanmadığı

- Jam istasyonları ayrı prefab değil. Her biri `SampleScene`'de bir ağ nesnesi (Mirror `NetworkBehaviour` +
  `NetworkIdentity`); görselleri jam denizaltısının FBX'inin (`UnderPressure_Submarine`) içindeki parçalar.
- Kod bu parçaları **isimle** bulur (aşağıdaki tablo) ve `GameFlow`, `MandatoryEventDirector`, `PowerFuseStation`
  gibi sahne nesnelerine bağlıdır. Test sahnesine kopyalansa ağ yöneticisi ve oyun akışı olmadan çalışmaz, referanslar kırılır.
- Jam sahnesi ve jam kodu bu dalda değiştirilmedi (`git status` temiz).

## Eşleme

Yeni odalarda her istasyonun bir kökü var (`ST..` boş nesne, ön yüzü oyuncuya bakar). Kurulum araçları
(`Assets/Scripts/Editor/*Setup.cs`) şu an jam kökünü arıyor; yeni köke yönlendirilmeleri ve aşağıdaki pivot
isimlerinin yeni modelde bulunması gerekiyor.

| Jam istasyonu (kod) | Jam kökü / aranan parçalar | Yeni oda · yeni kök | Yeni modelde olan | Eksik (2. geçişte modele eklenecek) |
|---|---|---|---|---|
| Dümen (`SubmarineDrive`, `HelmWheel`) | `Helm_Bakelite_Wheel_Rim`, hız/burun kolları | 1 Kaptan · `ST01_Helm` | yoke, `SpeedLever`, `BowLever`, pusula, kadranlar | jam çark yerine yoke kararı kullanıcıda; pivotlar (`*_Pivot`) |
| Periskop (`PeriscopeStation`) | `Station_Periscope` | 1 Kaptan · `ST_Periscope` | tüp, kafa, göz merceği, iki tutamak | dönme pivotu |
| Radyo + sonar (`RadioSonarStation`, `RadioStationParts`) | `Station_Soviet_Listening`; `Radio_Knob_Left/Right_Pivot`, `Radio_Dir_North/East/South/West_Pivot`, `Keyboard_Key_*`, `Keyboard_Key_Enter/Backspace_Pivot`, `Screen_Radio_Display`, `Screen_Sonar_Code`, `Screen_Sonar_Input`, `Radio_Lock_Lamp_Lens` | 2 Radar · `ST06_Radar` (frekans + Mors) ve `ST07_Sonar` | iki frekans düğmesi, 4 yön tuşu, klavye (atlas), ekran, lambalar | ayrı tuş nesneleri ve pivotları, üç ayrı ekran yüzeyi, kilit lambası |
| Mors tebeşir tahtası | `Morse_Chalk_Chart`, `Chalk_Group_*` | 2 Radar · `PR02_MorseBoard` | çerçeve, kara tahta, tebeşirlik | tebeşir yazısı (doku) |
| Oksijen (`OxygenStation`) | `Oxygen_Station`, `Oxygen_Release_A/B_Pivot` | 3 Yatakhane · `ST08_Oxygen` | 2 tüp, 2 pompa kolu (`PumpArm±1`, `PumpGrip±1`), kadran, lambalar | pompa pivotları `Oxygen_Release_A/B_Pivot` adıyla |
| Sigorta kutusu (`PowerFuseStation`) | `Station_Fuse_Box`, `Fuse_Door_Pivot`, 5 lamba | 4 Elektrik · `ST11_FuseBox` | kutu, açık kapak (`Lid`), şalter atlası, lamba şeridi | kapak pivotu, 5 ayrı sigorta nesnesi |
| Dümen kabloları (`WireCabinetStation`) | `Helm_Wire_Cabinet`, 4 LED, soketler, kablolar | 4 Elektrik · `ST12_HelmWires` | kutu, 4 soket, 4 renkli kablo, lambalar | soket/kablo uçları için pivot ve isimler |
| Karşı torpido (`TorpedoStation`, `TorpedoJoystick`) | `Helm_Torpedo_Joystick`, `Torpedo_Joystick_Base/Grip`, `Torpedo_Fire_Button` (`Fire_Button_Cap/Fire_Button_Cap_Body`) | 5 Torpido · `ST14_Joystick` (joystick) ve `ST13_Aim` (ateş düğmesi) | joystick tabanı, çubuk, kırmızı topuz; ateş düğmesi + bilezik | jam isimleriyle pivotlar |
| Ekip düğmeleri, ses ayar çarkları, çıkış çarkı | `Crew_Button*`, `Volume_Wheel_*`, `Exit_Handwheel`, `Aft_Hatch_Handwheel_Pivot` | henüz yeri yok | — | kullanıcı kararı: yeni gemide nerede duracakları |

Yeni sistemler (jam'de yok, mekaniği ⬜): 2 harita masası, 3 arıza panosu, 4 otopilot, 5 konuşma boruları, 7 mayın
işaretleme, 9 fanlar, 13 yeni torpido yükleme, 15 yakıt hattı, 16 akü, 17 dizel. Modelleri yerinde (1. geçiş).

## Sıradaki adım önerisi

1. Programcı (oda sahibi) yeni odanın prefab'ını açar, jam `*Setup.cs` aracını yeni köke yönlendirir.
2. Eksik sütunundaki pivotlar ve isimler o oda için `PROGRESS_TREE.md` › *3D İSTEKLERİ*'ne yazılır; tasarımcı modelde
   pivotu jam adıyla verir, böylece kod değişmeden bağlanır.

## Güncelleme 2026-12-08 (yeniden yapım, K10)

Yukarıdaki "kapalı kopya" durumu geçersiz. Jam kopyaları artık **açık ve istasyonun kendisi**; benim kutu modellerim
(`ST_Periscope`, `ST06_Radar`, `PR02_MorseBoard`, `ST08_Oxygen`, `ST11_FuseBox`, `ST12_HelmWires`, `ST13_Aim`,
`ST14_Joystick`, `ST01_Helm`) silindi. Kopyalar SampleScene'deki demo denizaltısından alınır (demodaki açık/kapalı
parçalarla), script ve collider'sız. Ateş düğmesi ayrı değil: joystick kopyasının içindeki düğme kullanılır (GDD:
düğme joystiğin sağında); iskeledeki jam konsol kesitinde durur. Jam dümeni (direksiyon, SKOR/DIFF kolları, sonar
minimap ekranı) Kaptan'da kubbenin içindedir. Mors tebeşir kopyası kapalı (yazılar dağınık; kara tahtaya yazılacak).
Yeniden üretmek: `scripts/unity/SubV2_JamPlace.cs`.

## Yeni istasyonlar, jam tarzında (2026-12-08, Aşama A)

Jam'de olmayan istasyonlar artık jam görünüşünde (yeşil-zeytin gövde, demir süpürgelik, çelik altıgen cıvatalar, fildişi
kadranlar, kâğıt etiket ve yarısı kalkmış Rusça bant). Mekaniği MAIN_GDD'de yazılı; kod yok. Kökler oda FBX'inin içinde,
ön yüz oyuncuya bakar. Hareketli her parça ayrı nesnedir, dönme/kayma noktası nesnenin merkezidir (`*_Pivot`).

| Oda · kök | Ne | Hareketli / kodun arayacağı parçalar |
|---|---|---|
| Kaptan · `ST04_Autopilot` | otopilot (dümenciye bakar) | `ST04_Autopilot_Engage_Lever_Pivot` (kol), `ST04_Autopilot_Heat_Needle_Pivot` (ısı ibresi), `ST04_Autopilot_Lamp_Engaged_Lens`, `ST04_Autopilot_Lamp_Overheat_Lens` |
| Kaptan · `ST18_NoiseMeter` | ses ölçer kadranı (dümen masasının üstünde) | `ST18_NoiseMeter_Dial_Needle_Pivot` (0 = sol uç, 260° tam) |
| Kaptan · `ST03_FaultBoard` | arıza panosu (6 oda lambası) | `ST03_FaultBoard_Lamp0…5_Lens`, `ST03_FaultBoard_Ack0…5_Button` (basılınca +Y) |
| Kaptan · `ST02_MapTable` | 3D harita masası | `ST02_MapTable_Relief` (deniz tabanı yüzeyi; mayın ve turuncu alan bunun üstüne çizilir) |
| Radar · `ST07_Sonar` | mayın sonarı | `ST07_Sonar_Screen`, `ST07_Sonar_Trackball_Pivot`, `ST07_Sonar_Mark_Button`, `ST07_Sonar_Range_Knob_Pivot`, `ST07_Sonar_Gain_Knob_Pivot`, lambalar `ST07_Sonar_Lamp_PWR/PING/CONTACT_Lens` |
| Yatakhane · `ST09_Fan` | iki tavan fanı | `ST09_Fan0_Rotor_Pivot`, `ST09_Fan1_Rotor_Pivot` (Z ekseninde döner) |
| Yatakhane · `ST09_FanSwitch` | fan şalteri | `ST09_FanSwitch_Toggle_Lever_Pivot`, `ST09_FanSwitch_Lamp_Lens` |
| Torpido · `ST13_TorpedoRack` | iki torpido rafta | `ST13_Torpedo_A`, `ST13_Torpedo_B` (taşınır) |
| Torpido · `ST13_Crane` | tavan vinci (enine kiriş) | `ST13_Crane_Trolley` (X'te kayar), `ST13_Crane_Hook` (Z'de iner) |
| Torpido · `ST13_Tray` | kızak ve sürgü | `ST13_Tray_Pusher` (−Y'ye, tüpe doğru itilir) |
| Torpido · `ST13_TubeNest` | kıç torpido tüpü | `ST13_Tube_Door_Pivot` (açık duruyor, Z ekseninde kapanır) |
| Torpido · `ST13_Aim` | nişangâh A–D × 1–4 ve ateş | `ST13_Aim_Cell_A1…D4` (16 lamba), `ST13_Aim_Letter_Knob_Pivot`, `ST13_Aim_Number_Knob_Pivot`, `ST13_Aim_FireGuard_Pivot`, `ST13_Aim_Fire_Lever_Pivot` |
| Motor · `ST15_FuelLine` | yakıt hattı paneli | `ST15_FuelLine_Screen` (boru mini oyunu ekranı), `ST15_FuelLine_Valve_Pivot`, `ST15_FuelLine_Pressure_Needle_Pivot` |
| Motor · `ST16_Battery` | akü paneli | `ST16_Battery_Btn_Blue/Yellow/Red/Orange_Button`, `ST16_Battery_Seq_*_Lens`, `ST16_Battery_Volts_Needle_Pivot` |
| Her oda · `FireStation` (PF_SubV2_FireStation) | yangın istasyonu | `FireStation_Extinguisher` (taşınır), `FireStation_Wrench` (taşınır), `FireStation_Refill_Lamp_Lens`; `COL_Extinguisher`, `COL_Wrench` |
| Motor · `ST17_Diesel` | dizel bloğu (3 kişilik ısınma) | ısı ibreleri `ST17_Diesel_Heat_Aft/Fore/Port_Needle_Pivot` (üçü aynı değeri gösterir), ritim lambası `ST17_Diesel_Rhythm_Lamp_Lens`, kızaran parçalar `ST17_Diesel_Head0…5`, `ST17_Diesel_Manifold`, `ST17_Diesel_Exhaust`, buhar noktaları `ST17_Diesel_Steam0…5` (boş nesne) |
| Motor · `ST17_PumpL`, `ST17_PumpAft`, `ST17_PumpFwd` | üç el pompası (iskele, kıç, baş) | `*_Lever_Pivot` (X ekseni; dinlenmede −15°, basınca yaklaşık +10°), `*_Rod` (piston, kolla aşağı iner) |
| Motor · `ST19_DrainPump` | kıç duvarda tahliye pompası (E basılı) | `ST19_DrainPump_Wheel_Pivot` (yerel Y ekseninde döner, 10 sn'de yavaşlar), `ST19_DrainPump_Flow_Needle_Pivot`, `ST19_DrainPump_Run_Lens` |
