---
name: demo-kit
description: Take ready-made sets from the asset packs' 67 demo scenes into crewout's World.unity — the catalogue of every demo scene and its sets (production/levels/demo-kit/), how to copy a whole set (building + interior, pier + dressing, dungeon room, boss room, camp, graveyard), and how to adapt it (planet curvature, ground, whitelist, pink materials, light budget, LevelPlacement roles, no networked objects). Used by demo-curator (owner) and island-creator; later by the harbor team. Turkish: demo sahnesi, hazır yapı, kopyala yapıştır, demodan al, set.
---

# Demo kit

Rule: `level-rules` §0.2 (user decision 2026-11-12 — whole sets may be copied, then adapted).

## 1. Catalogue

`production/levels/demo-kit/INDEX.md` lists every demo scene; `production/levels/demo-kit/<pack>__<scene>.md` lists its
sets. Built once by `python -I scripts/demo_catalogue.py` (reads the `.unity` YAML: hierarchy, prefab instances and
their packs, local transforms, lights, terrain/water/camera helpers) and then refined by `demo-curator` when it opens a
scene (better set boundaries, pictures, technical faults).

A **set** is a group root in the demo's hierarchy that holds one place: a building and its interior, a pier and its
dressing, a room, a camp. For each: path in the demo, piece count, distinct prefabs, approximate footprint (m),
lights, theme tags, and density (pieces per m² of footprint) — the density target when we copy or imitate it.

**Known gap:** demos with a flat hierarchy (DungeonRealms `Demo_Dungeon_01`, `Demo_Forge_01`, PirateRealm
`Demo_Island_01` docks/props) were split by the script into 12 m grid squares, not real rooms or piers. Before copying
from them, open the demo additively, draw the real set boundary (a room = its floor tiles + walls + everything whose
centre is inside, by a world-space box), and write that box into the scene's *Curator notes* so the next copy reuses it.

Skip: `_BIRP` scenes (built-in pipeline copies), `Overview` scenes (prefab showcases, not places — use them only to
browse a pack), character/creature showcases, Kaiju dioramas (not in the whitelist).

## 2. Copy a set (one at a time)

1. Open the demo scene **additively** in the Editor (`EditorSceneManager.OpenScene(path, OpenSceneMode.Additive)`),
   never save it, never make it active.
2. Duplicate the set root (`Object.Instantiate` keeps prefab links lost — use `PrefabUtility` aware copy: for each
   child that is a prefab instance, `PrefabUtility.InstantiatePrefab(source)` and copy its local transform; plain
   GameObjects are copied as they are) into World.unity under the zone root, named `Set_<scene>_<set>`, keeping all
   local transforms.
3. Close the demo scene without saving (`EditorSceneManager.CloseScene(scene, true)`).
4. Place the set root on the island: position, yaw, upright to `PlanetFrame.Up` at its centre.

Large copies in one eval freeze the Editor: copy ≤ ~150 pieces per eval.

## 3. Adapt (all of it, every time)

| Item | Rule |
|---|---|
| Planet | sets ≤ 30 m copy as one (edge sag ≈ d²/2R ≈ 0.4 m at 30 m, fixed by the ground fit); larger sets split into sub-groups (a house, a pier section) each upright to `PlanetFrame.Up` at its own centre |
| Ground | a set with its own base (rock-built harbor, dungeon room with its floor) comes whole and sits on/in our ground; a set made for flat demo terrain gets a pad (`island-terrain`) or is lowered so its base meets the ground (Ground role allowance) |
| Leave out | demo cameras, post volumes, reflection probes, demo water, demo terrain, the demo's directional/sky lights, `_BIRP` content, anything not in the whitelist (swap it for a whitelisted equivalent) |
| Materials | pink/missing shader = not converted to URP: convert as an island copy or drop the piece (`island-palette` §3); off-palette pieces go through the colour fit |
| Lights | keep the fixture + its light; shadowed lights cut to the budget (most unshadowed), ranges to our room size |
| Roles | every piece gets `LevelPlacement` with its role (`level-rules` §5) so it is tested |
| Networked | chests, loot, enemies, gather nodes, doors with logic are never copied from a demo; island-creator places ours |
| Collision | walkable and blocking pieces need colliders (MegaKit `.fbx` pieces have none); physical objects exclude `ShipHull` |

## 4. Measure and hand over

`LevelInspector.InspectRoot(<set root>)` right after the copy; density and variety vs the catalogue numbers; failing
pieces listed by name for `placement-fixer`. Record the set in the island's `demo-sets.md` (zone → set → scene → pieces
→ adaptations). What the story needs and no set covers goes into `todo.md` for island-creator.

## 5. Useful sources (start here)

PirateRealm `Demo_Island_01` (fort island, rock-built port, piers, house interiors), `Demo_Cave_01` (cave, mouth);
DungeonRealms `Demo_Dungeon_01`, `Demo_Forge_01`, `Demo_Hell_01` (corridors, boss rooms); Dungeon `Demo`; DarkFantasy
`Demo_Crypt_01`, `Demo_Graveyard_01`, `Demo_Cathedral_01`; Vikings2 `Demo`, `Buildings`; Vikings `Demo`; GoblinWarCamp
`Demo`; FantasyKingdom `Demo_Layout_Houses_With_Interiors`; Pirates `Demo`; Farm `Demo`; Idyllic Fantasy Nature `Demo`
(terrain, paths, vegetation reference — ground and plants are imitated, not copied); NatureBiomes swamp/forest/jungle
demos; DarkFortress `Demo_Scene`, `Demo_Buildings`; Adventure `Demo`; EmaceArt Slavica; GanzSe camping props.
