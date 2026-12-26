# Wordless Tutorialization Blueprint (100% Zero-Text Design)

> **Core Principle (*The Witness* / *Taiji* / *Order of the Sinking Star*)**: Never explain a rule with text or icons that act as disguised words. Instead, introduce every rule on a tiny **falsifiable board (`4x4` or `5x5`)** where the player's naive guess *visibly fails in an informative way*, followed immediately by a contrast board that isolates the exact boundary of the rule.

---

## 1. Zero-Text Onboarding Audit: What Works vs. Top 10 Confusion Risks

### What Already Teaches Cleanly
- **Mirror & Route Basics (`StoryStarter.cs`: `T1..T9`, `M1..M6`)**: `T1..T3` (chaining bounces), `T4..T6` (decoys & self-crossing paths), and `T7..T9` (first `Route` tap + par) form a strong micro-progression.
- **Teleporters (`R1..R4`) & Clockwork Cogs (`C1..C4`)**: `R1` falsifies straight-line motion; `C1` turns a mirror *before* the beam reaches it; `C2` demonstrates board-wide rotation at a distance with `RotateRipple`; `C3` ("Looks Solved") and `C4` (double-hit cancellation) are textbook wordless puzzles.
- **Zero-Penalty Failure Simulation (`PanelScreen.cs`)**: Wrong `Predict` guesses and missed `Route` shots animate the *actual* beam trajectory before resetting, turning every mistake into a free physics demonstration.

### Top 10 Confusion Risks (Ranked by Severity for a First-Time Player)

| # | Severity | Friction Point | Root Cause in Current Facility & UI |
| :-: | :---: | :--- | :--- |
| **1** | **CRITICAL** | **Minute-1 Hub Ambush (`E1` -> `B2` / `H1`)** | Solving empty `E1` opens `Door_Entrance` straight north into the Hub, while `Tutorial Annex` (`Door_Annex`) is off to the left. Inside the Hub, **`B2` (`(3.3, 5)`, closest kiosk!) and `H1` (`(0, 9)`) are both powered directly by `E1`** — confronting a player who has never seen a mirror or `Route` tap with `6x6` `Branch` boards AND an untaught `RotatorButton` (`R` on `B2`, before `Clockwork` `C1`!). Also on `H1`, the 1-tap exits open East or offscreen Vault while beginner `Mirror Hall` (`Door_West`) takes 2 taps. |
| **2** | **CRITICAL** | **Cold `9x9` Debut of `Splitter` (`S`) & `Void` (`_`) (`XP1`)** | Neither `Splitter` nor non-convex `Void` (`_`) appears in `StoryStarter.cs`. Completing `Relay` (`R1..R4`) unlocks `XP1` (`1W_Prism_A65_Predict_Notch_148`): a **`9x9` `Notch` board with 29 steps and an untaught `Splitter` requiring 2 selected exits**. |
| **3** | **HIGH** | **2-Exit `Predict` ("Why won't Check wake up?")** | On `Splitter` `Predict` boards (`ExitCount == 2`), `PanelScreen.RefreshStatus()` draws **0 status dots**. Selecting 1 exit leaves `ConfirmButton` greyed out with no visual cue that **1 of 2** exit slots is filled. |
| **4** | **HIGH** | **`Route` (`AND`) vs. `Branch` (`OR`) Look Identical** | A 2-target `Splitter` `Route` board (must hit **both** `X`s) and a 2-target `Branch` board (hit **either** `X` to pick a world door) use identical synchronized pulsing orange `X` frames, and `Branch` `X` cells aren't color-keyed to their physical room cables/doors. |
| **5** | **HIGH** | **Singularity Core Can Bypass South Gallery Pieces** | `Door_Star_Singularity` requires `{ Set_Star_CP, Set_Star_RP, Set_Star_RC }` (upper/east spokes), without requiring South Gallery sets — yet `XC1..XC4` test `ActivatedBumper` (`a/`), `DirectionalBumper` (`D`), `TriangleBumper` (`T`), and `CounterRotator` (`r`). |
| **6** | **HIGH** | **One-Way Glass (`D`) vs. Solid Wedge (`T`) Clash** | `TriangleBumper` (`T`) never gets a solo intro: it debuts in `Q1` already spun by `R`, and `Q2` simultaneously debuts `r`. Worse, procedural glyphs (`ProceduralSprites.cs`) fill the corner triangle on *both* `D` and `T` (`0.28` vs `0.95` alpha), disguising that `D`'s flat sides transmit while `T`'s flat sides bounce `180°`. |
| **7** | **MED-HIGH** | **Par Star Invisible on First Solve + Par Prism Link** | In `PanelScreen.Solved()`, `_readOnly = true` causes `RefreshControls()` to return before `RefreshStatus()`, and `RecordStoryBest` runs on `Close()` — so **the Grey/Gold Star never appears when solving a panel**, only when reopening it later! Also, overworld `StoryShard` outlines look identical for "solve X" vs "par X". |
| **8** | **MEDIUM** | **`Wall` (`#`) Never Struck; `Tunnel` (`-` `|`) Backwards** | `#` appears once in `StoryStarter` (`R2`), where the laser teleports *over* it without touching it — players never learn `#` reflects `180°` (instead of absorbing) or that returning to `E` fails. Meanwhile `K1`/`K2` teach perpendicular `180°` tunnel bounces *before* ever showing axial pass-through! |
| **9** | **MEDIUM** | **`Splitter` 3-Way T-Sprite Lies Under Rotation** | `Splitter.png` draws a 3-nozzle T-pipe and rotates `90°` when `R`/`r` fire, yet `DirectionMaps.SplitDirections` ignores `Orientation` completely (splitting out of the "closed" flat back of the T-pipe!). |
| **10** | **LOW-MED** | **`E1` Hint Pulses Unclickable `E` + Color-Only Teleporters** | `E1`'s auto-hint swells `Entry` (unclickable), `CellView._selectable` highlights dark corners on hover even though clicks are ignored, and `Teleporter_One..Four.png` differ only by hue. |

---

## 2. "Rule of 3" Micro-Lesson Boards (`Isolate -> Contrast -> Twist`)

Every board below uses valid `GridText` tokens and is verified against `LaserEngine` + `StoryPanelSpec.Validate()`.

### A. Hub `Branch` Intro (`B0` — Pure Mirrors, Both Doors in Camera View)
```text
. . E .
. \ / X
X / . .
. . . .
```
- **0 taps**: Exits `(0,1)` (harmless miss). **1 tap `(1,2)`**: opens **East Door**. **1 tap `(1,1)`**: opens **West Door** (and visibly closes East Door in the same camera frame!).

### B. `Wall` (`#`) `180°` Bounce + `Sleeper` (`a/`) Wake-Up Falsifier
```text
# W0: 4x4 Route (Par 1) — 0 taps bounces 180° off # back into E (Red Cross!)
. E . X
. \ \ .
. . # .
. . . .

# S1.5: 5x5 Predict — passes through a/ (wakes it), bounces 180° off #, deflects Down to (4,2)
. . . . .
. . . . .
E . a/ # .
. . . . .
. . . . .
```

### C. Solid Wedge (`T`) vs. One-Way Glass (`D`) + Counter-Cog (`r`)
```text
# TW1: Isolate Wedge Diagonal (4x4 Predict -> (2,3))
. E . .
. . . .
. Tbl . .
. . . .

# TW2: Master Falsifier (5x5 Predict -> passes Dtl, bounces 180° off Ttl, deflects off Dtl to (1,4))
. . E . .
. . Dtl . .
. . . . .
. . Ttl . .
. . . . .

# TW3: Twist + Par Lesson (5x5 Route, Par 2 on Tbr -> Ttl vs over-par 3 taps on Dtl!)
. . E . .
. . Dtl . X
. . . . .
. . Tbr . .
. . . . .

# CR0: Isolate Counter-Cog r vs R (5x5 Predict -> r turns Dtl CCW to Dbl -> (2,4))
. . E . .
. . r . .
. . Dtl . .
. . . . .
. . . . .
```

### D. `Tunnel` (`-` `|`) Axial Pass-Through First (`K0` before `K1`)
```text
. . E . .
. . | . .
. . \ - .
. . . . .
. . . . .
```

### E. `Splitter` (`SP1..SP4`) & Non-Convex `Void` (`NC1..NC3`) Before `XP1`
```text
# SP1: Isolate Split & 2-Exit Selection (5x5 Predict -> (2,0) & (2,4))
. . E . .
. . . . .
. . S^ . .
. . . . .
. . . . .

# SP3: Dual-Target Route [AND] (5x5 Route, Par 1 -> must hit BOTH X's)
. . E X .
. . . . .
. / S^ \ .
. . . . .
. X . . .

# SP4: Single-Use SplitterReused Overload (5x5 Route, Par 1)
. . E . .
. . . . .
. / S^ | X
. . . . .
. X . . .

# NC1: Inner Cutout Edge Exit (5x5 Notch Predict -> (1,3))
. E . _ _
. \ . . _
. . . . .
. . . . .
. . . . .

# NC3: Ring Inner Courtyard Rim Target (7x7 Ring Route, Par 1 -> (3,2) X)
. . . E . . .
. / . / . . .
. . . . . . .
. / X _ . . .
. . . . . . .
. . . . . . .
. . . . . . .
```

---

## 3. Zero-Text Visual, Motion & Audio Signifiers

1. **`Predict` Exit-Slot Pips (`PanelScreen.RefreshStatus`)**: Show `ExitCount` hollow yellow rings (`2` on `Splitter` boards) that fill as exits are selected, pulsing the remaining empty slot when `1 of 2` is picked.
2. **`Route` (`AND`) vs. `Branch` (`OR`)**: Keep `Route` `X` frames unified orange pulsing in unison; color-key `Branch` `X` frames (`Cyan` / `Amber` / `Violet`) to match their physical floor `StoryCable`s and pulse them **alternately**.
3. **Live Par-Star Budget & First-Solve Star Pop**: Pop the Grey/Gold `Star` during `PanelScreen.Solved()`, show a live gold star outline beside `Route` par dots that dims to grey on tap `par + 1`, and add an orbiting gold star mote inside overworld Par Prism ghosts (`StoryShard.requiresFlawless`).
4. **Honest Piece Silhouettes & Failure Cues**: Render `Splitter` as a 4-way symmetric crystal cross (`+`); strip the filled wedge polygon from `DirectionalBumper` fallback so only `TriangleBumper` looks solid; add shape-ring markers (`1..5`) inside `t0..t4`; add `0.35s` failure micro-animations for `ReturnedToEntry`, `SplitterReused`, `StepLimit`, and `180°` bounces.

---

## 4. Overworld Gating Recommendations

1. **Protect Minute-1 Hub Entry**: Gate `B2` (which uses `R`) behind `Set_Mirror2` (or swap `B2`'s `R` for a mirror) and introduce `Branch` with `4x4` `B0`.
2. **Teach `Splitter` + `Void` Before `XP1`**: Place `SP1..SP4` and `NC1..NC3` before `9x9` `XP1`.
3. **Require South Confluence for `Singularity Core`**: Add `Set_Star_SouthTriad` to `Door_Star_Singularity.requiresSets` so South Gallery mechanics are mastered before `XC1..XC4`.
