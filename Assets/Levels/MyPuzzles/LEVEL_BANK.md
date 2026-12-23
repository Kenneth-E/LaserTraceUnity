# Facility Mode Level Bank (`Assets/Levels/MyPuzzles`)

> **Validated & Rated Plug-and-Play Facility Puzzles** — Every puzzle in this bank has passed `StoryPanelSpec.Validate()` with **0 errors and 0 warnings** and is quantitatively rated (`0–100`, Tiers `S` / `A` / `B` / `C`) across Trace Complexity, Stateful Mechanic Load, and Solver Decision Load.

## How to Plug Any Puzzle Into the Facility

- **Option A — 1-Click Visual Placement in Unity (`Panel Studio`)**:
  1. In Unity, open **`LaserTrace > Panel Studio`**.
  2. Switch to the **`Mine`** tab (automatically discovers every `.asset` in `Assets/Levels/MyPuzzles/Bank/`).
  3. Click any puzzle below to preview & playtest it live, click a target panel node on the Facility mini-map, click **`Place / move this puzzle here`**, and click **`Rebuild facility scene now`**.
- **Option B — Direct C# `StoryStarterPanel` / `GridText` Copy-Paste**:
  - Every puzzle card below includes both the raw aligned `GridText` board and a ready-to-paste `new StoryStarterPanel(...)` C# snippet.

## Bank Summary Statistics

| Metric | Value |
| :--- | :--- |
| **Total Validated Puzzles** | **8** |
| **Latest Batch / Updated** | Batch #1 (`2026-12-23T08:39:33Z`) |
| **By Difficulty Tier** | **S** (`75–100`): `8` &nbsp;\|&nbsp; **A** (`55–74`): `0` &nbsp;\|&nbsp; **B** (`35–54`): `0` &nbsp;\|&nbsp; **C** (`<35`): `0` |
| **By Panel Kind** | **Branch**: `2` &nbsp;\|&nbsp; **Predict**: `3` &nbsp;\|&nbsp; **Route**: `3` |
| **By Board Silhouette** | **Cross**: `1` &nbsp;\|&nbsp; **HShape**: `1` &nbsp;\|&nbsp; **LShape**: `1` &nbsp;\|&nbsp; **Notch**: `1` &nbsp;\|&nbsp; **Ring**: `1` &nbsp;\|&nbsp; **Square**: `1` &nbsp;\|&nbsp; **TShape**: `1` &nbsp;\|&nbsp; **UShape**: `1` |

## Master Index (Sorted by Difficulty Score)

| ID | Asset Name | Tier | Score | Kind | Shape | Size | Par | Exits | Steps | Key Mechanics |
| :---: | :--- | :---: | :---: | :---: | :---: | :---: | :---: | :---: | :---: | :--- |
| `001` | `S92_Route_Square_001` | **S** | **92** | `Route` | `Square` | `8x8` | `5` | `1` | `26` | CW-Rotator, SleeperWakeup, Teleporter, Directional, Triangle, SelfCrossing, UniqueOptimal |
| `002` | `S91_Predict_HShape_002` | **S** | **91** | `Predict` | `HShape` | `9x9` | `—` | `2` | `23` | Splitter, CCW-Rotator, SleeperWakeup, Triangle, SelfCrossing, NonConvex-HShape, InnerCourtyardEdge |
| `003` | `S89_Route_TShape_003` | **S** | **89** | `Route` | `TShape` | `9x9` | `4` | `2` | `33` | DualTarget-Splitter, CCW-Rotator, SleeperWakeup, Triangle, SelfCrossing, NonConvex-TShape, InnerCourtyardEdge, UniqueOptimal |
| `004` | `S89_Route_UShape_004` | **S** | **89** | `Route` | `UShape` | `8x8` | `6` | `1` | `19` | CW-Rotator, SleeperWakeup, Directional, TunnelBounce, SelfCrossing, NonConvex-UShape, InnerCourtyardEdge, UniqueOptimal |
| `005` | `S86_Predict_Cross_005` | **S** | **86** | `Predict` | `Cross` | `8x8` | `—` | `2` | `17` | Splitter, CW-Rotator, SleeperWakeup, Teleporter, SelfCrossing, NonConvex-Cross |
| `006` | `S83_Predict_Ring_006` | **S** | **83** | `Predict` | `Ring` | `9x9` | `—` | `2` | `21` | Splitter, CW-Rotator, SleeperPass, Teleporter, Directional, SelfCrossing, NonConvex-Ring, InnerCourtyardEdge |
| `007` | `S82_Branch_Notch_007` | **S** | **82** | `Branch` | `Notch` | `7x7` | `3` | `4` | `16` | CW-Rotator, Teleporter, Directional, Triangle, SelfCrossing, NonConvex-Notch, InnerCourtyardEdge, 4-WayBranch |
| `008` | `S81_Branch_LShape_008` | **S** | **81** | `Branch` | `LShape` | `7x7` | `5` | `4` | `15` | CCW-Rotator, Directional, Triangle, SelfCrossing, NonConvex-LShape, InnerCourtyardEdge, 4-WayBranch |

## Tier S — Masterwork / Endgame Facility (`75–100`)

### `#001` — `S92_Route_Square_001`

- **Asset**: `Assets/Levels/MyPuzzles/Bank/S92_Route_Square_001.asset`
- **Difficulty**: **Tier S (92/100)** (Trace `28.9` + Mechanics `34.3` + Decision `28.7`)
- **Format**: `Route` &nbsp;|&nbsp; **Shape**: `Square` (`8x8`)
- **Par**: **`5` taps** (turn `(5,4), (5,5), (5,6)`) &nbsp;|&nbsp; **Target Exit(s)**: `(0,5)` &nbsp;|&nbsp; **Search Space**: `256` arrangements &nbsp;|&nbsp; **Solved Steps**: `26` (`10` revisited)
- **Mechanic Tags**: `CW-Rotator`, `SleeperWakeup`, `Teleporter`, `Directional`, `Triangle`, `SelfCrossing`, `UniqueOptimal`

#### Aligned `GridText` Board
```text
. . .   . .   X  .  .
. . .   . \   .  .  .
. / .   . .   R  .  .
. . .   . .   .  .  .
. . Ttl . .   .  t0 .
. . t0  R Dbr a/ \  .
. . .   . .   .  .  .
. . .   . E   .  .  .
```

#### Ready-to-Paste `StoryStarterPanel` C# Snippet
```csharp
new StoryStarterPanel("B001", "Facility Bank", StoryPanelKind.Route,
    "[Tier S | 92/100] Shape: Square 8x8 | Par: 5 (turn (5,4),(5,5),(5,6)) -> Target: (0,5) | Steps: 26 | Tags: CW-Rotator, SleeperWakeup, Teleporter, Directional, Triangle, SelfCrossing, UniqueOptimal", false,
    ". . . . . X . .",
    ". . . . \\ . . .",
    ". / . . . R . .",
    ". . . . . . . .",
    ". . Ttl . . . t0 .",
    ". . t0 R Dbr a/ \\ .",
    ". . . . . . . .",
    ". . . . E . . ."),
```

### `#002` — `S91_Predict_HShape_002`

- **Asset**: `Assets/Levels/MyPuzzles/Bank/S91_Predict_HShape_002.asset`
- **Difficulty**: **Tier S (91/100)** (Trace `24` + Mechanics `35` + Decision `32`)
- **Format**: `Predict` &nbsp;|&nbsp; **Shape**: `HShape` (`9x9`)
- **Answer Exit(s)**: `(0,7), (5,5)` &nbsp;|&nbsp; **Beam Steps**: `23` &nbsp;|&nbsp; **Revisited Cells**: `3`
- **Mechanic Tags**: `Splitter`, `CCW-Rotator`, `SleeperWakeup`, `Triangle`, `SelfCrossing`, `NonConvex-HShape`, `InnerCourtyardEdge`

#### Aligned `GridText` Board
```text
. .   . _  _ _ .  .   .
. Tbr . _  _ _ .  .   .
. .   . _  _ _ .  .   .
. .   # .  . . a/ r   .
. a\  . a\ . r r  S>  .
. .   . .  . . .  \   .
. .   . _  _ _ .  a/  .
. .   . _  _ _ .  Ttr .
. E   . _  _ _ .  .   .
```

#### Ready-to-Paste `StoryStarterPanel` C# Snippet
```csharp
new StoryStarterPanel("B002", "Facility Bank", StoryPanelKind.Predict,
    "[Tier S | 91/100] Shape: HShape 9x9 | Predict Exits: (0,7), (5,5) | Steps: 23 (Revisited: 3) | Tags: Splitter, CCW-Rotator, SleeperWakeup, Triangle, SelfCrossing, NonConvex-HShape, InnerCourtyardEdge", false,
    ". . . _ _ _ . . .",
    ". Tbr . _ _ _ . . .",
    ". . . _ _ _ . . .",
    ". . # . . . a/ r .",
    ". a\\ . a\\ . r r S> .",
    ". . . . . . . \\ .",
    ". . . _ _ _ . a/ .",
    ". . . _ _ _ . Ttr .",
    ". E . _ _ _ . . ."),
```

### `#003` — `S89_Route_TShape_003`

- **Asset**: `Assets/Levels/MyPuzzles/Bank/S89_Route_TShape_003.asset`
- **Difficulty**: **Tier S (89/100)** (Trace `30` + Mechanics `35` + Decision `23.9`)
- **Format**: `Route` &nbsp;|&nbsp; **Shape**: `TShape` (`9x9`)
- **Par**: **`4` taps** (turn `(1,4), (1,5), (6,3), (7,4)`) &nbsp;|&nbsp; **Target Exit(s)**: `(0,3), (6,8)` &nbsp;|&nbsp; **Search Space**: `64` arrangements &nbsp;|&nbsp; **Solved Steps**: `33` (`8` revisited)
- **Mechanic Tags**: `DualTarget-Splitter`, `CCW-Rotator`, `SleeperWakeup`, `Triangle`, `SelfCrossing`, `NonConvex-TShape`, `InnerCourtyardEdge`, `UniqueOptimal`

#### Aligned `GridText` Board
```text
_ _ . X . .   . _ _
_ _ . . \ a/  E _ _
_ _ . . . .   . _ _
_ _ . . . .   . _ _
_ _ . . . .   . _ _
. . . . . .   . . .
. . . \ . S^  r r X
. . . . / Ttl . . .
. . . . . .   . . .
```

#### Ready-to-Paste `StoryStarterPanel` C# Snippet
```csharp
new StoryStarterPanel("B003", "Facility Bank", StoryPanelKind.Route,
    "[Tier S | 89/100] Shape: TShape 9x9 | Par: 4 (turn (1,4),(1,5),(6,3),(7,4)) -> Target: (0,3), (6,8) | Steps: 33 | Tags: DualTarget-Splitter, CCW-Rotator, SleeperWakeup, Triangle, SelfCrossing, NonConvex-TShape, InnerCourtyardEdge, UniqueOptimal", false,
    "_ _ . X . . . _ _",
    "_ _ . . \\ a/ E _ _",
    "_ _ . . . . . _ _",
    "_ _ . . . . . _ _",
    "_ _ . . . . . _ _",
    ". . . . . . . . .",
    ". . . \\ . S^ r r X",
    ". . . . / Ttl . . .",
    ". . . . . . . . ."),
```

### `#004` — `S89_Route_UShape_004`

- **Asset**: `Assets/Levels/MyPuzzles/Bank/S89_Route_UShape_004.asset`
- **Difficulty**: **Tier S (89/100)** (Trace `24.4` + Mechanics `33.4` + Decision `30.9`)
- **Format**: `Route` &nbsp;|&nbsp; **Shape**: `UShape` (`8x8`)
- **Par**: **`6` taps** (turn `(5,1), (5,6), (6,2), (6,4), (6,6)`) &nbsp;|&nbsp; **Target Exit(s)**: `(3,2)` &nbsp;|&nbsp; **Search Space**: `64` arrangements &nbsp;|&nbsp; **Solved Steps**: `19` (`5` revisited)
- **Mechanic Tags**: `CW-Rotator`, `SleeperWakeup`, `Directional`, `TunnelBounce`, `SelfCrossing`, `NonConvex-UShape`, `InnerCourtyardEdge`, `UniqueOptimal`

#### Aligned `GridText` Board
```text
. . . _ _   . .  .
. . . _ _   . .  .
. . . _ _   . .  .
. . X _ _   . .  .
. . . . .   . .  .
. | R . .   . a/ E
. . \ R Dtr . \  .
. . . . .   . .  .
```

#### Ready-to-Paste `StoryStarterPanel` C# Snippet
```csharp
new StoryStarterPanel("B004", "Facility Bank", StoryPanelKind.Route,
    "[Tier S | 89/100] Shape: UShape 8x8 | Par: 6 (turn (5,1),(5,6),(6,2),(6,4),(6,6)) -> Target: (3,2) | Steps: 19 | Tags: CW-Rotator, SleeperWakeup, Directional, TunnelBounce, SelfCrossing, NonConvex-UShape, InnerCourtyardEdge, UniqueOptimal", false,
    ". . . _ _ . . .",
    ". . . _ _ . . .",
    ". . . _ _ . . .",
    ". . X _ _ . . .",
    ". . . . . . . .",
    ". | R . . . a/ E",
    ". . \\ R Dtr . \\ .",
    ". . . . . . . ."),
```

### `#005` — `S86_Predict_Cross_005`

- **Asset**: `Assets/Levels/MyPuzzles/Bank/S86_Predict_Cross_005.asset`
- **Difficulty**: **Tier S (86/100)** (Trace `23` + Mechanics `35` + Decision `28`)
- **Format**: `Predict` &nbsp;|&nbsp; **Shape**: `Cross` (`8x8`)
- **Answer Exit(s)**: `(4,0), (3,7)` &nbsp;|&nbsp; **Beam Steps**: `17` &nbsp;|&nbsp; **Revisited Cells**: `5`
- **Mechanic Tags**: `Splitter`, `CW-Rotator`, `SleeperWakeup`, `Teleporter`, `SelfCrossing`, `NonConvex-Cross`

#### Aligned `GridText` Board
```text
_ _ . .  .  .  _  _
_ _ . .  /  .  _  _
. . . t3 .  /  .  .
. . / .  t1 Sv R  .
. . . a\ /  a\ t1 .
. . . .  .  t3 .  .
_ _ . .  .  .  _  _
_ _ . E  .  .  _  _
```

#### Ready-to-Paste `StoryStarterPanel` C# Snippet
```csharp
new StoryStarterPanel("B005", "Facility Bank", StoryPanelKind.Predict,
    "[Tier S | 86/100] Shape: Cross 8x8 | Predict Exits: (4,0), (3,7) | Steps: 17 (Revisited: 5) | Tags: Splitter, CW-Rotator, SleeperWakeup, Teleporter, SelfCrossing, NonConvex-Cross", false,
    "_ _ . . . . _ _",
    "_ _ . . / . _ _",
    ". . . t3 . / . .",
    ". . / . t1 Sv R .",
    ". . . a\\ / a\\ t1 .",
    ". . . . . t3 . .",
    "_ _ . . . . _ _",
    "_ _ . E . . _ _"),
```

### `#006` — `S83_Predict_Ring_006`

- **Asset**: `Assets/Levels/MyPuzzles/Bank/S83_Predict_Ring_006.asset`
- **Difficulty**: **Tier S (83/100)** (Trace `19.6` + Mechanics `30.9` + Decision `32`)
- **Format**: `Predict` &nbsp;|&nbsp; **Shape**: `Ring` (`9x9`)
- **Answer Exit(s)**: `(7,8), (1,8)` &nbsp;|&nbsp; **Beam Steps**: `21` &nbsp;|&nbsp; **Revisited Cells**: `2`
- **Mechanic Tags**: `Splitter`, `CW-Rotator`, `SleeperPass`, `Teleporter`, `Directional`, `SelfCrossing`, `NonConvex-Ring`, `InnerCourtyardEdge`

#### Aligned `GridText` Board
```text
. .   .  . .  .  .  .  .
. /   t3 . a/ .  .  .  .
. .   .  . .  .  a/ .  .
. .   .  _ _  _  .  a\ .
. S>  E  _ _  _  .  a/ .
. Dtr .  _ _  _  .  /  .
. Dtr .  . .  .  .  .  .
. \   .  . .  t3 R  .  .
. .   .  . .  .  .  .  .
```

#### Ready-to-Paste `StoryStarterPanel` C# Snippet
```csharp
new StoryStarterPanel("B006", "Facility Bank", StoryPanelKind.Predict,
    "[Tier S | 83/100] Shape: Ring 9x9 | Predict Exits: (7,8), (1,8) | Steps: 21 (Revisited: 2) | Tags: Splitter, CW-Rotator, SleeperPass, Teleporter, Directional, SelfCrossing, NonConvex-Ring, InnerCourtyardEdge", false,
    ". . . . . . . . .",
    ". / t3 . a/ . . . .",
    ". . . . . . a/ . .",
    ". . . _ _ _ . a\\ .",
    ". S> E _ _ _ . a/ .",
    ". Dtr . _ _ _ . / .",
    ". Dtr . . . . . . .",
    ". \\ . . . t3 R . .",
    ". . . . . . . . ."),
```

### `#007` — `S82_Branch_Notch_007`

- **Asset**: `Assets/Levels/MyPuzzles/Bank/S82_Branch_Notch_007.asset`
- **Difficulty**: **Tier S (82/100)** (Trace `22.4` + Mechanics `28.2` + Decision `31.8`)
- **Format**: `Branch` &nbsp;|&nbsp; **Shape**: `Notch` (`7x7`)
- **Min Par**: **`3` taps** &nbsp;|&nbsp; **Reachable Branch Exits**: `(0,1) (3 taps) | (2,3) (4 taps) | (4,0) (3 taps) | (6,5) (4 taps)` &nbsp;|&nbsp; **Search Space**: `256` arrangements &nbsp;|&nbsp; **Solved Steps**: `16` (`7` revisited)
- **Mechanic Tags**: `CW-Rotator`, `Teleporter`, `Directional`, `Triangle`, `SelfCrossing`, `NonConvex-Notch`, `InnerCourtyardEdge`, `4-WayBranch`

#### Aligned `GridText` Board
```text
. X   .   _   _ _  _
. .   .   _   _ _  _
. .   .   X   . .  .
. .   .   Tbl R t1 .
X Dbl /   .   . .  .
. t1  Dtl /   . .  .
. .   E   .   . X  .
```

#### Ready-to-Paste `StoryStarterPanel` C# Snippet
```csharp
new StoryStarterPanel("B007", "Facility Bank", StoryPanelKind.Branch,
    "[Tier S | 82/100] Shape: Notch 7x7 | Branch MinPar: 3 | Branches: (0,1)@3t, (2,3)@4t, (4,0)@3t, (6,5)@4t | Steps: 16 | Tags: CW-Rotator, Teleporter, Directional, Triangle, SelfCrossing, NonConvex-Notch, InnerCourtyardEdge, 4-WayBranch", false,
    ". X . _ _ _ _",
    ". . . _ _ _ _",
    ". . . X . . .",
    ". . . Tbl R t1 .",
    "X Dbl / . . . .",
    ". t1 Dtl / . . .",
    ". . E . . X ."),
```

### `#008` — `S81_Branch_LShape_008`

- **Asset**: `Assets/Levels/MyPuzzles/Bank/S81_Branch_LShape_008.asset`
- **Difficulty**: **Tier S (81/100)** (Trace `21.8` + Mechanics `26.5` + Decision `33`)
- **Format**: `Branch` &nbsp;|&nbsp; **Shape**: `LShape` (`7x7`)
- **Min Par**: **`5` taps** &nbsp;|&nbsp; **Reachable Branch Exits**: `(1,0) (5 taps) | (1,3) (6 taps) | (3,5) (7 taps) | (6,5) (8 taps)` &nbsp;|&nbsp; **Search Space**: `256` arrangements &nbsp;|&nbsp; **Solved Steps**: `15` (`4` revisited)
- **Mechanic Tags**: `CCW-Rotator`, `Directional`, `Triangle`, `SelfCrossing`, `NonConvex-LShape`, `InnerCourtyardEdge`, `4-WayBranch`

#### Aligned `GridText` Board
```text
. .   E   . _ _ _
X Ttl .   X _ _ _
. .   .   . _ _ _
. r   .   . . X .
. Ttr Dbl . . R .
. /   .   . . / .
. .   .   . . X .
```

#### Ready-to-Paste `StoryStarterPanel` C# Snippet
```csharp
new StoryStarterPanel("B008", "Facility Bank", StoryPanelKind.Branch,
    "[Tier S | 81/100] Shape: LShape 7x7 | Branch MinPar: 5 | Branches: (1,0)@5t, (1,3)@6t, (3,5)@7t, (6,5)@8t | Steps: 15 | Tags: CCW-Rotator, Directional, Triangle, SelfCrossing, NonConvex-LShape, InnerCourtyardEdge, 4-WayBranch", false,
    ". . E . _ _ _",
    "X Ttl . X _ _ _",
    ". . . . _ _ _",
    ". r . . . X .",
    ". Ttr Dbl . . R .",
    ". / . . . / .",
    ". . . . . X ."),
```

