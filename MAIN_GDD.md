# Under Pressure — Ana GDD

**Son güncelleme:** 2026-11-28 03:22 (UTC+3)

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

🟡 Su altı ortamı çok karanlıktır ama dümdüz siyah değildir: yukarı bakınca uzaktaki yüzeyden sızan soluk mor ışık, yavaşça kayan koyu dalga lekeleri ve hafif ışık hüzmeleri görünür; yatay ve aşağı bakınca su neredeyse siyah, koyu bordo bir derinliğe döner. Dışarıdaki her şey yaklaşık 8 metreden sonra bu koyu suya karışmaya başlar ve 50 metrede tamamen kaybolur. Kabinin içi bu sisten etkilenmez.

🟡 Ön cam yansıma yapmaz; dümenci dışarıyı doğrudan görür. Camın ardındaki su hafifçe dalgalanır ve ışığı yavaşça değişir. Pruvanın önünde sürekli süzülen, yavaşça batan küçük deniz karı parçacıkları vardır; denizaltı ilerledikçe aralarından geçer. Yakındaki nesneler (dümen, eller) dalgalanmaz.

## Sürüş, takip ve kısa arızalar

⬜ Dümenci yönü ve derinliği ayarlayarak kayalıkların arasından geçer. Mürettebat bir Amerikan torpidosundan manevrayla kaçabilir veya temas ekranını ve kapaklı ön konsol düğmesini birlikte kullanarak torpidoyu patlatabilir.

⬜ Amerikan sonarı başlangıçta çalışmaz. İlk bulmacada oyuncular kitabın işaretini cihazdaki ayarla eşleştirir ve soğutmayı çalıştırır. Sonraki kısa bulmacalar dümen ve torpido panelini yeniden çalıştırır. Oksijen alarmı yaklaşık 90 saniyede bir, düz bir kesitte gelir. Denizaltı son yönünde ve derinliğinde süzülürken iki oyuncu ayrı kolları aynı anda tutarak tüpü boşaltır. Alarm ışığı ve ibre sonucu birlikte gösterir.

## Değişiklik geçmişi

- 2026-11-27 — SefaSelim (Claude Code) — boş GDD iskeleti oluşturuldu.
- 2026-11-27 22:50 (UTC+3) — Codex — Onaylanan kabin görünümü, dümencinin ön camı, analog temas ekranı ve istasyonların oyuncu kuralları kaydedildi. İlk kabin modeli hazırlandı.
- 2026-11-27 23:17 (UTC+3) — SefaSelim (Claude Code) — Kabin ışığının Blender renderına (Kabin.png) göre ayarlanması ve camın dışının koyu su rengi olması kaydedildi.
- 2026-11-27 23:30 (UTC+3) — SefaSelim (Claude Code) — Su altı ortamı kaydedildi: koyu mor-bordo derin su, yukarıda soluk yüzey ışığı ve kayan dalga lekeleri, 8–50 m görüş sisi. Camın dışındaki camgöbeği su rengi yerine bu ortam geçti.
- 2026-11-28 00:46 (UTC+3) — SefaSelim (Claude Code) — Ön camın yansıması kaldırıldı; camın ardındaki suya hafif dalgalanma, yavaş ışık değişimi ve pruvanın önüne deniz karı parçacıkları eklendi.
- 2026-11-28 01:59 (UTC+3) — Claude Code (Mahmut Berk Yaman) — Oynanış döngüsü kaydedildi: iki kişi eş zamanlı, kontrol kılavuzu, modüller arasında koşturma, bulmacayla sistem kilidi açma, eş zamanlı bulmacalar, en fazla 6–8 dk. Sonar frekansı ve oksijen patlaması örnek fikir olarak açık bırakıldı.
- 2026-11-28 02:25 (UTC+3) — Claude Code (Mahmut Berk Yaman) — Radyo ve sonar modülünün ana akışı kaydedildi: radyoda frekans, mors/kelime ile Amerikan sonarına giriş, torpidoların canlı konumu, 2 dakikada bir yenileme. Ayrıntılar açık.
- 2026-11-28 02:54 (UTC+3) — Claude Code (Mahmut Berk Yaman) — Bulmacalar tek kişilik ve çok basit; radyo ve sonar yan yana: sonar aralık ve yön verir, radyo ayarlanır, kod klavyeden veya gemi klavyesinden girilir. Mors yerine sonar ekranındaki kod geçti. İstasyon modeli eklendi.
- 2026-11-28 03:00 (UTC+3) — Claude Code (Mahmut Berk Yaman) — Radyo düğmelerinin kadranı: soldaki 0–100, sağdaki 100–200; MIN/MAKS etiketleri kaldırıldı.
- 2026-11-28 03:22 (UTC+3) — Claude Code (Mahmut Berk Yaman) — Kullanıcının sahnede yaptığı dümen ve dinleme istasyonu düzenlemeleri kaydedildi; kaldırılan kontrollerin kuralları açık soru olarak yazıldı.
