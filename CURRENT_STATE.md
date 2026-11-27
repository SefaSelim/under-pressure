# Current State

What is actually implemented today. Update it when an implementation is finished.

- 2026-11-27: empty Unity 6000.6.0f1 URP project (template scene in `Assets/Scenes`). No game code yet.

## 2026-11-27 — Modular submarine

- `Assets/Models/Gemi/UnderPressure_Submarine.prefab` is a ready-to-place assembly facing Unity +Z. Its linked FBX contains 771 mesh renderers and 59,980 triangles. The external 20 URP Lit materials use 19 texture maps. The Blender source and preview images are in `Source~/`.
- The cockpit, forward glass, American sonar, listening CRT, repair controls, two oxygen release handles, rulebook, hull and propulsion parts are modeled. The prefab starts with the stolen receiver's trace off. The reference run-state can be previewed by enabling `Sonar_US_Waveform_Display_Layers`.
- The prefab has 14 cabin box colliders and three warm fixture lights. The matching Unity 6000.6.0f1 editor imported and instantiated the prefab in an isolated copy of the project configuration. Eighteen floor rays, nine aisle rays, scale, pivots and all external material references passed. No gameplay scripts or scene placement were added.
