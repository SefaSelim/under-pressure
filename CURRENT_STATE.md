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

## 2026-11-28 — Merge v0.8-helm-drive + v0.12-oxygen-station (branch v0.13-merge)

- Everything from both branches is in: helm drive, levers, gauges, canyon maze, station, minimap (v0.8) and radio-sonar, Morse, power cut and fuse panel, handwritten notes, helm wire cabinet, periscope/oxygen models, oxygen pressure station, mandatory events (v0.9–v0.12).
- Crosshair (user decision): the shared `CrosshairHUD` (ink dot, hand icon) is the only crosshair. `StationInteractor` no longer draws its own dot/ring; over or holding a station control it asks `CrosshairHUD.SetStationHand` for the hand icon; its labels, hints and red warnings stay as in v0.12.
- `PlayerAvatar` camera = head pose × `ViewKick` (v0.12) with the hull lean and impact shake (v0.8). `PlayerMotor` keeps v0.8's IsRunning/InputIsBlocked and v0.12's `lookLocked`.
- Checked (Play Mode host): no errors; scene loads with 18 roots, NetworkIdentity sceneIds unique; aiming at a radio control shows the hand icon and hides the dot, looking away restores the dot; the four canyon autopilot routes still reach their ends (overlap 0, bound violations 0). Not checked: real mouse at the stations (Editor unfocused blocks their input), two peers.

## 2026-11-28 — Coral, seaweed, searchlight beams; crouch, zoom; HUD and helm details

- Environment (builder): 290 glowing coral clusters (3 emissive colours, 67 with a 6 m point light) at wall feet and clearing rims; 471 seaweed clumps (5–11 m ribbon blades) in patches along the passages and meadows in clearings, both under Life (no collision). `Lit_Env_Underwater` `_SWAY`: height-weighted current sway plus a push outward/backward from the submarine (`_UP_SubPos`, `_UP_SubMotion` set by SubmarineDrive, scaled by speed, with flutter). Searchlight beams: `Beam_Env_Underwater` additive cones (18 m, 24° half angle) under each searchlight in `Env_SubExterior`.
- Player: Ctrl crouch (`PlayerMotor.crouching`, client-to-server SyncVar; eyes −0.7 m, 1 m/s, no sprint), `PlayerCrouchPose` on the body (hips down 72 % of the eye drop, two-bone leg solve keeping the clip's feet, 22° lean); the C-key dev crouch is retired. Right mouse zoom: FOV × 0.42 (62.6° → 26.3°), look sensitivity × 0.5.
- HUD: hand icon 64 → 38 px (≈ the crosshair's visible size); `T_Icon_DragArrows` (from `Assets/UI/Source~/make_drag_icon.py`) replaces the hand while a radio knob is dragged (`StationInteractor` → `CrosshairHUD.SetStationHand(…, adjusting)`).
- Helm: centre mark on the hub (ink ring 36 mm + paper dot 22 mm, made at runtime by HelmWheel, turns with the wheel); gauges tremble × 2.2 with more fast flutter (`jitterScale`, `flutterShare`).
- Fix: OXYGEN OUT title was drawn black (GUI.color left dark by the overlay); now red.
- Checked (Play Mode host): no errors; crouch pose picture (knees bent, feet planted; head 1.50 → 0.93 m); zoom FOV 26.3°; wheel mark picture; cabin views show the searchlight cones; outside picture shows coral glow and seaweed. Not checked: the sway in motion by eye, two peers (crouch seen by the other player is a local pose from the synced flag), real mouse/keys (Editor unfocused).

## 2026-11-28 — Coral and seaweed removed

- At the user's request the coral clusters, their point lights and the seaweed are gone: `BuildCoralAndKelp`, the coral/seaweed meshes and materials, the `_SWAY` shader feature and the `_UP_SubPos`/`_UP_SubMotion` globals are removed; world prefab rebuilt (Life has no Coral/Seaweed). The searchlight beams and everything else from the previous change stay.
## 2026-11-28 — Opening intro ("PROJECT SILENT")

- The game now opens with a ~49 s in-engine intro before hosting: medal (original emblem, turns once on black, glint and ping, "PROJECT SILENT" + loading line) → green phosphor dossier screen → North Atlantic map with the route to the last contact → submarine from outside (from ahead of the bow, along the starboard side) → two agents in the cabin (helm, sonar screens) with flickering lamps → sonar boot with contacts astern → "UNDER PRESSURE". Sounds are synthesised.
- Space / Enter / Esc skip it (0.45 s fade). It plays once per launch (not again after the oxygen restart). `UPNetworkManager` hosts only when it ends, so oxygen, mandatory events and spawning wait for it; a join that brings the local player in ends it. `-nointro` on the command line, or `IntroConfig › playIntro` / `playInEditor` off, skips it.
- Seen in the Editor (Play Mode, game view captures): every shot renders; whole run 49.0 s, then hosting starts. Camera paths were set from measurements (canyon walls ~7 m from the hull, seabed ~4 m below the keel; aft bulkhead 0.5 m behind the sonar spawn).
- Not tested: the skip keys by hand (the skip logic is unit tested), a join during the intro, a build, other aspect ratios than 16:9 (the screens are a centred 1920×1080 frame), how it sounds.

## 2026-11-28 — Merge v0.14-intro into v0.13-merge

- The opening intro "PROJECT SILENT" (v0.14-intro) is in, with everything from v0.13-merge. The game hosts after the intro ends (IntroDirector.DeferHost).
- Checked (Play Mode host): no errors; the intro played (~50 s), then the host started; the submarine drives (3 m/s, z 39.6 → 59.4 in 4 s), the local player and the crosshair HUD are there, Main Camera is back. Not checked: two peers, real input.

## 2026-11-28 — Intro agents use the current character

- `IntroConfig.asset`: agentModel Sailor/Character_01.fbx → Submariner/Character_01.fbx, agentController Sailor/Sailor.controller → Submariner/Sailor.controller, agentScale 0.36 → 0.9906598 (the player prefab's Body scale). `IntroSetup.cs` and the `IntroConfig` default follow. Checked: the intro's cabin shot shows the two masked submariners at the helm and the sonar, 1.85 m tall, material Sailor (Submariner).

## 2026-11-28 — Intro voice-over and subtitles

- `IntroConfig.voiceLines` (11: id, clip, shot, offset, Turkish subtitle), `voiceVolume`, `subtitles`, `subtitleFont` (PT Mono: Turkish letters), colour and size. `IntroDirector.UpdateVoice` starts each clip at shotStart + offset on a 2D AudioSource, shows its subtitle (fade 0.2 s, held 0.25 s after the clip); a skip fades voice and subtitle; lines of shots skipped by `editorStartShot` stay silent. `IntroScreens.SetSubtitle`: bottom centre, above the letterbox bar, outlined. `IntroSetup.ApplyVoice` links clips/subtitles/font and sets the shot lengths 11.8 / 10.5 / 9.8 / 8.8 / 10 / 6.5 / 5 s (total 62.4, was 49) because the recordings run ~4 s a line.
- Checked (Play Mode): every line played in its shot in order (VO_01 at 4.8 s … VO_11 at 59.6 s), no overlap, subtitles shown with the right text; screenshot of the dossier shot shows the Turkish subtitle rendered (ı). Not checked: listening, two peers (each peer plays its own intro).

## 2026-11-28 — Start-of-game tutorial (branch v0.15-tutorial)

- Scene: root `Tutorial` (NetworkIdentity sceneId 3126672006, `TutorialDirector`, `TutorialPresenter`), the R-48 `TwoWayRadio` carries `TutorialRadio` (2026-11-29 radio section below; the stand-in cube `Tutorial_Radio` is gone). Built by `Under Pressure/Setup/Tutorial` (`TutorialSetup.cs`); config `Assets/Settings/Gameplay/TutorialConfig.asset`.
- Flow (server, `TutorialDirector`): starts 3 s after 2 players are in (debug builds: 6 s with one); opening line, then lessons Sonar (solved = radio Unlocked), HelmWires (`ServerForceFault`, solved = no fault), FuseBox (`ServerForceOutage`, solved = powered), Oxygen (pressure set 62 %, solved = VentFinished); a hint after 20 s from the end of the last line or on a wrong move (radio CodeJudged false, WrongFuse, wire Wrong/ShortCircuit, oxygen VentStopped), at most 3; 2.5 s gap after a solve; ending line, then `RpcEnd`. SyncVars active/step/hint/finished; lines by `RpcSay`.
- Safety: `MandatoryEventDirector.Held` (new) blocks the stations' own starts from server start until the end (then `MarkBegun("tutorial")`); `WireCabinetStation.shortCircuitSuppressed` (new) turns the second wrong cable into a plain mistake during the tutorial; oxygen held at or below 25 % before its lesson and 85 % in it.
- Presentation (`TutorialPresenter`, every peer): ShipPower cut look while active (re-darkened after the fuse repair), a warm spot (7, 42°, 6 m) per lesson (`lampOffset`), on the radio in the opening; subtitles (PT Mono) at the bottom; at the end the radio cutoff crackle and `PlayRestore` after 1.6 s. `TutorialRadio`: voice through high-pass 420 Hz, low-pass 2.7 kHz, distortion 0.22, a static bed, a click before each line, trembles by the voice's loudness.
- Audio: 18 placeholder lines `Assets/Audio/Tutorial/Voice/TUT_*.wav` (Windows Turkish TTS Tolga, `Source~/make_placeholder_voice.ps1`), `SFX_Radio_Static/Click/Cutoff.wav` (`Source~/make_radio_sfx.py`), text `TUTORIAL_LINES.md`.
- Checked (Play Mode host, solo start, hints sped to 3 s for the test, restored to 20): opening dark + spot on the radio + voice + subtitle; sonar hints 1, 2, 3 then quiet; solved by code, then the wires lesson; two wrong cables did not cut the power; solved, then the fuse lesson (power cut), a wrong fuse gave the next hint at once; repaired, lights stayed dark; oxygen at 62 %, vented (dev partner), ending line, lights back, events released. Pictures of the dark cabin with the spot. Not checked: two real peers, the controls by hand, listening.

## 2026-11-28 — Tutorial: radio tuning and Morse split, several spotlights

- Lessons are now five: RadioTuning (solved when the radio leaves Locked, i.e. the Morse signal comes; spot on `Radio_Pressed_Case`), SonarCode (solved = Unlocked; spots on `Screen_Sonar_Code` (sonar screen and keyboard, left) and `Morse_Chalk_Chart` (aimed at the middle of its renderers, right)), HelmWires, FuseBox, Oxygen. `TutorialConfig.Step.spots` (Spot: target, aimOffset, lampOffset) replaces the single target; the presenter keeps a pool of spot lights (shadows on the first only).
- Lines: TUT_R0–R3 rewritten for the tuning, new TUT_M0–M3 for the Morse code (22 lines); placeholders regenerated (Turkish TTS).
- Checked (Play Mode host): tuning lesson with the spot on the radio; tuned by code (state Signal), then the Morse lesson with 2 spots on (pictures: the sonar on the left and the chalk chart on the right lit).

## 2026-11-28 17:10 (UTC+3) — Revised multiplayer crew art

The active Submariner asset uses 154 editable pieces in Blender, 83,714 triangles in its single Unity skin and the same 22-bone Humanoid. The weathered olive suit uses fabric sampled from the supplied turnaround. The fitted harness, recessed smoked lenses, pleated sleeves, boots and sleeve star have been revised. Idle runs for 3.8 s and the walk for 0.733 s. The existing Player and intro crew resolve the character at its existing asset GUID. Unity sampled both loops and rendered the prefab in the cabin. The two stills are in `Assets/Characters/Submariner/Source~/Previews`.

## 2026-11-28: Revised crew model in game and intro; one shadow per character

- Codex's revised `Submariner.blend` matches the exported `Character_01.fbx` exactly (Blender check: 44,284 vertices / 83,714 triangles both, 22 bones, rest positions identical); the committed model it replaces had 19,310 vertices with the same skeleton and size. Reimported in Unity (Humanoid avatar valid). `Player.prefab` and `IntroConfig.agentModel` both point at this FBX, so the players and the intro's two agents use it with no reference change.
- `CharacterShadowLight` (players via PlayerAvatar, intro agents via IntroDirector): a character casts its shadow only from the shadow-casting light that lights it most strongly (intensity / distance², inside the spot cone; a new light must be 25% stronger to take over). Done with URP rendering layers: characters carry layer 1 + their light's slot (layers 2-7); every light lights Default + those layers, and each shadow light's custom shadow layers are Default + its slot. Lights made at runtime (tutorial spot) are found every 0.5 s.
- Checked (Play Mode host): the player picks Bow_Water_Skylight while the tutorial darkens the cabin and Practical_Down_A (nearest) after it; a frozen test character's shadow isolated by screenshot difference shows two shadows with every light and one with the component.
- Not checked: two peers, the intro sequence played through with the new model, a light switch while watching (the shadow changes light at once, no fade).

## 2026-11-28: Orange hand icon; tutorial darkens the cabinet lamp and helm LED

- Hand icon tint `CrosshairHUD.handColor` (1, 0.78, 0.52); the busy fade multiplies its alpha. Checked: the RawImage colour is that value when shown; not looked at on screen while aiming.
- While the tutorial runs, `TutorialPresenter` turns off the lights in `TutorialConfig.darkLightNames` (`Wire_Cabinet_Light`) and sets `WireCabinetPresenter.forcedDark` (helm status light and LEDs drawn unpowered), except during the HelmWires lesson; both go back when the tutorial ends. Checked in Play Mode host: dark at the opening (picture), back on after ServerSkip.

## 2026-11-28: Submarine held still during the tutorial

- `SubmarineDrive.engineHeld` (SyncVar, server-set): while true, Integrate uses notch 0 and speed 0 (no travel, turn or depth change) on the server and in client prediction; the levers can still be set. `TutorialDirector` sets it in OnStartServer when the tutorial will play and clears it in ReleaseHolds (end, skip, server stop).
- Checked (Play Mode host): during the tutorial speed 0.00, position (0, 0) over 8 s; after ServerSkip speed 3.00 m/s (Half) and the position advanced 10.5 → 27.5 → 47.6 m. Not checked with a second peer.

## 2026-11-28: Tutorial opening without a spotlight; fuse panel lamps dark too

- The opening line has no spotlight (the radio spot is gone, `TutorialConfig.radioLampOffset` removed); spots start with the first lesson.
- `TutorialConfig.darkLights` (name + the lesson it stays on in) replaces darkLightNames: Wire_Cabinet_Light (HelmWires), Fuse_Box_Light and Fuse_Door_Light (FuseBox). The helm status LED still follows the HelmWires rule.
- Checked (Play Mode host, pictures aft and bow, first lesson): the fuse panel area is dark; only the lesson's spot is on. The opening itself had passed before the capture (its code path adds no spotlight target).

## 2026-11-28: Wire lesson lights the info card; softer bow searchlights (branch v0.16-light-polish)

- Tutorial HelmWires lesson: a second spot on `Wire_Note_Paper` (the sign card right of the cables), aimed at its renderer centre. Checked in Play Mode host (lesson started by its own StartStep): 2 spots, the card lit (picture).
- Searchlight beams (`Beam_Env_Underwater` + `M_Env_SearchlightBeam`): intensity 0.32 → 0.18, edge softness 2 → 3, fade-in from the lamp 0.06 → 0.25, new near-camera fade 5 m (the beam thins out close to the camera) and a slow drift 0.35 (brightness wavers along the beam). Searchlight lights (Env_SubExterior prefab): intensity 22 → 16, inner angle 20.7° → 8° (softer edge on the rocks).
- Checked: same camera old vs new from in front of the sub (old washed the screen white, new shows the hull), from the side and from the cabin; intro played through (dive shot frames did not catch the beams head-on).

## 2026-11-28: Clearer view ahead; seabed atmosphere

- View ahead: rock and seabed materials `_AmbientStrength` 1 → 2 (the canyon layers read through the window); searchlights 16 → 28, range 40 → 52 m; Bow_Wide_Fill 4 → 6.5, range 16 → 20 m. Beam visuals unchanged (soft). Tried and rejected: pushing the fog farther (12/85 → 20/125 m) made the view darker, since unlit rock is darker than the fog colour. Light only matters within ~20 m (inverse square), so the ambient change does most of the work.
- `Env_SeabedAtmosphere` prefab (built by Tools/Under Pressure/Build Seabed Atmosphere, placed in SampleScene): 23 cold-seep bubble columns, 17 silt haze patches, 11 plankton patches at three route points near the start and at every map node; floor heights by raycast on the seabed meshes. `SeabedAtmosphere` copies the moving world root's pose each frame (particles simulate in local space) and fades each emitter from 22 to 60 m from the camera.
- Checked in Play Mode host (pictures): seep column and silt from outside, plankton blinking in the first clearing, the view ahead with ambient 1 / 1.6 / 2.2. Not checked: frame cost on a low-end PC, two peers.

## 2026-11-28: White fist icon; start-area sea life travels with the submarine

- Hand icon: `Resources/UI/T_Icon_Hand.png` replaced by the user's fist shape as a flat white silhouette (no outline; finger lines kept as thin gaps), 256 px; `CrosshairHUD.handSize` 38 → 44, `handColor` white (the light orange is gone). Not seen on screen while aiming in this test (the camera was moved by script); composited preview only.
- Travelling life (`travel` on FishSchool, FishCruisers, JellyfishField; on in `Env_UnderwaterWorld.prefab` for School_A–D, Cruisers, Jellyfish): schools and cruisers stay fixed in the water and, once 35 / 45 m behind the bow, move 40–55 / 50–60 m ahead and grow in over 3 s (`SeaLifeUtil.Recycle`); each jelly's home wraps inside its area centred on the submarine and shrinks to nothing within 6 m of the area edge. Clearing life is unchanged. Play Mode only.
- Checked (Play Mode host, full speed for 60 s, 0 → 214 m): every recycled group came back ahead (distance along the bow, e.g. School_A 20 → −32 → −18 → 8 m). Not checked: whether a moved group lands inside rock at sharp turns (no map check yet), two peers.

## 2026-11-28 — Torpedo joystick model, helm console layout, glass cover on the wire cabinet

- Console layout (scene overrides in `SampleScene`): the four dials scaled to 0.72 in a 2 x 2 block left of the wheel (top: speed "RUL", KURS; bottom: METR, RUL), the two panel bolts at x −0.63 moved to x −0.47; `Lever_SKOR` x 0.80 → 0.23 and `Lever_DIFF` x 1.08 → 0.38, both now flush on the panel (they stood 1.75 cm above it).
- Torpedo joystick: `Helm_Torpedo_Joystick` (from `Assets/Models/Helm/Helm_Joystick.fbx`) at the right end of the panel. Model only: no script, input, collider or network.
- Wire cabinet: closed by `Helm_Wire_Glass_Cover` (`Helm_Wire_Cover.fbx`, 7 cm proud, dark glass front, top, bottom and sides, `UP_wire_cover_glass`); the old cover on the deck (`Wire_Cover_Pivot`) is inactive. The cover has no collider and does not open: the plugs are still grabbed through the glass (opening is an open design question).
- Checked in the Editor (Play Mode host, code path): needles stay on their dials (0.027–0.028 m from the bezel centres); the crosshair picks the right control from 12 standing eye points: speed 48/48, nose 48/48, wheel rim 300/300 (with 12 crouched points added: 94/96, 91/96, 588/600); plug rays reach all plugs 8/8; plugged cables come no closer than 1.5 cm to the glass (cable min z 3.874, glass inner face 3.859); the four state LEDs are never behind the cover's metal from 20 eye points (their letters 64/80, socket badges 72/80); pictures with a forced fault show the lit LED and a red socket badge through the glass; the maintenance card's colour swatches are clear from 33-36 of 40 eye points (the cover hides them only from the cabinet's left); a 20 degree joystick tilt opens no gap at the bellows; no new console errors.
- Not tested: real mouse feel at the moved levers, two players, a build, the cover in a power cut.

## 2026-11-28 — Torpedo screen (design only)

- `Helm_Torpedo_Screen` stands on the top edge of the joystick module, leaning back 15 degrees, showing the READY picture through `UP_torpedo_screen` (emission). LOADING and NO TORPEDO pictures and four animation layers are in `Assets/Models/Helm/Textures/`. No script: nothing on the screen changes in game, and it stays lit in a power cut.
- No code is delivered for the console work: the earlier setup menu (`HelmTorpedoLayoutSetup.cs`) and an unfinished screen script were removed; the scene and import settings keep the result.
- Checked in edit mode: pictures of all three looks on the screen from a standing player's view and from the side. Not tested: Play Mode with the screen, two players, a build.

## 2026-11-28 — Two-way radio on the port table (model only)

- `Assets/Models/TwoWayRadio/TwoWayRadio.fbx` (14,585 tris, 18 meshes): a 1980s set with yoke, rack pulls, speaker louvres, red segment readout, signal meter, toggles, knurled knobs, ivory keypad, a black handset resting in a desk cradle, coiled cord, supply leads and terminal box. Built by `Source~/build_two_way_radio.py` (Blender, background).
- Painted metal (case, grille, yoke, cradle, terminal box) uses the radio's own `Materials/UP_radio_paint` with a baked 2048 atlas (`Textures/T_TwoWayRadio_Paint`, `_Mask` = metallic R / smoothness A), made by `Source~/paint_rust.py` from the cabin paint textures with light rust (4.6 % of the painted texels solid rust). The lit digits use `Materials/UP_radio_led`. Everything else uses cabin `UP_*` materials.
- Scene root `TwoWayRadio` in `SampleScene` stands on the worktop of `Station_two-way-radio` at (-1.6963, 0.7905, -0.482), yaw 270 (face to starboard). Saved in the scene file (16:40, by the parallel session on the user's yes); the later model changes need no scene change.
- No script, sound, light, collider or network. The tutorial speech it is meant for does not exist (MAIN_GDD › Eğitim telsizi).
- Measured in the Editor: lowest point 0.00 mm above the worktop; inside the worktop with 36 mm (back), 169 mm (front), 120 and 77 mm (ends) to spare; meshes overlap only at joints (mounts, cord ends, handset on cradle). Edit-mode pictures from six viewpoints. Not tested: Play Mode, two players, a build.
- Known: the radio's lamps and digits are not in `ShipPower`'s list, so by the code they stay lit in a power cut (rule open). After a model re-import the Editor drew the old instance with two materials swapped on the cradle and leads; rebinding the renderers' meshes and materials cleared it; the data was right.
- Collision: the left-behind box `Interior_Collision/SonarStation` was moved onto the table's new place (floor to table top, x -2.02..-1.096, z -1.07..0.105; saved in the scene). Edit-mode physics: the player capsule stops 0.25 m before the table at five spots, reaches the port wall at the old place, and the box blocks none of 1,055 aim rays to the 40 radio and sonar targets within 2 m. Not walked in Play Mode.

## 2026-11-28 — Torpedo screen redrawn (80s / PS1) and monitor casing

- Replaces the screen look above: 320 x 200 pixel art in separate panels, three looks and four layers (`_Layer_Bay` / `_Layer_Arrow` are gone). The casing is an olive 1980s monitor with three lamp lenses, a unit plate and two knobs (all static).
- Checked in edit mode: the three looks on the screen from a standing player's view, a close-up of the casing and the whole console; the bracket rests 4 mm into the panel's top edge, the casing is clear of it.
- Saved in `SampleScene` at 16:40 on the user's request, together with the user's removal of the wall handset and the two-way radio of the parallel session. Not tested: Play Mode with the screen, two players, a build.

## 2026-11-28 — Cabin dressing and warning lamps (design only)

- Models in `Assets/Models/CabinDecor` (`Source~/build_cabin_decor.py`, Blender background; `make_decor_cards.py`, Pillow, paints the flag, five invented portraits and keepsakes into `Textures/T_CabinDecor_Cards.png`): `Decor_BunkBed` (6,949 tris), `Decor_Lockers` (7,523), `Decor_FirstAid` (1,448), `Decor_AlarmLamp` (1,780), `Decor_FlickerLamp` (1,132). Own materials in `Materials/` (blanket, duffel, cards, lamp glass and glow); the rest are cabin `UP_*`.
- In `SampleScene` (saved): `Decor_BunkBed`, `Decor_Lockers`, `Decor_FirstAid` with a box collider each; `TorpedoAlarmLamps` (five lamps, one `Animator`, controller `Animations/TorpedoAlarm`, bool `Alarm`, off by default); `UnderPressure_Submarine/FlickerLamp_01..03` (own `Animator` each, loops of 15 / 17.5 / 20 s). `ShipPower`'s name lists include the flicker lamps, so a power cut darkens them. No script was added or changed.
- Nothing in the game sets `Alarm` yet: there is no torpedo system.
- Checked: no mesh edge of the new objects crosses cabin geometry; the player capsule walks the aisle at x -0.7 / 0 / 0.7 and stops at each new object; the new colliders block no aim ray to fuse panel, radio and sonar, helm or oxygen controls; both spawns clear. Play Mode (host): each flicker lamp stuttered on its cycle, the alarm stayed dark with `Alarm` false, blinked with it true and went dark again; during a forced power cut no flicker lamp showed light in 1,792 checked frames and all three came back; no new console warnings. Not tested: two players, a build, a real player walking, the alarm during a power cut.

## 2026-11-28 — Cabin decor: seated, weathered, wall pieces (design only)

- Everything on the decor now touches what holds it: flag taped flat on two plain locker doors (their upper louvres, numbers and one hinge removed), snapshots, cards, magnets, heart, tape and lettering on their surfaces, footlockers on the floor. The duffel is a new smooth sea bag leaning on the end post with the name stencilled onto the cloth. Bevel faces now keep their own material.
- Weathering: painted metal of bunk, lockers and first aid box baked per model with light rust (`TwoWayRadio/Source~/paint_rust.py`, now parametrised; radio defaults unchanged) into `Textures/T_Decor_<Model>_Paint/Mask.png`, materials `UP_decor_paint_*`; stained cloth tiles for blanket, duffel and the new `UP_decor_linen`; aged cards.
- Rebuilt triangle counts: `Decor_BunkBed` 13,573 (was 6,949), `Decor_Lockers` 9,846 (was 7,523).
- New wall pieces, no colliders: `Decor_WallRadio` (2,920 tris), `Decor_WallBerth` (2,392), `Decor_WallOxygen` (1,472), atlas `T_CabinDecor_Wall.png` (invented art, painted by `make_decor_cards.py`), material `UP_decor_wall`.
- Checked: in Blender every loose mesh piece of bunk, lockers, first aid, lamps and wall pieces is within 2.5 mm of a seated piece (0 floating; before: 43 on the bunk, 36 on the lockers). In the scene every `Decor_*` root and lamp meets its floor or wall (wall sheets 0.7-2.2 mm off) and no edge goes more than 1.5 mm into another mesh. Pictures from the Editor. Not tested: Play Mode walk, two players, a build.

## 2026-11-28 — Helm sonar map screen (working, scene not saved)
- `Helm_Sonar_Screen` (scene root, `Assets/Models/Helm/Helm_Sonar_Screen.fbx` from `Source~/build_helm_sonar_screen.py`) at (0.6925, 0.987, 4.0674), X 310, on the sloping helm panel between the DIFF lever and the torpedo joystick module: dark module plate, octagonal olive bezel with bolts, sunken domed tube `Screen_Sonar` (material `UP_sonar_screen`, shader `UnderPressure/CRT_Helm_Sonar`), "GAS-1" legend.
- `SonarMapScreen` on that root (minimap = `SubmarineDrive`'s `CanyonMinimap`, screen = `Screen_Sonar`, map material `UP_sonar_map`, shader `UnderPressure/Map_Helm_Sonar`). At start it bakes a height texture from the canyon map's distance field (passages low, walls rise over 11 m to ~20 m rock with noise), builds a 190 x 190 terrain grid, the correct-route ribbon and the sub mark on layer `SonarMap` (8) at y -6000, and a camera rendering them into a 560 x 480 MSAA texture shown by the tube. Range 110 m, bow up, 2 s ping (out in 1 s, echo back in 1 s, afterglow fades), dashed route, station ring.
- Checked in Play Mode (host): picture renders, ping/echo/fade at phases 0.12, 0.30, 0.62, route and walls visible, console 0 errors; player camera far clip 110 m does not reach the rig. Not tested: client peer, a build, power cut, performance on a low-end PC.
- Open (MAIN_GDD ❓): how much route to show, north/bow up, power cut, radar link, ping sound.

## 2026-11-28 — Sonar map screen: user fixes (scene saved 20:16)
- No route line and no station mark (`showStation` false; the route code is gone). The picture fills the whole tube: terrain square ±160 m, camera zoom 0.42, look-ahead 0.07, ping reach 160 m, CRT barrel curve scaled to keep the edges filled, rim darkening 0.3, bloom 0.4.
- Sub mark: top-view hull with tail planes, dark conning tower, yellow dot, and a yellow 5x7 pixel "SUB" tag 21 m above it facing the camera; both drawn without depth test (never hidden by walls).
- Ping every 3.2 s (outward 45 % of the cycle), green front at 0.45 strength (was the near-white hot colour), afterglow 0.9 s, dim lines 0.05.
- `SampleScene` saved with the sonar screen (and every other change that was open in the Editor).
- Waiting: the new canyon map (every path reaches the exit); the screen's terrain follows the map data automatically.

## 2026-11-28 — Sonar map: drawn by the ping, wiped by the echo (scene saved 20:36)
- Cycle 4.39 s: out 1.44 s (map appears behind the front, short flash then steady `_Revealed` 0.5 glow), back 2.2 s (echo ring returns; behind it the map is erased in noise patches, `_WipeWidth` 30 m, `_WipeGrain` 4 m), pause 0.75 s (black tube, only the sub mark, tag and its small glow). `SonarMapScreen.outTime/backTime/pauseTime` replace `period/outwardShare`; `_SonarPing` = (reach, time in cycle, out, back).
- Checked in Play Mode at 0.8 / 1.7 / 2.9 / 4.0 / 5.5 s of the previous 6.2 s cycle (drawn, full, wiping, pause); timings then shortened at the user's request; console 0 errors.

## 2026-11-28 — Periscope mechanic

- Works (single player, Play Mode, host): aiming at the inner periscope slides it down 10 cm and shows "PERİSKOP · E: bak"; E (server confirms first) lowers it to eye height (eyepiece 1.62 m), the body steps to the eyepiece (0.2 m closer than the model's stand point), walking/crouch/body-look stop, the view comes from the outer head (FOV 50°, fixed 22° down tilt) and a short black blink plays; the mouse turns inner periscope + outer head 360° (mouse right = view right, measured), the body circles with it; E or Esc steps away (Esc does not free the cursor there), the periscope rises and keeps its direction.
- One user at a time: another player's E is refused; their label reads "PERİSKOP · DOLU / diğer oyuncu bakıyor" and they see it lowered. A user who disconnects or ends up > 3.5 m away is released by the server. Power cuts are ignored by the periscope.
- Pose: the user's body puts the mask's eyes to the eyecup and both hands on the grips (IK) on every peer; the arms are bent sharply (grips are close to the eyepiece).
- Propeller (`Propeller_Pivot`) spins with the submarine's speed (90°/s per m/s about its shaft); seen aft through the periscope (upper blades above the hull, hub behind the upper rudder).
- Checked: EditMode `UnderPressure.Periscope.Tests` 20/20; Play Mode captures of bow, aft, busy label, side/back pose (`Temp/periscope/`, not committed); hover drop 2.02 → 1.92 m, use 1.62 m; leave restores controller, camera (pos, FOV, near clip) and cursor lock; console: no errors.
- Also checked: real E (from 2.2 m, edge of reach) and Esc key events; walking off after leaving at 180°; a forced power cut while looking (stays in, turns).
- Not tested: two real players (host + client), late join while someone is in the periscope, a client's view of the turn smoothing, the oxygen-burst restart while in use, a build. In a power cut the sea light and outer searchlights dim as everywhere, so the periscope picture darkens; the periscope itself keeps working (user decision: nothing special).

## 2026-11-28 22:23 (UTC+3) — Opening medal and Atlantic chart

The opening shot loads a two-sided Blender medal with seven URP materials. The Atlantic display combines Natural Earth coastlines and depth contours with the existing contacts, a growing solid trace and a dashed projection. Shot durations, voice recordings and subtitle timings retain their existing config values.

- 2026-11-28 22:02 (UTC+3) — Submariner gloves now have longer staggered fingers, flatter palms and a relaxed wrist angle. Updated Unity skin: 84,194 triangles. Close-up in `Source~/Previews/Eldiven.png`.

## 2026-11-28 23:14 (UTC+3) — Project Silent: yellow crosshair, labels above, tutorial outlines, once per launch, skip

- The crosshair turns yellow (with a small pop) on anything usable; the hand icon is gone. The name of what is under it sits above the crosshair in green and grows up out of it (DOTween); red warnings use the same spot. No hint lines under the crosshair any more.
- Tutorial: the objects of the current lesson blink with a white QuickOutline (knobs → keyboard → plugs → fuse door and switches → pumps). It plays once per launch (a restart after the oxygen burst skips it); any player holding Tab for 2 s skips it for both, and faults a lesson forced are repaired first.
- The game is called PROJECT SILENT (title screen, product name). The intro uses Codex's two-sided medal model and the Natural Earth North Atlantic chart.
- Not tested: real Tab hold, client-side skip with two peers, 16:10 intro framing.

## 2026-11-28 23:26 (UTC+3) — Morse chart grouped

The chalk Morse chart on the port wall is four blocks side by side under `Morse_Chalk_Chart/Morse_Groups`: 1-sign (E T), 2-sign (A I M N), 3-sign and 4-sign letters. Alignment on the wall is left to the user (a wall rib crosses the 2-sign block now).

## 2026-11-28 23:36 (UTC+3) — Helm labels, wheel straight-ahead band

Looking at the wheel or the two helm levers shows DİREKSİYON / HIZ KOLU / YÜKSEKLİK KOLU above the crosshair with the same grow-up animation. A faint ivory band on the top of the rim (made at runtime) turns with the wheel and shows when it is straight. Lever labels were not seen on screen (Editor unfocused), only read back.

## 2026-11-28 23:49 (UTC+3) — Wheel grips

The wheel has three ridged rubber grips (Blender model `Helm_Wheel_Grip.fbx`) 120° apart, made at runtime on the rim: dark red at the top when straight, dark mustard at 4 and 8 o'clock; they turn with the wheel. The faint top band is gone; the hub dot stays.

## 2026-11-28 23:55 (UTC+3) — Helm label timeout, label exit animation

The helm labels (DİREKSİYON, HIZ KOLU, YÜKSEKLİK KOLU) disappear after 2 s on the same control and return after looking away. Every crosshair label now leaves by shrinking back into the crosshair (the entrance reversed, 0.24 s).

## 2026-11-29 00:12 (UTC+3) — Exit wheel, volume wheels, Tab skip bars

- Holding E on the aft hatch's wheel turns it (creaking loop) and after 2.5 s closes the game (Editor: stops Play Mode); letting go spins it back.
- Three smaller copies beside the hatch (top to bottom: effects, music, speech) set volume by dragging like the helm wheel; saved per computer; new mixer `Resources/Audio/UP_Mixer` with SFX / Music / Voice groups; every unrouted source goes to SFX.
- Intro: hold Tab, a bar fills at the top right, skip when full. The tutorial skip bar now visibly fills.
- Not tested with real key presses (Editor unfocused); the sounds were not listened to.

## 2026-11-28 — Counter-torpedo: sonar crosshair, helm joystick, waves, sinking

- The American sonar's contact CRT (`Listening_Contact_CRT`, left of the code screen) now shows a bow-up 360° scope (`UnderPressure/CRT_Sonar_Contacts` on a runtime quad): range rings, a 2.4 s sweep, American subs (diamonds) and torpedoes (blinking dots with a wake) that glow when swept, our torpedo's dashed run, a large crosshair (ring = 14 m blast radius) whose brackets close over a target and whose ring fills while reloading, TÜP bar, KORPUS blocks, TEMAS count, blasts, hit flash. Shown only while the sonar is unlocked and powered (the radio presenter's existing on/off).
- The helm TORPEDA joystick works: hold LMB on the grip (view locked), mouse tilts the stick, RMB fires (no zoom while held). One holder at a time; the stick tilt is seen by both. Unlimited torpedoes, 4 s reload. The helm torpedo screen switches READY / LOADING (blinking) / NO TORPEDO (sunk) and goes dark in a power cut.
- Waves are mandatory events (`torpedo-wave`), only while the sonar is live; threats freeze otherwise. 4 hull hits → BATTIK screen → the scene reloads for everyone after 6 s. Torpedo alarm lamps blink while an American torpedo is out. Hull hits shake the hull, stutter the lamps and flash a warning under the crosshair.
- Dev keys (host, debug builds): F12 starts a wave, Shift+F12 a hull hit.
- Not tested: two players, late join mid-wave, the real mouse feel, sounds by ear, a build. The helm screen pictures are static (percentage and count do not change).

- 2026-11-28 (follow-up): waves are American submarines only (1 → 1 → 2); every American torpedo comes from a sub on the scope. Fire with the red PUSK button right of the joystick (aim, left-click; anyone beside the joystick may press it), not right-click. Scope: red torpedoes, larger subs, a ring on each new contact, a red rim arc at the bearing of the last hit (3 s). Subs stop at 95 m.

## 2026-11-28 — New ocean map, compass lamps, sea floor life (branch v0.19-ocean-map, uncommitted)

- Map (`UnderwaterWorldBuilder.Network.cs`, layout in `production/levels/ocean-map/layout.md`): 18 nodes, 25 passages plus the start section; it only runs north; no dead ends. Spine S › C0 › CM1 › CM2 › CN › G, side branches rejoining it in clearings, two outer detours (west room CFW, east room OEX), all merging in CN; no station: from CN one exit corridor narrows (waypoints X1–X3, 25 → 21 → 18 m) under an arch and runs out of the canyon into the open ocean (node G, r 230, centre (0, 1542); no walls, the floor drops 55 m). Everything from CM2 north sits 45 m further south than in the layout file. 9 routes; replayed at Half all reach the ocean in 7.4–8.2 min (deep the same, high with nose-down at arches up to 9.1) with no rock contact.
- Floor: network floor at y −6.5 (was −12), sand coloured, rippled, mounds ±0.5 m; three rock arches (underside y 11) on CM1–CM2, CFW–OW2 and X1–X2 (the layout's two ridges were dropped: a deep hull wedged on them). `SubmarineDriveSettings.minDepth` −8 → −3.6 so the hull clears the sand; replays at −3.6, 0 and +5 (nose down at arches) reach the station on all 9 routes.
- Flora (world group `Flora`, no collision): 82k seagrass blades in 540 combined meadow meshes, 1383 kelp strands in 71 groves (some across the passages), 3015 corals baked into 376 chunk meshes (bamboo, tube, fan; cyan or green glow by vertex alpha, breathing), 275 coral point lights (range 11, no shadows). Seaweed sways and bends away from a fixed hull capsule in the shader (the submarine stays at the world origin).
- Look: water colours ×1.6, world ambient 2.6, searchlights 36 / 58 m aimed 10° down, layered rock beds (shape and tone), PS1 vertex snap 480×270 on everything outside (not the cabin).
- Helm sonar screen: north up (the sub mark turns); the frame has K/G/D/B letters with a lamp each (`SonarCompass`): K green ≤35° off north, D yellow when turned left (turn right), B yellow when turned right (turn left), G red ≥120°, 5° hysteresis, blinking faster the further off; power cut: tube collapses to a line and goes dark, lamps off. The bezel's middle bolts and the "GAS-1" legend are gone.
- Not built yet: the slow surfacing in the ocean and the cutscene at the surface (the end of the game), the tutorial's compass line, the handbook note. Not measured: frame rate with the new flora/lights, two peers.

## 2026-11-29 — Surfacing, detection height, retro levers, solid walls, glow vines (branch v0.19-ocean-map, uncommitted)

- Exit: ~12 m into the open ocean the boat surfaces by itself (controls ignored, nose up, 1.5 m/s ahead, rise ramps to 3.5 m/s) and reaches the surface (+34 m) in ~11 s; `SubmarineDrive.surfaced` + `Surfaced` event fire there. The cutscene is not built.
- Detection height +3.5 m (`DetectionAlert`, server): at once a module breaks (wire fault, else power cut, else sonar code change), +10 s another, +10 s 4–5 torpedoes, then 7–8 every 10 s; `TorpedoVolley(count)` event, no torpedoes exist yet; blinking red HUD warning + beep; below the height it resets. Not during the tutorial hold or surfacing.
- Helm levers: new PS1/retro model (gate rails, notches, colour scale, faceted knobs with orange/yellow caps, printed words in the fuse labels' font, green LCD readouts via `HelmLeverReadout`), hint text under the crosshair for the wheel and both levers.
- Canyon: a continuous layered canyon side rises behind the wall rocks to a ~21 m plateau (in the seabed tiles), the back rock rows are gone, rocks render two-sided; start section has the same sides. Glow vines (amber, twinkling) with 145 breathing/blinking lights; fish schools every ~35–55 m, passage jellyfish and big fish, two big fish groups that travel with the boat and cross in front.

## 2026-11-29 — Crew handbook cover (branch v0.19-ocean-map, uncommitted)
- The manual shelf holds a closed olive linen handbook (`Assets/Models/CrewManual/Decor_CrewManual.prefab`) with the illustrated cover (title CREW HANDBOOK / SUBMARINE OPERATIONS MANUAL, flag, submarine in waves, iron corners, red RESTRICTED banner) and a titled spine. The cover swings on `Cover_Hinge` (local Z 0 → 180); the first page (`Page_Content`) is blank. The old open book (`Operating_Manual` in the submarine model) is hidden in the scene, not deleted.
- Not built yet: the handbook's pages and opening it in play (programmers).

## 2026-11-29 01:44 (UTC+3) — v0.21-merge: torpedo + ocean map/handbook merged; wheels and voices

- Merged v0.19-sonar-torpedo (counter-torpedo) and v0.20-ocean-map-handbook (new map, compass, detection warning, crew handbook) on top of v0.18-merge; v0.20's helm hint lines are not shown (labels only).
- Volume wheels sit around the hatch wheel and open counter-clockwise; the exit wheel turns while the left mouse button is held, with a bar under the crosshair.
- Tutorial radio uses the team's recorded Russian lines (converted from Opus to WAV; continuation parts joined). Torpedo voice lines are in `Assets/Audio/Torpedo/Voice/`, unused yet.

## 2026-11-29 02:21 (UTC+3) — Event spacing, torpedo rate, brief warnings

- No mandatory event starts while another is running (power out, wire fault, torpedo wave); after it ends a random 40–50 s calm (about 45 s on average; was 15–35, then 60–75, user 2026-11-29), plus the old 60 s between starts. Detection-height module breaks (`DetectionAlert`) also wait for the gate now (event id `detection`); the wrong-wire short circuit still cuts the power at once. Each event's own timer is unchanged.
- The American submarine fires every 45 s (was 30).
- The red top-of-screen warning shows once for 2 s with one quiet beep per new stage.

## 2026-11-29 02:39 (UTC+3) — Hidden event autopilot, joystick, fire button, voices and subtitles

- While a mandatory event runs the sub is quietly steered toward the nearest passage (≤ 4 °/s extra turn; wheel and lean do not show it); manual again when it ends.
- Torpedo joystick works like the wheel (view free, crosshair point drives the tilt); fire button twice as big, mirrored with the stick on a wider plate.
- Intro voice normalised to the radio lines' loudness; tutorial subtitles are the user's texts, paged by sentence; torpedo warning shows once per detection, not every volley.

## 2026-11-29 03:12 (UTC+3) — v0.22: wheel-turning autopilot, subtitle timing

- During a mandatory event the helm turns the wheel itself (≤ 30 °/s, ≤ 70°) toward a point 22 m ahead on the nearest passage; grabbing the wheel switches it off until the event ends; afterwards the wheel eases back to the middle.
- Tutorial subtitle pages change at pauses found in each recording (setup menu).

## 2026-11-29 03:13 — Crew handbook opens and turns pages (branch v0.21-merge, uncommitted)

- Replaces the "not built yet" line of the 2026-11-29 cover section. Crosshair on the book + E opens/closes it; faded red arrows (crosshair + left click) turn pages with a bending leaf (a timed shape, not a physics simulation). The book keeps its page when closed.
- 6 pages: page 1 = DİREKSİYON with a 40-frame in-game animation of the helm wheel; pages 2–6 blank.
- Local only: the other player sees nothing change (open question in the GDD).
- Authoring: `Assets/Models/CrewManual/Source~/pages.json` + GIFs in `gifs/` → `paint_handbook_pages.py` → `BuildCrewManual.Build`.
- Checked: EditMode 259/259 (5 handbook tests); Play Mode (host) with a script: aim at closed/open book and both arrows, open, turn forward and back, close, pictures from the player's eye. Not checked: real E key and mouse clicks by a player, two peers, a build, frame rate. No page-turn sound. In the dark tutorial cabin the pages are barely readable.
- This machine: 24 `.meta` files were already modified before this task, many with new asset ids (wheel grips, hatch-wheel sounds, torpedo voices and intro art lose their links here).

## 2026-11-29 03:24 — App icon and boot splash (branch v0.21-merge, uncommitted)
- `Assets/Art/Branding/AppIcon.png` is the default app icon; `Splash.png` (studio logo, icon, PROJECT SILENT) is the only splash logo, 3 s, static, black background, Unity logo off.
- Rebuild both pictures with `python production/icon-refs/make_splash.py` (sources `ikon_v1.png`, `solark_studio.png`).
- Checked in a Windows build (Succeeded, 0 errors, 75 warnings, ~17 min): exe/window icon and the splash appear, no Unity logo. Not checked: the intro after the splash, two peers. The build was made with this machine's changed `.meta` ids, so it is not a release candidate.

## 2026-11-29 03:07 (UTC+3) — Recorded cabin sound (PS1 pack)
- 30 recorded clips in `Assets/Audio/PS1` drive the cabin ambience, hull stress, footsteps and the oxygen station; all numbers in `Resources/Audio/UP_CabinSound` (`CabinSoundConfig`), rebuilt by *Under Pressure/Setup/Cabin Sound*.
- Ambience (`CabinAmbience`, made by the local player, scene-scoped so a restart resets it): deep drone (2D) and water bed (3D at the forward glass) always on, ducked by Morse, the oxygen siren and before a big hull sound; a power cut dips them, leaves 1.5–2 s of silence and plays one long groan.
- Hull stress: 18 sounds (drip off), each on its own interval with per-run caps for the rare big ones; calm first 45 s, denser after 240 s and while a mandatory event runs; only short sounds while the oxygen siren sounds. The server decides and sends each pick through `SubmarineDrive.RpcHullSound`, so both players hear the same sound at the same spot; the beds are local. While the tutorial holds the events no hull sound plays and the run clock (calm phase, caps, 240 s) does not count.
- Footsteps (`PlayerFootsteps`, added by `PlayerAvatar`): one per 0.75 m (0.55 crouched), own 2D, the other player's 3D from their synced movement.
- Oxygen: recorded grab / push / return / release hiss / strain / explosion layered with the synth; faint leak loops from 50 %, gauge ticks from 70 %. Without the config asset the old synth sounds play alone.
- Tested on the host only (Play Mode, Unity CLI). Not tested: two players, late join, a build, listening by ear.

## 2026-11-29 03:33 (UTC+3) — Pack levelled, fuse door creak
- Every PS1 clip except the oxygen explosion is levelled at first use (`PackClips`: loudest-50 ms RMS target, peak ceiling) and the config volumes are now a mix against the game's own sounds (~-8 dB): steps walk ≈ -12 dB, big hull sounds -12…-17, ticks -22…-30, beds ≈ -25 dB. All pack clips are Decompress On Load (the beds too).
- The fuse panel door plays a recorded hinge creak (open: dorsal hatch creak pitched up; close: strap creak) with the synth latch under it.
- Not judged by ear; host only.

## 2026-11-29 03:45 (UTC+3) — Recorded hull sounds on events
- `HullFeelAudio` layers the pack's thud / strain / pipe knock / rivet pop on rock hits, a looping metal screech while grinding (with a hit on the first touch), thud + rivet + steam + swell on torpedo hits and boom + groan + screech on sinking, over the old synth sounds. Random hull sounds come about twice as often (`intervalScale` 0.55).
- Not tested in a real collision or with two players; not judged by ear.

## 2026-11-29 04:10 (UTC+3) — Three-letter Morse words

The American sonar's code words are DAL (first), YOL, BOT, SIS, KUM, BUZ.

## 2026-11-29 05:28 (UTC+3) — Tutorial: torpedo, helm, exit lessons

- Lessons: Radio → Morse → Torpedo → Helm → Wires → Fuse → Oxygen → Exit/volume → ending.
- Torpedo: one forced wave; American torpedoes hit without damage during the tutorial; ends when the wave is over (sub destroyed). Helm: ends at 45° wheel. Exit: info only.
- New recordings have the same radio burst at start and end as the others and are levelled to −16 LUFS; subtitle pages are timed to their pauses.

## 2026-11-29 06:52 (UTC+3) — Helm lock, threats with sonar down, danger markers, torpedo load bar, paper map

- Helm wheel shows "DÜMEN"; locked (no grab, holder dropped, no autopilot) while the helm wires are faulted.
- Once the sonar has opened once, American waves start and torpedoes keep coming while the sonar is locked or the power is out.
- Torpedo screen LOADING fills from 0 % with the real load (21 pictures); a short clack + beep when ready.
- "!" markers on the local HUD over the part that needs the crew (torpedo yellow/red by distance, wire cabinet, fuse box, radio, oxygen; tutorial lesson places); edge-clamped off screen.
- Handbook opens and closes with left click. Morse word gap 36 units.
- Paper lidar map with the shortest route on the wall left of the first aid kit.
- Not tested: markers for a client peer, the loaded sound by ear.

## 2026-11-29 08:23 (UTC+3) — Main menu

- The game starts in `MainMenu` (build index 0): living key art, Soviet dossier styling, OYNA / AYARLAR / EMEĞİ GEÇENLER / ÇIKIŞ, boot animation, shared mouse/keyboard/gamepad selection, procedural UI sounds + ambient bed.
- OYNA dives into the sub's windows, loads the cabin, the intro plays (every time), then the game hosts.
- Settings: sound (master + the three wheel channels), display (window mode, resolution with 15 s keep/revert, vsync, frame cap, quality, brightness), play (sensitivity, invert Y, FOV, shake, subtitle size, danger markers, reduced motion), saved in PlayerPrefs.
- Exit wheel, sinking and oxygen burst return to the menu with a reason line; a client whose host leaves goes to the menu; a Steam invite accepted on the menu loads the cabin and joins.
- Not tested: two real players, gamepad by hand, display changes in a build.

## 2026-11-29 09:01 (UTC+3) — Crew buttons, dimmer cabin

- Full-power cabin lighting is 80 % of the scene values.
- Two push buttons on the aft door (DAVET ET / OYUNA KATIL) open themed lists: invite online Steam friends; join a friend who is playing in a joinable room. F2 opens the invite list too.
- Not tested with a real friend.
## 2026-11-29 06:37 — Talking R-48 radio; handbook pages 2–16 (branch v0.22-autopilot-wheel, uncommitted)

- The tutorial voice plays from the R-48 on the table (speaker grille). Its red display shows a running voice wire instead of 156.800 (flat when silent); the radio swells (pulse 0.018, observed up to about 1.2 %) from under the middle of its case and trembles up to 1.2 mm along the table while it talks, and returns to rest.
- Fixed with it: skipping the tutorial now stops the voice line that was playing (`Cut` did not stop it before).
- Stand-in cube `Tutorial_Radio` and its material removed. The open scene already had the cube deleted but unsaved when the task started; that deletion was saved with this change.
- Handbook: 16 pages, all with an in-game animation (`CaptureHandbook.cs` → `make_handbook_gifs.py` → `paint_handbook_pages.py` → `BuildCrewManual.BuildPages`; steering keeps `CaptureSteering.cs`). Several shots are posed for the picture rather than played: levers, compass heading, contact-screen crosshair, oxygen pressure and pumps (dev partner), periscope yaw, handwheels, and the movement page (a moving camera).
- About 31 MB of page textures in the repo; all pages load with the handbook config.
- Checked: EditMode 264/264; Play Mode host with scripts: tutorial voice at the grille, wire and scale moving with it, rest after skip, all 8 spreads opened and turned, 0 console errors. NOT tested: a player's own E key and clicks, listening by ear, two players, late join, a build, frame rate / memory with the new pages, the pages in the dark tutorial cabin (open question).
- Still not spoken by the radio: the compass line (team's recording).
## 2026-11-29 05:08 (UTC+3) — Victory finale "Güvenli sular"
- When the boat surfaces at the exit (`SubmarineDrive.surfaced`), every peer plays a 26 s in-engine finale in the opening's style (`OutroDirector` on scene object `Outro`, config `Assets/Settings/Gameplay/OutroConfig.asset`, rebuilt by *Under Pressure/Setup/Outro*): the water line at a leaden dawn (wave-mesh sea and dawn sky shaders, runoff and spray), the strap and buckle on the American sonar (DOF), the two stand-in comrades while the opening's handler speaks twice on the radio, the boat on an empty sea, then the black PROJECT SILENT card, which stays on screen (no menu yet; quit by closing the window).
- The run ends with it: the server holds forced events and stops the oxygen and torpedo stations (no restart); each peer's input, HUD, other cameras, player bodies and game effect sounds (mixer `SfxVolume` −80) are put away; Tab-hold / Space / Enter / Esc skip to the card.
- Radio lines recorded (2026-11-29): WIN_00 at 10.8 s and WIN_01 at 14.0 s, each subtitle shown for its clip's length.
- Tested on the host in Play Mode (real surfacing trigger, frames captured, card held 90 s). Not tested: two players, late join, a build, listening by ear.

## 2026-11-29 06:11 (UTC+3) — Finale: water on the lens
- Shot 1 of the finale opens with a hard cut (no grey fade). Its picture is shown through a lens-water shader: spray drops that refract the image, the second wave as a sheet over the lens that drains, drops running off before the drip. Host only, Play Mode frames; not tested with two players or in a build.

## 2026-11-29 08:19 (UTC+3) — Defeat ending "Sessizlik"
- Losing the run (oxygen cylinders burst, or the fourth torpedo hit) plays a ~28 s in-engine defeat on every peer after the game's own ~1 s blast: the cabin's last moment (lamps out, red alarm, steam and sparks from the cylinders, same for both causes), the boat sinking in the canyon, the U.S. tracking screen losing the contact, the dark radio with the handler's three unanswered calls (subtitles only until VO_14–16 are recorded), then the PROJECT SILENT card, which stays. The old red OKSİJEN BİTTİ / BATTIK screens and the 6 s restart no longer appear (the defeat stops the stations before they would).
- Both endings share `EndingRun` (ending the run on the server, putting the game away locally, restoring on unload). Dev key F3 (host, Editor / dev builds) loses the run with four hull hits.
- Tested on the host in Play Mode via hull hits; not tested: an actual oxygen burst in play, two players, a build, by ear.

## 2026-11-29 09:35 (UTC+3) — v0.28-merge: handbook + endings merged with the main menu

- Talking R-48 radio, 16-page handbook, jam presentation (v0.26) and the victory / defeat ending films (v0.27) are in, together with the main menu and crew terminal.
- An ending film's final card hands over to the main menu after ~6 s (or a key) for both players, with the reason line.

## 2026-11-29 10:31 (UTC+3) — Main menu music
- The main menu plays the team's theme (`Assets/Audio/Menu/menu_theme.wav`, 67.5 s stereo, Vorbis q0.7, streaming) through `MenuAudio` on the Music channel: starts at 3.3 s (skips the silent head) with the bed's 2 s fade-in, volume 0.85; the ambient bed runs under it at 60 %; after the track's own fade-out it restarts after 2.5 s; ducks with dialogs; on OYNA a low-pass sweep to 500 Hz and a fade out with the dive. Tunables in `MainMenuConfig` (music, musicVolume, musicStart, musicGap, bedUnderMusic).
- Checked in Play Mode (menu scene): playing on the Music mixer group at 0.85, loop restart seen, OYNA → cabin loads with the music gone, 0 console errors. Not checked: listening by ear, the duck and the mid-dive fade values, a build.

## 2026-11-29 10:44 (UTC+3) — In-game music
- `GameMusic` (Assets/Scripts/Audio) plays the team's "Sovyet Chill Edit 1" through the run on the Music channel at 0.30, made by the local player next to `CabinAmbience` (`PlayerAvatar.OnStartLocalPlayer`). Held (silent) while `IntroDirector.Active` (new static), `OutroDirector.Playing`, `DefeatDirector.Pending` or `EndingRun.Any`; fade in 6 s (squared curve), out 2.5 s. Config `Resources/Audio/UP_GameMusic.asset` (`GameMusicConfig`).
- Loop: source analysed offline (132 BPM, the 96-beat section repeats); the head `game_theme_intro.wav` (0–6.776 s, 298 834 samples) plays once, then `game_theme_loop.wav` (6.776–72.236 s = 144 beats, 65.455 s; the last beat equal-power crossfaded into the beat before the loop start, seam aligned −4.67 ms by cross-correlation) is `PlayScheduled` right after it on the DSP clock and loops (Vorbis q0.7, compressed in memory). Seam band difference 0.38 vs 0.61 for ordinary neighbouring windows inside the track.
- Checked in Play Mode (host, from the menu): silent through the opening; head → loop handover without a gap; loop wrap at 65.45 s with no drift; victory film → volume 0; 0 console errors. Not checked: by ear, the defeat film path, a client peer, a build.

## 2026-11-29: tutorial invite lesson
- The tutorial has 9 lessons; the last one (after the exit valves) plays INV_00 and points at the green EKİP button on the aft door: spotlight, blinking outline on its parts, the cap pulses brighter. Info only: the tutorial ends when the line ends. The button (and F2) open the crew terminal at any time.
- Not tested: outline blink in the real game view, two players over Steam.

## 2026-11-29: ending radio lines recorded
- Victory finale plays WIN_00 (10.80–12.87 s) and WIN_01 (14.00–16.60 s); the defeat plays LOS_00 (19.80–21.73 s), LOS_01 (22.00–23.96 s), LOS_02 (24.40–25.84 s). Subtitles start with each clip and fade after it (the windows follow the real clip lengths).
- Not tested: two players, a real build.

## 2026-11-29: tutorial starts alone, invite lesson first
- The tutorial starts ~3 s after the first player is in the cabin (it used to wait for two, so a lone host's release build never started it). Lesson 1 is the invite (green EKİP button); it holds until the second player is aboard, and skipping is refused meanwhile (red "İKİNCİ OYUNCU BEKLENİYOR" bottom right).
- Not tested: a real Steam friend joining mid-lesson, a fresh build.

## 2026-11-29: window (portal) culling
- From inside the cabin, outside-world objects that cannot be seen through the bow glass are not drawn (MeshRenderers set to shadows-only, flora patches skipped); about 40–70 % of the 1851 outside renderers from the middle and back of the cabin. Switches itself off for the periscope, the intro and the ending films. Local only (each peer for its own camera).
- Not tested: two peers at once, a build; frame-time gain not measured reliably (Editor).

## 2026-12-07: new submarine (SubmarineV2), first 3D pass — test scene only
- `Assets/Scenes/SubmarineV2_Test.unity` (not in the build, jam scene untouched): `SubmarineV2 › Rooms` holds `PF_SubV2_Hull` (hull model + box colliders: floor, ceiling, side walls, bow, stern, bulkheads around 1.3 × 2.08 m hatches), `PF_SubV2_Exterior`, and one prefab per room `PF_SubV2_Room01_Kaptan` … `Room06_Motor_Aku` (model + one box per station + one warm point light under each ceiling lamp). Prefabs in `Assets/Prefabs/SubmarineV2/`, models in `Assets/Models/SubmarineV2/` (25 shared URP Lit materials, point-filtered textures).
- Look: global `PS1_Volume` uses the jam's `Settings/SampleSceneProfile.asset` (pixelation, bloom, vignette); jam fog; jam ambient at 0.55. The pixelation shows in the Game view (a single-camera capture skips it).
- Measured on the colliders with the player capsule: every room reachable from the helm to the stern, narrowest walkway 1.50 m, every wall station has ≥1.48 m clear in front.
- Stations are models only (no scripts). Moving parts (levers, wheels, pump arms, lids, knife switches, yoke, fan blades) are not static.
- Not done: jam station scripts not on the new rooms; bow window shows the sky (no underwater environment in this scene); no Play Mode test with a player.
- Interior design pass 2 (2026-12-07 15:40): every room has static set dressing (61 items from `production/submarine-v2/IC_TASARIM_PLANI.md`: crew belongings, US papers with Soviet notes, pipe tags in all rooms, warning plates, mats, tools, oil drum, crate, cable drum). Model only, no scripts, no new lights (berth lamps are emissive). Floor items with a box collider: `PR02_SpareCrate`, `PR04_CableDrum`, `PR06_OilDrum`. Walk check after it: same 1.50 m narrowest walkway; the 0.7 m strip against the stern wall behind the diesel is now 1.00 m wide (oil drum), the aft pump's front stays clear.

## 2026-12-08: SubmarineV2 rebuild to the jam look, started (test scene only)
- `SubmarineV2_Test.unity` has water only: `Outside_Water` marine snow, `Env_SubExterior` at the new bow (searchlights, bubbles), `Cabin_Look_Volume`, underwater skybox. The jam map (`Env_UnderwaterWorld`, `Env_SeabedAtmosphere`) was taken out on 2026-12-08 23:25 (user: no map until map design).
- The jam stations are the stations now, copied from SampleScene's demo submarine into the room prefabs as `Jam_*` children (renderers only, no scripts, names and pivots as in the jam): Kaptan `Jam_Station_Helm` + `Jam_Helm_Levers` + `Jam_Helm_Sonar_Screen` (in the bow dome) and `Jam_Station_Periscope`; Radar `Jam_Station_Soviet_Listening`; Yatakhane `Jam_Oxygen_Station`; Elektrik `Jam_Station_Fuse_Box`, `Jam_Helm_Wire_Cabinet`, `Jam_Helm_Wire_Glass_Cover`; Torpido `Jam_Helm_Torpedo_Joystick` (with its fire button) on a console cut from the jam helm console. Each has a box collider. Not wired to code yet.
- The bow is an 8-panel steel-ribbed glass dome (`SM_DomeGlass` uses the demo window material); the walkable floor ends at the helm console.
- Room shells, the other stations and the dressing are still the first-pass models.

## 2026-12-08: SubmarineV2 Phase A finished (test scene only, branch v0.34-mby_openToWork)
- The whole boat is in the jam look, bow to stern: jam-style room shells, frames, pipe runs, ceiling lamps, hatches, alarm and flicker lamps, a talk tube station in every room, and a fire station (`PF_SubV2_FireStation`: extinguisher, hull wrench) on the starboard lining of every room.
- Every demo-boat piece is on the new boat as a model (`Jam_*` children, renderers only, no scripts; list and counts in `production/submarine-v2/TASIMA_SAYIMI.md`). Kaptan has an oval helm desk swept around the helmsman with the jam helm instruments bent onto it and the jam wire cabinet in its centre bay (the Elektrik copy is gone; jam lockers stand there instead).
- The non-jam stations are modelled in the jam look from the GDD mechanics: autopilot, noise meter dial, fault board, map table, mine sonar, fans + switch, torpedo rack/crane/tray/tube/aim panel, fuel panel, battery panel, diesel with three hand pumps, hanging heat gauge and rhythm lamp, stern drain pump, shaft gland. Moving parts are `*_Pivot` objects; the names code should look for are in `production/submarine-v2/JAM_ISTASYON_ESLEME.md`.
- No mechanic of the new boat is coded yet (all models). Walk check on the colliders: stern reached, narrowest walkway 1.40 m, no tight hatch, every station ≥ 1.25 m clear in front.

## 2026-12-08: 4-player network and main-menu lobby (branch v0.35-turan_dortOyuncuLobi)
- The network manager (`Assets/Prefabs/Network/UPNetwork.prefab`) lives in the main menu and carries over; up to 4 players. OYNA hosts a lobby (Steam lobby when Steam is up, else KCP); a Steam invite on the menu joins the lobby, during a game it goes back to the menu and joins.
- Lobby page (MÜRETTEBAT): names, ping (bars + ms), host tag, HAZIR stamp, empty slots, mini chat (server-sanitized, rate-limited, last 30 lines for joiners), AYRIL / AYARLAR / DAVET ET / HAZIR or DALIŞ BAŞLAT. Host starts when everyone is ready → 3 s countdown (cancelled by the host or by any crew change) → dive → `SubmarineV2_Test` loads for everyone; players spawn on `Spawn_0…3` in the Yatakhane. Late joiners load the boat and take the lowest free slot.
- Menu sub-pages (Settings, Credits, Lobby) have a top-left “‹ GERİ” button (mouse; Esc / B do the same).
- Playing `SubmarineV2_Test` directly in the Editor still hosts alone. The jam scene (`SampleScene`) is out of the build (kept, disabled) and untouched.
- **The dive crashed the Editor on its first run (2026-12-08 16:20, native crash in Unity's GPU Resident Drawer job while SubmarineV2_Test loaded); twice; direct Play of the boat does not crash. The scene change is now a synchronous LoadScene after the dive animation; not yet re-tested.**
- Tested alone in the Editor only. Not tested: several instances, late join, host leave, real Steam with 4 accounts. No in-game chat, no voice yet.

## 2026-12-08: lobby operation picker (branch v0.35-turan_dortOyuncuLobi)
- The lobby has an operation folder at the bottom right: KAÇIŞ / AV / BUZ ALTI tabs, codename and briefing. Only the host picks (click/Enter, Q/E · LB/RB); a change clears every ready and stops the countdown. AV is locked until KAÇIŞ is finished, BUZ ALTI until AV; finished ones show a tick and a ВЫПОЛНЕНО stamp and ask before a replay.
- Progress is a per-computer count (PlayerPrefs); the host's count draws the locks; a finish is sent to every crew member's save. Operations cannot be won yet: Editor menu *Under Pressure/Dev/Operasyon İlerlemesi* or F11 (host, in game, Editor/dev builds) marks the running one finished.
- All three load SubmarineV2_Test until their maps exist. Not yet Play-tested.
- 19:05: the folder is now the large dossier (LOBBY_SPEC §14): 780×900 manila file pinned bottom-right with a typed sheet (file no., date, secrecy, name, codename, goal, clipped recon photo + caption, mission, three threats, the commander's handwritten note, ВЫПОЛНЕНО stamp; locked = redaction bars, black photo cover with ЗАСЕКРЕЧЕНО, lock reason). The photo is a runtime sepia crop of the key art unless `MainMenuConfig.operationPhotos[i]` is set. Page-swap, photo slap, typewriter header, note write and stamp motion with reduced-motion versions. Compiles; not Play-tested. Below 16:9 it overlaps the crew card; it covers the sail-window countdown glow.

## 2026-12-08: SubmarineV2 Phase A second pass (test scene only, branch v0.34-mby_openToWork)
- Supersedes parts of the entry above. Kaptan: the helm desk runs wall to wall (the glass dome is closed off) and the jam wire cabinet is back in Elektrik; the map table carries a raised 3D sea-floor model under the glass with seven red mines (`ST02_MapTable_Mine_00..06`) and a brass boat token (`ST02_MapTable_SubMarker`), fixed models for now.
- Lights: every room has one ceiling main lamp (spot, intensity 22, range 9) plus small caged lamps only at the helm, the torpedo tube and the stern (`Light_LampAux_*` point lights); a light switch (`PF_SubV2_LightSwitch`, child `LightSwitch`, moving part `LightSwitch_Lever_Pivot`) in every room; four jam alarm lamps per room flat on the bulkheads (`Jam_TorpedoAlarm_<rr>_AftPort/AftStbd/ForePort/ForeStbd`, with their `Light`); two jam O2 siren units on the diesel gauge box (`Jam_DieselSiren_Stbd/Port`).
- Talk tubes tee off the cream main pipe (`TT_TalkTube_Tee`), mouth at 1.60 m, no number plate; placed clear of work-station fronts and the 1.4 m walkway.
- Radar: the props rack `PR02_RackPort` moved clear of the jam listening desk (they intersected); now at Blender (1.62, 13.10), turned −90°; the jam Morse chalk table is on the Radar blackboard. Yatakhane: two bunk beds (4 berths), lockers, the radio on a wall shelf (`ST_Y_RadioShelf`), no manual desk (see the 2026-12-15 entry). Torpido: rack, lever-controlled crane (`ST13_CraneControl_*_Lever_Pivot`), tray with hydraulic ram valve (`ST13_Tray_RamValve_Wheel_Pivot`), starboard angled tube (`EXT13_Tube_Muzzle` outside), counter-torpedo scope screen over the jam console (`ST20_CounterScope_Screen`).
- Loose low props (drums, rag bins, oil cans, kettle, lantern, crate) removed. Still no mechanic coded. Walk check: stern reached, narrowest walkway 1.40 m, every wall station ≥ 1.2 m clear, dome unreachable.
- Wall pieces per room (lining side, Unity z): fire station / talk tube / light switch — Kaptan stbd 15.00 / stbd 16.00 / stbd 14.55; Radar port 8.30 / stbd 12.45 / stbd 9.00; Yatakhane port 3.98 / stbd 6.10 / stbd 5.70; Elektrik stbd −3.40 / stbd −2.75 / stbd −3.05; Torpido stbd −4.90 / stbd −7.00 / port −11.65; Motor stbd −14.45 / stbd −17.85 / port −14.50 (fire stations are no longer all on the starboard lining).
- Known, left for Phase B: Elektrik, the jam wire cabinet's open floor cover (`Wire_Cover`) runs 0.16 m under the cabinet plinth at its hinge edge.
- 2026-12-15 Yatakhane Phase B (`PF_SubV2_Room03_Yatakhane`, 99.6k tris, 729 → 456 drawn renderers): two US racks `DEC_Y_BunkP/S` (x ±1.10–1.99, z 1.45–3.50) replace both jam bunks and `Bunk2Kit` (FBX deleted); handbook (`Jam_Decor_CrewManual`) on the ledge `DEC_Y_BunkS_Ledge` (centre y 1.24); invite button and volume wheels on one panel on the fore bulkhead (centres y 1.335 / 1.045); `ST09_FanSwitch` is a rotary switch (`ST09_FanSwitch_Lever_Pivot`, 90°; `_Pilot_Lens`) at z 5.325; fans have `ST09_Fan{0,1}_Rotor_Pivot` and paper strips `ST09_Fan{0,1}_Telltale_Pivot_{0,1}`; radio shelf top y 1.11, the radio now faces the room; ceiling ducts, EAB line, oxygen mat. `Jam_Operating_Manual` is inactive. Nothing here is wired to code except the fire station.
- 2026-12-08 20:40: no Turkish on the SubmarineV2 copies' fixed labels (pipeline step `SubV2_EnglishText.cs`, after LightSwitches, before WalkCheck). Helm levers: scale words STOP / SLOW / HALF / FULL and DIVE / LEVEL / RISE, names SPEED and DEPTH, Russian tapes СКОРОСТЬ / ГЛУБИНА beside them; the lever LCDs (`Readout_SKOR/DIFF`) and the captain's sonar compass letters (`Compass_Letter_*`) had lost their TextMeshPro in the copy and have it again. Captain's room wall: English copies of the controls poster (CONTROLS / INTERACT / ZOOM / CROUCH / SPRINT) and the canyon map (CANYON SCAN, EXIT, HERE, ROCK / OPEN WATER / ROUTE, N) with УПРАВЛЕНИЕ / КАРТА tapes. Radar keyboard DEL / ENT. Yatakhane crew button CREW (+ ЭКИПАЖ tape). Elektrik fuse note Green / Blue / Orange / Purple = Z / S / A / F; wire colour letters R / G / B / Y (LED plates and the handwritten notes). The Turkish label meshes are still in the models, renderer off, names unchanged. Still Turkish because code writes them (listed in `production/submarine-v2/EKIP_YAPILACAKLAR.md`): the lever LCDs in play (DAL/ÇIK/DÜZ, DUR/YAVAŞ/YARIM/TAM), the sonar screen's direction words and status line, the radio direction buttons and compass letters K/D/G/B (kept with the code words they pair with), the Morse words, and the HUD/crosshair texts.
- 2026-12-08 23:25: SubmarineV2 draw cost cut (pipeline step `SubV2_Perf.cs`, after EnglishText, before WalkCheck). In every `PF_SubV2_*` prefab the still parts of the room/hull model and the `Jam_Decor_*` copies are merged per material into `MERGED_<prefab>/<material>` (meshes in `Assets/Models/SubmarineV2/Merged/`); the originals keep their names and colliders with the renderer off (list in `Merged/<prefab>_merged_parts.txt`, re-enabled on a re-run). Not merged: anything under a `*_Pivot`, names with Button/Knob/Switch/Handle/Lever/Valve/Wheel/Door/Hatch/Cover/Screen/Display/Lamp/Glow/Light/Lens/Needle/Glass/Water/Mine/Marker, the jam station copies (`Jam_Station*`, `Jam_Helm*`, `Jam_Oxygen*`, ...: code names), TMP, tapes, nested prefabs (merged in their own prefab). Parts under 0.2 m cast no shadow. Scene SubmarineV2 root: enabled draws 3119 → 2063, shadow casters 2977 → 531 (with the map gone: −1851 renderers, −410 lights, −83 particle systems). Lights unchanged (40, 7 shadowed spots). Walk check unchanged (walkway 1.40 m, stations 1.25 m). A part that later gets a mechanic must come out of the merge (rename it to a skip word or add its name to the script).

## 2026-12-08: proximity voice chat (branch v0.36-turan_yakinSesliSohbet)
- In the lobby and in the game players talk through their microphone (lobby: flat, no distance or echo; game: from the head). V held = push to talk (default); Ayarlar › SES › MİKROFON MODU can switch to open mic (sent while the voice is over AÇIK MİKROFON EŞİĞİ, 0.35 s release).
- Steam running: Steam voice (Opus; the microphone is chosen by Steam/the system, the game cannot pick it). Steam off (`-nosteam`, local tests): Unity microphone (MİKROFON row) + 16 kHz IMA-ADPCM (~65 kbps).
- The voice comes from the speaker's head: custom fade (🧪 full to 1.5 m, faint at ~12 m, silent at 18 m), 110 Hz high-pass, short steel reverb. No extra muffling between rooms (user decision). Level: SESLİ SOHBET slider (code multiplier on the Master group; mixer untouched).
- Speaking marker bottom left (names from the lobby roster; own name in orange while the mic is open). Settings SES tab has a mic test bar with the threshold mark.
- Noise meter hook: `VoiceInput.LocalVoiceLevel` / `IsTransmitting`; not wired to anything (❓ AÇIK).
- Levels (2026-12-08 evening): every voice level slider is 50 % = ×1, 100 % = ×3 (SESLİ SOHBET incoming, MİKROFON SESİ outgoing — sent with the voice and applied by each listener). Lobby roster: per-player level line under each other member's name (mouse drag / wheel, saved by name, also used in the game), talk mark + green name while they speak.
- In-game settings: Esc in the dive opens a settings window with the same rows as the main menu (window mode / resolution only in the main menu); the game does not pause; movement, look and stations are blocked while open. Needs the main menu to have run (a scene started alone in the Editor: Esc only frees the cursor).
- Lobby DAVET ET opens the in-game invite terminal (Steam friend list, works without the Steam overlay).
- Lobby protocol 3 (older builds are refused).
- Compiles (dotnet build of Assembly-CSharp, 0 errors). NOT tested: two instances talking, real Steam voice on two PCs (which mic Steam uses is unknown), late join while someone talks.

## 2026-12-11: SubmarineV2 Phase B, captain's room macro pass (test scene only, branch v0.38-mby_kaptanPhaseB, uncommitted)
- Supersedes the Kaptan parts above. Helm desk is a sharp U (straight front z 21.40–21.87, straight wings), no gap under it; the jam helm instruments sit flat on it (wheel at x 0); colliders `COL_HelmDesk › _Front/_WingPort/_WingStbd`.
- New/moved models (no code wired): autopilot panel `ST04_Autopilot` on the starboard wing top with a lit "20" SECONDS counter screen (counts down the 20 s working time) (material `UP_led_counter`), ON/HOT lamps, heat needle, engage lever; mine table `ST02_MapTable` in the room centre (0, 17.61), 1.0 × 1.4 m, aft edge outside the periscope turn circle; fault board 1.40 m on the port wall (z 18.12); noise meter on the desk front (x −0.75); periscope at z 16.05, bottom 1.94 m; Kaptan talk tube on the starboard wall z 19.92; new `DEC_K_*` decor (phone, spare toggles, binders, builder plate, shelf, photo, watch bill, plaque).
- CONTROLS poster is in the Yatakhane (starboard wall, fore corner); the CANYON map is gone from the new boat. Exterior rebuilt (sail at z 14.15, planes, casing, fins, propeller).
- Decor vs mechanic notes for programmers: `production/submarine-v2/MODEL_NOTLARI.md`.
- Known tooling trap: `SubV2_Perf.cs` keeps sibling-index paths of the renderers it switched off; after an FBX re-export or child changes, a re-run hides the wrong parts. Fix the list (or make Perf store names) before re-running it on a changed room.
- Micro pass (2026-12-11 20:14): the decor phone is gone; plaque on the starboard wall (z 16.17); cap and binoculars hang on the hook rail; shelf books behind the fiddle bar. Autopilot counter counts down the 20 s working time; the panel shows 20 (user decisions). Exterior: sail 1.9 m thick, thick plane/fin sections, stern fins with a hinge line (`_Surface` parts), low casing ending at the dome, flush hatches, weld seams, anodes, sail running lights, anchor recess; new tileable hull texture (no streaks).
- Kaptan wall dressing (2026-12-11, decor only): four floor lockers (`DEC_K_W_LockerP/S`, `_DCLocker`, `_JacketLocker`, each with a box collider), two junction boxes, cable trays, skirting conduits, two valve risers (box colliders, handwheels do not turn), a battle lantern, depth gauge + clinometer (needles fixed), wear decals (`UP_k_grime_decal`, transparent, no shadow). Walkway and periscope pass re-tested with the player capsule: all routes OK.

## 2026-12-13: Fire extinguisher (branch v0.39-turan_yanginTupu, uncommitted)
- Works in `SubmarineV2_Test`: carrying, spraying, setting down (G) and refilling the six bottles; foam jet with lumps that stick, hose, lever, station lamps, held view with weight, two-hand pose for the other players. The setup menu has been run; the scene, the station prefab and the bunk room are saved. There is no fire yet (team list #9).
- Checked: EditMode 286/286; solo host 12/12 with real input; a second peer over IP (requests, leaving while spraying, rejoining); lobby dive alone. NOT tested: sounds by ear, feel by a person, Steam, 3-4 players, two players grabbing one bottle at once.
- Known limits: foam sticks to the visible boat as it stood when the game started (parts that move later are not followed); foam already on a wall is not seen by a late joiner; the body's avatar has no finger bones, so the hands do not close around the bottle.

## 2026-12-13: Captain's room, helm (branch v0.40-turan_kaptanMekanikleri)

- `SubmarineV2_Test` has a working helm: wheel, speed and nose levers, four gauges, lever windows (STOP/SLOW/HALF/FULL, DIVE/RISE/LEVEL) and compass lamps. Same rules and numbers as the jam boat, from its own asset `SubmarineDriveSettings_V2`.
- New feel layer (`HelmFeel`, `HelmAudio`, `HelmFeelConfig`): weight, notches, end stops, needle overshoot, lamp glow, engine hum. Presentation only; nothing extra is sent over the network. The jam scene does not use it.
- There is no map in that scene: no hull collision, no sonar map picture, no canyon, and the autopilot during events has nothing to follow. The water's particles stream past and die at the hull.
- Checked: EditMode 293/293, host alone, a second peer over IP (grab, release, leave while holding, late join). NOT tested: feel by a person, another player's controls seen from your screen, Steam.
- Still to do in this room (plan order): periscope, light switches, noise meter, fault board lamps; then autopilot and talk tubes, which wait for the user's decisions.

## 2026-12-15: Radar room Phase B macro pass, hydrophone, fire station charge gauge (branch v0.41-mby_radarPhaseB)
- Radar room (`PF_SubV2_Room02_Radar`, `SubmarineV2_Test` only): two new racks (sonar chart recorder aft, spare-tube locker fore), award pennant and three ribbed mats remade, wall dressing on both sides and both bulkheads, posters lifted above the listening sets, fire station moved off the chalkboard, the American receiver turned to face the walkway with a headset kit. Micro pass not done yet.
- Fire stations (all six): wider board with a vertical CHARGE sight gauge; its red float shows the hung bottle's charge (0 with no bottle). The bottle's label now reads only "YANGIN TÜPÜ".
- Hydrophone works in `SubmarineV2_Test` (host alone): E or a click on the headset puts it on, E takes it off; the mouse wheel picks one of five rings; the CRT shows the ring bar, a trace that waves with a contact, "TEMAS VAR" / "TEMAS YOK"; the wearer hears a procedural sea bed, pings, a screw and voices; every other sound of the game is muffled for the wearer; walking ~1.6 m away pulls the headset off; a power cut darkens it.
- Contacts come from the counter-torpedo battle, which is not in this scene yet: here it is always powered and hears nothing. The battle's submarines sit at 95–114 m, so only the first ring can hear them (open question in MAIN_GDD › Hidrofon).
- NOT tested: sounds by ear, a second peer, a real contact (only a forced one), Steam.

### 2026-12-15 (later): radar room micro round
- Fire stations: the CHARGE gauge is a 10-segment LED bar (red, yellow, green) lit by the hung bottle's charge; the top lit segment blinks while filling; dark with no bottle. The bracket strap now has arms back to its plate (it floated).
- Light switch (every room): taller box so the LIGHTS plate and the СВЕТ tape sit on its face (they floated).
- Radar room: chart recorder paper hangs from a guide lip into the basket; mats are 16 mm solid with ribs (the deck flickered through them); port cable passes inside frame 3's flange; aft wall paper seated on the bulkhead.
- Hydrophone: the jam receiver's front parts are switched off; its own front panel (big CRT, five ring lamps, RANGE knob turning per ring, SIGNAL needle, PWR lamp) is in the room model. With power the panel always moves (dim idle line, "KULAKLIK", trembling needle, lit ring lamp); worn it brightens. The screen overlay is now square to the glass (it was turned 22° and hung off the screen).

## 2026-12-15: Stations at standing height, Captain's and Radar rooms (branch v0.41-mby_radarPhaseB)
- `PF_SubV2_Room02_Radar`: listening desk sets, ACOUSTIC RECEIVER with the hydrophone, and the mine sonar are 0.30 m higher (screen centres about 1.42–1.52 m, worktops 1.07–1.12 m); low cabinets stand under the raised tables; posters moved up.
- `PF_SubV2_Room01_Kaptan`: the helm's sonar screen is on a swivel monitor on the desk top (centre 1.39 m); a decor SONAR REPEATER panel fills its old place. Wheel, levers, gauges and the map table are unchanged.
- The fire station is 0.30 m higher in these two rooms only. Rooms 3–6 still have the old heights (electric cable panel centre 0.47 m).

## 2026-12-15: Yatakhane crew lockers open with E (branch v0.42-mby_yatakhanePhaseB)
- `SubmarineV2_Test` only: the six jam lockers are replaced by four wide ones. E or a click on the door under the crosshair opens and closes it; looking at the inside of an open locker shows no label; the label over the crosshair reads "[E]  DOLABI AÇ" / "[E]  DOLABI KAPAT". The host keeps which doors are open; the request is refused from more than 3.2 m away.
- Every locker has its own modelled contents and its own photos on the inside of the door; outside only a number card and common stickers.
- Door leaves have no solid collider (players walk through an open door). The contents cannot be picked up. The lower doors' handles are at about 0.51 m.
- Boots under the bunks are remodelled; the pale squares on the floors (Captain's, Radar, Yatakhane) are gone.
- Checked with the host alone. NOT tested: a second peer, a late joiner, sounds by ear.

## 2026-12-15: Electrical room Phase B, macro and micro pass (branch v0.43-mby_elektrikPhaseB)
- Prefab `PF_SubV2_Room04_Elektrik` only (seen in `SubmarineV2_Test`). Two main switchboards, overhead cable trays with the drops into them, workbench and tool board, junction box under the fuse box, cable drum, samovar, safety signs, spare lamp cabinet, mats. All of it is static decor.
- The helm wire cabinet stands on a pedestal, 0.80 m higher (centre 1.265 m); its wiring key hangs on the card cabinet beside it. The fuse box did not move. The fire station is 0.30 m higher, as in rooms 1–3.
- The fuse and wire puzzles do NOT run in this room yet (models only, no scripts in the prefab).
- 95,152 triangles. Checked with the host alone. NOT tested: a second peer, frame rate.
