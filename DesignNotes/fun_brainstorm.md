# FINAL RECOMMENDATIONS
**Run:** start 20:20:24, finish 20:27:44 (7m20s wall-clock used of the 30 allowed; I stopped at 171 logged ideas because new ideas had become variations of earlier ones. The remaining budget is better spent building than brainstorming.)

## Diagnosis in one paragraph
It is **not missing complexity**. The rule-space (global rotators, sleepers, one-way glass, echo tunnels, teleporter pairs, par-scored Route, Branch world-choices, Deduce-it) and the authored panel sets in `StoryStarter`/`LevelIdeas/ideas.md` are already deeper than most puzzle games. What is missing is, in order: (1) **feel/audio (~50%)**: grep finds zero shake, particles, trails, haptics, music or ambience; the "laser" is one 0.3-cell red dot lerped at constant speed that fades 0.45s after it lands; picking an answer has no feedback at all; doors, cables and panel solves are silent; (2) **interaction structure (~30%)**: most panels are Predict, i.e. a quiz where the player's only act is clicking 1 of ~16 edge cells, with the verdict shown only afterwards, and the solve auto-closes after 0.9s, so the peak lasts about one second; Classic/Challenge even announce "CORRECT/INCORRECT" and play the verdict tone *before* the beam animates (`GameController.AnswerRoutine`); (3) **meta/world reaction (~15%)**: the world does not celebrate (no camera to the opened door, no hub change, vault reward is a placeholder panel); new mechanics are the remaining ~5%. Proven games solve exactly these: Monument Valley makes every touch a note, Peggle slows the last peg and swells music, Obra Dinn locks every three correct deductions with a chord, The Witness lights a cable you can follow to the door, Opus Magnum lets you watch and compare your own machine.

## TOP 10 (portfolio: 4 cheap juice/audio, 2 depth, 2 meta, 1 bold, 1 bundle)
Scores: I = impact on fun, F = feasibility for a solo dev (1-5). Cost S<1 day, M 1-3 days, L a week+.

| # | Idea (IDs) | What | I/F | Cost | Touches |
|---|---|---|---|---|---|
| 1 | **Verdict after the beam + hold the payoff** (F1, F2, B18, B2) | Move CORRECT/INCORRECT text + sound to after `PlayLaser` in Classic/Challenge; in Story keep the beam lit, fade it over ~1.2s, close the panel on tap or after ~1.8s instead of 0.9s; wrong-answer reset 1.2s -> 0.6s, skippable (B16) | 5/5 | S | `GameController.AnswerRoutine`, `PanelScreen.Solved/PredictAnswer`, `BoardView.AnimateLaser` end |
| 2 | **A real beam** (F3, B1, H2, B3) | Stretched additive Image strips + joint dots stay behind the pellet, tinted by wing colour, ease per hop; the finished path is visible and beautiful | 5/4 | S-M | `BoardView.AnimateLaser/CreatePellet/Travel` (sketch S1) |
| 3 | **The run is a melody** (B4, F7, B5, F8, C9) | Notes chosen by geometry (pentatonic by column/direction), per-piece timbre/pitch (rotator clunk, teleporter octave, sleeper wake blip), tempo-locked hops, run replays as a chord on arrival, distinct fanfare/fail timbres | 5/4 | S | `SoundPlayer.PlayHit(Pos, CellType, Direction)`, `BoardView.React/AnimateLaser` (sketch S3) |
| 4 | **Cause and effect in the world** (F5, F6, D1, C4, C5) | Rising notes along the cable, thunk+whoosh on doors, chord on panel solve; camera glides to whatever changed (cancelable) then back | 5/3 | M | `StoryCable.Sweep`, `StoryDoor.MoveRoutine`, `StoryPanel.SolveFlash`, `CameraFollow.Glance`, `StoryWorld.OnPanelSolved` (sketch S4) |
| 5 | **Tactile bundle** (B8, B10, B6/F9, F4, F15, F12) | Selection pop+tick, fire charge-up whine and board dim, rotator ripple with ratchet, panel-open ripple-in, UI click on every button | 4/5 | S | `CellView.SetSelected`, `PanelScreen.Confirm/Open`, `BoardView.React`, `UiFactory.SetOnClick` (sketch S5) |
| 6 | **Predict gets agency: pencil marks + divergence reveal** (G6, A2, G7, E6) | Right-click/long-press drops free dot/arrow marks on any cell; wrong answer rings the first non-mirror object the beam met; hold to peek last beam; hint ladder (pulse -> ring first object -> 3-hop dotted) | 4/4 | S-M | `BoardView` marker layer, `PanelScreen.PredictAnswer/PulseHint`, `SimulationResult.Beams` |
| 7 | **Deduce panels in the Story** (A36) | Late wing of covered boards with test shots; the only mode with information-seeking decisions finally joins the facility | 4/3 | M | `StoryPanelKind.Hidden`, `PanelScreen`, `HiddenPuzzle`, `BoardView.SetCovered/PlayHiddenShot` |
| 8 | **The facility wakes up** (D20, D3, C1, F13, F11, C2) | Global light level and `FlickerLight` stability rise with solved fraction; ambient drone + footsteps now; music stems per wing as sets complete (procedural pad first) | 4/3 | M | `StoryWorld.RefreshAll`, `FlickerLight`, new `FacilityAudio`, `StoryPlayer` |
| 9 | **Vault pays in a new verb** (D7 + D5) | `V1`/vault grants a persistent ability (ghost shot = reveal first N cells once per panel at the cost of the star) and prism collectibles that light a wall in the hub | 5/3 | M | `PanelScreen`, `GameProgress`, `MapScreen`, `StoryStarter` V1 placeholder |
| 10 | **BOLD: the facility is a song** (G1, with B4) | Every solved panel stores its note sequence; hub jukebox and the panels' preview screens loop your solutions layered by wing; finishing = a composition you wrote | 5/2 | L | `FacilityAudio`, `StoryPanel.preview`, `RouteSolver`/`LaserSimulator` for paths |

Honorable mentions (build after the top 10): E3 sandbox toy room, A25 "Place it" verb (Lazors-style inventory), A26 multiple-solution counter, A28 second star axis (fewest bounces), D10 daily puzzle (generator exists), H1 HDR bloom, H12 animated menu beam, D17 Branch choices re-routing visible cables, A11 panels that change other panels (best Witness-style aha).

## Recommended build order (and why)
1. **#1 Verdict order + payoff hold (day 1, ~2h).** Fixes an inverted anticipation->payoff structure with ~20 lines and immediately changes how every solve feels; zero art or asset dependencies. Do it first so every later juice item lands in the right slot.
2. **#2 Real beam (day 1-2).** Everything else (sparks, bloom, afterglow, wing colours, glyphs, jukebox) hangs off a visible beam; right now there is nothing to polish. A laser game whose laser is a dot will never feel like it.
3. **#3 Melody-from-geometry (day 2).** Reuses the 13 existing synth clips, costs hours, and converts the one thing the game already does (ascending notes) into the "player as musician" Monument Valley effect and an auditory way to learn rules. It also lays the data model for #10.
4. **#5 Tactile bundle (day 3).** Anticipation/selection/rotator ripple make the *input* side feel physical; small independent tasks, any can ship alone.
5. **#4 World consequence (day 4-5).** With a beam and sounds in place, the cable/door/camera chain finally rewards the player in the world, which is the Witness's core reward loop and is currently silent.
6. **#8 Facility wakes up (week 2, in slices).** Footsteps/ambient/UI clicks are an afternoon; light level and music stems follow. This converts progress into atmosphere and provides the platform for #10.
7. **#6 Pencil marks + divergence reveal (week 2).** Raises agency in the most common panel type and makes failure instructive; low risk, optional UI.
8. **#9 Vault as verb + prisms (week 3).** Gives exploration a payoff with mechanical meaning; do after the base feel so the reward looks and sounds as special as it should.
9. **#7 Deduce wing (week 3-4).** New decision-rich content for players who finished the core; reuses an existing, tested mode.
10. **#10 Facility song (week 4+).** The bold capstone; only worth it once #3 and #8 exist, then it is mostly plumbing and becomes the game's signature.

## What NOT to do
- No timers, reflex or real-time pressure in Story (breaks the Witness/Baba calm that the wordless UI promises); keep timers in Challenge.
- No text tutorials, tooltips or lore text; every addition must be seen/heard (differentiator, and the code base is built around it).
- No explosive juice on neutral actions (selection, tap): puzzle-game juice guidance says spend it on milestones; keep taps crisp, spend on beam, solve, consequence.
- Don't add new piece types or colour/prism mechanics (A4/A5/A7/A34) before existing pieces have distinct audio/visual identity; complexity isn't the bottleneck.
- Don't build the level editor/UGC (D12) or daily/leaderboards before the base feel is fixed: they multiply a flat core.
- Don't spend on licensed full-score adaptive music yet; procedural pad + per-wing scales gets 80% of the effect.
- Don't let hints reveal answers; Don't remove free retries (the Witness-like no-penalty rule is correct); instead make retry faster.
- Don't make shake/flash unconditional: add an "effects: reduced" toggle.
- Don't make the beam animation longer without a skip (tap to fast-forward) - `MaxLaserSeconds` is 5s today.
- Beware live preview of the beam in Route (B24 variant) if applied to the whole path: it removes the deduction; limit to the first object or after-fire ghost.

## Where the evidence lives (log below)
Round 1 audit table; Round 2 diagnosis + A ideas; Round 3 B (game feel) + C (audio); Round 4 D (world/meta) + E (pacing); Round 5 findings + F (15 cheapest); Round 6 bold G + implementation sketches S1-S6; Round 7 more depth ideas A25-A40 + critique; Round 8 visuals H + scoring of all ideas; Round 9 choreography, 10-minute walkthrough, risks.

---
# LaserTrace fun brainstorm - working log
- START: 2026-12-22 20:20:24 (Get-Date). Deadline 20:50:24.

## ROUND 1 - AUDIT (what the game is and does today)

Files read: BoardView, CellView, SoundPlayer, PanelScreen, StoryPlayer, StoryWorld, StoryDoor, StoryCable, StoryPanel, StoryStarter, CellType, ideas.md, Scoring.

### What the game is
- Core verb: look at a static board (5x5..7x7) of mirrors (`Bumper`), teleporters, rotators/counter-rotators, one-way "directional bumpers", sleepers (`ActivatedBumper`), tunnels, triangles, splitters, walls, and either (Predict) pick where the beam exits, (Route) tap pieces (each tap = +90 deg, par given) then fire, (Branch) route to one of several X exits, (Deduce/Hidden) fire test shots at covered cells.
- Core loop is a *pencil-and-paper deduction*: the player does all the thinking BEFORE the laser moves. The laser animation is only a *verdict*, never a decision.
- Story: walkable facility, panels power each other, doors need panels/sets/branch choices, cables glow in sequence, map (Tab), secret vault via branch choice, wordless UI (dots, tick, cross, star).
- Content is actually good: StoryStarter has real "aha" panels (CW3 "Looks Solved", CW4 "Come Round Again", P2 "Through the Cog Twice", S1 ghost bumper, D5 "Both Windows"). The *puzzle ideas are the strong part*.

### Feel audit (concrete)
| Moment | What happens today (code) | Verdict |
|---|---|---|
| Tap/select exit (Predict) | `SetSelection` -> yellow frame on cell. No sound, no scale, no animation (`CellView.RefreshFrame`). Hover = faint white frame. | Dead. Biggest "feels like a form" moment. |
| Route tap | `RotateClockwise` coroutine + `SoundPlayer.PlayTap` (soft low synth note, vol 0.3, cycles). | Only moment with feedback. Decent start. |
| Confirm/fire | `Confirm()` -> immediately `PlayLaser`. No anticipation, no charge-up, no emitter flare. | Missing anticipation. |
| Laser travel | A *single red pellet* hopping cell-to-cell at 0.14s/hop with lerp (`Travel`) - linear, constant speed, no trail, no persistent beam line, no bloom. Pellet fades at end. `CellView.Pulse` 1.3x scale for 0.2s on objects; `SoundPlayer.PlayHit` plays next note of ascending synth run. | The "laser" is not a laser. No beam = no sense of light, no beauty of the finished path. Note ladder is a good seed (ascending run) but it is *always the same notes in the same order regardless of piece/direction* - not a melody of the solution. |
| Teleporter | white `Flash` glow 0.35s. | ok |
| Wrong answer | red tick marks on wrong cell, green on real exit, big red cross pop (0.22s overshoot) + `PlayAnswer(false)` (lowest synth note), 1.2s wait, then board resets. Pellet already played the true path so it is informative. | Informative but flat and punishing in time (1.2s forced wait). No near-miss logic, no "you were 1 mirror off". |
| Correct answer | green exit mark, green tick pop, `PlayFanfare` (3 synth notes 4,7,12), 0.9s wait then panel CLOSES automatically. | The payoff is instantly taken away: the player never gets to look at the solved beam; the screen fades 0.12s and they are back in the corridor. |
| Panel solved in world | `StoryPanel.SolveFlash` glow 3->0.7 over 0.8s; `StoryCable.Sweep` (segments light in order, 1.2s total) ; `StoryDoor` slab scales to 0.12 over 0.7s, indicator light red->green. No sound for any of it. No camera move to show what opened. | Visuals nice-ish; **silent**, and the player is not shown the consequence (camera stays on player; door may be rooms away). |
| Movement | `StoryPlayer` Rigidbody2D linear velocity = input*4.5, instant accel/decel, rotation lerp. No footsteps, no dust, no walk bob. Click-to-move. `CameraFollow` 26 lines. | Functional, weightless. |
| Audio inventory | Only `SoundPlayer`: 13 synth mp3 notes (C3..C4 chromatic-ish). Uses: hit ladder, answer high/low, tap, fanfare. | NO music, NO ambience, NO UI click, NO footstep, NO door/cable/power-up sound, NO panel-open sound, no per-wing identity. |
| Screen shake / hit-stop / particles / trails / bloom / haptics | grep over Presentation: **none** (no Shake, timeScale, ParticleSystem, TrailRenderer, Vibrate, rumble). Light2D is used in world (URP 2D) but there is no bloom volume referenced in code. | All absent. |
| Progression/reward | Classic: score 100/correct + time bonus, stars, challenge streak multiplier x1..x5 with time +5s/-5s. Story: panel solved -> dots in set header light, star for flawless, door/cable. Map shows visited rooms. | Reward is *information* (a door opened) never *experience*. No unlockable cosmetics, no lore, no collectibles. |
| Discovery | Branch panels (H1, B1, B2, G4) are genuinely the Witness-like world-state moments; vault is secret. But nothing in the world *tells* you something changed (silent doors), and the vault reward is "another panel" (V1 is flagged placeholder). | Great skeleton, no sauce. |
| Difficulty curve | Entrance -> Mirror Hall (1 mirror ... crossing path) -> Relay -> Clockwork -> Prism -> Annex wings with 4-5 panel sets each introducing one mechanic then "capstone". Excellent Witness-style set structure. | Curve is good. Issue is every panel is the same *interaction* (stare, pick a cell). |
| Never-stuck | hint button pulses entry/rotatable pieces only (shows WHAT is interactive, not what to do). Wrong = free retry. | Fine, but wrong answer on Predict is a 5-way guess with zero partial info. |

### Immediate structural observations
1. Predict panels (majority of content) have **zero player expression**: answer space is ~16-20 edge cells, you think, then click 1. A guess costs nothing (1.2s) so thinking is optional; random clicking on a 5x5 has 1/16 chance and no consequence. The only mastery feedback is "flawless star", which is invisible during play.
2. The beam is shown **after** commitment only. The player never *drives* the light. In The Witness you draw the line; in Lazors/Opus Magnum you manipulate and watch. Here you "answer a quiz".
3. Route panels are the real game (you act on the world, par, a fire, a result) - and they are the part that has feedback (tap sound/rotate anim). Notice: the user's feeling "functional but not satisfying" maps exactly to Predict panels and to all post-solve moments.
4. The auto-close after solve removes the moment of authorship (you never admire the path you made).

## ROUND 1 - DIAGNOSIS (draft; refined in Round 2)
See below; also cross-referenced in FINAL RECOMMENDATIONS.

## ROUND 2 - DIAGNOSIS (complexity vs feel vs meta)

**Short answer: it is NOT missing complexity. The rule-space is already deeper than most puzzle games' (rotators acting globally, sleepers, one-way glass, tunnels echoing, teleporters, par-based Route, Branch world choices). It is missing (1) *player agency in the moment the light moves*, (2) feedback/audio/"physicality" on every beat, and (3) a world that reacts to you. Rough weighting of the "not fun" feeling: Feel/audio ~50%, Interaction structure (the Predict panel is a quiz, not a toy) ~30%, Meta/world reaction ~15%, new mechanics ~5%.**

Evidence from the code:
1. *Complexity is already there.* 40+ authored panels in StoryStarter with named aha beats (CW3, CW4, P2, S1, D5). Adding more piece types would add more *thinking*, but the player says it isn't *satisfying*, which is about payoff, not thought.
2. *Feel is nearly empty.* grep finds no shake, particles, trails, haptics, music, ambience, time-scale. The beam is a 0.3-cell dot lerped linearly at constant speed (`BoardView.Travel`), faded after 0.15s, leaving no trace of the path you just solved. Selecting an exit has no feedback at all (`CellView.SetSelected` just toggles a frame). Door/cable/panel-solve events are silent (`StoryDoor.MoveRoutine`, `StoryCable.Sweep`, `StoryPanel.SolveFlash` have no SoundPlayer calls). Success closes the screen after 0.9s (`PanelScreen.Solved`), so the payoff is cut off.
3. *Interaction structure.* In Predict (the majority of panels), the player's only act is "click one of ~16 cells, press tick". Compare Witness (you draw), Baba (you push words), Opus Magnum (you build), Monument Valley (you rotate/slide the world and *watch the world respond continuously*). Here thinking happens in the head, and the game's only response is a pass/fail with a 1.2s delay. The thing that makes deduction puzzles satisfying (Obra Dinn, Return to Obra Dinn: each correct triple of deductions is *confirmed with a chime and a visible change in the book*; a partial confirm each 3 fates) is partial confirmation and a physical artifact of your reasoning. LaserTrace has all-or-nothing.
4. *Meta reaction.* Wing colour tints, dots header, star, map: these exist and are nicely wordless. But the world does not *celebrate* (no camera cut to the opened door, no sound, no hub change) and there is no collectible/lore/cosmetic that rewards curiosity.

Why proven games feel good (pattern -> what LaserTrace lacks):
- **The Witness**: line drawing is continuous and tactile (sound of the line growing, a *click* when it snaps to a node), failed attempts are cheap, solve plays a rising tone + the whole line lights + a *cable power-up pulse you can follow with your eyes to the thing that opened*; environment puzzles pay off the learning. LaserTrace: has cable pulse, lacks everything else.
- **Baba Is You**: rule change is visible instantly; the "aha" is a *rule rewrite*. LaserTrace's aha is "the rotator flipped the far mirror" - which currently happens silently as the dot passes; a dramatic global flip (all mirrors flip in a ripple with a clunk) would *teach the aha visually* (this is also where juice becomes information).
- **Opus Magnum / Zachtronics**: you *build then watch your machine run*; the replay is the reward and you get a histogram of how your solution ranks. LaserTrace: no replay-watching of a finished solution, no ranking histogram.
- **Monument Valley**: every interaction has a sound that is part of the score; the world is the instrument. LaserTrace: 13 synth notes exist but are played by order, not by piece/position; this is the cheapest "world is an instrument" win.
- **Lightmatter / Lazors**: continuous, saturated beam rendering and sound; you *see* the whole path. LaserTrace: dot hops.
- **Peggle**: a long anticipation (aim, fire, ball ricochet), escalating music per peg hit (ascending notes + pitch), a "Ode to Joy" finale + slow-mo on the last peg. This is the template for a laser run: pitch climbs with bounces, last bounce is slow-mo, exit lights up.
- **Vampire Survivors / roguelite reward cadence**: constant small drips (xp tick), medium (level-up), large (evolution). LaserTrace has only one reward size (door opens) and it is delayed/silent.
- **Tunic / Gorogoa / Superliminal**: discoverable secrets with an "I figured out something nobody told me" jolt. LaserTrace has the vault and branches but nothing hidden *in the panel visuals* or world.

Cite: Jonasson & Purho "Juice It or Lose It" (GDC Europe 2012: layered feedback, anticipation, over-exaggeration); Swink, *Game Feel* (2008: real-time control + simulated space + polish); Jenova Chen's flow/ Schell lens of "reward"; Also warning from puzzle-juice discussions: in puzzle games spend juice on milestones/chain events, not on every neutral tap, to avoid obscuring board state. So: **juice the beam and the payoff, keep selection cheap and crisp.**

### Direct recommendation
Do NOT add more piece types now. Add (a) a real *beam*, (b) a *musical, informative* run (each beat of the path = a note, rotator = chord/clunk), (c) *selection and fire anticipation*, (d) a *hold-the-payoff* moment + camera consequence in the world, (e) one new *interaction* that gives Predict panels agency (e.g. "draw the path" / pre-fire preview). Then one meta layer (collectibles/lore/hub that changes).

## ROUND 2 - BRAINSTORM A: new puzzle depth / mechanics (no text)
Format: **ID name** - what / why it feels good / cost / risk / touches.

A1. **Trace the beam (draw-your-prediction)** - In Predict panels, instead of picking an exit, the player drags a finger/cursor from the entry through cells; the game snaps a glowing line; you end on an edge. / Gives agency like The Witness line, makes the answer a *path* so partial credit is possible and the laser then *races along your line vs the real line*, forking where you went wrong. / M (new input mode in BoardView + PuzzleRound path compare) / risk: harder on touch; keep exit-pick as accessibility toggle / BoardView.NotifyCellClicked, PuzzleRound, SimulationResult.Beams.
A2. **Divergence reveal** - On wrong answer, play the beam to the cell where the player's *mental model* diverged (use A1 path) and flash that cell with a "!" ring. / Wrong answer becomes a lesson ("oh the rotator!"), the best Obra-Dinn style feedback / M / depends A1 (or approximate: the first rotator/teleporter/sleeper/one-way the beam touches) / S version: ring-highlight the first non-mirror object on the path.
A3. **Beam preview budget ("Ghost shot")** - Predict panels give 1 free "ghost shot" that fires the real beam but only the first N cells (e.g. up to the first object) in dim. / Risk/reward choice (use clue now, lose the flawless star) = decision richness without text / S-M / PanelScreen, BoardView.AnimateLaser(maxTicks) / risk: dilutes difficulty; make it replace the hint button.
A4. **Colored beams (RGB split)** - Splitter (exists as CellType.Splitter) outputs two coloured beams; coloured X exits must receive their own colour. / Multi-beam coordination, Lightmatter-like, visual spectacle / L (Beam needs Colour field; LaserEngine, RoutePuzzle target check) / risk: engine tests; start with 2 colours.
A5. **Prism** - a new piece that splits a white beam into R,G,B at 3 angles; filters (coloured mirror) only reflect one colour. / The Prism Tower wing name already promises it; huge "wow" visually / L.
A6. **Costly mirrors (tap budget as resource)** - Route panels show taps as dots vs par already; add *hard cap* panels where you only have N taps and some pieces cost 2 taps (a stuck/heavy mirror). / Scarcity forces optimization (Opus Magnum cost/cycle metric) / S-M / RoutePuzzle, RouteRound.Rotate.
A7. **Beam-through-beam interaction** - Two beams crossing at a cell fire a "node" (opens gate / flips a switch). / Emergence: the player discovers crossing is an event / L (LaserEngine needs cell-visit overlaps) / new piece "Crossing sensor".
A8. **Timed/moving mirrors (metronome)** - A mirror that auto-rotates every k ticks of the beam (like the rotator but per-piece) ("pendulum"). / Rhythm and timing - the player plans WHEN the beam arrives; fits the pellet tick model perfectly / M / CellType (new), LaserEngine tick counter, BoardView.React.
A9. **Memory panels (flash-then-cover)** - Board shown 3s then covered (reuse `SetCovered`); then predict. / Short brain-burn, high "I did it" for the ambitious / S / BoardView.SetCovered reuse; risk: accessibility, make optional "hard mode" star.
A10. **Shared-state panels across a set** - Rotator state persists between panels in the same set (e.g. sets "S" share a cog's orientation; solving one leaves the room's mirrors turned for the next). / Panels feel like one machine; cross-panel planning / M / StorySet, progress save of orientation.
A11. **Panels that edit other panels** - Solving Branch panel X rotates a mirror inside panel Y *in the world* (visible via the preview sprite in `StoryPanel.BuildPreview`). / World-level puzzle: "I solved a panel and *a different panel changed*" - Witness-level aha / M / StoryPanel.preview, GameProgress choice state.
A12. **World beam** - A real laser bar crossing a corridor between rooms, whose path depends on a *wall of mirrors you set via panels* and which powers a door. Walk to see it. / "The puzzle is the room" (Witness environmental / Antichamber) / L / 2D Light2D lines + raycast reuse of LaserEngine on a world grid.
A13. **Panel preview hints solution geometry** - The tiny preview sprite on powered panels (BuildPreview) becomes an animated minimap with a faint beam loop. / Curiosity pull from across the room / S / StoryPanel.BuildPreview.
A14. **Mirror that costs light (decay)** - Beam intensity reduces per bounce; X exits need min intensity (hidden by brightness). / Strategic route choice; legible by brightness not text / M-L / Beam, engine; risk: precision.
A15. **Reverse puzzles ("make it exit HERE")** - Predict inverted: X is shown, pick the *entry* that reaches it (Entry becomes the answer set). / Cheap new question type reusing engine; "work backwards" aha / M / PuzzleRound, LaserEngine from each edge entry; Route already has a solver (RouteSolver) which can verify.
A16. **Impossible-to-see panels (sound-only)** - A panel with hidden covers where you decide by listening to test-shot notes (Deduce it already exists). / Audio-puzzle aha and tie-in with notes / S given HiddenPuzzle exists / risk: audio accessibility.
A17. **Melody puzzles** - Route target is not an X but a *note pattern*: pieces make notes; arrange to play a short tune shown as 4 pitch dots. / Beautiful, synaesthetic, very "Monument Valley/Gorogoa" / L / SoundPlayer, new target type.
A18. **Locks that need two panels' beams** - Door requires BOTH panel A and B to be *currently* solved with right choice (already requiresChoices). Extend: door requires the choices of two branch panels to *match symbolically* (colour of exit). / Combinatorial world puzzles without text / S / StoryDoor.requiresChoices exists - mostly content.
A19. **Echo rooms (teleporter between panels)** - A teleporter pad in panel A and in panel B are linked (beam leaves A, appears in B). / Cross-panel mind-bender / L.
A20. **Undo-time (rewind scrub)** - A slider to scrub the beam animation back/forward after firing in Route. / Lets you *read* what happened (essential for rotator logic) - Braid-like. Also fixes "I didn't see which mirror flipped" / M / BoardView.AnimateLaser refactor to keyed timeline (compute ticks array first - it already does).
A21. **Par ghost/medals** - Route gold/silver/bronze by taps (par exists) + a faint "ghost solve" of the par solution from RouteSolver available after you solve. / Mastery, watch optimal, "oh!" / S-M / RouteSolver exists.
A22. **Sabotage mirror** - a Route-only piece that you must NOT tap (flipping it breaks the solution - tapping it is a trap). Already have decoys; make some decoys *attractive*. / content design not code / S.
A23. **Two-player-in-one (mirror twin boards)** - Two boards side by side; one tap rotates both mirrored. / Parallel reasoning; Patrick's-Parabox-style recursion light / M.
A24. **Recursive panel (panel-in-panel)** - A cell in a panel is itself a mini-board; the beam enters it and does a sub-puzzle (Parabox). / Bold, memorable, "oh that's clever" / L / big engine change; as concept only.

Sources used so far (web search): Jonasson & Purho "Juice It or Lose It" (layered feedback, anticipation; also caveat: in puzzle games juice milestones/chains rather than every neutral move); Swink *Game Feel* (control + simulated space + polish); Obra Dinn's "every 3 correct fates -> locked-in chime/chord" partial confirmation loop; Peggle's slow-mo last peg + Ode to Joy; Jonathan Blow's talk on wordless teaching and "once you understand the rule you cannot un-understand it"; Unity guidance: HDR colour + URP Bloom for glowing beams, haptics behind a single manager with on/off toggle and sparse use (Gamepad.SetMotorSpeeds must be zeroed manually; Handheld.Vibrate is blunt).
**Tech note for this codebase**: the board is uGUI (RectTransform cells, `laserRoot`), so a real beam must be a stretched `Image` per segment (or a custom `MaskableGraphic` mesh), not a `LineRenderer`; bloom needs the panel Canvas to be Screen Space - Camera (so URP post-processing applies) or fake it with additive-blended `ProceduralSprites.Glow` images (cheap, works today).

<!-- ROUND 2 CLOCK: see Get-Date entries below -->

## ROUND 3 - BRAINSTORM B: moment-to-moment game feel (BoardView / CellView / PanelScreen)

B1. **Real beam segments that persist** - Replace pellet-only with a trail: for each hop, spawn a stretched additive `Image` (core white + coloured glow) from cell centre to cell centre that grows with the pellet and stays until fade; corners get a round `Dot` joint. / You *see* the shape of the solution at the end (the thing you made) - the single biggest visual upgrade / M / BoardView.AnimateLaser, CreatePellet, Travel; new BeamSegment pool / risk: self-crossing visuals - use additive blend so crossings brighten ("X" glints). 
B2. **Whole-path afterglow hold** - After the final hop, hold the full beam bright 0.6s, then fade over 1.2s (instead of 0.15s + 0.3s). / The player gets to admire/understand their path; payoff needs duration / S / BoardView.AnimateLaser end (0.15s + FadeOut 0.3s) / risk none.
B3. **Ease the pellet (accelerate out of mirrors, brief hold)** - Use ease-in-out per hop + 40ms "kiss" dwell at objects. / Reads as physical light bouncing, gives rhythm so notes land *on* contact / S / BoardView.Travel (replace Lerp with SmoothStep; add dwell when step has object).
B4. **Pitch by geometry, notes by scale** - Instead of next-note-in-order, pick note from a pentatonic scale by *cell column + direction* (or by bounce count with a quantized rhythm), so a solution always sounds like a melody and *different solutions sound different*; replaying the same panel replays the same tune. / Player becomes a musician (Monument Valley, Tetris Effect); sonic memory of solved panels / S / SoundPlayer.PlayHit(Pos cell) already receives the cell; synthNotes is 13 notes - map to a pentatonic subset; add pitch via AudioSource.pitch for octaves.
B5. **Rhythm quantize** - Fix StepSeconds to a musical tempo (e.g. 0.15s = 100bpm 8ths) so the hops are *in time*. / Rhythmic hops feel intentional; with B4 yields a groove / S / BoardView.StepSeconds.
B6. **Rotator ripple + clunk** - When a rotator fires, the cog squash-pulses, a ring shockwave `Flash` expands across the board and each rotatable cell turns in a wave ordered by distance (30ms stagger) with a "tick-tick-tick" sound rising. / It makes the "global flip" aha *visible and audible* (this is the Clockwork wing's whole selling point) / S-M / BoardView.React RotatorTriggered: currently `foreach other.RotateClockwise()` all at once with no sound.
B7. **Rotate with overshoot + settle** - `CellView.RotateRoutine` (not shown, lines 300+) uses lerp; give it an elastic overshoot of 8 deg, plus a tiny squash. / Tap feels physical / S / CellView.RotateRoutine.
B8. **Selection pop** - Selecting an exit: frame scales 1.0 -> 1.15 -> 1.0 (0.12s) + short soft "tick" sound + a thin line/ping from the entry to the chosen cell (a "target lock" feel). / The only action in Predict panels finally has weight / S / CellView.SetSelected, SoundPlayer.PlayTap/new PlayUiTick.
B9. **Hover/press feedback** - On pointer down the cell shrinks 0.94, on release springs; hover raises a gentle glow (CellView implements IPointerEnter/Exit already, only a 35% white frame). / Responsiveness 'liquid' feel / S / CellView.
B10. **Fire anticipation** - Before the beam launches: the entry emitter glows up + charge whine (rising pitch 0.25s) + board dims 15% + a small recoil (board scale 0.99). Then *ZAP*. / Anticipation -> action -> payoff, per Jonasson/Purho / S / PanelScreen.Confirm, BoardView.AnimateLaser start, new SoundPlayer.PlayCharge (synth sweep generated procedurally in code with AudioClip.Create - no asset needed).
B11. **Beam head flare + comet trail** - Pellet gets a short fading tail of 6 afterimages (pooled) and chromatic edge. / Even without B1, a comet reads faster/more laser-like / S / BoardView.CreatePellet.
B12. **Impact sparks** - At every mirror contact emit 6-10 small additive dots outward (uGUI Image pool, 0.25s lifetime), direction = reflected direction. / Reflection direction is *shown* (teaches mirror logic) + satisfying sparks / M / BoardView.React; needs `ProceduralSprites.Dot`.
B13. **Camera/board punch on rotator & exit** - Whole board `RectTransform` impulse (2-3 px, 0.1s damped sine) on rotator and bigger one on exit reached; PanelScreen's world camera gets a tiny zoom punch when a panel is solved. / Weight, but restrained per puzzle-juice warning / S / BoardView (add `Punch(float)`), CameraFollow.
B14. **Exit arrival bloom** - When a beam reaches an edge cell: the cell flashes white then colour, a ring expands, the edge tile "lights" like a lamp, and the tone is the *highest* of the run. / The exit is the climax; make the beam *end* with a punctuation mark / S / BoardView.AnimateLaser end, CellView.SetMark.
B15. **Last-bounce slow-mo (Peggle)** - Final 2 hops run at 0.5x speed with the pitch sliding up. / Anticipation of the verdict, tension before pass/fail - turns a verdict into a tiny drama / S / BoardView.Travel seconds param for last ticks (lastTick known).
B16. **Wrong-answer: gentle, informative** - Instead of big red cross + 1.2s wait: soft dull "thunk" (low note with fast decay), your chosen cell shakes (±4px, 0.2s), the real exit lights with a *green question-mark-free* pulse, and the board auto-resets after 0.6s *or on the first tap*. / Fails are cheap and fast = retry loop ("one more go"); informational colour not shame / S / PanelScreen.PredictAnswer (WaitForSeconds(1.2f) -> skippable), CellView shake.
B17. **Near-miss feedback** - If the player's chosen exit is adjacent to the true exit or on the same edge, show a "warm" pulse (orange) instead of red. / "So close" is motivating; wrong + warm differs from wrong + cold / S / PuzzleRound.Submit / AnswerResult.
B18. **Solve lingers, never auto-closes** - On solve: beam holds, panel frame blooms in wing colour, star/dots animate in (the header dot fills with a pop and a note), and the screen closes on tap/E *or* after 2.0s with a camera push-out. / The solve is the product; auto-closing at 0.9s sells it short / S / PanelScreen.Solved (WaitForSeconds 0.9f then Close()).
B19. **Dot-fill animation + set-complete burst** - On solve the header dot for this panel flies in as a lit orb with a "plink"; when the set completes the whole row sparkles and a chord plays. / Meaningful progress tick ("3 of 4!") / S-M / PanelScreen.BuildHeader (static today).
B20. **Squash & stretch on cells that get hit** - `CellView.Pulse` scales uniformly 1.3x. Use non-uniform: compress along the incoming axis, stretch across (like a bell). / Reads as an impact, direction-aware / S / CellView.PulseRoutine (needs incoming dir from BeamStep).
B21. **Screen flash on solve** - 6% additive white overlay for 80ms + vignette brighten. / Cheap 'ding' for the eyes / S / PanelScreen (add full-screen Image).
B22. **Chain reaction look for splitters** - Splitter hit: parent pellet pops into 2 with a small burst and a harmonic (two notes at once: root + fifth). / Branching light is the prettiest thing the engine does; sound it as a chord / S / BoardView.AnimateLaser split block.
B23. **Gamepad rumble / mobile vibration (sparse)** - HapticManager: tiny pulse on exit arrival, medium on solve, double-tap on wrong; never during travel. Toggle in pause menu. / Physical confirmation, esp. on handheld; guidance: keep sparse / S / new Haptics static + StoryPlayer already reads Gamepad.
B24. **Ghost previews of rotation (Route)** - While hovering a piece, show a faint ghost of its next orientation, and optionally a dotted "what beam would do from here" for 1 cell. / Reduces blind tapping, increases "I know what I'm doing" confidence / S / CellView hover state.
B25. **Undo/Redo + scrub in Route** - Right-click/Backspace undo last tap with reverse rotation sound; timeline scrub after firing. / Removes fear, enables experimentation like Opus Magnum's reverse / M / RouteRound (Moves history), PanelScreen.ClearOrReset only resets all.
B26. **Entry emitter alive** - The entry cell idles with a breathing glow + tiny sparks leaving along the beam direction. / Tells the player where light *comes from* and makes the board feel powered even before action / S / CellView entry sprite, BoardView.Update (has pulse).
B27. **Board 'boot-up' on open** - When a panel opens, cells light in a wave from the entry outward (60ms stagger, tiny tick sounds ascending). / Every panel starts with a little ceremony and sets expectations of rhythm / S / PanelScreen.Open/Fade, CellView.Create (add Pop(delay)).
B28. **Edge-cell "tuning fork"** - Edge cells that are valid answers emit a low hum pitch on hover (each edge has a pitch). / Spatial audio cue in the answering moment; learning by ear / S / CellView.OnPointerEnter.
B29. **Mistake-streak softener (hint ladder)** - After 2 wrong guesses in a row the hint pulse starts automatically showing *the first object the beam hits*; after 4 it shows the first two cells of the path. / Never-stuck without text, preserves star only for first-try / S / PanelScreen._attempts exists.
B30. **Panel-open from the world with a camera dolly** - Press E: camera zooms to the panel tile, the screen expands from the panel's world rectangle (not a fade) into full screen; closing shrinks back. / Spatial continuity, reduces "UI window" feel; Witness/Tunic style / M / PanelScreen.Fade; world camera ortho size lerp.

## ROUND 3 - BRAINSTORM C: audio

C1. **Adaptive music: layered stems per wing** - One looping base pad starts when the player first enters the facility; each solved panel in a set un-mutes a stem (arp, bass, pulse...). Complete set = full arrangement; wing doors change the key. / Progress is *audible*; "the facility is waking up" / M (needs music assets or procedural synth) / New MusicDirector reading `GameProgress` set counts; StorySet.SolvedCount.
C2. **Procedural ambient** - Low hum + random distant servo/drip using generated `AudioClip.Create` buffers (like SoundPlayer could). / Removes dead silence cheaply, no asset licensing / S-M / New AmbientPlayer.
C3. **Footsteps + soft metal tick** - Footstep every 0.35s of travel on a surface-pitch per room (tint). / Movement gets weight; solves "weightless" walking / S / StoryPlayer.Update/FixedUpdate distance accumulator.
C4. **Door sound: charge -> clunk -> hiss** - Rising tone while cable sweeps, a heavy "thunk" as the slab starts, whoosh as it lifts, low rumble. 3D panned at door position. / Feedback for 'the thing you did changed the world', spatial audio tells you where to look / S / StoryDoor.MoveRoutine, StoryCable.Sweep (per segment tick with rising pitch), StoryPanel.SolveFlash.
C5. **Cable pulse note ladder** - Each segment lights with a note going up the scale; at the end, a resolved chord at the door. / The cable becomes a little melody that *travels to* the door - a Witness-like power-up / S / StoryCable.Sweep.
C6. **Panel proximity hum** - Powered unsolved panels emit a quiet pitched hum (pitch by wing), louder as you approach; solved ones are silent/consonant. / Audio navigation; you *hear* where the unsolved ones are (supports 'never stuck') / S-M / AudioSource on StoryPanel.
C7. **UI sounds** - click, back, hint, clear, menu navigation. / Menu feels alive / S / UiFactory.SetOnClick central hook => one line adds a click to every button.
C8. **Wing key identity** - Each wing is a mode/key: Mirror Hall C major pentatonic, Relay Station whole-tone, Clockwork 5/4 ticking, Prism Tower lydian shimmer. All note ladders use that scale. / Each area *sounds* different without any art / S (just scale tables) / SoundPlayer.
C9. **Solve = completion of the melody** - On solve the bounce notes replay *together* as a chord (arpeggio collapse) = "the tune you wrote resolves". / Closure / S / BoardView after AnimateLaser, collect notes list.
C10. **Failure tone is musical** - Wrong answer plays the same notes but minor-flattened / detuned rather than a generic low note. / Informative without harshness / S / SoundPlayer.PlayAnswer(false).
C11. **Silence as a tool** - Music ducks 70% when a panel opens and swells at the solve. / Focus + contrast = emotional beat / S / MusicDirector.
C12. **Procedural SFX via code** - Generate click, whine, thunk, zap AudioClips from math (sine/saw envelopes) so no assets needed. / Solo-dev friendly; consistent timbre / S-M / SoundPlayer (it already holds the voice pool - add `static AudioClip Synth(...)`).
C13. **Dynamic pitch-bend on rotator** - global flip does a *pitch-slide* down on all notes in the run after it (the world 'warps'). / Audio signals rule change (Baba "rule broken" vibes) / S.
C14. **Sonic wayfinding for the secret vault** - A faint harmonic that appears in the music near the branch-secret (quiet chimes) / Reward curiosity via hearing / S-M.

## ROUND 3 notes
At this point: ~30 + 14 + 24 = 68 ideas logged (A1-24, B1-30, C1-14).

Clock check after Round 3: 20:23:19 (3 min in).

## ROUND 4 - BRAINSTORM D: world and meta (StoryWorld / StoryDoor / StoryCable / StoryPanel / MapScreen / GameProgress)

D1. **Solve-cam (camera shows the consequence)** - After a panel closes, camera pans along the lit cable (follow the Sweep) to the door/panel it powers, holds on it opening, then returns to the player. Player input is frozen ~2.5s, skip with any key. / Cause->effect is visible; this is the Witness's "the cable lights and you follow it" - currently the player must wander to discover the effect / M / StoryWorld.OnPanelSolved -> RefreshAll(true); CameraFollow needs a `LookAt(target, seconds)` override; StoryCable knows its end light; StoryDoor position.
D2. **Hub that visibly heals** - The central hub starts dark/cracked; each wing's completion adds light fixtures, a hanging-vine/plant sprite, floor markings that glow in the wing's tint. At 100% the hub ceiling opens. / "My actions rebuilt this place" - ownership + visible progress (Islanders, Tunic, Hollow Knight areas) / M / StoryRooms tint, FlickerLight exists (use as 'sick light' that stabilises as sets complete).
D3. **Dead-light flicker that stabilises** - Existing `FlickerLight` flickers; reduce flicker amplitude as a room's solved fraction grows. / Free, wordless "this room is healing" / S / FlickerLight, StorySet.SolvedCount.
D4. **Lore as geometry, not text** - Discoverable objects: a burnt desk with a still-ticking monitor showing a looping mini-beam pattern; a child's drawing of a laser; a maintenance cart parked at a wing door. Interact (E) triggers a 3-second 'memory glimpse' as a silhouetted laser-diagram animation (wordless, Obra Dinn-ish). / Story via vision, rewards exploration with meaning / M (art) / new `StoryLore` : IStoryReactive; MapScreen counts them.
D5. **Collectible "light prisms" (shards)** - Hidden in off-path rooms, behind a Branch choice or a bonus panel; each prism you collect is placed in a lamp in the hub that projects a coloured beam on the wall. / Collect-them-all curiosity with *beautiful* payoff (a rainbow wall) / M / GameProgress (new set of ids), MapScreen (count dots).
D6. **Secret panels via observation** - A panel in the wild with NO power cable; its preview sprite is *visible elsewhere in the world as a wall mural* - hint that its answer is painted on a wall in another wing (Witness "environmental puzzle" aha). / The strongest "oh that's clever!" for explorers / M-L (content) / StoryPanel.poweredBy, new `StoryMural` sprite.
D7. **Vault payoff = *new verb*, not another panel** - V1 is flagged PLACEHOLDER. Make the vault grant a persistent *ability*: e.g. "ghost shot" (A3), "see-through covers", or a second colour of beam (red/blue) that all later panels can use optionally. / Reward changes how you play (Metroidvania item feeling; Tunic manual pages) / M / PanelScreen, GameProgress.
D8. **Par-star mastery layer** - Each panel has a flawless star (exists). Add *wing mastery*: all stars in a wing => a golden cable that runs *on top* of the normal cable and a bonus note in the music. / Mastery with a visible, aesthetic reward; optional / S-M / StoryCable second renderer; PanelScreen.RefreshStatus already knows flawless.
D9. **Speed-solve ghosts** - Challenge mode: a faint "ghost" of the best run's tap order replays beside the current. / Gentle competition against self / M / ChallengeSession.
D10. **Daily puzzle** - One generated panel per day (GridGenerator already exists with seeds in GenerationParameters). Seed = date; result shared as an emoji grid ("🟩🟥🟩" for tries). / Habit loop + social sharing at zero content cost / M (seed plumbing + share string) / Core.Generation, MenuController new button.
D11. **Share-a-solution clip/photo mode** - A button that renders the final beam path over a clean board as a PNG (ScreenshotCapture.cs already exists) with the notes drawn as a stave. / Shareable art; beam path is attractive if B1 done / S-M / ScreenshotCapture.
D12. **Level editor + codes** - Players author a grid (the `StoryPanelSpec` rows text format is already a tiny serialisable grammar), validate with RouteSolver/`StoryPanelSpec.Validate`, share a code string. / Community loop for a puzzle game costs nothing in content; "make a puzzle that fools a friend" is a great activity / L / Core.Story StoryPanelSpec.Validate.
D13. **Replay "memory room"** - A room where solved panels' beams loop at half-brightness on a wall like a gallery of your paths (each coloured by its wing). / Retrospective pride; also hub decoration / M / needs saved beam path data (can be recomputed from the panel's Route solution).
D14. **Map reveals via light** - MapScreen currently marks visited rooms; add small lamp icons that pulse when a room has unsolved *powered* panels, and a different glyph for a branch-affected door. / Wordless pointer to "what next" when stuck / S / MapScreen, StoryRooms.
D15. **Wing completion ceremony** - Completing the last capstone: lights across the whole map surge in a ring from that room, a chord, brief slow-mo, camera pulls up to show the wing's cables all lit together. / Big beat to sit between 1-hour sessions / M / StoryWorld.
D16. **Hub terminal "light show"** - A hub console lets you play back a rhythm from all solved panels' melodies (see B4) like a jukebox. / The player realises they have been composing the whole time - an emotional "oh!" at ~hour 3 / M.
D17. **Persistent world changes from Branch choices** - Branch choice not only opens/closes door; it visibly *re-routes cables*: light flows through a different pipe, a bridge extends or retracts with sound. / Makes the choice feel authored and consequential (reversible) / M / StoryDoor.requiresChoices, StoryCable.onlyWhenExit already modelled - mostly art/feedback.
D18. **Challenge-mode meta from the story** - Unlock Classic/Challenge levels by discovering terminals in the facility (diegetic menu). / Cohesion between modes, replay hooks / M / MenuController, GameProgress.
D19. **Leaderboard of lowest taps / fastest** - Steam/GameJolt optional. / Replay incentive for the mastery crowd / M-L (platform dependent).
D20. **Time-of-day / power-level lighting** - Global 2D light ambient rises with total progress (dark -> dim -> day). / Free, huge atmospheric payoff; uses existing Light2D / S / StoryWorld.RefreshAll sets `Light2D` global intensity.

## ROUND 4 - BRAINSTORM E: pacing, progression, onboarding

E1. **Reward cadence ladder** - Define 4 reward sizes: tick (each beam note), small (panel solve: dot lights + plink), medium (set complete: chord + camera to cable end), large (wing complete: ceremony). Currently only the "door" size exists. / Vampire-Survivors-style continuous drip; reduces "flat" sessions / S (design) / see B/C/D.
E2. **Breathing rooms** - After each capstone, a safe, bright, puzzle-free room with a lore beat or a pretty light puzzle (non-gated beam-play toy). / Pacing = tension/release; Witness has many these / S-M / content/StoryRooms.
E3. **Sandbox toy room** - A free-play board where the player places mirrors by tapping and watches the beam in real time (no goal), with the full audio/visual juice. / The best juice test-bed *and* the fun of beam-play for its own sake (Lightmatter/Poly Bridge sandbox); unlock new piece types as you meet them in the story / M / BoardView.Show(PuzzleGrid) + Route tapping already supports bare grids ("Route it" with no targets).
E4. **Aha sequencing audit** - For each wing, order panels: trivial teach -> same room, new question -> trap that exploits misread rule -> capstone. StoryStarter already does this. Add a visual signature (a tiny wing glyph on a cell) so players *recognise the lesson* later. / Reinforces mastery / S.
E5. **Instant retry, zero friction** - Wrong answer resets in 0.5s; Route "tap to reset" instantly; keep the player's last selection ghosted so they only adjust. / Failure cheap => tolerance for hard puzzles ("one more try" Super Meat Boy principle) / S / PanelScreen.
E6. **Progressive hint ladder (no text)** - hint 1: pulse interactive pieces (exists). hint 2: ring the first object on the path. hint 3: dotted segment of the first 3 hops. Costs the star only. / Never stuck; keeps agency / S-M / PanelScreen.PulseHint.
E7. **Skip token** - Every N solved panels grants a 'skip' (lights the panel green without star), used from the panel screen long-press. Never required. / Removes rage-quit moment on stuck panels, the rest of the world still gates progress / S / GameProgress, PanelScreen.
E8. **Parallel paths** - World layout: at any time at least 2 unsolved powered panels in different wings, so being stuck = try elsewhere (Witness open-world principle). / Biggest anti-frustration tool, a pure design/ordering matter; the Hub + Branch panels already approximate this / S (content audit).
E9. **First 5 minutes script** - Spawn facing the first panel; E1's trivial board with *beam preview animation* auto-playing once (the player sees the beam go straight across), then the panel asks the player to repeat it; first solve triggers a *big* set of effects (hero moment) to teach 'solve = spectacle'. / First-impression "oh this is cool" / M / StoryWorld (showHints on first panel exists).
E10. **Early-game juice dial** - First 3 solves get 2x effects (louder, slower slow-mo), later reduce to normal. / Hooks the player, then respects the grind / S.
E11. **Session-end summary as imagery** - On quitting, show a 3s image of the facility with newly lit cables since last session. / "Welcome back" progress memory, re-entry motivation / S / StoryWorld.QuitToMenu.
E12. **Classic mode ramp** - Classic currently scores 100/correct + time. Add a "combo of correct answers" streak chime that climbs the scale (each consecutive correct answer = next scale degree), breaks with a gentle detune. / Streak chime = Tetris/Peggle excitement; streak text exists (`streakText`) but only text / S / GameController lines ~372-383.
E13. **Challenge mode risk/reward** - Wrong = -5s; make *time bank* visible as a dwindling glowing fuse-line around the board; the last 10s tint red and tempo of music rises. / Tension through diegetic visuals / M / ChallengeSession.
E14. **Streak shield / cashout** - After streak 5 allow a "bank" action (lock streak points) vs risk continuing to x5. / Risk/reward decision in Classic / M / Scoring.

Clock check (end of Round 4): see next Get-Date line.

Clock check after Round 4: 20:24:01. Continuing; more reading done (LaserEngine, MenuController, GameController.AnswerRoutine).

## ROUND 5 - NEW FINDINGS FROM DEEPER READING

1. **Classic/Challenge spoil their own verdict.** `GameController.AnswerRoutine` sets `feedbackText = "CORRECT"/"INCORRECT"` and calls `SoundPlayer.PlayAnswer(...)` / `PlayFanfare()` **before** `yield return board.PlayLaser(answer)`. So the player is told the answer, with a tone, *then* shown a laser that no longer matters. Anticipation -> action -> payoff is literally inverted into payoff -> action. Moving the verdict to *after* the beam (or to the beam's last hop) is a ~10-line change and probably the single largest "satisfaction" fix in Classic/Challenge. (Story's `PanelScreen.PredictAnswer` is correct here: beam first, then verdict.)
2. **The verdict sound collides with the note ladder.** `PlayAnswer` is a voice from the same 8-voice pool as the ladder notes, using the same synth timbre: the "answer" is indistinguishable from "one more note". Give verdicts a distinct timbre/chord.
3. **Hidden ("Deduce it") is secretly the best loop**: you choose where to fire, read evidence (labels on edge cells), update a belief about covered cells, and confirm - Mastermind/Battleship/Obra Dinn-like. It has genuine information-seeking decisions and a par. It is *not in the Story mode*. A Story wing of Deduce panels (covers + test shots) would add a decision-rich verb the Story currently lacks.
4. **The Route verb is the most "toy-like"** (touch -> instant motion), but taps don't show consequence until Fire. A *live preview beam* (faint beam updates after every tap) would turn the Route panel into a toy and remove the blind fire step (it could remain as "commit" to get the score/star). Concern: it removes the deduction. Solution: only show *the first N cells of the beam* (e.g., up to the first object) or only after the first fire (A3/E6).
5. **Menu** is utilitarian text buttons ("EXPLORE FACILITY", "SOUND: ON", "UNLOCK ALL LEVELS: ON/OFF" is visible to players - fine for dev, but it signals prototype). The Story mode is the headline mode but is just the top button; the menu has no atmosphere, music, beam, or animated logo.
6. **Engine fact for design**: beams are tick-synchronous, deterministic, one cell per round, `Beam.ParentId` splits, rotators are global, activated bumpers and splitters are single-use. The engine already supports *timeline* thinking (BoardView builds `tickOf`). That makes scrubbing (A20), rhythm quantization (B5), and metronome pieces (A8) cheap on the engine side.
7. **No object-specific audio/visual identity**: every object plays the next ladder note and the same 1.3x pulse. Teleporter gets a white flash, rotators spin cells, but the *sound* of a rotator/teleporter/sleeper/one-way/splitter is identical. Piece-specific timbres (see C-list: bell for mirror, whoosh for teleporter, ratchet for rotator, glass 'ting' for one-way, 'wake-up' rising blip for sleeper, chord for splitter) teach the rules by ear.

## ROUND 5 - BRAINSTORM F: the 15 cheapest changes with the biggest perceived-quality effect
(Order = my ranking of effect/cost. S = under a day. All touch only existing files.)

F1. **Verdict AFTER the beam in Classic/Challenge** - Move `feedbackText` + `PlayAnswer/PlayFanfare` below `yield return board.PlayLaser(answer)` in `GameController.AnswerRoutine`. / Restores tension & payoff / 15 min.
F2. **Don't auto-close solved Story panels abruptly** - In `PanelScreen.Solved`, hold the full beam, pop the header dot, wait for 1.6s (or key press), then fade; also fade the beam slower (`BoardView.AnimateLaser` end: 0.15+0.3s -> 0.5+1.0s). / Payoff has duration / 1-2h.
F3. **Beam trail: leave the lit path** - Spawn a simple stretched additive `Image` between each pair of cell centres as the pellet arrives (don't destroy until fade); round dots at joints. / The player sees the *shape* of the solution - the beam finally looks like a laser / 3-5h (the single biggest visual win).
F4. **Selection pop + tick sound** - `CellView.SetSelected(true)`: scale 1.12 -> 1.0 via coroutine, `SoundPlayer.PlayTap()`; deselect gets a lower tick. / The only action in Predict now feels like a press / 1h.
F5. **Door/cable/panel sounds** - `StoryCable.Sweep`: one rising note per segment; `StoryDoor.MoveRoutine`: low thunk at start + noise whoosh; `StoryPanel.SolveFlash`: a chord. Use `SoundPlayer` synth notes first (ladder up), later real SFX. / Silent world events are the most obvious hole / 2-3h.
F6. **Camera solve-glance** - After solve, `CameraFollow` pans to the door/cable end for 1.5s, then back (skippable). / Visible consequences / 3h (needs `LookAt` in CameraFollow + `StoryDoor`/`StoryCable` positions).
F7. **Piece-specific note timbres** - Use `AudioSource.pitch` multipliers + different volumes per `CellType` in `SoundPlayer.PlayHit(Pos, CellType)` (rotator = pitched down tick-clunk, teleporter = octave up, sleeper = quiet then loud on 2nd touch). / Rules become audible / 2h (no new assets).
F8. **Slower, tempo-locked beam with ease** - StepSeconds 0.14 -> ~0.18 with SmoothStep per hop; last two hops slow. / Looks deliberate; gives notes breathing room / 1h.
F9. **Rotator ripple** - stagger `RotateClockwise` by distance from the cog (30ms/cell) + ring `Flash` + ratchet sound. / Makes the Clockwork aha legible / 2h (BoardView.React).
F10. **Wrong-answer shake + faster reset** - Wrong cell shakes ±4px for 0.2s; reset wait 1.2s -> 0.6s, skip on tap. / Cheap, fast iteration feels better / 1h (PanelScreen.PredictAnswer).
F11. **Player footsteps and a tiny dust puff** - `StoryPlayer`: distance accumulator -> `SoundPlayer.PlayStep()` (low tick, pitch randomised ±8%) + 2-3 fading dot sprites. / Walking stops feeling weightless / 2h.
F12. **UI click everywhere** - Hook `UiFactory.SetOnClick` to also call `SoundPlayer.PlayTap()` (soft) so every button in menu/pause/panel has a click. / One line, whole UI feels alive / 20 min.
F13. **Ambient drone + facility hum** - one looping generated `AudioClip` (two detuned sines + filtered noise) at 15% volume, 3s fade-in in StoryWorld/Menu; ducks when a panel opens. / Ends the dead silence that makes the facility feel like an empty test scene / 2-3h (procedural `AudioClip.Create`).
F14. **Hero first-solve** - On the very first story panel solve: 2x slow beam, screen flash, bigger bloom, a longer cable sweep *and* camera glance to the first door (the one real "this game does things" beat). / First impressions / 1-2h given F2/F5/F6.
F15. **Panel-open ceremony** - Cells pop in a ripple from the entry (50ms stagger), entry emitter glows, small rising tick per cell (ascending), board scales 0.9->1 with overshoot. / Every panel opening gives a micro-reward and signals "ready" / 2h (CellView.Create gets a delay arg; `PanelScreen.Open`).

(Runner-ups: F16 stars/dots animation when earned; F17 hover glow; F18 main-menu animated beam behind the title; F19 "NEW" glow dot on map room with newly powered panel; F20 micro-haptics.)

Idea count so far: A24 + B30 + C14 + D20 + E14 + F20 = 122.

Clock check after Round 5: 20:24:37 (4m13s elapsed). 

## ROUND 6 - BRAINSTORM G: bold / "oh that's clever" ideas

G1. **The facility is a song (global sequencer)** - Every solved panel's beam path is stored as a note sequence (per B4: column/direction -> pentatonic note, per-piece timbre). A hub "jukebox" loop plays all solved panels' melodies layered by wing; in the world, each solved panel's screen shows a *tiny looping beam* in sync with the loop. Finishing the game = the whole facility humming a composition *you* authored with your solutions. / Player authorship + emergent audio; makes the world feel alive and gives a meta-reward you can't get from a door / L (M if just hub + 4 wings) / New `FacilityMusic`, `StoryPanel.preview` animated, `GameProgress` already stores solved/choice; note sequences recomputable from `StoryPanelSpec` + solution (Route solution: RouteSolver; Predict: LaserSimulator).
G2. **Glyph doors (your solutions become a language)** - A solved panel's *beam path silhouette* is stamped as a glyph on the wall of the room (thin line art of the path). Secret doors want glyph *combinations* (e.g. two glyphs overlaid make a third): a door shows a ghosted composite and the player must find the two source panels. / Wordless Myst/Witness knowledge-as-key. Collectible + puzzle + beauty / M-L / StoryDoor (new requirement type), path glyph rendering reuse B1's beam renderer in a world-space texture.
G3. **World-scale beam rooms** - A real room where the walkable floor is the grid: mirror posts are physical objects you push (Sokoban) to steer a *world beam* (Light2D line + a hand-rolled raycast from `LaserEngine` with the room as a grid). / The facility is both walkable & puzzle (Witness's island = puzzle) - bold, makes the world the fun, uses the engine you already have / L (new `WorldLaserRoom` + pushable piece + `LaserEngine` over a PuzzleGrid built from tilemap) / risk: new verb, collisions; do one proof room.
G4. **Be the beam (final wing)** - A wing where the player character *is* the light pellet; rooms are boards; walking = hop; mirrors redirect you (Patrick's Parabox-ish/Lightmatter sliding). / Perspective flip is a great late-game surprise / L (separate controller) / only if G3 succeeds.
G5. **Stake-your-confidence (Classic/Challenge)** - Before confirming, optionally hold the confirm button to 'stake' 2x points; a wrong answer loses double. The hold fills a ring and hums rising. / Decision richness + tension in Classic with no new content; 'confidence' is a real mastery axis (Obra Dinn/poker) / S-M / GameController.Confirm, Scoring.
G6. **Fork-your-prediction (A1 variant, 'ghost line')** - In Predict, the player taps a cell on the *path* (any interior cell) to drop 'waypoints' as they reason. These are free notes/markers (like pencil on paper), shown as small dots; the final answer is still an exit. / Gives players an outlet for working things out (this is what players do on paper anyway) = expression + 'I'm making progress' feeling / S-M / BoardView (new `MarkerLayer`), PuzzleRound untouched. Great for mobile. (Opus Magnum/Baba let you externalise thinking.)
G7. **Hold-to-peek 'memory ghost'** - After a wrong guess the board resets; holding a key shows the previous beam as a dim afterimage for 3s. / Learning from failure without text, avoids notebook / S / BoardView keeps last SimulationResult.
G8. **Beam sketches in the dust** - The first time any beam hits an *unsolved-door* region (e.g. a wing you cannot enter), it paints a faint line across the world window (cable-like). Subtle environmental anticipation of what's coming. / Foreshadowing = anticipation of future reward / M-art.
G9. **Mirror ghost NPC (engineer's trail)** - Faint ghost footprint/light trail along the optimal route through the facility (shows where the previous engineer went), fading as you go. / Gentle guidance + story mood / M.
G10. **Photo & recording of beams** - 'Replay your solve' GIF-export of the beam animation. / Shareable moment, free marketing / M.
G11. **Mirror Hall -> real mirrors reflect the world** - Mirrors in the facility's rooms are *shiny* with a reflection shader; the player's own sprite appears reflected on them. / Pure atmosphere ties theme to world / M (shader).
G12. **Collapse the board into the wall** - Panel screen opening isn't a modal: the panel's world sprite scales up to fill the screen with the world still visible (blurred) behind and the cable glow continuing to pulse around the edges. / Spatial continuity; the panel feels like a thing in the world / M / PanelScreen fade (see B30).
G13. **Sleep/Wake as a metaphor** - The facility is 'asleep': ambient lighting 20%, no music except the hum. Each wing restored 'wakes' lights, adds music layers, makes machines (fans, conveyor sprites) move. Final: a sunrise through a skylight in the hub. / Emotional arc without text; wordless story spine = 'restore power' / M / D2/D20/C1 combined.
G14. **Cross-mode crossover** - Each Story wing's capstone also unlocks that wing's *Classic* set (diegetic unlock) and every Classic 3-star set drops a 'prism' collectible into the facility. / Gives each mode a reason to feed the other / S-M.
G15. **Anti-brute-force without text** - In Predict, if the player submits 3 wrong in a row the panel *dims* and a 5s breathing 'think' animation (beam path outline of the first object) appears before the board is re-enabled. / Discourages click-guessing gently / S / PanelScreen._attempts.
G16. **Panel 'echoes' in hallways** - Corridors show faint, slow ghost beams along the walls echoing the *just-solved* panel's path (like light leaking through cables) for 10s after solve. / Afterglow of accomplishment while walking away / M.
G17. **Rhythm mode** - Beam hops sync to a metronome; the player taps an exit *on the beat the beam arrives* in a shoot-em Guitar Hero overlay (optional challenge). / Skill expression in time domain, ties audio to gameplay / L.
G18. **Tiny-board 'micro' mode** - 3x3 boards in speedrun rounds, 10 in 30s. / Pace variation; fast feedback loops produce 'flow' / S (generator params) / GridGenerator + Challenge.

## ROUND 6 - IMPLEMENTATION SKETCHES FOR THE LIKELY TOP PICKS (so the final list is actionable)

**S1. Beam trail (F3/B1/B2) - `BoardView`**
- Add `List<GameObject> _beamPieces` under `laserRoot`. In `AnimateLaser`, when building `hops`, also create for each hop an `Image` (sprite `ProceduralSprites.Dot` or a 1-px white sprite) with `rectTransform.pivot=(0,0.5)`, anchored at hop.From, rotation `Atan2(dy,dx)`, height `_cellSize*0.16`, width 0. In `Travel`, set `width = Vector2.Distance(From,pellet.Position)` each frame. Additive material: create once `new Material(Shader.Find("UI/Default"))` has no additive; use `UI/Unlit/Transparent` or a tiny custom `UI/Additive` shader file (S); or fake glow with two images (wide soft `ProceduralSprites.Glow`-like strip at alpha .35 and narrow white-red core).
- Joints: at each hop end, place a `Dot` image at the cell centre sized to beam width.
- Fade: at end, `FadeOut(pellets, 0.3f)` becomes `FadeAll(1.0f)` over pellets + beam pieces; hold 0.5s first (B2).
- Splits: nothing special; each child hop makes its own strips.
- `ClearLaser()` already destroys all children of `laserRoot` => beam pieces get cleaned automatically.
- Risk: `Build()` calls `StopAllCoroutines`+`ClearLaser`; pieces live in laserRoot so safe.

**S2. Verdict ordering (F1) - `GameController.AnswerRoutine`**
Move the four lines that set `feedbackText`/sounds to after `yield return board.PlayLaser(answer)`. For extra anticipation, keep the HUD blank during the beam and make the *last note* of the ladder a rising/falling pair depending on correctness inside `BoardView.MarkAnswer` -> `SoundPlayer.PlayAnswer`.

**S3. Melody from geometry (B4/F7) - `SoundPlayer`**
`PlayHit(Pos cell, CellType type, Direction dir)`: pick degree = (cell.Col + 2*cell.Row + (int)dir) % 5 on a pentatonic table over the 13 synth notes (C3 D3 E3 G3 A3 ...: indices 0,2,4,7,9,12 for the clips; chromatic set is C3 C#3 D3 D#3 E3 F3 F#3 G3 G#3 A3 A#3 B3 C4). Apply `voice.pitch` = 1 for mirrors, 0.5 for rotators (octave down clunk), 2 for teleporters; add a pitched-down 'tick' for ActivatedBumper first pass and a normal note for the second pass. Keep `_noteIndex` only for tie-breaking. Result: same panel = same tune; different panel = different tune; players start to *hear* if they diverge.

**S4. Cause-and-effect camera (F6) - `CameraFollow`, `StoryWorld`**
Add `public IEnumerator Glance(Vector3 point, float hold)` in CameraFollow (sets an override target, lerps to point over 0.5s, holds, returns). In `StoryWorld.OnPanelSolved`, after `RefreshAll(true)`, find the first `IStoryReactive` that *changed state* this refresh (StoryDoor.IsOpen flipped, StoryPanel.IsPowered flipped, StoryCable.IsLit flipped), collect their positions, and `Glance` at the farthest/most important. Freeze player during the glance via `player.Frozen`.

**S5. Rotator ripple (F9) - `BoardView.React`**
Replace the `foreach other in _cells ... other.RotateClockwise()` with a coroutine `RippleRotate(Pos origin, bool cw)` that orders `IsRotatable` cells by Manhattan distance and `yield return new WaitForSeconds(0.03f)` between groups; emits a ring `Flash` at origin; plays `SoundPlayer.PlayRotator()` (ratchet) and a per-cell tick. Important: keep the *logical* result unchanged - only the visual timing is staggered; make sure the next hop doesn't depend on an unrotated sprite (visual only).

**S6. Predict agency (G6/A2 light) - `BoardView` + `PanelScreen`**
Pencil-marks: right-click or long-press on any interior cell cycles a small mark (none -> dot -> arrow glyph in 4 directions). Marks are cosmetic, cleared on solve. Costs nothing in puzzle logic, offers "externalise my reasoning" and a reason to engage with the board before answering. Add subtle sounds. (Tunic/Baba/Obra Dinn: let the player take notes.)

## Count: A24 + B30 + C14 + D20 + E14 + F20 + G18 = 140 ideas.

Clock check after Round 6: ~20:25:35 (5m elapsed). Reference research added: Monument Valley (notes harmonised to ambient music; player as co-composer), Lazors (place pieces from a sparse inventory; elegance from constraint), Opus Magnum (post-solve histograms + GIF export: optimisation across several axes), Lightmatter (light = safety/mobility, geometry as threat).

## ROUND 7 - MORE DEPTH IDEAS (A, continued): what Lazors / Opus Magnum / Obra Dinn suggest

A25. **"Place it" verb (Lazors)** - New panel kind: the board has fixed pieces + an *inventory tray* of 1-3 placeable mirrors/pads shown as icons at the bottom (wordless); drag/tap to place on empty interior cells, fire, hit X. Par = pieces used. / The one verb LaserTrace lacks is *building*: rotate-only Route is constrained; placing creates real authorship (multiple solutions, creative ones) and Opus-Magnum-style "my solution". Content is cheap because RouteSolver-like brute force can verify solvability / M-L / new `PlacePuzzle` in Core/Route + `BoardView.ClickFilter` for empty cells + `StoryPanelKind.Place`.
A26. **Multiple-solution panels + solution counter** - Some Route/Place panels have 2-3 valid solutions at different par; after solving show dots = solutions found (hollow = undiscovered), like Witness's "found all" or Obra Dinn's completion. / "There is another way!" drives replays and the mastery crowd; RouteSolver can already enumerate (RouteSolver.cs 115 lines) / S-M / PanelScreen.RefreshStatus, StoryPanel stored "found" bitmask in GameProgress.
A27. **Solution fingerprint comparison** - Post-solve, show a small diagram of *your* taps vs par solution and a hollow 'optimal' ghost. / Opus-style insight on optimisation without leaderboards / S / RouteSolver.
A28. **Optimise-by-different-axis stars** - Two stars per Route panel: taps (exists) and *beam length* (shortest path) or *bounces* (fewest object hits). / Multi-axis mastery with zero new content (Opus Magnum's cost/cycles/area) / S / SimulationResult has Steps; Beam.ObjectHits exists.
A29. **Scarce rotations ("charges")** - Route panels where each piece can be tapped at most once or the rotator cog has limited charges. / Hard constraints => sharper puzzles / S-M.
A30. **Fragile mirrors** - Mirror that cracks after being hit once and becomes a wall (or vanishes) on second hit. / Adds irreversibility to the beam's own timeline; similar to Sleepers but destructive: the first lap changes the board forever; the aha is *causal ordering* / M / new CellType + LaserEngine state (like `_splitterUsed`).
A31. **Gate beams (colour/phase keys)** - Beam passes through a "gate" only if it has bounced an even/odd number of times. / Parity as a visible rule shown by the gate glyph / M / Beam.ObjectHits exists already.
A32. **Mirror pairs ("linked mirrors")** - Tapping one mirror turns its twin elsewhere (paired by colour dot). / Action-at-a-distance in Route; mirrors the Clockwork's lesson but in the player's hands / S-M / RoutePuzzle.Rotate; cell colour tint.
A33. **Weighted time (beam speed zones)** - Cells with a 'slow' tint make the beam wait one extra tick (changes interleaving of split beams; matters for rotators). / Deep; subtle; only for expert wing / M / LaserEngine ordering - risk of unreadability; keep to splitter/rotator wing.
A34. **Beam mixing at crossings** - Two beams meeting on one cell merge into one stronger beam (needed to power a thick door). / Emergent concept with splitters: split beams then recombine - lovely "circuit" feeling / L.
A35. **Probe mode in Predict ("dim test pulse")** - Allowed once per panel: fire a faint beam from any *other* edge to learn how a piece behaves, then answer. / Mini Deduce-it inside the story; richer than the hint button / M / BoardView.AnimateLaser from another start; LaserEngine needs `Entry` choice (HiddenPuzzle has start cells).
A36. **Deduce panels in Story** - Add a Hidden wing (cover the pieces, give test shots, guess) as the Story's late-game; reuses `HiddenPuzzle`, `SetCovered`, `PlayHiddenShot`. / The best decision-rich verb already exists - integrate it / M (StoryPanelKind.Hidden + PanelScreen flow) / PanelScreen, StoryPanelSpec.
A37. **Reverse-time panels** - Beam plays *backwards* from a known exit; choose the entry. (see A15) / Same engine, new thought.
A38. **Two-step panels** - A panel with two phases: first Predict, which reveals piece positions that Route then must change. / Chained reasoning, "same room, new question" at micro scale / M.
A39. **Teleporter you carry** - Placeable pad pair where you choose one pad's position. / 'Place it' extension / see A25.
A40. **Spoilers that teach (ghost beam in early panels)** - In the first 3 wings, a faint *demonstration* beam runs once on panel open to show 'physics' (from a pre-solved route) before the player acts. / Wordless teaching - show don't tell / S / PanelScreen.Open + BoardView.AnimateLaser on a *demo* simulation.

## ROUND 7 - CRITIQUE: what could hurt / what NOT to do (pre-final)
- **Do not add real-time pressure or reflex elements to the story** (the genre promise is calm thinking; Witness/Baba have none). Timers belong to Challenge only.
- **Do not add text tutorials/popups**; the wordless UI is a strength and a differentiator. All new feedback must be audio/visual.
- **Do not juice neutral cell selection with explosions**: puzzle-juice research says spend feedback on milestones; selection gets a crisp pop + tick only.
- **Do not add more piece types before the existing ones have audio/visual identity** (7 piece types are already past the point where players can't distinguish them *by ear*).
- **Do not make hints reveal answers**; keep them as pulses/rings.
- **Do not build a level editor before the beam renderer and audio exist**: UGC multiplies whatever the core feel is (including flat).
- **Do not build full adaptive music with licensed stems yet**; procedural/looped pad + per-wing scale is 10x cheaper and 80% as effective.
- **Beware long-run animations**: the beam can run 90 ticks (MaxAnimatedTicks) - slow-mo and sparks must scale down on long runs; keep `MaxLaserSeconds` (5s) budget; offer skip-on-tap to speed to the end (also a QoL win).
- **Watch uGUI Overdraw / GC**: spawning 50+ Image beam pieces and sparks per shot - pool them; it's fine at this scale.
- **Accessibility**: screen-shake & flash need a toggle (add to pause menu with sound/haptics); colour-only feedback (red/green) must keep shapes (tick/cross exists - good).

## Count: A40 + B30 + C14 + D20 + E14 + F20 + G18 = 156 ideas.

Clock check after Round 7: 20:26:00 (5m36s elapsed).

## ROUND 8 - BRAINSTORM H: visual identity & presentation (audit: flat navy palette `Theme`, red `Theme.Laser` pellet, procedural flat sprites, Light2D in the world but no bloom/vignette volume found in code, flat `FlickerLight`)

H1. **HDR beam + bloom** - Make the beam a bright HDR colour and put the PanelScreen canvas in Screen Space - Camera so the URP Bloom volume applies; else fake with a wide additive soft-glow strip under the core (works today in overlay canvas). / Light *looks* like light - the single most important thing in a laser game (Lightmatter/Lazors read as luminous) / M (camera canvas) or S (fake glow).
H2. **Colour = wing identity on the beam** - Beam colour follows the wing tint (`StoryRooms.At(...).Tint`, `PanelScreen._wingTint` already exists): cyan Mirror Hall, violet Relay, amber Clockwork, white-gold Prism. / Identity + consistency with the dots header and outline; free / S / BoardView.CreatePellet colour param.
H3. **Entry emitter as a device** - Replace the entry-cell arrow with a little laser housing that visibly *fires* (recoil, glow ramps, light cone on the nearest cells). / Gives the beam a *source* (anticipation anchor) / S-M / ObjectVisuals.EntrySprite, CellView.
H4. **Floor lighting by the beam** - While the beam passes, adjacent cells' backgrounds brighten and fade (Light bleed, 0.5s). / The board becomes a lit space; path readable as light / S / CellView._background tint pulse, called from BoardView.React.
H5. **Board background parallax/grid shimmer** - Subtle moving starfield/diagram lines behind the board (very low contrast). / Kills the "flat UI" look cheaply / S.
H6. **Screen edge vignette + slight CRT/scan on panel screen** - Panels are *terminals*; vignette and 2% scanlines reinforce the diegetic feel. / Style / S.
H7. **Panel screen outline in wing colour + animated 'power' travelling around the frame** - Already outline tinted; animate a light chasing around the border while idle. / Alive board / S / PanelScreen outline.
H8. **World: floor cable glow along the lit path leaks light to nearby floor** - cables have Light2D at the end only; add per-segment small lights (or sprite glow) when lit. / Environmental feedback / S-M / StoryCable segments.
H9. **Door design language** - Doors show the *wing glyph* and the required set as tiny pip lights matching the `StorySet` pips; when requirements partially met, pips fill (the door itself shows progress). / "What does this door want?" answered visually (wordless) / S-M / StoryDoor + StorySet pips (the set pips are on the wall; give doors a mirror).
H10. **Dust motes and light shafts in rooms** - A few slow drifting particles in Light2D cones. / Atmosphere (abandoned facility) / S (ParticleSystem is allowed in the world, none exist today).
H11. **Player visual** - Player is a rotating sprite 'visual' only; add a breathing idle, light cone, tiny shadow, walk bob (squash/stretch by speed). / Character presence; low cost / S / StoryPlayer.visual.
H12. **Animated main menu** - A beam bounces around the menu mirrors in time to a soft pad as the logo; hovering a button redirects the beam into it. / Establishes the game's central image (light + reflection) at second 0; menu currently is utilitarian text buttons / M / MenuController, UiFactory.
H13. **Typography/UI icon polish** - Replace 'SOUND: ON' text, 'UNLOCK ALL LEVELS' dev toggle with icons/hide behind dev key. / Looks shipped / S.
H14. **Satisfying tile art** - Mirrors with a faint specular sweep every few seconds; teleporters with swirling inner ring; rotators with slow idle spin. / Idle liveliness; the board stops looking like a static grid / S-M / CellView.Update sprite rotation + shine overlay.
H15. **Consistent motion language** - One easing curve and a 3-timing system (0.08/0.16/0.32s) across all UI so everything 'snaps' similarly. / Polish feels consistent / S / small `Tween` helper (replace ad hoc loops in CellView/PanelScreen/BoardView).

## Count: 171 ideas total.

---

## PHASE 4 - SCORING (Impact I, Feasibility F; 1-5 each; deps noted where needed)
Score = I (fun/satisfaction impact) / F (solo-dev feasibility, 5 = easiest). Priority = I*F rough; I give more weight to I.

**A (depth)**: A1 4/3 | A2 4/4 (cheap version) | A3 3/4 | A4 4/2 | A5 4/1 | A6 2/4 | A7 3/2 | A8 3/3 | A9 2/4 | A10 3/3 | A11 5/3 (dep: preview + world progress) | A12 4/2 | A13 3/5 | A14 2/2 | A15 3/4 | A16 3/4 | A17 4/2 | A18 3/4 | A19 3/2 | A20 4/3 | A21 3/4 | A22 2/5 | A23 2/3 | A24 4/1 | A25 5/2 (best new verb) | A26 3/4 | A27 3/4 | A28 3/5 | A29 2/4 | A30 3/3 | A31 2/3 | A32 3/4 | A33 2/2 | A34 4/1 | A35 3/3 | A36 4/3 (reuses HiddenPuzzle) | A37 2/4 | A38 3/3 | A39 3/2 | A40 3/4.
**B (feel)**: B1 5/4 | B2 4/5 | B3 3/5 | B4 5/4 | B5 3/5 | B6 4/4 | B7 3/5 | B8 4/5 | B9 3/5 | B10 4/4 | B11 3/4 | B12 4/3 | B13 3/5 | B14 4/5 | B15 4/4 | B16 4/5 | B17 3/4 | B18 5/5 | B19 4/4 | B20 3/4 | B21 2/5 | B22 3/4 | B23 3/4 | B24 3/4 | B25 4/3 | B26 3/4 | B27 4/4 | B28 2/4 | B29 3/4 | B30 4/3.
**C (audio)**: C1 5/2 | C2 4/4 | C3 3/5 | C4 5/4 | C5 4/5 | C6 3/3 | C7 3/5 | C8 4/4 | C9 4/4 | C10 3/5 | C11 3/3 | C12 4/3 | C13 3/4 | C14 2/3.
**D (world/meta)**: D1 5/3 | D2 4/2 | D3 3/5 | D4 4/2 | D5 3/3 | D6 5/2 | D7 5/3 | D8 3/4 | D9 2/3 | D10 4/3 | D11 3/4 | D12 4/1 | D13 3/2 | D14 3/4 | D15 4/3 | D16 4/2 | D17 4/3 | D18 3/3 | D19 2/2 | D20 4/4.
**E (pacing)**: E1 5/4 (design framework) | E2 3/4 | E3 5/3 (toy room) | E4 3/4 | E5 4/5 | E6 4/4 | E7 3/4 | E8 4/4 | E9 4/4 | E10 3/5 | E11 2/4 | E12 3/5 | E13 3/3 | E14 2/3.
**F (cheap)**: F1 4/5 | F2 4/5 | F3 5/4 | F4 4/5 | F5 5/4 | F6 5/3 | F7 4/4 | F8 3/5 | F9 4/4 | F10 3/5 | F11 3/5 | F12 3/5 | F13 4/4 | F14 4/4 | F15 3/4 | F16-F20 2-3/4-5.
**G (bold)**: G1 5/2 | G2 4/2 | G3 5/2 | G4 3/1 | G5 3/4 | G6 4/4 | G7 3/4 | G8 2/3 | G9 2/3 | G10 3/3 | G11 2/3 | G12 4/3 | G13 5/3 | G14 3/4 | G15 2/4 | G16 3/3 | G17 3/2 | G18 2/4.
**H (visual)**: H1 5/3 | H2 4/5 | H3 3/4 | H4 4/4 | H5 2/5 | H6 2/4 | H7 3/5 | H8 3/4 | H9 4/4 | H10 3/4 | H11 3/5 | H12 4/3 | H13 2/5 | H14 3/4 | H15 3/4.

Clock check after Round 8: 20:26:35 (6m11s). Extra reading: LevelIdeas/ideas.md (very strong wordless Witness-style set design: each panel has a "Teaches" and a "Why it is interesting"; this is the game's real asset), PuzzleRound (Predict = pick N exit cells then submit).

## ROUND 9 - CHOREOGRAPHY: a 3-act beat sheet for one Story panel (turns the idea pile into one coherent experience)

**Today (measured from code):** open (0.16s fade) -> [player picks a cell: yellow frame, silent] -> tap tick -> pellet hops at 0.14s/hop with ladder notes -> exits flagged -> big tick/cross pop (0.22s) + fanfare/low note -> wait 0.9s -> board fades 0.12s -> player is back in the corridor, nothing visibly changed nearby. Total *emotional* peak duration: ~1 second.

**Target (all items cheap; reference IDs):**
| t | Beat | Visual | Audio | Code |
|---|---|---|---|---|
| -0.3s (open) | Boot-up | cells ripple in from the entry; emitter glows | ascending ticks (F15) | PanelScreen.Open/CellView.Create |
| player picks | Lock-on | cell pops 1.12x; a thin faint line draws from the entry toward it (optional) | soft tick whose pitch = the cell's edge position (B28/B8) | CellView.SetSelected |
| press tick | Charge | board dims 15%, emitter swells, tiny recoil | rising whine 0.25s (B10) | PanelScreen.Confirm |
| 0 -> T | Run | beam strips grow behind the pellet; sparks at each mirror in the reflected direction; per-piece timbres; rotator ripple | melody from geometry (S3); tempo-locked hops | BoardView.AnimateLaser (S1,B4,B6,B12) |
| T-2 hops | Slow-down | last two hops at 0.5x, pitch glides up | held tension | B15 |
| T | Arrival | exit tile flashes white->colour, ring, the whole beam brightens to HDR, the other beam parts dim | resolving chord = the run's notes together (C9) | B14 |
| T+0.2 | Verdict | green: big tick bloom; wrong: dull thunk + gentle shake + true path stays lit to compare | fanfare (distinct timbre) / soft detuned minor (C10) | PanelScreen.PredictAnswer/Solved |
| T+0.6 | Stat | header dot flies in and lights (+"plink"); star pops if flawless | note up the scale (B19) | PanelScreen.BuildHeader |
| T+1.6 | Release | panel shrinks back toward its world position (B30/G12) | music stem fades in (C1) | PanelScreen.Fade |
| T+2.2 | Consequence | camera glides to the cable/door/panel that changed; cable sweep with rising notes; door thunk+whoosh; lights stabilise | C4/C5 | StoryWorld.OnPanelSolved + CameraFollow.Glance (S4) |
| T+4.5 | Return | camera returns, player control back; faint afterglow echo in corridor | ambience fills | G16 |

Total peak ≈ 4-5 seconds instead of 1; none of it requires new puzzle content.

### First-10-minutes walkthrough (what a new player experiences, and where they likely bounce)
1. Menu: text buttons, silence. -> H12/F12/F13 (animated beam menu, click sounds, hum).
2. Start Facility: dark room, a single panel breathing cyan. *Good* instinct (StoryPanel pulse). But no sound, no light-cone, no reason to walk (add proximity hum C6, floor light strip pointing to the panel).
3. E1 panel: the trivial board; beam crosses straight. The hint pulse appears automatically (DelayedHint) - nice. Solve = tiny tick + 0.9s, panel closes. **This is the moment the player decides if the game is "alive": make it the hero solve (E9/F14/E10).**
4. Door opens somewhere, silently. Player doesn't notice. Wanders. -> F5/F6.
5. M1-M6: each is one idea; the Route panels (M3) introduce the second verb with the tap sound - this is the first moment of *fun* ("I flipped it and it worked!"). Keep that and amplify with live feedback (B24).
6. Branch panel in the hub: the first meaningful *choice* arrives only mid-session, and the consequences are silent doors. -> D17, F5, F6.

## ROUND 9 - RISK REGISTER FOR THE TOP CANDIDATES
- Beam strips (S1): z-order vs `laserRoot` is above cells; with Deduce covers sitting above laser (`_coverRoot` as last sibling) nothing changes. Rotated cells under the beam: beam is drawn above the object sprites - add 70% alpha for the core so mirrors remain visible where the beam passes.
- Note mapping (S3): synthNotes length is 13 (see PlayFanfare check `< 13`); keep modulo-safe. Splitter children simultaneously hitting objects can create dissonant clusters - quantize to a pentatonic scale to make any combination consonant.
- Camera glance (S4): must be cancelable (any key) and must not strand the player behind a closing door; compute which reactive actually changed state before panning to avoid panning to unrelated things on loads (`animate=false` path must skip it).
- Procedural audio: `AudioClip.Create` works in WebGL/Android; clips must be cached.
- Settings: add `Effects: reduced` toggle (shake/flash) next to sound in pause (StoryWorld.pauseMenu) and menu.
