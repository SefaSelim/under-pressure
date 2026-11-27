# Under Pressure — Ana GDD

**Son güncelleme:** 2026-11-28 02:29 (UTC+3)

Projenin tek ve yaşayan oyun tasarım belgesi. Yeni GDD dosyası açılmaz; bu dosya düzenlenir.
Durum etiketleri: ✅ yapıldı · 🟡 kısmen · ⬜ yapılmadı · ❓ AÇIK (kullanıcı kararı bekliyor) · ⛔ iptal · 🧪 deneme

## Oyunun özeti

🟡 **Under Pressure** 1980’lerde geçen, iki kişilik bir denizaltı kaçışıdır. İki Sovyet denizaltıcısı ele geçirdikleri Amerikan sonarını Sovyet sularına götürür. Başarılı bir kaçış için hedef süre 6–8 dakikadır.

## Kabin ve görüş

🟡 Kabin yıpranmış zeytin yeşili metal, krem rengi borular, analog ibreler ve fosfor yeşili ekranlarla kurulur. Kıçtaki Amerikan cihazı kayışla bir masaya sabitlenmiştir. Karşısında resimli kural kitabı, ileride dinleme konsolu, çift kollu oksijen istasyonu ve dümen vardır. Oyuncular orta geçitten birbirlerini görebilir. Dümenci dik kayalıkları doğrudan ön camdan, yaklaşan torpidoları ise mürettebat analog ekrandan takip eder.

🟡 Kabin ışığı Blender kabin renderını görsel hedef alır: tavandaki üç lambadan aşağı düşen sıcak, yumuşak ışık ve yumuşak gölgeler; tavana ve duvarlara sekmiş sıcak dolgu; kıçtaki sonar masasının arkasından hafif sıcak dolgu; ön camdan içeri sızan soğuk, camgöbeği su ışığı. Camın dışı gökyüzü değil, derin sudur.

🟡 Su altı ortamı çok karanlıktır ama dümdüz siyah değildir: yukarı bakınca uzaktaki yüzeyden sızan soluk mor ışık, yavaşça kayan koyu dalga lekeleri ve hafif ışık hüzmeleri görünür; yatay ve aşağı bakınca su neredeyse siyah, koyu bordo bir derinliğe döner. Dışarıdaki her şey yaklaşık 8 metreden sonra bu koyu suya karışmaya başlar ve 50 metrede tamamen kaybolur. Kabinin içi bu sisten etkilenmez.

🟡 Ön cam yansıma yapmaz; dümenci dışarıyı doğrudan görür. Camın ardındaki su hafifçe dalgalanır ve ışığı yavaşça değişir. Pruvanın önünde sürekli süzülen, yavaşça batan küçük deniz karı parçacıkları vardır; denizaltı ilerledikçe aralarından geçer. Yakındaki nesneler (dümen, eller) dalgalanmaz.

## Sürüş, takip ve kısa arızalar

⬜ Dümenci yönü ve derinliği ayarlayarak kayalıkların arasından geçer. Mürettebat bir Amerikan torpidosundan manevrayla kaçabilir veya temas ekranını ve kapaklı ön konsol düğmesini birlikte kullanarak torpidoyu patlatabilir.

⬜ Amerikan sonarı başlangıçta çalışmaz. İlk bulmacada oyuncular kitabın işaretini cihazdaki ayarla eşleştirir ve soğutmayı çalıştırır. Sonraki kısa bulmacalar dümen ve torpido panelini yeniden çalıştırır. Oksijen alarmı yaklaşık 90 saniyede bir, düz bir kesitte gelir. Denizaltı son yönünde ve derinliğinde süzülürken iki oyuncu ayrı kolları aynı anda tutarak tüpü boşaltır. Alarm ışığı ve ibre sonucu birlikte gösterir.

## Oyuncular ve bağlantı

🟡 Oyun iki kişiliktir ve menüsüzdür: oyun açılınca oyuncu doğrudan kabine girer ve kendi denizaltısının sahibi (host) olur. Arkadaşını Steam üzerinden davet eder; şimdilik Valve'ın test uygulaması Spacewar (480) kullanılır, bu yüzden arkadaş daveti kabul etmeden önce oyunu açmış olmalıdır. Daveti kabul eden oyuncu kendi kabininden çıkar ve arkadaşının kabinine katılır. Bağlantı koparsa kendi kabinine geri döner. Kabin en fazla iki kişiliktir.

🟡 F2 tuşu Steam arkadaş listesini açar; listeden DAVET ile çağrı gönderilir. Steam katmanı (Shift+Tab) açıksa oradan da davet edilebilir. Ekranın sol üstündeki küçük satır Steam adını ve bağlantı durumunu gösterir.

🟡 Oyuncular birinci şahıs bakışla kabinde yürür: WASD ile yürür, fare ile bakar. Koşma ve zıplama yoktur. Esc imleci serbest bırakır, tıklayınca bakış geri gelir. Host sonarın yanında başlar, arkadaşı kural kitabının yanında.

🟡 ❓ AÇIK (kolların ekrandaki duruşu) — Oyuncu kendi gövdesini görmez, yalnızca kollarını görür; gövdesinin gölgesi yine düşer. Diğer oyuncuyu ise tam vücut, yürüme ve durma animasyonlarıyla görür. Diğer oyuncunun başı ve göğsü, baktığı yukarı-aşağı yöne doğru hafifçe döner. Şu an elimizde yalnızca durma ve yürüme animasyonları var ve bunlarda kollar yanlarda duruyor. Bu yüzden oyuncu normal bakışta kendi kollarını görmüyor; neredeyse dik aşağı bakınca tek kol ve kesik omuz kenarı görünüyor. Kolların ekranda nasıl duracağı (öne tutulmuş bir duruş ya da istasyon etkileşimleri) henüz kararlaştırılmadı.

## Değişiklik geçmişi

- 2026-11-27 — SefaSelim (Claude Code) — boş GDD iskeleti oluşturuldu.
- 2026-11-27 22:50 (UTC+3) — Codex — Onaylanan kabin görünümü, dümencinin ön camı, analog temas ekranı ve istasyonların oyuncu kuralları kaydedildi. İlk kabin modeli hazırlandı.
- 2026-11-27 23:17 (UTC+3) — SefaSelim (Claude Code) — Kabin ışığının Blender renderına (Kabin.png) göre ayarlanması ve camın dışının koyu su rengi olması kaydedildi.
- 2026-11-27 23:30 (UTC+3) — SefaSelim (Claude Code) — Su altı ortamı kaydedildi: koyu mor-bordo derin su, yukarıda soluk yüzey ışığı ve kayan dalga lekeleri, 8–50 m görüş sisi. Camın dışındaki camgöbeği su rengi yerine bu ortam geçti.
- 2026-11-28 00:46 (UTC+3) — SefaSelim (Claude Code) — Ön camın yansıması kaldırıldı; camın ardındaki suya hafif dalgalanma, yavaş ışık değişimi ve pruvanın önüne deniz karı parçacıkları eklendi.
- 2026-11-28 02:29 (UTC+3) — Turan (Claude Code) — İki oyunculu bağlantı (menüsüz, açılışta kabinde host, Steam 480 arkadaş daveti, F2 davet listesi), birinci şahıs yürüme/bakış ve kendi kolların/diğer oyuncunun tam vücudu kaydedildi.
