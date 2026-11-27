# Editor setup tools and builders (`editor-setup`)

Index of commit `c5b7879437` (2026-11-28).

Solark/* menu items that build or rewire prefabs, scenes and assets (the *Setup classes), island builders (SkullCoveBuilder, WorldHarborSetup, WorldDemoSetup), animation import and tuning windows. They write scenes and prefabs: any change they make is a Scene/Prefab change to log in WORKLOG.md.

Docs: SYSTEM_MAP.md#existing-extension-points (anchor not found)

4 scripts, 0 networked, 783 lines.

### UnderwaterWindowBuilder — `Assets/Environment/Underwater/Editor/UnderwaterWindowBuilder.cs` (216 l, ~2753 tok, rank 76.9)
(no summary comment; read the file header)
- types: UnderwaterWindowBuilder · ns UnderPressure.EditorTools
- menu: Tools/Under Pressure/Build Underwater Window
- docs: SYSTEM_MAP.md:11 2026-11-27 — Underwater environment | CURRENT_STATE.md:26 2026-11-28 — Underwater view through the forward glass
- worklog: WORKLOG.md:74 2026-11-28 00:46 (UTC+3) — SefaSelim (Claude Code) — branch cabin-lighting — Forward glass without reflection,
- last commit: 2026-11-28

### SteamBuildPostprocess — `Assets/Scripts/Editor/SteamBuildPostprocess.cs` (28 l, ~255 tok, rank 11.5)
Writes steam_appid.txt (the app id from SteamSettings, 480 = Spacewar) next to a built Windows exe, so the build starts Steam outside the Steam library.
- types: SteamBuildPostprocess (IPostprocessBuildWithReport) · ns UnderPressure.EditorTools
- docs: SYSTEM_MAP.md:16 2026-11-28 — Multiplayer and player | CURRENT_STATE.md:33 2026-11-28 — Two-player Mirror + Steam base, first-person walking

### UnderPressureSetup — `Assets/Scripts/Editor/UnderPressureSetup.cs` (410 l, ~4860 tok, rank 11.5)
Repeatable setup for the two-player FPS base: character import, arms-only mesh, Animator controller, Player prefab, network objects in the cabin scene and Steam settings.
- types: UnderPressureSetup · ns UnderPressure.EditorTools
- menu: Under Pressure/Setup/Run All, Under Pressure/Setup/1 Import Character, Under Pressure/Setup/2 Bake Arms Mesh, Under Pressure/Setup/3 Build Animator Controller, Under Pressure/Setup/4 Build Player Prefab, Under Pressure/Setup/5 Wire Scene
- docs: SYSTEM_MAP.md:16 2026-11-28 — Multiplayer and player | CURRENT_STATE.md:33 2026-11-28 — Two-player Mirror + Steam base, first-person walking

### ReadmeEditor — `Assets/TutorialInfo/Editor/ReadmeEditor.cs` (129 l, ~1058 tok, rank 11.5)
(no summary comment; read the file header)
- types: ReadmeEditor (Editor)
- last commit: 2026-11-27
