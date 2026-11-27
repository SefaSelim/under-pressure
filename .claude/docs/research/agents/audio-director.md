# Research notes: audio-director

Researched 2026-11-05 (web search) for the crewout toolkit pass. Findings are summarised; read the source before quoting a number.

## Findings

- Sony ASWG -23 LUFS ±2, true peak -1 dBTP, LRA ≤ 20 LU; ITU-R BS.2434 about -24 LKFS console; LRA matters for fatigue.
- Unity mixer: snapshots, ducking per group, exposed parameters; spatial effects at the source before the mixer.

## What changed in the agent

- Added the crewout banner (points to `.claude/docs/crewout-baseline.md`).
- Added *In crewout* (real paths, systems, rules) and *Craft (researched 2026-11)* sections.

## Sources

- [Designing Sound: video games and loudness standards (Sony ASWG)](https://designingsound.org/2012/07/30/video-games-and-loudness-standards-interview-with-sonys-garry-taylor/)
- [ITU-R BS.2434 report (game loudness)](https://www.itu.int/dms_pub/itu-r/opb/rep/R-REP-BS.2434-2018-PDF-E.pdf)
- [Audiokinetic: loudness processing best practices](https://audiokinetic.com/loudness-processing-best-practices-series-chapter1-loudness-measurement-part1)
- [Designing Sound: loudness in game audio](https://designingsound.org/2013/02/loudness-in-game-audio/)
- [Unity 6000.6 Manual: Audio Mixer overview](https://docs.unity.com/en-us/engine/6000.6/manual/audio/mixer/overview.md)
