# Ekip iş listesi: yeni denizaltı (SubmarineV2)

Son güncelleme: 2026-12-08 10:52 (UTC+3) — mby (Claude Code)

Bu liste yazılımcılar içindir. Modelleri mby ve Claude yapar; kodu ekip yazar.

**Önce oku:** her işe başlamadan `MAIN_GDD.md` › *Steam sürümü: geliştirme kapsamı* bölümüne ve `WORKLOG.md`'nin son
kayıtlarına bak. Orada kuralı yazılmış bir mekanik (konuşma borusu, yangın tüpü, su alma, tahliye pompası, gürültü
göstergesi) **yeniden tasarlanmaz**; modeller o kurallara göre yapıldı. Kuralda ❓ AÇIK yazan yerleri kullanıcıya sor,
uydurma.

Gemi: `Assets/Scenes/SubmarineV2_Test.unity`, prefablar `Assets/Prefabs/SubmarineV2/`, modeller
`Assets/Models/SubmarineV2/`. Jam sahnesi (`SampleScene`) referanstır, dokunulmaz.

Durum: ⬜ başlanmadı · 🟫 yazılıyor · ✅ bitti. Bir işi alan adını yazar (bir iş, bir kişi).

## Hemen başlanabilir (istasyon beklemez)

| # | İş | Ne lazım | Durum | Kim |
|---|----|----------|-------|-----|
| 1 | **4 oyunculu ağ ve lobi.** Oyun şu an en fazla 2 kişi bağlıyor (`UPNetworkManager`). 4 kişi, Yatakhane'de 4 doğma noktası. | Doğma noktalarını ve oda sınırlarını ekip koyar | 🟫 | turan |
| 2 | **Yakın sesli sohbet.** Uzaklıkla azalır, çelik bölmede yankılanır. Projede henüz hiç sesli sohbet yok. | — | ⬜ | |
| 3 | **Konuşma boruları.** Kurallar GDD'de (*Konuşma borusu istasyonu*): bakınca oda listesi, tekerlekle seçim, E basılı tut konuş, lamba, karşı boruda çağrı. | Boru modeli (final, her odada bir tane) | ⬜ | |
| 4 | **Gürültü göstergesi.** Ekranda arayüz + kaptan odasındaki ses ölçer kadranının ibresi. Ses kaynakları ve sayılar GDD'de (*Sessizlik kuralı*). | Kadran modeli (ibre ayrı parça) | ⬜ | |
| 5 | **Su alma.** Gövdede çatlak + fışkıran su; İngiliz anahtarıyla basılı tutarak tamir; su crewout'taki gibi dolar; kıçta tahliye pompası (E basılı, 10 sn yavaşlayarak çalışır). | Pompa, anahtar, oda sınırları | ⬜ | |
| 6 | **Yangın tüpü.** Taşınır, sıktıkça boşalır, istasyonuna takılınca yavaş dolar. Yangının kendisi istasyonlar bitince (aşağıda). | Yangın istasyonu modeli | ⬜ | |
| 7 | **Ana menü:** operasyon seçimi, operasyon anlatımları; oyunun ranzada uyanarak başlaması. | Ranzalar (Yatakhane) | ⬜ | |
| 8 | **Jam bulmacalarının kodunu yeni gemiye bağlamak:** dümen sürüşü ve sonar haritası, mors/radyo, sigorta kutusu, dümen kabloları, oksijen, periskop, karşı torpido joystick'i ve ateş düğmesi, eğitim, el kitabı, ekip düğmeleri, ses çarkları. Modeller jam'deki adlarla yeni gemide durur (`Jam_*`), kodları sökülmüştür. | — | ⬜ | |

## Sonra

| # | İş | Neden bekliyor |
|---|----|----------------|
| 9 | **Yangının çıkması ve yayılması** (istasyonlarda çıkar, yanan istasyon sönene kadar çalışmaz). | İstasyonların hepsi bitmeli |
| 10 | **Yeni istasyonların mekanikleri** (3D harita, arıza panosu, otopilot, mayın sonarı, fanlar, torpido vinci/kızak/tüp, yakıt hattı, akü, dizel pompaları). | Oda oda model incelemesi (B aşaması) |
| 11 | **Arıza zamanlaması: hesap ve tablo**, hep birlikte. | En son, bütün istasyonlar bitince |
