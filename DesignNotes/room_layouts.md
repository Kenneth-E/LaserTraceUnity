# Room / panel layout brainstorm

Problem: panels sit in plain rows/corners; set membership is only a row of 0.28-unit pips on a wall. Findings are from reading `LaserTraceSceneBuilder.BuildFacility`, `BuildAnnexWing`, `BuildSinkingStarWings`, `StoryRooms`, `StorySet`, `StoryPanel`, `FacilityDecor`.

## 1. What exists today

- `MakePanel` builds a kiosk sprite (order 5, colour white) + `ModeTrim` coloured by **puzzle kind** (Predict cyan, Route orange, Branch purple, not by set) + screen + a 3.5-radius point light of the same kind colour.
- `MakeSet(name,title,members,pipOrigin,tint)`: pips at `pipOrigin + i*0.42` on the north wall; `members[i].set = set`. The set tint (`litColor`) is used **only** by the pips.
- Cables chain `poweredBy` (P1→P2→…). They already link consecutive members, but they look the same for every set and run through the floor in plain rectilinear paths.
- Rooms are all axis-aligned rectangles joined by short corridors. Panels sit at 4 corners or on one row (y = -8.5, -25.5, ...). Sets are 2–5 members, spaced 2.2–7 units.
- `FacilityDecor` adds wing floor patterns, wall shadows, props (corners/mid-edges, avoids panels/cables/doors), door posts. Props are seeded, so adding more props changes positions only for new seeds.

## 2. Per-room table

Bounds are (xMin..xMax, yMin..yMax). "Pips" = set pip origin.

| Room | Size | Panels (position) | Set(s) | Today's issue / main idea |
|---|---|---|---|---|
| entrance | 10×10 (-5..5, -11..-1) | E1 (0,-2.5) | none | One lone kiosk by the north door. Make it a plinth with 3 cable stubs that fan to the wings (see L2). |
| corridor | 4×4 | none | none | Use as a "first vista" corridor (see A8). |
| hub | 12×9 (-6..6, 3..12) | HB1 (-2,5.2) HB2 (0,5.2) HB3 (2,5.2), H1 (0,9), C0 (4.2,7.6), B2 (4.2,4.8) | HubPrimer (HB1-3), pips (2.4,11.45) | HB row is clear but H1/C0/B2 are unrelated to it. Ring layout (see L1). |
| mirror_1 | 10×10 (-21..-11, 1..11) | M1 (-16,9.6), M2 (-16,2.4) | Mirror1 pips (-13.4,10.45) | Two panels at N and S centre, joined by a U cable. |
| mirror_2 | 10×10 (-34..-24) | M3 (-29,9.6), M4 (-29,2.4) | Mirror2 | Same shape as mirror_1: identical rooms. |
| mirror_3 | 12×12 (-48..-36, 0..12) | M5 (-46.5,6), M6 (-42,10.6) | Mirror3 pips (-38.5,11.5); gates tower | "Sanctum" has only two panels and a lot of space. |
| relay | 10×10 (11..21, 6..16) | R1 (13.2,14.6) R2 (18.8,14.6) R3 (18.8,7.4) R4 (13.2,7.4) | Relay pips (15.2,15.45) | 4 corners of a square, cable ring around the room. Gaps N (x 14.5–17.5) and E (y 7.5–9.5). |
| clockwork | 10×10 (11..21, -4..6) | C1 (14,4.6) C2 (18.8,4.6) C3 (18.8,-2.4) C4 (14,-2.4) | Clockwork pips (15.4,-3.55) | Identical layout to relay. |
| tower | 12×12 (-6..6, 16..28) | P1 (-3.5,19) P2 (3.5,19) P3 (3.5,23) P4 (-3.5,23), F1 (0,26.5) | Tower pips (-4.8,27.55) | Serpentine path; F1 is the capstone. Good candidate for a spiral. |
| vault | 9×6 (5..14, -12..-6) | V1 (11.5,-8), B1 (8.2,-9.25) | none | Two unrelated panels, B1 picks the chamber. |
| vault_east | 9×6 (14..23, -12..-6) | W1 (16.8,-9.25) W2 (20.5,-9.25) | VaultII (W1-4) pips (8,-6.9) in `vault` | The pips for W1-W4 are in a different room from W1/W2, W3/W4. |
| vault_south | 9×6 (5..14, -18..-12) | W3 (8.2,-15.6) W4 (11.4,-15.6) | VaultII | Same. |
| annex_a/b/c | 10×8 each (-21..-11, -34..-24, -47..-37; y -11..-3) | T1-3 (-13/-16/-19,-8.5), T4-6 (-26/-29/-32), T7-9 (-39/-42/-45) | Bounce, ReadTheRoom, Tap; pips (-16.4,-3.55) etc. | Three panels in a line at y=-8.5, each set a copy of the last. |
| gallery_1 | 12×8 (-6..6, -28..-20) | S1 (-4.4), S1B (-2.2), S2 (0), S3 (2.2), S4 (4.4) at y=-25.5 | Sleepers pips (-4.2,-20.55) | Straight row of 5. Door W at x=-6.25, door E at 6.25. |
| gallery_2 | 12×8 (-23..-11) | D1..D5 at y=-25.5 | OneWay pips (-17.84,-20.55) | Straight row. |
| gallery_5 | 12×8 (-40..-28) | G* at y=-25.5 | Garden | Row. |
| gallery_3 | 12×8 (11..23) | K0 (13,-22.5), K1..K5 at y=-25.8 | Echo | Row plus a K0 at the side. |
| gallery_4 | 12×8 (28..40) | TW1-2 CR0 at y=-22.4 (30.5/34/37.5); Q* at y=-26 | WedgePrimer, Cog | Two rows. The only room with two sets of different design. |
| star_prism | 10×10 (12..22, 17..27) | SP1-3 (y 18.8), NC1 (20.4,18.8), NC2 (20.4,21.6), XP1-3 (y 24.8) | PrismPrimer, StarPrism | Two sets, two rows, pips both at y 26.45 side by side (x 13.6 and 18.4): the pips of the two sets are in the same row and are easy to confuse. |
| star_clock_prism | 10×10 (-22..-12, 17..27) | XCP1 (-14.5,24.5) XCP2 (-19.5,24.5) XCP3 (-19.5,19.5) | Star_CP | L-shape of 3 panels: good. |
| star_relay_clock | 10×10 (24..34, 1..11) | XRC1 (26.5,8.5) XRC2 (31.5,6) XRC3 (26.5,3.5) | Star_RC | Triangle (door N, door S, east wall). |
| star_relay_prism | 12×12 (36..48, 0..12) | XRP1 (39.2,9) XRP2 (39.2,3) XRP3 (44.8,6) | Star_RP | Triangle. |
| star_singularity | 14×12 (-7..7, 32..44) | XC1 (-3.8,35.2) XC2 (3.8,35.2) XC3 (-3.8,40.5) XC4 (3.8,40.5) | Star_Core pips (-0.63,43.35) | Square of 4. |
| star_sleep_glass / echo_glass / clock_echo | 14×8 | SG1-3 (-14.5/-18/-21.5,-36.7); EG1-3; CE1-3 | Star_SG/EG/CE | Row / triangle. |
| star_south_triad | 16×8 (-8..8, -52..-44) | (not read in detail) | South triad set | Final room, a good "all three colours" display. |

### Constraints
- Panel ids are looked up by name (`Panel_E1`, ...) and by tests: keep `E1, H1, HB1-3, F1, V1, M1-M6, R1-4, C1-4, P1-4, B1, B2, C0, W1-4, T1-9, S*, D*, G*, K*`.
- Doors are named in `MakeDoor` and tests: `Door_Entrance, Door_West, Door_East, Door_Vault, Door_Tower, Door_M12, Door_M34, Door_VaultN/S, Door_Relay, Door_Clockwork, Door_Annex*, Door_Gallery*, Door_Star_*`. Keep names and positions of doors; cables hardcode door coordinates (e.g. `Cable_M2_DM12` ends at (-21.25,6)), so a panel move needs its cable points edited.
- Wall segments are hard-coded to leave gaps at door positions. A change in room shape means editing the `MakeWall` lines (each wall is 0.8 thick, snapped to integer tiles), `MakeFloor`, `StoryRooms.All` (map and banner), and `MakePointLight`.
- Panel `interactRange` 1.35 and the collider is 0.46×0.36; a panel must be walkable-around (>= 1.5 units of clearance).
- `StoryRooms.At` uses the first matching rect: do not make rooms overlap.
- Panel positions must be reachable in 2D with no jump; "vistas" are done by line of sight (windows/gaps in walls) and decor, not height.
- Decor uses seeded randomness; new decor should be deterministic (use `StableHash`).

## 3. Ideas

### (a) Making sets obvious
- **A1. Set-coloured kiosk frame.** `frameSr.color` is white today; tint it with the set's `litColor` (and the screen bezel). Panels of the same set look like siblings from across the room. Effort: tiny (do it in `MakeSet`, which already has `members[i]`).
- **A2. Set frame shape / notch count.** Add 1..N small "tab" squares on top of the kiosk (the member number: 1 dot, 2 dots...) giving order without words. Procedural white sprites, ordered by `members` index.
- **A3. Floor inlay line per set.** A 0.12-wide coloured strip following the cable path *under* the cable, in the set colour, dim until the set is solved (then glows). `MakeCable` already gets point lists; add `StoryCable.setTint` and a second `LineRenderer`/stretched sprite. Different sets in one room get different lines, so you see which panels belong together.
- **A4. Set altar / display wall.** A 2×1 console in the set colour with the pips on it (replace the north wall pip row with a larger "altar" in the middle of the room where the set's cables converge). On completion it pulses and its colour floods the room's light. Cable endpoints of each member run to the altar: "all cables lead to the altar".
- **A5. Panels on one structure.** Put a set's panels on a shared dais / plinth ring (a 3×3 darker floor rect in set colour) so the group is visually one object. Good for HB1-3, T1-3, XP1-3.
- **A6. Sequence arrows / numbering.** Arrow chevrons painted on the floor in set colour along the cable direction between members (pointing from member i to i+1); small numeral-pips (A2) show the order. No text.
- **A7. Per-wing floor tint is already there; add a "set ring" at the entry of each chamber** showing the set's pips at the doorway, so you know what set you are entering (`StoryDoor` has the door; mirror the pips).
- **A8. Two sets in one room: different shapes.** Where two sets share a room (`star_prism`: PrismPrimer & StarPrism, `gallery_4`: WedgePrimer & Cog), give each its own frame notch and colour and place them in opposite halves: separate by a low "rail" decor strip.

### (b) Making placement more interesting
- **B1. Alcove panels.** Recess a panel into a 2×2 wall notch with a dark floor patch and a small light cone. Walls are rectangles (`MakeWall`), so add 3 wall pieces per alcove and a short wall cap. Good for B2/C0 in the hub (already "East Hub alcove" in a comment, but not drawn as one).
- **B2. Visible-from-a-distance.** The panel glow is 3.5 radius; panels are visible only when you are in the room. Add windows (wall gaps with glass decor, no collider on glass, collider on the frame only for side bars) between corridor and room so you see a panel's glow before you can reach it. E.g. M5 seen through the Door_M34 gap while in mirror_2.
- **B3. Walk-around panels.** Put a panel on the *far* side of a free-standing partition wall (a 3-4 unit wall stub inside the room): the player sees the wall, must walk around. E.g. relay: a central divider (x 14.5-17.5, y 10.4-11.6), R2 on the other side.
- **B4. Facing pairs.** Two panels of the same set on opposite walls looking at each other (M1 north wall facing M2 south wall already roughly does this; make the kiosk sprites face inward by rotating 180° (as FacilityDecor already does for set-pieces) and put a floor line between them).
- **B5. Aha/Witness lines.** A set's panels aligned so that standing at a spot (marked by a floor ring) the cables, lights and a wall mark line up (e.g. three panels collinear with a floor arrow to the stand spot).
- **B6. Loops and shortcuts to hub.** The hub is a dead end for the wings; add return loops (one-way door closed from the far side; already `FacilityShortcuts` exists for shards) so wing exits come out next to the hub's panel for the next wing.
- **B7. Hidden panels.** One optional panel per wing behind a destructible/hidden slab revealed by a shard or set completion: the layout hints with a cable stub that ends at a wall.
- **B8. Panels embedded in the environment.** Gallery rows (S, D, G, K) go into wall niches in a gallery with the floor as a "nave": alternate panels on N and S walls (zigzag) instead of a row, so their cable crosses the room.

### (c) Room shapes beyond rectangles (using wall pieces + decor, collision is 2D)
- **C1. Ring hub.** Central pillar (3×3) in the hub with HB1-3 around it; H1 on the far side. You walk around the pillar, seeing one panel at a time.
- **C2. Cross room.** For tower/singularity: cut the four corners with 3×3 solid blocks (4 wall boxes + floor mask) so the room is a plus; P1/P2/P3/P4 go to the four tips, F1 at centre. Panel positions barely change (P at (±3.5, 19/23) fit the tips).
- **C3. L-shape.** For mirror_3 (12×12): block the south-east quadrant (x -42..-36, y 0..6) with a wall box; M5 around the corner from M6 and the door. Gate for door and cables: M5 (-46.5,6) is fine.
- **C4. Spiral.** Tower: an inner wall spiral, entering at the south and ending at F1 in the centre. Needs several wall segments; cables follow the corridor naturally (cable = the path). Highest effort.
- **C5. Split-level look.** Use darker floor + stair decor + railing sprites, with lights sorted under: pure decor, no collision. For gallery rooms: the panel row on a raised "stage" (a lighter rectangle with a front edge shadow).
- **C6. Gallery as nave.** Replace the 12×8 gallery with a 12×8 nave with columns every 3 units (collider-free decor columns at the wall line) so panels sit between columns.

## 4. Ranking (impact vs effort, no new art)

| Rank | Idea | Impact | Effort | Notes |
|---|---|---|---|---|
| 1 | A1 set-coloured frames + A2 order notches | high | very low | One loop in `MakeSet`. |
| 2 | A3 set-coloured floor inlay along cables | high | low | Re-use cable paths. |
| 3 | A4 set altar (pips on a console where the cables meet) | high | medium | Moves the pip origin; new small procedural console. |
| 4 | A6 floor chevrons along the cable | med-high | low | Decor from the cable point list. |
| 5 | A5 set dais | med-high | low | A tinted floor rect under each set's panels. |
| 6 | B3 partitions / B8 zigzag placement | high | medium | Edits positions + cables. |
| 7 | C1/C2 ring + cross shapes | high | medium-high | Wall rewrites per room. |
| 8 | B2 windows / vistas | high | medium | Walls + glass decor. |
| 9 | B1 alcoves | medium | medium | |
| 10 | C5 split-level decor | medium | medium | |
| 11 | C3 L-shape / C4 spiral | medium | high | |
| 12 | B6 loops, B7 hidden panels | medium | high | Needs gameplay/test changes. |

## 5. Recommended top 5 (no new art assets)

### T1. Set-coloured frames and order notches (A1+A2)
- `LaserTraceSceneBuilder.MakeSet`: inside the `for` loop, find `members[i].GetComponent<SpriteRenderer>()` and set `.color = Color.Lerp(Color.white, lit, 0.55f)`; add a child `Notch_k` (k = 0..i) using the `White` sprite sized 0.08×0.08, offset `(-0.2 + k*0.12, 0.42)`, set-lit colour, order 7. Keep `ModeTrim` as-is (kind colour). Make sure the StoryPanel Refresh doesn't overwrite the frame colour (it sets screen/trim/glow only; verify).
- Test impact: none (ids unchanged).

### T2. Set inlay line along the cables (A3)
- `StoryCable`: add `public Color setTint` and an optional "inlay" `SpriteRenderer` set built in `MakeCable`: stretched `White` sprite segments (0.14 wide, order 0, z -0.004, alpha 0.35) per segment, going under the cable. Lit alpha 1.0 when the cable's source panel is solved.
- `LaserTraceSceneBuilder.MakeCable` gets the tint from `source.set` (set after `MakeSet`; so build cables after sets or apply a post-pass `foreach cable: cable.SetInlay(cable.source.set.litColor)`). Inter-room cables (Door and Cable_D1_Hub) stay un-tinted.
- Optional in `FacilityDecor`: `AddSetInlays` post-pass instead of touching `StoryCable` (decor only, safe).

### T3. Set altar (A4)
- New `MakeAltar(Transform, StorySet, Vector2 pos, Sprite white)` in the builder: a 1.6×0.6 steel console (white sprite tinted dark) with an upper strip in set colour; moves pips from the north wall to the altar (`set.transform.position = pos`). `StorySet.Refresh` already updates the pips, so add a `litAura` Light2D toggled when `IsComplete`.
- Sample positions: relay (16,11) centre (cables currently loop the ring; add 4 spokes to the altar in set colour); clockwork (16,1); tower (0,21), the centre between P1-P4; mirror_1 (-16,6) between M1 and M2 (the cable U passes at x -12; the door cable at y=6 stays: put the altar at (-14,6)); hub primer: altar at (0,7.2) between HB row and H1.
- Constraint: the tests do not touch pip positions; keep `Set_*` names.

### T4. Floor chevrons and dais (A6+A5)
- `FacilityDecor`: new `AddSetMarkings(Transform root, Transform env)`: for each `StorySet`, (1) a dais: a `White` sprite rect, set colour alpha 0.12, bounding box of members + 1.2 margin, order 1 z -0.002; (2) chevrons: along each member→member cable, a repeated `>` sprite (cheap: a rotated `Decor_*` triangle or the `Circle`/`White` rotated 45° square clipped) every 1.5 units pointing along the path.
- Called from `Apply` after panels exist (it already collects `panels` positions).

### T5. Zigzag and partition placement for gallery rooms + relay (B8+B3)
- Gallery rooms (`BuildAnnexWing`): change `panelY` constant into `panelY + (i%2==0 ? 1.6f : -1.6f)` and the cable points accordingly (the cable code uses `new Vector2(sXs[i], panelY)`: replace with a helper `PY(i)`). Cables become zigzags; each room reads as a "wave" rather than a row.
- Relay: add `Wall_Relay_Div` at (16,11.0) size (3.0, 0.8) and swap R2/R3 so the cable runs around; `Cable_R2_R3` path changes only in x/y points.
- Keep Door positions (door gaps at y=cy and x ±6.25 unchanged).

## 6. ASCII sketches

### Hub (12×9) as ring + set altar (C1 + A4)
```
 y=12 +--------------[ Door_Tower ]--------------+
      |                                          |
      |        H1 (0,9)                          |
      |         |                    C0 (4.2,7.6)  alcove
 W    |   +-----+-----+                 |        |  E
 e    |   |   [###]   |  <- pillar      B2 (4.2,4.8)
 s  <-+   |   [###]   |                          +->
 t    |  HB1   HB2   HB3                         |
      |   (set colour A: altar at (0,7))         |
 y=3  +---------------[ corridor ]---------------+
```

### Relay (10×10): partition and altar
```
 y=16 +----------[N gap x14.5-17.5]--------------+
      |  R1 ----------------+   R2               |
      |  (13.2,14.6)   +---------+ (18.8,14.6)   |
      |                |  wall   |               |
      |                +---------+   ALTAR (16,11)  <- spokes in set colour
      |  R4 -----------------------  R3          >E gap y 7.5-9.5
      |  (13.2,7.4)                (18.8,7.4)    |
 y=6  +----------------------------------------+
```

### Gallery_1 (12×8): zigzag with order notches
```
 y=-20 +--------------------------------------+
       |   (pips on altar)    S1B       S3     |
       |  S1               S2        S4        |   <- alternate y = -24, -27
 W  <  |   .:  .::  .:::  .::::  ...          |  > E
       +--------------[ Door_Gallery ]---------+
        x -6          0                 +6
```

### Tower (12×12) as a cross (C2)
```
        +-----+  +-----+
        |  ## F1 ##  |      F1 (0,26.5) at the top tip
        +--+  F1  +--+
  P4 (-3.5,23)   P3 (3.5,23)
  P1 (-3.5,19)   P2 (3.5,19)
        +--+     +--+
        |##  gate  ##|
        +-----+-----+
```
(blocks `##` are 3×3 corner cut-outs; the doorways at W/E y=22 and N x=0 must stay open).

## 7. Order of work suggested
T1 → T2 → T4 (all decor-level, low risk, no test changes) → T3 (altar; adjusts pip origin) → T5 (changes cable points; re-run the facility tests that follow door/cable paths). Re-run `FacilityDecor` prop avoid lists since decor props avoid panels/cables but not the new altars/daises: add them to the `avoid` list in `AddProps`.
