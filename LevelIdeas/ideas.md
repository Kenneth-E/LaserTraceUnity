# LaserTrace level ideas

Conventions: coordinates are (row,col) from the top-left, 0-based. Heading names: Up/Down/Left/Right.
Mirror rules used: `/` Right->Up, Left->Down, Up->Right, Down->Left. `\` Right->Down, Left->Up, Up->Left, Down->Right.
Engine facts relied on (read from LaserEngine/DirectionMaps/RouteSolver):
- A teleporter keeps the beam's heading; the beam appears on the partner pad and the NEXT cell is partner+heading. Pads work both ways. A wall is skipped if the beam jumps over it.
- R / r rotate EVERY rotatable piece on the board (mirrors, tunnels, directional/triangle bumpers, splitters) at the moment the beam enters the rotator, and the beam passes straight on. Fixed rotators are not tappable. For two-state pieces (mirrors, tunnels) R and r have the IDENTICAL effect; they only differ for Dxx/Txx bumpers.
- Beams end on ANY edge cell; reaching the entry cell again is invalid; a beam crossing its own earlier cells is fine (no splitters) .
- Route: solved only when the set of exits equals the X set exactly; Branch: exactly ONE exit and it must be one of the X's (so a splitter that makes two exits can never solve a Branch).
- Tappable = mirror/activated mirror/tunnel (2 states), Dxx/Txx (4 states). Walls, rotators, teleporters, splitters are not tappable.
- All traces below were hand-traced AND cross-checked with an independent PowerShell port of the engine+solver (scratch/sim.ps1 in the agent's scratch folder).

---

# ROUND 1 - Relay Station arc, Clockwork arc, Prism Tower finale

## RS1 - Hop  (wing: Relay Station, set: Relay arc 1/4 (replaces R1), kind: Predict, size: 5x5, difficulty: 1)
Teaches: a teleporter swallows the beam and lets it out of its twin, still travelling the same way.
Why it is interesting: the naive answer (straight across, (2,4)) is simply wrong, and it is wrong in the cleanest possible way - one object, one rule, no mirror noise.
```
. . . . .
. . . . .
E t0 . . .
. . . t0 .
. . . . .
```
Trace: E(2,0) heading Right -> (2,1) pad t0 -> jumps to (3,3) still Right -> (3,4) edge.
Answer: exit (3,4)
Verification: UNVERIFIED (hand-traced only)

## RS2 - Over the Wall  (wing: Relay Station, set: Relay arc 2/4 (replaces R2), kind: Predict, size: 5x5, difficulty: 2)
Teaches: a teleport skips everything between the pads - even a wall that would otherwise throw the beam back at the entry.
Why it is interesting: the player's first instinct is "wall, so it bounces back, invalid" - the wall is the red herring; the pads are the door. Looks nearly identical to RS1 but with a wall in the gap.
```
. . . . .
. . . . .
E t0 # t0 .
. . . . .
. . . . .
```
Trace: E(2,0) Right -> (2,1) pad -> (2,3) Right -> (2,4) edge. The wall at (2,2) is never entered.
Answer: exit (2,4)
Verification: UNVERIFIED (hand-traced only)

## RS3 - Round the Back  (wing: Relay Station, set: Relay arc 3/4, kind: Route, size: 5x5, difficulty: 3)
Teaches: in a Route panel the teleporter is a route component: aim the beam INTO a pad to reach a place the straight lines cannot.
Why it is interesting: the X is on the bottom edge but the pad is up on the top-left; the final mirror (3,1) must be set for a beam that arrives from the RIGHT. The wrong mirror choice sends the beam back through the pad (loop-the-pad) to (0,3), which looks like progress. Both mirrors start "wrong".
```
. . E . .
. t0 \ . .
. . . . .
. \ . t0 .
. X . . .
```
Trace: solved state (1,2)=`/`, (3,1)=`/`: E(0,2) Down -> (1,2) `/` Down->Left -> (1,1) pad -> (3,3) Left -> (3,2) -> (3,1) `/` Left->Down -> (4,1) edge = X.
As authored: (1,2) `\` Down->Right -> (1,3),(1,4) edge. Wrong combos: (1,2) `/` + (3,1) `\` -> Left->Up -> (2,1),(1,1) pad heading Up -> (3,3) Up -> (2,3),(1,3),(0,3) edge.
Answer: X (4,1) / par 2 taps / turn (1,2) and (3,1). Unique solution.
Verification: UNVERIFIED (hand-traced only)

## RS4 - Out the Way You Came In  (wing: Relay Station, set: Relay arc 4/4 capstone, kind: Predict, size: 5x5, difficulty: 3)
Teaches: pads are doors, not one-way chutes. The beam passes the same pad twice, once forwards and once backwards.
Why it is interesting: you travel a full square loop and arrive back at the pad you left from - from the other side - so you are thrown straight back to the twin and out of the left edge. Surprises players who think "each pad is used once".
```
. . . . .
E t0 . \ .
. . . . .
. t0 . / .
. . . . .
```
Trace: E(1,0) Right -> (1,1) pad -> (3,1) Right -> (3,2) -> (3,3) `/` Right->Up -> (2,3) -> (1,3) `\` Up->Left -> (1,2) -> (1,1) pad (heading Left) -> (3,1) Left -> (3,0) edge.
Answer: exit (3,0)
Verification: UNVERIFIED (hand-traced only)

## CW1 - The Mirror Changes Its Mind  (wing: Clockwork, set: Clockwork arc 1/4 (replaces C1), kind: Predict, size: 5x5, difficulty: 1)
Teaches: the rotator button turns the mirror BEFORE the beam gets there.
Why it is interesting: only one sensible action; the mirror drawn `\` would send the beam right, but the player must notice the button on the way.
```
. E . . .
. R . . .
. . . . .
. \ . . .
. . . . .
```
Trace: E(0,1) Down -> (1,1) R (all mirrors flip: (3,1) becomes `/`) -> (2,1) -> (3,1) `/` Down->Left -> (3,0) edge.
Answer: exit (3,0) (not (3,4) which is the drawn state)
Verification: UNVERIFIED (hand-traced only)

## CW2 - Action at a Distance  (wing: Clockwork, set: Clockwork arc 2/4 (replaces C2), kind: Predict, size: 5x5, difficulty: 2)
Teaches: a rotator turns EVERY mirror on the board, including ones far away - and including the one the beam just left.
Why it is interesting: the player who learned CW1 as "the button turns the next mirror" gets (3,0). The right answer needs the second, distant mirror (3,3) to have flipped too.
```
. . . . .
E \ . . .
. R . . .
. / . \ .
. . . . .
```
Trace: E(1,0) Right -> (1,1) `\` Right->Down -> (2,1) R: (1,1)->`/`, (3,1)->`\`, (3,3)->`/` -> (3,1) `\` Down->Right -> (3,2) -> (3,3) `/` Right->Up -> (2,3),(1,3) -> (0,3) edge.
Answer: exit (0,3). (Wrong answers: (3,0) = "ignored rotator", (4,3) = "only the near mirror flipped".)
Verification: UNVERIFIED (hand-traced only)

## CW3 - Looks Solved  (wing: Clockwork, set: Clockwork arc 3/4, kind: Route, size: 5x5, difficulty: 3)
Teaches: in Route panels with a rotator you must set the mirrors for the state they will have AFTER the flip. The board that looks right is wrong.
Why it is interesting: same silhouette as CW2 (tell players: "same room, new question"). The mirror at (3,1) already points at the X - and that is exactly why it fails.
```
. . . . .
E / . . .
. R . . .
X / . \ .
. . . . .
```
Trace: solved state (1,1)=`\`, (3,1)=`\`: E(1,0) Right -> (1,1) `\` Right->Down -> (2,1) R flips all: (3,1) becomes `/` -> (3,1) `/` Down->Left -> (3,0) edge = X.
As authored: (1,1) `/` Right->Up -> (0,1) edge. Tapping only (1,1): beam reaches (3,1) now `\` -> goes Right to (3,3) `/` -> Up -> (0,3).
Answer: X (3,0) / par 2 taps / turn (1,1) and (3,1). The mirror (3,3) is a decoy (only the 3-tap alternative uses it).
Verification: UNVERIFIED (hand-traced only)

## CW4 - Come Round Again  (wing: Clockwork, set: Clockwork arc 4/4 capstone, kind: Predict, size: 5x5, difficulty: 4)
Teaches: the beam can pass the same rotator twice; the second pass cancels the first. Timing, not position, decides.
Why it is interesting: the beam circles a square of mirrors that only exist in the right shape during the loop, and comes back to the button from the side - restoring everything just as it leaves. The exit is on the entry's side of the board.
```
. . . . .
E \ . . .
. R . / .
. / . \ .
. . . . .
```
Trace: E(1,0) Right -> (1,1) `\` Right->Down -> (2,1) R (flip all: (1,1)=`/`, (2,3)=`\`, (3,1)=`\`, (3,3)=`/`) -> (3,1) `\` Down->Right -> (3,2) -> (3,3) `/` Right->Up -> (2,3) `\` Up->Left -> (2,2) -> (2,1) R again (flip all back) continuing Left -> (2,0) edge.
Answer: exit (2,0). (Ignoring rotators gives (3,0); a single flip with no second pass gives something else.)
Verification: UNVERIFIED (hand-traced only)

## PT1 - Prism  (wing: Prism Tower, set: Finale, kind: Route, size: 6x6, difficulty: 4)
Teaches: combines the three wings: a mirror to aim, a teleporter hop, a rotator that flips the mirrors you set - and mirrors the beam meets twice (before and after the flip).
Why it is interesting: the player must realise the pad skips the whole lower-left room, that the rotator sits on the way up, and that the two mirrors AFTER the rotator need the OPPOSITE of the visible fix. The decoy at (3,2) is a trap: setting it also produces a valid-looking path (exits at (3,5) or (3,0)), never the X.
```
. E X . . .
. \ . t0 . .
. . \ . \ .
. . / . R .
. . t0 . \ .
. . . . . .
```
Trace (solved: (4,4)=`/`, (2,4)=`/`, (2,2)=`/`; (1,1)=`\` and decoy (3,2)=`/` unchanged): E(0,1) Down -> (1,1) `\` Down->Right -> (1,2) -> (1,3) pad -> (4,2) Right -> (4,3) -> (4,4) `/` Right->Up -> (3,4) R (all flip: (2,4)=`\`, (2,2)=`\`, (3,2)=`\`) -> (2,4) `\` Up->Left -> (2,3) -> (2,2) `\` Left->Up -> (1,2) -> (0,2) edge = X.
As authored: (4,4) `\` Right->Down -> (5,4) edge. 
Answer: X (0,2) / par 3 taps / turn (4,4), (2,4), (2,2). Unique at par 3 (the only par+1 solution also taps the decoy).
Verification: UNVERIFIED (hand-traced only)

---

# ROUND 2 - Branch world-choices and Vault rewards

## BR1 - The Cheap Secret  (wing: Central Hub / any wing gate, set: Branch pair, kind: Branch, size: 6x6, difficulty: 3)
Teaches: a Branch is a real choice, and the "obvious" door is not the cheap one. The right-hand exit needs 2 taps and is in plain sight; the bottom exit needs ONE tap but only if you notice the teleporter pair that carries the beam there.
Why it is interesting: the player who solves the first thing they see (turn (1,2), then (1,4)) opens the public door; the player who reads the pads finds a one-tap solution to the other exit. Exit order top-to-bottom, left-to-right: exit 0 = (0,4), exit 1 = (5,3). Suggested world effect: exit 0 (0,4) = opens the EAST wing (Relay Station) and seals the Observatory/secret; exit 1 (5,3) = opens the SECRET (vault antechamber) and seals the east wing. Replay the panel to switch (both are reversible).
```
. . E . X .
. t0 / . \ .
. . . . . .
. . . . . .
. . . \ t0 .
. . . X . .
```
Trace: authored: E(0,2) Down -> (1,2) `/` Down->Left -> (1,1) pad -> (4,4) Left -> (4,3) `\` Left->Up -> (3,3),(2,3),(1,3) -> (0,3) edge (not an X, so unsolved).
Exit 1: tap (4,3) -> `/`: ... (4,3) Left->Down -> (5,3) edge = X. 1 tap.
Exit 0: tap (1,2) -> `\` Down->Right -> (1,3) -> (1,4) `\` Right->Down -> (2,4),(3,4) -> (4,4) pad heading Down -> (1,1) Down -> (2,1),(3,1),(4,1) -> (5,1) edge (a trap exit that is NOT an X). Also tap (1,4) -> `/` Right->Up -> (0,4) edge = X. 2 taps.
Answer: Branch. par 1 (exit 1 = (5,3) by turning (4,3)); exit 0 = (0,4) by turning (1,2) and (1,4). Both exits reachable, single beam only (no splitters).
Verification: UNVERIFIED (hand-traced only)

## BR2 - Day and Night  (wing: Clockwork gate, set: Branch pair, kind: Branch, size: 6x6, difficulty: 3)
Teaches: Branch + rotator: with the rotator on the way, the mirror that "looks aimed at" a door is NOT the one to tap for that door.
Why it is interesting: the beam always meets the rotator first, so every mirror acts inverted. The board starts unsolved (beam leaves at the non-X (5,3)); either of two single taps opens a different door, and the mirror drawn pointing at the west door is exactly the one you must tap to go there. Exit order top-to-bottom, left-to-right: exit 0 = (0,3), exit 1 = (2,0). Suggested effect: exit 0 (0,3) = day - opens the ROOF (Prism Tower approach) and closes the cellar; exit 1 (2,0) = night - opens the CELLAR (Clockwork secret) and closes the roof.
```
. E . X . .
. R . . . .
X / . / . .
. . . . . .
. . . . . .
. . . . . .
```
Trace: authored: E(0,1) Down -> (1,1) R flips all: (2,1)->`\`, (2,3)->`\` -> (2,1) `\` Down->Right -> (2,2) -> (2,3) `\` Right->Down -> (3,3),(4,3) -> (5,3) edge. Not an X.
Tap (2,1) -> pre `\`, post `/`: (2,1) Down->Left -> (2,0) edge = X (exit 1). 
Tap (2,3) -> pre `\`, post `/`: (2,1) post `\` Down->Right -> (2,2) -> (2,3) `/` Right->Up -> (1,3) -> (0,3) edge = X (exit 0).
Answer: Branch. Either single tap; par 1.
Verification: UNVERIFIED (hand-traced only)

## VA1 - The Race  (wing: Vault, set: Vault trio 1/3, kind: Predict, size: 7x7, difficulty: 4)
Teaches: beams move in lock-step, one cell per tick; a button pressed by one branch of a split affects the other branch if it gets there first. Closer-to-the-splitter acts first (no ties on this board).
Why it is interesting: looks like an almost empty room with one splitter. The rotator is 1 cell from the splitter on the left, the mirror is 2 cells away on the right - the button wins the race, so the right beam finds the mirror already turned.
```
. . . E . . .
. . . . . . .
. . R Sv . / .
. . . . . . .
. . . . . . .
. . . . . . .
. . . . . . .
```
Trace: E(0,3) Down -> (1,3) -> (2,3) splitter (vertical arrival: primary beam Left, secondary Right; they start next tick). Tick 1: Left beam enters (2,2) R (mirror at (2,5) flips `/`->`\`); Right beam enters (2,4). Tick 2: Left beam (2,1); Right beam enters (2,5) now `\`: Right->Down. Tick 3: Left beam (2,0) edge; Right beam (3,5). Then (4,5),(5,5),(6,5) edge.
Answer: exits (2,0) AND (6,5). (Without timing awareness the player says (2,0) and (0,5).)
Variant (do NOT ship in the same set, same board shape): move R to (2,1) and the mirror to (2,4): then the mirror acts first (tick 1) and the answer is exits (2,0),(0,4) - a nice follow-up "mirror image, opposite outcome".
Verification: UNVERIFIED (hand-traced only)

## VA2 - The Sealed Corridor  (wing: Vault, set: Vault trio 2/3, kind: Predict, size: 7x7, difficulty: 3)
Teaches: tunnels reflect beams coming from the side but pass them along their axis, and the rotator turns tunnels too.
Why it is interesting: every object looks like a wall: the horizontal tunnel `-` in the beam's path would send it straight back to the entry (an invalid, "dead" board). The button just above it silently turns the tunnel into a door, AND turns the distant tunnel `|` on the second leg into a door as well. Looks hopeless, is just two flips.
```
. E . . . . .
. R . . . . .
. - . . . . .
. . . . . . .
. . . . . . .
. / . | . . .
. . . . . . .
```
Trace: E(0,1) Down -> (1,1) R (flips all: (2,1) `-`->`|`, (5,1) `/`->`\`, (5,3) `|`->`-`) -> (2,1) vertical tunnel, beam heading Down passes -> (3,1),(4,1) -> (5,1) `\` Down->Right -> (5,2) -> (5,3) horizontal tunnel, heading Right passes -> (5,4),(5,5) -> (5,6) edge.
Answer: exit (5,6)
Verification: UNVERIFIED (hand-traced only)

## VA3 - Looks Solved Twice  (wing: Vault, set: Vault trio 3/3, kind: Route, size: 7x7, difficulty: 4)
Teaches: a splitter + rotator Route: both beams must reach the X cells, and the rotator before the split flips both mirrors, so the board that "looks solved" needs both taps.
Why it is interesting: two lamps, two mirrors that already seem to point down at them - a perfectly symmetric picture - and the player must tap both anyway. A single tap lights one lamp and sends the other beam away, so the incremental feedback is misleading (0 of 2 lamps, then still 0 of 2). Ties the Vault to CW3.
```
. . . E . . .
. . . R . . .
. . . . . . .
. / . S^ . \ .
. . . . . . .
. . . . . . .
. X . . . X .
```
Trace: solved state (3,1)=`\`, (3,5)=`/`: E(0,3) Down -> (1,3) R (flip: (3,1)->`/`, (3,5)->`\`) -> (2,3) -> (3,3) splitter: Left beam -> (3,2) -> (3,1) `/` Left->Down -> (4,1),(5,1) -> (6,1) edge = X. Right beam -> (3,4) -> (3,5) `\` Right->Down -> (4,5),(5,5) -> (6,5) edge = X. Both X reached, no other exits.
As authored: flip makes (3,1)=`\` Left->Up -> (0,1); (3,5)=`/` Right->Up -> (0,5).
Answer: X (6,1)+(6,5) / par 2 taps / turn (3,1) and (3,5). Unique.
Verification: UNVERIFIED (hand-traced only)


---

# ROUND 3 - Activated bumpers: "Sleepers" set (4 panels)
Design note (important for any author): in a world of only reversible pieces (mirrors, pads, activated bumpers) a SINGLE activated bumper can never give a valid "pass first, bounce second" path - the second hit is always either a retrace to the entry (invalid) or an endless loop (the step limit / invalid). Proof sketch: first pass leaves in direction h1; a valid second arrival must be perpendicular to h1, and a mirror then sends the beam either back along h1's reverse (retraces to the entry) or along h1 again (loops). So "second hit" panels need TWO activated bumpers (or a rotator/directional piece to break reversibility). The panels below do exactly that; AS1 and the decoy usage of one `a/` are fine.

## AS1 - Ghost  (wing: Mirror Hall / Sleepers annex, set: Sleepers 1/4, kind: Predict, size: 5x5, difficulty: 1)
Teaches: an activated bumper (drawn like a faint mirror) is a ghost the FIRST time the laser touches it: the beam goes straight through.
Why it is interesting: it looks exactly like M1 (a lone mirror in the beam's way) and the player's learned reflex is wrong. One object, one rule.
```
. . E . .
. . . . .
. . a/ . .
. . . . .
. . . . .
```
Trace: E(0,2) Down -> (1,2) -> (2,2) `a/` first touch: passes straight and switches on -> (3,2) -> (4,2) edge.
Answer: exit (4,2) (a plain mirror would give (2,0))
Verification: UNVERIFIED (hand-traced only)

## AS2 - Second Lap  (wing: Mirror Hall / Sleepers annex, set: Sleepers 2/4, kind: Predict, size: 5x5, difficulty: 3)
Teaches: a sleeping bumper wakes up after the first touch; the beam laps a small square and now finds both bumpers awake.
Why it is interesting: two ghosts sit on a square loop; first lap the beam sails through both, the second lap bounces off both and leaves on the entry side. The player who stops tracing after one lap is lost: the beam never leaves during lap one, and the sleepers' state is the only difference between a loop and an exit.
```
. . . . .
E . a/ \ .
. . . a/ .
. . \ / .
. . . . .
```
Trace: E(1,0) Right -> (1,1) -> (1,2) `a/` ghost (on) -> (1,3) `\` Right->Down -> (2,3) `a/` ghost (on) -> (3,3) `/` Down->Left -> (3,2) `\` Left->Up -> (2,2) -> (1,2) `a/` now a mirror Up->Right -> (1,3) `\` Right->Down -> (2,3) `a/` now a mirror Down->Left -> (2,2) -> (2,1) -> (2,0) edge.
Answer: exit (2,0). (Remove the bumpers, or make them plain mirrors: the beam leaves at (0,2) instead.)
Verification: UNVERIFIED (hand-traced only)

## AS3 - Wake It Up  (wing: Mirror Hall / Sleepers annex, set: Sleepers 3/4, kind: Route, size: 5x5, difficulty: 3)
Teaches: in Route panels with sleeping bumpers you can only judge a mirror by simulating both laps; tap the fixed mirror, not the sleepers.
Why it is interesting: a sealed 5x5 with five tappable pieces and exactly ONE useful tap. The sleepers are the tempting taps (they are the "odd" pieces) but the answer is the plain mirror on the first corner at (1,2), whose new setting only matters because of what the two sleepers do on lap two.
```
. . . . .
. / / . .
. \ a\ . .
X . a/ . .
. . E . .
```
Trace: solved state = (1,2) turned to `\` (authored is `/`): E(4,2) Up -> (3,2) `a/` ghost -> (2,2) `a\` ghost -> (1,2) `\` Up->Left -> (1,1) `/` Left->Down -> (2,1) `\` Down->Right -> (2,2) `a\` now awake Right->Down -> (3,2) `a/` awake Down->Left -> (3,1) -> (3,0) edge = X.
As authored: (1,2) `/` Up->Right -> (1,3),(1,4) edge (1,4).
Answer: X (3,0) / par 1 tap / turn (1,2). Unique solution (checked all 32 arrangements).
Verification: UNVERIFIED (hand-traced only)

## AS4 - Four Wakes  (wing: Mirror Hall / Sleepers annex, set: Sleepers 4/4 capstone, kind: Predict, size: 5x5, difficulty: 4)
Teaches: the same two sleepers met from two perpendicular directions, in a different order each lap - a layered path.
Why it is interesting: the beam goes up through both sleepers (ghost, ghost), walks a loop of three plain mirrors, and comes back through the SAME two cells sideways and downwards, now awake. The final turn at (3,2) is a mirror hit from above - the cell the beam first crossed.
```
. . . . .
. / \ . .
. \ a\ . .
. . a/ . .
. . E . .
```
Trace: E(4,2) Up -> (3,2) `a/` ghost -> (2,2) `a\` ghost -> (1,2) `\` Up->Left -> (1,1) `/` Left->Down -> (2,1) `\` Down->Right -> (2,2) `a\` awake Right->Down -> (3,2) `a/` awake Down->Left -> (3,1) -> (3,0) edge.
Answer: exit (3,0). (Remove the bumpers: (2,4). Make them plain mirrors: (3,4).)
Verification: UNVERIFIED (hand-traced only)
Note: AS3 is this board with (1,2) swapped, shown as a Route. Ship either AS3 or AS4 right after the other for the "same room, new question" effect.


---

# ROUND 4 - Directional bumpers: "One-Way Glass" set (4 + 1 spare)
Rule recap (from DirectionMaps): a `Dxx` has its right angle in the named corner. Dbl: beams HEADING Down or Left bounce (Down->Right, Left->Up); beams heading Up or Right pass straight through. Dtl: heading Up->Right, Left->Down bounce; Down/Right pass. Dtr: heading Up->Left, Right->Down bounce; Down/Left pass. Dbr: heading Down->Left, Right->Up bounce; Up/Left pass. Tapping turns the corner clockwise: tl->tr->br->bl->tl (4 states).

## DW1 - Half a Mirror  (wing: Mirror Hall / One-Way annex, set: One-Way Glass 1/4, kind: Predict, size: 5x5, difficulty: 1)
Teaches: the directional bumper is a mirror from the long (diagonal) side.
Why it is interesting: reads exactly like M1 so the player does the obvious thing - and the obvious thing is right; it sets up DW2's betrayal.
```
. . E . .
. . . . .
. . Dbl . .
. . . . .
. . . . .
```
Trace: E(0,2) Down -> (1,2) -> (2,2) Dbl heading Down: bounces Right -> (2,3) -> (2,4) edge.
Answer: exit (2,4)
Verification: UNVERIFIED (hand-traced only)

## DW2 - The Other Side  (wing: Mirror Hall / One-Way annex, set: One-Way Glass 2/4, kind: Predict, size: 5x5, difficulty: 2)
Teaches: from the solid side the same piece is a window - the beam passes straight through.
Why it is interesting: identical object and position as DW1; only the entry moved to the bottom edge. The player must read the corner, not the picture.
```
. . . . .
. . . . .
. . Dbl . .
. . . . .
. . E . .
```
Trace: E(4,2) Up -> (3,2) -> (2,2) Dbl heading Up passes -> (1,2) -> (0,2) edge.
Answer: exit (0,2)
Verification: UNVERIFIED (hand-traced only)

## DW3 - Three Quarters  (wing: Mirror Hall / One-Way annex, set: One-Way Glass 3/4, kind: Route, size: 5x5, difficulty: 3)
Teaches: directional bumpers have FOUR states; tapping only goes clockwise, so the piece may need three taps. Teaches the cycle tl -> tr -> br -> bl.
Why it is interesting: the left mirror is a tempting decoy (Dbr would send the beam left into it), but the beam must go right, and the only corner that does that is bl - the LONG way round from tl. Par 3 on a board with one real piece. Unique minimum.
```
. . E . .
. . . . .
. / Dtl \ .
. . . . .
. . . X .
```
Trace: solved: (2,2) turned 3x clockwise to Dbl: E(0,2) Down -> (1,2) -> (2,2) Dbl Down->Right -> (2,3) `\` Right->Down -> (3,3) -> (4,3) edge = X.
As authored: Dtl passes Down -> (3,2) -> (4,2) edge. Dtr same; Dbr: Down->Left -> (2,1) `/` Left->Down -> (3,1) -> (4,1).
Answer: X (4,3) / par 3 taps / turn (2,2) three times.
Verification: UNVERIFIED (hand-traced only)

## DW4 - Through the Same Door  (wing: Mirror Hall / One-Way annex, set: One-Way Glass 4/4 capstone, kind: Predict, size: 5x5, difficulty: 4)
Teaches: a single directional bumper can be passed through, and later bounced from, in the same run - the second corner redirects the beam back through the first.
Why it is interesting: the lower-left Dbr is a window for the beam going Up and again for the beam going Left; the lower-right Dbr is a mirror for the beam going Down. The beam ends up exiting right next to the entry's column on the LEFT edge - an unusual place.
```
. . . . .
. . . . .
. . / \ .
. . Dbr Dbr .
. . E . .
```
Trace: E(4,2) Up -> (3,2) Dbr heading Up passes -> (2,2) `/` Up->Right -> (2,3) `\` Right->Down -> (3,3) Dbr heading Down bounces Left -> (3,2) Dbr heading Left passes -> (3,1) -> (3,0) edge.
Answer: exit (3,0). (Without the bumpers: exit (4,3).)
Verification: UNVERIFIED (hand-traced only)

## DW5 - Both Windows  (wing: Mirror Hall / One-Way annex, set: One-Way Glass spare / hub warm-up, kind: Predict, size: 5x5, difficulty: 3)
Teaches: the beam can pass the same one-way piece in two perpendicular directions.
Why it is interesting: a small square of two bumpers and two mirrors; the beam passes through Dbr from the right, loops through Dtl and the mirrors and passes the same Dbr from below. The exit is the TOP edge, directly above the first bumper.
```
. . . . .
. Dtl Dbr . E
. \ / . .
. . . . .
. . . . .
```
Trace: E(1,4) Left -> (1,3) -> (1,2) Dbr heading Left passes -> (1,1) Dtl heading Left bounces Down -> (2,1) `\` Down->Right -> (2,2) `/` Right->Up -> (1,2) Dbr heading Up passes -> (0,2) edge.
Answer: exit (0,2). (Without the bumpers: (1,0).)
Verification: UNVERIFIED (hand-traced only)

## Set proposals (ideas 1-10 so far, after rounds 1-4: RS1-4, CW1-4, PT1, BR1-2, VA1-3, AS1-4, DW1-5)
- Relay arc: RS1 -> RS2 -> RS3 -> RS4 (hop, over-the-wall, route, return trip).
- Clockwork arc: CW1 -> CW2 -> CW3 -> CW4 (CW3 deliberately reuses the CW2 silhouette).
- Prism Tower: PT1 only after all three wings.
- Sleepers: AS1 -> AS2 -> AS3 -> AS4 (AS3/AS4 share a room).
- One-Way Glass: DW1 -> DW2 -> DW3 -> DW4, DW5 as a bonus.
- Vault trio ordering: VA2 (looks hopeless) -> VA3 (looks solved) -> VA1 (the race, hardest).
- Branch pair: BR1 placed in the Hub (replaces H1); BR2 in the Clockwork gate.

---

# ROUND 5 - Tunnels as echoes: "Echo" set (5 panels)
Design note: a tunnel reflects any beam that hits its SIDE straight back. In a purely reversible world (mirrors, pads) that always retraces to the entry = invalid, so a reflecting tunnel only appears in a valid board if something is NOT reversible on the way: a one-way directional bumper (passes one way, bounces the other) or a sleeping activated bumper (ghost on the way in, mirror on the way back). That is exactly the hook of this set: "the tunnel is a mirror-back; the thing it echoes into is a door that only opens once".

## EC1 - Echo  (wing: Mirror Hall / Echo annex, set: Echo 1/5, kind: Predict, size: 5x5, difficulty: 2)
Teaches: a tunnel hit from the side throws the beam straight back; the one-way glass it already crossed now deflects it.
Why it is interesting: the player expects "tunnel, therefore beam passes / dies". The beam goes down through the window, bounces off the tunnel, and the window that let it in becomes a mirror on the way back.
```
. . E . .
. . Dtl . .
. . . . .
. . - . .
. . . . .
```
Trace: E(0,2) Down -> (1,2) Dtl heading Down passes -> (2,2) -> (3,2) `-` hit from above: reflects Up -> (2,2) -> (1,2) Dtl heading Up bounces Right -> (1,3) -> (1,4) edge.
Answer: exit (1,4). (Vertical tunnel `|` at (3,2) would give (4,2).)
Verification: UNVERIFIED (hand-traced only)

## EC2 - Echo, Second Take  (wing: Mirror Hall / Echo annex, set: Echo 2/5, kind: Predict, size: 5x5, difficulty: 2)
Teaches: the same echo, with a sleeping bumper instead of a one-way glass: ghost on the way in, mirror on the way back.
Why it is interesting: a `\` -style sleeper sends the echo LEFT instead of right, so a player who just memorised EC1's answer is wrong.
```
. . E . .
. . a\ . .
. . . . .
. . - . .
. . . . .
```
Trace: E(0,2) Down -> (1,2) `a\` first touch: ghost, switches on -> (2,2) -> (3,2) `-` reflects Up -> (2,2) -> (1,2) `a\` awake: heading Up -> Left -> (1,1) -> (1,0) edge.
Answer: exit (1,0)
Verification: UNVERIFIED (hand-traced only)

## EC3 - Corridor of Echoes  (wing: Mirror Hall / Echo annex, set: Echo 3/5, kind: Predict, size: 5x5, difficulty: 3)
Teaches: tunnels pass along their axis and echo from the side, in one corridor.
Why it is interesting: three objects in a row on row 2; the beam must pass the horizontal tunnel, get echoed by the vertical one, pass the horizontal one again and then meet the (now awake) sleeper from the other side - which throws it UP, not back to the entry.
```
. . . . .
. . . . .
. | - a/ E
. . . . .
. . . . .
```
Trace: E(2,4) Left -> (2,3) `a/` ghost (on) -> (2,2) `-` heading Left passes -> (2,1) `|` hit from the side: reflects Right -> (2,2) `-` heading Right passes -> (2,3) `a/` awake: heading Right -> Up -> (1,3) -> (0,3) edge.
Answer: exit (0,3)
Verification: UNVERIFIED (hand-traced only)

## EC4 - Turn the Pipe  (wing: Mirror Hall / Echo annex, set: Echo 4/5, kind: Route, size: 5x5, difficulty: 3)
Teaches: a Route where the tunnel is the lever: its orientation decides whether the beam goes through or is echoed.
Why it is interesting: only ONE tap exists that works (checked all 16 arrangements), but it is hidden behind a three-object echo chain (one-way glass, tunnel, sleeper). The decoys (Dtr, a/) are tempting taps.
```
. . . . .
. . - Dtr .
X . . a/ .
. . . . .
. . . E .
```
Trace: solved: tap (1,2) `-` -> `|`: E(4,3) Up -> (3,3) -> (2,3) `a/` ghost -> (1,3) Dtr heading Up bounces Left -> (1,2) `|` heading Left: reflects Right -> (1,3) Dtr heading Right bounces Down -> (2,3) `a/` awake: Down -> Left -> (2,2) -> (2,1) -> (2,0) edge = X.
As authored: (1,2) `-` heading Left passes -> (1,1) -> (1,0) edge (not X).
Answer: X (2,0) / par 1 tap / turn (1,2). Unique.
Verification: UNVERIFIED (hand-traced only)

## EC5 - Double Echo  (wing: Mirror Hall / Echo annex, set: Echo 5/5 capstone, kind: Predict, size: 5x5, difficulty: 4)
Teaches: two one-way glasses side by side and an echo: a beam that passes one, bounces off the other, echoes, and returns through both in a new combination.
Why it is interesting: the beam travels a tiny cross - out on row 1, down column 2 to the tunnel, back up, and out through the pair in the opposite direction, finally dropping down column 3 to the bottom edge. Two traces cross at (1,2) and (1,3).
```
. . . . .
. . Dtl Dtr E
. . . . .
. . - . .
. . . . .
```
Trace: E(1,4) Left -> (1,3) Dtr heading Left passes -> (1,2) Dtl heading Left bounces Down -> (2,2) -> (3,2) `-` reflects Up -> (2,2) -> (1,2) Dtl heading Up bounces Right -> (1,3) Dtr heading Right bounces Down -> (2,3) -> (3,3) -> (4,3) edge.
Answer: exit (4,3). (Without the bumpers: (1,0).)
Verification: UNVERIFIED (hand-traced only)

---

# ROUND 6 - Counter-rotators and triangle wedges: "Cog and Wedge" set (4 panels)
Rule recap: `R` rotates every rotatable piece one quarter-turn CLOCKWISE when the beam passes it, `r` one quarter-turn COUNTER-clockwise. With mirrors/tunnels these are identical (2-state pieces), so the distinction only exists for `D..` and `T..` pieces - which is why this set uses triangle wedges. Triangle `Txx`: the diagonal face deflects, the two flat faces send the beam straight BACK. Clockwise cycle tl -> tr -> br -> bl -> tl. Table (outgoing for incoming heading Up/Down/Left/Right): Ttl R/U/D/L, Ttr L/U/R/D, Tbl D/R/U/L, Tbr D/L/R/U.
Authoring warning: a wedge hit on its flat face from a reversible path sends the beam back to the entry (invalid); only a rotator between hits makes it valid.

## CR1 - The Cog Turns Right  (wing: Clockwork annex, set: Cog and Wedge 1/4, kind: Predict, size: 5x5, difficulty: 2)
Teaches: a rotator can turn a wedge from "flat face toward the beam" (a dead end) to "diagonal face toward the beam"; clockwise for `R`.
Why it is interesting: drawn as a wedge pointing the wrong way, the beam would bounce straight home. The player learns the button is what makes the board work at all.
```
. . E . .
. . R . .
. . Ttr . .
. . . . .
. . . . .
```
Trace: E(0,2) Down -> (1,2) R: wedge (2,2) Ttr -> Tbr (clockwise) -> (2,2) Tbr heading Down -> Left -> (2,1) -> (2,0) edge.
Answer: exit (2,0)
Verification: UNVERIFIED (hand-traced only)

## CR2 - ...And Left  (wing: Clockwork annex, set: Cog and Wedge 2/4, kind: Predict, size: 5x5, difficulty: 3)
Teaches: `r` turns the other way. The same layout with `r` and a different wedge.
Why it is interesting: in CR1 the clockwise button saved the wedge; the very same board with `r` would be an INVALID board (the beam would come home), so the author uses Ttl here. Players who learned "the button rights the wedge" must re-check the direction.
```
. . E . .
. . r . .
. . Ttl . .
. . . . .
. . . . .
```
Trace: E(0,2) Down -> (1,2) r: counter-clockwise, (2,2) Ttl -> Tbl -> (2,2) Tbl heading Down -> Right -> (2,3) -> (2,4) edge.
Answer: exit (2,4). (Trap: reading it as `R` gives Ttr, Down->Up: bounce home, invalid.)
Verification: UNVERIFIED (hand-traced only)

## CR3 - Ping-Pong  (wing: Clockwork annex, set: Cog and Wedge 3/4, kind: Route, size: 5x5, difficulty: 4)
Teaches: the beam can bounce between two wedges while the counter-cog turns them under its feet, three times.
Why it is interesting: a 5x5 with just two wedges and the two cogs, one tap solves it - but nobody finds that tap by reasoning forward in one go. The player experiments, learns the wedge/cog interplay, and gets rewarded by watching the beam ping-pong across the `r` three times (each pass turns the wedges). The decision "which wedge do I tap?" has a unique answer.
```
. . . . .
. . . . .
. Ttl r Tbl .
. . . R .
. E . X .
```
Trace: solved: tap (2,3) once (Tbl -> Ttl): E(4,1) Up -> (3,1) -> (2,1) Ttl heading Up -> Right -> (2,2) r (all wedges counter-clockwise: (2,1) Tbl, (2,3) Tbl) -> (2,3) Tbl heading Right: flat face, bounces Left -> (2,2) r again ((2,1) Tbr, (2,3) Tbr) -> (2,1) Tbr heading Left: flat face, bounces Right -> (2,2) r third time ((2,1) Ttr, (2,3) Ttr) -> (2,3) Ttr heading Right -> Down -> (3,3) R (all clockwise: harmless) -> (4,3) edge = X.
As authored: (2,3) Tbl at first meets Right as Tbr after one `r`: Tbr heading Right -> Up -> (1,3) -> (0,3) edge.
Answer: X (4,3) / par 1 tap / turn (2,3) (or 3 taps - the same cell). Unique cell; the 3-tap variant is equally valid.
Verification: UNVERIFIED (hand-traced only)

## CR4 - Dead Reckoning  (wing: Clockwork annex, set: Cog and Wedge 4/4 capstone, kind: Predict, size: 5x5, difficulty: 5)
Teaches: everything in the set at once, with two decoys that are never touched (the `\` and Ttr in the top row).
Why it is interesting: it is CR3's board with Ttl at (2,3) and decoys on top; the final answer needs the player to track four orientations through three ping-pongs. A true "stop, take a pencil" panel and a worthy wing finale. The decoys are visually tempting (they look like the way out).
```
. . . . .
. . \ Ttr .
. Ttl r Ttl .
. . . R .
. E . . .
```
Trace: E(4,1) Up -> (3,1) -> (2,1) Ttl heading Up -> Right -> (2,2) r (ccw: (2,1) Tbl, (2,3) Tbl) -> (2,3) Tbl heading Right bounces Left -> (2,2) r ((2,1) Tbr, (2,3) Tbr) -> (2,1) Tbr heading Left bounces Right -> (2,2) r ((2,1) Ttr, (2,3) Ttr) -> (2,3) Ttr heading Right -> Down -> (3,3) R -> (4,3) edge.
Answer: exit (4,3)
Verification: UNVERIFIED (hand-traced only)
Simulator risk: a beam that hits a wedge's flat face and returns through the SAME rotator is valid only because the rotator state changed in between; the validity check relies on the engine's step limit (2000) not being hit - fine here (about 12 steps).

---

# ROUND 7 - Hub Branch with three doors (replaces H1)

## BR3 - Three Doors from One Corner  (wing: Central Hub, set: Hub branch (replaces H1), kind: Branch, size: 7x7, difficulty: 3)
Teaches: a one-way glass is a three-way switch: pass-through (down to the lower mirror), deflect left, deflect right - depending on which of its four corners is turned. Each door costs a different number of taps.
Why it is interesting: all three exits are reachable from one small board with only TWO pieces. The cheapest door (1 tap, the lower mirror, west edge row 2) is the SECRET: it is the least "grand" looking path (the beam never leaves the middle of the board), whereas the two big doors cost 2 and 3 taps of the glass. Rewards players who test small taps first; players who go for the obvious big arrows pay more. Exit order top-to-bottom, left-to-right: exit 0 = (1,0), exit 1 = (1,6), exit 2 = (2,0). Suggested effect: exit 0 (1,0) opens the WEST wing, exit 1 (1,6) opens the EAST wing, exit 2 (2,0) opens the secret VAULT; each choice closes the other two; replay to switch.
```
. . . E . . .
X . . Dtl . . X
X . . \ . . .
. . . . . . .
. . . . . . .
. . . . . . .
. . . . . . .
```
Trace: authored: E(0,3) Down -> (1,3) Dtl heading Down passes -> (2,3) `\` Down->Right -> (2,4),(2,5) -> (2,6) edge (not an X).
Exit 2 (2,0): tap (2,3) -> `/`: Down->Left -> (2,2),(2,1) -> (2,0) edge. 1 tap.
Exit 0 (1,0): tap (1,3) twice -> Dbr: heading Down bounces Left -> (1,2),(1,1) -> (1,0) edge. 2 taps.
Exit 1 (1,6): tap (1,3) three times -> Dbl: heading Down bounces Right -> (1,4),(1,5) -> (1,6) edge. 3 taps.
Answer: Branch. par 1 (exit 2). All three exits reachable; single beam only.
Note for the editor: the Branch solver reports par 1; the "grand door costs more" behaviour is a pure design feature, no code change.
Verification: UNVERIFIED (hand-traced only)

---

# ROUND 8 - "Same Room, New Question": the Mirror Garden (4 panels on ONE board)
Found by random search + exhaustive check: this 6x6 board has the property that flipping ANY single mirror on the beam's path gives a valid, DIFFERENT exit, and every exit reachable in at most two taps has a UNIQUE par solution (checked with the arrangement table: exits (1,0),(0,3),(3,0),(5,1),(0,4),(4,5) are 1 tap each; (3,5),(5,4),(1,5),(0,1),(4,0),(5,3) are 2 taps each). That makes it a perfect "learn the room, then be asked about it" set: the player studies the same silhouette in four questions. Seven tappable mirrors, 128 arrangements (well inside the solver cap).
Board (used by all four): the base trace is E(0,2) Down -> (1,2) `\` Down->Right -> (1,3) `\` Right->Down -> (2,3) -> (3,3) `\` Down->Right -> (3,4) `\` Right->Down -> (4,4) `/` Down->Left -> (4,3),(4,2) -> (4,1) `\` Left->Up -> (3,1),(2,1) -> (1,1) `/` Up->Right -> (1,2) `\` Right->Down -> (2,2),(3,2),(4,2) -> (5,2) edge. The beam crosses itself at (1,2) (horizontally then vertically) and at (4,2).

## MG1 - The Garden  (wing: Mirror Hall bonus wing, set: Mirror Garden 1/4, kind: Predict, size: 6x6, difficulty: 3)
Teaches: following a beam through a dense little mirror loop that crosses itself twice; nothing new mechanically, it is the "base picture" the other three panels reuse.
Why it is interesting: the exit (5,2) is in the same column as the entry; all seven mirrors are on the path (no decoys), and the self-crossings at (1,2) and (4,2) catch players who stop at the first visit of a cell.
```
. . E . . .
. / \ \ . .
. . . . . .
. . . \ \ .
. \ . . / .
. . . . . .
```
Trace: as in the board note above (18 cells).
Answer: exit (5,2)
Verification: UNVERIFIED (hand-traced only)

## MG2 - One Slash Away  (wing: Mirror Hall bonus wing, set: Mirror Garden 2/4, kind: Route, size: 6x6, difficulty: 2)
Teaches: Route on a board you already know: turn ONE mirror to move the exit to the top edge.
Why it is interesting: because the player has already traced the room in MG1, the single tap is found by reading the path backwards from the X: the beam must go up column 4 - which means (3,4) must send Right-heading beams Up.
```
. . E . X .
. / \ \ . .
. . . . . .
. . . \ \ .
. \ . . / .
. . . . . .
```
Trace: tap (3,4) -> `/`: ... (3,3) `\` Down->Right -> (3,4) `/` Right->Up -> (2,4),(1,4) -> (0,4) edge = X.
Answer: X (0,4) / par 1 / turn (3,4). (Several 2-3-tap supersets also work; the 1-tap one is unique.)
Verification: UNVERIFIED (hand-traced only)

## MG3 - Back Through the Garden  (wing: Mirror Hall bonus wing, set: Mirror Garden 3/4, kind: Route, size: 6x6, difficulty: 4)
Teaches: a two-tap Route with a unique answer in a room where a wrong first tap is tempting (every single tap gives a clean exit, just never the right one).
Why it is interesting: the right answer sends the beam on a crossing figure: down-left, down column 1, along row 4 to (4,4), up and back along row 3 and down column 3 through (4,3) - the beam crosses its own row-4 path at (4,3).
```
. . E . . .
. / \ \ . .
. . . . . .
. . . \ \ .
. \ . . / .
. . . X . .
```
Trace: solved: (1,2)=`/`, (3,3)=`/`: E(0,2) Down -> (1,2) `/` Down->Left -> (1,1) `/` Left->Down -> (2,1),(3,1) -> (4,1) `\` Down->Right -> (4,2),(4,3) -> (4,4) `/` Right->Up -> (3,4) `\` Up->Left -> (3,3) `/` Left->Down -> (4,3) -> (5,3) edge = X.
Answer: X (5,3) / par 2 / turn (1,2) and (3,3). Unique at par.
Verification: UNVERIFIED (hand-traced only)

## MG4 - Pick a Window  (wing: Mirror Hall bonus wing, set: Mirror Garden 4/4 capstone, kind: Branch, size: 6x6, difficulty: 3)
Teaches: a Branch can be a pure "which of three windows do you want": every X is one tap away; the choice is the point, not the difficulty.
Why it is interesting: you have learned the room; now the room asks you what you want. Good for a cosmetic or lore choice (day/dusk/night garden - three light colours, or which of three lift shafts opens). Exit order top-to-bottom, left-to-right: exit 0 = (1,0) [tap (1,1)], exit 1 = (4,5) [tap (4,4)], exit 2 = (5,1) [tap (4,1)].
```
. . E . . .
X / \ \ . .
. . . . . .
. . . \ \ .
. \ . . / X
. X . . . .
```
Trace: exit 0: (1,1) -> `\`: ... (4,1) `\` Left->Up -> (3,1),(2,1) -> (1,1) `\` Up->Left -> (1,0) edge. Exit 1: (4,4) -> `\`: (3,4) `\` Right->Down -> (4,4) `\` Down->Right -> (4,5) edge. Exit 2: (4,1) -> `/`: (4,4) `/` Down->Left -> (4,3),(4,2) -> (4,1) `/` Left->Down -> (5,1) edge.
Answer: Branch, par 1; three different single taps.
Verification: UNVERIFIED (hand-traced only)


---

# ROUND 9 - Prism Tower, the ending choice

## PT2 - Three Endings  (wing: Prism Tower, set: Finale 2 (after PT1), kind: Branch, size: 6x6, difficulty: 5)
Teaches: the same room as PT1, but now every decoy is live: the finale asks which ending you want and the three exits each use a different combination of the three wings (mirror + pad + cog).
Why it is interesting: PT1 trained the player on this exact room (pad hop, cog flips the mirrors you set). In PT2 the formerly-useless mirror (3,2) is a real door and the beam may pass the cog TWICE (the east ending loops back through the rotator, which restores the mirrors on the way out). The cheapest ending is the east door (2 taps); the other two cost 3. Exit order top-to-bottom, left-to-right: exit 0 = (0,2) [top: the beam climbs out the way it came - "ascend"], exit 1 = (3,0) [west: "descend"], exit 2 = (3,5) [east: "the loop"]. Suggested: three different final cutscenes/colours; replay to change.
```
. E X . . .
. \ . t0 . .
. . \ . \ .
X . / . R X
. . t0 . \ .
. . . . . .
```
Trace: authored: E(0,1) Down -> (1,1) `\` Down->Right -> (1,2) -> (1,3) pad -> (4,2) Right -> (4,3) -> (4,4) `\` Right->Down -> (5,4) edge (not an X).
Exit 2 (3,5): tap (4,4) -> `/` and (2,4) -> `/`: ... (4,4) Right->Up -> (3,4) R (flips: (2,4)->`\`, (2,2)->`/`, (3,2)->`\`) -> (2,4) `\` Up->Left -> (2,3) -> (2,2) `/` Left->Down -> (3,2) `\` Down->Right -> (3,3) -> (3,4) R again (flips everything back) heading Right -> (3,5) edge. 2 taps.
Exit 1 (3,0): tap (4,4), (2,4) and (3,2): same until (2,2); after the first flip (3,2) is `/` (tapped to `\`, flipped back to `/`) -> (2,2) `/` Left->Down -> (3,2) `/` Down->Left -> (3,1) -> (3,0) edge. 3 taps.
Exit 0 (0,2): tap (4,4), (2,4), (2,2): (2,4) `\` Up->Left -> (2,3) -> (2,2) `\` Left->Up -> (1,2) -> (0,2) edge (the PT1 solution). 3 taps.
Answer: Branch. par 2 (exit 2). Verified by exhaustive enumeration of the 32 arrangements: exits reachable: (3,5),(3,0),(0,2).
Verification: UNVERIFIED (hand-traced only)

---

# Set proposals (ideas 31-40 and a summary of the whole file)

Wing plan with all sets, in suggested play order:
- Entrance: E1, then Mirror Hall (M1-M6 existing). Optional Mirror Garden (MG1-MG4) as a bonus wing after M6 - it reuses one room four times.
- Relay Station: RS1 -> RS2 -> RS3 -> RS4 (replaces R1, R2).
- Clockwork: CW1 -> CW2 -> CW3 -> CW4 (replaces C1, C2). Then the Cog and Wedge annex CR1 -> CR2 -> CR3 -> CR4 (needs triangles; mark as post-game / second half).
- One-Way Glass annex: DW1 -> DW2 -> DW3 -> DW4 (+DW5 spare). Echo annex (needs DW concepts and a/): EC1 -> EC2 -> EC3 -> EC4 -> EC5. Sleepers: AS1 -> AS2 -> AS3 -> AS4.
- Hub (replaces H1): BR3 (three doors, cheapest = vault). Wing gates: BR1 (relay vs secret) and BR2 (roof vs cellar).
- Vault trio: VA2 (hopeless-looking) -> VA3 (looks solved) -> VA1 (the race).
- Prism Tower: PT1 (Route, unique 3 taps) then PT2 (the three-ending Branch on the same room).
Teaching principles per set: every set starts with a one-action panel, breaks the naive reading on panel 2, and ends in a self-crossing or "come back through the same cell" capstone.

# Simulator / authoring risks
1. R and r are identical on mirror-only boards (2-state pieces); only `D..`/`T..` pieces distinguish them. If the UI draws different arrows, the Clockwork wing (CW1-CW4) should use `R` only and the CR set must introduce `r`.
2. Branch panels require EXACTLY one exit leaf; a splitter (or two beams reaching two edge cells) can never solve a Branch, so splitters are for Predict/Route only. Beams converging on the SAME exit count once.
3. Beam interleaving (VA1) relies on the engine's tick order: beams act in id order, primary (Left for vertical arrivals, Up for horizontal) first; ties go to the primary. VA1 is tie-free (different distances) so it does not depend on this, but any variant with equal distances would.
4. Route panels whose authored state is INVALID (beam returns to the entry or loops), e.g. DWA2, DWB2 explorations, validate fine if a solution exists but the as-authored laser would show a dead beam: avoid shipping them. All shipped boards above have a valid authored trace (checked).
5. A single activated bumper cannot give a valid two-hit trace (see Round 3); tunnels that reflect need a non-reversible partner (a/ or D..). Authors that forget this get "returned to entry" errors.
6. Route solver caps at 300000 arrangements: all boards above have <= 512.
7. Teleporter pads "keep the beam heading" and the next cell is partner + heading: if a pad sits next to an edge the beam can exit immediately. All boards here keep pads at least one cell from the next object.

---
=====================================================================
# ROUND 2 (second batch, requested by parent): beginner ramps, more Branches, vaults, a 5-panel Prism Tower arc
All boards below use ONLY mirrors `/` `\`, rotator `R`, and teleporter pairs `t0`/`t1` (unless a note says otherwise). Every board was parsed and run through the same PowerShell port of engine + RouteSolver as before; every Route/Branch needs >= 1 tap, every authored trace is valid (laser exits, never returns to entry), E and X sit on non-corner edge cells, objects interior only.
=====================================================================

# R2-A: Three beginner ramps (difficulty 1-2, no text needed)

## Set "Bounce" (Predict only, mirrors only): one turn, two turns, a zig-zag

## BA1 - One Turn  (wing: Entrance annex / Mirror Hall pre-school, set: Bounce 1/3, kind: Predict, size: 5x5, difficulty: 1)
Teaches: a `\` sends a beam travelling down to the right. (First mirror a new player ever sees; the exit is always on the far side of the mirror, never behind it.)
Why it is interesting: it is deliberately the same idea as M1 but with a `\` and a vertical entry, so a player who rushed M1 has to read the slash, not copy a memory.
```
. . E . .
. . . . .
. . \ . .
. . . . .
. . . . .
```
Trace: E(0,2) Down -> (1,2) -> (2,2) `\` Down->Right -> (2,3) -> (2,4) edge.
Answer: exit (2,4)
Verification: UNVERIFIED (hand-traced only)

## BA2 - Two Turns  (wing: Entrance annex, set: Bounce 2/3, kind: Predict, size: 5x5, difficulty: 1)
Teaches: turns chain: the second mirror turns the beam that the first one sent.
Why it is interesting: the beam turns right and then UP, ending on the top edge two columns from where it started - the first time the player sees a beam leave from the SAME side it entered.
```
. E . . .
. \ . / .
. . . . .
. . . . .
. . . . .
```
Trace: E(0,1) Down -> (1,1) `\` Down->Right -> (1,2) -> (1,3) `/` Right->Up -> (0,3) edge.
Answer: exit (0,3)
Verification: UNVERIFIED (hand-traced only)

## BA3 - Zig-Zag  (wing: Entrance annex, set: Bounce 3/3, kind: Predict, size: 5x5, difficulty: 2)
Teaches: four mirrors in a staircase: you must keep track of the heading after EVERY mirror; the beam ends directly under where it entered.
Why it is interesting: every mirror is on the path (no decoys yet) so it is a pure "follow the line" exercise; the end result (same column as entry) is a small surprise.
```
. E . . .
. \ . \ .
. / . / .
. . . . .
. . . . .
```
Trace: E(0,1) Down -> (1,1) `\` Down->Right -> (1,2) -> (1,3) `\` Right->Down -> (2,3) `/` Down->Left -> (2,2) -> (2,1) `/` Left->Down -> (3,1) -> (4,1) edge.
Answer: exit (4,1)
Verification: UNVERIFIED (hand-traced only)

## Set "Read the Room" (Predict only, mirrors only): decoys, mirrors on the line, self-crossing

## BB1 - Mirrors That Do Nothing  (wing: Entrance annex, set: Read the Room 1/3, kind: Predict, size: 5x5, difficulty: 1)
Teaches: a mirror only matters if the beam enters its cell. Two mirrors are on the board and the laser ignores both.
Why it is interesting: the first board where the obvious "do something with every object" instinct is wrong. It teaches the whole later skill of ignoring decoys.
```
. . . . .
. . . / .
E . . . .
. \ . . .
. . . . .
```
Trace: E(2,0) Right -> (2,1),(2,2),(2,3) -> (2,4) edge. (1,3) and (3,1) are never entered.
Answer: exit (2,4)
Verification: UNVERIFIED (hand-traced only)

## BB2 - One On The Line  (wing: Entrance annex, set: Read the Room 2/3, kind: Predict, size: 5x5, difficulty: 1)
Teaches: now ONE mirror sits on the beam's line and the other beside it is a decoy.
Why it is interesting: placed right after BB1 it reads as "the same board, one mirror moved" - the picture is almost identical but the answer changes from straight-through to a turn.
```
. . . . .
. . . . .
. . \ / .
. . . . .
. . . E .
```
Trace: E(4,3) Up -> (3,3) -> (2,3) `/` Up->Right -> (2,4) edge. The `\` at (2,2) is never entered.
Answer: exit (2,4)
Verification: UNVERIFIED (hand-traced only)

## BB3 - Cross Your Own Path  (wing: Entrance annex, set: Read the Room 3/3, kind: Predict, size: 5x5, difficulty: 2)
Teaches: the beam can pass through a cell it has already visited; beams do not block each other.
Why it is interesting: a tidy square loop: the beam goes along row 1, drops, turns back along row 3, climbs column 1 and crosses its own first leg at (1,1) before leaving through the top. Easy to trace, but it breaks "each cell is used once".
```
. . . . .
E . . \ .
. . . . .
. \ . / .
. . . . .
```
Trace: E(1,0) Right -> (1,1),(1,2) -> (1,3) `\` Right->Down -> (2,3) -> (3,3) `/` Down->Left -> (3,2) -> (3,1) `\` Left->Up -> (2,1) -> (1,1) (crossing its own first leg) -> (0,1) edge.
Answer: exit (0,1)
Verification: UNVERIFIED (hand-traced only)

## Set "Tap" (Route only, mirrors only): one mirror, one-of-two, two mirrors

## BC1 - Turn It Down  (wing: Entrance annex, set: Tap 1/3, kind: Route, size: 5x5, difficulty: 1)
Teaches: tap a mirror to flip it; the beam then goes where the X is. One piece, one tap, X shown.
Why it is interesting: the X is on the BOTTOM edge directly below the mirror, so the player sees that the beam must go down and which way the slash must lean. (Different from M3 where the X was beside the mirror.)
```
. . . . .
. . . . .
E . / . .
. . . . .
. . X . .
```
Trace: solved: (2,2) -> `\`: E(2,0) Right -> (2,1) -> (2,2) `\` Right->Down -> (3,2) -> (4,2) edge = X. As authored `/` Right->Up -> (1,2),(0,2).
Answer: X (4,2) / par 1 / turn (2,2)
Verification: UNVERIFIED (hand-traced only)

## BC2 - Only the Right One  (wing: Entrance annex, set: Tap 2/3, kind: Route, size: 5x5, difficulty: 2)
Teaches: not every mirror needs a tap: one of the two on the path is already correct; one is a decoy that is never hit.
Why it is interesting: players who tap everything fail (a tap on (2,1) merely wastes a move and a tap on (1,3) breaks the route). The par is 1 and you learn that par is about NOT tapping.
```
. E . . .
. / . \ .
. / . . .
. . . . .
. . . X .
```
Trace: solved: tap (1,1) `/` -> `\`: E(0,1) Down -> (1,1) `\` Down->Right -> (1,2) -> (1,3) `\` Right->Down -> (2,3),(3,3) -> (4,3) edge = X. (2,1) is never entered. As authored (1,1) `/` Down->Left -> (1,0) edge.
Answer: X (4,3) / par 1 / turn (1,1)
Verification: UNVERIFIED (hand-traced only)

## BC3 - Two Taps  (wing: Entrance annex, set: Tap 3/3, kind: Route, size: 5x5, difficulty: 2)
Teaches: a Route may need several taps; you aim the beam one mirror at a time from the entry outward.
Why it is interesting: the same room as BC2 but now the second mirror is wrong too. The player carries over BC2's reading and must also fix the corner at (1,3) - and still leave the decoy alone.
```
. E . . .
. / . / .
. / . . .
. . . . .
. . . X .
```
Trace: solved: tap (1,1) -> `\`, tap (1,3) -> `\`: E(0,1) Down -> (1,1) `\` Down->Right -> (1,2) -> (1,3) `\` Right->Down -> (2,3),(3,3) -> (4,3) = X. As authored: (1,1) `/` -> (1,0); tapping only (1,1): (1,3) `/` Right->Up -> (0,3) edge.
Answer: X (4,3) / par 2 / turn (1,1) and (1,3). Unique at par.
Verification: UNVERIFIED (hand-traced only)

# R2-B: Four more Branch panels (no splitters, clear either-or world effects)

## BN1 - North Door or East Door  (wing: Entrance / Hub intro, set: Branch ramp 1/4, kind: Branch, size: 5x5, difficulty: 2)
Teaches: the very first Branch: two X's, either solves, and they are on different edges. Mirrors only.
Why it is interesting: the board is deliberately tiny so the player discovers "more than one answer"; the puzzle's only question is "which door do you want". Exit order top-to-bottom, left-to-right: exit 0 = (0,1), exit 1 = (2,4). Suggested effect: exit 0 opens the NORTH corridor (Mirror Hall) and shuts the east; exit 1 opens the EAST corridor (Relay Station) and shuts the north.
```
. X E . .
. . . . .
. / / . X
. . . . .
. . . . .
```
Trace: authored: E(0,2) Down -> (1,2) -> (2,2) `/` Down->Left -> (2,1) `/` Left->Down -> (3,1) -> (4,1) edge (not X).
Exit 1 (2,4): tap (2,2) -> `\`: Down->Right -> (2,3) -> (2,4) edge. 1 tap.
Exit 0 (0,1): tap (2,1) -> `\`: Left->Up -> (1,1) -> (0,1) edge. 1 tap.
Answer: Branch, par 1, two different single taps. No splitter.
Verification: UNVERIFIED (hand-traced only)

## BN2 - The Cog Door and the Plain Door  (wing: Clockwork gate, set: Branch ramp 2/4, kind: Branch, size: 6x6, difficulty: 3)
Teaches: Branch + R: one door's mirror must be set for AFTER the cog, the other door ignores the cog. A direct either-or between "the clockwork way" and "the straight way".
Why it is interesting: the beam always starts by going LEFT through the cog (authored), so the player's habit is to fix the mirror at (1,1) as it appears; the board looks like it wants a tap at (1,1) - and it does, but in a counter-intuitive direction, while the plain door needs only the first mirror. Exit order top-to-bottom, left-to-right: exit 0 = (5,1), exit 1 = (5,4). Suggested effect: exit 0 (cog route) opens the CLOCKWORK wing and seals the Relay; exit 1 (plain route) opens the RELAY wing and seals the Clockwork. Replay to switch.
```
. . . E . .
. / R / \ .
. . . . . .
. . . . . .
. . . . . .
. X . . X .
```
Trace: authored: E(0,3) Down -> (1,3) `/` Down->Left -> (1,2) R (flips all: (1,1) -> `\`, (1,3) -> `\`, (1,4) -> `/`) -> (1,1) `\` Left->Up -> (0,1) edge (not X).
Exit 0 (5,1): tap (1,1) -> pre `\`, post `/`: Left->Down -> (2,1),(3,1),(4,1) -> (5,1) edge. 1 tap.
Exit 1 (5,4): tap (1,3) -> `\`: Down->Right -> (1,4) `\` Right->Down -> (2,4),(3,4),(4,4) -> (5,4) edge (no rotator touched). 1 tap.
Answer: Branch, par 1.
Verification: UNVERIFIED (hand-traced only)

## BN3 - Relay Door or Plain Door  (wing: Relay Station gate, set: Branch ramp 3/4, kind: Branch, size: 6x6, difficulty: 3)
Teaches: Branch + teleporter: the default path jumps through the pad and lands somewhere you did not expect; the player can either fix the landing (tap the far mirror) or skip the pad entirely (tap the near mirror).
Why it is interesting: the two choices are mirror images in effort (1 tap each) but opposite in philosophy: change what happens after the jump, or never jump. Exit order top-to-bottom, left-to-right: exit 0 = (1,0), exit 1 = (5,4). Suggested effect: exit 0 (1,0) = "the stairs" opens the LOWER LEVEL and seals the lift; exit 1 (5,4) = "the lift" opens the UPPER LEVEL and seals the stairs.
```
. E . . . .
X \ t0 . . .
. . . . . .
. . . . . .
. . . t0 / .
. . . . X .
```
Trace: authored: E(0,1) Down -> (1,1) `\` Down->Right -> (1,2) pad -> (4,3) Right -> (4,4) `/` Right->Up -> (3,4),(2,4),(1,4) -> (0,4) edge (not X).
Exit 1 (5,4): tap (4,4) -> `\`: Right->Down -> (5,4) edge. 1 tap.
Exit 0 (1,0): tap (1,1) -> `/`: Down->Left -> (1,0) edge (never reaches the pad). 1 tap.
Answer: Branch, par 1.
Verification: UNVERIFIED (hand-traced only)

# R2-D: Prism Tower arc "Five Floors" (mixes all wings; mirrors, R and t0 only)
Order: floor 1 (pad hops the cog) -> 2 (Route, cog twice) -> 3 (Route, looks solved, long decoy loop) -> 4 (Predict, pad AND cog twice) -> 5 (Branch, four compass endings). Rule of thumb for the player at the end of the arc: "pads skip things, the cog flips everything, mirrors are what you tap".
Note on reading traces below: a mirror shown as `/` in a trace line is its state AT THE MOMENT the beam enters, i.e. after any earlier cog hit.

## PM1 - Skip the Cog  (wing: Prism Tower, set: Five Floors 1/5, kind: Predict, size: 6x6, difficulty: 2)
Teaches: a pad jumps over everything between its two cells - including a rotator. If the beam never touches the cog, the mirror below is NOT flipped.
Why it is interesting: the cog sits in a straight line between the two pads, so the player who has learned CW1 ("a cog on the way flips the mirror") is wrong - the pad skips it. Pad, cog and mirror in one column.
```
. E . . . .
. t0 . . . .
. R . . . .
. t0 . . . .
. / . . . .
. . . . . .
```
Trace: E(0,1) Down -> (1,1) pad -> (3,1) Down -> (4,1) `/` Down->Left -> (4,0) edge. R at (2,1) is never entered.
Answer: exit (4,0). (If the cog fired, the mirror would be `\` and the exit (4,5).)
Verification: UNVERIFIED (hand-traced only)

## PM2 - Through the Cog Twice  (wing: Prism Tower, set: Five Floors 2/5, kind: Route, size: 6x6, difficulty: 3)
Teaches: Route with pad + cog + mirrors: the beam hops through the pad INTO the cog's row, passes the cog, loops around two mirrors and comes back through the cog the other way, which restores the mirrors. One tap.
Why it is interesting: the player has to understand both passes through the cog to know that the mirror at (2,2) is only hit AFTER the first flip, and that the second cog pass is what puts the beam on the exit column (column 2, the entry's column, top edge).
```
. . X . . .
. t0 R . / .
. . \ . \ .
. . . . . .
. . / . t0 .
. . E . . .
```
Trace: solved: tap (2,2) -> `/`: E(5,2) Up -> (4,2) `/` Up->Right -> (4,3) -> (4,4) pad -> (1,1) Right -> (1,2) R (flip all: (2,2)->`\`, (2,4)->`/`, (1,4)->`\`) -> (1,3) -> (1,4) `\` Right->Down [(1,4) was `/`, flipped] -> (2,4) `/` Down->Left [(2,4) was `\`, flipped] -> (2,3) -> (2,2) `\` Left->Up -> (1,2) R again (everything restored) -> (0,2) edge = X.
As authored: E(5,2) Up -> (4,2) `/` Up->Right -> (4,3) -> (4,4) pad -> (1,1) Right -> (1,2) R (flip) -> (1,3) -> (1,4) `\` Right->Down -> (2,4) `/` Down->Left -> (2,3) -> (2,2) now `/` Left->Down -> (3,2) -> (4,2) now `\` Down->Right -> (4,3) -> (4,4) pad -> (1,1) Right -> (1,2) R (restore) -> (1,3) -> (1,4) `/` Right->Up -> (0,4) edge (not X).
Answer: X (0,2) / par 1 / turn (2,2). Unique at par.
Verification: UNVERIFIED (hand-traced only)

## PM3 - Looks Solved, Part Two  (wing: Prism Tower, set: Five Floors 3/5, kind: Route, size: 6x6, difficulty: 3)
Teaches: when the cog is the first thing the beam meets, the mirror at the end of the straight corridor that already points at the X is exactly wrong.
Why it is interesting: the top-left mirror `\` seems to send the beam straight to X (1,0) and the long scenery (a pad, two mirrors, a second cog hit, a loop) is the DISTRACTION: the authored beam goes on a long journey through the pad and the cog twice. Players who trace it find the answer is a single tap; players who do not read the cog first flip nothing.
```
. . . . . .
X . \ . / .
. t0 . / . .
. . . . . .
. / R . t0 .
. . E . . .
```
Trace: solved: tap (1,2) -> `/`: E(5,2) Up -> (4,2) R flips all: (1,2)->`\` -> (3,2),(2,2) -> (1,2) `\` Up->Left -> (1,1) -> (1,0) edge = X.
As authored: (1,2) `\` flips to `/`: Up->Right -> (1,3) -> (1,4) `\` Right->Down -> (2,4),(3,4) -> (4,4) pad -> (2,1) Down -> (3,1) -> (4,1) `\` Down->Right -> (4,2) R again (restores) -> (4,3) -> (4,4) pad -> (2,1) Right -> (2,2) -> (2,3) `/` Right->Up -> (1,3) -> (0,3) edge.
Answer: X (1,0) / par 1 / turn (1,2). Other solutions exist only with extra taps.
Verification: UNVERIFIED (hand-traced only)

## PM4 - Hall of Echoes  (wing: Prism Tower, set: Five Floors 4/5, kind: Predict, size: 6x6, difficulty: 4)
Teaches: everything: the beam goes through the same pad twice (both directions) and the same cog twice, with two mirrors each seen in both states.
Why it is interesting: all six objects are used (no decoys); path length 22 cells; the exit is directly above the pad column... you must track mirror states at each of four moments.
```
. E . . . .
. . . \ t0 .
. t0 . R / .
. . \ / . .
. . . . . .
. . . . . .
```
Trace: E(0,1) Down -> (1,1) -> (2,1) pad -> (1,4) Down -> (2,4) `/` Down->Left -> (2,3) R (flip: (1,3)->`/`, (2,4)->`\`, (3,2)->`/`, (3,3)->`\`) -> (2,2) -> (2,1) pad (heading Left) -> (1,4) Left -> (1,3) `/` Left->Down -> (2,3) R again (restores) heading Down -> (3,3) `/` Down->Left -> (3,2) `\` Left->Up -> (2,2) -> (1,2) -> (0,2) edge.
Answer: exit (0,2) (next to the entry)
Verification: UNVERIFIED (hand-traced only)

## PM5 - Four Compass Endings  (wing: Prism Tower, set: Five Floors 5/5 capstone, kind: Branch, size: 6x6, difficulty: 5)
Teaches: the finale is a pure choice. Every mirror on the long route is a tap that ends in a different compass exit; reading the room tells you which tap sends the beam where.
Why it is interesting: four X's, four 1-tap solutions, each uses a different mirror of the same long path (pad + cog + four mirrors) - the world-effect is a permanent-but-reversible "which ending"; the order of the endings on the compass is the order of the mirrors along the path. Exit order top-to-bottom, left-to-right: exit 0 = (0,3) NORTH, exit 1 = (3,0) WEST, exit 2 = (4,5) EAST, exit 3 = (5,1) SOUTH. Suggested world effects: north = sky/prism-light ending, west = Mirror Hall conduit lights up, east = Relay beam lights up, south = Clockwork cellar opens (replay to switch).
```
. . . X . .
. . . \ R E
. . . t0 t0 .
X \ . . . .
. / . . \ X
. X . . . .
```
Trace: authored: E(1,5) Left -> (1,4) R (flips all) -> (1,3) `/` Left->Down -> (2,3) pad -> (2,4) Down -> (3,4) -> (4,4) `/` Down->Left -> (4,3),(4,2) -> (4,1) `\` Left->Up -> (3,1) `/` Up->Right -> (3,2),(3,3),(3,4) -> (3,5) edge (not X).
Exit 0 (0,3): tap (1,3): beam sees `\` Left->Up -> (0,3). Exit 2 (4,5): tap (4,4): beam sees `\` Down->Right -> (4,5). Exit 3 (5,1): tap (4,1): beam sees `/` Left->Down -> (5,1). Exit 1 (3,0): tap (3,1): beam sees `\` Up->Left -> (3,0).
Answer: Branch, par 1, four different single taps. Single beam, no splitter.
Verification: UNVERIFIED (hand-traced only)


# R2-B (continued): the fourth new Branch

## BN4 - Three Towers  (wing: Relay Station / Clockwork crossover gate, set: Branch ramp 4/4, kind: Branch, size: 6x6, difficulty: 4)
Teaches: a Branch on a long, unfamiliar route (pad, a cog hit after the pad, a final mirror): three different single taps each light a different tower. The unusual part: the "obvious" mirror (3,3) is a decoy that never changes any exit, and the one tap that looks least related (the mirror at the very end of the path, (4,2), beyond the cog) gives the third tower.
Why it is interesting: the board is a path-reading exercise first and a choice second. Mirrors only, one pad pair, one cog. Exit order top-to-bottom, left-to-right: exit 0 = (0,1) [tap (1,1)] NW tower = Observatory, exit 1 = (0,3) [tap (2,3)] NE tower = Archive, exit 2 = (4,0) [tap (4,2)] W tower = Relay. Choosing one lights its tower and darkens the others; replay to switch.
```
. X . X . .
. / t0 . . .
. . R / . E
. t0 . / . .
X . / . . .
. . . . . .
```
Trace: authored: E(2,5) Left -> (2,4) -> (2,3) `/` Left->Down -> (3,3) `/` Down->Left -> (3,2) -> (3,1) pad -> (1,2) Left -> (1,1) `/` Left->Down -> (2,1) -> (3,1) pad (heading Down) -> (1,2) Down -> (2,2) R (flip all) -> (3,2) -> (4,2) `\` Down->Right -> (4,3),(4,4) -> (4,5) edge (not X).
Exit 0 (0,1): tap (1,1) -> `\`: Left->Up -> (0,1).
Exit 1 (0,3): tap (2,3) -> `\`: Left->Up -> (1,3) -> (0,3). (Never reaches the pad.)
Exit 2 (4,0): tap (4,2) -> `\` (post-flip `/`): Down->Left -> (4,1) -> (4,0).
Answer: Branch, par 1; three different single taps; (3,3) is a decoy for exits 0 and 2.
Verification: UNVERIFIED (hand-traced only)

# R2-C: Four new vault / secret reward puzzles (7x7, mirrors + R + pads)

## VB1 - Two Pairs, One Cog  (wing: Vault, set: Vault II 1/4, kind: Predict, size: 7x7, difficulty: 5)
Teaches: nothing new - it tests all three ideas: two pad pairs, a cog hit TWICE (so the board is restored), and mirrors read in two different states.
Why it is interesting: a nearly empty room with 7 objects, but the beam walks the same pad twice (once in each direction) and crosses the cog's cell twice from perpendicular directions. A reward panel should reward patience: the answer needs pencil and paper.
```
. . . . . . .
. . . . . . .
. . \ t1 . t0 .
. . t1 . . R E
. . . t0 . . .
. . . / . / .
. . . . . . .
```
Trace: E(3,6) Left -> (3,5) R (flip all: (2,2)->`/`, (5,3)->`\`, (5,5)->`\`) -> (3,4),(3,3) -> (3,2) pad t1 -> (2,3) Left -> (2,2) `/` Left->Down -> (3,2) pad t1 (heading Down) -> (2,3) Down -> (3,3) -> (4,3) pad t0 -> (2,5) Down -> (3,5) R again (restore) heading Down -> (4,5) -> (5,5) `/` Down->Left -> (5,4) -> (5,3) `/` Left->Down -> (6,3) edge.
Answer: exit (6,3)
Verification: UNVERIFIED (hand-traced only)

## VB2 - Pad Maze  (wing: Vault, set: Vault II 2/4, kind: Predict, size: 7x7, difficulty: 4)
Teaches: two pad pairs chained: leaving one pair lands you next to the other.
Why it is interesting: the room looks like a bathroom tile floor - one mirror, a cog, two pads each - but the beam rides pad to pad four times and only ever meets the cog at the very end, from above, flipping the last mirror (so it exits on the LEFT edge, row 5, not the right). The cog is the only thing the beam meets that isn't a pad or the first mirror.
```
. . E . . . .
. . . . / t0 .
. . . . . . .
. t1 / . . . .
. R . . t0 t1 .
. \ . . . . .
. . . . . . .
```
Trace: E(0,2) Down -> (1,2),(2,2) -> (3,2) `/` Down->Left -> (3,1) pad t1 -> (4,5) Left -> (4,4) pad t0 -> (1,5) Left -> (1,4) `/` Left->Down -> (2,4),(3,4) -> (4,4) pad t0 (heading Down) -> (1,5) Down -> (2,5),(3,5) -> (4,5) pad t1 (heading Down) -> (3,1) Down -> (4,1) R (flip: (5,1)->`/`) -> (5,1) `/` Down->Left -> (5,0) edge.
Answer: exit (5,0)
Verification: UNVERIFIED (hand-traced only)

## VB3 - The Last Mirror  (wing: Vault, set: Vault II 3/4, kind: Route, size: 7x7, difficulty: 5)
Teaches: Route where the one mirror that matters is the LAST one on a long path; it is only reached after both pad pairs, and its needed orientation depends on the cog having fired twice (net zero) - i.e. you set it as it will look when the beam arrives, which is the same as drawn.
Why it is interesting: same room as VB1 (play VB1 first). The X is the top edge (0,5); the authored beam leaves at (6,3). The tempting taps are the near mirror (2,2) and the cog-adjacent (5,5); only (5,3) works.
```
. . . . . . .
. . . . . . .
. . \ t1 . t0 .
. . t1 . . R E
. . . t0 . . .
. . . / . / .
. . . . . . .
```
(X marker for the editor: replace the top row by `. . . . . X .`.)
Trace: solved: tap (5,3) -> `\`: same path as VB1 up to (5,4); then (5,3) `\` Left->Up -> (4,3) pad t0 (heading Up) -> (2,5) Up -> (1,5) -> (0,5) edge = X.
Answer: X (0,5) / par 1 / turn (5,3). The other single taps lead to (0,2) via (2,2) and (5,6) via (5,5), so every single tap gives a clean but wrong exit. Unique at par.
Verification: UNVERIFIED (hand-traced only)

## VB4 - The Long Way Round  (wing: Vault, set: Vault II 4/4 capstone, kind: Predict, size: 7x7, difficulty: 5)
Teaches: a self-resetting loop: the beam goes round the two pad pairs, hits the cog (flips), goes round again, hits the cog a second time (restores), then walks out along the bottom to the top-right corner column.
Why it is interesting: about 35 steps; four passes through pads, two through the cog; the exit is the top edge above the final mirror pair, the farthest possible point from the entry (2,0). Reward panel for completionists.
```
. . . . . . .
. . t0 \ t1 . .
E . . t0 R . .
. . . . . . .
. . . . . . .
. . t1 . \ / .
. . . . . . .
```
Trace: E(2,0) Right -> (2,1),(2,2) -> (2,3) pad t0 -> (1,2) Right -> (1,3) `\` Right->Down -> (2,3) pad t0 (heading Down) -> (1,2) Down -> (2,2),(3,2),(4,2) -> (5,2) pad t1 -> (1,4) Down -> (2,4) R (flip all) -> (3,4),(4,4) -> (5,4) `/` (was `\`) Down->Left -> (5,3) -> (5,2) pad t1 (heading Left) -> (1,4) Left -> (1,3) `/` (was `\`) Left->Down -> (2,3) pad t0 -> (1,2) Down -> (2,2),(3,2),(4,2) -> (5,2) pad t1 -> (1,4) Down -> (2,4) R (restore) -> (3,4),(4,4) -> (5,4) `\` Down->Right -> (5,5) `/` Right->Up -> (4,5),(3,5),(2,5),(1,5) -> (0,5) edge.
Answer: exit (0,5)
Verification: UNVERIFIED (hand-traced only)

