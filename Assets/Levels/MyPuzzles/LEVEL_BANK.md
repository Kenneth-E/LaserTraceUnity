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
| **Total Validated Puzzles** | **88** |
| **Latest Batch / Updated** | Batch #11 (`2026-12-23T18:02:00Z`) |
| **By Difficulty Tier** | **S** (`75–100`): `50` &nbsp;\|&nbsp; **A** (`55–74`): `29` &nbsp;\|&nbsp; **B** (`35–54`): `9` &nbsp;\|&nbsp; **C** (`<35`): `0` |
| **By Panel Kind** | **Branch**: `22` &nbsp;\|&nbsp; **Predict**: `33` &nbsp;\|&nbsp; **Route**: `33` |
| **By Board Silhouette** | **Cross**: `11` &nbsp;\|&nbsp; **HShape**: `11` &nbsp;\|&nbsp; **LShape**: `11` &nbsp;\|&nbsp; **Notch**: `11` &nbsp;\|&nbsp; **Ring**: `11` &nbsp;\|&nbsp; **Square**: `11` &nbsp;\|&nbsp; **TShape**: `11` &nbsp;\|&nbsp; **UShape**: `11` |

## Master Index (Sorted by Difficulty Score)

| ID | Batch | Asset Name | Tier | Score | Kind | Shape | Size | Par | Exits | Steps | Key Mechanics |
| :---: | :---: | :--- | :---: | :---: | :---: | :---: | :---: | :---: | :---: | :---: | :--- |
| `065` | `#9` | `S100_Branch_Notch_065` | **S** | **100** | `Branch` | `Notch` | `8x8` | `4` | `4` | `29` | CW-Rotator, SleeperWakeup, Directional, Triangle, SelfCrossing, NonConvex-Notch, Rotated-180deg, InnerCourtyardEdge, 4-WayBranch |
| `033` | `#5` | `S98_Branch_Cross_033` | **S** | **98** | `Branch` | `Cross` | `8x8` | `7` | `4` | `26` | CW-Rotator, SleeperWakeup, Directional, Triangle, SelfCrossing, NonConvex-Cross, InnerCourtyardEdge, 4-WayBranch |
| `009` | `#2` | `S97_Predict_Notch_009` | **S** | **97** | `Predict` | `Notch` | `9x9` | `—` | `2` | `30` | Splitter, DualRotator-CW+CCW, SleeperWakeup, Triangle, SelfCrossing, NonConvex-Notch, Rotated-270deg, InnerCourtyardEdge |
| `034` | `#5` | `S97_Route_HShape_034` | **S** | **97** | `Route` | `HShape` | `9x9` | `7` | `2` | `25` | DualTarget-Splitter, CCW-Rotator, SleeperWakeup, Triangle, SelfCrossing, NonConvex-HShape, InnerCourtyardEdge, UniqueOptimal |
| `066` | `#9` | `S97_Route_TShape_066` | **S** | **97** | `Route` | `TShape` | `8x8` | `6` | `2` | `28` | DualTarget-Splitter, CW-Rotator, SleeperWakeup, Triangle, SelfCrossing, NonConvex-TShape, Rotated-270deg, InnerCourtyardEdge, UniqueOptimal |
| `010` | `#2` | `S95_Branch_Ring_010` | **S** | **95** | `Branch` | `Ring` | `8x8` | `5` | `4` | `35` | CW-Rotator, Directional, Triangle, SelfCrossing, NonConvex-Ring, InnerCourtyardEdge, 4-WayBranch |
| `025` | `#4` | `S95_Route_Notch_025` | **S** | **95** | `Route` | `Notch` | `9x9` | `5` | `1` | `38` | CW-Rotator, SleeperWakeup, Directional, Triangle, SelfCrossing, NonConvex-Notch, Rotated-180deg, UniqueOptimal |
| `035` | `#5` | `S95_Route_LShape_035` | **S** | **95** | `Route` | `LShape` | `9x9` | `9` | `1` | `25` | CW-Rotator, SleeperWakeup, Teleporter, Triangle, SelfCrossing, NonConvex-LShape, Rotated-180deg, InnerCourtyardEdge, UniqueOptimal |
| `041` | `#6` | `S95_Route_Notch_041` | **S** | **95** | `Route` | `Notch` | `9x9` | `7` | `2` | `30` | DualTarget-Splitter, CW-Rotator, SleeperWakeup, Triangle, SelfCrossing, NonConvex-Notch, Rotated-90deg, InnerCourtyardEdge, UniqueOptimal |
| `057` | `#8` | `S95_Branch_Ring_057` | **S** | **95** | `Branch` | `Ring` | `9x9` | `4` | `4` | `33` | CW-Rotator, SleeperWakeup, Directional, Triangle, SelfCrossing, NonConvex-Ring, InnerCourtyardEdge, 4-WayBranch |
| `081` | `#11` | `S95_Predict_TShape_081` | **S** | **95** | `Predict` | `TShape` | `9x9` | `—` | `2` | `26` | Splitter, DualRotator-CW+CCW, SleeperPass, Triangle, SelfCrossing, NonConvex-TShape, Rotated-90deg, InnerCourtyardEdge |
| `067` | `#9` | `S94_Predict_LShape_067` | **S** | **94** | `Predict` | `LShape` | `9x9` | `—` | `2` | `29` | Splitter, CCW-Rotator, SleeperWakeup, Directional, Triangle, SelfCrossing, NonConvex-LShape, Rotated-270deg, InnerCourtyardEdge |
| `073` | `#10` | `S94_Route_Notch_073` | **S** | **94** | `Route` | `Notch` | `8x8` | `6` | `2` | `21` | DualTarget-Splitter, CW-Rotator, SleeperPass, Triangle, SelfCrossing, NonConvex-Notch, Rotated-270deg, InnerCourtyardEdge, UniqueOptimal |
| `036` | `#5` | `S93_Predict_UShape_036` | **S** | **93** | `Predict` | `UShape` | `9x9` | `—` | `2` | `25` | Splitter, SleeperWakeup, Teleporter, Triangle, SelfCrossing, NonConvex-UShape, Rotated-270deg |
| `001` | `#1` | `S92_Route_Square_001` | **S** | **92** | `Route` | `Square` | `8x8` | `5` | `1` | `26` | CW-Rotator, SleeperWakeup, Teleporter, Directional, Triangle, SelfCrossing, UniqueOptimal |
| `042` | `#6` | `S92_Route_TShape_042` | **S** | **92** | `Route` | `TShape` | `8x8` | `6` | `1` | `26` | CW-Rotator, SleeperWakeup, Teleporter, Triangle, SelfCrossing, NonConvex-TShape, Rotated-270deg, InnerCourtyardEdge |
| `049` | `#7` | `S92_Predict_TShape_049` | **S** | **92** | `Predict` | `TShape` | `9x9` | `—` | `2` | `25` | Splitter, CW-Rotator, SleeperWakeup, Teleporter, Triangle, SelfCrossing, NonConvex-TShape, Rotated-180deg |
| `058` | `#8` | `S92_Predict_Notch_058` | **S** | **92** | `Predict` | `Notch` | `9x9` | `—` | `2` | `23` | Splitter, CCW-Rotator, SleeperPass, Directional, Triangle, SelfCrossing, NonConvex-Notch, Rotated-270deg |
| `002` | `#1` | `S91_Predict_HShape_002` | **S** | **91** | `Predict` | `HShape` | `9x9` | `—` | `2` | `23` | Splitter, CCW-Rotator, SleeperWakeup, Triangle, SelfCrossing, NonConvex-HShape, InnerCourtyardEdge |
| `082` | `#11` | `S91_Branch_Cross_082` | **S** | **91** | `Branch` | `Cross` | `8x8` | `5` | `4` | `19` | CCW-Rotator, SleeperWakeup, Directional, Triangle, SelfCrossing, NonConvex-Cross, 4-WayBranch |
| `050` | `#7` | `S90_Route_Cross_050` | **S** | **90** | `Route` | `Cross` | `9x9` | `9` | `2` | `26` | DualTarget-Splitter, CCW-Rotator, Triangle, SelfCrossing, NonConvex-Cross, InnerCourtyardEdge, UniqueOptimal |
| `059` | `#8` | `S90_Route_UShape_059` | **S** | **90** | `Route` | `UShape` | `9x9` | `7` | `2` | `19` | DualTarget-Splitter, CW-Rotator, SleeperWakeup, Triangle, SelfCrossing, NonConvex-UShape, Rotated-90deg, InnerCourtyardEdge, UniqueOptimal |
| `003` | `#1` | `S89_Route_TShape_003` | **S** | **89** | `Route` | `TShape` | `9x9` | `4` | `2` | `33` | DualTarget-Splitter, CCW-Rotator, SleeperWakeup, Triangle, SelfCrossing, NonConvex-TShape, InnerCourtyardEdge, UniqueOptimal |
| `004` | `#1` | `S89_Route_UShape_004` | **S** | **89** | `Route` | `UShape` | `8x8` | `6` | `1` | `19` | CW-Rotator, SleeperWakeup, Directional, TunnelBounce, SelfCrossing, NonConvex-UShape, InnerCourtyardEdge, UniqueOptimal |
| `017` | `#3` | `S89_Route_LShape_017` | **S** | **89** | `Route` | `LShape` | `9x9` | `4` | `2` | `28` | DualTarget-Splitter, CCW-Rotator, Triangle, SelfCrossing, NonConvex-LShape, Rotated-270deg, InnerCourtyardEdge, UniqueOptimal |
| `074` | `#10` | `S88_Predict_HShape_074` | **S** | **88** | `Predict` | `HShape` | `9x9` | `—` | `2` | `19` | Splitter, CW-Rotator, SleeperWakeup, Directional, Triangle, SelfCrossing, NonConvex-HShape, Rotated-90deg, InnerCourtyardEdge |
| `075` | `#10` | `S88_Branch_LShape_075` | **S** | **88** | `Branch` | `LShape` | `9x9` | `4` | `4` | `22` | CW-Rotator, SleeperWakeup, Directional, Triangle, SelfCrossing, NonConvex-LShape, InnerCourtyardEdge, 4-WayBranch |
| `083` | `#11` | `S88_Route_LShape_083` | **S** | **88** | `Route` | `LShape` | `8x8` | `6` | `1` | `25` | CCW-Rotator, SleeperWakeup, Teleporter, Directional, Triangle, SelfCrossing, NonConvex-LShape, Rotated-270deg, InnerCourtyardEdge, UniqueOptimal |
| `026` | `#4` | `S87_Route_Ring_026` | **S** | **87** | `Route` | `Ring` | `8x8` | `4` | `2` | `21` | DualTarget-Splitter, CCW-Rotator, SleeperPass, Triangle, SelfCrossing, NonConvex-Ring, InnerCourtyardEdge, UniqueOptimal |
| `060` | `#8` | `S87_Route_LShape_060` | **S** | **87** | `Route` | `LShape` | `9x9` | `7` | `1` | `15` | DualRotator-CW+CCW, Triangle, SelfCrossing, NonConvex-LShape, Rotated-90deg |
| `068` | `#9` | `S87_Route_Ring_068` | **S** | **87** | `Route` | `Ring` | `9x9` | `6` | `1` | `19` | CCW-Rotator, SleeperWakeup, Teleporter, Directional, Triangle, SelfCrossing, NonConvex-Ring, InnerCourtyardEdge, UniqueOptimal |
| `076` | `#10` | `S87_Route_Ring_076` | **S** | **87** | `Route` | `Ring` | `8x8` | `5` | `1` | `34` | CW-Rotator, SleeperPass, Directional, Triangle, SelfCrossing, NonConvex-Ring, UniqueOptimal |
| `005` | `#1` | `S86_Predict_Cross_005` | **S** | **86** | `Predict` | `Cross` | `8x8` | `—` | `2` | `17` | Splitter, CW-Rotator, SleeperWakeup, Teleporter, SelfCrossing, NonConvex-Cross |
| `011` | `#2` | `S85_Predict_LShape_011` | **S** | **85** | `Predict` | `LShape` | `9x9` | `—` | `1` | `36` | SingleBeam-Labyrinth, DualRotator-CW+CCW, SleeperWakeup, Teleporter, Triangle, SelfCrossing, NonConvex-LShape, Rotated-270deg |
| `012` | `#2` | `S85_Route_UShape_012` | **S** | **85** | `Route` | `UShape` | `8x8` | `6` | `2` | `16` | DualTarget-Splitter, CCW-Rotator, Triangle, SelfCrossing, NonConvex-UShape, Rotated-270deg, InnerCourtyardEdge, UniqueOptimal |
| `018` | `#3` | `S85_Predict_Ring_018` | **S** | **85** | `Predict` | `Ring` | `9x9` | `—` | `2` | `19` | Splitter, CCW-Rotator, SleeperWakeup, Triangle, SelfCrossing, NonConvex-Ring, InnerCourtyardEdge |
| `027` | `#4` | `S85_Branch_UShape_027` | **S** | **85** | `Branch` | `UShape` | `8x8` | `3` | `4` | `19` | CW-Rotator, Directional, Triangle, SelfCrossing, NonConvex-UShape, Rotated-90deg, InnerCourtyardEdge, 4-WayBranch |
| `013` | `#2` | `S84_Route_TShape_013` | **S** | **84** | `Route` | `TShape` | `8x8` | `5` | `1` | `27` | CCW-Rotator, SleeperPass, Triangle, SelfCrossing, NonConvex-TShape, Rotated-180deg, UniqueOptimal |
| `051` | `#7` | `S84_Route_HShape_051` | **S** | **84** | `Route` | `HShape` | `8x8` | `7` | `1` | `21` | CCW-Rotator, SleeperWakeup, Directional, Triangle, SelfCrossing, NonConvex-HShape, Rotated-90deg, UniqueOptimal |
| `006` | `#1` | `S83_Predict_Ring_006` | **S** | **83** | `Predict` | `Ring` | `9x9` | `—` | `2` | `21` | Splitter, CW-Rotator, SleeperPass, Teleporter, Directional, SelfCrossing, NonConvex-Ring, InnerCourtyardEdge |
| `014` | `#2` | `S83_Branch_HShape_014` | **S** | **83** | `Branch` | `HShape` | `7x7` | `3` | `4` | `13` | CCW-Rotator, Triangle, SelfCrossing, NonConvex-HShape, Rotated-90deg, InnerCourtyardEdge, 4-WayBranch |
| `043` | `#6` | `S83_Predict_Ring_043` | **S** | **83** | `Predict` | `Ring` | `8x8` | `—` | `2` | `14` | Splitter, CW-Rotator, SleeperPass, Triangle, SelfCrossing, NonConvex-Ring, InnerCourtyardEdge |
| `007` | `#1` | `S82_Branch_Notch_007` | **S** | **82** | `Branch` | `Notch` | `7x7` | `3` | `4` | `16` | CW-Rotator, Teleporter, Directional, Triangle, SelfCrossing, NonConvex-Notch, InnerCourtyardEdge, 4-WayBranch |
| `019` | `#3` | `S82_Route_Cross_019` | **S** | **82** | `Route` | `Cross` | `8x8` | `7` | `2` | `15` | DualTarget-Splitter, CW-Rotator, Directional, Triangle, SelfCrossing, NonConvex-Cross, InnerCourtyardEdge, UniqueOptimal |
| `044` | `#6` | `S82_Branch_LShape_044` | **S** | **82** | `Branch` | `LShape` | `9x9` | `4` | `4` | `22` | CW-Rotator, Directional, Triangle, SelfCrossing, NonConvex-LShape, Rotated-270deg, InnerCourtyardEdge, 4-WayBranch |
| `084` | `#11` | `S82_Route_UShape_084` | **S** | **82** | `Route` | `UShape` | `8x8` | `4` | `2` | `22` | DualTarget-Splitter, CCW-Rotator, SleeperWakeup, Triangle, SelfCrossing, NonConvex-UShape, Rotated-180deg, UniqueOptimal |
| `008` | `#1` | `S81_Branch_LShape_008` | **S** | **81** | `Branch` | `LShape` | `7x7` | `5` | `4` | `15` | CCW-Rotator, Directional, Triangle, SelfCrossing, NonConvex-LShape, InnerCourtyardEdge, 4-WayBranch |
| `020` | `#3` | `S81_Branch_TShape_020` | **S** | **81** | `Branch` | `TShape` | `8x8` | `3` | `3` | `20` | CW-Rotator, SleeperWakeup, Teleporter, Triangle, SelfCrossing, NonConvex-TShape, Rotated-90deg, InnerCourtyardEdge, 3-WayBranch |
| `028` | `#4` | `S80_Predict_TShape_028` | **S** | **80** | `Predict` | `TShape` | `8x8` | `—` | `2` | `17` | Splitter, DualRotator-CW+CCW, SleeperWakeup, Triangle, SelfCrossing, NonConvex-TShape, Rotated-270deg |
| `052` | `#7` | `S80_Branch_UShape_052` | **S** | **80** | `Branch` | `UShape` | `8x8` | `2` | `4` | `20` | CCW-Rotator, Teleporter, Directional, Triangle, SelfCrossing, NonConvex-UShape, Rotated-270deg, InnerCourtyardEdge, 4-WayBranch |
| `069` | `#9` | `A73_Predict_Square_069` | **A** | **73** | `Predict` | `Square` | `8x8` | `—` | `2` | `25` | Splitter, CW-Rotator, Teleporter, SelfCrossing |
| `070` | `#9` | `A73_Branch_Cross_070` | **A** | **73** | `Branch` | `Cross` | `8x8` | `2` | `3` | `24` | Teleporter, Directional, Triangle, SelfCrossing, NonConvex-Cross, InnerCourtyardEdge, 3-WayBranch |
| `071` | `#9` | `A70_Route_UShape_071` | **A** | **70** | `Route` | `UShape` | `7x7` | `7` | `1` | `13` | SleeperWakeup, Directional, Triangle, SelfCrossing, NonConvex-UShape, Rotated-180deg, InnerCourtyardEdge, UniqueOptimal |
| `037` | `#5` | `A69_Predict_Notch_037` | **A** | **69** | `Predict` | `Notch` | `7x7` | `—` | `2` | `18` | Splitter, CW-Rotator, TunnelBounce, SelfCrossing, NonConvex-Notch, Rotated-90deg |
| `085` | `#11` | `A69_Branch_HShape_085` | **A** | **69** | `Branch` | `HShape` | `7x7` | `3` | `4` | `13` | SleeperWakeup, Directional, Triangle, SelfCrossing, NonConvex-HShape, Rotated-90deg, InnerCourtyardEdge, 4-WayBranch |
| `038` | `#5` | `A68_Branch_TShape_038` | **A** | **68** | `Branch` | `TShape` | `8x8` | `3` | `4` | `19` | Teleporter, Directional, Triangle, SelfCrossing, NonConvex-TShape, Rotated-180deg, InnerCourtyardEdge, 4-WayBranch |
| `045` | `#6` | `A68_Branch_UShape_045` | **A** | **68** | `Branch` | `UShape` | `8x8` | `2` | `4` | `17` | Teleporter, Directional, Triangle, SelfCrossing, NonConvex-UShape, Rotated-180deg, InnerCourtyardEdge, 4-WayBranch |
| `061` | `#8` | `A68_Branch_HShape_061` | **A** | **68** | `Branch` | `HShape` | `7x7` | `3` | `4` | `14` | SleeperWakeup, Directional, Triangle, SelfCrossing, NonConvex-HShape, InnerCourtyardEdge, 4-WayBranch |
| `021` | `#3` | `A67_Branch_Notch_021` | **A** | **67** | `Branch` | `Notch` | `7x7` | `3` | `4` | `13` | SleeperWakeup, Directional, Triangle, SelfCrossing, NonConvex-Notch, Rotated-90deg, InnerCourtyardEdge, 4-WayBranch |
| `039` | `#5` | `A67_Route_Ring_039` | **A** | **67** | `Route` | `Ring` | `7x7` | `8` | `1` | `11` | SleeperWakeup, Directional, Triangle, TunnelBounce, SelfCrossing, NonConvex-Ring, InnerCourtyardEdge, UniqueOptimal |
| `053` | `#7` | `A67_Predict_LShape_053` | **A** | **67** | `Predict` | `LShape` | `8x8` | `—` | `2` | `10` | Splitter, CCW-Rotator, Triangle, SelfCrossing, NonConvex-LShape, Rotated-270deg, InnerCourtyardEdge |
| `054` | `#7` | `A67_Route_Square_054` | **A** | **67** | `Route` | `Square` | `7x7` | `9` | `1` | `15` | SleeperWakeup, Directional, TunnelBounce, SelfCrossing, UniqueOptimal |
| `077` | `#10` | `A67_Predict_Square_077` | **A** | **67** | `Predict` | `Square` | `8x8` | `—` | `2` | `21` | Splitter, CW-Rotator, Teleporter, SelfCrossing |
| `078` | `#10` | `A67_Branch_TShape_078` | **A** | **67** | `Branch` | `TShape` | `8x8` | `2` | `4` | `17` | SleeperWakeup, Directional, Triangle, SelfCrossing, NonConvex-TShape, Rotated-180deg, 4-WayBranch |
| `086` | `#11` | `A67_Route_Square_086` | **A** | **67** | `Route` | `Square` | `8x8` | `6` | `1` | `23` | SleeperWakeup, Directional, Triangle, SelfCrossing |
| `015` | `#2` | `A66_Route_Square_015` | **A** | **66** | `Route` | `Square` | `7x7` | `4` | `1` | `21` | SleeperWakeup, Teleporter, Directional, Triangle, SelfCrossing, UniqueOptimal |
| `046` | `#6` | `A66_Predict_Square_046` | **A** | **66** | `Predict` | `Square` | `8x8` | `—` | `2` | `16` | Splitter, CW-Rotator, Directional, TunnelBounce, SelfCrossing |
| `055` | `#7` | `A66_Branch_Notch_055` | **A** | **66** | `Branch` | `Notch` | `8x8` | `2` | `4` | `13` | Teleporter, Directional, Triangle, SelfCrossing, NonConvex-Notch, Rotated-180deg, 4-WayBranch |
| `062` | `#8` | `A66_Route_TShape_062` | **A** | **66** | `Route` | `TShape` | `7x7` | `6` | `1` | `11` | SleeperWakeup, Triangle, TunnelBounce, SelfCrossing, NonConvex-TShape, Rotated-180deg, InnerCourtyardEdge, UniqueOptimal |
| `087` | `#11` | `A66_Predict_Ring_087` | **A** | **66** | `Predict` | `Ring` | `8x8` | `—` | `2` | `17` | Splitter, Teleporter, SelfCrossing, NonConvex-Ring, InnerCourtyardEdge |
| `022` | `#3` | `A65_Predict_UShape_022` | **A** | **65** | `Predict` | `UShape` | `7x7` | `—` | `2` | `10` | Splitter, DualRotator-CW+CCW, NonConvex-UShape, Rotated-180deg, InnerCourtyardEdge |
| `029` | `#4` | `A65_Route_Cross_029` | **A** | **65** | `Route` | `Cross` | `8x8` | `5` | `1` | `14` | Teleporter, Directional, Triangle, SelfCrossing, NonConvex-Cross, UniqueOptimal |
| `030` | `#4` | `A64_Branch_Square_030` | **A** | **64** | `Branch` | `Square` | `8x8` | `3` | `4` | `17` | SleeperWakeup, Directional, Triangle, SelfCrossing, 4-WayBranch |
| `063` | `#8` | `A64_Predict_Cross_063` | **A** | **64** | `Predict` | `Cross` | `8x8` | `—` | `2` | `19` | Splitter, CCW-Rotator, Directional, SelfCrossing, NonConvex-Cross, InnerCourtyardEdge |
| `023` | `#3` | `A63_Route_HShape_023` | **A** | **63** | `Route` | `HShape` | `7x7` | `4` | `2` | `10` | DualTarget-Splitter, DualRotator-CW+CCW, SleeperPass, Triangle, NonConvex-HShape, Rotated-90deg, InnerCourtyardEdge, UniqueOptimal |
| `016` | `#2` | `A62_Predict_Cross_016` | **A** | **62** | `Predict` | `Cross` | `8x8` | `—` | `1` | `14` | SingleBeam-Labyrinth, CCW-Rotator, SleeperWakeup, TunnelBounce, SelfCrossing, NonConvex-Cross, InnerCourtyardEdge |
| `031` | `#4` | `A62_Predict_HShape_031` | **A** | **62** | `Predict` | `HShape` | `8x8` | `—` | `2` | `12` | Splitter, CW-Rotator, TunnelBounce, SelfCrossing, NonConvex-HShape, Rotated-90deg, InnerCourtyardEdge |
| `047` | `#6` | `A62_Route_HShape_047` | **A** | **62** | `Route` | `HShape` | `7x7` | `7` | `1` | `11` | SleeperWakeup, Directional, Triangle, SelfCrossing, NonConvex-HShape, Rotated-90deg, UniqueOptimal |
| `079` | `#10` | `A61_Route_Cross_079` | **A** | **61** | `Route` | `Cross` | `8x8` | `7` | `1` | `15` | Teleporter, Directional, Triangle, SelfCrossing, NonConvex-Cross, UniqueOptimal |
| `056` | `#7` | `B48_Predict_Ring_056` | **B** | **48** | `Predict` | `Ring` | `7x7` | `—` | `1` | `13` | SleeperWakeup, TunnelBounce, SelfCrossing, NonConvex-Ring |
| `032` | `#4` | `B47_Predict_LShape_032` | **B** | **47** | `Predict` | `LShape` | `7x7` | `—` | `1` | `14` | SingleBeam-Labyrinth, SleeperWakeup, TunnelBounce, SelfCrossing, NonConvex-LShape, Rotated-90deg, InnerCourtyardEdge |
| `040` | `#5` | `B45_Predict_Square_040` | **B** | **45** | `Predict` | `Square` | `7x7` | `—` | `1` | `16` | SingleBeam-Labyrinth, SleeperWakeup, TunnelBounce, SelfCrossing |
| `088` | `#11` | `B43_Predict_Notch_088` | **B** | **43** | `Predict` | `Notch` | `7x7` | `—` | `1` | `9` | SleeperWakeup, TunnelBounce, SelfCrossing, NonConvex-Notch, InnerCourtyardEdge |
| `024` | `#3` | `B41_Predict_Square_024` | **B** | **41** | `Predict` | `Square` | `6x6` | `—` | `1` | `16` | SingleBeam-Labyrinth, Teleporter, SelfCrossing |
| `064` | `#8` | `B41_Predict_Square_064` | **B** | **41** | `Predict` | `Square` | `6x6` | `—` | `1` | `16` | SingleBeam-Labyrinth, SleeperWakeup, TunnelBounce, SelfCrossing |
| `072` | `#9` | `B41_Predict_HShape_072` | **B** | **41** | `Predict` | `HShape` | `6x6` | `—` | `1` | `18` | SingleBeam-Labyrinth, SleeperWakeup, TunnelBounce, SelfCrossing, NonConvex-HShape, Rotated-90deg |
| `048` | `#6` | `B40_Predict_Cross_048` | **B** | **40** | `Predict` | `Cross` | `6x6` | `—` | `1` | `10` | SleeperWakeup, TunnelBounce, SelfCrossing, NonConvex-Cross, InnerCourtyardEdge |
| `080` | `#10` | `B40_Predict_UShape_080` | **B** | **40** | `Predict` | `UShape` | `6x6` | `—` | `1` | `16` | SingleBeam-Labyrinth, Directional, TunnelBounce, SelfCrossing, NonConvex-UShape, Rotated-90deg |

## Tier S — Masterwork / Endgame Facility (`75–100`)

### `#065` — `S100_Branch_Notch_065`

- **Asset**: `Assets/Levels/MyPuzzles/Bank/S100_Branch_Notch_065.asset` &nbsp;|&nbsp; **Batch**: `#9`
- **Difficulty**: **Tier S (100/100)** (Trace `30` + Mechanics `35` + Decision `34.5`)
- **Format**: `Branch` &nbsp;|&nbsp; **Shape**: `Notch` (`8x8`) (rotated `180°` CW)
- **Min Par**: **`4` taps** &nbsp;|&nbsp; **Reachable Branch Exits**: `(3,7) (4 taps) | (5,3) (5 taps) | (5,7) (6 taps) | (7,5) (4 taps)` &nbsp;|&nbsp; **Search Space**: `2048` arrangements &nbsp;|&nbsp; **Solved Steps**: `29` (`12` revisited)
- **Mechanic Tags**: `CW-Rotator`, `SleeperWakeup`, `Directional`, `Triangle`, `SelfCrossing`, `NonConvex-Notch`, `Rotated-180deg`, `InnerCourtyardEdge`, `4-WayBranch`

#### Aligned `GridText` Board
```text
. .   . . .   .   . .
. .   . . .   .   . .
. \   . . Dbr a\  . E
. Ttl . . .   .   . X
. \   . . .   R   . .
. .   . X Tbl Tbl . X
_ _   _ _ .   .   . .
_ _   _ _ .   X   . .
```

#### Ready-to-Paste `StoryStarterPanel` C# Snippet
```csharp
new StoryStarterPanel("B065", "Facility Bank", StoryPanelKind.Branch,
    "[Tier S | 100/100] Shape: Notch(180deg) 8x8 | Branch MinPar: 4 | Branches: (3,7)@4t, (5,3)@5t, (5,7)@6t, (7,5)@4t | Steps: 29 | Tags: CW-Rotator, SleeperWakeup, Directional, Triangle, SelfCrossing, NonConvex-Notch, Rotated-180deg, InnerCourtyardEdge, 4-WayBranch", false,
    ". . . . . . . .",
    ". . . . . . . .",
    ". \\ . . Dbr a\\ . E",
    ". Ttl . . . . . X",
    ". \\ . . . R . .",
    ". . . X Tbl Tbl . X",
    "_ _ _ _ . . . .",
    "_ _ _ _ . X . ."),
```

### `#033` — `S98_Branch_Cross_033`

- **Asset**: `Assets/Levels/MyPuzzles/Bank/S98_Branch_Cross_033.asset` &nbsp;|&nbsp; **Batch**: `#5`
- **Difficulty**: **Tier S (98/100)** (Trace `28.9` + Mechanics `34.6` + Decision `34.5`)
- **Format**: `Branch` &nbsp;|&nbsp; **Shape**: `Cross` (`8x8`)
- **Min Par**: **`7` taps** &nbsp;|&nbsp; **Reachable Branch Exits**: `(2,6) (7 taps) | (3,0) (9 taps) | (3,7) (10 taps) | (6,5) (8 taps)` &nbsp;|&nbsp; **Search Space**: `2048` arrangements &nbsp;|&nbsp; **Solved Steps**: `26` (`10` revisited)
- **Mechanic Tags**: `CW-Rotator`, `SleeperWakeup`, `Directional`, `Triangle`, `SelfCrossing`, `NonConvex-Cross`, `InnerCourtyardEdge`, `4-WayBranch`

#### Aligned `GridText` Board
```text
_ _   .   .   . .  _ _
_ _   .   .   . .  _ _
. .   /   /   R R  X .
X .   Ttr .   . .  . X
. Tbr .   R   . a/ . E
. .   .   Dbl . \  . .
_ _   .   /   . X  _ _
_ _   .   .   . .  _ _
```

#### Ready-to-Paste `StoryStarterPanel` C# Snippet
```csharp
new StoryStarterPanel("B033", "Facility Bank", StoryPanelKind.Branch,
    "[Tier S | 98/100] Shape: Cross 8x8 | Branch MinPar: 7 | Branches: (2,6)@7t, (3,0)@9t, (3,7)@10t, (6,5)@8t | Steps: 26 | Tags: CW-Rotator, SleeperWakeup, Directional, Triangle, SelfCrossing, NonConvex-Cross, InnerCourtyardEdge, 4-WayBranch", false,
    "_ _ . . . . _ _",
    "_ _ . . . . _ _",
    ". . / / R R X .",
    "X . Ttr . . . . X",
    ". Tbr . R . a/ . E",
    ". . . Dbl . \\ . .",
    "_ _ . / . X _ _",
    "_ _ . . . . _ _"),
```

### `#009` — `S97_Predict_Notch_009`

- **Asset**: `Assets/Levels/MyPuzzles/Bank/S97_Predict_Notch_009.asset` &nbsp;|&nbsp; **Batch**: `#2`
- **Difficulty**: **Tier S (97/100)** (Trace `30` + Mechanics `35` + Decision `32`)
- **Format**: `Predict` &nbsp;|&nbsp; **Shape**: `Notch` (`9x9`) (rotated `270°` CW)
- **Answer Exit(s)**: `(0,6), (8,5)` &nbsp;|&nbsp; **Beam Steps**: `30` &nbsp;|&nbsp; **Revisited Cells**: `7`
- **Mechanic Tags**: `Splitter`, `DualRotator-CW+CCW`, `SleeperWakeup`, `Triangle`, `SelfCrossing`, `NonConvex-Notch`, `Rotated-270deg`, `InnerCourtyardEdge`

#### Aligned `GridText` Board
```text
_ _ _   . .   .   .  .  .
_ _ _   . .   a/  r  .  .
_ _ _   . r   .   r  .  .
_ _ _   E .   .   S< a\ .
_ _ _   . .   .   a\ .  .
. . .   . Ttl \   a\ /  .
. . Tbl R a/  .   /  .  .
. . /   . .   Ttl .  .  .
. . .   . .   .   .  .  .
```

#### Ready-to-Paste `StoryStarterPanel` C# Snippet
```csharp
new StoryStarterPanel("B009", "Facility Bank", StoryPanelKind.Predict,
    "[Tier S | 97/100] Shape: Notch(270deg) 9x9 | Predict Exits: (0,6), (8,5) | Steps: 30 (Revisited: 7) | Tags: Splitter, DualRotator-CW+CCW, SleeperWakeup, Triangle, SelfCrossing, NonConvex-Notch, Rotated-270deg, InnerCourtyardEdge", false,
    "_ _ _ . . . . . .",
    "_ _ _ . . a/ r . .",
    "_ _ _ . r . r . .",
    "_ _ _ E . . S< a\\ .",
    "_ _ _ . . . a\\ . .",
    ". . . . Ttl \\ a\\ / .",
    ". . Tbl R a/ . / . .",
    ". . / . . Ttl . . .",
    ". . . . . . . . ."),
```

### `#034` — `S97_Route_HShape_034`

- **Asset**: `Assets/Levels/MyPuzzles/Bank/S97_Route_HShape_034.asset` &nbsp;|&nbsp; **Batch**: `#5`
- **Difficulty**: **Tier S (97/100)** (Trace `28.2` + Mechanics `35` + Decision `33.5`)
- **Format**: `Route` &nbsp;|&nbsp; **Shape**: `HShape` (`9x9`)
- **Par**: **`7` taps** (turn `(3,6), (4,6), (7,1)`) &nbsp;|&nbsp; **Target Exit(s)**: `(2,2), (7,0)` &nbsp;|&nbsp; **Search Space**: `1024` arrangements &nbsp;|&nbsp; **Solved Steps**: `25` (`4` revisited)
- **Mechanic Tags**: `DualTarget-Splitter`, `CCW-Rotator`, `SleeperWakeup`, `Triangle`, `SelfCrossing`, `NonConvex-HShape`, `InnerCourtyardEdge`, `UniqueOptimal`

#### Aligned `GridText` Board
```text
. .  . _ _ _ .   E   .
. .  . _ _ _ .   r   .
. \  X _ _ _ .   .   .
. .  . . . . Ttl a/  .
. S^ . . . . Tbr .   .
. .  \ . . . .   .   .
. .  . _ _ _ .   r   .
X /  . _ _ _ .   Tbl .
. .  . _ _ _ .   .   .
```

#### Ready-to-Paste `StoryStarterPanel` C# Snippet
```csharp
new StoryStarterPanel("B034", "Facility Bank", StoryPanelKind.Route,
    "[Tier S | 97/100] Shape: HShape 9x9 | Par: 7 (turn (3,6),(4,6),(7,1)) -> Target: (2,2), (7,0) | Steps: 25 | Tags: DualTarget-Splitter, CCW-Rotator, SleeperWakeup, Triangle, SelfCrossing, NonConvex-HShape, InnerCourtyardEdge, UniqueOptimal", false,
    ". . . _ _ _ . E .",
    ". . . _ _ _ . r .",
    ". \\ X _ _ _ . . .",
    ". . . . . . Ttl a/ .",
    ". S^ . . . . Tbr . .",
    ". . \\ . . . . . .",
    ". . . _ _ _ . r .",
    "X / . _ _ _ . Tbl .",
    ". . . _ _ _ . . ."),
```

### `#066` — `S97_Route_TShape_066`

- **Asset**: `Assets/Levels/MyPuzzles/Bank/S97_Route_TShape_066.asset` &nbsp;|&nbsp; **Batch**: `#9`
- **Difficulty**: **Tier S (97/100)** (Trace `30` + Mechanics `35` + Decision `32.2`)
- **Format**: `Route` &nbsp;|&nbsp; **Shape**: `TShape` (`8x8`) (rotated `270°` CW)
- **Par**: **`6` taps** (turn `(1,2), (2,1), (6,1), (6,2)`) &nbsp;|&nbsp; **Target Exit(s)**: `(1,3), (2,0)` &nbsp;|&nbsp; **Search Space**: `256` arrangements &nbsp;|&nbsp; **Solved Steps**: `28` (`15` revisited)
- **Mechanic Tags**: `DualTarget-Splitter`, `CW-Rotator`, `SleeperWakeup`, `Triangle`, `SelfCrossing`, `NonConvex-TShape`, `Rotated-270deg`, `InnerCourtyardEdge`, `UniqueOptimal`

#### Aligned `GridText` Board
```text
. . .   . _ _ _ _
. . Ttl X _ _ _ _
X / a\  . . . . .
E R Sv  . / . . .
. . .   . . . . .
. . .   . . . . .
. \ Tbr . _ _ _ _
. . .   . _ _ _ _
```

#### Ready-to-Paste `StoryStarterPanel` C# Snippet
```csharp
new StoryStarterPanel("B066", "Facility Bank", StoryPanelKind.Route,
    "[Tier S | 97/100] Shape: TShape(270deg) 8x8 | Par: 6 (turn (1,2),(2,1),(6,1),(6,2)) -> Target: (1,3), (2,0) | Steps: 28 | Tags: DualTarget-Splitter, CW-Rotator, SleeperWakeup, Triangle, SelfCrossing, NonConvex-TShape, Rotated-270deg, InnerCourtyardEdge, UniqueOptimal", false,
    ". . . . _ _ _ _",
    ". . Ttl X _ _ _ _",
    "X / a\\ . . . . .",
    "E R Sv . / . . .",
    ". . . . . . . .",
    ". . . . . . . .",
    ". \\ Tbr . _ _ _ _",
    ". . . . _ _ _ _"),
```

### `#010` — `S95_Branch_Ring_010`

- **Asset**: `Assets/Levels/MyPuzzles/Bank/S95_Branch_Ring_010.asset` &nbsp;|&nbsp; **Batch**: `#2`
- **Difficulty**: **Tier S (95/100)** (Trace `30` + Mechanics `29.8` + Decision `35`)
- **Format**: `Branch` &nbsp;|&nbsp; **Shape**: `Ring` (`8x8`)
- **Min Par**: **`5` taps** &nbsp;|&nbsp; **Reachable Branch Exits**: `(0,6) (8 taps) | (4,5) (7 taps) | (6,0) (6 taps) | (7,6) (5 taps)` &nbsp;|&nbsp; **Search Space**: `8192` arrangements &nbsp;|&nbsp; **Solved Steps**: `35` (`7` revisited)
- **Mechanic Tags**: `CW-Rotator`, `Directional`, `Triangle`, `SelfCrossing`, `NonConvex-Ring`, `InnerCourtyardEdge`, `4-WayBranch`

#### Aligned `GridText` Board
```text
. .   .   . . . X   .
. \   .   . . . Ttr .
. .   Ttr . . . .   .
. Dbl .   _ _ . .   .
. .   .   _ _ X .   .
. .   .   . . \ Dbl .
X Ttl .   . . R /   .
. .   .   . . E X   .
```

#### Ready-to-Paste `StoryStarterPanel` C# Snippet
```csharp
new StoryStarterPanel("B010", "Facility Bank", StoryPanelKind.Branch,
    "[Tier S | 95/100] Shape: Ring 8x8 | Branch MinPar: 5 | Branches: (0,6)@8t, (4,5)@7t, (6,0)@6t, (7,6)@5t | Steps: 35 | Tags: CW-Rotator, Directional, Triangle, SelfCrossing, NonConvex-Ring, InnerCourtyardEdge, 4-WayBranch", false,
    ". . . . . . X .",
    ". \\ . . . . Ttr .",
    ". . Ttr . . . . .",
    ". Dbl . _ _ . . .",
    ". . . _ _ X . .",
    ". . . . . \\ Dbl .",
    "X Ttl . . . R / .",
    ". . . . . E X ."),
```

### `#025` — `S95_Route_Notch_025`

- **Asset**: `Assets/Levels/MyPuzzles/Bank/S95_Route_Notch_025.asset` &nbsp;|&nbsp; **Batch**: `#4`
- **Difficulty**: **Tier S (95/100)** (Trace `30` + Mechanics `35` + Decision `30`)
- **Format**: `Route` &nbsp;|&nbsp; **Shape**: `Notch` (`9x9`) (rotated `180°` CW)
- **Par**: **`5` taps** (turn `(1,2), (2,2), (4,2)`) &nbsp;|&nbsp; **Target Exit(s)**: `(8,7)` &nbsp;|&nbsp; **Search Space**: `1024` arrangements &nbsp;|&nbsp; **Solved Steps**: `38` (`19` revisited)
- **Mechanic Tags**: `CW-Rotator`, `SleeperWakeup`, `Directional`, `Triangle`, `SelfCrossing`, `NonConvex-Notch`, `Rotated-180deg`, `UniqueOptimal`

#### Aligned `GridText` Board
```text
. . .   . . . .  .   .
E . Dbr . . . .  .   .
. . a\  . . R .  Tbr .
. . .   . . . .  .   .
. . Ttl . R . .  Ttl .
. . .   . . . a\ .   .
_ _ _   _ _ . .  .   .
_ _ _   _ _ . .  .   .
_ _ _   _ _ . .  X   .
```

#### Ready-to-Paste `StoryStarterPanel` C# Snippet
```csharp
new StoryStarterPanel("B025", "Facility Bank", StoryPanelKind.Route,
    "[Tier S | 95/100] Shape: Notch(180deg) 9x9 | Par: 5 (turn (1,2),(2,2),(4,2)) -> Target: (8,7) | Steps: 38 | Tags: CW-Rotator, SleeperWakeup, Directional, Triangle, SelfCrossing, NonConvex-Notch, Rotated-180deg, UniqueOptimal", false,
    ". . . . . . . . .",
    "E . Dbr . . . . . .",
    ". . a\\ . . R . Tbr .",
    ". . . . . . . . .",
    ". . Ttl . R . . Ttl .",
    ". . . . . . a\\ . .",
    "_ _ _ _ _ . . . .",
    "_ _ _ _ _ . . . .",
    "_ _ _ _ _ . . X ."),
```

### `#035` — `S95_Route_LShape_035`

- **Asset**: `Assets/Levels/MyPuzzles/Bank/S95_Route_LShape_035.asset` &nbsp;|&nbsp; **Batch**: `#5`
- **Difficulty**: **Tier S (95/100)** (Trace `28.2` + Mechanics `35` + Decision `32.2`)
- **Format**: `Route` &nbsp;|&nbsp; **Shape**: `LShape` (`9x9`) (rotated `180°` CW)
- **Par**: **`9` taps** (turn `(1,6), (2,6), (4,7), (6,7)`) &nbsp;|&nbsp; **Target Exit(s)**: `(1,0)` &nbsp;|&nbsp; **Search Space**: `256` arrangements &nbsp;|&nbsp; **Solved Steps**: `25` (`8` revisited)
- **Mechanic Tags**: `CW-Rotator`, `SleeperWakeup`, `Teleporter`, `Triangle`, `SelfCrossing`, `NonConvex-LShape`, `Rotated-180deg`, `InnerCourtyardEdge`, `UniqueOptimal`

#### Aligned `GridText` Board
```text
. . . . .  . .   .   .
X . . . a\ . Tbl .   .
. . . . .  . Tbr t0  .
. . . . .  . R   .   .
. . . . .  R t0  a/  .
_ _ _ _ .  . .   .   .
_ _ _ _ E  . R   Tbr .
_ _ _ _ .  . .   .   .
_ _ _ _ .  . .   .   .
```

#### Ready-to-Paste `StoryStarterPanel` C# Snippet
```csharp
new StoryStarterPanel("B035", "Facility Bank", StoryPanelKind.Route,
    "[Tier S | 95/100] Shape: LShape(180deg) 9x9 | Par: 9 (turn (1,6),(2,6),(4,7),(6,7)) -> Target: (1,0) | Steps: 25 | Tags: CW-Rotator, SleeperWakeup, Teleporter, Triangle, SelfCrossing, NonConvex-LShape, Rotated-180deg, InnerCourtyardEdge, UniqueOptimal", false,
    ". . . . . . . . .",
    "X . . . a\\ . Tbl . .",
    ". . . . . . Tbr t0 .",
    ". . . . . . R . .",
    ". . . . . R t0 a/ .",
    "_ _ _ _ . . . . .",
    "_ _ _ _ E . R Tbr .",
    "_ _ _ _ . . . . .",
    "_ _ _ _ . . . . ."),
```

### `#041` — `S95_Route_Notch_041`

- **Asset**: `Assets/Levels/MyPuzzles/Bank/S95_Route_Notch_041.asset` &nbsp;|&nbsp; **Batch**: `#6`
- **Difficulty**: **Tier S (95/100)** (Trace `30` + Mechanics `31.9` + Decision `32.8`)
- **Format**: `Route` &nbsp;|&nbsp; **Shape**: `Notch` (`9x9`) (rotated `90°` CW)
- **Par**: **`7` taps** (turn `(1,7), (2,2), (2,6), (7,2)`) &nbsp;|&nbsp; **Target Exit(s)**: `(1,0), (3,7)` &nbsp;|&nbsp; **Search Space**: `512` arrangements &nbsp;|&nbsp; **Solved Steps**: `30` (`10` revisited)
- **Mechanic Tags**: `DualTarget-Splitter`, `CW-Rotator`, `SleeperWakeup`, `Triangle`, `SelfCrossing`, `NonConvex-Notch`, `Rotated-90deg`, `InnerCourtyardEdge`, `UniqueOptimal`

#### Aligned `GridText` Board
```text
. . .   .  .  .  .  .   .
X . .   .  .  R  Sv Ttr .
. . \   .  .  .  a\ .   E
. . .   a\ a/ a\ .  X   .
. . .   .  .  .  _  _   _
. . .   .  .  .  _  _   _
. . .   .  .  .  _  _   _
. R Tbr .  .  .  _  _   _
. . .   .  .  .  _  _   _
```

#### Ready-to-Paste `StoryStarterPanel` C# Snippet
```csharp
new StoryStarterPanel("B041", "Facility Bank", StoryPanelKind.Route,
    "[Tier S | 95/100] Shape: Notch(90deg) 9x9 | Par: 7 (turn (1,7),(2,2),(2,6),(7,2)) -> Target: (1,0), (3,7) | Steps: 30 | Tags: DualTarget-Splitter, CW-Rotator, SleeperWakeup, Triangle, SelfCrossing, NonConvex-Notch, Rotated-90deg, InnerCourtyardEdge, UniqueOptimal", false,
    ". . . . . . . . .",
    "X . . . . R Sv Ttr .",
    ". . \\ . . . a\\ . E",
    ". . . a\\ a/ a\\ . X .",
    ". . . . . . _ _ _",
    ". . . . . . _ _ _",
    ". . . . . . _ _ _",
    ". R Tbr . . . _ _ _",
    ". . . . . . _ _ _"),
```

### `#057` — `S95_Branch_Ring_057`

- **Asset**: `Assets/Levels/MyPuzzles/Bank/S95_Branch_Ring_057.asset` &nbsp;|&nbsp; **Batch**: `#8`
- **Difficulty**: **Tier S (95/100)** (Trace `30` + Mechanics `31.3` + Decision `34`)
- **Format**: `Branch` &nbsp;|&nbsp; **Shape**: `Ring` (`9x9`)
- **Min Par**: **`4` taps** &nbsp;|&nbsp; **Reachable Branch Exits**: `(0,7) (5 taps) | (4,6) (4 taps) | (5,2) (6 taps) | (8,2) (5 taps)` &nbsp;|&nbsp; **Search Space**: `1024` arrangements &nbsp;|&nbsp; **Solved Steps**: `33` (`8` revisited)
- **Mechanic Tags**: `CW-Rotator`, `SleeperWakeup`, `Directional`, `Triangle`, `SelfCrossing`, `NonConvex-Ring`, `InnerCourtyardEdge`, `4-WayBranch`

#### Aligned `GridText` Board
```text
. E   .   . . . . X   .
. .   .   . . . . .   .
. .   .   . . . . .   .
. .   .   _ _ _ . .   .
. Dbr .   _ _ _ X Dtr .
. .   X   _ _ _ . .   .
. a/  Ttr . . . . .   .
. /   .   R . . . Tbl .
. .   X   . . . . .   .
```

#### Ready-to-Paste `StoryStarterPanel` C# Snippet
```csharp
new StoryStarterPanel("B057", "Facility Bank", StoryPanelKind.Branch,
    "[Tier S | 95/100] Shape: Ring 9x9 | Branch MinPar: 4 | Branches: (0,7)@5t, (4,6)@4t, (5,2)@6t, (8,2)@5t | Steps: 33 | Tags: CW-Rotator, SleeperWakeup, Directional, Triangle, SelfCrossing, NonConvex-Ring, InnerCourtyardEdge, 4-WayBranch", false,
    ". E . . . . . X .",
    ". . . . . . . . .",
    ". . . . . . . . .",
    ". . . _ _ _ . . .",
    ". Dbr . _ _ _ X Dtr .",
    ". . X _ _ _ . . .",
    ". a/ Ttr . . . . . .",
    ". / . R . . . Tbl .",
    ". . X . . . . . ."),
```

### `#081` — `S95_Predict_TShape_081`

- **Asset**: `Assets/Levels/MyPuzzles/Bank/S95_Predict_TShape_081.asset` &nbsp;|&nbsp; **Batch**: `#11`
- **Difficulty**: **Tier S (95/100)** (Trace `28.9` + Mechanics `35` + Decision `31.2`)
- **Format**: `Predict` &nbsp;|&nbsp; **Shape**: `TShape` (`9x9`) (rotated `90°` CW)
- **Answer Exit(s)**: `(0,6), (4,8)` &nbsp;|&nbsp; **Beam Steps**: `26` &nbsp;|&nbsp; **Revisited Cells**: `9`
- **Mechanic Tags**: `Splitter`, `DualRotator-CW+CCW`, `SleeperPass`, `Triangle`, `SelfCrossing`, `NonConvex-TShape`, `Rotated-90deg`, `InnerCourtyardEdge`

#### Aligned `GridText` Board
```text
_ _   _   _  _ .  .   .  .
_ _   _   _  _ .  R   R  .
. .   .   E  . .  .   .  .
. .   .   .  R .  r   .  .
. .   /   S^ . .  .   a\ .
. Tbl Tbl .  . r  Ttr .  .
. .   .   .  . a\ .   .  .
_ _   _   _  _ .  .   .  .
_ _   _   _  _ .  .   .  .
```

#### Ready-to-Paste `StoryStarterPanel` C# Snippet
```csharp
new StoryStarterPanel("B081", "Facility Bank", StoryPanelKind.Predict,
    "[Tier S | 95/100] Shape: TShape(90deg) 9x9 | Predict Exits: (0,6), (4,8) | Steps: 26 (Revisited: 9) | Tags: Splitter, DualRotator-CW+CCW, SleeperPass, Triangle, SelfCrossing, NonConvex-TShape, Rotated-90deg, InnerCourtyardEdge", false,
    "_ _ _ _ _ . . . .",
    "_ _ _ _ _ . R R .",
    ". . . E . . . . .",
    ". . . . R . r . .",
    ". . / S^ . . . a\\ .",
    ". Tbl Tbl . . r Ttr . .",
    ". . . . . a\\ . . .",
    "_ _ _ _ _ . . . .",
    "_ _ _ _ _ . . . ."),
```

### `#067` — `S94_Predict_LShape_067`

- **Asset**: `Assets/Levels/MyPuzzles/Bank/S94_Predict_LShape_067.asset` &nbsp;|&nbsp; **Batch**: `#9`
- **Difficulty**: **Tier S (94/100)** (Trace `30` + Mechanics `35` + Decision `29.5`)
- **Format**: `Predict` &nbsp;|&nbsp; **Shape**: `LShape` (`9x9`) (rotated `270°` CW)
- **Answer Exit(s)**: `(1,8), (5,0)` &nbsp;|&nbsp; **Beam Steps**: `29` &nbsp;|&nbsp; **Revisited Cells**: `7`
- **Mechanic Tags**: `Splitter`, `CCW-Rotator`, `SleeperWakeup`, `Directional`, `Triangle`, `SelfCrossing`, `NonConvex-LShape`, `Rotated-270deg`, `InnerCourtyardEdge`

#### Aligned `GridText` Board
```text
_ _   _ _   . . . .   .
_ _   _ _   . . . Ttl .
_ _   _ _   E . . S<  .
_ _   _ _   . . r .   .
. .   . .   . . r r   .
. .   . r   . . . a/  .
. Tbl . Ttl . . . .   .
. .   . Dtl . . . Dbl .
. .   . .   . . . .   .
```

#### Ready-to-Paste `StoryStarterPanel` C# Snippet
```csharp
new StoryStarterPanel("B067", "Facility Bank", StoryPanelKind.Predict,
    "[Tier S | 94/100] Shape: LShape(270deg) 9x9 | Predict Exits: (1,8), (5,0) | Steps: 29 (Revisited: 7) | Tags: Splitter, CCW-Rotator, SleeperWakeup, Directional, Triangle, SelfCrossing, NonConvex-LShape, Rotated-270deg, InnerCourtyardEdge", false,
    "_ _ _ _ . . . . .",
    "_ _ _ _ . . . Ttl .",
    "_ _ _ _ E . . S< .",
    "_ _ _ _ . . r . .",
    ". . . . . . r r .",
    ". . . r . . . a/ .",
    ". Tbl . Ttl . . . . .",
    ". . . Dtl . . . Dbl .",
    ". . . . . . . . ."),
```

### `#073` — `S94_Route_Notch_073`

- **Asset**: `Assets/Levels/MyPuzzles/Bank/S94_Route_Notch_073.asset` &nbsp;|&nbsp; **Batch**: `#10`
- **Difficulty**: **Tier S (94/100)** (Trace `25.6` + Mechanics `35` + Decision `32.8`)
- **Format**: `Route` &nbsp;|&nbsp; **Shape**: `Notch` (`8x8`) (rotated `270°` CW)
- **Par**: **`6` taps** (turn `(1,6), (2,4), (4,5), (4,6)`) &nbsp;|&nbsp; **Target Exit(s)**: `(1,2), (7,5)` &nbsp;|&nbsp; **Search Space**: `512` arrangements &nbsp;|&nbsp; **Solved Steps**: `21` (`7` revisited)
- **Mechanic Tags**: `DualTarget-Splitter`, `CW-Rotator`, `SleeperPass`, `Triangle`, `SelfCrossing`, `NonConvex-Notch`, `Rotated-270deg`, `InnerCourtyardEdge`, `UniqueOptimal`

#### Aligned `GridText` Board
```text
_ _ . .   .  . .   .
_ _ X a/  S> . Ttr .
_ _ . .   \  . R   E
_ _ . .   .  . .   .
. . . .   .  \ Ttr .
. . . Ttr .  . .   .
. . . .   .  . .   .
. . . .   .  X .   .
```

#### Ready-to-Paste `StoryStarterPanel` C# Snippet
```csharp
new StoryStarterPanel("B073", "Facility Bank", StoryPanelKind.Route,
    "[Tier S | 94/100] Shape: Notch(270deg) 8x8 | Par: 6 (turn (1,6),(2,4),(4,5),(4,6)) -> Target: (1,2), (7,5) | Steps: 21 | Tags: DualTarget-Splitter, CW-Rotator, SleeperPass, Triangle, SelfCrossing, NonConvex-Notch, Rotated-270deg, InnerCourtyardEdge, UniqueOptimal", false,
    "_ _ . . . . . .",
    "_ _ X a/ S> . Ttr .",
    "_ _ . . \\ . R E",
    "_ _ . . . . . .",
    ". . . . . \\ Ttr .",
    ". . . Ttr . . . .",
    ". . . . . . . .",
    ". . . . . X . ."),
```

### `#036` — `S93_Predict_UShape_036`

- **Asset**: `Assets/Levels/MyPuzzles/Bank/S93_Predict_UShape_036.asset` &nbsp;|&nbsp; **Batch**: `#5`
- **Difficulty**: **Tier S (93/100)** (Trace `28.2` + Mechanics `35` + Decision `29.5`)
- **Format**: `Predict` &nbsp;|&nbsp; **Shape**: `UShape` (`9x9`) (rotated `270°` CW)
- **Answer Exit(s)**: `(8,2), (7,8)` &nbsp;|&nbsp; **Beam Steps**: `25` &nbsp;|&nbsp; **Revisited Cells**: `7`
- **Mechanic Tags**: `Splitter`, `SleeperWakeup`, `Teleporter`, `Triangle`, `SelfCrossing`, `NonConvex-UShape`, `Rotated-270deg`

#### Aligned `GridText` Board
```text
. . .  . . .   .  .  .
. . .  . . .   .  .  .
. . .  . . Ttl Sv t2 .
_ _ _  _ . t2  a\ .  .
_ _ _  _ . .   a\ t3 .
_ _ _  _ . .   .  R  .
. . .  . . R   .  R  .
. . t3 . . .   .  .  .
. . .  . . .   E  .  .
```

#### Ready-to-Paste `StoryStarterPanel` C# Snippet
```csharp
new StoryStarterPanel("B036", "Facility Bank", StoryPanelKind.Predict,
    "[Tier S | 93/100] Shape: UShape(270deg) 9x9 | Predict Exits: (8,2), (7,8) | Steps: 25 (Revisited: 7) | Tags: Splitter, SleeperWakeup, Teleporter, Triangle, SelfCrossing, NonConvex-UShape, Rotated-270deg", false,
    ". . . . . . . . .",
    ". . . . . . . . .",
    ". . . . . Ttl Sv t2 .",
    "_ _ _ _ . t2 a\\ . .",
    "_ _ _ _ . . a\\ t3 .",
    "_ _ _ _ . . . R .",
    ". . . . . R . R .",
    ". . t3 . . . . . .",
    ". . . . . . E . ."),
```

### `#001` — `S92_Route_Square_001`

- **Asset**: `Assets/Levels/MyPuzzles/Bank/S92_Route_Square_001.asset` &nbsp;|&nbsp; **Batch**: `#1`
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

### `#042` — `S92_Route_TShape_042`

- **Asset**: `Assets/Levels/MyPuzzles/Bank/S92_Route_TShape_042.asset` &nbsp;|&nbsp; **Batch**: `#6`
- **Difficulty**: **Tier S (92/100)** (Trace `28.9` + Mechanics `35` + Decision `27.9`)
- **Format**: `Route` &nbsp;|&nbsp; **Shape**: `TShape` (`8x8`) (rotated `270°` CW)
- **Par**: **`6` taps** (turn `(3,1), (3,2), (3,3)`) &nbsp;|&nbsp; **Target Exit(s)**: `(6,3)` &nbsp;|&nbsp; **Search Space**: `64` arrangements &nbsp;|&nbsp; **Solved Steps**: `26` (`7` revisited)
- **Mechanic Tags**: `CW-Rotator`, `SleeperWakeup`, `Teleporter`, `Triangle`, `SelfCrossing`, `NonConvex-TShape`, `Rotated-270deg`, `InnerCourtyardEdge`

#### Aligned `GridText` Board
```text
. .   .   .  _ _ _ _
. t1  .   .  _ _ _ _
. R   a\  .  . . . .
. Ttr Dbl a\ . . . E
. .   .   .  R . . .
. .   .   .  . . . .
. t1  .   X  _ _ _ _
. .   .   .  _ _ _ _
```

#### Ready-to-Paste `StoryStarterPanel` C# Snippet
```csharp
new StoryStarterPanel("B042", "Facility Bank", StoryPanelKind.Route,
    "[Tier S | 92/100] Shape: TShape(270deg) 8x8 | Par: 6 (turn (3,1),(3,2),(3,3)) -> Target: (6,3) | Steps: 26 | Tags: CW-Rotator, SleeperWakeup, Teleporter, Triangle, SelfCrossing, NonConvex-TShape, Rotated-270deg, InnerCourtyardEdge", false,
    ". . . . _ _ _ _",
    ". t1 . . _ _ _ _",
    ". R a\\ . . . . .",
    ". Ttr Dbl a\\ . . . E",
    ". . . . R . . .",
    ". . . . . . . .",
    ". t1 . X _ _ _ _",
    ". . . . _ _ _ _"),
```

### `#049` — `S92_Predict_TShape_049`

- **Asset**: `Assets/Levels/MyPuzzles/Bank/S92_Predict_TShape_049.asset` &nbsp;|&nbsp; **Batch**: `#7`
- **Difficulty**: **Tier S (92/100)** (Trace `28.2` + Mechanics `35` + Decision `28.7`)
- **Format**: `Predict` &nbsp;|&nbsp; **Shape**: `TShape` (`9x9`) (rotated `180°` CW)
- **Answer Exit(s)**: `(0,3), (6,8)` &nbsp;|&nbsp; **Beam Steps**: `25` &nbsp;|&nbsp; **Revisited Cells**: `4`
- **Mechanic Tags**: `Splitter`, `CW-Rotator`, `SleeperWakeup`, `Teleporter`, `Triangle`, `SelfCrossing`, `NonConvex-TShape`, `Rotated-180deg`

#### Aligned `GridText` Board
```text
_ _   .   .  .   E  . _ _
_ _   .   .  .   .  . _ _
_ _   .   a\ Ttr .  . _ _
_ _   .   .  .   .  . _ _
_ _   .   .  .   .  . _ _
. .   Ttr .  .   .  . . .
. Tbr t2  .  .   S^ . R .
. Tbr a\  t2 .   R  . . .
. .   .   .  .   .  . . .
```

#### Ready-to-Paste `StoryStarterPanel` C# Snippet
```csharp
new StoryStarterPanel("B049", "Facility Bank", StoryPanelKind.Predict,
    "[Tier S | 92/100] Shape: TShape(180deg) 9x9 | Predict Exits: (0,3), (6,8) | Steps: 25 (Revisited: 4) | Tags: Splitter, CW-Rotator, SleeperWakeup, Teleporter, Triangle, SelfCrossing, NonConvex-TShape, Rotated-180deg", false,
    "_ _ . . . E . _ _",
    "_ _ . . . . . _ _",
    "_ _ . a\\ Ttr . . _ _",
    "_ _ . . . . . _ _",
    "_ _ . . . . . _ _",
    ". . Ttr . . . . . .",
    ". Tbr t2 . . S^ . R .",
    ". Tbr a\\ t2 . R . . .",
    ". . . . . . . . ."),
```

### `#058` — `S92_Predict_Notch_058`

- **Asset**: `Assets/Levels/MyPuzzles/Bank/S92_Predict_Notch_058.asset` &nbsp;|&nbsp; **Batch**: `#8`
- **Difficulty**: **Tier S (92/100)** (Trace `27` + Mechanics `33.1` + Decision `32`)
- **Format**: `Predict` &nbsp;|&nbsp; **Shape**: `Notch` (`9x9`) (rotated `270°` CW)
- **Answer Exit(s)**: `(0,4), (0,7)` &nbsp;|&nbsp; **Beam Steps**: `23` &nbsp;|&nbsp; **Revisited Cells**: `5`
- **Mechanic Tags**: `Splitter`, `CCW-Rotator`, `SleeperPass`, `Directional`, `Triangle`, `SelfCrossing`, `NonConvex-Notch`, `Rotated-270deg`

#### Aligned `GridText` Board
```text
_ _ _  .  .   . .  .   .
_ _ _  .  a\  . r  .   .
_ _ _  .  Ttl r Sv Dbr .
_ _ _  .  .   . .  .   .
_ _ _  .  .   r .  .   .
. . .  .  .   . .  .   .
. . .  a\ .   . .  r   .
. . a\ .  .   . .  Tbl .
. . .  .  .   . E  .   .
```

#### Ready-to-Paste `StoryStarterPanel` C# Snippet
```csharp
new StoryStarterPanel("B058", "Facility Bank", StoryPanelKind.Predict,
    "[Tier S | 92/100] Shape: Notch(270deg) 9x9 | Predict Exits: (0,4), (0,7) | Steps: 23 (Revisited: 5) | Tags: Splitter, CCW-Rotator, SleeperPass, Directional, Triangle, SelfCrossing, NonConvex-Notch, Rotated-270deg", false,
    "_ _ _ . . . . . .",
    "_ _ _ . a\\ . r . .",
    "_ _ _ . Ttl r Sv Dbr .",
    "_ _ _ . . . . . .",
    "_ _ _ . . r . . .",
    ". . . . . . . . .",
    ". . . a\\ . . . r .",
    ". . a\\ . . . . Tbl .",
    ". . . . . . E . ."),
```

### `#002` — `S91_Predict_HShape_002`

- **Asset**: `Assets/Levels/MyPuzzles/Bank/S91_Predict_HShape_002.asset` &nbsp;|&nbsp; **Batch**: `#1`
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

### `#082` — `S91_Branch_Cross_082`

- **Asset**: `Assets/Levels/MyPuzzles/Bank/S91_Branch_Cross_082.asset` &nbsp;|&nbsp; **Batch**: `#11`
- **Difficulty**: **Tier S (91/100)** (Trace `24.4` + Mechanics `33.1` + Decision `34`)
- **Format**: `Branch` &nbsp;|&nbsp; **Shape**: `Cross` (`8x8`)
- **Min Par**: **`5` taps** &nbsp;|&nbsp; **Reachable Branch Exits**: `(3,0) (6 taps) | (3,7) (5 taps) | (4,0) (6 taps) | (4,7) (7 taps)` &nbsp;|&nbsp; **Search Space**: `1024` arrangements &nbsp;|&nbsp; **Solved Steps**: `19` (`6` revisited)
- **Mechanic Tags**: `CCW-Rotator`, `SleeperWakeup`, `Directional`, `Triangle`, `SelfCrossing`, `NonConvex-Cross`, `4-WayBranch`

#### Aligned `GridText` Board
```text
_ _ .   E   . .  _ _
_ _ .   Dbr . .  _ _
. . /   a/  . .  . .
X . a/  r   . .  . X
X . Tbl .   . .  . X
. . .   .   . a/ . .
_ _ .   Tbl . .  _ _
_ _ .   .   . .  _ _
```

#### Ready-to-Paste `StoryStarterPanel` C# Snippet
```csharp
new StoryStarterPanel("B082", "Facility Bank", StoryPanelKind.Branch,
    "[Tier S | 91/100] Shape: Cross 8x8 | Branch MinPar: 5 | Branches: (3,0)@6t, (3,7)@5t, (4,0)@6t, (4,7)@7t | Steps: 19 | Tags: CCW-Rotator, SleeperWakeup, Directional, Triangle, SelfCrossing, NonConvex-Cross, 4-WayBranch", false,
    "_ _ . E . . _ _",
    "_ _ . Dbr . . _ _",
    ". . / a/ . . . .",
    "X . a/ r . . . X",
    "X . Tbl . . . . X",
    ". . . . . a/ . .",
    "_ _ . Tbl . . _ _",
    "_ _ . . . . _ _"),
```

### `#050` — `S90_Route_Cross_050`

- **Asset**: `Assets/Levels/MyPuzzles/Bank/S90_Route_Cross_050.asset` &nbsp;|&nbsp; **Batch**: `#7`
- **Difficulty**: **Tier S (90/100)** (Trace `25.9` + Mechanics `31.6` + Decision `32.2`)
- **Format**: `Route` &nbsp;|&nbsp; **Shape**: `Cross` (`9x9`)
- **Par**: **`9` taps** (turn `(2,6), (6,3), (6,6)`) &nbsp;|&nbsp; **Target Exit(s)**: `(2,1), (3,8)` &nbsp;|&nbsp; **Search Space**: `256` arrangements &nbsp;|&nbsp; **Solved Steps**: `26` (`3` revisited)
- **Mechanic Tags**: `DualTarget-Splitter`, `CCW-Rotator`, `Triangle`, `SelfCrossing`, `NonConvex-Cross`, `InnerCourtyardEdge`, `UniqueOptimal`

#### Aligned `GridText` Board
```text
_ _ . .   . E  .   _ _
_ _ . .   r .  .   _ _
. X . .   . .  Tbl . .
. . . \   . .  r   . X
. / . .   . .  .   R .
. . . .   . .  .   . .
. . . Ttl . S^ Tbl . .
_ _ . .   . .  .   _ _
_ _ . .   . .  .   _ _
```

#### Ready-to-Paste `StoryStarterPanel` C# Snippet
```csharp
new StoryStarterPanel("B050", "Facility Bank", StoryPanelKind.Route,
    "[Tier S | 90/100] Shape: Cross 9x9 | Par: 9 (turn (2,6),(6,3),(6,6)) -> Target: (2,1), (3,8) | Steps: 26 | Tags: DualTarget-Splitter, CCW-Rotator, Triangle, SelfCrossing, NonConvex-Cross, InnerCourtyardEdge, UniqueOptimal", false,
    "_ _ . . . E . _ _",
    "_ _ . . r . . _ _",
    ". X . . . . Tbl . .",
    ". . . \\ . . r . X",
    ". / . . . . . R .",
    ". . . . . . . . .",
    ". . . Ttl . S^ Tbl . .",
    "_ _ . . . . . _ _",
    "_ _ . . . . . _ _"),
```

### `#059` — `S90_Route_UShape_059`

- **Asset**: `Assets/Levels/MyPuzzles/Bank/S90_Route_UShape_059.asset` &nbsp;|&nbsp; **Batch**: `#8`
- **Difficulty**: **Tier S (90/100)** (Trace `24.4` + Mechanics `35` + Decision `30.9`)
- **Format**: `Route` &nbsp;|&nbsp; **Shape**: `UShape` (`9x9`) (rotated `90°` CW)
- **Par**: **`7` taps** (turn `(2,2), (2,4), (4,2), (7,2)`) &nbsp;|&nbsp; **Target Exit(s)**: `(3,4), (4,4)` &nbsp;|&nbsp; **Search Space**: `64` arrangements &nbsp;|&nbsp; **Solved Steps**: `19` (`4` revisited)
- **Mechanic Tags**: `DualTarget-Splitter`, `CW-Rotator`, `SleeperWakeup`, `Triangle`, `SelfCrossing`, `NonConvex-UShape`, `Rotated-90deg`, `InnerCourtyardEdge`, `UniqueOptimal`

#### Aligned `GridText` Board
```text
. . .   .  .   . . . .
. . .   .  .   . . . .
. . \   Sv Tbr . . . .
. . .   .  X   _ _ _ _
. . a\  .  X   _ _ _ _
. . .   .  .   _ _ _ _
. . R   .  .   . . . .
. . Ttr .  .   . . . .
. . .   E  .   . . . .
```

#### Ready-to-Paste `StoryStarterPanel` C# Snippet
```csharp
new StoryStarterPanel("B059", "Facility Bank", StoryPanelKind.Route,
    "[Tier S | 90/100] Shape: UShape(90deg) 9x9 | Par: 7 (turn (2,2),(2,4),(4,2),(7,2)) -> Target: (3,4), (4,4) | Steps: 19 | Tags: DualTarget-Splitter, CW-Rotator, SleeperWakeup, Triangle, SelfCrossing, NonConvex-UShape, Rotated-90deg, InnerCourtyardEdge, UniqueOptimal", false,
    ". . . . . . . . .",
    ". . . . . . . . .",
    ". . \\ Sv Tbr . . . .",
    ". . . . X _ _ _ _",
    ". . a\\ . X _ _ _ _",
    ". . . . . _ _ _ _",
    ". . R . . . . . .",
    ". . Ttr . . . . . .",
    ". . . E . . . . ."),
```

### `#003` — `S89_Route_TShape_003`

- **Asset**: `Assets/Levels/MyPuzzles/Bank/S89_Route_TShape_003.asset` &nbsp;|&nbsp; **Batch**: `#1`
- **Difficulty**: **Tier S (89/100)** (Trace `30` + Mechanics `35` + Decision `23.9`)
- **Format**: `Route` &nbsp;|&nbsp; **Shape**: `TShape` (`9x9`) (rotated `180°` CW)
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

- **Asset**: `Assets/Levels/MyPuzzles/Bank/S89_Route_UShape_004.asset` &nbsp;|&nbsp; **Batch**: `#1`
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

### `#017` — `S89_Route_LShape_017`

- **Asset**: `Assets/Levels/MyPuzzles/Bank/S89_Route_LShape_017.asset` &nbsp;|&nbsp; **Batch**: `#3`
- **Difficulty**: **Tier S (89/100)** (Trace `30` + Mechanics `35` + Decision `23.9`)
- **Format**: `Route` &nbsp;|&nbsp; **Shape**: `LShape` (`9x9`) (rotated `270°` CW)
- **Par**: **`4` taps** (turn `(2,7), (7,2), (7,7)`) &nbsp;|&nbsp; **Target Exit(s)**: `(2,4), (4,2)` &nbsp;|&nbsp; **Search Space**: `64` arrangements &nbsp;|&nbsp; **Solved Steps**: `28` (`6` revisited)
- **Mechanic Tags**: `DualTarget-Splitter`, `CCW-Rotator`, `Triangle`, `SelfCrossing`, `NonConvex-LShape`, `Rotated-270deg`, `InnerCourtyardEdge`, `UniqueOptimal`

#### Aligned `GridText` Board
```text
_ _ _  _ . . . .   .
_ _ _  _ . . . .   .
_ _ _  _ X . . Ttl .
_ _ _  _ . . . .   .
. . X  . . . . .   .
. . r  . \ . . r   .
E . S< . . . . .   .
. . \  . . . . Ttr .
. . .  . . . . .   .
```

#### Ready-to-Paste `StoryStarterPanel` C# Snippet
```csharp
new StoryStarterPanel("B017", "Facility Bank", StoryPanelKind.Route,
    "[Tier S | 89/100] Shape: LShape(270deg) 9x9 | Par: 4 (turn (2,7),(7,2),(7,7)) -> Target: (2,4), (4,2) | Steps: 28 | Tags: DualTarget-Splitter, CCW-Rotator, Triangle, SelfCrossing, NonConvex-LShape, Rotated-270deg, InnerCourtyardEdge, UniqueOptimal", false,
    "_ _ _ _ . . . . .",
    "_ _ _ _ . . . . .",
    "_ _ _ _ X . . Ttl .",
    "_ _ _ _ . . . . .",
    ". . X . . . . . .",
    ". . r . \\ . . r .",
    "E . S< . . . . . .",
    ". . \\ . . . . Ttr .",
    ". . . . . . . . ."),
```

### `#074` — `S88_Predict_HShape_074`

- **Asset**: `Assets/Levels/MyPuzzles/Bank/S88_Predict_HShape_074.asset` &nbsp;|&nbsp; **Batch**: `#10`
- **Difficulty**: **Tier S (88/100)** (Trace `24.4` + Mechanics `35` + Decision `28.7`)
- **Format**: `Predict` &nbsp;|&nbsp; **Shape**: `HShape` (`9x9`) (rotated `90°` CW)
- **Answer Exit(s)**: `(2,6), (8,6)` &nbsp;|&nbsp; **Beam Steps**: `19` &nbsp;|&nbsp; **Revisited Cells**: `4`
- **Mechanic Tags**: `Splitter`, `CW-Rotator`, `SleeperWakeup`, `Directional`, `Triangle`, `SelfCrossing`, `NonConvex-HShape`, `Rotated-90deg`, `InnerCourtyardEdge`

#### Aligned `GridText` Board
```text
. .   . . .   . . .   .
. Ttr . . /   . . Dbr .
. .   . . a/  R . .   .
_ _   _ . .   . _ _   _
_ _   _ E S<  . _ _   _
_ _   _ . R   . _ _   _
. .   . R a\  . . .   .
. .   R . Dbr . / .   .
. .   . . .   . . .   .
```

#### Ready-to-Paste `StoryStarterPanel` C# Snippet
```csharp
new StoryStarterPanel("B074", "Facility Bank", StoryPanelKind.Predict,
    "[Tier S | 88/100] Shape: HShape(90deg) 9x9 | Predict Exits: (2,6), (8,6) | Steps: 19 (Revisited: 4) | Tags: Splitter, CW-Rotator, SleeperWakeup, Directional, Triangle, SelfCrossing, NonConvex-HShape, Rotated-90deg, InnerCourtyardEdge", false,
    ". . . . . . . . .",
    ". Ttr . . / . . Dbr .",
    ". . . . a/ R . . .",
    "_ _ _ . . . _ _ _",
    "_ _ _ E S< . _ _ _",
    "_ _ _ . R . _ _ _",
    ". . . R a\\ . . . .",
    ". . R . Dbr . / . .",
    ". . . . . . . . ."),
```

### `#075` — `S88_Branch_LShape_075`

- **Asset**: `Assets/Levels/MyPuzzles/Bank/S88_Branch_LShape_075.asset` &nbsp;|&nbsp; **Batch**: `#10`
- **Difficulty**: **Tier S (88/100)** (Trace `26.3` + Mechanics `28.9` + Decision `32.5`)
- **Format**: `Branch` &nbsp;|&nbsp; **Shape**: `LShape` (`9x9`)
- **Min Par**: **`4` taps** &nbsp;|&nbsp; **Reachable Branch Exits**: `(0,3) (4 taps) | (2,4) (5 taps) | (3,0) (4 taps) | (8,4) (4 taps)` &nbsp;|&nbsp; **Search Space**: `128` arrangements &nbsp;|&nbsp; **Solved Steps**: `22` (`8` revisited)
- **Mechanic Tags**: `CW-Rotator`, `SleeperWakeup`, `Directional`, `Triangle`, `SelfCrossing`, `NonConvex-LShape`, `InnerCourtyardEdge`, `4-WayBranch`

#### Aligned `GridText` Board
```text
. E  . X   .   _ _ _ _
. .  . R   .   _ _ _ _
. a\ . Dbl X   _ _ _ _
X .  . \   .   _ _ _ _
. .  . .   .   . . . .
. R  . .   .   . . . .
. .  . .   .   . . . .
. \  . .   Ttr . . . .
. .  . .   X   . . . .
```

#### Ready-to-Paste `StoryStarterPanel` C# Snippet
```csharp
new StoryStarterPanel("B075", "Facility Bank", StoryPanelKind.Branch,
    "[Tier S | 88/100] Shape: LShape 9x9 | Branch MinPar: 4 | Branches: (0,3)@4t, (2,4)@5t, (3,0)@4t, (8,4)@4t | Steps: 22 | Tags: CW-Rotator, SleeperWakeup, Directional, Triangle, SelfCrossing, NonConvex-LShape, InnerCourtyardEdge, 4-WayBranch", false,
    ". E . X . _ _ _ _",
    ". . . R . _ _ _ _",
    ". a\\ . Dbl X _ _ _ _",
    "X . . \\ . _ _ _ _",
    ". . . . . . . . .",
    ". R . . . . . . .",
    ". . . . . . . . .",
    ". \\ . . Ttr . . . .",
    ". . . . X . . . ."),
```

### `#083` — `S88_Route_LShape_083`

- **Asset**: `Assets/Levels/MyPuzzles/Bank/S88_Route_LShape_083.asset` &nbsp;|&nbsp; **Batch**: `#11`
- **Difficulty**: **Tier S (88/100)** (Trace `28.2` + Mechanics `28.6` + Decision `30.9`)
- **Format**: `Route` &nbsp;|&nbsp; **Shape**: `LShape` (`8x8`) (rotated `270°` CW)
- **Par**: **`6` taps** (turn `(1,5), (1,6), (5,5), (6,1)`) &nbsp;|&nbsp; **Target Exit(s)**: `(2,4)` &nbsp;|&nbsp; **Search Space**: `64` arrangements &nbsp;|&nbsp; **Solved Steps**: `25` (`11` revisited)
- **Mechanic Tags**: `CCW-Rotator`, `SleeperWakeup`, `Teleporter`, `Directional`, `Triangle`, `SelfCrossing`, `NonConvex-LShape`, `Rotated-270deg`, `InnerCourtyardEdge`, `UniqueOptimal`

#### Aligned `GridText` Board
```text
_ _   _ _ . .   .  .
_ _   _ _ . Dbr /  .
_ _   _ _ X .   t1 .
_ _   _ _ . .   .  .
. .   . . . .   .  .
. t1  . r . a\  .  .
. Tbr . . . .   .  .
. .   . . . E   .  .
```

#### Ready-to-Paste `StoryStarterPanel` C# Snippet
```csharp
new StoryStarterPanel("B083", "Facility Bank", StoryPanelKind.Route,
    "[Tier S | 88/100] Shape: LShape(270deg) 8x8 | Par: 6 (turn (1,5),(1,6),(5,5),(6,1)) -> Target: (2,4) | Steps: 25 | Tags: CCW-Rotator, SleeperWakeup, Teleporter, Directional, Triangle, SelfCrossing, NonConvex-LShape, Rotated-270deg, InnerCourtyardEdge, UniqueOptimal", false,
    "_ _ _ _ . . . .",
    "_ _ _ _ . Dbr / .",
    "_ _ _ _ X . t1 .",
    "_ _ _ _ . . . .",
    ". . . . . . . .",
    ". t1 . r . a\\ . .",
    ". Tbr . . . . . .",
    ". . . . . E . ."),
```

### `#026` — `S87_Route_Ring_026`

- **Asset**: `Assets/Levels/MyPuzzles/Bank/S87_Route_Ring_026.asset` &nbsp;|&nbsp; **Batch**: `#4`
- **Difficulty**: **Tier S (87/100)** (Trace `25.6` + Mechanics `35` + Decision `26.5`)
- **Format**: `Route` &nbsp;|&nbsp; **Shape**: `Ring` (`8x8`)
- **Par**: **`4` taps** (turn `(6,2), (6,6)`) &nbsp;|&nbsp; **Target Exit(s)**: `(0,6), (4,2)` &nbsp;|&nbsp; **Search Space**: `1024` arrangements &nbsp;|&nbsp; **Solved Steps**: `21` (`8` revisited)
- **Mechanic Tags**: `DualTarget-Splitter`, `CCW-Rotator`, `SleeperPass`, `Triangle`, `SelfCrossing`, `NonConvex-Ring`, `InnerCourtyardEdge`, `UniqueOptimal`

#### Aligned `GridText` Board
```text
. .   .   . . . X   .
. .   a\  . . . a\  .
. Tbr .   . . . .   .
. .   .   _ _ . S>  E
. .   X   _ _ . .   .
. .   .   . . . .   .
. Ttl Ttr . . r Tbl .
. .   .   . . . .   .
```

#### Ready-to-Paste `StoryStarterPanel` C# Snippet
```csharp
new StoryStarterPanel("B026", "Facility Bank", StoryPanelKind.Route,
    "[Tier S | 87/100] Shape: Ring 8x8 | Par: 4 (turn (6,2),(6,6)) -> Target: (0,6), (4,2) | Steps: 21 | Tags: DualTarget-Splitter, CCW-Rotator, SleeperPass, Triangle, SelfCrossing, NonConvex-Ring, InnerCourtyardEdge, UniqueOptimal", false,
    ". . . . . . X .",
    ". . a\\ . . . a\\ .",
    ". Tbr . . . . . .",
    ". . . _ _ . S> E",
    ". . X _ _ . . .",
    ". . . . . . . .",
    ". Ttl Ttr . . r Tbl .",
    ". . . . . . . ."),
```

### `#060` — `S87_Route_LShape_060`

- **Asset**: `Assets/Levels/MyPuzzles/Bank/S87_Route_LShape_060.asset` &nbsp;|&nbsp; **Batch**: `#8`
- **Difficulty**: **Tier S (87/100)** (Trace `21.8` + Mechanics `33` + Decision `32`)
- **Format**: `Route` &nbsp;|&nbsp; **Shape**: `LShape` (`9x9`) (rotated `90°` CW)
- **Par**: **`7` taps** (turn `(2,2), (2,3), (5,3)`) &nbsp;|&nbsp; **Target Exit(s)**: `(0,2)` &nbsp;|&nbsp; **Search Space**: `8192` arrangements &nbsp;|&nbsp; **Solved Steps**: `15` (`4` revisited)
- **Mechanic Tags**: `DualRotator-CW+CCW`, `Triangle`, `SelfCrossing`, `NonConvex-LShape`, `Rotated-90deg`

#### Aligned `GridText` Board
```text
. . X   .   . .   . .   .
. . r   .   . Tbr . Dtl .
. . Ttr Ttr . .   . .   .
. . a\  R   . .   . Dtl .
. . .   .   . .   . .   .
E . .   Tbl . _   _ _   _
. . .   .   . _   _ _   _
. . .   .   . _   _ _   _
. . .   .   . _   _ _   _
```

#### Ready-to-Paste `StoryStarterPanel` C# Snippet
```csharp
new StoryStarterPanel("B060", "Facility Bank", StoryPanelKind.Route,
    "[Tier S | 87/100] Shape: LShape(90deg) 9x9 | Par: 7 (turn (2,2),(2,3),(5,3)) -> Target: (0,2) | Steps: 15 | Tags: DualRotator-CW+CCW, Triangle, SelfCrossing, NonConvex-LShape, Rotated-90deg", false,
    ". . X . . . . . .",
    ". . r . . Tbr . Dtl .",
    ". . Ttr Ttr . . . . .",
    ". . a\\ R . . . Dtl .",
    ". . . . . . . . .",
    "E . . Tbl . _ _ _ _",
    ". . . . . _ _ _ _",
    ". . . . . _ _ _ _",
    ". . . . . _ _ _ _"),
```

### `#068` — `S87_Route_Ring_068`

- **Asset**: `Assets/Levels/MyPuzzles/Bank/S87_Route_Ring_068.asset` &nbsp;|&nbsp; **Batch**: `#9`
- **Difficulty**: **Tier S (87/100)** (Trace `24.4` + Mechanics `31.4` + Decision `31.6`)
- **Format**: `Route` &nbsp;|&nbsp; **Shape**: `Ring` (`9x9`)
- **Par**: **`6` taps** (turn `(7,1), (7,2), (7,6)`) &nbsp;|&nbsp; **Target Exit(s)**: `(5,2)` &nbsp;|&nbsp; **Search Space**: `128` arrangements &nbsp;|&nbsp; **Solved Steps**: `19` (`4` revisited)
- **Mechanic Tags**: `CCW-Rotator`, `SleeperWakeup`, `Teleporter`, `Directional`, `Triangle`, `SelfCrossing`, `NonConvex-Ring`, `InnerCourtyardEdge`, `UniqueOptimal`

#### Aligned `GridText` Board
```text
. .   .  . . . .   E  .
. .   .  . . . Dbl .  .
. .   r  . . . .   .  .
. .   .  _ _ _ .   .  .
. .   .  _ _ _ .   .  .
. t1  X  _ _ _ .   t1 .
. r   .  . . . .   .  .
. Dtr a\ . . r Tbl .  .
. .   .  . . . .   .  .
```

#### Ready-to-Paste `StoryStarterPanel` C# Snippet
```csharp
new StoryStarterPanel("B068", "Facility Bank", StoryPanelKind.Route,
    "[Tier S | 87/100] Shape: Ring 9x9 | Par: 6 (turn (7,1),(7,2),(7,6)) -> Target: (5,2) | Steps: 19 | Tags: CCW-Rotator, SleeperWakeup, Teleporter, Directional, Triangle, SelfCrossing, NonConvex-Ring, InnerCourtyardEdge, UniqueOptimal", false,
    ". . . . . . . E .",
    ". . . . . . Dbl . .",
    ". . r . . . . . .",
    ". . . _ _ _ . . .",
    ". . . _ _ _ . . .",
    ". t1 X _ _ _ . t1 .",
    ". r . . . . . . .",
    ". Dtr a\\ . . r Tbl . .",
    ". . . . . . . . ."),
```

### `#076` — `S87_Route_Ring_076`

- **Asset**: `Assets/Levels/MyPuzzles/Bank/S87_Route_Ring_076.asset` &nbsp;|&nbsp; **Batch**: `#10`
- **Difficulty**: **Tier S (87/100)** (Trace `30` + Mechanics `28` + Decision `28.7`)
- **Format**: `Route` &nbsp;|&nbsp; **Shape**: `Ring` (`8x8`)
- **Par**: **`5` taps** (turn `(1,1), (1,6), (5,1)`) &nbsp;|&nbsp; **Target Exit(s)**: `(7,6)` &nbsp;|&nbsp; **Search Space**: `256` arrangements &nbsp;|&nbsp; **Solved Steps**: `34` (`18` revisited)
- **Mechanic Tags**: `CW-Rotator`, `SleeperPass`, `Directional`, `Triangle`, `SelfCrossing`, `NonConvex-Ring`, `UniqueOptimal`

#### Aligned `GridText` Board
```text
. .   . . . . .   .
. /   . . . . Ttr .
. .   . . . . .   .
. R   . _ _ . .   .
. .   . _ _ . Dtr .
E Tbl . . . . a/  .
. .   . . . . R   .
. .   . . . . X   .
```

#### Ready-to-Paste `StoryStarterPanel` C# Snippet
```csharp
new StoryStarterPanel("B076", "Facility Bank", StoryPanelKind.Route,
    "[Tier S | 87/100] Shape: Ring 8x8 | Par: 5 (turn (1,1),(1,6),(5,1)) -> Target: (7,6) | Steps: 34 | Tags: CW-Rotator, SleeperPass, Directional, Triangle, SelfCrossing, NonConvex-Ring, UniqueOptimal", false,
    ". . . . . . . .",
    ". / . . . . Ttr .",
    ". . . . . . . .",
    ". R . _ _ . . .",
    ". . . _ _ . Dtr .",
    "E Tbl . . . . a/ .",
    ". . . . . . R .",
    ". . . . . . X ."),
```

### `#005` — `S86_Predict_Cross_005`

- **Asset**: `Assets/Levels/MyPuzzles/Bank/S86_Predict_Cross_005.asset` &nbsp;|&nbsp; **Batch**: `#1`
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

### `#011` — `S85_Predict_LShape_011`

- **Asset**: `Assets/Levels/MyPuzzles/Bank/S85_Predict_LShape_011.asset` &nbsp;|&nbsp; **Batch**: `#2`
- **Difficulty**: **Tier S (85/100)** (Trace `30` + Mechanics `35` + Decision `20`)
- **Format**: `Predict` &nbsp;|&nbsp; **Shape**: `LShape` (`9x9`) (rotated `270°` CW)
- **Answer Exit(s)**: `(8,7)` &nbsp;|&nbsp; **Beam Steps**: `36` &nbsp;|&nbsp; **Revisited Cells**: `9`
- **Mechanic Tags**: `SingleBeam-Labyrinth`, `DualRotator-CW+CCW`, `SleeperWakeup`, `Teleporter`, `Triangle`, `SelfCrossing`, `NonConvex-LShape`, `Rotated-270deg`

#### Aligned `GridText` Board
```text
_ _   _ _ .  .  .   . .
_ _   _ _ .  .  a/  . .
_ _   _ _ .  t0 Ttl . .
_ _   _ _ .  R  .   . .
. .   . . r  .  .   . .
. Ttl r . \  a\ R   / .
. .   . . .  .  a/  r .
. .   . . t0 .  .   r .
. .   . . .  E  .   . .
```

#### Ready-to-Paste `StoryStarterPanel` C# Snippet
```csharp
new StoryStarterPanel("B011", "Facility Bank", StoryPanelKind.Predict,
    "[Tier S | 85/100] Shape: LShape(270deg) 9x9 | Predict Exits: (8,7) | Steps: 36 (Revisited: 9) | Tags: SingleBeam-Labyrinth, DualRotator-CW+CCW, SleeperWakeup, Teleporter, Triangle, SelfCrossing, NonConvex-LShape, Rotated-270deg", false,
    "_ _ _ _ . . . . .",
    "_ _ _ _ . . a/ . .",
    "_ _ _ _ . t0 Ttl . .",
    "_ _ _ _ . R . . .",
    ". . . . r . . . .",
    ". Ttl r . \\ a\\ R / .",
    ". . . . . . a/ r .",
    ". . . . t0 . . r .",
    ". . . . . E . . ."),
```

### `#012` — `S85_Route_UShape_012`

- **Asset**: `Assets/Levels/MyPuzzles/Bank/S85_Route_UShape_012.asset` &nbsp;|&nbsp; **Batch**: `#2`
- **Difficulty**: **Tier S (85/100)** (Trace `19.4` + Mechanics `35` + Decision `30.9`)
- **Format**: `Route` &nbsp;|&nbsp; **Shape**: `UShape` (`8x8`) (rotated `270°` CW)
- **Par**: **`6` taps** (turn `(1,3), (1,5), (2,4), (5,5)`) &nbsp;|&nbsp; **Target Exit(s)**: `(2,3), (5,3)` &nbsp;|&nbsp; **Search Space**: `64` arrangements &nbsp;|&nbsp; **Solved Steps**: `16` (`3` revisited)
- **Mechanic Tags**: `DualTarget-Splitter`, `CCW-Rotator`, `Triangle`, `SelfCrossing`, `NonConvex-UShape`, `Rotated-270deg`, `InnerCourtyardEdge`, `UniqueOptimal`

#### Aligned `GridText` Board
```text
. . . .   E .   . .
. . . Tbl r Tbl . .
. . . X   \ S^  . .
_ _ _ _   . .   . .
_ _ _ _   . .   . .
. . . X   . \   . .
. . . .   . .   . .
. . . .   . .   . .
```

#### Ready-to-Paste `StoryStarterPanel` C# Snippet
```csharp
new StoryStarterPanel("B012", "Facility Bank", StoryPanelKind.Route,
    "[Tier S | 85/100] Shape: UShape(270deg) 8x8 | Par: 6 (turn (1,3),(1,5),(2,4),(5,5)) -> Target: (2,3), (5,3) | Steps: 16 | Tags: DualTarget-Splitter, CCW-Rotator, Triangle, SelfCrossing, NonConvex-UShape, Rotated-270deg, InnerCourtyardEdge, UniqueOptimal", false,
    ". . . . E . . .",
    ". . . Tbl r Tbl . .",
    ". . . X \\ S^ . .",
    "_ _ _ _ . . . .",
    "_ _ _ _ . . . .",
    ". . . X . \\ . .",
    ". . . . . . . .",
    ". . . . . . . ."),
```

### `#018` — `S85_Predict_Ring_018`

- **Asset**: `Assets/Levels/MyPuzzles/Bank/S85_Predict_Ring_018.asset` &nbsp;|&nbsp; **Batch**: `#3`
- **Difficulty**: **Tier S (85/100)** (Trace `24.4` + Mechanics `30.7` + Decision `29.5`)
- **Format**: `Predict` &nbsp;|&nbsp; **Shape**: `Ring` (`9x9`)
- **Answer Exit(s)**: `(1,0), (3,6)` &nbsp;|&nbsp; **Beam Steps**: `19` &nbsp;|&nbsp; **Revisited Cells**: `4`
- **Mechanic Tags**: `Splitter`, `CCW-Rotator`, `SleeperWakeup`, `Triangle`, `SelfCrossing`, `NonConvex-Ring`, `InnerCourtyardEdge`

#### Aligned `GridText` Board
```text
. .   . . . E  . .   .
. r   . . . S^ . \   .
. Ttl . . . .  . .   .
. .   . _ _ _  . a/  .
. .   . _ _ _  . .   .
. r   . _ _ _  . .   .
. .   . . . .  . .   .
. .   . . R .  . Tbr .
. .   . . . .  . .   .
```

#### Ready-to-Paste `StoryStarterPanel` C# Snippet
```csharp
new StoryStarterPanel("B018", "Facility Bank", StoryPanelKind.Predict,
    "[Tier S | 85/100] Shape: Ring 9x9 | Predict Exits: (1,0), (3,6) | Steps: 19 (Revisited: 4) | Tags: Splitter, CCW-Rotator, SleeperWakeup, Triangle, SelfCrossing, NonConvex-Ring, InnerCourtyardEdge", false,
    ". . . . . E . . .",
    ". r . . . S^ . \\ .",
    ". Ttl . . . . . . .",
    ". . . _ _ _ . a/ .",
    ". . . _ _ _ . . .",
    ". r . _ _ _ . . .",
    ". . . . . . . . .",
    ". . . . R . . Tbr .",
    ". . . . . . . . ."),
```

### `#027` — `S85_Branch_UShape_027`

- **Asset**: `Assets/Levels/MyPuzzles/Bank/S85_Branch_UShape_027.asset` &nbsp;|&nbsp; **Batch**: `#4`
- **Difficulty**: **Tier S (85/100)** (Trace `24.4` + Mechanics `26.5` + Decision `34`)
- **Format**: `Branch` &nbsp;|&nbsp; **Shape**: `UShape` (`8x8`) (rotated `90°` CW)
- **Min Par**: **`3` taps** &nbsp;|&nbsp; **Reachable Branch Exits**: `(0,5) (6 taps) | (1,7) (3 taps) | (2,5) (5 taps) | (5,4) (3 taps)` &nbsp;|&nbsp; **Search Space**: `1024` arrangements &nbsp;|&nbsp; **Solved Steps**: `19` (`6` revisited)
- **Mechanic Tags**: `CW-Rotator`, `Directional`, `Triangle`, `SelfCrossing`, `NonConvex-UShape`, `Rotated-90deg`, `InnerCourtyardEdge`, `4-WayBranch`

#### Aligned `GridText` Board
```text
. .   .   . . X   . .
. Ttl .   . . Dtl . X
. R   R   . . X   . .
. /   Ttl . _ _   _ _
. .   .   . _ _   _ _
. Ttr .   . X .   . .
. .   .   / . .   . .
. .   E   . . .   . .
```

#### Ready-to-Paste `StoryStarterPanel` C# Snippet
```csharp
new StoryStarterPanel("B027", "Facility Bank", StoryPanelKind.Branch,
    "[Tier S | 85/100] Shape: UShape(90deg) 8x8 | Branch MinPar: 3 | Branches: (0,5)@6t, (1,7)@3t, (2,5)@5t, (5,4)@3t | Steps: 19 | Tags: CW-Rotator, Directional, Triangle, SelfCrossing, NonConvex-UShape, Rotated-90deg, InnerCourtyardEdge, 4-WayBranch", false,
    ". . . . . X . .",
    ". Ttl . . . Dtl . X",
    ". R R . . X . .",
    ". / Ttl . _ _ _ _",
    ". . . . _ _ _ _",
    ". Ttr . . X . . .",
    ". . . / . . . .",
    ". . E . . . . ."),
```

### `#013` — `S84_Route_TShape_013`

- **Asset**: `Assets/Levels/MyPuzzles/Bank/S84_Route_TShape_013.asset` &nbsp;|&nbsp; **Batch**: `#2`
- **Difficulty**: **Tier S (84/100)** (Trace `29.6` + Mechanics `26.8` + Decision `28`)
- **Format**: `Route` &nbsp;|&nbsp; **Shape**: `TShape` (`8x8`) (rotated `180°` CW)
- **Par**: **`5` taps** (turn `(4,2), (4,5), (6,4), (6,5)`) &nbsp;|&nbsp; **Target Exit(s)**: `(0,4)` &nbsp;|&nbsp; **Search Space**: `128` arrangements &nbsp;|&nbsp; **Solved Steps**: `27` (`7` revisited)
- **Mechanic Tags**: `CCW-Rotator`, `SleeperPass`, `Triangle`, `SelfCrossing`, `NonConvex-TShape`, `Rotated-180deg`, `UniqueOptimal`

#### Aligned `GridText` Board
```text
_ _ .   . X   . _ _
_ _ .   . .   . _ _
_ _ .   . r   . _ _
_ _ .   . a\  . _ _
. . Tbr . .   / . .
. . .   . .   r . .
. . .   . Ttr / . .
. . E   . .   . . .
```

#### Ready-to-Paste `StoryStarterPanel` C# Snippet
```csharp
new StoryStarterPanel("B013", "Facility Bank", StoryPanelKind.Route,
    "[Tier S | 84/100] Shape: TShape(180deg) 8x8 | Par: 5 (turn (4,2),(4,5),(6,4),(6,5)) -> Target: (0,4) | Steps: 27 | Tags: CCW-Rotator, SleeperPass, Triangle, SelfCrossing, NonConvex-TShape, Rotated-180deg, UniqueOptimal", false,
    "_ _ . . X . _ _",
    "_ _ . . . . _ _",
    "_ _ . . r . _ _",
    "_ _ . . a\\ . _ _",
    ". . Tbr . . / . .",
    ". . . . . r . .",
    ". . . . Ttr / . .",
    ". . E . . . . ."),
```

### `#051` — `S84_Route_HShape_051`

- **Asset**: `Assets/Levels/MyPuzzles/Bank/S84_Route_HShape_051.asset` &nbsp;|&nbsp; **Batch**: `#7`
- **Difficulty**: **Tier S (84/100)** (Trace `25.6` + Mechanics `25.3` + Decision `32.8`)
- **Format**: `Route` &nbsp;|&nbsp; **Shape**: `HShape` (`8x8`) (rotated `90°` CW)
- **Par**: **`7` taps** (turn `(5,2), (5,3), (5,4), (6,2), (6,4)`) &nbsp;|&nbsp; **Target Exit(s)**: `(0,3)` &nbsp;|&nbsp; **Search Space**: `512` arrangements &nbsp;|&nbsp; **Solved Steps**: `21` (`6` revisited)
- **Mechanic Tags**: `CCW-Rotator`, `SleeperWakeup`, `Directional`, `Triangle`, `SelfCrossing`, `NonConvex-HShape`, `Rotated-90deg`, `UniqueOptimal`

#### Aligned `GridText` Board
```text
. . .   X  E   .   . .
. . .   .  r   Dbr . .
. . .   .  .   .   . .
_ _ .   .  .   .   _ _
_ _ .   .  .   .   _ _
. . /   a/ a\  r   . .
. . Tbl .  Dtl .   r .
. . .   .  .   .   . .
```

#### Ready-to-Paste `StoryStarterPanel` C# Snippet
```csharp
new StoryStarterPanel("B051", "Facility Bank", StoryPanelKind.Route,
    "[Tier S | 84/100] Shape: HShape(90deg) 8x8 | Par: 7 (turn (5,2),(5,3),(5,4),(6,2),(6,4)) -> Target: (0,3) | Steps: 21 | Tags: CCW-Rotator, SleeperWakeup, Directional, Triangle, SelfCrossing, NonConvex-HShape, Rotated-90deg, UniqueOptimal", false,
    ". . . X E . . .",
    ". . . . r Dbr . .",
    ". . . . . . . .",
    "_ _ . . . . _ _",
    "_ _ . . . . _ _",
    ". . / a/ a\\ r . .",
    ". . Tbl . Dtl . r .",
    ". . . . . . . ."),
```

### `#006` — `S83_Predict_Ring_006`

- **Asset**: `Assets/Levels/MyPuzzles/Bank/S83_Predict_Ring_006.asset` &nbsp;|&nbsp; **Batch**: `#1`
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

### `#014` — `S83_Branch_HShape_014`

- **Asset**: `Assets/Levels/MyPuzzles/Bank/S83_Branch_HShape_014.asset` &nbsp;|&nbsp; **Batch**: `#2`
- **Difficulty**: **Tier S (83/100)** (Trace `20.5` + Mechanics `29.8` + Decision `32.4`)
- **Format**: `Branch` &nbsp;|&nbsp; **Shape**: `HShape` (`7x7`) (rotated `90°` CW)
- **Min Par**: **`3` taps** &nbsp;|&nbsp; **Reachable Branch Exits**: `(3,4) (4 taps) | (4,1) (4 taps) | (6,3) (4 taps) | (6,4) (3 taps)` &nbsp;|&nbsp; **Search Space**: `128` arrangements &nbsp;|&nbsp; **Solved Steps**: `13` (`4` revisited)
- **Mechanic Tags**: `CCW-Rotator`, `Triangle`, `SelfCrossing`, `NonConvex-HShape`, `Rotated-90deg`, `InnerCourtyardEdge`, `4-WayBranch`

#### Aligned `GridText` Board
```text
. . . .   . .   .
. . . .   . .   .
. . . .   . .   .
_ _ . .   X _   _
. X r Tbl / .   .
. \ . /   r Tbr .
. . . X   X E   .
```

#### Ready-to-Paste `StoryStarterPanel` C# Snippet
```csharp
new StoryStarterPanel("B014", "Facility Bank", StoryPanelKind.Branch,
    "[Tier S | 83/100] Shape: HShape(90deg) 7x7 | Branch MinPar: 3 | Branches: (3,4)@4t, (4,1)@4t, (6,3)@4t, (6,4)@3t | Steps: 13 | Tags: CCW-Rotator, Triangle, SelfCrossing, NonConvex-HShape, Rotated-90deg, InnerCourtyardEdge, 4-WayBranch", false,
    ". . . . . . .",
    ". . . . . . .",
    ". . . . . . .",
    "_ _ . . X _ _",
    ". X r Tbl / . .",
    ". \\ . / r Tbr .",
    ". . . X X E ."),
```

### `#043` — `S83_Predict_Ring_043`

- **Asset**: `Assets/Levels/MyPuzzles/Bank/S83_Predict_Ring_043.asset` &nbsp;|&nbsp; **Batch**: `#6`
- **Difficulty**: **Tier S (83/100)** (Trace `18.1` + Mechanics `35` + Decision `29.5`)
- **Format**: `Predict` &nbsp;|&nbsp; **Shape**: `Ring` (`8x8`)
- **Answer Exit(s)**: `(2,4), (7,6)` &nbsp;|&nbsp; **Beam Steps**: `14` &nbsp;|&nbsp; **Revisited Cells**: `3`
- **Mechanic Tags**: `Splitter`, `CW-Rotator`, `SleeperPass`, `Triangle`, `SelfCrossing`, `NonConvex-Ring`, `InnerCourtyardEdge`

#### Aligned `GridText` Board
```text
. .   . . .   .   .   .
. Ttl . . Ttr R   Ttr .
. .   . . .   .   S>  E
. .   . _ _   .   a/  .
. .   . _ _   .   .   .
. .   . . .   .   .   .
. .   . R .   Dtl Dbr .
. .   . . .   .   .   .
```

#### Ready-to-Paste `StoryStarterPanel` C# Snippet
```csharp
new StoryStarterPanel("B043", "Facility Bank", StoryPanelKind.Predict,
    "[Tier S | 83/100] Shape: Ring 8x8 | Predict Exits: (2,4), (7,6) | Steps: 14 (Revisited: 3) | Tags: Splitter, CW-Rotator, SleeperPass, Triangle, SelfCrossing, NonConvex-Ring, InnerCourtyardEdge", false,
    ". . . . . . . .",
    ". Ttl . . Ttr R Ttr .",
    ". . . . . . S> E",
    ". . . _ _ . a/ .",
    ". . . _ _ . . .",
    ". . . . . . . .",
    ". . . R . Dtl Dbr .",
    ". . . . . . . ."),
```

### `#007` — `S82_Branch_Notch_007`

- **Asset**: `Assets/Levels/MyPuzzles/Bank/S82_Branch_Notch_007.asset` &nbsp;|&nbsp; **Batch**: `#1`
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

### `#019` — `S82_Route_Cross_019`

- **Asset**: `Assets/Levels/MyPuzzles/Bank/S82_Route_Cross_019.asset` &nbsp;|&nbsp; **Batch**: `#3`
- **Difficulty**: **Tier S (82/100)** (Trace `15.8` + Mechanics `35` + Decision `31.6`)
- **Format**: `Route` &nbsp;|&nbsp; **Shape**: `Cross` (`8x8`)
- **Par**: **`7` taps** (turn `(2,3), (4,3), (4,5)`) &nbsp;|&nbsp; **Target Exit(s)**: `(1,5), (2,6)` &nbsp;|&nbsp; **Search Space**: `128` arrangements &nbsp;|&nbsp; **Solved Steps**: `15` (`2` revisited)
- **Mechanic Tags**: `DualTarget-Splitter`, `CW-Rotator`, `Directional`, `Triangle`, `SelfCrossing`, `NonConvex-Cross`, `InnerCourtyardEdge`, `UniqueOptimal`

#### Aligned `GridText` Board
```text
_ _ . .   . .   _ _
_ _ . .   | X   _ _
. . . Ttl R R   X .
E . . .   . S<  . .
. . . Dtl . Dbl . .
. . . .   . .   . .
_ _ . .   . .   _ _
_ _ . .   . .   _ _
```

#### Ready-to-Paste `StoryStarterPanel` C# Snippet
```csharp
new StoryStarterPanel("B019", "Facility Bank", StoryPanelKind.Route,
    "[Tier S | 82/100] Shape: Cross 8x8 | Par: 7 (turn (2,3),(4,3),(4,5)) -> Target: (1,5), (2,6) | Steps: 15 | Tags: DualTarget-Splitter, CW-Rotator, Directional, Triangle, SelfCrossing, NonConvex-Cross, InnerCourtyardEdge, UniqueOptimal", false,
    "_ _ . . . . _ _",
    "_ _ . . | X _ _",
    ". . . Ttl R R X .",
    "E . . . . S< . .",
    ". . . Dtl . Dbl . .",
    ". . . . . . . .",
    "_ _ . . . . _ _",
    "_ _ . . . . _ _"),
```

### `#044` — `S82_Branch_LShape_044`

- **Asset**: `Assets/Levels/MyPuzzles/Bank/S82_Branch_LShape_044.asset` &nbsp;|&nbsp; **Batch**: `#6`
- **Difficulty**: **Tier S (82/100)** (Trace `26.3` + Mechanics `22.9` + Decision `32.5`)
- **Format**: `Branch` &nbsp;|&nbsp; **Shape**: `LShape` (`9x9`) (rotated `270°` CW)
- **Min Par**: **`4` taps** &nbsp;|&nbsp; **Reachable Branch Exits**: `(0,7) (4 taps) | (4,3) (6 taps) | (4,8) (5 taps) | (8,7) (5 taps)` &nbsp;|&nbsp; **Search Space**: `128` arrangements &nbsp;|&nbsp; **Solved Steps**: `22` (`4` revisited)
- **Mechanic Tags**: `CW-Rotator`, `Directional`, `Triangle`, `SelfCrossing`, `NonConvex-LShape`, `Rotated-270deg`, `InnerCourtyardEdge`, `4-WayBranch`

#### Aligned `GridText` Board
```text
_ _ _ _ .   . .   X .
_ _ _ _ .   . .   . .
_ _ _ _ .   . .   . .
_ _ _ _ .   . .   . .
. . . X Ttr . .   . X
E . . . R   . \   . .
. . . . \   . Dbl \ .
. . . . .   . .   . .
. . . . .   . .   X .
```

#### Ready-to-Paste `StoryStarterPanel` C# Snippet
```csharp
new StoryStarterPanel("B044", "Facility Bank", StoryPanelKind.Branch,
    "[Tier S | 82/100] Shape: LShape(270deg) 9x9 | Branch MinPar: 4 | Branches: (0,7)@4t, (4,3)@6t, (4,8)@5t, (8,7)@5t | Steps: 22 | Tags: CW-Rotator, Directional, Triangle, SelfCrossing, NonConvex-LShape, Rotated-270deg, InnerCourtyardEdge, 4-WayBranch", false,
    "_ _ _ _ . . . X .",
    "_ _ _ _ . . . . .",
    "_ _ _ _ . . . . .",
    "_ _ _ _ . . . . .",
    ". . . X Ttr . . . X",
    "E . . . R . \\ . .",
    ". . . . \\ . Dbl \\ .",
    ". . . . . . . . .",
    ". . . . . . . X ."),
```

### `#084` — `S82_Route_UShape_084`

- **Asset**: `Assets/Levels/MyPuzzles/Bank/S82_Route_UShape_084.asset` &nbsp;|&nbsp; **Batch**: `#11`
- **Difficulty**: **Tier S (82/100)** (Trace `26.3` + Mechanics `31.3` + Decision `24.6`)
- **Format**: `Route` &nbsp;|&nbsp; **Shape**: `UShape` (`8x8`) (rotated `180°` CW)
- **Par**: **`4` taps** (turn `(1,1), (1,6), (2,5), (2,6)`) &nbsp;|&nbsp; **Target Exit(s)**: `(0,6), (7,1)` &nbsp;|&nbsp; **Search Space**: `128` arrangements &nbsp;|&nbsp; **Solved Steps**: `22` (`4` revisited)
- **Mechanic Tags**: `DualTarget-Splitter`, `CCW-Rotator`, `SleeperWakeup`, `Triangle`, `SelfCrossing`, `NonConvex-UShape`, `Rotated-180deg`, `UniqueOptimal`

#### Aligned `GridText` Board
```text
. . .  . . .  X   .
. / .  . . S< Tbr .
E . .  r . a\ Tbr .
. . a\ . . .  r   .
. . .  _ _ .  .   .
. . .  _ _ .  .   .
. . .  _ _ .  .   .
. X .  _ _ .  .   .
```

#### Ready-to-Paste `StoryStarterPanel` C# Snippet
```csharp
new StoryStarterPanel("B084", "Facility Bank", StoryPanelKind.Route,
    "[Tier S | 82/100] Shape: UShape(180deg) 8x8 | Par: 4 (turn (1,1),(1,6),(2,5),(2,6)) -> Target: (0,6), (7,1) | Steps: 22 | Tags: DualTarget-Splitter, CCW-Rotator, SleeperWakeup, Triangle, SelfCrossing, NonConvex-UShape, Rotated-180deg, UniqueOptimal", false,
    ". . . . . . X .",
    ". / . . . S< Tbr .",
    "E . . r . a\\ Tbr .",
    ". . a\\ . . . r .",
    ". . . _ _ . . .",
    ". . . _ _ . . .",
    ". . . _ _ . . .",
    ". X . _ _ . . ."),
```

### `#008` — `S81_Branch_LShape_008`

- **Asset**: `Assets/Levels/MyPuzzles/Bank/S81_Branch_LShape_008.asset` &nbsp;|&nbsp; **Batch**: `#1`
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

### `#020` — `S81_Branch_TShape_020`

- **Asset**: `Assets/Levels/MyPuzzles/Bank/S81_Branch_TShape_020.asset` &nbsp;|&nbsp; **Batch**: `#3`
- **Difficulty**: **Tier S (81/100)** (Trace `25` + Mechanics `26.1` + Decision `29.5`)
- **Format**: `Branch` &nbsp;|&nbsp; **Shape**: `TShape` (`8x8`) (rotated `90°` CW)
- **Min Par**: **`3` taps** &nbsp;|&nbsp; **Reachable Branch Exits**: `(2,3) (5 taps) | (2,7) (4 taps) | (4,7) (3 taps)` &nbsp;|&nbsp; **Search Space**: `128` arrangements &nbsp;|&nbsp; **Solved Steps**: `20` (`7` revisited)
- **Mechanic Tags**: `CW-Rotator`, `SleeperWakeup`, `Teleporter`, `Triangle`, `SelfCrossing`, `NonConvex-TShape`, `Rotated-90deg`, `InnerCourtyardEdge`, `3-WayBranch`

#### Aligned `GridText` Board
```text
_ _  _ _  .   E  . .
_ _  _ _  .   .  . .
. .  . X  Tbr .  . X
. .  . t1 .   .  . .
. a\ . /  Ttr a\ R X
. .  . .  .   .  R .
_ _  _ _  .   t1 . .
_ _  _ _  .   .  . .
```

#### Ready-to-Paste `StoryStarterPanel` C# Snippet
```csharp
new StoryStarterPanel("B020", "Facility Bank", StoryPanelKind.Branch,
    "[Tier S | 81/100] Shape: TShape(90deg) 8x8 | Branch MinPar: 3 | Branches: (2,3)@5t, (2,7)@4t, (4,7)@3t | Steps: 20 | Tags: CW-Rotator, SleeperWakeup, Teleporter, Triangle, SelfCrossing, NonConvex-TShape, Rotated-90deg, InnerCourtyardEdge, 3-WayBranch", false,
    "_ _ _ _ . E . .",
    "_ _ _ _ . . . .",
    ". . . X Tbr . . X",
    ". . . t1 . . . .",
    ". a\\ . / Ttr a\\ R X",
    ". . . . . . R .",
    "_ _ _ _ . t1 . .",
    "_ _ _ _ . . . ."),
```

### `#028` — `S80_Predict_TShape_028`

- **Asset**: `Assets/Levels/MyPuzzles/Bank/S80_Predict_TShape_028.asset` &nbsp;|&nbsp; **Batch**: `#4`
- **Difficulty**: **Tier S (80/100)** (Trace `23` + Mechanics `35` + Decision `22.1`)
- **Format**: `Predict` &nbsp;|&nbsp; **Shape**: `TShape` (`8x8`) (rotated `270°` CW)
- **Answer Exit(s)**: `(0,2), (7,1)` &nbsp;|&nbsp; **Beam Steps**: `17` &nbsp;|&nbsp; **Revisited Cells**: `4`
- **Mechanic Tags**: `Splitter`, `DualRotator-CW+CCW`, `SleeperWakeup`, `Triangle`, `SelfCrossing`, `NonConvex-TShape`, `Rotated-270deg`

#### Aligned `GridText` Board
```text
. E   .   . _ _ _ _
. .   r   . _ _ _ _
. a/  S>  . . . . .
. .   .   . . R . .
. R   .   . . . . .
. Tbl Ttr . . . . .
. .   .   . _ _ _ _
. .   .   . _ _ _ _
```

#### Ready-to-Paste `StoryStarterPanel` C# Snippet
```csharp
new StoryStarterPanel("B028", "Facility Bank", StoryPanelKind.Predict,
    "[Tier S | 80/100] Shape: TShape(270deg) 8x8 | Predict Exits: (0,2), (7,1) | Steps: 17 (Revisited: 4) | Tags: Splitter, DualRotator-CW+CCW, SleeperWakeup, Triangle, SelfCrossing, NonConvex-TShape, Rotated-270deg", false,
    ". E . . _ _ _ _",
    ". . r . _ _ _ _",
    ". a/ S> . . . . .",
    ". . . . . R . .",
    ". R . . . . . .",
    ". Tbl Ttr . . . . .",
    ". . . . _ _ _ _",
    ". . . . _ _ _ _"),
```

### `#052` — `S80_Branch_UShape_052`

- **Asset**: `Assets/Levels/MyPuzzles/Bank/S80_Branch_UShape_052.asset` &nbsp;|&nbsp; **Batch**: `#7`
- **Difficulty**: **Tier S (80/100)** (Trace `25` + Mechanics `23.4` + Decision `32`)
- **Format**: `Branch` &nbsp;|&nbsp; **Shape**: `UShape` (`8x8`) (rotated `270°` CW)
- **Min Par**: **`2` taps** &nbsp;|&nbsp; **Reachable Branch Exits**: `(1,0) (2 taps) | (4,4) (6 taps) | (4,7) (5 taps) | (7,6) (4 taps)` &nbsp;|&nbsp; **Search Space**: `64` arrangements &nbsp;|&nbsp; **Solved Steps**: `20` (`8` revisited)
- **Mechanic Tags**: `CCW-Rotator`, `Teleporter`, `Directional`, `Triangle`, `SelfCrossing`, `NonConvex-UShape`, `Rotated-270deg`, `InnerCourtyardEdge`, `4-WayBranch`

#### Aligned `GridText` Board
```text
. .   .  . . . .   .
X Dbr .  . . . t0  .
. E   .  . \ . .   .
_ _   _  _ . . .   .
_ _   _  _ X . \   X
. .   .  . . . .   .
. .   t0 . . r Ttl .
. .   .  . . . X   .
```

#### Ready-to-Paste `StoryStarterPanel` C# Snippet
```csharp
new StoryStarterPanel("B052", "Facility Bank", StoryPanelKind.Branch,
    "[Tier S | 80/100] Shape: UShape(270deg) 8x8 | Branch MinPar: 2 | Branches: (1,0)@2t, (4,4)@6t, (4,7)@5t, (7,6)@4t | Steps: 20 | Tags: CCW-Rotator, Teleporter, Directional, Triangle, SelfCrossing, NonConvex-UShape, Rotated-270deg, InnerCourtyardEdge, 4-WayBranch", false,
    ". . . . . . . .",
    "X Dbr . . . . t0 .",
    ". E . . \\ . . .",
    "_ _ _ _ . . . .",
    "_ _ _ _ X . \\ X",
    ". . . . . . . .",
    ". . t0 . . r Ttl .",
    ". . . . . . X ."),
```

## Tier A — Advanced Facility (`55–74`)

### `#069` — `A73_Predict_Square_069`

- **Asset**: `Assets/Levels/MyPuzzles/Bank/A73_Predict_Square_069.asset` &nbsp;|&nbsp; **Batch**: `#9`
- **Difficulty**: **Tier A (73/100)** (Trace `25.2` + Mechanics `21.5` + Decision `26.2`)
- **Format**: `Predict` &nbsp;|&nbsp; **Shape**: `Square` (`8x8`)
- **Answer Exit(s)**: `(0,1), (6,0)` &nbsp;|&nbsp; **Beam Steps**: `25` &nbsp;|&nbsp; **Revisited Cells**: `3`
- **Mechanic Tags**: `Splitter`, `CW-Rotator`, `Teleporter`, `SelfCrossing`

#### Aligned `GridText` Board
```text
. .  . .  . .  . .
. .  | t3 . \  | .
. .  . |  . .  . .
. .  . .  . .  . .
. R  . .  . .  . .
. S> . .  . t3 . .
. \  . .  . .  . .
. .  . E  . .  . .
```

#### Ready-to-Paste `StoryStarterPanel` C# Snippet
```csharp
new StoryStarterPanel("B069", "Facility Bank", StoryPanelKind.Predict,
    "[Tier A | 73/100] Shape: Square 8x8 | Predict Exits: (0,1), (6,0) | Steps: 25 (Revisited: 3) | Tags: Splitter, CW-Rotator, Teleporter, SelfCrossing", false,
    ". . . . . . . .",
    ". . | t3 . \\ | .",
    ". . . | . . . .",
    ". . . . . . . .",
    ". R . . . . . .",
    ". S> . . . t3 . .",
    ". \\ . . . . . .",
    ". . . E . . . ."),
```

### `#070` — `A73_Branch_Cross_070`

- **Asset**: `Assets/Levels/MyPuzzles/Bank/A73_Branch_Cross_070.asset` &nbsp;|&nbsp; **Batch**: `#9`
- **Difficulty**: **Tier A (73/100)** (Trace `27.6` + Mechanics `19.3` + Decision `26`)
- **Format**: `Branch` &nbsp;|&nbsp; **Shape**: `Cross` (`8x8`)
- **Min Par**: **`2` taps** &nbsp;|&nbsp; **Reachable Branch Exits**: `(0,3) (3 taps) | (5,1) (2 taps) | (5,6) (4 taps)` &nbsp;|&nbsp; **Search Space**: `128` arrangements &nbsp;|&nbsp; **Solved Steps**: `24` (`10` revisited)
- **Mechanic Tags**: `Teleporter`, `Directional`, `Triangle`, `SelfCrossing`, `NonConvex-Cross`, `InnerCourtyardEdge`, `3-WayBranch`

#### Aligned `GridText` Board
```text
_ _   . X   .   . _ _
_ _   . /   t3  . _ _
. .   . .   .   . . .
. Ttl . .   .   . . .
. .   . .   .   . . .
. X   . Dtr .   . X .
_ _   . t3  Tbl . _ _
_ _   . .   E   . _ _
```

#### Ready-to-Paste `StoryStarterPanel` C# Snippet
```csharp
new StoryStarterPanel("B070", "Facility Bank", StoryPanelKind.Branch,
    "[Tier A | 73/100] Shape: Cross 8x8 | Branch MinPar: 2 | Branches: (0,3)@3t, (5,1)@2t, (5,6)@4t | Steps: 24 | Tags: Teleporter, Directional, Triangle, SelfCrossing, NonConvex-Cross, InnerCourtyardEdge, 3-WayBranch", false,
    "_ _ . X . . _ _",
    "_ _ . / t3 . _ _",
    ". . . . . . . .",
    ". Ttl . . . . . .",
    ". . . . . . . .",
    ". X . Dtr . . X .",
    "_ _ . t3 Tbl . _ _",
    "_ _ . . E . _ _"),
```

### `#071` — `A70_Route_UShape_071`

- **Asset**: `Assets/Levels/MyPuzzles/Bank/A70_Route_UShape_071.asset` &nbsp;|&nbsp; **Batch**: `#9`
- **Difficulty**: **Tier A (70/100)** (Trace `17.5` + Mechanics `17.8` + Decision `34.8`)
- **Format**: `Route` &nbsp;|&nbsp; **Shape**: `UShape` (`7x7`) (rotated `180°` CW)
- **Par**: **`7` taps** (turn `(1,2), (1,4), (1,5), (3,4), (3,5)`) &nbsp;|&nbsp; **Target Exit(s)**: `(4,4)` &nbsp;|&nbsp; **Search Space**: `4096` arrangements &nbsp;|&nbsp; **Solved Steps**: `13` (`3` revisited)
- **Mechanic Tags**: `SleeperWakeup`, `Directional`, `Triangle`, `SelfCrossing`, `NonConvex-UShape`, `Rotated-180deg`, `InnerCourtyardEdge`, `UniqueOptimal`

#### Aligned `GridText` Board
```text
. . .   . .   .   .
E . |   . a\  Dbl .
. | .   . .   .   .
. . Dtr . Dbr Tbl .
. . .   _ X   a\  .
. . .   _ .   .   .
. . .   _ .   .   .
```

#### Ready-to-Paste `StoryStarterPanel` C# Snippet
```csharp
new StoryStarterPanel("B071", "Facility Bank", StoryPanelKind.Route,
    "[Tier A | 70/100] Shape: UShape(180deg) 7x7 | Par: 7 (turn (1,2),(1,4),(1,5),(3,4),(3,5)) -> Target: (4,4) | Steps: 13 | Tags: SleeperWakeup, Directional, Triangle, SelfCrossing, NonConvex-UShape, Rotated-180deg, InnerCourtyardEdge, UniqueOptimal", false,
    ". . . . . . .",
    "E . | . a\\ Dbl .",
    ". | . . . . .",
    ". . Dtr . Dbr Tbl .",
    ". . . _ X a\\ .",
    ". . . _ . . .",
    ". . . _ . . ."),
```

### `#037` — `A69_Predict_Notch_037`

- **Asset**: `Assets/Levels/MyPuzzles/Bank/A69_Predict_Notch_037.asset` &nbsp;|&nbsp; **Batch**: `#5`
- **Difficulty**: **Tier A (69/100)** (Trace `20.7` + Mechanics `27.4` + Decision `21.3`)
- **Format**: `Predict` &nbsp;|&nbsp; **Shape**: `Notch` (`7x7`) (rotated `90°` CW)
- **Answer Exit(s)**: `(6,2), (1,6)` &nbsp;|&nbsp; **Beam Steps**: `18` &nbsp;|&nbsp; **Revisited Cells**: `3`
- **Mechanic Tags**: `Splitter`, `CW-Rotator`, `TunnelBounce`, `SelfCrossing`, `NonConvex-Notch`, `Rotated-90deg`

#### Aligned `GridText` Board
```text
. . . .  . . .
. | \ S> . R .
. . | .  . . .
. . . .  . _ _
. - . R  . _ _
. . | .  . _ _
. . . E  . _ _
```

#### Ready-to-Paste `StoryStarterPanel` C# Snippet
```csharp
new StoryStarterPanel("B037", "Facility Bank", StoryPanelKind.Predict,
    "[Tier A | 69/100] Shape: Notch(90deg) 7x7 | Predict Exits: (6,2), (1,6) | Steps: 18 (Revisited: 3) | Tags: Splitter, CW-Rotator, TunnelBounce, SelfCrossing, NonConvex-Notch, Rotated-90deg", false,
    ". . . . . . .",
    ". | \\ S> . R .",
    ". . | . . . .",
    ". . . . . _ _",
    ". - . R . _ _",
    ". . | . . _ _",
    ". . . E . _ _"),
```

### `#085` — `A69_Branch_HShape_085`

- **Asset**: `Assets/Levels/MyPuzzles/Bank/A69_Branch_HShape_085.asset` &nbsp;|&nbsp; **Batch**: `#11`
- **Difficulty**: **Tier A (69/100)** (Trace `20.5` + Mechanics `16.6` + Decision `32.4`)
- **Format**: `Branch` &nbsp;|&nbsp; **Shape**: `HShape` (`7x7`) (rotated `90°` CW)
- **Min Par**: **`3` taps** &nbsp;|&nbsp; **Reachable Branch Exits**: `(1,6) (5 taps) | (4,1) (3 taps) | (5,6) (4 taps) | (6,1) (3 taps)` &nbsp;|&nbsp; **Search Space**: `128` arrangements &nbsp;|&nbsp; **Solved Steps**: `13` (`5` revisited)
- **Mechanic Tags**: `SleeperWakeup`, `Directional`, `Triangle`, `SelfCrossing`, `NonConvex-HShape`, `Rotated-90deg`, `InnerCourtyardEdge`, `4-WayBranch`

#### Aligned `GridText` Board
```text
. . .   .   . . .
. . .   Ttr . . X
. . .   .   . . .
_ _ .   .   . _ _
. X Dbr /   . . .
. / a/  .   . . X
. X E   .   . . .
```

#### Ready-to-Paste `StoryStarterPanel` C# Snippet
```csharp
new StoryStarterPanel("B085", "Facility Bank", StoryPanelKind.Branch,
    "[Tier A | 69/100] Shape: HShape(90deg) 7x7 | Branch MinPar: 3 | Branches: (1,6)@5t, (4,1)@3t, (5,6)@4t, (6,1)@3t | Steps: 13 | Tags: SleeperWakeup, Directional, Triangle, SelfCrossing, NonConvex-HShape, Rotated-90deg, InnerCourtyardEdge, 4-WayBranch", false,
    ". . . . . . .",
    ". . . Ttr . . X",
    ". . . . . . .",
    "_ _ . . . _ _",
    ". X Dbr / . . .",
    ". / a/ . . . X",
    ". X E . . . ."),
```

### `#038` — `A68_Branch_TShape_038`

- **Asset**: `Assets/Levels/MyPuzzles/Bank/A68_Branch_TShape_038.asset` &nbsp;|&nbsp; **Batch**: `#5`
- **Difficulty**: **Tier A (68/100)** (Trace `18.4` + Mechanics `16.9` + Decision `32.5`)
- **Format**: `Branch` &nbsp;|&nbsp; **Shape**: `TShape` (`8x8`) (rotated `180°` CW)
- **Min Par**: **`3` taps** &nbsp;|&nbsp; **Reachable Branch Exits**: `(0,3) (4 taps) | (0,4) (6 taps) | (1,2) (3 taps) | (7,1) (7 taps)` &nbsp;|&nbsp; **Search Space**: `128` arrangements &nbsp;|&nbsp; **Solved Steps**: `19` (`2` revisited)
- **Mechanic Tags**: `Teleporter`, `Directional`, `Triangle`, `SelfCrossing`, `NonConvex-TShape`, `Rotated-180deg`, `InnerCourtyardEdge`, `4-WayBranch`

#### Aligned `GridText` Board
```text
_ _  .   X   X  .   _ _
_ _  X   Dtr /  .   _ _
_ _  .   t1  .  .   _ _
_ _  .   .   .  .   _ _
. .  t1  .   .  Tbr . .
. .  Ttl .   t2 .   . .
. t2 .   .   .  .   . E
. X  .   .   .  .   . .
```

#### Ready-to-Paste `StoryStarterPanel` C# Snippet
```csharp
new StoryStarterPanel("B038", "Facility Bank", StoryPanelKind.Branch,
    "[Tier A | 68/100] Shape: TShape(180deg) 8x8 | Branch MinPar: 3 | Branches: (0,3)@4t, (0,4)@6t, (1,2)@3t, (7,1)@7t | Steps: 19 | Tags: Teleporter, Directional, Triangle, SelfCrossing, NonConvex-TShape, Rotated-180deg, InnerCourtyardEdge, 4-WayBranch", false,
    "_ _ . X X . _ _",
    "_ _ X Dtr / . _ _",
    "_ _ . t1 . . _ _",
    "_ _ . . . . _ _",
    ". . t1 . . Tbr . .",
    ". . Ttl . t2 . . .",
    ". t2 . . . . . E",
    ". X . . . . . ."),
```

### `#045` — `A68_Branch_UShape_045`

- **Asset**: `Assets/Levels/MyPuzzles/Bank/A68_Branch_UShape_045.asset` &nbsp;|&nbsp; **Batch**: `#6`
- **Difficulty**: **Tier A (68/100)** (Trace `23` + Mechanics `14.4` + Decision `30.8`)
- **Format**: `Branch` &nbsp;|&nbsp; **Shape**: `UShape` (`8x8`) (rotated `180°` CW)
- **Min Par**: **`2` taps** &nbsp;|&nbsp; **Reachable Branch Exits**: `(0,2) (3 taps) | (0,5) (2 taps) | (3,0) (5 taps) | (3,3) (4 taps)` &nbsp;|&nbsp; **Search Space**: `64` arrangements &nbsp;|&nbsp; **Solved Steps**: `17` (`6` revisited)
- **Mechanic Tags**: `Teleporter`, `Directional`, `Triangle`, `SelfCrossing`, `NonConvex-UShape`, `Rotated-180deg`, `InnerCourtyardEdge`, `4-WayBranch`

#### Aligned `GridText` Board
```text
. .  X   . . X   . .
. t1 .   . . Dtl . E
. .  Ttr . . t1  . .
X .  \   X . .   \ .
. .  .   _ _ .   . .
. .  .   _ _ .   . .
. .  .   _ _ .   . .
. .  .   _ _ .   . .
```

#### Ready-to-Paste `StoryStarterPanel` C# Snippet
```csharp
new StoryStarterPanel("B045", "Facility Bank", StoryPanelKind.Branch,
    "[Tier A | 68/100] Shape: UShape(180deg) 8x8 | Branch MinPar: 2 | Branches: (0,2)@3t, (0,5)@2t, (3,0)@5t, (3,3)@4t | Steps: 17 | Tags: Teleporter, Directional, Triangle, SelfCrossing, NonConvex-UShape, Rotated-180deg, InnerCourtyardEdge, 4-WayBranch", false,
    ". . X . . X . .",
    ". t1 . . . Dtl . E",
    ". . Ttr . . t1 . .",
    "X . \\ X . . \\ .",
    ". . . _ _ . . .",
    ". . . _ _ . . .",
    ". . . _ _ . . .",
    ". . . _ _ . . ."),
```

### `#061` — `A68_Branch_HShape_061`

- **Asset**: `Assets/Levels/MyPuzzles/Bank/A68_Branch_HShape_061.asset` &nbsp;|&nbsp; **Batch**: `#8`
- **Difficulty**: **Tier A (68/100)** (Trace `18.1` + Mechanics `16.6` + Decision `33`)
- **Format**: `Branch` &nbsp;|&nbsp; **Shape**: `HShape` (`7x7`)
- **Min Par**: **`3` taps** &nbsp;|&nbsp; **Reachable Branch Exits**: `(1,0) (5 taps) | (1,2) (3 taps) | (4,0) (5 taps) | (4,3) (6 taps)` &nbsp;|&nbsp; **Search Space**: `256` arrangements &nbsp;|&nbsp; **Solved Steps**: `14` (`3` revisited)
- **Mechanic Tags**: `SleeperWakeup`, `Directional`, `Triangle`, `SelfCrossing`, `NonConvex-HShape`, `InnerCourtyardEdge`, `4-WayBranch`

#### Aligned `GridText` Board
```text
. .   .  _ . . .
X Tbr X  _ . . .
. .   .  . . . .
. Dbr a\ . . / .
X Ttl .  X . . .
. .   .  _ . . .
. .   .  _ . E .
```

#### Ready-to-Paste `StoryStarterPanel` C# Snippet
```csharp
new StoryStarterPanel("B061", "Facility Bank", StoryPanelKind.Branch,
    "[Tier A | 68/100] Shape: HShape 7x7 | Branch MinPar: 3 | Branches: (1,0)@5t, (1,2)@3t, (4,0)@5t, (4,3)@6t | Steps: 14 | Tags: SleeperWakeup, Directional, Triangle, SelfCrossing, NonConvex-HShape, InnerCourtyardEdge, 4-WayBranch", false,
    ". . . _ . . .",
    "X Tbr X _ . . .",
    ". . . . . . .",
    ". Dbr a\\ . . / .",
    "X Ttl . X . . .",
    ". . . _ . . .",
    ". . . _ . E ."),
```

### `#021` — `A67_Branch_Notch_021`

- **Asset**: `Assets/Levels/MyPuzzles/Bank/A67_Branch_Notch_021.asset` &nbsp;|&nbsp; **Batch**: `#3`
- **Difficulty**: **Tier A (67/100)** (Trace `20.5` + Mechanics `16.6` + Decision `29.6`)
- **Format**: `Branch` &nbsp;|&nbsp; **Shape**: `Notch` (`7x7`) (rotated `90°` CW)
- **Min Par**: **`3` taps** &nbsp;|&nbsp; **Reachable Branch Exits**: `(0,1) (3 taps) | (2,5) (3 taps) | (5,4) (3 taps) | (6,1) (4 taps)` &nbsp;|&nbsp; **Search Space**: `64` arrangements &nbsp;|&nbsp; **Solved Steps**: `13` (`4` revisited)
- **Mechanic Tags**: `SleeperWakeup`, `Directional`, `Triangle`, `SelfCrossing`, `NonConvex-Notch`, `Rotated-90deg`, `InnerCourtyardEdge`, `4-WayBranch`

#### Aligned `GridText` Board
```text
. X   E   . . . .
. a\  .   . . . .
. .   a\  . . X .
. .   .   R . _ _
. .   .   r . _ _
. Tbr Dtl . X _ _
. X   .   . . _ _
```

#### Ready-to-Paste `StoryStarterPanel` C# Snippet
```csharp
new StoryStarterPanel("B021", "Facility Bank", StoryPanelKind.Branch,
    "[Tier A | 67/100] Shape: Notch(90deg) 7x7 | Branch MinPar: 3 | Branches: (0,1)@3t, (2,5)@3t, (5,4)@3t, (6,1)@4t | Steps: 13 | Tags: SleeperWakeup, Directional, Triangle, SelfCrossing, NonConvex-Notch, Rotated-90deg, InnerCourtyardEdge, 4-WayBranch", false,
    ". X E . . . .",
    ". a\\ . . . . .",
    ". . a\\ . . X .",
    ". . . R . _ _",
    ". . . r . _ _",
    ". Tbr Dtl . X _ _",
    ". X . . . _ _"),
```

### `#039` — `A67_Route_Ring_039`

- **Asset**: `Assets/Levels/MyPuzzles/Bank/A67_Route_Ring_039.asset` &nbsp;|&nbsp; **Batch**: `#5`
- **Difficulty**: **Tier A (67/100)** (Trace `13.2` + Mechanics `19` + Decision `34.8`)
- **Format**: `Route` &nbsp;|&nbsp; **Shape**: `Ring` (`7x7`)
- **Par**: **`8` taps** (turn `(1,1), (1,2), (4,1), (5,1), (5,2)`) &nbsp;|&nbsp; **Target Exit(s)**: `(4,3)` &nbsp;|&nbsp; **Search Space**: `4096` arrangements &nbsp;|&nbsp; **Solved Steps**: `11` (`2` revisited)
- **Mechanic Tags**: `SleeperWakeup`, `Directional`, `Triangle`, `TunnelBounce`, `SelfCrossing`, `NonConvex-Ring`, `InnerCourtyardEdge`, `UniqueOptimal`

#### Aligned `GridText` Board
```text
. .   E   .  . . .
. Dbr Ttl .  . | .
. |   .   .  . . .
. .   .   _  . . .
. a\  a/  X  . . .
. Dtr -   a/ . . .
. .   .   .  . . .
```

#### Ready-to-Paste `StoryStarterPanel` C# Snippet
```csharp
new StoryStarterPanel("B039", "Facility Bank", StoryPanelKind.Route,
    "[Tier A | 67/100] Shape: Ring 7x7 | Par: 8 (turn (1,1),(1,2),(4,1),(5,1),(5,2)) -> Target: (4,3) | Steps: 11 | Tags: SleeperWakeup, Directional, Triangle, TunnelBounce, SelfCrossing, NonConvex-Ring, InnerCourtyardEdge, UniqueOptimal", false,
    ". . E . . . .",
    ". Dbr Ttl . . | .",
    ". | . . . . .",
    ". . . _ . . .",
    ". a\\ a/ X . . .",
    ". Dtr - a/ . . .",
    ". . . . . . ."),
```

### `#053` — `A67_Predict_LShape_053`

- **Asset**: `Assets/Levels/MyPuzzles/Bank/A67_Predict_LShape_053.asset` &nbsp;|&nbsp; **Batch**: `#7`
- **Difficulty**: **Tier A (67/100)** (Trace `9.5` + Mechanics `29.2` + Decision `27.9`)
- **Format**: `Predict` &nbsp;|&nbsp; **Shape**: `LShape` (`8x8`) (rotated `270°` CW)
- **Answer Exit(s)**: `(3,4), (6,0)` &nbsp;|&nbsp; **Beam Steps**: `10` &nbsp;|&nbsp; **Revisited Cells**: `1`
- **Mechanic Tags**: `Splitter`, `CCW-Rotator`, `Triangle`, `SelfCrossing`, `NonConvex-LShape`, `Rotated-270deg`, `InnerCourtyardEdge`

#### Aligned `GridText` Board
```text
_ _ _ _ .   . .   .
_ _ _ _ .   . r   .
_ _ _ _ .   . .   .
_ _ _ _ .   . .   .
. . . . r   . Ttl .
. . . / S<  . r   .
. r . . Tbl . .   .
. . . E .   . .   .
```

#### Ready-to-Paste `StoryStarterPanel` C# Snippet
```csharp
new StoryStarterPanel("B053", "Facility Bank", StoryPanelKind.Predict,
    "[Tier A | 67/100] Shape: LShape(270deg) 8x8 | Predict Exits: (3,4), (6,0) | Steps: 10 (Revisited: 1) | Tags: Splitter, CCW-Rotator, Triangle, SelfCrossing, NonConvex-LShape, Rotated-270deg, InnerCourtyardEdge", false,
    "_ _ _ _ . . . .",
    "_ _ _ _ . . r .",
    "_ _ _ _ . . . .",
    "_ _ _ _ . . . .",
    ". . . . r . Ttl .",
    ". . . / S< . r .",
    ". r . . Tbl . . .",
    ". . . E . . . ."),
```

### `#054` — `A67_Route_Square_054`

- **Asset**: `Assets/Levels/MyPuzzles/Bank/A67_Route_Square_054.asset` &nbsp;|&nbsp; **Batch**: `#7`
- **Difficulty**: **Tier A (67/100)** (Trace `21.8` + Mechanics `10.8` + Decision `34.8`)
- **Format**: `Route` &nbsp;|&nbsp; **Shape**: `Square` (`7x7`)
- **Par**: **`9` taps** (turn `(1,3), (2,2), (2,3), (4,2), (4,5)`) &nbsp;|&nbsp; **Target Exit(s)**: `(0,3)` &nbsp;|&nbsp; **Search Space**: `4096` arrangements &nbsp;|&nbsp; **Solved Steps**: `15` (`5` revisited)
- **Mechanic Tags**: `SleeperWakeup`, `Directional`, `TunnelBounce`, `SelfCrossing`, `UniqueOptimal`

#### Aligned `GridText` Board
```text
. . E   X   .   . .
. . .   Dtl .   . .
. . a\  Dtl .   . .
. . .   .   Tbl . .
. . Dtl .   .   - .
. . .   .   Tbr . .
. . .   .   .   . .
```

#### Ready-to-Paste `StoryStarterPanel` C# Snippet
```csharp
new StoryStarterPanel("B054", "Facility Bank", StoryPanelKind.Route,
    "[Tier A | 67/100] Shape: Square 7x7 | Par: 9 (turn (1,3),(2,2),(2,3),(4,2),(4,5)) -> Target: (0,3) | Steps: 15 | Tags: SleeperWakeup, Directional, TunnelBounce, SelfCrossing, UniqueOptimal", false,
    ". . E X . . .",
    ". . . Dtl . . .",
    ". . a\\ Dtl . . .",
    ". . . . Tbl . .",
    ". . Dtl . . - .",
    ". . . . Tbr . .",
    ". . . . . . ."),
```

### `#077` — `A67_Predict_Square_077`

- **Asset**: `Assets/Levels/MyPuzzles/Bank/A67_Predict_Square_077.asset` &nbsp;|&nbsp; **Batch**: `#10`
- **Difficulty**: **Tier A (67/100)** (Trace `19.6` + Mechanics `24` + Decision `23.7`)
- **Format**: `Predict` &nbsp;|&nbsp; **Shape**: `Square` (`8x8`)
- **Answer Exit(s)**: `(2,0), (0,5)` &nbsp;|&nbsp; **Beam Steps**: `21` &nbsp;|&nbsp; **Revisited Cells**: `2`
- **Mechanic Tags**: `Splitter`, `CW-Rotator`, `Teleporter`, `SelfCrossing`

#### Aligned `GridText` Board
```text
. .  . .  . .  E  .
. .  . .  . t2 .  .
. .  . t1 . .  t2 .
. .  \ .  . .  .  .
. .  . .  . R  .  .
. t1 . .  . S< \  .
. .  . .  . .  .  .
. .  . .  . .  .  .
```

#### Ready-to-Paste `StoryStarterPanel` C# Snippet
```csharp
new StoryStarterPanel("B077", "Facility Bank", StoryPanelKind.Predict,
    "[Tier A | 67/100] Shape: Square 8x8 | Predict Exits: (2,0), (0,5) | Steps: 21 (Revisited: 2) | Tags: Splitter, CW-Rotator, Teleporter, SelfCrossing", false,
    ". . . . . . E .",
    ". . . . . t2 . .",
    ". . . t1 . . t2 .",
    ". . \\ . . . . .",
    ". . . . . R . .",
    ". t1 . . . S< \\ .",
    ". . . . . . . .",
    ". . . . . . . ."),
```

### `#078` — `A67_Branch_TShape_078`

- **Asset**: `Assets/Levels/MyPuzzles/Bank/A67_Branch_TShape_078.asset` &nbsp;|&nbsp; **Batch**: `#10`
- **Difficulty**: **Tier A (67/100)** (Trace `23` + Mechanics `13.6` + Decision `30`)
- **Format**: `Branch` &nbsp;|&nbsp; **Shape**: `TShape` (`8x8`) (rotated `180°` CW)
- **Min Par**: **`2` taps** &nbsp;|&nbsp; **Reachable Branch Exits**: `(5,0) (3 taps) | (6,0) (3 taps) | (6,7) (2 taps) | (7,5) (4 taps)` &nbsp;|&nbsp; **Search Space**: `512` arrangements &nbsp;|&nbsp; **Solved Steps**: `17` (`5` revisited)
- **Mechanic Tags**: `SleeperWakeup`, `Directional`, `Triangle`, `SelfCrossing`, `NonConvex-TShape`, `Rotated-180deg`, `4-WayBranch`

#### Aligned `GridText` Board
```text
_ _   . . .   .   _ _
_ _   . / Tbr .   _ _
_ _   . . .   .   _ _
_ _   . \ .   .   _ _
. .   . . .   .   . .
X Dbr . . .   Tbl . .
X a\  . . .   .   . X
. E   . . .   X   . .
```

#### Ready-to-Paste `StoryStarterPanel` C# Snippet
```csharp
new StoryStarterPanel("B078", "Facility Bank", StoryPanelKind.Branch,
    "[Tier A | 67/100] Shape: TShape(180deg) 8x8 | Branch MinPar: 2 | Branches: (5,0)@3t, (6,0)@3t, (6,7)@2t, (7,5)@4t | Steps: 17 | Tags: SleeperWakeup, Directional, Triangle, SelfCrossing, NonConvex-TShape, Rotated-180deg, 4-WayBranch", false,
    "_ _ . . . . _ _",
    "_ _ . / Tbr . _ _",
    "_ _ . . . . _ _",
    "_ _ . \\ . . _ _",
    ". . . . . . . .",
    "X Dbr . . . Tbl . .",
    "X a\\ . . . . . X",
    ". E . . . X . ."),
```

### `#086` — `A67_Route_Square_086`

- **Asset**: `Assets/Levels/MyPuzzles/Bank/A67_Route_Square_086.asset` &nbsp;|&nbsp; **Batch**: `#11`
- **Difficulty**: **Tier A (67/100)** (Trace `27` + Mechanics `9.6` + Decision `30.5`)
- **Format**: `Route` &nbsp;|&nbsp; **Shape**: `Square` (`8x8`)
- **Par**: **`6` taps** (turn `(1,1), (1,4), (5,4), (5,5)`) &nbsp;|&nbsp; **Target Exit(s)**: `(0,5)` &nbsp;|&nbsp; **Search Space**: `1024` arrangements &nbsp;|&nbsp; **Solved Steps**: `23` (`8` revisited)
- **Mechanic Tags**: `SleeperWakeup`, `Directional`, `Triangle`, `SelfCrossing`

#### Aligned `GridText` Board
```text
. .   . .  .   X  .  .
. Ttl . .  Dbr .  .  .
. .   . .  .   .  .  .
. |   \ .  .   .  .  .
. .   . .  .   .  a/ .
. .   . a/ /   a\ .  E
. .   . .  .   .  .  .
. .   . .  .   .  .  .
```

#### Ready-to-Paste `StoryStarterPanel` C# Snippet
```csharp
new StoryStarterPanel("B086", "Facility Bank", StoryPanelKind.Route,
    "[Tier A | 67/100] Shape: Square 8x8 | Par: 6 (turn (1,1),(1,4),(5,4),(5,5)) -> Target: (0,5) | Steps: 23 | Tags: SleeperWakeup, Directional, Triangle, SelfCrossing", false,
    ". . . . . X . .",
    ". Ttl . . Dbr . . .",
    ". . . . . . . .",
    ". | \\ . . . . .",
    ". . . . . . a/ .",
    ". . . a/ / a\\ . E",
    ". . . . . . . .",
    ". . . . . . . ."),
```

### `#015` — `A66_Route_Square_015`

- **Asset**: `Assets/Levels/MyPuzzles/Bank/A66_Route_Square_015.asset` &nbsp;|&nbsp; **Batch**: `#2`
- **Difficulty**: **Tier A (66/100)** (Trace `25.6` + Mechanics `17.1` + Decision `23.2`)
- **Format**: `Route` &nbsp;|&nbsp; **Shape**: `Square` (`7x7`)
- **Par**: **`4` taps** (turn `(2,3), (4,1)`) &nbsp;|&nbsp; **Target Exit(s)**: `(3,0)` &nbsp;|&nbsp; **Search Space**: `32` arrangements &nbsp;|&nbsp; **Solved Steps**: `21` (`7` revisited)
- **Mechanic Tags**: `SleeperWakeup`, `Teleporter`, `Directional`, `Triangle`, `SelfCrossing`, `UniqueOptimal`

#### Aligned `GridText` Board
```text
. .   . E  . .   .
. .   . .  . .   .
. t2  . a/ . .   .
X .   . t2 . .   .
. Dtl . .  . Ttl .
. .   . .  . .   .
. .   . .  . .   .
```

#### Ready-to-Paste `StoryStarterPanel` C# Snippet
```csharp
new StoryStarterPanel("B015", "Facility Bank", StoryPanelKind.Route,
    "[Tier A | 66/100] Shape: Square 7x7 | Par: 4 (turn (2,3),(4,1)) -> Target: (3,0) | Steps: 21 | Tags: SleeperWakeup, Teleporter, Directional, Triangle, SelfCrossing, UniqueOptimal", false,
    ". . . E . . .",
    ". . . . . . .",
    ". t2 . a/ . . .",
    "X . . t2 . . .",
    ". Dtl . . . Ttl .",
    ". . . . . . .",
    ". . . . . . ."),
```

### `#046` — `A66_Predict_Square_046`

- **Asset**: `Assets/Levels/MyPuzzles/Bank/A66_Predict_Square_046.asset` &nbsp;|&nbsp; **Batch**: `#6`
- **Difficulty**: **Tier A (66/100)** (Trace `13.4` + Mechanics `23.4` + Decision `28.7`)
- **Format**: `Predict` &nbsp;|&nbsp; **Shape**: `Square` (`8x8`)
- **Answer Exit(s)**: `(0,6), (7,6)` &nbsp;|&nbsp; **Beam Steps**: `16` &nbsp;|&nbsp; **Revisited Cells**: `1`
- **Mechanic Tags**: `Splitter`, `CW-Rotator`, `Directional`, `TunnelBounce`, `SelfCrossing`

#### Aligned `GridText` Board
```text
. . .   E   . . .   .
. . .   R   . . .   .
. . .   .   . . .   .
. . R   .   . . Dtr .
. | .   Dbl . . Sv  .
. . Dtr |   . . .   .
. . .   .   . . R   .
. . .   .   . . .   .
```

#### Ready-to-Paste `StoryStarterPanel` C# Snippet
```csharp
new StoryStarterPanel("B046", "Facility Bank", StoryPanelKind.Predict,
    "[Tier A | 66/100] Shape: Square 8x8 | Predict Exits: (0,6), (7,6) | Steps: 16 (Revisited: 1) | Tags: Splitter, CW-Rotator, Directional, TunnelBounce, SelfCrossing", false,
    ". . . E . . . .",
    ". . . R . . . .",
    ". . . . . . . .",
    ". . R . . . Dtr .",
    ". | . Dbl . . Sv .",
    ". . Dtr | . . . .",
    ". . . . . . R .",
    ". . . . . . . ."),
```

### `#055` — `A66_Branch_Notch_055`

- **Asset**: `Assets/Levels/MyPuzzles/Bank/A66_Branch_Notch_055.asset` &nbsp;|&nbsp; **Batch**: `#7`
- **Difficulty**: **Tier A (66/100)** (Trace `20.5` + Mechanics `11.4` + Decision `34`)
- **Format**: `Branch` &nbsp;|&nbsp; **Shape**: `Notch` (`8x8`) (rotated `180°` CW)
- **Min Par**: **`2` taps** &nbsp;|&nbsp; **Reachable Branch Exits**: `(0,4) (8 taps) | (0,5) (3 taps) | (5,7) (2 taps) | (7,5) (3 taps)` &nbsp;|&nbsp; **Search Space**: `1024` arrangements &nbsp;|&nbsp; **Solved Steps**: `13` (`4` revisited)
- **Mechanic Tags**: `Teleporter`, `Directional`, `Triangle`, `SelfCrossing`, `NonConvex-Notch`, `Rotated-180deg`, `4-WayBranch`

#### Aligned `GridText` Board
```text
. . . . X  X   .   .
. . . . .  .   .   .
. . . / \  Tbl t0  .
. . . . t0 Dtl .   .
. . . . .  .   .   .
. . . . .  Dbr Dbr X
_ _ _ _ .  .   .   .
_ _ _ _ .  X   E   .
```

#### Ready-to-Paste `StoryStarterPanel` C# Snippet
```csharp
new StoryStarterPanel("B055", "Facility Bank", StoryPanelKind.Branch,
    "[Tier A | 66/100] Shape: Notch(180deg) 8x8 | Branch MinPar: 2 | Branches: (0,4)@8t, (0,5)@3t, (5,7)@2t, (7,5)@3t | Steps: 13 | Tags: Teleporter, Directional, Triangle, SelfCrossing, NonConvex-Notch, Rotated-180deg, 4-WayBranch", false,
    ". . . . X X . .",
    ". . . . . . . .",
    ". . . / \\ Tbl t0 .",
    ". . . . t0 Dtl . .",
    ". . . . . . . .",
    ". . . . . Dbr Dbr X",
    "_ _ _ _ . . . .",
    "_ _ _ _ . X E ."),
```

### `#062` — `A66_Route_TShape_062`

- **Asset**: `Assets/Levels/MyPuzzles/Bank/A66_Route_TShape_062.asset` &nbsp;|&nbsp; **Batch**: `#8`
- **Difficulty**: **Tier A (66/100)** (Trace `13.2` + Mechanics `19` + Decision `34.2`)
- **Format**: `Route` &nbsp;|&nbsp; **Shape**: `TShape` (`7x7`) (rotated `180°` CW)
- **Par**: **`6` taps** (turn `(1,3), (2,3), (4,2)`) &nbsp;|&nbsp; **Target Exit(s)**: `(1,2)` &nbsp;|&nbsp; **Search Space**: `2048` arrangements &nbsp;|&nbsp; **Solved Steps**: `11` (`2` revisited)
- **Mechanic Tags**: `SleeperWakeup`, `Triangle`, `TunnelBounce`, `SelfCrossing`, `NonConvex-TShape`, `Rotated-180deg`, `InnerCourtyardEdge`, `UniqueOptimal`

#### Aligned `GridText` Board
```text
_ _ .   .   .   _ _
_ _ X   Tbr .   _ _
_ _ .   Dtl .   _ _
_ _ .   .   .   _ _
. . Tbl a\  Ttr . .
. . .   -   -   . .
. . E   .   .   . .
```

#### Ready-to-Paste `StoryStarterPanel` C# Snippet
```csharp
new StoryStarterPanel("B062", "Facility Bank", StoryPanelKind.Route,
    "[Tier A | 66/100] Shape: TShape(180deg) 7x7 | Par: 6 (turn (1,3),(2,3),(4,2)) -> Target: (1,2) | Steps: 11 | Tags: SleeperWakeup, Triangle, TunnelBounce, SelfCrossing, NonConvex-TShape, Rotated-180deg, InnerCourtyardEdge, UniqueOptimal", false,
    "_ _ . . . _ _",
    "_ _ X Tbr . _ _",
    "_ _ . Dtl . _ _",
    "_ _ . . . _ _",
    ". . Tbl a\\ Ttr . .",
    ". . . - - . .",
    ". . E . . . ."),
```

### `#087` — `A66_Predict_Ring_087`

- **Asset**: `Assets/Levels/MyPuzzles/Bank/A66_Predict_Ring_087.asset` &nbsp;|&nbsp; **Batch**: `#11`
- **Difficulty**: **Tier A (66/100)** (Trace `20` + Mechanics `19` + Decision `27`)
- **Format**: `Predict` &nbsp;|&nbsp; **Shape**: `Ring` (`8x8`)
- **Answer Exit(s)**: `(2,4), (7,1)` &nbsp;|&nbsp; **Beam Steps**: `17` &nbsp;|&nbsp; **Revisited Cells**: `3`
- **Mechanic Tags**: `Splitter`, `Teleporter`, `SelfCrossing`, `NonConvex-Ring`, `InnerCourtyardEdge`

#### Aligned `GridText` Board
```text
. .  E . . .  . .
. t2 . . . \  . .
. S> / . . t2 . .
. |  . _ _ .  . .
. .  . _ _ .  . .
. .  . . . .  . .
. .  \ . \ .  . .
. .  . . . .  . .
```

#### Ready-to-Paste `StoryStarterPanel` C# Snippet
```csharp
new StoryStarterPanel("B087", "Facility Bank", StoryPanelKind.Predict,
    "[Tier A | 66/100] Shape: Ring 8x8 | Predict Exits: (2,4), (7,1) | Steps: 17 (Revisited: 3) | Tags: Splitter, Teleporter, SelfCrossing, NonConvex-Ring, InnerCourtyardEdge", false,
    ". . E . . . . .",
    ". t2 . . . \\ . .",
    ". S> / . . t2 . .",
    ". | . _ _ . . .",
    ". . . _ _ . . .",
    ". . . . . . . .",
    ". . \\ . \\ . . .",
    ". . . . . . . ."),
```

### `#022` — `A65_Predict_UShape_022`

- **Asset**: `Assets/Levels/MyPuzzles/Bank/A65_Predict_UShape_022.asset` &nbsp;|&nbsp; **Batch**: `#3`
- **Difficulty**: **Tier A (65/100)** (Trace `6.5` + Mechanics `33` + Decision `25.4`)
- **Format**: `Predict` &nbsp;|&nbsp; **Shape**: `UShape` (`7x7`) (rotated `180°` CW)
- **Answer Exit(s)**: `(0,1), (4,2)` &nbsp;|&nbsp; **Beam Steps**: `10` &nbsp;|&nbsp; **Revisited Cells**: `0`
- **Mechanic Tags**: `Splitter`, `DualRotator-CW+CCW`, `NonConvex-UShape`, `Rotated-180deg`, `InnerCourtyardEdge`

#### Aligned `GridText` Board
```text
. .  . . .   .  .
. R  . . .   a/ .
. S> . . .   .  E
. r  . . Ttr .  .
. \  . _ .   .  .
. .  . _ .   .  .
. .  . _ .   .  .
```

#### Ready-to-Paste `StoryStarterPanel` C# Snippet
```csharp
new StoryStarterPanel("B022", "Facility Bank", StoryPanelKind.Predict,
    "[Tier A | 65/100] Shape: UShape(180deg) 7x7 | Predict Exits: (0,1), (4,2) | Steps: 10 (Revisited: 0) | Tags: Splitter, DualRotator-CW+CCW, NonConvex-UShape, Rotated-180deg, InnerCourtyardEdge", false,
    ". . . . . . .",
    ". R . . . a/ .",
    ". S> . . . . E",
    ". r . . Ttr . .",
    ". \\ . _ . . .",
    ". . . _ . . .",
    ". . . _ . . ."),
```

### `#029` — `A65_Route_Cross_029`

- **Asset**: `Assets/Levels/MyPuzzles/Bank/A65_Route_Cross_029.asset` &nbsp;|&nbsp; **Batch**: `#4`
- **Difficulty**: **Tier A (65/100)** (Trace `21.1` + Mechanics `15` + Decision `28.7`)
- **Format**: `Route` &nbsp;|&nbsp; **Shape**: `Cross` (`8x8`)
- **Par**: **`5` taps** (turn `(3,4), (3,5)`) &nbsp;|&nbsp; **Target Exit(s)**: `(4,7)` &nbsp;|&nbsp; **Search Space**: `256` arrangements &nbsp;|&nbsp; **Solved Steps**: `14` (`4` revisited)
- **Mechanic Tags**: `Teleporter`, `Directional`, `Triangle`, `SelfCrossing`, `NonConvex-Cross`, `UniqueOptimal`

#### Aligned `GridText` Board
```text
_ _ . .   .   .   _ _
_ _ . Ttr .   .   _ _
. . . .   t1  .   . .
. . . .   Tbr Dbr . .
. . . .   .   Dtl . X
. . . .   .   t1  . .
_ _ . .   .   .   _ _
_ _ . .   E   .   _ _
```

#### Ready-to-Paste `StoryStarterPanel` C# Snippet
```csharp
new StoryStarterPanel("B029", "Facility Bank", StoryPanelKind.Route,
    "[Tier A | 65/100] Shape: Cross 8x8 | Par: 5 (turn (3,4),(3,5)) -> Target: (4,7) | Steps: 14 | Tags: Teleporter, Directional, Triangle, SelfCrossing, NonConvex-Cross, UniqueOptimal", false,
    "_ _ . . . . _ _",
    "_ _ . Ttr . . _ _",
    ". . . . t1 . . .",
    ". . . . Tbr Dbr . .",
    ". . . . . Dtl . X",
    ". . . . . t1 . .",
    "_ _ . . . . _ _",
    "_ _ . . E . _ _"),
```

### `#030` — `A64_Branch_Square_030`

- **Asset**: `Assets/Levels/MyPuzzles/Bank/A64_Branch_Square_030.asset` &nbsp;|&nbsp; **Batch**: `#4`
- **Difficulty**: **Tier A (64/100)** (Trace `23` + Mechanics `8.4` + Decision `32.5`)
- **Format**: `Branch` &nbsp;|&nbsp; **Shape**: `Square` (`8x8`)
- **Min Par**: **`3` taps** &nbsp;|&nbsp; **Reachable Branch Exits**: `(3,7) (4 taps) | (6,0) (3 taps) | (6,7) (4 taps) | (7,4) (5 taps)` &nbsp;|&nbsp; **Search Space**: `128` arrangements &nbsp;|&nbsp; **Solved Steps**: `17` (`4` revisited)
- **Mechanic Tags**: `SleeperWakeup`, `Directional`, `Triangle`, `SelfCrossing`, `4-WayBranch`

#### Aligned `GridText` Board
```text
. .   . . .   . . .
. .   . . .   \ . .
. .   . . .   . . .
. Ttr . . .   . . X
. /   . . a/  . . E
. .   . . .   . . .
X .   . . Dbr . . X
. .   . . X   . . .
```

#### Ready-to-Paste `StoryStarterPanel` C# Snippet
```csharp
new StoryStarterPanel("B030", "Facility Bank", StoryPanelKind.Branch,
    "[Tier A | 64/100] Shape: Square 8x8 | Branch MinPar: 3 | Branches: (3,7)@4t, (6,0)@3t, (6,7)@4t, (7,4)@5t | Steps: 17 | Tags: SleeperWakeup, Directional, Triangle, SelfCrossing, 4-WayBranch", false,
    ". . . . . . . .",
    ". . . . . \\ . .",
    ". . . . . . . .",
    ". Ttr . . . . . X",
    ". / . . a/ . . E",
    ". . . . . . . .",
    "X . . . Dbr . . X",
    ". . . . X . . ."),
```

### `#063` — `A64_Predict_Cross_063`

- **Asset**: `Assets/Levels/MyPuzzles/Bank/A64_Predict_Cross_063.asset` &nbsp;|&nbsp; **Batch**: `#8`
- **Difficulty**: **Tier A (64/100)** (Trace `18.4` + Mechanics `24.7` + Decision `20.5`)
- **Format**: `Predict` &nbsp;|&nbsp; **Shape**: `Cross` (`8x8`)
- **Answer Exit(s)**: `(1,2), (2,1)` &nbsp;|&nbsp; **Beam Steps**: `19` &nbsp;|&nbsp; **Revisited Cells**: `2`
- **Mechanic Tags**: `Splitter`, `CCW-Rotator`, `Directional`, `SelfCrossing`, `NonConvex-Cross`, `InnerCourtyardEdge`

#### Aligned `GridText` Board
```text
_ _ .   . E  . _   _
_ _ .   . .  . _   _
. . .   . .  / .   .
. . .   . .  . Dbl .
. . r   . .  . .   .
. . Dbl . S^ / .   .
_ _ .   . .  . _   _
_ _ .   . .  . _   _
```

#### Ready-to-Paste `StoryStarterPanel` C# Snippet
```csharp
new StoryStarterPanel("B063", "Facility Bank", StoryPanelKind.Predict,
    "[Tier A | 64/100] Shape: Cross 8x8 | Predict Exits: (1,2), (2,1) | Steps: 19 (Revisited: 2) | Tags: Splitter, CCW-Rotator, Directional, SelfCrossing, NonConvex-Cross, InnerCourtyardEdge", false,
    "_ _ . . E . _ _",
    "_ _ . . . . _ _",
    ". . . . . / . .",
    ". . . . . . Dbl .",
    ". . r . . . . .",
    ". . Dbl . S^ / . .",
    "_ _ . . . . _ _",
    "_ _ . . . . _ _"),
```

### `#023` — `A63_Route_HShape_023`

- **Asset**: `Assets/Levels/MyPuzzles/Bank/A63_Route_HShape_023.asset` &nbsp;|&nbsp; **Batch**: `#3`
- **Difficulty**: **Tier A (63/100)** (Trace `6.5` + Mechanics `34.2` + Decision `22.6`)
- **Format**: `Route` &nbsp;|&nbsp; **Shape**: `HShape` (`7x7`) (rotated `90°` CW)
- **Par**: **`4` taps** (turn `(5,1), (5,4)`) &nbsp;|&nbsp; **Target Exit(s)**: `(4,1), (6,4)` &nbsp;|&nbsp; **Search Space**: `16` arrangements &nbsp;|&nbsp; **Solved Steps**: `10` (`0` revisited)
- **Mechanic Tags**: `DualTarget-Splitter`, `DualRotator-CW+CCW`, `SleeperPass`, `Triangle`, `NonConvex-HShape`, `Rotated-90deg`, `InnerCourtyardEdge`, `UniqueOptimal`

#### Aligned `GridText` Board
```text
. .   . E  . . .
. r   . r  . . .
. .   . .  . . .
_ _   . a\ . _ _
. X   . R  . . .
. Ttl . S^ / . .
. .   . .  X . .
```

#### Ready-to-Paste `StoryStarterPanel` C# Snippet
```csharp
new StoryStarterPanel("B023", "Facility Bank", StoryPanelKind.Route,
    "[Tier A | 63/100] Shape: HShape(90deg) 7x7 | Par: 4 (turn (5,1),(5,4)) -> Target: (4,1), (6,4) | Steps: 10 | Tags: DualTarget-Splitter, DualRotator-CW+CCW, SleeperPass, Triangle, NonConvex-HShape, Rotated-90deg, InnerCourtyardEdge, UniqueOptimal", false,
    ". . . E . . .",
    ". r . r . . .",
    ". . . . . . .",
    "_ _ . a\\ . _ _",
    ". X . R . . .",
    ". Ttl . S^ / . .",
    ". . . . X . ."),
```

### `#016` — `A62_Predict_Cross_016`

- **Asset**: `Assets/Levels/MyPuzzles/Bank/A62_Predict_Cross_016.asset` &nbsp;|&nbsp; **Batch**: `#2`
- **Difficulty**: **Tier A (62/100)** (Trace `18.1` + Mechanics `30.4` + Decision `13.5`)
- **Format**: `Predict` &nbsp;|&nbsp; **Shape**: `Cross` (`8x8`)
- **Answer Exit(s)**: `(1,5)` &nbsp;|&nbsp; **Beam Steps**: `14` &nbsp;|&nbsp; **Revisited Cells**: `3`
- **Mechanic Tags**: `SingleBeam-Labyrinth`, `CCW-Rotator`, `SleeperWakeup`, `TunnelBounce`, `SelfCrossing`, `NonConvex-Cross`, `InnerCourtyardEdge`

#### Aligned `GridText` Board
```text
_ _ . .  .  .  _ _
_ _ . .  |  .  _ _
. . . .  r  .  . .
. . . .  a\ a\ | .
E . . .  /  .  . .
. . . -  a\ .  . .
_ _ . a\ .  .  _ _
_ _ . .  .  .  _ _
```

#### Ready-to-Paste `StoryStarterPanel` C# Snippet
```csharp
new StoryStarterPanel("B016", "Facility Bank", StoryPanelKind.Predict,
    "[Tier A | 62/100] Shape: Cross 8x8 | Predict Exits: (1,5) | Steps: 14 (Revisited: 3) | Tags: SingleBeam-Labyrinth, CCW-Rotator, SleeperWakeup, TunnelBounce, SelfCrossing, NonConvex-Cross, InnerCourtyardEdge", false,
    "_ _ . . . . _ _",
    "_ _ . . | . _ _",
    ". . . . r . . .",
    ". . . . a\\ a\\ | .",
    "E . . . / . . .",
    ". . . - a\\ . . .",
    "_ _ . a\\ . . _ _",
    "_ _ . . . . _ _"),
```

### `#031` — `A62_Predict_HShape_031`

- **Asset**: `Assets/Levels/MyPuzzles/Bank/A62_Predict_HShape_031.asset` &nbsp;|&nbsp; **Batch**: `#4`
- **Difficulty**: **Tier A (62/100)** (Trace `10.8` + Mechanics `24.7` + Decision `26.2`)
- **Format**: `Predict` &nbsp;|&nbsp; **Shape**: `HShape` (`8x8`) (rotated `90°` CW)
- **Answer Exit(s)**: `(2,1), (2,6)` &nbsp;|&nbsp; **Beam Steps**: `12` &nbsp;|&nbsp; **Revisited Cells**: `1`
- **Mechanic Tags**: `Splitter`, `CW-Rotator`, `TunnelBounce`, `SelfCrossing`, `NonConvex-HShape`, `Rotated-90deg`, `InnerCourtyardEdge`

#### Aligned `GridText` Board
```text
. . . . .  . . .
. . . - .  | . .
. . R . Sv / . .
_ _ . . .  . _ _
_ _ . . .  . _ _
. . . / .  . . .
. . . . .  . . .
. . . . E  . . .
```

#### Ready-to-Paste `StoryStarterPanel` C# Snippet
```csharp
new StoryStarterPanel("B031", "Facility Bank", StoryPanelKind.Predict,
    "[Tier A | 62/100] Shape: HShape(90deg) 8x8 | Predict Exits: (2,1), (2,6) | Steps: 12 (Revisited: 1) | Tags: Splitter, CW-Rotator, TunnelBounce, SelfCrossing, NonConvex-HShape, Rotated-90deg, InnerCourtyardEdge", false,
    ". . . . . . . .",
    ". . . - . | . .",
    ". . R . Sv / . .",
    "_ _ . . . . _ _",
    "_ _ . . . . _ _",
    ". . . / . . . .",
    ". . . . . . . .",
    ". . . . E . . ."),
```

### `#047` — `A62_Route_HShape_047`

- **Asset**: `Assets/Levels/MyPuzzles/Bank/A62_Route_HShape_047.asset` &nbsp;|&nbsp; **Batch**: `#6`
- **Difficulty**: **Tier A (62/100)** (Trace `16.2` + Mechanics `13.6` + Decision `32.2`)
- **Format**: `Route` &nbsp;|&nbsp; **Shape**: `HShape` (`7x7`) (rotated `90°` CW)
- **Par**: **`7` taps** (turn `(1,1), (1,4), (2,2), (2,4)`) &nbsp;|&nbsp; **Target Exit(s)**: `(1,0)` &nbsp;|&nbsp; **Search Space**: `256` arrangements &nbsp;|&nbsp; **Solved Steps**: `11` (`3` revisited)
- **Mechanic Tags**: `SleeperWakeup`, `Directional`, `Triangle`, `SelfCrossing`, `NonConvex-HShape`, `Rotated-90deg`, `UniqueOptimal`

#### Aligned `GridText` Board
```text
. . .   .   E   . .
X | .   .   a/  . .
. . Tbl .   Dbl . .
_ _ .   .   .   _ _
. . .   .   .   . .
. . .   Tbl .   . .
. . .   .   .   . .
```

#### Ready-to-Paste `StoryStarterPanel` C# Snippet
```csharp
new StoryStarterPanel("B047", "Facility Bank", StoryPanelKind.Route,
    "[Tier A | 62/100] Shape: HShape(90deg) 7x7 | Par: 7 (turn (1,1),(1,4),(2,2),(2,4)) -> Target: (1,0) | Steps: 11 | Tags: SleeperWakeup, Directional, Triangle, SelfCrossing, NonConvex-HShape, Rotated-90deg, UniqueOptimal", false,
    ". . . . E . .",
    "X | . . a/ . .",
    ". . Tbl . Dbl . .",
    "_ _ . . . _ _",
    ". . . . . . .",
    ". . . Tbl . . .",
    ". . . . . . ."),
```

### `#079` — `A61_Route_Cross_079`

- **Asset**: `Assets/Levels/MyPuzzles/Bank/A61_Route_Cross_079.asset` &nbsp;|&nbsp; **Batch**: `#10`
- **Difficulty**: **Tier A (61/100)** (Trace `15.8` + Mechanics `12.6` + Decision `32.8`)
- **Format**: `Route` &nbsp;|&nbsp; **Shape**: `Cross` (`8x8`)
- **Par**: **`7` taps** (turn `(3,4), (3,6), (4,1), (4,6)`) &nbsp;|&nbsp; **Target Exit(s)**: `(3,0)` &nbsp;|&nbsp; **Search Space**: `512` arrangements &nbsp;|&nbsp; **Solved Steps**: `15` (`2` revisited)
- **Mechanic Tags**: `Teleporter`, `Directional`, `Triangle`, `SelfCrossing`, `NonConvex-Cross`, `UniqueOptimal`

#### Aligned `GridText` Board
```text
_ _   . . .   .   _   _
_ _   . . .   .   _   _
. .   . . .   Dtl .   .
X .   . . Dbl t0  /   .
E Dbr . . .   t0  Tbl .
. .   . . .   .   .   .
_ _   . . .   .   _   _
_ _   . . .   .   _   _
```

#### Ready-to-Paste `StoryStarterPanel` C# Snippet
```csharp
new StoryStarterPanel("B079", "Facility Bank", StoryPanelKind.Route,
    "[Tier A | 61/100] Shape: Cross 8x8 | Par: 7 (turn (3,4),(3,6),(4,1),(4,6)) -> Target: (3,0) | Steps: 15 | Tags: Teleporter, Directional, Triangle, SelfCrossing, NonConvex-Cross, UniqueOptimal", false,
    "_ _ . . . . _ _",
    "_ _ . . . . _ _",
    ". . . . . Dtl . .",
    "X . . . Dbl t0 / .",
    "E Dbr . . . t0 Tbl .",
    ". . . . . . . .",
    "_ _ . . . . _ _",
    "_ _ . . . . _ _"),
```

## Tier B — Standard / Ramp-Up Facility (`35–54`)

### `#056` — `B48_Predict_Ring_056`

- **Asset**: `Assets/Levels/MyPuzzles/Bank/B48_Predict_Ring_056.asset` &nbsp;|&nbsp; **Batch**: `#7`
- **Difficulty**: **Tier B (48/100)** (Trace `20.5` + Mechanics `11.2` + Decision `16.7`)
- **Format**: `Predict` &nbsp;|&nbsp; **Shape**: `Ring` (`7x7`)
- **Answer Exit(s)**: `(2,6)` &nbsp;|&nbsp; **Beam Steps**: `13` &nbsp;|&nbsp; **Revisited Cells**: `4`
- **Mechanic Tags**: `SleeperWakeup`, `TunnelBounce`, `SelfCrossing`, `NonConvex-Ring`

#### Aligned `GridText` Board
```text
. .  . . . .  .
. .  . . . .  .
. -  . . . /  .
. .  . _ . .  .
. a\ . . \ .  .
. |  . . . a/ E
. .  . . . .  .
```

#### Ready-to-Paste `StoryStarterPanel` C# Snippet
```csharp
new StoryStarterPanel("B056", "Facility Bank", StoryPanelKind.Predict,
    "[Tier B | 48/100] Shape: Ring 7x7 | Predict Exits: (2,6) | Steps: 13 (Revisited: 4) | Tags: SleeperWakeup, TunnelBounce, SelfCrossing, NonConvex-Ring", false,
    ". . . . . . .",
    ". . . . . . .",
    ". - . . . / .",
    ". . . _ . . .",
    ". a\\ . . \\ . .",
    ". | . . . a/ E",
    ". . . . . . ."),
```

### `#032` — `B47_Predict_LShape_032`

- **Asset**: `Assets/Levels/MyPuzzles/Bank/B47_Predict_LShape_032.asset` &nbsp;|&nbsp; **Batch**: `#4`
- **Difficulty**: **Tier B (47/100)** (Trace `21.1` + Mechanics `14.2` + Decision `11.8`)
- **Format**: `Predict` &nbsp;|&nbsp; **Shape**: `LShape` (`7x7`) (rotated `90°` CW)
- **Answer Exit(s)**: `(0,2)` &nbsp;|&nbsp; **Beam Steps**: `14` &nbsp;|&nbsp; **Revisited Cells**: `4`
- **Mechanic Tags**: `SingleBeam-Labyrinth`, `SleeperWakeup`, `TunnelBounce`, `SelfCrossing`, `NonConvex-LShape`, `Rotated-90deg`, `InnerCourtyardEdge`

#### Aligned `GridText` Board
```text
. . .  .  . . .
. . .  .  / . .
. - .  .  . . .
. . .  a\ . . .
. . .  .  _ _ _
. \ a/ E  _ _ _
. . .  .  _ _ _
```

#### Ready-to-Paste `StoryStarterPanel` C# Snippet
```csharp
new StoryStarterPanel("B032", "Facility Bank", StoryPanelKind.Predict,
    "[Tier B | 47/100] Shape: LShape(90deg) 7x7 | Predict Exits: (0,2) | Steps: 14 (Revisited: 4) | Tags: SingleBeam-Labyrinth, SleeperWakeup, TunnelBounce, SelfCrossing, NonConvex-LShape, Rotated-90deg, InnerCourtyardEdge", false,
    ". . . . . . .",
    ". . . . / . .",
    ". - . . . . .",
    ". . . a\\ . . .",
    ". . . . _ _ _",
    ". \\ a/ E _ _ _",
    ". . . . _ _ _"),
```

### `#040` — `B45_Predict_Square_040`

- **Asset**: `Assets/Levels/MyPuzzles/Bank/B45_Predict_Square_040.asset` &nbsp;|&nbsp; **Batch**: `#5`
- **Difficulty**: **Tier B (45/100)** (Trace `22.4` + Mechanics `7.2` + Decision `15.1`)
- **Format**: `Predict` &nbsp;|&nbsp; **Shape**: `Square` (`7x7`)
- **Answer Exit(s)**: `(6,3)` &nbsp;|&nbsp; **Beam Steps**: `16` &nbsp;|&nbsp; **Revisited Cells**: `6`
- **Mechanic Tags**: `SingleBeam-Labyrinth`, `SleeperWakeup`, `TunnelBounce`, `SelfCrossing`

#### Aligned `GridText` Board
```text
. . .  .  . . .
. - .  .  . . .
. . a\ |  . . .
. . .  .  . . .
. . \  .  . . .
. \ .  a\ . . E
. . .  .  . . .
```

#### Ready-to-Paste `StoryStarterPanel` C# Snippet
```csharp
new StoryStarterPanel("B040", "Facility Bank", StoryPanelKind.Predict,
    "[Tier B | 45/100] Shape: Square 7x7 | Predict Exits: (6,3) | Steps: 16 (Revisited: 6) | Tags: SingleBeam-Labyrinth, SleeperWakeup, TunnelBounce, SelfCrossing", false,
    ". . . . . . .",
    ". - . . . . .",
    ". . a\\ | . . .",
    ". . . . . . .",
    ". . \\ . . . .",
    ". \\ . a\\ . . E",
    ". . . . . . ."),
```

### `#088` — `B43_Predict_Notch_088`

- **Asset**: `Assets/Levels/MyPuzzles/Bank/B43_Predict_Notch_088.asset` &nbsp;|&nbsp; **Batch**: `#11`
- **Difficulty**: **Tier B (43/100)** (Trace `14.8` + Mechanics `14.2` + Decision `14.3`)
- **Format**: `Predict` &nbsp;|&nbsp; **Shape**: `Notch` (`7x7`)
- **Answer Exit(s)**: `(3,6)` &nbsp;|&nbsp; **Beam Steps**: `9` &nbsp;|&nbsp; **Revisited Cells**: `3`
- **Mechanic Tags**: `SleeperWakeup`, `TunnelBounce`, `SelfCrossing`, `NonConvex-Notch`, `InnerCourtyardEdge`

#### Aligned `GridText` Board
```text
. .  . _ _  _  _
. .  . _ _  _  _
. /  . . E  .  .
. .  . . a/ a\ .
. \  | . /  .  .
. a\ . . .  .  .
. .  . . .  .  .
```

#### Ready-to-Paste `StoryStarterPanel` C# Snippet
```csharp
new StoryStarterPanel("B088", "Facility Bank", StoryPanelKind.Predict,
    "[Tier B | 43/100] Shape: Notch 7x7 | Predict Exits: (3,6) | Steps: 9 (Revisited: 3) | Tags: SleeperWakeup, TunnelBounce, SelfCrossing, NonConvex-Notch, InnerCourtyardEdge", false,
    ". . . _ _ _ _",
    ". . . _ _ _ _",
    ". / . . E . .",
    ". . . . a/ a\\ .",
    ". \\ | . / . .",
    ". a\\ . . . . .",
    ". . . . . . ."),
```

### `#024` — `B41_Predict_Square_024`

- **Asset**: `Assets/Levels/MyPuzzles/Bank/B41_Predict_Square_024.asset` &nbsp;|&nbsp; **Batch**: `#3`
- **Difficulty**: **Tier B (41/100)** (Trace `22.4` + Mechanics `10` + Decision `8.5`)
- **Format**: `Predict` &nbsp;|&nbsp; **Shape**: `Square` (`6x6`)
- **Answer Exit(s)**: `(4,0)` &nbsp;|&nbsp; **Beam Steps**: `16` &nbsp;|&nbsp; **Revisited Cells**: `4`
- **Mechanic Tags**: `SingleBeam-Labyrinth`, `Teleporter`, `SelfCrossing`

#### Aligned `GridText` Board
```text
. . .  .  .  .
. . /  .  .  E
. . .  -  .  .
. . t2 t0 t2 .
. . t0 .  /  .
. . .  .  .  .
```

#### Ready-to-Paste `StoryStarterPanel` C# Snippet
```csharp
new StoryStarterPanel("B024", "Facility Bank", StoryPanelKind.Predict,
    "[Tier B | 41/100] Shape: Square 6x6 | Predict Exits: (4,0) | Steps: 16 (Revisited: 4) | Tags: SingleBeam-Labyrinth, Teleporter, SelfCrossing", false,
    ". . . . . .",
    ". . / . . E",
    ". . . - . .",
    ". . t2 t0 t2 .",
    ". . t0 . / .",
    ". . . . . ."),
```

### `#064` — `B41_Predict_Square_064`

- **Asset**: `Assets/Levels/MyPuzzles/Bank/B41_Predict_Square_064.asset` &nbsp;|&nbsp; **Batch**: `#8`
- **Difficulty**: **Tier B (41/100)** (Trace `22.4` + Mechanics `7.2` + Decision `11`)
- **Format**: `Predict` &nbsp;|&nbsp; **Shape**: `Square` (`6x6`)
- **Answer Exit(s)**: `(3,5)` &nbsp;|&nbsp; **Beam Steps**: `16` &nbsp;|&nbsp; **Revisited Cells**: `5`
- **Mechanic Tags**: `SingleBeam-Labyrinth`, `SleeperWakeup`, `TunnelBounce`, `SelfCrossing`

#### Aligned `GridText` Board
```text
. .  .  . . .
. /  .  . | .
. .  a\ . . .
. a\ a/ . . .
. .  .  . / .
. E  .  . . .
```

#### Ready-to-Paste `StoryStarterPanel` C# Snippet
```csharp
new StoryStarterPanel("B064", "Facility Bank", StoryPanelKind.Predict,
    "[Tier B | 41/100] Shape: Square 6x6 | Predict Exits: (3,5) | Steps: 16 (Revisited: 5) | Tags: SingleBeam-Labyrinth, SleeperWakeup, TunnelBounce, SelfCrossing", false,
    ". . . . . .",
    ". / . . | .",
    ". . a\\ . . .",
    ". a\\ a/ . . .",
    ". . . . / .",
    ". E . . . ."),
```

### `#072` — `B41_Predict_HShape_072`

- **Asset**: `Assets/Levels/MyPuzzles/Bank/B41_Predict_HShape_072.asset` &nbsp;|&nbsp; **Batch**: `#9`
- **Difficulty**: **Tier B (41/100)** (Trace `23.7` + Mechanics `11.2` + Decision `6`)
- **Format**: `Predict` &nbsp;|&nbsp; **Shape**: `HShape` (`6x6`) (rotated `90°` CW)
- **Answer Exit(s)**: `(5,3)` &nbsp;|&nbsp; **Beam Steps**: `18` &nbsp;|&nbsp; **Revisited Cells**: `7`
- **Mechanic Tags**: `SingleBeam-Labyrinth`, `SleeperWakeup`, `TunnelBounce`, `SelfCrossing`, `NonConvex-HShape`, `Rotated-90deg`

#### Aligned `GridText` Board
```text
. . . .  . .
. . / a\ . E
_ . . .  . _
_ . . .  . _
. . \ .  | .
. . . .  . .
```

#### Ready-to-Paste `StoryStarterPanel` C# Snippet
```csharp
new StoryStarterPanel("B072", "Facility Bank", StoryPanelKind.Predict,
    "[Tier B | 41/100] Shape: HShape(90deg) 6x6 | Predict Exits: (5,3) | Steps: 18 (Revisited: 7) | Tags: SingleBeam-Labyrinth, SleeperWakeup, TunnelBounce, SelfCrossing, NonConvex-HShape, Rotated-90deg", false,
    ". . . . . .",
    ". . / a\\ . E",
    "_ . . . . _",
    "_ . . . . _",
    ". . \\ . | .",
    ". . . . . ."),
```

### `#048` — `B40_Predict_Cross_048`

- **Asset**: `Assets/Levels/MyPuzzles/Bank/B40_Predict_Cross_048.asset` &nbsp;|&nbsp; **Batch**: `#6`
- **Difficulty**: **Tier B (40/100)** (Trace `18.5` + Mechanics `14.2` + Decision `6.9`)
- **Format**: `Predict` &nbsp;|&nbsp; **Shape**: `Cross` (`6x6`)
- **Answer Exit(s)**: `(1,1)` &nbsp;|&nbsp; **Beam Steps**: `10` &nbsp;|&nbsp; **Revisited Cells**: `4`
- **Mechanic Tags**: `SleeperWakeup`, `TunnelBounce`, `SelfCrossing`, `NonConvex-Cross`, `InnerCourtyardEdge`

#### Aligned `GridText` Board
```text
_ _ E  . _ _
_ . a\ . . _
. . .  . - .
. . .  . . .
_ . \  | . _
_ _ .  . _ _
```

#### Ready-to-Paste `StoryStarterPanel` C# Snippet
```csharp
new StoryStarterPanel("B048", "Facility Bank", StoryPanelKind.Predict,
    "[Tier B | 40/100] Shape: Cross 6x6 | Predict Exits: (1,1) | Steps: 10 (Revisited: 4) | Tags: SleeperWakeup, TunnelBounce, SelfCrossing, NonConvex-Cross, InnerCourtyardEdge", false,
    "_ _ E . _ _",
    "_ . a\\ . . _",
    ". . . . - .",
    ". . . . . .",
    "_ . \\ | . _",
    "_ _ . . _ _"),
```

### `#080` — `B40_Predict_UShape_080`

- **Asset**: `Assets/Levels/MyPuzzles/Bank/B40_Predict_UShape_080.asset` &nbsp;|&nbsp; **Batch**: `#10`
- **Difficulty**: **Tier B (40/100)** (Trace `22.4` + Mechanics `7.6` + Decision `10.2`)
- **Format**: `Predict` &nbsp;|&nbsp; **Shape**: `UShape` (`6x6`) (rotated `90°` CW)
- **Answer Exit(s)**: `(0,2)` &nbsp;|&nbsp; **Beam Steps**: `16` &nbsp;|&nbsp; **Revisited Cells**: `6`
- **Mechanic Tags**: `SingleBeam-Labyrinth`, `Directional`, `TunnelBounce`, `SelfCrossing`, `NonConvex-UShape`, `Rotated-90deg`

#### Aligned `GridText` Board
```text
. . . .   . .
. | . \   - .
. . . .   . _
. / . .   . _
. . \ Dbr . .
. . . E   . .
```

#### Ready-to-Paste `StoryStarterPanel` C# Snippet
```csharp
new StoryStarterPanel("B080", "Facility Bank", StoryPanelKind.Predict,
    "[Tier B | 40/100] Shape: UShape(90deg) 6x6 | Predict Exits: (0,2) | Steps: 16 (Revisited: 6) | Tags: SingleBeam-Labyrinth, Directional, TunnelBounce, SelfCrossing, NonConvex-UShape, Rotated-90deg", false,
    ". . . . . .",
    ". | . \\ - .",
    ". . . . . _",
    ". / . . . _",
    ". . \\ Dbr . .",
    ". . . E . ."),
```
