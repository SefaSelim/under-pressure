# Victory finale radio (Russian, Turkish subtitles)

The opening's Soviet handler speaks twice on the same radio in shot 3 of the finale "Güvenli sular" (MAIN_GDD › Zafer
finali). Recorded (user, 2026-11-29) as `WIN_00.wav` and `WIN_01.wav` (planned as VO_12 / VO_13), levelled to −16 LUFS
(TP −1.5 dB, 32 kHz mono kept; untouched originals in `Source~/original/`) and linked by *Under Pressure › Setup ›
Outro* (or `OutroSetup.LinkVoiceOnly()`, which links recordings without rebuilding the rest).

Level: the same as the opening (loudnorm I −16 LUFS, TP −1.5 dB, like `Assets/Audio/Intro/Voice/VO_01–11`), same voice.

| id | when (finale clock) | delivery | MiniMax text | Turkish subtitle |
|---|---|---|---|---|
| WIN_00 (VO_12) | 10.8–12.9 s (2.07 s) | flat, like reporting for duty | Вы в советских водах. | Sovyet sularındasınız. |
| WIN_01 (VO_13) | 14.0–16.6 s (2.60 s) | after one breath out, lower | (exhale) С возвращением, <#0.2#> товарищи. | Hoş geldiniz, yoldaşlar. |

Stress hints for listening back (not for typing): советских (first syllable), возвращением (щ before ением).
MiniMax rules as in `Assets/Audio/Intro/Voice/VOICE_LINES.md` (pause tags, sound tags only on speech-2.8 models).
A line longer than its window is fine up to ~0.5 s; the subtitle follows the clip's real length.

## Defeat ending "Sessizlik" (MAIN_GDD › Kötü son)

Shot 4 "Cevap yok": the radio in the dark cabin, the handler calls three times and nobody answers. Same voice and level.
Recorded (user, 2026-11-29) as `LOS_00.wav`, `LOS_01.wav`, `LOS_02.wav` (planned as VO_14–16), levelled and linked
the same way.

| id | when (defeat clock) | delivery | MiniMax text | Turkish subtitle |
|---|---|---|---|---|
| LOS_00 (VO_14) | 19.8 s (1.93 s) | flat, a routine check call on a channel he expects to answer | Ответьте, <#0.25#> товарищи. | Cevap verin, yoldaşlar. |
| LOS_01 (VO_15) | 22.0 s (1.96 s) | same level, a little slower; «Приём» clipped, handing the channel back | Вы меня слышите? <#0.4#> Приём. | Beni duyuyor musunuz? |
| LOS_02 (VO_16) | 24.4 s (1.44 s) | a breath, lower and quieter; holds «Родина», «ждёт» falls away | (breath) Родина <#0.3#> ждёт. | Vatan bekliyor. |

«Приём» is the Soviet radio "over"; it is spoken but not subtitled (the Turkish "Tamam" would read as "okay").
Stress hints: Ответьте (second syllable), товарищи (second), Родина (first), Приём (last). If VO_15 comes in long,
move VO_16 to ~5.6 s in `DefeatConfig.asset`.
