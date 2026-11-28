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

## 2026-11-28 — Submariner character (Codex's build, not in the game yet)

- `Assets/Characters/Submariner/`: hazmat-suit submariner by Codex — `Character_01.fbx` (36k tris, 22 bones, 1.86 m), `Animations/Sailor@Idle.fbx` (3.8 s) and `Sailor@Walking.fbx` (0.73 s, tuned to the 2 m/s walk), atlas textures, editable `Source~/Submariner.blend`. Rebuild with Blender: `blender -b --factory-startup --python Assets/Characters/Submariner/Source~/run_codex_build.py` (Codex's scripts are kept unchanged in `Source~/codex_up_crew_1128/`).
- Not wired: the Player prefab still uses `Assets/Characters/Sailor` (Turan). Codex's `adapt_setup.py` (Humanoid import, arms, prefab) has not been run; the FBXs import as Generic.

## 2026-11-28 — Submariner character wired into the Player

- `Assets/Prefabs/Player.prefab` now uses `Assets/Characters/Submariner` (Humanoid, 22 mapped bones, 1.767 m, body scale 0.9907, eye 1.62 m; `Sailor_Arms.asset` 4,390 of 36,046 tris; `Sailor.controller` Locomotion blend Idle@0 / Walking@2 m/s at the authored cadence; `Sailor.mat` URP Lit with the atlas and the surface map as metallic/smoothness). Built by Codex's version of *Under Pressure › Setup* (`UnderPressureSetup.cs`, patched with Codex's `adapt_setup.py`, folder → Submariner). Network code (`Scripts/Multiplayer`, `PlayerMotor`, `PlayerAvatar`, `PlayerLookIK`) unchanged.
- Turan's `Assets/Characters/Sailor` is still in the project, unused.
- Checked in the Editor: idle and walk sampled on a Player instance — feet at 0.001–0.005 m, head at 1.65–1.72 m; captures in the cabin. Not checked: Play Mode / two players, first-person arms on screen.

## 2026-11-28 — First-person view arms and sprint

- `Assets/Characters/Submariner/Submariner_ViewArms.fbx`: static arms model cut from the Submariner in Blender (`Source~/build_view_arms.py`; forearms + gloves only, 3,380 tris, origin at the eye, axis conversion baked so +Z is forward). On `Player/CameraPivot/ViewArms` (renderer on only for the local player, no shadows, body material) with `ViewArmsSway` (step bob tied to distance walked, stronger when running, look-turn lag sway, idle breathing; all values on the component).
- The old body-baked `ArmsFP` renderer is no longer created (setup step 2 still bakes `Sailor_Arms.asset`, unused).
- Sprint: `PlayerMotor.runSpeed` 4 m/s while `Player/Sprint` (Shift) is held and moving; `IsRunning` (owner only). `Sailor.controller` Locomotion: Idle@0, Walking@2 (x1), Walking@4 (x2 time scale). The remote player's run is measured from its synced movement, so it plays on both peers without new network code.
- Checked: compile 0 errors; first-person captures at three cabin spots (arms in the lower corners, gloves forward). Not checked: Play Mode feel of the sway and run, two players.

## 2026-11-28 — Helm drive, no first-person limbs, marker crosshair, 1.3 km canyon

- First-person arms removed (`ViewArmsSway.cs`, `Submariner_ViewArms.fbx`, `build_view_arms.py` deleted). The local body stays shadows-only, so the player sees no limbs.
- Crosshair: `CrosshairHUD` (runtime ScreenSpaceOverlay canvas, local player only) shows `Resources/UI/T_Crosshair_Marker.png` (round felt-tip dot, 80 px at 1080p; generated by `Assets/UI/Source~/make_crosshair.py`) and a prompt line under it. Hidden while at the helm. Prompt strings are hardcoded Turkish (no localization system yet).
- Drive model: the cabin and players stay at the origin; `SubmarineDrive` (scene object `SubmarineDrive`, NetworkIdentity) moves and rotates `Env_UnderwaterWorld` by the inverse of the submarine's virtual pose every frame on every peer. The server integrates heading and position from the wheel (3 m/s, wheel ±135°, 10°/s at full lock; values in `Assets/Settings/Gameplay/SubmarineDriveSettings.asset`); clients predict and blend to the SyncVars. Marine snow and hull bubbles simulate in the world root's custom space; fish schools simulate in local space; the skybox turns with the heading (`_UP_WorldYaw`).
- Helm: look at `HelmStation` (≤ 2.2 m) → "E — Dümen" / "Dümen dolu"; E → the server grants the helm (one pilot), the player is snapped behind the wheel, walking stops, mouse X turns the wheel, E leaves. `HelmWheel` turns the rim, spokes, boss, hub and spinner about the measured rim axis (the scene overrides on the wheel parts are untouched) and carries two grips at 10 and 2 o'clock.
- Hands: the pilot sees `Submariner_HelmHands.fbx` (gloves cut from the character, fingers curled around the rim tube) on the grips, only on their own screen. Everyone else sees the full body with `PlayerHelmIK` putting both wrists on the same grips (wrist error 0.000 m in the check). The IK body hands keep the animation's open fingers.
- Canyon: `UnderwaterWorldBuilder` adds a procedural corridor from z 95 to about 1366 m (1368 m route, 833 rock instances from 25 rock variants, 100 m seabed tiles near the route, landmarks, life along the route with distance culling). Rocks are no longer static-flagged (the world moves). Start section: the turn wall `T_Turn` removed, the shelf raised above the hull.
- No collision: the submarine passes through rock if steered into it (later task).
- Checked: compile 0 errors; route clearance 0 rocks within 5 m of the centreline at hull height (-2.5…7.5 m); Play Mode host: world moves 3 m/s, wheel 90° → 6.667°/s (expected 6.667); helm view, close-ups of the hands on the rim, remote-body IK captures; wheel turned 90°. Not checked: two real peers (client prediction and late join), mouse feel, a full 7-minute run.

## 2026-11-28 — Helm wheel: left-click drag (replaces E + seat + hands)

- No seat and no E: `PlayerInteractor` aims the crosshair ray at the wheel plane (rim, spokes or hub: within 1.25 rim radii of the centre, ≥ 3 cm from it, ≤ 2.2 m away) and shows "Sol tık basılı tut — Dümen" / "Dümen dolu". Holding the left mouse button grabs that point: `PlayerMotor.LookLocked` stops the view, the mouse moves the crosshair as a pointer, and the wheel turns by the angle the pointer sweeps around the centre (grabbed point follows the pointer; ±135° lock). Releasing sends the final angle with `CmdLeaveHelm(finalWheel)`; the wheel stays there. Walking stays possible; the grab is let go farther than 3 m from the wheel, on focus loss, or if another player holds it.
- Removed: the pilot hands (`Submariner_HelmHands.fbx`, `build_helm_hands.py`), `PlayerHelmIK` (the other player no longer gets hands-on-wheel IK), grips and stand point in `HelmWheel`, `PlayerMotor` seat mode. The local player sees no body parts at all.
- Fixed: the wheel model turned the wrong way (counter-clockwise for a right turn); positive wheel is now clockwise as the player sees it. The host's own commands with a null sender are now accepted (Mirror #4058); `CmdTakeHelm` checks the player is within 4 m of the wheel.
- Checked: compile 0 errors; Play Mode host, drag driven through the code path: aim on the rim found, drag 2 → 4 o'clock = +60.0° (grabbed point 0.0° off the pointer), 4 → 12 o'clock = -60.0°, release → server wheel -60.0°. Not checked: real mouse input (the Editor window was not focused), two peers.

## 2026-11-28 — Helm wheel drag: crosshair stays centred

- While the wheel is held the view is no longer locked and the crosshair stays in the centre: the camera turns with the mouse as usual and the wheel turns so the grabbed point follows where the centre ray meets the wheel plane. `PlayerMotor.LookLocked` / `LookDelta`, `CrosshairHUD.SetCrosshairOffset` and the `pointerSensitivity` setting are removed.
- Checked: compile 0 errors; Play Mode host, view turned step by step from the 2 o'clock grab to 4 o'clock → +60.0° (grabbed point 0.0° off the crosshair), then to 12 o'clock → -60.0°; release → server wheel -60.0°. Not checked: real mouse, two peers.

## 2026-11-28 — Hand icon instead of the helm prompt text

- `CrosshairHUD.SetHandIcon(visible, available)`: a felt-tip hand icon (`Resources/UI/T_Icon_Hand.png`, 64 px at 1080p, generated by `Assets/UI/Source~/make_hand_icon.py`) under the crosshair while it is on the wheel; faded (35 %) when another player holds the wheel; hidden while dragging. The "Sol tık basılı tut — Dümen" / "Dümen dolu" texts are gone (the prompt line stays in the HUD for later uses).
- Checked: compile 0 errors; HUD capture in Play Mode with the crosshair on the rim; drag check still +60.0° / -60.0°. Not checked: real mouse, two peers.

## 2026-11-28 — Hand icon replaces the crosshair dot

- `CrosshairHUD.SetHandIcon` now puts the hand in the dot's place (centre, 64 px at 1080p) and hides the dot while it is shown; it stays while the wheel is dragged. `T_Icon_Hand.png` is a dark marker outline of a grabbing fist filled white (`make_hand_icon.py`, flood-filled inside, faint soft shadow).
- Checked: compile 0 errors; Play Mode HUD capture with the crosshair on the rim (dot hidden, hand in the centre). Not checked: real mouse, two peers.

## 2026-11-28 — Outside particles no longer enter the cabin

- Bug: since the water streams past the hull (custom simulation space on the moving world), marine snow and hull bubbles drifted through the cabin while driving. Fix: `SubmarineDrive` builds a trigger box `Cabin_ParticleKill` at runtime on the submarine root (union of `Interior_Collision` collider bounds + 5 cm, Ignore Raycast layer) and turns on the Trigger module (enter/inside = Kill) of every streamed particle system, so they die where they meet the cabin behind the glass.
- Checked: Play Mode host after ~55 s of driving: 57 of 1,247 particles inside the cabin with the triggers off, 0 of 1,102 with them on. Not checked: two peers (each peer runs its own copy, same code).

## 2026-11-28 — Sway, banking, speed and nose levers, live helm gauges

- `SubmarineDrive`: server SyncVars `depth`, `speed`, `nose`, `speedNotch`, `noseTarget`, holders `helmOwner` / `speedOwner` / `noseOwner`; generic `CmdGrab` / `CmdSetControl` (unreliable) / `CmdRelease(id, final)` replace the wheel-only commands. Speed eases to the notch (0/1.5/3/5 m/s, start Half); the nose eases to ±10°; depth = ∫ v·sin(nose), clamped -8…+3 m; turn rate scales with speed (no turning when stopped). Roll = bank (−turn/maxTurn × 6°, capped at 6°) + sway (0.8° roll, 0.3° pitch, from `NetworkTime.time`, less when stopped); the world root gets the inverse of the full pose (position incl. depth, heading, pitch, roll).
- `PlayerAvatar`: the local camera counter-rotates 60 % of the hull roll/pitch (`cameraLean`), so the cabin appears to lean into turns.
- Controls: `IHelmControl` (HelmWheel, HelmLever); `PlayerInteractor` picks the control under the crosshair (wheel plane test, lever arm distance ≤ 6 cm), hand icon as before; lever drag = crosshair movement up/down on a plane at the knob → lever forward/back; the speed lever settles in the nearest notch on release.
- `Helm_Levers` (scene root, `Assets/Models/Helm/Helm_Levers.fbx` from `Source~/build_helm_levers.py`): SKOR and DIFF levers on the sloping instrument bed right of the RUL dial (x 0.80 / 1.08), materials from the console (UP_iron, UP_rubber, UP_paper, UP_ink).
- `HelmGauges` on SubmarineDrive: needles rotated about each dial's spindle and face normal (KURS compass 360°, METR depth +3…-8 m, RUL wheel ±135°, far-left dial speed 0–5 m/s, 240° sweeps), Perlin tremble ±1.2° (more at speed), critically damped follow.
- Checked (Play Mode host, code path; Editor unfocused): lever aim and drag (look up → knob +0.05/+0.07 m toward the bow, value 2→3 and 0→1, server notch 3 / nose 1 after release); Full: 5.0 m/s, nose 10°, depth stops at -8.00; wheel ±90° at Half: roll -4.1° / +4.5°; stopped: no turning, roll sway ±0.2°; full lock at Full: roll capped at -6.2°; gauges follow and turn clockwise for higher values; KURS continuous past 360°; 0 particles inside the cabin while pitched and rolling. Not checked: real mouse feel, two peers.

## 2026-11-28 — Nose travel, hull collision, impact sound and shake

- Nose: the hull moves along `HullRotation(heading, nose) * forward`; depth limits widened from -8…+3 to -40…+15 m (the sea floor stops it first); new `cameraPitchLean` = 0 so the view tilts with the nose (roll lean stays 0.6). The old limits were why the nose "did nothing": +3 m was reached within seconds and the camera hid 60 % of the pitch.
- Collision (`SubmarineCollision`): a separate local physics scene holds a still MeshCollider copy of every rock/seabed mesh under `Env_UnderwaterWorld` (918 colliders; Life and the volume skipped) in simulation space; the hull is a capsule (r 3.0 m, centre line y 1.37, z -6.9…3.3) plus a sail box, measured from the submarine's renderers. Each step the hull is pushed out with `Physics.ComputePenetration`; head-on it stops, at an angle it keeps its speed along the rock; while touching, turning uses the lever's speed so it can turn away. Runs on every peer (clients predict too); the game scene gets no new colliders.
- Impact: the server sends `RpcHullImpact(strength)` on a new contact (≥ 0.35 m/s into rock, 0.8 s cooldown, hull clear of rock 0.5 s before) → `HullImpactFeel` on SubmarineDrive plays `Assets/Audio/Submarine/SFX_Hull_Impact.wav` (synthesised by `Source~/make_hull_impact.py`, 2D, lower pitch for harder hits) and adds trauma to a camera shake (trauma², Perlin, up to 2.2/1.6/3.2°) that `PlayerAvatar` applies to the local camera.
- Checked (Play Mode host, code path): Full speed into the canyon wall → stops, 1 hit at strength 0.99, no repeats while pressing on; turning away frees it and later hits play again; nose up at Half → climbs ≈ 3.4 m over 24 m and stops under the shelf overhang; capture shows the view tilted with the nose. Not checked: listening to the sound in game, two peers, a client's predicted collision.

## 2026-11-28 — Canyon bounds, hull never inside rock, recoil

- Hull shape (`SubmarineCollision`): 19 boxes from the submarine's renderers (12 slices along the hull, body box + sail box per slice), each grown by the largest visual roll (bank + sway, 7.2°) and bob plus a 0.15 m margin; the collision pose is heading + nose only. The old single capsule left the bow's upper plates and the window corners ~0.6 m outside it — that is why rock came through.
- Rock collision: each rock mesh is cut into ~3 m cells, each cell a convex MeshCollider (37,754 in the separate physics scene; the sea floor keeps its concave mesh). Concave rock meshes let the bow slip through thin fins and hook into nooks (it got wedged); one convex hull per rock stood up to 5 m in front of curved walls. Build ≈ 0.3 s with the chunk cache warm.
- Solver: a step is kept only if it leaves the hull no deeper than before (or within 0.05 m, below the 0.15 m margin); otherwise the last position is kept, then a nearby pose is searched (back/up/down/sideways up to 1 m), else the heading/nose change is undone and the hull eases backwards (0.8 m/s). Turning uses the lever's speed for 0.5 s after the last contact.
- Recoil: a hit faster than 1 m/s into rock knocks the hull back (0.6 + 0.35 × hit speed m/s off the rock, damped 1.6/s) and resets the speed to zero. Impact sound needs 1.5 s clear of rock before a new hit.
- Canyon bounds (`CanyonLane`): centreline = start section (x 0, z -38 → 95) + the corridor route (`CanyonRoute`, moved out of the Editor builder so both use the same code); walls measured once by rays sideways at three heights; gaps (201 of 1504 sides) take the nearer wall either side; the hull centre may go to the wall − half hull width + 0.6 m; the ends are closed.
- Depth limits -8…+5 m (were -40…+15).
- Checked (Play Mode host, replayed at 60 fps through `Step`): autopilot along the whole canyon for 400 s with random nose → reaches the end (z 1366), max overlap 0.000 m, 0 bound violations, depth -7.7…5.0; Full-speed rams into the wall at three places then steering away → free (moved 8 m) after 5.8 / 8.2 / 8.5 s, max overlap 0.041 m (inside the 0.15 m margin); picture from the window pressed against the wall shows the rock outside the glass. Not checked: real mouse, two peers, listening.

## 2026-11-28 — Canyon maze, station, hidden minimap; scraping and side-hit fixes

- World (`UnderwaterWorldBuilder.Network.cs`, replaces the 1.3 km corridor and `CanyonRoute`): 14 nodes (start, 4 junctions, 5 clearings r 34–42, 3 dead-end bulbs r 24–26, station clearing r 38) and 17 passages (half 8–13, Catmull-Rom centre lines every 2 m) from the level-designer plan after the user's drawing; correct route S → J1 → C2 → C4 → J3 → G. Junctions open to widest half + 4 m, hairpin junctions (two passages < 75° apart: J2, J4) to 24 m. Walls: two rows along every passage and rings round clearings/bulbs, each rock left out where it would stand in another open shape (2006 rocks placed, 622 left out); boulders in clearings; seabed tiles near the network; schools along passages, jellyfish/cruisers in clearings. Station (`Station/Station_Goal`): platform on six legs, dome with lit windows, two modules, mast with a warm beacon (point light) and two floodlights, at the far side of G.
- `CanyonMapData` (`Assets/Environment/Underwater/World/Env_CanyonMap.asset`): nodes, passages, correct route, bounds; `SignedDistance` / `ClosestInside`. `CanyonLane` now keeps the hull centre inside this union (no rays). `SubmarineDrive.canyonMap` set in the scene.
- `CanyonMinimap` on SubmarineDrive: map texture (rasterised from the data, 251×512), `ToMap`, `SubmarinePosition`, `SubmarineHeading`, `StationPosition` — not shown anywhere.
- Feel: `SubmarineDrive.scrape` (SyncVar 0–1) while within 1 s of rock contact and moving/pushing → `HullImpactFeel` keeps a trauma floor and plays impact bumps every 0.22–0.7 s. Recoil now = 0.8 + 0.6 × (speed into rock + 0.35 × hull speed) m/s straight off the rock (sideways for side hits), threshold 1 m/s into rock, a yaw kick away from the rock (up to 14°/s), and the hull keeps 70 % of its along-rock speed, so it bumps along walls instead of stopping.
- Runtime collision scene: 113,729 convex chunks (was 37,754).
- Checked (Play Mode host, 60 fps replay through `Step`, autopilot with random nose): S→J1→C2→C4→J3→G reached in 208 s (900 m), decoy …→C5→D2 214 s, hook …→C3→D1 241 s, hairpin route …→J2→J4→C4→J3→D3 294 s (23 bumps); every run max overlap 0.000 m, 0 bound violations, depth −8…+5. Side hit at 35°/Full: thrown 1.44 m sideways, bow kicked 6° away; along a wall at ~8°: bumps every ~2 s, scrape 1.0 for ~1.5 s after each, keeps 3–4 m/s. Not checked: real mouse, two peers, listening.

## 2026-11-28 — Fix: lane wall at the start/maze joint

- `CanyonMapData.SignedDistance` early-out fixed (it ignored all passages after the first containing one, so the start passage's end at z ≈ 101 blocked the submarine). Routes re-run from the true start: all four reach their ends, overlap 0, bound violations 0.

## 2026-11-28 — Soft distant rocks, wider passages

- Fog: `Lit_Env_Underwater` now eases the linear fog (smoothstep) and fades into the sky's water colour in the view direction (horizon/shallow/deep gradient, from `M_Env_UnderwaterSky` via shader globals set by the new `UnderwaterFog` component on the world root, `[ExecuteAlways]`, colours converted to linear) instead of one flat fog colour — the dark silhouettes with hard edges are gone. Fog end 70 → 85 m, camera far clip 90 → 110 m (scene RenderSettings and Main Camera, set by the builder).
- Network: every passage +2.5 m half width (+5 m wide), clearings/bulbs/station +2 m radius; same layout. Station lights carry their UniversalAdditionalLightData in the prefab (no scene overrides).
- Fixed: test values (heading 8, position (0, 30), wheel 25, Full) had been written into the scene's SubmarineDrive in edit mode by a test run; reset to the defaults (0, (0,0), 0, notch -1). This could have made the start look stuck.
- Checked (Play Mode host, 60 fps replay): the four autopilot routes from the start all reach their ends, overlap 0.000 m, 0 bound violations; captures from the cabin show the far rocks fading into the water.
