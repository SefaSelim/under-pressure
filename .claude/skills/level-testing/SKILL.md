---
name: level-testing
description: Every check level-tester runs on a level area in crewout (islands now, harbors later) and how to run it — placement of every renderer (floating, sinking, clipping, leaning, scale, water), wrong-way objects, lights without a source, terrain realism and texture stretch, cave seal (rays, back faces, thickness, volume fit), palette fit, density and variety against the demo sets, path clearance, quest flow, difficulty by player count, in-game host-checks, performance, eye-height picture review — plus thresholds, the report format and the verdict rule. Replaces scene-placement-audit. Turkish: yerleşim kontrolü, havada duruyor, gömülmüş, iç içe geçmiş, yamuk, test et, temiz mi, mağara sızdırıyor mu.
---

# Level testing

Thresholds live in `level-rules` (§5 roles, §6 checks, §7 variety and density, §8 terrain, §10 reporting); this skill
is how to run and report them. `level-tester` runs all of it; `placement-fixer` runs §1–§3 on its own work.

Tools (Editor, `Assets/Editor/LevelKit/`, namespace `Solark.LevelKit`): `LevelInspector.InspectRoot(rootPath, reportPath,
terrainPath, expectedHash)`, `LevelMeasure.Check(go)` (returns `CheckResult`: `Role`, `Verdict`, `Findings`; per piece it
runs Scale, Upright, Colliders, Support, IntoTerrain, IntoOthers, Mount, Hang, PileTop, Lying, Leaning, Stuck, WrongWay,
LightSource, Sockets, Water), `LevelMeasure.LightHasEmitter(light, out detail)`, `LevelInspector.InspectTerrain /
InspectTerrainPlan / TerrainHash`, `CaveShell.Report / Seal / MouthRays`, `WorldHostCheck.StartOnly(legs)` (result in
`Temp/World.hostcheck`). One eval per root; long output to a file; read only the summary.

**Pictures on Skull Island:** use `SkullIslandV2.Shot(path, x, alt, z, lx, la, lz)` (world x/z column + planet altitude).
`LevelInspector.Shot` and `PlanetFrame.AtAltitude` are radial and land ~10 % off this far from the planet's top, so the
camera ends up inside the hill or in the air; use them only near the harbor. `LevelInspector.ShotWorld` takes world
points and is safe anywhere.

**Proof objects must not be DontSave/hidden:** `FindObjectsByType` skips DontSave objects, so a hidden planted piece
is invisible to its neighbours (supports, emitters). Plant in a temporary additive scene
(`EditorSceneManager.NewScene(EmptyScene, Additive)`, parent under a root moved there) and `CloseScene(tmp, true)`
afterwards; World stays clean. The 2026-11-12 harness was `Temp/LevelTesterProof.cs` via `run_script` (Temp is not kept: rewrite it from this recipe). Planted faults that proved each check: pickaxe upright as Ground (WrongWay), shovel upright as Lying, shovel 20° with no contact and upright as Leaning, sword in the ground without reason / only 0.02 m in as Stuck, a crate with a Light, a crate without one and a bare Light (LightSource), a crate at sea level off the island (Water), and for `MouthRays` a copy of `cave.json` with a 0.2 × 0.2 m opening (leaks counted).

## Checks

| # | Check | How | FAIL when |
|---|---|---|---|
| 1 | Placement | `InspectRoot` per root: every renderer under it (derived, never a list) | any support / into-others / into-terrain / upright / scale / collider / water finding; an object with no `LevelPlacement` (counts as FAIL, not a skip) |
| 2 | Wrong way | `WrongWay` per piece (in `InspectRoot`): mesh principal axis within 30° of `PlanetFrame.Up` on roles `Ground`/`Deck`/`Stack`, when the name has a tool/weapon token (axe, pickaxe, shovel, spade, sword, spear, oar, broom, rake, pitchfork, scythe, paddle…) or the long axis is > 2.5× the width (a 2.5× bounds ratio alone misses pickaxes and axes: the head is wide). Excused only by role `Lying` / `Leaning` / `Hang` / `Stuck` / `Mount` / `Structure` or a `LevelPlacement.reason` (a rack) | any |
| 3 | Light source | `LightSource` per piece (every Light a piece owns; role `LightSource` without a Light fails) and, in `InspectRoot`, every Light under the root that has no `LevelPlacement` (the "Lights:" region line): an enabled renderer within 0.3 m (exact mesh distance) named lantern/lamp/torch/candle/brazier/fire/flame/glass/coal…, or with an emissive material, or particles | a light without one; shadowed lights over the area budget |
| 4 | Terrain | `InspectTerrain`; slope share > 45°; neighbour-sample spikes; height step per cell on painted faces (texture stretch); holes; hash vs `terrain.md` | numbers outside `terrain.md` / `level-rules` §8 |
| 5 | Cave | `CaveShell.Report` (CLOSED), `Seal` ≥ 4000 rays per room seed (0 leaks, 0 back faces on single-sided materials; Seal skips 1 m at the mouth plane), `CaveShell.MouthRays(specPath, reportPath)` for the throat (eye points 3 across × 2 heights from 1 m outside to 6 m inside; up-hemisphere and sideways rays with back faces on; counts sky, sky leaks behind the plane, back faces by collider, rays that see under the terrain — FAIL on any leak, back face or under-ground ray), thickness ≥ 1 m, rooms inside the island silhouette; 8+ pictures (4 inside at eye height looking at roof and walls, 4 outside) | any leak, back face, thin spot, sky or sea seen from inside |
| 6 | Palette | `island-palette` §2 colour per visible renderer vs `palette.md`; any magenta | off-palette pieces (except fire/glow/small accents), any pink material |
| 7 | Density and variety | per room/zone: pieces per m² of floor, wall pieces per metre, distinct prefabs, same-prefab count and runs, orphans (pieces in no `dressing.md` group) vs the demo set's numbers or `level-rules` §7 | below target, over the repeat limits, any orphan |
| 8 | Paths | capsule r 0.4 h 1.8 swept along every path, door, ladder, pier lane, NPC front, mouth → last room; max step | any blocked spot, step > 0.3 m |
| 9 | Quest flow | every quest step's site exists, reachable by #8, in order; rewards reachable | any missing or unreachable step |
| 10 | Difficulty | per encounter: enemy count and health at 1–4 players (`PlayerScaling`), rest between fights, mini-boss clearly harder | flat scaling, no rest, boss weaker than a room |
| 11 | In game | the relevant `WorldHostCheck` legs (walk, fights, quest); a leg that cannot run is NOT ASSESSED by name | any FAIL line |
| 12 | Performance | renderers, triangles, lights (shadowed / unshadowed) in the area; Play Mode FPS when possible | over the budget the caller names; FPS not measured = NOT ASSESSED |
| 13 | Pictures | per region 4–6 (top, two obliques, two at eye height 1.7 m), per room ≥ 4 at eye height; open each with Read | anything wrong you can see: wrong way, floating, bare wall, empty floor, colour sticking out, object without a reason, broken ground, see-through wall |

Proving a new check: plant one fault in a temporary hidden object (an axe upright, a light alone, a crate 0.1 m up),
watch the check FAIL, remove the object. A check never seen to fail is not reported as a check.

## Report

`production/levels/<area>/check/<YYYY-MM-DD_HHMM>_<topic>.md`:

```
VERDICT: FAIL | NOT ASSESSED | PASS
Checked: <roots, object counts>; checks run: <#list>; not run: <#list and why>
FAIL (<n>): path — check # — measured vs threshold — position — picture — fix by: <demo-curator | island-creator stage X | placement-fixer>
NOT ASSESSED (<n>): what — why
Visual (<n>): picture — what is wrong — rule
```

Worst wins: FAIL > NOT ASSESSED > PASS. An empty result is never a pass; a small FAIL is never rounded into a pass; a
check that did not run is named. WORKLOG gets the summary numbers.
