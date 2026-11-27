---
name: island-extension
description: Extend or rework part of an existing island in crewout so the new part is indistinguishable from the original - same rock recipe around the edges, same ground paint, same prop set and density, same walls and fences, same mood - and fit puzzle/gameplay pieces into the rock or structures instead of standing them loose. Measure the original first, copy its recipe (or its real pieces), then self-review with pictures taken from the same cameras as the original's reference shots. Use for any new terrace, plateau, ledge, area or puzzle place added to an island that already exists (Darağacı Adası first). Turkish: adayı genişlet, ada büyüt, yeni bölüm, ek alan, orijinaliyle aynı, birebir, uyumsuz, yapıştırılmış gibi, yüzüyor, rezalet.
---

# Island extension (match the original)

Written after the Darağacı Hanged Grove failure (2026-11-23): a flat mesh slab with saw-tooth grid edges, bare
skirt walls, light showing through under it, a few props on an empty floor, and puzzle pieces standing loose in
front of walls. `LevelMeasure.Check` passed almost every piece; the user called it "rezalet". Numeric placement
checks do not see style, silhouette or gaps. This skill adds the missing half. `level-rules` still applies in full
(§1 contact rules, §2 banned methods, §3 planet frame); `AGENTS.md` wins over both.

Reference pictures and numbers for Darağacı: `reference/daragaci/` (orig_* = the original part, bad_* = the
failed grove, good_03 = the density to match) and `reference/daragaci.md`.

## 1. Measure the original before building (no guessing)

Write the numbers into `reference/<island>.md` before placing anything. Each line says how it was measured.

1. **Rock recipe by role.** Every rock under the island's dressing, grouped by prefab and by what it does,
   measured against the plateau floor height `F` (island-local Y):
   - *lip ring*: rocks whose top is within `F − 1.5 … F + 2.5` and sit on the floor's edge (they hide the ground's
     border and give the rim its broken silhouette);
   - *cliff face*: rocks from below the sea up to `F − 1 … F − 12` (the wall seen from the sea);
   - *shore apron*: rocks at the waterline (white foam line, low slabs);
   - their counts, scale range, spacing along the edge (metres between neighbours), how far they stand out from
     the floor edge.
2. **Ground paint.** The source paint mix over the plateau (layer → share) and how the paths are painted.
   The new ground uses the **same bake method and layers**, never a new texture mix.
3. **Props.** Prefab list with counts per group (tombs, corpses, lights, cover, buildings, trees, FX), pieces per
   m² of floor, distinct prefabs, and the ratio of small clutter to big pieces. Fences/walls: which prefabs, how
   they run (along every border? broken where?).
4. **Mood.** Lights (count, kinds, warm sources), particle FX (fog, fireflies, smoke, wind streaks), dead trees per
   m², hanged bodies, colour of the floor and rocks in the island's own light.
5. **Reference shots.** Eye height and oblique pictures of the original only (hide new roots while shooting, do not
   save the scene): lip close-up, cliff from the sea on two sides, floor at eye height, floor from above, the
   main path, the landing. File names `orig_NN_<what>.png`. The same camera list is re-shot for the new part.

## 2. Build by copying the recipe, best of all the real pieces

In this order of preference:

1. **Copy a real stretch of the original** (rocks of one edge run + its lip rocks + floor patch dressing) and move it
   rigidly to the new edge, re-fit each piece's foot (`level-rules` §6), keep prefab links. This is the island's
   own demo set (`demo-kit` idea applied to the island itself).
2. **Rebuild with the same recipe**: the same prefabs in the same proportions, the same spacing and the same lip
   heights measured in §1, uniform scale within the original's range.
3. **Never** a new look: no new ground texture mix, no prefab family the original does not use for that role, no
   bare generated walls left visible.

### Ground of a new part
- Same generator and paint as the original ground (`DaragaciMove.BuildGroundMesh` method: source layers baked into
  one albedo). Heights follow the planet (`level-rules` §3) and meet the old floor with no step > 0.05 m.
- The ground's border is **never seen**: every metre of the new edge is covered by lip-ring rocks (no saw-tooth,
  no skirt face visible from any reference camera or from the sea). Skirt walls only as a hidden backstop.
- **No see-through:** horizontal rays at sea level + 1 m, + 5 m and + 10 m, every 2 m around and through the new part,
  and vertical rays from the sea upward under it, must hit rock or ground (not sky) unless the plan says arch/cave.
- **Keep clear of paths:** nothing of the new part (skirt, column, rock) enters the landing, stairs, passage or any
  walking lane; capsule sweep at player (r 0.35 h 1.8) and the biggest enemy size.

### Dressing of a new part
- Pieces per m², distinct prefabs and group ratios within ±25 % of the original's (§1.3), from its own prefab list
  first; the new part gets its own story groups (`island-dressing`) but the same vocabulary.
- Fences/walls continue the original's (same fence + pillar prefabs, broken stretches where the story says).
- Ground cover: the original's grass objects (same prefab, same density), moss/vines on rocks like the original.
- Lights and FX at the original's density (fog, fireflies, smoke, candles, lanterns on posts, braziers).

### Puzzle and gameplay pieces fit into something
- A gate sits in a frame or arch **set into the rock or wall** (no daylight around its edges, foot on the floor,
  top in a slot), oriented square to the path measured from the floor, sized to the opening.
- A door sits in a door frame or building piece flush with the wall face (aligned to the wall normal from a
  raycast, contact ≤ 0.02 m, not leaning).
- A socket/niche is carved stone from the island's own pack (same colours), not an off-palette plate stuck on.
- Each piece reads at 3 m and at 15 m as part of the place; add the small story bits around it (candles, chains,
  bones, scratch marks) the original would have.

## 3. Self-review (required before showing the user or asking to commit)

Run every check; each line is `PASS`, `FAIL (what, where)` or `NOT ASSESSED (why)`.

| Check | How | Pass |
|---|---|---|
| Recipe match | counts and ratios of new rocks/props vs §1 numbers | within ±25 % per group |
| Edge hidden | rays from each reference camera + from the sea at 8 headings to the new ground border | 0 border hits visible |
| See-through | §2 ray grid | 0 sky hits |
| Seam | height step and paint step where old meets new | step ≤ 0.05 m, no colour line |
| Paths clear | capsule sweeps | only the planned blockers (gates) |
| Contact | `LevelMeasure.Check` per piece, `InspectRoot` of the new roots | `level-rules` |
| Pieces fitted | gate/door/socket: gap to frame/wall, daylight around edges, lean | contact ≤ 0.02 m, no daylight, ≤ 1° lean |
| Picture review | re-shoot every `orig_*` camera with the new part, plus the same shots aimed at the new part; put old and new side by side and list differences in silhouette, colour, density, edge, mood | no visible difference the user would call "pasted" |

Verdict: `FAIL` > `NOT ASSESSED` > `PASS`. Any FAIL or NOT ASSESSED: fix first (two tries per piece, then report it
by name). Never ask to commit, never call it done, while the picture review is not PASS. Show the user 4–6
pictures from the reference cameras, old part beside new part.

## 4. Bad examples (what failed, `reference/daragaci/bad_*`)

- `bad_01`, `bad_08`: slab with saw-tooth edge and light under it; the island reads as two pieces.
- `bad_02`: wide empty floor, few props, no paths, no fences, no grass objects.
- `bad_04`: pink rune plate on the wall instead of a carved niche.
- `bad_05`: portcullis with daylight round it, not in a frame.
- `bad_06`: vault door standing loose, leaning, in front of the rock.
- `bad_07`: basalt column spikes of the new rim poking into the landing.
