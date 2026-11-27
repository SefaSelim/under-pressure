---
name: prop-gameplay-check
description: "Micro placement check of every small prop in a level area against what the player SEES and DOES: floating or half in the air (measured on render meshes, not colliders), hanging/mounted pieces touching nothing, pieces over an edge, and props on the walk (walking lanes, stair steps, the landing where the crew climbs ashore, door and gate fronts). Run it after ANY placement, before showing pictures to the user, and whenever the user says havada, yol üstünde, merdivende mum, iskelede kutu, kenarda, taşmış, yarısı havada. Turkish: mikro düzenleme, yerleşim kontrolü, oynanışa uygun mu."
---

# Prop gameplay check (Solark-Pirate)

Written 2026-11-24 after the user found, one picture at a time, candles on stair steps, lanterns and posts in the air, a
cage half over the landing's edge and crates where the crew jumps ashore. `LevelMeasure.Check` had passed most of them:
it measures colliders and only the pieces that carry a `LevelPlacement`. **The user must never be the one who finds these.**

`AGENTS.md` and `level-rules` still apply; this skill adds the gameplay-fit pass that runs on the whole area.

## The tool

`Solark.LevelKit.PlacementAudit` (`Assets/Editor/LevelKit/PlacementAudit.cs`):

- **Truth = render meshes.** Every visible mesh within 120 m gets a temporary MeshCollider copy on scratch layer 30; all
  rays go against those copies only. Colliders that are boxes or are missing do not fool it.
- **Units:** every outermost prefab instance (and every `LevelPlacement` object) under the root up to 9 m. Rocks, cliffs,
  ground, trees, grass, stairs, floors and decals are the world, not units.
- **Footprint cells:** the unit's foot is cut into 15 cm cells (only cells within 0.4 m of its lowest point); each cell's
  lowest visible point and the gap to the visible surface under it.
- **Verdicts:**
  - `FLOAT`: no cell touches (gap ≤ 4 cm); the touching cells all sit on one side of the middle; or more than 20 % of
    the cells hang more than 0.3 m above the surface under them.
  - `LOOSE`: a hanging or mounted piece (lamp, lever, chain, rope, vine, moss, sign, body on a gallows) touches nothing
    within 6 cm.
  - `OVERHANG`: more than 25 % of the cells are over a drop deeper than 0.9 m.
  - `ON_WALK`: the foot is in a walking lane, on a stair step, or in a keep-clear box.
- `PlacementAudit.Audit(root, zones)` lists findings. `PlacementAudit.Fix(root, zones)` handles them one named unit at a
  time, re-measures each, and names every unit it could not fix:
  - `FLOAT`: set down on the visible surface.
  - `OVERHANG` and `ON_WALK`: moved to the nearest spot within 1.5 m that passes everything.
  - `LOOSE`: reported only, because its wall is chosen by hand.

## Zones (one file per area)

Every area writes its gameplay zones once, then reuses them:

- **Walking lanes:** a polyline plus half-width.
- **Keep-clear boxes:** where the crew climbs ashore or jumps from the ship, door fronts, gate openings, in front of
  puzzle pieces.
- **Allowed name parts:** the gameplay pieces the zones protect, such as the door itself or the rift stone.

Darağacı: `DaragaciGrove.Zones()` / `DaragaciGrove.Audit()` in `Assets/Editor/LevelKit/Daragaci/DaragaciZones.cs`. A new
area copies that file.

## Rules a builder follows (no exceptions without the user)

1. **No small prop on the walk.**
   - Nothing on stair steps.
   - Nothing within the lane's half-width of a path line: 0.9 m in narrow passages, the path core elsewhere.
   - Nothing on the landing where the crew comes ashore, and nothing in front of a door, gate or puzzle piece.
   - Light the way with fixtures that hang or are mounted on walls, or that stand beside the way in a niche.
2. **Nothing floats, not even partly.** A piece whose foot is a fifth or more in the air is wrong even if it "rests".
3. **Nothing on an edge.** No piece with a quarter of its foot over a drop.
4. **Mounted means touching.** A lamp on a bracket touches the bracket; a lever's plate lies flat on its wall (back face
   along the wall's normal, measured by a ray), not tilted by the planet's curve.
5. **Every placement tool calls the audit on what it placed and refuses the spot when it fails**; a tool never places
   "the nearest floor hit" without checking that the hit is the floor the player walks on.
6. **Before any picture goes to the user:** `Audit` of the whole area = 0 findings, or every remaining finding is named
   in the report with why it stays (a fence on the rim, by design).

## Run it

```csharp
// Unity MCP eval
Solark.LevelKit.DaragaciGrove.Audit();                                   // report
Solark.LevelKit.PlacementAudit.Fix(Solark.LevelKit.DaragaciLayout.Root,
    Solark.LevelKit.DaragaciGrove.Zones());                              // fix, one by one, re-measured
```

The Other Side is a copy: fix the real island, then `DaragaciGrove.BuildOtherworld()`.

The agent `prop-gameplay-checker` runs this skill on an area and reports. Use it as the last step of any dressing work,
and alongside `level-tester` for full reviews.
