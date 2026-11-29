# Victory finale radio (Russian, Turkish subtitles)

The opening's Soviet handler speaks twice on the same radio in shot 3 of the finale "Güvenli sular" (MAIN_GDD › Zafer
finali). Drop the recordings here, named exactly `VO_12.wav` and `VO_13.wav` (WAV mono, 44.1/48 kHz; `.ogg` also works),
then run **Under Pressure › Setup › Outro** once to link them. Until then the subtitle shows alone, for the window below.

Level: the same as the opening (loudnorm I −16 LUFS, TP −1.5 dB, like `Assets/Audio/Intro/Voice/VO_01–11`), same voice.

| id | when (finale clock) | delivery | MiniMax text | Turkish subtitle |
|---|---|---|---|---|
| VO_12 | 10.8–12.6 s (1.8 s) | flat, like reporting for duty | Вы в советских водах. | Sovyet sularındasınız. |
| VO_13 | 14.0–16.5 s (2.5 s) | after one breath out, lower | (exhale) С возвращением, <#0.2#> товарищи. | Hoş geldiniz, yoldaşlar. |

Stress hints for listening back (not for typing): советских (first syllable), возвращением (щ before ением).
MiniMax rules as in `Assets/Audio/Intro/Voice/VOICE_LINES.md` (pause tags, sound tags only on speech-2.8 models).
A line longer than its window is fine up to ~0.5 s; the subtitle follows the clip's real length.

## Defeat ending "Sessizlik" (MAIN_GDD › Kötü son)

Shot 4 "Cevap yok": the radio in the dark cabin, the handler calls three times and nobody answers. Same voice and level.
Files `VO_14.wav`, `VO_15.wav`, `VO_16.wav` in this folder, then run **Under Pressure › Setup › Outro**.

| id | when (defeat clock) | delivery | MiniMax text | Turkish subtitle |
|---|---|---|---|---|
| VO_14 | 19.8 s (~1.6 s) | flat, a routine check call on a channel he expects to answer | Ответьте, <#0.25#> товарищи. | Cevap verin, yoldaşlar. |
| VO_15 | 22.0 s (~2.1 s) | same level, a little slower; «Приём» clipped, handing the channel back | Вы меня слышите? <#0.4#> Приём. | Beni duyuyor musunuz? |
| VO_16 | 24.4 s (~1.8 s) | a breath, lower and quieter; holds «Родина», «ждёт» falls away | (breath) Родина <#0.3#> ждёт. | Vatan bekliyor. |

«Приём» is the Soviet radio "over"; it is spoken but not subtitled (the Turkish "Tamam" would read as "okay").
Stress hints: Ответьте (second syllable), товарищи (second), Родина (first), Приём (last). If VO_15 comes in long,
move VO_16 to ~5.6 s in `DefeatConfig.asset`.
