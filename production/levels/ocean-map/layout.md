# Ocean map — new canyon network (layout v1, 2026-11-28)

Status: **proposal for user approval**. Nothing in Unity or C# was changed. The data in §5 replaces
`NetNodes` / `NetEdges` / `CorrectRoute` in `Assets/Environment/Underwater/Editor/UnderwaterWorldBuilder.Network.cs`.
Frame: CanyonMapData map plane, world x (east +) and z (north +), metres. This is a flat seabed (y −12), not a sphere
planet, so the crewout planet-frame rules do not apply.

## 1. Kısa tanım (Türkçe)

Denizaltı başlangıç koridorundan (z −38 → 95, düz kuzey) çıkıp **İlk Oda**ya (C0) girer. Burada üç ağız açılır: sol,
orta, sağ. Orta ağız biraz daha geniştir ve dümdüz kuzeye gider. Ağ, örgülü bir nehir gibi üç kola ayrılır: **orta omurga**
(geniş, neredeyse düz) ve iki yanda zikzak çizen dar kollar. Kollar her ~180 m'de bir odada buluşur, sonra yeniden ayrılır.
En dışta iki uzun, dar dolambaç vardır: batıda **Batı Mağarası** (CFW), doğuda **Doğu Odası** (OEX). Bunlara giden
geçitlerde kısa yan (doğu/batı) dönüşler vardır, pusulada D/B lambaları kısa süre sarı yanar. Bütün yollar sonunda
**Kuzey Ön Odası**nda (CN) birleşir: biri güneyden düz, ikisi güneybatıdan ve güneydoğudan girer. Oradan tek, kısa bir
dar boğaz (taş kemerin altından) **istasyon** açıklığına (G) çıkar. İstasyona güneyden girilir.

- Çıkmaz yok: her geçit kuzeye ilerler ve her yol istasyona varır (9 yol). Hiçbir geçit güneye dönmez.
- **~7¼ dk:** orta omurga (C0 → CM1 → CM2 → CN), "içgüdüyle kuzeye" giden oyuncunun yolu.
- **~7½ dk:** ilk odada sola ya da sağa sapıp ilk buluşma odasında (CM1) omurgaya dönen yollar.
- **~7¾ dk:** yan kolda iki oda boyunca zikzak çizip CM2'de omurgaya dönen yollar.
- **~8 dk:** dış kollardan (Batı Mağarası / Doğu Odası ya da dış kavşaklar) CW3 / CE3 üzerinden ön odaya varan yollar.
- Derinlik: omurgada bir **sırt** (tırmanılır) ve bir **kemer** (altından geçilir), batı dolambacında bir kemer, doğu
  dolambacında bir sırt, istasyon boğazında "kapı" kemeri. Hepsi dekordur, yol kapatmaz.

## 2. Intent sheet and metrics

- **One feeling:** "I chose this way myself" — every split looks like a real choice, every route arrives.
- **Player goal:** reach the research station at the north. **Time on site:** 7¼–8 min at Half (3 m/s).
- **Guidance:** compass only (K green ≈ north). Shortest route = widest passages (half 12) and straight north. This is a
  width-and-heading cue, not a marker. Side branches are half 9–10, outer detours half 8.
- **Metrics used:** Half 3 m/s, turning radius ≈17 m at full wheel, no reverse. Bends ≥ 25 m, actual via bends ≥ ~60 m.
  Node kinks: ≤ 57° at junctions (junction disc 16.5 m, or 24 m where the builder opens a turning pocket; which one applies at
  OW2 and OE2 is NOT ASSESSED until sampled), ≤ 58° in clearings. Passage half 8–12 (+2.5 widening), clearings r 30–40 (+2),
  station r 38. Depth −8…+5 relative to the start, nose ≤10° (GDD "Sürüş"). The brief says seabed y −12, but the code now
  has `SeabedY = -6` (2026-11-28, keel ~4.4 m above the floor at start depth); see §9.

## 3. Bubble / ASCII top-down (north up, 1 col ≈ 12 m, rows not to scale)

```
 z(m)                              x: -250      -185   -94     0      92   185    255
 1300                                              [ G  istasyon ]
                                                         |   A3 kapı kemeri (CN-G)
 1190                                                 ( CN )  Kuzey Ön Odası
                                                 _/     |     \_
 1045                                     ( CW3 )       |       ( CE3 )
                                          /             |             \
  910            <OW2>____/          ( CM2 )            \____<OE2>
                 |  \                /  |  \                 /  |
                 |   \_____  ______/    |   \______  _______/   |
  ~795        A2 |         \/        A1 |          \/           | R2  (~770)
  735   (CFW)____/      ( CW2 )         |        ( CE2 )      (OEX)   690
           \              /             |            \          /
  550       <OW1>________/          ( CM1 )          \_______<OE1>
                \                 /    |    \                 /
                 \_______  ______/     |     \______  _______/
  370                  ( CW1 )        R1       ( CE1 )
                            \          |          /
  190                        \____ (  C0  ) _____/   İlk Oda (3 ağız)
                                       |
   95                                 [S]  start section x 0, z -38..95
    0                                spawn
```

Links (all go north): S–C0; C0–CW1, C0–CM1, C0–CE1; CW1–OW1, CW1–CM1; CE1–CM1, CE1–OE1; OW1–CW2, OW1–CFW;
OE1–CE2, OE1–OEX; CFW–OW2; OEX–OE2; CM1–CM2; CW2–CM2, CW2–OW2; CE2–CM2, CE2–OE2; OW2–CW3; OE2–CE3;
CM2–CN; CW3–CN; CE3–CN; CN–G. **18 nodes, 25 passages, 9 start→exit paths, no dead ends.**

Footprint: x −282…+287 (node rims; wall rocks add ~10–17 m), z −38…1340. Total passage length ≈ 5.12 km (+133 m start).

## 4. Paths (lengths)

Lengths are **straight-segment (chord) sums** through node centres and via points, from the spawn (z 0). The first 95 m
is the start section. The Catmull-Rom curve is 1–3 % longer than the chords, so add ~15–40 m per path. Exit = station centre
(the clearing rim is ~40 m earlier).

| # | Path | m | min @3 m/s | share of length within ±30° (±35°), by chords (≈) |
|---|---|---|---|---|
| R1 | S C0 CM1 CM2 CN G (**CorrectRoute**) | 1304.3 | 7.25 | 100 % (100 %) |
| R2 | S C0 CW1 CM1 CM2 CN G | 1348.7 | 7.49 | 100 % (100 %) |
| R3 | S C0 CE1 CM1 CM2 CN G | 1348.7 | 7.49 | 100 % (100 %) |
| R4 | S C0 CW1 OW1 CW2 CM2 CN G | 1391.2 | 7.73 | 100 % (100 %) |
| R5 | S C0 CE1 OE1 CE2 CM2 CN G | 1390.9 | 7.73 | 100 % (100 %) |
| R6 | S C0 CW1 OW1 CFW OW2 CW3 CN G | 1446.9 | 8.04 | 81.8 % (81.8 %) |
| R7 | S C0 CW1 OW1 CW2 OW2 CW3 CN G | 1450.4 | 8.06 | 93.3 % (93.3 %) |
| R8 | S C0 CE1 OE1 OEX OE2 CE3 CN G | 1448.5 | 8.05 | 83.3 % (83.3 %) |
| R9 | S C0 CE1 OE1 CE2 OE2 CE3 CN G | 1452.4 | 8.07 | 93.4 % (93.4 %) |

Range 1304–1452 m (7.25–8.07 min); all inside 1260–1530, far under the 1800 m ceiling. The shortest route is unique.
The sideways (>30°) legs are: OW1→CFW first leg 82 m at 37.6°, CFW→OW2 last leg 84 m at 44°, OE1→OEX first leg 71 m
at 37.5°, OEX→OE2 last leg 75 m at 43.9°, CW3→CN / CE3→CN last legs 98 / 96 m at ~46° (the last ~36 m of these
are inside the CN clearing).

## 5. Data (paste-ready, same format as the existing arrays)

```csharp
        static readonly NetNode[] NetNodes =
        {
            new NetNode("S",   0,    95,   CanyonMapData.NodeKind.Start, 0),
            new NetNode("C0",  0,    190,  CanyonMapData.NodeKind.Clearing, 32),
            new NetNode("CW1", -92,  370,  CanyonMapData.NodeKind.Clearing, 36),
            new NetNode("CE1", 92,   372,  CanyonMapData.NodeKind.Clearing, 34),
            new NetNode("OW1", -185, 550,  CanyonMapData.NodeKind.Junction, 0),
            new NetNode("CM1", 0,    550,  CanyonMapData.NodeKind.Clearing, 36),
            new NetNode("OE1", 185,  556,  CanyonMapData.NodeKind.Junction, 0),
            new NetNode("OEX", 255,  690,  CanyonMapData.NodeKind.Clearing, 30),
            new NetNode("CW2", -94,  730,  CanyonMapData.NodeKind.Clearing, 40),
            new NetNode("CE2", 92,   734,  CanyonMapData.NodeKind.Clearing, 38),
            new NetNode("CFW", -250, 735,  CanyonMapData.NodeKind.Clearing, 30),
            new NetNode("OW2", -188, 910,  CanyonMapData.NodeKind.Junction, 0),
            new NetNode("CM2", 0,    910,  CanyonMapData.NodeKind.Clearing, 38),
            new NetNode("OE2", 188,  914,  CanyonMapData.NodeKind.Junction, 0),
            new NetNode("CW3", -112, 1045, CanyonMapData.NodeKind.Clearing, 36),
            new NetNode("CE3", 112,  1048, CanyonMapData.NodeKind.Clearing, 34),
            new NetNode("CN",  0,    1190, CanyonMapData.NodeKind.Clearing, 34),
            new NetNode("G",   0,    1300, CanyonMapData.NodeKind.Station, 38),
        };

        static readonly NetEdge[] NetEdges =
        {
            new NetEdge("S",   "C0",  11, 3, 142),
            new NetEdge("C0",  "CW1", 10, -45, 272),
            new NetEdge("C0",  "CM1", 12, -4, 370),
            new NetEdge("C0",  "CE1", 10, 45, 273),
            new NetEdge("CW1", "OW1", 9,  -135, 455, -172, 520),
            new NetEdge("CW1", "CM1", 9,  -48, 465),
            new NetEdge("CE1", "CM1", 9,  47, 467),
            new NetEdge("CE1", "OE1", 9,  135, 457, 172, 526),
            new NetEdge("OW1", "CW2", 9,  -150, 630),
            new NetEdge("OW1", "CFW", 8,  -235, 615),
            new NetEdge("OE1", "CE2", 9,  140, 646),
            new NetEdge("OE1", "OEX", 9,  228, 612),
            new NetEdge("CFW", "OW2", 8,  -246, 850),
            new NetEdge("OEX", "OE2", 9,  260, 790, 240, 860),
            new NetEdge("CM1", "CM2", 12, -12, 670, 10, 790),
            new NetEdge("CW2", "CM2", 9,  -48, 822),
            new NetEdge("CW2", "OW2", 9,  -135, 812, -170, 876),
            new NetEdge("CE2", "CM2", 9,  46, 822),
            new NetEdge("CE2", "OE2", 9,  135, 815, 172, 880),
            new NetEdge("OW2", "CW3", 10, -150, 978),
            new NetEdge("OE2", "CE3", 10, 150, 981),
            new NetEdge("CM2", "CN",  12, 12, 1045),
            new NetEdge("CW3", "CN",  10, -70, 1122),
            new NetEdge("CE3", "CN",  10, 70, 1124),
            new NetEdge("CN",  "G",   11),
        };

        static readonly string[] CorrectRoute = { "S", "C0", "CM1", "CM2", "CN", "G" };

        // Depth spots (decor/feel, never blocking): (edge a, edge b, t along the edge 0..1, kind, length m).
        // ridge = seabed hump, ramps <= 8 deg; brief: top y -6 (seabed -12), but SeabedY is now -6 -> rise ~3-4 m
        //         above the local floor instead (user decides, layout.md §9). Length = whole hump incl. ramps.
        // arch  = rock arch over the passage, passable under at depth 0.
        static readonly (string a, string b, float t, string kind, float length)[] DepthSpots =
        {
            ("C0",  "CM1", 0.50f, "ridge", 100f),   // R1 spine, z ~370 between CW1 and CE1
            ("CM1", "CM2", 0.50f, "arch",  24f),    // A1 spine, z ~730 between CW2 and CE2
            ("CFW", "OW2", 0.30f, "arch",  22f),    // A2 west detour, straight north leg, z ~795
            ("OEX", "OE2", 0.34f, "ridge", 90f),    // R2 east detour, north leg, z ~775
            ("CN",  "G",   0.50f, "arch",  20f),    // A3 station gate, in the 34 m neck between CN and G
        };
```

No two edges share an (a, b) pair. Ids `S` and `G` are kept. `D1`–`D3` and every `DeadEnd` are gone.

## 6. Per-edge geometry (chords)

| Edge | half | chords: length m (heading from north, + east) | L m | max ° | est. min dz/ds |
|---|---|---|---|---|---|
| start | 10 | 133 (0) | 133 | 0 | 1.00 |
| S–C0 | 11 | 47.1 (+3.7), 48.1 (−3.6) | 95.2 | 3.7 | 0.99 |
| C0–CW1 | 10 | 93.5 (−28.8), 108.7 (−25.6) | 202.2 | 28.8 | 0.85 |
| C0–CM1 | 12 | 180.0 (−1.3), 180.0 (+1.3) | 360.1 | 1.3 | 1.00 |
| C0–CE1 | 10 | 94.4 (+28.5), 109.6 (+25.4) | 204.0 | 28.5 | 0.85 |
| CW1–OW1 | 9 | 95.3 (−26.8), 74.8 (−29.6), 32.7 (−23.4) | 202.8 | 29.6 | 0.84 |
| CW1–CM1 | 9 | 104.7 (+24.8), 97.6 (+29.5) | 202.3 | 29.5 | 0.84 |
| CE1–CM1 | 9 | 105.1 (−25.3), 95.4 (−29.5) | 200.5 | 29.5 | 0.84 |
| CE1–OE1 | 9 | 95.3 (+26.8), 78.3 (+28.2), 32.7 (+23.4) | 206.3 | 28.2 | 0.85 |
| OW1–CW2 | 9 | 87.3 (+23.6), 114.6 (+29.2) | 201.9 | 29.2 | 0.84 |
| OW1–CFW | 8 | 82.0 (−37.6), 120.9 (−7.1) | 202.9 | 37.6 | 0.76 |
| OE1–CE2 | 9 | 100.6 (−26.6), 100.2 (−28.6) | 200.8 | 28.6 | 0.85 |
| OE1–OEX | 9 | 70.6 (+37.5), 82.5 (+19.1) | 153.1 | 37.5 | 0.76 |
| CFW–OW2 | 8 | 115.1 (+2.0), 83.5 (+44.0) | 198.6 | 44.0 | 0.68 |
| OEX–OE2 | 9 | 100.1 (+2.9), 72.8 (−15.9), 75.0 (−43.9) | 247.9 | 43.9 | 0.68 |
| CM1–CM2 | 12 | 120.6 (−5.7), 122.0 (+10.4), 120.4 (−4.8) | 363.0 | 10.4 | 0.97 |
| CW2–CM2 | 9 | 102.9 (+26.6), 100.2 (+28.6) | 203.1 | 28.6 | 0.85 |
| CW2–OW2 | 9 | 91.7 (−26.6), 72.9 (−28.7), 38.5 (−27.9) | 203.1 | 28.7 | 0.85 |
| CE2–CM2 | 9 | 99.3 (−27.6), 99.3 (−27.6) | 198.6 | 27.6 | 0.86 |
| CE2–OE2 | 9 | 91.7 (+28.0), 74.8 (+29.6), 37.6 (+25.2) | 204.1 | 29.6 | 0.84 |
| OW2–CW3 | 10 | 77.9 (+29.2), 77.0 (+29.6) | 154.9 | 29.6 | 0.84 |
| OE2–CE3 | 10 | 77.0 (−29.6), 77.0 (−29.6) | 154.0 | 29.6 | 0.84 |
| CM2–CN | 12 | 135.5 (+5.1), 145.5 (−4.7) | 281.0 | 5.1 | 0.99 |
| CW3–CN | 10 | 87.7 (+28.6), 97.6 (+45.8) | 185.3 | 45.8 | 0.66 |
| CE3–CN | 10 | 86.8 (−28.9), 96.2 (−46.7) | 183.0 | 46.7 | 0.65 |
| CN–G | 11 | 110.0 (0) | 110.0 | 0 | 1.00 |

## 7. Self-check

**7.1 No south heading (dz/ds ≥ −0.05).** Every edge's control points (node, vias, node) have strictly increasing z, and
neighbouring Δz ratios are ≤ 2.3:1. For uniform Catmull-Rom this keeps z monotone (the Fritsch–Carlson bound needs ≤ 5:1),
so dz/dt > 0 everywhere. The estimated minimum dz/ds (last column above, cos(max chord heading + 3° overshoot)) is
**0.65 at worst** (CE3–CN). All edges pass. The worst heading anywhere is ~47°.
Every node kink also points north. At the four junctions the worst kink is 57° (OW2: CW2→OW2 −27.9° to OW2→CW3 +29.2°).
A 25 m arc cuts that corner by ~3.4 m, which fits inside the 11.5 m half width. By chords the two incoming passages are 69–72°
apart at OW2/OE2, so the builder would give them the 24 m pocket. The spline may bow them to ~79°, which would give
16.5 m instead; that is still drivable but NOT ASSESSED. If it must be certain, turn OW2/OE2 into small clearings (r 30).
Clearings take kinks up to 58°.

**7.2 Bends.** The largest heading change at a via is 42° (CFW–OW2 at (−246, 850)) over chords of 115 and 84 m, which gives
a radius of roughly 100 m or more. Every other via turns 30° or less. All are well over 25 m.

**7.3 Separation.** The rule is centre-line distance ≥ (h1+2.5)+(h2+2.5)+20, and node rim + passage + 20 for a passage
passing a clearing it does not use. **Exemption:** two passages that meet at a shared node may come closer within ~95 m of
that node. A 30° Y-merge only reaches full separation at ~93 m, so a rock fin narrows towards the rim. This happens at every
merge (C0, CM1, CM2, OW1/OE1, OW2/OE2, CN).

| Pair (no shared node) | where | min centre dist m | needed m | |
|---|---|---|---|---|
| C0–CM1 spine vs CW1 / CE1 | z 370 | 88 / 96 | 72.5 / 70.5 | ok |
| CM1–CM2 spine vs CW2 / CE2 | z 730 | 93 / 93 | 76.5 / 74.5 | ok |
| CM2–CN spine vs CW3 / CE3 | z 1045 | 124 / 100 | 72.5 / 70.5 | ok |
| CW1–CM1 vs C0–CM1 (shared CM1, ~98 m out) | z 465 | 46.1 | 46 | **marginal**: inside the chord/spline error, NOT ASSESSED |
| CE1–CM1 vs C0–CM1 (shared CM1, ~95 m out) | z 467 | 48.9 | 46 | ok |
| C0–CW1 / C0–CE1 vs C0–CM1 spine (shared C0, 95–103 m out) | z 270–280 | ~43–44 | 47 | **marginal**: the C0 three-mouth fan (~29° apart) only clears at ~105 m, NOT ASSESSED |
| OE1–CE2 vs OEX | z 690 | 139 | 63.5 | ok |
| CW2–OW2 vs CFW | z 812 | 115 | 63.5 | ok |
| CFW–OW2 vs CW2–OW2 (shared OW2, outside) | z 850 | 95 | 43 | ok |
| OEX–OE2 vs CE2–OE2 (shared OE2, outside) | z 860–880 | 49–79 | 43 | ok |
| OW1–CW2 vs CM1–CM2 spine | z 700 | 104 | 46 | ok |
| CW3–CN / CE3–CN vs spine (shared CN) | z 1122 | 75.6 / 64.5 | 46 | ok |
| CM2–CN vs OW2–CW3 / OE2–CE3 | z 980–1045 | > 120 | 46 | ok |

No passages cross. The graph is planar, and each passage touches only its own two nodes.
Clearings are ≥ 45 m of rock apart; the closest pair is CW2/CFW with 82 m.

**7.4 Lengths.** All 9 paths are 1304–1452 m (7.25–8.07 min). All are inside 1260–1530 and none is near 1800.

## 8. Pacing, critical path, audio

- **Critical path:** R1, the straight spine. **Optional:** everything else; all of it is a detour of 0.25–0.8 min, never a dead end.
- **Pacing (intensity):** start corridor (low) → C0, the three mouths (decision spike) → ridge R1 (small climb) → CM1 meeting room
  (rest) → arch A1 (duck under) → CM2 (rest) → CN antechamber: the side routes enter it sideways (compression) → 34 m neck
  under gate arch A3 (narrowest point) → G opens out (reveal, warm station lights). Outer detours: narrow (half 8) with
  sideways legs and yellow compass lamps → arch A2 / ridge R2 → wider clearings CW3 / CE3 (valley before the merge).
- **Audio cues (suggestions, not decided):** a hum or echo change in the clearings, the station sound first audible at CN.
  NOT decided; audio-director / user.

## 9. NOT ASSESSED / open for the user

- **Sampled checks NOT ASSESSED** (no shell in this run): dz/ds, separation and lengths are analytic chord figures. Before
  building, sample `SmoothLine` output in the Editor: per-edge min dz/ds, pairwise min distance, curve lengths.
- **Arch height ❓ (user decision):** "passable at depth 0" with the underside at +2 m means a pilot at +5 m (allowed) would
  hit it. Either the arch is a "duck under" feature (the underside +2 m, the sub must be ≤ ~0) or it never blocks at any
  allowed depth (the underside ≥ +5 m + hull top). The sub's hull height and its clearance over the −6 m ridge top are NOT ASSESSED.
- **Ridge height vs the real floor ❓:** the brief puts the seabed at y −12 and the ridge top at y −6. The code now has
  `SeabedY = -6`, so a ridge topping at −6 would be flat floor. The proposal is to express the ridge as a rise above the
  local floor: ~3–4 m (ramps 21–28 m at 8°). At start depth the keel is ~4.4 m above the floor, so the pilot must climb a
  little, and a deep pilot (−8, already on the sand) must climb clearly. The user decides the rise.
- **Compass threshold ❓:** the GDD has no half-angle for the K (green) lamp. The side braids run at 28.5–29.6° by chords,
  and the spline will pass 30° between vias. If the lamp flips at exactly ±30°, the side routes sit on the flicker line.
  Either the threshold is wider (e.g. ±35°/±40°) or the braid gets narrower (inner clearings at x ±80 instead of ±92,
  which shortens the long routes by ~15–20 m). The user decides.
- **Shortest is 7.25 min, not 7.0:** to bring it to ~7.0, move every node from CM2 northwards (CM2, OW2, OE2, CW3, CE3, CN, G)
  45 m south. That takes ~45 m off every path, giving 7.0–7.8 min, but the long routes then drop under 8 min. The spine is
  already almost straight, so it cannot be shortened on its own. Currently the bands are 7.25 / 7.5 / 7.75 / 8.05.
- **DepthSpots need new builder code:** `NetEdge` has no arch/ridge field. The tuple array is data only; building arches
  and ridges (and the seabed hump in `BuildSeabedTile`) is a programmer task.
- **Station entry:** `BuildStation` takes the first edge touching G as the entry direction. G has exactly one (CN→G, due north),
  so the station faces correctly.
- **Docs for the caller:** `MAIN_GDD.md` line 234 numbers (the network will be ~570 m wide and ~1.2 km long, with ~5.1 km
  of passages, 25 passages and no dead ends). Lines 235 (trap clearing), 237 (three dead ends) and 238 (station "in the
  top-right corner", shortest ~900 m) become obsolete. The ⬜ line 87 and line 236 also need updating, and there should be
  a `WORKLOG.md` entry. None of these was edited here. Nothing else in the GDD driving or chase text depends on the old
  layout's dead ends.
- Dressing / zone identities: this is a layout-only pass. Zone scenes (`island-dressing`) and demo-library groups do
  not apply to the procedural rock builder. Landmark names (Batı Mağarası, Doğu Odası, Kuzey Ön Odası) are suggestions.
