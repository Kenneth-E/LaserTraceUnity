# Presentation (MVP)

Landscape desktop UI built on uGUI, with mouse and touch through the Input System package. All game rules live in
`LaserTrace.Core`; these scripts only draw state and forward input.

## Getting the scenes

Scenes are generated, not hand-made: **LaserTrace > Build MVP Scenes** (`Assets/Editor/LaserTraceSceneBuilder.cs`)
creates `Assets/Scenes/Boot`, `Menu` and `Game` and puts them in the Build Settings. It also imports the ported PNGs as sprites
and builds `Assets/Resources/GameAssets` (sprites + sounds). **Re-run it after pulling changes that add UI**, because the scenes are generated output.
**LaserTrace > Rebuild Game Assets** redoes just the art/sound wiring. Open `Boot` and press Play
(pressing Play from `Menu` or `Game` also works; they bounce through `Boot` first).

Re-running the builder rebuilds the scenes from scratch. Change the layout in the builder, or edit the scenes by hand and stop
re-running it. Headless: `Unity -batchmode -projectPath <project> -executeMethod LaserTrace.EditorTools.LaserTraceSceneBuilder.BuildAllBatch -quit`.

## Flow

```
Boot  -- loads grids.json + saved progress (GameContext) -->  Menu
Menu  -- Campaign -> level select (sets of 5, stars, locks) -->  Game (campaign level N)
      -- Route it -> route select (same screen, 30 levels) ---->  Game (route level N)
      -- Challenge -------------------------------------------->  Game (challenge)
Game  -- result panel: next level / replay / level select, or play again / main menu
```

Layout is 1920x1080 reference, scaled with the window (match width/height 0.5). The board is on the left, HUD and buttons on the right.

## Controls

| Input | Action |
|---|---|
| Click / tap an edge cell | select or deselect it (single exit: a new pick replaces the old one) |
| Route it: click / tap a piece with the small rotate badge | turn it a quarter clockwise; FIRE (Enter) shoots, RESET (Backspace) puts every piece back |
| Confirm button, Enter or Space | submit once you have picked as many cells as there are exits |
| Clear button, Backspace | clear the selection |
| Sound button, M | switch sound on or off (remembered between sessions) |
| Quit button, Esc | leave the level (campaign) or end the run (challenge) |

## Scripts

| File | Role |
|---|---|
| `GameContext` | catalog, progress and "what to play next" across scene loads |
| `BootController` / `MenuController` / `GameController` | one per scene; own the screen logic |
| `BoardView` + `CellView` | draw the board, report taps, animate the laser from `Puzzle.Solution` |
| `GameAssets` | ScriptableObject in `Resources` holding the ported tile sprites and synth notes |
| `SoundPlayer` | ascending synth notes as the laser touches objects, answer tones, on/off setting (PlayerPrefs) |
| `ObjectVisuals` + `ProceduralSprites` | which sprite/tint/rotation each object gets; uses the ported art, falling back to code-drawn glyphs if `GameAssets` is missing |
| `UiFactory`, `Theme` | UI construction helpers and colours (shared by runtime code and the scene builder) |
| `UiInputGuard` | repairs the Input System UI actions at runtime if the reference is ever lost |

The laser is a small glowing pellet that hops cell to cell (nothing is left behind, so revisited cells stay clean). It walks the beams in the
engine's own turn order, so splitter branches advance together; rotator buttons turn every rotatable object (clockwise or counter-clockwise),
activated bumpers switch on when first touched, and teleporters flash at both ends. Every object the pellet touches plays the next synth note
of an ascending run, like the original. The font is the original VCR OSD Mono.

### Ported from the original app
Cell tiles (floor, start, bumpers, tunnel, teleporters 1-5, rotator, splitter, wall) are the original 104px PNGs in `Assets/Art/Sprites`; the 13
synth notes are in `Assets/Audio/SynthNotes`. The counter-clockwise rotator tile is the original rotator mirrored (`Rotator_Counter.png`).
Not ported: the MP4 idle/laser animations and background videos (they need a video pipeline), the 13 MB background image, and the old
"Grid Lock" logo (the game is now called Laser Trace).

## Tests

`Assets/Scripts/Tests/PlayMode/GameFlowTests.cs` loads the real scenes and plays them (menu, level select locks, a full level,
a wrong answer, challenge, quit, splitter exits). It needs the scenes to exist, so build them first.
Run via **Window > General > Test Runner > PlayMode**.
