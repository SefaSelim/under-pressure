# Taşıma sayımı: demo gemisi → SubmarineV2

2026-12-08 — Claude Code (mby). Kaynak: `SampleScene` (demo sahnesi) ve jam kaynak dosyası
(`UnderPressure_Submarine.blend`, 84.3k üçgen, 1,663 nesne). Sayım Unity'de demo sahnesinin kök nesneleri ve gemi
prefabının parçaları üzerinden yapıldı. Ortam (su, deniz karı, dış projektörler) daha önce taşındı, listede yok.

Durum: ✅ yeni gemide · ⬜ taşınacak · 🎨 stil kaynağı (aynısı değil, odaların kabuğu bu parçalara bakılarak yapılır).
Kod (MonoBehaviour), çarpışma ve ses bileşenleri taşınmaz; kodu ekip bağlar. Adlar `Jam_<jam adı>` olarak kalır.

## Jam gemi modelindeki parçalar

| Jam parçası | Ne | Yeni yer | Durum |
|---|---|---|---|
| Station_Helm (+ Helm_Levers, Helm_Sonar_Screen) | Dümen | Kaptan, oval dümen masası | ✅ |
| Station_Periscope | Periskop | Kaptan | ✅ |
| Station_Soviet_Listening | Dinleme konsolu (radyo/sonar şifresi) | Radar | ✅ |
| Station_US_Stolen_Sonar | Amerikan sonarı (masa, fan, sıcaklık kadranı) | Radar, sancak duvarı (jam prefabından; demo sahnesinde yok) | ✅ |
| Oxygen_Station | Oksijen basınç istasyonu | Yatakhane | ✅ |
| Manual_and_Orders_Station | El kitabı masası, emir kartı, dolap | Masa kaldırıldı (2026-12-08 ikinci geçiş): el kitabı `Jam_Operating_Manual` ranzanın üstünde | ✅ |
| Station_Fuse_Box | Sigorta kutusu | Elektrik | ✅ |
| Helm_Wire_Cabinet (+ Helm_Wire_Glass_Cover) | Dümen kablo dolabı | Elektrik (2026-12-08 ikinci geçiş, kullanıcı kararı: kaptan masasından geri döndü; camlı kapağı, yer kapağı ve kural kâğıdıyla) | ✅ |
| Interior_Architecture | Kabin kabuğu: halka kaburgalar, kaplama, döşeme, tavan boru hatları, floresanlar, lambalar, kıç kapağı, geçit, el telefonu, muayene kapakları | Bütün odaların kabuğu | 🎨 |
| Exterior_Hull | Dış gövde: sac plakalar, kule, pervane, dalış dümenleri, projektörler, ızgaralar, yazılar | Dış gövde | 🎨 |

## Demo sahnesindeki parçalar

| Demo parçası | Ne | Yeni yer | Durum |
|---|---|---|---|
| Helm_Torpedo_Joystick (ateş düğmesiyle) | Karşı torpido joystick'i | Torpido | ✅ |
| Helm_Torpedo_Screen | Torpido ekranı ve kasası | Torpido (joystick konsolu) | ✅ |
| Radio_Dial_Right_Labels | Dinleme konsolunun sağ kadran yazıları | Radar | ✅ |
| Morse_Chalk_Chart | Tebeşir mors tablosu | Radar (kara tahta; duvardan taşan bir tebeşir parçası gizli) | ✅ |
| TwoWayRadio | Eğitim telsizi | Yatakhane sancak, duvar rafında (`ST_Y_RadioShelf`) | ✅ |
| Cabin_Settings | Ses çarkları (efekt, müzik, ses) ve ekip düğmesi | Yatakhane, kıç bölmenin ön yüzü (kapının sancağı) | ✅ |
| Decor_CrewManual | Açılan el kitabı | Yatakhane (ranzanın üstünde) | ✅ |
| Decor_BunkBed | Ranza | Yatakhane iskele: iki ranza `Jam_Decor_BunkBed` + `Jam_Decor_BunkBed_2` (4 yatak, 4 oyuncu) | ✅ |
| Decor_Lockers | Dolaplar | Yatakhane (2026-12-08 ikinci geçiş; Elektrik duvarı yine kablo dolabının) | ✅ |
| Decor_WallBerth, Decor_WallOxygen | Duvar levhaları | Yatakhane | ✅ |
| Decor_WallRadio | Duvar levhası | Radar | ✅ |
| Decor_FirstAid | İlk yardım kutusu | Yatakhane sancak | ✅ |
| Decor_LidarMap | Kâğıt harita | Kaptan | ✅ |
| Decor_ControlsPoster | Kontroller afişi | Kaptan | ✅ |
| TorpedoAlarmLamps (5) | Alarm lambaları | Her odada bir tane (6 kopya) | ✅ |
| FlickerLamp_01…03 | Titreyen lambalar | Elektrik, Torpido, Motor | ✅ |
| English_Labels (11) | İngilizce etiketler | Kendi istasyonlarının yanında (dümen, torpido, kablo dolabı) | ✅ |

Toplam: 31 grup; 29 ✅, 2 🎨. ⬜ sıfır (2026-12-08). Metinler (TextMeshPro) korunur; önceki kopyalarda kaybolan yazılar geri kondu.
