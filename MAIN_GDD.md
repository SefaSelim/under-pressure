# Under Pressure — Ana GDD

**Son güncelleme:** 2026-11-28 10:29 (UTC+3)

Projenin tek ve yaşayan oyun tasarım belgesi. Yeni GDD dosyası açılmaz; bu dosya düzenlenir.
Durum etiketleri: ✅ yapıldı · 🟡 kısmen · ⬜ yapılmadı · ❓ AÇIK (kullanıcı kararı bekliyor) · ⛔ iptal · 🧪 deneme

## Oyunun özeti

🟡 **Under Pressure** 1980’lerde geçen, iki kişilik bir denizaltı kaçışıdır. İki Sovyet denizaltıcısı ele geçirdikleri Amerikan sonarını Sovyet sularına götürür. Başarılı bir kaçış için hedef süre 6–8 dakikadır.

## Oynanış döngüsü ve kontrol kılavuzu

⬜ Oyun *Keep Talking and Nobody Explodes* havasındadır: iki oyuncu denizaltıyı aynı anda yönetir, denizaltının içindeki kontrol kılavuzuna bakar ve modüller arasında koşturarak bulmacaları çözer.

⬜ Bulmacalar sistemlerin kilidini açar; çözülünce açılan sistem bundan sonra çalışmaya devam eder.

⬜ Bulmacalar genel olarak iki oyuncunun ortak çözmesini gerektirmez; bir oyuncu tek başına çözebilir. Oyun jamde sunulacağı için bulmacalar çok basittir. Bulmacalar en fazla 6–8 dakikalık oynayışa yayılır.

❓ AÇIK — Kullanıcının örnek fikirleri: (1) Sonar açılınca hangi torpidoların güvenli olmadığı izlenir. (2) İki oyuncu aynı anda kolu çekince fazla oksijen atılır; bu 1,5 dakikada bir yapılmazsa patlama olur. Oksijenin, ortak çözülmeyen bulmaca kuralına istisna olup olmadığı belli değildir.

## Radyo ve sonar

⬜ Kod bulma (radyo) ve sonar sistemi yan yanadır; bir oyuncu sistemi tek başına çalıştırır.

⬜ Sonar ekranı hedef frekans aralığını ve yönü yazar (örnek: 97–102 DOĞU). Dört yön vardır; frekanslar 0–200 arasındadır ve aralıklar dar seçilir. Oyuncu radyoyu bu aralığa ve yöne getirir.

⬜ Doğru aralık girilince sonar ekranında yazılacak kod görünür (örnek: SANCAK). Oyuncu kodu bilgisayar klavyesinden ya da sonar ekranının altındaki gemi klavyesinin tuşlarına fareyle basarak girer. Sonar açılır; arkadan gelen Amerikan torpidolarının canlı konumu görünür.

⬜ Frekans ve radyo sistemi 2 dakikada bir değişir; frekans ayarı yeniden kurulur.

🟡 İstasyonun modeli hazırdır: radyoda geniş ekran, iki büyük döner düğme (soldaki 0–100, sağdaki 100–200 kadranlı; sayılar 20’şer, çizgiler 10’ar), dört yön düğmesi (K, D, G, B), kilit lambası ve sinyal ibresi; sonar konsolunda temas ekranının yanında kod ve giriş ekranları, altında A–Z, SİL ve GİR tuşlu klavye.

❓ AÇIK — Hedef aralığın iki düğmeyle nasıl girileceği (sol alt sınır, sağ üst sınır sayılırsa aralık 100’ü içermek zorundadır; örneğin 40–45 girilemez), kod kelimeleri (klavyede Ç, Ğ, İ, Ö, Ş, Ü yoktur) ve bu modülün aşağıdaki kıç cihaz soğutma bulmacasıyla ilişkisi.

❓ AÇIK — Sahnedeki dümen konsolundan kapaklı torpido düğmesi, I ve II onarım düğmeleri, derinlik kolu ve arıza seçicisi kaldırıldı; dümen ve torpido ile ilgili aşağıdaki kuralların geçerli kalıp kalmadığı belli değildir.

## Kabin ve görüş

🟡 Kabin yıpranmış zeytin yeşili metal, krem rengi borular, analog ibreler ve fosfor yeşili ekranlarla kurulur. Kıçtaki Amerikan cihazı kayışla bir masaya sabitlenmiştir. Karşısında resimli kural kitabı, ileride yan yana dinleme (sonar) konsolu ve radyo, çift kollu oksijen istasyonu ve dümen vardır. Oyuncular orta geçitten birbirlerini görebilir. Dümenci dik kayalıkları doğrudan ön camdan, yaklaşan torpidoları ise mürettebat analog ekrandan takip eder.

🟡 Kabin ışığı Blender kabin renderını görsel hedef alır: tavandaki üç lambadan aşağı düşen sıcak, yumuşak ışık ve yumuşak gölgeler; tavana ve duvarlara sekmiş sıcak dolgu; kıçtaki sonar masasının arkasından hafif sıcak dolgu; ön camdan içeri sızan soğuk, camgöbeği su ışığı. Camın dışı gökyüzü değil, derin sudur.

🟡 Su altı ortamı çok karanlık, koyu mavi-yeşildir ama dümdüz siyah değildir: yukarı bakınca uzaktaki yüzeyden sızan soluk camgöbeği ışık, yavaşça kayan koyu dalga lekeleri ve hafif ışık hüzmeleri görünür; yatay ve aşağı bakınca su neredeyse siyah bir derinliğe döner. Dışarıdaki her şey yaklaşık 12 metreden sonra suya karışmaya başlar ve 70 metrede tamamen kaybolur; böylece uzak kayalıklar katman katman silüet olarak okunur. Kabinin içi bu sisten etkilenmez.

🟡 Başlangıç bölgesi dik kayalıklı bir kanyonun içindedir: iki yanda gövdeden 9–12 m uzakta yükselen duvarlar, yaklaşık 45–50 m ileride iki kaya payandasının çerçevelediği geniş bir açıklık, daha ileride üstte bir kaya rafı ve onun altına inen bir hendek, zeminde kum ve kayalar. Arkaya bakınca da kanyon sürer.

🟡 Kanyon ağı (labirent): başlangıç bölümünden sonra kanyon tek bir gövdeden ikiye, sonra üç-dört kola ayrılır; kollar birbirine tekrar tekrar bağlanır, aralarında elmas biçimli kaya adaları kalır. Klasik labirentten farkı, aynı yere birden çok yoldan gidilebilmesidir. Ağ yaklaşık 500 m genişliğinde ve 950 m uzunluğundadır; toplam ~3,6 km yol, 17 geçit vardır. Geçitler 21–31 m genişliğindedir (harita aynı kalarak her geçit 5 m genişletildi).
- Açıklıklar: beş geniş açık alan (yarıçap 36–44 m), her biri üç-dört yola bağlanır; zemininde birkaç kaya bloğu, içinde denizanaları ve büyük balıklar vardır. Biri (en geniş ve en düz kolun sonundaki) bir tuzaktır: oradan yalnızca çıkmaz bir yol devam eder.
- Çıkmazlar: üç çıkmaz sokak vardır (sol üstte geri kıvrılan bir kanca, ortada yuvarlak bir çıkmaz, sağda bir yan çatal); hepsinin sonunda geri vitesi olmayan denizaltının dönebileceği kadar geniş bir cep vardır. Keskin açılı kavşaklar da dönebilecek kadar geniş açılır.
- Doğru yer: tek bir doğru yer vardır, ağın sağ üst köşesinde, tek bir dar geçitle girilen bir açıklıkta duran bir araştırma istasyonu (ayaklar üstünde platform, ışıklı pencereli kubbe, iki modül, tepesinde sıcak renkli bir işaret ışığı olan direk). En kısa doğru yol yaklaşık 900 m'dir (Tam hızla 3,5 dakika). ❓ AÇIK: istasyona varınca ne olacağı (kurtulma) henüz tasarlanmadı ve kurulmadı.
- Minimap: ağın tepeden görünen bir haritası (yollar, açıklıklar, istasyon) ve denizaltının yeri ile yönü oyunun içinde hazırdır ama hiçbir yerde gösterilmez. ❓ AÇIK: nerede gösterileceğine kullanıcı karar verecek.
- Uzaktaki kayalar suyun içinden yumuşakça belirir: görüş ~85 m'ye kadar kademeli açılır ve kayalar uzakta tam arkalarındaki suyun rengine karışır (sert kenarlı koyu siluetler yok).
- Balık sürüleri yollar boyunca, denizanaları ve büyük balıklar açıklıklarda tekrar eder. Kayalar, deniz tabanı ve kanyon duvarları denizaltıyı durdurur (bkz. Sürüş — çarpma); denizaltı ağın dışına çıkamaz; hasar henüz yoktur.

🟡 Pruvada dışarıdaki suya bakan iki projektör ve geniş, zayıf bir dolgu ışığı vardır; dümenci önündeki kaya yüzlerini bu ışıkta görür. Pruvanın altından ve kıçtan arada bir kabarcık öbekleri yükselir.

🟡 Su canlıdır ama oyunu etkilemez: denizaltının çevresinde dolaşan ve gövdeden kaçınan küçük gümüşi balık sürüleri, uzun döngülerle ağır ağır yüzen birkaç büyük balık ve soluk camgöbeği ışıkla nabız gibi parlayan denizanaları vardır. Bunlar yalnızca görseldir; çarpışmaz, ağ üzerinden eşlenmez.

🟡 Ekranda çok hafif film greni, isteğe bağlı hafif bir pikselleşme (şu an kapalı; açılınca göstergeler ve kitap okunur kalır) ve yalnızca kenarlarda belli belirsiz bir renk kayması vardır (1980'ler optiği ve low-poly görünüm hissi); kabinin okunurluğunu bozan bükme efektleri kullanılmaz.

🟡 Ön cam yansıma yapmaz; dümenci dışarıyı doğrudan görür. Camın ardındaki su hafifçe dalgalanır ve ışığı yavaşça değişir. Pruvanın önünde sürekli süzülen, yavaşça batan küçük deniz karı parçacıkları vardır; denizaltı ilerledikçe aralarından geçer. Yakındaki nesneler (dümen, eller) dalgalanmaz.

## Sürüş, takip ve kısa arızalar

🟡 Denizaltı gerçekten ilerler. Hızı, direksiyonun sağındaki kademeli hız şalteri (SKOR) belirler: Dur 0, Yavaş 1,5, Yarım 3, Tam 5 m/s. Şalter bırakılınca en yakın kademeye oturur; hız yeni kademeye yavaşça (saniyede 0,6 m/s) ulaşır. Oyun Yarım (3 m/s) ile başlar. Duran denizaltı direksiyonla dönmez; dönüş hızı hızla orantılıdır.

🟡 Burun şalteri (DIFF, hız şalterinin sağında) burnu aşağı veya yukarı eğer: ileri itilince burun aşağı, geri çekilince yukarı; en fazla 10°. Burun yeni açıya yavaşça (saniyede 4°) gelir ve denizaltı burnunun baktığı yöne, o açıyla ilerler: burun yukarıdayken tırmanır, aşağıdayken dalar. Oyuncunun bakışı burunla birlikte eğilir, böylece pencereden gidilen yön görünür. Derinlik başlangıca göre 8 m aşağı ile 5 m yukarı arasında sınırlıdır (koridorun tabanının biraz üstü ile kaya çıkıntılarının altı); deniz tabanı daha yüksekte olduğu yerlerde taban durdurur. Şalter bırakıldığı yerde kalır.

🟡 Çarpma: denizaltının gövdesi kayalardan, deniz tabanından ve kanyon duvarlarından geçemez. Gövdenin hiçbir parçası (pencereler, burun, kule) kayanın içine giremez. Kayaya saniyede 1 m'den hızlı çarpınca denizaltı çarptığı yüzeyden geri teper: önden çarpınca geriye, yandan çarpınca karşı tarafa atılır ve burnu kayadan öbür yana döner (tam hızda yaklaşık 1,5–3 m). Önden çarpınca hız sıfırlanır; açılı çarpınca hızının bir kısmı kayanın boyunca kalır, böylece duvar dibinden giderken denizaltı sekerek ilerler. Geri vites olmadığı için geri tepme dönecek yer açar. Çok sığ açıyla değince (saniyede 1 m'den yavaş) kayanın boyunca sürtünerek kayar. Kayaya dayanmışken direksiyonla dönülebilir; dönüş kayaya sıkışırsa gövde kendiliğinden biraz geri kayar, böylece birkaç saniyede kurtulur. Kanyon ağının dışına çıkılamaz: duvar kayalarının arasındaki boşluklar ve başlangıcın arkası görünmez bir sınırla kapalıdır. Her yeni çarpmada kabindeki herkes gövdeden gelen boğuk bir çarpma sesi duyar ve ekranı kısa bir süre sallanır; ikisi de çarpma hızıyla güçlenir. Gövde kayaya sürtünürken ya da duvar dibinden sekerek giderken (son temastan sonra bir saniye boyunca) sarsıntı sürer ve boğuk çarpma sesleri aralıklarla tekrar eder; sürtünme ne kadar sertse o kadar sık ve güçlü. Büyük çarpma sesi, gövde kayadan bir buçuk saniye ayrılıp yeniden çarptığında tekrar çalar. Hasar ve su alma henüz yoktur.

🟡 İki şalter de direksiyon gibi tutulur: nişangâh şaltere gelince el ikonu çıkar, sol tuş basılı tutulup bakış yukarı kaldırılınca şalter ileri, aşağı indirilince geri gider. Her şalteri bir anda bir oyuncu tutar; başkası tutuyorsa el soluk görünür.

🟡 Denizaltı ilerlerken gövde hafifçe sağa-sola yalpalar ve burnu hafifçe iner-kalkar; durunca bu salınım çok azalır. Sağa dönerken sağa, sola dönerken sola doğru yatar (en fazla 6°). Oyuncunun başı yatışa karşı dik kaldığı için kabin dönüşe doğru yatıyormuş gibi görünür (burnun eğimi ise bakışa aynen yansır). Oyuncular kabinde yine düz zeminde yürür.

🟡 Direksiyonun yanındaki göstergeler canlıdır: ibreler sürekli hafifçe titrer, değer değişince gecikip yerine oturur. KURS pusula gibi yönü gösterir (tam tur = tam dönüş), METR derinliği, sağdaki RUL direksiyon açısını, en soldaki saat (üzerinde yine RUL yazar) hızı gösterir. Hız arttıkça titreme biraz artar.

🟡 Direksiyon fiziksel bir kontroldür; oturma ya da dümene geçme yoktur. Oyuncu nişangâhı direksiyonun herhangi bir yerine (jant, kollar, göbek; en fazla 2,2 m uzaktan) getirince nişangâh noktası kaybolur, yerine nişangâhla aynı keçeli kalem görünümünde (dış çizgisiz, kirli beyaz, yumuşak koyu haleli) kapalı, kavrayan bir yumruk ikonu gelir; yalnızca parmak araları ve başparmak ince koyu çizgiyle belirtilir; direksiyon tutulduğu sürece de bu ikon kalır. Sol tuşa basılı tutunca o nokta tutulur: nişangâh ortada sabit kalır, bakış fareyle her zamanki gibi döner ve direksiyon, tutulan nokta nişangâhın gösterdiği yere doğru bakacak şekilde döner (saat yönü = sağa, tersi = sola). Tuş bırakılınca direksiyon kaldığı açıda durur; kendiliğinden ortalanmaz. Direksiyon en fazla 135° döner; tam kırıldığında Yarım hızda denizaltı saniyede 10° döner (dönüş hızı direksiyon açısıyla ve hızla orantılıdır). Direksiyonu bir anda yalnızca bir oyuncu tutar; başkası tutuyorsa el ikonu soluk görünür ve tutulamaz. Tutan oyuncu uzaklaşırsa veya oyundan çıkarsa direksiyon bırakılır.

🟡 Direksiyonu tutarken de oyuncu kendi elini, kolunu ya da gövdesini hiç görmez; yalnızca direksiyonun döndüğünü görür. Diğer oyuncu direksiyonun aynı açıyla döndüğünü görür.

🟡 Dümenci yönü, hızı ve derinliği ayarlayarak kayalıkların arasından geçer (kayalar denizaltıyı durdurur; hasar henüz yoktur). Mürettebat bir Amerikan torpidosundan manevrayla kaçabilir veya temas ekranını ve kapaklı ön konsol düğmesini birlikte kullanarak torpidoyu patlatabilir.

⬜ Amerikan sonarı başlangıçta çalışmaz. İlk bulmacada oyuncular kitabın işaretini cihazdaki ayarla eşleştirir ve soğutmayı çalıştırır. Sonraki kısa bulmacalar dümen ve torpido panelini yeniden çalıştırır. Oksijen alarmı yaklaşık 90 saniyede bir, düz bir kesitte gelir. Denizaltı son yönünde ve derinliğinde süzülürken iki oyuncu ayrı kolları aynı anda tutarak tüpü boşaltır. Alarm ışığı ve ibre sonucu birlikte gösterir.

## Oyuncular ve bağlantı

🟡 Oyun iki kişiliktir ve menüsüzdür: oyun açılınca oyuncu doğrudan kabine girer ve kendi denizaltısının sahibi (host) olur. Arkadaşını Steam üzerinden davet eder; şimdilik Valve'ın test uygulaması Spacewar (480) kullanılır, bu yüzden arkadaş daveti kabul etmeden önce oyunu açmış olmalıdır. Daveti kabul eden oyuncu kendi kabininden çıkar ve arkadaşının kabinine katılır. Bağlantı koparsa kendi kabinine geri döner. Kabin en fazla iki kişiliktir.

🟡 F2 tuşu Steam arkadaş listesini açar; listeden DAVET ile çağrı gönderilir. Steam katmanı (Shift+Tab) açıksa oradan da davet edilebilir. Ekranın sol üstündeki küçük satır Steam adını ve bağlantı durumunu gösterir.

🟡 Oyuncular birinci şahıs bakışla kabinde yürür: WASD ile yürür, fare ile bakar. Shift basılı tutulursa koşar (yürüme 2 m/s, koşma 4 m/s); koşarken aynı yürüme animasyonu iki kat hızlı oynar. Zıplama yoktur. Esc imleci serbest bırakır, tıklayınca bakış geri gelir. Host sonarın yanında başlar, arkadaşı kural kitabının yanında.

🟡 Oyuncu birinci şahısta hiçbir uzvunu görmez (kol, el, gövde yok; dümen tutarken de). Gövdesinin gölgesi yine düşer. Ekranın ortasında büyükçe, keçeli kalemle çizilmiş gibi kenarları hafif düzensiz, kirli beyaz, düz yuvarlak bir nişangâh vardır; tutulabilir bir şeye bakınca nokta yerini el ikonuna bırakır. Nişangâh her zaman ekranın ortasındadır. Diğer oyuncuyu ise tam vücut, yürüme ve durma animasyonlarıyla görür; diğer oyuncunun başı ve göğsü baktığı yöne döner.

🟡 Oyuncu karakteri koruyucu tulumlu, kukuletalı ve iki camlı gaz maskeli bir Sovyet denizaltıcısıdır: göğüste boğumlu maske hortumu, kayışlar, sırtta çanta, lastik eldiven ve botlar, sol kolda kırmızı yıldız. Durma ve yürüme animasyonları bu karaktere özeldir; yürüyüş adımı 2 m/s yürüme hızına göre ayarlıdır.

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
- 2026-11-28 04:48 (UTC+3) — SefaSelim (Claude Code, Codex'in yarım işiyle) — Oyuncu karakteri koruyucu tulumlu, gaz maskeli denizaltıcıyla değiştirildi; durma ve yürüme animasyonları yenilendi. Ağ altyapısı aynı.
- 2026-11-28 05:25 (UTC+3) — SefaSelim (Claude Code) — Kullanıcı kararı: kollar her zaman ekranda ve yürürken sallanır (açık soru kapandı); Shift ile koşma eklendi (4 m/s, yürüme animasyonu 2 kat hızlı).
- 2026-11-28 06:07 (UTC+3) — SefaSelim (Claude Code) — Kullanıcı kararı: birinci şahısta uzuvlar tamamen kaldırıldı, ortada keçeli kalem görünümlü yuvarlak nişangâh; denizaltı sabit 3 m/s ilerler, E ile dümene geçilip fareyle sağa-sola dönülür; dümende yalnızca eller direksiyonda görünür, diğer oyuncu tam vücudu aynı tutuşla görür; kanyon ileriye ~1,3 km uzatıldı. Koşma kalır. Kaya çarpışması henüz yok.
- 2026-11-28 06:15 (UTC+3) — SefaSelim (Claude Code) — Kullanıcı kararı: direksiyondaki eller ve E ile dümene geçme (oturma) kaldırıldı. Direksiyon herhangi bir yerinden sol tıkla basılı tutulup sürüklenir; tutulan nokta fare imlecine doğru döner. Oyuncu hiçbir vücut parçasını görmez.
- 2026-11-28 06:23 (UTC+3) — SefaSelim (Claude Code) — Kullanıcı kararı: direksiyon tutulurken nişangâh ortada kalır, ekran (bakış) fareyle döner; direksiyon nişangâhın gösterdiği yere doğru döner.
- 2026-11-28 06:32 (UTC+3) — SefaSelim (Claude Code) — Kullanıcı kararı: direksiyona bakınca yazı yerine nişangâhın altında el ikonu çıkar (başkası tutuyorsa soluk).
- 2026-11-28 06:35 (UTC+3) — SefaSelim (Claude Code) — Kullanıcı kararı: el ikonu açık el yerine kalın çizgili, kavrayan bir yumruk ikonu oldu (kullanıcının verdiği örnek tarzında).
- 2026-11-28 06:38 (UTC+3) — SefaSelim (Claude Code) — Kullanıcı kararı: direksiyona bakınca nişangâh noktası kaybolur, yerine el ikonu gelir (tutarken de kalır); el ikonunun içi beyaz dolu.
- 2026-11-28 06:40 (UTC+3) — SefaSelim (Claude Code) — Kullanıcı kararı: el ikonunun dış çizgisi kaldırıldı; dış görünüşü nişangâh noktasıyla aynı (kirli beyaz keçeli kalem, yumuşak koyu hale).
- 2026-11-28 07:04 (UTC+3) — SefaSelim (Claude Code) — Kullanıcı kararları: ilerlerken hafif yalpalama ve dönüşe doğru yatma; direksiyonun yanındaki göstergeler değerlerine göre titreyerek oynar (en soldaki saat hızı gösterir); direksiyonun sağına iki şalter: kademeli hız (Dur/Yavaş/Yarım/Tam = 0/1,5/3/5 m/s) ve burun (±10°, derinlik −8…+3 m). Sahnedeki eski derinlik kolu sorusu (❓ AÇIK) yalnızca bu kadarıyla netleşti; torpido ve arıza kontrolleri açık kalır.
- 2026-11-28 07:53 (UTC+3) — SefaSelim (Claude Code) — Kullanıcı kararları: denizaltı burnunun baktığı yöne gider (burun yukarı = tırmanır); kayalar ve deniz tabanı gövdeyi durdurur; çarpınca tüm oyuncular boğuk bir çarpma sesi duyar ve ekranları sallanır. Derinlik sınırı −8…+3 m'den taban…+15 m'ye genişletildi; bakış burnun eğimini artık sönümlemiyor.
- 2026-11-28 08:31 (UTC+3) — SefaSelim (Claude Code) — Kullanıcı kararları: derinlik sınırı daraltıldı (−8…+5 m); denizaltı kanyonun dışına çıkamaz (duvar boşlukları, başlangıcın arkası ve koridor sonu kapalı); gövde kayaların içine asla girmez; sert çarpmada hafif geri tepme (geri vites yerine sıkışmayı önler).
- 2026-11-28 10:11 (UTC+3) — SefaSelim (Claude Code) — Kullanıcı kararları: harita, kullanıcının çizimine göre birbirine bağlanan çok yollu bir kanyon labirentine dönüştü (5 açıklık, 3 çıkmaz, sağ üstte tek doğru yer: istasyon; kurtulma sistemi henüz yok, ❓ AÇIK); minimap kuruldu ama gösterilmiyor (yeri ❓ AÇIK); duvar dibinden giderken sarsıntı ve çarpma sesi sürer; yandan çarpınca karşı tarafa atar.
- 2026-11-28 10:29 (UTC+3) — SefaSelim (Claude Code) — Kullanıcı kararları: uzaktaki kayalar yumuşakça ve daha erken belirsin (görüş 70 → 85 m, sis suyun rengine karışır); kayaların arası biraz açılsın, harita aynı kalsın (geçitler +5 m, açıklıklar +2 m yarıçap).
