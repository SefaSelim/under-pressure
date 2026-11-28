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
