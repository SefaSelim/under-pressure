# Not matched by any system pattern (`unassigned`)

Index of commit `08f70b4361` (2026-11-28).

Add a pattern for these in systems.json.

58 scripts, 4 networked, 12671 lines.

### FishCruisers — `Assets/Environment/Scripts/FishCruisers.cs` (76 l, ~923 tok, rank 2.3)
(no summary comment; read the file header)
- types: FishCruisers (MonoBehaviour) · ns UnderPressure.Sea
- uses: SeaLifeUtil
- used by: - · tools/tests: 1
- placed: prefabs Env_UnderwaterWorld; SampleScene via Env_UnderwaterWorld
- docs: SYSTEM_MAP.md:16 2026-11-28 — Underwater surroundings
- worklog: WORKLOG.md:117 2026-11-28 01:35 (UTC+3) — SefaSelim (Claude Code) — branch cabin-lighting — Living underwater surroundings (e
- last commit: 2026-11-28

### FishSchool — `Assets/Environment/Scripts/FishSchool.cs` (123 l, ~1313 tok, rank 2.3)
(no summary comment; read the file header)
- types: FishSchool (MonoBehaviour) · ns UnderPressure.Sea
- uses: SeaLifeUtil
- used by: - · tools/tests: 1
- placed: prefabs Env_UnderwaterWorld; SampleScene via Env_UnderwaterWorld
- docs: SYSTEM_MAP.md:16 2026-11-28 — Underwater surroundings | CURRENT_STATE.md:33 2026-11-28 — Living underwater surroundings (environment only)
- worklog: WORKLOG.md:117 2026-11-28 01:35 (UTC+3) — SefaSelim (Claude Code) — branch cabin-lighting — Living underwater surroundings (e
- last commit: 2026-11-28

### FollowTarget — `Assets/Environment/Scripts/FollowTarget.cs` (28 l, ~281 tok, rank 2.3)
(no summary comment; read the file header)
- types: FollowTarget (MonoBehaviour) · ns UnderPressure.Sea
- uses: SeaLifeUtil
- used by: - · tools/tests: 1
- placed: prefabs Env_SubExterior; SampleScene via Env_SubExterior
- docs: SYSTEM_MAP.md:16 2026-11-28 — Underwater surroundings | CURRENT_STATE.md:33 2026-11-28 — Living underwater surroundings (environment only)
- worklog: WORKLOG.md:117 2026-11-28 01:35 (UTC+3) — SefaSelim (Claude Code) — branch cabin-lighting — Living underwater surroundings (e
- last commit: 2026-11-28

### JellyfishField — `Assets/Environment/Scripts/JellyfishField.cs` (82 l, ~852 tok, rank 2.3)
(no summary comment; read the file header)
- types: JellyfishField (MonoBehaviour) · ns UnderPressure.Sea
- uses: SeaLifeUtil
- used by: - · tools/tests: 1
- placed: prefabs Env_UnderwaterWorld; SampleScene via Env_UnderwaterWorld
- docs: SYSTEM_MAP.md:16 2026-11-28 — Underwater surroundings
- worklog: WORKLOG.md:117 2026-11-28 01:35 (UTC+3) — SefaSelim (Claude Code) — branch cabin-lighting — Living underwater surroundings (e
- last commit: 2026-11-28

### SeaLifeUtil — `Assets/Environment/Scripts/SeaLifeUtil.cs` (64 l, ~720 tok, rank 65.7)
(no summary comment; read the file header)
- types: SeaLifeUtil · ns UnderPressure.Sea
- authority: presentation
- used by: FishCruisers, FishSchool, FollowTarget, JellyfishField
- docs: SYSTEM_MAP.md:16 2026-11-28 — Underwater surroundings
- worklog: WORKLOG.md:117 2026-11-28 01:35 (UTC+3) — SefaSelim (Claude Code) — branch cabin-lighting — Living underwater surroundings (e
- last commit: 2026-11-28

### MandatoryEventGate — `Assets/Scripts/Events/Logic/MandatoryEventGate.cs` (61 l, ~600 tok, rank 41.1)
Spacing rule for mandatory events (zorunlu event): after one starts, no other mandatory event may start for at least MinGapSeconds. MAIN_GDD › Zorunlu eventler.
- types: MandatoryEventGate · ns UnderPressure.Events.Logic
- used by: MandatoryEventDirector, MandatoryEventGateTests
- docs: SYSTEM_MAP.md:135 2026-11-28 — Power cut, fuse panel and mandatory events
- worklog: WORKLOG.md:395 2026-11-28 07:10 (UTC+3) — Turan (Claude Code) — branch v0.7-radio-morse — Power-cut event, working fuse panel
- last commit: 2026-11-28

### MandatoryEventDevKeys — `Assets/Scripts/Events/MandatoryEventDevKeys.cs` (103 l, ~1144 tok, rank 2.1)
Developer keys for testing mandatory events (Editor and development builds, host only;
- types: MandatoryEventDevKeys (MonoBehaviour) · ns UnderPressure.Events
- uses: OxygenStation, PlayerMotor, PowerFuseStation, RadioSonarStation, WireCabinetStation
- used by: - · tools/tests: 1
- placed: SampleScene x1 (MandatoryEventDirector)
- docs: SYSTEM_MAP.md:135 2026-11-28 — Power cut, fuse panel and mandatory events | SYSTEM_MAP.md:161 2026-11-28 — Helm wire fault (working cable puzzle) | SYSTEM_MAP.md:242 2026-11-28 — Oxygen pressure station (code)
- worklog: WORKLOG.md:395 2026-11-28 07:10 (UTC+3) — Turan (Claude Code) — branch v0.7-radio-morse — Power-cut event, working fuse panel | WORKLOG.md:519 2026-11-28 12:11 (UTC+3) — Turan (Claude Code) — branch v0.10-helm-wires — Helm wire puzzle mechanic | WORKLOG.md:641 2026-11-28 13:33 (UTC+3) — Turan (Claude Code) — branch v0.10-helm-wires — Oxygen pressure station works (code
- last commit: 2026-11-28

### MandatoryEventDirector — `Assets/Scripts/Events/MandatoryEventDirector.cs` (76 l, ~787 tok, rank 3.1)
Keeps mandatory events apart (MAIN_GDD › Zorunlu eventler): after one mandatory event starts (the power cut, the American sonar's code change, and every later event of that kind), no other one may start for at least minGapSeconds.…
- types: MandatoryEventDirector (MonoBehaviour) · ns UnderPressure.Events
- uses: MandatoryEventGate
- used by: PowerFuseStation, RadioSonarStation, WireCabinetStation · tools/tests: 1
- placed: SampleScene x1 (MandatoryEventDirector)
- docs: SYSTEM_MAP.md:135 2026-11-28 — Power cut, fuse panel and mandatory events | SYSTEM_MAP.md:182 2026-11-28 — Oxygen pressure station hookup (for the programmer) | SYSTEM_MAP.md:242 2026-11-28 — Oxygen pressure station (code) | CURRENT_STATE.md:88 2026-11-28 — Power-cut event and working fuse panel; mandatory-event gap
- worklog: WORKLOG.md:395 2026-11-28 07:10 (UTC+3) — Turan (Claude Code) — branch v0.7-radio-morse — Power-cut event, working fuse panel | WORKLOG.md:641 2026-11-28 13:33 (UTC+3) — Turan (Claude Code) — branch v0.10-helm-wires — Oxygen pressure station works (code
- last commit: 2026-11-28

### AimTriggerBox — `Assets/Scripts/Interaction/AimTriggerBox.cs` (56 l, ~573 tok, rank 19.9)
Fits a runtime trigger BoxCollider on a host transform around a set of meshes, so clickable model parts need no saved colliders in the FBX or the prefab.
- types: AimTriggerBox · ns UnderPressure.Interaction
- used by: OxygenPresenter, PowerFusePresenter, StationControl, WireCabinetPresenter
- docs: SYSTEM_MAP.md:135 2026-11-28 — Power cut, fuse panel and mandatory events | SYSTEM_MAP.md:182 2026-11-28 — Oxygen pressure station hookup (for the programmer) | SYSTEM_MAP.md:220 2026-11-28 — Periscope hookup (for the programmer)
- worklog: WORKLOG.md:395 2026-11-28 07:10 (UTC+3) — Turan (Claude Code) — branch v0.7-radio-morse — Power-cut event, working fuse panel
- last commit: 2026-11-28

### IAimDragTarget — `Assets/Scripts/Interaction/IAimDragTarget.cs` (26 l, ~277 tok, rank 3.0)
An IAimTarget that is held and dragged with the left mouse button instead of clicked (the helm wire cabinet's plugs).
- types: IAimDragTarget (interface, IAimTarget) · ns UnderPressure.Interaction
- uses: IAimTarget
- used by: OxygenPumpControl, StationInteractor, WirePlugControl
- docs: SYSTEM_MAP.md:161 2026-11-28 — Helm wire fault (working cable puzzle) | SYSTEM_MAP.md:242 2026-11-28 — Oxygen pressure station (code)
- worklog: WORKLOG.md:519 2026-11-28 12:11 (UTC+3) — Turan (Claude Code) — branch v0.10-helm-wires — Helm wire puzzle mechanic | WORKLOG.md:641 2026-11-28 13:33 (UTC+3) — Turan (Claude Code) — branch v0.10-helm-wires — Oxygen pressure station works (code
- last commit: 2026-11-28

### IAimTarget — `Assets/Scripts/Interaction/IAimTarget.cs` (28 l, ~256 tok, rank 34.9)
Something the local player's centre crosshair can aim at and left-click (the fuse panel's door and fuses).
- types: IAimTarget (interface) · ns UnderPressure.Interaction
- used by: FuseControl, IAimDragTarget, StationInteractor
- docs: SYSTEM_MAP.md:135 2026-11-28 — Power cut, fuse panel and mandatory events | SYSTEM_MAP.md:182 2026-11-28 — Oxygen pressure station hookup (for the programmer)
- worklog: WORKLOG.md:395 2026-11-28 07:10 (UTC+3) — Turan (Claude Code) — branch v0.7-radio-morse — Power-cut event, working fuse panel
- last commit: 2026-11-28

### OxygenPressure — `Assets/Scripts/Oxygen/Logic/OxygenPressure.cs` (277 l, ~2722 tok, rank 76.3)
What a Step call changed. One value per step (None when nothing notable happened).
- types: OxygenStep (enum), OxygenRules, OxygenPressure · ns UnderPressure.Oxygen.Logic
- used by: OxygenConfig, OxygenPressureTests, OxygenStation
- docs: SYSTEM_MAP.md:242 2026-11-28 — Oxygen pressure station (code)
- worklog: WORKLOG.md:641 2026-11-28 13:33 (UTC+3) — Turan (Claude Code) — branch v0.10-helm-wires — Oxygen pressure station works (code

### OxygenAudio — `Assets/Scripts/Oxygen/OxygenAudio.cs` (323 l, ~3897 tok, rank 2.5)
Procedural sound of the oxygen station (MAIN_GDD › Oksijen basınç istasyonu), no audio files, like PowerAudio: loops: the siren (a slow wail from 75 %, a fast harsh wail from 90 %, cross-faded), the "psss" of each valve while vent…
- types: OxygenAudio (MonoBehaviour), Cue (enum) · ns UnderPressure.Oxygen
- uses: OxygenConfig
- used by: OxygenPresenter, PowerFusePresenter, RadioSonarPresenter, WireCabinetPresenter
- docs: SYSTEM_MAP.md:242 2026-11-28 — Oxygen pressure station (code)
- worklog: WORKLOG.md:641 2026-11-28 13:33 (UTC+3) — Turan (Claude Code) — branch v0.10-helm-wires — Oxygen pressure station works (code

### OxygenConfig — `Assets/Scripts/Oxygen/OxygenConfig.cs` (82 l, ~995 tok, rank 6.1)
Every tunable value of the oxygen pressure station (MAIN_GDD › Oksijen basınç istasyonu). The pressure rules themselves (fill curve, vent duration) are fed into OxygenRules. Asset: Assets/Settings/Gameplay/OxygenConfig.asset.
- types: OxygenConfig (ScriptableObject) · ns UnderPressure.Oxygen
- uses: OxygenRules
- used by: OxygenAudio, OxygenPresenter, OxygenStation · tools/tests: 1
- docs: SYSTEM_MAP.md:242 2026-11-28 — Oxygen pressure station (code)
- worklog: WORKLOG.md:641 2026-11-28 13:33 (UTC+3) — Turan (Claude Code) — branch v0.10-helm-wires — Oxygen pressure station works (code

### OxygenPresenter — `Assets/Scripts/Oxygen/OxygenPresenter.cs` (925 l, ~10682 tok, rank 3.1)
Everything the players see and hear of the oxygen station (MAIN_GDD › Oksijen basınç istasyonu), on every peer, from the synced state of OxygenStation: gauge needle (sprung, trembling in the danger zone), the 20-segment bar (green…
- types: OxygenPresenter (MonoBehaviour) · ns UnderPressure.Oxygen
- uses: AimTriggerBox, Cue, OxygenAudio, OxygenConfig, OxygenEventKind, OxygenPumpControl, OxygenStation, Screen, StationInteractor, ViewKick
- used by: OxygenPumpControl · tools/tests: 1
- docs: SYSTEM_MAP.md:242 2026-11-28 — Oxygen pressure station (code)
- worklog: WORKLOG.md:641 2026-11-28 13:33 (UTC+3) — Turan (Claude Code) — branch v0.10-helm-wires — Oxygen pressure station works (code

### OxygenPumpControl — `Assets/Scripts/Oxygen/OxygenPumpControl.cs` (47 l, ~403 tok, rank 2.1)
One pump handle of the oxygen station (MAIN_GDD › Oksijen basınç istasyonu): aimed at with the crosshair and held with the left button (IAimDragTarget: press = take hold, release = let go). Its trigger box sits on the pump pivot.
- types: OxygenPumpControl (MonoBehaviour) · ns UnderPressure.Oxygen
- uses: IAimDragTarget, OxygenPresenter, OxygenStation
- used by: OxygenPresenter
- docs: SYSTEM_MAP.md:242 2026-11-28 — Oxygen pressure station (code)
- worklog: WORKLOG.md:641 2026-11-28 13:33 (UTC+3) — Turan (Claude Code) — branch v0.10-helm-wires — Oxygen pressure station works (code

### OxygenStation — `Assets/Scripts/Oxygen/OxygenStation.cs` (293 l, ~3127 tok, rank 4.0)
The oxygen pressure station (MAIN_GDD › Oksijen basınç istasyonu): one shared pressure for both cylinders rises on its own while two players are connected (fast, then slower in the danger zone: 50 % at 40 s, the alarm at 75 % at 7…
- types: OxygenEventKind (enum, byte), OxygenStation (NetworkBehaviour) · ns UnderPressure.Oxygen
- authority: server
- net: Cmd CmdPress, CmdRelease · Rpc RpcEvent · SyncVar exploded, explodedAt, filling, holderA, holderB, pressure, ventDuration, ventStartPressure, ventStartTime, venting · [Server]x2
- uses: OxygenConfig, OxygenPressure, OxygenStep
- used by: MandatoryEventDevKeys, OxygenPresenter, OxygenPumpControl · tools/tests: 1
- docs: SYSTEM_MAP.md:182 2026-11-28 — Oxygen pressure station hookup (for the programmer) | SYSTEM_MAP.md:242 2026-11-28 — Oxygen pressure station (code)
- worklog: WORKLOG.md:38 2026-11-27 22:51 (UTC+3) — Codex — branch main — Modular submarine model | WORKLOG.md:548 2026-11-28 10:45 (UTC+3) — Mahmut Berk Yaman (Claude Code) — branch v0.9-power-notes — Oxygen pressure station | WORKLOG.md:641 2026-11-28 13:33 (UTC+3) — Turan (Claude Code) — branch v0.10-helm-wires — Oxygen pressure station works (code

### FuseControl — `Assets/Scripts/Power/FuseControl.cs` (59 l, ~458 tok, rank 2.2)
One clickable part of the fuse panel: the door, or one fuse (its trigger box sits on the fuse's fixed body, so the moving lever never moves the target). Added at runtime by PowerFusePresenter.
- types: FuseControl (MonoBehaviour) · ns UnderPressure.Power
- uses: FuseCode, IAimTarget, PowerFusePresenter
- used by: PowerFusePresenter
- docs: SYSTEM_MAP.md:135 2026-11-28 — Power cut, fuse panel and mandatory events
- worklog: WORKLOG.md:395 2026-11-28 07:10 (UTC+3) — Turan (Claude Code) — branch v0.7-radio-morse — Power-cut event, working fuse panel
- last commit: 2026-11-28

### FuseCode — `Assets/Scripts/Power/Logic/FuseCode.cs` (92 l, ~860 tok, rank 64.3)
Fuse letter, from the lamp colour: Green = Z, Blue = S, Orange = A, Purple = F. MAIN_GDD › Elektrik kesintisi.
- types: FuseLetter (enum, byte), FuseCode (struct, IEquatable) · ns UnderPressure.Power.Logic
- used by: FuseCodeTests, FuseControl, FusePuzzle, FusePuzzleTests, PowerFusePresenter, PowerFuseStation
- docs: SYSTEM_MAP.md:135 2026-11-28 — Power cut, fuse panel and mandatory events
- worklog: WORKLOG.md:395 2026-11-28 07:10 (UTC+3) — Turan (Claude Code) — branch v0.7-radio-morse — Power-cut event, working fuse panel
- last commit: 2026-11-28

### FusePuzzle — `Assets/Scripts/Power/Logic/FusePuzzle.cs` (135 l, ~1255 tok, rank 4.0)
Nothing happened: power is on, the index is out of range, or that lever is already latched.
- types: FlipResult (enum, byte), FusePuzzle · ns UnderPressure.Power.Logic
- uses: FuseCode
- used by: FusePuzzleTests, PowerFuseStation
- docs: SYSTEM_MAP.md:135 2026-11-28 — Power cut, fuse panel and mandatory events
- worklog: WORKLOG.md:395 2026-11-28 07:10 (UTC+3) — Turan (Claude Code) — branch v0.7-radio-morse — Power-cut event, working fuse panel
- last commit: 2026-11-28

### OutageSchedule — `Assets/Scripts/Power/Logic/OutageSchedule.cs` (49 l, ~525 tok, rank 28.9)
When the next power outage is due: interval plus a uniform jitter, counted from the moment power returned. MAIN_GDD › Elektrik kesintisi.
- types: OutageSchedule · ns UnderPressure.Power.Logic
- used by: OutageScheduleTests, PowerFuseStation, WireCabinetStation
- docs: SYSTEM_MAP.md:135 2026-11-28 — Power cut, fuse panel and mandatory events | SYSTEM_MAP.md:161 2026-11-28 — Helm wire fault (working cable puzzle)
- worklog: WORKLOG.md:395 2026-11-28 07:10 (UTC+3) — Turan (Claude Code) — branch v0.7-radio-morse — Power-cut event, working fuse panel
- last commit: 2026-11-28

### PowerAudio — `Assets/Scripts/Power/PowerAudio.cs` (307 l, ~3570 tok, rank 3.3)
Procedural sound of the ship's electricity and the fuse panel (MAIN_GDD › Sigorta kutusu).
- types: PowerAudio (MonoBehaviour), Cue (enum) · ns UnderPressure.Power
- uses: PowerFuseConfig, ShipPower
- used by: OxygenPresenter, PowerFusePresenter, RadioSonarPresenter, WireCabinetPresenter · tools/tests: 2
- placed: SampleScene x1 (PowerFuseStation)
- docs: SYSTEM_MAP.md:135 2026-11-28 — Power cut, fuse panel and mandatory events | SYSTEM_MAP.md:161 2026-11-28 — Helm wire fault (working cable puzzle) | CURRENT_STATE.md:88 2026-11-28 — Power-cut event and working fuse panel; mandatory-event gap
- worklog: WORKLOG.md:395 2026-11-28 07:10 (UTC+3) — Turan (Claude Code) — branch v0.7-radio-morse — Power-cut event, working fuse panel | WORKLOG.md:519 2026-11-28 12:11 (UTC+3) — Turan (Claude Code) — branch v0.10-helm-wires — Helm wire puzzle mechanic | WORKLOG.md:540 2026-11-28 10:34 (UTC+3) — Mahmut Berk Yaman (Claude Code) — branch v0.9-power-notes (started on v0.10-oxygen-
- last commit: 2026-11-28

### PowerFuseConfig — `Assets/Scripts/Power/PowerFuseConfig.cs` (75 l, ~958 tok, rank 49.7)
Every tunable value of the power-cut event and the fuse panel (MAIN_GDD › Sigorta kutusu, Zorunlu eventler). Asset: Assets/Settings/Gameplay/PowerFuseConfig.asset.
- types: PowerFuseConfig (ScriptableObject) · ns UnderPressure.Power
- used by: PowerAudio, PowerFusePresenter, PowerFuseStation, ShipPower · tools/tests: 1
- docs: SYSTEM_MAP.md:135 2026-11-28 — Power cut, fuse panel and mandatory events | CURRENT_STATE.md:127 2026-11-28 — Outage darkens the sea light and the scene texts
- worklog: WORKLOG.md:395 2026-11-28 07:10 (UTC+3) — Turan (Claude Code) — branch v0.7-radio-morse — Power-cut event, working fuse panel | WORKLOG.md:477 2026-11-28 09:50 (UTC+3) — Turan (Claude Code) — branch v0.7-radio-morse — Outage dims the sea light and darke
- last commit: 2026-11-28

### PowerFusePresenter — `Assets/Scripts/Power/PowerFusePresenter.cs` (585 l, ~6217 tok, rank 2.9)
Everything the players see and hear of the fuse panel and the power cut (MAIN_GDD › Sigorta kutusu): the door swinging on a spring, levers snapping down and flung back up, the five lamps lighting one after another, the ship lights…
- types: PowerFusePresenter (MonoBehaviour), LampPlan (struct) · ns UnderPressure.Power
- uses: AimTriggerBox, Cue, FuseCode, FuseControl, FuseLetter, PowerAudio, PowerEventKind, PowerFuseConfig, PowerFuseStation, ShipPower, ViewKick
- used by: FuseControl · tools/tests: 1
- placed: SampleScene x1 (PowerFuseStation)
- docs: SYSTEM_MAP.md:135 2026-11-28 — Power cut, fuse panel and mandatory events
- worklog: WORKLOG.md:395 2026-11-28 07:10 (UTC+3) — Turan (Claude Code) — branch v0.7-radio-morse — Power-cut event, working fuse panel
- last commit: 2026-11-28

### PowerFuseStation — `Assets/Scripts/Power/PowerFuseStation.cs` (265 l, ~2769 tok, rank 3.5)
The power-cut event and the fuse panel (MAIN_GDD › Sigorta kutusu): about every four minutes the ship's power cuts; the panel's five lamps light in one colour at random positions;
- types: PowerEventKind (enum, byte), PowerFuseStation (NetworkBehaviour) · ns UnderPressure.Power
- authority: server
- net: Cmd CmdToggleDoor, CmdFlip · Rpc RpcEvent · SyncVar doorOpen, lampMask, latchedMask, letter, powered, puzzleId · [Server]x6
- uses: FlipResult, FuseCode, FuseLetter, FusePuzzle, MandatoryEventDirector, OutageSchedule, PowerFuseConfig
- used by: MandatoryEventDevKeys, PowerFusePresenter, RadioSonarStation, WireCabinetStation · tools/tests: 2
- placed: SampleScene x1 (PowerFuseStation)
- docs: SYSTEM_MAP.md:135 2026-11-28 — Power cut, fuse panel and mandatory events | SYSTEM_MAP.md:182 2026-11-28 — Oxygen pressure station hookup (for the programmer) | SYSTEM_MAP.md:220 2026-11-28 — Periscope hookup (for the programmer) | CURRENT_STATE.md:88 2026-11-28 — Power-cut event and working fuse panel; mandatory-event gap | CURRENT_STATE.md:119 2026-11-28 — Radio and sonar run on the ship's power
- worklog: WORKLOG.md:395 2026-11-28 07:10 (UTC+3) — Turan (Claude Code) — branch v0.7-radio-morse — Power-cut event, working fuse panel | WORKLOG.md:463 2026-11-28 09:42 (UTC+3) — Turan (Claude Code) — branch v0.7-radio-morse — Radio and sonar die with the power  | WORKLOG.md:519 2026-11-28 12:11 (UTC+3) — Turan (Claude Code) — branch v0.10-helm-wires — Helm wire puzzle mechanic
- last commit: 2026-11-28

### ShipPower — `Assets/Scripts/Power/ShipPower.cs` (378 l, ~4183 tok, rank 3.8)
The submarine's interior electric light (MAIN_GDD › Sigorta kutusu): one 0–1 power level drives the cabin lamps, the glowing fixture diffusers and the ambient light.
- types: ShipPower (MonoBehaviour), Seq (enum), Key (struct) · ns UnderPressure.Power
- authority: presentation
- uses: PowerFuseConfig
- used by: PowerAudio, PowerFusePresenter, RadioAudio, RadioSonarPresenter, StationControl, StationInteractor · tools/tests: 1
- placed: SampleScene x1 (PowerFuseStation)
- docs: SYSTEM_MAP.md:135 2026-11-28 — Power cut, fuse panel and mandatory events | SYSTEM_MAP.md:182 2026-11-28 — Oxygen pressure station hookup (for the programmer) | CURRENT_STATE.md:127 2026-11-28 — Outage darkens the sea light and the scene texts
- worklog: WORKLOG.md:395 2026-11-28 07:10 (UTC+3) — Turan (Claude Code) — branch v0.7-radio-morse — Power-cut event, working fuse panel | WORKLOG.md:477 2026-11-28 09:50 (UTC+3) — Turan (Claude Code) — branch v0.7-radio-morse — Outage dims the sea light and darke
- last commit: 2026-11-28

### MorseCode — `Assets/Scripts/Radio/Logic/MorseCode.cs` (155 l, ~1388 tok, rank 65.7)
Morse timing in units. MAIN_GDD › Radyo ve sonar: letters are clearly apart.
- types: MorseTiming (struct), MorseMark (struct), MorseTimeline, MorseCode · ns UnderPressure.Radio.Logic
- used by: MorseCodeTests, RadioAudio, RadioSonarConfig, RadioSonarPresenter, RadioSonarStation, WordRotation
- docs: SYSTEM_MAP.md:58 2026-11-28 — Radio, Morse and sonar code module
- last commit: 2026-11-28

### RadioDirection — `Assets/Scripts/Radio/Logic/RadioDirection.cs` (42 l, ~324 tok, rank 94.9)
The four radio direction buttons (K, D, G, B). MAIN_GDD › Radyo ve sonar.
- types: RadioDirection (enum, byte), RadioDirectionText · ns UnderPressure.Radio.Logic
- used by: RadioModule, RadioModuleTests, RadioSonarPresenter, RadioSonarStation, RadioStationParts, RadioTarget, RadioTargetTests, StationControl, StationInteractor
- last commit: 2026-11-28

### RadioModule — `Assets/Scripts/Radio/Logic/RadioModule.cs` (220 l, ~2068 tok, rank 6.6)
States of the radio and sonar module. MAIN_GDD › Radyo ve sonar.
- types: RadioModuleState (enum, byte), SubmitResult (enum, byte), RadioModuleSettings (struct), RadioModule · ns UnderPressure.Radio.Logic
- uses: RadioDirection, RadioRanges, RadioTarget, WordRotation
- used by: RadioAudio, RadioModuleTests, RadioSonarConfig, RadioSonarPresenter, RadioSonarStation
- docs: SYSTEM_MAP.md:58 2026-11-28 — Radio, Morse and sonar code module | SYSTEM_MAP.md:135 2026-11-28 — Power cut, fuse panel and mandatory events
- worklog: WORKLOG.md:301 2026-11-28 04:32 (UTC+3) — Turan (Claude Code, gameplay-programmer subagent) — branch v0.5-merge — EditMode te | WORKLOG.md:309 2026-11-28 05:38 (UTC+3) — Turan (Claude Code) — branch v0.5-merge — Radio, Morse and sonar code module | WORKLOG.md:395 2026-11-28 07:10 (UTC+3) — Turan (Claude Code) — branch v0.7-radio-morse — Power-cut event, working fuse panel
- last commit: 2026-11-28

### RadioTarget — `Assets/Scripts/Radio/Logic/RadioTarget.cs` (91 l, ~1029 tok, rank 7.4)
Knob limits and how far a new target must be from the old one. Values come from RadioSonarConfig.
- types: RadioRanges (struct), RadioTarget (struct, IEquatable) · ns UnderPressure.Radio.Logic
- uses: RadioDirection, RadioDirectionText
- used by: RadioModule, RadioModuleTests, RadioSonarConfig, RadioSonarPresenter, RadioSonarStation, RadioTargetTests
- docs: SYSTEM_MAP.md:58 2026-11-28 — Radio, Morse and sonar code module
- worklog: WORKLOG.md:309 2026-11-28 05:38 (UTC+3) — Turan (Claude Code) — branch v0.5-merge — Radio, Morse and sonar code module
- last commit: 2026-11-28

### WordRotation — `Assets/Scripts/Radio/Logic/WordRotation.cs` (56 l, ~493 tok, rank 4.7)
The code words the American system sends. MAIN_GDD › Radyo ve sonar: the first word is always the first in the list (SOLARK); after each system change a random word from the rest of the list, never the same twice in a row.
- types: WordRotation · ns UnderPressure.Radio.Logic
- uses: MorseCode
- used by: RadioModule, WordRotationTests
- docs: SYSTEM_MAP.md:58 2026-11-28 — Radio, Morse and sonar code module
- last commit: 2026-11-28

### RadioAudio — `Assets/Scripts/Radio/RadioAudio.cs` (344 l, ~3935 tok, rank 2.6)
Procedural sound of the radio and sonar station (MAIN_GDD › Radyo ve sonar): the Morse tone, radio static and the clicks, beeps and buzzers of the controls. No audio files: everything is synthesised so it needs no assets.
- types: RadioAudio (MonoBehaviour), Cue (enum) · ns UnderPressure.Radio
- uses: Key, MorseTimeline, RadioModuleState, RadioSonarConfig
- used by: OxygenPresenter, PowerFusePresenter, RadioSonarPresenter, WireCabinetPresenter · tools/tests: 1
- placed: SampleScene x1 (RadioSonarStation)
- docs: SYSTEM_MAP.md:58 2026-11-28 — Radio, Morse and sonar code module | SYSTEM_MAP.md:135 2026-11-28 — Power cut, fuse panel and mandatory events
- worklog: WORKLOG.md:309 2026-11-28 05:38 (UTC+3) — Turan (Claude Code) — branch v0.5-merge — Radio, Morse and sonar code module | WORKLOG.md:463 2026-11-28 09:42 (UTC+3) — Turan (Claude Code) — branch v0.7-radio-morse — Radio and sonar die with the power  | WORKLOG.md:540 2026-11-28 10:34 (UTC+3) — Mahmut Berk Yaman (Claude Code) — branch v0.9-power-notes (started on v0.10-oxygen-
- last commit: 2026-11-28

### RadioSonarConfig — `Assets/Scripts/Radio/RadioSonarConfig.cs` (106 l, ~1414 tok, rank 3.4)
Every tunable value of the radio and sonar module (MAIN_GDD › Radyo ve sonar). Nothing gameplay-related is hard-coded in the station, the presenter or the audio.
- types: RadioSonarConfig (ScriptableObject) · ns UnderPressure.Radio
- uses: MorseTiming, RadioModuleSettings, RadioRanges
- used by: RadioAudio, RadioSonarPresenter, RadioSonarStation, StationInteractor · tools/tests: 1
- docs: SYSTEM_MAP.md:58 2026-11-28 — Radio, Morse and sonar code module
- worklog: WORKLOG.md:309 2026-11-28 05:38 (UTC+3) — Turan (Claude Code) — branch v0.5-merge — Radio, Morse and sonar code module
- last commit: 2026-11-28

### RadioSonarPresenter — `Assets/Scripts/Radio/RadioSonarPresenter.cs` (917 l, ~10354 tok, rank 2.3)
Everything the players see and hear of the radio and sonar module (MAIN_GDD › Radyo ve sonar): the three phosphor screens, the scrolling Morse strip, the knobs turning, the buttons and keys moving, the lock lamp, the sonar contact…
- types: RadioSonarPresenter (MonoBehaviour), Screen · ns UnderPressure.Radio
- uses: Cue, Key, MorseMark, MorseTimeline, RadioAudio, RadioDirection, RadioDirectionText, RadioModuleState, RadioSonarConfig, RadioSonarStation, RadioStationParts, RadioTarget +2
- used by: InviteOverlay, OxygenPresenter, StationInteractor · tools/tests: 1
- placed: SampleScene x1 (RadioSonarStation)
- docs: SYSTEM_MAP.md:41 2026-11-28 — Radio and sonar station parts (for gameplay scripts) | SYSTEM_MAP.md:58 2026-11-28 — Radio, Morse and sonar code module
- worklog: WORKLOG.md:309 2026-11-28 05:38 (UTC+3) — Turan (Claude Code) — branch v0.5-merge — Radio, Morse and sonar code module | WORKLOG.md:463 2026-11-28 09:42 (UTC+3) — Turan (Claude Code) — branch v0.7-radio-morse — Radio and sonar die with the power 
- last commit: 2026-11-28

### RadioSonarStation — `Assets/Scripts/Radio/RadioSonarStation.cs` (477 l, ~4888 tok, rank 4.0)
The radio and sonar module (MAIN_GDD › Radyo ve sonar): the sonar screen asks for a frequency and direction, the player tunes the two knobs, presses the direction, decodes the Morse word on the radio and types it on the sonar keyb…
- types: RadioSonarStation (NetworkBehaviour) · ns UnderPressure.Radio
- authority: server
- net: Cmd CmdSetKnob, CmdPressDirection, CmdTypeLetter, CmdBackspace, CmdSubmit · Rpc RpcPartPressed, RpcCodeJudged · SyncVar left, pressed, right, signalStart, state, systemIndex, targetDir, targetFrac, targetWhole, typed, unlockedAt, word · [Server]x4
- uses: MandatoryEventDirector, MorseCode, MorseTimeline, PowerFuseStation, RadioDirection, RadioModule, RadioModuleState, RadioSonarConfig, RadioTarget, SubmitResult
- used by: MandatoryEventDevKeys, RadioSonarPresenter, StationControl, StationInteractor · tools/tests: 2
- placed: SampleScene x1 (RadioSonarStation)
- docs: SYSTEM_MAP.md:58 2026-11-28 — Radio, Morse and sonar code module | SYSTEM_MAP.md:135 2026-11-28 — Power cut, fuse panel and mandatory events | CURRENT_STATE.md:68 2026-11-28 — Radio, Morse and sonar code module | CURRENT_STATE.md:119 2026-11-28 — Radio and sonar run on the ship's power
- worklog: WORKLOG.md:385 2026-11-28 06:30 (UTC+3) — Turan (Claude Code) — branch v0.7-radio-morse — Merge v0.5-merge (fuse panel and he | WORKLOG.md:395 2026-11-28 07:10 (UTC+3) — Turan (Claude Code) — branch v0.7-radio-morse — Power-cut event, working fuse panel | WORKLOG.md:463 2026-11-28 09:42 (UTC+3) — Turan (Claude Code) — branch v0.7-radio-morse — Radio and sonar die with the power 
- last commit: 2026-11-28

### RadioStationParts — `Assets/Scripts/Radio/RadioStationParts.cs` (89 l, ~1047 tok, rank 2.4)
Finds the radio and sonar parts of the submarine model by name (SYSTEM_MAP › Radio and sonar station parts). Everything sits under Station_Soviet_Listening in the submarine FBX.
- types: RadioStationParts · ns UnderPressure.Radio
- uses: RadioDirection
- used by: RadioSonarPresenter · tools/tests: 1
- docs: SYSTEM_MAP.md:58 2026-11-28 — Radio, Morse and sonar code module
- worklog: WORKLOG.md:309 2026-11-28 05:38 (UTC+3) — Turan (Claude Code) — branch v0.5-merge — Radio, Morse and sonar code module
- last commit: 2026-11-28

### StationControl — `Assets/Scripts/Radio/StationControl.cs` (125 l, ~1180 tok, rank 3.0)
One clickable part of the radio and sonar station (a knob, a direction button or a key). Added at runtime by RadioSonarPresenter; builds its own trigger box from the part's meshes so the FBX and the prefab get no colliders.
- types: StationControlKind (enum, byte), StationControl (MonoBehaviour) · ns UnderPressure.Radio
- uses: AimTriggerBox, Key, RadioDirection, RadioSonarStation
- used by: RadioSonarPresenter, StationInteractor
- docs: SYSTEM_MAP.md:58 2026-11-28 — Radio, Morse and sonar code module | SYSTEM_MAP.md:135 2026-11-28 — Power cut, fuse panel and mandatory events
- worklog: WORKLOG.md:309 2026-11-28 05:38 (UTC+3) — Turan (Claude Code) — branch v0.5-merge — Radio, Morse and sonar code module | WORKLOG.md:395 2026-11-28 07:10 (UTC+3) — Turan (Claude Code) — branch v0.7-radio-morse — Power-cut event, working fuse panel
- last commit: 2026-11-28

### StationInteractor — `Assets/Scripts/Radio/StationInteractor.cs` (428 l, ~4358 tok, rank 2.5)
Local player's hands on the radio and sonar station (MAIN_GDD › Radyo ve sonar): a centre crosshair aims at a StationControl; the wheel or a left-drag turns a knob and a click presses a button or a key of the sonar keyboard.
- types: StationInteractor (MonoBehaviour) · ns UnderPressure.Radio
- uses: IAimDragTarget, IAimTarget, InviteOverlay, Key, PlayerMotor, RadioDirectionText, RadioSonarConfig, RadioSonarStation, Screen, StationControl, StationControlKind, SteamBootstrap
- used by: OxygenPresenter, WireCabinetPresenter · tools/tests: 1
- placed: prefabs Player
- docs: SYSTEM_MAP.md:58 2026-11-28 — Radio, Morse and sonar code module | SYSTEM_MAP.md:182 2026-11-28 — Oxygen pressure station hookup (for the programmer) | SYSTEM_MAP.md:242 2026-11-28 — Oxygen pressure station (code)
- worklog: WORKLOG.md:463 2026-11-28 09:42 (UTC+3) — Turan (Claude Code) — branch v0.7-radio-morse — Radio and sonar die with the power  | WORKLOG.md:519 2026-11-28 12:11 (UTC+3) — Turan (Claude Code) — branch v0.10-helm-wires — Helm wire puzzle mechanic | WORKLOG.md:641 2026-11-28 13:33 (UTC+3) — Turan (Claude Code) — branch v0.10-helm-wires — Oxygen pressure station works (code
- last commit: 2026-11-28

### RopeSim — `Assets/Scripts/Wire/Logic/RopeSim.cs` (505 l, ~6220 tok, rank 24.1)
One cable: a chain of joints kept Spacing apart.
- types: Rope, RopeBox (struct), RopeSim · ns UnderPressure.Wire.Logic
- used by: RopeSimTests, WireCabinetPresenter
- docs: SYSTEM_MAP.md:161 2026-11-28 — Helm wire fault (working cable puzzle)
- worklog: WORKLOG.md:519 2026-11-28 12:11 (UTC+3) — Turan (Claude Code) — branch v0.10-helm-wires — Helm wire puzzle mechanic
- last commit: 2026-11-28

### WirePuzzle — `Assets/Scripts/Wire/Logic/WirePuzzle.cs` (201 l, ~2050 tok, rank 3.2)
Nothing happened: no fault, waiting for a reset, cable already plugged, socket taken, or bad value.
- types: InsertResult (enum, byte), WirePuzzle · ns UnderPressure.Wire.Logic
- uses: WireCable, WireLed, WireSocket, WireSolution
- used by: WireCabinetStation, WirePuzzleTests
- docs: SYSTEM_MAP.md:161 2026-11-28 — Helm wire fault (working cable puzzle)
- worklog: WORKLOG.md:519 2026-11-28 12:11 (UTC+3) — Turan (Claude Code) — branch v0.10-helm-wires — Helm wire puzzle mechanic
- last commit: 2026-11-28

### WireSolution — `Assets/Scripts/Wire/Logic/WireSolution.cs` (126 l, ~1158 tok, rank 63.4)
The four cables hanging in the helm wire cabinet.
- types: WireCable (enum, byte), WireSocket (enum, byte), WireLed (enum, byte), WireSolution · ns UnderPressure.Wire.Logic
- used by: WireCabinetPresenter, WireCabinetStation, WirePlugControl, WirePuzzle, WirePuzzleTests, WireSolutionTests
- docs: SYSTEM_MAP.md:161 2026-11-28 — Helm wire fault (working cable puzzle)
- worklog: WORKLOG.md:519 2026-11-28 12:11 (UTC+3) — Turan (Claude Code) — branch v0.10-helm-wires — Helm wire puzzle mechanic
- last commit: 2026-11-28

### WireCabinetConfig — `Assets/Scripts/Wire/WireCabinetConfig.cs` (70 l, ~948 tok, rank 19.6)
Every tunable value of the helm wire fault and the wire cabinet (MAIN_GDD › Dümen elektriği). Asset: Assets/Settings/Gameplay/WireCabinetConfig.asset.
- types: WireCabinetConfig (ScriptableObject) · ns UnderPressure.Wire
- used by: WireCabinetPresenter, WireCabinetStation · tools/tests: 1
- docs: SYSTEM_MAP.md:161 2026-11-28 — Helm wire fault (working cable puzzle)
- worklog: WORKLOG.md:519 2026-11-28 12:11 (UTC+3) — Turan (Claude Code) — branch v0.10-helm-wires — Helm wire puzzle mechanic | WORKLOG.md:633 2026-11-28 13:12 (UTC+3) — Turan (Claude Code) — branch v0.10-helm-wires — Brighter helm status lamp
- last commit: 2026-11-28

### WireCabinetPresenter — `Assets/Scripts/Wire/WireCabinetPresenter.cs` (759 l, ~7927 tok, rank 2.7)
Everything the players see and hear of the helm wire cabinet (MAIN_GDD › Dümen elektriği): the status lamp behind the wheel (green = steering powered, red = fault, dark without ship power), the lit state LED, the badge of a wrong…
- types: WireCabinetPresenter (MonoBehaviour), Cable · ns UnderPressure.Wire
- uses: AimTriggerBox, Cue, PowerAudio, Rope, RopeBox, RopeSim, StationInteractor, ViewKick, WireCabinetConfig, WireCabinetStation, WireEventKind, WireLed +3
- used by: WirePlugControl · tools/tests: 1
- placed: SampleScene x1 (WireCabinetStation)
- docs: SYSTEM_MAP.md:96 2026-11-28 — Helm wire puzzle hookup (for the programmer) | SYSTEM_MAP.md:161 2026-11-28 — Helm wire fault (working cable puzzle)
- worklog: WORKLOG.md:519 2026-11-28 12:11 (UTC+3) — Turan (Claude Code) — branch v0.10-helm-wires — Helm wire puzzle mechanic | WORKLOG.md:633 2026-11-28 13:12 (UTC+3) — Turan (Claude Code) — branch v0.10-helm-wires — Brighter helm status lamp
- last commit: 2026-11-28

### WireCabinetStation — `Assets/Scripts/Wire/WireCabinetStation.cs` (417 l, ~4645 tok, rank 3.4)
The helm wire fault (MAIN_GDD › Dümen elektriği): about two minutes into the game, and about six minutes after every repair, the steering power fails: the status lamp behind the wheel turns red and one of the cabinet's four LEDs l…
- types: WireEventKind (enum, byte), WireCabinetStation (NetworkBehaviour) · ns UnderPressure.Wire
- authority: server
- net: Cmd CmdGrab, CmdHold, CmdRelease · Rpc RpcEvent · SyncVar faultActive, led, pendingReset, plugMask, puzzleId, wrongSocket · Sync* heldPositions, holders · [Server]x5
- uses: InsertResult, MandatoryEventDirector, OutageSchedule, PowerFuseStation, WireCabinetConfig, WireCable, WireLed, WirePuzzle, WireSocket, WireSolution
- used by: MandatoryEventDevKeys, WireCabinetPresenter, WirePlugControl · tools/tests: 1
- placed: SampleScene x1 (WireCabinetStation)
- docs: SYSTEM_MAP.md:161 2026-11-28 — Helm wire fault (working cable puzzle) | CURRENT_STATE.md:141 2026-11-28 — Helm wire fault works
- worklog: WORKLOG.md:519 2026-11-28 12:11 (UTC+3) — Turan (Claude Code) — branch v0.10-helm-wires — Helm wire puzzle mechanic
- last commit: 2026-11-28

### WirePlugControl — `Assets/Scripts/Wire/WirePlugControl.cs` (65 l, ~567 tok, rank 2.1)
One plug of the helm wire cabinet: aimed at with the crosshair, held with the left button and dragged to a badge socket (MAIN_GDD › Dümen elektriği). Its trigger box sits on the plug pivot, so it moves with the plug.
- types: WirePlugControl (MonoBehaviour) · ns UnderPressure.Wire
- uses: IAimDragTarget, WireCabinetPresenter, WireCabinetStation, WireCable, WireSolution
- used by: WireCabinetPresenter
- docs: SYSTEM_MAP.md:161 2026-11-28 — Helm wire fault (working cable puzzle)
- worklog: WORKLOG.md:519 2026-11-28 12:11 (UTC+3) — Turan (Claude Code) — branch v0.10-helm-wires — Helm wire puzzle mechanic
- last commit: 2026-11-28

### MorseCodeTests — `Assets/Tests/EditMode/MorseCodeTests.cs` (180 l, ~1584 tok, rank 1.9)
MorseCode / MorseTimeline. MAIN_GDD › Radyo ve sonar.
- types: MorseCodeTests · ns UnderPressure.Radio.Tests
- uses: MorseCode, MorseMark, MorseTimeline, MorseTiming
- worklog: WORKLOG.md:301 2026-11-28 04:32 (UTC+3) — Turan (Claude Code, gameplay-programmer subagent) — branch v0.5-merge — EditMode te
- last commit: 2026-11-28

### OxygenPressureTests — `Assets/Tests/EditMode/Oxygen/OxygenPressureTests.cs` (565 l, ~5032 tok, rank 1.9)
Oxygen pressure station rules. MAIN_GDD › Oksijen basınç istasyonu.
- types: OxygenPressureTests · ns UnderPressure.Oxygen.Tests
- uses: OxygenPressure, OxygenRules, OxygenStep

### FuseCodeTests — `Assets/Tests/EditMode/Power/FuseCodeTests.cs` (97 l, ~785 tok, rank 1.9)
Fuse labels Z1..F5. MAIN_GDD › Elektrik kesintisi.
- types: FuseCodeTests · ns UnderPressure.Power.Tests
- uses: FuseCode, FuseLetter
- last commit: 2026-11-28

### FusePuzzleTests — `Assets/Tests/EditMode/Power/FusePuzzleTests.cs` (233 l, ~1981 tok, rank 1.9)
Fuse-box power outage rules. MAIN_GDD › Elektrik kesintisi.
- types: FusePuzzleTests · ns UnderPressure.Power.Tests
- uses: FlipResult, FuseCode, FusePuzzle
- last commit: 2026-11-28

### MandatoryEventGateTests — `Assets/Tests/EditMode/Power/MandatoryEventGateTests.cs` (93 l, ~751 tok, rank 1.9)
Mandatory event spacing rule. MAIN_GDD › Zorunlu eventler.
- types: MandatoryEventGateTests · ns UnderPressure.Power.Tests
- uses: MandatoryEventGate
- last commit: 2026-11-28

### OutageScheduleTests — `Assets/Tests/EditMode/Power/OutageScheduleTests.cs` (87 l, ~706 tok, rank 1.9)
When the next power outage is due. MAIN_GDD › Elektrik kesintisi.
- types: OutageScheduleTests · ns UnderPressure.Power.Tests
- uses: OutageSchedule
- last commit: 2026-11-28

### RadioModuleTests — `Assets/Tests/EditMode/RadioModuleTests.cs` (432 l, ~3617 tok, rank 1.9)
RadioModule state machine. MAIN_GDD › Radyo ve sonar.
- types: RadioModuleTests · ns UnderPressure.Radio.Tests
- uses: RadioDirection, RadioModule, RadioModuleSettings, RadioModuleState, RadioRanges, RadioTarget, SubmitResult
- worklog: WORKLOG.md:301 2026-11-28 04:32 (UTC+3) — Turan (Claude Code, gameplay-programmer subagent) — branch v0.5-merge — EditMode te | WORKLOG.md:395 2026-11-28 07:10 (UTC+3) — Turan (Claude Code) — branch v0.7-radio-morse — Power-cut event, working fuse panel
- last commit: 2026-11-28

### RadioTargetTests — `Assets/Tests/EditMode/RadioTargetTests.cs` (106 l, ~1033 tok, rank 1.9)
RadioTarget / RadioRanges. MAIN_GDD › Radyo ve sonar.
- types: RadioTargetTests · ns UnderPressure.Radio.Tests
- uses: RadioDirection, RadioRanges, RadioTarget
- worklog: WORKLOG.md:301 2026-11-28 04:32 (UTC+3) — Turan (Claude Code, gameplay-programmer subagent) — branch v0.5-merge — EditMode te
- last commit: 2026-11-28

### RopeSimTests — `Assets/Tests/EditMode/Wire/RopeSimTests.cs` (411 l, ~4703 tok, rank 1.9)
A rope laid along straight runs (direction, segment count), last run cut or padded to 28 segments. The cabinet is 0.73 m wide and the cable 0.96 m long, so cabinet ropes need a bend.
- types: RopeSimTests · ns UnderPressure.Wire.Tests
- uses: Rope, RopeBox, RopeSim
- worklog: WORKLOG.md:519 2026-11-28 12:11 (UTC+3) — Turan (Claude Code) — branch v0.10-helm-wires — Helm wire puzzle mechanic
- last commit: 2026-11-28

### WirePuzzleTests — `Assets/Tests/EditMode/Wire/WirePuzzleTests.cs` (450 l, ~4259 tok, rank 1.9)
Helm wire cabinet fault rules. MAIN_GDD › Dümen kablo dolabı.
- types: WirePuzzleTests · ns UnderPressure.Wire.Tests
- uses: InsertResult, WireCable, WireLed, WirePuzzle, WireSocket, WireSolution
- worklog: WORKLOG.md:519 2026-11-28 12:11 (UTC+3) — Turan (Claude Code) — branch v0.10-helm-wires — Helm wire puzzle mechanic
- last commit: 2026-11-28

### WireSolutionTests — `Assets/Tests/EditMode/Wire/WireSolutionTests.cs` (109 l, ~1199 tok, rank 1.9)
Helm wire cabinet solution card. MAIN_GDD › Dümen kablo dolabı.
- types: WireSolutionTests · ns UnderPressure.Wire.Tests
- uses: WireCable, WireLed, WireSocket, WireSolution
- worklog: WORKLOG.md:519 2026-11-28 12:11 (UTC+3) — Turan (Claude Code) — branch v0.10-helm-wires — Helm wire puzzle mechanic
- last commit: 2026-11-28

### WordRotationTests — `Assets/Tests/EditMode/WordRotationTests.cs` (79 l, ~686 tok, rank 1.9)
WordRotation. MAIN_GDD › Radyo ve sonar: first word SOLARK, then never the same twice in a row.
- types: WordRotationTests · ns UnderPressure.Radio.Tests
- uses: WordRotation
- worklog: WORKLOG.md:301 2026-11-28 04:32 (UTC+3) — Turan (Claude Code, gameplay-programmer subagent) — branch v0.5-merge — EditMode te
- last commit: 2026-11-28

### Readme — `Assets/TutorialInfo/Readme.cs` (21 l, ~108 tok, rank 23.7)
(no summary comment; read the file header)
- types: Readme (ScriptableObject), Section
- used by: - · tools/tests: 1
- last commit: 2026-11-27
