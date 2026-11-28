# Intro voice-over (Russian, Turkish subtitles)

Drop the recorded lines into this folder, one file per line, named exactly by the id: `VO_01.wav`, `VO_02.wav`, …
(WAV, mono, 44.1 or 48 kHz; `.ogg` also works). A little silence at the start and end of a file is fine; keep each line
inside its window so it does not run over the next shot.

Speaker: a Soviet handler talking to the crew over the radio — calm, low, tense, terse, like a spy briefing.

## MiniMax (minimax.io) input — paste the "MiniMax text" column as it is

MiniMax rules used here (platform.minimax.io, T2A):
- Pause: `<#x#>` with x in seconds, 0.01–99.99 (two decimals at most). Always keep at least one word between two pause
  tags (back-to-back tags can drop the second one).
- Sound tags (only with the speech-2.8-hd / speech-2.8-turbo models): `(breath)`, `(inhale)`, `(exhale)`, `(sighs)`,
  `(clear-throat)`, `(emm)`, … Written in English, in round brackets, where the sound should be. On other models leave
  them out (the text is the same without them).
- No other markup: no em dashes, guillemets, slashes or stress accents in the spoken text (they are what made the
  output stumble). Commas and full stops are fine; a pause tag replaces each dash.
- Stress hints for listening back (not for typing): Сайлент (first syllable), Норфолке (first), Североморск (о before рск), за кормой (о before й).

| id | shot | window (s) | MiniMax text | Turkish subtitle | ~length |
|---|---|---|---|---|---|
| VO_01 | 1 Medal "PROJECT SILENT" | 0.5–4.3 | (breath) Товарищи. <#0.4#> У американцев это <#0.25#> проект Сайлент. | Yoldaşlar. Amerikalılar buna / «Project Silent» diyor. | 3.8 s |
| VO_02 | 1 Medal | 4.8–7.6 | Он слышит наши лодки. <#0.35#> Мы его <#0.2#> нет. | Teknelerimizi duyuyor. / Biz onu duyamıyoruz. | 2.8 s |
| VO_03 | 2 Dossier (STOLEN) | 8.5–12.1 | По шуму он узнаёт класс. <#0.3#> Иногда <#0.2#> саму лодку. | Sesinden teknenin sınıfını tanır. / Bazen teknenin kendisini bile. | 3.6 s |
| VO_04 | 2 Dossier | 12.6–15.9 | Вы его взяли. <#0.35#> Но в Норфолке вас заметили. | Onu aldınız. / Ama Norfolk'ta fark edildiniz. | 3.3 s |
| VO_05 | 3 Tracking map | 16.8–20.2 | Теперь вас ищет их флот. <#0.3#> Эсминцы уже вышли. | Şimdi donanmaları sizi arıyor. / Muhripler denize açıldı bile. | 3.4 s |
| VO_06 | 3 Tracking map | 20.8–23.2 | Ваш курс <#0.2#> Североморск. <#0.35#> Домой. | Rotanız Severomorsk. Eve. | 2.4 s |
| VO_07 | 4 Dive outside | 25.0–30.5 | Держитесь глубже. <#0.4#> Идите тихо. <#0.5#> Каждый звук <#0.2#> ваш след. | Derinde kalın. Sessiz gidin. / Her ses, ardınızda bir iz. | 5.0 s |
| VO_08 | 5 Cabin | 32.3–35.6 | Прибор капризный. <#0.25#> Питание, охлаждение, охрана. | Cihaz huysuz: / enerji, soğutma, güvenlik. | 3.6 s |
| VO_09 | 5 Cabin | 36.1–38.9 | Лодка будет ломаться. <#0.3#> Держитесь вместе. | Tekne arıza verecek. / Birlikte kalın. | 3.1 s |
| VO_10 | 6 Sonar powers up | 40.0–42.5 | Они уже за кормой. <#0.5#> (exhale) Слушайте. | Şimdiden arkanızdalar. Dinleyin. | 2.5 s |
| VO_11 | 7 Title "UNDER PRESSURE" | 45.5–47.8 | Удачи, товарищи. <#0.35#> Родина ждёт. | İyi şanslar, yoldaşlar. / Vatan bekliyor. | 2.3 s |

" / " in a subtitle only marks the subtitle's line break (it is never spoken). The playback and subtitle system is not
built yet (to be planned).

Sources: [MiniMax T2A HTTP API](https://platform.minimax.io/docs/api-reference/speech-t2a-http.md),
[MiniMax Speech: the essentials](https://help.scenario.com/articles/9232650555-minimax-speech-the-essentials).
