# Research notes: art-audio-ui skills

Researched 2026-11-05 for the crewout toolkit pass.

Skills: `art-bible`, `asset-spec`, `asset-audit`, `team-audio`, `team-ui`, `ux-design`, `ux-review`, `unity-vfx-game-feel`

## What changed

- A *crewout override* block after the frontmatter: uGUI built in code, Synty art, audio components, Loc.T keys; decisions into MAIN_GDD.md and changes into WORKLOG.md; project index.
- Skill-specific notes: `unity-vfx-game-feel`.
- A *Craft (researched 2026-11)* section:

  - Art: silhouette, value (3-5 groups per view) and colour carry readability in stylised low poly; check key assets in greyscale at gameplay distance.
  - Audio: measure integrated loudness (console references about -23/-24 LUFS, true peak ≤ -1 dBTP); mix by category with mixer snapshots and ducking; spatial settings on the AudioSource.
  - UI/UX: context-sensitive HUD with a clear centre; colour never the only channel (XAG 103); subtitles scalable to 200%; full remapping; heuristic pass (Nielsen/PLAY) before playtests.

## Sources

- [80.lv: stylized low poly 3D for video games](https://80.lv/articles/stylized-low-poly-3d-for-video-games)
- [Designing Sound: video games and loudness standards (Sony ASWG)](https://designingsound.org/2012/07/30/video-games-and-loudness-standards-interview-with-sonys-garry-taylor/)
- [ITU-R BS.2434 report (game loudness)](https://www.itu.int/dms_pub/itu-r/opb/rep/R-REP-BS.2434-2018-PDF-E.pdf)
- [Unity 6000.6 Manual: Audio Mixer overview](https://docs.unity.com/en-us/engine/6000.6/manual/audio/mixer/overview.md)
- [Unity 6000.6 Manual: comparison of UI systems](https://docs.unity.com/en-us/engine/6000.6/manual/uitoolkits/ui-system-compare.md)
- [Xbox Accessibility Guidelines](https://learn.microsoft.com/gaming/accessibility/guidelines)
- [Xbox accessibility feature tags](https://devdocs.xbox.com/build/game-principles/accessibility/accessibility-feature-tags.md)
- [Game UX case study: STEEP onboarding (Nielsen heuristics)](https://medium.com/@fibrouspaper/game-ux-case-study-steeps-onboarding-14c35e890331)
- [SBGames: diegetic interfaces and their UX, systematic mapping](https://sol.sbc.org.br/index.php/sbgames/article/view/45403)
