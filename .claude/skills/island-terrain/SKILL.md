---
name: island-terrain
description: How to build and fix an island's ground in crewout's World.unity on the sphere planet — terrain shape (silhouette, mountain, cove, hills, cape, shore, ponds, paths, pads), realism (mountains that read as mountains, coves as coves, no terraces or walls), texture stretch and dirt on steep faces, holes and pole-like edges, the closed cave/dungeon shell and its mouth, moving networked objects. Skull Island V2 is the worked example. Used by island-creator stages B and C. Turkish: ada zemini, terrain, dağ, koy, tepe, patika, gölet, mağara kabuğu, mağara ağzı, doku gerilmesi, texture kiri.
---

# Island terrain

Load `level-rules` first (§3 planet frame, §8 terrain rules win over this file). The worked example is Skull Island
V2 (`SkullIsland_V2` in World.unity, centre (129, −369), notes in `production/levels/skull-island/`).

## 1. Tools (Editor C#, call with short evals)

| Tool | File | Use |
|---|---|---|
| `SkullIslandV2.CreateTerrain()`, `Hills(json)`, `Shot(...)` | `Assets/Editor/LevelKit/Skull/SkullIslandV2.cs` | a new 300×300 m, 513² terrain on the planet; pictures by world x/z column + altitude (use this, not `LevelInspector.Shot`, which projects x/z radially) |
| `SkullIslandTerrain.Shape`, `Paint`, `Numbers`, `PathList`, `PoolList`, `FootRise` | `Assets/Editor/LevelKit/Skull/SkullIslandTerrain.cs` | heights from wanted altitude, paint by slope/height/paths, report land area, peak, edge depth, slope share |
| `CaveShell` (`Build`, `Report`, `Seal`, `CoverTerrain`) | `Assets/Editor/LevelKit/Skull/CaveShell.cs` | one closed rock shell from room/corridor volumes (JSON) by surface nets |
| `SkullIslandDungeon` | `Assets/Editor/LevelKit/Skull/SkullIslandDungeon.cs` | dungeon on a 2.5 m grid → `cave.json` + PolygonDungeon tiles, walls, ceilings, tunnels |
| `SkullIslandDress.Ponds`, `PondReeds`; `IdyllicDressing.Lake(rim:false)` | `Skull/SkullIslandDress.cs` | still ponds: opaque `Solark/LakeWater`, dark bed, lilies |
| `HarborPiers` (`Root`, `TerrainPath`, `Custom`) | `Assets/Editor/LevelKit/Harbor/HarborPiers.cs` | piers by sockets on any island |
| `LevelInspector.InspectTerrain`, `TerrainHash` | `Assets/Editor/LevelKit/LevelInspector.cs` | numbers and hash for `terrain.md` |

New island: copy the Skull Island classes' approach into `Assets/Editor/LevelKit/<Island>/`; do not edit Skull Island's
classes for another island.

## 2. Build order (stage B)

1. `terrain.md`: centre, size, land area target (≥ 2× a small island), peak, coast type, cove, cape, pond list, path
   list (polylines), pads (camp, house, pier root), cave volumes. Numbers, not words.
2. Heights from wanted altitude (`level-rules` §3), edges and corners below sea − (max wave 9.82 + 2 m); every sample in 0..1.
3. Mountain: a wide concave foot, no plateau step, soft summit bumps; it stays below a cone `0.55 d + 0.004 d²` from
   every path, pad and pond (the minimum over all of them, not the nearest only — the "west steep strip" bug came
   from applying it inside one band and not outside).
4. Shore 3–8° from the waterline to +1.2 m, a shallow shelf, then deep water; cove banks ≤ 25°; no cliffs unless planned.
5. Ponds: rim ≥ 2.2 above sea, bowl 0.6 deep, each pond's water 2 cm apart from the others (no stacked-disc flicker).
6. Paths ≤ 15° along, ≤ 5° across, bare dirt, a 0.9 m worn edge.
7. Paint: rock only above ~34°, grass on the mountain foot, sand → wet sand at the waterline, soft noisy edges.
8. Record `Numbers` and the hash in `terrain.md`.

## 3. Cave and dungeon (stage B)

Why the old dungeon failed (measured, `root-cause.md`): single-sided walls (64 of 89 faced outward), a heightmap
section seen from inside (0 faces looking down), 1171 thin vertical triangles = the black poles; rocks piled outside
to hide holes. **Never pile rocks.**

1. Rooms and corridors as volumes in `cave.json` (2.5 m grid, rooms sized to their fight and to a 1.8 m player:
   doors ≥ 2.4 m, corridors ≥ 3 m; no hall larger than its fight needs). **When rooms come from demo sets
   (`demo-kit`), measure the copied lining first and size each volume to it + 0.5 m, height included** (DungeonRealms
   halls need 8–9 m, not 7). Every room and corridor gets a lining; the bare shell is never the visible wall.
2. `CaveShell.Build` → one closed rock solid, inner faces in, outer up, open only at the mouth plane; ≥ 1 m rock;
   rooms flat-floored (the rounded box sunk below the floor plane and cut by it); rock floor 0.3 m under the tiles.
3. `Report` must say CLOSED (pinch edges balanced count as closed); `Seal` ≥ 4000 rays from each room: 0 leaks, 0 back faces.
4. `CoverTerrain(…, keepDepth 3, keepHalfWidth 7, blend 10, slope 0.65)`: terrain ≥ cover above the shell, a cone lift
   (≤ 33° edge) so no step shows over rooms, holes only in mouth cells.
5. Dungeon lining (`SkullIslandDungeon`): tiles, walls, half walls, corner pillars, flat stone ceilings, tunnels and
   tunnel door frames, inside the shell.

## 4. Realism and fixes (stage C)

Check each with numbers and with 6 pictures (top, two obliques, two eye height, one from the sea):

| Problem | Measure | Fix |
|---|---|---|
| Mountain looks like a wall or a pyramid | slope share > 45° (keep ≤ ~6 %, only on the face), ridge line, foot width | widen the foot, break the ridge with bumps, cone rule of §2.3 |
| Cove is not a cove | shoreline curvature, bank slope, beach width | carve the bay deeper, 23° banks, a sand strip ≥ 6 m |
| Terraces, spikes, pits | max slope between neighbouring samples | smooth that patch only |
| **Texture stretch / dirt** | height step per terrain cell; faces over ~45° painted with a flat layer | repaint by slope; on faces over ~50° place rock meshes (whitelist `rock`, `Natural` role) over the face instead of showing stretched terrain |
| Holes, "pole" edges, sky through | rays from inside the cave and along the mouth edge | close with terrain cover or rock meshes; never by piling |
| Cave mouth looks like a slot or a broken cliff | eye-height pictures from 5, 15 and 40 m | build the mouth from rock meshes around the shell opening (PirateRealm `Demo_Cave_01` mouth is the reference), lintel below the shell top so hole cells never open to the sky |

**Unclimbable mountain (cliff band):** forest foot 10–25°, a ring of rock meshes (whitelist `rock`, `Natural`) over a
terrain band of 50–70° between two altitudes (Skull Island 14–22 m), an upper cone 28–40° above. The band is what stops
climbing; the terrain under it is never visible. Grass only below ~34°.

Park rule: two tries on the same spot, then write it in `todo.md` with pictures and move on.

## 5. Networked objects

Gather nodes, loot, encounters, route coins, quest sites and boars are **moved** to their new places, never copied
(a copied `NetworkIdentity` breaks its scene id). Bake each encounter's navmesh (`Assets/Art/<Island>/Nav_*.asset`).
The old island's visual roots are switched off only after the new ones pass `level-tester`.

## 6. Editor traps

- An `eval` longer than ~5 s times out on the caller's side but **keeps running** in the Editor. Run long terrain work
  with `unity cmd run_script --file Temp/X.cs --entry Class.Method --timeout_ms 300000` (no time-out problem). Never
  put a non-idempotent step (one that adds a height difference) in a retry loop: restore from the backup and apply in
  the same call.
- Reshaping the mountain after dressing: re-seat everything on it by the height difference against a terrain backup
  (copy the backup `.asset` into `Assets/_tmp_*.asset`, read old heights, move in world Y), then `LevelMeasure.Check`.

- After a recompile the Unity MCP drops for 20–60 s: wait with `until (echo > /dev/tcp/127.0.0.1/7801) 2>/dev/null; do sleep 3; done`.
- In eval write `UnityEngine.Object`; `GetComponent() ?? Add` fails on Unity's fake null; heavy loops in one eval
  freeze the Editor — split them, write long output to `Temp/`.
- Never enter Play Mode or save while another agent writes to the scene; check the active scene is World.unity before saving.
