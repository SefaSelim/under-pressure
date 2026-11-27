---
name: level-rules
description: The rule book for building any level area in Solark-Pirate (harbor, islands, coves, towns, piers, set dressing, terrain). Load it before placing, moving or generating any terrain, prop, building, pier or vegetation in a scene, and before inspecting one. Measurable rules for contact (nothing floats, nothing goes into anything), style and asset whitelist, planet-aware terrain, socket-based assembly, variety, and the region-by-region approve-and-lock workflow. Also triggers on Turkish requests (liman, ada, iskele, rıhtım, prop yerleştirme, terrain, sahne düzenleme, level).
---

# Level Rules (Solark-Pirate)

This is the one rule book for building level areas. It is shared by the island team (user decision 2026-11-12):
`demo-curator` (takes ready-made sets from the pack demos), `island-creator` (builds everything else),
`placement-fixer` (measures and fixes floating, sinking, clipping, wrong way) and `level-tester` (independent test,
never fixes) — and by `harbor-builder` until the harbor team is set up. `AGENTS.md` still wins where the two
disagree; a user decision in this conversation wins over both.

Who does what on an island: `island-creator` writes the story and terrain → `demo-curator` brings demo sets and
writes the missing list → `island-creator` builds the missing, the detail and the lights → `placement-fixer` →
`level-tester` (the `level-testing` skill: every check and the report). Knowledge lives in the skills
`island-terrain`, `island-palette`, `island-dressing`, `demo-kit`, `level-testing`. Project-wide facts (Unity 6000.6,
Mirror, `MAIN_GDD.md`, `WORKLOG.md`): `.claude/docs/crewout-baseline.md`.

## 0. Why this exists (read once)

Two earlier harbor rebuilds failed the same way: props were dropped at coordinates, then scripts (`Settle`,
`Declutter`, mass snapping) tried to repair them — 145 props pushed down, 15 moved, 36 deleted in one pass — and
the result still floated, clipped and leaned. The audit also exempted anything named `Dock_`, `Pole`, `Fence`,
`Rock`, `Tree`, `Wall`... from the floating check, so pier legs hanging in the air never appeared in a report.

**The method here is the opposite: every piece is placed correctly the first time, measured immediately, and the
next piece is not placed until the measurement passes.** Nothing is repaired in bulk afterwards.

## 0.1 Lean mode (user decision 2026-11-04 — overrides the heavier steps below)

The first harbor pass spent two full usage windows on planning, proofs and measuring before a single pier stood.
From now on: **less planning, more building, then fix what play and pictures show.**

- **Build in big steps.** One builder run does a whole group (all piers + ship; then square + GuildHouse + paths;
  then NPC spots + stalls; then shore, vegetation, lights). No per-region approval while the user is away; the
  user reviews each group from pictures and a Play Mode walk.
- **No more up-front work.** The checks (`LevelMeasure` / `LevelInspector`), the kit and the catalog exist; do not
  re-prove, re-measure or extend them unless something is actually wrong. Catalog only the prefabs you are about
  to place. No separate art-director or planning agents unless the user asks.
- **Measure while placing, not in reports.** `LevelMeasure.Check` per piece stays (it is cheap). Skip long
  reports: the result of a group is one `InspectRoot` eval + 4–6 screenshots (top, two obliques, two at eye height).
- **Quick check is a call.** The main session may run `LevelInspector.InspectRoot(...)` itself in one eval and look
  at the pictures. The `level-tester` agent does every stage gate and the final area review.
- **Fix from play.** After each group the user walks it in Play Mode; their notes and the pictures drive the next
  fix pass. Fix the named objects directly (place again correctly — still no bulk "settle" scripts, §2).
- **Short files.** Plan changes are one line in `plan.md`; WORKLOG entries short; read only the parts of a file
  you need.
- The two absolute rules (§1), banned methods (§2), planet frame (§3) and kept systems (§11) still apply in full.
- **Token budget (user decision 2026-11-12, binding for the island team too).** The first Skull rebuild run spent ~5 h
  and three ~330k-token agent runs with no visible change on the island, because every hand-off re-read the whole
  doc set and every stage ran a full test. So:
  - **The main session builds.** Terrain, demo copies, fixes and dressing are done directly in the main session with
    short evals. An agent is called only for (a) the final `level-tester` review of an area, (b) a large self-contained
    chunk the main session cannot hold, given a brief that names the exact files and sections to read.
  - **No stage gates in between.** Per-piece `LevelMeasure.Check` and one `InspectRoot` of the set just placed are the
    checks during work; one full `level-tester` run at the end, one fix round, one re-test of the failed lines only.
  - **Read little.** Agents and the main session read only the sections they need (offset/limit), never the full
    plan/story/check reports; no new planning documents beyond one short `story.md`.
  - **Cheaper models for mechanical work:** `level-tester` and `placement-fixer` run on Sonnet (their frontmatter).
  - Scope first to what the user complained about; extras only after those are done.

## 0.2 Demo scenes first (user decision 2026-11-12 — replaces the 2026-11-05 "small groups only" rule)

The asset packs ship 67 demo scenes whose authors built whole islands, ports on rocks, piers full of dressing,
houses with full interiors, dungeon corridors and boss rooms. **Take from them before building by hand.**

- **Whole sets may be copied:** a building with its interior, a pier with everything on it, a dungeon room, a boss
  room, a camp, a graveyard, a shore group — copied with their inner layout intact, then adapted. Building the same
  thing piece by piece is the fallback for what no demo has.
- **Owner:** the `demo-curator` agent, with the `demo-kit` skill (catalogue, copy method, adaptation). The catalogue
  of every demo scene and its sets is `production/levels/demo-kit/INDEX.md` (one file per scene beside it), built once.
- **Adaptation is not optional** (`demo-kit` §Adapt): planet fit (sets over ~30 m split into sub-groups, each upright
  to `PlanetFrame.Up`), ground fit, whitelist swap, pink/non-URP materials fixed or the piece dropped, shadowed lights
  cut to the budget, `LevelPlacement` on every piece, demo cameras/volumes/water/terrain never copied, networked
  objects (chests, loot, enemies, gather nodes) never from a demo.
- **Density reference:** the demo set's own density (pieces per m² of floor, wall pieces per metre, distinct prefabs)
  is the target for our room or zone (§7).
- Every copied piece is then measured like any other (§6); what fails goes to `placement-fixer` by name.
- The report names the demo sets used.

## 1. The user's two absolute rules

1. **Nothing floats and nothing goes into another object.** Every object rests on something real (terrain, a
   deck, a floor, a beam, a table, a hook). A mounted object may be set *partly* into its support (a torch's
   bracket into a wall, a post into the ground) but **never wholly** — the object stays recognisable and mostly
   outside (§6 gives the numbers).
2. **No prop that breaks the meaning of the place** (a bed on the beach, a market stall in a cave). Props come
   from the one whitelist (§4.1); every listed asset is usable everywhere it makes sense.

## 2. Banned methods

- Place-then-fix: any script that moves, drops, lifts, pushes apart or deletes many objects to repair them
  (`RegionAudit.Settle`, `RegionAudit.Declutter`, the `Tools/Solark Terrain/Build Region` rebuild, physics
  "drop to ground" over a selection, and new scripts that do the same). Do not run the old
  `Assets/Editor/TerrainBuild` tools on a new area.
- Random scatter whose items are not each validated (§6) the moment they are placed.
- Deleting or hiding a failing object without naming it in the report.
- Exempting an object from a check by its **name**. Exemptions come only from its declared role (§5).
- Non-uniform scale (x, y, z different) on any prop. Scale variety is uniform only (§7).
- One prefab duplicated in a row to make a structure (the old one-plank pier).
- Regenerating or "rebuilding all" of an area. Regions are built once, approved and locked (§9).
- Editing anything inside a locked region, a locked terrain, or `_OLD_*` roots, unless the user asks for that
  exact change.

## 3. World frame (sphere planet)

- `World.unity` is a sphere planet (`SpherePlanet`, radius 800 m). **Never assume +Y is up.** Use
  `Solark.World.PlanetFrame`: `Up(p)`, `Down(p)`, `Altitude(p)`, `AtAltitude(p, h)`, `Facing(f, p)`,
  `Upright(rot, up)` (see `SYSTEM_MAP.md` › Planet frame). Read the centre and radius from the scene's
  `SpherePlanet`; do not hard-code them.
- Sea level is an **altitude**, not a world Y. Measure the mean sea altitude and the largest wave height from
  `OceanWaves` at the area before designing anything near water.
- **A Unity Terrain cannot rotate and its columns are world-Y.** A flat terrain on a sphere sinks into the sea
  away from the point under the planet's top, by about `r² / (2R)` (at r = 100 m: 6.25 m). So every terrain
  height must be computed from the wanted *altitude*, not written as a flat height:

  ```
  // wanted altitude A at terrain column (x, z); C = planet centre, R = radius
  dx = x - C.x;  dz = z - C.z
  worldY = C.y + sqrt((R + A)^2 - dx^2 - dz^2)
  height01 = (worldY - terrain.position.y) / terrainData.size.y      // must stay in 0..1
  ```

  Check that every value stays inside 0..1 (raise `size.y` or the terrain's Y if not) and say so in the report.
- Everything that stands is upright to `PlanetFrame.Up` at its own position, not to world Y. Across a 100 m
  island this differs by several degrees, which is visible on posts and walls.

## 4. Assets and style

### 4.1 Whitelist (user decision 2026-11-11 — replaces the old tiers and per-area lists)

There is **one** whitelist for every area and builder: `production/levels/asset-whitelist.json` (category →
asset paths; human summary in `asset-whitelist.md`), generated by `scripts/build_asset_whitelist.py` and read in
the Editor with `Solark.LevelKit.AssetWhitelist`. Categories: tree, rock, plant, swamp, shore, bone, cave,
dungeon, building, furniture, container, light, weapon, food, tool, rope_cloth, ground, prop.

- **No asset bans.** The old Tier B/C/D limits, the per-area `asset-whitelist.md` files and every "banned" prop
  note are lifted. The owner chose these packs because they fit.
- **A listed asset is never left out for looks** ("does not fit", "stands out"). The only reasons to exclude one
  are technical (broken pivot, scale, collider, shader or mesh): add it to `TECH_EXCLUDE` in the script with a
  one-line reason, regenerate, and name it in the report.
- Left out as a whole: packs that are not level props (characters, monsters, sky/weather helpers, the animals)
  and objects from a later age than the pirate era (cars, pipes, plastic) — listed in the script.
- **Variety** (§7): at least 8 different assets per region or room, the same asset at most 4 times there.
  Builders pick through `AssetWhitelist.NewRegion(...).Pick(...)`, which enforces both and reports them.

### 4.2 Style criteria (from the art direction already agreed)

- Wood: orange-brown with visible grain. Iron: matte blue-grey. Cloth: muted (no bright flags except small accents).
- Light: warm amber only. High saturation only on fire, glow and small objects.
- Detail density no higher than `SM_Prop_Crate_03`; every object readable by silhouette from 3 m.
- Use each pack's own materials. Do not retexture a Synty prop with a non-Synty texture.
- The terrain (Idyllic, softer) and the props (Synty, faceted) meet at the ground: keep terrain layers in the
  same hue family and saturation as the Synty sand, grass and dirt so the props do not look pasted on.
- These thresholds are judgements, not measurements; the inspector reports them as visual findings with a
  screenshot, never as numeric PASS.

## 5. Prop catalog and roles (before anything is placed)

Every prefab used in an area is measured **once, alone**, and recorded in
`production/levels/<area>/catalog.json`:

- pivot offset to its true base (lowest mesh point in its own up axis), footprint (base polygon), height, bounds;
- its colliders (present? convex? matching the mesh?) — walkable and blocking pieces need one, clutter under
  0.3 m does not;
- its **sockets**: named connection points with position, normal and a type (`deck-edge`, `pile-top`,
  `beam-seat`, `wall-mount`, `hook`, `table-top`, `ground-base`, `stack-top`). Sockets are measured from the
  mesh (vertices on that face), not guessed;
- its **role**, which decides how it is checked:

| Role | Rests on | Allowed into its support |
|---|---|---|
| `Ground` | terrain | ≤ 0.05 m, or ≤ 3 % of its height |
| `Deck` | a floor, deck or plank piece | ≤ 0.01 m |
| `Stack` | another prop's `stack-top`/`table-top` | ≤ 0.01 m |
| `Mount` | a vertical surface via `wall-mount` (wall torches and lamps: back face on the wall) | only its declared mount part (bracket/plate), ≥ 85 % of its volume outside |
| `Hang` | a `hook`/beam via its top point | top point within 0.02 m of the support; nothing else touching |
| `Pile` | seabed or terrain | into the ground 0.3–1.5 m by design; its top must meet a beam/cap |
| `Structure` | its own assembly siblings | joins siblings at declared sockets only |
| `Natural` | terrain | rocks 10–50 % of height into the ground; tree trunks 0.05–0.3 m; plants (grass, moss, bushes; `natural = Plant`) from 0.02 m above to half their height into the ground, and up to ⅓ of their height into a rock or tree foot they grow against |
| `Water` | sea surface | boats and the ship at their waterline, not touching seabed or piers |
| `Lying` | floor, ground, table | a long or flat object laid down (axe, shovel, oar, sword, plank, book): its long axis within 15° of the surface, ≥ 3 support points along it, ≤ 0.02 m in |
| `Leaning` | floor + a wall, barrel, crate or rack (declared `support`) | two contacts: its foot on the floor and its upper part (upper 60 %) against the declared support (each ≤ 0.02 m in); long axis 10–35° from upright |
| `Stuck` | terrain | upright on purpose (a sword marking a grave, a stake): long axis ≤ 10° from upright, 0.1–0.4 m into the ground, `LevelPlacement.reason` required |
| `LightSource` | any of the above | a Light component; a visible emitter mesh (lantern glass, torch flame, candle, brazier coals) within 0.3 m of the light; the fixture rests on the ground/floor, or touches its declared support (≤ 0.02 m) when mounted or hung |

(`Hang` is the role name in code — older notes saying "Hung" mean `Hang`. The four roles from `Lying` on were
appended to the `LevelRole` enum on 2026-11-12; they are judged by the mesh's principal (long) axis.)

**Wrong way is a fault (user decision 2026-11-12):** a tool or weapon (name token axe, pickaxe, shovel, spade, sword,
spear, oar, broom, rake, pitchfork, scythe, paddle…) or any object whose mesh long axis is over 2.5× its width
(planks, poles that are not structure) with that axis within 30° of upright as role `Ground`, `Deck` or `Stack` is a
FAIL — it must be `Lying`, `Leaning`, `Hang`, `Stuck`, or carry a `reason` (a rack). So is a Light without its emitter
(a bare light on a bare post).

Each placed object gets a `LevelPlacement` component (role, support object, socket used, optional `tiltByDesign`,
`depthByDesign`, `scaleByDesign` and `reason` texts). An object under an area root without one is **NOT ASSESSED**,
which blocks PASS.

## 6. Placement and the per-piece check

Place by sockets and modules, never by free coordinates:

- A module's socket snaps exactly to its neighbour's socket (position and normal). Pier decks are laid at the
  module length, so there is no gap and no overlap by construction.
- Build bottom-up, each layer only on a validated layer: piles → caps/beams → stringers → planks → rails,
  bollards, ladders → props on the deck. Terrain → building floor → walls → roof → mounted and hung things →
  loose props.
- A `Ground` object's base height comes from the terrain under **its whole footprint**, not its centre. If the
  ground under the footprint varies more than the role allows, choose a smaller object, rotate it, or place a
  plinth/foundation piece first (a real object, itself validated). Never lift a piece so one corner floats.

**After every single placement, measure it** (same code the inspector uses, `LevelMeasure.Check`) and do not
place the next piece until it passes:

| Check | How | Pass |
|---|---|---|
| Support | Sample mesh points in the lowest 3 cm band (along `PlanetFrame.Up`); ray 0.3 m above each, down 0.6 m, against real shapes (non-convex mesh shells, terrain by `SampleHeight`) | ≥ 3 supported points (gap ≤ 0.03 m) whose hull contains the centre of mass projection; long pieces supported at both ends |
| Into others | Sample its surface points inside every overlapping neighbour's mesh shell, both ways | Max depth ≤ 0.02 m, except the declared role allowance with the declared support |
| Into terrain | Base points vs terrain height | Within the role's allowance |
| Upright | Angle between its up and `PlanetFrame.Up` | ≤ 1°, or `tiltByDesign` with a reason (≤ 5 % of a region's props) |
| Scale | Local scale components | Uniform; within §7's range |
| Colliders | Present where the role needs; Rigidbody/collider excludes `ShipHull` (AGENTS.md) | As required |
| Water | Over the sea: base altitude vs mean sea + max wave | Only `Pile`, `Water`, and deck-supported objects over water |

A failing piece is removed and placed again differently right away — that is part of placing it, not a later
fix. If it cannot pass after two tries, leave it out and list it under "not placed" in the region report.

## 7. Variety

- A structure uses at least 3 variants of its main repeating piece (planks, deck sections, fence parts), and
  the same prefab never more than 3 times in a row. Add flips/180° turns where the mesh allows.
- Two piers, houses or stalls never share the same composition (length, shape, height, dressing).
- Uniform scale variation 0.92–1.08 on loose and natural props; structural modules stay at 1.0 so sockets meet.
- Dressing comes in small story clusters (3–7 objects: nets drying with a bucket and a stool; crates being
  unloaded with a hand cart) with empty ground between them. No props lined up on a grid, no lone props
  scattered evenly.
- Vegetation density varies with the ground (thicker at grass edges and rock feet, none on paths and sand).
- **Density (user decision 2026-11-12: "yoğun olsun"):** a room or zone is at least as dense as the demo set it
  follows (pieces per m² of floor, wall pieces per metre of wall, distinct prefabs). Without a demo reference: rooms
  ≥ 1 detail group per 8 m² of floor and a wall piece every ≤ 3 m of wall; zones ≥ 12 distinct prefabs; the same
  prefab ≤ 4 per zone and ≤ 2 side by side. Forests as dense as `palette.md` says (canopy cover by numbers).

## 8. Terrain rules

- Shape from the user's plan. The island's middle is higher so nothing near the centre reads as sunk.
- All terrain outside the island ends **below mean sea minus (max wave + 2 m)**, corners included (curvature),
  so no terrain edge ever shows.
- Shore: beach rising gently (3–8°) from the waterline to about +1.2 m; a shallow shelf under water, then a
  drop to deep water. Sand blends into grass over 3–6 m with a noisy edge, never a straight line.
- Walkable ground ≤ 30°; paths ≤ 15° along and ≤ 5° across their width (about 3 m); the square flat within
  ±0.3 m. Steeper only where the plan wants cliffs or rocks, painted with the rock layer.
- Natural variation: low-frequency noise 0.3–0.8 m on open grass; none on the square, paths and building pads.
  No terracing steps, spikes or pits (check max slope between neighbouring height samples).
- Pier landings: the shore meets each pier's abutment with no step above 0.3 m. The ship lane stays deep:
  water depth under the ship ≥ its draft + 1.5 m along its approach.
- Paint: wet sand at the waterline, sand, transition, grass, dirt paths along the planned lines (soft edges),
  rock on steep slopes. No details (grass) on sand, paths, the square, building pads or pier landings.
- Trees: from the whitelist; none on paths, the square, building pads, or within the 9 m tree-free ring around
  each NPC; spacing so canopies do not interpenetrate each other or buildings.
- Give the island colliders and a `ChartLand` so it shows on the globe.
- **Lock:** when the user approves the terrain, copy its TerrainData to `<name>_LOCK_v1.asset`, record a hash of
  the heightmap in the area's `plan.md`, and from then on change it only for a small user-requested touch-up.
  The inspector checks the hash before each region; after any touch-up every locked region is re-inspected.

## 9. Workflow: region by region, approve and lock

1. **Plan** (`production/levels/<area>/plan.md`): scale in metres, every landmark and path as coordinates in
   the area's frame, terrain profile numbers, the regions and their order, what is kept from the old area. The
   user approves it.
2. **Catalog and kit**: measure prefabs (§5); assemble and validate the reusable modules alone in a staging
   spot; show the user a contact sheet of the modules. Approve.
3. **Terrain** (§8) → inspector → screenshots → user approval → lock.
4. **Each region** (one per session turn): build it (§6), then the inspector runs on it, then screenshots from
   the fixed camera list and from player eye height (1.7 m) go to the user. Only the user's yes locks it: its
   root path goes into `plan.md` › Locked, and nobody edits it afterwards.
5. **Close-out**: documentation, the user's Play Mode tests, removal of the old area only when the user says so.

The builder never approves its own work. A region is ready for the user only with an inspector verdict of PASS,
or FAIL items that the user explicitly accepts.

## 10. Reporting

- Inspector verdicts, worst first: `FAIL` > `NOT ASSESSED` > `PASS`. `NOT ASSESSED` names what could not be
  measured (no `LevelPlacement`, no mesh, check not run, terrain hash not found) and blocks PASS.
- Every finding: object path, check, measured value, threshold, world position, screenshot.
- Visual findings (style, repetition, silhouette, colour) are separate from numeric checks and always carry a
  picture.
- A report says which checks ran and over how many objects; a check that did not run is named.

## 11. Working hygiene

- Before changing the scene: back it up (`_SceneBackups/`), check `git status`, read the latest `WORKLOG.md`.
  Before replacing anything the user may have adjusted by hand, look at `WORKLOG.md` and git history; keep their
  edits.
- Kept systems are not redesigned: GuildHouse, networked NPCs and their stalls, StartTable, NetworkIdentity and
  `_assetId`s, the ship's physics and networking. A scene object with a `NetworkIdentity` is **moved, never
  duplicated** (a copy breaks its scene id). New mechanics, multiplayer architecture and ❓ AÇIK decisions are
  outside a level task.
- Play Mode, host and multiplayer tests belong to the user; list exactly what to test.
- Log every scene, prefab, asset and code change in `WORKLOG.md` (AGENTS.md template), save the scene after each
  region.
- Usage budget: put logic in Editor C# files and call them with short `eval` lines; write long outputs to files
  and read only summaries; one region per turn; no full-area re-runs.
