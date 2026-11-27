---
name: island-dressing
description: How an island is filled so it tells a story and feels lived in, densely — story.md, zone identity, story groups (vignettes) anchored to a reason, room archetype recipes for dungeons and interiors, the object orientation table (what lies, leans, hangs or stands), light fixtures with their visible source, detail density targets, clear paths/doors/NPC fronts, and placing gameplay content (enemies, mini-boss, loot, quest markers) with the existing systems. Used by island-creator, demo-curator and placement-fixer. Turkish: hikâye, dekor, detay, yoğunluk, dağınık, alakasız, rastgele atılmış, yetim nesne, oda dekoru, ışık, fener, dik duran balta, yol kapatıyor.
---

# Island dressing

Load `level-rules` first (§1, §2, §5 roles incl. Lying / Leaning / Stuck / LightSource, §6, §7 density). Demo sets come
first (`demo-kit`); this skill is for adapting them and building what they do not cover.

## 1. Story (stage A → `story.md`)

- One sentence for the island ("a pirate fleet wrecked here and its crew rose as skeletons guarding the hoard").
- Per zone: what happened here, who lived or died here, what is left — and the 2–6 scenes that show it.
- Rooms: archetype, size **to the player and the fight** (no hall larger than its fight; corridors 3–4 m), the
  demo set it follows, its light mood, the way on.
- Quest tree: steps, marker places, rewards; fight rhythm (rest → fight → reward), difficulty by player count.
- No puzzle unless the mechanic is in `MAIN_GDD.md` (Skull Island: none, user 2026-11-12).

## 2. The test for every object

**Who put it here, and what were they doing?** No answer = orphan. An orphan is moved into a scene that wants it or
removed — never "spread out for detail". Examples of orphans: a shield and swords standing on a beach, a lone bucket
on grass, a chair with a crate on open ground, goods strewn around an NPC with no counter.

## 3. Story groups (vignettes)

- **Tight:** pieces 0.2–1.5 m apart, touching or leaning on each other.
- **Anchored** to what explains them: a wall, a door, a stall, a pier edge, a tree, a fire, a boat, a rock.
- **One activity, 4–15 pieces:** a main object, its tools, its materials, a seat or a light. Then empty ground.
- **Layered:** big at the back, medium in front, small on and against them.
- **Reads from the path:** front to the path, understood in one look.
- Variety is between groups; inside a group the props match.

Zone identity table (fits / not here): lookout (ladder, spyglass table, signal fire, weapon rack, bedroll / farm tools);
trade spot (counter with goods on it, stock behind, sign, awning / goods on the ground); beach (a few strong scenes:
abandoned camp, beached boat, fisher's spot, wreck debris on one tide line / unrelated props spread evenly); camp (fire,
logs, pot, bedrolls, supplies, a lean-to); graveyard (graves, stuck swords and markers with reason, candles, bones).

## 4. Orientation table (level-rules §5 roles)

| Object | Normal way | Never |
|---|---|---|
| axe, shovel, pickaxe, oar, broom, spear | Lying on floor/table, Leaning on a wall/barrel, Hung on a rack/hook, in a chopping block (Stuck) | upright alone on the floor |
| sword | in a rack or weapon stand, Lying, Hung, Stuck in a grave or a corpse pile | upright on a beach for no reason |
| shield | Hung on a wall, Leaning, Lying face up/down | balanced on its rim alone |
| plank, pole (not structure) | stacked Lying, Leaning on a wall | standing alone |
| book, map, cup, bottle | on a table/shelf (Stack), Lying | on the bare floor in a tidy room |
| barrel, crate, sack | Ground/Deck, stacked, a sack slumped against a crate | half in another, floating |
| skeleton, bones | Lying, sitting against a wall, in a pile | standing posed |

## 5. Light (LightSource)

Every light has its fixture: lantern + post (or bracket, or hook), torch in a wall bracket (`Mount`), candle on a table or
skull, brazier with coals, fire pit with logs, chandelier on a chain. A bare light on a bare post is a fault. Dark but
readable: warm amber, the way on lit, side rooms dimmer. Budget: shadowed lights few (the shadow atlas fills — 18 shadow
maps already overflow 2048²); most lights unshadowed; range sized to the room.

## 6. Detail density (stage F — the user's priority, "DETAY DETAY DETAY")

Target: at least the density of the demo set the room follows (`demo-kit` catalogue numbers). Without one (`level-rules` §7):

- **Floor:** a detail group per ≤ 8 m² — pebbles, gravel, bone bits, dry twigs, leaves, roots, mushrooms, broken
  planks, rope ends, rugs, debris along walls; denser at walls and corners, clear on the walking line.
- **Walls:** a piece every ≤ 3 m — shelves, hooks with tools, chains, banners, cracks, cobwebs, torches, niches with
  skulls or candles, wall decals.
- **Ceiling:** beams, chains, roots, stalactites, cobwebs, a chandelier in big rooms.
- **Outdoors:** rock groups at slope feet, logs and stumps, grass and flowers by ground, path-edge stones, shore debris.
- Variety: ≥ 12 distinct prefabs per zone/room, same ≤ 4 per zone, ≤ 2 side by side, uniform scale 0.92–1.08.

## 7. Room recipes (dungeon and interiors)

| Room | Main | Detail |
|---|---|---|
| Bone hall | tombs, sarcophagi, ossuary niches | bone piles, skulls, candles, cobwebs, broken urns |
| Store / treasure | shelves, crates, barrels, chests | sacks, coins spilt, rope, lanterns, ledger table |
| Fire room | brazier/forge, chimney, coal heaps | tongs, anvil, soot decals, ember glow |
| Arena | pillars, banners, weapon racks, sand floor | broken weapons Lying, shields Hung, blood decals, torches |
| Boss room | throne/altar, dais, statues | chains, braziers, rugs, a focal light; the follow demo is DungeonRealms `Demo_Hell_01` / `Demo_Forge_01` |
| Living room / cabin | bed, table, chairs, chest | bedroll, bucket, rope coil, saw on the wall, lantern, cup and book on the table |

## 8. Gameplay space

- Paths, doors, ladders, pier lanes, NPC fronts and the ship's boarding side stay clear (capsule r 0.4, h 1.8).
- Interactive spots are never hidden by dressing; the way on is lit and visible.
- Gameplay content (stage I): existing systems only — `DungeonEncounter` (enemy waves, doors), the quest sites, `LootChest`
  and loot, gather nodes; counts through `PlayerScaling` (AGENTS.md); server-authoritative; networked scene objects
  moved, never copied. A new mechanic is a task for the programmers, not for this skill.
