# İlerleme ağacı — Steam sürümü (Erken Erişim'e kadar)

Kurallar: `AGENTS.md` › *Production order after the jam*. Yol haritası: Steam sunumu (`production/steam-scope/`).
Durum işaretleri: ⬜ yok · 🟫 kaba (gri kutu, son ölçüler) · 🟨 3D bekliyor · 🟩 3D hazır · ✅ bitti (mekanik + 3D, demoya girebilir)

**Kapı 1:** bir odanın mekaniği, o odanın kaba modeli 🟫 olmadan yazılmaz.
**Kapı 2:** bir mekanik, odası ve parçaları 🟩 olmadan ✅ olmaz ve demoya girmez.
Odası olmayan sistemler (ağ, 4 oyuncu, ses, gürültü, hasar) beklemez.

Sahip sütunu: o an kimin üzerinde çalıştığı (aynı anda tek kişi).

## 0. Denizaltı (gövde)

| Parça | Durum | Sahip | Not |
|---|---|---|---|
| Basınç gövdesi, zemin, tavan, kaburgalar | ⬜ | mby | tek kat, iç çap ~5 m, zemin ~4 m |
| Odalar arası oval kapaklar (5 adet) | ⬜ | mby | ≥1,0 × 1,9 m, eşik ≤0,1 m, hep açık |
| Dış gövde (sinematik, menü, dış kamera) | ⬜ | mby | ön cam, kule, pervane, dümenler |
| Konuşma boruları ağı (tüm odalar) | ⬜ | mby | kaptan odasından her odaya ayrı boru |
| Ortak malzeme kütüphanesi (PS1) | ⬜ | mby | ≤24 malzeme, 256–512 px |

## 1–6. Odalar (baştan kıça, tasarım sırası da bu)

| # | Oda | Oda modeli | İstasyonlar (sunumdaki numara) | Mekanik durumu |
|---|---|---|---|---|
| 1 | Kaptan | ⬜ | 1 dümen + ön cam · 2 3D harita · 3 arıza panosu · 4 otopilot · 5 konuşma boruları · periskop · pusula | dümen, periskop, pusula jam'de var; diğerleri ⬜ |
| 2 | Radar | ⬜ | 6 radar (jam: frekans + Mors) · 7 mayın işaretleme (sonar) | 6 jam'de var; 7 ⬜ |
| 3 | Yatakhane | ⬜ | 8 oksijen (2 kişi) · 9 fanlar · 10 ranzalar + el kitabı | 8, 10 jam'de var; 9 ⬜ |
| 4 | Elektrik | ⬜ | 11 sigorta kutusu · 12 dümen kabloları | ikisi de jam'de var |
| 5 | Torpido | ⬜ | 13 torpido ateşleme (vinç, kızak, tüp, ızgara) · 14 karşı torpido (joystick) | 14 jam'de var; 13'ün yeni hali ⬜ |
| 6 | Motor · Akü | ⬜ | 15 yakıt hattı · 16 akü renk sırası · 17 dizel ısınması (3 kişi) | hepsi ⬜ |

Gemi geneli: 18 sessizlik (4 kişi, gürültü göstergesi) · 19 yangın / su alma — ⬜, odası beklenmez.

## Haritalar

| Harita | Durum | Not |
|---|---|---|
| Jam haritası → demo haritası + test odası | ⬜ | playtest geri bildirimiyle düzenlenecek |
| Operasyon 1 · Kaçış | ⬜ | jam haritasından geliştirilir, ayrı sahne |
| Operasyon 2 · Av | ⬜ | açılış sinematiği + ana menüde operasyon seçimi |
| Operasyon 3 · Buz Altı | ⬜ | |

## 3D İSTEKLERİ

Mekaniği gri kutuyla yazan kişi buraya bir satır ekler: oda · parça · boyut · oyuncunun dokunduğu noktalar ·
hareketli parçalar · kaç kişi kullanır · referans görsel.

| Tarih | İsteyen | Oda | Parça | Ayrıntı | Durum |
|---|---|---|---|---|---|

## SATIN ALINACAKLAR

Ücretsiz karşılığı bulunamayan ve satın alınması gereken asset'ler (kullanıcı karar verir).

| Ne | Neden | Bağlantı | Fiyat |
|---|---|---|---|
