# Main menu — plan (branch v0.25-main-menu, 2026-11-29)

User request: a hyper-realistic, Soviet-themed, DOTween-animated main menu with top game feel, detailed Settings
and Credits. OYNA loads the cabin scene and the intro starts. The aft hatch exit wheel returns to the menu. Every
game ending returns to the menu.

## 1. What exists today (inspected)

- One scene, `SampleScene` (the cabin plus the underwater world). `UPNetworkManager` (DDOL) auto-hosts on Start, after
  the intro (`IntroDirector.DeferHost`). The friend joins by Steam invite (F2 overlay); `SteamBootstrap`/`SteamLobby`
  install themselves before the first scene (DDOL "Steam (runtime)").
- The intro plays once per launch (`IntroDirector.HasPlayed`).
- The exit wheel (`ExitHandwheel`) calls `Application.Quit()`.
- Endings: oxygen burst (`OxygenStation.ServerRestart`) and sinking (`TorpedoStation.ServerRestart`) reload the cabin
  for everybody (`ServerChangeScene`). Victory is not built yet (GDD ⬜).
- Settings today: the three cabin volume wheels (`AudioLevels`, mixer groups SFX/Music/Voice, PlayerPrefs).
- UI convention: uGUI + TextMeshPro built in code on a 1920×1080 reference (IntroScreens, CrosshairHUD), DOTween.

## 2. Look (why 2D key art, not the 3D world)

The in-game exterior (submarine + canyon) is stylised low-poly. A render of it is far from the reference. The menu
therefore uses the user's reference painting as key art (`Assets/Art/MainMenu/T_MenuKeyArt.png`: top text bar cropped,
upscaled to 2560×1440). It is brought to life with layered real-time effects so it never reads as a still picture:

| Layer | Behaviour |
|---|---|
| Key art | slow Ken Burns drift (≈1.06–1.10 zoom, 40 s loops) plus mouse/stick parallax of a few px |
| Warm lights | additive glows on the sail windows and the lamp, with incandescent flicker; one window occasionally dims |
| God rays | 2–3 soft light shafts from the top, slowly swaying and breathing |
| Marine snow | 3 depths of particles (far/mid/near: size, speed, blur and parallax differ); near ones drift past the camera |
| Bubbles | small streams rising from the hull vents and the keel |
| Fog band | mist crawling along the bottom (two scrolling noise layers) |
| Lens | vignette, film grain (animated), slight chromatic fringe at the edges, letterbox-free |
| Sonar | a faint sonar ring every ≈7 s with a distant ping (sound + a barely visible screen ripple) |

The menu panel sits on the left third (empty dark water in the art). Soviet language: a red star, stencil type
(Black Ops One), Cyrillic secondary labels (PT Mono), dossier stamps and classification lines, phosphor-green CRT
accents for values. Tasteful, not kitsch.

## 3. Screens and flow

- **Boot (≈3 s, any key skips):** black → hull creak, the picture fades up from the deep, the title stamps in (star
  punch, shake), the menu items slide in one by one.
- **Main:** PROJECT SILENT / «ПРОЕКТ ТИШИНА»; OYNA, AYARLAR, EMEĞİ GEÇENLER, ÇIKIŞ, each with a Cyrillic sub-label;
  version and Steam status bottom-left. Hover/focus: red bar grows, text slides right, star bullet appears, tick
  sound; press: punch, clack, slight screen kick.
- **OYNA transition (≈1.2 s):** the menu folds away, the camera pushes into the sub's lit window, bubbles burst, iris
  to black with a hatch slam and pressure groan → `SampleScene` loads → the intro starts (it plays every time the game
  is started from the menu; restarts no longer exist).
- **Settings:** tabs SES / GÖRÜNTÜ / OYNANIŞ (keyboard, mouse, gamepad: LB/RB or Q/E switch tabs). Rows: label,
  Cyrillic hint, control (slider with a phosphor value readout, a ◄ ► stepper, toggle). Changes apply live; display
  changes (resolution or window mode) open a 10 s keep/revert countdown. "Varsayılanlar" resets the active tab.
  - SES: master, effects, music, voice (the same levels as the cabin wheels, `AudioLevels`).
  - GÖRÜNTÜ: window mode, resolution, vsync, frame cap, quality level, brightness.
  - OYNANIŞ: mouse sensitivity, invert Y, field of view, camera shake, subtitle size, danger markers on/off.
- **Credits:** a classified dossier: team (Sefa Selim Tura, Turan, Mahmut Berk Yaman: "Geliştirme ekibi", roles not
  invented), third-party credits (Mirror, Steamworks.NET + FizzySteamworks, DOTween, QuickOutline, TextMeshPro, OFL
  fonts). Slow auto-scroll with stamps; Esc/back returns.
- **Quit:** a small confirm ("Gerçekten mi, yoldaş?"), then quit.
- **Return toast:** when the game sends the player back, a short line appears on the menu (left the boat / the boat
  sank / oxygen tanks burst / the connection was lost).

## 4. Architecture

New folder `Assets/Scripts/Menu/` (namespace `UnderPressure.Menu`), built in code like IntroScreens:

| Script | Job |
|---|---|
| `GameFlow` (static) | `StartGame()`, `ReturnToMenu(reason)`, `ServerEndGame(reason)` (a Mirror message to every client, then the host stops), pending Steam join from the menu, the return reason for the toast |
| `GameSettings` (static) | gameplay/display values in PlayerPrefs plus apply helpers (resolution, window mode, vsync, frame cap, quality, brightness volume, master volume) |
| `MainMenuController` | builds the canvas, the screen state machine, input (Input System UI module, gamepad) |
| `MenuBackdrop` | the key art and all of its live layers (section 2) |
| `MenuWidgets` | button, slider, stepper, toggle, tab bar, confirm dialog: shared hover/focus/press juice |
| `MenuSettingsScreen`, `MenuCreditsScreen` | the two sub-screens |
| `MenuAudio` | procedural UI sounds (tick, clack, back, slider tick, stamp) plus the ambient bed (drone, hull creaks, sonar pings) |
| `Editor/MainMenuSetup` | creates `Assets/Scenes/MainMenu.unity` (camera, URP post volume, EventSystem, controller) and puts it first in Build Settings |

Hooks in existing code (small, no redesign):

- `IntroDirector`: `GameFlow.StartGame` clears `HasPlayed`, so the intro plays after OYNA.
- `ExitHandwheel`: `Application.Quit()` → `GameFlow.ReturnToMenu(Left)`.
- `OxygenStation` / `TorpedoStation` `ServerRestart` → `GameFlow.ServerEndGame(OxygenBurst / Sunk)`.
- `UPNetworkManager`: a lost host (not a join in progress, not our own leave) → menu with "connection lost" instead
  of re-hosting alone; a pending join from the menu → join instead of hosting.
- `SteamLobby`: an invite accepted while in the menu → `GameFlow` loads the cabin and joins.
- `PlayerMotor` (sensitivity, invert Y), `PlayerAvatar` (FOV), `HullImpactFeel` (shake), `TutorialPresenter` and
  `IntroScreens` (subtitle size), `DangerMarkersHUD` (on/off) read `GameSettings`.

Return path: stop the client, stop the server, `NetworkManager.ResetStatics()`, destroy the DDOL manager, leave the
Steam lobby, unlock the cursor, load `MainMenu`. The next OYNA loads a fresh cabin with a fresh manager (its Start →
intro → host), exactly like the first launch. The host leaving sends the friend to the menu; the friend leaving lets
the host play on alone (and invite again).

## 5. Steps

1. Branch `v0.25-main-menu` (done), plan (this file), UX/motion spec from the ux-designer agent.
2. `GameFlow` + `GameSettings` + the hooks; compile.
3. Menu scene setup, backdrop layers, main screen with the boot sequence and transitions.
4. Settings and credits screens; confirm dialogs; gamepad and keyboard navigation.
5. Sounds and the ambient bed.
6. Tests: EditMode tests for the settings maths (clamps, defaults, resolution list, PlayerPrefs round-trip); Play Mode:
   menu → OYNA → intro → host; exit wheel → menu; forced oxygen burst / sinking → menu; renders of every screen.
7. MAIN_GDD (new "Ana menü" section; exit wheel and endings rules updated), WORKLOG, CURRENT_STATE, SYSTEM_MAP,
   PROJECT_CONTEXT, index; commit and push.

## 6. Open points (implementation choices, to confirm with the user)

- The intro plays every time OYNA is pressed (skippable with Tab); the tutorial stays once per launch.
- An ending no longer restarts the boat; both players go to the menu (user: endings connect to the menu).
- Two players: the host leaving ends the session for both; the friend leaving does not.
