# SubmarineV2 — kullanıcı kararları, araştırma ve yarının planı

Yazıldı: 2026-12-07 19:30 (UTC+3) · mby (Claude Code) · dal `v0.33-mby_submarineRebuild`
**Güncelleme 2026-12-07 21:18:** baş camı A seçildi, jam istasyonları doğrudan taşınacak ve her şey jam görünümüne göre baştan yapılacak (K9–K11). Güncel plan: `YENIDEN_YAPIM_PLANI.md`; §4 ve §7 onunla değişti.
Bu dosya yalnız not ve plan. Bugün hiçbir model, sahne ya da kural değişmedi; iş 2026-12-08'de buradan devam eder.

## 1. Kullanıcı kararları (2026-12-07 akşamı)

| # | Karar | Kaynak |
|---|---|---|
| K1 | **Malzeme sınırı kalkıyor.** "En fazla ~24 malzeme" kuralı kaldırılacak; denizaltı modellerinde gerektiği kadar malzeme ve ince detay kullanılır. | 11 saat önceki rapora cevap |
| K2 | **Dümen gerçek denizaltıdaki gibi olsun**, tercihen direksiyon biçiminde (daha iyi his). Bkz. §3. | 11 saat önceki |
| K3 | **Ekip düğmeleri, ses çarkları vb. yatakhaneye**: yatakhane menü odası olur (jam'deki `Crew_Button*`, `Volume_Wheel_*`, çıkış çarkı). | 11 saat önceki |
| K4 | **Uydurma yazılar güzel ama daha fazla detay lazım.** Seyir defteri, emirler, afişler, notlar daha dolu ve ayrıntılı olacak. | 4 saat önceki |
| K5 | **Bunlar unutulmasın, ileride konacak**: yangın söndürücü, sızıntı kiti, gürültü göstergesine benzeyen kadranlar, yanan savaş fenerleri (mekanikleri kesinleşince). | 4 saat önceki |
| K6 | **Baş camı yeniden tasarlanacak**: tünelli küçük oval cam sinematikte de dümende de kötü. Sürücü denizin altını gerçekten görebilmeli. 1985 havası korunur ama oyun için esnek olunur. Referans: Subnautica denizaltıları (yalnız fikir için, kopya yok). Bkz. §2. | bu akşam |
| K7 | **Test sahnesine su konacak**: demo sahnesinde (SampleScene) ne varsa. Bkz. §5. | bu akşam |
| K8 | **En önemli konu — detay seviyesi**: yeni denizaltıdaki her şey kare, köşeli, keskin; jam'deki (demo) haline benzemiyor, "Claude yapımı" belli oluyor, gerçeklikten uzak. Örnek: jam oksijen istasyonu ile yenisi, jam radyo masası ile yeni sonar. Neden ve çözüm: §4. | bu akşam |

## 2. Baş camı araştırması

**Sorun:** cam oda duvarında, önünde 4–5 m oval tünel var. Dümenden bakınca uzakta küçük bir delik görünüyor; dışarıdan gövdede bir çukur gibi duruyor.

**Gerçek dünyadan (1985 havasına uyan) örnekler:**
- **Johnson Sea Link** (1971, 1975): pilot ve gözlemcinin oturduğu ön bölme, yaklaşık 1,5 m çaplı, 13 cm kalınlıkta şeffaf akrilik bir küre; geniş görüş sağlıyor. 1985'te çalışan gerçek bir araç, yani "bu dönemde böyle cam vardı" diyebiliriz. Yan bilgi: akrilik ısıyı tuttuğu için ön bölme ısınıyor (oyunda ısı ya da buğu için fikir olabilir; mekanik değil, yalnız not).
- **Deep Diver**: çok sayıda küçük akrilik lombar (21 tane). "Çok parçalı, cıvatalı cam" görünüşü için referans.
- Askerî denizaltıların (Los Angeles, Sturgeon) penceresi yok; burada oyun için gerçeklikten bilerek ayrılıyoruz (K6).

**Oyundan (Subnautica, Cyclops):** köprü başta, ana seyir penceresi büyük kubbe biçimli bir cam. Dümendeyken oyuncu bakışını sınırlı bir açıda döndürebiliyor; HUD bilgileri camın üstüne yansıyor. Oyuncu şikâyetleri: derinde cam karanlık ve "süt gibi" kalıyor, sabit bakış yan kameralardan daha az işe yarıyor. Bizim için ders: camın arkasında iç ışık yansıması kısılmalı, dışarıda bir şey görünmeli (ışık, kar, kaya, balık).

**Seçenekler (yarın kullanıcı seçecek):**
- **A — Çerçeveli kubbe burun (önerim):** burnun tamamı, çelik kaburgalı ve cıvatalı 6–8 parçalı bir cam kubbe olur (Johnson Sea Link küresi + 1985 tersane işçiliği). Kaptan odası öne uzar, dümen camın 1 m arkasına gelir; oyuncu önü ve iki yanı görür. Dışarıdan sinematikte sıcak ışıklı bir göz gibi durur.
- **B — Saran cam bandı:** burnun üst-ön kısmında 3–4 eğri panelli geniş bir cam şerit; kubbeden daha "askerî", görüş daha dar.
- **C — Tam akrilik yarım küre:** pürüzsüz tek parça. Görüşü en geniş seçenek ama en "bilimkurgu" görünen bu; 1985 havasından en çok o uzaklaşır.

A ya da B'de oda duvarı ve tünel kalkar, Kaptan odasının ön ucu, çarpıştırıcılar ve yürüme kontrolü yeniden yapılır. Su içi cam efekti (§5) bu cama uygulanır.

## 3. Dümen araştırması

- 1980'lerin ABD denizaltılarında dümenci (helmsman) ve derinlik dümencisi (planesman) kontrol odasının ön sol köşesinde yan yana oturur. Kumandalar uçak tipidir: **yoke**, yani direksiyon simidine benzeyen bir kontrol tekerleği. Döndürünce dümen, itip çekince burun aşağı ya da yukarı. İşi uçak uçurmaya benzetilir.
- Yeni Virginia sınıfında yoke kalkmış, joystick gelmiş. 1985 için yoke doğru.
- **Öneri (K2 ile uyumlu):** kolona takılı, yuvarlak ya da yarım yuvarlak bir kontrol tekerleği. Döndürülür (rota) ve ileri-geri itilir (derinlik). Hem gerçek hem direksiyon hissi verir. İki koltuk mu (dümen + derinlik), tek koltuk mu: oynanışa göre kullanıcı karar verir; jam'de tek çark vardı.

## 4. Detay seviyesi: neden kötü oldu, nasıl düzelecek

**Neden:**
1. **Jam modeli de Claude'un script'iyle yapılmıştı; fark yöntemde.** Jam kabini (`UnderPressure_Submarine`) tek bir odaydı ama yaklaşık 60 bin üçgen, 771 parça, 37 eğri (hortum, kablo), 61 gerçek 3D yazı, 42 malzeme içeriyordu. Jam oksijen istasyonu kullanıcıyla 4 tur geri bildirimle yapıldı; yalnız o istasyona yaklaşık 370 parça eklendi (pompa kolları, hortumlar, perçinler, alarm lambaları, basınç çubuğu).
2. **Yeni gemi hızlı ve kaba yapıldı.** 6 oda ve 19 sistem birkaç saatte üç yardımcıyla kuruldu: kutu, 6–12 dilimli silindir ve düz etiket. Pah (bevel) yok, eğri ya da hortum yok, vida/perçin/bağlantı gibi küçük donanım çok az. Oda başına 1,6–3,9 bin üçgen: jam kabininin 15–35'te biri. 40 bin bütçenin %10'u bile kullanılmadı.
3. **Kendi koyduğum sınırlar.** "PS1 bütçesi, en fazla ~24 malzeme, 256–512 px doku" kurallarını bu sabah ben önerdim (jam kabinini ölçüp daha sade olsun diye). Bu yüzden duvarlar, kasalar ve konsollar neredeyse hep aynı lekeli bej dokuyu giydi ve her şey aynı renkte göründü. Kural K1 ile kalkıyor.
4. **Yanlış şeyi ölçtüm.** Havada parça, yürüme yolu ve bütçe kontrollerini geçmeye odaklandım; her istasyonu jam'deki karşılığıyla yan yana koyup görünüşü karşılaştırmadım.

**Nasıl düzelecek (yarın kullanıcı onaylarsa):**
- **Jam'de karşılığı olan istasyonlar:** oksijen, sigorta kutusu, dümen kabloları, periskop, radyo + sonar, torpido joystick'i ve ateş düğmesi. Benim modellerim yerine **jam modelleri** kullanılır. Prefab'larda zaten `Jam_*` kopyası olarak duruyorlar; yeni odaya ölçek ve yön olarak oturtulur, benim kutu modelim kalkar. Bonus: jam kodu parça isimlerini hemen bulur.
- **Jam'de olmayan sistemler** (harita masası, arıza panosu, otopilot, konuşma boruları, mayın işaretleme, fanlar, torpido yükleme, yakıt hattı, akü, dizel): jam seviyesinde yeniden modellenir. Her biri önce referans fotoğrafla başlar, sonra:
  - pahlı kenarlar ve yuvarlak köşeler;
  - eğri hortum ve kablolar;
  - perçin, vida, kelepçe, valf;
  - gerçek 3D yazılar ve parça başına ayrı malzeme.
- **Oda kabuğu:** jam'deki gibi adaçayı yeşili boyalı duvar panelleri, panel çizgileri, süpürgelik ve tavan bordürü, boru kelepçeleri, perçin sıraları, sıcak pratik lambalar. Tek bej doku yerine yüzey başına doğru malzeme.
- **Yöntem kuralı:** her istasyon bitince, aynı ışık ve açıdan jam karşılığıyla yan yana ekran görüntüsü alınır; jam'den kaba görünüyorsa bitmiş sayılmaz.
- **Bütçe:** oda başına 40 bin üçgen sınırı kalsın mı, yoksa jam kabini gibi oda başına ~60 bin mi olsun: kullanıcı kararı.

## 5. Test sahnesine su (K7)

SampleScene'de olan ve taşınacaklar (ayrıntı: `CURRENT_STATE.md`, 2026-11-27/28 bölümleri):
- Su altı gökyüzü: `M_Env_UnderwaterSky` (`Sky_Env_Underwater.shader`).
- Su altı cam efekti: `M_Env_UnderwaterWindow` (`Glass_Env_UnderwaterWindow.shader`); yeni baş camına uygulanır.
- Deniz karı: `Marine_Snow_Fine`, `Marine_Snow_Motes` (jam prefab'ında `Outside_Water` altında).
- Çevre: `Env_UnderwaterWorld.prefab` (kayalar, deniz tabanı, balık sürüleri, denizanaları) ve `Env_Underwater_Volume`.
- Kurucular: *Tools › Under Pressure › Build Underwater Window / Build Underwater World*. Jam sahnesine dokunulmaz; yalnız `SubmarineV2_Test.unity`'ye konur.

## 6. Kullanıcının sorusuna cevap: "yeşil kutu işaretli" ne demekti

Bu sabahki raporda "🟩 işaretli satırlar senin bakmanı bekliyor" yazmıştım. 🟩, `PROGRESS_TREE.md`'deki "3D hazır, kullanıcı onayı bekliyor" durum işaretiydi. Açık yazmadığım için anlaşılmadı. O satırlar: gemi adı (U.S.S. SILENT), numara (SSN-417), fotoğraf altyazıları ve oda yerleşimleri.

## 7. Yarın sırayla yapılacaklar

1. `AGENTS.md`'deki malzeme sınırını kaldır (K1); `PROGRESS_TREE.md`'deki bütçe istisnası notunu güncelle.
2. Kullanıcıya sorulacaklar:
   - baş camı A, B ya da C;
   - dümende bir mi iki koltuk mu;
   - üçgen bütçesi;
   - jam istasyonları kullanılsın mı.
3. Su ortamını test sahnesine kur (K7).
4. Baş camını seçilen biçimde yap; Kaptan odasının önünü yeniden düzenle.
5. Detay geçişi (K8): önce bir oda (önerim Yatakhane: oksijen + menü düğmeleri, K3), jam ile yan yana karşılaştırma, kullanıcı onayı; sonra öteki odalar.
6. Dümeni yoke ya da direksiyon olarak yeniden modelle (K2).
7. Yazıları zenginleştir (K4); K5 listesini `PROGRESS_TREE.md`'ye "ileride" olarak yaz.

## Kaynaklar

- Johnson Sea Link: https://en.wikipedia.org/wiki/Johnson_Sea_Link · https://seawifs.gsfc.nasa.gov/OCEAN_PLANET/HTML/oceanography_sealink.html
- Deep Diver: https://wikipedia.com/wiki/Deep_Diver
- Cyclops (Subnautica): https://unknownworlds.com/news/cyclops-submarine-released · https://forums.unknownworlds.com/discussion/comment/2233073 · https://steamcommunity.com/app/264710/discussions/0/350542683203621818
- Kontrol odası ve yoke: https://www.pbs.org/wgbh/nova/subsecrets/spriconlortscc.html · https://www.twz.com/25349/check-out-this-vintage-mystery-navigation-screen-in-the-conn-of-a-sturgeon-class-nuke-sub
