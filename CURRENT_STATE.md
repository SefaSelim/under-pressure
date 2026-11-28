# Current State

What is actually implemented today. Update it when an implementation is finished.

- 2026-11-27: empty Unity 6000.6.0f1 URP project (template scene in `Assets/Scenes`). No game code yet.

## 2026-11-27 — Modular submarine

- `Assets/Models/Gemi/UnderPressure_Submarine.prefab` is a ready-to-place assembly facing Unity +Z. Its linked FBX contains 771 mesh renderers and 59,980 triangles. The external 20 URP Lit materials use 19 texture maps. The Blender source and preview images are in `Source~/`.
- The cockpit, forward glass, American sonar, listening CRT, repair controls, two oxygen release handles, rulebook, hull and propulsion parts are modeled. The prefab starts with the stolen receiver's trace off. The reference run-state can be previewed by enabling `Sonar_US_Waveform_Display_Layers`.
- The prefab has 14 cabin box colliders and three warm fixture lights. The matching Unity 6000.6.0f1 editor imported and instantiated the prefab in an isolated copy of the project configuration. Eighteen floor rays, nine aisle rays, scale, pivots and all external material references passed. No gameplay scripts or scene placement were added.

## 2026-11-27 — Cabin lighting matched to the Blender render

- `UnderPressure_Submarine.prefab › Cabin_Lights` now holds five spot lights: `Practical_Down_A/B/C` (warm, 160°, soft shadows), `Aft_Deck_Fill` (warm fill behind the sonar desk) and `Bow_Water_Skylight` (cool teal, just inside the forward glass, soft shadows). The forward glass casts no shadows. `Cabin_Look_Volume` is a global Volume (priority 10) with `Settings/Cabin_Look_Profile.asset` (Neutral tonemap, +0.25 exposure, −8 contrast, +8 temperature, bloom, vignette). `UP_lamp` emits warm light like the Blender lamp material.
- `SampleScene` uses the prefab (it held the bare FBX before, so it had no cabin lights). Trilight warm ambient stands in for Cycles bounce light; no skybox, the camera clears to dark teal water, the directional sun is off, and Main Camera sits at the Blender `View_Cabin` pose (FOV 62.6°). Captured from that pose, region averages are within about 10/255 of `Kabin.png`; the comparison picture is `Source~/Previews/Unity_Kabin_Isik.png`.
- URP keeps 4 additional lights per object: 8 drew garbage (exterior hull colours) on the starboard cabin wall in this Unity version.

## 2026-11-27 — Underwater environment

- `Assets/Environment/Underwater/Sky_Env_Underwater.shader` (`UnderPressure/Sky_Env_Underwater`) with `M_Env_UnderwaterSky.mat` is the scene skybox: purple overhead with a faint surface glow, animated dark ripple patches, thin crest streaks and slow light shafts, near-black maroon at and below the horizon. No textures, no keywords; ripples are computed only above the horizon; integer hash so the noise stays clean in long sessions.
- `SampleScene`: linear fog 8–50 m in the deep colour, Main Camera clears to the skybox with far clip 70 m and camera Dithering on (against banding in the dark gradient). Ambient stays the warm cabin Trilight, so the cabin look is unchanged; through the forward glass the water is now dark.
- `Cabin_Look_Profile` contrast is 0 (was −8): the negative contrast lifted the near-black water to grey-green.
- Known: the submarine exterior is still lit by the warm cabin ambient, so seen from outside up close it is brighter than the water around it. Players are inside, so this was left as is.

## 2026-11-28 — Underwater view through the forward glass

- `Forward_Observation_Glass` uses `M_Env_UnderwaterWindow` (`Glass_Env_UnderwaterWindow.shader`): no reflection or highlight. It re-draws the opaque scene behind the glass with a world-anchored wobble that ramps in from 0.5 m to 8 m behind the glass, adds a slow purple light change, and keeps anything in front of the glass (helm, hands) unwobbled. It needs URP Opaque and Depth Textures (PC_RPAsset: both on, opaque downsampling now None). The queue is Transparent-499 so particles behind it draw over it.
- `UnderPressure_Submarine.prefab › Outside_Water` holds `Marine_Snow_Fine` (75/s, 10–16 s, 3–7 cm) and `Marine_Snow_Motes` (10/s, 14–22 s, 14–32 cm): world-space, slowly sinking, noise-drifting specks in an 18 × 10 × 22 m box ahead of the bow, additive `M_Env_MarineSnow` with the generated soft dot `T_Env_SoftDot.png`. Rebuild everything with *Tools › Under Pressure › Build Underwater Window* (`Assets/Environment/Underwater/Editor/UnderwaterWindowBuilder.cs`).
- Sky material: light shafts 0.15 → 0.6, glow colour slightly stronger, so level views show slow movement.
- Not checked: Play Mode, the moving wobble (stills only), Scene view (it has no opaque texture, so the glass may look black there).

## 2026-11-28 — Living underwater surroundings (environment only)

- Water is dark blue-green again: sky material, fog (linear 12–70 m, colour ≈ 0.07/0.24/0.26 gamma), window breath and marine-snow tints; Main Camera far clip 90 m.
- `Assets/Environment/Underwater/World/Env_UnderwaterWorld.prefab` (scene root at the origin): 42 procedural low-poly rock pieces in `Canyon_Walls`, `Opening`, `Shelf`, `Boulders`, `Silhouettes` plus `Seabed/SB_Main` (90 × 190 m, trench from z 60 to 80 down to y −12), all from the level-designer layout around the submarine at the origin (bow +Z). Nearest rock is 3.74 m from the hull bounds; all 12 boulders rest on the seabed; no colliders anywhere in the environment. `Life`: 4 `FishSchool` (24–40 fish), `Cruisers` (3 large fish), `Jellyfish` (9), all draw-only (`Graphics.RenderMesh*`), avoid a hull capsule, run in edit mode too. `Env_Underwater_Volume`: global Volume (priority 5) with VolFx Grain 0.12 @ 24 fps, Chromatic radial 0.012 and Pixelation (scale 0.99, currently switched off by the user; `PixelationOn` in the builder turns it back on).
- `Env_SubExterior.prefab` (scene root, `FollowTarget` → submarine root): `Searchlight_Port` (soft shadows) / `Searchlight_Starboard` spots (46°, 22, 40 m), `Bow_Wide_Fill` (130°, 4, 16 m), three bubble emitters (bow port/starboard, aft). The submarine prefab itself is untouched.
- `Lit_Env_Underwater.shader` lights all of this with its own water ambient instead of the warm cabin Trilight; `_WIGGLE` (fish swim) and `_PULSE` (jellyfish) keywords.
- `PC_Renderer.asset` VolFx feature colour format ARGB32 → DefaultHDR (URP bloom/tonemap after VolFx get unclamped colour).
- Rebuild everything with *Tools › Under Pressure › Build Underwater World* (`Editor/UnderwaterWorldBuilder.cs`).
- Not verified: sea-life motion in Play Mode (the Editor was unfocused so frames did not advance); performance numbers.
- Known: the submarine exterior is still lit by the warm cabin ambient when seen from outside.

## 2026-11-28 — Two-player Mirror + Steam base, first-person walking

- Networking: Mirror 96.0.1 vendored in `Assets/Mirror` (copied from Solark-Pirate with its Solark patches; Examples and the Edgegap hosting folder left out). Steamworks.NET 2024.8.0 (git UPM). `steam_appid.txt` = 480 (Spacewar) at the project root; `SteamBuildPostprocess` writes it next to Windows builds.
- `SampleScene › Network` holds `UPNetworkManager` (max 2 connections, no online/offline scenes), `KcpTransport` and `InviteOverlay`. FizzySteamworks is added at runtime once Steam runs. Two `NetworkStartPosition`s: `Spawn_0_Sonar` (-0.6, 0, -3.9) for the host and `Spawn_1_Manual` (0.7, 0, -2.4) for the friend.
- Flow: the game opens in the cabin and hosts at once (Steam lobby + FizzySteamworks when Steam runs, KCP otherwise). Accepting an invite (Steam overlay, friends list or `+connect_lobby` launch) closes the own host and joins the friend's lobby. A client that loses its host, a failed join, or a join that gets no answer in 10 s hosts again after 1 s. F2 opens the friend invite list. Dev switches: `-nosteam` keeps Steam off, `-connect <ip>` joins over KCP.
- Player: `Assets/Prefabs/Player.prefab` (NetworkIdentity, NetworkTransformReliable client→server pos + rot, CharacterController h 1.75 r 0.25, `PlayerMotor`, `PlayerAvatar`; `Body` = Character_01 at scale 0.3645 with Animator `Sailor.controller` and `PlayerLookIK`; `Body/ArmsFP` arms-only SkinnedMeshRenderer on the same bones; `CameraPivot` at 1.60 m). Walk 2 m/s, mouse look, no jump or sprint. The local player's body is shadows-only and their arms renderer is on; the scene's Main Camera follows `CameraPivot`. The other player is drawn in full; the head and chest follow their synced look pitch through Humanoid look-at IK.
- Character: `Assets/Characters/Sailor/` — `Character_01.fbx` (Humanoid, import scale 1, avatar from the model), `Character_01.png` (Point filter), `Sailor.mat` (URP Lit), `Sailor_Arms.asset` (baked: 308 of 866 triangles, arm/forearm/hand weights), `Animations/Sailor@Idle.fbx`, `Sailor@Walking.fbx` (Humanoid with their own avatars, loop, root baked). Everything is rebuilt by *Under Pressure › Setup › Run All* (`Assets/Scripts/Editor/UnderPressureSetup.cs`).
- Checked: compile 0 errors; Editor host + Windows dev build client over KCP on one PC — both players spawned at their spawns, the client's walking reached the host, host closing made the client host again (log), remote body stands on the floor (hips 0.98 m, head 1.50 m, feet 0.07 m), look IK up/down captured.
- Not checked: real Steam invite/join between two PCs and two accounts (no Steam client was running on this PC); the client-side view in the build (no capture); the arms are effectively not visible in first person — the Idle/Walk clips keep them at the sides; at 60° down none show, at 80° one arm and its cut shoulder edge show. How the arms should sit on screen is an open design decision.

## 2026-11-28 — Radio and sonar station model

- The listening station is now a longer desk (about 2.36 m) with the sonar console and a new radio receiver side by side on the port wall, forward of the bulkhead. The console has two blank code screens where the signal meter and gain knob were (both moved to the radio) and a 28-key tilted keyboard below the CRT.
- Model only: no scripts, no input, no screen content, no new colliders. The three screens are flat quads with 0–1 UVs and the dark `UP_screen` material, ready for runtime UI.
- Submarine FBX: 882 mesh renderers (was 771), 66,423 triangles (was 59,980). Checked in Blender 5.3 and in the open Unity Editor through an isolated preview scene (materials, glass and waveform overrides intact, no console errors). Play Mode not run.
- Known for the programmers: the `ListeningStation` BoxCollider (x −2.02…−1.30, height 0…1.36, z 0.10…1.50) still covers only the old desk. It ends where the radio begins, encloses the console code screens and band keys (click rays must ignore it or it has to be reshaped), and the keyboard keys sit in front of it.
- The radio knobs have printed dials: left 0–100, right 100–200, numbers every 20 and ticks every 10; both rest at the middle (50 and 150).

## 2026-11-28 — Helm and listening station edits in SampleScene

- The user rearranged the helm console and listening station as scene overrides on the submarine instance in `SampleScene` (the prefab and FBX are unchanged): the wheel moved to the centre and tilted to 45°, four dials around it (the added fourth repeats the rudder dial), the keyboard and worktop moved, 38 parts removed (among them the capped intercept button, repair buttons, depth lever, fault reset selector, one service door and the console handles).
- Known for the programmers: several moved needles and the wheel parts were moved without their pivots (`Helm_Depth/Heading/Rudder_Needle`, `Listening_Signal_Meter_Needle`, `Helm_Wheel_Pivot` children), so rotating those pivots now swings the parts around the old spot.
- These edits exist only in `SampleScene`; another scene using the prefab does not get them.

## 2026-11-28 — Radio, Morse and sonar code module

- Works in Play Mode (single host, checked through the Unity CLI): the sonar code screen shows the target (e.g. "46.167 KUZEY"); the knobs turn with the wheel or a left-drag through a centre crosshair; the radio display shows the tuned frequency and direction; with the exact frequency and the right direction the lock lamp lights and the Morse word scrolls right to left past a read line with a synthesised tone; a wrong code flashes "HATALI" and clears; SOLARK opens the sonar (open padlock, "U.S. NAVY / SILENT SONAR SYSTEM", no countdown; the contact display turns on); a forced system change locks the sonar again with a new target and a word from DALGA/KUTUP/RADAR/TAYFA/ROTOR (never the same twice); the code is typed only by clicking the in-game keys (the real keyboard does not type; there is no typing mode, walking is never locked).
- The right dial and its caption read 0–200 (TextMeshPro labels in the scene; the six FBX number meshes and the caption are hidden there; the Blender source still says 100–200). A chalk Morse chart (A–M, N–Z) is on the port wall at Lining_Bay_05/06. Look: old monochrome screen (dark green background, pale green ink with a soft TMP underlay glow, dashed rulers, "A>" prompt, an LCD-dot pixel padlock when open). The chalk chart shows only the letters and their dots and dashes. The scene TextMeshPro labels (dial, chalk) re-render their dynamic font atlases at start, because an atlas came back empty after a reload once. Fonts: VT323 (screens), PT Mono (dial labels), Caveat Brush (chalk chart), all OFL in `Assets/Fonts/` with their licence files. Morse timing in the config asset: dot 1, dash 3, symbol gap 1, letter gap 12, word gap 24 units of 0.12 s (SOLARK loop 130 units).
- Server-authoritative (`RadioSonarStation`, a scene NetworkIdentity); input is accepted only from players within 4.5 m of the radio.
- Sound measured in Play Mode with `AudioListener.GetOutputData`: RMS ≈ 0.15 while a Morse mark sounds, ≈ 0.007 between marks (static under the tone), ≈ 0.04 static while locked; the tone follows `IsOnAt` of the strip. Generated click clips: direction button 160 ms, peak 1.0 at volume 0.95 (old button sound: 90 ms, peak 0.8 at 0.5). The CRT sweep turns about its local Y (the screen normal).
- Not tested: a second player (KCP or Steam), late join, the sound by ear (levels are starting values), real mouse/keyboard input on hardware (checked with queued Input System events: W A S D text is ignored, a mouse click on the in-game S key types S), the full 4-minute timer (the change was forced).
- Known: the contact display only turns on and off; there are no torpedoes yet. The signal meter needle and the gain knob do nothing (the needle mesh is also off its pivot, see above). The `ListeningStation` BoxCollider is unchanged; the crosshair looks through it.

## 2026-11-28 — Fuse panel and helm wire cabinet (weathered)

- **Fuse panel** (`Station_Fuse_Box`, aft wall starboard of the hatch): rusty painted enclosure with two armoured leads below, see-through smoked door with a taped note and lamp strip, five white lamps, 20 small toggle fuses with fixed labels (R1 F4 F3 S1 Z1 A4 / R2 S4 A1 F5 Z3 F1 / R3 S2 A3 A2 Z4 S3 / R4 Z2 F2 A5 Z5 S5).
- **Helm wire cabinet** (`Station_Helm/Helm_Wire_Cabinet`): 23 cm recess in the middle of the console; four square LEDs, four cables made of 28 capsule segments each in a settled rest pose, four keyed sockets facing the pilot, a maintenance card on the right service door, the cover lying on the deck, a caged status lamp behind the wheel.
- Prefab lights: `Fuse_Box_Light`, `Fuse_Door_Light`, `Wire_Cabinet_Light` (0.08, 0.9 m); all always on, shadowless.
- 15 new materials and 5 new textures in `Assets/Models/Gemi`, remapped in the FBX importer.
- Models and lights only: no scripts, input, colliders, cable physics, lamp colouring or power cut.
- `SampleScene` instance: 1240 mesh renderers. It also holds the user's later scene overrides on these parts: cabinet header slightly enlarged, socket panel made deeper, cabinet lamp moved up to the top edge (`Wire_Cabinet_Light` stays at the lamp's modelled place), cover moved in front of the cabinet (its screws not moved), the bolt under the card and one order-card rivet removed. Another scene using the prefab does not get these.
- Checked in preview copies of the scene instance: rest pose, two cables posed with the code in `SYSTEM_MAP.md` crossing over and under, closed cover, fuse door open and closed, power cut with black ambient (fuse note and labels readable; the cabinet is readable by its own light, the card beside it is not). Not tested: Play Mode, cable physics, two players, a build.
- Known: from the closest standing spot (about 0.4 m from the console) the wheel hides the LEDs and upper cabinet in part; everything is visible from about 0.9 m. The middle service door `Helm_Lower_Service_Door_1` still exists in the prefab (removed only in `SampleScene`).

## 2026-11-28 — Power-cut event and working fuse panel; mandatory-event gap

- **Power cut** (server-authoritative, `PowerFuseStation` scene object at the panel): about every 4 minutes (240 ± 30 s; first from game start, then from each power return) the cabin goes dark. The four warm cabin spots (`Practical_Down_A/B/C`, `Aft_Deck_Fill`), the three overhead diffusers and the aft door lamp (emission) dim through one power level, and the Trilight ambient drops to 8 %. The water light through the forward glass, the fuse panel's own lights, the helm cabinet light, the station screens and the small station lamps stay on. The radio and sonar keep working. The transitions are shaped: the cut is a surge, flickers and a fade (~0.75 s), the return a stutter and a slight overshoot (~0.9 s), and a wrong fuse an uneven sputter (~0.55 s, up to 60 %) that drops back to dark.
- **Fuse panel:** the crosshair label reads "SİGORTA KAPAĞI · sol tık: aç/kapat" and "SİGORTA · Z3 · sol tık: indir".
  - The door swings on a spring (−135°) and bounces lightly on its frame.
  - Fuses can be clicked only while the door is open; while it is closed, the ray stops on the door.
  - A lever snaps down with a rebound. A wrong lever is flung back up after 0.45 s; the correct one stays down until the next cut flings it up.
  - The lamps light one after another at random positions, all in one colour. The lit materials are `UP_lamp_green/blue/orange/purple` (emission on), with a small filament pop when each lights.
  - A wrong fuse gives a new code (never the same) and a new mask after the crackle, and the panel ignores clicks for 0.65 s.
  - The local player's clicks are predicted. Other peers play the same move from the server's ClientRpc. Late joiners take the SyncVars.
- **Sound** (synthesised, `PowerAudio`):
  - a 100 Hz electrical hum while the power is on (RMS ≈ 0.015 measured), silent in the cut (≈ 0.004);
  - a crackle that follows the flicker (≈ 0.10 RMS during a wrong-fuse sputter);
  - breaker clunk with a spin-down, power-up surge, door creak and latch, lever clack and spring, lamp tick, wrong-fuse arc.
- **Camera kick:** a small pitch kick for the player who pulled the lever (`ViewKick`, a spring layered in `PlayerAvatar`), plus a roll on a wrong fuse.
- **Mandatory events:** `MandatoryEventDirector` (scene object, server side) keeps at least 60 s between the starts of the power cut and the sonar code change. A due event waits and logs.
- Dev keys (Editor and dev builds, host): F9 cuts the power now, F10 makes the cut due (waits for the gap), F11 makes the sonar code change due.
- **Checked in Play Mode (host, Unity CLI):**
  - cut → lamps (count = popcount, colour = letter, e.g. 3 purple = F3);
  - door opens;
  - wrong fuse mid-sputter at 0.1× time: lever down, lamps dark, lights flickering, new pattern only after;
  - a second flip inside the lockout is ignored;
  - correct fuse: lights back to their exact values, lever latched, next cut 231 s;
  - the latched lever released at the next cut;
  - gate: radio change at 126.1 s, power made due, power cut started at 186.1 s;
  - aim: 105/105 rays from 5 standing spots hit their target with the door open; with it closed, all hit the door;
  - radio regression (knob, direction, key, aim on knob/key/Enter/direction) OK;
  - console 0 warnings or errors.
- EditMode tests: 123/123 (39 new power/event tests, 6 new radio tests).
- **Not tested:** two players (KCP/Steam), late join in practice, a build (lamp `_EMISSION` variant), the sound by ear.

## 2026-11-28 — Radio and sonar run on the ship's power

- `RadioSonarStation.power` → `PowerFuseStation` (linked by *Under Pressure/Setup/Power Fuse Station*). Without power the server pauses the module (the open timer does not count; unlockedAt is shifted by the outage), refuses every radio input, and Morse stops (`TryGetMorse` false). The controls show "elektrik yok" and ignore clicks and the wheel. When power returns a Signal restarts from the beginning of the word (new `signalStart`); knobs, the pressed direction and the typed letters are kept.
- Presentation: the three screens shut off like CRTs (collapse to a bright line, shrink, fade, ~0.26 s) and warm up one by one (0.18–0.8 s delays, line opens, flicker ~0.4 s). The lock lamp and the contact CRT go off, static and Morse are silent; new synthesised sounds for power off (thump, falling whine) and on (degauss thunk, rising whine, hum).
- Checked in Play Mode (host): screens alpha 0 in the outage; S, knob and direction input sent in the dark were all ignored (typed empty, knob 50); power back: screens on, typing works; Morse during the outage false, after restore true with signalStart 120.2 → 130.5; console 0 warnings; EditMode 123/123.
- Not tested: two players, the sonar open timer pause over a real outage (code path only), the CRT animation frame by frame (the presenter runs on unscaled time), the sounds by ear.
- Known: the TextMeshPro chalk chart and dial labels are unlit, so they stay readable (bright) in the dark cabin.

## 2026-11-28 — Outage darkens the sea light and the scene texts

- `ShipPower` has a second, "dim" group that does not go to zero. The sea light through the glass (`Bow_Water_Skylight`), the outside floodlights (`Searchlight_Port/Starboard`, `Bow_Wide_Fill`) and their reflector glow drop to `outageSeaLight` 0.4. The chalk chart and dial number texts (`Morse_Chalk_Chart`, `Radio_Dial_Right_Labels`) drop to `outageTextLevel` 0.3. Both follow the same flicker curves as the cabin lights. Lights are now searched in the whole scene (the floodlights live under `Env_SubExterior`).
- Not checked: the look by eye. The user tests the darkness; the values are in `PowerFuseConfig` (Ship lights).

## 2026-11-28 — Handwritten notes in Caveat Brush; darker wire cabinet colours

- New menu *Under Pressure/Setup/Handwritten Notes (Caveat Brush)* (`Editor/HandwrittenNotesSetup.cs`): hides the FBX text meshes `Fuse_Door_Note_Text`, `Sonar_Note_Hand`, `Wire_Note_Header`, `Wire_Note_Red/Green/Blue/Yellow_Letter` and puts a Caveat Brush TextMeshPro `Hand_<mesh>` (ink 0.08/0.08/0.10, alpha 0.9) under the same parent, so the fuse note swings with the door. Texts: "Yeşil = Z / Mavi = S / Turuncu = A / Mor = F", "DIAL -> FAN" (Caveat Brush has no → glyph), "POST 01 / RUL", K, Y, M, S. The chalk Morse chart was already Caveat Brush.
- Darker, muted Soviet palette (art-director): `UP_led_red/green/blue/yellow` (LEDs and the four swatches on the card), `UP_wire_orange/white/black/purple` (cables, plugs, shape fills), `UP_note_white`, `UP_oldpaper` (wire card and fuse sticky note).
- **Not run yet:** the menu has not been run in the Editor (no Editor link in that session), so the scene still shows the old mesh text until it is run. Material colours apply on the next asset refresh.

## 2026-11-28 — Wire cabinet military icons
- Menu *Under Pressure/Setup/Wire Cabinet Military Icons* (`Editor/WireCabinetIconsSetup.cs`) replaced the cabinet's shapes: Triangle → dog tag, Square → medal, Star → star, Pentagon → boot. The old shape meshes (card fill + `_Edge`, socket `_Shape` + `_Hole`) are hidden; `WireIcon_Note_*` (printed card quads, `UP_wire_icons_card`) and `WireIcon_Socket_*` (brass badge quads, `UP_wire_icons_socket`) sit in their place under `Helm_Wire_Cabinet`. Object names `Wire_Socket_<Triangle|Square|Star|Pentagon>_*` stay as they were.

## 2026-11-28 — Helm wire fault works
- The helm wire cabinet is a working puzzle (`WireCabinetStation` scene object at the cabinet, server-authoritative). First fault about 2 minutes into the game (120 ± 15 s), then 360 ± 30 s after each repair; it is a mandatory event (60 s gap) and never starts without power.
- Fault: the caged status lamp behind the wheel turns red (green when repaired, dark in an outage), the plugs pop out, one random LED lights. Plugs are held with the left button on the crosshair and dragged on the plane of the socket mouths; released within 5 cm of a free socket they go in, otherwise they drop. Cables are a local rope simulation on every peer (Verlet, no colliders), pinned at the gland and, when held or plugged, at the plug.
- Wrong cable: its badge glows red, input is locked for 2 s, then every plug pops out and a different LED lights. A second wrong cable after that: short circuit — sparks, light flash, camera jolt within 4 m, "KISA DEVRE / elektrik kesildi" under the crosshair, and the fuse panel's normal outage starts at once (the 4-minute timer restarts from the repair). The fault goes on with a new LED.
- In an outage the LEDs and status lamp are dark and plugs cannot be grabbed ("elektrik yok").
- Dev keys (debug builds, host): F8 force the fault, F7 make it due; hold C to lower the local camera 0.4 m (crouching does not exist yet).
- Not built: time limit, steering behaviour during the fault (the wheel does nothing yet), opening/closing the cover (it stays on the deck).
- Known: the badge and status lamp use runtime material instances with `_EMISSION` enabled; check in a build that the Lit emission variant of `UP_wire_icons_socket` (alpha clip) and `UP_white` is included.

## 2026-11-28 — Oxygen pressure station model

- `Oxygen_Station` was remodelled (Blender 5.3 and FBX): two cylinders with `01-A` / `02-B` painted on their curved surface, a push-down pump with a T handle (brass crosshead, two ribbed red grips with hand stops; no pipe behind it) on each (no blow-off nozzle), a larger `PRESSURE` gauge (0–100, green / yellow / red zones), a 20-segment bar, `PUSH BOTH HANDLES TOGETHER` toe guard moved in front of the cylinders on a deeper plinth, and one siren unit on each top corner of the panel (sounder base, yellow lens under a red lens, a rotating reflector in each). The ceiling beacon and hull klaxon of the first version, and the old small beacon, are gone.
- Prepared for code: `Swell` blend shape on 12 parts (`SkinnedMeshRenderer` set up in the prefab), separate tank, bar and lamp-lens materials with emission enabled, needle, pump and four lamp pivots, vent and siren points. Hookup table in `SYSTEM_MAP.md`.
- Nothing works yet: no pressure logic, input, sound, particles, alarm light or network. No collider was added or changed.
- Station meshes 91 → 249, 6,235 → 27,724 triangles (whole submarine 89,995 → 111,484).
- Checked: FBX diff against the committed file changes only oxygen objects; Blender intersection scan at rest and at full swell with both grips pressed finds only mounted parts, the plinth on the deck and the old backboard against `Frame_05_Inner_Flange` (the alarm units touch only the backboard they are bolted to); Unity SampleScene instance 1,406 renderers, 0 missing or embedded materials, 12 swelling parts intact, 205 overrides with 0 dangling, 40 removed / 13 added objects as in the committed scene, 0 console errors after the reimport; pictures from a preview copy of the prefab at 20, 80 (also pressed), 96 and 99 %. Play Mode swell test of the first version: B bulged, A did not (not repeated, those parts are unchanged).
- Not tested: any gameplay (there is none yet), clicking, two players, a build, the lamps and siren in play. Edit-mode pictures show a baked copy of the swollen mesh (max vertex move 2.46 cm at 99 %).

## 2026-11-28 — Periscope model

- New `Station_Periscope` in the aft compartment, hanging from the centre of the ceiling between its lamp and the passage door (moved there at the user's request; about 1.4 m aft of the outer mast): bolted ceiling flange, brass gland, sleeve, steel tube, olive body with brass-ringed rubber eyecup, brow pad, two horizontal training handles with rubber grips, a white bearing pointer against 36 ticks on the flange. Body bottom 1.94 m at rest; eyepiece 2.02 m at rest, 1.62 m at full drop.
- Prepared for code: train and lift pivots, eye, grip, stand points, hover and in-use lift targets; the outer head (`Observation_Head`, `Optical_Glass`, `Mast_Tip`) now turns on `Periscope_Head_Train_Pivot` with a view point in front of the glass. Hookup table in `SYSTEM_MAP.md`.
- Nothing works yet: no input, camera, lift or turn, player pose, network, sound or collider; the propeller does not spin yet. The binocular view is a later mechanic.
- 35 objects added (24 meshes, existing `UP_*` materials only); no other object changed apart from the three re-parented head parts (world positions identical).
- Checked: FBX diff against the previous file (35 added, 3 re-parented, nothing else); Blender intersection scan at 0/90/180/270° and rest / hover / in use finds only the ceiling-mounted parts in the crown sheet and the tube passing up through its flange; line of sight from the outer head to the propeller (upper blades clear, hub behind the upper rudder); Unity reimport 1,455 renderers, 0 bad materials, all 35 periscope objects in the prefab instance, prefab / scene / `.meta` not modified, no new console errors.
- Not tested: Play Mode, gameplay (none yet), two players, a build.

## 2026-11-28 — Oxygen pressure station code (not set up in the scene yet)

- Code for the whole station is written (`Assets/Scripts/Oxygen/`), but the scene has no `OxygenPressureStation` until the menu *Under Pressure/Setup/Oxygen Pressure Station* is run in the Editor. Until then nothing in the game changes.
- Rules (server): one pressure for both cylinders fills only with two players connected (50 % at 40 s, 75 % at 70 s, 90 % at 94 s, burst at 110 s). From 50 % both pumps held by two different players vent it to 0 over 7 s × p / 100 (at least 3 s); letting go stops it where it is; after a finished vent a pump must be let go before the next one. One player holds at most one pump; a holder who leaves, walks more than ~4 m away, or looks away from the handle lets go. Not a mandatory event; ignores the power cut (bar and alarm on the battery).
- Look and feel (every peer): sprung, trembling needle; 20-segment bar (green / yellow / red, leading segment breathes); swelling from 50 % with a strain pulse from 85 %; heated-iron colour from 70 %; yellow beacons 75–89, red from 90 (yellow off), spinning with a lens flare, slow / fast siren; steel groans getting closer together, a small deck shudder near the station above 85 %; vent steam and "psss" from both valves, pumps going down with the drop and springing back; a lone press: the pump stays put, a dull locked thunk, "İKİNCİ OYUNCU GEREKLİ" under the crosshair; below 50 %: "BASINÇ DÜŞÜK".
- Burst at 100 %: white flash, blast light, steam cloud, shrapnel sparks, strong camera blow (scaled with distance), deafness ringing, the screen goes dark with "OKSİJEN BİTTİ", "oksijen tüpleri patladı" and a countdown; after 6 s the server reloads the scene for both players (the whole game starts over).
- All sounds are synthesised in code (no audio files). No light was added except the short blast light.
- Dev keys (debug builds, host): F6 pressure → 74 / 89 / 98 %; F5 stand-in partner (fills alone, one pump counts as two).
- Not done: the submarine gliding during a vent (no submarine driving on this branch); the other player's hands on the pump.
- Not tested: anything in Unity. The C# was compiled outside Unity against the 6000.6 and Mirror DLLs (0 errors, no Mirror weaver); the 37 pressure-rule tests ran under dotnet/NUnit, not the Unity Test Runner. Not seen: the swelling (the earlier model note says cylinder A did not bulge in one Play Mode test), the part names found at runtime, the restart over Steam, two players.

## 2026-11-28 — Opening intro ("PROJECT SILENT")

- The game now opens with a ~49 s in-engine intro before hosting: medal (original emblem, turns once on black, glint and ping, "PROJECT SILENT" + loading line) → green phosphor dossier screen → North Atlantic map with the route to the last contact → submarine from outside (from ahead of the bow, along the starboard side) → two agents in the cabin (helm, sonar screens) with flickering lamps → sonar boot with contacts astern → "UNDER PRESSURE". Sounds are synthesised.
- Space / Enter / Esc skip it (0.45 s fade). It plays once per launch (not again after the oxygen restart). `UPNetworkManager` hosts only when it ends, so oxygen, mandatory events and spawning wait for it; a join that brings the local player in ends it. `-nointro` on the command line, or `IntroConfig › playIntro` / `playInEditor` off, skips it.
- Seen in the Editor (Play Mode, game view captures): every shot renders; whole run 49.0 s, then hosting starts. Camera paths were set from measurements (canyon walls ~7 m from the hull, seabed ~4 m below the keel; aft bulkhead 0.5 m behind the sonar spawn).
- Not tested: the skip keys by hand (the skip logic is unit tested), a join during the intro, a build, other aspect ratios than 16:9 (the screens are a centred 1920×1080 frame), how it sounds.
