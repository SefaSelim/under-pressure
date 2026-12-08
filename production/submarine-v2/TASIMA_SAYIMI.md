# Taşıma sayımı: demo gemisi → SubmarineV2

2026-12-08 — Claude Code (mby). Kaynak: `SampleScene` (demo sahnesi) ve jam kaynak dosyası
(`UnderPressure_Submarine.blend`, 84.3k üçgen, 1,663 nesne). Sayım Unity'de demo sahnesinin kök nesneleri ve gemi
prefabının parçaları üzerinden yapıldı. Ortam (su, deniz karı, dış projektörler) daha önce taşındı, listede yok.

Durum: ✅ yeni gemide · ⬜ taşınacak · 🎨 stil kaynağı (aynısı değil, odaların kabuğu bu parçalara bakılarak yapılır).
Kod (MonoBehaviour), çarpışma ve ses bileşenleri taşınmaz; kodu ekip bağlar. Adlar `Jam_<jam adı>` olarak kalır.

## Jam gemi modelindeki parçalar

| Jam parçası | Ne | Yeni yer | Durum |
|---|---|---|---|
| Station_Helm (+ Helm_Levers, Helm_Sonar_Screen) | Dümen | Kaptan (oval masaya taşınacak) | ✅ |
| Station_Periscope | Periskop | Kaptan | ✅ |
| Station_Soviet_Listening | Dinleme konsolu (radyo/sonar şifresi) | Radar | ✅ |
| Station_US_Stolen_Sonar | Amerikan sonarı (masa, fan, sıcaklık kadranı) | Radar, sancak duvarı (jam prefabından; demo sahnesinde yok) | ✅ |
| Oxygen_Station | Oksijen basınç istasyonu | Yatakhane | ✅ |
| Manual_and_Orders_Station | El kitabı masası, emir kartı, dolap | Yatakhane sancak | ✅ |
| Station_Fuse_Box | Sigorta kutusu | Elektrik | ✅ |
| Helm_Wire_Cabinet (+ Helm_Wire_Glass_Cover) | Dümen kablo dolabı | Elektrik (önce dümen masasında denenecek) | ✅ |
| Interior_Architecture | Kabin kabuğu: halka kaburgalar, kaplama, döşeme, tavan boru hatları, floresanlar, lambalar, kıç kapağı, geçit, el telefonu, muayene kapakları | Bütün odaların kabuğu | 🎨 |
| Exterior_Hull | Dış gövde: sac plakalar, kule, pervane, dalış dümenleri, projektörler, ızgaralar, yazılar | Dış gövde | 🎨 |

## Demo sahnesindeki parçalar

| Demo parçası | Ne | Yeni yer | Durum |
|---|---|---|---|
| Helm_Torpedo_Joystick (ateş düğmesiyle) | Karşı torpido joystick'i | Torpido | ✅ |
| Helm_Torpedo_Screen | Torpido ekranı ve kasası | Torpido (joystick konsolu) | ✅ |
| Radio_Dial_Right_Labels | Dinleme konsolunun sağ kadran yazıları | Radar | ✅ |
| Morse_Chalk_Chart | Tebeşir mors tablosu | Radar (kara tahta; duvardan taşan bir tebeşir parçası gizli) | ✅ |
| TwoWayRadio | Eğitim telsizi | Yatakhane sancak, kendi masasında | ✅ |
| Cabin_Settings | Ses çarkları (efekt, müzik, ses) ve ekip düğmesi | Yatakhane, kıç bölmenin ön yüzü (kapının sancağı) | ✅ |
| Decor_CrewManual | Açılan el kitabı | Yatakhane (el kitabı masasında) | ✅ |
| Decor_BunkBed | Ranza | Yatakhane iskele (tek ranza, 2 yatak) | ✅ |
| Decor_Lockers | Dolaplar | Yer yok: Yatakhane, Elektrik ve Torpido duvarları dolu; Motor'da geçit 1.00 m'ye düşüyor. Sona soruldu | ❓ |
| Decor_WallBerth, Decor_WallOxygen | Duvar levhaları | Yatakhane | ✅ |
| Decor_WallRadio | Duvar levhası | Radar | ✅ |
| Decor_FirstAid | İlk yardım kutusu | Yatakhane sancak | ✅ |
| Decor_LidarMap | Kâğıt harita | Kaptan | ✅ |
| Decor_ControlsPoster | Kontroller afişi | Kaptan | ✅ |
| TorpedoAlarmLamps (5) | Alarm lambaları | Her odada bir tane (6 kopya) | ✅ |
| FlickerLamp_01…03 | Titreyen lambalar | Elektrik, Torpido, Motor | ✅ |
| English_Labels (11) | İngilizce etiketler | Kendi istasyonlarının yanında (dümen, torpido, kablo dolabı) | ✅ |

Toplam: 31 grup; 28 ✅, 1 ❓ (dolaplar), 2 🎨. ⬜ sıfır (2026-12-08). Metinler (TextMeshPro) korunur; önceki kopyalarda kaybolan yazılar geri kondu.
