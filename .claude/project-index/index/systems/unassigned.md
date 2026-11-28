# Not matched by any system pattern (`unassigned`)

Index of commit `cf844af8e3` (2026-11-28).

Add a pattern for these in systems.json.

22 scripts, 1 networked, 3892 lines.

### FishCruisers — `Assets/Environment/Scripts/FishCruisers.cs` (76 l, ~923 tok, rank 5.1)
(no summary comment; read the file header)
- types: FishCruisers (MonoBehaviour) · ns UnderPressure.Sea
- uses: SeaLifeUtil
- used by: - · tools/tests: 1
- placed: prefabs Env_UnderwaterWorld; SampleScene via Env_UnderwaterWorld
- docs: SYSTEM_MAP.md:16 2026-11-28 — Underwater surroundings
- worklog: WORKLOG.md:117 2026-11-28 01:35 (UTC+3) — SefaSelim (Claude Code) — branch cabin-lighting — Living underwater surroundings (e
- last commit: 2026-11-28

### FishSchool — `Assets/Environment/Scripts/FishSchool.cs` (123 l, ~1313 tok, rank 5.1)
(no summary comment; read the file header)
- types: FishSchool (MonoBehaviour) · ns UnderPressure.Sea
- uses: SeaLifeUtil
- used by: - · tools/tests: 1
- placed: prefabs Env_UnderwaterWorld; SampleScene via Env_UnderwaterWorld
- docs: SYSTEM_MAP.md:16 2026-11-28 — Underwater surroundings | CURRENT_STATE.md:33 2026-11-28 — Living underwater surroundings (environment only)
- worklog: WORKLOG.md:117 2026-11-28 01:35 (UTC+3) — SefaSelim (Claude Code) — branch cabin-lighting — Living underwater surroundings (e
- last commit: 2026-11-28

### FollowTarget — `Assets/Environment/Scripts/FollowTarget.cs` (28 l, ~281 tok, rank 5.1)
(no summary comment; read the file header)
- types: FollowTarget (MonoBehaviour) · ns UnderPressure.Sea
- uses: SeaLifeUtil
- used by: - · tools/tests: 1
- placed: prefabs Env_SubExterior; SampleScene via Env_SubExterior
- docs: SYSTEM_MAP.md:16 2026-11-28 — Underwater surroundings | CURRENT_STATE.md:33 2026-11-28 — Living underwater surroundings (environment only)
- worklog: WORKLOG.md:117 2026-11-28 01:35 (UTC+3) — SefaSelim (Claude Code) — branch cabin-lighting — Living underwater surroundings (e
- last commit: 2026-11-28

### JellyfishField — `Assets/Environment/Scripts/JellyfishField.cs` (82 l, ~852 tok, rank 5.1)
(no summary comment; read the file header)
- types: JellyfishField (MonoBehaviour) · ns UnderPressure.Sea
- uses: SeaLifeUtil
- used by: - · tools/tests: 1
- placed: prefabs Env_UnderwaterWorld; SampleScene via Env_UnderwaterWorld
- docs: SYSTEM_MAP.md:16 2026-11-28 — Underwater surroundings
- worklog: WORKLOG.md:117 2026-11-28 01:35 (UTC+3) — SefaSelim (Claude Code) — branch cabin-lighting — Living underwater surroundings (e
- last commit: 2026-11-28

### SeaLifeUtil — `Assets/Environment/Scripts/SeaLifeUtil.cs` (64 l, ~720 tok, rank 142.3)
(no summary comment; read the file header)
- types: SeaLifeUtil · ns UnderPressure.Sea
- authority: presentation
- used by: FishCruisers, FishSchool, FollowTarget, JellyfishField
- docs: SYSTEM_MAP.md:16 2026-11-28 — Underwater surroundings
- worklog: WORKLOG.md:117 2026-11-28 01:35 (UTC+3) — SefaSelim (Claude Code) — branch cabin-lighting — Living underwater surroundings (e
- last commit: 2026-11-28

### MorseCode — `Assets/Scripts/Radio/Logic/MorseCode.cs` (155 l, ~1388 tok, rank 144.7)
Morse timing in units. MAIN_GDD › Radyo ve sonar: letters are clearly apart.
- types: MorseTiming (struct), MorseMark (struct), MorseTimeline, MorseCode · ns UnderPressure.Radio.Logic
- used by: MorseCodeTests, RadioAudio, RadioSonarConfig, RadioSonarPresenter, RadioSonarStation, WordRotation
- docs: SYSTEM_MAP.md:58 2026-11-28 — Radio, Morse and sonar code module

### RadioDirection — `Assets/Scripts/Radio/Logic/RadioDirection.cs` (42 l, ~324 tok, rank 216.5)
The four radio direction buttons (K, D, G, B). MAIN_GDD › Radyo ve sonar.
- types: RadioDirection (enum, byte), RadioDirectionText · ns UnderPressure.Radio.Logic
- used by: RadioModule, RadioModuleTests, RadioSonarPresenter, RadioSonarStation, RadioStationParts, RadioTarget, RadioTargetTests, StationControl, StationInteractor

### RadioModule — `Assets/Scripts/Radio/Logic/RadioModule.cs` (195 l, ~1804 tok, rank 14.9)
States of the radio and sonar module. MAIN_GDD › Radyo ve sonar.
- types: RadioModuleState (enum, byte), SubmitResult (enum, byte), RadioModuleSettings (struct), RadioModule · ns UnderPressure.Radio.Logic
- uses: RadioDirection, RadioRanges, RadioTarget, WordRotation
- used by: RadioAudio, RadioModuleTests, RadioSonarConfig, RadioSonarPresenter, RadioSonarStation
- docs: SYSTEM_MAP.md:58 2026-11-28 — Radio, Morse and sonar code module
- worklog: WORKLOG.md:301 2026-11-28 04:32 (UTC+3) — Turan (Claude Code, gameplay-programmer subagent) — branch v0.5-merge — EditMode te | WORKLOG.md:309 2026-11-28 05:38 (UTC+3) — Turan (Claude Code) — branch v0.5-merge — Radio, Morse and sonar code module

### RadioTarget — `Assets/Scripts/Radio/Logic/RadioTarget.cs` (91 l, ~1029 tok, rank 16.5)
Knob limits and how far a new target must be from the old one. Values come from RadioSonarConfig.
- types: RadioRanges (struct), RadioTarget (struct, IEquatable) · ns UnderPressure.Radio.Logic
- uses: RadioDirection, RadioDirectionText
- used by: RadioModule, RadioModuleTests, RadioSonarConfig, RadioSonarPresenter, RadioSonarStation, RadioTargetTests
- docs: SYSTEM_MAP.md:58 2026-11-28 — Radio, Morse and sonar code module
- worklog: WORKLOG.md:309 2026-11-28 05:38 (UTC+3) — Turan (Claude Code) — branch v0.5-merge — Radio, Morse and sonar code module

### WordRotation — `Assets/Scripts/Radio/Logic/WordRotation.cs` (56 l, ~493 tok, rank 10.3)
The code words the American system sends. MAIN_GDD › Radyo ve sonar: the first word is always the first in the list (SOLARK); after each system change a random word from the rest of the list, never the same twice in a row.
- types: WordRotation · ns UnderPressure.Radio.Logic
- uses: MorseCode
- used by: RadioModule, WordRotationTests
- docs: SYSTEM_MAP.md:58 2026-11-28 — Radio, Morse and sonar code module

### RadioAudio — `Assets/Scripts/Radio/RadioAudio.cs` (318 l, ~3539 tok, rank 5.3)
Procedural sound of the radio and sonar station (MAIN_GDD › Radyo ve sonar): the Morse tone, radio static and the clicks, beeps and buzzers of the controls. No audio files: everything is synthesised so it needs no assets.
- types: RadioAudio (MonoBehaviour), Cue (enum) · ns UnderPressure.Radio
- uses: MorseTimeline, RadioModuleState, RadioSonarConfig
- used by: RadioSonarPresenter · tools/tests: 1
- placed: SampleScene x1 (RadioSonarStation)
- docs: SYSTEM_MAP.md:58 2026-11-28 — Radio, Morse and sonar code module
- worklog: WORKLOG.md:309 2026-11-28 05:38 (UTC+3) — Turan (Claude Code) — branch v0.5-merge — Radio, Morse and sonar code module

### RadioSonarConfig — `Assets/Scripts/Radio/RadioSonarConfig.cs` (106 l, ~1414 tok, rank 7.5)
Every tunable value of the radio and sonar module (MAIN_GDD › Radyo ve sonar). Nothing gameplay-related is hard-coded in the station, the presenter or the audio.
- types: RadioSonarConfig (ScriptableObject) · ns UnderPressure.Radio
- uses: MorseTiming, RadioModuleSettings, RadioRanges
- used by: RadioAudio, RadioSonarPresenter, RadioSonarStation, StationInteractor · tools/tests: 1
- docs: SYSTEM_MAP.md:58 2026-11-28 — Radio, Morse and sonar code module
- worklog: WORKLOG.md:309 2026-11-28 05:38 (UTC+3) — Turan (Claude Code) — branch v0.5-merge — Radio, Morse and sonar code module

### RadioSonarPresenter — `Assets/Scripts/Radio/RadioSonarPresenter.cs` (846 l, ~9525 tok, rank 4.9)
Everything the players see and hear of the radio and sonar module (MAIN_GDD › Radyo ve sonar): the three phosphor screens, the scrolling Morse strip, the knobs turning, the buttons and keys moving, the lock lamp, the sonar contact…
- types: RadioSonarPresenter (MonoBehaviour), Screen · ns UnderPressure.Radio
- uses: Cue, MorseMark, MorseTimeline, RadioAudio, RadioDirection, RadioDirectionText, RadioModuleState, RadioSonarConfig, RadioSonarStation, RadioStationParts, RadioTarget, StationControl +1
- used by: InviteOverlay, StationInteractor · tools/tests: 1
- placed: SampleScene x1 (RadioSonarStation)
- docs: SYSTEM_MAP.md:41 2026-11-28 — Radio and sonar station parts (for gameplay scripts) | SYSTEM_MAP.md:58 2026-11-28 — Radio, Morse and sonar code module
- worklog: WORKLOG.md:309 2026-11-28 05:38 (UTC+3) — Turan (Claude Code) — branch v0.5-merge — Radio, Morse and sonar code module

### RadioSonarStation — `Assets/Scripts/Radio/RadioSonarStation.cs` (423 l, ~4181 tok, rank 8.9)
The radio and sonar module (MAIN_GDD › Radyo ve sonar): the sonar screen asks for a frequency and direction, the player tunes the two knobs, presses the direction, decodes the Morse word on the radio and types it on the sonar keyb…
- types: RadioSonarStation (NetworkBehaviour) · ns UnderPressure.Radio
- authority: server
- net: Cmd CmdSetKnob, CmdPressDirection, CmdTypeLetter, CmdBackspace, CmdSubmit · Rpc RpcPartPressed, RpcCodeJudged · SyncVar left, pressed, right, signalStart, state, systemIndex, targetDir, targetFrac, targetWhole, typed, unlockedAt, word · [Server]x3
- uses: MorseCode, MorseTimeline, RadioDirection, RadioModule, RadioModuleState, RadioSonarConfig, RadioTarget, SubmitResult
- used by: RadioSonarPresenter, StationControl, StationInteractor · tools/tests: 1
- placed: SampleScene x1 (RadioSonarStation)
- docs: SYSTEM_MAP.md:58 2026-11-28 — Radio, Morse and sonar code module | CURRENT_STATE.md:68 2026-11-28 — Radio, Morse and sonar code module
- worklog: WORKLOG.md:309 2026-11-28 05:38 (UTC+3) — Turan (Claude Code) — branch v0.5-merge — Radio, Morse and sonar code module

### RadioStationParts — `Assets/Scripts/Radio/RadioStationParts.cs` (89 l, ~1047 tok, rank 5.2)
Finds the radio and sonar parts of the submarine model by name (SYSTEM_MAP › Radio and sonar station parts). Everything sits under Station_Soviet_Listening in the submarine FBX.
- types: RadioStationParts · ns UnderPressure.Radio
- uses: RadioDirection
- used by: RadioSonarPresenter · tools/tests: 1
- docs: SYSTEM_MAP.md:58 2026-11-28 — Radio, Morse and sonar code module
- worklog: WORKLOG.md:309 2026-11-28 05:38 (UTC+3) — Turan (Claude Code) — branch v0.5-merge — Radio, Morse and sonar code module

### StationControl — `Assets/Scripts/Radio/StationControl.cs` (151 l, ~1461 tok, rank 6.7)
One clickable part of the radio and sonar station (a knob, a direction button or a key). Added at runtime by RadioSonarPresenter; builds its own trigger box from the part's meshes so the FBX and the prefab get no colliders.
- types: StationControlKind (enum, byte), StationControl (MonoBehaviour) · ns UnderPressure.Radio
- uses: RadioDirection, RadioSonarStation
- used by: RadioSonarPresenter, StationInteractor
- docs: SYSTEM_MAP.md:58 2026-11-28 — Radio, Morse and sonar code module
- worklog: WORKLOG.md:309 2026-11-28 05:38 (UTC+3) — Turan (Claude Code) — branch v0.5-merge — Radio, Morse and sonar code module

### StationInteractor — `Assets/Scripts/Radio/StationInteractor.cs` (301 l, ~2854 tok, rank 4.7)
Local player's hands on the radio and sonar station (MAIN_GDD › Radyo ve sonar): a centre crosshair aims at a StationControl; the wheel or a left-drag turns a knob and a click presses a button or a key of the sonar keyboard.
- types: StationInteractor (MonoBehaviour) · ns UnderPressure.Radio
- uses: InviteOverlay, PlayerMotor, RadioDirectionText, RadioSonarConfig, RadioSonarStation, Screen, StationControl, StationControlKind, SteamBootstrap
- used by: - · tools/tests: 1
- placed: prefabs Player
- docs: SYSTEM_MAP.md:58 2026-11-28 — Radio, Morse and sonar code module
- worklog: WORKLOG.md:309 2026-11-28 05:38 (UTC+3) — Turan (Claude Code) — branch v0.5-merge — Radio, Morse and sonar code module

### MorseCodeTests — `Assets/Tests/EditMode/MorseCodeTests.cs` (180 l, ~1584 tok, rank 4.2)
MorseCode / MorseTimeline. MAIN_GDD › Radyo ve sonar.
- types: MorseCodeTests · ns UnderPressure.Radio.Tests
- uses: MorseCode, MorseMark, MorseTimeline, MorseTiming
- worklog: WORKLOG.md:301 2026-11-28 04:32 (UTC+3) — Turan (Claude Code, gameplay-programmer subagent) — branch v0.5-merge — EditMode te

### RadioModuleTests — `Assets/Tests/EditMode/RadioModuleTests.cs` (360 l, ~3056 tok, rank 4.2)
RadioModule state machine. MAIN_GDD › Radyo ve sonar.
- types: RadioModuleTests · ns UnderPressure.Radio.Tests
- uses: RadioDirection, RadioModule, RadioModuleSettings, RadioModuleState, RadioRanges, RadioTarget, SubmitResult
- worklog: WORKLOG.md:301 2026-11-28 04:32 (UTC+3) — Turan (Claude Code, gameplay-programmer subagent) — branch v0.5-merge — EditMode te

### RadioTargetTests — `Assets/Tests/EditMode/RadioTargetTests.cs` (106 l, ~1033 tok, rank 4.2)
RadioTarget / RadioRanges. MAIN_GDD › Radyo ve sonar.
- types: RadioTargetTests · ns UnderPressure.Radio.Tests
- uses: RadioDirection, RadioRanges, RadioTarget
- worklog: WORKLOG.md:301 2026-11-28 04:32 (UTC+3) — Turan (Claude Code, gameplay-programmer subagent) — branch v0.5-merge — EditMode te

### WordRotationTests — `Assets/Tests/EditMode/WordRotationTests.cs` (79 l, ~686 tok, rank 4.2)
WordRotation. MAIN_GDD › Radyo ve sonar: first word SOLARK, then never the same twice in a row.
- types: WordRotationTests · ns UnderPressure.Radio.Tests
- uses: WordRotation
- worklog: WORKLOG.md:301 2026-11-28 04:32 (UTC+3) — Turan (Claude Code, gameplay-programmer subagent) — branch v0.5-merge — EditMode te

### Readme — `Assets/TutorialInfo/Readme.cs` (21 l, ~108 tok, rank 51.4)
(no summary comment; read the file header)
- types: Readme (ScriptableObject), Section
- used by: - · tools/tests: 1
- last commit: 2026-11-27
