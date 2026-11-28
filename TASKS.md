# Tasks

GDD gaps and the task breakdown. Each task names the `MAIN_GDD.md` section it implements.

(no tasks yet)

## Oksijen basınç istasyonu — kod (GDD › Oksijen basınç istasyonu)

Model hazır; teknik bağlantılar `SYSTEM_MAP.md` › *Oxygen pressure station hookup*.

- [ ] Basınç mantığı (dolum eğrisi, yalnız iki oyuncu bağlıyken; %100’de patlama ve baştan başlama) ve testleri; sunucu yetkili, geç katılma ve kopma
- [ ] Pompayı basılı tutma: tutma desteği olan nişangâh hedefi, iki pompa birlikte, 7 sn × basınç/100 boşaltma, bırakınca durma
- [ ] Görsel: ibre, bar lambaları, tüp şişmesi ve kızarması, kolların inişi, tahliye buharı
- [ ] Alarm: panel köşelerindeki dönen sarı (%75–89) / kırmızı (%90 ve üstü, sarı söner) lambalar ve siren sesi (ışık sayısı sınırına dikkat), %90’dan sonra hızlanma, kesintide çalışma
- [ ] Sesler: “psss”, alarm, tüp gıcırtısı/patlama
- [ ] Açık sorular için kullanıcı kararı (GDD’deki ❓ maddeleri)

## Periskop — kod (GDD › Periskop)

Model hazır; teknik bağlantılar `SYSTEM_MAP.md` › *Periscope hookup*.

- [x] Nişangâhla bakınca hafif iniş ve E istemi; E ile göz hizasına iniş, yürüme kilidi, E / Esc ile çıkış
- [x] Fareyle 360° dönüş; dış periskop başı aynı açıyla döner; görüntü dış başın kamerasından
- [x] Kullanan oyuncunun duruşu (göz merceğe dayalı, eller kollarda) ve diğer oyuncunun bunu görmesi; sunucu yetkili, geç katılma ve kopma
- [x] Denizaltı ilerlerken pervanenin dönmesi (periskoptan kıça bakınca görünür)
- [x] Tek kullanıcı / DOLU; elektrik kesintisi etkilemez (kullanıcı kararları)
- [ ] İki oyunculu deneme (host + istemci, geç katılma) ve oyun derlemesi
- [ ] Sonra: dürbün görüntüsü sistemi (ek mekanik)
