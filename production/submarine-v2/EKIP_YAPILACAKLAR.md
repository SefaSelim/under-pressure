# Ekip iş listesi: yeni denizaltı (SubmarineV2)

Son güncelleme: 2026-12-13 17:01 (UTC+3) — turan (Claude Code)

Bu liste yazılımcılar içindir. Modelleri mby ve Claude yapar; kodu ekip yazar.

**Önce oku:** her işe başlamadan `MAIN_GDD.md` › *Steam sürümü: geliştirme kapsamı* bölümüne ve `WORKLOG.md`'nin son
kayıtlarına bak. Orada kuralı yazılmış bir mekanik (konuşma borusu, yangın tüpü, su alma, tahliye pompası, gürültü
göstergesi) **yeniden tasarlanmaz**; modeller o kurallara göre yapıldı. Kuralda ❓ AÇIK yazan yerleri kullanıcıya sor,
uydurma.

Gemi: `Assets/Scenes/SubmarineV2_Test.unity`, prefablar `Assets/Prefabs/SubmarineV2/`, modeller
`Assets/Models/SubmarineV2/`. Jam sahnesi (`SampleScene`) referanstır, dokunulmaz.

## İlk gönderimden sonra değişenler (2026-12-08 ikinci geçiş, `v0.34-mby_openToWork`)

Parça adları korundu; aşağıdakiler yeni ya da yer değiştirdi:
- **Dümen kablo dolabı** (`Jam_Helm_Wire_Cabinet`) kaptan masasından **Elektrik odasına** geri döndü (kullanıcı kararı). Dümen masası duvardan duvara; cam kubbeye girilmez.
- **Işık:** her odada `LightSwitch` (prefab `PF_SubV2_LightSwitch`, kol `LightSwitch_Lever_Pivot`, lamba `LightSwitch_Lamp`); tavanda bir ana lamba (`Light_Lamp*`), yerel küçük lambalar `Light_LampAux_*`; her odada dört alarm lambası `Jam_TorpedoAlarm_<rr>_AftPort/AftStbd/ForePort/ForeStbd` (kendi `Light`'larıyla); dizelde `Jam_DieselSiren_Stbd/Port`.
- **Konuşma borusu:** `TT_TalkTube_Tee` ana borudan iner, ağız 1,60 m, `Plate_Number` yok; odalardaki yerleri değişti.
- **Harita masası:** `ST02_MapTable_Mine_00..06` (mayınlar), `ST02_MapTable_SubMarker` (denizaltı işareti), `ST02_MapTable` altında.
- **Torpido:** `ST13_CraneControl_*_Lever_Pivot` (vinç kolları), `ST13_Tray_RamValve_Wheel_Pivot` (kızak itme valfi), `EXT13_Tube_Muzzle` (dışarıdaki kovan ağzı), `ST20_CounterScope_Screen` (karşı torpido gözetleme ekranı).
- **Yatakhane:** `Jam_Decor_BunkBed_2` (ikinci ranza, 4 yatak), `ST_Y_RadioShelf` (telsiz rafı), `Jam_Operating_Manual` (el kitabı ranzada; el kitabı masası kalktı).
- **Radar:** `PR02_RackPort` rafı jam dinleme masasının içine giriyordu; raf yana alındı (Blender 1.62, 13.10, −90°). Mors tablosu tebeşirle karatahtada (`JM_Rad_Chalkboard`).

Durum: ⬜ başlanmadı · 🟫 yazılıyor · ✅ bitti. Bir işi alan adını yazar (bir iş, bir kişi).

## Hemen başlanabilir (istasyon beklemez)

| # | İş | Ne lazım | Durum | Kim |
|---|----|----------|-------|-----|
| 1 | **4 oyunculu ağ ve lobi.** Oyun şu an en fazla 2 kişi bağlıyor (`UPNetworkManager`). 4 kişi, Yatakhane'de 4 doğma noktası. | Doğma noktalarını ve oda sınırlarını ekip koyar | ✅ | turan |
| 2 | **Yakın sesli sohbet.** Uzaklıkla azalır, çelik bölmede yankılanır. Projede henüz hiç sesli sohbet yok. | — | ✅ | Turan |
| 3 | **Konuşma boruları.** Kurallar GDD'de (*Konuşma borusu istasyonu*): bakınca oda listesi, tekerlekle seçim, E basılı tut konuş, lamba, karşı boruda çağrı. | Boru modeli (final, her odada bir tane) | ⬜ | |
| 4 | **Gürültü göstergesi.** Ekranda arayüz + kaptan odasındaki ses ölçer kadranının ibresi. Ses kaynakları ve sayılar GDD'de (*Sessizlik kuralı*). | Kadran modeli (ibre ayrı parça) | ⬜ | |
| 5 | **Su alma.** Gövdede çatlak + fışkıran su; İngiliz anahtarıyla basılı tutarak tamir; su crewout'taki gibi dolar; kıçta tahliye pompası (E basılı, 10 sn yavaşlayarak çalışır). | Pompa, anahtar, oda sınırları | ⬜ | |
| 6 | **Yangın tüpü.** Taşınır, sıktıkça boşalır, istasyonuna takılınca yavaş dolar. Yangının kendisi istasyonlar bitince (aşağıda). | Yangın istasyonu modeli | 🟫 | turan |
| 7 | **Ana menü:** operasyon seçimi, operasyon anlatımları; oyunun ranzada uyanarak başlaması. | Ranzalar (Yatakhane) | 🟫 (ranzada uyanma eksik) | turan |
| 8 | **Jam bulmacalarının kodunu yeni gemiye bağlamak:** dümen sürüşü ve sonar haritası, mors/radyo, sigorta kutusu, dümen kabloları, oksijen, periskop, karşı torpido joystick'i ve ateş düğmesi, eğitim, el kitabı, ekip düğmeleri, ses çarkları. Modeller jam'deki adlarla yeni gemide durur (`Jam_*`), kodları sökülmüştür. | — | ⬜ | |
| 12 | **Gemideki ekranlarda kodla yazılan Türkçe yazılar** (kullanıcı kararı 2026-12-08: gemi içinde Türkçe yazı yok). Sabit etiketler İngilizceye çevrildi (2026-12-08 20:40); şunları kod yazıyor, kodda İngilizce olmalı: kol ekranları `HelmLeverReadout.cs:51` DAL/ÇIK/DÜZ → DIVE/RISE/LEVEL ve `SubmarineDriveSettings.notchNames` DUR/YAVAŞ/YARIM/TAM → STOP/SLOW/HALF/FULL (kol üstündeki yazılarla aynı); sonar ekranı yönleri `RadioDirection.cs` KUZEY/DOĞU/GÜNEY/BATI ve harfleri K/D/G/B → NORTH/EAST/SOUTH/WEST, N/E/S/W — o zaman telsiz yön tuşlarının (`Radio_Dir_*_Label`, model) ve kaptan sonar pusulasının (`Compass_Letter_*`, TMP) harfleri de N/E/S/W olur (mby/Claude değiştirir, kodla aynı anda); telsiz durum satırı `RadioSonarPresenter.cs:514/572/578` (YÖN … SİNYAL / BAĞLI / SİNYAL YOK); mors kelimeleri `RadioSonarConfig.cs:15` (DAL, YOL, BOT, SIS, KUM, BUZ — İngilizce kelimeleri kullanıcı seçer). Nişangâh/HUD yazıları (HIZ KOLU, SİL/GİR, ipuçları) arayüzdür, ayrı yerelleştirme işi. | Kullanıcının mors kelimeleri | ⬜ | |

## Sonra

| # | İş | Neden bekliyor |
|---|----|----------------|
| 9 | **Yangının çıkması ve yayılması** (istasyonlarda çıkar, yanan istasyon sönene kadar çalışmaz). | İstasyonların hepsi bitmeli |
| 10 | **Yeni istasyonların mekanikleri** (3D harita, arıza panosu, otopilot, mayın sonarı, fanlar, torpido vinci/kızak/tüp, yakıt hattı, akü, dizel pompaları). | Oda oda model incelemesi (B aşaması) |
| 11 | **Arıza zamanlaması: hesap ve tablo**, hep birlikte. | En son, bütün istasyonlar bitince |
