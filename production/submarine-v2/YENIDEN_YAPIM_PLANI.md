# SubmarineV2 — jam görünümüne göre baştan yapım planı

Yazıldı: 2026-12-07 21:18 (UTC+3) · mby (Claude Code) · dal `v0.33-mby_submarineRebuild`
Önceki notlar: `KARARLAR_VE_PLAN_2026-12-08.md` (K1–K8). Bu dosya yalnız plan; bugün hiçbir model, sahne ya da prefab değişmedi.

## 1. Yeni kararlar (2026-12-07 akşamı)

| # | Karar |
|---|---|
| K9 | **Baş camı: seçenek A.** Burun, çelik kaburgalı ve cıvatalı, çok parçalı bir cam kubbe olur (`KARARLAR` §2). Tünelli oval pencere kalkar. |
| K10 | **Jam istasyonları doğrudan taşınır.** Jam'de karşılığı olan her istasyon, benim kutu modelim yerine jam modeliyle gelir. |
| K11 | **Her şey jam görünümüne göre baştan yapılır.** Denizaltı gövdesinden oda kabuklarına, istasyonlara, modüllere ve en küçük detaya kadar. Ölçü, doku ve modelleme dili jam kabininden (demo) alınır. Şimdiki SubV2 modelleri yalnız ölçü iskeleti olarak kalır: oda boyları, kapak yerleri, yürüme yolları ve istasyon ön alanları. |

## 2. Temel ilke: jam kabini yeni geminin kaynağı

Jam kabini Claude'un scriptleriyle yapılmıştı. Yeni gemi de aynı kaynaktan, aynı yöntemle yapılacak:

- **Kaynak dosya:** `Assets/Models/Gemi/Source~/UnderPressure_Submarine.blend`. Önce bu dosya incelenir; içindeki istasyonlar, gövde parçaları, hortumlar, yazılar ve malzemeler yeni geminin parça kütüphanesi olur.
- **Malzeme ve doku kütüphanesi:** jam'in 50 `UP_*` malzemesi (`Assets/Models/Gemi/Materials/`) ve 28 dokusu (`Assets/Models/Gemi/Textures/`) yeni geminin ortak kütüphanesi olur. Bunlar arasında `UP_sage`, `UP_hull`, `UP_iron`, `UP_steel`, `UP_brass`, `UP_bakelite`, `UP_rubber`, `UP_rust`, `UP_rustpaint`, `UP_cream`, `UP_olive`, `UP_redHull`, `UP_grime`, `UP_canvas`, `UP_paper`, `UP_oldpaper`, lambalar, LED'ler, camlar ve ekranlar var.
  - Yeni FBX'ler Unity'de aynı `.mat` dosyalarını kullanır; kopya malzeme açılmaz.
  - Jam'de olmayan yüzeyler (zemin ızgarası, yalıtım şiltesi, kauçuk paspas, akrilik kubbe vb.) aynı doku tarzında ve `UP_` adıyla eklenir.
- **Emekliye ayrılanlar:** SubV2'nin bej `MAT_*` kütüphanesi ve `T_Labels_Atlas` düz etiketleri. Yazılar jam'deki gibi gerçek 3D yazı ve kâğıt malzemesiyle yapılır.
- **Sınır yok:** malzeme sınırı kalktı (K1).
- **Üçgen:** jam kabini tek odada yaklaşık 60 bin üçgendi. Öneri oda başına 60 bin; son karar senin (§9).

## 3. Kalite kapısı (her parça için, "bitti" demeden önce)

1. **Referans:** jam'deki karşılığı ya da gerçek bir fotoğraf.
2. **Görünmesi gerekenler:**
   - Çıplak kutu yok: her kenar pahlı ya da yuvarlatılmış.
   - Silindirler en az 24 dilim.
   - Hortum ve kablolar eğri.
   - Cıvata, perçin, kelepçe ve valf gibi donanım var.
   - Gerçek yazılar var.
   - Parça başına doğru malzeme; en az 3 farklı yüzey, kir ve aşınma ile.
3. **Altın kare:** jam kabininde her istasyon sabit bir kameradan çekilir (aynı ışık, aynı lens). Yeni parça aynı açıdan çekilir ve ikisi yan yana konur. Jam'den kaba görünüyorsa bitmemiştir.
4. **Ölçüm kuralları sürer:**
   - Havada parça olmaz.
   - Yürüme yolu en az 1,4 m.
   - İstasyon önünde en az 1,2 m boşluk.
   - Collider'lar basit kutu.

## 4. Aşamalar (sırayla)

### Aşama 0: Envanter ve altın kareler
- Jam `.blend` Blender'da açılır ve okunur:
  - koleksiyonlar ve istasyon başına parça, üçgen, malzeme ve ölçü;
  - modelleme yardımcıları (hortum eğrisi, perçin sırası, yazı);
  - ışık düzeni.
- Jam istasyonlarının ve kabin duvarının altın kareleri çekilir: `05_Ekran_Goruntuleri/altin_kareler/`.
- Envanter tablosu bu klasöre yazılır: `JAM_ENVANTER.md`.
- Yedek: `SubmarineV2_yedek_jam_oncesi.blend`.

### Aşama 1: Ortak parça kütüphanesi
Jam dilinde tekrar kullanılacak parçalar Blender'da bir kütüphane koleksiyonunda toplanır. Ya jam'den alınır ya da aynı yöntemle yapılır:
- **Duvar:** sage boyalı duvar paneli, panel çizgisi, süpürgelik ve tavan bordürü.
- **Gövde iskeleti:** yuvarlak kaburga çerçevesi (frame).
- **Boru ve kablo:** boru demeti ve kelepçe, kablo tavası ve askısı.
- **Kapak:** oval kapak çerçevesi ve kilit çarkı.
- **Zemin:** zemin plakası ve ızgara.
- **Küçük donanım:** perçin sırası, cıvata, valf çarkı, manometre, sıcak duvar lambası (kafesli), şalter kutusu, uyarı levhası, Rusça kâğıt ya da bant etiket (K4 metinleriyle).

### Aşama 2: Gövde ve oda kabukları (pruvadan kıça)
- Ölçüler aynı kalır: 6 oda, kapaklar, yollar (`IC_TASARIM_PLANI.md` ölçüleri). Yalnız görünüş baştan yapılır.
- **Her oda kabuğu:**
  - kaburgalar, sage paneller ve süpürgelik;
  - tavan boru ve kablo demetleri;
  - zemin plakaları;
  - jam'deki gibi sıcak pratik lambalar.
- **Dış gövde:**
  - 64 dilim;
  - koyu gri gövde ve `UP_redHull` su hattı altı;
  - kaynak dikiş çizgileri ve küçük çıkıntılar (bağlantı halkaları, bacalar);
  - kıç dümen ve pervane jam diliyle yeniden.

### Aşama 3: Baş camı A (K9)
- **Biçim:** burnun ön yarısı çelik kaburgalı bir kubbe olur.
  - 6–8 cam panel: orta büyük panel ve yanlarda eğri paneller.
  - Paneller arasında çelik kaburgalar, cıvatalı flanşlar.
  - Kubbenin dış kenarında gövdeye oturan kalın çelik bir halka.
- **Görüş:** dümenci camın yaklaşık 1 m arkasında oturur. Önü, iki yanı ve aşağıyı görür (dipteki kayalar ve balıklar).
  - Kubbenin üst ve alt sınırı, oturan oyuncunun göz hizasından (yaklaşık 1,2 m) ölçülür.
- **Cam:** demo sahnesindeki su altı penceresi shader'ı (`Glass_Env_UnderwaterWindow.shader`) kullanılır.
  - İçerideki yansıma kısılır; Subnautica Cyclops'taki "süt gibi cam" şikâyetinden ders.
  - Dış yüzde hafif çizik ve kir dokusu olur.
- **Kaptan odası önü:** kubbe çevresi yeniden düzenlenir. Dümen konsolu kubbenin içine bakar; yanlarda alet panelleri durur.
- **Kontrol:** iki kamera çekimi, dışarıdan sinematik ve dümenden; jam'deki su altı ortamı açık olur (Aşama 7'deki su önce kurulur).

### Aşama 4: Jam istasyonlarını taşıma (K10)
Jam modelleri prefab'larda zaten kapalı `Jam_*` kopyası olarak duruyor:

| Jam modeli | Yeni oda | Yerine geçtiği benim modelim |
|---|---|---|
| `Jam_Station_Periscope` | 01 Kaptan | periskop |
| `Jam_Station_Soviet_Listening` | 02 Radar | sonar / dinleme konsolu |
| `Jam_Morse_Chalk_Chart` | 02 Radar | mors tahtası |
| `Jam_Oxygen_Station` | 03 Yatakhane | oksijen istasyonu |
| `Jam_Station_Fuse_Box` | 04 Elektrik | sigorta kutusu |
| `Jam_Helm_Wire_Cabinet` | 04 Elektrik | kablo dolabı |
| `Jam_Torpedo_Fire_Button` | 05 Torpido | ateş düğmesi |
| `Jam_Helm_Torpedo_Joystick` | 05 Torpido | torpido kolu |
| Ekip düğmeleri, ses çarkları, çıkış çarkı (jam kabininden) | 03 Yatakhane (menü odası, K3) | yok (yeni) |

Her istasyon için:
1. Jam kopyası açılır.
2. Benim kutu modelim Blender'da silinir ve oda FBX'i yeniden verilir.
3. Jam modeli duvara ya da zemine oturtulur: ölçü ve yön, ön alan 1,2 m.
4. Parça isimleri korunur, böylece jam kodu parçaları hemen bulur. Kod bağlama (script, etkileşim) bu işin konusu değil; takımın işi.
5. Yeni odanın duvar ve kablolarıyla birleştirilir: arkasından duvara giden hortum ve kablo, montaj braketi.
6. Altın kare: jam'deki hâliyle yan yana çekilir.

Not: jam modeli yeni odaya sığmazsa ölçeklenmez. Oda düzeni oynatılır ya da sorun sana sorulur.

### Aşama 5: Jam'de olmayan istasyonlar (oda oda, pruvadan kıça)
Her biri referans fotoğrafla başlar ve §3 kapısından geçer.
- **01 Kaptan:**
  - Dümen: direksiyon biçimli yoke, kolon üstünde (K2). Bir ya da iki koltuk senin kararın (§9).
  - Harita masası, otopilot, derinlik ve rota göstergeleri.
- **02 Radar:** radar ekranı konsolu, konuşma borusu ağızları.
- **03 Yatakhane:**
  - ranzalar, dolaplar, masa;
  - menü düğme panosu (jam düğmeleri buraya, K3).
- **04 Elektrik:** arıza panosu, bıçaklı şalterler, kablo makarası, ana dağıtım panosu.
- **05 Torpido:** torpido tüpleri, kapakları, yükleme rafı ve vinç, mayın işaretleme.
- **06 Motor-Akü:** dizel motor, akü sıraları, yakıt hattı, fanlar, kıç pompa.

### Aşama 6: Dekor ve yazılar
- İç tasarım 2. geçişindeki 61 öğe jam diliyle yeniden yapılır; yerleri `IC_TASARIM_PLANI.md`'den alınır.
- Yazılar daha dolu (K4): seyir defteri sayfaları, emir kâğıtları, afişler, Rusça notlar. Hepsi gerçek 3D yazı ya da kâğıt dokusu olur.
- K5 listesi "ileride" olarak `PROGRESS_TREE.md`'ye yazılır: yangın söndürücü, sızıntı kiti, gürültü kadranları, yanan savaş fenerleri.

### Aşama 7: Su ve ortam (K7) ile son bakış
- Test sahnesine SampleScene'deki su altı ortamı kurulur:
  - `M_Env_UnderwaterSky`;
  - `Env_UnderwaterWorld.prefab`;
  - `Env_Underwater_Volume`;
  - deniz karı;
  - cam shader'ı.
- Jam sahnesine dokunulmaz.
- Bu adım teknik olarak Aşama 3'ten önce yapılır, çünkü kubbe suyla denenir.
- Son bakış: her odadan 4 göz hizası görüntüsü, kubbeden sinematik çekim, kapsül yürüyüşü.

## 5. İş sırası ve süre (kullanıcı düzeltmesi 2026-12-07 21:40: jam demosu 35 saatte, tasarımlar en fazla ~8 saatte yapıldı)

Hedef: hepsi yaklaşık **8–10 saatlik tek bir çalışma** (1–2 oturum). Onaylar araya kısa bakış olarak girer, iş beklemez.

1. Aşama 0 ve su: envanter, altın kareler, su (~1 saat).
2. Aşama 4: jam istasyonlarını taşıma (~1 saat). İlk görünür sonuç; kısa bakış.
3. Aşama 1 ve 2: kütüphane, gövde ve 6 oda kabuğu (~2–3 saat). Jam parçaları ve malzemeleri yeniden kullanılır, sıfırdan çizilmez.
4. Aşama 3: baş kubbesi (~1 saat).
5. Aşama 5: jam'de olmayan istasyonlar (~2–3 saat).
6. Aşama 6: dekor ve yazılar (~1 saat).

Her oda bitince WORKLOG, `PROGRESS_TREE.md` durumu ve ekran görüntüleri; her onaydan sonra commit.

## 6. Dosyalar

- **Blender (git dışı):** `C:\Users\Mbyaman\Documents\Blender\project silent\02_Blender_Kaynak\`
  - Yeni script'ler: `scripts/jam_lib.py` (kütüphane), `scripts/bow_dome.py` (kubbe), mevcut `build_rooms.py` ve `dressing.py` yeniden yazılır.
  - `bow.py` emekli.
- **Unity:** `Assets/Models/SubmarineV2/` FBX'ler aynı adlarla yeniden verilir; malzemeler `Assets/Models/Gemi/Materials/` üzerinden paylaşılır.
- **Prefab'lar:** `PF_SubV2_*` yerinde yeniden kurulur.
- **Dokunulmayanlar:** jam modeli ve prefab'ı (`Assets/Models/Gemi/`) ile jam sahnesi. Yalnız okunur ve kopyalanır.

## 7. Riskler

- **Paylaşılan malzemeler:** jam `UP_*` malzemelerini paylaşmak, birinde yapılan değişikliğin jam sahnesini de değiştirmesi demek. Kural: paylaşılan `UP_*` malzemeler değiştirilmez. Farklı bir ton gerekirse `UP_` adıyla yeni malzeme açılır.
- **Jam ölçüleri:** jam istasyonları tek kabine göre ölçülmüştü; yeni odalarda duvar eğrisine uymayabilirler. Çözüm: istasyon arkasına montaj çerçevesi konur; istasyonun kendisi değiştirilmez.
- **Kod bağlama:** jam kodunun parça isimleri SubV2 prefab'larında çalışır mı denenmedi. Bu takımın işi; parça isimleri korunarak kolaylaştırılır.

## 8. Değişmeyenler

Oda boyları ve sırası, kapak ölçüleri, 4 oyuncu ölçüleri, 1985 ABD gemisi ve Sovyet mürettebat hikâyesi, PS1 havası (post efektler, ışık, palet).

## 9. Kullanıcı cevapları (2026-12-07 23:33)

1. **Üçgen:** oda başına 80–100 bin; detay iyice artar. PS1/retro görüntü grafiklerle (post efektler, ışık, palet) verilir.
2. **Dümen:** tek koltuk. 4 oyuncudan biri dümende, üçü öteki 5 odaya bakar. İleride bulmaca sayısı artabilir (açık fikir).
3. **Kubbe:** 8 panel. İş hemen başlar.

## 10. İlerleme (2026-12-07 23:54)

- ✅ Su: SampleScene'deki su altı dünyası, deniz karı, dış projektörler, gökyüzü ve kabin görünüm hacmi test sahnesinde.
- ✅ Jam istasyonları yerinde ve görünür: periskop (tavana tüp ve flanş), dinleme konsolu, oksijen, sigorta kutusu, kablo dolabı + cam kapağı, torpido kolu + ateş düğmesi (jam dümen konsolundan 0,9 m'lik konsolda), jam dümeni (direksiyon, kadranlar, SKOR/DIFF kolları, sonar ekranı) kubbede. Arkalarında jam tarzı duvar kaplaması (|x| 2,0). Kutu modellerim silindi.
- ✅ Baş kubbesi A: 8 panel, çelik kaburgalar, cıvata sıraları, taban çerçevesi, tavan başlığı, kubbe zemini; cam demo penceresinin malzemesi.
- ✅ Jam malzemeleri (`UP_*`) yeni FBX'lerde jam'in kendi `.mat` dosyalarına bağlanıyor (kopya yok, jam malzemeleri değişmedi).
- ⬜ Sırada: oda kabukları (Aşama 1–2: jam kaburga, panel, tavan boruları, zemin plakaları), jam'de olmayan istasyonlar, mors tebeşir yazıları kara tahtaya, ekip düğmeleri ve ses çarkları yatakhaneye, el kitabı istasyonu, Amerikan sonarı (jam `Station_US_Stolen_Sonar`).
- Bilinen: cam dışarıdan hiç görünmüyor (demo penceresi yansımasız); kaptan, radar ve torpido odalarında halka kaburgalar zemin hizasında kaplamanın önüne çıkıyor (kabuk aşamasında jam kaburgasıyla değişecek); mors tebeşir grupları kapalı (yazılar dağınıktı).
- Dikkat: `build_rooms.py` ya da `dressing.py` yeniden çalıştırılırsa silinen kutu istasyonlar geri gelir ve elle taşınan askı, ceket, havlu (`DEC_Y_HookRail*`, `DEC_Y_Jacket`, `DEC_Y_Towel`) eski yerine döner. Kabuk aşamasında bu script'ler yeniden yazılacak.
- Demodan daha taşınacak sahne parçaları: `English_Labels`, `Radio_Dial_Right_Labels`, `Helm_Torpedo_Screen`, `TorpedoAlarmLamps`, `TwoWayRadio`, `Decor_*` (ranza, dolaplar, ilk yardım, duvar radyosu, el kitabı, kontrol afişi, lidar harita), `Cabin_Settings` (ekip düğmesi, ses çarkları, çıkış çarkı → yatakhane).
- Seçtiklerim (kullanıcı bakacak): ateş düğmesi joystick ile aynı konsolda (iskele); kubbenin önü yürünmez (zemin dümen konsolunda biter); yatay kaburga z 1,9'da, ayakta göz hizasına yakın.
- Altın kareler (jam ile yan yana) henüz çekilmedi.
