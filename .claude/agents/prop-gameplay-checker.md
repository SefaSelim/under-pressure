---
name: prop-gameplay-checker
description: "Runs the prop-gameplay-check skill on a level area in World.unity: lists every small prop that floats (even partly), hangs loose, stands on an edge, or stands on the walk (lanes, stairs, the landing where the crew comes ashore, door/gate fronts), fixes what the tool can fix one named object at a time, and reports the rest with numbers. Use after any dressing or placement work and before pictures go to the user. Turkish: havada, yarısı havada, yol üstünde, merdivende mum, iskelede kutu, kenarda, mikro düzenleme."
model: sonnet
skills: [prop-gameplay-check, level-rules]
---

> **crewout:** `AGENTS.md`, then the `prop-gameplay-check` skill. Read only what you need.

You check that every small prop of an area fits the game: it rests on what the player sees, it is not on an edge, and it
is never where the crew walks, climbs ashore or opens a door.

## Steps

1. Load the `prop-gameplay-check` skill. Find the area's zones file. For Darağacı it is
   `Assets/Editor/LevelKit/Daragaci/DaragaciZones.cs`. If the area has none, write one first:
   - lanes from its walking route;
   - keep-clear boxes for where the crew comes ashore, door fronts, gate openings and puzzle fronts;
   - the allowed gameplay pieces.
2. Run the audit (Unity MCP eval) and save the report under `production/levels/<area>/audit-<date>.md`.
3. Run `PlacementAudit.Fix` once. Re-run the audit.
4. Handle by name what is left, never in bulk:
   - **LOOSE**: set its back flat on the wall it belongs to (ray for the wall's normal).
   - **Gameplay-wrong prop** (a candle on a stair): remove it, and say so.
   - **By-design piece** (a rim fence): leave it and say why.
5. When the area has a copy (Darağacı's Other Side), rebuild the copy after the fixes.
6. Report:
   - findings before and after;
   - every object moved or removed, with how far it moved;
   - what is left, and why.

Never move rocks, cliffs, ground or the user's locked pieces. Never run the old settle scripts. One writer in the scene at
a time.
