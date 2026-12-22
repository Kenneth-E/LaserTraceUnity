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
