# Project Silent — Ana GDD

**Son güncelleme:** 2026-11-29 00:12 (UTC+3)

Projenin tek ve yaşayan oyun tasarım belgesi. Yeni GDD dosyası açılmaz; bu dosya düzenlenir.
Durum etiketleri: ✅ yapıldı · 🟡 kısmen · ⬜ yapılmadı · ❓ AÇIK (kullanıcı kararı bekliyor) · ⛔ iptal · 🧪 deneme

## Oyunun özeti

🟡 **Project Silent** 1980’lerde geçen, iki kişilik bir denizaltı kaçışıdır. İki Sovyet denizaltıcısı ele geçirdikleri Amerikan sonarını Sovyet sularına götürür. Başarılı bir kaçış için hedef süre 6–8 dakikadır.

## Oynanış döngüsü ve kontrol kılavuzu

⬜ Oyun *Keep Talking and Nobody Explodes* havasındadır: iki oyuncu denizaltıyı aynı anda yönetir, denizaltının içindeki kontrol kılavuzuna bakar ve modüller arasında koşturarak bulmacaları çözer.

⬜ Bulmacalar sistemlerin kilidini açar; çözülünce açılan sistem bundan sonra çalışmaya devam eder.

⬜ Bulmacalar genel olarak iki oyuncunun ortak çözmesini gerektirmez; bir oyuncu tek başına çözebilir. Tek istisna **oksijen basıncı**dır: iki oyuncunun ortak ve en önemli işidir (bkz. Oksijen basınç istasyonu). Oyun jamde sunulacağı için bulmacalar çok basittir. Bulmacalar en fazla 6–8 dakikalık oynayışa yayılır.

❓ AÇIK — Kullanıcının örnek fikri: Sonar açılınca hangi torpidoların güvenli olmadığı izlenir.

## Radyo ve sonar

✅ Kod bulma (radyo) ve sonar sistemi yan yanadır; bir oyuncu sistemi tek başına çalıştırır.

✅ Sonar şifre ekranı hedef frekansı ve yönü yazar (örnek: 98.176 KUZEY). Frekansın noktadan önceki kısmı 0–100, noktadan sonraki kısmı 0–200 arasındadır; dört yön vardır (KUZEY, DOĞU, GÜNEY, BATI). Her yeni hedef bir öncekinden belirgin farklıdır ve yönü değişir.

✅ Sol düğme frekansın tam sayı kısmını (0–100), sağ düğme noktadan sonraki kısmını (0–200) ayarlar. Radyo ekranının üst satırı ayarlanan frekansı ve basılı yönü sayıyla gösterir; değer tam tutmalıdır. Oyuncu düğmeye nişangâhla bakıp fare tekerleğiyle 1’er adım (Shift ile 10’ar) ya da sol tık basılı sürükleyerek çevirir; her adımda düğme tıkırdar. Yön tuşları basılınca tok ve belirgin bir klik sesi çıkarır.

✅ Frekans tutup doğru yön tuşuna (K, D, G, B) basılınca kilit lambası yanar ve radyo ekranında mors sinyali sağdan sola akar; aynı anda sesi de duyulur. Kısa ve uzun çizgiler okuma çizgisinden geçerken ton çalar. Harflerin arasında belirgin boşluk, kelime sonunda daha uzun bir boşluk ve ayraç vardır; kelime durmadan tekrarlanır. Bir birim 0,12 saniyedir: nokta 1, çizgi 3, harf içi boşluk 1, harf arası 12, kelime sonu 24 birim (harf arası kolay takip edilsin diye ilk denemedeki 4 birimin üç katı). Frekans doğru ama yön yanlışsa lamba yavaş yanıp söner ve ekranda “TAŞIYICI · YÖN SEÇ” yazar. Sinyal yokken ekranda ve hoparlörde parazit vardır.

🟡 İki oyuncu sinyali aynı anda görür ve duyar; düğmeleri, tuşları ve yazılan kodu ikisi de görür. (İki oyunculu deneme henüz yapılmadı.)

✅ Oyuncu mors sinyalini iskele duvarında, radyonun yanındaki tebeşirle çizilmiş mors tablosuyla çözer (harfler aranınca kolay bulunsun diye işaret sayısına göre dört grupta, yan yana: 1 işaretli E T; 2 işaretli A I M N; 3 işaretli D G K O R S U W; 4 işaretli B C F H J L P Q V X Y Z; her grup kendi içinde alfabetik) ve kelimeyi sonar klavyesine girer: yalnızca oyundaki klavyenin tuşlarına nişangâhla bakıp fareyle tıklayarak. GİR gönderir, SİL son harfi siler. Gerçek bilgisayar klavyesi şifre yazmaz; böylece W A S D her zaman yürütür ve yanlışlıkla şifreye harf girmez. Yanlış kodda giriş ekranı kırmızı yanıp söner, “HATALI” yazar ve giriş silinir; doğru kodda “ERİŞİM ONAYLANDI” yazar, zil çalar ve sonar açılır. Kod en fazla 8 harftir.

✅ İlk kelime SOLARK’tır. Sonar açıkken bir sayaç işler; 4 dakika dolunca ABD sistemi değişir: sonar yeniden kilitlenir, yeni frekans, yön ve kelime gelir, basılı yön bırakılır. Yeni kelime DALGA, KUTUP, RADAR, TAYFA, ROTOR arasından rastgele seçilir ve bir öncekiyle aynı olmaz. Sonar kapalıyken süre işlemez. Elektrik kesikken radyo ve sonar kapalıdır ve süre işlemez (bkz. Sigorta kutusu). Şifre değişimi bir zorunlu eventtir: başka bir zorunlu event 1 dakikadan kısa süre önce başladıysa değişim o 1 dakika dolana kadar bekler (bkz. Zorunlu eventler). Sonar açıkken şifre ekranında geri sayım yoktur: ortada düz duran, ekran noktalarından oluşan pikselli bir açık kilit simgesi, altında “SILENT SONAR SYSTEM”, üstünde “U.S. NAVY” yazar. Değişim anında ekran parazitle bozulur ve “SİSTEM DEĞİŞTİ” yazar.

🟡 Sonar açılınca temas ekranında çevredeki Amerikan denizaltıları ve torpidoları 360° canlı görünür; ortadaki büyük nişangâh dümendeki torpido joystiğiyle oynatılır (bkz. Karşı torpido).

🟡 İstasyonun modeli hazırdır: radyoda geniş ekran, iki büyük döner düğme (soldaki 0–100, sayılar 20’şer; sağdaki 0–200, sayılar 40’ar; çizgiler her iki kadranda aynı yerde), dört yön düğmesi (K, D, G, B), kilit lambası ve sinyal ibresi; sonar konsolunda temas ekranının yanında şifre ve giriş ekranları, altında A–Z, SİL ve GİR tuşlu klavye. Sinyal ibresi ve ses düğmesi henüz çalışmaz.

🟡 Ekranlar eski bir monokrom bilgisayar ekranı gibidir: koyu yeşil zemin, hafif parlayan açık yeşil yazı, eski terminal yazı tipi (VT323), kesikli çizgi ayraçlar ve giriş satırında “A>” istemi. Kadran rakamları Sovyet daktilo/teknik çizim havasındadır (PT Mono). Duvardaki mors tablosu tebeşirle elle yazılmış gibidir (Caveat Brush); yalnızca harfler ve işaretleri vardır, başlık ya da açıklama yoktur. Kilit lambası yeşil yanmaya devam eder.

❓ AÇIK — Bu modülün aşağıdaki kıç cihaz soğutma bulmacasıyla ilişkisi. Ayrıca: kelimeyi bilen bir oyuncu frekansı ayarlamadan da girebilir; buna izin verilip verilmeyeceği.

❓ AÇIK — Sahnedeki dümen konsolundan kapaklı torpido düğmesi, I ve II onarım düğmeleri, derinlik kolu ve arıza seçicisi kaldırıldı; dümen ve torpido ile ilgili aşağıdaki kuralların geçerli kalıp kalmadığı belli değildir. Karşıdan gelen tehditlere karşı artık torpido joystiği vardır (bkz. Karşı torpido); eski kapaklı düğmeyle torpido patlatmanın tamamen kalktığına henüz karar verilmedi.

## Karşı torpido (torpido joystiği)

🟡 Kural (kullanıcı kararı 2026-11-28): iki kişilik iş bölümüdür. Bir oyuncu sonardaki temas ekranının (radyo ve mors cihazının solundaki Amerikan cihazı) başında bekler; ekran **360°** her şeyi gösterir: Amerikan denizaltıları ve bize doğru gelen torpidolar. Ekranın ortasında **büyük bir nişangâh** vardır. Diğer oyuncu dümendeki **TORPEDA joystiğiyle** nişangâhı oynatır, joystiğin sağındaki **kırmızı PUSK düğmesine** basınca torpido gider ve nişangâhın olduğu yerde patlar; nişangâh halkasının içindeki her şey yok olur. Joystiği tutan ekranı göremez; sonardaki oyuncu sesle tarif eder ("sola, biraz yukarı… ATEŞ!"). Radar = Amerikan sonarının temas ekranıdır.

🟡 Joystik (kullanıcı kararı): tutamağa nişangâhla bakıp **sol tık basılı tutulur**; bakış sabitlenir, fare çubuğu eğer ve nişangâh eğim yönünde kayar (ileri itmek = buruna doğru). Az eğim yavaş, tam eğim hızlıdır (ince nişan). Bırakınca çubuk yayla ortaya döner, nişangâh olduğu yerde kalır. **Ateş, joystiğin sağındaki kırmızı düğmeyle** yapılır (kullanıcı kararı 2026-11-28; sağ tıkla ateş kaldırıldı): joystiği bırakıp düğmeye nişangâhla bakılır ve sol tıklanır. Düğmeye joystiğin yanındaki herkes basabilir. Aynı anda tek kişi tutar; diğeri "diğer oyuncu tutuyor" görür. Joystiği tutan oyuncu o sırada direksiyonu çeviremez: arkadan gelen torpidodan kaçmak için bırakıp direksiyona geçmesi gerekir (bilinçli gerilim). Düğmeye bakınca nişangâhın altında durum yazar: sol tık: ATEŞ / TÜP DOLUYOR %… / elektrik yok.

🟡 Ekran **burun yukarı**dır (kullanıcı kararı): ekranın üstü denizaltının burnudur. Savaş sonar ekranına göre işler (kullanıcı kararı 2026-11-29): denizaltımız kanyonda ilerlese ya da dönse de Amerikan denizaltıları ekranda yerinde durur, nişan noktası ekranda sabit kalır; torpido nişangâhın gösterdiği yere varır. Ateş **serbesttir**: merkez dahil her yere atılabilir (kullanıcı kararı).

🟡 Torpido **sınırsızdır**, her atıştan sonra tüp **4 saniyede** dolar (kullanıcı kararı). Dolarken atış olmaz: düğme boş tıklar, sonardaki nişangâh halkası kırmızı yanıp söner, basana "TÜP DOLUYOR %…" yazar.

🟡 **Gövde: 4 isabette denizaltı batar** (kullanıcı kararı). Her isabette sert sarsıntı, patlama sesi, kabin lambaları titreyip geri gelir, ekranda yazı çıkmaz (kullanıcı kararı: sarsıntı ve patlama sesi yeter). Dördüncüde: beyaz-kırmızı parlama, ekran kararır, büyük kırmızı **BATTIK**, altında "denizaltı torpidolandı" ve geri sayım; yaklaşık 6 saniye sonra oyun iki oyuncu için baştan başlar (oksijen patlaması gibi).

🟡 **Torpido yalnızca Amerikan denizaltısından çıkar** (kullanıcı kararı 2026-11-28): dalgalarda yalnızca denizaltılar gelir; ekrandaki her Amerikan torpidosunu ekrandaki bir denizaltı atmıştır. Nişangâhla hem denizaltı hem torpido vurulabilir; vurulan denizaltı bir daha atamaz, attığı torpido ise yolda kalır.

🟡 Tehditler **zorunlu event dalgaları** olarak gelir (kullanıcı kararı): bir dalga başladıktan sonra 1 dakika başka zorunlu event başlamaz (bkz. Zorunlu eventler); eğitim bitene kadar dalga gelmez. Dalgalar **yalnızca sonar açıkken** (şifre çözülmüş ve elektrik var) başlar ve ilerler; sonar kilitlenince ya da elektrik kesilince tehditler olduğu yerde donar (kullanıcı kararı). Tüp dolumu bu sırada sürer.

⛔ Arkadan gelen torpidodan manevrayla kaçma kuralı kalktı (2026-11-29): savaş sonar ekranına göre işlediği için denizaltının dönmesi ya da hızı torpidoyu ıskalatmaz; torpidolar yalnızca bizim torpidomuzla durdurulur.

🧪 Başlangıç sayıları (oynayarak ayarlanacak): ekran menzili 120 m; nişangâh halkası = patlama yarıçapı 14 m; nişangâh tam eğimde saniyede ekran yarıçapının 0,45'i kadar gider; bizim torpido 8,1 m/s (kullanıcı: rakip torpidonun 3 katı; ateşe basınca hemen bizim denizaltıdan çıkar, kadranda merkezden izini bırakarak nişan noktasına gider; yolda bir Amerikan temasının 6 m yakınından geçerse orada patlar); Amerikan torpidosu 2,7 m/s (kullanıcı: ilk değer 9 m/s'nin %70 yavaşı), en fazla 12°/s döner, 4 m'de isabet, ıskalayınca 40 m sonra söner; Amerikan denizaltısı 2 m/s yaklaşır, 95 m'de durur (torpidosu ~35 sn'de gelir), 8 sn sonra ilk torpidosunu, sonra 30 sn'de bir atar (kullanıcı: iki katı) (vurulana kadar). Dalga sırası: 1 denizaltı → 1 denizaltı → 2 denizaltı (6 sn arayla, en az 90° farklı yönlerden) → baştan. İlk dalga sonar ilk açıldıktan 30 sn sonra, sonraki dalga öncekinin bitişinden 60–75 sn sonra (sonar açık geçen süre).

🟡 Temas ekranı (sonar): fosfor yeşili, tarama çizgili eski bir radar: menzil halkaları, kerteriz çentikleri, burun işareti ve 2,4 sn'de bir dönen tarama. Tarama geçtiği teması parlatır, temas sonra yavaşça söner (tamamen kaybolmaz). Amerikan denizaltısı büyük, içi dolu parlak elmas; Amerikan torpidosu **kırmızı**: parlak nokta, atan halka ve arkasında uzun iz (tehlike tek bakışta okunur); yeni bir temas ilk göründüğünde etrafında bir halka açılır (denizaltı yeşil, torpido kırmızı); tarama arasında temaslar sönükleşir ama kaybolmaz; bizim torpidomuz merkezden hedefe kesikli çizgiyle gider. Nişangâh büyük bir halka, dört çentik ve boş merkezdir; içinde bir hedef varken köşe parantezleri kapanır, parlar ve nabız atar (kilit). Tüp dolarken halka sönük ve kesikli olur, dolum oranında saat yönünde parlar. Solda **TÜP** dolum çubuğu (HAZIR / %), sağda **KORPUS** dört blok (kaybedilen blok kırmızı çerçeveyle söner) ve 4/4 yazısı; sol üstte TEMAS sayısı (torpido varken kırmızı yanıp söner). Patlama: parlak çekirdek ve genişleyen halka, vurulan hedef parçalara ayrılıp söner. İsabette ekran kırmızı parlar ve parazitlenir; 3 sn boyunca kadranın kenarında isabetin geldiği yönde kırmızı bir yay ve içeri dönük bir ok yanıp söner ("nereden yedik" görünür). Ekran sonar kilitliyken ya da elektrik yokken kapalıdır, açılınca bir çizgiden açılarak ısınır.

🟡 Sesler (sentez, kulakla denenmedi): ateşte tüpün derin gümlemesi, basınçlı hava ve kapak sesi, hafif gövde titremesi; dolumdayken boş klik; sonarda tarama temas bulunca bip; Amerikan atışında uzak bir çatırtı; dalga başlarken iki tonlu uyarı; gelen torpidonun yaklaştıkça hızlanan pingi (gemide her yerde, sonarda daha net); bizim patlamamızın sesi uzaklığa göre değişir (kullanıcı kararı): yakında yüksek, sert ve biraz tiz; uzakta kısık, boğuk, kalın ve bir an gecikmeli; hedef vurulunca sonarda inen çift çınlama.

🟡 Torpido alarmı: bir Amerikan torpidosu yoldayken kabin köşelerindeki kırmızı lambalar yanıp söner.

🟡 Elektrik kesikken (kullanıcı kararı) dümendeki torpido ekranı tüp gibi söner, joystik tutulur ama ateşlemez; elektrik gelince ekran kekeleyerek ısınır.

🟡 Model: dümen konsolunun eğik panelinde, en sağda, köşeleri kesik koyu bir metal modül plakasının ortasında kare flanşlı siyah bir joystik kutusu, körüklü lastik manşet ve kalın silindir bir tutamak vardır; tutamağın altında oyuncuya bakan küçük bir düğme, önünde **TORPEDA** etiketi bulunur. Çubuk tutanın eğimiyle eğilir (diğer oyuncu da görür), atışta hafifçe sarsılır; tutamaktaki küçük düğme süstür.

🟡 Ateş düğmesi (kullanıcı isteği): joystik kutusunun sağında, panelde çelik bir taban, siyah çerçeve ve büyük (yaklaşık 4 cm) kırmızı mantar başlı bir düğme; önünde krem plakada **PUSK** yazar. Tüp doluyken düğme yavaşça kırmızı nabız gibi parlar (bakınca biraz daha), dolarken kor gibi sönük, elektrik yokken karanlıktır. Her basışta (ateş ya da boş klik) içeri girip yaylanır; diğer oyuncu da görür.

🟡 Torpido ekranı (kullanıcının çizimine göre): joystik modülünün üst kenarında, menteşeli ve siperlikli, hafif geriye yatık, 1980’lerin askerî monitörü gibi bir ekran durur: zeytin yeşili çelik kasa, alt kenarında yeşil–kehribar–kırmızı üç lamba, **EKRAN T-1** plakası ve iki bakalit düğme. Görüntü PS1 / 80’ler piksel tarzındadır (düşük çözünürlük, keskin pikseller, tarama çizgileri, sınırlı renk). Ayrı kutularda, üstten alta: **TORPEDA SYSTEM · SHCH-17** başlığı; durum şeridi; **LAUNCH TUBE** (fırlatma tüpünün kesiti ve içindeki torpido); **LOAD** 20 dilimli dolum çubuğu ve yüzde; sol altta büyük rakamlarla kalan torpido sayısı (**TORPEDOES … LEFT**); sağ altta **RACK** (3 yedek torpido) ve yukarı oklu kaldırıcı. Üç görünümü tasarlandı:
- **READY** (yeşil şerit): torpido tüpte, çubuk dolu, %100, 09.
- **LOADING** (kehribar şerit): tüpteki kesik çizgili boş torpido, yüzde ilerledikçe burundan kuyruğa dolar; rafın en üstteki torpidosu ve oklar kehribar yanar.
- **NO TORPEDO** (kırmızı şerit, uyarı taraması): tüp ve raf boş, %0, 00.

🟡 Oyunda ekran atıştan sonra 4 sn LOADING (kehribar, yanıp sönerek), sonra READY gösterir; batınca NO TORPEDO. Resimler sabit çizimlerdir: yüzde, dolum çubuğu ve sayı (09 / 08) değişmez.

❓ AÇIK — Torpido sınırsız olduğuna göre ekrandaki "TORPEDOES … LEFT" sayısı ve RACK ne göstermeli (kaldırılsın mı, sabit mi kalsın); LOADING'deki yüzde ve çubuk gerçek dolumu göstermeli mi.

## Eğitim telsizi

⬜ Oyunun öğreticileri ve benzeri anlatımları bu telsizin hoparlöründen verilir (kullanıcı kararı). Henüz ses, yazı ya da etkileşim yoktur.

🟡 Model: iskele tarafında, sonar konsolunun yanındaki masada 1980’lerden kalma, yeşil boyalı, kenarlarında ve vida diplerinde hafif paslanmış bir Sovyet deniz telsizi durur. Üstünden aşan paslı siyah taşıma kolu, arkada soğutma kanatları, önde iki yanda metal çekme kulpları vardır. Üstte kırmızı yıldızlı, sararmış “RADIOSTANTSIYA R-48 · SVYAZ / POST 03” şeridi; altta “ZAV. No 0417 1984” ve “SDELANO V SSSR” yazıları bulunur. Koyu kumanda panelinde solda yatay ızgaralı hoparlör; ortada kırmızı rakamlı frekans göstergesi (156.800 MGTS), ibreli sinyal göstergesi, yanık yeşil güç lambası (SET), sönük çağrı lambası (VYZOV), iki küçük şalter, tırtıllı iki küçük düğme (SHUM, GROM) ve büyük kanal düğmesi; sağda kırmızı ikincil yazılı fildişi tuşlar, turuncu SDVIG ve kırmızı 16 vardır. Sağında siyah ahize, iki çatallı paslı yuvasında yatar; kıvırcık kablosu telsizin yan soketine bağlıdır. Arkadan kırmızı ve siyah besleme kabloları masadaki küçük bir klemens kutusuna gider. Hiçbir parçası henüz tutulamaz ya da çalışmaz.

⬜ Anlatım hem seslidir hem yazılıdır (kullanıcı kararı): telsizdeki adam konuşurken telsizin kırmızı göstergesinde frekans sayısı yerine onun sesiyle eş zamanlı inip çıkan ses dalgaları görünür; telsiz konuşma boyunca çok hafif titrer ki sesin oradan geldiği anlaşılsın; söylenenler ekranda çok küçük, dikkat dağıtmayan yazılarla belirir.

❓ AÇIK — Anlatım neleri anlatır, ne zaman ve neyle başlar, tekrar dinlenebilir mi; ahize alınıp kullanılabilir mi, çağrı lambası ne zaman yanar; elektrik kesikken telsiz çalışır mı.

## Sonar minimap ekranı

🟡 Kullanıcı kararı: dümen konsolunda, DIFF şalteri ile torpido joystiği arasındaki boş alanda, eğik panele cıvatalı koyu bir modül plakası, onun üstünde sekizgen, cıvatalı zeytin yeşili bir çerçeve ve içine hafif gömülü, ortası hafifçe şişkin bir CRT tüpü durur; çerçevenin altında küçük “GAS-1” yazısı vardır. Renkleri torpido ekranıyla aynıdır: siyah / koyu yeşil zemin, fosfor yeşili çizgiler, tarama çizgileri, hafif fosfor parlaması, yavaşça kayan parlak bir bant ve hafif titreme.

🟡 Görüntü tüpün tamamını kenardan kenara doldurur (siyah çerçeve kalmaz): koyu yeşil parlayan zemin üstünde kanyon açılı, üstten bir bakışla 3B tel kafes ızgara ve eş yükselti çizgileri olarak görünür; geçitler alçak zemin, kaya duvarları dik yamaçlar, kaya üstleri inişli çıkışlı tepelerdir. Arazi kanyon haritasından üretilir. Ekran şimdilik geminin burnu hep yukarıda olacak biçimde döner.

🟡 Denizaltı ekranın ortasında, üstten görünen açık yeşil bir denizaltı silueti olarak durur (burun, gövde, kuyruk dümenleri, koyu kule); kulenin üstünde sarı bir nokta, hemen üstünde retro piksel yazıyla sarı “SUB” etiketi vardır. Duvarlar onu hiç örtmez.

🟡 Harita dalgalarla oluşur (kullanıcı kararı): bir sonar dalgası denizaltıdan dışa doğru yayılır (yaklaşık 1,4 saniyede ekranın kenarına varır) ve geçtiği yerde haritayı çizer; dalga yumuşak, kısık yeşildir, geçtiği çizgiler kısa bir an parlar, sonra sabit yeşil kalır; denizaltıya bakan kaya duvarları en parlak yanar. Dalga kenara varınca soluk bir yankı halkası gemiye doğru geri döner (yaklaşık 2,2 saniye); yankının geride bıraktığı yerlerde harita parça parça silinir (bir anda kararma değil, silinme gibi). Yankı gemiye varınca ekranda yalnız denizaltı kalır; 0,75 saniye sonra yeni dalga çıkar ve haritayı yeniden çizer. Her dalga çıkarken denizaltı kısa bir an parlar. Bir tur yaklaşık 4,4 saniyedir.

✅ Kullanıcı kararı: ekranda rota çizgisi ve çıkış (istasyon) işareti yoktur; oyuncular yolu kendileri keşfeder.

⬜ Kullanıcı kararı: harita yeni bir tasarımla değişecek. Yeni haritada oyuncu sağdan da soldan da hangi yoldan giderse gitsin her zaman çıkışa (oyun sonuna) ulaşır. Yeni harita tasarlanınca bu ekranın arazisi de yeni haritaya göre değişir (ekran arazisini haritadan kendisi ürettiği için ayrıca çizim gerekmez; harita verisi değişince ekran da değişir).

❓ AÇIK — Harita kuzey yukarı mı sabit, yoksa (şimdiki gibi) denizaltının burnu hep yukarı mı. Ekran elektrik kesikken söner mi; sonar şifresi çözülmeden çalışır mı. Bu ekran torpido bölümündeki “radar” mıdır (gelen torpidolar burada görünür mü). Dalganın sesi olsun mu.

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

🟡 **Torpido alarmı:** bir Amerikan torpidosu yoldayken geminin köşelerindeki kırmızı lambalar yanıp söner (bkz. Karşı torpido).
🟡 Lambalar ve yanıp sönme hareketi hazırdır. Beş lamba: bölme duvarının ön yüzünde iki üst köşe, ön camın üstü, kıç kapının yanı ve bölme duvarının kıç yüzünde sancak köşe. Hepsi birlikte saniyede bir yanıp söner.

🟡 **Atmosfer lambaları:** üç küçük kafesli sarı duvar lambası (ranzanın üstünde, telsiz masasının üstünde, kıç duvarda ranzanın ayak ucunda) yanık durur ve arada bir kekeleyip yeniden yanar: biri 15, biri 17,5, biri 20 saniyede bir, kısa bir titreme. Elektrik kesilince onlar da söner, elektrik gelince yanar. Tavan lambaları bu titremeye katılmaz.

❓ AÇIK — Alarm hangi torpidoda yanar (arkadan gelen, önden gelen tehdit ya da ikisi), ne zaman söner, sireni var mı, elektrik kesikken yanar mı. Tavan lambaları da ara sıra titremeli mi. Mürettebat Sovyet denizaltıcısıdır, dolaplarda ise Amerikan bayrağı ve İngilizce yazılar vardır: bu hikâyede nasıl açıklanacak (örneğin ele geçirilmiş bir Amerikan teknesi mi, yoksa dolaplar değişecek mi). Kullanıcı duvarlara da Amerikan temalı eşya istedi; soru yine açıktır (aynı bölmede görev emri “Sovyet sularına dön” der).

## Sigorta kutusu

🟡 Model: kıç basınç kapısının sancak yanındaki duvarda kapaklı, paslanmış boyalı çelik bir sigorta panosu vardır; altından iki zırhlı kablo iner. Kapak sağa, basınç kapısına doğru açılır. İçeride solda üstten alta 5 yuvarlak renk lambası (sönükken beyaz), yanında 4 satır × 5 sütun 20 şalterli sigorta bulunur. Her sigortanın altında etiketi vardır: Z1–Z5, S1–S5, A1–A5, F1–F5; satırlara karışık dağılır (modeldeki dizilim sabittir). Kapak yarı saydam koyudur; kapalıyken içerisi ve notun arkası hafifçe seçilir. Kapağın iç yüzüne bir parça bantla asılmış yapışkan notta **Yeşil = Z, Mavi = S, Turuncu = A, Mor = F** yazar (el yazısı, tebeşir tablosuyla aynı Caveat Brush yazı tipi, koyu kurşun kalem/mürekkep rengi). Elektrik kesikken notu ve sigortaları görmek için panoda hafif bir ışık yanar.

🟡 Elektrik kesintisi bir **zorunlu event**tir (modül hatası değildir). Yaklaşık 4 dakikada bir (4 dk ± 30 sn; ilki oyun başlayınca, sonrakiler elektrik geri geldikten sonra sayılır) geminin içinde elektrik kesilir: kabin lambaları bir an parlayıp birkaç kez titreyerek söner, tavan lambaları ve ortam ışığı kararır, gemideki elektrik uğultusu susar. Ön camdan gelen deniz ışığı ve teknenin dış projektörleri sönmez ama belirgin şekilde kısılır (yaklaşık %40’a); duvardaki tebeşir mors tablosu ve kadran rakamları da kararır (yaklaşık %30), karanlıkta hâlâ seçilir. Panonun kendi küçük ışığı ve dümen kablo dolabının lambası yanık kalır; titreyen küçük atmosfer lambaları ise söner. **Radyo ve sonar da elektriksiz kalır:** ekranları eski tüplü ekran gibi parlak bir çizgiye çekilip söner, radyo sesi ve mors kesilir, kilit lambası söner, düğmeler ve tuşlar çalışmaz. Elektrik gelince ekranlar birer birer ısınıp titreyerek açılır ve her şey kaldığı yerden devam eder: frekans, basılı yön ve yazılmış harfler korunur; sonar açıksa kesintide geçen süre sayılmaz; radyo mors alıyorsa kelime baştan çalmaya başlar. Süre sınırı yoktur. Dümen kablo dolabındaki kısa devre de aynı kesintiyi hemen başlatır (bkz. Dümen elektriği); her kesintide sonraki kesintinin sayacı elektrik geri geldiği andan sayılır.

🟡 Kesinti başlayınca panodaki 5 lambadan bazıları aynı renkte, **rastgele yerlerde** yanar (ör. 1., 3. ve 5.; yukarıdan aşağı sıra şart değildir), lambalar tek tek yanar. Yanan rengin nottaki karşılığı harfi, yanan lamba sayısı rakamı verir (3 yeşil → Z3). Oyuncu önce kapağı nişangâhla bakıp sol tıkla açar (tekrar tıklayınca kapanır; nasıl bırakılırsa öyle kalır), sonra radyodaki gibi bakıp sol tıkla şalteri aşağı indirir.
- **Doğru şalter:** şalter aşağıda kalır, elektrik takılarak geri gelir (titreme, güç sesi), ışıklar yanar. Bu şalter bir sonraki kesintide yaylanıp yukarı fırlar.
- **Yanlış şalter:** elektrik cızırtılı bir sesle bir an gelip gider (ışıklar düzensiz titrer ve yine söner), şalter yukarı geri kalkar, lambalar söner ve yeni bir bulmaca (yeni renk, sayı ve yerler) yanar. Yeni kod bir öncekiyle aynı olmaz. Cızırtı süresince (~0,65 sn) panele tıklanmaz.
- Şalteri indiren oyuncunun kamerası çok küçük bir tepme yapar (yanlışta hafif yana sarsılır).
- İki oyuncu aynı kesintiyi, lambaları, kapağı ve şalterleri görür; kararı sunucu verir. Sonradan katılan oyuncu o anki durumu görür. (İki oyunculu oyun ve oyun derlemesi henüz denenmedi.)

⬜ Sonra yapılacak: elektrik kesikken kırmızı acil ışık ambiyansı.

❓ AÇIK — Etiket diziliminin her oyunda karışıp karışmayacağı (şimdilik modeldeki sabit dizilim kullanılır).

## Zorunlu eventler

🟡 Oyuncuları zorla bir işe çağıran eventler **zorunlu event**tir: şimdilik elektrik kesintisi, Amerikan sonarının şifre değişimi ve torpido dalgaları; bundan sonra eklenen bu tür eventler de bu kurala uyar. Bir zorunlu event başladıktan sonra **en az 1 dakika** başka bir zorunlu event başlayamaz. Zamanı gelen event bekler ve 1 dakika dolunca başlar (ör. şifre değiştikten 20 sn sonra elektriğin kesilme zamanı gelirse kesinti 40 sn daha bekler). Böylece iki event üst üste binmez. İstisna: dümen kablo dolabındaki kısa devre elektriği beklemeden hemen keser (oyuncunun hatasının sonucudur, zamanlanmış bir event değildir); bu kesinti de başlamış sayılır ve sonraki zorunlu eventler ondan sonra en az 1 dakika bekler. **Oksijen basıncı bu kuralın dışındadır:** sürekli dolar ve alarmı bekletilmez.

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

🟡 Boşaltma: basınç %50 ve üzerindeyken başlatılabilir. İki oyuncu ayrı pompalara nişangâhla bakıp sol tıkı **aynı anda basılı tutar**; kollar pompa gibi yavaşça içine iner, tüplerin vanalarının yanından “psss” sesiyle basınç atılır ve basınç sıfıra iner. Süre doluluğa göredir: 7 sn × basınç / 100 (%50’de 3,5 sn, %75’te yaklaşık 5 sn, %100’de 7 sn; en az 3 sn). Biri bırakırsa boşaltma durur, düşen basınç düşmüş kalır ve dolum yeniden başlar. Tek oyuncunun basması basıncı düşürmez: tek başına basılan kol **hiç inmez**, kol tok bir sesle kilitli kalır ve oyuncunun nişangâhının üstünde kırmızı **“İKİNCİ OYUNCU GEREKLİ”** uyarısı çıkar (kullanıcı kararı). Basınç %50’nin altındayken iki pompa birlikte basılırsa da kollar inmez ve “BASINÇ DÜŞÜK” uyarısı çıkar. Bir oyuncu tek pompa tutabilir; pompadan uzaklaşan ya da başka yere bakan oyuncunun eli kendiliğinden bırakır. Boşaltma bittikten sonra yeni boşaltma için pompaların bırakılıp yeniden basılması gerekir. Boşaltma sırasında denizaltı son yönünde ve derinliğinde süzülür.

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

🟡 Kural (kısa devre, kullanıcı kararı): bulmaca baştan başladıktan sonra yine yanlış kablo takılırsa **kısa devre** olur: dolaptan kıvılcımlar saçılır, sert bir patlama/cızırtı sesi duyulur, dolabın yakınındakilerin kamerası sarsılır ve nişangâhın üstünde kırmızı “KISA DEVRE” yazısı çıkar. Ardından geminin elektriği kesilir; bu, sigorta panosundaki normal elektrik kesintisidir (sigortayla tamir edilir). 4 dakikalık elektrik kesintisi sayacı sıfırlanır: elektrik tamir edildikten sonra yeniden 4 dakika sayar. Kablo arızası sürer: fişler fırlar, hata sayısı sıfırlanır ve elektrik gelince yeni bir LED ile yeniden yapılır.

🟡 Kural (elektrik kesintisinde): elektrik yokken dolabın LED’leri ve durum lambası söner, fişler tutulamaz; dolabın servis lambası yanık kalır.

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
- Oyuncu nişangâhla periskopa bakınca periskop kısa bir animasyonla hafifçe aşağı kayar (yaklaşık 10 cm). Nişangâhın üstünde “PERİSKOP” yazar.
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

🟡 Başlangıç bölgesi dik kayalıklı bir kanyonun içindedir: iki yanda gövdeden 9–12 m uzakta yükselen duvarlar, yaklaşık 45–50 m ileride iki kaya payandasının çerçevelediği geniş bir açıklık, daha ileride üstte bir kaya rafı ve onun altına inen bir hendek, zeminde kum ve kayalar. Arkaya bakınca da kanyon sürer.

🟡 Kanyon ağı (labirent): başlangıç bölümünden sonra kanyon tek bir gövdeden ikiye, sonra üç-dört kola ayrılır; kollar birbirine tekrar tekrar bağlanır, aralarında elmas biçimli kaya adaları kalır. Klasik labirentten farkı, aynı yere birden çok yoldan gidilebilmesidir. Ağ yaklaşık 500 m genişliğinde ve 950 m uzunluğundadır; toplam ~3,6 km yol, 17 geçit vardır. Geçitler 21–31 m genişliğindedir (harita aynı kalarak her geçit 5 m genişletildi).
- Açıklıklar: beş geniş açık alan (yarıçap 36–44 m), her biri üç-dört yola bağlanır; zemininde birkaç kaya bloğu, içinde denizanaları ve büyük balıklar vardır. Biri (en geniş ve en düz kolun sonundaki) bir tuzaktır: oradan yalnızca çıkmaz bir yol devam eder.
- ⬜ Kullanıcı kararı (yeni harita): harita yeniden tasarlanacak; yeni haritada her yol çıkışa varır (bkz. Sonar minimap ekranı). Aşağıdaki çıkmaz ve tuzak düzeni şimdiki haritanındır.
- Çıkmazlar: üç çıkmaz sokak vardır (sol üstte geri kıvrılan bir kanca, ortada yuvarlak bir çıkmaz, sağda bir yan çatal); hepsinin sonunda geri vitesi olmayan denizaltının dönebileceği kadar geniş bir cep vardır. Keskin açılı kavşaklar da dönebilecek kadar geniş açılır.
- Doğru yer: tek bir doğru yer vardır, ağın sağ üst köşesinde, tek bir dar geçitle girilen bir açıklıkta duran bir araştırma istasyonu (ayaklar üstünde platform, ışıklı pencereli kubbe, iki modül, tepesinde sıcak renkli bir işaret ışığı olan direk). En kısa doğru yol yaklaşık 900 m'dir (Tam hızla 3,5 dakika). ❓ AÇIK: istasyona varınca ne olacağı (kurtulma) henüz tasarlanmadı ve kurulmadı.
- Minimap: ağın tepeden görünen bir haritası (yollar, açıklıklar, istasyon) ve denizaltının yeri ile yönü oyunun içinde hazırdır. 🟡 Kullanıcı kararı: dümen konsolunda DIFF şalteri ile torpido joystiği arasındaki boş alana gömülü, çerçeveli, sekizgen bir fosfor yeşili sonar ekranında gösterilir (bkz. Sonar minimap ekranı).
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

🟡 İki şalter de direksiyon gibi tutulur: nişangâh şaltere gelince sarıya döner ve üstünde yeşil “HIZ KOLU” ya da “YÜKSEKLİK KOLU” yazısı (diğer yazılar gibi büyüyerek) çıkar, sol tuş basılı tutulup bakış yukarı kaldırılınca şalter ileri, aşağı indirilince geri gider. Her şalteri bir anda bir oyuncu tutar; başkası tutuyorsa nişangâh soluk sarı görünür.

🟡 Denizaltı ilerlerken gövde hafifçe sağa-sola yalpalar ve burnu hafifçe iner-kalkar; durunca bu salınım çok azalır. Sağa dönerken sağa, sola dönerken sola doğru yatar (en fazla 6°). Oyuncunun başı yatışa karşı dik kaldığı için kabin dönüşe doğru yatıyormuş gibi görünür (burnun eğimi ise bakışa aynen yansır). Oyuncular kabinde yine düz zeminde yürür.

🟡 Konsol yerleşimi (kullanıcı çizimi), soldan sağa: üç düğmeli pano, ikişerli iki sıra halinde dört küçük gösterge, ortada direksiyon, direksiyonun hemen sağında hız (SKOR) ve burun (DIFF) şalterleri, en sağda torpido joystiği. Altta ortada kapalı kablo dolabı, sağındaki kapakta bakım kartı vardır.

🟡 Direksiyonun solundaki göstergeler canlıdır: ibreler sürekli hafifçe titrer, değer değişince gecikip yerine oturur. Üst sırada soldaki saat (üzerinde RUL yazar) hızı, sağdaki KURS pusula gibi yönü (tam tur = tam dönüş) gösterir; alt sırada METR derinliği, RUL direksiyon açısını gösterir. Hız arttıkça titreme biraz artar.
🟡 Göstergelerin titremesi sertleşti (kullanıcı kararı): ibreler daha geniş ve daha hızlı titrer.

🟡 Direksiyonun tam ortasında, göbeğin üstünde küçük bir merkez işareti vardır (koyu halka içinde fildişi nokta); direksiyonla birlikte döner ve ortayı belli eder. Jantın üstünde, aralarında 120° olan üç boğumlu lastik tutamaç vardır (kullanıcı kararı): direksiyon düzken en üstteki (saat 12) koyu kırmızı, diğer ikisi (saat 4 ve 8) koyu hardal sarısıdır; renkler soluk, göze batmaz. Tutamaçlar direksiyonla birlikte döner, böylece kırmızı tutamaçtan direksiyonun ne kadar kırık olduğu ve ne zaman düz olduğu bir bakışta okunur.

🟡 Direksiyon fiziksel bir kontroldür; oturma ya da dümene geçme yoktur. Oyuncu nişangâhı direksiyonun herhangi bir yerine (jant, kollar, göbek; en fazla 2,2 m uzaktan) getirince nişangâh sarıya döner ve üstünde yeşil “DİREKSİYON” yazısı büyüyerek çıkar; nişangâh direksiyonda (bakarken ya da tutarken) 2 saniyeden uzun kalırsa yazı küçülerek kaybolur, nişangâh sarı kalır; başka yere bakıp geri gelince yazı yeniden çıkar (kullanıcı kararı; hız ve yükseklik kollarının yazıları da aynı). Sol tuşa basılı tutunca o nokta tutulur: nişangâh ortada sabit kalır, bakış fareyle her zamanki gibi döner ve direksiyon, tutulan nokta nişangâhın gösterdiği yere doğru bakacak şekilde döner (saat yönü = sağa, tersi = sola). Tuş bırakılınca direksiyon kaldığı açıda durur; kendiliğinden ortalanmaz. Direksiyon en fazla 135° döner; tam kırıldığında Yarım hızda denizaltı saniyede 10° döner (dönüş hızı direksiyon açısıyla ve hızla orantılıdır). Direksiyonu bir anda yalnızca bir oyuncu tutar; başkası tutuyorsa nişangâh soluk sarı görünür ve tutulamaz. Tutan oyuncu uzaklaşırsa veya oyundan çıkarsa direksiyon bırakılır.

🟡 Direksiyonu tutarken de oyuncu kendi elini, kolunu ya da gövdesini hiç görmez; yalnızca direksiyonun döndüğünü görür. Diğer oyuncu direksiyonun aynı açıyla döndüğünü görür.

🟡 Dümenci yönü, hızı ve derinliği ayarlayarak kayalıkların arasından geçer (kayalar denizaltıyı durdurur; hasar henüz yoktur). Mürettebat arkadan gelen Amerikan torpidosundan manevrayla (denizaltıyı çevirip döndürerek) kaçar; karşıdan gelen tehditlere karşı kendi torpidosunu atar (bkz. Karşı torpido).

❓ AÇIK — Eski kural: mürettebat temas ekranını ve kapaklı ön konsol düğmesini birlikte kullanarak torpidoyu patlatabilir. Düğme sahneden kaldırıldı; bu kuralın torpido joystiği yanında geçerli kalıp kalmadığına karar verilmedi.

⬜ Amerikan sonarı başlangıçta çalışmaz. İlk bulmacada oyuncular kitabın işaretini cihazdaki ayarla eşleştirir ve soğutmayı çalıştırır. Sonraki kısa bulmacalar dümen ve torpido panelini yeniden çalıştırır. Oksijen basıncının kuralları *Oksijen basınç istasyonu* bölümündedir.

## Açılış introsu

🟡 Oyun açılınca, kabine girmeden önce yaklaşık 62 saniyelik bir açılış introsu oynar. Oyunun kendi görüntüsüyle, oyunun içinde oynar (ayrı bir video dosyası değildir). Sırası:
1. **Madalya (11,8 sn):** Simsiyah ekranda özgün bir “PROJECT SILENT” madalyası belirir. Kalay rengi metaldir: perçinli dış halka, “UNITED STATES NAVY” ve “SILENT SONAR PROGRAM” yazıları, lacivert mine zemin üstünde yandan denizaltı silüeti, pruvanın önünde sönerek kesilen üç sonar yayı (“sessiz” fikri), iki yaprak dalı ve pirinç bir yıldız. Arka yüzde pusula çentikleriyle çevrili beş kanatlı pirinç pervane ve gömme PROJECT SILENT yazısı bulunur. İki yüzdeki işleme ve tırtıllı kenar, metal ışığı yakaladıkça görünür. Madalya bir tam tur döner ve yüzü kameraya dönünce kenarında bir parlama ve metal bir çınlama olur. Altında “PROJECT SILENT” başlığı çıkar ve fosfor yeşili ince bir çizgi dolar.
2. **Dosya ekranı (10,5 sn):** Yeşil fosfor bir ABD Donanması istihbarat veritabanı. “FILE 0417-S // PROJECT SILENT”, durum: **STOLEN**, son görülme Norfolk, iki kişi. İki şüphelinin kartı vardır; yüzleri ve adları karartılmıştır, kökenleri SSCB'dir. En altta “A> TRACE LAST CONTACT” yazılır.
3. **Harita (9,8 sn):** Kıyı çizgileri, koordinat ızgarası ve deniz derinlik eğrileri olan fosfor yeşili Kuzey Atlantik takip haritası. Parlak bir uç Norfolk’tan GIUK geçidine doğrulanmış izi kesintisiz çizer, nişangâh son temasa kilitlenir, “LAST CONTACT” kutusu açılır ve daha soluk, kesik çizgili tahmini rota Severomorsk'a (Sovyet suları) uzanır.
4. **Dalış (8,8 sn):** Dışarıdan denizaltı. Kamera pruvanın önünden, projektörlerin ışığında başlar, kanyonun içinde gövdenin yanından kuleye doğru süzülür.
5. **Kabin (10 sn):** İçeride, kıçtan bakılır. İki ajan arkadan görünür: biri dümende, biri sonar ekranlarının başındadır. Sonunda tavan lambaları titrer.
6. **Sonar açılıyor (6,5 sn):** Tüp ısınır, açılış satırları akar, “U.S. NAVY · SILENT SONAR SYSTEM” yazısı çıkar. Dairesel tarama, kıçtan yaklaşan üç teması gösterir (görsel anlatım; yeni bir mekanik değildir).
7. **Başlık (5 sn):** Siyah zeminde “PROJECT SILENT” (oyunun adı).

🟡 Seslendirme (kullanıcı kararı): intro boyunca bir Sovyet irtibat ajanı telsizden mürettebata durumu anlatır. Ses Rusça, altyazı Türkçedir; replikler sahnelere göre 11 ayrı parçadır (madalya: Project Silent nedir; dosya: çalındı, Norfolk'ta fark edildiniz; harita: donanma arıyor, rota Severomorsk; dalış: derinde ve sessiz kalın; kabin: cihaz huysuz — enerji, soğutma, güvenlik; tekne arıza verecek, birlikte kalın; sonar: arkanızdalar; başlık: iyi şanslar, vatan bekliyor). Metin `Assets/Audio/Intro/Voice/VOICE_LINES.md` dosyasındadır; kayıtlar kullanıcının (MiniMax). Her replik kendi sahnesinin belli bir anında başlar ve çalarken ekranın altında, alt siyah bandın üstünde Türkçe altyazısı görünür; introyu atlamak sesi ve altyazıyı da söndürür. Sahne süreleri replikler sığacak şekilde uzatıldı (intro ~49 sn'den ~62 sn'ye).

🟡 **Tab** basılı tutulunca sağ üstte bir bar dolar ve dolunca intro atlanır (yaklaşık 1,2 sn; kullanıcı kararı); Space, Enter ya da Esc de introyu hemen atlar (kısa bir karartma ile). Sağ üstte “TAB BASILI TUT - GEÇ” yazar, altında bar vardır. Intro her açılışta bir kez oynar; oksijen patlamasından sonraki yeniden başlamada tekrar oynamaz. Intro bitene kadar oyun başlamaz: oksijen, zorunlu olaylar ve oyuncunun doğuşu introdan sonra başlar. Intro sırasında bir arkadaşın odasına katılan oyuncunun introsu, kabine girdiği anda kapanır. Ekran yazıları VT323, madalya ve oyun başlığı sade, geniş harf aralıklı beyaz harflerdir. Sesler kodla üretilir: derin gövde uğultusu, madalya çınlaması, terminal tıkırtıları, tüp vızıltısı, sonar ping'i, başlık vuruşu. Ses ve görüntü henüz oyuncularla denenmedi.

## Başlangıç eğitimi (telsizdeki ses)

🟡 Intro bittikten ve iki oyuncu da kabine girdikten birkaç saniye sonra kabinin ışıkları elektrik kesilmiş gibi koyulaşır (kapkaranlık değil). Normal elektrik kesintisinde yanık kalan lambalar da eğitim boyunca söner: dümen kablo dolabının lambası ile dümendeki durum ışığı (yalnızca kablo dersinde yanar, çünkü lamba rengi bulmacanın kendisidir) ve sigorta panosunun küçük lambaları (yalnızca sigorta dersinde yanar); eğitim bitince eski hâllerine döner. Açılış konuşması sırasında hiçbir yere spot düşmez, kabin karanlıktır; spotlar ilk dersle başlar. Eğitim süresince denizaltı yerinde durur (hız kolu ayarlanabilir ama tekne ilerlemez, dönmez, derinlik değiştirmez); eğitim bitince hız kolunun gösterdiği hıza çıkarak yola koyulur. Sonar masasının üstündeki telsiz (şimdilik yer tutucu bir küp; sonra telsiz modeli gelecek) titreyerek konuşmaya başlar; ses boğuk ve hafif cızırtılı bir telsiz sesidir, ekranın altında Türkçe altyazısı görünür. Konuşan, mürettebatı yola çıkmadan önce sınayan merkezdeki yoldaştır ve iki oyuncuya birlikte hitap eder.

🟡 Bulmacalar sırayla, birer kez tetiklenir: telsiz ayarı (iki düğme ve yön tuşu, mors sinyali gelene kadar; spot telsizde), mors kodu (kelimeyi duvardaki tebeşir tablosuyla çözüp sonarın klavyesine yazmak; spotlar aynı anda telsizde, soldaki sonar ekranı ve klavyede ve sağdaki mors tablosunda), dümen kablo dolabı (spot dolapta ve kabloların sağındaki bilgi kâğıdında), sigorta kutusu (elektrik gerçekten kesilir), oksijen (iki kişilik boşaltma, basınç yüzde 62'den başlar). O an hangi bulmaca öğretiliyorsa yalnızca onun parçalarına tavandan sıcak spot ışıkları düşer. Periskopun oynanışı olmadığı için eğitimde yoktur.

🟡 Yönlendirme (kullanıcı kararı): o derste kullanılması gereken eşyalar beyaz bir dış çizgiyle (outline) parlar ve dikkat çeksin diye yumuşakça yanıp söner (yaklaşık 1,2 saniyede bir parlak–soluk–parlak): telsiz dersinde iki düğme ve yön tuşları; o görev bitince bunlar söner ve mors dersinde klavyenin tuşları parlar; kablo dersinde dört fiş; sigorta dersinde pano kapağı ve şalterler; oksijen dersinde iki pompa kolu. Ders değişince önceki eşyaların parlaması kalkar; eğitim bitince ya da atlanınca hepsi söner.

🟡 Her bulmacada telsiz önce görevi anlatır (hafifçe hikâyeye bağlayarak). Oyuncular 20 saniye içinde çözemezse ya da yanlış bir şey yaparsa (yanlış kod, yanlış kablo, yanlış sigorta, pompayı erken bırakmak) ses bir ipucu verir. Üç ipucu vardır: her biri öncekinden daha sert bir azarlamayla ve daha çok şey söyleyerek gelir; üçüncüsü bıkmış bir şekilde her şeyi adım adım anlatır. Üçüncüden sonra başka ipucu gelmez.

🟡 Tekrar ve atlama (kullanıcı kararı): eğitim oyun bir kez açıldığında bir kez oynar; oksijen patlamasından sonraki yeniden başlamada tekrar oynamaz, oyun kapatılıp yeniden açılınca yine oynar. Herhangi bir oyuncu **Tab**’ı yaklaşık 2 saniye basılı tutarak eğitimi iki oyuncu için de atlayabilir; eğitim boyunca sağ üstte “TAB BASILI TUT · EĞİTİMİ ATLA” yazar; altında soluk bir şerit vardır ve Tab basılı tutuldukça şeridin içinde bir bar soldan sağa dolar. Atlanınca telsiz kesilir, ışıklar gelir, denizaltı yola çıkar ve zorunlu olaylar normal zamanlayıcılarıyla başlar; dersin bilerek bozduğu bir şey varsa (kablo arızası, elektrik kesintisi, yüksek oksijen basıncı) önce düzeltilir.

🟡 Eğitim boyunca güvenlik: zorunlu olayların kendi zamanlayıcıları bekler (elektrik kesintisi, kablo arızası, kod değişimi kendiliğinden başlamaz), dümen kablolarında ikinci yanlış kısa devre yapmaz (normal yanlış sayılır), oksijen basıncı tehlikeli bölgeye çıkmaz.

🟡 Bütün bulmacalar çözülünce ses "sanırım sinyal bozucu kullanıyorlar, buradan sonra yalnızsınız yoldaşlar" der, telsiz cızırtıyla kesilir ve kabinin ışıkları geri gelir. Zorunlu olaylar bundan sonra normal zamanlayıcılarıyla başlar (ilki en az 60 sn sonra).

🧪 Repliklerin metni Assets/Audio/Tutorial/Voice/TUTORIAL_LINES.md dosyasındadır (22 replik). Şimdiki sesler Windows'un Türkçe metin okuma sesiyle (Tolga) üretilmiş yer tutuculardır; ekip aynı adlarla kendi kayıtlarını koyacak. Geliştirme sürümünde tek oyuncuyla 6 saniye sonra başlar (test için).

## Oyuncular ve bağlantı

🟡 Oyun iki kişiliktir ve menüsüzdür: oyun açılınca açılış introsu oynar (yukarıda), ardından oyuncu doğrudan kabine girer ve kendi denizaltısının sahibi (host) olur. Arkadaşını Steam üzerinden davet eder; şimdilik Valve'ın test uygulaması Spacewar (480) kullanılır, bu yüzden arkadaş daveti kabul etmeden önce oyunu açmış olmalıdır. Daveti kabul eden oyuncu kendi kabininden çıkar ve arkadaşının kabinine katılır. Bağlantı koparsa kendi kabinine geri döner. Kabin en fazla iki kişiliktir.

🟡 F2 tuşu Steam arkadaş listesini açar; listeden DAVET ile çağrı gönderilir. Steam katmanı (Shift+Tab) açıksa oradan da davet edilebilir. Ekranın sol üstündeki küçük satır Steam adını ve bağlantı durumunu gösterir.

🟡 Oyuncular birinci şahıs bakışla kabinde yürür: WASD ile yürür, fare ile bakar. Shift basılı tutulursa koşar (yürüme 2 m/s, koşma 4 m/s); koşarken aynı yürüme animasyonu iki kat hızlı oynar. Zıplama yoktur. Esc imleci serbest bırakır, tıklayınca bakış geri gelir. Host sonarın yanında başlar, arkadaşı kural kitabının yanında.

🟡 Çömelme: Ctrl basılı tutulunca oyuncu çömelir (göz hizası ~0,7 m iner, yürüme 1 m/s'ye düşer, koşulamaz); bırakınca kalkar. Diğer oyuncu onu dizleri bükülmüş, ayakları yerde, gövdesi hafif öne eğik olarak çömelmiş görür.

🟡 Karakter gölgesi: her karakter (oyuncular ve introdaki denizaltıcılar) yalnızca bir ışıktan gölge düşürür: o an onu en güçlü aydınlatan gölgeli ışıktan (genelde en yakın tavan lambası). Lamba sönerse sıradaki en güçlü ışığa geçer; iki lamba arasında gölge ileri geri zıplamaz. Karakter yine bütün ışıklarla aydınlanır, yalnızca gölge tektir.

🟡 Yakınlaştırma: sağ fare tuşu basılı tutulunca görüş daralır (yaklaşık 2,4 kat yakınlaşma), uzaktaki şeyler daha iyi görünür; yakınlaştırılmışken fare daha yavaş döner.

🟡 Oyuncu birinci şahısta hiçbir uzvunu görmez (kol, el, gövde yok; dümen tutarken de). Gövdesinin gölgesi yine düşer. Ekranın ortasında büyükçe, keçeli kalemle çizilmiş gibi kenarları hafif düzensiz, kirli beyaz, düz yuvarlak bir nişangâh vardır; kullanılabilir bir şeye bakınca nişangâh (el ikonu yerine) sarıya döner ve hafifçe bir kez büyüyüp küçülür; başkası tutuyorsa soluk sarıdır; bir düğme tutulup çevrilirken iki yönlü sarı ok görünür. Nişangâh her zaman ekranın ortasındadır. Bakılan şeyin adı (ör. “SAĞ DÜĞME · 100”, “PERİSKOP”) yeşil yazıyla nişangâhın **üstünde** durur: nişangâhtan yukarı doğru küçükten büyüğe büyüyerek çıkar, bakış başka yere gidince aynı animasyonun tersiyle küçülerek nişangâha geri iner; aynı düğmenin değeri değişirken yazı yeniden canlanmaz. Kırmızı uyarılar (KISA DEVRE, İKİNCİ OYUNCU GEREKLİ, BASINÇ DÜŞÜK) aynı yerde aynı animasyonla çıkar. Adın altındaki beyaz açıklama satırları (kullanım talimatları ve “elektrik yok”, “başkası tutuyor” gibi durumlar) kaldırıldı (kullanıcı kararı). Diğer oyuncuyu ise tam vücut, yürüme ve durma animasyonlarıyla görür; diğer oyuncunun başı ve göğsü baktığı yöne döner.

✅ Oyuncu karakteri, referanstaki gibi yıpranmış zeytin-haki tulum ve koyu camlı bir gaz maskesi giyen kukuletalı bir Sovyet denizaltıcısıdır. Ekipmanında şu ayrıntılar görülür: göğüste boğumlu maske hortumu, kayışlar, sırtta çanta, lastik eldiven ve botlar, sol kolda kırmızı yıldız. Durma ve yürüme animasyonları bu karaktere özeldir; yürüyüş adımı 2 m/s yürüme hızına göre ayarlıdır.

## Ayarlar (ses çarkları ve çıkış)

🟡 Oyunda menü arayüzü yoktur; ayarlar kabindeki çarklarla yapılır (kullanıcı kararı).

🟡 **Çıkış çarkı:** kıç bölmedeki basınç kapısının çarkı (K-04) oyundan çıkıştır. Oyuncu nişangâhla çarka bakınca nişangâh sarıya döner ve üstünde “ÇIKIŞ” yazar. **E** basılı tutulunca çark ağır ağır dönmeye başlar, gıcırtılı, cırcırlı bir metal dönme sesi çıkar; yaklaşık 2,5 saniye basılı tutunca çark bir tur ve biraz daha döner, tok bir kilit sesiyle durur ve oyun kapanır. Daha önce bırakılırsa çark geri döner. Yalnız çarkı çeviren oyuncu oyundan çıkar.

🟡 **Ses çarkları:** kapının solunda, kapı ile ranza arasında, kapı çarkının küçük üç kopyası alt alta durur: üstte efekt sesi, ortada müzik sesi, altta konuşma sesi. Direksiyon gibi kullanılır: nişangâhla bakıp sol tuş basılı tutulur ve bakışla çevrilir; saat yönü sesi açar, ters yönü kısar. %0’dan %100’e yaklaşık 300° döner; çarkın dönüklüğü seviyeyi gösterir, her %5’te küçük bir cırcır tıkı duyulur. Nişangâhın üstünde ad ve seviye yazar (ör. “MÜZİK SESİ · %70”). Seviyeler oyuncunun kendi bilgisayarında saklanır, her oyuncu kendi sesini ayarlar.
- Efekt: konuşma ve müzik dışındaki bütün sesler.
- Müzik: introdaki müzik (uğultu, madalya çınlaması, başlık vuruşu). Oyun içinde henüz müzik yoktur.
- Konuşma: introdaki Rusça seslendirme ve eğitim telsizinin sesi.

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
- 2026-11-28 22:14 (UTC+3) — Turan (Claude Code) — Kullanıcı kararları: karşı torpido mekaniği kuruldu. Sonardaki oyuncu 360° temas ekranında Amerikan denizaltıları ve torpidolarını, ortada büyük nişangâhı görür; dümendeki oyuncu TORPEDA joystiğini sol tık basılı tutup fareyle nişangâhı oynatır, sağ tıkla ateşler (ekran burun yukarı, ateş serbest). Torpido sınırsız, 4 sn dolum; 4 isabette BATTIK ve oyun baştan; tehditler zorunlu event dalgaları, yalnız sonar açıkken gelir ve ilerler; arkadan gelen torpidodan manevrayla kaçma kuralı kalır; elektrik kesikken torpido ekranı söner, ateş yok. Joystik, dolum/sayı, tehditler ve radarla ilgili açık sorular kapandı; ekrandaki torpido sayısının anlamı açık kaldı. Sayılar 🧪.
- 2026-11-28 22:23 (UTC+3) — Codex — Açılış madalyasının arka yüz işlemesi, tırtıllı kenarı ve Kuzey Atlantik haritasındaki iz gösterimi güncellendi.
- 2026-11-28 22:54 (UTC+3) — Turan (Claude Code) — Kullanıcı kararları: torpido yalnızca Amerikan denizaltısından çıkar (dalgalar yalnız denizaltı: 1 → 1 → 2; hem denizaltı hem torpido vurulabilir); sağ tıkla ateş kalktı, joystiğin sağına kırmızı PUSK ateş düğmesi geldi (nişangâhla bakıp sol tık). Okunurluk: Amerikan torpidosu kırmızı ve büyük, denizaltı daha büyük, yeni temasta halka, isabetin geldiği yön kadran kenarında kırmızı yay; denizaltı 95 m'de durur (🧪).
- 2026-11-28 23:14 (UTC+3) — SefaSelim (Claude Code) — Kullanıcı kararları: oyunun adı Project Silent (başlık ekranı ve uygulama adı); el ikonu kalktı, kullanılabilir şeye bakınca nişangâh sarıya döner; nişangâh altındaki beyaz açıklama satırları kalktı, yeşil ad yazısı nişangâhın üstüne taşındı ve büyüyerek çıkar (uyarılar da); eğitimde kullanılacak eşyalar yanıp sönen beyaz dış çizgiyle parlar; eğitim oyun açılışında bir kez oynar (yeniden başlamada oynamaz) ve Tab basılı tutularak herkes için atlanabilir. Codex’in iki yüzlü madalyası ve gerçek kıyılı Kuzey Atlantik haritası introya katıldı.
- 2026-11-28 23:26 (UTC+3) — SefaSelim (Claude Code) — Kullanıcı kararı: duvardaki tebeşir mors tablosu işaret sayısına göre gruplandı (1, 2, 3 ve 4 işaretli harfler ayrı bloklar, yan yana); blokların duvardaki hizasını kullanıcı elle ayarlayacak.
- 2026-11-28 23:33 (UTC+3) — Turan (Claude Code) — Kullanıcı kararları: ateş düğmesi büyütüldü; Amerikan torpidosu %70 yavaş (2,7 m/s); denizaltının atışları arası iki katı (30 sn); isabette ekranda yazı çıkmaz, sarsıntı ve patlama sesi yeter.
- 2026-11-28 23:36 (UTC+3) — SefaSelim (Claude Code) — Kullanıcı kararları: direksiyon, hız kolu ve yükseklik kolu için de nişangâh üstünde büyüyerek çıkan yeşil ad yazısı (DİREKSİYON, HIZ KOLU, YÜKSEKLİK KOLU); direksiyonun düz konumunu gösteren, jantın tepesinde göze batmayan soluk bir bant.
- 2026-11-28 23:47 (UTC+3) — Turan (Claude Code) — Kullanıcı kararları: bizim torpido rakibin 3 katı hızında (8,1 m/s), ateşte hemen bizim denizaltıdan çıkıp kadranda görünerek gider ("gökten inme" hissi kalktı), yolda Amerikan temasının yanından geçerse patlar; patlama sesi uzaklığa göre değişir.
- 2026-11-28 23:49 (UTC+3) — SefaSelim (Claude Code) — Kullanıcı kararı: direksiyonun tepesindeki soluk bant kalktı; yerine jantta 120° aralıklı üç boğumlu lastik tutamaç geldi (üstte koyu kırmızı, iki yanda koyu hardal sarısı), direksiyonla birlikte döner.
- 2026-11-28 23:55 (UTC+3) — SefaSelim (Claude Code) — Kullanıcı kararları: direksiyon (ve kollar) üzerinde 2 saniyeden uzun kalınca ad yazısı kaybolur; nişangâh üstündeki yazılar geldikleri animasyonun tersiyle (küçülerek nişangâha inerek) gider.
- 2026-11-29 00:04 (UTC+3) — Turan (Claude Code) — Kullanıcı kararı: torpido savaşı sonar ekranına göre işler; denizaltımızın hareketi temasları ve nişan noktasını ekranda kaydırmaz, atış nişan alınan yere varır. Bunun sonucu olarak arkadan gelen torpidodan manevrayla kaçma kuralı kalktı (⛔).
- 2026-11-29 00:12 (UTC+3) — SefaSelim (Claude Code) — Kullanıcı kararları: menü arayüzü yok; kıç kapının çarkı E basılı tutulunca dönerek (sesiyle) oyundan çıkarır; yanında küçük üç çark efekt, müzik ve konuşma sesini direksiyon gibi çevrilerek ayarlar; intro Tab basılı tutulup sağ üstteki bar dolunca atlanır; eğitimdeki Tab barı görünür hale getirildi.
