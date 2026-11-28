# Under Pressure — Ana GDD

**Son güncelleme:** 2026-11-29 00:52 (UTC+3)

Projenin tek ve yaşayan oyun tasarım belgesi. Yeni GDD dosyası açılmaz; bu dosya düzenlenir.
Durum etiketleri: ✅ yapıldı · 🟡 kısmen · ⬜ yapılmadı · ❓ AÇIK (kullanıcı kararı bekliyor) · ⛔ iptal · 🧪 deneme

## Oyunun özeti

🟡 **Under Pressure** 1980’lerde geçen, iki kişilik bir denizaltı kaçışıdır. İki Sovyet denizaltıcısı ele geçirdikleri Amerikan sonarını Sovyet sularına götürür. Başarılı bir kaçış, seçilen yola göre 7–10 dakika sürer (kullanıcı kararı: hiçbir yol 10 dakikayı geçmez; ölçülen: yarım hızda 7,4–8,2 dakika).

## Oynanış döngüsü ve kontrol kılavuzu

⬜ Oyun *Keep Talking and Nobody Explodes* havasındadır: iki oyuncu denizaltıyı aynı anda yönetir, denizaltının içindeki kontrol kılavuzuna bakar ve modüller arasında koşturarak bulmacaları çözer.

⬜ Bulmacalar sistemlerin kilidini açar; çözülünce açılan sistem bundan sonra çalışmaya devam eder.

⬜ Bulmacalar genel olarak iki oyuncunun ortak çözmesini gerektirmez; bir oyuncu tek başına çözebilir. Tek istisna **oksijen basıncı**dır: iki oyuncunun ortak ve en önemli işidir (bkz. Oksijen basınç istasyonu). Oyun jamde sunulacağı için bulmacalar çok basittir. Bulmacalar yolculuk boyunca (7–10 dakika) yayılır.

❓ AÇIK — Kullanıcının örnek fikri: Sonar açılınca hangi torpidoların güvenli olmadığı izlenir.

🟡 Kontrol kılavuzu (mürettebat el kitabı) kılavuz masasının rafında kapalı duran kalın, zeytin yeşili bez ciltli bir kitaptır. Kapağında “CREW HANDBOOK / SUBMARINE OPERATIONS MANUAL” başlığı, soluk bir bayrağın önünde dalgaları yaran bir denizaltı resmi, demir köşelikler ve altta kırmızı “RESTRICTED · CREW USE ONLY” şeridi vardır; sırtında da başlık yazar. Kapak sırttan menteşelidir, açılınca içteki sayfalar görünür. Sayfaların içeriği (hangi sistemin nasıl çalıştığı) henüz yazılmadı; yazılımcılar dolduracak.

## Radyo ve sonar

✅ Kod bulma (radyo) ve sonar sistemi yan yanadır; bir oyuncu sistemi tek başına çalıştırır.

✅ Sonar şifre ekranı hedef frekansı ve yönü yazar (örnek: 98.176 KUZEY). Frekansın noktadan önceki kısmı 0–100, noktadan sonraki kısmı 0–200 arasındadır; dört yön vardır (KUZEY, DOĞU, GÜNEY, BATI). Her yeni hedef bir öncekinden belirgin farklıdır ve yönü değişir.

✅ Sol düğme frekansın tam sayı kısmını (0–100), sağ düğme noktadan sonraki kısmını (0–200) ayarlar. Radyo ekranının üst satırı ayarlanan frekansı ve basılı yönü sayıyla gösterir; değer tam tutmalıdır. Oyuncu düğmeye nişangâhla bakıp fare tekerleğiyle 1’er adım (Shift ile 10’ar) ya da sol tık basılı sürükleyerek çevirir; her adımda düğme tıkırdar. Yön tuşları basılınca tok ve belirgin bir klik sesi çıkarır.

✅ Frekans tutup doğru yön tuşuna (K, D, G, B) basılınca kilit lambası yanar ve radyo ekranında mors sinyali sağdan sola akar; aynı anda sesi de duyulur. Kısa ve uzun çizgiler okuma çizgisinden geçerken ton çalar. Harflerin arasında belirgin boşluk, kelime sonunda daha uzun bir boşluk ve ayraç vardır; kelime durmadan tekrarlanır. Bir birim 0,12 saniyedir: nokta 1, çizgi 3, harf içi boşluk 1, harf arası 12, kelime sonu 24 birim (harf arası kolay takip edilsin diye ilk denemedeki 4 birimin üç katı). Frekans doğru ama yön yanlışsa lamba yavaş yanıp söner ve ekranda “TAŞIYICI · YÖN SEÇ” yazar. Sinyal yokken ekranda ve hoparlörde parazit vardır.

🟡 İki oyuncu sinyali aynı anda görür ve duyar; düğmeleri, tuşları ve yazılan kodu ikisi de görür. (İki oyunculu deneme henüz yapılmadı.)

✅ Oyuncu mors sinyalini iskele duvarında, radyonun yanındaki tebeşirle çizilmiş mors tablosuyla çözer (iki panelde A–M ve N–Z) ve kelimeyi sonar klavyesine girer: yalnızca oyundaki klavyenin tuşlarına nişangâhla bakıp fareyle tıklayarak. GİR gönderir, SİL son harfi siler. Gerçek bilgisayar klavyesi şifre yazmaz; böylece W A S D her zaman yürütür ve yanlışlıkla şifreye harf girmez. Yanlış kodda giriş ekranı kırmızı yanıp söner, “HATALI” yazar ve giriş silinir; doğru kodda “ERİŞİM ONAYLANDI” yazar, zil çalar ve sonar açılır. Kod en fazla 8 harftir.

✅ İlk kelime SOLARK’tır. Sonar açıkken bir sayaç işler; 4 dakika dolunca ABD sistemi değişir: sonar yeniden kilitlenir, yeni frekans, yön ve kelime gelir, basılı yön bırakılır. Yeni kelime DALGA, KUTUP, RADAR, TAYFA, ROTOR arasından rastgele seçilir ve bir öncekiyle aynı olmaz. Sonar kapalıyken süre işlemez. Elektrik kesikken radyo ve sonar kapalıdır ve süre işlemez (bkz. Sigorta kutusu). Şifre değişimi bir zorunlu eventtir: başka bir zorunlu event 1 dakikadan kısa süre önce başladıysa değişim o 1 dakika dolana kadar bekler (bkz. Zorunlu eventler). Sonar açıkken şifre ekranında geri sayım yoktur: ortada düz duran, ekran noktalarından oluşan pikselli bir açık kilit simgesi, altında “SILENT SONAR SYSTEM”, üstünde “U.S. NAVY” yazar. Değişim anında ekran parazitle bozulur ve “SİSTEM DEĞİŞTİ” yazar.

⬜ Sonar açılınca arkadan gelen Amerikan torpidolarının canlı konumu görünür. Şimdilik yalnızca temas ekranı açılır; torpido sistemi henüz yoktur.

🟡 İstasyonun modeli hazırdır: radyoda geniş ekran, iki büyük döner düğme (soldaki 0–100, sayılar 20’şer; sağdaki 0–200, sayılar 40’ar; çizgiler her iki kadranda aynı yerde), dört yön düğmesi (K, D, G, B), kilit lambası ve sinyal ibresi; sonar konsolunda temas ekranının yanında şifre ve giriş ekranları, altında A–Z, SİL ve GİR tuşlu klavye. Sinyal ibresi ve ses düğmesi henüz çalışmaz.

🟡 Ekranlar eski bir monokrom bilgisayar ekranı gibidir: koyu yeşil zemin, hafif parlayan açık yeşil yazı, eski terminal yazı tipi (VT323), kesikli çizgi ayraçlar ve giriş satırında “A>” istemi. Kadran rakamları Sovyet daktilo/teknik çizim havasındadır (PT Mono). Duvardaki mors tablosu tebeşirle elle yazılmış gibidir (Caveat Brush); yalnızca harfler ve işaretleri vardır, başlık ya da açıklama yoktur. Kilit lambası yeşil yanmaya devam eder.

❓ AÇIK — Bu modülün aşağıdaki kıç cihaz soğutma bulmacasıyla ilişkisi. Ayrıca: kelimeyi bilen bir oyuncu frekansı ayarlamadan da girebilir; buna izin verilip verilmeyeceği.

❓ AÇIK — Sahnedeki dümen konsolundan kapaklı torpido düğmesi, I ve II onarım düğmeleri, derinlik kolu ve arıza seçicisi kaldırıldı; dümen ve torpido ile ilgili aşağıdaki kuralların geçerli kalıp kalmadığı belli değildir. Karşıdan gelen tehditlere karşı artık torpido joystiği vardır (bkz. Karşı torpido); eski kapaklı düğmeyle torpido patlatmanın tamamen kalktığına henüz karar verilmedi.

## Karşı torpido (torpido joystiği)

⬜ Kural (kullanıcı kararı): iki tür tehdit vardır. **Arkadan gelen torpidolardan** denizaltıyı çevirip döndürerek (manevrayla) kaçılır. **Karşıdan gelen tehditlere** karşı oyuncular kendi torpidolarını atar: torpido bir joystikle ateşlenir ve yönlendirilir. Bu sistem günün sonunda **radarla bağlantılı** çalışır; radar, gelen torpidoların görüldüğü sistemdir.

🟡 Model: dümen konsolunun eğik panelinde, en sağda, köşeleri kesik koyu bir metal modül plakasının ortasında kare flanşlı siyah bir joystik kutusu, körüklü lastik manşet ve kalın silindir bir tutamak vardır; tutamağın altında oyuncuya bakan küçük bir düğme, önünde **TORPEDA** etiketi bulunur. Henüz hiçbir şey çalışmaz; tutulamaz.

🟡 Torpido ekranı (kullanıcının çizimine göre; yalnız görsel tasarım): joystik modülünün üst kenarında, menteşeli ve siperlikli, hafif geriye yatık, 1980’lerin askerî monitörü gibi bir ekran durur: zeytin yeşili çelik kasa, alt kenarında yeşil–kehribar–kırmızı üç lamba, **EKRAN T-1** plakası ve iki bakalit düğme. Görüntü PS1 / 80’ler piksel tarzındadır (düşük çözünürlük, keskin pikseller, tarama çizgileri, sınırlı renk). Ayrı kutularda, üstten alta: **TORPEDA SYSTEM · SHCH-17** başlığı; durum şeridi; **LAUNCH TUBE** (fırlatma tüpünün kesiti ve içindeki torpido); **LOAD** 20 dilimli dolum çubuğu ve yüzde; sol altta büyük rakamlarla kalan torpido sayısı (**TORPEDOES … LEFT**); sağ altta **RACK** (3 yedek torpido) ve yukarı oklu kaldırıcı. Üç görünümü tasarlandı:
- **READY** (yeşil şerit): torpido tüpte, çubuk dolu, %100, 09.
- **LOADING** (kehribar şerit): tüpteki kesik çizgili boş torpido, yüzde ilerledikçe burundan kuyruğa dolar; rafın en üstteki torpidosu ve oklar kehribar yanar.
- **NO TORPEDO** (kırmızı şerit, uyarı taraması): tüp ve raf boş, %0, 00.

⬜ Ekranın görünümler arasında geçmesi, yüzdenin ve sayının değişmesi henüz yoktur (yazılımcılar yapacak); oyunda şimdilik READY, %100 ve 9 görünür.

❓ AÇIK — Torpidonun yüklenme süresi, torpido sayısı (9 çizimdeki örnektir), kalan sayısına yuvadaki torpidonun dahil olup olmadığı; elektrik kesikken ekranın sönüp sönmeyeceği.

❓ AÇIK — Joystiğin nasıl tutulacağı, ateşleme ve yönlendirme tuşları, torpidonun nasıl yönlendirileceği, torpido sayısı ve yeniden doldurma, iska ve isabet sonuçları, “karşıdan gelen tehditler”in neler olduğu; radarın Amerikan sonarının temas ekranı mı yoksa ayrı bir sistem mi olduğu.

## Eğitim telsizi

⬜ Oyunun öğreticileri ve benzeri anlatımları bu telsizin hoparlöründen verilir (kullanıcı kararı). Henüz ses, yazı ya da etkileşim yoktur.

🟡 Model: iskele tarafında, sonar konsolunun yanındaki masada 1980’lerden kalma, yeşil boyalı, kenarlarında ve vida diplerinde hafif paslanmış bir Sovyet deniz telsizi durur. Üstünden aşan paslı siyah taşıma kolu, arkada soğutma kanatları, önde iki yanda metal çekme kulpları vardır. Üstte kırmızı yıldızlı, sararmış “RADIOSTANTSIYA R-48 · SVYAZ / POST 03” şeridi; altta “ZAV. No 0417 1984” ve “SDELANO V SSSR” yazıları bulunur. Koyu kumanda panelinde solda yatay ızgaralı hoparlör; ortada kırmızı rakamlı frekans göstergesi (156.800 MGTS), ibreli sinyal göstergesi, yanık yeşil güç lambası (SET), sönük çağrı lambası (VYZOV), iki küçük şalter, tırtıllı iki küçük düğme (SHUM, GROM) ve büyük kanal düğmesi; sağda kırmızı ikincil yazılı fildişi tuşlar, turuncu SDVIG ve kırmızı 16 vardır. Sağında siyah ahize, iki çatallı paslı yuvasında yatar; kıvırcık kablosu telsizin yan soketine bağlıdır. Arkadan kırmızı ve siyah besleme kabloları masadaki küçük bir klemens kutusuna gider. Hiçbir parçası henüz tutulamaz ya da çalışmaz.

⬜ Anlatım hem seslidir hem yazılıdır (kullanıcı kararı): telsizdeki adam konuşurken telsizin kırmızı göstergesinde frekans sayısı yerine onun sesiyle eş zamanlı inip çıkan ses dalgaları görünür; telsiz konuşma boyunca çok hafif titrer ki sesin oradan geldiği anlaşılsın; söylenenler ekranda çok küçük, dikkat dağıtmayan yazılarla belirir.

❓ AÇIK — Anlatım neleri anlatır, ne zaman ve neyle başlar, tekrar dinlenebilir mi; ahize alınıp kullanılabilir mi, çağrı lambası ne zaman yanar; elektrik kesikken telsiz çalışır mı.

## Sonar minimap ekranı

🟡 Kullanıcı kararı: dümen konsolunda, DIFF şalteri ile torpido joystiği arasındaki boş alanda, eğik panele cıvatalı koyu bir modül plakası, onun üstünde sekizgen, cıvatalı zeytin yeşili bir çerçeve ve içine hafif gömülü, ortası hafifçe şişkin bir CRT tüpü durur; çerçevenin altında küçük “GAS-1” yazısı vardır. Renkleri torpido ekranıyla aynıdır: siyah / koyu yeşil zemin, fosfor yeşili çizgiler, tarama çizgileri, hafif fosfor parlaması, yavaşça kayan parlak bir bant ve hafif titreme.

🟡 Görüntü tüpün tamamını kenardan kenara doldurur (siyah çerçeve kalmaz): koyu yeşil parlayan zemin üstünde kanyon açılı, üstten bir bakışla 3B tel kafes ızgara ve eş yükselti çizgileri olarak görünür; geçitler alçak zemin, kaya duvarları dik yamaçlar, kaya üstleri inişli çıkışlı tepelerdir. Arazi kanyon haritasından üretilir. Harita kuzey yukarıda sabit durur (kullanıcı kararı); denizaltı işareti ekranın ortasında, gittiği yöne dönerek durur.

🟡 Denizaltı ekranın ortasında, üstten görünen açık yeşil bir denizaltı silueti olarak durur (burun, gövde, kuyruk dümenleri, koyu kule); kulenin üstünde sarı bir nokta, hemen üstünde retro piksel yazıyla sarı “SUB” etiketi vardır. Duvarlar onu hiç örtmez.

🟡 Harita dalgalarla oluşur (kullanıcı kararı): bir sonar dalgası denizaltıdan dışa doğru yayılır (yaklaşık 1,4 saniyede ekranın kenarına varır) ve geçtiği yerde haritayı çizer; dalga yumuşak, kısık yeşildir, geçtiği çizgiler kısa bir an parlar, sonra sabit yeşil kalır; denizaltıya bakan kaya duvarları en parlak yanar. Dalga kenara varınca soluk bir yankı halkası gemiye doğru geri döner (yaklaşık 2,2 saniye); yankının geride bıraktığı yerlerde harita parça parça silinir (bir anda kararma değil, silinme gibi). Yankı gemiye varınca ekranda yalnız denizaltı kalır; 0,75 saniye sonra yeni dalga çıkar ve haritayı yeniden çizer. Her dalga çıkarken denizaltı kısa bir an parlar. Bir tur yaklaşık 4,4 saniyedir.

✅ Kullanıcı kararı: ekranda rota çizgisi ve çıkış işareti yoktur; oyuncular yolu kendileri keşfeder.

✅ Kullanıcı kararı: harita yeni bir tasarımla değişti. Oyuncu sağdan da soldan da hangi yoldan giderse gitsin her zaman çıkışa (oyun sonuna) ulaşır; doğru yolu bulup bulmamak içgüdüye kalmış gibi hissettirir (bkz. Kanyon ağı). Ekranın arazisi yeni haritadan kendiliğinden üretilir.

✅ Pusula (kullanıcı kararı): yapılması gereken tek şey kuzeye gitmektir. Ekranın çerçevesinde, sekizgenin dört düz kenarının ortasında boyalı harfler vardır: üstte K (kuzey), altta G (güney), sağda D (doğu), solda B (batı). Her harfin hemen yanında küçük, yuvarlak bir lamba vardır. Aynı anda yalnızca bir lamba yanıp söner:
- Denizaltı kuzeye gidiyorsa (kuzeyden en fazla 35° sapmışsa) K yanındaki lamba **yeşil** yanıp söner.
- Fazla sola (batıya) dönmüşse D lambası **sarı** yanıp söner: “sağa dön”. Fazla sağa (doğuya) dönmüşse B lambası **sarı** yanıp söner: “sola dön”.
- Güneye gidiyorsa (kuzeyden 120°’den fazla sapmışsa) G lambası **kırmızı** yanıp söner: ters yöndesiniz.
- Rota ne kadar yanlışsa lamba o kadar hızlı yanıp söner (yeşil yavaş, sarı orta, kırmızı hızlı). Sınırda titremesin diye yanan lamba sınırı 5° geçene kadar yanmaya devam eder.
- Bu küçük bir hiledir; el kitabında not olarak ve başlangıç eğitiminde ipucu olarak verilir.

✅ Kullanıcı kararı: elektrik kesilince sonar haritası eski tüplü ekran gibi parlak bir çizgiye çekilip söner, pusula lambaları da söner; elektrik gelince ekran ısınarak açılır, lambalar kaldığı yerden yanar.

❓ AÇIK — Ekran sonar şifresi çözülmeden çalışır mı; bu ekran torpido bölümündeki “radar” mıdır (gelen torpidolar burada görünür mü); dalganın sesi olsun mu.

## Kabin dekorları ve uyarı lambaları

Bunlar dekordur; oyuncu hiçbirini tutamaz ya da açamaz. Ranza, dolaplar ve ilk yardım kutusu katıdır, içlerinden geçilmez.

🟡 Kıç bölmede, iskele duvarında iki katlı çelik asker ranzası durur: zeytin yeşili battaniyeler, beyaz yastıklar, merdiven, üst katta korkuluk, direğe asılı bir seyahat torbası ve altında iki numaralı asker sandığı.

🟡 Sancak tarafında, oksijen istasyonunun yanında iki sıra halinde altı askerî dolap durur (61–66). Dolaplara bantla asılmış eskimiş bir Amerikan bayrağı, mıknatısla tutturulmuş kız arkadaş fotoğrafları, kartpostal, el yazısı bir not, kalp, “U.S. NAVY” çıkartması, flama, mıknatıslar ve asılı künyeler vardır. Fotoğraflar çizimdir; gerçek kişi değildir.

🟡 Dümen ile oksijen istasyonu arasındaki duvarda beyaz haçlı, pirinç “FIRST AID” plakalı yeşil bir ilk yardım kutusu asılıdır.

🟡 **Görünüm:** ranza, sandıklar, dolaplar ve ilk yardım kutusu geminin öbür eşyaları gibi eskimiştir: boyalı metalde hafif pas, lekeli battaniye, çarşaf ve torba, sararmış kâğıtlar. Hiçbir şey havada durmaz: fotoğraf, mıknatıs, bant ve yazılar yüzeylerine yapışıktır; bayrak dolap kapaklarına düz bantlanmıştır; “R. COLE” adı torbanın bezine basılıdır.

🟡 **Duvar eşyaları** (mürettebatın gündelik hayatını anlatır, dokunulmaz, içinden geçişi etkilemez):
- Telsiz masasının üstünde “THE SILENT SERVICE” afişi, San Diego'ya “SUE” iğnesi takılmış Amerika haritası, 12 Mayıs'ı (Anneler Günü) daire içine alınmış 1985 takvimi ve “CALL MOM SUNDAY” kartı.
- Mürettebat talimatı masasının yanındaki bölme duvarında “QUIET! MEN SLEEPING” tabelası, Cole ile Joe'nun yazıldığı mutfak nöbeti kara tahtası ve “IOU $5 JOE” notu.
- Oksijen istasyonu ile ilk yardım kutusu arasında “NO SMOKING OXYGEN” tabelası ve “JOE QUITS (AGAIN)” kartonu.

⬜ **Torpido alarmı:** torpido gelirken geminin köşelerindeki kırmızı lambalar yanıp söner.
🟡 Lambalar ve yanıp sönme hareketi hazırdır; torpido sistemi olmadığı için oyunda henüz hiç yanmazlar. Beş lamba: bölme duvarının ön yüzünde iki üst köşe, ön camın üstü, kıç kapının yanı ve bölme duvarının kıç yüzünde sancak köşe. Hepsi birlikte saniyede bir yanıp söner.

🟡 **Atmosfer lambaları:** üç küçük kafesli sarı duvar lambası (ranzanın üstünde, telsiz masasının üstünde, kıç duvarda ranzanın ayak ucunda) yanık durur ve arada bir kekeleyip yeniden yanar: biri 15, biri 17,5, biri 20 saniyede bir, kısa bir titreme. Elektrik kesilince onlar da söner, elektrik gelince yanar. Tavan lambaları bu titremeye katılmaz.

❓ AÇIK — Alarm hangi torpidoda yanar (arkadan gelen, önden gelen tehdit ya da ikisi), ne zaman söner, sireni var mı, elektrik kesikken yanar mı. Tavan lambaları da ara sıra titremeli mi. Mürettebat Sovyet denizaltıcısıdır, dolaplarda ise Amerikan bayrağı ve İngilizce yazılar vardır: bu hikâyede nasıl açıklanacak (örneğin ele geçirilmiş bir Amerikan teknesi mi, yoksa dolaplar değişecek mi). Kullanıcı duvarlara da Amerikan temalı eşya istedi; soru yine açıktır (aynı bölmede görev emri “Sovyet sularına dön” der).

## Sigorta kutusu

🟡 Model: kıç basınç kapısının sancak yanındaki duvarda kapaklı, paslanmış boyalı çelik bir sigorta panosu vardır; altından iki zırhlı kablo iner. Kapak sağa, basınç kapısına doğru açılır. İçeride solda üstten alta 5 yuvarlak renk lambası (sönükken beyaz), yanında 4 satır × 5 sütun 20 şalterli sigorta bulunur. Her sigortanın altında etiketi vardır: Z1–Z5, S1–S5, A1–A5, F1–F5; satırlara karışık dağılır (modeldeki dizilim sabittir). Kapak yarı saydam koyudur; kapalıyken içerisi ve notun arkası hafifçe seçilir. Kapağın iç yüzüne bir parça bantla asılmış yapışkan notta **Yeşil = Z, Mavi = S, Turuncu = A, Mor = F** yazar (el yazısı, tebeşir tablosuyla aynı Caveat Brush yazı tipi, koyu kurşun kalem/mürekkep rengi). Elektrik kesikken notu ve sigortaları görmek için panoda hafif bir ışık yanar.

🟡 Elektrik kesintisi bir **zorunlu event**tir (modül hatası değildir). Yaklaşık 4 dakikada bir (4 dk ± 30 sn; ilki oyun başlayınca, sonrakiler elektrik geri geldikten sonra sayılır) geminin içinde elektrik kesilir: kabin lambaları bir an parlayıp birkaç kez titreyerek söner, tavan lambaları ve ortam ışığı kararır, gemideki elektrik uğultusu susar. Ön camdan gelen deniz ışığı ve teknenin dış projektörleri sönmez ama belirgin şekilde kısılır (yaklaşık %40’a); duvardaki tebeşir mors tablosu ve kadran rakamları da kararır (yaklaşık %30), karanlıkta hâlâ seçilir. Panonun kendi küçük ışığı ve dümen kablo dolabının lambası yanık kalır; titreyen küçük atmosfer lambaları ise söner. **Radyo ve sonar da elektriksiz kalır:** ekranları eski tüplü ekran gibi parlak bir çizgiye çekilip söner, radyo sesi ve mors kesilir, kilit lambası söner, düğmeler ve tuşlar çalışmaz (nişangâhta “elektrik yok” yazar). Elektrik gelince ekranlar birer birer ısınıp titreyerek açılır ve her şey kaldığı yerden devam eder: frekans, basılı yön ve yazılmış harfler korunur; sonar açıksa kesintide geçen süre sayılmaz; radyo mors alıyorsa kelime baştan çalmaya başlar. Süre sınırı yoktur. Dümen kablo dolabındaki kısa devre de aynı kesintiyi hemen başlatır (bkz. Dümen elektriği); her kesintide sonraki kesintinin sayacı elektrik geri geldiği andan sayılır.

🟡 Kesinti başlayınca panodaki 5 lambadan bazıları aynı renkte, **rastgele yerlerde** yanar (ör. 1., 3. ve 5.; yukarıdan aşağı sıra şart değildir), lambalar tek tek yanar. Yanan rengin nottaki karşılığı harfi, yanan lamba sayısı rakamı verir (3 yeşil → Z3). Oyuncu önce kapağı nişangâhla bakıp sol tıkla açar (tekrar tıklayınca kapanır; nasıl bırakılırsa öyle kalır), sonra radyodaki gibi bakıp sol tıkla şalteri aşağı indirir.
- **Doğru şalter:** şalter aşağıda kalır, elektrik takılarak geri gelir (titreme, güç sesi), ışıklar yanar. Bu şalter bir sonraki kesintide yaylanıp yukarı fırlar.
- **Yanlış şalter:** elektrik cızırtılı bir sesle bir an gelip gider (ışıklar düzensiz titrer ve yine söner), şalter yukarı geri kalkar, lambalar söner ve yeni bir bulmaca (yeni renk, sayı ve yerler) yanar. Yeni kod bir öncekiyle aynı olmaz. Cızırtı süresince (~0,65 sn) panele tıklanmaz.
- Şalteri indiren oyuncunun kamerası çok küçük bir tepme yapar (yanlışta hafif yana sarsılır).
- İki oyuncu aynı kesintiyi, lambaları, kapağı ve şalterleri görür; kararı sunucu verir. Sonradan katılan oyuncu o anki durumu görür. (İki oyunculu oyun ve oyun derlemesi henüz denenmedi.)

⬜ Sonra yapılacak: elektrik kesikken kırmızı acil ışık ambiyansı.

❓ AÇIK — Etiket diziliminin her oyunda karışıp karışmayacağı (şimdilik modeldeki sabit dizilim kullanılır).

## Zorunlu eventler

🟡 Oyuncuları zorla bir işe çağıran eventler **zorunlu event**tir: şimdilik elektrik kesintisi ve Amerikan sonarının şifre değişimi; bundan sonra eklenen bu tür eventler de bu kurala uyar. Bir zorunlu event başladıktan sonra **en az 1 dakika** başka bir zorunlu event başlayamaz. Zamanı gelen event bekler ve 1 dakika dolunca başlar (ör. şifre değiştikten 20 sn sonra elektriğin kesilme zamanı gelirse kesinti 40 sn daha bekler). Böylece iki event üst üste binmez. İstisna: dümen kablo dolabındaki kısa devre elektriği beklemeden hemen keser (oyuncunun hatasının sonucudur, zamanlanmış bir event değildir); bu kesinti de başlamış sayılır ve sonraki zorunlu eventler ondan sonra en az 1 dakika bekler. **Oksijen basıncı bu kuralın dışındadır:** sürekli dolar ve alarmı bekletilmez.

## Oksijen basınç istasyonu

🟡 Model (sancak duvarı): yan yana iki oksijen tüpü; üzerlerinde plakasız, tüpün yüzeyine boyanmış **01-A** ve **02-B** yazıları. Her tüpün tepesinde lastik şişirme pompası gibi yukarıdan aşağı bastırılan bir T kollu pompa (ortada pirinç bağlantı bloğu, iki yanda kaburgalı kırmızı tutacak ve el durdurma diski) vardır; kolların arkasından boru geçmez. Ayrı bir tahliye ağzı yoktur. Ortada **PRESSURE** yazılı yuvarlak basınç ibresi (0–100; yeşil, sarı, kırmızı bölgeler), altında 20 dilimli dikey ışıklı basınç barı, en altta **PUSH BOTH HANDLES TOGETHER** uyarı şeridi bulunur. Pompaların üstünde “A PUSH” ve “B PUSH” plakaları vardır. Panelin sağ ve sol üst köşesinde birer kafesli siren ünitesi durur: altta sarı, üstte kırmızı dönen lamba, tabanda siren ağzı.

🟡 Aşağıdaki kuralların hepsi kodlandı; istasyon sahneye kurulup oyunda henüz denenmedi (iki oyuncuyla da denenmedi).

🟡 Basınç: iki tüp için tek ortak değerdir (%0–100) ve kendiliğinden sürekli dolar. Baştan hızlı, sonra orta, tehlike bölgesinde yavaş dolar:

| Basınç | Boştan itibaren | Saniyede artış |
|---|---|---|
| %0 → 50 | 40. saniye | %1,25 |
| %50 → 75 | 70. saniye (**alarm**) | %0,83 |
| %75 → 90 | 94. saniye | %0,63 |
| %90 → 100 | 110. saniye | %0,63 |

Basınç yalnız **iki oyuncu bağlıyken** dolar. Basınç sürekli dolan bu sistemle işler; eski “oksijen alarmı yaklaşık 90 saniyede bir gelir” kuralı geçerli değildir (kullanıcı kararı).

🟡 Boşaltma: basınç %50 ve üzerindeyken başlatılabilir. İki oyuncu ayrı pompalara nişangâhla bakıp sol tıkı **aynı anda basılı tutar**; kollar pompa gibi yavaşça içine iner, tüplerin vanalarının yanından “psss” sesiyle basınç atılır ve basınç sıfıra iner. Süre doluluğa göredir: 7 sn × basınç / 100 (%50’de 3,5 sn, %75’te yaklaşık 5 sn, %100’de 7 sn; en az 3 sn). Biri bırakırsa boşaltma durur, düşen basınç düşmüş kalır ve dolum yeniden başlar. Tek oyuncunun basması basıncı düşürmez: tek başına basılan kol **hiç inmez**, kol tok bir sesle kilitli kalır ve oyuncunun nişangâhının altında **“İKİNCİ OYUNCU GEREKLİ — iki pompa aynı anda basılı tutulmalı”** uyarısı çıkar (kullanıcı kararı). Basınç %50’nin altındayken iki pompa birlikte basılırsa da kollar inmez ve “BASINÇ DÜŞÜK” uyarısı çıkar. Bir oyuncu tek pompa tutabilir; pompadan uzaklaşan ya da başka yere bakan oyuncunun eli kendiliğinden bırakır. Boşaltma bittikten sonra yeni boşaltma için pompaların bırakılıp yeniden basılması gerekir. Boşaltma sırasında denizaltı son yönünde ve derinliğinde süzülür.

🟡 **%100:** tüpler patlar ve oyun biter: güçlü bir patlama sesi, beyaz bir parlama, buhar bulutu ve kıvılcımlar, sert bir kamera sarsıntısı ve kulak çınlaması; ekran kararır ve ortasında büyük kırmızı harflerle **“OKSİJEN BİTTİ”** yazar, altında “oksijen tüpleri patladı” ve geri sayımla “oyun yeniden başlıyor…”. Yaklaşık 6 saniye sonra oyun iki oyuncu için de baştan başlar (her şey ilk haline döner) (kullanıcı kararı). %100’den önce boşaltmaya başlamak yeter.

🟡 Basınç barı her dilimi %5’tir ve dolulukla alttan yukarı yanar: **%0–74 yeşil, %75–89 sarı, %90 ve üstü kırmızı.** İbre aynı değeri gösterir.

🟡 Tüpler %50’den sonra giderek şişer (en fazla yaklaşık %15; çelik kuşakların arası göbek yapar). %75’te çok hafif kızarmaya başlar, %85–99 arasında belirgin biçimde, **ısınmış demir** rengine döner (cırtlak kırmızı değil, koyu kor rengi).

🟡 Alarm oksijen paneline özgüdür ve panelin iki üst köşesindeki siren ünitelerinden verilir. **%75–89:** iki ünitede **sarı** lambalar siren sesiyle dönerek yanar. **%90 ve üstü:** **sarılar söner, kırmızı** lambalar yanar ve siren hızlanır. Basınç %75’in altına inince lambalar söner, siren susar.

🟡 Elektrik kesikken ibre ve pompalar (mekanik) çalışmaya devam eder; ışıklı basınç barı ve alarm **aküden** çalıştığı için yanmaya devam eder (kullanıcı kararı).

🟡 His: basınç yükseldikçe tüplerden metal gıcırtıları gelir ve sıklaşır; %70’ten sonra ibre titrer, %85’ten sonra tüpler hafifçe “nefes alır”, çok yakındayken zemin hafifçe sarsılır. Boşaltmada iki vanadan buhar fışkırır ve “psss” sesi basınç düştükçe incelir; kollar basınç düştükçe aşağı iner, bırakılınca yayla yukarı fırlar.

🧪 Geliştirici tuşları (yalnız deneme sürümü, host): F6 basıncı %74 / %89 / %98’e atlatır; F5 tek kişilik deneme için “yardımcı ortak”ı açar (basınç tek oyuncuyla da dolar, tek pompa iki pompa sayılır).

⬜ Sonra bakılacak: boşaltma sırasında denizaltının son yönünde ve derinliğinde süzülmesi (denizaltı sürüşü bu dalda henüz yok).

## Dümen elektriği (kablo bulmacası)

🟡 Model: dümen konsolunun ortasında, **önü kapalı** derin bir gömme dolap vardır. Kapağı sigorta panosununki gibi koyu, yarı saydam (siyahımsı) camdır: paslı boyalı ince bir çerçeve, solda menteşeler, sağda pirinç kulp; konsoldan birkaç santim kabarık durur (takılı kablolar sığsın diye) ve yanları, üstü de camdır. Kablolar, yuvalar ve yanan LED camın arkasından görünür. Üst plakada soldan sağa dört kare LED (kırmızı, yeşil, mavi, sarı) ve harfleri (K, Y, M, S); solda dört kablo girişi (üstten alta turuncu, beyaz, siyah, mor); sağda anahtarlı dört yuva (üstten alta künye, madalya, yıldız, asker botu) bulunur. Her yuvanın demir plakasında simgesi, koyu emaye üstünde kabartma, kenarları parlamış eskimiş pirinçten bir askerî rozet gibidir (yıldız Sovyet tarzı köşe çizgileriyle). Kablolar kalın, boydan boya bükülebilir parçalıdır; boşta dolabın tabanına sarkar ve birbirinin üstünden, altından geçer. Dolabın sağındaki kapağa bantla asılmış sararmış bakım kartı, yanan LED’e göre hangi simgeye hangi renk kablonun takılacağını simgelerle gösterir; simgeler eski bir Sovyet formu gibi basılmıştır: kalın koyu mürekkep kontur, içi kablo renginde, hafif kaymış ve yer yer aşınmış dolgu (siyah kablo kömür grisi ve kontur içinde ince kâğıt payıyla, beyaz kablo kâğıttan açık okunur); kartın başlığı (“POST 01 / RUL”) ve K, Y, M, S harfleri el yazısıdır (Caveat Brush). Dolabın ve kartın renkleri (LED’ler, kartın dört renk kutusu, kablolar, simge dolguları, sararmış kâğıt) parlak değil, koyu ve soluk Sovyet tonlarındadır; renkler yine birbirinden ayırt edilir. Direksiyonun arkasında kafesli bir durum lambası yükselir. Dolabın içinde zayıf bir servis lambası yanar.

🟡 Kural (kablo hissi): oyuncu nişangâhı fişe getirip sol tuşu basılı tutar ve fişi sürükler; kamera kilitlenmez, oyuncu serbest nişangâhla çalışır. Fiş, yuvaların ağzı hizasında nişangâhı izler; bir yuvanın ağzına yakın bırakılırsa o yuvaya takılır, uzakta bırakılırsa kablo dolabın tabanına düşer. Takılı bir fiş yine basılı tutularak çıkarılıp taşınır. Kablo fizik tabanlı davranır: çekildikçe yerden kalkıp uzar, sarkar ve sallanır; kablolar birbirinin içinden geçmez, üstünden ya da altından dolanır. Bir fişi aynı anda tek oyuncu tutar; iki oyuncu aynı anda farklı fişlerle çalışabilir. Dolap direksiyonun altında olduğu için oyuncu ileride eğilerek çalışacaktır (eğilme henüz oyunda yok).

🟡 Kural (Among Us kablo görevi gibi): durum lambası yeşilken dümen elektriği ve direksiyon aksamı çalışır. Lamba kırmızı yanarsa oyuncu dolaba gider, yanan LED’e bakar ve dört kabloyu nota göre simgeli yuvalara takar. Dört durumun her birinin tek ve sabit bir çözümü vardır. Kablo renkleri LED renklerinden farklıdır; not, çözümü renkli simgelerle gösterir. Simgeler askerî temalıdır (kullanıcı kararı): eski üçgenin yerine künye, karenin yerine madalya, yıldız yine yıldız, beşgenin yerine asker botu. Kullanıcının verdiği kırmızı durum örneği: beyaz kablo → künye (eski üçgen), siyah kablo → bot (eski beşgen); yıldız ve madalya (eski kare) kabloları (örnekte kırmızı ve yeşil denmişti) LED renkleriyle karışmasın diye başka renktedir.

🟡 Kural (arıza zamanı, kullanıcı kararı): dümen elektriği arızası bir **zorunlu event**tir. İlk arıza oyun başladıktan yaklaşık 2 dakika sonra (2 dk ± 15 sn), sonrakiler arıza tamir edildikten yaklaşık 6 dakika sonra (6 dk ± 30 sn) çıkar; böylece elektrik kesintisi ve sonar şifre değişimiyle üst üste binmez (zorunlu event aralığı yine geçerlidir). Elektrik kesikken arıza başlamaz, elektrik gelince başlar. Arıza başlayınca durum lambası kırmızı yanar, takılı fişler yuvalardan fırlar ve dört LED’den biri tamamen rastgele yanar.

🟡 Kural (yanlış kablo, kullanıcı kararı): her fiş takıldığı anda denetlenir. Yanlış takılan kablonun yuvasındaki simge kırmızı yanar; 2 saniye sonra bulmaca baştan başlar: bütün fişler yuvalardan fırlar ve **yeni, rastgele başka bir LED** yanar. Bu 2 saniyede kablolara dokunulamaz. Doğru takılan kablolar yerinde kalır; dördü de doğru takılınca durum lambası yeşile döner ve arıza biter.

🟡 Kural (kısa devre, kullanıcı kararı): bulmaca baştan başladıktan sonra yine yanlış kablo takılırsa **kısa devre** olur: dolaptan kıvılcımlar saçılır, sert bir patlama/cızırtı sesi duyulur, dolabın yakınındakilerin kamerası sarsılır ve nişangâhın altında kırmızı “KISA DEVRE — elektrik kesildi” yazısı çıkar. Ardından geminin elektriği kesilir; bu, sigorta panosundaki normal elektrik kesintisidir (sigortayla tamir edilir). 4 dakikalık elektrik kesintisi sayacı sıfırlanır: elektrik tamir edildikten sonra yeniden 4 dakika sayar. Kablo arızası sürer: fişler fırlar, hata sayısı sıfırlanır ve elektrik gelince yeni bir LED ile yeniden yapılır.

🟡 Kural (elektrik kesintisinde): elektrik yokken dolabın LED’leri ve durum lambası söner, fişler tutulamaz (nişangâhta “elektrik yok” yazar); dolabın servis lambası yanık kalır.

❓ AÇIK (modelde yer tutucu, kullanıcı onayı bekliyor) — Yıldız ve madalya kabloları için seçilen turuncu ve mor, kabloların ve yuvaların sırası, kırmızı dışındaki üç satır ve notun tamamı:

| LED | Künye | Madalya | Yıldız | Bot |
|---|---|---|---|---|
| Kırmızı (K) | beyaz | mor | turuncu | siyah |
| Yeşil (Y) | turuncu | siyah | beyaz | mor |
| Mavi (M) | siyah | turuncu | mor | beyaz |
| Sarı (S) | mor | beyaz | siyah | turuncu |

❓ AÇIK — Süre sınırı (şimdilik yok), arıza sırasında direksiyonun nasıl davranacağı (direksiyon henüz çalışmıyor; şimdilik yalnız lamba kırmızı yanar) ve dolap kapağının oyun içinde açılıp açılmayacağı (kullanıcı kararıyla artık kapalı durur; açma henüz yoktur ve fişler camın içinden tutulur).

🟡 Görünüm: yeni modeller geminin 1980’ler dokusuna uyar — yıpranmış, yer yer paslı boya, bakalit, pirinç, soluk renkler, sararmış kâğıt.

## Periskop

🟡 Model: dış periskop kulenin üstündeki gözlem direğidir (başında pencereli kafa). İçeride, kıç bölmede, tavan lambası ile orta bölmeye açılan geçit kapısı arasında, tavanın ortasından bir periskop sarkar. Tavana cıvatalı flanşın altında pirinç salmastralı bir kılıf vardır. Kılıftan çelik boru iner. Borunun ucunda zeytin yeşili bir gövde bulunur: bir yüzünde pirinç halkalı, kauçuk göz kapaklı mercek ve alın yastığı; iki yanında kauçuk saplı yatay tutma kolları var. Tavandaki flanşın altında 36 çentikli bir yön halkası vardır; gövdenin üstündeki beyaz işaret bu halkaya göre yönü gösterir. İçteki periskop dış direğin yaklaşık 1,4 m kıç tarafındadır; görüntü yine dış başından alınır. Dış periskop başı içerideki periskopla birlikte dönecek şekilde ayrı parçadır.

⬜ Periskop su üstüne çıkıp etrafa bakmak için değildir. Su altında ilerlerken elektrik kesintisinde ve rotayı bulmakta yardımcı olur.

🟡 Kullanım (kodlandı, tek oyunculu oyunda denendi; iki oyuncuyla denenmedi):
- Normalde periskop baş hizasının üstünde durur (gövdenin altı yerden yaklaşık 1,94 m); oyuncular altından geçerken çarpmaz, bakışın üst kısmında görünür.
- Oyuncu nişangâhla periskopa bakınca periskop kısa bir animasyonla hafifçe aşağı kayar (yaklaşık 10 cm). Nişangâhın altında “PERİSKOP” ve “E: bak” yazar.
- **E**'ye basınca periskop göz hizasına iner (mercek yerden yaklaşık 1,62 m). Oyuncu merceğin önüne adım atar, gözlerini merceğe dayar ve iki eliyle kollardan tutar; göz merceğe giderken ekran kısa bir an kararır.
- Kullanırken oyuncu yürüyemez, çömelemez. Fareyle periskopu **360°** döndürür (fare sağa = sağa bakar); oyuncu periskopla birlikte etrafında döner. Sağ tıkla yakınlaştırma periskopta da çalışır. Ekranın altında küçük “fare: çevir · E / Esc: bırak” yazısı vardır; nişangâh gizlenir.
- **E** ya da **Esc** ile çıkılır (Esc burada imleci serbest bırakmaz), periskop yukarı geri kalkar ve bırakıldığı yöne bakar.
- **Aynı anda tek oyuncu** (kullanıcı kararı): biri bakarken diğer oyuncu periskopa nişan alınca “PERİSKOP · DOLU — diğer oyuncu bakıyor” yazar ve E işe yaramaz. İki oyuncu aynı anda E'ye basarsa önce gelen girer. Bakan oyuncu oyundan çıkarsa ya da periskoptan uzaklaşırsa periskop boşalır.
- **Elektrik kesintisi periskopu etkilemez** (kullanıcı kararı): kesintide periskop iner, döner ve görüntü verir; bakan oyuncu bakmaya aynen devam eder. Periskop için ayrıca bir şey yapılmaz: kesintide dışarıdaki ışık her zamanki gibi kısılır (projektörler ve ortam ışığı, bkz. Sigorta kutusu), bu yüzden periskop görüntüsü de kararır (kullanıcı kararı).

❓ AÇIK — Görüntünün sabit ~22° aşağı eğikliği bir öneridir (pervaneyi ve geminin önünü göstermek için); kullanıcı onayı bekliyor.

🟡 Görüntü dış periskop başından alınır. Tam 360° bakılır; geminin önü de görülebilir. Pervane ve geminin önü baş hizasının altında kaldığı için görüntü sabit olarak yaklaşık 22° aşağı eğiktir (fareyle yukarı-aşağı bakılmaz); görüş açısı 50°. Kıça doğru bakınca, denizaltı ilerlerken arkadaki pervanenin dönüşü görünmelidir: bu açıdan pervanenin üst kanatları görünür, göbeği üst dümenin arkasında kalır.

🟡 Diğer oyuncu periskopu kullanan oyuncuyu gözü merceğe dayalı, elleri kollarda görür. Periskopun inip kalkmasını ve döndükçe dönmesini de görür.

⬜ Sonra eklenecek: dürbün görüntüsü sistemi, yani periskoptan bakınca ekranda ne görüneceği ve kesintide ya da rota bulmada nasıl yardım edeceği. Bu ayrı, ek bir mekanik olarak planlandı.

🟡 Pervane, denizaltının hızıyla döner (dururken durur); periskoptan kıça bakınca üst kanatlarının döndüğü görünür, göbeği üst dümenin arkasında kalır.

## Kabin ve görüş

🟡 Kabin yıpranmış zeytin yeşili metal, krem rengi borular, analog ibreler ve fosfor yeşili ekranlarla kurulur. Kıçtaki Amerikan cihazı kayışla bir masaya sabitlenmiştir. Karşısında resimli kural kitabı, ileride yan yana dinleme (sonar) konsolu ve radyo, iki pompalı oksijen basınç istasyonu ve dümen vardır. Oyuncular orta geçitten birbirlerini görebilir. Dümenci dik kayalıkları doğrudan ön camdan, yaklaşan torpidoları ise mürettebat analog ekrandan takip eder.

🟡 Kabin ışığı Blender kabin renderını görsel hedef alır: tavandaki üç lambadan aşağı düşen sıcak, yumuşak ışık ve yumuşak gölgeler; tavana ve duvarlara sekmiş sıcak dolgu; kıçtaki sonar masasının arkasından hafif sıcak dolgu; ön camdan içeri sızan soğuk, camgöbeği su ışığı. Camın dışı gökyüzü değil, derin sudur.

🟡 Su altı ortamı çok karanlık, koyu mavi-yeşildir ama dümdüz siyah değildir: yukarı bakınca uzaktaki yüzeyden sızan soluk camgöbeği ışık, yavaşça kayan koyu dalga lekeleri ve hafif ışık hüzmeleri görünür; yatay ve aşağı bakınca su neredeyse siyah bir derinliğe döner. Dışarıdaki her şey yaklaşık 12 metreden sonra suya karışmaya başlar ve 70 metrede tamamen kaybolur; böylece uzak kayalıklar katman katman silüet olarak okunur. Kabinin içi bu sisten etkilenmez. Denizaltının iki ön projektörünün suda görünen hüzmeleri yumuşaktır: sönük, kenarları dağılan, lambadan uzaklaştıkça açılan ve suyun içinde yavaşça dalgalanan bir ışık; kamera hüzmenin içine ya da yakınına girince hüzme incelir, ekranı beyaza boğmaz (sinematik dahil). Projektörlerin ışığı yakındaki kayaları daha güçlü aydınlatır (yaklaşık 20 m'ye kadar etkili) ve kanyonun kayaları biraz daha aydınlıktır; böylece ön camdan ileriye bakınca kanyonun katmanları seçilir, dünya yine karanlık kalır. Deniz dibinin atmosferi (yalnızca görsel): yol boyunca ve açıklıklarda dipteki çatlaklardan ince, kıvrılarak yükselen gaz kabarcığı sütunları (arada bir kısa bir fokurtu), zeminin hemen üstünde ağır ağır sürüklenen soluk tortu bulutları ve açıklıklarda yanıp sönen küçük camgöbeği-yeşil biyolüminesan planktonlar. Bunlar uzaklaştıkça (yaklaşık 22–60 m arası) silinir. Başlangıçtaki balık sürüleri, iri balıklar ve denizanaları denizaltıyla birlikte yol alır: suda yerlerinde durdukları için yanlarından geçilir, ama denizaltının epey gerisinde kalınca ileride, yavaşça belirerek yeniden çıkarlar; böylece yol boyunca hep geçilecek canlılar olur. Açıklıklara özel yerleşmiş canlılar ise yerlerinde kalır.

🟡 Deniz dibi (kullanıcı kararı, yeni harita): okyanus karanlığı korunur ama biraz daha ışık vardır: suyun rengi biraz açıldı, kaya ve kumun su ışığı arttı, projektörler biraz güçlendi ve biraz daha aşağıya bakar. Geçitlerin tabanı açık renkli, dalgacıklı **kumdur** ve pencereden görünür (taban başlangıç kanyonunun biraz altında, başlangıç derinliğinde omurganın ~4,9 m altında; en derine inen gemi kumun hemen üstünden geçer). Kumdan öbek öbek **deniz çayırı** yükselir; yer yer geçidin ortasında 6–10 m boyunda **yosun ormanları** (kelp) durur ve denizaltı zaman zaman bunların arasından geçer: otlar ve yosunlar akıntıyla sallanır, gövde geçerken kenara ve aşağı eğilip arkasından yavaşça doğrulur (yalnızca görsel; çarpmaz, yavaşlatmaz). Kanyon duvarlarının dibinde sık sık **ışık yayan mercanlar** vardır (bambu mercanı, tüp mercanlar, deniz yelpazeleri; uçları soğuk camgöbeği ve yeşil ışıkla yavaşça nefes alır gibi parlar) ve yolu aydınlatır; aralarında birkaç gerçek küçük ışık kayaları ve kumu boyar. Kaya duvarları gerçek kanyon fotoğraflarındaki gibi katman katmandır: her katman biraz dışarı çıkar ya da içeri girer ve kendi tonundadır. Dışarıdaki her şeyde hafif bir PS1 titremesi vardır (köşeler kaba bir ekran ızgarasına oturur); kabinin içinde yoktur. Hiçbir bitki ya da mercan havada durmaz.

🟡 Kanyon duvarları (kullanıcı kararı): duvarlarda boşluk yoktur. Kayaların arkasında zemin dik, katman katman ve kesintisiz bir kanyon yamacı olarak yükselir ve denizaltının çıkabileceği en yüksek yerin de çok üstünde bir platoya varır; böylece hiçbir kaya arasından açık su ya da boşluk görünmez ve yukarı çıkıp yolu atlamak mümkün görünmez. Kayalar her yönden dolu görünür (hiçbir açıdan yüzü kaybolmaz).

🟡 Işıklı sarmaşıklar (kullanıcı kararı): kanyon duvarlarından ve kayalardan aşağı sarkan ince sarmaşıklarda küçük amber renkli meyveler parlar (Minecraft’taki parıldayan meyveler gibi, ama su altında); meyveler ateş böcekleri gibi kendi başlarına yavaşça yanıp söner. Aralarındaki küçük ışıklar nefes alır gibi parlar, arada bir parlayıp söner ve kayaları ve kumu hafifçe sıcak ışıkla boyar; koridorda olunduğu hissedilir. Sarmaşıklar kaya yüzeyine yapışıktır, havada durmaz.

🟡 Yol boyu canlılar (kullanıcı kararı): balık sürüleri bütün yol boyunca ~35–55 metrede bir, denizanaları ve 2–3 m’lik büyük balıklar ara ara geçitlerde de görülür. Denizaltıyla birlikte ilerleyen 3–5 m’lik büyük balıklar zaman zaman burnun önünden yandan yana geçer.

🟡 Başlangıç bölgesi dik kayalıklı bir kanyonun içindedir: iki yanda gövdeden 9–12 m uzakta yükselen duvarlar, yaklaşık 45–50 m ileride iki kaya payandasının çerçevelediği geniş bir açıklık, daha ileride üstte bir kaya rafı ve onun altına inen bir hendek, zeminde kum ve kayalar. Arkaya bakınca da kanyon sürer.

🟡 Kanyon ağı (yeni harita, kullanıcı kararı): her yol çıkışa varır; çıkmaz ve tuzak yoktur. Ağ yalnızca kuzeye doğru ilerler: hiçbir geçit güneye dönmez. Başlangıç kanyonundan sonra ilk açıklıktan (C0) üç ağız açılır: ortadaki en geniş yol dümdüz kuzeye giden ana omurgadır, iki yandaki kollar zikzak çizerek omurganın yanından gider ve aşağı yukarı her 180 metrede bir açıklıkta omurgaya geri bağlanır; en dışta iki dar dolambaçlı yol batıdaki ve doğudaki ayrı birer açıklıktan geçer. Bütün yollar kuzeydeki bekleme açıklığında (CN) birleşir; oradan tek bir koridor kuzeye gider ve giderek daralır (25 m, 21 m, sonra 18 m), en dar yerinde üstünden bir kaya kemeri geçer; koridorun sonunda kanyon biter ve denizaltı uçsuz bucaksız açık okyanusa çıkar (bkz. Çıkış). Ağ yaklaşık 570 m genişliğinde ve 1,3 km uzunluğundadır: başlangıçtan okyanusa 9 ayrı yol. Geçitler 21–29 m, açıklıkların yarıçapı 24–42 m’dir.
- Süreler (yarım hız, 3 m/s, otomatik pilotla okyanusa çıkışa kadar ölçüldü): en kısa yol (omurga) 7,4 dakika, kollardan geçenler 7,6–7,9 dakika, en dıştaki dolambaçlı yollar 8,2 dakika; en derinden giden de aynı sürede çıkar, en yükseğe çıkıp kemerlerin altından burnu indirerek geçen bir mürettebat en fazla ~9,1 dakika tuttu. Hedef: çarpma ve olaylarla birlikte hiçbir yol 10 dakikayı geçmesin (olaylarla birlikte henüz ölçülmedi). Kuzey yarı (CM2’den sonrası) süreler 7–8 dakikada kalsın diye 45 m güneye çekildi. Yolların tablosu: production/levels/ocean-map/layout.md (çıkış bölümü sonradan değişti).
- Derinlik çeşitliliği (engel değil): üç yerde geçidin üstünden bir kaya kemeri geçer (ana omurgada, batı dolambacında ve daralan çıkış koridorunda; kemerin altı başlangıç derinliğinde kulenin ~4,5 m üstündedir; en yükseğe çıkmış bir mürettebat burnu biraz indirip altından geçer). Tasarımdaki iki kum sırtı denemede kaldırıldı: en derinden giden gemi sırta dayanınca kıçı kuma gömülüp sıkışabiliyordu.
- Derinlik sınırı: denizaltı başlangıç derinliğinin en fazla 3,6 m altına iner (eskiden 8 m); böylece gövde düz kuma hiç sürtmez. Yukarı sınır 5 m kalır.
- Çıkış (kullanıcı kararı, istasyonun yerine): bir merkez ya da istasyon yoktur; tehlikeli sulardan güvenli sulara geçilir. Dar koridor iyice daralır, sonra kanyon biter ve önde sonsuz bir okyanus açılır: duvar yoktur, kum zemin yamaçla derinliğe düşer, ileride yalnızca su ve denizanaları görünür. ✅ Dar koridor bitip okyanusa ~12 m girilince denizaltı kendiliğinden ve oldukça hızlı yüzeye çıkar: dümen ve kollar artık işlemez, burun yukarı kalkar, tekne yavaşça ilerlerken saniyede ~3,5 m yükselir ve ~11 saniyede yüzeye (başlangıç derinliğinin 34 m üstü) varır. ⬜ Yüzeye vardığı anda bir cutscene başlar ve oyun orada biter (cutscene yazılımcılarda; yüzeye çıkış anında oyun bir “yüzeye çıktı” sinyali verir). Okyanusta denizaltı ~230 m yarıçaplı bir alanın içinde tutulur (sisin ötesi, görünmez).
- Minimap: ağın tepeden görünen bir haritası (yollar ve açıklıklar) ve denizaltının yeri ile yönü oyunun içinde hazırdır. 🟡 Kullanıcı kararı: dümen konsolunda DIFF şalteri ile torpido joystiği arasındaki boş alana gömülü, çerçeveli, sekizgen bir fosfor yeşili sonar ekranında gösterilir (bkz. Sonar minimap ekranı).
- Uzaktaki kayalar suyun içinden yumuşakça belirir: görüş ~85 m'ye kadar kademeli açılır ve kayalar uzakta tam arkalarındaki suyun rengine karışır (sert kenarlı koyu siluetler yok).
- 🟡 Projektörler: denizaltının önündeki iki projektörün ışığı suyun içinde de görünür; burnun önünde yumuşak, giderek sönen bir ışık konisi (~18 m) suyu aydınlatır.
- Balık sürüleri yollar boyunca, denizanaları ve büyük balıklar açıklıklarda tekrar eder. Kayalar, deniz tabanı ve kanyon duvarları denizaltıyı durdurur (bkz. Sürüş — çarpma); denizaltı ağın dışına çıkamaz; hasar henüz yoktur.

🟡 Pruvada dışarıdaki suya bakan iki projektör ve geniş, zayıf bir dolgu ışığı vardır; dümenci önündeki kaya yüzlerini bu ışıkta görür. Pruvanın altından ve kıçtan arada bir kabarcık öbekleri yükselir.

🟡 Su canlıdır ama oyunu etkilemez: denizaltının çevresinde dolaşan ve gövdeden kaçınan küçük gümüşi balık sürüleri, uzun döngülerle ağır ağır yüzen birkaç büyük balık ve soluk camgöbeği ışıkla nabız gibi parlayan denizanaları vardır. Bunlar yalnızca görseldir; çarpışmaz, ağ üzerinden eşlenmez.

🟡 Ekranda çok hafif film greni, isteğe bağlı hafif bir pikselleşme (şu an kapalı; açılınca göstergeler ve kitap okunur kalır) ve yalnızca kenarlarda belli belirsiz bir renk kayması vardır (1980'ler optiği ve low-poly görünüm hissi); kabinin okunurluğunu bozan bükme efektleri kullanılmaz.

🟡 Ön cam yansıma yapmaz; dümenci dışarıyı doğrudan görür. Camın ardındaki su hafifçe dalgalanır ve ışığı yavaşça değişir. Pruvanın önünde sürekli süzülen, yavaşça batan küçük deniz karı parçacıkları vardır; denizaltı ilerledikçe aralarından geçer. Yakındaki nesneler (dümen, eller) dalgalanmaz.

## Ses ve ortam

⬜ Denizaltının içinde, oyuncuları sürekli tedirgin eden bir derin su ortamı duyulur: derinliğin basınç uğultusu, basınç altında gerilen demirler, sıkışan ve oynayan vida ve perçinler, metalin genleşip büzülmesi. Bu sesler gerici olmalıdır.

🟡 Radyo ve sonar istasyonunun, sigorta panosunun ve geminin elektriğinin sesleri vardır (yukarıdaki bölümler); henüz kulakla denenmedi. Ortam sesi, ayak sesi ve müzik yoktur.

❓ AÇIK — Oyunda ana menü olacak mı (şu an oyun menüsüz açılır) ve müzik olacak mı; olacaksa nerede çalacağı.

## Sürüş, takip ve kısa arızalar

🟡 Denizaltı gerçekten ilerler. Hızı, direksiyonun sağındaki kademeli hız şalteri (SKOR) belirler: Dur 0, Yavaş 1,5, Yarım 3, Tam 5 m/s. Şalter bırakılınca en yakın kademeye oturur; hız yeni kademeye yavaşça (saniyede 0,6 m/s) ulaşır. Oyun Yarım (3 m/s) ile başlar. Duran denizaltı direksiyonla dönmez; dönüş hızı hızla orantılıdır.

🟡 Burun şalteri (DIFF, hız şalterinin sağında) burnu aşağı veya yukarı eğer: ileri itilince burun aşağı, geri çekilince yukarı; en fazla 10°. Burun yeni açıya yavaşça (saniyede 4°) gelir ve denizaltı burnunun baktığı yöne, o açıyla ilerler: burun yukarıdayken tırmanır, aşağıdayken dalar. Oyuncunun bakışı burunla birlikte eğilir, böylece pencereden gidilen yön görünür. Derinlik başlangıca göre 8 m aşağı ile 5 m yukarı arasında sınırlıdır (koridorun tabanının biraz üstü ile kaya çıkıntılarının altı); deniz tabanı daha yüksekte olduğu yerlerde taban durdurur. Şalter bırakıldığı yerde kalır.

🟡 Çarpma: denizaltının gövdesi kayalardan, deniz tabanından ve kanyon duvarlarından geçemez. Gövdenin hiçbir parçası (pencereler, burun, kule) kayanın içine giremez. Kayaya saniyede 1 m'den hızlı çarpınca denizaltı çarptığı yüzeyden geri teper: önden çarpınca geriye, yandan çarpınca karşı tarafa atılır ve burnu kayadan öbür yana döner (tam hızda yaklaşık 1,5–3 m). Önden çarpınca hız sıfırlanır; açılı çarpınca hızının bir kısmı kayanın boyunca kalır, böylece duvar dibinden giderken denizaltı sekerek ilerler. Geri vites olmadığı için geri tepme dönecek yer açar. Çok sığ açıyla değince (saniyede 1 m'den yavaş) kayanın boyunca sürtünerek kayar. Kayaya dayanmışken direksiyonla dönülebilir; dönüş kayaya sıkışırsa gövde kendiliğinden biraz geri kayar, böylece birkaç saniyede kurtulur. Kanyon ağının dışına çıkılamaz: duvar kayalarının arasındaki boşluklar ve başlangıcın arkası görünmez bir sınırla kapalıdır. Her yeni çarpmada kabindeki herkes gövdeden gelen boğuk bir çarpma sesi duyar ve ekranı kısa bir süre sallanır; ikisi de çarpma hızıyla güçlenir. Gövde kayaya sürtünürken ya da duvar dibinden sekerek giderken (son temastan sonra bir saniye boyunca) sarsıntı sürer ve boğuk çarpma sesleri aralıklarla tekrar eder; sürtünme ne kadar sertse o kadar sık ve güçlü. Büyük çarpma sesi, gövde kayadan bir buçuk saniye ayrılıp yeniden çarptığında tekrar çalar. Hasar ve su alma henüz yoktur.

🟡 İki şalter de direksiyon gibi tutulur: nişangâh şaltere gelince el ikonu çıkar, sol tuş basılı tutulup bakış yukarı kaldırılınca şalter ileri, aşağı indirilince geri gider. Her şalteri bir anda bir oyuncu tutar; başkası tutuyorsa el soluk görünür.

🟡 Kollar (kullanıcı kararı, PS1/retro): SKOR ve DIFF köşeli, kalın PS1 topuzlu (SKOR turuncu, DIFF sarı başlıklı), çift raylı yarıklı kutulardır. SKOR’un yanında DUR (gri), YAVAŞ (yeşil), YARIM (sarı), TAM (kırmızı) renk blokları ve kademe çentikleri; DIFF’in yanında ileride DAL (camgöbeği), ortada DÜZ, geride ÇIK (sarı) ölçeği vardır. Yazılar elektrik panosundaki etiketlerle aynı yazı tipinde ve krem boyadadır. Her kolun altındaki küçük yeşil göstergede SKOR için kademe ve gerçek hız (“YARIM 2.8”), DIFF için yön ve başlangıca göre derinlik (“DAL -1.8M”) okunur; elektrik kesikken göstergeler söner. Bir kola ya da dümene nişan alınca (ve tutarken) nişangâhın altında ne işe yaradığı yazar: “HIZ (SKOR) · ileri it: hızlan · geri çek: yavaşla”, “DERİNLİK (DIFF) · ileri it: burun aşağı, dalar · geri çek: burun yukarı, yükselir”, “DÜMEN · tut ve çevir”.

🟡 Tespit yüksekliği (kullanıcı kararı): başlangıç derinliğinin 3,5 m üstü tespit yüksekliğidir; yüzeydeki gemiler denizaltıyı duyabilir. Bu yüksekliğe çıkılınca ekranın üstünde kırmızı, yanıp sönen bir uyarı ve alarm sesi başlar ve ceza hemen gelir: hemen bir modül bozulur (önce dümen kablo arızası); 10 saniye daha yukarıda kalınırsa bir modül daha bozulur (kısa devreyle elektrik kesintisi; o da bozuksa sonarın şifresi değişip kilitlenir); 10 saniye sonra 4–5 torpido ateşlenir; hâlâ inilmezse her 10 saniyede 7–8 torpido ateşlenir. Tespit yüksekliğinin altına inilince sayaç sıfırlanır. Bu cezalar zorunlu event aralığını beklemez (mürettebatın hatasıdır). ⬜ Torpidolar henüz oyunda yok: torpido sistemi yapılınca bu yaylım sinyaline bağlanacak (şimdilik yalnızca uyarı yazısı “TORPİDO ATEŞLENDİ ×N”). Eğitim sırasında ve yüzeye çıkış sırasında tespit işlemez.

🟡 Denizaltı ilerlerken gövde hafifçe sağa-sola yalpalar ve burnu hafifçe iner-kalkar; durunca bu salınım çok azalır. Sağa dönerken sağa, sola dönerken sola doğru yatar (en fazla 6°). Oyuncunun başı yatışa karşı dik kaldığı için kabin dönüşe doğru yatıyormuş gibi görünür (burnun eğimi ise bakışa aynen yansır). Oyuncular kabinde yine düz zeminde yürür.

🟡 Konsol yerleşimi (kullanıcı çizimi), soldan sağa: üç düğmeli pano, ikişerli iki sıra halinde dört küçük gösterge, ortada direksiyon, direksiyonun hemen sağında hız (SKOR) ve burun (DIFF) şalterleri, en sağda torpido joystiği. Altta ortada kapalı kablo dolabı, sağındaki kapakta bakım kartı vardır.

🟡 Direksiyonun solundaki göstergeler canlıdır: ibreler sürekli hafifçe titrer, değer değişince gecikip yerine oturur. Üst sırada soldaki saat (üzerinde RUL yazar) hızı, sağdaki KURS pusula gibi yönü (tam tur = tam dönüş) gösterir; alt sırada METR derinliği, RUL direksiyon açısını gösterir. Hız arttıkça titreme biraz artar.
🟡 Göstergelerin titremesi sertleşti (kullanıcı kararı): ibreler daha geniş ve daha hızlı titrer.

🟡 Direksiyonun tam ortasında, göbeğin üstünde küçük bir merkez işareti vardır (koyu halka içinde fildişi nokta); direksiyonla birlikte döner ve ortayı belli eder.

🟡 Direksiyon fiziksel bir kontroldür; oturma ya da dümene geçme yoktur. Oyuncu nişangâhı direksiyonun herhangi bir yerine (jant, kollar, göbek; en fazla 2,2 m uzaktan) getirince nişangâh noktası kaybolur, yerine nişangâhla aynı keçeli kalem görünümünde (dış çizgisiz, kirli beyaz, yumuşak koyu haleli) kapalı, kavrayan bir yumruk ikonu gelir; yalnızca parmak araları ve başparmak ince koyu çizgiyle belirtilir; direksiyon tutulduğu sürece de bu ikon kalır. Sol tuşa basılı tutunca o nokta tutulur: nişangâh ortada sabit kalır, bakış fareyle her zamanki gibi döner ve direksiyon, tutulan nokta nişangâhın gösterdiği yere doğru bakacak şekilde döner (saat yönü = sağa, tersi = sola). Tuş bırakılınca direksiyon kaldığı açıda durur; kendiliğinden ortalanmaz. Direksiyon en fazla 135° döner; tam kırıldığında Yarım hızda denizaltı saniyede 10° döner (dönüş hızı direksiyon açısıyla ve hızla orantılıdır). Direksiyonu bir anda yalnızca bir oyuncu tutar; başkası tutuyorsa el ikonu soluk görünür ve tutulamaz. Tutan oyuncu uzaklaşırsa veya oyundan çıkarsa direksiyon bırakılır.

🟡 Direksiyonu tutarken de oyuncu kendi elini, kolunu ya da gövdesini hiç görmez; yalnızca direksiyonun döndüğünü görür. Diğer oyuncu direksiyonun aynı açıyla döndüğünü görür.

🟡 Dümenci yönü, hızı ve derinliği ayarlayarak kayalıkların arasından geçer (kayalar denizaltıyı durdurur; hasar henüz yoktur). Mürettebat arkadan gelen Amerikan torpidosundan manevrayla (denizaltıyı çevirip döndürerek) kaçar; karşıdan gelen tehditlere karşı kendi torpidosunu atar (bkz. Karşı torpido; torpidolar henüz oyunda yoktur).

❓ AÇIK — Eski kural: mürettebat temas ekranını ve kapaklı ön konsol düğmesini birlikte kullanarak torpidoyu patlatabilir. Düğme sahneden kaldırıldı; bu kuralın torpido joystiği yanında geçerli kalıp kalmadığına karar verilmedi.

⬜ Amerikan sonarı başlangıçta çalışmaz. İlk bulmacada oyuncular kitabın işaretini cihazdaki ayarla eşleştirir ve soğutmayı çalıştırır. Sonraki kısa bulmacalar dümen ve torpido panelini yeniden çalıştırır. Oksijen basıncının kuralları *Oksijen basınç istasyonu* bölümündedir.

## Açılış introsu

🟡 Oyun açılınca, kabine girmeden önce yaklaşık 62 saniyelik bir açılış introsu oynar. Oyunun kendi görüntüsüyle, oyunun içinde oynar (ayrı bir video dosyası değildir). Sırası:
1. **Madalya (11,8 sn):** Simsiyah ekranda özgün bir “PROJECT SILENT” madalyası belirir. Kalay rengi metaldir: perçinli dış halka, “UNITED STATES NAVY” ve “SILENT SONAR PROGRAM” yazıları, lacivert mine zemin üstünde yandan denizaltı silüeti, pruvanın önünde sönerek kesilen üç sonar yayı (“sessiz” fikri), iki yaprak dalı ve pirinç bir yıldız. Madalya bir tam tur döner ve yüzü kameraya dönünce kenarında bir parlama ve metal bir çınlama olur. Altında “PROJECT SILENT” başlığı çıkar ve fosfor yeşili ince bir çizgi dolar.
2. **Dosya ekranı (10,5 sn):** Yeşil fosfor bir ABD Donanması istihbarat veritabanı. “FILE 0417-S // PROJECT SILENT”, durum: **STOLEN**, son görülme Norfolk, iki kişi. İki şüphelinin kartı vardır; yüzleri ve adları karartılmıştır, kökenleri SSCB'dir. En altta “A> TRACE LAST CONTACT” yazılır.
3. **Harita (9,8 sn):** Kuzey Atlantik takip haritası. Norfolk'tan GIUK geçidine noktalı rota çizilir, nişangâh son temasa kilitlenir, “LAST CONTACT” kutusu açılır ve tahmini rota Severomorsk'a (Sovyet suları) uzanır.
4. **Dalış (8,8 sn):** Dışarıdan denizaltı. Kamera pruvanın önünden, projektörlerin ışığında başlar, kanyonun içinde gövdenin yanından kuleye doğru süzülür.
5. **Kabin (10 sn):** İçeride, kıçtan bakılır. İki ajan arkadan görünür: biri dümende, biri sonar ekranlarının başındadır. Sonunda tavan lambaları titrer.
6. **Sonar açılıyor (6,5 sn):** Tüp ısınır, açılış satırları akar, “U.S. NAVY · SILENT SONAR SYSTEM” yazısı çıkar. Dairesel tarama, kıçtan yaklaşan üç teması gösterir (görsel anlatım; yeni bir mekanik değildir).
7. **Başlık (5 sn):** Siyah zeminde “UNDER PRESSURE”.

🟡 Seslendirme (kullanıcı kararı): intro boyunca bir Sovyet irtibat ajanı telsizden mürettebata durumu anlatır. Ses Rusça, altyazı Türkçedir; replikler sahnelere göre 11 ayrı parçadır (madalya: Project Silent nedir; dosya: çalındı, Norfolk'ta fark edildiniz; harita: donanma arıyor, rota Severomorsk; dalış: derinde ve sessiz kalın; kabin: cihaz huysuz — enerji, soğutma, güvenlik; tekne arıza verecek, birlikte kalın; sonar: arkanızdalar; başlık: iyi şanslar, vatan bekliyor). Metin `Assets/Audio/Intro/Voice/VOICE_LINES.md` dosyasındadır; kayıtlar kullanıcının (MiniMax). Her replik kendi sahnesinin belli bir anında başlar ve çalarken ekranın altında, alt siyah bandın üstünde Türkçe altyazısı görünür; introyu atlamak sesi ve altyazıyı da söndürür. Sahne süreleri replikler sığacak şekilde uzatıldı (intro ~49 sn'den ~62 sn'ye).

🟡 Space, Enter ya da Esc introyu atlar (kısa bir karartma ile). Sağ altta “SPACE - SKIP” yazar. Intro her açılışta bir kez oynar; oksijen patlamasından sonraki yeniden başlamada tekrar oynamaz. Intro bitene kadar oyun başlamaz: oksijen, zorunlu olaylar ve oyuncunun doğuşu introdan sonra başlar. Intro sırasında bir arkadaşın odasına katılan oyuncunun introsu, kabine girdiği anda kapanır. Ekran yazıları VT323, madalya ve oyun başlığı sade, geniş harf aralıklı beyaz harflerdir. Sesler kodla üretilir: derin gövde uğultusu, madalya çınlaması, terminal tıkırtıları, tüp vızıltısı, sonar ping'i, başlık vuruşu. Ses ve görüntü henüz oyuncularla denenmedi.

## Başlangıç eğitimi (telsizdeki ses)

🟡 Intro bittikten ve iki oyuncu da kabine girdikten birkaç saniye sonra kabinin ışıkları elektrik kesilmiş gibi koyulaşır (kapkaranlık değil). Normal elektrik kesintisinde yanık kalan lambalar da eğitim boyunca söner: dümen kablo dolabının lambası ile dümendeki durum ışığı (yalnızca kablo dersinde yanar, çünkü lamba rengi bulmacanın kendisidir) ve sigorta panosunun küçük lambaları (yalnızca sigorta dersinde yanar); eğitim bitince eski hâllerine döner. Açılış konuşması sırasında hiçbir yere spot düşmez, kabin karanlıktır; spotlar ilk dersle başlar. Eğitim süresince denizaltı yerinde durur (hız kolu ayarlanabilir ama tekne ilerlemez, dönmez, derinlik değiştirmez); eğitim bitince hız kolunun gösterdiği hıza çıkarak yola koyulur. Sonar masasının üstündeki telsiz (şimdilik yer tutucu bir küp; sonra telsiz modeli gelecek) titreyerek konuşmaya başlar; ses boğuk ve hafif cızırtılı bir telsiz sesidir, ekranın altında Türkçe altyazısı görünür. Konuşan, mürettebatı yola çıkmadan önce sınayan merkezdeki yoldaştır ve iki oyuncuya birlikte hitap eder.

🟡 Bulmacalar sırayla, birer kez tetiklenir: telsiz ayarı (iki düğme ve yön tuşu, mors sinyali gelene kadar; spot telsizde), mors kodu (kelimeyi duvardaki tebeşir tablosuyla çözüp sonarın klavyesine yazmak; spotlar aynı anda telsizde, soldaki sonar ekranı ve klavyede ve sağdaki mors tablosunda), dümen kablo dolabı (spot dolapta ve kabloların sağındaki bilgi kâğıdında), sigorta kutusu (elektrik gerçekten kesilir), oksijen (iki kişilik boşaltma, basınç yüzde 62'den başlar). O an hangi bulmaca öğretiliyorsa yalnızca onun parçalarına tavandan sıcak spot ışıkları düşer. Periskopun oynanışı olmadığı için eğitimde yoktur.

🟡 Her bulmacada telsiz önce görevi anlatır (hafifçe hikâyeye bağlayarak). Oyuncular 20 saniye içinde çözemezse ya da yanlış bir şey yaparsa (yanlış kod, yanlış kablo, yanlış sigorta, pompayı erken bırakmak) ses bir ipucu verir. Üç ipucu vardır: her biri öncekinden daha sert bir azarlamayla ve daha çok şey söyleyerek gelir; üçüncüsü bıkmış bir şekilde her şeyi adım adım anlatır. Üçüncüden sonra başka ipucu gelmez.

🟡 Eğitim boyunca güvenlik: zorunlu olayların kendi zamanlayıcıları bekler (elektrik kesintisi, kablo arızası, kod değişimi kendiliğinden başlamaz), dümen kablolarında ikinci yanlış kısa devre yapmaz (normal yanlış sayılır), oksijen basıncı tehlikeli bölgeye çıkmaz.

🟡 Bütün bulmacalar çözülünce ses "sanırım sinyal bozucu kullanıyorlar, buradan sonra yalnızsınız yoldaşlar" der, telsiz cızırtıyla kesilir ve kabinin ışıkları geri gelir. Zorunlu olaylar bundan sonra normal zamanlayıcılarıyla başlar (ilki en az 60 sn sonra).

⬜ Kullanıcı kararı: eğitimin sonunda (ya da dümen dersinde) telsiz pusula hilesini söyler. Önerilen replik: “Yolunuzu kaybederseniz sonar ekranının kenarındaki lambalara bakın. K yanında yeşil yanıyorsa kuzeye gidiyorsunuz, doğru. Sarı yanan harf hangi yöne dönmeniz gerektiğini söyler. Kırmızı G yanıyorsa geri dönüyorsunuz demektir. Unutmayın: hep kuzeye.” El kitabına da aynı not girer: “Hep kuzey. Sonar çerçevesinde K yeşil = doğru; sarı harf = o yöne dön; kırmızı G = ters yön.” (Henüz eklenmedi: ses kaydı ve eğitim sırası programcılara/ekibe.)

🧪 Repliklerin metni Assets/Audio/Tutorial/Voice/TUTORIAL_LINES.md dosyasındadır (22 replik). Şimdiki sesler Windows'un Türkçe metin okuma sesiyle (Tolga) üretilmiş yer tutuculardır; ekip aynı adlarla kendi kayıtlarını koyacak. Geliştirme sürümünde tek oyuncuyla 6 saniye sonra başlar (test için).

## Oyuncular ve bağlantı

🟡 Oyun iki kişiliktir ve menüsüzdür: oyun açılınca açılış introsu oynar (yukarıda), ardından oyuncu doğrudan kabine girer ve kendi denizaltısının sahibi (host) olur. Arkadaşını Steam üzerinden davet eder; şimdilik Valve'ın test uygulaması Spacewar (480) kullanılır, bu yüzden arkadaş daveti kabul etmeden önce oyunu açmış olmalıdır. Daveti kabul eden oyuncu kendi kabininden çıkar ve arkadaşının kabinine katılır. Bağlantı koparsa kendi kabinine geri döner. Kabin en fazla iki kişiliktir.

🟡 F2 tuşu Steam arkadaş listesini açar; listeden DAVET ile çağrı gönderilir. Steam katmanı (Shift+Tab) açıksa oradan da davet edilebilir. Ekranın sol üstündeki küçük satır Steam adını ve bağlantı durumunu gösterir.

🟡 Oyuncular birinci şahıs bakışla kabinde yürür: WASD ile yürür, fare ile bakar. Shift basılı tutulursa koşar (yürüme 2 m/s, koşma 4 m/s); koşarken aynı yürüme animasyonu iki kat hızlı oynar. Zıplama yoktur. Esc imleci serbest bırakır, tıklayınca bakış geri gelir. Host sonarın yanında başlar, arkadaşı kural kitabının yanında.

🟡 Çömelme: Ctrl basılı tutulunca oyuncu çömelir (göz hizası ~0,7 m iner, yürüme 1 m/s'ye düşer, koşulamaz); bırakınca kalkar. Diğer oyuncu onu dizleri bükülmüş, ayakları yerde, gövdesi hafif öne eğik olarak çömelmiş görür.

🟡 Karakter gölgesi: her karakter (oyuncular ve introdaki denizaltıcılar) yalnızca bir ışıktan gölge düşürür: o an onu en güçlü aydınlatan gölgeli ışıktan (genelde en yakın tavan lambası). Lamba sönerse sıradaki en güçlü ışığa geçer; iki lamba arasında gölge ileri geri zıplamaz. Karakter yine bütün ışıklarla aydınlanır, yalnızca gölge tektir.

🟡 Yakınlaştırma: sağ fare tuşu basılı tutulunca görüş daralır (yaklaşık 2,4 kat yakınlaşma), uzaktaki şeyler daha iyi görünür; yakınlaştırılmışken fare daha yavaş döner.

🟡 Oyuncu birinci şahısta hiçbir uzvunu görmez (kol, el, gövde yok; dümen tutarken de). Gövdesinin gölgesi yine düşer. Ekranın ortasında büyükçe, keçeli kalemle çizilmiş gibi kenarları hafif düzensiz, kirli beyaz, düz yuvarlak bir nişangâh vardır; tutulabilir bir şeye bakınca nokta yerini el ikonuna bırakır; el ikonu dış çizgisiz, sarı, kavrayan bir yumruktur; parmak araları sarının biraz koyu tonuyla çizilidir. Nişangâh her zaman ekranın ortasındadır. Diğer oyuncuyu ise tam vücut, yürüme ve durma animasyonlarıyla görür; diğer oyuncunun başı ve göğsü baktığı yöne döner.

✅ Oyuncu karakteri, referanstaki gibi yıpranmış zeytin-haki tulum ve koyu camlı bir gaz maskesi giyen kukuletalı bir Sovyet denizaltıcısıdır. Ekipmanında şu ayrıntılar görülür: göğüste boğumlu maske hortumu, kayışlar, sırtta çanta, lastik eldiven ve botlar, sol kolda kırmızı yıldız. Durma ve yürüme animasyonları bu karaktere özeldir; yürüyüş adımı 2 m/s yürüme hızına göre ayarlıdır.

## Değişiklik geçmişi

- 2026-11-27 — SefaSelim (Claude Code) — boş GDD iskeleti oluşturuldu.
- 2026-11-27 22:50 (UTC+3) — Codex — Onaylanan kabin görünümü, dümencinin ön camı, analog temas ekranı ve istasyonların oyuncu kuralları kaydedildi. İlk kabin modeli hazırlandı.
- 2026-11-27 23:17 (UTC+3) — SefaSelim (Claude Code) — Kabin ışığının Blender renderına (Kabin.png) göre ayarlanması ve camın dışının koyu su rengi olması kaydedildi.
- 2026-11-27 23:30 (UTC+3) — SefaSelim (Claude Code) — Su altı ortamı kaydedildi: koyu mor-bordo derin su, yukarıda soluk yüzey ışığı ve kayan dalga lekeleri, 8–50 m görüş sisi. Camın dışındaki camgöbeği su rengi yerine bu ortam geçti.
- 2026-11-28 00:46 (UTC+3) — SefaSelim (Claude Code) — Ön camın yansıması kaldırıldı; camın ardındaki suya hafif dalgalanma, yavaş ışık değişimi ve pruvanın önüne deniz karı parçacıkları eklendi.
- 2026-11-28 01:35 (UTC+3) — SefaSelim (Claude Code) — Kullanıcı kararıyla su PLAN.md'deki koyu mavi-yeşile döndü (mor-bordonun yerine); sis 12–70 m. Başlangıç kanyonu, deniz tabanı, pruva projektörleri, kabarcıklar, balık sürüleri, büyük balıklar, denizanaları ve hafif VolFx gren/renk kayması eklendi (yalnızca çevre, oyun kuralı yok).
- 2026-11-28 01:59 (UTC+3) — Claude Code (Mahmut Berk Yaman) — Oynanış döngüsü kaydedildi: iki kişi eş zamanlı, kontrol kılavuzu, modüller arasında koşturma, bulmacayla sistem kilidi açma, eş zamanlı bulmacalar, en fazla 6–8 dk. Sonar frekansı ve oksijen patlaması örnek fikir olarak açık bırakıldı.
- 2026-11-28 02:05 (UTC+3) — SefaSelim (Claude Code) — Kullanıcı isteğiyle ekrana hafif pikselleşme eklendi.
- 2026-11-28 02:20 (UTC+3) — SefaSelim (Unity Editor) + Claude Code — Pikselleşme kullanıcı tarafından kapatıldı (güç 0.99 olarak bırakıldı).
- 2026-11-28 02:25 (UTC+3) — Claude Code (Mahmut Berk Yaman) — Radyo ve sonar modülünün ana akışı kaydedildi: radyoda frekans, mors/kelime ile Amerikan sonarına giriş, torpidoların canlı konumu, 2 dakikada bir yenileme. Ayrıntılar açık.
- 2026-11-28 02:29 (UTC+3) — Turan (Claude Code) — İki oyunculu bağlantı (menüsüz, açılışta kabinde host, Steam 480 arkadaş daveti, F2 davet listesi), birinci şahıs yürüme/bakış ve kendi kolların/diğer oyuncunun tam vücudu kaydedildi.
- 2026-11-28 02:54 (UTC+3) — Claude Code (Mahmut Berk Yaman) — Bulmacalar tek kişilik ve çok basit; radyo ve sonar yan yana: sonar aralık ve yön verir, radyo ayarlanır, kod klavyeden veya gemi klavyesinden girilir. Mors yerine sonar ekranındaki kod geçti. İstasyon modeli eklendi.
- 2026-11-28 03:00 (UTC+3) — Claude Code (Mahmut Berk Yaman) — Radyo düğmelerinin kadranı: soldaki 0–100, sağdaki 100–200; MIN/MAKS etiketleri kaldırıldı.
- 2026-11-28 03:22 (UTC+3) — Claude Code (Mahmut Berk Yaman) — Kullanıcının sahnede yaptığı dümen ve dinleme istasyonu düzenlemeleri kaydedildi; kaldırılan kontrollerin kuralları açık soru olarak yazıldı.
- 2026-11-28 04:31 (UTC+3) — Claude Code (Mahmut Berk Yaman) — Sigorta kutusu kaydedildi: 4×5 beyaz buton, altlarında karışık 10 sayı ve 10 harf; model eklendi, mekanik açık.
- 2026-11-28 04:48 (UTC+3) — SefaSelim (Claude Code, Codex'in yarım işiyle) — Oyuncu karakteri koruyucu tulumlu, gaz maskeli denizaltıcıyla değiştirildi; durma ve yürüme animasyonları yenilendi. Ağ altyapısı aynı.
- 2026-11-28 05:03 (UTC+3) — Turan (Claude Code) — Radyo ve sonar modülü çalışır hale geldi ve kullanıcı kararlarıyla değişti: sol düğme frekansın tam sayısı (0–100), sağ düğme noktadan sonrası (0–200, kadran 0–200 yapıldı); yön tuşundan sonra radyo ekranında sağdan sola akan sesli mors; tebeşirle çizilmiş mors tablosu duvarda; ilk kelime SOLARK, sonrakiler 5 kelimelik havuzdan rastgele; sistem yalnız sonar açıkken sayılan 4 dakikada bir değişir (2 dakikanın yerine). Aralık ve kod kelimesi açık soruları kapandı; nişangâh ve yazı modu eklendi.
- 2026-11-28 05:06 (UTC+3) — Claude Code (Mahmut Berk Yaman) — Sigorta kutusu baştan tanımlandı (önceki 20 butonlu taslağın yerine): kapaklı pano, iç yüzde renk–harf notu, 5 renk lambası, Z/S/A/F × 1–5 etiketli 20 sigorta, elektrik kesintisi kuralı; yeni model ve hafif ışık eklendi.
- 2026-11-28 05:23 (UTC+3) — Turan (Claude Code) — Kullanıcı geri bildirimi: sonar açıkken geri sayım yerine açık kilit ve “U.S. NAVY · SILENT SONAR SYSTEM”; mors harf arası 4’ten 12 birime (kelime sonu 24); ekran yazıları VT323, tebeşir ve kadran PT Mono; yön tuşlarının klik sesi daha tok ve yüksek.
- 2026-11-28 05:25 (UTC+3) — SefaSelim (Claude Code) — Kullanıcı kararı: kollar her zaman ekranda ve yürürken sallanır (açık soru kapandı); Shift ile koşma eklendi (4 m/s, yürüme animasyonu 2 kat hızlı).
- 2026-11-28 05:38 (UTC+3) — Turan (Claude Code) — Kullanıcı geri bildirimi: ekranlar eski monokrom bilgisayar ekranı görünümüne geçti (gri-yeşil zemin, koyu yazı, kesikli ayraçlar, “A>” istemi); tebeşir tablosu Caveat Brush; açık kilit simgesi düzeltildi ve ortalandı. İki oyunculu senkron 🟡 (denenmedi).
- 2026-11-28 05:42 (UTC+3) — Claude Code (Mahmut Berk Yaman) — Dümen elektriği kablo bulmacası kaydedildi (durum lambası, 4 LED, 4 kablo, 4 şekil yuvası, not kâğıdı, dört sabit çözüm) ve modeli eklendi; sigorta kapağı yarı saydam oldu, not bantla asıldı, şalterler küçüldü.
- 2026-11-28 05:49 (UTC+3) — Turan (Claude Code) — Kullanıcı isteği: ekran zemini koyu yeşil (yazı açık yeşil), tebeşir tablosundan “MORS” başlığı ve “kısa / uzun” açıklaması kaldırıldı, açık kilit simgesi pikselli (LCD noktaları) yapıldı.
- 2026-11-28 05:55 (UTC+3) — Turan (Claude Code) — Kullanıcı kararı: şifre yalnızca oyundaki klavyeye fareyle tıklanarak yazılır; gerçek klavyeyle yazma ve yazı modu kaldırıldı (W A S D artık şifreye harf yazmaz, yürüme hiç kilitlenmez).
- 2026-11-28 06:07 (UTC+3) — SefaSelim (Claude Code) — Kullanıcı kararı: birinci şahısta uzuvlar tamamen kaldırıldı, ortada keçeli kalem görünümlü yuvarlak nişangâh; denizaltı sabit 3 m/s ilerler, E ile dümene geçilip fareyle sağa-sola dönülür; dümende yalnızca eller direksiyonda görünür, diğer oyuncu tam vücudu aynı tutuşla görür; kanyon ileriye ~1,3 km uzatıldı. Koşma kalır. Kaya çarpışması henüz yok.
- 2026-11-28 06:11 (UTC+3) — Claude Code (Mahmut Berk Yaman) — Kabloların fizik tabanlı davranışı kural olarak yazıldı; sigorta panosu ve kablo dolabı 1980’ler gemi dokusunda (paslı, soluk) yeniden modellendi, dolap derinleşti.
- 2026-11-28 06:15 (UTC+3) — SefaSelim (Claude Code) — Kullanıcı kararı: direksiyondaki eller ve E ile dümene geçme (oturma) kaldırıldı. Direksiyon herhangi bir yerinden sol tıkla basılı tutulup sürüklenir; tutulan nokta fare imlecine doğru döner. Oyuncu hiçbir vücut parçasını görmez.
- 2026-11-28 06:23 (UTC+3) — SefaSelim (Claude Code) — Kullanıcı kararı: direksiyon tutulurken nişangâh ortada kalır, ekran (bakış) fareyle döner; direksiyon nişangâhın gösterdiği yere doğru döner.
- 2026-11-28 06:32 (UTC+3) — SefaSelim (Claude Code) — Kullanıcı kararı: direksiyona bakınca yazı yerine nişangâhın altında el ikonu çıkar (başkası tutuyorsa soluk).
- 2026-11-28 06:35 (UTC+3) — SefaSelim (Claude Code) — Kullanıcı kararı: el ikonu açık el yerine kalın çizgili, kavrayan bir yumruk ikonu oldu (kullanıcının verdiği örnek tarzında).
- 2026-11-28 06:38 (UTC+3) — SefaSelim (Claude Code) — Kullanıcı kararı: direksiyona bakınca nişangâh noktası kaybolur, yerine el ikonu gelir (tutarken de kalır); el ikonunun içi beyaz dolu.
- 2026-11-28 06:40 (UTC+3) — SefaSelim (Claude Code) — Kullanıcı kararı: el ikonunun dış çizgisi kaldırıldı; dış görünüşü nişangâh noktasıyla aynı (kirli beyaz keçeli kalem, yumuşak koyu hale).
- 2026-11-28 07:04 (UTC+3) — SefaSelim (Claude Code) — Kullanıcı kararları: ilerlerken hafif yalpalama ve dönüşe doğru yatma; direksiyonun yanındaki göstergeler değerlerine göre titreyerek oynar (en soldaki saat hızı gösterir); direksiyonun sağına iki şalter: kademeli hız (Dur/Yavaş/Yarım/Tam = 0/1,5/3/5 m/s) ve burun (±10°, derinlik −8…+3 m). Sahnedeki eski derinlik kolu sorusu (❓ AÇIK) yalnızca bu kadarıyla netleşti; torpido ve arıza kontrolleri açık kalır.
- 2026-11-28 07:08 (UTC+3) — Turan (Claude Code) — Kullanıcı kararıyla sigorta kutusu çalışır hale geldi: modül hatası yerine yaklaşık 4 dakikada bir (± 30 sn) elektrik kesintisi eventi; lambalar rastgele yerlerde yanar; kapak tıklayarak açılır, şalter sol tıkla indirilir; doğru şalter aşağıda kalır ve elektriği getirir, yanlış şalter cızırtıyla elektriği bir an getirip götürür ve bulmacayı yeniler; süre sınırı yok; kesintide yalnız ışıklar söner, radyo/sonar çalışır; elektrik uğultusu ve kamera tepmesi eklendi. Yeni genel kural “Zorunlu eventler”: bir zorunlu event başladıktan sonra en az 1 dakika başka biri başlayamaz (sonar şifre değişimi de dahil). Sigorta kutusunun açık soruları kapandı (etiket karışması açık kaldı).
- 2026-11-28 07:53 (UTC+3) — SefaSelim (Claude Code) — Kullanıcı kararları: denizaltı burnunun baktığı yöne gider (burun yukarı = tırmanır); kayalar ve deniz tabanı gövdeyi durdurur; çarpınca tüm oyuncular boğuk bir çarpma sesi duyar ve ekranları sallanır. Derinlik sınırı −8…+3 m'den taban…+15 m'ye genişletildi; bakış burnun eğimini artık sönümlemiyor.
- 2026-11-28 08:31 (UTC+3) — SefaSelim (Claude Code) — Kullanıcı kararları: derinlik sınırı daraltıldı (−8…+5 m); denizaltı kanyonun dışına çıkamaz (duvar boşlukları, başlangıcın arkası ve koridor sonu kapalı); gövde kayaların içine asla girmez; sert çarpmada hafif geri tepme (geri vites yerine sıkışmayı önler).
- 2026-11-28 09:42 (UTC+3) — Turan (Claude Code) — Kullanıcı kararı: elektrik kesilince radyo ve sonar da kapanır (ekranlar tüp gibi söner, ses ve mors kesilir, kontroller çalışmaz), elektrik gelince ekranlar ısınarak açılır ve kaldığı yerden devam eder; sonar açık süresi kesintide işlemez, mors baştan başlar. (Önceki “yalnız ışıklar söner” kararının yerine.)
- 2026-11-28 09:50 (UTC+3) — Turan (Claude Code) — Kullanıcı isteği: elektrik kesikken tebeşir mors tablosu ve kadran rakamları da kararır (~%30), denizden gelen ışık ve dış projektörler kısılır (~%40); tamamen kararmaz.
- 2026-11-28 10:02 (UTC+3) — Turan (Claude Code) — Kullanıcı isteği: sigorta kapağı notu, sonar notu ve kablo dolabı kartındaki el yazıları tebeşir tablosuyla aynı Caveat Brush yazı tipine geçti; kablo dolabı ve kartın renkleri (LED, renk kutuları, kablolar, şekil dolguları, kâğıt) koyu, soluk Sovyet tonlarına çekildi.
- 2026-11-28 10:11 (UTC+3) — SefaSelim (Claude Code) — Kullanıcı kararları: harita, kullanıcının çizimine göre birbirine bağlanan çok yollu bir kanyon labirentine dönüştü (5 açıklık, 3 çıkmaz, sağ üstte tek doğru yer: istasyon; kurtulma sistemi henüz yok, ❓ AÇIK); minimap kuruldu ama gösterilmiyor (yeri ❓ AÇIK); duvar dibinden giderken sarsıntı ve çarpma sesi sürer; yandan çarpınca karşı tarafa atar.
- 2026-11-28 10:28 (UTC+3) — Claude Code (Mahmut Berk Yaman) — Kullanıcı kararı: gerici su altı ortam sesleri (basınç uğultusu, gerilen metal, sıkışan vidalar, genleşme ve büzülme) kaydedildi; ana menü ve müzik açık soru olarak yazıldı.
- 2026-11-28 10:29 (UTC+3) — SefaSelim (Claude Code) — Kullanıcı kararları: uzaktaki kayalar yumuşakça ve daha erken belirsin (görüş 70 → 85 m, sis suyun rengine karışır); kayaların arası biraz açılsın, harita aynı kalsın (geçitler +5 m, açıklıklar +2 m yarıçap).
- 2026-11-28 10:44 (UTC+3) — Claude Code (Mahmut Berk Yaman) — Kullanıcı kararı: oksijen basınç istasyonu tanımlandı (tek ortak basınç, kademeli 110 sn dolum, %75’te alarm, iki oyuncunun pompayı basılı tutarak 3–7 sn’de boşaltması, %100’de patlama ve baştan başlama, yeşil/sarı/kırmızı bar, şişen ve ısınmış demir rengine dönen tüpler, zorunlu event kuralından muaf); eski “90 saniyede bir kol tutma” kuralının yerine geçti. İstasyonun modeli yenilendi.
- 2026-11-28 11:04 (UTC+3) — Turan (Claude Code) — Kullanıcı kararı: kablo dolabındaki geometrik şekiller askerî simgelerle değişti (üçgen → künye, kare → madalya, yıldız → yıldız, beşgen → asker botu); kartta eski basılı form görünümü, yuvalarda pirinç kabartma rozet. Renk tablosu ve kurallar aynı.
- 2026-11-28 11:04 (UTC+3) — Claude Code (Mahmut Berk Yaman) — Kullanıcı kararı: oksijen alarmı tavandan ve istasyon üstünden alınıp panelin sağ ve sol üst köşesine taşındı; duruma göre sarı (%75’ten) ve kırmızı (%90’dan) siren lambaları (sarının %90’da sönmesi açık soru). Pompa kolları yeniden tasarlandı. Tavan lambası kalktığı için “kıça ikinci lamba” açık sorusu düştü.
- 2026-11-28 11:37 (UTC+3) — Claude Code (Mahmut Berk Yaman) — Kullanıcı kararı: oksijen tüplerindeki yana bakan tahliye ağızları kaldırıldı; basınç vanaların yanından çıkar.
- 2026-11-28 11:43 (UTC+3) — Claude Code (Mahmut Berk Yaman) — Kullanıcı kararı: oksijen alarmında %90’da kırmızı lambalar yanınca sarı lambalar söner.
- 2026-11-28 12:11 (UTC+3) — Turan (Claude Code) — Kullanıcı kararı: dümen kablo bulmacası çalışır hale geldi. İlk arıza ~2. dakikada, sonrakiler tamirden ~6 dk sonra (zorunlu event); LED tamamen rastgele; yanlış kablo simgesini kırmızı yakar, 2 sn sonra fişler fırlar ve yeni LED yanar; ikinci hata kısa devre (kıvılcım, ses, sarsıntı, “KISA DEVRE” yazısı) ve elektrik kesintisi, 4 dk elektrik sayacı tamirden sonra baştan sayar; arıza yeni LED ile sürer. Fişler serbest nişangâhla basılı tutup sürüklenir; elektrik yokken tutulamaz. Süre sınırı, direksiyon davranışı ve kapak açık kaldı. Zorunlu eventlere kısa devre istisnası yazıldı (kesinti 1 dakikayı beklemez).
- 2026-11-28 12:19 (UTC+3) — Claude Code (Mahmut Berk Yaman) — Kullanıcı kararı: periskop eklendi. Su altında, kesinti ve rota bulmada yardımcı; normalde baş hizasının üstünde, nişangâhla bakınca hafifçe iner ve E ister; E ile göz hizasına iner, oyuncu gözünü dayayıp kollardan tutar; yürüme kilitli, fareyle 360°, ön de görülür; kıça bakınca pervanenin dönüşü görünür; E ya da Esc ile çıkılır; diğer oyuncu kullanan oyuncuyu ve periskopun dönüşünü görür. Dürbün görüntüsü sonra eklenecek. İç periskop modeli eklendi, dış başı dönebilir yapıldı.
- 2026-11-28 13:01 (UTC+3) — Claude Code (Mahmut Berk Yaman) — Kullanıcı isteği: iç periskop kıç bölmeye, tavan lambası ile geçit kapısı arasında tavanın ortasına taşındı (yükseklikler aynı).
- 2026-11-28 13:30 (UTC+3) — Turan (Claude Code) — Kullanıcı kararları: elektrik kesikken basınç barı aküden yanar; tek oyuncunun kolu hiç inmez ve ikinci oyuncu gerektiği uyarısı çıkar; sürekli dolan basınç sistemi kullanılır (eski ~90 sn alarm kuralı kalktı); %100’de “OKSİJEN BİTTİ” yazısı ve oyun baştan başlar. Oksijen istasyonu kodlandı (dolum, iki kişilik boşaltma, bar, ibre, şişme, kızarma, siren, buhar, patlama, yeniden başlama); sahneye kurulup denenmedi. Açık soru kapandı.
- 2026-11-28 10:53 (UTC+3) — SefaSelim (Claude Code) — Birleştirme (v0.13-merge = v0.8-helm-drive + v0.12-oxygen-station). Kullanıcı kararı: nişangâh ve el ikonu v0.8'deki gibi; istasyonlarda (telsiz-sonar, sigorta panosu, kablo dolabı, oksijen pompaları) eski yeşil halka ve nokta kalktı, bir kontrolün üstüne gelince nokta yerine el ikonu çıkar; istasyonların nişangâh altındaki adları, ipuçları ve kırmızı uyarıları v0.12'deki gibi kalır. Diğer her şey iki daldaki haliyle birleşti.
- 2026-11-28 11:23 (UTC+3) — SefaSelim (Claude Code) — Kullanıcı kararları: çevreye hafif parlayan mercanlar ve geçerken savrulan yosunlar; projektör ışığı suda görünür; el ikonu nişangâh boyutuna küçüldü; telsiz düğmesi tutulup çevrilirken el yerine iki yönlü ok (ortada halka) çıkar; Ctrl ile çömelme (daha derin, diğer oyuncu çömelmiş görür; eski C test kısayolu kalktı); sağ tıkla yakınlaştırma; göstergeler daha sert titrer; direksiyonun ortasında merkez işareti; OKSİJEN BİTTİ yazısı kırmızı görünür.
- 2026-11-28 11:32 (UTC+3) — SefaSelim (Claude Code) — Kullanıcı kararı: mercanlar ve yosunlar kaldırıldı (kanyonda artık yok).
- 2026-11-28 11:43 (UTC+3) — SefaSelim (Claude Code) — Birleştirme: v0.14-intro (açılış introsu) v0.13-merge'e katıldı; iki daldaki her şey korundu.
- 2026-11-28 11:54 (UTC+3) — SefaSelim (Claude Code) — Kullanıcı kararı: açılış introsunun kabin sahnesindeki iki ajan, oyuncuların şimdiki karakteri (tulumlu, gaz maskeli denizaltıcı) ile değiştirildi.
- 2026-11-28 12:04 (UTC+3) — SefaSelim (Claude Code) — Kullanıcı kararı: introya Rusça anlatıcı (Sovyet irtibat ajanı) ve Türkçe altyazı gelecek; 11 replik yazıldı, kayıtlar kullanıcıdan; sistem sonra planlanacak.
- 2026-11-28 12:25 (UTC+3) — SefaSelim (Claude Code) — Intro seslendirildi: kullanıcının 11 Rusça kaydı sahnelere yerleşti, Türkçe altyazı eklendi; sahneler kayıtlara göre uzadı (intro ~62 sn).
- 2026-11-28 13:30 (UTC+3) — SefaSelim (Claude Code) — Kullanıcı kararı: başlangıç eğitimi. Karanlık kabin, masadaki telsizden boğuk ses, bulmacalar sırayla (sonar, kablo, sigorta, oksijen) ve sadece o bulmacaya spot ışığı; 20 sn ya da yanlışta giderek sertleşen 3 ipucu; sonda sinyal bozucu, telsiz kesilir, ışıklar gelir. Sesler şimdilik yer tutucu (Türkçe TTS).
- 2026-11-28 14:03 (UTC+3) — SefaSelim (Claude Code) — Kullanıcı kararı: eğitimde telsiz ayarı ve mors kodu iki ayrı ders oldu (ayrı metinler); mors dersinde soldaki sonar ekranı ile sağdaki mors tablosu da aydınlanır.
- 2026-11-28 14:07 (UTC+3) — SefaSelim (Claude Code) — Kullanıcı kararı: mors dersinde telsizin ışığı da açık kalır (üç yere aynı anda spot).
- 2026-11-28 14:07 (UTC+3) — SefaSelim (Claude Code) — Kullanıcı kararı: eğitim replikleri kısaltıldı; ses kısa, öz ve sert konuşur.
- 2026-11-28 14:25 (UTC+3) — Turan (Claude Code) — Kullanıcı kararı: oyun, Unity içinde oynayan ve atlanabilen bir açılış introsuyla açılır (AI videosu yerine; liman sahnesi yok). Sıra: dönen özgün “PROJECT SILENT” madalyası, yeşil fosfor dosya ve harita ekranları, dışarıdan dalış, kabinde iki ajan, sonarın açılışı, “UNDER PRESSURE” başlığı. Space/Enter/Esc atlar; açılışta bir kez oynar; oyun intro bitince başlar. Menü/müzik sorusu açık kaldı.
- 2026-11-28 15:18 (UTC+3) — Turan (Claude Code) — Kullanıcı kararları: periskopa aynı anda tek oyuncu bakar, diğerine “DOLU” yazar; elektrik kesintisi periskopu ve görüntüyü etkilemez. Periskop çalışır hale geldi: nişan alınca 10 cm iner ve E ister, E ile göz hizasına iner, oyuncu merceğe geçer, fareyle 360° döner, E / Esc ile çıkılır; görüntü dış başından, sabit ~22° aşağı eğik; diğer oyuncu gözü mercekte, elleri kollarda görür; pervane hızla döner. İki açık soru kapandı.
- 2026-11-28 15:38 (UTC+3) — Turan (Claude Code) — Kullanıcı kararı: kesintide periskop için ayrıca bir şey yapılmaz; dışarıdaki ışık her zamanki gibi kısılır ve periskop görüntüsü de kararır (görüntüyü parlak tutma denemesi geri alındı). Açık soru kapandı; 22° eğik görüntü önerisi açık kaldı.
- 2026-11-28 15:50 (UTC+3) — Claude Code (Mahmut Berk Yaman) — Kullanıcı kararları: karşıdan gelen tehditlere karşı joystikle torpido ateşlenip yönlendirilecek, radarla bağlantılı olacak (arkadan gelenlerden manevrayla kaçılır); konsol yerleşimi değişti (dört küçük gösterge 2×2 solda, hız ve burun şalterleri direksiyonun yanında, en sağda torpido joystiği modeli); kablo dolabı koyu yarı saydam camlı kapakla kapatıldı. Mekanik henüz yok.
- 2026-11-28 16:22 (UTC+3) — Claude Code (Mahmut Berk Yaman) — Kullanıcı isteği: joystiğin üstüne torpido hazır ekranı tasarlandı (READY, LOADING, NO TORPEDO görünümleri). Yalnız görsel tasarım; davranışı yazılımcılar yapacak.
- 2026-11-28 16:29 (UTC+3) — Claude Code (Mahmut Berk Yaman) — Kullanıcı kararı: öğreticiler sonar konsolunun yanındaki masada duran bir telsizin hoparlöründen anlatılacak. Telsiz modeli (ahize, ahize yuvası, kıvırcık kablo) masaya yerleştirildi; çalışma kuralları açık.
- 2026-11-28 16:35 (UTC+3) — Claude Code (Mahmut Berk Yaman) — Kullanıcı isteği: torpido ekranı 80’ler ve PS1 piksel tarzında yeniden tasarlandı (ayrı kutulu gerçek bir ekran düzeni, yüzde çubuğundaki taşma giderildi, çizimdeki örnek kırmızı çizgiler yerine fırlatma tüpü); kasa 80’ler monitörüne çevrildi.
- 2026-11-28 16:47 (UTC+3) — Claude Code (Mahmut Berk Yaman) — Kullanıcı isteği: eğitim telsizi daha 1980’ler görünümüne getirildi (kırmızı rakamlı gösterge, ibreli gösterge, şalterler, tırtıllı düğmeler, fildişi tuşlar, siyah ahize) ve gemiye uygun hafif pas eklendi.
- 2026-11-28 17:10 (UTC+3) — Codex — Denizaltıcının giysisi ve ekipmanı karakter referansına göre yeniden işlendi. Dururken nefes hareketi, yürürken daha kısa kol salınımı kullanılıyor.
- 2026-11-28 17:21 (UTC+3) — Claude Code (Mahmut Berk Yaman) — Kullanıcı isteği: kabine asker ranzası, süslenmiş askerî dolaplar (Amerikan bayrağı, fotoğraflar, mıknatıslar), ilk yardım kutusu, torpido alarmı için kırmızı lambalar ve 15–20 saniyede bir titreyen atmosfer lambaları eklendi.
- 2026-11-28 18:30 (UTC+3) — SefaSelim (Claude Code) — Kullanıcı kararı: karakterlerin gölgesi tek bir ışığa duyarlı (en güçlü aydınlatan ışık); oyuna ve introya yeni denizaltıcı modeli alındı.
- 2026-11-28 18:35 (UTC+3) — Claude Code (Mahmut Berk Yaman) — Kullanıcı bildirimi: havada duran etiket, bayrak ve benzeri parçalar yüzeylerine oturtuldu; kabin dekorlarına hafif pas ve eskime verildi; boş duvarlara hikâyeli Amerikan temalı eşyalar eklendi.
- 2026-11-28 18:36 (UTC+3) — SefaSelim (Claude Code) — Kullanıcı kararları: el ikonu açık turuncu; eğitim boyunca dümen kablo dolabının lambası ve dümenin durum ışığı da söner, eğitim bitince geri yanar.
- 2026-11-28 19:00 (UTC+3) — SefaSelim (Claude Code) — Kullanıcı kararı: eğitim boyunca denizaltı ilerlemez; eğitim bitince ilerlemeye başlar.
- 2026-11-28 19:04 (UTC+3) — SefaSelim (Claude Code) — Kullanıcı kararı: eğitimin açılışında telsize düşen spot kaldırıldı, kabin karanlık başlar; sigorta panosunun lambaları da eğitim boyunca söner (sigorta dersi hariç).
- 2026-11-28 19:30 (UTC+3) — Claude Code (Mahmut Berk Yaman) — Kullanıcı kararları: eğitim anlatımı sesli ve küçük yazılı; telsiz göstergesinde frekans yerine sese eş zamanlı ses dalgası, konuşurken telsiz çok hafif titrer. Minimap dümen konsolundaki boş alana gömülü 3B fosfor yeşili sonar ekranında gösterilir (2 sn ping, yankıyla yanan ve sönen arazi çizgileri, kesikli rota). Henüz uygulanmadı; rota ne kadar gösterilecek, kuzey/burun yukarı, elektrik ve radar ilişkisi açık.
- 2026-11-28 19:48 (UTC+3) — SefaSelim (Claude Code) — Kullanıcı kararları: kablo dersinde bilgi kâğıdı da aydınlanır; denizaltının ön projektörleri yumuşatıldı (daha sönük, kenarları yumuşak, kameraya yaklaşınca hüzme incelir, suyun içinde hafifçe dalgalanır), sinematikte kameraya vurmaz.
- 2026-11-28 20:03 (UTC+3) — SefaSelim (Claude Code) — Kullanıcı kararları: ileri daha rahat görünsün (projektörler ve kaya aydınlığı arttı); deniz dibine atmosfer: kabarcık sütunları, tortu bulutu, biyolüminesan plankton.
- 2026-11-28 20:05 (UTC+3) — Claude Code (Mahmut Berk Yaman) — Sonar minimap ekranı kuruldu (kullanıcı isteği: görsel ve kod): dümen konsolunda sekizgen CRT, ~110 m çevrenin 3B tel kafes ve eş yükselti çizgili arazisi, 2 sn'de bir dalga ve geri dönen yankı, sönen çizgiler, kesikli rota, istasyon işareti; burun yukarı. Rota ne kadar gösterilecek, kuzey/burun yukarı, elektrik, radar ilişkisi ve dalga sesi açık.
- 2026-11-28 20:11 (UTC+3) — SefaSelim (Claude Code) — Kullanıcı kararları: el ikonu kullanıcının verdiği yumruk şekliyle değişti, dış çizgisiz dümdüz beyaz ve biraz daha büyük (turuncu kaldırıldı); başlangıçtaki deniz canlıları denizaltıyla birlikte yol alır (arkada kalan ileride yeniden belirir).
- 2026-11-28 20:16 (UTC+3) — Claude Code (Mahmut Berk Yaman) — Kullanıcı kararları: sonar ekranında rota çizgisi ve çıkış işareti kaldırıldı (oyuncular keşfeder); harita yeniden tasarlanacak ve her yol çıkışa varacak, ekran arazisi yeni haritaya göre değişecek. Denizaltı daha belirgin siluet, sarı nokta ve sarı “SUB” piksel etiketiyle gösterilir; görüntü tüpün tamamını doldurur; dalga 2 sn yerine 3,2 sn'de bir, beyaz değil kısık yeşil.
- 2026-11-28 20:36 (UTC+3) — Claude Code (Mahmut Berk Yaman) — Kullanıcı kararı: sonar haritası dalgalarla oluşur: dalga çıkarken harita çizilir, yankı dönerken (~2,2 sn) harita parça parça silinir, yalnız denizaltı kalır, 0,75 sn sonra yeni dalga. Önceki 3,2 sn'lik sönme döngüsünün yerine geçti.
- 2026-11-28 20:41 (UTC+3) — SefaSelim (Claude Code) — Kullanıcı kararı: el ikonu sarı, parmak çizgileri biraz koyu sarı; ikon biraz küçültüldü.
- 2026-11-28 20:47 (UTC+3) — SefaSelim (Claude Code) — Birleştirme: v0.17-sonar-map-decor (dümen sonar haritası, kabin dekoru, iki yönlü telsiz ve dümen modelleri) v0.16-light-polish üzerine v0.18-merge dalında katıldı; iki daldaki her şey korundu.
- 2026-11-28 21:03 (UTC+3) — SefaSelim (Claude Code) — Birleştirme: v0.15-periscope (Turan'ın periskobu) v0.18-merge'e katıldı; iki daldaki her şey korundu.
- 2026-11-28 22:17 (UTC+3) — Claude Code (Mahmut Berk Yaman) — Yeni harita (kullanıcı kararları): her yol çıkışa varır, 9 yol 7–8 dk (yarım hız), hiçbiri 10 dk’yı geçmez; çıkmaz ve tuzak kalktı; hedef süre 7–10 dk; sonar haritası kuzey yukarı, çerçevede K/G/D/B harfleri ve yanıp sönen pusula lambaları (K yeşil, D/B sarı = o yöne dön, G kırmızı), elektrik kesintisinde ekran ve lambalar söner; çıkış önce istasyondu (“KURTULDUNUZ” ekranı), aynı gün okyanus + yüzeye çıkış + cutscene ile değişti; deniz dibi: kum, deniz çayırı, yosun ormanları (gövde geçince eğilir), ışık yayan mercanlar, katmanlı kayalar, biraz daha ışık, hafif PS1 titremesi; sırtlar ve kaya kemerleri; eğitim ve el kitabı için pusula ipucu metni.
- 2026-11-28 23:09 (UTC+3) — Claude Code (Mahmut Berk Yaman) — Kullanıcı kararı: çıkışta istasyon yok; dar koridor iyice daralır (25 → 21 → 18 m, üstünde bir kaya kemeri), kanyon biter, sonsuz açık okyanusa çıkılır (zemin derinliğe düşer); okyanusta denizaltı yavaş yavaş yüzeye çıkar ve yüzeye çıktığı anda cutscene başlar (henüz yok). “KURTULDUNUZ” ekranı kararı bunun yerine geçti. Kuzey yarı 45 m kısaltıldı: yollar 7,4–8,2 dk.
- 2026-11-29 00:04 (UTC+3) — Claude Code (Mahmut Berk Yaman) — Kullanıcı kararları: okyanusa girince otomatik ve hızlı yüzeye çıkış (cutscene yazılımcılara); tespit yüksekliği (+3,5 m) uyarısı ve artan ceza (modül, modül, 4–5 torpido, sonra 7–8 torpido; torpido sistemi henüz yok); kollar PS1/retro yenilendi, ölçek yazıları pano fontunda, yeşil göstergeler, kollara ve dümene nişangâh altı açıklama; kanyon duvarları boşluksuz yamaç + plato, kayalar her yönden dolu; ışıklı amber sarmaşıklar ve yanıp sönen küçük ışıklar; yol boyu balık, denizanası ve önden geçen büyük balıklar.
- 2026-11-29 00:52 (UTC+3) — Claude Code (Mahmut Berk Yaman) — Kullanıcı kararı: raftaki açık kılavuz, kullanıcının referans kapağıyla bizim kabin tasarımı karıştırılarak kapak resimli, kapalı bir el kitabına çevrildi; sayfa içeriği yazılımcılara bırakıldı.
