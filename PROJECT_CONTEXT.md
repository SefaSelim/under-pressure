# Project Context

The user's design decisions, in the order they were made. Add new decisions at the bottom with the date.

- 2026-11-27 — The pilot sees rock formations through the forward glass and incoming torpedoes on an analog display. During the two-person oxygen repair, the submarine coasts on its last heading and depth.
- 2026-11-27 — The supplied image establishes the low-poly 1980s industrial cabin. Deliver a complete submarine in the Unity Models folder with individually editable fittings, controls and station assemblies, plus the Blender source.
- 2026-11-27 — The Blender Cycles cabin render (`Source~/Previews/Kabin.png`) is the visual target for the in-game cabin lighting: warm soft practicals with soft shadows, warm bounce fill, a dark teal underwater view through the forward glass.
- 2026-11-27 — The underwater environment follows the user's two dark purple/maroon reference frames: realistic and very dark, never flat black; looking up shows faint surface light with moving ripple patches. This replaces the teal water colour from the Blender render.
- 2026-11-28 — The forward glass must not reflect or block the view; looking out must clearly read as underwater (gentle wobble and movement in the water outside).
- 2026-11-28 — Water colour goes back to PLAN.md's dark blue-green (replaces the purple/maroon decision). Environment work only for now (canyon surroundings, sea life, VolFx look): no driving, route logic or player code until the teammates' character code is merged; keep changes isolated from the submarine prefab and their files.
- 2026-11-28 — Networking uses Mirror with Steam (Steamworks.NET, test app 480 Spacewar); friends join each other directly through Steam invites. No menu: the game opens straight into the cabin and each player hosts until they accept a friend's invite.
- 2026-11-28 — First-person movement in the submarine. Each player sees only their own arms and sees the other player's full body. Test character: `Character_01` (Mixamo rig) with Mixamo Idle and Walking clips.
