# Under Pressure — Ses Listesi

Ses üzerinde çalışacak arkadaş için. Hazırlanma: 2026-11-28. Oyunun kuralları `MAIN_GDD.md` içindedir; bu dosya yalnız ses iş listesidir, tasarım kararı vermez.

**Oyun:** 1980’ler, iki kişilik denizaltı kaçışı. İki Sovyet denizaltıcısı ele geçirdikleri Amerikan sonarını götürüyor. Tek küçük kabin, birinci şahıs, 6–8 dakika, modüller arasında koşturup bulmaca çözme.

## 1. Nasıl okunur

| Sütun | Anlamı |
|---|---|
| Kim: **CLAUDE** | Claude kodla sentezler (dosya gerekmez): bip, ton, uğultu, parazit, röle tıkı, alarm gibi sesler. |
| Kim: **KARMA** | Ham kayıt bulunur; Claude keser, perdesini değiştirir, katmanlar, rastgele zamanlar ve gemiye yerleştirir. |
| Kim: **BUL** | Gerçek kayıt ya da kütüphane sesi şart. Claude yalnız zayıf bir geçici ses yapabilir. |
| Durum: **VAR** | Oyunda çalışıyor (kodla sentezlenmiş). Henüz kimse kulakla değerlendirmedi. |
| Durum: **HAZIR** | İlgili sistem ya da nesne oyunda var, sesi yok. Şimdi yapılabilir. |
| Durum: **BEKLİYOR** | Mekanik henüz yapılmadı. Ses toplanabilir, bağlanması bekler. |
| Durum: **AÇIK** | Tasarımda karar yok. Karar çıkmadan zaman harcama. |
| **Ö** (öncelik) | P1 şimdi lazım · P2 mekaniği yapılınca lazım · P3 isteğe bağlı |
| **Tip** | Tek = bir kez çalar · Döngü = sürekli · 2D = her yerde aynı · 3D = nesnenin yerinden |
| **Var.** | Kaç farklı versiyon gerekli (aynısı arka arkaya çalmasın diye) |

## 2. Özet

<!-- OZET -->
| Kim | Toplam | VAR (oyunda) | HAZIR (şimdi yapılabilir) | BEKLİYOR | AÇIK |
|---|---|---|---|---|---|
| CLAUDE | 51 | 22 | 11 | 14 | 4 |
| KARMA | 45 | 0 | 16 | 8 | 21 |
| BUL | 36 | 0 | 13 | 11 | 12 |
| **Toplam** | **132** | **22** | **40** | **33** | **37** |
<!-- /OZET -->

## 3. Ses karakteri (öneri)

- Analog, metalik, boğuk. Dışarısı (su, basınç) alçak ve uzak; gövde sesleri kuru ve yakın; cihazlar dar bantlı 1980’ler tınısında. Parlak, modern, “bilim kurgu” sesi yok.
- Gerilim sürekli gürültüden değil **kontrasttan** gelir: taban kısık, tehdit sesleri seyrek ve düzensiz. Büyük bir sesten önce taban 0,5–1,5 saniye geri çekilir.
- Hiçbir ortam sesi oyun alarmına, mors tonuna ya da torpido uyarısına benzemez. Ortam kayıtlarında sonar “ping”i ve kısa bip olmaz.
- Oyuncular konuşarak oynar: 1–4 kHz aralığında sürekli çalan katman olmaz.
- Mors dinlenirken ortam kısılır.

## 4. Önce bunlar (ilk teslim paketi)

1. **Gövde gerilim sesleri** (bölüm E): oyunun havasını bunlar kurar.
2. **Derin basınç uğultusu ve dış su** (`amb_deep_pressure`, `amb_hull_tension`, `water_outer_bed`).
3. **Metal güvertede adım sesleri** (`player_step_own`, `player_step_remote`).
4. Oksijen istasyonu sesleri (bölüm L): istasyonun modeli şu an yeniden yapılıyor, sıradaki iş bu olabilir.

## 5. Liste

### A. Ana menü ve arayüz

Şu anki tasarımda **ana menü yok**; oyun doğrudan kabinde açılıyor. Bu bölüm ancak menü eklenmesine karar verilirse geçerli.

| ID | Ses (ne zaman çalar) | Tip | Var. | Ö | Durum | Kim | Arama (İngilizce) |
|---|---|---|---|---|---|---|---|
| ui_menu_hover | İmleç bir butonun üstüne gelir | Tek 2D | 3 | P3 | AÇIK | CLAUDE | |
| ui_menu_click | Menü butonuna tıklama (bakalit düğme) | Tek 2D | 3 | P3 | AÇIK | KARMA | vintage bakelite switch click |
| ui_menu_back | Geri / iptal | Tek 2D | 2 | P3 | AÇIK | CLAUDE | |
| ui_game_start | Menüden oyuna geçiş (ağır röle ve kapak darbesi) | Tek 2D | 1 | P3 | AÇIK | KARMA | heavy relay clunk, hatch thud transition |
| ui_menu_amb | Menü arka plan ortamı (`amb_deep_pressure` yeniden kullanılabilir) | Döngü 2D | 1 | P3 | AÇIK | KARMA | submarine interior ambience loop |
| ui_end_click | Bitiş ekranı butonu (`ui_menu_click` kullanılır) | Tek 2D | 3 | P3 | AÇIK | KARMA | vintage switch click |

### B. Bağlantı ve F2 davet listesi

| ID | Ses (ne zaman çalar) | Tip | Var. | Ö | Durum | Kim | Arama (İngilizce) |
|---|---|---|---|---|---|---|---|
| mp_panel_open | F2 davet listesi açılır | Tek 2D | 1 | P1 | HAZIR | CLAUDE | |
| mp_panel_close | F2 davet listesi kapanır | Tek 2D | 1 | P1 | HAZIR | CLAUDE | |
| mp_ui_click | Listede DAVET’e basılır | Tek 2D | 3 | P1 | HAZIR | CLAUDE | |
| mp_player_join | Diğer denizci katılır | Tek 2D | 1 | P1 | HAZIR | CLAUDE | |
| mp_player_leave | Diğer denizci ayrılır ya da bağlantı kopar | Tek 2D | 1 | P1 | HAZIR | CLAUDE | |
| mp_connect_fail | Katılma başarısız olur | Tek 2D | 1 | P3 | HAZIR | CLAUDE | |

### C. Oyuncu

Oyunda yalnız yürüme var; koşma ve zıplama yok.

| ID | Ses (ne zaman çalar) | Tip | Var. | Ö | Durum | Kim | Arama (İngilizce) |
|---|---|---|---|---|---|---|---|
| player_step_own | Kendi adımı, metal güverte | Tek 2D | 8 | P1 | HAZIR | BUL | slow boots walking metal deck |
| player_step_remote | Diğer denizcinin adımı | Tek 3D | 8 | P1 | HAZIR | BUL | heavy boots metal floor footsteps mono |
| player_deck_creak | Yürürken ara sıra sac levha gıcırtısı | Tek 3D | 4 | P3 | HAZIR | BUL | metal floor plate creak footstep |
| player_cloth_move | Üniforma hışırtısı | Tek 3D | 5 | P3 | HAZIR | BUL | heavy fabric rustle foley |
| player_breath | Gerilim nefesi (tasarımda yok) | Döngü 2D | 2 | P3 | AÇIK | BUL | tense male breathing quiet loop |

### D. Ortam yatakları (sürekli arka plan)

Döngüler 60–90 saniye, dikişsiz ve birbirinden farklı uzunlukta olsun; tekrar fark edilmez.

| ID | Ses (ne zaman çalar) | Tip | Var. | Ö | Durum | Kim | Arama (İngilizce) |
|---|---|---|---|---|---|---|---|
| amb_deep_pressure | Derin suyun basınç uğultusu: 25–70 Hz, yavaş dalgalanır, hep açık. Küçük hoparlör için 80–150 Hz’de hafif katman | Döngü 2D | 2 | P1 | HAZIR | KARMA | deep underwater pressure drone, submarine sub bass rumble loop |
| amb_hull_tension | Gövdenin çok kısık sürtünme ve inilti dokusu | Döngü 2D | 2 | P1 | HAZIR | KARMA | metal tension drone, submarine hull stress ambience |
| amb_vent_air | Havalandırma hışırtısı; elektrik kesilince susar | Döngü 3D | 1 | P2 | HAZIR | CLAUDE | |
| amb_pipe_flow | Tavan borularında boğuk akış | Döngü 3D | 2 | P2 | HAZIR | BUL | water flowing inside metal pipe muffled |
| amb_propeller | Kıçtan boğuk pervane dönüşü | Döngü 3D | 1 | P2 | AÇIK | KARMA | submarine propeller muffled interior loop |
| amb_crt_whine | Açık tüplü ekranların ince ıslığı | Döngü 3D | 1 | P3 | HAZIR | CLAUDE | |

### E. Gerilim: gövde sesleri (basınç, demir, vida, genleşme)

Rastgele zamanlarda, gövdenin 6–8 farklı noktasından çalar. Aynı anda en çok 2 ses; iki büyük ses arasında en az 25 saniye. Perde ±%6, ses ±3 dB oynar. Sıklıklar öneridir, dinleyerek ayarlanır. Ham kayıtlar **kuru, mono, tek tek** teslim edilsin.

| ID | Ses (ne zaman çalar) | Tip | Var. | Ö | Durum | Kim | Arama (İngilizce) |
|---|---|---|---|---|---|---|---|
| hull_thermal_expand | Isıl genleşme: seyrek, çınlayan “tink” · 8–20 sn’de bir, bazen 2–4’lü küme | Tek 3D | 8 | P1 | HAZIR | KARMA | thermal expansion metal ping |
| hull_thermal_contract | Isıl büzülme: hızlanıp yavaşlayan tıkırtı · 20–40 sn | Tek 3D | 6 | P1 | HAZIR | KARMA | cooling metal ticking, contracting metal clicks |
| hull_bolt_tick | Cıvatadan kuru tık ya da tık dizisi · 15–30 sn | Tek 3D | 6 | P1 | HAZIR | KARMA | metal tick, bolt click under tension |
| hull_bolt_tighten | Vida ve cıvataların sıkışması, gergin çıtırtı ve gıcırtı · 35–70 sn | Tek 3D | 6 | P1 | HAZIR | KARMA | bolt tightening creak, rusty screw squeak |
| hull_rivet_pop | Gerilen perçin ya da cıvatadan sert “pak” (hasar yok) · oyunda 1–2 kez, son yarıda | Tek 3D | 4 | P1 | HAZIR | KARMA | rivet pop, metal snap crack |
| hull_steel_strain | Demirin kısa zorlanma gıcırtısı · 20–40 sn | Tek 3D | 6 | P1 | HAZIR | KARMA | steel stress creak, metal straining under load |
| hull_groan_low | Kirişte 3–6 sn süren uzun, pes çelik iniltisi · 60–100 sn | Tek 3D | 6 | P1 | HAZIR | KARMA | submarine hull groan, deep metal moan |
| hull_groan_swell | Birkaç saniyede kabaran büyük gerilme dalgası · seyrek | Tek 2D | 3 | P2 | HAZIR | KARMA | large ship creaking long, hull stress |
| hull_metal_screech | Nadir, keskin metal bükülme çığlığı · oyunda 1–3 kez | Tek 3D | 3 | P1 | HAZIR | KARMA | metal bending screech |
| hull_pressure_thud | Gövdeye derinden tek darbe ve ardından çınlama · oyunda 2–3 kez | Tek 3D | 4 | P1 | HAZIR | KARMA | low metal boom, hull thud underwater |
| hull_distant_boom | Uzaktan, kaynağı belirsiz gümleme · seyrek | Tek 2D | 4 | P2 | HAZIR | KARMA | distant underwater boom muffled |
| hull_ext_moan | Dışarıdan uzak, ne olduğu belli olmayan kaya ve su iniltisi · 70–140 sn | Tek 2D | 3 | P2 | HAZIR | KARMA | eerie underwater moan, deep ocean groan |
| hull_pipe_knock | Borularda vuruş, su darbesi · 40–90 sn | Tek 3D | 5 | P1 | HAZIR | BUL | pipe knock, water hammer clank |
| hull_pipe_creak | Boru ve kelepçe gerilmesi | Tek 3D | 4 | P2 | HAZIR | BUL | metal pipe creak clamp |
| hull_steam_hiss | Kısa basınç kaçağı tıslaması · oyunda 2–4 kez | Tek 3D | 3 | P2 | HAZIR | CLAUDE | |
| hull_drip | Tek su damlası · 15–40 sn (görünür sızıntı yok) | Tek 3D | 6 | P3 | AÇIK | KARMA | single water drip metal interior |
| hull_glass_stress | Ön camda basınç gıcırtısı | Tek 3D | 3 | P3 | AÇIK | KARMA | thick glass stress creak |
| hull_hatch_aft_creak | Kıç basınç kapağında oturma gıcırtısı | Tek 3D | 3 | P2 | HAZIR | KARMA | heavy iron hatch creak |
| hull_hatch_top_creak | Üst kaçış kapağında tık ve gıcırtı | Tek 3D | 3 | P3 | HAZIR | KARMA | iron hatch settle creak |
| hull_strap_creak | Amerikan cihazını bağlayan kayışın gerilmesi | Tek 3D | 4 | P3 | HAZIR | BUL | canvas strap creak, webbing tension |

**Yoğunluk önerisi:** ilk 45 saniye yalnız taban ve tıkırtılar → normal → son yarıda ya da elektrik kesintisi gibi bir olayda aralıklar sıklaşır → son 90 saniyede büyük darbeler serbest (alarm çalarken yalnız kısa ve alçak sesler). Elektrik kesilince uğultu ve havalandırma susar; boşluk 1,5–2 saniye boş kalır, sonra tek bir uzun inilti gelir.

### F. Dış su

| ID | Ses (ne zaman çalar) | Tip | Var. | Ö | Durum | Kim | Arama (İngilizce) |
|---|---|---|---|---|---|---|---|
| water_outer_bed | Ön camın ardındaki boğuk su | Döngü 3D | 1 | P1 | HAZIR | BUL | underwater ambience muffled loop |
| water_current_swell | Gövdeyi yalayan akıntı dalgası | Tek 3D | 4 | P2 | HAZIR | BUL | underwater current whoosh |
| water_bubble_stream | Pruva altı ve kıçtaki kabarcık kaynakları | Döngü 3D | 3 | P2 | HAZIR | BUL | underwater bubbles stream muffled |
| water_bubble_burst | Ara sıra çıkan kabarcık öbeği | Tek 3D | 5 | P3 | HAZIR | BUL | bubble burst underwater |
| water_fish_pass | Balık sürüsü cama yakın geçer | Tek 3D | 3 | P3 | HAZIR | BUL | soft underwater swish |
| water_jellyfish | Denizanası yaklaşır (sessiz kalması da olur) | Tek 3D | 2 | P3 | AÇIK | BUL | soft underwater pulse |
| water_searchlight_hum | Pruva projektörlerinin boğuk uğultusu | Döngü 3D | 1 | P3 | HAZIR | CLAUDE | |

### G. Elektrik ve sigorta panosu

Hepsi oyunda var. Kapak, şalter ve ark sesleri kulakta yapay kalırsa bunlar için kayıt aranır.

| ID | Ses (ne zaman çalar) | Tip | Var. | Ö | Durum | Kim | Arama (İngilizce) |
|---|---|---|---|---|---|---|---|
| power_ship_hum | Elektrik varken geminin 100 Hz uğultusu | Döngü 2D | 1 | P1 | VAR | CLAUDE | |
| power_crackle | Işıklar titrerken ve yanlış şalterde elektrik çıtırtısı | Döngü 2D | 1 | P1 | VAR | CLAUDE | |
| power_down | Elektrik kesilir: ana şalter ve sönen uğultu | Tek 2D | 1 | P1 | VAR | CLAUDE | |
| power_up | Elektrik geri gelir | Tek 2D | 1 | P1 | VAR | CLAUDE | |
| fuse_door_open | Sigorta kapağı açılır | Tek 3D | 1 | P1 | VAR | CLAUDE | small metal cabinet door squeak |
| fuse_door_close | Sigorta kapağı kapanır | Tek 3D | 1 | P1 | VAR | CLAUDE | metal electrical box door latch |
| fuse_lever_down | Şalter iner | Tek 3D | 1 | P1 | VAR | CLAUDE | heavy breaker lever clunk |
| fuse_lever_up | Şalter yaylanıp kalkar | Tek 3D | 1 | P1 | VAR | CLAUDE | circuit breaker switch spring |
| fuse_lamp_tick | Panel lambası yanar | Tek 3D | 1 | P1 | VAR | CLAUDE | |
| fuse_wrong_arc | Yanlış şalterde elektrik arkı | Tek 3D | 1 | P1 | VAR | CLAUDE | electric arc spark zap |
| emergency_light_on | Kesintide kırmızı acil ışığın rölesi | Tek 3D | 1 | P2 | BEKLİYOR | CLAUDE | |
| emergency_light_buzz | Acil ışık yanarken hafif vızıltı | Döngü 3D | 1 | P3 | BEKLİYOR | CLAUDE | |

### H. Radyo ve sonar

| ID | Ses (ne zaman çalar) | Tip | Var. | Ö | Durum | Kim | Arama (İngilizce) |
|---|---|---|---|---|---|---|---|
| radio_morse_tone | Mors sinyali | Döngü 3D | 1 | P1 | VAR | CLAUDE | |
| radio_static | Radyo paraziti | Döngü 3D | 1 | P1 | VAR | CLAUDE | |
| radio_knob_tick | Döner düğmenin her adımı | Tek 3D | 1 | P1 | VAR | CLAUDE | |
| radio_button | Cihaz butonu | Tek 3D | 1 | P1 | VAR | CLAUDE | |
| radio_dir_button | Yön tuşu (K, D, G, B) | Tek 3D | 1 | P1 | VAR | CLAUDE | |
| radio_key | Sonar klavyesi tuşu | Tek 3D | 1 | P1 | VAR | CLAUDE | |
| radio_signal_lock | Frekans ve yön tutar | Tek 3D | 1 | P1 | VAR | CLAUDE | |
| radio_accepted | Kod doğru | Tek 3D | 1 | P1 | VAR | CLAUDE | |
| radio_rejected | Kod yanlış | Tek 3D | 1 | P1 | VAR | CLAUDE | |
| radio_rotated | Amerikan sistemi şifre değiştirir | Tek 3D | 1 | P1 | VAR | CLAUDE | |
| radio_crt_off | Elektrik kesilince ekranlar söner | Tek 3D | 1 | P1 | VAR | CLAUDE | |
| radio_crt_on | Ekranlar ısınıp açılır | Tek 3D | 1 | P1 | VAR | CLAUDE | |
| sonar_contact_on | Sonar açılınca temas ekranı devreye girer | Tek 3D | 1 | P2 | HAZIR | CLAUDE | |
| sonar_sweep_ping | Temas ekranı tarama sesi | Tek 3D | 3 | P3 | AÇIK | CLAUDE | |

### I. Dümen ve sürüş

| ID | Ses (ne zaman çalar) | Tip | Var. | Ö | Durum | Kim | Arama (İngilizce) |
|---|---|---|---|---|---|---|---|
| helm_grab | Dümen tutulur ya da bırakılır | Tek 3D | 3 | P2 | BEKLİYOR | BUL | hand grab metal wheel foley |
| helm_wheel_turn | Dümen döner | Döngü 3D | 2 | P2 | BEKLİYOR | KARMA | ship wheel turning creak loop |
| helm_wheel_notch | Dönüş adımı tıkı | Tek 3D | 5 | P2 | BEKLİYOR | CLAUDE | |
| helm_wheel_stop | Dümen sınıra dayanır | Tek 3D | 2 | P3 | AÇIK | KARMA | mechanical end stop clunk |
| helm_gauge_tick | Derinlik ve rota ibresi hareketi | Tek 3D | 3 | P3 | BEKLİYOR | CLAUDE | |
| helm_maneuver_strain | Dönüş ya da dalışta gövdenin yüklenmesi | Tek 3D | 4 | P2 | BEKLİYOR | KARMA | ship turning metal strain creak |
| helm_dive_planes | Dalış kanatları hareketi | Döngü 3D | 2 | P3 | AÇIK | KARMA | hydraulic servo muffled underwater |
| helm_propeller_load | Hıza göre pervane sesi değişimi | Döngü 3D | 1 | P3 | AÇIK | KARMA | submarine engine propeller loop |
| helm_rock_pass | Kaya duvarının yanından geçiş uğultusu | Tek 3D | 3 | P3 | AÇIK | KARMA | underwater low whoosh rumble |
| helm_rock_scrape | Gövde kayaya sürter (sonucu tanımsız) | Tek 3D | 3 | P2 | AÇIK | KARMA | metal hull scraping rock |
| helm_rock_impact | Kayaya çarpma (sonucu tanımsız) | Tek 3D | 3 | P2 | AÇIK | KARMA | underwater collision metal crash |

### J. Dümen kablo bulmacası

| ID | Ses (ne zaman çalar) | Tip | Var. | Ö | Durum | Kim | Arama (İngilizce) |
|---|---|---|---|---|---|---|---|
| wire_fault_red | Durum lambası kırmızı yanar (arıza) | Tek 3D | 1 | P2 | BEKLİYOR | CLAUDE | |
| wire_status_green | Durum lambası yeşile döner | Tek 3D | 1 | P2 | BEKLİYOR | CLAUDE | |
| wire_led_on | Kare LED yanar | Tek 3D | 2 | P3 | BEKLİYOR | CLAUDE | |
| wire_cover | Dolap kapağı kaldırılır ya da konur (oyunda açılıp kapanacağı belli değil) | Tek 3D | 3 | P3 | AÇIK | BUL | metal panel lift and set down |
| wire_screw_turn | Kapak vidası sökülür ya da sıkılır | Tek 3D | 4 | P3 | AÇIK | BUL | screwdriver unscrewing metal screw |
| wire_cable_drag | Kablo tutulur ve sürüklenir | Tek 3D | 4 | P2 | BEKLİYOR | BUL | cable handling rubber rustle |
| wire_plug_in | Fiş yuvaya takılır | Tek 3D | 4 | P2 | BEKLİYOR | BUL | vintage heavy plug insert click |
| wire_plug_out | Fiş çıkarılır | Tek 3D | 4 | P2 | BEKLİYOR | BUL | unplug connector pull |

### K. Torpido

| ID | Ses (ne zaman çalar) | Tip | Var. | Ö | Durum | Kim | Arama (İngilizce) |
|---|---|---|---|---|---|---|---|
| torp_contact_new | Temas ekranında torpido belirir | Tek 3D | 1 | P2 | BEKLİYOR | CLAUDE | |
| torp_contact_beep | Torpido yaklaştıkça hızlanan bip | Tek 3D | 1 | P2 | BEKLİYOR | CLAUDE | |
| torp_approach | Dışarıdan yaklaşan torpido pervanesi | Döngü 3D | 2 | P2 | BEKLİYOR | KARMA | torpedo underwater propeller whine |
| torp_pass_by | Kaçılan torpido yanından geçer | Tek 3D | 3 | P2 | BEKLİYOR | KARMA | underwater fast pass by whoosh |
| torp_cap_open | Düğme kapağı açılır (düğme sahneden kaldırıldı) | Tek 3D | 2 | P3 | AÇIK | BUL | safety cover flip open metal |
| torp_button_press | Kapaklı düğmeye basılır | Tek 3D | 2 | P3 | AÇIK | KARMA | industrial push button clunk |
| torp_intercept_blast | Torpido uzakta patlatılır | Tek 3D | 2 | P3 | AÇIK | KARMA | distant underwater explosion |
| torp_hit | Torpido gemiye isabet eder (sonucu tanımsız) | Tek 2D | 2 | P2 | AÇIK | KARMA | underwater explosion hull impact |

### L. Oksijen istasyonu

Tasarım: yaklaşık 90 saniyede bir alarm; iki oyuncu iki kolu aynı anda tutup tüpü boşaltır.

| ID | Ses (ne zaman çalar) | Tip | Var. | Ö | Durum | Kim | Arama (İngilizce) |
|---|---|---|---|---|---|---|---|
| oxy_warning_alarm | Oksijen alarmı (diğer alarmlardan belirgin farklı) | Döngü 3D | 1 | P2 | BEKLİYOR | CLAUDE | |
| oxy_alarm_lamp_tick | Alarm ışığı yanıp söner | Tek 3D | 2 | P3 | BEKLİYOR | CLAUDE | |
| oxy_lever_grab | Kol tutulur | Tek 3D | 3 | P3 | BEKLİYOR | BUL | hand grab metal lever |
| oxy_lever_pull | Kol çekilir (iki kolun yeri ayrı) | Tek 3D | 4 | P2 | BEKLİYOR | BUL | heavy industrial lever pull ratchet |
| oxy_lever_return | Kol geri döner | Tek 3D | 2 | P2 | BEKLİYOR | BUL | lever spring return clunk |
| oxy_release_hiss | İki kol birlikte çekilince basınç boşalır | Tek 3D | 3 | P2 | BEKLİYOR | BUL | compressed air release valve hiss |
| oxy_bottle_hiss | Tüplerden hafif sızıntı | Döngü 3D | 1 | P3 | BEKLİYOR | BUL | gas cylinder faint leak hiss |
| oxy_bottle_strain | Basınç yükselirken tüpte tıkırtı ve gıcırtı | Tek 3D | 4 | P2 | BEKLİYOR | KARMA | pressurized tank metal creak ping |
| oxy_gauge_tick | Basınç ibresi | Tek 3D | 3 | P3 | BEKLİYOR | CLAUDE | |
| oxy_explosion | Süre kaçarsa patlama (kural kesinleşmedi) | Tek 2D | 2 | P2 | AÇIK | BUL | pressure tank explosion metal interior |

### M. Cihaz soğutma, el kitabı ve diğer nesneler

| ID | Ses (ne zaman çalar) | Tip | Var. | Ö | Durum | Kim | Arama (İngilizce) |
|---|---|---|---|---|---|---|---|
| cool_toggle | Amerikan cihazının soğutma anahtarı | Tek 3D | 3 | P2 | BEKLİYOR | KARMA | vintage toggle switch flip |
| cool_fan_start | Fan hızlanır | Tek 3D | 1 | P2 | BEKLİYOR | KARMA | small electric fan spin up |
| cool_fan_loop | Fan çalışır; ısındıkça tizleşip zorlanır | Döngü 3D | 1 | P2 | BEKLİYOR | BUL | old electric fan motor loop |
| cool_fan_stop | Fan yavaşlayıp durur | Tek 3D | 1 | P2 | BEKLİYOR | KARMA | electric fan spin down |
| cool_temp_tick | Sıcaklık ibresi | Tek 3D | 3 | P3 | BEKLİYOR | CLAUDE | |
| cool_amber_warn | Sarı uyarı lambası yanar | Tek 3D | 1 | P2 | BEKLİYOR | CLAUDE | |
| cool_overheat | Aşırı ısınma çıtırtısı (sonucu tanımsız) | Döngü 3D | 1 | P3 | AÇIK | KARMA | overheating electronics sizzle |
| book_page_turn | El kitabında sayfa çevrilir | Tek 3D | 6 | P2 | BEKLİYOR | BUL | old paper page turn |
| phone_cord_creak | Duvardaki ahizenin hafif tıkırtısı | Tek 3D | 2 | P3 | AÇIK | BUL | handset rattle, phone cord creak |
| hatch_wheel_turn | Basınç kapağı çarkı döner (etkileşim yok) | Tek 3D | 2 | P3 | AÇIK | BUL | submarine hatch wheel turning |

### N. Oyun akışı

Başlangıç, kazanma ve kaybetme ekranları henüz tasarlanmadı.

| ID | Ses (ne zaman çalar) | Tip | Var. | Ö | Durum | Kim | Arama (İngilizce) |
|---|---|---|---|---|---|---|---|
| flow_round_start | Kaçış başlar | Tek 2D | 1 | P3 | AÇIK | KARMA | submarine dive klaxon |
| flow_win | Sovyet sularına varış: basınç gevşer, rahatlama | Tek 2D | 1 | P2 | AÇIK | KARMA | submarine surfacing water relief |
| flow_lose_implosion | Kaybetme: gövde çöker, su basar | Tek 2D | 1 | P2 | AÇIK | KARMA | implosion metal crush water rush |
| flow_lose_tail | Kayıptan sonra boğuk sessizlik ve kulak çınlaması | Tek 2D | 1 | P3 | AÇIK | CLAUDE | |

### O. Müzik (öneri, karar bekliyor)

Tasarımda müzik yok. **Öneri:** kabinde sürekli müzik olmasın; yalnız açılış, kazanma ve kaybetme parçaları. Mors ve konuşma temiz kalır, gerilimi gövde sesleri taşır. Son bölüm için nabız döngüsü ikinci seçenektir. Claude sade bir uğultu ya da nabız taslağı sentezleyebilir; iyi sonuç için parça bestelenmeli ya da lisansı uygun kaynaktan bulunmalı.

| ID | Ses (ne zaman çalar) | Tip | Var. | Ö | Durum | Kim | Arama (İngilizce) |
|---|---|---|---|---|---|---|---|
| mus_menu_theme | Ana menü müziği, 60–90 sn (yalnız menü yapılırsa) | Döngü 2D | 1 | P3 | AÇIK | BUL | cold war dark ambient theme loop |
| mus_intro_sting | Açılış, 8–12 sn: alçak analog uğultu, tek nefesli notası | Tek 2D | 1 | P2 | AÇIK | BUL | dark analog synth intro sting |
| mus_critical_pulse | Son 90 sn ya da patlama riski, 30–45 sn: melodisiz nabız | Döngü 2D | 1 | P3 | AÇIK | KARMA | tense low synth pulse loop |
| mus_win_sting | Kazanma, 15–20 sn: yorgun rahatlama, sıcak pad | Tek 2D | 1 | P2 | AÇIK | BUL | relief ambient pad ending |
| mus_lose_sting | Kaybetme, 6–10 sn: alçak darbe, bozulan uğultu, sessizlik | Tek 2D | 1 | P2 | AÇIK | BUL | dark impact drone fail sting |

## 6. Claude neyi halleder, ne bulunmalı

**Claude’un yapabildikleri**
- CLAUDE işaretli sesleri kodla üretmek (oyundaki 22 ses böyle yapıldı).
- Bulunan kayıtları oyuna bağlamak: ne zaman çalacağı, rastgele gövde sesi zamanlayıcısı, 3D yerleşim, perde ve ses oynatma, mikser grupları, mors ve alarm sırasında ortamı kısma, iki oyuncuda eşleme.
- Bulunan dosyalar üzerinde basit işlem: kesme, seviye eşitleme, döngü hazırlama.

**Claude’un yapamadıkları**
- Sesi **duyamaz**. Seviyeyi ölçebilir ama “gerçekçi mi, gerici mi” kararını bir insan kulakla vermelidir.
- Gerçekçi metal iniltisi, su, kabarcık, adım, gaz, kumaş ve kâğıt sesi üretemez (sentez bunlarda zayıf kalır).
- İyi bir müzik bestesinin yerini tutamaz.

### Kim neyi yapacak (listeden otomatik)

<!-- KIM -->
**Claude: yapıldı, kulakla dinlenip onaylanacak (22)**

- G. Elektrik ve sigorta panosu: `power_ship_hum`, `power_crackle`, `power_down`, `power_up`, `fuse_door_open`, `fuse_door_close`, `fuse_lever_down`, `fuse_lever_up`, `fuse_lamp_tick`, `fuse_wrong_arc`
- H. Radyo ve sonar: `radio_morse_tone`, `radio_static`, `radio_knob_tick`, `radio_button`, `radio_dir_button`, `radio_key`, `radio_signal_lock`, `radio_accepted`, `radio_rejected`, `radio_rotated`, `radio_crt_off`, `radio_crt_on`

**Claude: kodla yapacak (AÇIK ve BEKLİYOR olanlar karar ya da mekanik sonrası) (29)**

- A. Ana menü ve arayüz: `ui_menu_hover`, `ui_menu_back`
- B. Bağlantı ve F2 davet listesi: `mp_panel_open`, `mp_panel_close`, `mp_ui_click`, `mp_player_join`, `mp_player_leave`, `mp_connect_fail`
- D. Ortam yatakları (sürekli arka plan): `amb_vent_air`, `amb_crt_whine`
- E. Gerilim: gövde sesleri (basınç, demir, vida, genleşme): `hull_steam_hiss`
- F. Dış su: `water_searchlight_hum`
- G. Elektrik ve sigorta panosu: `emergency_light_on`, `emergency_light_buzz`
- H. Radyo ve sonar: `sonar_contact_on`, `sonar_sweep_ping`
- I. Dümen ve sürüş: `helm_wheel_notch`, `helm_gauge_tick`
- J. Dümen kablo bulmacası: `wire_fault_red`, `wire_status_green`, `wire_led_on`
- K. Torpido: `torp_contact_new`, `torp_contact_beep`
- L. Oksijen istasyonu: `oxy_warning_alarm`, `oxy_alarm_lamp_tick`, `oxy_gauge_tick`
- M. Cihaz soğutma, el kitabı ve diğer nesneler: `cool_temp_tick`, `cool_amber_warn`
- N. Oyun akışı: `flow_lose_tail`

**Karma: arkadaş ham ses bulur, Claude işler ve bağlar (45)**

- A. Ana menü ve arayüz: `ui_menu_click`, `ui_game_start`, `ui_menu_amb`, `ui_end_click`
- D. Ortam yatakları (sürekli arka plan): `amb_deep_pressure`, `amb_hull_tension`, `amb_propeller`
- E. Gerilim: gövde sesleri (basınç, demir, vida, genleşme): `hull_thermal_expand`, `hull_thermal_contract`, `hull_bolt_tick`, `hull_bolt_tighten`, `hull_rivet_pop`, `hull_steel_strain`, `hull_groan_low`, `hull_groan_swell`, `hull_metal_screech`, `hull_pressure_thud`, `hull_distant_boom`, `hull_ext_moan`, `hull_drip`, `hull_glass_stress`, `hull_hatch_aft_creak`, `hull_hatch_top_creak`
- I. Dümen ve sürüş: `helm_wheel_turn`, `helm_wheel_stop`, `helm_maneuver_strain`, `helm_dive_planes`, `helm_propeller_load`, `helm_rock_pass`, `helm_rock_scrape`, `helm_rock_impact`
- K. Torpido: `torp_approach`, `torp_pass_by`, `torp_button_press`, `torp_intercept_blast`, `torp_hit`
- L. Oksijen istasyonu: `oxy_bottle_strain`
- M. Cihaz soğutma, el kitabı ve diğer nesneler: `cool_toggle`, `cool_fan_start`, `cool_fan_stop`, `cool_overheat`
- N. Oyun akışı: `flow_round_start`, `flow_win`, `flow_lose_implosion`
- O. Müzik (öneri, karar bekliyor): `mus_critical_pulse`

**Bulunacak: kayıt ya da kütüphane sesi şart (36)**

- C. Oyuncu: `player_step_own`, `player_step_remote`, `player_deck_creak`, `player_cloth_move`, `player_breath`
- D. Ortam yatakları (sürekli arka plan): `amb_pipe_flow`
- E. Gerilim: gövde sesleri (basınç, demir, vida, genleşme): `hull_pipe_knock`, `hull_pipe_creak`, `hull_strap_creak`
- F. Dış su: `water_outer_bed`, `water_current_swell`, `water_bubble_stream`, `water_bubble_burst`, `water_fish_pass`, `water_jellyfish`
- I. Dümen ve sürüş: `helm_grab`
- J. Dümen kablo bulmacası: `wire_cover`, `wire_screw_turn`, `wire_cable_drag`, `wire_plug_in`, `wire_plug_out`
- K. Torpido: `torp_cap_open`
- L. Oksijen istasyonu: `oxy_lever_grab`, `oxy_lever_pull`, `oxy_lever_return`, `oxy_release_hiss`, `oxy_bottle_hiss`, `oxy_explosion`
- M. Cihaz soğutma, el kitabı ve diğer nesneler: `cool_fan_loop`, `book_page_turn`, `phone_cord_creak`, `hatch_wheel_turn`
- O. Müzik (öneri, karar bekliyor): `mus_menu_theme`, `mus_intro_sting`, `mus_win_sting`, `mus_lose_sting`
<!-- /KIM -->

## 7. Teslim kuralları

- Dosya: **WAV, 48 kHz**. 3D sesler mono; 2D yataklar ve müzik stereo olabilir. Sıkıştırmayı Unity’de ayarlarız.
- Ad: `<ID>_01.wav`, `<ID>_02.wav` … (ID bu listeden).
- Döngüler dikişsiz olsun; tek seferlik seslerin başında boşluk olmasın; tepe değeri en fazla -1 dBTP.
- Her dosya için not: **kaynak bağlantısı, yapan, lisans**. Bu not olmayan dosya oyuna girmez.
- Konulacağı yer (öneri): `Assets/Audio/<bölüm>/`.

## 8. Nereden bulunur

Lisansı her dosyada ayrıca kontrol et; aşağısı yalnız genel bilgidir (2026-11-28’de web aramasıyla bakıldı).

| Kaynak | Ne için | Lisans notu |
|---|---|---|
| [Freesound](https://freesound.org/help/faq) | Gıcırtı, damla, metal, su | Her sesin lisansı ayrı. **CC0** filtrele; CC BY atıf ister; **CC BY-NC kullanma** (ticari kullanıma kapalı). |
| [Sonniss GameAudioGDC](https://gamefromscratch.com/sonniss-27-5gb-sound-effect-giveaway-at-gdc-2024/) | Büyük, kaliteli efekt paketleri | Telifsiz ve atıfsız olarak duyuruluyor; indirilen paketin lisans dosyasını oku. Yapay zekâ eğitiminde kullanım yasak. |
| [Pixabay](https://pixabay.com/service/faq/) | Efekt ve müzik | Ticari kullanım serbest, atıf zorunlu değil; dosyayı tek başına dağıtmak ya da satmak yasak. |
| [Kenney Interface Sounds](https://kenney.nl/assets/interface-sounds) | Arayüz tıkları | CC0. |

Depo herkese açıksa, indirilen ses dosyalarını depoya koymak “tek başına dağıtım” sayılabilir; lisansı buna göre kontrol et. Gerçek Sovyet dönemi şarkı ve kayıtlarını lisansını doğrulamadan kullanma.

## 9. Karar bekleyen konular

1. Ana menü olacak mı? (Şu an yok.)
2. Müzik: yalnız açılış ve bitiş parçaları (önerilen) / buna ek son bölüm nabzı / hiç müzik yok.
3. ~~Rastgele gövde seslerini iki oyuncu aynı anda mı duysun?~~ Karar (2026-11-29, kullanıcı): evet, aynı anda ve aynı yerden. Kayıtlı paket (`Assets/Audio/PS1`) gövde, taban, adım ve oksijen seslerine bağlandı (bkz. `MAIN_GDD.md` › Ses ve ortam).
4. Sesli konuşma oyun dışında mı (Discord, Steam) yoksa oyun içinde mi?
5. Kazanma ve kaybetme nasıl olacak?
