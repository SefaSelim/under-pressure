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
