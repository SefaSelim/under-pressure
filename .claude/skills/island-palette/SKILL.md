---
name: island-palette
description: An island's own look in crewout — its colour palette, ground layers, vegetation species and ratios, forest density by numbers, grass colour, and the colour-fit pass that gives off-palette props (including the green gather-node trees) an island-specific material copy or leaves them out. Used by island-creator stages D and G and by demo-curator when adapting sets. Turkish: renk paleti, renk dengesi, ağaç çeşitliliği, sık orman, çimen rengi, sırıtan renk, materyal kopyası.
---

# Island palette

Load `level-rules` (§4 whitelist and style) first.

## 1. `palette.md` (stage D writes it, everyone reads it)

- **Story colours:** 4–6 named colours with the island's reason (Skull Island: dark wheat grass, olive leaves, bone
  white, rock grey, swamp brown; accent sickly green-yellow and torch amber). For each: hue range, value (brightness)
  range, saturation range — numbers, measured as below.
- **Ground layers:** sand, wet sand, grass, dirt path, rock, moss, swamp mud; which slope and height each covers.
- **Vegetation:** tree species and their share (e.g. fir 40 %, broadleaf 35 %, willow ≤ 1 in 8, dead/burnt 10 %),
  scale range (0.9–1.7), **density** per zone: canopy cover % and trees per hectare (a "forest" zone ≥ 60 % canopy
  unless the story says sparse), clearings by noise, path-edge bushes, tree-foot plants, shore reeds, grass detail
  density and colour.

## 2. Measuring colour

For a renderer: average its main texture × colour over the texels its UVs use (or the material's base colour when
untextured), in **linear** space (the project is Linear; a tint computed as an sRGB multiply darkens far less than
intended — tint = linear(target) / linear(albedo)). Convert to HSV. A piece fits when its hue is inside one palette
range and its value/saturation within the range ± 0.1. Fire, glow and small accents (< 0.3 m) may be outside.

**Rocks and cliffs follow the vegetation pack's style** (user review 2026-11-12, Skull Island): an island dressed with
Idyllic Fantasy Nature plants gets Idyllic `Cliff_0N` / `Rock_*` / `Stone_*`, not faceted Synty rocks (they read as a
grey-purple pile from another game). Few large rocks on the steepest faces only; grass (terrain layer + detail) stays up
the mountain to ~48° — the look wins over the "no grass above 34°" number.

## 3. Colour fit (stage G)

For every visible piece out of the palette:
1. **Island copy:** duplicate the material to `Assets/Art/<Island>/Materials/<name>_<Island>.mat`, tint it into the
   palette, assign it on the **scene instance** only. Pack materials and shared prefabs are never edited, so other
   islands and the harbor keep theirs. Gather-node trees (ForestTree, PohutukawaTree, PalmTree… — gameplay prefabs)
   get their island tint this way on the island's instances.
2. **Cannot be fixed by tint** (the colour is painted in the texture, a pattern stands out): switch the piece off and
   list a palette-fitting replacement for `island-creator`.
3. **Pink / missing shader** (a pack material not converted to URP): technical fault — convert it (URP Lit / the
   pack's URP shader) as an island copy, or leave the piece out. Never leave magenta in the scene.

Report: pieces checked, in palette, tinted, left out, pink fixed.

## 4. Grass and terrain colour

Terrain detail grass from the Idyllic brush prefabs as island copies (`Assets/Art/<Island>/Vegetation/Grass_0N_<tint>`),
`_PlanetAlign` 1, coverage mode, density by `palette.md`; none on paths, sand, pads or pond water. Terrain layer tint
by `diffuseRemapMax` in linear space (see §2).
