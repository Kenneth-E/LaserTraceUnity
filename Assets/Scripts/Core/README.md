# LaserTrace.Core

Engine-free C# backend for the Unity port: grid model, laser physics, puzzle generation, levels,
scoring and progress. No `UnityEngine` references (enforced by `noEngineReferences` in the asmdef),
so everything is deterministic and unit-testable. The Presentation layer (see `../Presentation/README.md`) only has to *draw* what
Core already decided.

```
Grid/        Cell types, orientations, direction maps, PuzzleGrid (immutable board)
Simulation/  LaserEngine (the physics), LaserSimulator, Beam / BeamStep traces
Generation/  GridGenerator + GenerationAttempt, parameters, stats
Puzzle/      Puzzle = board + verified solution
Levels/      grids.json parser (MiniJson), LevelCatalog, PuzzleFactory
Game/        LevelSession, ChallengeSession, scoring, GameProgress, save stores
```

## How it fits together

```
grids.json --LevelCatalog.Parse--> LevelCatalog
                                      |
   manual sub-level --PuzzleFactory--> Puzzle <--GridGenerator-- generated sub-level
                                      |
                       LevelSession / ChallengeSession   (selection, submit, clock, score)
                                      |
                                 GameProgress  --IProgressStore--> JSON file
```

* **One physics engine.** `LaserEngine` is used by the generator *while building* a board and again by
  `LaserSimulator` to *replay the finished board from scratch*. The generator rejects any board whose
  replay differs from what it built (`RejectReason.Inconsistent`, asserted to be 0 by the tests), so a
  returned `Puzzle` is guaranteed to behave the way its solution says. Manual levels are verified the same way.
* **`Puzzle.Solution`** holds the beam traces (`BeamStep`: position, heading in/out, cell type, orientation
  as the beam saw it, rotator count, events like teleport / split / activation). The UI can animate straight
  from it. Splitters create child beams; `GetFullPath(leaf)` stitches entry-to-exit.
* **Boards never change.** Rotators, activated bumpers etc. mutate simulator state only, never `PuzzleGrid`.
* **Everything is seedable**: `GridGenerator.Generate(parameters, seed)` is reproducible.

## Quick start

```csharp
var catalog  = LevelCatalog.Parse(gridsJsonTextAsset.text);
var progress = new GameProgress(catalog,
    new JsonFileProgressStore(Path.Combine(Application.persistentDataPath, "progress.json")));

var session = new LevelSession(catalog, levelIndex: 3, seed: Environment.TickCount, progress);
// each frame:       session.Tick(Time.deltaTime);
// on tap:           session.ToggleCell(new Pos(row, col));
// on confirm:       if (session.CanSubmit) { var answer = session.Submit(); /* animate session.Round.Puzzle.Solution */ }
// after feedback:   if (!session.Advance()) { /* level over: session.Result, session.Completion */ }
```

Challenge mode: `new ChallengeSession(catalog, seed, progress)`; same calls, plus `TimeRemaining` / `IsGameOver`.

## Rules carried over from the original

* Score = 100 per correct sub-level; finishing a level adds a time bonus `max(0, (250 - seconds) * 2)`.
* Unlocking: set 1 always open; later sets need 10 stars in the previous set; inside an open set the first
  level is open and each other level needs the previous one finished. Finishing a level unlocks the next
  whatever your score.
* Challenge: 100 s countdown, endless generated puzzles that get harder by tier; the next puzzle always follows
  whether or not you were right. **New:** a correct answer earns 100 x a streak multiplier (consecutive correct answers:
  1-2 x1, 3-5 x2, 6-8 x3, 9-11 x4, 12+ x5) and adds 5 s (clock capped at 150 s); a wrong answer resets the streak and costs
  5 s, which can end the run. Best streak is saved.
* **Route it** (`Route/RoutePuzzle.cs`): the player taps pieces (mirrors, tunnels, directional and triangle bumpers) to rotate
  them, then fires; solved when the laser leaves through exactly the target exit(s). Puzzles are a generated board with 1-4 pieces
  on the laser's path scrambled, so they are always solvable; *par* is the taps needed to undo the scramble. Stars: 3 = first shot
  within par, 2 = within 3 shots, 1 = solved. 30 numbered levels come from `routeMode` in grids.json; level *n* is always the same
  puzzle (seeded by *n*). Each level unlocks when the previous one is solved.
* A guess is correct when the selected cells are exactly the exit cells; you may submit when you have selected
  as many cells as there are exits. Only non-corner edge cells other than the entry can be selected (the original never drew corners).
* Rotator buttons turn every rotatable object a quarter turn each time the laser touches one: `RotatorButton` clockwise,
  `CounterRotatorButton` (new, code 13) counter-clockwise. `SimulationResult.Rotations` / `BeamStep.RotationsBefore` are the *net*
  clockwise quarter turns (negative after counter-clockwise ones).

## Deliberate differences from the original (all approved)

| Original | Here |
|---|---|
| Stars computed from score *including* time bonus (3/5 correct + fast = 3 stars) | Stars from correct sub-levels: all = 3, >=80% = 2, >=60% = 1 |
| Quitting mid-level reset that level's best score to 0 | Quitting records nothing |
| Challenge results written into campaign `levelScores` | Separate `ChallengeHighScore` / `ChallengeBestLevel` |
| Triangle bumpers generated with no orientation (never deflected) | Random corner orientation like directional bumpers |
| Unbounded recursive regeneration on failure | Bounded attempt loop (`GeneratorSettings.MaxAttempts`), clear exception with stats |
| Splitter phase could skip objects, double-list the splitter, emit paths that disagree with real physics | Beams are simulated by the same engine; branches take turns; every branch must hit >= 1 object; exactly two distinct exits |
| Challenge level 1 settings used twice (off by one); crashed past level 50 | Tier follows the challenge level; levels past 50 keep the hardest tier |
| Splitter orientation overwritten at hit time (visual mismatch with rotators) | Splitter always faces the beam it receives when hit |
| Challenge timer expiring during an answer animation silently dropped game over | `IsGameOver` is set the moment the clock hits zero |
| Teleporter pair index could loop forever past 4 pairs | Placement is skipped when no index is free |
| Level 9.1 had a stale `path` in grids.json | Corrected in `Assets/Levels/grids.json` (the simulator is the source of truth; a test compares every manual path) |

Added: `GeneratorSettings.MissingTypeBias` (default 0.5). Every requested object type must appear on the board,
so uniform picking wastes most attempts on hard levels; biasing picks toward missing types makes the hardest
level ~20x cheaper (about 400 attempts, ~5 ms). Set it to 0 for the original's pure uniform picking.

## Tests

`Assets/Scripts/Tests/EditMode` (NUnit). Run via **Window > General > Test Runner > EditMode**.

* Direction maps verified against independent mirror geometry, plus rotation-equivariance of every rotatable object.
* Simulator: hand-built boards for every object, rotator timing, activated bumper, splitter turn order, loops.
* Generator: invariants for every generated level and challenge tier across many seeds (types present, counts in
  range, teleporter pairs, orientations, exits, path markers, splitter facing, verifier agreement), determinism,
  failure handling, per-feature behaviour. `[Category("Slow")]` stress test runs 300 seeds per configuration.
* Levels: the real `grids.json` (all manual levels simulate to their declared exits *and* paths, all generated
  parameters are satisfiable, challenge tiers cover 1-50), parser errors with locations, MiniJson.
* Scoring, unlock rules, persistence (incl. corrupt save files), level and challenge sessions end to end.
