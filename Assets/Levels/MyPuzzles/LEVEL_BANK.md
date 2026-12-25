# Facility Mode Level Bank — Intersecting Wing Edition (`Assets/Levels/MyPuzzles`)

> **Organized by *Order of the Sinking Star* Wing & Intersection Topology** — Every puzzle in this bank (`208` total) has passed `StoryPanelSpec.Validate()` with **0 errors and 0 warnings**, is sorted within its wing/intersection by difficulty score (`0–100`, Tiers `S` / `A` / `B`), and carries a searchable wing prefix (`0W_`, `1W_`, `2W_`, `3W_`, `4W_Core`, `5W_Core`) right in its Unity asset name.

## Quick Plug-In Workflow (`LaserTrace > Panel Studio → Mine`)

1. Open **`LaserTrace > Panel Studio`** and click the **`Mine`** tab.
2. Type any **Wing Prefix** into the Panel Studio search box to filter instantly:
   - **Pure Spokes (`1` mechanic)**: `0W_Mirrors`, `1W_Relay`, `1W_Clock`, `1W_Prism`, `1W_Sleep`, `1W_Echo`, `1W_Glass`
   - **Star-Ring Neighbor Intersections (`2` mechanics)**: `2W_Relay-Clock`, `2W_Clock-Prism`, `2W_Prism-Sleep`, `2W_Sleep-Echo`, `2W_Echo-Glass`, `2W_Relay-Glass`
   - **Cross-Chord Bridges (`2` mechanics)**: `2W_Relay-Prism`, `2W_Relay-Sleep`, `2W_Relay-Echo`, `2W_Clock-Sleep`, `2W_Clock-Echo`, `2W_Clock-Glass`, `2W_Prism-Echo`, `2W_Prism-Glass`, `2W_Sleep-Glass`
   - **Inner Confluences & Core**: `3W_` (3-mechanic confluences), `4W_Core` / `5W_Core` (central Singularity Core)
3. Click a puzzle, set **`Powered By`** to the comma-separated upstream wing capstones (e.g. `R4,C4` for a dual-cable `AND`-gate intersection!), click the Facility mini-map, and press **`Place / move this puzzle here` → `Rebuild facility scene now`**.

## Bank Overview

| Depth Layer | Description | Puzzles | Folder Root |
| :--- | :--- | :---: | :--- |
| **Depth 0 — Pure Mirrors** | Baseline `/` `\` `#` + non-convex room cutouts | `2` | `Bank/0_PureMirrors/` |
| **Depth 1 — Pure Spokes** | All 6 primary mechanics in strict single-mechanic isolation | `24` | `Bank/1_PureSpokes/<Spoke>/` |
| **Depth 2A — Star-Ring Intersections** | The 6 adjacent spoke intersections around the outer ring | `42` | `Bank/2_Intersections/<A>_x_<B>/` |
| **Depth 2B — Cross-Chord Intersections** | All 9 non-adjacent pairwise spoke bridges | `42` | `Bank/2_Intersections/<A>_x_<B>/` |
| **Depth 3 — 3-Way Confluences** | Inner ring rooms combining 3 spokes | `52` | `Bank/3_Confluences/<A>_x_<B>_x_<C>/` |
| **Depth 4+ — Singularity Core** | Central 4- and 5-mechanic capstones | `46` | `Bank/4_SingularityCore/` |
| **Total Bank** | Tiers: **S** `95` \| **A** `91` \| **B** `22` \| **C** `0` &nbsp;·&nbsp; Updated `2026-12-24T01:36:17Z` | **`208`** | `Assets/Levels/MyPuzzles/Bank/` |

## Wing & Intersection Directory

| Layer | Wing / Intersection | Panel Studio Filter | Folder | Count | Score Range | Modes (`P`/`R`/`B`) | Cable Gate (`poweredBy`) |
| :---: | :--- | :--- | :--- | :---: | :---: | :---: | :--- |
| `0-Base` | **Pure Mirrors & Architecture** | `0W_Mirrors` | `Bank/0_PureMirrors/` | **2** | `44–63` | `1` / `1` / `0` | Entrance (E1) |
| `1-Spoke` | **Spoke: Relay** | `1W_Relay` | `Bank/1_PureSpokes/Relay/` | **4** | `54–60` | `1` / `2` / `1` | Relay Spoke Entry |
| `1-Spoke` | **Spoke: Clockwork** | `1W_Clock` | `Bank/1_PureSpokes/Clockwork/` | **4** | `57–83` | `1` / `2` / `1` | Clockwork Spoke Entry |
| `1-Spoke` | **Spoke: Prism** | `1W_Prism` | `Bank/1_PureSpokes/Prism/` | **4** | `65–74` | `2` / `2` / `0` | Prism Spoke Entry |
| `1-Spoke` | **Spoke: Sleepers** | `1W_Sleep` | `Bank/1_PureSpokes/Sleepers/` | **4** | `61–80` | `1` / `2` / `1` | Sleepers Spoke Entry |
| `1-Spoke` | **Spoke: Echoes** | `1W_Echo` | `Bank/1_PureSpokes/Echoes/` | **4** | `40–62` | `1` / `2` / `1` | Echoes Spoke Entry |
| `1-Spoke` | **Spoke: GlassWedge** | `1W_Glass` | `Bank/1_PureSpokes/GlassWedge/` | **4** | `58–69` | `1` / `2` / `1` | GlassWedge Spoke Entry |
| `2A-Ring` | **Relay × Clockwork (Star-Ring Neighbor)** | `2W_Relay-Clock` | `Bank/2_Intersections/Relay_x_Clockwork/` | **5** | `58–76` | `2` / `2` / `1` | Relay + Clockwork (AND-gate) |
| `2A-Ring` | **Clockwork × Prism (Star-Ring Neighbor)** | `2W_Clock-Prism` | `Bank/2_Intersections/Clockwork_x_Prism/` | **5** | `79–82` | `2` / `3` / `0` | Clockwork + Prism (AND-gate) |
| `2A-Ring` | **Prism × Sleepers (Star-Ring Neighbor)** | `2W_Prism-Sleep` | `Bank/2_Intersections/Prism_x_Sleepers/` | **5** | `72–84` | `2` / `3` / `0` | Prism + Sleepers (AND-gate) |
| `2A-Ring` | **Sleepers × Echoes (Star-Ring Neighbor)** | `2W_Sleep-Echo` | `Bank/2_Intersections/Sleepers_x_Echoes/` | **13** | `40–48` | `13` / `0` / `0` | Sleepers + Echoes (AND-gate) |
| `2A-Ring` | **Echoes × GlassWedge (Star-Ring Neighbor)** | `2W_Echo-Glass` | `Bank/2_Intersections/Echoes_x_GlassWedge/` | **5** | `40–63` | `2` / `2` / `1` | Echoes + GlassWedge (AND-gate) |
| `2A-Ring` | **Relay × GlassWedge (Star-Ring Neighbor)** | `2W_Relay-Glass` | `Bank/2_Intersections/Relay_x_GlassWedge/` | **9** | `61–73` | `0` / `3` / `6` | Relay + GlassWedge (AND-gate) |
| `2B-Chord` | **Clockwork × GlassWedge (Cross-Chord Bridge)** | `2W_Clock-Glass` | `Bank/2_Intersections/Clockwork_x_GlassWedge/` | **5** | `81–95` | `0` / `0` / `5` | Clockwork + GlassWedge (AND-gate) |
| `2B-Chord` | **Clockwork × Sleepers (Cross-Chord Bridge)** | `2W_Clock-Sleep` | `Bank/2_Intersections/Clockwork_x_Sleepers/` | **4** | `63–80` | `1` / `2` / `1` | Clockwork + Sleepers (AND-gate) |
| `2B-Chord` | **Clockwork × Echoes (Cross-Chord Bridge)** | `2W_Clock-Echo` | `Bank/2_Intersections/Clockwork_x_Echoes/` | **4** | `58–72` | `1` / `2` / `1` | Clockwork + Echoes (AND-gate) |
| `2B-Chord` | **Prism × Echoes (Cross-Chord Bridge)** | `2W_Prism-Echo` | `Bank/2_Intersections/Prism_x_Echoes/` | **4** | `57–70` | `2` / `2` / `0` | Prism + Echoes (AND-gate) |
| `2B-Chord` | **Prism × GlassWedge (Cross-Chord Bridge)** | `2W_Prism-Glass` | `Bank/2_Intersections/Prism_x_GlassWedge/` | **4** | `74–78` | `2` / `2` / `0` | Prism + GlassWedge (AND-gate) |
| `2B-Chord` | **Relay × Echoes (Cross-Chord Bridge)** | `2W_Relay-Echo` | `Bank/2_Intersections/Relay_x_Echoes/` | **4** | `41–57` | `2` / `1` / `1` | Relay + Echoes (AND-gate) |
| `2B-Chord` | **Relay × Prism (Cross-Chord Bridge)** | `2W_Relay-Prism` | `Bank/2_Intersections/Relay_x_Prism/` | **4** | `70–79` | `2` / `2` / `0` | Relay + Prism (AND-gate) |
| `2B-Chord` | **Relay × Sleepers (Cross-Chord Bridge)** | `2W_Relay-Sleep` | `Bank/2_Intersections/Relay_x_Sleepers/` | **4** | `65–80` | `1` / `2` / `1` | Relay + Sleepers (AND-gate) |
| `2B-Chord` | **Sleepers × GlassWedge (Cross-Chord Bridge)** | `2W_Sleep-Glass` | `Bank/2_Intersections/Sleepers_x_GlassWedge/` | **9** | `62–73` | `0` / `1` / `8` | Sleepers + GlassWedge (AND-gate) |
| `3-Triad` | **Relay × Clockwork × GlassWedge (3-Way Confluence)** | `3W_Relay-Clock-Glass` | `Bank/3_Confluences/Relay_x_Clockwork_x_GlassWedge/` | **3** | `80–95` | `0` / `0` / `3` | Relay + Clockwork + GlassWedge |
| `3-Triad` | **Clockwork × Prism × GlassWedge (3-Way Confluence)** | `3W_Clock-Prism-Glass` | `Bank/3_Confluences/Clockwork_x_Prism_x_GlassWedge/` | **9** | `64–100` | `3` / `6` / `0` | Clockwork + Prism + GlassWedge |
| `3-Triad` | **Clockwork × Sleepers × GlassWedge (3-Way Confluence)** | `3W_Clock-Sleep-Glass` | `Bank/3_Confluences/Clockwork_x_Sleepers_x_GlassWedge/` | **20** | `67–100` | `0` / `9` / `11` | Clockwork + Sleepers + GlassWedge |
| `3-Triad` | **Relay × Sleepers × GlassWedge (3-Way Confluence)** | `3W_Relay-Sleep-Glass` | `Bank/3_Confluences/Relay_x_Sleepers_x_GlassWedge/` | **3** | `66–71` | `0` / `3` / `0` | Relay + Sleepers + GlassWedge |
| `3-Triad` | **Clockwork × Sleepers × Echoes (3-Way Confluence)** | `3W_Clock-Sleep-Echo` | `Bank/3_Confluences/Clockwork_x_Sleepers_x_Echoes/` | **1** | `62–62` | `1` / `0` / `0` | Clockwork + Sleepers + Echoes |
| `3-Triad` | **Clockwork × Prism × Echoes (3-Way Confluence)** | `3W_Clock-Prism-Echo` | `Bank/3_Confluences/Clockwork_x_Prism_x_Echoes/` | **3** | `62–69` | `3` / `0` / `0` | Clockwork + Prism + Echoes |
| `3-Triad` | **Sleepers × Echoes × GlassWedge (3-Way Confluence)** | `3W_Sleep-Echo-Glass` | `Bank/3_Confluences/Sleepers_x_Echoes_x_GlassWedge/` | **8** | `62–70` | `0` / `8` / `0` | Sleepers + Echoes + GlassWedge |
| `3-Triad` | **Relay × Clockwork × Prism (3-Way Confluence)** | `3W_Relay-Clock-Prism` | `Bank/3_Confluences/Relay_x_Clockwork_x_Prism/` | **1** | `67–67` | `1` / `0` / `0` | Relay + Clockwork + Prism |
| `3-Triad` | **Relay × Prism × Echoes (3-Way Confluence)** | `3W_Relay-Prism-Echo` | `Bank/3_Confluences/Relay_x_Prism_x_Echoes/` | **1** | `66–66` | `1` / `0` / `0` | Relay + Prism + Echoes |
| `3-Triad` | **Relay × Prism × GlassWedge (3-Way Confluence)** | `3W_Relay-Prism-Glass` | `Bank/3_Confluences/Relay_x_Prism_x_GlassWedge/` | **3** | `66–69` | `3` / `0` / `0` | Relay + Prism + GlassWedge |
| `4-Core` | **Central Singularity Core (4–5 Mechanics)** | `4W_Core` | `Bank/4_SingularityCore/` | **46** | `63–97` | `24` / `21` / `1` | Relay + Clockwork + Sleepers + GlassWedge |

---

## Pure Mirrors & Architecture (`0W_Mirrors` — 2 Puzzles)

- **Folder**: `Assets/Levels/MyPuzzles/Bank/0_PureMirrors/` &nbsp;|&nbsp; **Panel Studio Search**: `0W_Mirrors` &nbsp;|&nbsp; **Recommended Gate**: `Entrance (E1)`

| ID | Asset Name | Tier / Score | Kind | Shape & Size | Par / Exits | Steps (Rev) | Key Mechanics |
| :---: | :--- | :---: | :---: | :--- | :--- | :---: | :--- |
| `137` | `0W_Mirrors_A63_Route_Notch_137` | **A (`63`)** | `Route` | `Notch` `8x8` | **Par 6** (`1` exit) | `21` (`4`) | SelfCrossing, NonConvex-Notch, UniqueOptimal |
| `138` | `0W_Mirrors_B44_Predict_Cross_138` | **B (`44`)** | `Predict` | `Cross` `9x9` | 1 exit(s): `(2,1)` | `26` (`4`) | SelfCrossing, NonConvex-Cross, InnerCourtyardEdge |

<details><summary><b>#137 — 0W_Mirrors_A63_Route_Notch_137</b> &nbsp;·&nbsp; Tier <b>A (63/100)</b> &nbsp;·&nbsp; <code>Route</code> &nbsp;·&nbsp; <code>Notch 8x8</code></summary>

- **Asset Path**: `Assets/Levels/MyPuzzles/Bank/0_PureMirrors/0W_Mirrors_A63_Route_Notch_137.asset`
- **Score Breakdown**: Trace `25.6` + Mechanics `4` + Decision `33.5` = **`63/100`**
- **Solution**: **Par `6`** — turn `(3,4), (4,2), (5,2), (5,4), (6,3), (6,5)` → Targets `(3,7)` (`1024` arrangements)

```text
. . . . _ _ _ _
. . . . _ _ _ _
. . / . . . . .
. . . / / / . X
. . \ . . . . E
. . / . \ . . .
. \ . / . \ . .
. . . . . . . .
```

```csharp
new StoryStarterPanel("B137", "Pure Mirrors & Architecture", StoryPanelKind.Route,
    "[0W_Mirrors | Tier A 63/100] Wing: Pure Mirrors & Architecture | Shape: Notch 8x8 | Par: 6 (turn (3,4),(4,2),(5,2),(5,4),(6,3),(6,5)) -> (3,7) | Steps: 21 (rev 4)", false,
    ". . . . _ _ _ _",
    ". . . . _ _ _ _",
    ". . / . . . . .",
    ". . . / / / . X",
    ". . \\ . . . . E",
    ". . / . \\ . . .",
    ". \\ . / . \\ . .",
    ". . . . . . . ."),
```
</details>

<details><summary><b>#138 — 0W_Mirrors_B44_Predict_Cross_138</b> &nbsp;·&nbsp; Tier <b>B (44/100)</b> &nbsp;·&nbsp; <code>Predict</code> &nbsp;·&nbsp; <code>Cross 9x9</code></summary>

- **Asset Path**: `Assets/Levels/MyPuzzles/Bank/0_PureMirrors/0W_Mirrors_B44_Predict_Cross_138.asset`
- **Score Breakdown**: Trace `28.9` + Mechanics `7` + Decision `7.6` = **`44/100`**
- **Simulated Exits**: `(2,1)` (`26` steps, `4` revisited cells)

```text
_ _ . . . . . _ _
_ _ . / \ . . _ _
. . . \ . . \ . .
. . . / . . . . E
. \ . . / . . . .
. . . \ . . / . .
. . . . . . . . .
_ _ . . . . . _ _
_ _ . . . . . _ _
```

```csharp
new StoryStarterPanel("B138", "Pure Mirrors & Architecture", StoryPanelKind.Predict,
    "[0W_Mirrors | Tier B 44/100] Wing: Pure Mirrors & Architecture | Shape: Cross 9x9 | Exits: (2,1) | Steps: 26 (rev 4)", false,
    "_ _ . . . . . _ _",
    "_ _ . / \\ . . _ _",
    ". . . \\ . . \\ . .",
    ". . . / . . . . E",
    ". \\ . . / . . . .",
    ". . . \\ . . / . .",
    ". . . . . . . . .",
    "_ _ . . . . . _ _",
    "_ _ . . . . . _ _"),
```
</details>

---

## Spoke: Relay (`1W_Relay` — 4 Puzzles)

- **Folder**: `Assets/Levels/MyPuzzles/Bank/1_PureSpokes/Relay/` &nbsp;|&nbsp; **Panel Studio Search**: `1W_Relay` &nbsp;|&nbsp; **Recommended Gate**: `Relay Spoke Entry`

| ID | Asset Name | Tier / Score | Kind | Shape & Size | Par / Exits | Steps (Rev) | Key Mechanics |
| :---: | :--- | :---: | :---: | :--- | :--- | :---: | :--- |
| `139` | `1W_Relay_A60_Route_Square_139` | **A (`60`)** | `Route` | `Square` `8x8` | **Par 3** (`1` exit) | `26` (`4`) | Teleporter, SelfCrossing, UniqueOptimal |
| `142` | `1W_Relay_A60_Route_Square_142` | **A (`60`)** | `Route` | `Square` `7x7` | **Par 4** (`1` exit) | `21` (`7`) | Teleporter, SelfCrossing, UniqueOptimal |
| `141` | `1W_Relay_A59_Branch_TShape_141` | **A (`59`)** | `Branch` | `TShape` `8x8` | **Branch** (`4` @ `3/4/4/5t`) | `18` (`1`) | Teleporter, SelfCrossing, NonConvex-TShape, Rotated-90deg, InnerCourtyardEdge, 4-WayBranch |
| `140` | `1W_Relay_B54_Predict_Cross_140` | **B (`54`)** | `Predict` | `Cross` `8x8` | 1 exit(s): `(7,4)` | `19` (`4`) | Teleporter, SelfCrossing, NonConvex-Cross |

<details><summary><b>#139 — 1W_Relay_A60_Route_Square_139</b> &nbsp;·&nbsp; Tier <b>A (60/100)</b> &nbsp;·&nbsp; <code>Route</code> &nbsp;·&nbsp; <code>Square 8x8</code></summary>

- **Asset Path**: `Assets/Levels/MyPuzzles/Bank/1_PureSpokes/Relay/1W_Relay_A60_Route_Square_139.asset`
- **Score Breakdown**: Trace `28.9` + Mechanics `12.5` + Decision `18.4` = **`60/100`**
- **Solution**: **Par `3`** — turn `(1,6), (2,5), (3,4)` → Targets `(4,7)` (`8` arrangements)

```text
. . . . . . . .
. . . t2 . . / .
. . . . t3 \ t2 .
. t1 . . / . t0 .
. . t0 . . . . X
. . . . . . . .
. t3 . t1 . . . .
. . . . . E . .
```

```csharp
new StoryStarterPanel("B139", "Spoke: Relay", StoryPanelKind.Route,
    "[1W_Relay | Tier A 60/100] Wing: Spoke: Relay | Shape: Square 8x8 | Par: 3 (turn (1,6),(2,5),(3,4)) -> (4,7) | Steps: 26 (rev 4)", false,
    ". . . . . . . .",
    ". . . t2 . . / .",
    ". . . . t3 \\ t2 .",
    ". t1 . . / . t0 .",
    ". . t0 . . . . X",
    ". . . . . . . .",
    ". t3 . t1 . . . .",
    ". . . . . E . ."),
```
</details>

<details><summary><b>#142 — 1W_Relay_A60_Route_Square_142</b> &nbsp;·&nbsp; Tier <b>A (60/100)</b> &nbsp;·&nbsp; <code>Route</code> &nbsp;·&nbsp; <code>Square 7x7</code></summary>

- **Asset Path**: `Assets/Levels/MyPuzzles/Bank/1_PureSpokes/Relay/1W_Relay_A60_Route_Square_142.asset`
- **Score Breakdown**: Trace `25.6` + Mechanics `10` + Decision `24.6` = **`60/100`**
- **Solution**: **Par `4`** — turn `(1,5), (2,2), (3,4), (5,2)` → Targets `(0,4)` (`128` arrangements)

```text
. . . E X . .
. . t1 . / / .
. . / . . t1 .
. . t0 . \ . .
. . . . . . .
. \ / t0 \ . .
. . . . . . .
```

```csharp
new StoryStarterPanel("B142", "Spoke: Relay", StoryPanelKind.Route,
    "[1W_Relay | Tier A 60/100] Wing: Spoke: Relay | Shape: Square 7x7 | Par: 4 (turn (1,5),(2,2),(3,4),(5,2)) -> (0,4) | Steps: 21 (rev 7)", false,
    ". . . E X . .",
    ". . t1 . / / .",
    ". . / . . t1 .",
    ". . t0 . \\ . .",
    ". . . . . . .",
    ". \\ / t0 \\ . .",
    ". . . . . . ."),
```
</details>

<details><summary><b>#141 — 1W_Relay_A59_Branch_TShape_141</b> &nbsp;·&nbsp; Tier <b>A (59/100)</b> &nbsp;·&nbsp; <code>Branch</code> &nbsp;·&nbsp; <code>TShape 8x8</code></summary>

- **Asset Path**: `Assets/Levels/MyPuzzles/Bank/1_PureSpokes/Relay/1W_Relay_A59_Branch_TShape_141.asset`
- **Score Breakdown**: Trace `14.7` + Mechanics `12` + Decision `32.5` = **`59/100`**
- **Branch Targets**: `(1,4), (2,7), (3,7), (6,4)` (min taps per branch: `3 / 4 / 4 / 5`, `128` arrangements)

```text
_ _ _ _ . E . .
_ _ _ _ X . . .
. . . . \ . \ X
. . \ t0 \ . . X
. . \ \ . . . .
. . . . . . . .
_ _ _ _ X t0 \ .
_ _ _ _ . . . .
```

```csharp
new StoryStarterPanel("B141", "Spoke: Relay", StoryPanelKind.Branch,
    "[1W_Relay | Tier A 59/100] Wing: Spoke: Relay | Shape: TShape 8x8 | Branch (4 exits @ 3/4/4/5t) -> (1,4),(2,7),(3,7),(6,4) | Steps: 18 (rev 1)", false,
    "_ _ _ _ . E . .",
    "_ _ _ _ X . . .",
    ". . . . \\ . \\ X",
    ". . \\ t0 \\ . . X",
    ". . \\ \\ . . . .",
    ". . . . . . . .",
    "_ _ _ _ X t0 \\ .",
    "_ _ _ _ . . . ."),
```
</details>

<details><summary><b>#140 — 1W_Relay_B54_Predict_Cross_140</b> &nbsp;·&nbsp; Tier <b>B (54/100)</b> &nbsp;·&nbsp; <code>Predict</code> &nbsp;·&nbsp; <code>Cross 8x8</code></summary>

- **Asset Path**: `Assets/Levels/MyPuzzles/Bank/1_PureSpokes/Relay/1W_Relay_B54_Predict_Cross_140.asset`
- **Score Breakdown**: Trace `24.4` + Mechanics `19` + Decision `11` = **`54/100`**
- **Simulated Exits**: `(7,4)` (`19` steps, `4` revisited cells)

```text
_ _ . . . . _ _
_ _ . . . . _ _
. . / t0 . \ . .
. / . t1 . . . E
. . / . t1 t2 . .
. . \ . \ t0 . .
_ _ . . t2 . _ _
_ _ . . . . _ _
```

```csharp
new StoryStarterPanel("B140", "Spoke: Relay", StoryPanelKind.Predict,
    "[1W_Relay | Tier B 54/100] Wing: Spoke: Relay | Shape: Cross 8x8 | Exits: (7,4) | Steps: 19 (rev 4)", false,
    "_ _ . . . . _ _",
    "_ _ . . . . _ _",
    ". . / t0 . \\ . .",
    ". / . t1 . . . E",
    ". . / . t1 t2 . .",
    ". . \\ . \\ t0 . .",
    "_ _ . . t2 . _ _",
    "_ _ . . . . _ _"),
```
</details>

---

## Spoke: Clockwork (`1W_Clock` — 4 Puzzles)

- **Folder**: `Assets/Levels/MyPuzzles/Bank/1_PureSpokes/Clockwork/` &nbsp;|&nbsp; **Panel Studio Search**: `1W_Clock` &nbsp;|&nbsp; **Recommended Gate**: `Clockwork Spoke Entry`

| ID | Asset Name | Tier / Score | Kind | Shape & Size | Par / Exits | Steps (Rev) | Key Mechanics |
| :---: | :--- | :---: | :---: | :--- | :--- | :---: | :--- |
| `146` | `1W_Clock_S83_Route_Cross_146` | **S (`83`)** | `Route` | `Cross` `8x8` | **Par 5** (`1` exit) | `25` (`4`) | CCW-Rotator, SelfCrossing, NonConvex-Cross, UniqueOptimal |
| `145` | `1W_Clock_S75_Branch_LShape_145` | **S (`75`)** | `Branch` | `LShape` `7x7` | **Branch** (`4` @ `3/2/4/3t`) | `15` (`2`) | DualRotator-CW+CCW, SelfCrossing, NonConvex-LShape, Rotated-180deg, InnerCourtyardEdge, 4-WayBranch |
| `143` | `1W_Clock_A69_Route_Square_143` | **A (`69`)** | `Route` | `Square` `9x9` | **Par 3** (`1` exit) | `18` (`1`) | DualRotator-CW+CCW, SelfCrossing, UniqueOptimal |
| `144` | `1W_Clock_A57_Predict_Notch_144` | **A (`57`)** | `Predict` | `Notch` `8x8` | 1 exit(s): `(7,5)` | `13` (`1`) | DualRotator-CW+CCW, SelfCrossing, NonConvex-Notch |

<details><summary><b>#146 — 1W_Clock_S83_Route_Cross_146</b> &nbsp;·&nbsp; Tier <b>S (83/100)</b> &nbsp;·&nbsp; <code>Route</code> &nbsp;·&nbsp; <code>Cross 8x8</code></summary>

- **Asset Path**: `Assets/Levels/MyPuzzles/Bank/1_PureSpokes/Clockwork/1W_Clock_S83_Route_Cross_146.asset`
- **Score Breakdown**: Trace `28.2` + Mechanics `26.5` + Decision `28` = **`83/100`**
- **Solution**: **Par `5`** — turn `(2,2), (2,5), (3,1), (4,1), (5,5)` → Targets `(3,7)` (`128` arrangements)

```text
_ _ . . . . _ _
_ _ . . r . _ _
. . \ . r \ . .
. / r . r . . X
. \ \ . r . . E
. . / . . / . .
_ _ . r . . _ _
_ _ . . . . _ _
```

```csharp
new StoryStarterPanel("B146", "Spoke: Clockwork", StoryPanelKind.Route,
    "[1W_Clock | Tier S 83/100] Wing: Spoke: Clockwork | Shape: Cross 8x8 | Par: 5 (turn (2,2),(2,5),(3,1),(4,1),(5,5)) -> (3,7) | Steps: 25 (rev 4)", false,
    "_ _ . . . . _ _",
    "_ _ . . r . _ _",
    ". . \\ . r \\ . .",
    ". / r . r . . X",
    ". \\ \\ . r . . E",
    ". . / . . / . .",
    "_ _ . r . . _ _",
    "_ _ . . . . _ _"),
```
</details>

<details><summary><b>#145 — 1W_Clock_S75_Branch_LShape_145</b> &nbsp;·&nbsp; Tier <b>S (75/100)</b> &nbsp;·&nbsp; <code>Branch</code> &nbsp;·&nbsp; <code>LShape 7x7</code></summary>

- **Asset Path**: `Assets/Levels/MyPuzzles/Bank/1_PureSpokes/Clockwork/1W_Clock_S75_Branch_LShape_145.asset`
- **Score Breakdown**: Trace `15.8` + Mechanics `30` + Decision `29` = **`75/100`**
- **Branch Targets**: `(1,0), (1,3), (5,6), (6,1)` (min taps per branch: `3 / 2 / 4 / 3`, `128` arrangements)

```text
. . . . _ _ _
X / . X _ _ _
. . . . _ _ _
E . R \ . . .
. / R r \ . .
. / r \ / . X
. X . . . . .
```

```csharp
new StoryStarterPanel("B145", "Spoke: Clockwork", StoryPanelKind.Branch,
    "[1W_Clock | Tier S 75/100] Wing: Spoke: Clockwork | Shape: LShape 7x7 | Branch (4 exits @ 3/2/4/3t) -> (1,0),(1,3),(5,6),(6,1) | Steps: 15 (rev 2)", false,
    ". . . . _ _ _",
    "X / . X _ _ _",
    ". . . . _ _ _",
    "E . R \\ . . .",
    ". / R r \\ . .",
    ". / r \\ / . X",
    ". X . . . . ."),
```
</details>

<details><summary><b>#143 — 1W_Clock_A69_Route_Square_143</b> &nbsp;·&nbsp; Tier <b>A (69/100)</b> &nbsp;·&nbsp; <code>Route</code> &nbsp;·&nbsp; <code>Square 9x9</code></summary>

- **Asset Path**: `Assets/Levels/MyPuzzles/Bank/1_PureSpokes/Clockwork/1W_Clock_A69_Route_Square_143.asset`
- **Score Breakdown**: Trace `14.7` + Mechanics `35` + Decision `19.1` = **`69/100`**
- **Solution**: **Par `3`** — turn `(1,4), (1,7), (2,7)` → Targets `(2,0)` (`16` arrangements)

```text
. . . . . . . . .
. . . . \ R r / .
X r . . r r . \ .
. . . . . . . . .
. . . . r . . R .
. . . . . . . . .
. \ . . . . . . .
. . . . . . . . .
. . . . E . . . .
```

```csharp
new StoryStarterPanel("B143", "Spoke: Clockwork", StoryPanelKind.Route,
    "[1W_Clock | Tier A 69/100] Wing: Spoke: Clockwork | Shape: Square 9x9 | Par: 3 (turn (1,4),(1,7),(2,7)) -> (2,0) | Steps: 18 (rev 1)", false,
    ". . . . . . . . .",
    ". . . . \\ R r / .",
    "X r . . r r . \\ .",
    ". . . . . . . . .",
    ". . . . r . . R .",
    ". . . . . . . . .",
    ". \\ . . . . . . .",
    ". . . . . . . . .",
    ". . . . E . . . ."),
```
</details>

<details><summary><b>#144 — 1W_Clock_A57_Predict_Notch_144</b> &nbsp;·&nbsp; Tier <b>A (57/100)</b> &nbsp;·&nbsp; <code>Predict</code> &nbsp;·&nbsp; <code>Notch 8x8</code></summary>

- **Asset Path**: `Assets/Levels/MyPuzzles/Bank/1_PureSpokes/Clockwork/1W_Clock_A57_Predict_Notch_144.asset`
- **Score Breakdown**: Trace `11.5` + Mechanics `27` + Decision `18.4` = **`57/100`**
- **Simulated Exits**: `(7,5)` (`13` steps, `1` revisited cells)

```text
. . . . _ _ _ _
. . . . _ _ _ _
. . . \ . . . .
. . . . . / . .
. . / R . / . .
. . r R . r . .
. r / r . . . E
. . . . . . . .
```

```csharp
new StoryStarterPanel("B144", "Spoke: Clockwork", StoryPanelKind.Predict,
    "[1W_Clock | Tier A 57/100] Wing: Spoke: Clockwork | Shape: Notch 8x8 | Exits: (7,5) | Steps: 13 (rev 1)", false,
    ". . . . _ _ _ _",
    ". . . . _ _ _ _",
    ". . . \\ . . . .",
    ". . . . . / . .",
    ". . / R . / . .",
    ". . r R . r . .",
    ". r / r . . . E",
    ". . . . . . . ."),
```
</details>

---

## Spoke: Prism (`1W_Prism` — 4 Puzzles)

- **Folder**: `Assets/Levels/MyPuzzles/Bank/1_PureSpokes/Prism/` &nbsp;|&nbsp; **Panel Studio Search**: `1W_Prism` &nbsp;|&nbsp; **Recommended Gate**: `Prism Spoke Entry`

| ID | Asset Name | Tier / Score | Kind | Shape & Size | Par / Exits | Steps (Rev) | Key Mechanics |
| :---: | :--- | :---: | :---: | :--- | :--- | :---: | :--- |
| `149` | `1W_Prism_A74_Route_TShape_149` | **A (`74`)** | `Route` | `TShape` `9x9` | **Par 5** (`2` exit) | `28` (`4`) | DualTarget-Splitter, SelfCrossing, NonConvex-TShape, Rotated-270deg, InnerCourtyardEdge, UniqueOptimal |
| `147` | `1W_Prism_A73_Route_Cross_147` | **A (`73`)** | `Route` | `Cross` `8x8` | **Par 6** (`2` exit) | `24` (`4`) | DualTarget-Splitter, SelfCrossing, NonConvex-Cross, InnerCourtyardEdge, UniqueOptimal |
| `150` | `1W_Prism_A66_Predict_Cross_150` | **A (`66`)** | `Predict` | `Cross` `9x9` | 2 exit(s): `(7,2),(8,4)` | `34` (`4`) | Splitter, SelfCrossing, NonConvex-Cross, InnerCourtyardEdge |
| `148` | `1W_Prism_A65_Predict_Notch_148` | **A (`65`)** | `Predict` | `Notch` `9x9` | 2 exit(s): `(8,1),(0,3)` | `29` (`3`) | Splitter, SelfCrossing, NonConvex-Notch, Rotated-90deg |

<details><summary><b>#149 — 1W_Prism_A74_Route_TShape_149</b> &nbsp;·&nbsp; Tier <b>A (74/100)</b> &nbsp;·&nbsp; <code>Route</code> &nbsp;·&nbsp; <code>TShape 9x9</code></summary>

- **Asset Path**: `Assets/Levels/MyPuzzles/Bank/1_PureSpokes/Prism/1W_Prism_A74_Route_TShape_149.asset`
- **Score Breakdown**: Trace `30` + Mechanics `14` + Decision `30` = **`74/100`**
- **Solution**: **Par `5`** — turn `(1,3), (4,5), (6,1), (6,5), (7,5)` → Targets `(3,6), (8,3)` (`1024` arrangements)

```text
_ _ . . . . . _ _
_ _ . \ . \ . _ _
_ _ . . . . . _ _
_ _ E . . \ X _ _
_ _ . S> . \ . _ _
. . . . . . \ . .
. \ . \ . / . . .
. \ . . . \ . . .
. . . X . . . . .
```

```csharp
new StoryStarterPanel("B149", "Spoke: Prism", StoryPanelKind.Route,
    "[1W_Prism | Tier A 74/100] Wing: Spoke: Prism | Shape: TShape 9x9 | Par: 5 (turn (1,3),(4,5),(6,1),(6,5),(7,5)) -> (3,6),(8,3) | Steps: 28 (rev 4)", false,
    "_ _ . . . . . _ _",
    "_ _ . \\ . \\ . _ _",
    "_ _ . . . . . _ _",
    "_ _ E . . \\ X _ _",
    "_ _ . S> . \\ . _ _",
    ". . . . . . \\ . .",
    ". \\ . \\ . / . . .",
    ". \\ . . . \\ . . .",
    ". . . X . . . . ."),
```
</details>

<details><summary><b>#147 — 1W_Prism_A73_Route_Cross_147</b> &nbsp;·&nbsp; Tier <b>A (73/100)</b> &nbsp;·&nbsp; <code>Route</code> &nbsp;·&nbsp; <code>Cross 8x8</code></summary>

- **Asset Path**: `Assets/Levels/MyPuzzles/Bank/1_PureSpokes/Prism/1W_Prism_A73_Route_Cross_147.asset`
- **Score Breakdown**: Trace `27.6` + Mechanics `14` + Decision `31.6` = **`73/100`**
- **Solution**: **Par `6`** — turn `(1,4), (2,2), (3,4), (3,5), (5,2), (5,5)` → Targets `(1,5), (7,3)` (`128` arrangements)

```text
_ _ . . . . _ _
_ _ . . \ X _ _
. . \ \ . . . .
E . . . / / . .
. . . . . . . .
. . / . S^ \ . .
_ _ . . . . _ _
_ _ . X . . _ _
```

```csharp
new StoryStarterPanel("B147", "Spoke: Prism", StoryPanelKind.Route,
    "[1W_Prism | Tier A 73/100] Wing: Spoke: Prism | Shape: Cross 8x8 | Par: 6 (turn (1,4),(2,2),(3,4),(3,5),(5,2),(5,5)) -> (1,5),(7,3) | Steps: 24 (rev 4)", false,
    "_ _ . . . . _ _",
    "_ _ . . \\ X _ _",
    ". . \\ \\ . . . .",
    "E . . . / / . .",
    ". . . . . . . .",
    ". . / . S^ \\ . .",
    "_ _ . . . . _ _",
    "_ _ . X . . _ _"),
```
</details>

<details><summary><b>#150 — 1W_Prism_A66_Predict_Cross_150</b> &nbsp;·&nbsp; Tier <b>A (66/100)</b> &nbsp;·&nbsp; <code>Predict</code> &nbsp;·&nbsp; <code>Cross 9x9</code></summary>

- **Asset Path**: `Assets/Levels/MyPuzzles/Bank/1_PureSpokes/Prism/1W_Prism_A66_Predict_Cross_150.asset`
- **Score Breakdown**: Trace `30` + Mechanics `14` + Decision `22.1` = **`66/100`**
- **Simulated Exits**: `(7,2), (8,4)` (`34` steps, `4` revisited cells)

```text
_ _ . . E . . _ _
_ _ . / S^ \ . _ _
. . / . . . \ . .
. . . . / . / . .
. . . . . . . . .
. . . . . . . / .
. . . . . . . . .
_ _ . \ / / . _ _
_ _ . . . . . _ _
```

```csharp
new StoryStarterPanel("B150", "Spoke: Prism", StoryPanelKind.Predict,
    "[1W_Prism | Tier A 66/100] Wing: Spoke: Prism | Shape: Cross 9x9 | Exits: (7,2),(8,4) | Steps: 34 (rev 4)", false,
    "_ _ . . E . . _ _",
    "_ _ . / S^ \\ . _ _",
    ". . / . . . \\ . .",
    ". . . . / . / . .",
    ". . . . . . . . .",
    ". . . . . . . / .",
    ". . . . . . . . .",
    "_ _ . \\ / / . _ _",
    "_ _ . . . . . _ _"),
```
</details>

<details><summary><b>#148 — 1W_Prism_A65_Predict_Notch_148</b> &nbsp;·&nbsp; Tier <b>A (65/100)</b> &nbsp;·&nbsp; <code>Predict</code> &nbsp;·&nbsp; <code>Notch 9x9</code></summary>

- **Asset Path**: `Assets/Levels/MyPuzzles/Bank/1_PureSpokes/Prism/1W_Prism_A65_Predict_Notch_148.asset`
- **Score Breakdown**: Trace `27` + Mechanics `11` + Decision `27` = **`65/100`**
- **Simulated Exits**: `(8,1), (0,3)` (`29` steps, `3` revisited cells)

```text
. . . . . . . . .
. / . . Sv . \ . .
. . \ \ . . / . .
. . . . . . . . .
E . . . / . _ _ _
. . . . / . _ _ _
. \ . \ . . _ _ _
. / . / . . _ _ _
. . . . . . _ _ _
```

```csharp
new StoryStarterPanel("B148", "Spoke: Prism", StoryPanelKind.Predict,
    "[1W_Prism | Tier A 65/100] Wing: Spoke: Prism | Shape: Notch 9x9 | Exits: (8,1),(0,3) | Steps: 29 (rev 3)", false,
    ". . . . . . . . .",
    ". / . . Sv . \\ . .",
    ". . \\ \\ . . / . .",
    ". . . . . . . . .",
    "E . . . / . _ _ _",
    ". . . . / . _ _ _",
    ". \\ . \\ . . _ _ _",
    ". / . / . . _ _ _",
    ". . . . . . _ _ _"),
```
</details>

---

## Spoke: Sleepers (`1W_Sleep` — 4 Puzzles)

- **Folder**: `Assets/Levels/MyPuzzles/Bank/1_PureSpokes/Sleepers/` &nbsp;|&nbsp; **Panel Studio Search**: `1W_Sleep` &nbsp;|&nbsp; **Recommended Gate**: `Sleepers Spoke Entry`

| ID | Asset Name | Tier / Score | Kind | Shape & Size | Par / Exits | Steps (Rev) | Key Mechanics |
| :---: | :--- | :---: | :---: | :--- | :--- | :---: | :--- |
| `154` | `1W_Sleep_S80_Route_TShape_154` | **S (`80`)** | `Route` | `TShape` `8x8` | **Par 5** (`1` exit) | `19` (`5`) | SleeperWakeup, WallCavity, SelfCrossing, NonConvex-TShape, InnerCourtyardEdge, UniqueOptimal |
| `153` | `1W_Sleep_A72_Branch_LShape_153` | **A (`72`)** | `Branch` | `LShape` `8x8` | **Branch** (`4` @ `2/3/3/2t`) | `18` (`4`) | SleeperWakeup, WallCavity, SelfCrossing, NonConvex-LShape, Rotated-180deg, InnerCourtyardEdge, 4-WayBranch |
| `151` | `1W_Sleep_A70_Route_Notch_151` | **A (`70`)** | `Route` | `Notch` `9x9` | **Par 5** (`1` exit) | `17` (`3`) | SleeperWakeup, WallCavity, SelfCrossing, NonConvex-Notch, InnerCourtyardEdge, UniqueOptimal |
| `152` | `1W_Sleep_A61_Predict_Square_152` | **A (`61`)** | `Predict` | `Square` `8x8` | 1 exit(s): `(7,4)` | `27` (`7`) | SleeperWakeup, SelfCrossing |

<details><summary><b>#154 — 1W_Sleep_S80_Route_TShape_154</b> &nbsp;·&nbsp; Tier <b>S (80/100)</b> &nbsp;·&nbsp; <code>Route</code> &nbsp;·&nbsp; <code>TShape 8x8</code></summary>

- **Asset Path**: `Assets/Levels/MyPuzzles/Bank/1_PureSpokes/Sleepers/1W_Sleep_S80_Route_TShape_154.asset`
- **Score Breakdown**: Trace `24.4` + Mechanics `28.6` + Decision `27.4` = **`80/100`**
- **Solution**: **Par `5`** — turn `(2,2), (2,3), (2,4), (4,3), (6,4)` → Targets `(4,5)` (`64` arrangements)

```text
. . . . . . . .
. . # . # . . .
. . / a/ a\ . a/ .
. . . . . . . .
_ _ . a\ . X _ _
_ _ . # . . _ _
_ _ E . \ . _ _
_ _ . . . . _ _
```

```csharp
new StoryStarterPanel("B154", "Spoke: Sleepers", StoryPanelKind.Route,
    "[1W_Sleep | Tier S 80/100] Wing: Spoke: Sleepers | Shape: TShape 8x8 | Par: 5 (turn (2,2),(2,3),(2,4),(4,3),(6,4)) -> (4,5) | Steps: 19 (rev 5)", false,
    ". . . . . . . .",
    ". . # . # . . .",
    ". . / a/ a\\ . a/ .",
    ". . . . . . . .",
    "_ _ . a\\ . X _ _",
    "_ _ . # . . _ _",
    "_ _ E . \\ . _ _",
    "_ _ . . . . _ _"),
```
</details>

<details><summary><b>#153 — 1W_Sleep_A72_Branch_LShape_153</b> &nbsp;·&nbsp; Tier <b>A (72/100)</b> &nbsp;·&nbsp; <code>Branch</code> &nbsp;·&nbsp; <code>LShape 8x8</code></summary>

- **Asset Path**: `Assets/Levels/MyPuzzles/Bank/1_PureSpokes/Sleepers/1W_Sleep_A72_Branch_LShape_153.asset`
- **Score Breakdown**: Trace `23.7` + Mechanics `21.4` + Decision `27.2` = **`72/100`**
- **Branch Targets**: `(3,4), (3,7), (4,7), (7,6)` (min taps per branch: `2 / 3 / 3 / 2`, `256` arrangements)

```text
_ _ _ _ . . . .
_ _ _ _ . . . .
_ _ _ _ . # / .
_ _ _ _ X \ . X
. . . . # \ a/ X
. . # / . . . .
. . a/ . . a\ / .
. . E . . . X .
```

```csharp
new StoryStarterPanel("B153", "Spoke: Sleepers", StoryPanelKind.Branch,
    "[1W_Sleep | Tier A 72/100] Wing: Spoke: Sleepers | Shape: LShape 8x8 | Branch (4 exits @ 2/3/3/2t) -> (3,4),(3,7),(4,7),(7,6) | Steps: 18 (rev 4)", false,
    "_ _ _ _ . . . .",
    "_ _ _ _ . . . .",
    "_ _ _ _ . # / .",
    "_ _ _ _ X \\ . X",
    ". . . . # \\ a/ X",
    ". . # / . . . .",
    ". . a/ . . a\\ / .",
    ". . E . . . X ."),
```
</details>

<details><summary><b>#151 — 1W_Sleep_A70_Route_Notch_151</b> &nbsp;·&nbsp; Tier <b>A (70/100)</b> &nbsp;·&nbsp; <code>Route</code> &nbsp;·&nbsp; <code>Notch 9x9</code></summary>

- **Asset Path**: `Assets/Levels/MyPuzzles/Bank/1_PureSpokes/Sleepers/1W_Sleep_A70_Route_Notch_151.asset`
- **Score Breakdown**: Trace `20` + Mechanics `21.4` + Decision `28.7` = **`70/100`**
- **Solution**: **Par `5`** — turn `(1,4), (5,3), (5,4), (6,2), (6,3)` → Targets `(5,2)` (`256` arrangements)

```text
_ _ _ . . . E . .
_ _ _ . \ . a\ . .
_ _ _ . . . . . .
_ _ _ . . # # . .
_ _ _ . . a/ . . .
. . X \ \ . . . .
. # a\ \ . . . . .
. . . / . . . . .
. . . . . . . . .
```

```csharp
new StoryStarterPanel("B151", "Spoke: Sleepers", StoryPanelKind.Route,
    "[1W_Sleep | Tier A 70/100] Wing: Spoke: Sleepers | Shape: Notch 9x9 | Par: 5 (turn (1,4),(5,3),(5,4),(6,2),(6,3)) -> (5,2) | Steps: 17 (rev 3)", false,
    "_ _ _ . . . E . .",
    "_ _ _ . \\ . a\\ . .",
    "_ _ _ . . . . . .",
    "_ _ _ . . # # . .",
    "_ _ _ . . a/ . . .",
    ". . X \\ \\ . . . .",
    ". # a\\ \\ . . . . .",
    ". . . / . . . . .",
    ". . . . . . . . ."),
```
</details>

<details><summary><b>#152 — 1W_Sleep_A61_Predict_Square_152</b> &nbsp;·&nbsp; Tier <b>A (61/100)</b> &nbsp;·&nbsp; <code>Predict</code> &nbsp;·&nbsp; <code>Square 8x8</code></summary>

- **Asset Path**: `Assets/Levels/MyPuzzles/Bank/1_PureSpokes/Sleepers/1W_Sleep_A61_Predict_Square_152.asset`
- **Score Breakdown**: Trace `29.6` + Mechanics `12` + Decision `19.2` = **`61/100`**
- **Simulated Exits**: `(7,4)` (`27` steps, `7` revisited cells)

```text
. . . . . . . .
. . . / a\ . \ .
. . . a/ \ . a\ .
. . . . a\ . . .
. . . . . a\ a\ .
. . / \ . . a/ E
. a/ . / . . . .
. . . . . . . .
```

```csharp
new StoryStarterPanel("B152", "Spoke: Sleepers", StoryPanelKind.Predict,
    "[1W_Sleep | Tier A 61/100] Wing: Spoke: Sleepers | Shape: Square 8x8 | Exits: (7,4) | Steps: 27 (rev 7)", false,
    ". . . . . . . .",
    ". . . / a\\ . \\ .",
    ". . . a/ \\ . a\\ .",
    ". . . . a\\ . . .",
    ". . . . . a\\ a\\ .",
    ". . / \\ . . a/ E",
    ". a/ . / . . . .",
    ". . . . . . . ."),
```
</details>

---

## Spoke: Echoes (`1W_Echo` — 4 Puzzles)

- **Folder**: `Assets/Levels/MyPuzzles/Bank/1_PureSpokes/Echoes/` &nbsp;|&nbsp; **Panel Studio Search**: `1W_Echo` &nbsp;|&nbsp; **Recommended Gate**: `Echoes Spoke Entry`

| ID | Asset Name | Tier / Score | Kind | Shape & Size | Par / Exits | Steps (Rev) | Key Mechanics |
| :---: | :--- | :---: | :---: | :--- | :--- | :---: | :--- |
| `155` | `1W_Echo_A62_Route_LShape_155` | **A (`62`)** | `Route` | `LShape` `9x9` | **Par 6** (`1` exit) | `21` (`2`) | TunnelBounce, SelfCrossing, NonConvex-LShape, InnerCourtyardEdge, UniqueOptimal |
| `157` | `1W_Echo_B54_Branch_LShape_157` | **B (`54`)** | `Branch` | `LShape` `7x7` | **Branch** (`4` @ `3/5/4/3t`) | `17` (`1`) | TunnelBounce, SelfCrossing, NonConvex-LShape, Rotated-270deg, InnerCourtyardEdge, 4-WayBranch |
| `158` | `1W_Echo_B52_Route_TShape_158` | **B (`52`)** | `Route` | `TShape` `8x8` | **Par 6** (`1` exit) | `15` (`1`) | TunnelBounce, SelfCrossing, NonConvex-TShape, Rotated-180deg, InnerCourtyardEdge, UniqueOptimal |
| `156` | `1W_Echo_B40_Predict_Cross_156` | **B (`40`)** | `Predict` | `Cross` `9x9` | 1 exit(s): `(2,1)` | `19` (`1`) | TunnelBounce, SelfCrossing, NonConvex-Cross, InnerCourtyardEdge |

<details><summary><b>#155 — 1W_Echo_A62_Route_LShape_155</b> &nbsp;·&nbsp; Tier <b>A (62/100)</b> &nbsp;·&nbsp; <code>Route</code> &nbsp;·&nbsp; <code>LShape 9x9</code></summary>

- **Asset Path**: `Assets/Levels/MyPuzzles/Bank/1_PureSpokes/Echoes/1W_Echo_A62_Route_LShape_155.asset`
- **Score Breakdown**: Trace `19.6` + Mechanics `7` + Decision `35` = **`62/100`**
- **Solution**: **Par `6`** — turn `(1,5), (2,3), (2,4), (2,7), (3,6), (6,5)` → Targets `(6,4)` (`16384` arrangements)

```text
. . . E . . . . .
. - . . . \ \ | .
. . . / | . . / .
. . . . - . / / .
. . . . . \ . \ .
_ _ _ _ . . . . .
_ _ _ _ X | . / .
_ _ _ _ . . . . .
_ _ _ _ . . . . .
```

```csharp
new StoryStarterPanel("B155", "Spoke: Echoes", StoryPanelKind.Route,
    "[1W_Echo | Tier A 62/100] Wing: Spoke: Echoes | Shape: LShape 9x9 | Par: 6 (turn (1,5),(2,3),(2,4),(2,7),(3,6),(6,5)) -> (6,4) | Steps: 21 (rev 2)", false,
    ". . . E . . . . .",
    ". - . . . \\ \\ | .",
    ". . . / | . . / .",
    ". . . . - . / / .",
    ". . . . . \\ . \\ .",
    "_ _ _ _ . . . . .",
    "_ _ _ _ X | . / .",
    "_ _ _ _ . . . . .",
    "_ _ _ _ . . . . ."),
```
</details>

<details><summary><b>#157 — 1W_Echo_B54_Branch_LShape_157</b> &nbsp;·&nbsp; Tier <b>B (54/100)</b> &nbsp;·&nbsp; <code>Branch</code> &nbsp;·&nbsp; <code>LShape 7x7</code></summary>

- **Asset Path**: `Assets/Levels/MyPuzzles/Bank/1_PureSpokes/Echoes/1W_Echo_B54_Branch_LShape_157.asset`
- **Score Breakdown**: Trace `14` + Mechanics `7` + Decision `33.4` = **`54/100`**
- **Branch Targets**: `(0,3), (3,0), (3,4), (3,5)` (min taps per branch: `3 / 5 / 4 / 3`, `512` arrangements)

```text
. . E X . . .
. - . \ . / .
. \ . . . / .
X . . \ X X .
. . | . _ _ _
. \ \ . _ _ _
. . . . _ _ _
```

```csharp
new StoryStarterPanel("B157", "Spoke: Echoes", StoryPanelKind.Branch,
    "[1W_Echo | Tier B 54/100] Wing: Spoke: Echoes | Shape: LShape 7x7 | Branch (4 exits @ 3/5/4/3t) -> (0,3),(3,0),(3,4),(3,5) | Steps: 17 (rev 1)", false,
    ". . E X . . .",
    ". - . \\ . / .",
    ". \\ . . . / .",
    "X . . \\ X X .",
    ". . | . _ _ _",
    ". \\ \\ . _ _ _",
    ". . . . _ _ _"),
```
</details>

<details><summary><b>#158 — 1W_Echo_B52_Route_TShape_158</b> &nbsp;·&nbsp; Tier <b>B (52/100)</b> &nbsp;·&nbsp; <code>Route</code> &nbsp;·&nbsp; <code>TShape 8x8</code></summary>

- **Asset Path**: `Assets/Levels/MyPuzzles/Bank/1_PureSpokes/Echoes/1W_Echo_B52_Route_TShape_158.asset`
- **Score Breakdown**: Trace `12.8` + Mechanics `7` + Decision `32.2` = **`52/100`**
- **Solution**: **Par `6`** — turn `(1,4), (1,6), (2,3), (2,6), (3,4), (6,3)` → Targets `(0,3)` (`256` arrangements)

```text
. . . X . . . .
. . . . \ . / .
. - . / . . \ .
. . . . - . . .
_ _ . . . . _ _
_ _ . . . . _ _
_ _ E | / . _ _
_ _ . . . . _ _
```

```csharp
new StoryStarterPanel("B158", "Spoke: Echoes", StoryPanelKind.Route,
    "[1W_Echo | Tier B 52/100] Wing: Spoke: Echoes | Shape: TShape 8x8 | Par: 6 (turn (1,4),(1,6),(2,3),(2,6),(3,4),(6,3)) -> (0,3) | Steps: 15 (rev 1)", false,
    ". . . X . . . .",
    ". . . . \\ . / .",
    ". - . / . . \\ .",
    ". . . . - . . .",
    "_ _ . . . . _ _",
    "_ _ . . . . _ _",
    "_ _ E | / . _ _",
    "_ _ . . . . _ _"),
```
</details>

<details><summary><b>#156 — 1W_Echo_B40_Predict_Cross_156</b> &nbsp;·&nbsp; Tier <b>B (40/100)</b> &nbsp;·&nbsp; <code>Predict</code> &nbsp;·&nbsp; <code>Cross 9x9</code></summary>

- **Asset Path**: `Assets/Levels/MyPuzzles/Bank/1_PureSpokes/Echoes/1W_Echo_B40_Predict_Cross_156.asset`
- **Score Breakdown**: Trace `15.4` + Mechanics `7` + Decision `17.6` = **`40/100`**
- **Simulated Exits**: `(2,1)` (`19` steps, `1` revisited cells)

```text
_ _ . . E . . _ _
_ _ . . . / . _ _
. . . . . - \ . .
. - / - / . . . .
. . . / . . . . .
. . \ - . - / | .
. . . . . . . . .
_ _ . . . . . _ _
_ _ . . . . . _ _
```

```csharp
new StoryStarterPanel("B156", "Spoke: Echoes", StoryPanelKind.Predict,
    "[1W_Echo | Tier B 40/100] Wing: Spoke: Echoes | Shape: Cross 9x9 | Exits: (2,1) | Steps: 19 (rev 1)", false,
    "_ _ . . E . . _ _",
    "_ _ . . . / . _ _",
    ". . . . . - \\ . .",
    ". - / - / . . . .",
    ". . . / . . . . .",
    ". . \\ - . - / | .",
    ". . . . . . . . .",
    "_ _ . . . . . _ _",
    "_ _ . . . . . _ _"),
```
</details>

---

## Spoke: GlassWedge (`1W_Glass` — 4 Puzzles)

- **Folder**: `Assets/Levels/MyPuzzles/Bank/1_PureSpokes/GlassWedge/` &nbsp;|&nbsp; **Panel Studio Search**: `1W_Glass` &nbsp;|&nbsp; **Recommended Gate**: `GlassWedge Spoke Entry`

| ID | Asset Name | Tier / Score | Kind | Shape & Size | Par / Exits | Steps (Rev) | Key Mechanics |
| :---: | :--- | :---: | :---: | :--- | :--- | :---: | :--- |
| `162` | `1W_Glass_A69_Route_Cross_162` | **A (`69`)** | `Route` | `Cross` `9x9` | **Par 6** (`1` exit) | `26` (`3`) | Directional, SelfCrossing, NonConvex-Cross, InnerCourtyardEdge, UniqueOptimal |
| `159` | `1W_Glass_A68_Route_HShape_159` | **A (`68`)** | `Route` | `HShape` `9x9` | **Par 7** (`1` exit) | `16` (`3`) | Directional, Triangle, WallCavity, SelfCrossing, NonConvex-HShape, Rotated-90deg, InnerCourtyardEdge, UniqueOptimal |
| `161` | `1W_Glass_A68_Branch_LShape_161` | **A (`68`)** | `Branch` | `LShape` `7x7` | **Branch** (`4` @ `5/5/5/5t`) | `17` (`5`) | Directional, Triangle, WallCavity, SelfCrossing, NonConvex-LShape, InnerCourtyardEdge, 4-WayBranch |
| `160` | `1W_Glass_A58_Predict_HShape_160` | **A (`58`)** | `Predict` | `HShape` `9x9` | 1 exit(s): `(3,3)` | `17` (`4`) | Directional, Triangle, SelfCrossing, NonConvex-HShape, InnerCourtyardEdge |

<details><summary><b>#162 — 1W_Glass_A69_Route_Cross_162</b> &nbsp;·&nbsp; Tier <b>A (69/100)</b> &nbsp;·&nbsp; <code>Route</code> &nbsp;·&nbsp; <code>Cross 9x9</code></summary>

- **Asset Path**: `Assets/Levels/MyPuzzles/Bank/1_PureSpokes/GlassWedge/1W_Glass_A69_Route_Cross_162.asset`
- **Score Breakdown**: Trace `25.9` + Mechanics `9.4` + Decision `34.2` = **`69/100`**
- **Solution**: **Par `6`** — turn `(1,3), (1,5), (3,4), (6,5)` → Targets `(6,1)` (`2048` arrangements)

```text
_ _ . . . . . _ _
_ _ . Dtr . / . _ _
. . . . . . \ . .
. . . . Dbl . . . E
. . . . . . . . .
. . . . . . . . .
. X . \ \ \ . . .
_ _ . \ / . . _ _
_ _ . . . . . _ _
```

```csharp
new StoryStarterPanel("B162", "Spoke: GlassWedge", StoryPanelKind.Route,
    "[1W_Glass | Tier A 69/100] Wing: Spoke: GlassWedge | Shape: Cross 9x9 | Par: 6 (turn (1,3),(1,5),(3,4),(6,5)) -> (6,1) | Steps: 26 (rev 3)", false,
    "_ _ . . . . . _ _",
    "_ _ . Dtr . / . _ _",
    ". . . . . . \\ . .",
    ". . . . Dbl . . . E",
    ". . . . . . . . .",
    ". . . . . . . . .",
    ". X . \\ \\ \\ . . .",
    "_ _ . \\ / . . _ _",
    "_ _ . . . . . _ _"),
```
</details>

<details><summary><b>#159 — 1W_Glass_A68_Route_HShape_159</b> &nbsp;·&nbsp; Tier <b>A (68/100)</b> &nbsp;·&nbsp; <code>Route</code> &nbsp;·&nbsp; <code>HShape 9x9</code></summary>

- **Asset Path**: `Assets/Levels/MyPuzzles/Bank/1_PureSpokes/GlassWedge/1W_Glass_A68_Route_HShape_159.asset`
- **Score Breakdown**: Trace `19.4` + Mechanics `14.2` + Decision `34.2` = **`68/100`**
- **Solution**: **Par `7`** — turn `(2,7), (3,2), (3,6), (4,6)` → Targets `(2,2)` (`2048` arrangements)

```text
. . . _ _ _ . . .
. . . _ _ _ . . .
. . X _ _ _ . Tbl E
. . Dtl . . . \ Dtr .
. . \ . . . Tbl . .
. / . . . . # . .
. . . _ _ _ . # .
. . . _ _ _ . . .
. . . _ _ _ . . .
```

```csharp
new StoryStarterPanel("B159", "Spoke: GlassWedge", StoryPanelKind.Route,
    "[1W_Glass | Tier A 68/100] Wing: Spoke: GlassWedge | Shape: HShape 9x9 | Par: 7 (turn (2,7),(3,2),(3,6),(4,6)) -> (2,2) | Steps: 16 (rev 3)", false,
    ". . . _ _ _ . . .",
    ". . . _ _ _ . . .",
    ". . X _ _ _ . Tbl E",
    ". . Dtl . . . \\ Dtr .",
    ". . \\ . . . Tbl . .",
    ". / . . . . # . .",
    ". . . _ _ _ . # .",
    ". . . _ _ _ . . .",
    ". . . _ _ _ . . ."),
```
</details>

<details><summary><b>#161 — 1W_Glass_A68_Branch_LShape_161</b> &nbsp;·&nbsp; Tier <b>A (68/100)</b> &nbsp;·&nbsp; <code>Branch</code> &nbsp;·&nbsp; <code>LShape 7x7</code></summary>

- **Asset Path**: `Assets/Levels/MyPuzzles/Bank/1_PureSpokes/GlassWedge/1W_Glass_A68_Branch_LShape_161.asset`
- **Score Breakdown**: Trace `23` + Mechanics `11.8` + Decision `33.5` = **`68/100`**
- **Branch Targets**: `(0,2), (5,0), (5,3), (6,1)` (min taps per branch: `5 / 5 / 5 / 5`, `512` arrangements)

```text
. . X E . . .
. . . . / . .
. \ . . # . .
. \ Dtr Tbl . . .
. . . . _ _ _
X \ / X _ _ _
. X . . _ _ _
```

```csharp
new StoryStarterPanel("B161", "Spoke: GlassWedge", StoryPanelKind.Branch,
    "[1W_Glass | Tier A 68/100] Wing: Spoke: GlassWedge | Shape: LShape 7x7 | Branch (4 exits @ 5/5/5/5t) -> (0,2),(5,0),(5,3),(6,1) | Steps: 17 (rev 5)", false,
    ". . X E . . .",
    ". . . . / . .",
    ". \\ . . # . .",
    ". \\ Dtr Tbl . . .",
    ". . . . _ _ _",
    "X \\ / X _ _ _",
    ". X . . _ _ _"),
```
</details>

<details><summary><b>#160 — 1W_Glass_A58_Predict_HShape_160</b> &nbsp;·&nbsp; Tier <b>A (58/100)</b> &nbsp;·&nbsp; <code>Predict</code> &nbsp;·&nbsp; <code>HShape 9x9</code></summary>

- **Asset Path**: `Assets/Levels/MyPuzzles/Bank/1_PureSpokes/GlassWedge/1W_Glass_A58_Predict_HShape_160.asset`
- **Score Breakdown**: Trace `23` + Mechanics `17.8` + Decision `17.5` = **`58/100`**
- **Simulated Exits**: `(3,3)` (`17` steps, `4` revisited cells)

```text
. . . . . . . . .
. . . Tbl . . Dbr Ttl .
. . . Tbl Ttr . . . .
_ _ _ . Dbr . _ _ _
_ _ _ . . . _ _ _
_ _ _ . . . _ _ _
. . . Dtl . \ . . .
. . Ttl Tbl / . . . .
. . . . . E . . .
```

```csharp
new StoryStarterPanel("B160", "Spoke: GlassWedge", StoryPanelKind.Predict,
    "[1W_Glass | Tier A 58/100] Wing: Spoke: GlassWedge | Shape: HShape 9x9 | Exits: (3,3) | Steps: 17 (rev 4)", false,
    ". . . . . . . . .",
    ". . . Tbl . . Dbr Ttl .",
    ". . . Tbl Ttr . . . .",
    "_ _ _ . Dbr . _ _ _",
    "_ _ _ . . . _ _ _",
    "_ _ _ . . . _ _ _",
    ". . . Dtl . \\ . . .",
    ". . Ttl Tbl / . . . .",
    ". . . . . E . . ."),
```
</details>

---

## Relay × Clockwork (Star-Ring Neighbor) (`2W_Relay-Clock` — 5 Puzzles)

- **Folder**: `Assets/Levels/MyPuzzles/Bank/2_Intersections/Relay_x_Clockwork/` &nbsp;|&nbsp; **Panel Studio Search**: `2W_Relay-Clock` &nbsp;|&nbsp; **Recommended Gate**: `Relay + Clockwork (AND-gate)`

| ID | Asset Name | Tier / Score | Kind | Shape & Size | Par / Exits | Steps (Rev) | Key Mechanics |
| :---: | :--- | :---: | :---: | :--- | :--- | :---: | :--- |
| `167` | `2W_Relay-Clock_S76_Predict_LShape_167` | **S (`76`)** | `Predict` | `LShape` `9x9` | 1 exit(s): `(8,4)` | `26` (`6`) | DualRotator-CW+CCW, Teleporter, SelfCrossing, NonConvex-LShape, Rotated-90deg |
| `163` | `2W_Relay-Clock_A70_Route_Cross_163` | **A (`70`)** | `Route` | `Cross` `9x9` | **Par 3** (`1` exit) | `16` (`2`) | DualRotator-CW+CCW, Teleporter, SelfCrossing, NonConvex-Cross, InnerCourtyardEdge, UniqueOptimal |
| `166` | `2W_Relay-Clock_A65_Route_Square_166` | **A (`65`)** | `Route` | `Square` `9x9` | **Par 3** (`1` exit) | `22` (`2`) | DualRotator-CW+CCW, Teleporter, SelfCrossing, UniqueOptimal |
| `164` | `2W_Relay-Clock_A58_Predict_UShape_164` | **A (`58`)** | `Predict` | `UShape` `9x9` | 1 exit(s): `(2,0)` | `12` (`1`) | CW-Rotator, Teleporter, SelfCrossing, NonConvex-UShape |
| `165` | `2W_Relay-Clock_A58_Branch_TShape_165` | **A (`58`)** | `Branch` | `TShape` `8x8` | **Branch** (`3` @ `3/3/2t`) | `13` (`1`) | DualRotator-CW+CCW, Teleporter, SelfCrossing, NonConvex-TShape, Rotated-90deg, InnerCourtyardEdge, 3-WayBranch |

<details><summary><b>#167 — 2W_Relay-Clock_S76_Predict_LShape_167</b> &nbsp;·&nbsp; Tier <b>S (76/100)</b> &nbsp;·&nbsp; <code>Predict</code> &nbsp;·&nbsp; <code>LShape 9x9</code></summary>

- **Asset Path**: `Assets/Levels/MyPuzzles/Bank/2_Intersections/Relay_x_Clockwork/2W_Relay-Clock_S76_Predict_LShape_167.asset`
- **Score Breakdown**: Trace `28.9` + Mechanics `35` + Decision `12.5` = **`76/100`**
- **Simulated Exits**: `(8,4)` (`26` steps, `6` revisited cells)

```text
_ _ _ _ . . E . .
_ _ _ _ . r . . .
_ _ _ _ . . . . .
_ _ _ _ . . . . .
. . . . t2 / . . .
. . \ . . R . t3 .
. . t3 . r t2 r . .
. . . . . . / \ .
. . . . . . . . .
```

```csharp
new StoryStarterPanel("B167", "Relay × Clockwork (Star-Ring Neighbor)", StoryPanelKind.Predict,
    "[2W_Relay-Clock | Tier S 76/100] Wing: Relay × Clockwork (Star-Ring Neighbor) | Shape: LShape 9x9 | Exits: (8,4) | Steps: 26 (rev 6)", false,
    "_ _ _ _ . . E . .",
    "_ _ _ _ . r . . .",
    "_ _ _ _ . . . . .",
    "_ _ _ _ . . . . .",
    ". . . . t2 / . . .",
    ". . \\ . . R . t3 .",
    ". . t3 . r t2 r . .",
    ". . . . . . / \\ .",
    ". . . . . . . . ."),
```
</details>

<details><summary><b>#163 — 2W_Relay-Clock_A70_Route_Cross_163</b> &nbsp;·&nbsp; Tier <b>A (70/100)</b> &nbsp;·&nbsp; <code>Route</code> &nbsp;·&nbsp; <code>Cross 9x9</code></summary>

- **Asset Path**: `Assets/Levels/MyPuzzles/Bank/2_Intersections/Relay_x_Clockwork/2W_Relay-Clock_A70_Route_Cross_163.asset`
- **Score Breakdown**: Trace `16.4` + Mechanics `35` + Decision `18.4` = **`70/100`**
- **Solution**: **Par `3`** — turn `(5,3), (6,4), (7,5)` → Targets `(6,1)` (`8` arrangements)

```text
_ _ . . . E . _ _
_ _ . . . r . _ _
. . . . . . . . .
. . . . . . . . .
. . . . . . . . .
. . . \ t0 . . . .
. X . r / R . . .
_ _ . t0 . \ . _ _
_ _ . . . . . _ _
```

```csharp
new StoryStarterPanel("B163", "Relay × Clockwork (Star-Ring Neighbor)", StoryPanelKind.Route,
    "[2W_Relay-Clock | Tier A 70/100] Wing: Relay × Clockwork (Star-Ring Neighbor) | Shape: Cross 9x9 | Par: 3 (turn (5,3),(6,4),(7,5)) -> (6,1) | Steps: 16 (rev 2)", false,
    "_ _ . . . E . _ _",
    "_ _ . . . r . _ _",
    ". . . . . . . . .",
    ". . . . . . . . .",
    ". . . . . . . . .",
    ". . . \\ t0 . . . .",
    ". X . r / R . . .",
    "_ _ . t0 . \\ . _ _",
    "_ _ . . . . . _ _"),
```
</details>

<details><summary><b>#166 — 2W_Relay-Clock_A65_Route_Square_166</b> &nbsp;·&nbsp; Tier <b>A (65/100)</b> &nbsp;·&nbsp; <code>Route</code> &nbsp;·&nbsp; <code>Square 9x9</code></summary>

- **Asset Path**: `Assets/Levels/MyPuzzles/Bank/2_Intersections/Relay_x_Clockwork/2W_Relay-Clock_A65_Route_Square_166.asset`
- **Score Breakdown**: Trace `20.3` + Mechanics `26` + Decision `18.4` = **`65/100`**
- **Solution**: **Par `3`** — turn `(4,5), (6,7), (7,1)` → Targets `(0,4)` (`8` arrangements)

```text
. . . . X . . . .
. . . . . R . . .
. . . . . t1 . r .
. . . . . . R . .
. . t0 . . \ . r .
. t3 . . t3 . . . .
E r . . . . R / .
. / . t0 . . . t1 .
. . . . . . . . .
```

```csharp
new StoryStarterPanel("B166", "Relay × Clockwork (Star-Ring Neighbor)", StoryPanelKind.Route,
    "[2W_Relay-Clock | Tier A 65/100] Wing: Relay × Clockwork (Star-Ring Neighbor) | Shape: Square 9x9 | Par: 3 (turn (4,5),(6,7),(7,1)) -> (0,4) | Steps: 22 (rev 2)", false,
    ". . . . X . . . .",
    ". . . . . R . . .",
    ". . . . . t1 . r .",
    ". . . . . . R . .",
    ". . t0 . . \\ . r .",
    ". t3 . . t3 . . . .",
    "E r . . . . R / .",
    ". / . t0 . . . t1 .",
    ". . . . . . . . ."),
```
</details>

<details><summary><b>#164 — 2W_Relay-Clock_A58_Predict_UShape_164</b> &nbsp;·&nbsp; Tier <b>A (58/100)</b> &nbsp;·&nbsp; <code>Predict</code> &nbsp;·&nbsp; <code>UShape 9x9</code></summary>

- **Asset Path**: `Assets/Levels/MyPuzzles/Bank/2_Intersections/Relay_x_Clockwork/2W_Relay-Clock_A58_Predict_UShape_164.asset`
- **Score Breakdown**: Trace `10.8` + Mechanics `27` + Decision `20` = **`58/100`**
- **Simulated Exits**: `(2,0)` (`12` steps, `1` revisited cells)

```text
. . . E . . . . .
. . / R t2 t1 / . .
. R . / t2 . . . .
. . . R . _ _ _ _
. . . . . _ _ _ _
. t1 R / . _ _ _ _
. . \ . . . . . .
. . . . R . . . .
. . . . . . . . .
```

```csharp
new StoryStarterPanel("B164", "Relay × Clockwork (Star-Ring Neighbor)", StoryPanelKind.Predict,
    "[2W_Relay-Clock | Tier A 58/100] Wing: Relay × Clockwork (Star-Ring Neighbor) | Shape: UShape 9x9 | Exits: (2,0) | Steps: 12 (rev 1)", false,
    ". . . E . . . . .",
    ". . / R t2 t1 / . .",
    ". R . / t2 . . . .",
    ". . . R . _ _ _ _",
    ". . . . . _ _ _ _",
    ". t1 R / . _ _ _ _",
    ". . \\ . . . . . .",
    ". . . . R . . . .",
    ". . . . . . . . ."),
```
</details>

<details><summary><b>#165 — 2W_Relay-Clock_A58_Branch_TShape_165</b> &nbsp;·&nbsp; Tier <b>A (58/100)</b> &nbsp;·&nbsp; <code>Branch</code> &nbsp;·&nbsp; <code>TShape 8x8</code></summary>

- **Asset Path**: `Assets/Levels/MyPuzzles/Bank/2_Intersections/Relay_x_Clockwork/2W_Relay-Clock_A58_Branch_TShape_165.asset`
- **Score Breakdown**: Trace `11.5` + Mechanics `23.5` + Decision `23` = **`58/100`**
- **Branch Targets**: `(0,4), (2,0), (2,7)` (min taps per branch: `3 / 3 / 2`, `16` arrangements)

```text
. . . . X . . .
. R . t1 / / . .
X . . . \ . . X
. . . . . t1 . .
_ _ . r . . _ _
_ _ . \ R E _ _
_ _ . . r . _ _
_ _ . . . . _ _
```

```csharp
new StoryStarterPanel("B165", "Relay × Clockwork (Star-Ring Neighbor)", StoryPanelKind.Branch,
    "[2W_Relay-Clock | Tier A 58/100] Wing: Relay × Clockwork (Star-Ring Neighbor) | Shape: TShape 8x8 | Branch (3 exits @ 3/3/2t) -> (0,4),(2,0),(2,7) | Steps: 13 (rev 1)", false,
    ". . . . X . . .",
    ". R . t1 / / . .",
    "X . . . \\ . . X",
    ". . . . . t1 . .",
    "_ _ . r . . _ _",
    "_ _ . \\ R E _ _",
    "_ _ . . r . _ _",
    "_ _ . . . . _ _"),
```
</details>

---

## Clockwork × Prism (Star-Ring Neighbor) (`2W_Clock-Prism` — 5 Puzzles)

- **Folder**: `Assets/Levels/MyPuzzles/Bank/2_Intersections/Clockwork_x_Prism/` &nbsp;|&nbsp; **Panel Studio Search**: `2W_Clock-Prism` &nbsp;|&nbsp; **Recommended Gate**: `Clockwork + Prism (AND-gate)`

| ID | Asset Name | Tier / Score | Kind | Shape & Size | Par / Exits | Steps (Rev) | Key Mechanics |
| :---: | :--- | :---: | :---: | :--- | :--- | :---: | :--- |
| `183` | `2W_Clock-Prism_S82_Route_Cross_183` | **S (`82`)** | `Route` | `Cross` `9x9` | **Par 4** (`2` exit) | `28` (`6`) | DualTarget-Splitter, CW-Rotator, SelfCrossing, NonConvex-Cross, InnerCourtyardEdge, UniqueOptimal |
| `179` | `2W_Clock-Prism_S81_Route_Cross_179` | **S (`81`)** | `Route` | `Cross` `8x8` | **Par 4** (`2` exit) | `20` (`4`) | DualTarget-Splitter, CW-Rotator, SelfCrossing, NonConvex-Cross, InnerCourtyardEdge, UniqueOptimal |
| `181` | `2W_Clock-Prism_S81_Route_Ring_181` | **S (`81`)** | `Route` | `Ring` `9x9` | **Par 5** (`2` exit) | `28` (`1`) | DualTarget-Splitter, CW-Rotator, SelfCrossing, NonConvex-Ring, InnerCourtyardEdge, UniqueOptimal |
| `182` | `2W_Clock-Prism_S81_Predict_LShape_182` | **S (`81`)** | `Predict` | `LShape` `9x9` | 2 exit(s): `(0,7),(7,0)` | `21` (`1`) | Splitter, DualRotator-CW+CCW, SelfCrossing, NonConvex-LShape, Rotated-180deg |
| `180` | `2W_Clock-Prism_S79_Predict_HShape_180` | **S (`79`)** | `Predict` | `HShape` `8x8` | 2 exit(s): `(5,7),(5,3)` | `22` (`2`) | Splitter, DualRotator-CW+CCW, SelfCrossing, NonConvex-HShape, InnerCourtyardEdge |

<details><summary><b>#183 — 2W_Clock-Prism_S82_Route_Cross_183</b> &nbsp;·&nbsp; Tier <b>S (82/100)</b> &nbsp;·&nbsp; <code>Route</code> &nbsp;·&nbsp; <code>Cross 9x9</code></summary>

- **Asset Path**: `Assets/Levels/MyPuzzles/Bank/2_Intersections/Clockwork_x_Prism/2W_Clock-Prism_S82_Route_Cross_183.asset`
- **Score Breakdown**: Trace `30` + Mechanics `28` + Decision `23.9` = **`82/100`**
- **Solution**: **Par `4`** — turn `(2,2), (2,6), (6,2), (6,6)` → Targets `(7,2), (7,6)` (`64` arrangements)

```text
_ _ . . . . . _ _
_ _ . . \ . . _ _
. . \ . . . \ . .
. . S> . . . . . E
. \ . . . . . . .
. . R . . . R . .
. . \ . . . \ . .
_ _ X . . . X _ _
_ _ . . . . . _ _
```

```csharp
new StoryStarterPanel("B183", "Clockwork × Prism (Star-Ring Neighbor)", StoryPanelKind.Route,
    "[2W_Clock-Prism | Tier S 82/100] Wing: Clockwork × Prism (Star-Ring Neighbor) | Shape: Cross 9x9 | Par: 4 (turn (2,2),(2,6),(6,2),(6,6)) -> (7,2),(7,6) | Steps: 28 (rev 6)", false,
    "_ _ . . . . . _ _",
    "_ _ . . \\ . . _ _",
    ". . \\ . . . \\ . .",
    ". . S> . . . . . E",
    ". \\ . . . . . . .",
    ". . R . . . R . .",
    ". . \\ . . . \\ . .",
    "_ _ X . . . X _ _",
    "_ _ . . . . . _ _"),
```
</details>

<details><summary><b>#179 — 2W_Clock-Prism_S81_Route_Cross_179</b> &nbsp;·&nbsp; Tier <b>S (81/100)</b> &nbsp;·&nbsp; <code>Route</code> &nbsp;·&nbsp; <code>Cross 8x8</code></summary>

- **Asset Path**: `Assets/Levels/MyPuzzles/Bank/2_Intersections/Clockwork_x_Prism/2W_Clock-Prism_S81_Route_Cross_179.asset`
- **Score Breakdown**: Trace `25` + Mechanics `32.5` + Decision `23.2` = **`81/100`**
- **Solution**: **Par `4`** — turn `(2,3), (4,4), (5,2), (5,3)` → Targets `(1,2), (4,0)` (`32` arrangements)

```text
_ _ . . . . _ _
_ _ X . . . _ _
. . R \ \ . . .
. R S^ . . R . E
X R . . \ . . .
. . / \ . . . .
_ _ . . . . _ _
_ _ . . . . _ _
```

```csharp
new StoryStarterPanel("B179", "Clockwork × Prism (Star-Ring Neighbor)", StoryPanelKind.Route,
    "[2W_Clock-Prism | Tier S 81/100] Wing: Clockwork × Prism (Star-Ring Neighbor) | Shape: Cross 8x8 | Par: 4 (turn (2,3),(4,4),(5,2),(5,3)) -> (1,2),(4,0) | Steps: 20 (rev 4)", false,
    "_ _ . . . . _ _",
    "_ _ X . . . _ _",
    ". . R \\ \\ . . .",
    ". R S^ . . R . E",
    "X R . . \\ . . .",
    ". . / \\ . . . .",
    "_ _ . . . . _ _",
    "_ _ . . . . _ _"),
```
</details>

<details><summary><b>#181 — 2W_Clock-Prism_S81_Route_Ring_181</b> &nbsp;·&nbsp; Tier <b>S (81/100)</b> &nbsp;·&nbsp; <code>Route</code> &nbsp;·&nbsp; <code>Ring 9x9</code></summary>

- **Asset Path**: `Assets/Levels/MyPuzzles/Bank/2_Intersections/Clockwork_x_Prism/2W_Clock-Prism_S81_Route_Ring_181.asset`
- **Score Breakdown**: Trace `21` + Mechanics `32.5` + Decision `27.4` = **`81/100`**
- **Solution**: **Par `5`** — turn `(1,1), (1,7), (6,1), (7,1), (7,7)` → Targets `(6,0), (6,3)` (`64` arrangements)

```text
. . . . . . . . .
. / . . . . . \ .
. . . . . . . . .
. . . _ _ _ . R .
. . . _ _ _ . . .
. . . _ _ _ . . .
X / R X . . / . .
. \ . Sv R . . \ .
. . . E . . . . .
```

```csharp
new StoryStarterPanel("B181", "Clockwork × Prism (Star-Ring Neighbor)", StoryPanelKind.Route,
    "[2W_Clock-Prism | Tier S 81/100] Wing: Clockwork × Prism (Star-Ring Neighbor) | Shape: Ring 9x9 | Par: 5 (turn (1,1),(1,7),(6,1),(7,1),(7,7)) -> (6,0),(6,3) | Steps: 28 (rev 1)", false,
    ". . . . . . . . .",
    ". / . . . . . \\ .",
    ". . . . . . . . .",
    ". . . _ _ _ . R .",
    ". . . _ _ _ . . .",
    ". . . _ _ _ . . .",
    "X / R X . . / . .",
    ". \\ . Sv R . . \\ .",
    ". . . E . . . . ."),
```
</details>

<details><summary><b>#182 — 2W_Clock-Prism_S81_Predict_LShape_182</b> &nbsp;·&nbsp; Tier <b>S (81/100)</b> &nbsp;·&nbsp; <code>Predict</code> &nbsp;·&nbsp; <code>LShape 9x9</code></summary>

- **Asset Path**: `Assets/Levels/MyPuzzles/Bank/2_Intersections/Clockwork_x_Prism/2W_Clock-Prism_S81_Predict_LShape_182.asset`
- **Score Breakdown**: Trace `16.6` + Mechanics `35` + Decision `29.5` = **`81/100`**
- **Simulated Exits**: `(0,7), (7,0)` (`21` steps, `1` revisited cells)

```text
_ _ _ _ . . . . .
_ _ _ _ . . R r .
_ _ _ _ . . . r .
_ _ _ _ . R . R .
. . . . \ . . . .
. . . / . . R Sv .
. . . . . . . r .
. . . . . . . \ .
. . . E . . . . .
```

```csharp
new StoryStarterPanel("B182", "Clockwork × Prism (Star-Ring Neighbor)", StoryPanelKind.Predict,
    "[2W_Clock-Prism | Tier S 81/100] Wing: Clockwork × Prism (Star-Ring Neighbor) | Shape: LShape 9x9 | Exits: (0,7),(7,0) | Steps: 21 (rev 1)", false,
    "_ _ _ _ . . . . .",
    "_ _ _ _ . . R r .",
    "_ _ _ _ . . . r .",
    "_ _ _ _ . R . R .",
    ". . . . \\ . . . .",
    ". . . / . . R Sv .",
    ". . . . . . . r .",
    ". . . . . . . \\ .",
    ". . . E . . . . ."),
```
</details>

<details><summary><b>#180 — 2W_Clock-Prism_S79_Predict_HShape_180</b> &nbsp;·&nbsp; Tier <b>S (79/100)</b> &nbsp;·&nbsp; <code>Predict</code> &nbsp;·&nbsp; <code>HShape 8x8</code></summary>

- **Asset Path**: `Assets/Levels/MyPuzzles/Bank/2_Intersections/Clockwork_x_Prism/2W_Clock-Prism_S79_Predict_HShape_180.asset`
- **Score Breakdown**: Trace `20.3` + Mechanics `35` + Decision `23.7` = **`79/100`**
- **Simulated Exits**: `(5,7), (5,3)` (`22` steps, `2` revisited cells)

```text
. . . _ _ . . .
. . . _ _ . . .
. . . . . / \ .
. / . . r . / .
. S> . . r R . E
. \ r . . / . .
. . . _ _ . R .
. . . _ _ . . .
```

```csharp
new StoryStarterPanel("B180", "Clockwork × Prism (Star-Ring Neighbor)", StoryPanelKind.Predict,
    "[2W_Clock-Prism | Tier S 79/100] Wing: Clockwork × Prism (Star-Ring Neighbor) | Shape: HShape 8x8 | Exits: (5,7),(5,3) | Steps: 22 (rev 2)", false,
    ". . . _ _ . . .",
    ". . . _ _ . . .",
    ". . . . . / \\ .",
    ". / . . r . / .",
    ". S> . . r R . E",
    ". \\ r . . / . .",
    ". . . _ _ . R .",
    ". . . _ _ . . ."),
```
</details>

---

## Prism × Sleepers (Star-Ring Neighbor) (`2W_Prism-Sleep` — 5 Puzzles)

- **Folder**: `Assets/Levels/MyPuzzles/Bank/2_Intersections/Prism_x_Sleepers/` &nbsp;|&nbsp; **Panel Studio Search**: `2W_Prism-Sleep` &nbsp;|&nbsp; **Recommended Gate**: `Prism + Sleepers (AND-gate)`

| ID | Asset Name | Tier / Score | Kind | Shape & Size | Par / Exits | Steps (Rev) | Key Mechanics |
| :---: | :--- | :---: | :---: | :--- | :--- | :---: | :--- |
| `194` | `2W_Prism-Sleep_S84_Route_Ring_194` | **S (`84`)** | `Route` | `Ring` `8x8` | **Par 4** (`2` exit) | `29` (`7`) | DualTarget-Splitter, SleeperWakeup, SelfCrossing, NonConvex-Ring, UniqueOptimal |
| `195` | `2W_Prism-Sleep_S81_Predict_Ring_195` | **S (`81`)** | `Predict` | `Ring` `8x8` | 2 exit(s): `(0,1),(3,2)` | `25` (`3`) | Splitter, SleeperWakeup, SelfCrossing, NonConvex-Ring, InnerCourtyardEdge |
| `192` | `2W_Prism-Sleep_S75_Route_Cross_192` | **S (`75`)** | `Route` | `Cross` `9x9` | **Par 4** (`2` exit) | `19` (`2`) | DualTarget-Splitter, SleeperWakeup, SelfCrossing, NonConvex-Cross, InnerCourtyardEdge, UniqueOptimal |
| `193` | `2W_Prism-Sleep_A74_Predict_HShape_193` | **A (`74`)** | `Predict` | `HShape` `9x9` | 2 exit(s): `(6,1),(6,7)` | `15` (`3`) | Splitter, SleeperWakeup, SelfCrossing, NonConvex-HShape, Rotated-270deg, InnerCourtyardEdge |
| `196` | `2W_Prism-Sleep_A72_Route_Cross_196` | **A (`72`)** | `Route` | `Cross` `8x8` | **Par 5** (`2` exit) | `26` (`5`) | DualTarget-Splitter, SleeperPass, SelfCrossing, NonConvex-Cross, InnerCourtyardEdge, UniqueOptimal |

<details><summary><b>#194 — 2W_Prism-Sleep_S84_Route_Ring_194</b> &nbsp;·&nbsp; Tier <b>S (84/100)</b> &nbsp;·&nbsp; <code>Route</code> &nbsp;·&nbsp; <code>Ring 8x8</code></summary>

- **Asset Path**: `Assets/Levels/MyPuzzles/Bank/2_Intersections/Prism_x_Sleepers/2W_Prism-Sleep_S84_Route_Ring_194.asset`
- **Score Breakdown**: Trace `30` + Mechanics `28` + Decision `26.5` = **`84/100`**
- **Solution**: **Par `4`** — turn `(1,1), (1,2), (6,1), (6,6)` → Targets `(0,2), (7,1)` (`1024` arrangements)

```text
. . X E . . . .
. \ a\ S^ . . \ .
. . . . . \ . .
. . . _ _ . . .
. . . _ _ . . .
. . a/ . . . a\ .
. a/ a/ . . a\ \ .
. X . . . . . .
```

```csharp
new StoryStarterPanel("B194", "Prism × Sleepers (Star-Ring Neighbor)", StoryPanelKind.Route,
    "[2W_Prism-Sleep | Tier S 84/100] Wing: Prism × Sleepers (Star-Ring Neighbor) | Shape: Ring 8x8 | Par: 4 (turn (1,1),(1,2),(6,1),(6,6)) -> (0,2),(7,1) | Steps: 29 (rev 7)", false,
    ". . X E . . . .",
    ". \\ a\\ S^ . . \\ .",
    ". . . . . \\ . .",
    ". . . _ _ . . .",
    ". . . _ _ . . .",
    ". . a/ . . . a\\ .",
    ". a/ a/ . . a\\ \\ .",
    ". X . . . . . ."),
```
</details>

<details><summary><b>#195 — 2W_Prism-Sleep_S81_Predict_Ring_195</b> &nbsp;·&nbsp; Tier <b>S (81/100)</b> &nbsp;·&nbsp; <code>Predict</code> &nbsp;·&nbsp; <code>Ring 8x8</code></summary>

- **Asset Path**: `Assets/Levels/MyPuzzles/Bank/2_Intersections/Prism_x_Sleepers/2W_Prism-Sleep_S81_Predict_Ring_195.asset`
- **Score Breakdown**: Trace `25.2` + Mechanics `31` + Decision `24.5` = **`81/100`**
- **Simulated Exits**: `(0,1), (3,2)` (`25` steps, `3` revisited cells)

```text
. . . . . . . .
. a/ a/ a\ . a/ \ .
. . . . . a/ . .
. a\ . _ _ . . .
E S< . _ _ . . .
. . . . . . . .
. \ . . . a\ / .
. . . . . . . .
```

```csharp
new StoryStarterPanel("B195", "Prism × Sleepers (Star-Ring Neighbor)", StoryPanelKind.Predict,
    "[2W_Prism-Sleep | Tier S 81/100] Wing: Prism × Sleepers (Star-Ring Neighbor) | Shape: Ring 8x8 | Exits: (0,1),(3,2) | Steps: 25 (rev 3)", false,
    ". . . . . . . .",
    ". a/ a/ a\\ . a/ \\ .",
    ". . . . . a/ . .",
    ". a\\ . _ _ . . .",
    "E S< . _ _ . . .",
    ". . . . . . . .",
    ". \\ . . . a\\ / .",
    ". . . . . . . ."),
```
</details>

<details><summary><b>#192 — 2W_Prism-Sleep_S75_Route_Cross_192</b> &nbsp;·&nbsp; Tier <b>S (75/100)</b> &nbsp;·&nbsp; <code>Route</code> &nbsp;·&nbsp; <code>Cross 9x9</code></summary>

- **Asset Path**: `Assets/Levels/MyPuzzles/Bank/2_Intersections/Prism_x_Sleepers/2W_Prism-Sleep_S75_Route_Cross_192.asset`
- **Score Breakdown**: Trace `18.4` + Mechanics `31` + Decision `25.8` = **`75/100`**
- **Solution**: **Par `4`** — turn `(2,5), (2,6), (3,5), (5,7)` → Targets `(1,6), (8,3)` (`512` arrangements)

```text
_ _ . . . E . _ _
_ _ . . . . X _ _
. . . . . a\ \ . .
. . . . . a/ . \ .
. . . . . . . . .
. . . / . S^ a\ \ .
. . . a/ . . . . .
_ _ . a/ . . . _ _
_ _ . X . . . _ _
```

```csharp
new StoryStarterPanel("B192", "Prism × Sleepers (Star-Ring Neighbor)", StoryPanelKind.Route,
    "[2W_Prism-Sleep | Tier S 75/100] Wing: Prism × Sleepers (Star-Ring Neighbor) | Shape: Cross 9x9 | Par: 4 (turn (2,5),(2,6),(3,5),(5,7)) -> (1,6),(8,3) | Steps: 19 (rev 2)", false,
    "_ _ . . . E . _ _",
    "_ _ . . . . X _ _",
    ". . . . . a\\ \\ . .",
    ". . . . . a/ . \\ .",
    ". . . . . . . . .",
    ". . . / . S^ a\\ \\ .",
    ". . . a/ . . . . .",
    "_ _ . a/ . . . _ _",
    "_ _ . X . . . _ _"),
```
</details>

<details><summary><b>#193 — 2W_Prism-Sleep_A74_Predict_HShape_193</b> &nbsp;·&nbsp; Tier <b>A (74/100)</b> &nbsp;·&nbsp; <code>Predict</code> &nbsp;·&nbsp; <code>HShape 9x9</code></summary>

- **Asset Path**: `Assets/Levels/MyPuzzles/Bank/2_Intersections/Prism_x_Sleepers/2W_Prism-Sleep_A74_Predict_HShape_193.asset`
- **Score Breakdown**: Trace `18.8` + Mechanics `31` + Decision `24.5` = **`74/100`**
- **Simulated Exits**: `(6,1), (6,7)` (`15` steps, `3` revisited cells)

```text
. . . . . . . . .
. . . . . . . . .
. . . . . . . . .
_ _ _ . . . _ _ _
_ _ _ . . . _ _ _
_ _ _ . a/ . _ _ _
. . . / a\ \ . . .
. \ a\ a/ \ S^ . / .
. . . E . . . . .
```

```csharp
new StoryStarterPanel("B193", "Prism × Sleepers (Star-Ring Neighbor)", StoryPanelKind.Predict,
    "[2W_Prism-Sleep | Tier A 74/100] Wing: Prism × Sleepers (Star-Ring Neighbor) | Shape: HShape 9x9 | Exits: (6,1),(6,7) | Steps: 15 (rev 3)", false,
    ". . . . . . . . .",
    ". . . . . . . . .",
    ". . . . . . . . .",
    "_ _ _ . . . _ _ _",
    "_ _ _ . . . _ _ _",
    "_ _ _ . a/ . _ _ _",
    ". . . / a\\ \\ . . .",
    ". \\ a\\ a/ \\ S^ . / .",
    ". . . E . . . . ."),
```
</details>

<details><summary><b>#196 — 2W_Prism-Sleep_A72_Route_Cross_196</b> &nbsp;·&nbsp; Tier <b>A (72/100)</b> &nbsp;·&nbsp; <code>Route</code> &nbsp;·&nbsp; <code>Cross 8x8</code></summary>

- **Asset Path**: `Assets/Levels/MyPuzzles/Bank/2_Intersections/Prism_x_Sleepers/2W_Prism-Sleep_A72_Route_Cross_196.asset`
- **Score Breakdown**: Trace `28.9` + Mechanics `14` + Decision `29.4` = **`72/100`**
- **Solution**: **Par `5`** — turn `(4,1), (4,5), (4,6), (5,2), (5,5)` → Targets `(1,5), (2,1)` (`512` arrangements)

```text
_ _ . . E . _ _
_ _ . . a/ X _ _
. X . . . . . .
. a\ / . . . \ .
. / . . . / \ .
. . / . S^ \ . .
_ _ . . . . _ _
_ _ . . . . _ _
```

```csharp
new StoryStarterPanel("B196", "Prism × Sleepers (Star-Ring Neighbor)", StoryPanelKind.Route,
    "[2W_Prism-Sleep | Tier A 72/100] Wing: Prism × Sleepers (Star-Ring Neighbor) | Shape: Cross 8x8 | Par: 5 (turn (4,1),(4,5),(4,6),(5,2),(5,5)) -> (1,5),(2,1) | Steps: 26 (rev 5)", false,
    "_ _ . . E . _ _",
    "_ _ . . a/ X _ _",
    ". X . . . . . .",
    ". a\\ / . . . \\ .",
    ". / . . . / \\ .",
    ". . / . S^ \\ . .",
    "_ _ . . . . _ _",
    "_ _ . . . . _ _"),
```
</details>

---

## Sleepers × Echoes (Star-Ring Neighbor) (`2W_Sleep-Echo` — 13 Puzzles)

- **Folder**: `Assets/Levels/MyPuzzles/Bank/2_Intersections/Sleepers_x_Echoes/` &nbsp;|&nbsp; **Panel Studio Search**: `2W_Sleep-Echo` &nbsp;|&nbsp; **Recommended Gate**: `Sleepers + Echoes (AND-gate)`

| ID | Asset Name | Tier / Score | Kind | Shape & Size | Par / Exits | Steps (Rev) | Key Mechanics |
| :---: | :--- | :---: | :---: | :--- | :--- | :---: | :--- |
| `056` | `2W_Sleep-Echo_B48_Predict_Ring_056` | **B (`48`)** | `Predict` | `Ring` `7x7` | 1 exit(s): `(2,6)` | `13` (`4`) | SleeperWakeup, TunnelBounce, SelfCrossing, NonConvex-Ring |
| `032` | `2W_Sleep-Echo_B47_Predict_LShape_032` | **B (`47`)** | `Predict` | `LShape` `7x7` | 1 exit(s): `(0,2)` | `14` (`4`) | SingleBeam-Labyrinth, SleeperWakeup, TunnelBounce, SelfCrossing, NonConvex-LShape, Rotated-90deg, InnerCourtyardEdge |
| `120` | `2W_Sleep-Echo_B47_Predict_Ring_120` | **B (`47`)** | `Predict` | `Ring` `7x7` | 1 exit(s): `(6,2)` | `15` (`5`) | SingleBeam-Labyrinth, SleeperWakeup, TunnelBounce, SelfCrossing, NonConvex-Ring |
| `040` | `2W_Sleep-Echo_B45_Predict_Square_040` | **B (`45`)** | `Predict` | `Square` `7x7` | 1 exit(s): `(6,3)` | `16` (`6`) | SingleBeam-Labyrinth, SleeperWakeup, TunnelBounce, SelfCrossing |
| `096` | `2W_Sleep-Echo_B45_Predict_Ring_096` | **B (`45`)** | `Predict` | `Ring` `7x7` | 1 exit(s): `(3,4)` | `12` (`2`) | SleeperWakeup, TunnelBounce, SelfCrossing, NonConvex-Ring, InnerCourtyardEdge |
| `112` | `2W_Sleep-Echo_B44_Predict_Square_112` | **B (`44`)** | `Predict` | `Square` `7x7` | 1 exit(s): `(6,2)` | `18` (`7`) | SingleBeam-Labyrinth, SleeperWakeup, TunnelBounce, SelfCrossing |
| `088` | `2W_Sleep-Echo_B43_Predict_Notch_088` | **B (`43`)** | `Predict` | `Notch` `7x7` | 1 exit(s): `(3,6)` | `9` (`3`) | SleeperWakeup, TunnelBounce, SelfCrossing, NonConvex-Notch, InnerCourtyardEdge |
| `104` | `2W_Sleep-Echo_B43_Predict_UShape_104` | **B (`43`)** | `Predict` | `UShape` `7x7` | 1 exit(s): `(3,3)` | `11` (`3`) | SleeperWakeup, TunnelBounce, SelfCrossing, NonConvex-UShape, Rotated-180deg, InnerCourtyardEdge |
| `128` | `2W_Sleep-Echo_B42_Predict_Cross_128` | **B (`42`)** | `Predict` | `Cross` `6x6` | 1 exit(s): `(4,1)` | `10` (`4`) | SleeperWakeup, TunnelBounce, SelfCrossing, NonConvex-Cross, InnerCourtyardEdge |
| `064` | `2W_Sleep-Echo_B41_Predict_Square_064` | **B (`41`)** | `Predict` | `Square` `6x6` | 1 exit(s): `(3,5)` | `16` (`5`) | SingleBeam-Labyrinth, SleeperWakeup, TunnelBounce, SelfCrossing |
| `072` | `2W_Sleep-Echo_B41_Predict_HShape_072` | **B (`41`)** | `Predict` | `HShape` `6x6` | 1 exit(s): `(5,3)` | `18` (`7`) | SingleBeam-Labyrinth, SleeperWakeup, TunnelBounce, SelfCrossing, NonConvex-HShape, Rotated-90deg |
| `136` | `2W_Sleep-Echo_B41_Predict_HShape_136` | **B (`41`)** | `Predict` | `HShape` `6x6` | 1 exit(s): `(2,4)` | `10` (`3`) | SleeperWakeup, TunnelBounce, SelfCrossing, NonConvex-HShape, Rotated-90deg, InnerCourtyardEdge |
| `048` | `2W_Sleep-Echo_B40_Predict_Cross_048` | **B (`40`)** | `Predict` | `Cross` `6x6` | 1 exit(s): `(1,1)` | `10` (`4`) | SleeperWakeup, TunnelBounce, SelfCrossing, NonConvex-Cross, InnerCourtyardEdge |

<details><summary><b>#056 — 2W_Sleep-Echo_B48_Predict_Ring_056</b> &nbsp;·&nbsp; Tier <b>B (48/100)</b> &nbsp;·&nbsp; <code>Predict</code> &nbsp;·&nbsp; <code>Ring 7x7</code></summary>

- **Asset Path**: `Assets/Levels/MyPuzzles/Bank/2_Intersections/Sleepers_x_Echoes/2W_Sleep-Echo_B48_Predict_Ring_056.asset`
- **Score Breakdown**: Trace `20.5` + Mechanics `11.2` + Decision `16.7` = **`48/100`**
- **Simulated Exits**: `(2,6)` (`13` steps, `4` revisited cells)

```text
. . . . . . .
. . . . . . .
. - . . . / .
. . . _ . . .
. a\ . . \ . .
. | . . . a/ E
. . . . . . .
```

```csharp
new StoryStarterPanel("B056", "Sleepers × Echoes (Star-Ring Neighbor)", StoryPanelKind.Predict,
    "[2W_Sleep-Echo | Tier B 48/100] Wing: Sleepers × Echoes (Star-Ring Neighbor) | Shape: Ring 7x7 | Exits: (2,6) | Steps: 13 (rev 4)", false,
    ". . . . . . .",
    ". . . . . . .",
    ". - . . . / .",
    ". . . _ . . .",
    ". a\\ . . \\ . .",
    ". | . . . a/ E",
    ". . . . . . ."),
```
</details>

<details><summary><b>#032 — 2W_Sleep-Echo_B47_Predict_LShape_032</b> &nbsp;·&nbsp; Tier <b>B (47/100)</b> &nbsp;·&nbsp; <code>Predict</code> &nbsp;·&nbsp; <code>LShape 7x7</code></summary>

- **Asset Path**: `Assets/Levels/MyPuzzles/Bank/2_Intersections/Sleepers_x_Echoes/2W_Sleep-Echo_B47_Predict_LShape_032.asset`
- **Score Breakdown**: Trace `21.1` + Mechanics `14.2` + Decision `11.8` = **`47/100`**
- **Simulated Exits**: `(0,2)` (`14` steps, `4` revisited cells)

```text
. . . . . . .
. . . . / . .
. - . . . . .
. . . a\ . . .
. . . . _ _ _
. \ a/ E _ _ _
. . . . _ _ _
```

```csharp
new StoryStarterPanel("B032", "Sleepers × Echoes (Star-Ring Neighbor)", StoryPanelKind.Predict,
    "[2W_Sleep-Echo | Tier B 47/100] Wing: Sleepers × Echoes (Star-Ring Neighbor) | Shape: LShape 7x7 | Exits: (0,2) | Steps: 14 (rev 4)", false,
    ". . . . . . .",
    ". . . . / . .",
    ". - . . . . .",
    ". . . a\\ . . .",
    ". . . . _ _ _",
    ". \\ a/ E _ _ _",
    ". . . . _ _ _"),
```
</details>

<details><summary><b>#120 — 2W_Sleep-Echo_B47_Predict_Ring_120</b> &nbsp;·&nbsp; Tier <b>B (47/100)</b> &nbsp;·&nbsp; <code>Predict</code> &nbsp;·&nbsp; <code>Ring 7x7</code></summary>

- **Asset Path**: `Assets/Levels/MyPuzzles/Bank/2_Intersections/Sleepers_x_Echoes/2W_Sleep-Echo_B47_Predict_Ring_120.asset`
- **Score Breakdown**: Trace `21.8` + Mechanics `11.2` + Decision `14.2` = **`47/100`**
- **Simulated Exits**: `(6,2)` (`15` steps, `5` revisited cells)

```text
. . . . . . .
. - | a/ . . .
. | . . . . .
. . . _ . . .
. . . . . . .
. \ a\ . . . E
. . . . . . .
```

```csharp
new StoryStarterPanel("B120", "Sleepers × Echoes (Star-Ring Neighbor)", StoryPanelKind.Predict,
    "[2W_Sleep-Echo | Tier B 47/100] Wing: Sleepers × Echoes (Star-Ring Neighbor) | Shape: Ring 7x7 | Exits: (6,2) | Steps: 15 (rev 5)", false,
    ". . . . . . .",
    ". - | a/ . . .",
    ". | . . . . .",
    ". . . _ . . .",
    ". . . . . . .",
    ". \\ a\\ . . . E",
    ". . . . . . ."),
```
</details>

<details><summary><b>#040 — 2W_Sleep-Echo_B45_Predict_Square_040</b> &nbsp;·&nbsp; Tier <b>B (45/100)</b> &nbsp;·&nbsp; <code>Predict</code> &nbsp;·&nbsp; <code>Square 7x7</code></summary>

- **Asset Path**: `Assets/Levels/MyPuzzles/Bank/2_Intersections/Sleepers_x_Echoes/2W_Sleep-Echo_B45_Predict_Square_040.asset`
- **Score Breakdown**: Trace `22.4` + Mechanics `7.2` + Decision `15.1` = **`45/100`**
- **Simulated Exits**: `(6,3)` (`16` steps, `6` revisited cells)

```text
. . . . . . .
. - . . . . .
. . a\ | . . .
. . . . . . .
. . \ . . . .
. \ . a\ . . E
. . . . . . .
```

```csharp
new StoryStarterPanel("B040", "Sleepers × Echoes (Star-Ring Neighbor)", StoryPanelKind.Predict,
    "[2W_Sleep-Echo | Tier B 45/100] Wing: Sleepers × Echoes (Star-Ring Neighbor) | Shape: Square 7x7 | Exits: (6,3) | Steps: 16 (rev 6)", false,
    ". . . . . . .",
    ". - . . . . .",
    ". . a\\ | . . .",
    ". . . . . . .",
    ". . \\ . . . .",
    ". \\ . a\\ . . E",
    ". . . . . . ."),
```
</details>

<details><summary><b>#096 — 2W_Sleep-Echo_B45_Predict_Ring_096</b> &nbsp;·&nbsp; Tier <b>B (45/100)</b> &nbsp;·&nbsp; <code>Predict</code> &nbsp;·&nbsp; <code>Ring 7x7</code></summary>

- **Asset Path**: `Assets/Levels/MyPuzzles/Bank/2_Intersections/Sleepers_x_Echoes/2W_Sleep-Echo_B45_Predict_Ring_096.asset`
- **Score Breakdown**: Trace `13.8` + Mechanics `14.2` + Decision `16.7` = **`45/100`**
- **Simulated Exits**: `(3,4)` (`12` steps, `2` revisited cells)

```text
. . . . . . .
. . . . . - .
. . a/ . . . .
. . . _ . a/ .
. a\ . . / . .
E . . . . / .
. . . . . . .
```

```csharp
new StoryStarterPanel("B096", "Sleepers × Echoes (Star-Ring Neighbor)", StoryPanelKind.Predict,
    "[2W_Sleep-Echo | Tier B 45/100] Wing: Sleepers × Echoes (Star-Ring Neighbor) | Shape: Ring 7x7 | Exits: (3,4) | Steps: 12 (rev 2)", false,
    ". . . . . . .",
    ". . . . . - .",
    ". . a/ . . . .",
    ". . . _ . a/ .",
    ". a\\ . . / . .",
    "E . . . . / .",
    ". . . . . . ."),
```
</details>

<details><summary><b>#112 — 2W_Sleep-Echo_B44_Predict_Square_112</b> &nbsp;·&nbsp; Tier <b>B (44/100)</b> &nbsp;·&nbsp; <code>Predict</code> &nbsp;·&nbsp; <code>Square 7x7</code></summary>

- **Asset Path**: `Assets/Levels/MyPuzzles/Bank/2_Intersections/Sleepers_x_Echoes/2W_Sleep-Echo_B44_Predict_Square_112.asset`
- **Score Breakdown**: Trace `23.7` + Mechanics `7.2` + Decision `12.6` = **`44/100`**
- **Simulated Exits**: `(6,2)` (`18` steps, `7` revisited cells)

```text
. . . . . . .
. . . . . . .
. . . . / \ .
. . . | . . .
. . . \ . | .
. . / . a/ - .
. . . . E . .
```

```csharp
new StoryStarterPanel("B112", "Sleepers × Echoes (Star-Ring Neighbor)", StoryPanelKind.Predict,
    "[2W_Sleep-Echo | Tier B 44/100] Wing: Sleepers × Echoes (Star-Ring Neighbor) | Shape: Square 7x7 | Exits: (6,2) | Steps: 18 (rev 7)", false,
    ". . . . . . .",
    ". . . . . . .",
    ". . . . / \\ .",
    ". . . | . . .",
    ". . . \\ . | .",
    ". . / . a/ - .",
    ". . . . E . ."),
```
</details>

<details><summary><b>#088 — 2W_Sleep-Echo_B43_Predict_Notch_088</b> &nbsp;·&nbsp; Tier <b>B (43/100)</b> &nbsp;·&nbsp; <code>Predict</code> &nbsp;·&nbsp; <code>Notch 7x7</code></summary>

- **Asset Path**: `Assets/Levels/MyPuzzles/Bank/2_Intersections/Sleepers_x_Echoes/2W_Sleep-Echo_B43_Predict_Notch_088.asset`
- **Score Breakdown**: Trace `14.8` + Mechanics `14.2` + Decision `14.3` = **`43/100`**
- **Simulated Exits**: `(3,6)` (`9` steps, `3` revisited cells)

```text
. . . _ _ _ _
. . . _ _ _ _
. / . . E . .
. . . . a/ a\ .
. \ | . / . .
. a\ . . . . .
. . . . . . .
```

```csharp
new StoryStarterPanel("B088", "Sleepers × Echoes (Star-Ring Neighbor)", StoryPanelKind.Predict,
    "[2W_Sleep-Echo | Tier B 43/100] Wing: Sleepers × Echoes (Star-Ring Neighbor) | Shape: Notch 7x7 | Exits: (3,6) | Steps: 9 (rev 3)", false,
    ". . . _ _ _ _",
    ". . . _ _ _ _",
    ". / . . E . .",
    ". . . . a/ a\\ .",
    ". \\ | . / . .",
    ". a\\ . . . . .",
    ". . . . . . ."),
```
</details>

<details><summary><b>#104 — 2W_Sleep-Echo_B43_Predict_UShape_104</b> &nbsp;·&nbsp; Tier <b>B (43/100)</b> &nbsp;·&nbsp; <code>Predict</code> &nbsp;·&nbsp; <code>UShape 7x7</code></summary>

- **Asset Path**: `Assets/Levels/MyPuzzles/Bank/2_Intersections/Sleepers_x_Echoes/2W_Sleep-Echo_B43_Predict_UShape_104.asset`
- **Score Breakdown**: Trace `16.2` + Mechanics `14.2` + Decision `12.2` = **`43/100`**
- **Simulated Exits**: `(3,3)` (`11` steps, `3` revisited cells)

```text
. . . . . . .
. - / a\ . . E
. | / . . a\ .
. . . . . . .
. . . _ . . .
. . . _ . . .
. . . _ . . .
```

```csharp
new StoryStarterPanel("B104", "Sleepers × Echoes (Star-Ring Neighbor)", StoryPanelKind.Predict,
    "[2W_Sleep-Echo | Tier B 43/100] Wing: Sleepers × Echoes (Star-Ring Neighbor) | Shape: UShape 7x7 | Exits: (3,3) | Steps: 11 (rev 3)", false,
    ". . . . . . .",
    ". - / a\\ . . E",
    ". | / . . a\\ .",
    ". . . . . . .",
    ". . . _ . . .",
    ". . . _ . . .",
    ". . . _ . . ."),
```
</details>

<details><summary><b>#128 — 2W_Sleep-Echo_B42_Predict_Cross_128</b> &nbsp;·&nbsp; Tier <b>B (42/100)</b> &nbsp;·&nbsp; <code>Predict</code> &nbsp;·&nbsp; <code>Cross 6x6</code></summary>

- **Asset Path**: `Assets/Levels/MyPuzzles/Bank/2_Intersections/Sleepers_x_Echoes/2W_Sleep-Echo_B42_Predict_Cross_128.asset`
- **Score Breakdown**: Trace `18.5` + Mechanics `14.2` + Decision `9.4` = **`42/100`**
- **Simulated Exits**: `(4,1)` (`10` steps, `4` revisited cells)

```text
_ _ . . _ _
_ . / | . _
. / . | . .
. . . . . .
_ . a/ . . _
_ _ E . _ _
```

```csharp
new StoryStarterPanel("B128", "Sleepers × Echoes (Star-Ring Neighbor)", StoryPanelKind.Predict,
    "[2W_Sleep-Echo | Tier B 42/100] Wing: Sleepers × Echoes (Star-Ring Neighbor) | Shape: Cross 6x6 | Exits: (4,1) | Steps: 10 (rev 4)", false,
    "_ _ . . _ _",
    "_ . / | . _",
    ". / . | . .",
    ". . . . . .",
    "_ . a/ . . _",
    "_ _ E . _ _"),
```
</details>

<details><summary><b>#064 — 2W_Sleep-Echo_B41_Predict_Square_064</b> &nbsp;·&nbsp; Tier <b>B (41/100)</b> &nbsp;·&nbsp; <code>Predict</code> &nbsp;·&nbsp; <code>Square 6x6</code></summary>

- **Asset Path**: `Assets/Levels/MyPuzzles/Bank/2_Intersections/Sleepers_x_Echoes/2W_Sleep-Echo_B41_Predict_Square_064.asset`
- **Score Breakdown**: Trace `22.4` + Mechanics `7.2` + Decision `11` = **`41/100`**
- **Simulated Exits**: `(3,5)` (`16` steps, `5` revisited cells)

```text
. . . . . .
. / . . | .
. . a\ . . .
. a\ a/ . . .
. . . . / .
. E . . . .
```

```csharp
new StoryStarterPanel("B064", "Sleepers × Echoes (Star-Ring Neighbor)", StoryPanelKind.Predict,
    "[2W_Sleep-Echo | Tier B 41/100] Wing: Sleepers × Echoes (Star-Ring Neighbor) | Shape: Square 6x6 | Exits: (3,5) | Steps: 16 (rev 5)", false,
    ". . . . . .",
    ". / . . | .",
    ". . a\\ . . .",
    ". a\\ a/ . . .",
    ". . . . / .",
    ". E . . . ."),
```
</details>

<details><summary><b>#072 — 2W_Sleep-Echo_B41_Predict_HShape_072</b> &nbsp;·&nbsp; Tier <b>B (41/100)</b> &nbsp;·&nbsp; <code>Predict</code> &nbsp;·&nbsp; <code>HShape 6x6</code></summary>

- **Asset Path**: `Assets/Levels/MyPuzzles/Bank/2_Intersections/Sleepers_x_Echoes/2W_Sleep-Echo_B41_Predict_HShape_072.asset`
- **Score Breakdown**: Trace `23.7` + Mechanics `11.2` + Decision `6` = **`41/100`**
- **Simulated Exits**: `(5,3)` (`18` steps, `7` revisited cells)

```text
. . . . . .
. . / a\ . E
_ . . . . _
_ . . . . _
. . \ . | .
. . . . . .
```

```csharp
new StoryStarterPanel("B072", "Sleepers × Echoes (Star-Ring Neighbor)", StoryPanelKind.Predict,
    "[2W_Sleep-Echo | Tier B 41/100] Wing: Sleepers × Echoes (Star-Ring Neighbor) | Shape: HShape 6x6 | Exits: (5,3) | Steps: 18 (rev 7)", false,
    ". . . . . .",
    ". . / a\\ . E",
    "_ . . . . _",
    "_ . . . . _",
    ". . \\ . | .",
    ". . . . . ."),
```
</details>

<details><summary><b>#136 — 2W_Sleep-Echo_B41_Predict_HShape_136</b> &nbsp;·&nbsp; Tier <b>B (41/100)</b> &nbsp;·&nbsp; <code>Predict</code> &nbsp;·&nbsp; <code>HShape 6x6</code></summary>

- **Asset Path**: `Assets/Levels/MyPuzzles/Bank/2_Intersections/Sleepers_x_Echoes/2W_Sleep-Echo_B41_Predict_HShape_136.asset`
- **Score Breakdown**: Trace `15.5` + Mechanics `14.2` + Decision `11` = **`41/100`**
- **Simulated Exits**: `(2,4)` (`10` steps, `3` revisited cells)

```text
. . . . . .
. | . \ a/ .
_ . . a\ . _
_ . . . . _
. . \ . . .
. . . E . .
```

```csharp
new StoryStarterPanel("B136", "Sleepers × Echoes (Star-Ring Neighbor)", StoryPanelKind.Predict,
    "[2W_Sleep-Echo | Tier B 41/100] Wing: Sleepers × Echoes (Star-Ring Neighbor) | Shape: HShape 6x6 | Exits: (2,4) | Steps: 10 (rev 3)", false,
    ". . . . . .",
    ". | . \\ a/ .",
    "_ . . a\\ . _",
    "_ . . . . _",
    ". . \\ . . .",
    ". . . E . ."),
```
</details>

<details><summary><b>#048 — 2W_Sleep-Echo_B40_Predict_Cross_048</b> &nbsp;·&nbsp; Tier <b>B (40/100)</b> &nbsp;·&nbsp; <code>Predict</code> &nbsp;·&nbsp; <code>Cross 6x6</code></summary>

- **Asset Path**: `Assets/Levels/MyPuzzles/Bank/2_Intersections/Sleepers_x_Echoes/2W_Sleep-Echo_B40_Predict_Cross_048.asset`
- **Score Breakdown**: Trace `18.5` + Mechanics `14.2` + Decision `6.9` = **`40/100`**
- **Simulated Exits**: `(1,1)` (`10` steps, `4` revisited cells)

```text
_ _ E . _ _
_ . a\ . . _
. . . . - .
. . . . . .
_ . \ | . _
_ _ . . _ _
```

```csharp
new StoryStarterPanel("B048", "Sleepers × Echoes (Star-Ring Neighbor)", StoryPanelKind.Predict,
    "[2W_Sleep-Echo | Tier B 40/100] Wing: Sleepers × Echoes (Star-Ring Neighbor) | Shape: Cross 6x6 | Exits: (1,1) | Steps: 10 (rev 4)", false,
    "_ _ E . _ _",
    "_ . a\\ . . _",
    ". . . . - .",
    ". . . . . .",
    "_ . \\ | . _",
    "_ _ . . _ _"),
```
</details>

---

## Echoes × GlassWedge (Star-Ring Neighbor) (`2W_Echo-Glass` — 5 Puzzles)

- **Folder**: `Assets/Levels/MyPuzzles/Bank/2_Intersections/Echoes_x_GlassWedge/` &nbsp;|&nbsp; **Panel Studio Search**: `2W_Echo-Glass` &nbsp;|&nbsp; **Recommended Gate**: `Echoes + GlassWedge (AND-gate)`

| ID | Asset Name | Tier / Score | Kind | Shape & Size | Par / Exits | Steps (Rev) | Key Mechanics |
| :---: | :--- | :---: | :---: | :--- | :--- | :---: | :--- |
| `205` | `2W_Echo-Glass_A63_Route_Cross_205` | **A (`63`)** | `Route` | `Cross` `8x8` | **Par 6** (`1` exit) | `14` (`2`) | Directional, TunnelBounce, SelfCrossing, NonConvex-Cross, InnerCourtyardEdge, UniqueOptimal |
| `206` | `2W_Echo-Glass_A60_Predict_UShape_206` | **A (`60`)** | `Predict` | `UShape` `9x9` | 1 exit(s): `(8,5)` | `24` (`8`) | Directional, Triangle, TunnelBounce, SelfCrossing, NonConvex-UShape, Rotated-90deg |
| `208` | `2W_Echo-Glass_A59_Route_LShape_208` | **A (`59`)** | `Route` | `LShape` `9x9` | **Par 4** (`1` exit) | `16` (`4`) | Directional, TunnelBounce, WallCavity, SelfCrossing, NonConvex-LShape, InnerCourtyardEdge |
| `207` | `2W_Echo-Glass_B51_Branch_TShape_207` | **B (`51`)** | `Branch` | `TShape` `8x8` | **Branch** (`4` @ `7/6/7/5t`) | `10` (`0`) | Directional, Triangle, TunnelBounce, NonConvex-TShape, Rotated-270deg, InnerCourtyardEdge, 4-WayBranch |
| `080` | `2W_Echo-Glass_B40_Predict_UShape_080` | **B (`40`)** | `Predict` | `UShape` `6x6` | 1 exit(s): `(0,2)` | `16` (`6`) | SingleBeam-Labyrinth, Directional, TunnelBounce, SelfCrossing, NonConvex-UShape, Rotated-90deg |

<details><summary><b>#205 — 2W_Echo-Glass_A63_Route_Cross_205</b> &nbsp;·&nbsp; Tier <b>A (63/100)</b> &nbsp;·&nbsp; <code>Route</code> &nbsp;·&nbsp; <code>Cross 8x8</code></summary>

- **Asset Path**: `Assets/Levels/MyPuzzles/Bank/2_Intersections/Echoes_x_GlassWedge/2W_Echo-Glass_A63_Route_Cross_205.asset`
- **Score Breakdown**: Trace `15.1` + Mechanics `14.2` + Decision `34.2` = **`63/100`**
- **Solution**: **Par `6`** — turn `(4,1), (5,2), (5,3), (6,3), (6,4)` → Targets `(6,5)` (`2048` arrangements)

```text
_ _ . . . . _ _
_ _ . . . . _ _
. . . . . . . .
. - . . . . . .
. Dtr Dtr Dtr . . . E
. . / / . . . .
_ _ . / | X _ _
_ _ . . . . _ _
```

```csharp
new StoryStarterPanel("B205", "Echoes × GlassWedge (Star-Ring Neighbor)", StoryPanelKind.Route,
    "[2W_Echo-Glass | Tier A 63/100] Wing: Echoes × GlassWedge (Star-Ring Neighbor) | Shape: Cross 8x8 | Par: 6 (turn (4,1),(5,2),(5,3),(6,3),(6,4)) -> (6,5) | Steps: 14 (rev 2)", false,
    "_ _ . . . . _ _",
    "_ _ . . . . _ _",
    ". . . . . . . .",
    ". - . . . . . .",
    ". Dtr Dtr Dtr . . . E",
    ". . / / . . . .",
    "_ _ . / | X _ _",
    "_ _ . . . . _ _"),
```
</details>

<details><summary><b>#206 — 2W_Echo-Glass_A60_Predict_UShape_206</b> &nbsp;·&nbsp; Tier <b>A (60/100)</b> &nbsp;·&nbsp; <code>Predict</code> &nbsp;·&nbsp; <code>UShape 9x9</code></summary>

- **Asset Path**: `Assets/Levels/MyPuzzles/Bank/2_Intersections/Echoes_x_GlassWedge/2W_Echo-Glass_A60_Predict_UShape_206.asset`
- **Score Breakdown**: Trace `27.6` + Mechanics `12.4` + Decision `20` = **`60/100`**
- **Simulated Exits**: `(8,5)` (`24` steps, `8` revisited cells)

```text
. . . _ _ _ . . .
. . . _ _ _ . . .
. . . _ _ _ . Dtl .
. . . _ _ _ . . .
. Ttl \ . . . . | .
. Ttl . Dtr - . . Tbl .
. . | Dtl . \ . . .
. . \ / . . . . .
. E . . . . . . .
```

```csharp
new StoryStarterPanel("B206", "Echoes × GlassWedge (Star-Ring Neighbor)", StoryPanelKind.Predict,
    "[2W_Echo-Glass | Tier A 60/100] Wing: Echoes × GlassWedge (Star-Ring Neighbor) | Shape: UShape 9x9 | Exits: (8,5) | Steps: 24 (rev 8)", false,
    ". . . _ _ _ . . .",
    ". . . _ _ _ . . .",
    ". . . _ _ _ . Dtl .",
    ". . . _ _ _ . . .",
    ". Ttl \\ . . . . | .",
    ". Ttl . Dtr - . . Tbl .",
    ". . | Dtl . \\ . . .",
    ". . \\ / . . . . .",
    ". E . . . . . . ."),
```
</details>

<details><summary><b>#208 — 2W_Echo-Glass_A59_Route_LShape_208</b> &nbsp;·&nbsp; Tier <b>A (59/100)</b> &nbsp;·&nbsp; <code>Route</code> &nbsp;·&nbsp; <code>LShape 9x9</code></summary>

- **Asset Path**: `Assets/Levels/MyPuzzles/Bank/2_Intersections/Echoes_x_GlassWedge/2W_Echo-Glass_A59_Route_LShape_208.asset`
- **Score Breakdown**: Trace `22.4` + Mechanics `11.8` + Decision `24.8` = **`59/100`**
- **Solution**: **Par `4`** — turn `(2,2), (3,2), (4,2), (6,1)` → Targets `(2,0)` (`4096` arrangements)

```text
. . . . . . . . .
. . . . . . . . .
X Dbr / . / . . \ .
. # - # . . . . .
. . - . Dtl . . . .
. . . . . _ _ _ _
. / Dbr . E _ _ _ _
. . . . . _ _ _ _
. . . . . _ _ _ _
```

```csharp
new StoryStarterPanel("B208", "Echoes × GlassWedge (Star-Ring Neighbor)", StoryPanelKind.Route,
    "[2W_Echo-Glass | Tier A 59/100] Wing: Echoes × GlassWedge (Star-Ring Neighbor) | Shape: LShape 9x9 | Par: 4 (turn (2,2),(3,2),(4,2),(6,1)) -> (2,0) | Steps: 16 (rev 4)", false,
    ". . . . . . . . .",
    ". . . . . . . . .",
    "X Dbr / . / . . \\ .",
    ". # - # . . . . .",
    ". . - . Dtl . . . .",
    ". . . . . _ _ _ _",
    ". / Dbr . E _ _ _ _",
    ". . . . . _ _ _ _",
    ". . . . . _ _ _ _"),
```
</details>

<details><summary><b>#207 — 2W_Echo-Glass_B51_Branch_TShape_207</b> &nbsp;·&nbsp; Tier <b>B (51/100)</b> &nbsp;·&nbsp; <code>Branch</code> &nbsp;·&nbsp; <code>TShape 8x8</code></summary>

- **Asset Path**: `Assets/Levels/MyPuzzles/Bank/2_Intersections/Echoes_x_GlassWedge/2W_Echo-Glass_B51_Branch_TShape_207.asset`
- **Score Breakdown**: Trace `6.5` + Mechanics `9.4` + Decision `35` = **`51/100`**
- **Branch Targets**: `(1,4), (2,2), (5,2), (5,3)` (min taps per branch: `7 / 6 / 7 / 5`, `4096` arrangements)

```text
_ _ _ _ . . . .
_ _ _ _ X / . E
. . X . . Ttl \ .
. . \ \ / . . .
. . | / | . Dtr .
. . X X . . . .
_ _ _ _ . . . .
_ _ _ _ . . . .
```

```csharp
new StoryStarterPanel("B207", "Echoes × GlassWedge (Star-Ring Neighbor)", StoryPanelKind.Branch,
    "[2W_Echo-Glass | Tier B 51/100] Wing: Echoes × GlassWedge (Star-Ring Neighbor) | Shape: TShape 8x8 | Branch (4 exits @ 7/6/7/5t) -> (1,4),(2,2),(5,2),(5,3) | Steps: 10 (rev 0)", false,
    "_ _ _ _ . . . .",
    "_ _ _ _ X / . E",
    ". . X . . Ttl \\ .",
    ". . \\ \\ / . . .",
    ". . | / | . Dtr .",
    ". . X X . . . .",
    "_ _ _ _ . . . .",
    "_ _ _ _ . . . ."),
```
</details>

<details><summary><b>#080 — 2W_Echo-Glass_B40_Predict_UShape_080</b> &nbsp;·&nbsp; Tier <b>B (40/100)</b> &nbsp;·&nbsp; <code>Predict</code> &nbsp;·&nbsp; <code>UShape 6x6</code></summary>

- **Asset Path**: `Assets/Levels/MyPuzzles/Bank/2_Intersections/Echoes_x_GlassWedge/2W_Echo-Glass_B40_Predict_UShape_080.asset`
- **Score Breakdown**: Trace `22.4` + Mechanics `7.6` + Decision `10.2` = **`40/100`**
- **Simulated Exits**: `(0,2)` (`16` steps, `6` revisited cells)

```text
. . . . . .
. | . \ - .
. . . . . _
. / . . . _
. . \ Dbr . .
. . . E . .
```

```csharp
new StoryStarterPanel("B080", "Echoes × GlassWedge (Star-Ring Neighbor)", StoryPanelKind.Predict,
    "[2W_Echo-Glass | Tier B 40/100] Wing: Echoes × GlassWedge (Star-Ring Neighbor) | Shape: UShape 6x6 | Exits: (0,2) | Steps: 16 (rev 6)", false,
    ". . . . . .",
    ". | . \\ - .",
    ". . . . . _",
    ". / . . . _",
    ". . \\ Dbr . .",
    ". . . E . ."),
```
</details>

---

## Relay × GlassWedge (Star-Ring Neighbor) (`2W_Relay-Glass` — 9 Puzzles)

- **Folder**: `Assets/Levels/MyPuzzles/Bank/2_Intersections/Relay_x_GlassWedge/` &nbsp;|&nbsp; **Panel Studio Search**: `2W_Relay-Glass` &nbsp;|&nbsp; **Recommended Gate**: `Relay + GlassWedge (AND-gate)`

| ID | Asset Name | Tier / Score | Kind | Shape & Size | Par / Exits | Steps (Rev) | Key Mechanics |
| :---: | :--- | :---: | :---: | :--- | :--- | :---: | :--- |
| `070` | `2W_Relay-Glass_A73_Branch_Cross_070` | **A (`73`)** | `Branch` | `Cross` `8x8` | **Branch** (`3` @ `3/2/4t`) | `24` (`10`) | Teleporter, Directional, Triangle, SelfCrossing, NonConvex-Cross, InnerCourtyardEdge, 3-WayBranch |
| `038` | `2W_Relay-Glass_A68_Branch_TShape_038` | **A (`68`)** | `Branch` | `TShape` `8x8` | **Branch** (`4` @ `4/6/3/7t`) | `19` (`2`) | Teleporter, Directional, Triangle, SelfCrossing, NonConvex-TShape, Rotated-180deg, InnerCourtyardEdge, 4-WayBranch |
| `045` | `2W_Relay-Glass_A68_Branch_UShape_045` | **A (`68`)** | `Branch` | `UShape` `8x8` | **Branch** (`4` @ `3/2/5/4t`) | `17` (`6`) | Teleporter, Directional, Triangle, SelfCrossing, NonConvex-UShape, Rotated-180deg, InnerCourtyardEdge, 4-WayBranch |
| `119` | `2W_Relay-Glass_A68_Branch_LShape_119` | **A (`68`)** | `Branch` | `LShape` `7x7` | **Branch** (`3` @ `4/3/5t`) | `13` (`4`) | Teleporter, Directional, Triangle, SelfCrossing, NonConvex-LShape, Rotated-270deg, InnerCourtyardEdge, 3-WayBranch |
| `134` | `2W_Relay-Glass_A68_Route_Cross_134` | **A (`68`)** | `Route` | `Cross` `8x8` | **Par 3** (`1` exit) | `24` (`9`) | Teleporter, Directional, Triangle, SelfCrossing, NonConvex-Cross |
| `055` | `2W_Relay-Glass_A66_Branch_Notch_055` | **A (`66`)** | `Branch` | `Notch` `8x8` | **Branch** (`4` @ `8/3/2/3t`) | `13` (`4`) | Teleporter, Directional, Triangle, SelfCrossing, NonConvex-Notch, Rotated-180deg, 4-WayBranch |
| `110` | `2W_Relay-Glass_A66_Branch_Notch_110` | **A (`66`)** | `Branch` | `Notch` `8x8` | **Branch** (`4` @ `3/5/2/3t`) | `21` (`4`) | Teleporter, Directional, Triangle, SelfCrossing, NonConvex-Notch, Rotated-90deg, 4-WayBranch |
| `029` | `2W_Relay-Glass_A65_Route_Cross_029` | **A (`65`)** | `Route` | `Cross` `8x8` | **Par 5** (`1` exit) | `14` (`4`) | Teleporter, Directional, Triangle, SelfCrossing, NonConvex-Cross, UniqueOptimal |
| `079` | `2W_Relay-Glass_A61_Route_Cross_079` | **A (`61`)** | `Route` | `Cross` `8x8` | **Par 7** (`1` exit) | `15` (`2`) | Teleporter, Directional, Triangle, SelfCrossing, NonConvex-Cross, UniqueOptimal |

<details><summary><b>#070 — 2W_Relay-Glass_A73_Branch_Cross_070</b> &nbsp;·&nbsp; Tier <b>A (73/100)</b> &nbsp;·&nbsp; <code>Branch</code> &nbsp;·&nbsp; <code>Cross 8x8</code></summary>

- **Asset Path**: `Assets/Levels/MyPuzzles/Bank/2_Intersections/Relay_x_GlassWedge/2W_Relay-Glass_A73_Branch_Cross_070.asset`
- **Score Breakdown**: Trace `27.6` + Mechanics `19.3` + Decision `26` = **`73/100`**
- **Branch Targets**: `(0,3), (5,1), (5,6)` (min taps per branch: `3 / 2 / 4`, `128` arrangements)

```text
_ _ . X . . _ _
_ _ . / t3 . _ _
. . . . . . . .
. Ttl . . . . . .
. . . . . . . .
. X . Dtr . . X .
_ _ . t3 Tbl . _ _
_ _ . . E . _ _
```

```csharp
new StoryStarterPanel("B070", "Relay × GlassWedge (Star-Ring Neighbor)", StoryPanelKind.Branch,
    "[2W_Relay-Glass | Tier A 73/100] Wing: Relay × GlassWedge (Star-Ring Neighbor) | Shape: Cross 8x8 | Branch (3 exits @ 3/2/4t) -> (0,3),(5,1),(5,6) | Steps: 24 (rev 10)", false,
    "_ _ . X . . _ _",
    "_ _ . / t3 . _ _",
    ". . . . . . . .",
    ". Ttl . . . . . .",
    ". . . . . . . .",
    ". X . Dtr . . X .",
    "_ _ . t3 Tbl . _ _",
    "_ _ . . E . _ _"),
```
</details>

<details><summary><b>#038 — 2W_Relay-Glass_A68_Branch_TShape_038</b> &nbsp;·&nbsp; Tier <b>A (68/100)</b> &nbsp;·&nbsp; <code>Branch</code> &nbsp;·&nbsp; <code>TShape 8x8</code></summary>

- **Asset Path**: `Assets/Levels/MyPuzzles/Bank/2_Intersections/Relay_x_GlassWedge/2W_Relay-Glass_A68_Branch_TShape_038.asset`
- **Score Breakdown**: Trace `18.4` + Mechanics `16.9` + Decision `32.5` = **`68/100`**
- **Branch Targets**: `(0,3), (0,4), (1,2), (7,1)` (min taps per branch: `4 / 6 / 3 / 7`, `128` arrangements)

```text
_ _ . X X . _ _
_ _ X Dtr / . _ _
_ _ . t1 . . _ _
_ _ . . . . _ _
. . t1 . . Tbr . .
. . Ttl . t2 . . .
. t2 . . . . . E
. X . . . . . .
```

```csharp
new StoryStarterPanel("B038", "Relay × GlassWedge (Star-Ring Neighbor)", StoryPanelKind.Branch,
    "[2W_Relay-Glass | Tier A 68/100] Wing: Relay × GlassWedge (Star-Ring Neighbor) | Shape: TShape 8x8 | Branch (4 exits @ 4/6/3/7t) -> (0,3),(0,4),(1,2),(7,1) | Steps: 19 (rev 2)", false,
    "_ _ . X X . _ _",
    "_ _ X Dtr / . _ _",
    "_ _ . t1 . . _ _",
    "_ _ . . . . _ _",
    ". . t1 . . Tbr . .",
    ". . Ttl . t2 . . .",
    ". t2 . . . . . E",
    ". X . . . . . ."),
```
</details>

<details><summary><b>#045 — 2W_Relay-Glass_A68_Branch_UShape_045</b> &nbsp;·&nbsp; Tier <b>A (68/100)</b> &nbsp;·&nbsp; <code>Branch</code> &nbsp;·&nbsp; <code>UShape 8x8</code></summary>

- **Asset Path**: `Assets/Levels/MyPuzzles/Bank/2_Intersections/Relay_x_GlassWedge/2W_Relay-Glass_A68_Branch_UShape_045.asset`
- **Score Breakdown**: Trace `23` + Mechanics `14.4` + Decision `30.8` = **`68/100`**
- **Branch Targets**: `(0,2), (0,5), (3,0), (3,3)` (min taps per branch: `3 / 2 / 5 / 4`, `64` arrangements)

```text
. . X . . X . .
. t1 . . . Dtl . E
. . Ttr . . t1 . .
X . \ X . . \ .
. . . _ _ . . .
. . . _ _ . . .
. . . _ _ . . .
. . . _ _ . . .
```

```csharp
new StoryStarterPanel("B045", "Relay × GlassWedge (Star-Ring Neighbor)", StoryPanelKind.Branch,
    "[2W_Relay-Glass | Tier A 68/100] Wing: Relay × GlassWedge (Star-Ring Neighbor) | Shape: UShape 8x8 | Branch (4 exits @ 3/2/5/4t) -> (0,2),(0,5),(3,0),(3,3) | Steps: 17 (rev 6)", false,
    ". . X . . X . .",
    ". t1 . . . Dtl . E",
    ". . Ttr . . t1 . .",
    "X . \\ X . . \\ .",
    ". . . _ _ . . .",
    ". . . _ _ . . .",
    ". . . _ _ . . .",
    ". . . _ _ . . ."),
```
</details>

<details><summary><b>#119 — 2W_Relay-Glass_A68_Branch_LShape_119</b> &nbsp;·&nbsp; Tier <b>A (68/100)</b> &nbsp;·&nbsp; <code>Branch</code> &nbsp;·&nbsp; <code>LShape 7x7</code></summary>

- **Asset Path**: `Assets/Levels/MyPuzzles/Bank/2_Intersections/Relay_x_GlassWedge/2W_Relay-Glass_A68_Branch_LShape_119.asset`
- **Score Breakdown**: Trace `20.5` + Mechanics `18.1` + Decision `29.5` = **`68/100`**
- **Branch Targets**: `(2,3), (3,1), (6,3)` (min taps per branch: `4 / 3 / 5`, `128` arrangements)

```text
_ _ _ . . . .
_ _ _ . . . .
_ _ _ X . . .
. X . Ttr t2 . .
. t2 . . Dtl / .
. Dbr . . . . .
. . . X . E .
```

```csharp
new StoryStarterPanel("B119", "Relay × GlassWedge (Star-Ring Neighbor)", StoryPanelKind.Branch,
    "[2W_Relay-Glass | Tier A 68/100] Wing: Relay × GlassWedge (Star-Ring Neighbor) | Shape: LShape 7x7 | Branch (3 exits @ 4/3/5t) -> (2,3),(3,1),(6,3) | Steps: 13 (rev 4)", false,
    "_ _ _ . . . .",
    "_ _ _ . . . .",
    "_ _ _ X . . .",
    ". X . Ttr t2 . .",
    ". t2 . . Dtl / .",
    ". Dbr . . . . .",
    ". . . X . E ."),
```
</details>

<details><summary><b>#134 — 2W_Relay-Glass_A68_Route_Cross_134</b> &nbsp;·&nbsp; Tier <b>A (68/100)</b> &nbsp;·&nbsp; <code>Route</code> &nbsp;·&nbsp; <code>Cross 8x8</code></summary>

- **Asset Path**: `Assets/Levels/MyPuzzles/Bank/2_Intersections/Relay_x_GlassWedge/2W_Relay-Glass_A68_Route_Cross_134.asset`
- **Score Breakdown**: Trace `27.6` + Mechanics `20.1` + Decision `20` = **`68/100`**
- **Solution**: **Par `3`** — turn `(3,1), (4,2)` → Targets `(0,4)` (`1024` arrangements)

```text
_ _ . . X . _ _
_ _ . . . . _ _
. . t1 Ttl . Dbl . .
. \ . t0 t1 . . .
. t0 Dtl . . . . E
. . \ . . . . .
_ _ . Ttl . . _ _
_ _ . . . . _ _
```

```csharp
new StoryStarterPanel("B134", "Relay × GlassWedge (Star-Ring Neighbor)", StoryPanelKind.Route,
    "[2W_Relay-Glass | Tier A 68/100] Wing: Relay × GlassWedge (Star-Ring Neighbor) | Shape: Cross 8x8 | Par: 3 (turn (3,1),(4,2)) -> (0,4) | Steps: 24 (rev 9)", false,
    "_ _ . . X . _ _",
    "_ _ . . . . _ _",
    ". . t1 Ttl . Dbl . .",
    ". \\ . t0 t1 . . .",
    ". t0 Dtl . . . . E",
    ". . \\ . . . . .",
    "_ _ . Ttl . . _ _",
    "_ _ . . . . _ _"),
```
</details>

<details><summary><b>#055 — 2W_Relay-Glass_A66_Branch_Notch_055</b> &nbsp;·&nbsp; Tier <b>A (66/100)</b> &nbsp;·&nbsp; <code>Branch</code> &nbsp;·&nbsp; <code>Notch 8x8</code></summary>

- **Asset Path**: `Assets/Levels/MyPuzzles/Bank/2_Intersections/Relay_x_GlassWedge/2W_Relay-Glass_A66_Branch_Notch_055.asset`
- **Score Breakdown**: Trace `20.5` + Mechanics `11.4` + Decision `34` = **`66/100`**
- **Branch Targets**: `(0,4), (0,5), (5,7), (7,5)` (min taps per branch: `8 / 3 / 2 / 3`, `1024` arrangements)

```text
. . . . X X . .
. . . . . . . .
. . . / \ Tbl t0 .
. . . . t0 Dtl . .
. . . . . . . .
. . . . . Dbr Dbr X
_ _ _ _ . . . .
_ _ _ _ . X E .
```

```csharp
new StoryStarterPanel("B055", "Relay × GlassWedge (Star-Ring Neighbor)", StoryPanelKind.Branch,
    "[2W_Relay-Glass | Tier A 66/100] Wing: Relay × GlassWedge (Star-Ring Neighbor) | Shape: Notch 8x8 | Branch (4 exits @ 8/3/2/3t) -> (0,4),(0,5),(5,7),(7,5) | Steps: 13 (rev 4)", false,
    ". . . . X X . .",
    ". . . . . . . .",
    ". . . / \\ Tbl t0 .",
    ". . . . t0 Dtl . .",
    ". . . . . . . .",
    ". . . . . Dbr Dbr X",
    "_ _ _ _ . . . .",
    "_ _ _ _ . X E ."),
```
</details>

<details><summary><b>#110 — 2W_Relay-Glass_A66_Branch_Notch_110</b> &nbsp;·&nbsp; Tier <b>A (66/100)</b> &nbsp;·&nbsp; <code>Branch</code> &nbsp;·&nbsp; <code>Notch 8x8</code></summary>

- **Asset Path**: `Assets/Levels/MyPuzzles/Bank/2_Intersections/Relay_x_GlassWedge/2W_Relay-Glass_A66_Branch_Notch_110.asset`
- **Score Breakdown**: Trace `25.6` + Mechanics `11.4` + Decision `29.1` = **`66/100`**
- **Branch Targets**: `(0,5), (1,7), (2,0), (7,4)` (min taps per branch: `3 / 5 / 2 / 3`, `32` arrangements)

```text
. . . E . X . .
. . . . t2 Dtr . X
X . . . . t2 . .
. . . . . . . .
. . . . . . _ _
. . . . . . _ _
. . . Ttr / . _ _
. . . . X . _ _
```

```csharp
new StoryStarterPanel("B110", "Relay × GlassWedge (Star-Ring Neighbor)", StoryPanelKind.Branch,
    "[2W_Relay-Glass | Tier A 66/100] Wing: Relay × GlassWedge (Star-Ring Neighbor) | Shape: Notch 8x8 | Branch (4 exits @ 3/5/2/3t) -> (0,5),(1,7),(2,0),(7,4) | Steps: 21 (rev 4)", false,
    ". . . E . X . .",
    ". . . . t2 Dtr . X",
    "X . . . . t2 . .",
    ". . . . . . . .",
    ". . . . . . _ _",
    ". . . . . . _ _",
    ". . . Ttr / . _ _",
    ". . . . X . _ _"),
```
</details>

<details><summary><b>#029 — 2W_Relay-Glass_A65_Route_Cross_029</b> &nbsp;·&nbsp; Tier <b>A (65/100)</b> &nbsp;·&nbsp; <code>Route</code> &nbsp;·&nbsp; <code>Cross 8x8</code></summary>

- **Asset Path**: `Assets/Levels/MyPuzzles/Bank/2_Intersections/Relay_x_GlassWedge/2W_Relay-Glass_A65_Route_Cross_029.asset`
- **Score Breakdown**: Trace `21.1` + Mechanics `15` + Decision `28.7` = **`65/100`**
- **Solution**: **Par `5`** — turn `(3,4), (3,5)` → Targets `(4,7)` (`256` arrangements)

```text
_ _ . . . . _ _
_ _ . Ttr . . _ _
. . . . t1 . . .
. . . . Tbr Dbr . .
. . . . . Dtl . X
. . . . . t1 . .
_ _ . . . . _ _
_ _ . . E . _ _
```

```csharp
new StoryStarterPanel("B029", "Relay × GlassWedge (Star-Ring Neighbor)", StoryPanelKind.Route,
    "[2W_Relay-Glass | Tier A 65/100] Wing: Relay × GlassWedge (Star-Ring Neighbor) | Shape: Cross 8x8 | Par: 5 (turn (3,4),(3,5)) -> (4,7) | Steps: 14 (rev 4)", false,
    "_ _ . . . . _ _",
    "_ _ . Ttr . . _ _",
    ". . . . t1 . . .",
    ". . . . Tbr Dbr . .",
    ". . . . . Dtl . X",
    ". . . . . t1 . .",
    "_ _ . . . . _ _",
    "_ _ . . E . _ _"),
```
</details>

<details><summary><b>#079 — 2W_Relay-Glass_A61_Route_Cross_079</b> &nbsp;·&nbsp; Tier <b>A (61/100)</b> &nbsp;·&nbsp; <code>Route</code> &nbsp;·&nbsp; <code>Cross 8x8</code></summary>

- **Asset Path**: `Assets/Levels/MyPuzzles/Bank/2_Intersections/Relay_x_GlassWedge/2W_Relay-Glass_A61_Route_Cross_079.asset`
- **Score Breakdown**: Trace `15.8` + Mechanics `12.6` + Decision `32.8` = **`61/100`**
- **Solution**: **Par `7`** — turn `(3,4), (3,6), (4,1), (4,6)` → Targets `(3,0)` (`512` arrangements)

```text
_ _ . . . . _ _
_ _ . . . . _ _
. . . . . Dtl . .
X . . . Dbl t0 / .
E Dbr . . . t0 Tbl .
. . . . . . . .
_ _ . . . . _ _
_ _ . . . . _ _
```

```csharp
new StoryStarterPanel("B079", "Relay × GlassWedge (Star-Ring Neighbor)", StoryPanelKind.Route,
    "[2W_Relay-Glass | Tier A 61/100] Wing: Relay × GlassWedge (Star-Ring Neighbor) | Shape: Cross 8x8 | Par: 7 (turn (3,4),(3,6),(4,1),(4,6)) -> (3,0) | Steps: 15 (rev 2)", false,
    "_ _ . . . . _ _",
    "_ _ . . . . _ _",
    ". . . . . Dtl . .",
    "X . . . Dbl t0 / .",
    "E Dbr . . . t0 Tbl .",
    ". . . . . . . .",
    "_ _ . . . . _ _",
    "_ _ . . . . _ _"),
```
</details>

---

## Clockwork × GlassWedge (Cross-Chord Bridge) (`2W_Clock-Glass` — 5 Puzzles)

- **Folder**: `Assets/Levels/MyPuzzles/Bank/2_Intersections/Clockwork_x_GlassWedge/` &nbsp;|&nbsp; **Panel Studio Search**: `2W_Clock-Glass` &nbsp;|&nbsp; **Recommended Gate**: `Clockwork + GlassWedge (AND-gate)`

| ID | Asset Name | Tier / Score | Kind | Shape & Size | Par / Exits | Steps (Rev) | Key Mechanics |
| :---: | :--- | :---: | :---: | :--- | :--- | :---: | :--- |
| `010` | `2W_Clock-Glass_S95_Branch_Ring_010` | **S (`95`)** | `Branch` | `Ring` `8x8` | **Branch** (`4` @ `8/7/6/5t`) | `35` (`7`) | CW-Rotator, Directional, Triangle, SelfCrossing, NonConvex-Ring, InnerCourtyardEdge, 4-WayBranch |
| `027` | `2W_Clock-Glass_S85_Branch_UShape_027` | **S (`85`)** | `Branch` | `UShape` `8x8` | **Branch** (`4` @ `6/3/5/3t`) | `19` (`6`) | CW-Rotator, Directional, Triangle, SelfCrossing, NonConvex-UShape, Rotated-90deg, InnerCourtyardEdge, 4-WayBranch |
| `014` | `2W_Clock-Glass_S83_Branch_HShape_014` | **S (`83`)** | `Branch` | `HShape` `7x7` | **Branch** (`4` @ `4/4/4/3t`) | `13` (`4`) | CCW-Rotator, Triangle, SelfCrossing, NonConvex-HShape, Rotated-90deg, InnerCourtyardEdge, 4-WayBranch |
| `044` | `2W_Clock-Glass_S82_Branch_LShape_044` | **S (`82`)** | `Branch` | `LShape` `9x9` | **Branch** (`4` @ `4/6/5/5t`) | `22` (`4`) | CW-Rotator, Directional, Triangle, SelfCrossing, NonConvex-LShape, Rotated-270deg, InnerCourtyardEdge, 4-WayBranch |
| `008` | `2W_Clock-Glass_S81_Branch_LShape_008` | **S (`81`)** | `Branch` | `LShape` `7x7` | **Branch** (`4` @ `5/6/7/8t`) | `15` (`4`) | CCW-Rotator, Directional, Triangle, SelfCrossing, NonConvex-LShape, InnerCourtyardEdge, 4-WayBranch |

<details><summary><b>#010 — 2W_Clock-Glass_S95_Branch_Ring_010</b> &nbsp;·&nbsp; Tier <b>S (95/100)</b> &nbsp;·&nbsp; <code>Branch</code> &nbsp;·&nbsp; <code>Ring 8x8</code></summary>

- **Asset Path**: `Assets/Levels/MyPuzzles/Bank/2_Intersections/Clockwork_x_GlassWedge/2W_Clock-Glass_S95_Branch_Ring_010.asset`
- **Score Breakdown**: Trace `30` + Mechanics `29.8` + Decision `35` = **`95/100`**
- **Branch Targets**: `(0,6), (4,5), (6,0), (7,6)` (min taps per branch: `8 / 7 / 6 / 5`, `8192` arrangements)

```text
. . . . . . X .
. \ . . . . Ttr .
. . Ttr . . . . .
. Dbl . _ _ . . .
. . . _ _ X . .
. . . . . \ Dbl .
X Ttl . . . R / .
. . . . . E X .
```

```csharp
new StoryStarterPanel("B010", "Clockwork × GlassWedge (Cross-Chord Bridge)", StoryPanelKind.Branch,
    "[2W_Clock-Glass | Tier S 95/100] Wing: Clockwork × GlassWedge (Cross-Chord Bridge) | Shape: Ring 8x8 | Branch (4 exits @ 8/7/6/5t) -> (0,6),(4,5),(6,0),(7,6) | Steps: 35 (rev 7)", false,
    ". . . . . . X .",
    ". \\ . . . . Ttr .",
    ". . Ttr . . . . .",
    ". Dbl . _ _ . . .",
    ". . . _ _ X . .",
    ". . . . . \\ Dbl .",
    "X Ttl . . . R / .",
    ". . . . . E X ."),
```
</details>

<details><summary><b>#027 — 2W_Clock-Glass_S85_Branch_UShape_027</b> &nbsp;·&nbsp; Tier <b>S (85/100)</b> &nbsp;·&nbsp; <code>Branch</code> &nbsp;·&nbsp; <code>UShape 8x8</code></summary>

- **Asset Path**: `Assets/Levels/MyPuzzles/Bank/2_Intersections/Clockwork_x_GlassWedge/2W_Clock-Glass_S85_Branch_UShape_027.asset`
- **Score Breakdown**: Trace `24.4` + Mechanics `26.5` + Decision `34` = **`85/100`**
- **Branch Targets**: `(0,5), (1,7), (2,5), (5,4)` (min taps per branch: `6 / 3 / 5 / 3`, `1024` arrangements)

```text
. . . . . X . .
. Ttl . . . Dtl . X
. R R . . X . .
. / Ttl . _ _ _ _
. . . . _ _ _ _
. Ttr . . X . . .
. . . / . . . .
. . E . . . . .
```

```csharp
new StoryStarterPanel("B027", "Clockwork × GlassWedge (Cross-Chord Bridge)", StoryPanelKind.Branch,
    "[2W_Clock-Glass | Tier S 85/100] Wing: Clockwork × GlassWedge (Cross-Chord Bridge) | Shape: UShape 8x8 | Branch (4 exits @ 6/3/5/3t) -> (0,5),(1,7),(2,5),(5,4) | Steps: 19 (rev 6)", false,
    ". . . . . X . .",
    ". Ttl . . . Dtl . X",
    ". R R . . X . .",
    ". / Ttl . _ _ _ _",
    ". . . . _ _ _ _",
    ". Ttr . . X . . .",
    ". . . / . . . .",
    ". . E . . . . ."),
```
</details>

<details><summary><b>#014 — 2W_Clock-Glass_S83_Branch_HShape_014</b> &nbsp;·&nbsp; Tier <b>S (83/100)</b> &nbsp;·&nbsp; <code>Branch</code> &nbsp;·&nbsp; <code>HShape 7x7</code></summary>

- **Asset Path**: `Assets/Levels/MyPuzzles/Bank/2_Intersections/Clockwork_x_GlassWedge/2W_Clock-Glass_S83_Branch_HShape_014.asset`
- **Score Breakdown**: Trace `20.5` + Mechanics `29.8` + Decision `32.4` = **`83/100`**
- **Branch Targets**: `(3,4), (4,1), (6,3), (6,4)` (min taps per branch: `4 / 4 / 4 / 3`, `128` arrangements)

```text
. . . . . . .
. . . . . . .
. . . . . . .
_ _ . . X _ _
. X r Tbl / . .
. \ . / r Tbr .
. . . X X E .
```

```csharp
new StoryStarterPanel("B014", "Clockwork × GlassWedge (Cross-Chord Bridge)", StoryPanelKind.Branch,
    "[2W_Clock-Glass | Tier S 83/100] Wing: Clockwork × GlassWedge (Cross-Chord Bridge) | Shape: HShape 7x7 | Branch (4 exits @ 4/4/4/3t) -> (3,4),(4,1),(6,3),(6,4) | Steps: 13 (rev 4)", false,
    ". . . . . . .",
    ". . . . . . .",
    ". . . . . . .",
    "_ _ . . X _ _",
    ". X r Tbl / . .",
    ". \\ . / r Tbr .",
    ". . . X X E ."),
```
</details>

<details><summary><b>#044 — 2W_Clock-Glass_S82_Branch_LShape_044</b> &nbsp;·&nbsp; Tier <b>S (82/100)</b> &nbsp;·&nbsp; <code>Branch</code> &nbsp;·&nbsp; <code>LShape 9x9</code></summary>

- **Asset Path**: `Assets/Levels/MyPuzzles/Bank/2_Intersections/Clockwork_x_GlassWedge/2W_Clock-Glass_S82_Branch_LShape_044.asset`
- **Score Breakdown**: Trace `26.3` + Mechanics `22.9` + Decision `32.5` = **`82/100`**
- **Branch Targets**: `(0,7), (4,3), (4,8), (8,7)` (min taps per branch: `4 / 6 / 5 / 5`, `128` arrangements)

```text
_ _ _ _ . . . X .
_ _ _ _ . . . . .
_ _ _ _ . . . . .
_ _ _ _ . . . . .
. . . X Ttr . . . X
E . . . R . \ . .
. . . . \ . Dbl \ .
. . . . . . . . .
. . . . . . . X .
```

```csharp
new StoryStarterPanel("B044", "Clockwork × GlassWedge (Cross-Chord Bridge)", StoryPanelKind.Branch,
    "[2W_Clock-Glass | Tier S 82/100] Wing: Clockwork × GlassWedge (Cross-Chord Bridge) | Shape: LShape 9x9 | Branch (4 exits @ 4/6/5/5t) -> (0,7),(4,3),(4,8),(8,7) | Steps: 22 (rev 4)", false,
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
</details>

<details><summary><b>#008 — 2W_Clock-Glass_S81_Branch_LShape_008</b> &nbsp;·&nbsp; Tier <b>S (81/100)</b> &nbsp;·&nbsp; <code>Branch</code> &nbsp;·&nbsp; <code>LShape 7x7</code></summary>

- **Asset Path**: `Assets/Levels/MyPuzzles/Bank/2_Intersections/Clockwork_x_GlassWedge/2W_Clock-Glass_S81_Branch_LShape_008.asset`
- **Score Breakdown**: Trace `21.8` + Mechanics `26.5` + Decision `33` = **`81/100`**
- **Branch Targets**: `(1,0), (1,3), (3,5), (6,5)` (min taps per branch: `5 / 6 / 7 / 8`, `256` arrangements)

```text
. . E . _ _ _
X Ttl . X _ _ _
. . . . _ _ _
. r . . . X .
. Ttr Dbl . . R .
. / . . . / .
. . . . . X .
```

```csharp
new StoryStarterPanel("B008", "Clockwork × GlassWedge (Cross-Chord Bridge)", StoryPanelKind.Branch,
    "[2W_Clock-Glass | Tier S 81/100] Wing: Clockwork × GlassWedge (Cross-Chord Bridge) | Shape: LShape 7x7 | Branch (4 exits @ 5/6/7/8t) -> (1,0),(1,3),(3,5),(6,5) | Steps: 15 (rev 4)", false,
    ". . E . _ _ _",
    "X Ttl . X _ _ _",
    ". . . . _ _ _",
    ". r . . . X .",
    ". Ttr Dbl . . R .",
    ". / . . . / .",
    ". . . . . X ."),
```
</details>

---

## Clockwork × Sleepers (Cross-Chord Bridge) (`2W_Clock-Sleep` — 4 Puzzles)

- **Folder**: `Assets/Levels/MyPuzzles/Bank/2_Intersections/Clockwork_x_Sleepers/` &nbsp;|&nbsp; **Panel Studio Search**: `2W_Clock-Sleep` &nbsp;|&nbsp; **Recommended Gate**: `Clockwork + Sleepers (AND-gate)`

| ID | Asset Name | Tier / Score | Kind | Shape & Size | Par / Exits | Steps (Rev) | Key Mechanics |
| :---: | :--- | :---: | :---: | :--- | :--- | :---: | :--- |
| `184` | `2W_Clock-Sleep_S80_Route_Cross_184` | **S (`80`)** | `Route` | `Cross` `9x9` | **Par 5** (`1` exit) | `24` (`1`) | CW-Rotator, SleeperPass, SelfCrossing, NonConvex-Cross, InnerCourtyardEdge, UniqueOptimal |
| `187` | `2W_Clock-Sleep_S80_Route_UShape_187` | **S (`80`)** | `Route` | `UShape` `9x9` | **Par 4** (`1` exit) | `19` (`4`) | CW-Rotator, SleeperWakeup, WallCavity, SelfCrossing, NonConvex-UShape, Rotated-90deg, InnerCourtyardEdge, UniqueOptimal |
| `186` | `2W_Clock-Sleep_A64_Branch_LShape_186` | **A (`64`)** | `Branch` | `LShape` `7x7` | **Branch** (`4` @ `4/5/5/7t`) | `17` (`1`) | CW-Rotator, SleeperPass, SelfCrossing, NonConvex-LShape, Rotated-90deg, InnerCourtyardEdge, 4-WayBranch |
| `185` | `2W_Clock-Sleep_A63_Predict_Square_185` | **A (`63`)** | `Predict` | `Square` `9x9` | 1 exit(s): `(0,6)` | `20` (`6`) | CCW-Rotator, SleeperWakeup, WallCavity, SelfCrossing |

<details><summary><b>#184 — 2W_Clock-Sleep_S80_Route_Cross_184</b> &nbsp;·&nbsp; Tier <b>S (80/100)</b> &nbsp;·&nbsp; <code>Route</code> &nbsp;·&nbsp; <code>Cross 9x9</code></summary>

- **Asset Path**: `Assets/Levels/MyPuzzles/Bank/2_Intersections/Clockwork_x_Sleepers/2W_Clock-Sleep_S80_Route_Cross_184.asset`
- **Score Breakdown**: Trace `18.6` + Mechanics `34` + Decision `27.4` = **`80/100`**
- **Solution**: **Par `5`** — turn `(1,3), (1,5), (2,4), (7,3), (7,4)` → Targets `(2,1)` (`64` arrangements)

```text
_ _ . . . . . _ _
_ _ . \ a\ / . _ _
. X R R / . . . .
. . . . R . . . .
. . . R . . . . .
. . . . . . . . .
. . . R . . . . .
_ _ . \ / . . _ _
_ _ . . . E . _ _
```

```csharp
new StoryStarterPanel("B184", "Clockwork × Sleepers (Cross-Chord Bridge)", StoryPanelKind.Route,
    "[2W_Clock-Sleep | Tier S 80/100] Wing: Clockwork × Sleepers (Cross-Chord Bridge) | Shape: Cross 9x9 | Par: 5 (turn (1,3),(1,5),(2,4),(7,3),(7,4)) -> (2,1) | Steps: 24 (rev 1)", false,
    "_ _ . . . . . _ _",
    "_ _ . \\ a\\ / . _ _",
    ". X R R / . . . .",
    ". . . . R . . . .",
    ". . . R . . . . .",
    ". . . . . . . . .",
    ". . . R . . . . .",
    "_ _ . \\ / . . _ _",
    "_ _ . . . E . _ _"),
```
</details>

<details><summary><b>#187 — 2W_Clock-Sleep_S80_Route_UShape_187</b> &nbsp;·&nbsp; Tier <b>S (80/100)</b> &nbsp;·&nbsp; <code>Route</code> &nbsp;·&nbsp; <code>UShape 9x9</code></summary>

- **Asset Path**: `Assets/Levels/MyPuzzles/Bank/2_Intersections/Clockwork_x_Sleepers/2W_Clock-Sleep_S80_Route_UShape_187.asset`
- **Score Breakdown**: Trace `24.4` + Mechanics `32.2` + Decision `23.9` = **`80/100`**
- **Solution**: **Par `4`** — turn `(3,6), (4,7), (7,6), (7,7)` → Targets `(4,4)` (`64` arrangements)

```text
. . . . . . . . .
. . . \ . . . # .
. . . . . . . R .
_ _ _ _ . . \ . E
_ _ _ _ X R . a/ .
_ _ _ _ . . R . .
. . . . . / . . .
. . . R . . \ / .
. . . . . . . . .
```

```csharp
new StoryStarterPanel("B187", "Clockwork × Sleepers (Cross-Chord Bridge)", StoryPanelKind.Route,
    "[2W_Clock-Sleep | Tier S 80/100] Wing: Clockwork × Sleepers (Cross-Chord Bridge) | Shape: UShape 9x9 | Par: 4 (turn (3,6),(4,7),(7,6),(7,7)) -> (4,4) | Steps: 19 (rev 4)", false,
    ". . . . . . . . .",
    ". . . \\ . . . # .",
    ". . . . . . . R .",
    "_ _ _ _ . . \\ . E",
    "_ _ _ _ X R . a/ .",
    "_ _ _ _ . . R . .",
    ". . . . . / . . .",
    ". . . R . . \\ / .",
    ". . . . . . . . ."),
```
</details>

<details><summary><b>#186 — 2W_Clock-Sleep_A64_Branch_LShape_186</b> &nbsp;·&nbsp; Tier <b>A (64/100)</b> &nbsp;·&nbsp; <code>Branch</code> &nbsp;·&nbsp; <code>LShape 7x7</code></summary>

- **Asset Path**: `Assets/Levels/MyPuzzles/Bank/2_Intersections/Clockwork_x_Sleepers/2W_Clock-Sleep_A64_Branch_LShape_186.asset`
- **Score Breakdown**: Trace `14` + Mechanics `16` + Decision `34` = **`64/100`**
- **Branch Targets**: `(0,1), (4,3), (5,3), (6,1)` (min taps per branch: `4 / 5 / 5 / 7`, `1024` arrangements)

```text
. X . . . . .
. . / a/ . \ .
. \ R . . / .
. . a\ \ . . .
E \ . X _ _ _
. \ \ X _ _ _
. X . . _ _ _
```

```csharp
new StoryStarterPanel("B186", "Clockwork × Sleepers (Cross-Chord Bridge)", StoryPanelKind.Branch,
    "[2W_Clock-Sleep | Tier A 64/100] Wing: Clockwork × Sleepers (Cross-Chord Bridge) | Shape: LShape 7x7 | Branch (4 exits @ 4/5/5/7t) -> (0,1),(4,3),(5,3),(6,1) | Steps: 17 (rev 1)", false,
    ". X . . . . .",
    ". . / a/ . \\ .",
    ". \\ R . . / .",
    ". . a\\ \\ . . .",
    "E \\ . X _ _ _",
    ". \\ \\ X _ _ _",
    ". X . . _ _ _"),
```
</details>

<details><summary><b>#185 — 2W_Clock-Sleep_A63_Predict_Square_185</b> &nbsp;·&nbsp; Tier <b>A (63/100)</b> &nbsp;·&nbsp; <code>Predict</code> &nbsp;·&nbsp; <code>Square 9x9</code></summary>

- **Asset Path**: `Assets/Levels/MyPuzzles/Bank/2_Intersections/Clockwork_x_Sleepers/2W_Clock-Sleep_A63_Predict_Square_185.asset`
- **Score Breakdown**: Trace `25` + Mechanics `20.7` + Decision `17.5` = **`63/100`**
- **Simulated Exits**: `(0,6)` (`20` steps, `6` revisited cells)

```text
. . . . . . . . .
. \ . . . a/ a\ . .
. . . . . . . . .
. . . r . . r . .
. . . . . . . . .
. . . . . . . . .
. \ . r . . a/ . E
. # . . . . . . .
. . . . . . . . .
```

```csharp
new StoryStarterPanel("B185", "Clockwork × Sleepers (Cross-Chord Bridge)", StoryPanelKind.Predict,
    "[2W_Clock-Sleep | Tier A 63/100] Wing: Clockwork × Sleepers (Cross-Chord Bridge) | Shape: Square 9x9 | Exits: (0,6) | Steps: 20 (rev 6)", false,
    ". . . . . . . . .",
    ". \\ . . . a/ a\\ . .",
    ". . . . . . . . .",
    ". . . r . . r . .",
    ". . . . . . . . .",
    ". . . . . . . . .",
    ". \\ . r . . a/ . E",
    ". # . . . . . . .",
    ". . . . . . . . ."),
```
</details>

---

## Clockwork × Echoes (Cross-Chord Bridge) (`2W_Clock-Echo` — 4 Puzzles)

- **Folder**: `Assets/Levels/MyPuzzles/Bank/2_Intersections/Clockwork_x_Echoes/` &nbsp;|&nbsp; **Panel Studio Search**: `2W_Clock-Echo` &nbsp;|&nbsp; **Recommended Gate**: `Clockwork + Echoes (AND-gate)`

| ID | Asset Name | Tier / Score | Kind | Shape & Size | Par / Exits | Steps (Rev) | Key Mechanics |
| :---: | :--- | :---: | :---: | :--- | :--- | :---: | :--- |
| `188` | `2W_Clock-Echo_A72_Route_Cross_188` | **A (`72`)** | `Route` | `Cross` `8x8` | **Par 5** (`1` exit) | `20` (`3`) | CW-Rotator, TunnelBounce, SelfCrossing, NonConvex-Cross, InnerCourtyardEdge, UniqueOptimal |
| `191` | `2W_Clock-Echo_A71_Route_Notch_191` | **A (`71`)** | `Route` | `Notch` `8x8` | **Par 4** (`1` exit) | `16` (`1`) | DualRotator-CW+CCW, TunnelBounce, SelfCrossing, NonConvex-Notch, Rotated-90deg, InnerCourtyardEdge, UniqueOptimal |
| `190` | `2W_Clock-Echo_A61_Branch_HShape_190` | **A (`61`)** | `Branch` | `HShape` `8x8` | **Branch** (`3` @ `2/2/3t`) | `13` (`0`) | DualRotator-CW+CCW, TunnelBounce, NonConvex-HShape, Rotated-270deg, InnerCourtyardEdge, 3-WayBranch |
| `189` | `2W_Clock-Echo_A58_Predict_UShape_189` | **A (`58`)** | `Predict` | `UShape` `9x9` | 1 exit(s): `(1,8)` | `20` (`0`) | DualRotator-CW+CCW, TunnelBounce, NonConvex-UShape, Rotated-90deg |

<details><summary><b>#188 — 2W_Clock-Echo_A72_Route_Cross_188</b> &nbsp;·&nbsp; Tier <b>A (72/100)</b> &nbsp;·&nbsp; <code>Route</code> &nbsp;·&nbsp; <code>Cross 8x8</code></summary>

- **Asset Path**: `Assets/Levels/MyPuzzles/Bank/2_Intersections/Clockwork_x_Echoes/2W_Clock-Echo_A72_Route_Cross_188.asset`
- **Score Breakdown**: Trace `22` + Mechanics `20.5` + Decision `29.4` = **`72/100`**
- **Solution**: **Par `5`** — turn `(2,5), (3,1), (4,5), (5,2), (5,4)` → Targets `(5,1)` (`512` arrangements)

```text
_ _ . . . . _ _
_ _ . . . . _ _
. . . . \ \ . .
. / | . R . . E
. / . . . / | .
. X - R \ . . .
_ _ . . . . _ _
_ _ . . . . _ _
```

```csharp
new StoryStarterPanel("B188", "Clockwork × Echoes (Cross-Chord Bridge)", StoryPanelKind.Route,
    "[2W_Clock-Echo | Tier A 72/100] Wing: Clockwork × Echoes (Cross-Chord Bridge) | Shape: Cross 8x8 | Par: 5 (turn (2,5),(3,1),(4,5),(5,2),(5,4)) -> (5,1) | Steps: 20 (rev 3)", false,
    "_ _ . . . . _ _",
    "_ _ . . . . _ _",
    ". . . . \\ \\ . .",
    ". / | . R . . E",
    ". / . . . / | .",
    ". X - R \\ . . .",
    "_ _ . . . . _ _",
    "_ _ . . . . _ _"),
```
</details>

<details><summary><b>#191 — 2W_Clock-Echo_A71_Route_Notch_191</b> &nbsp;·&nbsp; Tier <b>A (71/100)</b> &nbsp;·&nbsp; <code>Route</code> &nbsp;·&nbsp; <code>Notch 8x8</code></summary>

- **Asset Path**: `Assets/Levels/MyPuzzles/Bank/2_Intersections/Clockwork_x_Echoes/2W_Clock-Echo_A71_Route_Notch_191.asset`
- **Score Breakdown**: Trace `13.4` + Mechanics `34.5` + Decision `23.2` = **`71/100`**
- **Solution**: **Par `4`** — turn `(1,1), (1,3), (2,3), (5,1)` → Targets `(5,5)` (`32` arrangements)

```text
. . . . . . . .
. \ R \ . . . .
. . . | . . . .
. . . r R . . .
. r . . . . _ _
. \ R . R X _ _
. . | . . . _ _
. . . E . . _ _
```

```csharp
new StoryStarterPanel("B191", "Clockwork × Echoes (Cross-Chord Bridge)", StoryPanelKind.Route,
    "[2W_Clock-Echo | Tier A 71/100] Wing: Clockwork × Echoes (Cross-Chord Bridge) | Shape: Notch 8x8 | Par: 4 (turn (1,1),(1,3),(2,3),(5,1)) -> (5,5) | Steps: 16 (rev 1)", false,
    ". . . . . . . .",
    ". \\ R \\ . . . .",
    ". . . | . . . .",
    ". . . r R . . .",
    ". r . . . . _ _",
    ". \\ R . R X _ _",
    ". . | . . . _ _",
    ". . . E . . _ _"),
```
</details>

<details><summary><b>#190 — 2W_Clock-Echo_A61_Branch_HShape_190</b> &nbsp;·&nbsp; Tier <b>A (61/100)</b> &nbsp;·&nbsp; <code>Branch</code> &nbsp;·&nbsp; <code>HShape 8x8</code></summary>

- **Asset Path**: `Assets/Levels/MyPuzzles/Bank/2_Intersections/Clockwork_x_Echoes/2W_Clock-Echo_A61_Branch_HShape_190.asset`
- **Score Breakdown**: Trace `8.5` + Mechanics `30` + Decision `23` = **`61/100`**
- **Branch Targets**: `(1,7), (2,1), (2,6)` (min taps per branch: `2 / 2 / 3`, `128` arrangements)

```text
. . . . . . . .
. - \ R / . . X
. X / . R R X .
_ _ . | r . _ _
_ _ . . . . _ _
. . . . . . . .
E - . R / . . .
. . . . . . . .
```

```csharp
new StoryStarterPanel("B190", "Clockwork × Echoes (Cross-Chord Bridge)", StoryPanelKind.Branch,
    "[2W_Clock-Echo | Tier A 61/100] Wing: Clockwork × Echoes (Cross-Chord Bridge) | Shape: HShape 8x8 | Branch (3 exits @ 2/2/3t) -> (1,7),(2,1),(2,6) | Steps: 13 (rev 0)", false,
    ". . . . . . . .",
    ". - \\ R / . . X",
    ". X / . R R X .",
    "_ _ . | r . _ _",
    "_ _ . . . . _ _",
    ". . . . . . . .",
    "E - . R / . . .",
    ". . . . . . . ."),
```
</details>

<details><summary><b>#189 — 2W_Clock-Echo_A58_Predict_UShape_189</b> &nbsp;·&nbsp; Tier <b>A (58/100)</b> &nbsp;·&nbsp; <code>Predict</code> &nbsp;·&nbsp; <code>UShape 9x9</code></summary>

- **Asset Path**: `Assets/Levels/MyPuzzles/Bank/2_Intersections/Clockwork_x_Echoes/2W_Clock-Echo_A58_Predict_UShape_189.asset`
- **Score Breakdown**: Trace `13` + Mechanics `27` + Decision `17.5` = **`58/100`**
- **Simulated Exits**: `(1,8)` (`20` steps, `0` revisited cells)

```text
. . . . . . . . .
. / . . . r . R .
. | . | / . . . .
. . . . . _ _ _ _
. . . . . _ _ _ _
. . / . . _ _ _ _
. . . . . . . . .
. \ R . . r . - E
. . . . . . . . .
```

```csharp
new StoryStarterPanel("B189", "Clockwork × Echoes (Cross-Chord Bridge)", StoryPanelKind.Predict,
    "[2W_Clock-Echo | Tier A 58/100] Wing: Clockwork × Echoes (Cross-Chord Bridge) | Shape: UShape 9x9 | Exits: (1,8) | Steps: 20 (rev 0)", false,
    ". . . . . . . . .",
    ". / . . . r . R .",
    ". | . | / . . . .",
    ". . . . . _ _ _ _",
    ". . . . . _ _ _ _",
    ". . / . . _ _ _ _",
    ". . . . . . . . .",
    ". \\ R . . r . - E",
    ". . . . . . . . ."),
```
</details>

---

## Prism × Echoes (Cross-Chord Bridge) (`2W_Prism-Echo` — 4 Puzzles)

- **Folder**: `Assets/Levels/MyPuzzles/Bank/2_Intersections/Prism_x_Echoes/` &nbsp;|&nbsp; **Panel Studio Search**: `2W_Prism-Echo` &nbsp;|&nbsp; **Recommended Gate**: `Prism + Echoes (AND-gate)`

| ID | Asset Name | Tier / Score | Kind | Shape & Size | Par / Exits | Steps (Rev) | Key Mechanics |
| :---: | :--- | :---: | :---: | :--- | :--- | :---: | :--- |
| `199` | `2W_Prism-Echo_A70_Route_Notch_199` | **A (`70`)** | `Route` | `Notch` `8x8` | **Par 5** (`2` exit) | `30` (`5`) | DualTarget-Splitter, TunnelBounce, SelfCrossing, NonConvex-Notch, Rotated-270deg, UniqueOptimal |
| `197` | `2W_Prism-Echo_A66_Route_UShape_197` | **A (`66`)** | `Route` | `UShape` `9x9` | **Par 6** (`2` exit) | `20` (`2`) | DualTarget-Splitter, TunnelBounce, SelfCrossing, NonConvex-UShape, Rotated-180deg, InnerCourtyardEdge, UniqueOptimal |
| `200` | `2W_Prism-Echo_A62_Predict_TShape_200` | **A (`62`)** | `Predict` | `TShape` `9x9` | 2 exit(s): `(7,5),(1,8)` | `24` (`2`) | Splitter, TunnelBounce, SelfCrossing, NonConvex-TShape, Rotated-270deg, InnerCourtyardEdge |
| `198` | `2W_Prism-Echo_A57_Predict_Ring_198` | **A (`57`)** | `Predict` | `Ring` `9x9` | 2 exit(s): `(1,0),(4,2)` | `24` (`0`) | Splitter, TunnelBounce, NonConvex-Ring, InnerCourtyardEdge |

<details><summary><b>#199 — 2W_Prism-Echo_A70_Route_Notch_199</b> &nbsp;·&nbsp; Tier <b>A (70/100)</b> &nbsp;·&nbsp; <code>Route</code> &nbsp;·&nbsp; <code>Notch 8x8</code></summary>

- **Asset Path**: `Assets/Levels/MyPuzzles/Bank/2_Intersections/Prism_x_Echoes/2W_Prism-Echo_A70_Route_Notch_199.asset`
- **Score Breakdown**: Trace `30` + Mechanics `11` + Decision `28.7` = **`70/100`**
- **Solution**: **Par `5`** — turn `(2,1), (2,5), (4,5), (5,4), (5,6)` → Targets `(0,4), (0,6)` (`256` arrangements)

```text
. . . . X . X .
. . . . . . . .
. \ . . / / . .
. S> . - . . . E
. \ . . . \ . .
. . . . / . \ .
_ _ _ _ . . . .
_ _ _ _ . . . .
```

```csharp
new StoryStarterPanel("B199", "Prism × Echoes (Cross-Chord Bridge)", StoryPanelKind.Route,
    "[2W_Prism-Echo | Tier A 70/100] Wing: Prism × Echoes (Cross-Chord Bridge) | Shape: Notch 8x8 | Par: 5 (turn (2,1),(2,5),(4,5),(5,4),(5,6)) -> (0,4),(0,6) | Steps: 30 (rev 5)", false,
    ". . . . X . X .",
    ". . . . . . . .",
    ". \\ . . / / . .",
    ". S> . - . . . E",
    ". \\ . . . \\ . .",
    ". . . . / . \\ .",
    "_ _ _ _ . . . .",
    "_ _ _ _ . . . ."),
```
</details>

<details><summary><b>#197 — 2W_Prism-Echo_A66_Route_UShape_197</b> &nbsp;·&nbsp; Tier <b>A (66/100)</b> &nbsp;·&nbsp; <code>Route</code> &nbsp;·&nbsp; <code>UShape 9x9</code></summary>

- **Asset Path**: `Assets/Levels/MyPuzzles/Bank/2_Intersections/Prism_x_Echoes/2W_Prism-Echo_A66_Route_UShape_197.asset`
- **Score Breakdown**: Trace `19` + Mechanics `14` + Decision `33.5` = **`66/100`**
- **Solution**: **Par `6`** — turn `(1,1), (1,2), (2,1), (2,4), (2,7), (4,2)` → Targets `(0,1), (5,2)` (`1024` arrangements)

```text
. X . . . . E . .
. - \ . . . . \ .
. / . . | . S^ \ .
. . . . . / . . .
. . - . . . \ . .
. . X _ _ _ . . .
. . . _ _ _ . . .
. | . _ _ _ . . .
. . . _ _ _ . . .
```

```csharp
new StoryStarterPanel("B197", "Prism × Echoes (Cross-Chord Bridge)", StoryPanelKind.Route,
    "[2W_Prism-Echo | Tier A 66/100] Wing: Prism × Echoes (Cross-Chord Bridge) | Shape: UShape 9x9 | Par: 6 (turn (1,1),(1,2),(2,1),(2,4),(2,7),(4,2)) -> (0,1),(5,2) | Steps: 20 (rev 2)", false,
    ". X . . . . E . .",
    ". - \\ . . . . \\ .",
    ". / . . | . S^ \\ .",
    ". . . . . / . . .",
    ". . - . . . \\ . .",
    ". . X _ _ _ . . .",
    ". . . _ _ _ . . .",
    ". | . _ _ _ . . .",
    ". . . _ _ _ . . ."),
```
</details>

<details><summary><b>#200 — 2W_Prism-Echo_A62_Predict_TShape_200</b> &nbsp;·&nbsp; Tier <b>A (62/100)</b> &nbsp;·&nbsp; <code>Predict</code> &nbsp;·&nbsp; <code>TShape 9x9</code></summary>

- **Asset Path**: `Assets/Levels/MyPuzzles/Bank/2_Intersections/Prism_x_Echoes/2W_Prism-Echo_A62_Predict_TShape_200.asset`
- **Score Breakdown**: Trace `21.6` + Mechanics `14` + Decision `26.2` = **`62/100`**
- **Simulated Exits**: `(7,5), (1,8)` (`24` steps, `2` revisited cells)

```text
_ _ _ _ _ . . . .
_ _ _ _ _ . / - .
. . . . . . . . .
. . / . . - \ \ .
. / . . . / . . .
. . \ Sv . . . / .
. . . E . / / . .
_ _ _ _ _ . . . .
_ _ _ _ _ . . . .
```

```csharp
new StoryStarterPanel("B200", "Prism × Echoes (Cross-Chord Bridge)", StoryPanelKind.Predict,
    "[2W_Prism-Echo | Tier A 62/100] Wing: Prism × Echoes (Cross-Chord Bridge) | Shape: TShape 9x9 | Exits: (7,5),(1,8) | Steps: 24 (rev 2)", false,
    "_ _ _ _ _ . . . .",
    "_ _ _ _ _ . / - .",
    ". . . . . . . . .",
    ". . / . . - \\ \\ .",
    ". / . . . / . . .",
    ". . \\ Sv . . . / .",
    ". . . E . / / . .",
    "_ _ _ _ _ . . . .",
    "_ _ _ _ _ . . . ."),
```
</details>

<details><summary><b>#198 — 2W_Prism-Echo_A57_Predict_Ring_198</b> &nbsp;·&nbsp; Tier <b>A (57/100)</b> &nbsp;·&nbsp; <code>Predict</code> &nbsp;·&nbsp; <code>Ring 9x9</code></summary>

- **Asset Path**: `Assets/Levels/MyPuzzles/Bank/2_Intersections/Prism_x_Echoes/2W_Prism-Echo_A57_Predict_Ring_198.asset`
- **Score Breakdown**: Trace `15.6` + Mechanics `14` + Decision `27` = **`57/100`**
- **Simulated Exits**: `(1,0), (4,2)` (`24` steps, `0` revisited cells)

```text
. . . . . . . . .
. - . . . . . \ .
. . . . . . / . .
. . . _ _ _ . . .
. / . _ _ _ . . .
. . . _ _ _ . . .
. \ \ . . . / S> E
. . \ . . . . / .
. . . . . . . . .
```

```csharp
new StoryStarterPanel("B198", "Prism × Echoes (Cross-Chord Bridge)", StoryPanelKind.Predict,
    "[2W_Prism-Echo | Tier A 57/100] Wing: Prism × Echoes (Cross-Chord Bridge) | Shape: Ring 9x9 | Exits: (1,0),(4,2) | Steps: 24 (rev 0)", false,
    ". . . . . . . . .",
    ". - . . . . . \\ .",
    ". . . . . . / . .",
    ". . . _ _ _ . . .",
    ". / . _ _ _ . . .",
    ". . . _ _ _ . . .",
    ". \\ \\ . . . / S> E",
    ". . \\ . . . . / .",
    ". . . . . . . . ."),
```
</details>

---

## Prism × GlassWedge (Cross-Chord Bridge) (`2W_Prism-Glass` — 4 Puzzles)

- **Folder**: `Assets/Levels/MyPuzzles/Bank/2_Intersections/Prism_x_GlassWedge/` &nbsp;|&nbsp; **Panel Studio Search**: `2W_Prism-Glass` &nbsp;|&nbsp; **Recommended Gate**: `Prism + GlassWedge (AND-gate)`

| ID | Asset Name | Tier / Score | Kind | Shape & Size | Par / Exits | Steps (Rev) | Key Mechanics |
| :---: | :--- | :---: | :---: | :--- | :--- | :---: | :--- |
| `204` | `2W_Prism-Glass_S78_Predict_TShape_204` | **S (`78`)** | `Predict` | `TShape` `8x8` | 2 exit(s): `(1,7),(7,6)` | `28` (`8`) | Splitter, Directional, Triangle, SelfCrossing, NonConvex-TShape, Rotated-270deg, InnerCourtyardEdge |
| `202` | `2W_Prism-Glass_S77_Predict_TShape_202` | **S (`77`)** | `Predict` | `TShape` `9x9` | 2 exit(s): `(6,0),(2,5)` | `22` (`4`) | Splitter, Directional, Triangle, SelfCrossing, NonConvex-TShape, Rotated-270deg, InnerCourtyardEdge |
| `201` | `2W_Prism-Glass_S76_Route_Notch_201` | **S (`76`)** | `Route` | `Notch` `8x8` | **Par 10** (`2` exit) | `24` (`3`) | DualTarget-Splitter, Triangle, SelfCrossing, NonConvex-Notch, Rotated-270deg, InnerCourtyardEdge, UniqueOptimal |
| `203` | `2W_Prism-Glass_A74_Route_Cross_203` | **A (`74`)** | `Route` | `Cross` `8x8` | **Par 7** (`2` exit) | `20` (`3`) | DualTarget-Splitter, Directional, SelfCrossing, NonConvex-Cross, InnerCourtyardEdge, UniqueOptimal |

<details><summary><b>#204 — 2W_Prism-Glass_S78_Predict_TShape_204</b> &nbsp;·&nbsp; Tier <b>S (78/100)</b> &nbsp;·&nbsp; <code>Predict</code> &nbsp;·&nbsp; <code>TShape 8x8</code></summary>

- **Asset Path**: `Assets/Levels/MyPuzzles/Bank/2_Intersections/Prism_x_GlassWedge/2W_Prism-Glass_S78_Predict_TShape_204.asset`
- **Score Breakdown**: Trace `30` + Mechanics `26` + Decision `22.1` = **`78/100`**
- **Simulated Exits**: `(1,7), (7,6)` (`28` steps, `8` revisited cells)

```text
_ _ _ _ . . . .
_ _ _ _ . . Ttl .
. . E . Dtl . Tbr .
. . Dtl . S< . . .
. \ \ . . . Ttr .
. . . . Tbl \ . .
_ _ _ _ . \ Ttr .
_ _ _ _ . . . .
```

```csharp
new StoryStarterPanel("B204", "Prism × GlassWedge (Cross-Chord Bridge)", StoryPanelKind.Predict,
    "[2W_Prism-Glass | Tier S 78/100] Wing: Prism × GlassWedge (Cross-Chord Bridge) | Shape: TShape 8x8 | Exits: (1,7),(7,6) | Steps: 28 (rev 8)", false,
    "_ _ _ _ . . . .",
    "_ _ _ _ . . Ttl .",
    ". . E . Dtl . Tbr .",
    ". . Dtl . S< . . .",
    ". \\ \\ . . . Ttr .",
    ". . . . Tbl \\ . .",
    "_ _ _ _ . \\ Ttr .",
    "_ _ _ _ . . . ."),
```
</details>

<details><summary><b>#202 — 2W_Prism-Glass_S77_Predict_TShape_202</b> &nbsp;·&nbsp; Tier <b>S (77/100)</b> &nbsp;·&nbsp; <code>Predict</code> &nbsp;·&nbsp; <code>TShape 9x9</code></summary>

- **Asset Path**: `Assets/Levels/MyPuzzles/Bank/2_Intersections/Prism_x_GlassWedge/2W_Prism-Glass_S77_Predict_TShape_202.asset`
- **Score Breakdown**: Trace `26.3` + Mechanics `22.4` + Decision `28.7` = **`77/100`**
- **Simulated Exits**: `(6,0), (2,5)` (`22` steps, `4` revisited cells)

```text
. . . . _ _ _ _ _
E . Ttr . _ _ _ _ _
. Ttl . \ . . . . .
. \ . . . Dbr . . .
. / S^ Dbr . . . . .
. . . . . . \ . .
. Dtr \ . . . . . .
. Ttr Dbr . _ _ _ _ _
. . . . _ _ _ _ _
```

```csharp
new StoryStarterPanel("B202", "Prism × GlassWedge (Cross-Chord Bridge)", StoryPanelKind.Predict,
    "[2W_Prism-Glass | Tier S 77/100] Wing: Prism × GlassWedge (Cross-Chord Bridge) | Shape: TShape 9x9 | Exits: (6,0),(2,5) | Steps: 22 (rev 4)", false,
    ". . . . _ _ _ _ _",
    "E . Ttr . _ _ _ _ _",
    ". Ttl . \\ . . . . .",
    ". \\ . . . Dbr . . .",
    ". / S^ Dbr . . . . .",
    ". . . . . . \\ . .",
    ". Dtr \\ . . . . . .",
    ". Ttr Dbr . _ _ _ _ _",
    ". . . . _ _ _ _ _"),
```
</details>

<details><summary><b>#201 — 2W_Prism-Glass_S76_Route_Notch_201</b> &nbsp;·&nbsp; Tier <b>S (76/100)</b> &nbsp;·&nbsp; <code>Route</code> &nbsp;·&nbsp; <code>Notch 8x8</code></summary>

- **Asset Path**: `Assets/Levels/MyPuzzles/Bank/2_Intersections/Prism_x_GlassWedge/2W_Prism-Glass_S76_Route_Notch_201.asset`
- **Score Breakdown**: Trace `24.6` + Mechanics `16.4` + Decision `35` = **`76/100`**
- **Solution**: **Par `10`** — turn `(1,6), (2,4), (2,6), (4,6), (5,4), (5,6)` → Targets `(1,7), (4,1)` (`16384` arrangements)

```text
_ _ . . . . . .
_ _ . Ttl . . \ X
_ _ . . Ttr Sv Tbl .
_ _ . . . . . .
. X . . . . / .
. \ . Tbl / . \ .
E . . . . / . .
. . . . . . . .
```

```csharp
new StoryStarterPanel("B201", "Prism × GlassWedge (Cross-Chord Bridge)", StoryPanelKind.Route,
    "[2W_Prism-Glass | Tier S 76/100] Wing: Prism × GlassWedge (Cross-Chord Bridge) | Shape: Notch 8x8 | Par: 10 (turn (1,6),(2,4),(2,6),(4,6),(5,4),(5,6)) -> (1,7),(4,1) | Steps: 24 (rev 3)", false,
    "_ _ . . . . . .",
    "_ _ . Ttl . . \\ X",
    "_ _ . . Ttr Sv Tbl .",
    "_ _ . . . . . .",
    ". X . . . . / .",
    ". \\ . Tbl / . \\ .",
    "E . . . . / . .",
    ". . . . . . . ."),
```
</details>

<details><summary><b>#203 — 2W_Prism-Glass_A74_Route_Cross_203</b> &nbsp;·&nbsp; Tier <b>A (74/100)</b> &nbsp;·&nbsp; <code>Route</code> &nbsp;·&nbsp; <code>Cross 8x8</code></summary>

- **Asset Path**: `Assets/Levels/MyPuzzles/Bank/2_Intersections/Prism_x_GlassWedge/2W_Prism-Glass_A74_Route_Cross_203.asset`
- **Score Breakdown**: Trace `22` + Mechanics `17.6` + Decision `34.8` = **`74/100`**
- **Solution**: **Par `7`** — turn `(3,1), (3,5), (4,2), (4,6), (5,3), (5,5)` → Targets `(2,1), (4,7)` (`4096` arrangements)

```text
_ _ . . E . _ _
_ _ . . . . _ _
. X . . . . . .
. / Dtr / . / . .
. . Dbr . S^ \ Dtr X
. . . / . \ . .
_ _ . . . . _ _
_ _ . . . . _ _
```

```csharp
new StoryStarterPanel("B203", "Prism × GlassWedge (Cross-Chord Bridge)", StoryPanelKind.Route,
    "[2W_Prism-Glass | Tier A 74/100] Wing: Prism × GlassWedge (Cross-Chord Bridge) | Shape: Cross 8x8 | Par: 7 (turn (3,1),(3,5),(4,2),(4,6),(5,3),(5,5)) -> (2,1),(4,7) | Steps: 20 (rev 3)", false,
    "_ _ . . E . _ _",
    "_ _ . . . . _ _",
    ". X . . . . . .",
    ". / Dtr / . / . .",
    ". . Dbr . S^ \\ Dtr X",
    ". . . / . \\ . .",
    "_ _ . . . . _ _",
    "_ _ . . . . _ _"),
```
</details>

---

## Relay × Echoes (Cross-Chord Bridge) (`2W_Relay-Echo` — 4 Puzzles)

- **Folder**: `Assets/Levels/MyPuzzles/Bank/2_Intersections/Relay_x_Echoes/` &nbsp;|&nbsp; **Panel Studio Search**: `2W_Relay-Echo` &nbsp;|&nbsp; **Recommended Gate**: `Relay + Echoes (AND-gate)`

| ID | Asset Name | Tier / Score | Kind | Shape & Size | Par / Exits | Steps (Rev) | Key Mechanics |
| :---: | :--- | :---: | :---: | :--- | :--- | :---: | :--- |
| `177` | `2W_Relay-Echo_A57_Predict_Cross_177` | **A (`57`)** | `Predict` | `Cross` `9x9` | 1 exit(s): `(2,1)` | `24` (`5`) | Teleporter, TunnelBounce, SelfCrossing, NonConvex-Cross, InnerCourtyardEdge |
| `176` | `2W_Relay-Echo_A56_Route_Cross_176` | **A (`56`)** | `Route` | `Cross` `9x9` | **Par 4** (`1` exit) | `17` (`1`) | Teleporter, TunnelBounce, SelfCrossing, NonConvex-Cross, InnerCourtyardEdge, UniqueOptimal |
| `178` | `2W_Relay-Echo_B48_Branch_LShape_178` | **B (`48`)** | `Branch` | `LShape` `7x7` | **Branch** (`4` @ `3/3/2/2t`) | `11` (`0`) | Teleporter, TunnelBounce, NonConvex-LShape, Rotated-180deg, InnerCourtyardEdge, 4-WayBranch |
| `024` | `2W_Relay-Echo_B41_Predict_Square_024` | **B (`41`)** | `Predict` | `Square` `6x6` | 1 exit(s): `(4,0)` | `16` (`4`) | SingleBeam-Labyrinth, Teleporter, SelfCrossing |

<details><summary><b>#177 — 2W_Relay-Echo_A57_Predict_Cross_177</b> &nbsp;·&nbsp; Tier <b>A (57/100)</b> &nbsp;·&nbsp; <code>Predict</code> &nbsp;·&nbsp; <code>Cross 9x9</code></summary>

- **Asset Path**: `Assets/Levels/MyPuzzles/Bank/2_Intersections/Relay_x_Echoes/2W_Relay-Echo_A57_Predict_Cross_177.asset`
- **Score Breakdown**: Trace `27.6` + Mechanics `14.5` + Decision `15.1` = **`57/100`**
- **Simulated Exits**: `(2,1)` (`24` steps, `5` revisited cells)

```text
_ _ . . . . . _ _
_ _ . . . . . _ _
. . . t2 . . - . .
. t3 . . \ . . . .
E . . . . . - t3 .
. . . \ . . \ t2 .
. . . \ \ . / . .
_ _ . | . . . _ _
_ _ . . . . . _ _
```

```csharp
new StoryStarterPanel("B177", "Relay × Echoes (Cross-Chord Bridge)", StoryPanelKind.Predict,
    "[2W_Relay-Echo | Tier A 57/100] Wing: Relay × Echoes (Cross-Chord Bridge) | Shape: Cross 9x9 | Exits: (2,1) | Steps: 24 (rev 5)", false,
    "_ _ . . . . . _ _",
    "_ _ . . . . . _ _",
    ". . . t2 . . - . .",
    ". t3 . . \\ . . . .",
    "E . . . . . - t3 .",
    ". . . \\ . . \\ t2 .",
    ". . . \\ \\ . / . .",
    "_ _ . | . . . _ _",
    "_ _ . . . . . _ _"),
```
</details>

<details><summary><b>#176 — 2W_Relay-Echo_A56_Route_Cross_176</b> &nbsp;·&nbsp; Tier <b>A (56/100)</b> &nbsp;·&nbsp; <code>Route</code> &nbsp;·&nbsp; <code>Cross 9x9</code></summary>

- **Asset Path**: `Assets/Levels/MyPuzzles/Bank/2_Intersections/Relay_x_Echoes/2W_Relay-Echo_A56_Route_Cross_176.asset`
- **Score Breakdown**: Trace `14` + Mechanics `17` + Decision `24.6` = **`56/100`**
- **Solution**: **Par `4`** — turn `(4,3), (5,2), (6,3), (7,5)` → Targets `(7,2)` (`128` arrangements)

```text
_ _ . . . . . _ _
_ _ . | . . . _ _
. . . . . . . . .
. . t2 . . t0 | . .
E . . / . t3 | . .
. . - . . . . . .
. . t3 - . . . . .
_ _ X t2 t0 \ . _ _
_ _ . . . . . _ _
```

```csharp
new StoryStarterPanel("B176", "Relay × Echoes (Cross-Chord Bridge)", StoryPanelKind.Route,
    "[2W_Relay-Echo | Tier A 56/100] Wing: Relay × Echoes (Cross-Chord Bridge) | Shape: Cross 9x9 | Par: 4 (turn (4,3),(5,2),(6,3),(7,5)) -> (7,2) | Steps: 17 (rev 1)", false,
    "_ _ . . . . . _ _",
    "_ _ . | . . . _ _",
    ". . . . . . . . .",
    ". . t2 . . t0 | . .",
    "E . . / . t3 | . .",
    ". . - . . . . . .",
    ". . t3 - . . . . .",
    "_ _ X t2 t0 \\ . _ _",
    "_ _ . . . . . _ _"),
```
</details>

<details><summary><b>#178 — 2W_Relay-Echo_B48_Branch_LShape_178</b> &nbsp;·&nbsp; Tier <b>B (48/100)</b> &nbsp;·&nbsp; <code>Branch</code> &nbsp;·&nbsp; <code>LShape 7x7</code></summary>

- **Asset Path**: `Assets/Levels/MyPuzzles/Bank/2_Intersections/Relay_x_Echoes/2W_Relay-Echo_B48_Branch_LShape_178.asset`
- **Score Breakdown**: Trace `7.2` + Mechanics `14.5` + Decision `26.2` = **`48/100`**
- **Branch Targets**: `(1,6), (3,1), (4,0), (6,4)` (min taps per branch: `3 / 3 / 2 / 2`, `64` arrangements)

```text
_ _ _ . . . .
_ _ _ . t3 . X
_ _ _ . \ t0 .
. X . / . . .
X / - . / t3 .
. t0 | . . . E
. . . . X . .
```

```csharp
new StoryStarterPanel("B178", "Relay × Echoes (Cross-Chord Bridge)", StoryPanelKind.Branch,
    "[2W_Relay-Echo | Tier B 48/100] Wing: Relay × Echoes (Cross-Chord Bridge) | Shape: LShape 7x7 | Branch (4 exits @ 3/3/2/2t) -> (1,6),(3,1),(4,0),(6,4) | Steps: 11 (rev 0)", false,
    "_ _ _ . . . .",
    "_ _ _ . t3 . X",
    "_ _ _ . \\ t0 .",
    ". X . / . . .",
    "X / - . / t3 .",
    ". t0 | . . . E",
    ". . . . X . ."),
```
</details>

<details><summary><b>#024 — 2W_Relay-Echo_B41_Predict_Square_024</b> &nbsp;·&nbsp; Tier <b>B (41/100)</b> &nbsp;·&nbsp; <code>Predict</code> &nbsp;·&nbsp; <code>Square 6x6</code></summary>

- **Asset Path**: `Assets/Levels/MyPuzzles/Bank/2_Intersections/Relay_x_Echoes/2W_Relay-Echo_B41_Predict_Square_024.asset`
- **Score Breakdown**: Trace `22.4` + Mechanics `10` + Decision `8.5` = **`41/100`**
- **Simulated Exits**: `(4,0)` (`16` steps, `4` revisited cells)

```text
. . . . . .
. . / . . E
. . . - . .
. . t2 t0 t2 .
. . t0 . / .
. . . . . .
```

```csharp
new StoryStarterPanel("B024", "Relay × Echoes (Cross-Chord Bridge)", StoryPanelKind.Predict,
    "[2W_Relay-Echo | Tier B 41/100] Wing: Relay × Echoes (Cross-Chord Bridge) | Shape: Square 6x6 | Exits: (4,0) | Steps: 16 (rev 4)", false,
    ". . . . . .",
    ". . / . . E",
    ". . . - . .",
    ". . t2 t0 t2 .",
    ". . t0 . / .",
    ". . . . . ."),
```
</details>

---

## Relay × Prism (Cross-Chord Bridge) (`2W_Relay-Prism` — 4 Puzzles)

- **Folder**: `Assets/Levels/MyPuzzles/Bank/2_Intersections/Relay_x_Prism/` &nbsp;|&nbsp; **Panel Studio Search**: `2W_Relay-Prism` &nbsp;|&nbsp; **Recommended Gate**: `Relay + Prism (AND-gate)`

| ID | Asset Name | Tier / Score | Kind | Shape & Size | Par / Exits | Steps (Rev) | Key Mechanics |
| :---: | :--- | :---: | :---: | :--- | :--- | :---: | :--- |
| `171` | `2W_Relay-Prism_S79_Predict_LShape_171` | **S (`79`)** | `Predict` | `LShape` `8x8` | 2 exit(s): `(4,0),(6,3)` | `19` (`4`) | Splitter, Teleporter, SelfCrossing, NonConvex-LShape, Rotated-90deg, InnerCourtyardEdge |
| `168` | `2W_Relay-Prism_S75_Route_Cross_168` | **S (`75`)** | `Route` | `Cross` `8x8` | **Par 3** (`2` exit) | `28` (`7`) | DualTarget-Splitter, Teleporter, SelfCrossing, NonConvex-Cross, InnerCourtyardEdge |
| `169` | `2W_Relay-Prism_A72_Predict_Cross_169` | **A (`72`)** | `Predict` | `Cross` `8x8` | 2 exit(s): `(3,0),(3,7)` | `18` (`3`) | Splitter, Teleporter, SelfCrossing, NonConvex-Cross |
| `170` | `2W_Relay-Prism_A70_Route_Square_170` | **A (`70`)** | `Route` | `Square` `8x8` | **Par 4** (`2` exit) | `28` (`4`) | DualTarget-Splitter, Teleporter, SelfCrossing, UniqueOptimal |

<details><summary><b>#171 — 2W_Relay-Prism_S79_Predict_LShape_171</b> &nbsp;·&nbsp; Tier <b>S (79/100)</b> &nbsp;·&nbsp; <code>Predict</code> &nbsp;·&nbsp; <code>LShape 8x8</code></summary>

- **Asset Path**: `Assets/Levels/MyPuzzles/Bank/2_Intersections/Relay_x_Prism/2W_Relay-Prism_S79_Predict_LShape_171.asset`
- **Score Breakdown**: Trace `24.4` + Mechanics `31.5` + Decision `22.9` = **`79/100`**
- **Simulated Exits**: `(4,0), (6,3)` (`19` steps, `4` revisited cells)

```text
. . . . . . . .
. . . \ . t1 \ .
. t0 . . . \ t3 .
. t3 t2 . . E . .
. / t1 . _ _ _ _
. S> t0 . _ _ _ _
. t2 . . _ _ _ _
. . . . _ _ _ _
```

```csharp
new StoryStarterPanel("B171", "Relay × Prism (Cross-Chord Bridge)", StoryPanelKind.Predict,
    "[2W_Relay-Prism | Tier S 79/100] Wing: Relay × Prism (Cross-Chord Bridge) | Shape: LShape 8x8 | Exits: (4,0),(6,3) | Steps: 19 (rev 4)", false,
    ". . . . . . . .",
    ". . . \\ . t1 \\ .",
    ". t0 . . . \\ t3 .",
    ". t3 t2 . . E . .",
    ". / t1 . _ _ _ _",
    ". S> t0 . _ _ _ _",
    ". t2 . . _ _ _ _",
    ". . . . _ _ _ _"),
```
</details>

<details><summary><b>#168 — 2W_Relay-Prism_S75_Route_Cross_168</b> &nbsp;·&nbsp; Tier <b>S (75/100)</b> &nbsp;·&nbsp; <code>Route</code> &nbsp;·&nbsp; <code>Cross 8x8</code></summary>

- **Asset Path**: `Assets/Levels/MyPuzzles/Bank/2_Intersections/Relay_x_Prism/2W_Relay-Prism_S75_Route_Cross_168.asset`
- **Score Breakdown**: Trace `30` + Mechanics `26.5` + Decision `18` = **`75/100`**
- **Solution**: **Par `3`** — turn `(2,3), (5,4), (5,5)` → Targets `(0,4), (2,6)` (`128` arrangements)

```text
_ _ . . X . _ _
_ _ . t2 . . _ _
. . t1 \ / t3 X .
E . . . . S< . .
. / . t3 \ . t1 .
. . t2 \ / \ . .
_ _ . . . . _ _
_ _ . . . . _ _
```

```csharp
new StoryStarterPanel("B168", "Relay × Prism (Cross-Chord Bridge)", StoryPanelKind.Route,
    "[2W_Relay-Prism | Tier S 75/100] Wing: Relay × Prism (Cross-Chord Bridge) | Shape: Cross 8x8 | Par: 3 (turn (2,3),(5,4),(5,5)) -> (0,4),(2,6) | Steps: 28 (rev 7)", false,
    "_ _ . . X . _ _",
    "_ _ . t2 . . _ _",
    ". . t1 \\ / t3 X .",
    "E . . . . S< . .",
    ". / . t3 \\ . t1 .",
    ". . t2 \\ / \\ . .",
    "_ _ . . . . _ _",
    "_ _ . . . . _ _"),
```
</details>

<details><summary><b>#169 — 2W_Relay-Prism_A72_Predict_Cross_169</b> &nbsp;·&nbsp; Tier <b>A (72/100)</b> &nbsp;·&nbsp; <code>Predict</code> &nbsp;·&nbsp; <code>Cross 8x8</code></summary>

- **Asset Path**: `Assets/Levels/MyPuzzles/Bank/2_Intersections/Relay_x_Prism/2W_Relay-Prism_A72_Predict_Cross_169.asset`
- **Score Breakdown**: Trace `20.7` + Mechanics `26` + Decision `25.5` = **`72/100`**
- **Simulated Exits**: `(3,0), (3,7)` (`18` steps, `3` revisited cells)

```text
_ _ . . E . _ _
_ _ . t2 . . _ _
. . / . . . . .
. t1 t3 \ t1 t3 . .
. \ . S< . . \ .
. . . . . / . .
_ _ . t2 . . _ _
_ _ . . . . _ _
```

```csharp
new StoryStarterPanel("B169", "Relay × Prism (Cross-Chord Bridge)", StoryPanelKind.Predict,
    "[2W_Relay-Prism | Tier A 72/100] Wing: Relay × Prism (Cross-Chord Bridge) | Shape: Cross 8x8 | Exits: (3,0),(3,7) | Steps: 18 (rev 3)", false,
    "_ _ . . E . _ _",
    "_ _ . t2 . . _ _",
    ". . / . . . . .",
    ". t1 t3 \\ t1 t3 . .",
    ". \\ . S< . . \\ .",
    ". . . . . / . .",
    "_ _ . t2 . . _ _",
    "_ _ . . . . _ _"),
```
</details>

<details><summary><b>#170 — 2W_Relay-Prism_A70_Route_Square_170</b> &nbsp;·&nbsp; Tier <b>A (70/100)</b> &nbsp;·&nbsp; <code>Route</code> &nbsp;·&nbsp; <code>Square 8x8</code></summary>

- **Asset Path**: `Assets/Levels/MyPuzzles/Bank/2_Intersections/Relay_x_Prism/2W_Relay-Prism_A70_Route_Square_170.asset`
- **Score Breakdown**: Trace `30` + Mechanics `17` + Decision `22.6` = **`70/100`**
- **Solution**: **Par `4`** — turn `(1,1), (1,6), (2,1), (3,4)` → Targets `(2,7), (7,6)` (`16` arrangements)

```text
. . . . . . . .
. \ t2 . Sv . / .
. / . . . . t2 X
E . . . \ . t3 .
. . . . . . . .
. . . . . . . .
. . t3 . . . . .
. . . . . . X .
```

```csharp
new StoryStarterPanel("B170", "Relay × Prism (Cross-Chord Bridge)", StoryPanelKind.Route,
    "[2W_Relay-Prism | Tier A 70/100] Wing: Relay × Prism (Cross-Chord Bridge) | Shape: Square 8x8 | Par: 4 (turn (1,1),(1,6),(2,1),(3,4)) -> (2,7),(7,6) | Steps: 28 (rev 4)", false,
    ". . . . . . . .",
    ". \\ t2 . Sv . / .",
    ". / . . . . t2 X",
    "E . . . \\ . t3 .",
    ". . . . . . . .",
    ". . . . . . . .",
    ". . t3 . . . . .",
    ". . . . . . X ."),
```
</details>

---

## Relay × Sleepers (Cross-Chord Bridge) (`2W_Relay-Sleep` — 4 Puzzles)

- **Folder**: `Assets/Levels/MyPuzzles/Bank/2_Intersections/Relay_x_Sleepers/` &nbsp;|&nbsp; **Panel Studio Search**: `2W_Relay-Sleep` &nbsp;|&nbsp; **Recommended Gate**: `Relay + Sleepers (AND-gate)`

| ID | Asset Name | Tier / Score | Kind | Shape & Size | Par / Exits | Steps (Rev) | Key Mechanics |
| :---: | :--- | :---: | :---: | :--- | :--- | :---: | :--- |
| `175` | `2W_Relay-Sleep_S80_Route_TShape_175` | **S (`80`)** | `Route` | `TShape` `8x8` | **Par 3** (`1` exit) | `24` (`5`) | SleeperWakeup, Teleporter, WallCavity, SelfCrossing, NonConvex-TShape, Rotated-180deg, InnerCourtyardEdge, UniqueOptimal |
| `172` | `2W_Relay-Sleep_S76_Route_Cross_172` | **S (`76`)** | `Route` | `Cross` `9x9` | **Par 3** (`1` exit) | `23` (`4`) | SleeperWakeup, Teleporter, SelfCrossing, NonConvex-Cross, UniqueOptimal |
| `174` | `2W_Relay-Sleep_A69_Branch_Ring_174` | **A (`69`)** | `Branch` | `Ring` `8x8` | **Branch** (`3` @ `4/2/3t`) | `19` (`4`) | SleeperWakeup, Teleporter, WallCavity, SelfCrossing, NonConvex-Ring, InnerCourtyardEdge, 3-WayBranch |
| `173` | `2W_Relay-Sleep_A65_Predict_Ring_173` | **A (`65`)** | `Predict` | `Ring` `9x9` | 1 exit(s): `(2,4)` | `17` (`4`) | SleeperWakeup, Teleporter, WallCavity, SelfCrossing, NonConvex-Ring, InnerCourtyardEdge |

<details><summary><b>#175 — 2W_Relay-Sleep_S80_Route_TShape_175</b> &nbsp;·&nbsp; Tier <b>S (80/100)</b> &nbsp;·&nbsp; <code>Route</code> &nbsp;·&nbsp; <code>TShape 8x8</code></summary>

- **Asset Path**: `Assets/Levels/MyPuzzles/Bank/2_Intersections/Relay_x_Sleepers/2W_Relay-Sleep_S80_Route_TShape_175.asset`
- **Score Breakdown**: Trace `27.6` + Mechanics `33.9` + Decision `18.4` = **`80/100`**
- **Solution**: **Par `3`** — turn `(1,2), (2,2), (2,5)` → Targets `(3,1)` (`8` arrangements)

```text
. . . . . . . .
. t1 a/ . . . . E
. . / . . a\ t2 .
. X # . . t1 . .
_ _ . . . . _ _
_ _ . . . . _ _
_ _ . t2 # . _ _
_ _ . . . . _ _
```

```csharp
new StoryStarterPanel("B175", "Relay × Sleepers (Cross-Chord Bridge)", StoryPanelKind.Route,
    "[2W_Relay-Sleep | Tier S 80/100] Wing: Relay × Sleepers (Cross-Chord Bridge) | Shape: TShape 8x8 | Par: 3 (turn (1,2),(2,2),(2,5)) -> (3,1) | Steps: 24 (rev 5)", false,
    ". . . . . . . .",
    ". t1 a/ . . . . E",
    ". . / . . a\\ t2 .",
    ". X # . . t1 . .",
    "_ _ . . . . _ _",
    "_ _ . . . . _ _",
    "_ _ . t2 # . _ _",
    "_ _ . . . . _ _"),
```
</details>

<details><summary><b>#172 — 2W_Relay-Sleep_S76_Route_Cross_172</b> &nbsp;·&nbsp; Tier <b>S (76/100)</b> &nbsp;·&nbsp; <code>Route</code> &nbsp;·&nbsp; <code>Cross 9x9</code></summary>

- **Asset Path**: `Assets/Levels/MyPuzzles/Bank/2_Intersections/Relay_x_Sleepers/2W_Relay-Sleep_S76_Route_Cross_172.asset`
- **Score Breakdown**: Trace `27` + Mechanics `28.5` + Decision `21` = **`76/100`**
- **Solution**: **Par `3`** — turn `(1,3), (4,2), (4,3)` → Targets `(0,5)` (`128` arrangements)

```text
_ _ . . . X . _ _
_ _ . \ t2 . . _ _
. . t3 . t3 . . . .
. t0 / . a\ t0 . . .
. t2 a/ a\ . . . . E
. . . . . . / \ .
. . . . . . . . .
_ _ . . . . . _ _
_ _ . . . . . _ _
```

```csharp
new StoryStarterPanel("B172", "Relay × Sleepers (Cross-Chord Bridge)", StoryPanelKind.Route,
    "[2W_Relay-Sleep | Tier S 76/100] Wing: Relay × Sleepers (Cross-Chord Bridge) | Shape: Cross 9x9 | Par: 3 (turn (1,3),(4,2),(4,3)) -> (0,5) | Steps: 23 (rev 4)", false,
    "_ _ . . . X . _ _",
    "_ _ . \\ t2 . . _ _",
    ". . t3 . t3 . . . .",
    ". t0 / . a\\ t0 . . .",
    ". t2 a/ a\\ . . . . E",
    ". . . . . . / \\ .",
    ". . . . . . . . .",
    "_ _ . . . . . _ _",
    "_ _ . . . . . _ _"),
```
</details>

<details><summary><b>#174 — 2W_Relay-Sleep_A69_Branch_Ring_174</b> &nbsp;·&nbsp; Tier <b>A (69/100)</b> &nbsp;·&nbsp; <code>Branch</code> &nbsp;·&nbsp; <code>Ring 8x8</code></summary>

- **Asset Path**: `Assets/Levels/MyPuzzles/Bank/2_Intersections/Relay_x_Sleepers/2W_Relay-Sleep_A69_Branch_Ring_174.asset`
- **Score Breakdown**: Trace `24.4` + Mechanics `19.2` + Decision `25` = **`69/100`**
- **Branch Targets**: `(4,5), (6,0), (7,5)` (min taps per branch: `4 / 2 / 3`, `32` arrangements)

```text
. . . . E . . .
. \ . t1 t3 . t3 .
. . . . . t1 a/ .
. . . _ _ . . .
. . . _ _ X . .
. . / . . . . .
X / . . . \ # .
. . . . . X . .
```

```csharp
new StoryStarterPanel("B174", "Relay × Sleepers (Cross-Chord Bridge)", StoryPanelKind.Branch,
    "[2W_Relay-Sleep | Tier A 69/100] Wing: Relay × Sleepers (Cross-Chord Bridge) | Shape: Ring 8x8 | Branch (3 exits @ 4/2/3t) -> (4,5),(6,0),(7,5) | Steps: 19 (rev 4)", false,
    ". . . . E . . .",
    ". \\ . t1 t3 . t3 .",
    ". . . . . t1 a/ .",
    ". . . _ _ . . .",
    ". . . _ _ X . .",
    ". . / . . . . .",
    "X / . . . \\ # .",
    ". . . . . X . ."),
```
</details>

<details><summary><b>#173 — 2W_Relay-Sleep_A65_Predict_Ring_173</b> &nbsp;·&nbsp; Tier <b>A (65/100)</b> &nbsp;·&nbsp; <code>Predict</code> &nbsp;·&nbsp; <code>Ring 9x9</code></summary>

- **Asset Path**: `Assets/Levels/MyPuzzles/Bank/2_Intersections/Relay_x_Sleepers/2W_Relay-Sleep_A65_Predict_Ring_173.asset`
- **Score Breakdown**: Trace `23` + Mechanics `24.2` + Decision `17.5` = **`65/100`**
- **Simulated Exits**: `(2,4)` (`17` steps, `4` revisited cells)

```text
. . . . . . . . .
. t2 . . a\ . . . E
. . . . . . . . .
. t1 . _ _ _ . . .
. # . _ _ _ . . .
. \ . _ _ _ . . .
. . # . . . / t2 .
. # . . . . t1 . .
. . . . . . . . .
```

```csharp
new StoryStarterPanel("B173", "Relay × Sleepers (Cross-Chord Bridge)", StoryPanelKind.Predict,
    "[2W_Relay-Sleep | Tier A 65/100] Wing: Relay × Sleepers (Cross-Chord Bridge) | Shape: Ring 9x9 | Exits: (2,4) | Steps: 17 (rev 4)", false,
    ". . . . . . . . .",
    ". t2 . . a\\ . . . E",
    ". . . . . . . . .",
    ". t1 . _ _ _ . . .",
    ". # . _ _ _ . . .",
    ". \\ . _ _ _ . . .",
    ". . # . . . / t2 .",
    ". # . . . . t1 . .",
    ". . . . . . . . ."),
```
</details>

---

## Sleepers × GlassWedge (Cross-Chord Bridge) (`2W_Sleep-Glass` — 9 Puzzles)

- **Folder**: `Assets/Levels/MyPuzzles/Bank/2_Intersections/Sleepers_x_GlassWedge/` &nbsp;|&nbsp; **Panel Studio Search**: `2W_Sleep-Glass` &nbsp;|&nbsp; **Recommended Gate**: `Sleepers + GlassWedge (AND-gate)`

| ID | Asset Name | Tier / Score | Kind | Shape & Size | Par / Exits | Steps (Rev) | Key Mechanics |
| :---: | :--- | :---: | :---: | :--- | :--- | :---: | :--- |
| `133` | `2W_Sleep-Glass_A73_Branch_UShape_133` | **A (`73`)** | `Branch` | `UShape` `7x7` | **Branch** (`4` @ `6/7/6/7t`) | `14` (`4`) | SleeperWakeup, Directional, Triangle, SelfCrossing, NonConvex-UShape, Rotated-90deg, InnerCourtyardEdge, 4-WayBranch |
| `125` | `2W_Sleep-Glass_A72_Branch_LShape_125` | **A (`72`)** | `Branch` | `LShape` `8x8` | **Branch** (`4` @ `7/7/6/8t`) | `15` (`3`) | SleeperWakeup, Directional, Triangle, SelfCrossing, NonConvex-LShape, Rotated-180deg, InnerCourtyardEdge, 4-WayBranch |
| `085` | `2W_Sleep-Glass_A69_Branch_HShape_085` | **A (`69`)** | `Branch` | `HShape` `7x7` | **Branch** (`4` @ `5/3/4/3t`) | `13` (`5`) | SleeperWakeup, Directional, Triangle, SelfCrossing, NonConvex-HShape, Rotated-90deg, InnerCourtyardEdge, 4-WayBranch |
| `101` | `2W_Sleep-Glass_A69_Branch_Cross_101` | **A (`69`)** | `Branch` | `Cross` `8x8` | **Branch** (`4` @ `3/2/2/5t`) | `15` (`4`) | SleeperWakeup, Directional, Triangle, SelfCrossing, NonConvex-Cross, InnerCourtyardEdge, 4-WayBranch |
| `061` | `2W_Sleep-Glass_A68_Branch_HShape_061` | **A (`68`)** | `Branch` | `HShape` `7x7` | **Branch** (`4` @ `5/3/5/6t`) | `14` (`3`) | SleeperWakeup, Directional, Triangle, SelfCrossing, NonConvex-HShape, InnerCourtyardEdge, 4-WayBranch |
| `078` | `2W_Sleep-Glass_A67_Branch_TShape_078` | **A (`67`)** | `Branch` | `TShape` `8x8` | **Branch** (`4` @ `3/3/2/4t`) | `17` (`5`) | SleeperWakeup, Directional, Triangle, SelfCrossing, NonConvex-TShape, Rotated-180deg, 4-WayBranch |
| `093` | `2W_Sleep-Glass_A67_Branch_LShape_093` | **A (`67`)** | `Branch` | `LShape` `8x8` | **Branch** (`4` @ `3/4/6/8t`) | `13` (`5`) | SleeperWakeup, Triangle, SelfCrossing, NonConvex-LShape, Rotated-180deg, InnerCourtyardEdge, 4-WayBranch |
| `030` | `2W_Sleep-Glass_A64_Branch_Square_030` | **A (`64`)** | `Branch` | `Square` `8x8` | **Branch** (`4` @ `4/3/4/5t`) | `17` (`4`) | SleeperWakeup, Directional, Triangle, SelfCrossing, 4-WayBranch |
| `111` | `2W_Sleep-Glass_A62_Route_Ring_111` | **A (`62`)** | `Route` | `Ring` `8x8` | **Par 7** (`1` exit) | `12` (`3`) | SleeperWakeup, Directional, Triangle, SelfCrossing, NonConvex-Ring, UniqueOptimal |

<details><summary><b>#133 — 2W_Sleep-Glass_A73_Branch_UShape_133</b> &nbsp;·&nbsp; Tier <b>A (73/100)</b> &nbsp;·&nbsp; <code>Branch</code> &nbsp;·&nbsp; <code>UShape 7x7</code></summary>

- **Asset Path**: `Assets/Levels/MyPuzzles/Bank/2_Intersections/Sleepers_x_GlassWedge/2W_Sleep-Glass_A73_Branch_UShape_133.asset`
- **Score Breakdown**: Trace `21.1` + Mechanics `16.6` + Decision `35` = **`73/100`**
- **Branch Targets**: `(2,4), (4,0), (5,6), (6,2)` (min taps per branch: `6 / 7 / 6 / 7`, `4096` arrangements)

```text
. . . . . . .
. . . . Ttr . .
. Tbr . . X . .
. . . . _ _ _
X / a/ Tbr . . .
. Dtr Dbr . . . X
. . X E . . .
```

```csharp
new StoryStarterPanel("B133", "Sleepers × GlassWedge (Cross-Chord Bridge)", StoryPanelKind.Branch,
    "[2W_Sleep-Glass | Tier A 73/100] Wing: Sleepers × GlassWedge (Cross-Chord Bridge) | Shape: UShape 7x7 | Branch (4 exits @ 6/7/6/7t) -> (2,4),(4,0),(5,6),(6,2) | Steps: 14 (rev 4)", false,
    ". . . . . . .",
    ". . . . Ttr . .",
    ". Tbr . . X . .",
    ". . . . _ _ _",
    "X / a/ Tbr . . .",
    ". Dtr Dbr . . . X",
    ". . X E . . ."),
```
</details>

<details><summary><b>#125 — 2W_Sleep-Glass_A72_Branch_LShape_125</b> &nbsp;·&nbsp; Tier <b>A (72/100)</b> &nbsp;·&nbsp; <code>Branch</code> &nbsp;·&nbsp; <code>LShape 8x8</code></summary>

- **Asset Path**: `Assets/Levels/MyPuzzles/Bank/2_Intersections/Sleepers_x_GlassWedge/2W_Sleep-Glass_A72_Branch_LShape_125.asset`
- **Score Breakdown**: Trace `18.8` + Mechanics `19` + Decision `34` = **`72/100`**
- **Branch Targets**: `(0,2), (2,0), (2,7), (3,2)` (min taps per branch: `7 / 7 / 6 / 8`, `1024` arrangements)

```text
. . X . . . . .
. . Tbr . Dbr . . .
X . . . a\ . . X
. . X . \ Ttl . .
_ _ _ _ . . . .
_ _ _ _ . . . .
_ _ _ _ E Ttl . .
_ _ _ _ . . . .
```

```csharp
new StoryStarterPanel("B125", "Sleepers × GlassWedge (Cross-Chord Bridge)", StoryPanelKind.Branch,
    "[2W_Sleep-Glass | Tier A 72/100] Wing: Sleepers × GlassWedge (Cross-Chord Bridge) | Shape: LShape 8x8 | Branch (4 exits @ 7/7/6/8t) -> (0,2),(2,0),(2,7),(3,2) | Steps: 15 (rev 3)", false,
    ". . X . . . . .",
    ". . Tbr . Dbr . . .",
    "X . . . a\\ . . X",
    ". . X . \\ Ttl . .",
    "_ _ _ _ . . . .",
    "_ _ _ _ . . . .",
    "_ _ _ _ E Ttl . .",
    "_ _ _ _ . . . ."),
```
</details>

<details><summary><b>#085 — 2W_Sleep-Glass_A69_Branch_HShape_085</b> &nbsp;·&nbsp; Tier <b>A (69/100)</b> &nbsp;·&nbsp; <code>Branch</code> &nbsp;·&nbsp; <code>HShape 7x7</code></summary>

- **Asset Path**: `Assets/Levels/MyPuzzles/Bank/2_Intersections/Sleepers_x_GlassWedge/2W_Sleep-Glass_A69_Branch_HShape_085.asset`
- **Score Breakdown**: Trace `20.5` + Mechanics `16.6` + Decision `32.4` = **`69/100`**
- **Branch Targets**: `(1,6), (4,1), (5,6), (6,1)` (min taps per branch: `5 / 3 / 4 / 3`, `128` arrangements)

```text
. . . . . . .
. . . Ttr . . X
. . . . . . .
_ _ . . . _ _
. X Dbr / . . .
. / a/ . . . X
. X E . . . .
```

```csharp
new StoryStarterPanel("B085", "Sleepers × GlassWedge (Cross-Chord Bridge)", StoryPanelKind.Branch,
    "[2W_Sleep-Glass | Tier A 69/100] Wing: Sleepers × GlassWedge (Cross-Chord Bridge) | Shape: HShape 7x7 | Branch (4 exits @ 5/3/4/3t) -> (1,6),(4,1),(5,6),(6,1) | Steps: 13 (rev 5)", false,
    ". . . . . . .",
    ". . . Ttr . . X",
    ". . . . . . .",
    "_ _ . . . _ _",
    ". X Dbr / . . .",
    ". / a/ . . . X",
    ". X E . . . ."),
```
</details>

<details><summary><b>#101 — 2W_Sleep-Glass_A69_Branch_Cross_101</b> &nbsp;·&nbsp; Tier <b>A (69/100)</b> &nbsp;·&nbsp; <code>Branch</code> &nbsp;·&nbsp; <code>Cross 8x8</code></summary>

- **Asset Path**: `Assets/Levels/MyPuzzles/Bank/2_Intersections/Sleepers_x_GlassWedge/2W_Sleep-Glass_A69_Branch_Cross_101.asset`
- **Score Breakdown**: Trace `21.8` + Mechanics `15.4` + Decision `31.5` = **`69/100`**
- **Branch Targets**: `(1,5), (2,1), (5,1), (7,3)` (min taps per branch: `3 / 2 / 2 / 5`, `4096` arrangements)

```text
_ _ . . . . _ _
_ _ . Tbl . X _ _
. X . . . Dtl . .
. . / . . a\ . E
. Ttl Ttl Tbl . . . .
. X . . . . . .
_ _ . . . . _ _
_ _ . X . . _ _
```

```csharp
new StoryStarterPanel("B101", "Sleepers × GlassWedge (Cross-Chord Bridge)", StoryPanelKind.Branch,
    "[2W_Sleep-Glass | Tier A 69/100] Wing: Sleepers × GlassWedge (Cross-Chord Bridge) | Shape: Cross 8x8 | Branch (4 exits @ 3/2/2/5t) -> (1,5),(2,1),(5,1),(7,3) | Steps: 15 (rev 4)", false,
    "_ _ . . . . _ _",
    "_ _ . Tbl . X _ _",
    ". X . . . Dtl . .",
    ". . / . . a\\ . E",
    ". Ttl Ttl Tbl . . . .",
    ". X . . . . . .",
    "_ _ . . . . _ _",
    "_ _ . X . . _ _"),
```
</details>

<details><summary><b>#061 — 2W_Sleep-Glass_A68_Branch_HShape_061</b> &nbsp;·&nbsp; Tier <b>A (68/100)</b> &nbsp;·&nbsp; <code>Branch</code> &nbsp;·&nbsp; <code>HShape 7x7</code></summary>

- **Asset Path**: `Assets/Levels/MyPuzzles/Bank/2_Intersections/Sleepers_x_GlassWedge/2W_Sleep-Glass_A68_Branch_HShape_061.asset`
- **Score Breakdown**: Trace `18.1` + Mechanics `16.6` + Decision `33` = **`68/100`**
- **Branch Targets**: `(1,0), (1,2), (4,0), (4,3)` (min taps per branch: `5 / 3 / 5 / 6`, `256` arrangements)

```text
. . . _ . . .
X Tbr X _ . . .
. . . . . . .
. Dbr a\ . . / .
X Ttl . X . . .
. . . _ . . .
. . . _ . E .
```

```csharp
new StoryStarterPanel("B061", "Sleepers × GlassWedge (Cross-Chord Bridge)", StoryPanelKind.Branch,
    "[2W_Sleep-Glass | Tier A 68/100] Wing: Sleepers × GlassWedge (Cross-Chord Bridge) | Shape: HShape 7x7 | Branch (4 exits @ 5/3/5/6t) -> (1,0),(1,2),(4,0),(4,3) | Steps: 14 (rev 3)", false,
    ". . . _ . . .",
    "X Tbr X _ . . .",
    ". . . . . . .",
    ". Dbr a\\ . . / .",
    "X Ttl . X . . .",
    ". . . _ . . .",
    ". . . _ . E ."),
```
</details>

<details><summary><b>#078 — 2W_Sleep-Glass_A67_Branch_TShape_078</b> &nbsp;·&nbsp; Tier <b>A (67/100)</b> &nbsp;·&nbsp; <code>Branch</code> &nbsp;·&nbsp; <code>TShape 8x8</code></summary>

- **Asset Path**: `Assets/Levels/MyPuzzles/Bank/2_Intersections/Sleepers_x_GlassWedge/2W_Sleep-Glass_A67_Branch_TShape_078.asset`
- **Score Breakdown**: Trace `23` + Mechanics `13.6` + Decision `30` = **`67/100`**
- **Branch Targets**: `(5,0), (6,0), (6,7), (7,5)` (min taps per branch: `3 / 3 / 2 / 4`, `512` arrangements)

```text
_ _ . . . . _ _
_ _ . / Tbr . _ _
_ _ . . . . _ _
_ _ . \ . . _ _
. . . . . . . .
X Dbr . . . Tbl . .
X a\ . . . . . X
. E . . . X . .
```

```csharp
new StoryStarterPanel("B078", "Sleepers × GlassWedge (Cross-Chord Bridge)", StoryPanelKind.Branch,
    "[2W_Sleep-Glass | Tier A 67/100] Wing: Sleepers × GlassWedge (Cross-Chord Bridge) | Shape: TShape 8x8 | Branch (4 exits @ 3/3/2/4t) -> (5,0),(6,0),(6,7),(7,5) | Steps: 17 (rev 5)", false,
    "_ _ . . . . _ _",
    "_ _ . / Tbr . _ _",
    "_ _ . . . . _ _",
    "_ _ . \\ . . _ _",
    ". . . . . . . .",
    "X Dbr . . . Tbl . .",
    "X a\\ . . . . . X",
    ". E . . . X . ."),
```
</details>

<details><summary><b>#093 — 2W_Sleep-Glass_A67_Branch_LShape_093</b> &nbsp;·&nbsp; Tier <b>A (67/100)</b> &nbsp;·&nbsp; <code>Branch</code> &nbsp;·&nbsp; <code>LShape 8x8</code></summary>

- **Asset Path**: `Assets/Levels/MyPuzzles/Bank/2_Intersections/Sleepers_x_GlassWedge/2W_Sleep-Glass_A67_Branch_LShape_093.asset`
- **Score Breakdown**: Trace `20.5` + Mechanics `14.2` + Decision `32.5` = **`67/100`**
- **Branch Targets**: `(2,7), (6,4), (6,7), (7,6)` (min taps per branch: `3 / 4 / 6 / 8`, `128` arrangements)

```text
. . . . . . E .
. . . . . . . .
. . . . . . a\ X
. . . . . . . .
_ _ _ _ . . . .
_ _ _ _ . \ \ .
_ _ _ _ X Ttl Dbr X
_ _ _ _ . . X .
```

```csharp
new StoryStarterPanel("B093", "Sleepers × GlassWedge (Cross-Chord Bridge)", StoryPanelKind.Branch,
    "[2W_Sleep-Glass | Tier A 67/100] Wing: Sleepers × GlassWedge (Cross-Chord Bridge) | Shape: LShape 8x8 | Branch (4 exits @ 3/4/6/8t) -> (2,7),(6,4),(6,7),(7,6) | Steps: 13 (rev 5)", false,
    ". . . . . . E .",
    ". . . . . . . .",
    ". . . . . . a\\ X",
    ". . . . . . . .",
    "_ _ _ _ . . . .",
    "_ _ _ _ . \\ \\ .",
    "_ _ _ _ X Ttl Dbr X",
    "_ _ _ _ . . X ."),
```
</details>

<details><summary><b>#030 — 2W_Sleep-Glass_A64_Branch_Square_030</b> &nbsp;·&nbsp; Tier <b>A (64/100)</b> &nbsp;·&nbsp; <code>Branch</code> &nbsp;·&nbsp; <code>Square 8x8</code></summary>

- **Asset Path**: `Assets/Levels/MyPuzzles/Bank/2_Intersections/Sleepers_x_GlassWedge/2W_Sleep-Glass_A64_Branch_Square_030.asset`
- **Score Breakdown**: Trace `23` + Mechanics `8.4` + Decision `32.5` = **`64/100`**
- **Branch Targets**: `(3,7), (6,0), (6,7), (7,4)` (min taps per branch: `4 / 3 / 4 / 5`, `128` arrangements)

```text
. . . . . . . .
. . . . . \ . .
. . . . . . . .
. Ttr . . . . . X
. / . . a/ . . E
. . . . . . . .
X . . . Dbr . . X
. . . . X . . .
```

```csharp
new StoryStarterPanel("B030", "Sleepers × GlassWedge (Cross-Chord Bridge)", StoryPanelKind.Branch,
    "[2W_Sleep-Glass | Tier A 64/100] Wing: Sleepers × GlassWedge (Cross-Chord Bridge) | Shape: Square 8x8 | Branch (4 exits @ 4/3/4/5t) -> (3,7),(6,0),(6,7),(7,4) | Steps: 17 (rev 4)", false,
    ". . . . . . . .",
    ". . . . . \\ . .",
    ". . . . . . . .",
    ". Ttr . . . . . X",
    ". / . . a/ . . E",
    ". . . . . . . .",
    "X . . . Dbr . . X",
    ". . . . X . . ."),
```
</details>

<details><summary><b>#111 — 2W_Sleep-Glass_A62_Route_Ring_111</b> &nbsp;·&nbsp; Tier <b>A (62/100)</b> &nbsp;·&nbsp; <code>Route</code> &nbsp;·&nbsp; <code>Ring 8x8</code></summary>

- **Asset Path**: `Assets/Levels/MyPuzzles/Bank/2_Intersections/Sleepers_x_GlassWedge/2W_Sleep-Glass_A62_Route_Ring_111.asset`
- **Score Breakdown**: Trace `16.8` + Mechanics `13.6` + Decision `31.6` = **`62/100`**
- **Solution**: **Par `7`** — turn `(5,5), (5,6), (6,5), (6,6)` → Targets `(6,0)` (`128` arrangements)

```text
. . . . . . . .
. . . . . . . .
. . . . . . . .
. . . _ _ . . .
. . . _ _ . . .
. . . . . \ Dbr .
X a/ . . . a\ Tbr .
. . . . . E . .
```

```csharp
new StoryStarterPanel("B111", "Sleepers × GlassWedge (Cross-Chord Bridge)", StoryPanelKind.Route,
    "[2W_Sleep-Glass | Tier A 62/100] Wing: Sleepers × GlassWedge (Cross-Chord Bridge) | Shape: Ring 8x8 | Par: 7 (turn (5,5),(5,6),(6,5),(6,6)) -> (6,0) | Steps: 12 (rev 3)", false,
    ". . . . . . . .",
    ". . . . . . . .",
    ". . . . . . . .",
    ". . . _ _ . . .",
    ". . . _ _ . . .",
    ". . . . . \\ Dbr .",
    "X a/ . . . a\\ Tbr .",
    ". . . . . E . ."),
```
</details>

---

## Relay × Clockwork × GlassWedge (3-Way Confluence) (`3W_Relay-Clock-Glass` — 3 Puzzles)

- **Folder**: `Assets/Levels/MyPuzzles/Bank/3_Confluences/Relay_x_Clockwork_x_GlassWedge/` &nbsp;|&nbsp; **Panel Studio Search**: `3W_Relay-Clock-Glass` &nbsp;|&nbsp; **Recommended Gate**: `Relay + Clockwork + GlassWedge`

| ID | Asset Name | Tier / Score | Kind | Shape & Size | Par / Exits | Steps (Rev) | Key Mechanics |
| :---: | :--- | :---: | :---: | :--- | :--- | :---: | :--- |
| `131` | `3W_Relay-Clock-Glass_S95_Branch_TShape_131` | **S (`95`)** | `Branch` | `TShape` `8x8` | **Branch** (`4` @ `5/3/4/6t`) | `24` (`9`) | CW-Rotator, Teleporter, Directional, Triangle, SelfCrossing, NonConvex-TShape, Rotated-180deg, InnerCourtyardEdge, 4-WayBranch |
| `007` | `3W_Relay-Clock-Glass_S82_Branch_Notch_007` | **S (`82`)** | `Branch` | `Notch` `7x7` | **Branch** (`4` @ `3/4/3/4t`) | `16` (`7`) | CW-Rotator, Teleporter, Directional, Triangle, SelfCrossing, NonConvex-Notch, InnerCourtyardEdge, 4-WayBranch |
| `052` | `3W_Relay-Clock-Glass_S80_Branch_UShape_052` | **S (`80`)** | `Branch` | `UShape` `8x8` | **Branch** (`4` @ `2/6/5/4t`) | `20` (`8`) | CCW-Rotator, Teleporter, Directional, Triangle, SelfCrossing, NonConvex-UShape, Rotated-270deg, InnerCourtyardEdge, 4-WayBranch |

<details><summary><b>#131 — 3W_Relay-Clock-Glass_S95_Branch_TShape_131</b> &nbsp;·&nbsp; Tier <b>S (95/100)</b> &nbsp;·&nbsp; <code>Branch</code> &nbsp;·&nbsp; <code>TShape 8x8</code></summary>

- **Asset Path**: `Assets/Levels/MyPuzzles/Bank/3_Confluences/Relay_x_Clockwork_x_GlassWedge/3W_Relay-Clock-Glass_S95_Branch_TShape_131.asset`
- **Score Breakdown**: Trace `27.6` + Mechanics `35` + Decision `32.5` = **`95/100`**
- **Branch Targets**: `(0,4), (3,2), (5,0), (7,6)` (min taps per branch: `5 / 3 / 4 / 6`, `128` arrangements)

```text
_ _ . . X . _ _
_ _ E / . . _ _
_ _ . . . . _ _
_ _ X Dbl R . _ _
. . . . t0 t0 . .
X . . Ttl R . t1 .
. . . . . t1 Tbl .
. . . . . . X .
```

```csharp
new StoryStarterPanel("B131", "Relay × Clockwork × GlassWedge (3-Way Confluence)", StoryPanelKind.Branch,
    "[3W_Relay-Clock-Glass | Tier S 95/100] Wing: Relay × Clockwork × GlassWedge (3-Way Confluence) | Shape: TShape 8x8 | Branch (4 exits @ 5/3/4/6t) -> (0,4),(3,2),(5,0),(7,6) | Steps: 24 (rev 9)", false,
    "_ _ . . X . _ _",
    "_ _ E / . . _ _",
    "_ _ . . . . _ _",
    "_ _ X Dbl R . _ _",
    ". . . . t0 t0 . .",
    "X . . Ttl R . t1 .",
    ". . . . . t1 Tbl .",
    ". . . . . . X ."),
```
</details>

<details><summary><b>#007 — 3W_Relay-Clock-Glass_S82_Branch_Notch_007</b> &nbsp;·&nbsp; Tier <b>S (82/100)</b> &nbsp;·&nbsp; <code>Branch</code> &nbsp;·&nbsp; <code>Notch 7x7</code></summary>

- **Asset Path**: `Assets/Levels/MyPuzzles/Bank/3_Confluences/Relay_x_Clockwork_x_GlassWedge/3W_Relay-Clock-Glass_S82_Branch_Notch_007.asset`
- **Score Breakdown**: Trace `22.4` + Mechanics `28.2` + Decision `31.8` = **`82/100`**
- **Branch Targets**: `(0,1), (2,3), (4,0), (6,5)` (min taps per branch: `3 / 4 / 3 / 4`, `256` arrangements)

```text
. X . _ _ _ _
. . . _ _ _ _
. . . X . . .
. . . Tbl R t1 .
X Dbl / . . . .
. t1 Dtl / . . .
. . E . . X .
```

```csharp
new StoryStarterPanel("B007", "Relay × Clockwork × GlassWedge (3-Way Confluence)", StoryPanelKind.Branch,
    "[3W_Relay-Clock-Glass | Tier S 82/100] Wing: Relay × Clockwork × GlassWedge (3-Way Confluence) | Shape: Notch 7x7 | Branch (4 exits @ 3/4/3/4t) -> (0,1),(2,3),(4,0),(6,5) | Steps: 16 (rev 7)", false,
    ". X . _ _ _ _",
    ". . . _ _ _ _",
    ". . . X . . .",
    ". . . Tbl R t1 .",
    "X Dbl / . . . .",
    ". t1 Dtl / . . .",
    ". . E . . X ."),
```
</details>

<details><summary><b>#052 — 3W_Relay-Clock-Glass_S80_Branch_UShape_052</b> &nbsp;·&nbsp; Tier <b>S (80/100)</b> &nbsp;·&nbsp; <code>Branch</code> &nbsp;·&nbsp; <code>UShape 8x8</code></summary>

- **Asset Path**: `Assets/Levels/MyPuzzles/Bank/3_Confluences/Relay_x_Clockwork_x_GlassWedge/3W_Relay-Clock-Glass_S80_Branch_UShape_052.asset`
- **Score Breakdown**: Trace `25` + Mechanics `23.4` + Decision `32` = **`80/100`**
- **Branch Targets**: `(1,0), (4,4), (4,7), (7,6)` (min taps per branch: `2 / 6 / 5 / 4`, `64` arrangements)

```text
. . . . . . . .
X Dbr . . . . t0 .
. E . . \ . . .
_ _ _ _ . . . .
_ _ _ _ X . \ X
. . . . . . . .
. . t0 . . r Ttl .
. . . . . . X .
```

```csharp
new StoryStarterPanel("B052", "Relay × Clockwork × GlassWedge (3-Way Confluence)", StoryPanelKind.Branch,
    "[3W_Relay-Clock-Glass | Tier S 80/100] Wing: Relay × Clockwork × GlassWedge (3-Way Confluence) | Shape: UShape 8x8 | Branch (4 exits @ 2/6/5/4t) -> (1,0),(4,4),(4,7),(7,6) | Steps: 20 (rev 8)", false,
    ". . . . . . . .",
    "X Dbr . . . . t0 .",
    ". E . . \\ . . .",
    "_ _ _ _ . . . .",
    "_ _ _ _ X . \\ X",
    ". . . . . . . .",
    ". . t0 . . r Ttl .",
    ". . . . . . X ."),
```
</details>

---

## Clockwork × Prism × GlassWedge (3-Way Confluence) (`3W_Clock-Prism-Glass` — 9 Puzzles)

- **Folder**: `Assets/Levels/MyPuzzles/Bank/3_Confluences/Clockwork_x_Prism_x_GlassWedge/` &nbsp;|&nbsp; **Panel Studio Search**: `3W_Clock-Prism-Glass` &nbsp;|&nbsp; **Recommended Gate**: `Clockwork + Prism + GlassWedge`

| ID | Asset Name | Tier / Score | Kind | Shape & Size | Par / Exits | Steps (Rev) | Key Mechanics |
| :---: | :--- | :---: | :---: | :--- | :--- | :---: | :--- |
| `121` | `3W_Clock-Prism-Glass_S100_Route_HShape_121` | **S (`100`)** | `Route` | `HShape` `8x8` | **Par 7** (`2` exit) | `27` (`11`) | DualTarget-Splitter, CW-Rotator, Directional, Triangle, SelfCrossing, NonConvex-HShape, Rotated-90deg, UniqueOptimal |
| `129` | `3W_Clock-Prism-Glass_S99_Route_Notch_129` | **S (`99`)** | `Route` | `Notch` `8x8` | **Par 7** (`2` exit) | `42` (`23`) | DualTarget-Splitter, CW-Rotator, Directional, Triangle, SelfCrossing, NonConvex-Notch, Rotated-90deg, InnerCourtyardEdge, UniqueOptimal |
| `106` | `3W_Clock-Prism-Glass_S93_Route_LShape_106` | **S (`93`)** | `Route` | `LShape` `9x9` | **Par 6** (`2` exit) | `30` (`5`) | DualTarget-Splitter, CCW-Rotator, Triangle, SelfCrossing, NonConvex-LShape, Rotated-180deg, UniqueOptimal |
| `050` | `3W_Clock-Prism-Glass_S90_Route_Cross_050` | **S (`90`)** | `Route` | `Cross` `9x9` | **Par 9** (`2` exit) | `26` (`3`) | DualTarget-Splitter, CCW-Rotator, Triangle, SelfCrossing, NonConvex-Cross, InnerCourtyardEdge, UniqueOptimal |
| `017` | `3W_Clock-Prism-Glass_S89_Route_LShape_017` | **S (`89`)** | `Route` | `LShape` `9x9` | **Par 4** (`2` exit) | `28` (`6`) | DualTarget-Splitter, CCW-Rotator, Triangle, SelfCrossing, NonConvex-LShape, Rotated-270deg, InnerCourtyardEdge, UniqueOptimal |
| `012` | `3W_Clock-Prism-Glass_S85_Route_UShape_012` | **S (`85`)** | `Route` | `UShape` `8x8` | **Par 6** (`2` exit) | `16` (`3`) | DualTarget-Splitter, CCW-Rotator, Triangle, SelfCrossing, NonConvex-UShape, Rotated-270deg, InnerCourtyardEdge, UniqueOptimal |
| `053` | `3W_Clock-Prism-Glass_A67_Predict_LShape_053` | **A (`67`)** | `Predict` | `LShape` `8x8` | 2 exit(s): `(3,4),(6,0)` | `10` (`1`) | Splitter, CCW-Rotator, Triangle, SelfCrossing, NonConvex-LShape, Rotated-270deg, InnerCourtyardEdge |
| `135` | `3W_Clock-Prism-Glass_A66_Predict_Square_135` | **A (`66`)** | `Predict` | `Square` `7x7` | 2 exit(s): `(4,6),(6,5)` | `21` (`2`) | Splitter, CCW-Rotator, Directional, SelfCrossing |
| `063` | `3W_Clock-Prism-Glass_A64_Predict_Cross_063` | **A (`64`)** | `Predict` | `Cross` `8x8` | 2 exit(s): `(1,2),(2,1)` | `19` (`2`) | Splitter, CCW-Rotator, Directional, SelfCrossing, NonConvex-Cross, InnerCourtyardEdge |

<details><summary><b>#121 — 3W_Clock-Prism-Glass_S100_Route_HShape_121</b> &nbsp;·&nbsp; Tier <b>S (100/100)</b> &nbsp;·&nbsp; <code>Route</code> &nbsp;·&nbsp; <code>HShape 8x8</code></summary>

- **Asset Path**: `Assets/Levels/MyPuzzles/Bank/3_Confluences/Clockwork_x_Prism_x_GlassWedge/3W_Clock-Prism-Glass_S100_Route_HShape_121.asset`
- **Score Breakdown**: Trace `29.6` + Mechanics `35` + Decision `35` = **`100/100`**
- **Solution**: **Par `7`** — turn `(1,1), (1,3), (2,2), (2,5)` → Targets `(0,1), (6,0)` (`16384` arrangements)

```text
. X . . . E . .
. Dtl Sv Tbl . . . .
. . / . . \ . .
_ _ . R . . _ _
_ _ . . . . _ _
. . Dbl . . . . .
X . . Tbl Dtl Dtr . .
. . . . . . . .
```

```csharp
new StoryStarterPanel("B121", "Clockwork × Prism × GlassWedge (3-Way Confluence)", StoryPanelKind.Route,
    "[3W_Clock-Prism-Glass | Tier S 100/100] Wing: Clockwork × Prism × GlassWedge (3-Way Confluence) | Shape: HShape 8x8 | Par: 7 (turn (1,1),(1,3),(2,2),(2,5)) -> (0,1),(6,0) | Steps: 27 (rev 11)", false,
    ". X . . . E . .",
    ". Dtl Sv Tbl . . . .",
    ". . / . . \\ . .",
    "_ _ . R . . _ _",
    "_ _ . . . . _ _",
    ". . Dbl . . . . .",
    "X . . Tbl Dtl Dtr . .",
    ". . . . . . . ."),
```
</details>

<details><summary><b>#129 — 3W_Clock-Prism-Glass_S99_Route_Notch_129</b> &nbsp;·&nbsp; Tier <b>S (99/100)</b> &nbsp;·&nbsp; <code>Route</code> &nbsp;·&nbsp; <code>Notch 8x8</code></summary>

- **Asset Path**: `Assets/Levels/MyPuzzles/Bank/3_Confluences/Clockwork_x_Prism_x_GlassWedge/3W_Clock-Prism-Glass_S99_Route_Notch_129.asset`
- **Score Breakdown**: Trace `30` + Mechanics `35` + Decision `34.2` = **`99/100`**
- **Solution**: **Par `7`** — turn `(1,2), (1,5), (2,1), (2,6), (3,5), (4,1)` → Targets `(3,0), (3,6)` (`2048` arrangements)

```text
. . . . E . . .
. . / . . Ttr . .
. Tbr . . S^ . Dtl .
X . R R . / X .
. / / . . . _ _
. . . . R . _ _
. . \ R . . _ _
. . . . . . _ _
```

```csharp
new StoryStarterPanel("B129", "Clockwork × Prism × GlassWedge (3-Way Confluence)", StoryPanelKind.Route,
    "[3W_Clock-Prism-Glass | Tier S 99/100] Wing: Clockwork × Prism × GlassWedge (3-Way Confluence) | Shape: Notch 8x8 | Par: 7 (turn (1,2),(1,5),(2,1),(2,6),(3,5),(4,1)) -> (3,0),(3,6) | Steps: 42 (rev 23)", false,
    ". . . . E . . .",
    ". . / . . Ttr . .",
    ". Tbr . . S^ . Dtl .",
    "X . R R . / X .",
    ". / / . . . _ _",
    ". . . . R . _ _",
    ". . \\ R . . _ _",
    ". . . . . . _ _"),
```
</details>

<details><summary><b>#106 — 3W_Clock-Prism-Glass_S93_Route_LShape_106</b> &nbsp;·&nbsp; Tier <b>S (93/100)</b> &nbsp;·&nbsp; <code>Route</code> &nbsp;·&nbsp; <code>LShape 9x9</code></summary>

- **Asset Path**: `Assets/Levels/MyPuzzles/Bank/3_Confluences/Clockwork_x_Prism_x_GlassWedge/3W_Clock-Prism-Glass_S93_Route_LShape_106.asset`
- **Score Breakdown**: Trace `30` + Mechanics `31` + Decision `31.6` = **`93/100`**
- **Solution**: **Par `6`** — turn `(6,6), (7,5), (7,7)` → Targets `(0,5), (0,7)` (`128` arrangements)

```text
. . . . . X . X .
. . r . . . . r .
. . . r . . . r .
E . . . . . \ . .
. . . . . . . . .
_ _ _ _ . . . . .
_ _ _ _ . . Ttr S< .
_ _ _ _ . Ttl . Tbl .
_ _ _ _ . . . . .
```

```csharp
new StoryStarterPanel("B106", "Clockwork × Prism × GlassWedge (3-Way Confluence)", StoryPanelKind.Route,
    "[3W_Clock-Prism-Glass | Tier S 93/100] Wing: Clockwork × Prism × GlassWedge (3-Way Confluence) | Shape: LShape 9x9 | Par: 6 (turn (6,6),(7,5),(7,7)) -> (0,5),(0,7) | Steps: 30 (rev 5)", false,
    ". . . . . X . X .",
    ". . r . . . . r .",
    ". . . r . . . r .",
    "E . . . . . \\ . .",
    ". . . . . . . . .",
    "_ _ _ _ . . . . .",
    "_ _ _ _ . . Ttr S< .",
    "_ _ _ _ . Ttl . Tbl .",
    "_ _ _ _ . . . . ."),
```
</details>

<details><summary><b>#050 — 3W_Clock-Prism-Glass_S90_Route_Cross_050</b> &nbsp;·&nbsp; Tier <b>S (90/100)</b> &nbsp;·&nbsp; <code>Route</code> &nbsp;·&nbsp; <code>Cross 9x9</code></summary>

- **Asset Path**: `Assets/Levels/MyPuzzles/Bank/3_Confluences/Clockwork_x_Prism_x_GlassWedge/3W_Clock-Prism-Glass_S90_Route_Cross_050.asset`
- **Score Breakdown**: Trace `25.9` + Mechanics `31.6` + Decision `32.2` = **`90/100`**
- **Solution**: **Par `9`** — turn `(2,6), (6,3), (6,6)` → Targets `(2,1), (3,8)` (`256` arrangements)

```text
_ _ . . . E . _ _
_ _ . . r . . _ _
. X . . . . Tbl . .
. . . \ . . r . X
. / . . . . . R .
. . . . . . . . .
. . . Ttl . S^ Tbl . .
_ _ . . . . . _ _
_ _ . . . . . _ _
```

```csharp
new StoryStarterPanel("B050", "Clockwork × Prism × GlassWedge (3-Way Confluence)", StoryPanelKind.Route,
    "[3W_Clock-Prism-Glass | Tier S 90/100] Wing: Clockwork × Prism × GlassWedge (3-Way Confluence) | Shape: Cross 9x9 | Par: 9 (turn (2,6),(6,3),(6,6)) -> (2,1),(3,8) | Steps: 26 (rev 3)", false,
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
</details>

<details><summary><b>#017 — 3W_Clock-Prism-Glass_S89_Route_LShape_017</b> &nbsp;·&nbsp; Tier <b>S (89/100)</b> &nbsp;·&nbsp; <code>Route</code> &nbsp;·&nbsp; <code>LShape 9x9</code></summary>

- **Asset Path**: `Assets/Levels/MyPuzzles/Bank/3_Confluences/Clockwork_x_Prism_x_GlassWedge/3W_Clock-Prism-Glass_S89_Route_LShape_017.asset`
- **Score Breakdown**: Trace `30` + Mechanics `35` + Decision `23.9` = **`89/100`**
- **Solution**: **Par `4`** — turn `(2,7), (7,2), (7,7)` → Targets `(2,4), (4,2)` (`64` arrangements)

```text
_ _ _ _ . . . . .
_ _ _ _ . . . . .
_ _ _ _ X . . Ttl .
_ _ _ _ . . . . .
. . X . . . . . .
. . r . \ . . r .
E . S< . . . . . .
. . \ . . . . Ttr .
. . . . . . . . .
```

```csharp
new StoryStarterPanel("B017", "Clockwork × Prism × GlassWedge (3-Way Confluence)", StoryPanelKind.Route,
    "[3W_Clock-Prism-Glass | Tier S 89/100] Wing: Clockwork × Prism × GlassWedge (3-Way Confluence) | Shape: LShape 9x9 | Par: 4 (turn (2,7),(7,2),(7,7)) -> (2,4),(4,2) | Steps: 28 (rev 6)", false,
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
</details>

<details><summary><b>#012 — 3W_Clock-Prism-Glass_S85_Route_UShape_012</b> &nbsp;·&nbsp; Tier <b>S (85/100)</b> &nbsp;·&nbsp; <code>Route</code> &nbsp;·&nbsp; <code>UShape 8x8</code></summary>

- **Asset Path**: `Assets/Levels/MyPuzzles/Bank/3_Confluences/Clockwork_x_Prism_x_GlassWedge/3W_Clock-Prism-Glass_S85_Route_UShape_012.asset`
- **Score Breakdown**: Trace `19.4` + Mechanics `35` + Decision `30.9` = **`85/100`**
- **Solution**: **Par `6`** — turn `(1,3), (1,5), (2,4), (5,5)` → Targets `(2,3), (5,3)` (`64` arrangements)

```text
. . . . E . . .
. . . Tbl r Tbl . .
. . . X \ S^ . .
_ _ _ _ . . . .
_ _ _ _ . . . .
. . . X . \ . .
. . . . . . . .
. . . . . . . .
```

```csharp
new StoryStarterPanel("B012", "Clockwork × Prism × GlassWedge (3-Way Confluence)", StoryPanelKind.Route,
    "[3W_Clock-Prism-Glass | Tier S 85/100] Wing: Clockwork × Prism × GlassWedge (3-Way Confluence) | Shape: UShape 8x8 | Par: 6 (turn (1,3),(1,5),(2,4),(5,5)) -> (2,3),(5,3) | Steps: 16 (rev 3)", false,
    ". . . . E . . .",
    ". . . Tbl r Tbl . .",
    ". . . X \\ S^ . .",
    "_ _ _ _ . . . .",
    "_ _ _ _ . . . .",
    ". . . X . \\ . .",
    ". . . . . . . .",
    ". . . . . . . ."),
```
</details>

<details><summary><b>#053 — 3W_Clock-Prism-Glass_A67_Predict_LShape_053</b> &nbsp;·&nbsp; Tier <b>A (67/100)</b> &nbsp;·&nbsp; <code>Predict</code> &nbsp;·&nbsp; <code>LShape 8x8</code></summary>

- **Asset Path**: `Assets/Levels/MyPuzzles/Bank/3_Confluences/Clockwork_x_Prism_x_GlassWedge/3W_Clock-Prism-Glass_A67_Predict_LShape_053.asset`
- **Score Breakdown**: Trace `9.5` + Mechanics `29.2` + Decision `27.9` = **`67/100`**
- **Simulated Exits**: `(3,4), (6,0)` (`10` steps, `1` revisited cells)

```text
_ _ _ _ . . . .
_ _ _ _ . . r .
_ _ _ _ . . . .
_ _ _ _ . . . .
. . . . r . Ttl .
. . . / S< . r .
. r . . Tbl . . .
. . . E . . . .
```

```csharp
new StoryStarterPanel("B053", "Clockwork × Prism × GlassWedge (3-Way Confluence)", StoryPanelKind.Predict,
    "[3W_Clock-Prism-Glass | Tier A 67/100] Wing: Clockwork × Prism × GlassWedge (3-Way Confluence) | Shape: LShape 8x8 | Exits: (3,4),(6,0) | Steps: 10 (rev 1)", false,
    "_ _ _ _ . . . .",
    "_ _ _ _ . . r .",
    "_ _ _ _ . . . .",
    "_ _ _ _ . . . .",
    ". . . . r . Ttl .",
    ". . . / S< . r .",
    ". r . . Tbl . . .",
    ". . . E . . . ."),
```
</details>

<details><summary><b>#135 — 3W_Clock-Prism-Glass_A66_Predict_Square_135</b> &nbsp;·&nbsp; Tier <b>A (66/100)</b> &nbsp;·&nbsp; <code>Predict</code> &nbsp;·&nbsp; <code>Square 7x7</code></summary>

- **Asset Path**: `Assets/Levels/MyPuzzles/Bank/3_Confluences/Clockwork_x_Prism_x_GlassWedge/3W_Clock-Prism-Glass_A66_Predict_Square_135.asset`
- **Score Breakdown**: Trace `19.6` + Mechanics `22.2` + Decision `24.6` = **`66/100`**
- **Simulated Exits**: `(4,6), (6,5)` (`21` steps, `2` revisited cells)

```text
. . . E . . .
. \ . . . / .
. . . . . . .
. . . . . r .
. Dbl . S^ . \ .
. . . \ / r .
. . . . . . .
```

```csharp
new StoryStarterPanel("B135", "Clockwork × Prism × GlassWedge (3-Way Confluence)", StoryPanelKind.Predict,
    "[3W_Clock-Prism-Glass | Tier A 66/100] Wing: Clockwork × Prism × GlassWedge (3-Way Confluence) | Shape: Square 7x7 | Exits: (4,6),(6,5) | Steps: 21 (rev 2)", false,
    ". . . E . . .",
    ". \\ . . . / .",
    ". . . . . . .",
    ". . . . . r .",
    ". Dbl . S^ . \\ .",
    ". . . \\ / r .",
    ". . . . . . ."),
```
</details>

<details><summary><b>#063 — 3W_Clock-Prism-Glass_A64_Predict_Cross_063</b> &nbsp;·&nbsp; Tier <b>A (64/100)</b> &nbsp;·&nbsp; <code>Predict</code> &nbsp;·&nbsp; <code>Cross 8x8</code></summary>

- **Asset Path**: `Assets/Levels/MyPuzzles/Bank/3_Confluences/Clockwork_x_Prism_x_GlassWedge/3W_Clock-Prism-Glass_A64_Predict_Cross_063.asset`
- **Score Breakdown**: Trace `18.4` + Mechanics `24.7` + Decision `20.5` = **`64/100`**
- **Simulated Exits**: `(1,2), (2,1)` (`19` steps, `2` revisited cells)

```text
_ _ . . E . _ _
_ _ . . . . _ _
. . . . . / . .
. . . . . . Dbl .
. . r . . . . .
. . Dbl . S^ / . .
_ _ . . . . _ _
_ _ . . . . _ _
```

```csharp
new StoryStarterPanel("B063", "Clockwork × Prism × GlassWedge (3-Way Confluence)", StoryPanelKind.Predict,
    "[3W_Clock-Prism-Glass | Tier A 64/100] Wing: Clockwork × Prism × GlassWedge (3-Way Confluence) | Shape: Cross 8x8 | Exits: (1,2),(2,1) | Steps: 19 (rev 2)", false,
    "_ _ . . E . _ _",
    "_ _ . . . . _ _",
    ". . . . . / . .",
    ". . . . . . Dbl .",
    ". . r . . . . .",
    ". . Dbl . S^ / . .",
    "_ _ . . . . _ _",
    "_ _ . . . . _ _"),
```
</details>

---

## Clockwork × Sleepers × GlassWedge (3-Way Confluence) (`3W_Clock-Sleep-Glass` — 20 Puzzles)

- **Folder**: `Assets/Levels/MyPuzzles/Bank/3_Confluences/Clockwork_x_Sleepers_x_GlassWedge/` &nbsp;|&nbsp; **Panel Studio Search**: `3W_Clock-Sleep-Glass` &nbsp;|&nbsp; **Recommended Gate**: `Clockwork + Sleepers + GlassWedge`

| ID | Asset Name | Tier / Score | Kind | Shape & Size | Par / Exits | Steps (Rev) | Key Mechanics |
| :---: | :--- | :---: | :---: | :--- | :--- | :---: | :--- |
| `065` | `3W_Clock-Sleep-Glass_S100_Branch_Notch_065` | **S (`100`)** | `Branch` | `Notch` `8x8` | **Branch** (`4` @ `4/5/6/4t`) | `29` (`12`) | CW-Rotator, SleeperWakeup, Directional, Triangle, SelfCrossing, NonConvex-Notch, Rotated-180deg, InnerCourtyardEdge, 4-WayBranch |
| `033` | `3W_Clock-Sleep-Glass_S98_Branch_Cross_033` | **S (`98`)** | `Branch` | `Cross` `8x8` | **Branch** (`4` @ `7/9/10/8t`) | `26` (`10`) | CW-Rotator, SleeperWakeup, Directional, Triangle, SelfCrossing, NonConvex-Cross, InnerCourtyardEdge, 4-WayBranch |
| `122` | `3W_Clock-Sleep-Glass_S98_Branch_Ring_122` | **S (`98`)** | `Branch` | `Ring` `8x8` | **Branch** (`4` @ `4/4/4/5t`) | `30` (`14`) | CW-Rotator, SleeperWakeup, Directional, Triangle, SelfCrossing, NonConvex-Ring, InnerCourtyardEdge, 4-WayBranch |
| `130` | `3W_Clock-Sleep-Glass_S98_Route_Ring_130` | **S (`98`)** | `Route` | `Ring` `9x9` | **Par 6** (`1` exit) | `28` (`10`) | DualRotator-CW+CCW, SleeperWakeup, Directional, Triangle, SelfCrossing, NonConvex-Ring, UniqueOptimal |
| `089` | `3W_Clock-Sleep-Glass_S97_Branch_Notch_089` | **S (`97`)** | `Branch` | `Notch` `8x8` | **Branch** (`4` @ `3/4/6/3t`) | `30` (`18`) | CCW-Rotator, SleeperWakeup, Directional, Triangle, SelfCrossing, NonConvex-Notch, Rotated-180deg, InnerCourtyardEdge, 4-WayBranch |
| `025` | `3W_Clock-Sleep-Glass_S95_Route_Notch_025` | **S (`95`)** | `Route` | `Notch` `9x9` | **Par 5** (`1` exit) | `38` (`19`) | CW-Rotator, SleeperWakeup, Directional, Triangle, SelfCrossing, NonConvex-Notch, Rotated-180deg, UniqueOptimal |
| `057` | `3W_Clock-Sleep-Glass_S95_Branch_Ring_057` | **S (`95`)** | `Branch` | `Ring` `9x9` | **Branch** (`4` @ `5/4/6/5t`) | `33` (`8`) | CW-Rotator, SleeperWakeup, Directional, Triangle, SelfCrossing, NonConvex-Ring, InnerCourtyardEdge, 4-WayBranch |
| `113` | `3W_Clock-Sleep-Glass_S95_Branch_Notch_113` | **S (`95`)** | `Branch` | `Notch` `9x9` | **Branch** (`4` @ `5/7/6/4t`) | `28` (`13`) | CW-Rotator, SleeperWakeup, Directional, Triangle, SelfCrossing, NonConvex-Notch, Rotated-180deg, InnerCourtyardEdge, 4-WayBranch |
| `082` | `3W_Clock-Sleep-Glass_S91_Branch_Cross_082` | **S (`91`)** | `Branch` | `Cross` `8x8` | **Branch** (`4` @ `6/5/6/7t`) | `19` (`6`) | CCW-Rotator, SleeperWakeup, Directional, Triangle, SelfCrossing, NonConvex-Cross, 4-WayBranch |
| `107` | `3W_Clock-Sleep-Glass_S90_Branch_HShape_107` | **S (`90`)** | `Branch` | `HShape` `9x9` | **Branch** (`4` @ `7/6/5/4t`) | `14` (`5`) | CCW-Rotator, SleeperWakeup, Directional, Triangle, SelfCrossing, NonConvex-HShape, Rotated-90deg, InnerCourtyardEdge, 4-WayBranch |
| `075` | `3W_Clock-Sleep-Glass_S88_Branch_LShape_075` | **S (`88`)** | `Branch` | `LShape` `9x9` | **Branch** (`4` @ `4/5/4/4t`) | `22` (`8`) | CW-Rotator, SleeperWakeup, Directional, Triangle, SelfCrossing, NonConvex-LShape, InnerCourtyardEdge, 4-WayBranch |
| `060` | `3W_Clock-Sleep-Glass_S87_Route_LShape_060` | **S (`87`)** | `Route` | `LShape` `9x9` | **Par 7** (`1` exit) | `15` (`4`) | DualRotator-CW+CCW, Triangle, SelfCrossing, NonConvex-LShape, Rotated-90deg |
| `076` | `3W_Clock-Sleep-Glass_S87_Route_Ring_076` | **S (`87`)** | `Route` | `Ring` `8x8` | **Par 5** (`1` exit) | `34` (`18`) | CW-Rotator, SleeperPass, Directional, Triangle, SelfCrossing, NonConvex-Ring, UniqueOptimal |
| `100` | `3W_Clock-Sleep-Glass_S87_Branch_TShape_100` | **S (`87`)** | `Branch` | `TShape` `8x8` | **Branch** (`4` @ `4/4/5/3t`) | `15` (`5`) | CCW-Rotator, SleeperWakeup, Directional, Triangle, SelfCrossing, NonConvex-TShape, Rotated-180deg, InnerCourtyardEdge, 4-WayBranch |
| `124` | `3W_Clock-Sleep-Glass_S87_Route_TShape_124` | **S (`87`)** | `Route` | `TShape` `9x9` | **Par 5** (`1` exit) | `17` (`5`) | DualRotator-CW+CCW, SleeperWakeup, Directional, Triangle, SelfCrossing, NonConvex-TShape, Rotated-180deg, InnerCourtyardEdge, UniqueOptimal |
| `108` | `3W_Clock-Sleep-Glass_S85_Route_Cross_108` | **S (`85`)** | `Route` | `Cross` `9x9` | **Par 5** (`1` exit) | `19` (`5`) | DualRotator-CW+CCW, Triangle, SelfCrossing, NonConvex-Cross |
| `013` | `3W_Clock-Sleep-Glass_S84_Route_TShape_013` | **S (`84`)** | `Route` | `TShape` `8x8` | **Par 5** (`1` exit) | `27` (`7`) | CCW-Rotator, SleeperPass, Triangle, SelfCrossing, NonConvex-TShape, Rotated-180deg, UniqueOptimal |
| `051` | `3W_Clock-Sleep-Glass_S84_Route_HShape_051` | **S (`84`)** | `Route` | `HShape` `8x8` | **Par 7** (`1` exit) | `21` (`6`) | CCW-Rotator, SleeperWakeup, Directional, Triangle, SelfCrossing, NonConvex-HShape, Rotated-90deg, UniqueOptimal |
| `092` | `3W_Clock-Sleep-Glass_S81_Route_HShape_092` | **S (`81`)** | `Route` | `HShape` `8x8` | **Par 6** (`1` exit) | `16` (`3`) | DualRotator-CW+CCW, SleeperWakeup, Triangle, SelfCrossing, NonConvex-HShape, UniqueOptimal |
| `021` | `3W_Clock-Sleep-Glass_A67_Branch_Notch_021` | **A (`67`)** | `Branch` | `Notch` `7x7` | **Branch** (`4` @ `3/3/3/4t`) | `13` (`4`) | SleeperWakeup, Directional, Triangle, SelfCrossing, NonConvex-Notch, Rotated-90deg, InnerCourtyardEdge, 4-WayBranch |

<details><summary><b>#065 — 3W_Clock-Sleep-Glass_S100_Branch_Notch_065</b> &nbsp;·&nbsp; Tier <b>S (100/100)</b> &nbsp;·&nbsp; <code>Branch</code> &nbsp;·&nbsp; <code>Notch 8x8</code></summary>

- **Asset Path**: `Assets/Levels/MyPuzzles/Bank/3_Confluences/Clockwork_x_Sleepers_x_GlassWedge/3W_Clock-Sleep-Glass_S100_Branch_Notch_065.asset`
- **Score Breakdown**: Trace `30` + Mechanics `35` + Decision `34.5` = **`100/100`**
- **Branch Targets**: `(3,7), (5,3), (5,7), (7,5)` (min taps per branch: `4 / 5 / 6 / 4`, `2048` arrangements)

```text
. . . . . . . .
. . . . . . . .
. \ . . Dbr a\ . E
. Ttl . . . . . X
. \ . . . R . .
. . . X Tbl Tbl . X
_ _ _ _ . . . .
_ _ _ _ . X . .
```

```csharp
new StoryStarterPanel("B065", "Clockwork × Sleepers × GlassWedge (3-Way Confluence)", StoryPanelKind.Branch,
    "[3W_Clock-Sleep-Glass | Tier S 100/100] Wing: Clockwork × Sleepers × GlassWedge (3-Way Confluence) | Shape: Notch 8x8 | Branch (4 exits @ 4/5/6/4t) -> (3,7),(5,3),(5,7),(7,5) | Steps: 29 (rev 12)", false,
    ". . . . . . . .",
    ". . . . . . . .",
    ". \\ . . Dbr a\\ . E",
    ". Ttl . . . . . X",
    ". \\ . . . R . .",
    ". . . X Tbl Tbl . X",
    "_ _ _ _ . . . .",
    "_ _ _ _ . X . ."),
```
</details>

<details><summary><b>#033 — 3W_Clock-Sleep-Glass_S98_Branch_Cross_033</b> &nbsp;·&nbsp; Tier <b>S (98/100)</b> &nbsp;·&nbsp; <code>Branch</code> &nbsp;·&nbsp; <code>Cross 8x8</code></summary>

- **Asset Path**: `Assets/Levels/MyPuzzles/Bank/3_Confluences/Clockwork_x_Sleepers_x_GlassWedge/3W_Clock-Sleep-Glass_S98_Branch_Cross_033.asset`
- **Score Breakdown**: Trace `28.9` + Mechanics `34.6` + Decision `34.5` = **`98/100`**
- **Branch Targets**: `(2,6), (3,0), (3,7), (6,5)` (min taps per branch: `7 / 9 / 10 / 8`, `2048` arrangements)

```text
_ _ . . . . _ _
_ _ . . . . _ _
. . / / R R X .
X . Ttr . . . . X
. Tbr . R . a/ . E
. . . Dbl . \ . .
_ _ . / . X _ _
_ _ . . . . _ _
```

```csharp
new StoryStarterPanel("B033", "Clockwork × Sleepers × GlassWedge (3-Way Confluence)", StoryPanelKind.Branch,
    "[3W_Clock-Sleep-Glass | Tier S 98/100] Wing: Clockwork × Sleepers × GlassWedge (3-Way Confluence) | Shape: Cross 8x8 | Branch (4 exits @ 7/9/10/8t) -> (2,6),(3,0),(3,7),(6,5) | Steps: 26 (rev 10)", false,
    "_ _ . . . . _ _",
    "_ _ . . . . _ _",
    ". . / / R R X .",
    "X . Ttr . . . . X",
    ". Tbr . R . a/ . E",
    ". . . Dbl . \\ . .",
    "_ _ . / . X _ _",
    "_ _ . . . . _ _"),
```
</details>

<details><summary><b>#122 — 3W_Clock-Sleep-Glass_S98_Branch_Ring_122</b> &nbsp;·&nbsp; Tier <b>S (98/100)</b> &nbsp;·&nbsp; <code>Branch</code> &nbsp;·&nbsp; <code>Ring 8x8</code></summary>

- **Asset Path**: `Assets/Levels/MyPuzzles/Bank/3_Confluences/Clockwork_x_Sleepers_x_GlassWedge/3W_Clock-Sleep-Glass_S98_Branch_Ring_122.asset`
- **Score Breakdown**: Trace `30` + Mechanics `34.6` + Decision `33.5` = **`98/100`**
- **Branch Targets**: `(0,1), (4,2), (6,7), (7,2)` (min taps per branch: `4 / 4 / 4 / 5`, `512` arrangements)

```text
. X . . . . . .
E a/ . . . R \ .
. . Tbr . . . . .
. . . _ _ . Dtr .
. . X _ _ . . .
. . . . . . . .
. . Ttl . . R \ X
. . X . . . . .
```

```csharp
new StoryStarterPanel("B122", "Clockwork × Sleepers × GlassWedge (3-Way Confluence)", StoryPanelKind.Branch,
    "[3W_Clock-Sleep-Glass | Tier S 98/100] Wing: Clockwork × Sleepers × GlassWedge (3-Way Confluence) | Shape: Ring 8x8 | Branch (4 exits @ 4/4/4/5t) -> (0,1),(4,2),(6,7),(7,2) | Steps: 30 (rev 14)", false,
    ". X . . . . . .",
    "E a/ . . . R \\ .",
    ". . Tbr . . . . .",
    ". . . _ _ . Dtr .",
    ". . X _ _ . . .",
    ". . . . . . . .",
    ". . Ttl . . R \\ X",
    ". . X . . . . ."),
```
</details>

<details><summary><b>#130 — 3W_Clock-Sleep-Glass_S98_Route_Ring_130</b> &nbsp;·&nbsp; Tier <b>S (98/100)</b> &nbsp;·&nbsp; <code>Route</code> &nbsp;·&nbsp; <code>Ring 9x9</code></summary>

- **Asset Path**: `Assets/Levels/MyPuzzles/Bank/3_Confluences/Clockwork_x_Sleepers_x_GlassWedge/3W_Clock-Sleep-Glass_S98_Route_Ring_130.asset`
- **Score Breakdown**: Trace `30` + Mechanics `35` + Decision `32.8` = **`98/100`**
- **Solution**: **Par `6`** — turn `(1,1), (1,7), (5,7)` → Targets `(8,1)` (`512` arrangements)

```text
. . . . . . . . .
E a\ . R . . . Dtr .
. . Ttl . . . . . .
. . . _ _ _ . . .
. r . _ _ _ . . .
. . . _ _ _ . Ttr .
. . a/ . . . . . .
. R . . . . . a/ .
. X . . . . . . .
```

```csharp
new StoryStarterPanel("B130", "Clockwork × Sleepers × GlassWedge (3-Way Confluence)", StoryPanelKind.Route,
    "[3W_Clock-Sleep-Glass | Tier S 98/100] Wing: Clockwork × Sleepers × GlassWedge (3-Way Confluence) | Shape: Ring 9x9 | Par: 6 (turn (1,1),(1,7),(5,7)) -> (8,1) | Steps: 28 (rev 10)", false,
    ". . . . . . . . .",
    "E a\\ . R . . . Dtr .",
    ". . Ttl . . . . . .",
    ". . . _ _ _ . . .",
    ". r . _ _ _ . . .",
    ". . . _ _ _ . Ttr .",
    ". . a/ . . . . . .",
    ". R . . . . . a/ .",
    ". X . . . . . . ."),
```
</details>

<details><summary><b>#089 — 3W_Clock-Sleep-Glass_S97_Branch_Notch_089</b> &nbsp;·&nbsp; Tier <b>S (97/100)</b> &nbsp;·&nbsp; <code>Branch</code> &nbsp;·&nbsp; <code>Notch 8x8</code></summary>

- **Asset Path**: `Assets/Levels/MyPuzzles/Bank/3_Confluences/Clockwork_x_Sleepers_x_GlassWedge/3W_Clock-Sleep-Glass_S97_Branch_Notch_089.asset`
- **Score Breakdown**: Trace `30` + Mechanics `33.1` + Decision `34` = **`97/100`**
- **Branch Targets**: `(0,2), (0,6), (5,1), (7,6)` (min taps per branch: `3 / 4 / 6 / 3`, `1024` arrangements)

```text
. . X . . . X .
. . r . . . . .
E a/ . . / . . .
. Tbr a\ . Dbl . Tbl .
. . . . . . . .
. X . . . \ . .
_ _ _ _ . . . .
_ _ _ _ . . X .
```

```csharp
new StoryStarterPanel("B089", "Clockwork × Sleepers × GlassWedge (3-Way Confluence)", StoryPanelKind.Branch,
    "[3W_Clock-Sleep-Glass | Tier S 97/100] Wing: Clockwork × Sleepers × GlassWedge (3-Way Confluence) | Shape: Notch 8x8 | Branch (4 exits @ 3/4/6/3t) -> (0,2),(0,6),(5,1),(7,6) | Steps: 30 (rev 18)", false,
    ". . X . . . X .",
    ". . r . . . . .",
    "E a/ . . / . . .",
    ". Tbr a\\ . Dbl . Tbl .",
    ". . . . . . . .",
    ". X . . . \\ . .",
    "_ _ _ _ . . . .",
    "_ _ _ _ . . X ."),
```
</details>

<details><summary><b>#025 — 3W_Clock-Sleep-Glass_S95_Route_Notch_025</b> &nbsp;·&nbsp; Tier <b>S (95/100)</b> &nbsp;·&nbsp; <code>Route</code> &nbsp;·&nbsp; <code>Notch 9x9</code></summary>

- **Asset Path**: `Assets/Levels/MyPuzzles/Bank/3_Confluences/Clockwork_x_Sleepers_x_GlassWedge/3W_Clock-Sleep-Glass_S95_Route_Notch_025.asset`
- **Score Breakdown**: Trace `30` + Mechanics `35` + Decision `30` = **`95/100`**
- **Solution**: **Par `5`** — turn `(1,2), (2,2), (4,2)` → Targets `(8,7)` (`1024` arrangements)

```text
. . . . . . . . .
E . Dbr . . . . . .
. . a\ . . R . Tbr .
. . . . . . . . .
. . Ttl . R . . Ttl .
. . . . . . a\ . .
_ _ _ _ _ . . . .
_ _ _ _ _ . . . .
_ _ _ _ _ . . X .
```

```csharp
new StoryStarterPanel("B025", "Clockwork × Sleepers × GlassWedge (3-Way Confluence)", StoryPanelKind.Route,
    "[3W_Clock-Sleep-Glass | Tier S 95/100] Wing: Clockwork × Sleepers × GlassWedge (3-Way Confluence) | Shape: Notch 9x9 | Par: 5 (turn (1,2),(2,2),(4,2)) -> (8,7) | Steps: 38 (rev 19)", false,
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
</details>

<details><summary><b>#057 — 3W_Clock-Sleep-Glass_S95_Branch_Ring_057</b> &nbsp;·&nbsp; Tier <b>S (95/100)</b> &nbsp;·&nbsp; <code>Branch</code> &nbsp;·&nbsp; <code>Ring 9x9</code></summary>

- **Asset Path**: `Assets/Levels/MyPuzzles/Bank/3_Confluences/Clockwork_x_Sleepers_x_GlassWedge/3W_Clock-Sleep-Glass_S95_Branch_Ring_057.asset`
- **Score Breakdown**: Trace `30` + Mechanics `31.3` + Decision `34` = **`95/100`**
- **Branch Targets**: `(0,7), (4,6), (5,2), (8,2)` (min taps per branch: `5 / 4 / 6 / 5`, `1024` arrangements)

```text
. E . . . . . X .
. . . . . . . . .
. . . . . . . . .
. . . _ _ _ . . .
. Dbr . _ _ _ X Dtr .
. . X _ _ _ . . .
. a/ Ttr . . . . . .
. / . R . . . Tbl .
. . X . . . . . .
```

```csharp
new StoryStarterPanel("B057", "Clockwork × Sleepers × GlassWedge (3-Way Confluence)", StoryPanelKind.Branch,
    "[3W_Clock-Sleep-Glass | Tier S 95/100] Wing: Clockwork × Sleepers × GlassWedge (3-Way Confluence) | Shape: Ring 9x9 | Branch (4 exits @ 5/4/6/5t) -> (0,7),(4,6),(5,2),(8,2) | Steps: 33 (rev 8)", false,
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
</details>

<details><summary><b>#113 — 3W_Clock-Sleep-Glass_S95_Branch_Notch_113</b> &nbsp;·&nbsp; Tier <b>S (95/100)</b> &nbsp;·&nbsp; <code>Branch</code> &nbsp;·&nbsp; <code>Notch 9x9</code></summary>

- **Asset Path**: `Assets/Levels/MyPuzzles/Bank/3_Confluences/Clockwork_x_Sleepers_x_GlassWedge/3W_Clock-Sleep-Glass_S95_Branch_Notch_113.asset`
- **Score Breakdown**: Trace `30` + Mechanics `32.5` + Decision `32.5` = **`95/100`**
- **Branch Targets**: `(0,2), (4,0), (5,2), (6,5)` (min taps per branch: `5 / 7 / 6 / 4`, `128` arrangements)

```text
. . X . . . . . .
E . a/ . . / . . .
. . . . . . . . .
. . . . . . . . .
X . Ttr R Dbl \ . . .
. . X . . . . . .
_ _ _ _ _ X . . .
_ _ _ _ _ . . . .
_ _ _ _ _ . . . .
```

```csharp
new StoryStarterPanel("B113", "Clockwork × Sleepers × GlassWedge (3-Way Confluence)", StoryPanelKind.Branch,
    "[3W_Clock-Sleep-Glass | Tier S 95/100] Wing: Clockwork × Sleepers × GlassWedge (3-Way Confluence) | Shape: Notch 9x9 | Branch (4 exits @ 5/7/6/4t) -> (0,2),(4,0),(5,2),(6,5) | Steps: 28 (rev 13)", false,
    ". . X . . . . . .",
    "E . a/ . . / . . .",
    ". . . . . . . . .",
    ". . . . . . . . .",
    "X . Ttr R Dbl \\ . . .",
    ". . X . . . . . .",
    "_ _ _ _ _ X . . .",
    "_ _ _ _ _ . . . .",
    "_ _ _ _ _ . . . ."),
```
</details>

<details><summary><b>#082 — 3W_Clock-Sleep-Glass_S91_Branch_Cross_082</b> &nbsp;·&nbsp; Tier <b>S (91/100)</b> &nbsp;·&nbsp; <code>Branch</code> &nbsp;·&nbsp; <code>Cross 8x8</code></summary>

- **Asset Path**: `Assets/Levels/MyPuzzles/Bank/3_Confluences/Clockwork_x_Sleepers_x_GlassWedge/3W_Clock-Sleep-Glass_S91_Branch_Cross_082.asset`
- **Score Breakdown**: Trace `24.4` + Mechanics `33.1` + Decision `34` = **`91/100`**
- **Branch Targets**: `(3,0), (3,7), (4,0), (4,7)` (min taps per branch: `6 / 5 / 6 / 7`, `1024` arrangements)

```text
_ _ . E . . _ _
_ _ . Dbr . . _ _
. . / a/ . . . .
X . a/ r . . . X
X . Tbl . . . . X
. . . . . a/ . .
_ _ . Tbl . . _ _
_ _ . . . . _ _
```

```csharp
new StoryStarterPanel("B082", "Clockwork × Sleepers × GlassWedge (3-Way Confluence)", StoryPanelKind.Branch,
    "[3W_Clock-Sleep-Glass | Tier S 91/100] Wing: Clockwork × Sleepers × GlassWedge (3-Way Confluence) | Shape: Cross 8x8 | Branch (4 exits @ 6/5/6/7t) -> (3,0),(3,7),(4,0),(4,7) | Steps: 19 (rev 6)", false,
    "_ _ . E . . _ _",
    "_ _ . Dbr . . _ _",
    ". . / a/ . . . .",
    "X . a/ r . . . X",
    "X . Tbl . . . . X",
    ". . . . . a/ . .",
    "_ _ . Tbl . . _ _",
    "_ _ . . . . _ _"),
```
</details>

<details><summary><b>#107 — 3W_Clock-Sleep-Glass_S90_Branch_HShape_107</b> &nbsp;·&nbsp; Tier <b>S (90/100)</b> &nbsp;·&nbsp; <code>Branch</code> &nbsp;·&nbsp; <code>HShape 9x9</code></summary>

- **Asset Path**: `Assets/Levels/MyPuzzles/Bank/3_Confluences/Clockwork_x_Sleepers_x_GlassWedge/3W_Clock-Sleep-Glass_S90_Branch_HShape_107.asset`
- **Score Breakdown**: Trace `21.1` + Mechanics `35` + Decision `33.5` = **`90/100`**
- **Branch Targets**: `(6,2), (6,6), (8,5), (8,7)` (min taps per branch: `7 / 6 / 5 / 4`, `512` arrangements)

```text
. . . . . . . . .
. . . . . . . . .
. . . \ a\ . . . .
_ _ _ . . . _ _ _
_ _ _ . . . _ _ _
_ _ _ . . . _ _ _
. E X . . Ttl X . .
. Dtl . . . a\ r Tbl .
. . . . . X . X .
```

```csharp
new StoryStarterPanel("B107", "Clockwork × Sleepers × GlassWedge (3-Way Confluence)", StoryPanelKind.Branch,
    "[3W_Clock-Sleep-Glass | Tier S 90/100] Wing: Clockwork × Sleepers × GlassWedge (3-Way Confluence) | Shape: HShape 9x9 | Branch (4 exits @ 7/6/5/4t) -> (6,2),(6,6),(8,5),(8,7) | Steps: 14 (rev 5)", false,
    ". . . . . . . . .",
    ". . . . . . . . .",
    ". . . \\ a\\ . . . .",
    "_ _ _ . . . _ _ _",
    "_ _ _ . . . _ _ _",
    "_ _ _ . . . _ _ _",
    ". E X . . Ttl X . .",
    ". Dtl . . . a\\ r Tbl .",
    ". . . . . X . X ."),
```
</details>

<details><summary><b>#075 — 3W_Clock-Sleep-Glass_S88_Branch_LShape_075</b> &nbsp;·&nbsp; Tier <b>S (88/100)</b> &nbsp;·&nbsp; <code>Branch</code> &nbsp;·&nbsp; <code>LShape 9x9</code></summary>

- **Asset Path**: `Assets/Levels/MyPuzzles/Bank/3_Confluences/Clockwork_x_Sleepers_x_GlassWedge/3W_Clock-Sleep-Glass_S88_Branch_LShape_075.asset`
- **Score Breakdown**: Trace `26.3` + Mechanics `28.9` + Decision `32.5` = **`88/100`**
- **Branch Targets**: `(0,3), (2,4), (3,0), (8,4)` (min taps per branch: `4 / 5 / 4 / 4`, `128` arrangements)

```text
. E . X . _ _ _ _
. . . R . _ _ _ _
. a\ . Dbl X _ _ _ _
X . . \ . _ _ _ _
. . . . . . . . .
. R . . . . . . .
. . . . . . . . .
. \ . . Ttr . . . .
. . . . X . . . .
```

```csharp
new StoryStarterPanel("B075", "Clockwork × Sleepers × GlassWedge (3-Way Confluence)", StoryPanelKind.Branch,
    "[3W_Clock-Sleep-Glass | Tier S 88/100] Wing: Clockwork × Sleepers × GlassWedge (3-Way Confluence) | Shape: LShape 9x9 | Branch (4 exits @ 4/5/4/4t) -> (0,3),(2,4),(3,0),(8,4) | Steps: 22 (rev 8)", false,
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
</details>

<details><summary><b>#060 — 3W_Clock-Sleep-Glass_S87_Route_LShape_060</b> &nbsp;·&nbsp; Tier <b>S (87/100)</b> &nbsp;·&nbsp; <code>Route</code> &nbsp;·&nbsp; <code>LShape 9x9</code></summary>

- **Asset Path**: `Assets/Levels/MyPuzzles/Bank/3_Confluences/Clockwork_x_Sleepers_x_GlassWedge/3W_Clock-Sleep-Glass_S87_Route_LShape_060.asset`
- **Score Breakdown**: Trace `21.8` + Mechanics `33` + Decision `32` = **`87/100`**
- **Solution**: **Par `7`** — turn `(2,2), (2,3), (5,3)` → Targets `(0,2)` (`8192` arrangements)

```text
. . X . . . . . .
. . r . . Tbr . Dtl .
. . Ttr Ttr . . . . .
. . a\ R . . . Dtl .
. . . . . . . . .
E . . Tbl . _ _ _ _
. . . . . _ _ _ _
. . . . . _ _ _ _
. . . . . _ _ _ _
```

```csharp
new StoryStarterPanel("B060", "Clockwork × Sleepers × GlassWedge (3-Way Confluence)", StoryPanelKind.Route,
    "[3W_Clock-Sleep-Glass | Tier S 87/100] Wing: Clockwork × Sleepers × GlassWedge (3-Way Confluence) | Shape: LShape 9x9 | Par: 7 (turn (2,2),(2,3),(5,3)) -> (0,2) | Steps: 15 (rev 4)", false,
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
</details>

<details><summary><b>#076 — 3W_Clock-Sleep-Glass_S87_Route_Ring_076</b> &nbsp;·&nbsp; Tier <b>S (87/100)</b> &nbsp;·&nbsp; <code>Route</code> &nbsp;·&nbsp; <code>Ring 8x8</code></summary>

- **Asset Path**: `Assets/Levels/MyPuzzles/Bank/3_Confluences/Clockwork_x_Sleepers_x_GlassWedge/3W_Clock-Sleep-Glass_S87_Route_Ring_076.asset`
- **Score Breakdown**: Trace `30` + Mechanics `28` + Decision `28.7` = **`87/100`**
- **Solution**: **Par `5`** — turn `(1,1), (1,6), (5,1)` → Targets `(7,6)` (`256` arrangements)

```text
. . . . . . . .
. / . . . . Ttr .
. . . . . . . .
. R . _ _ . . .
. . . _ _ . Dtr .
E Tbl . . . . a/ .
. . . . . . R .
. . . . . . X .
```

```csharp
new StoryStarterPanel("B076", "Clockwork × Sleepers × GlassWedge (3-Way Confluence)", StoryPanelKind.Route,
    "[3W_Clock-Sleep-Glass | Tier S 87/100] Wing: Clockwork × Sleepers × GlassWedge (3-Way Confluence) | Shape: Ring 8x8 | Par: 5 (turn (1,1),(1,6),(5,1)) -> (7,6) | Steps: 34 (rev 18)", false,
    ". . . . . . . .",
    ". / . . . . Ttr .",
    ". . . . . . . .",
    ". R . _ _ . . .",
    ". . . _ _ . Dtr .",
    "E Tbl . . . . a/ .",
    ". . . . . . R .",
    ". . . . . . X ."),
```
</details>

<details><summary><b>#100 — 3W_Clock-Sleep-Glass_S87_Branch_TShape_100</b> &nbsp;·&nbsp; Tier <b>S (87/100)</b> &nbsp;·&nbsp; <code>Branch</code> &nbsp;·&nbsp; <code>TShape 8x8</code></summary>

- **Asset Path**: `Assets/Levels/MyPuzzles/Bank/3_Confluences/Clockwork_x_Sleepers_x_GlassWedge/3W_Clock-Sleep-Glass_S87_Branch_TShape_100.asset`
- **Score Breakdown**: Trace `21.8` + Mechanics `31.6` + Decision `34` = **`87/100`**
- **Branch Targets**: `(3,5), (4,1), (4,6), (7,3)` (min taps per branch: `4 / 4 / 5 / 3`, `1024` arrangements)

```text
_ _ . . . . _ _
_ _ E a\ Tbr . _ _
_ _ . r . . _ _
_ _ . Dbl / X _ _
. X . . Tbr . X .
. . . . Dbr . . .
. . . . . . . .
. . . X . . . .
```

```csharp
new StoryStarterPanel("B100", "Clockwork × Sleepers × GlassWedge (3-Way Confluence)", StoryPanelKind.Branch,
    "[3W_Clock-Sleep-Glass | Tier S 87/100] Wing: Clockwork × Sleepers × GlassWedge (3-Way Confluence) | Shape: TShape 8x8 | Branch (4 exits @ 4/4/5/3t) -> (3,5),(4,1),(4,6),(7,3) | Steps: 15 (rev 5)", false,
    "_ _ . . . . _ _",
    "_ _ E a\\ Tbr . _ _",
    "_ _ . r . . _ _",
    "_ _ . Dbl / X _ _",
    ". X . . Tbr . X .",
    ". . . . Dbr . . .",
    ". . . . . . . .",
    ". . . X . . . ."),
```
</details>

<details><summary><b>#124 — 3W_Clock-Sleep-Glass_S87_Route_TShape_124</b> &nbsp;·&nbsp; Tier <b>S (87/100)</b> &nbsp;·&nbsp; <code>Route</code> &nbsp;·&nbsp; <code>TShape 9x9</code></summary>

- **Asset Path**: `Assets/Levels/MyPuzzles/Bank/3_Confluences/Clockwork_x_Sleepers_x_GlassWedge/3W_Clock-Sleep-Glass_S87_Route_TShape_124.asset`
- **Score Breakdown**: Trace `23.1` + Mechanics `35` + Decision `29.4` = **`87/100`**
- **Solution**: **Par `5`** — turn `(1,3), (1,5), (4,5)` → Targets `(4,2)` (`512` arrangements)

```text
_ _ . . . . . _ _
_ _ . Tbl . Dbl . _ _
_ _ . . . r . _ _
_ _ . Tbr . R . _ _
_ _ X r . a\ . _ _
. . . . . . . . .
. . . . . . . . .
. . . Ttl . . . . .
. . . . . E . . .
```

```csharp
new StoryStarterPanel("B124", "Clockwork × Sleepers × GlassWedge (3-Way Confluence)", StoryPanelKind.Route,
    "[3W_Clock-Sleep-Glass | Tier S 87/100] Wing: Clockwork × Sleepers × GlassWedge (3-Way Confluence) | Shape: TShape 9x9 | Par: 5 (turn (1,3),(1,5),(4,5)) -> (4,2) | Steps: 17 (rev 5)", false,
    "_ _ . . . . . _ _",
    "_ _ . Tbl . Dbl . _ _",
    "_ _ . . . r . _ _",
    "_ _ . Tbr . R . _ _",
    "_ _ X r . a\\ . _ _",
    ". . . . . . . . .",
    ". . . . . . . . .",
    ". . . Ttl . . . . .",
    ". . . . . E . . ."),
```
</details>

<details><summary><b>#108 — 3W_Clock-Sleep-Glass_S85_Route_Cross_108</b> &nbsp;·&nbsp; Tier <b>S (85/100)</b> &nbsp;·&nbsp; <code>Route</code> &nbsp;·&nbsp; <code>Cross 9x9</code></summary>

- **Asset Path**: `Assets/Levels/MyPuzzles/Bank/3_Confluences/Clockwork_x_Sleepers_x_GlassWedge/3W_Clock-Sleep-Glass_S85_Route_Cross_108.asset`
- **Score Breakdown**: Trace `24.4` + Mechanics `35` + Decision `25.7` = **`85/100`**
- **Solution**: **Par `5`** — turn `(4,7), (5,5), (5,7)` → Targets `(4,0)` (`256` arrangements)

```text
_ _ . . . E . _ _
_ _ . a/ . . . _ _
. . . . . . . . .
. a\ . . r . . . .
X R . R . . . Ttr .
. . . . . Tbr r Ttl .
. . . . . . . . .
_ _ . . . . . _ _
_ _ . . . . . _ _
```

```csharp
new StoryStarterPanel("B108", "Clockwork × Sleepers × GlassWedge (3-Way Confluence)", StoryPanelKind.Route,
    "[3W_Clock-Sleep-Glass | Tier S 85/100] Wing: Clockwork × Sleepers × GlassWedge (3-Way Confluence) | Shape: Cross 9x9 | Par: 5 (turn (4,7),(5,5),(5,7)) -> (4,0) | Steps: 19 (rev 5)", false,
    "_ _ . . . E . _ _",
    "_ _ . a/ . . . _ _",
    ". . . . . . . . .",
    ". a\\ . . r . . . .",
    "X R . R . . . Ttr .",
    ". . . . . Tbr r Ttl .",
    ". . . . . . . . .",
    "_ _ . . . . . _ _",
    "_ _ . . . . . _ _"),
```
</details>

<details><summary><b>#013 — 3W_Clock-Sleep-Glass_S84_Route_TShape_013</b> &nbsp;·&nbsp; Tier <b>S (84/100)</b> &nbsp;·&nbsp; <code>Route</code> &nbsp;·&nbsp; <code>TShape 8x8</code></summary>

- **Asset Path**: `Assets/Levels/MyPuzzles/Bank/3_Confluences/Clockwork_x_Sleepers_x_GlassWedge/3W_Clock-Sleep-Glass_S84_Route_TShape_013.asset`
- **Score Breakdown**: Trace `29.6` + Mechanics `26.8` + Decision `28` = **`84/100`**
- **Solution**: **Par `5`** — turn `(4,2), (4,5), (6,4), (6,5)` → Targets `(0,4)` (`128` arrangements)

```text
_ _ . . X . _ _
_ _ . . . . _ _
_ _ . . r . _ _
_ _ . . a\ . _ _
. . Tbr . . / . .
. . . . . r . .
. . . . Ttr / . .
. . E . . . . .
```

```csharp
new StoryStarterPanel("B013", "Clockwork × Sleepers × GlassWedge (3-Way Confluence)", StoryPanelKind.Route,
    "[3W_Clock-Sleep-Glass | Tier S 84/100] Wing: Clockwork × Sleepers × GlassWedge (3-Way Confluence) | Shape: TShape 8x8 | Par: 5 (turn (4,2),(4,5),(6,4),(6,5)) -> (0,4) | Steps: 27 (rev 7)", false,
    "_ _ . . X . _ _",
    "_ _ . . . . _ _",
    "_ _ . . r . _ _",
    "_ _ . . a\\ . _ _",
    ". . Tbr . . / . .",
    ". . . . . r . .",
    ". . . . Ttr / . .",
    ". . E . . . . ."),
```
</details>

<details><summary><b>#051 — 3W_Clock-Sleep-Glass_S84_Route_HShape_051</b> &nbsp;·&nbsp; Tier <b>S (84/100)</b> &nbsp;·&nbsp; <code>Route</code> &nbsp;·&nbsp; <code>HShape 8x8</code></summary>

- **Asset Path**: `Assets/Levels/MyPuzzles/Bank/3_Confluences/Clockwork_x_Sleepers_x_GlassWedge/3W_Clock-Sleep-Glass_S84_Route_HShape_051.asset`
- **Score Breakdown**: Trace `25.6` + Mechanics `25.3` + Decision `32.8` = **`84/100`**
- **Solution**: **Par `7`** — turn `(5,2), (5,3), (5,4), (6,2), (6,4)` → Targets `(0,3)` (`512` arrangements)

```text
. . . X E . . .
. . . . r Dbr . .
. . . . . . . .
_ _ . . . . _ _
_ _ . . . . _ _
. . / a/ a\ r . .
. . Tbl . Dtl . r .
. . . . . . . .
```

```csharp
new StoryStarterPanel("B051", "Clockwork × Sleepers × GlassWedge (3-Way Confluence)", StoryPanelKind.Route,
    "[3W_Clock-Sleep-Glass | Tier S 84/100] Wing: Clockwork × Sleepers × GlassWedge (3-Way Confluence) | Shape: HShape 8x8 | Par: 7 (turn (5,2),(5,3),(5,4),(6,2),(6,4)) -> (0,3) | Steps: 21 (rev 6)", false,
    ". . . X E . . .",
    ". . . . r Dbr . .",
    ". . . . . . . .",
    "_ _ . . . . _ _",
    "_ _ . . . . _ _",
    ". . / a/ a\\ r . .",
    ". . Tbl . Dtl . r .",
    ". . . . . . . ."),
```
</details>

<details><summary><b>#092 — 3W_Clock-Sleep-Glass_S81_Route_HShape_092</b> &nbsp;·&nbsp; Tier <b>S (81/100)</b> &nbsp;·&nbsp; <code>Route</code> &nbsp;·&nbsp; <code>HShape 8x8</code></summary>

- **Asset Path**: `Assets/Levels/MyPuzzles/Bank/3_Confluences/Clockwork_x_Sleepers_x_GlassWedge/3W_Clock-Sleep-Glass_S81_Route_HShape_092.asset`
- **Score Breakdown**: Trace `19.4` + Mechanics `30.9` + Decision `30.9` = **`81/100`**
- **Solution**: **Par `6`** — turn `(3,2), (3,6), (4,2), (6,6)` → Targets `(4,0)` (`64` arrangements)

```text
. . . _ _ . E .
. . . _ _ . . .
. . . . . . . .
. . / . R . a/ .
X . Ttr . R . . .
. . . . . . r .
. . . _ _ . Tbl .
. . . _ _ . . .
```

```csharp
new StoryStarterPanel("B092", "Clockwork × Sleepers × GlassWedge (3-Way Confluence)", StoryPanelKind.Route,
    "[3W_Clock-Sleep-Glass | Tier S 81/100] Wing: Clockwork × Sleepers × GlassWedge (3-Way Confluence) | Shape: HShape 8x8 | Par: 6 (turn (3,2),(3,6),(4,2),(6,6)) -> (4,0) | Steps: 16 (rev 3)", false,
    ". . . _ _ . E .",
    ". . . _ _ . . .",
    ". . . . . . . .",
    ". . / . R . a/ .",
    "X . Ttr . R . . .",
    ". . . . . . r .",
    ". . . _ _ . Tbl .",
    ". . . _ _ . . ."),
```
</details>

<details><summary><b>#021 — 3W_Clock-Sleep-Glass_A67_Branch_Notch_021</b> &nbsp;·&nbsp; Tier <b>A (67/100)</b> &nbsp;·&nbsp; <code>Branch</code> &nbsp;·&nbsp; <code>Notch 7x7</code></summary>

- **Asset Path**: `Assets/Levels/MyPuzzles/Bank/3_Confluences/Clockwork_x_Sleepers_x_GlassWedge/3W_Clock-Sleep-Glass_A67_Branch_Notch_021.asset`
- **Score Breakdown**: Trace `20.5` + Mechanics `16.6` + Decision `29.6` = **`67/100`**
- **Branch Targets**: `(0,1), (2,5), (5,4), (6,1)` (min taps per branch: `3 / 3 / 3 / 4`, `64` arrangements)

```text
. X E . . . .
. a\ . . . . .
. . a\ . . X .
. . . R . _ _
. . . r . _ _
. Tbr Dtl . X _ _
. X . . . _ _
```

```csharp
new StoryStarterPanel("B021", "Clockwork × Sleepers × GlassWedge (3-Way Confluence)", StoryPanelKind.Branch,
    "[3W_Clock-Sleep-Glass | Tier A 67/100] Wing: Clockwork × Sleepers × GlassWedge (3-Way Confluence) | Shape: Notch 7x7 | Branch (4 exits @ 3/3/3/4t) -> (0,1),(2,5),(5,4),(6,1) | Steps: 13 (rev 4)", false,
    ". X E . . . .",
    ". a\\ . . . . .",
    ". . a\\ . . X .",
    ". . . R . _ _",
    ". . . r . _ _",
    ". Tbr Dtl . X _ _",
    ". X . . . _ _"),
```
</details>

---

## Relay × Sleepers × GlassWedge (3-Way Confluence) (`3W_Relay-Sleep-Glass` — 3 Puzzles)

- **Folder**: `Assets/Levels/MyPuzzles/Bank/3_Confluences/Relay_x_Sleepers_x_GlassWedge/` &nbsp;|&nbsp; **Panel Studio Search**: `3W_Relay-Sleep-Glass` &nbsp;|&nbsp; **Recommended Gate**: `Relay + Sleepers + GlassWedge`

| ID | Asset Name | Tier / Score | Kind | Shape & Size | Par / Exits | Steps (Rev) | Key Mechanics |
| :---: | :--- | :---: | :---: | :--- | :--- | :---: | :--- |
| `126` | `3W_Relay-Sleep-Glass_A71_Route_Square_126` | **A (`71`)** | `Route` | `Square` `8x8` | **Par 4** (`1` exit) | `27` (`7`) | SleeperWakeup, Teleporter, Directional, Triangle, SelfCrossing, UniqueOptimal |
| `103` | `3W_Relay-Sleep-Glass_A68_Route_Square_103` | **A (`68`)** | `Route` | `Square` `8x8` | **Par 5** (`1` exit) | `18` (`4`) | SleeperWakeup, Teleporter, Triangle, SelfCrossing, UniqueOptimal |
| `015` | `3W_Relay-Sleep-Glass_A66_Route_Square_015` | **A (`66`)** | `Route` | `Square` `7x7` | **Par 4** (`1` exit) | `21` (`7`) | SleeperWakeup, Teleporter, Directional, Triangle, SelfCrossing, UniqueOptimal |

<details><summary><b>#126 — 3W_Relay-Sleep-Glass_A71_Route_Square_126</b> &nbsp;·&nbsp; Tier <b>A (71/100)</b> &nbsp;·&nbsp; <code>Route</code> &nbsp;·&nbsp; <code>Square 8x8</code></summary>

- **Asset Path**: `Assets/Levels/MyPuzzles/Bank/3_Confluences/Relay_x_Sleepers_x_GlassWedge/3W_Relay-Sleep-Glass_A71_Route_Square_126.asset`
- **Score Breakdown**: Trace `29.6` + Mechanics `14.5` + Decision `26.5` = **`71/100`**
- **Solution**: **Par `4`** — turn `(1,3), (3,1)` → Targets `(3,7)` (`1024` arrangements)

```text
. . . . . . . .
. Ttl . Dbr . a\ . .
. . . . . . . .
. a\ . . . . . X
. . . t0 . . . .
. Tbl . . . Tbl t0 .
. . . . . . . .
. . . . . . E .
```

```csharp
new StoryStarterPanel("B126", "Relay × Sleepers × GlassWedge (3-Way Confluence)", StoryPanelKind.Route,
    "[3W_Relay-Sleep-Glass | Tier A 71/100] Wing: Relay × Sleepers × GlassWedge (3-Way Confluence) | Shape: Square 8x8 | Par: 4 (turn (1,3),(3,1)) -> (3,7) | Steps: 27 (rev 7)", false,
    ". . . . . . . .",
    ". Ttl . Dbr . a\\ . .",
    ". . . . . . . .",
    ". a\\ . . . . . X",
    ". . . t0 . . . .",
    ". Tbl . . . Tbl t0 .",
    ". . . . . . . .",
    ". . . . . . E ."),
```
</details>

<details><summary><b>#103 — 3W_Relay-Sleep-Glass_A68_Route_Square_103</b> &nbsp;·&nbsp; Tier <b>A (68/100)</b> &nbsp;·&nbsp; <code>Route</code> &nbsp;·&nbsp; <code>Square 8x8</code></summary>

- **Asset Path**: `Assets/Levels/MyPuzzles/Bank/3_Confluences/Relay_x_Sleepers_x_GlassWedge/3W_Relay-Sleep-Glass_A68_Route_Square_103.asset`
- **Score Breakdown**: Trace `23.7` + Mechanics `13.4` + Decision `30.6` = **`68/100`**
- **Solution**: **Par `5`** — turn `(1,2), (4,2), (5,1)` → Targets `(4,7)` (`2048` arrangements)

```text
. . . . . . . .
E . Tbl . Ttr . . .
. . . . . . Tbl .
. t1 . . . . . .
. . a\ . . . . X
. Tbr t1 . Dtl . . .
. . . . . . . .
. . . . . . . .
```

```csharp
new StoryStarterPanel("B103", "Relay × Sleepers × GlassWedge (3-Way Confluence)", StoryPanelKind.Route,
    "[3W_Relay-Sleep-Glass | Tier A 68/100] Wing: Relay × Sleepers × GlassWedge (3-Way Confluence) | Shape: Square 8x8 | Par: 5 (turn (1,2),(4,2),(5,1)) -> (4,7) | Steps: 18 (rev 4)", false,
    ". . . . . . . .",
    "E . Tbl . Ttr . . .",
    ". . . . . . Tbl .",
    ". t1 . . . . . .",
    ". . a\\ . . . . X",
    ". Tbr t1 . Dtl . . .",
    ". . . . . . . .",
    ". . . . . . . ."),
```
</details>

<details><summary><b>#015 — 3W_Relay-Sleep-Glass_A66_Route_Square_015</b> &nbsp;·&nbsp; Tier <b>A (66/100)</b> &nbsp;·&nbsp; <code>Route</code> &nbsp;·&nbsp; <code>Square 7x7</code></summary>

- **Asset Path**: `Assets/Levels/MyPuzzles/Bank/3_Confluences/Relay_x_Sleepers_x_GlassWedge/3W_Relay-Sleep-Glass_A66_Route_Square_015.asset`
- **Score Breakdown**: Trace `25.6` + Mechanics `17.1` + Decision `23.2` = **`66/100`**
- **Solution**: **Par `4`** — turn `(2,3), (4,1)` → Targets `(3,0)` (`32` arrangements)

```text
. . . E . . .
. . . . . . .
. t2 . a/ . . .
X . . t2 . . .
. Dtl . . . Ttl .
. . . . . . .
. . . . . . .
```

```csharp
new StoryStarterPanel("B015", "Relay × Sleepers × GlassWedge (3-Way Confluence)", StoryPanelKind.Route,
    "[3W_Relay-Sleep-Glass | Tier A 66/100] Wing: Relay × Sleepers × GlassWedge (3-Way Confluence) | Shape: Square 7x7 | Par: 4 (turn (2,3),(4,1)) -> (3,0) | Steps: 21 (rev 7)", false,
    ". . . E . . .",
    ". . . . . . .",
    ". t2 . a/ . . .",
    "X . . t2 . . .",
    ". Dtl . . . Ttl .",
    ". . . . . . .",
    ". . . . . . ."),
```
</details>

---

## Clockwork × Sleepers × Echoes (3-Way Confluence) (`3W_Clock-Sleep-Echo` — 1 Puzzles)

- **Folder**: `Assets/Levels/MyPuzzles/Bank/3_Confluences/Clockwork_x_Sleepers_x_Echoes/` &nbsp;|&nbsp; **Panel Studio Search**: `3W_Clock-Sleep-Echo` &nbsp;|&nbsp; **Recommended Gate**: `Clockwork + Sleepers + Echoes`

| ID | Asset Name | Tier / Score | Kind | Shape & Size | Par / Exits | Steps (Rev) | Key Mechanics |
| :---: | :--- | :---: | :---: | :--- | :--- | :---: | :--- |
| `016` | `3W_Clock-Sleep-Echo_A62_Predict_Cross_016` | **A (`62`)** | `Predict` | `Cross` `8x8` | 1 exit(s): `(1,5)` | `14` (`3`) | SingleBeam-Labyrinth, CCW-Rotator, SleeperWakeup, TunnelBounce, SelfCrossing, NonConvex-Cross, InnerCourtyardEdge |

<details><summary><b>#016 — 3W_Clock-Sleep-Echo_A62_Predict_Cross_016</b> &nbsp;·&nbsp; Tier <b>A (62/100)</b> &nbsp;·&nbsp; <code>Predict</code> &nbsp;·&nbsp; <code>Cross 8x8</code></summary>

- **Asset Path**: `Assets/Levels/MyPuzzles/Bank/3_Confluences/Clockwork_x_Sleepers_x_Echoes/3W_Clock-Sleep-Echo_A62_Predict_Cross_016.asset`
- **Score Breakdown**: Trace `18.1` + Mechanics `30.4` + Decision `13.5` = **`62/100`**
- **Simulated Exits**: `(1,5)` (`14` steps, `3` revisited cells)

```text
_ _ . . . . _ _
_ _ . . | . _ _
. . . . r . . .
. . . . a\ a\ | .
E . . . / . . .
. . . - a\ . . .
_ _ . a\ . . _ _
_ _ . . . . _ _
```

```csharp
new StoryStarterPanel("B016", "Clockwork × Sleepers × Echoes (3-Way Confluence)", StoryPanelKind.Predict,
    "[3W_Clock-Sleep-Echo | Tier A 62/100] Wing: Clockwork × Sleepers × Echoes (3-Way Confluence) | Shape: Cross 8x8 | Exits: (1,5) | Steps: 14 (rev 3)", false,
    "_ _ . . . . _ _",
    "_ _ . . | . _ _",
    ". . . . r . . .",
    ". . . . a\\ a\\ | .",
    "E . . . / . . .",
    ". . . - a\\ . . .",
    "_ _ . a\\ . . _ _",
    "_ _ . . . . _ _"),
```
</details>

---

## Clockwork × Prism × Echoes (3-Way Confluence) (`3W_Clock-Prism-Echo` — 3 Puzzles)

- **Folder**: `Assets/Levels/MyPuzzles/Bank/3_Confluences/Clockwork_x_Prism_x_Echoes/` &nbsp;|&nbsp; **Panel Studio Search**: `3W_Clock-Prism-Echo` &nbsp;|&nbsp; **Recommended Gate**: `Clockwork + Prism + Echoes`

| ID | Asset Name | Tier / Score | Kind | Shape & Size | Par / Exits | Steps (Rev) | Key Mechanics |
| :---: | :--- | :---: | :---: | :--- | :--- | :---: | :--- |
| `037` | `3W_Clock-Prism-Echo_A69_Predict_Notch_037` | **A (`69`)** | `Predict` | `Notch` `7x7` | 2 exit(s): `(6,2),(1,6)` | `18` (`3`) | Splitter, CW-Rotator, TunnelBounce, SelfCrossing, NonConvex-Notch, Rotated-90deg |
| `127` | `3W_Clock-Prism-Echo_A69_Predict_UShape_127` | **A (`69`)** | `Predict` | `UShape` `8x8` | 2 exit(s): `(2,4),(6,0)` | `14` (`3`) | Splitter, CW-Rotator, TunnelBounce, SelfCrossing, NonConvex-UShape, Rotated-90deg, InnerCourtyardEdge |
| `031` | `3W_Clock-Prism-Echo_A62_Predict_HShape_031` | **A (`62`)** | `Predict` | `HShape` `8x8` | 2 exit(s): `(2,1),(2,6)` | `12` (`1`) | Splitter, CW-Rotator, TunnelBounce, SelfCrossing, NonConvex-HShape, Rotated-90deg, InnerCourtyardEdge |

<details><summary><b>#037 — 3W_Clock-Prism-Echo_A69_Predict_Notch_037</b> &nbsp;·&nbsp; Tier <b>A (69/100)</b> &nbsp;·&nbsp; <code>Predict</code> &nbsp;·&nbsp; <code>Notch 7x7</code></summary>

- **Asset Path**: `Assets/Levels/MyPuzzles/Bank/3_Confluences/Clockwork_x_Prism_x_Echoes/3W_Clock-Prism-Echo_A69_Predict_Notch_037.asset`
- **Score Breakdown**: Trace `20.7` + Mechanics `27.4` + Decision `21.3` = **`69/100`**
- **Simulated Exits**: `(6,2), (1,6)` (`18` steps, `3` revisited cells)

```text
. . . . . . .
. | \ S> . R .
. . | . . . .
. . . . . _ _
. - . R . _ _
. . | . . _ _
. . . E . _ _
```

```csharp
new StoryStarterPanel("B037", "Clockwork × Prism × Echoes (3-Way Confluence)", StoryPanelKind.Predict,
    "[3W_Clock-Prism-Echo | Tier A 69/100] Wing: Clockwork × Prism × Echoes (3-Way Confluence) | Shape: Notch 7x7 | Exits: (6,2),(1,6) | Steps: 18 (rev 3)", false,
    ". . . . . . .",
    ". | \\ S> . R .",
    ". . | . . . .",
    ". . . . . _ _",
    ". - . R . _ _",
    ". . | . . _ _",
    ". . . E . _ _"),
```
</details>

<details><summary><b>#127 — 3W_Clock-Prism-Echo_A69_Predict_UShape_127</b> &nbsp;·&nbsp; Tier <b>A (69/100)</b> &nbsp;·&nbsp; <code>Predict</code> &nbsp;·&nbsp; <code>UShape 8x8</code></summary>

- **Asset Path**: `Assets/Levels/MyPuzzles/Bank/3_Confluences/Clockwork_x_Prism_x_Echoes/3W_Clock-Prism-Echo_A69_Predict_UShape_127.asset`
- **Score Breakdown**: Trace `18.1` + Mechanics `25.9` + Decision `24.5` = **`69/100`**
- **Simulated Exits**: `(2,4), (6,0)` (`14` steps, `3` revisited cells)

```text
. . . . . . . .
. . | . . / . .
. . / | . . . .
E . S< . _ _ _ _
. . . . _ _ _ _
. . R . . . . .
. . \ . . . . .
. . . . . . . .
```

```csharp
new StoryStarterPanel("B127", "Clockwork × Prism × Echoes (3-Way Confluence)", StoryPanelKind.Predict,
    "[3W_Clock-Prism-Echo | Tier A 69/100] Wing: Clockwork × Prism × Echoes (3-Way Confluence) | Shape: UShape 8x8 | Exits: (2,4),(6,0) | Steps: 14 (rev 3)", false,
    ". . . . . . . .",
    ". . | . . / . .",
    ". . / | . . . .",
    "E . S< . _ _ _ _",
    ". . . . _ _ _ _",
    ". . R . . . . .",
    ". . \\ . . . . .",
    ". . . . . . . ."),
```
</details>

<details><summary><b>#031 — 3W_Clock-Prism-Echo_A62_Predict_HShape_031</b> &nbsp;·&nbsp; Tier <b>A (62/100)</b> &nbsp;·&nbsp; <code>Predict</code> &nbsp;·&nbsp; <code>HShape 8x8</code></summary>

- **Asset Path**: `Assets/Levels/MyPuzzles/Bank/3_Confluences/Clockwork_x_Prism_x_Echoes/3W_Clock-Prism-Echo_A62_Predict_HShape_031.asset`
- **Score Breakdown**: Trace `10.8` + Mechanics `24.7` + Decision `26.2` = **`62/100`**
- **Simulated Exits**: `(2,1), (2,6)` (`12` steps, `1` revisited cells)

```text
. . . . . . . .
. . . - . | . .
. . R . Sv / . .
_ _ . . . . _ _
_ _ . . . . _ _
. . . / . . . .
. . . . . . . .
. . . . E . . .
```

```csharp
new StoryStarterPanel("B031", "Clockwork × Prism × Echoes (3-Way Confluence)", StoryPanelKind.Predict,
    "[3W_Clock-Prism-Echo | Tier A 62/100] Wing: Clockwork × Prism × Echoes (3-Way Confluence) | Shape: HShape 8x8 | Exits: (2,1),(2,6) | Steps: 12 (rev 1)", false,
    ". . . . . . . .",
    ". . . - . | . .",
    ". . R . Sv / . .",
    "_ _ . . . . _ _",
    "_ _ . . . . _ _",
    ". . . / . . . .",
    ". . . . . . . .",
    ". . . . E . . ."),
```
</details>

---

## Sleepers × Echoes × GlassWedge (3-Way Confluence) (`3W_Sleep-Echo-Glass` — 8 Puzzles)

- **Folder**: `Assets/Levels/MyPuzzles/Bank/3_Confluences/Sleepers_x_Echoes_x_GlassWedge/` &nbsp;|&nbsp; **Panel Studio Search**: `3W_Sleep-Echo-Glass` &nbsp;|&nbsp; **Recommended Gate**: `Sleepers + Echoes + GlassWedge`

| ID | Asset Name | Tier / Score | Kind | Shape & Size | Par / Exits | Steps (Rev) | Key Mechanics |
| :---: | :--- | :---: | :---: | :--- | :--- | :---: | :--- |
| `071` | `3W_Sleep-Echo-Glass_A70_Route_UShape_071` | **A (`70`)** | `Route` | `UShape` `7x7` | **Par 7** (`1` exit) | `13` (`3`) | SleeperWakeup, Directional, Triangle, SelfCrossing, NonConvex-UShape, Rotated-180deg, InnerCourtyardEdge, UniqueOptimal |
| `118` | `3W_Sleep-Echo-Glass_A69_Route_Square_118` | **A (`69`)** | `Route` | `Square` `7x7` | **Par 5** (`1` exit) | `19` (`6`) | SleeperWakeup, Directional, Triangle, SelfCrossing, UniqueOptimal |
| `039` | `3W_Sleep-Echo-Glass_A67_Route_Ring_039` | **A (`67`)** | `Route` | `Ring` `7x7` | **Par 8** (`1` exit) | `11` (`2`) | SleeperWakeup, Directional, Triangle, TunnelBounce, SelfCrossing, NonConvex-Ring, InnerCourtyardEdge, UniqueOptimal |
| `054` | `3W_Sleep-Echo-Glass_A67_Route_Square_054` | **A (`67`)** | `Route` | `Square` `7x7` | **Par 9** (`1` exit) | `15` (`5`) | SleeperWakeup, Directional, TunnelBounce, SelfCrossing, UniqueOptimal |
| `086` | `3W_Sleep-Echo-Glass_A67_Route_Square_086` | **A (`67`)** | `Route` | `Square` `8x8` | **Par 6** (`1` exit) | `23` (`8`) | SleeperWakeup, Directional, Triangle, SelfCrossing |
| `062` | `3W_Sleep-Echo-Glass_A66_Route_TShape_062` | **A (`66`)** | `Route` | `TShape` `7x7` | **Par 6** (`1` exit) | `11` (`2`) | SleeperWakeup, Triangle, TunnelBounce, SelfCrossing, NonConvex-TShape, Rotated-180deg, InnerCourtyardEdge, UniqueOptimal |
| `095` | `3W_Sleep-Echo-Glass_A64_Route_TShape_095` | **A (`64`)** | `Route` | `TShape` `8x8` | **Par 6** (`1` exit) | `14` (`3`) | SleeperWakeup, Directional, Triangle, TunnelBounce, SelfCrossing, NonConvex-TShape, Rotated-180deg, UniqueOptimal |
| `047` | `3W_Sleep-Echo-Glass_A62_Route_HShape_047` | **A (`62`)** | `Route` | `HShape` `7x7` | **Par 7** (`1` exit) | `11` (`3`) | SleeperWakeup, Directional, Triangle, SelfCrossing, NonConvex-HShape, Rotated-90deg, UniqueOptimal |

<details><summary><b>#071 — 3W_Sleep-Echo-Glass_A70_Route_UShape_071</b> &nbsp;·&nbsp; Tier <b>A (70/100)</b> &nbsp;·&nbsp; <code>Route</code> &nbsp;·&nbsp; <code>UShape 7x7</code></summary>

- **Asset Path**: `Assets/Levels/MyPuzzles/Bank/3_Confluences/Sleepers_x_Echoes_x_GlassWedge/3W_Sleep-Echo-Glass_A70_Route_UShape_071.asset`
- **Score Breakdown**: Trace `17.5` + Mechanics `17.8` + Decision `34.8` = **`70/100`**
- **Solution**: **Par `7`** — turn `(1,2), (1,4), (1,5), (3,4), (3,5)` → Targets `(4,4)` (`4096` arrangements)

```text
. . . . . . .
E . | . a\ Dbl .
. | . . . . .
. . Dtr . Dbr Tbl .
. . . _ X a\ .
. . . _ . . .
. . . _ . . .
```

```csharp
new StoryStarterPanel("B071", "Sleepers × Echoes × GlassWedge (3-Way Confluence)", StoryPanelKind.Route,
    "[3W_Sleep-Echo-Glass | Tier A 70/100] Wing: Sleepers × Echoes × GlassWedge (3-Way Confluence) | Shape: UShape 7x7 | Par: 7 (turn (1,2),(1,4),(1,5),(3,4),(3,5)) -> (4,4) | Steps: 13 (rev 3)", false,
    ". . . . . . .",
    "E . | . a\\ Dbl .",
    ". | . . . . .",
    ". . Dtr . Dbr Tbl .",
    ". . . _ X a\\ .",
    ". . . _ . . .",
    ". . . _ . . ."),
```
</details>

<details><summary><b>#118 — 3W_Sleep-Echo-Glass_A69_Route_Square_118</b> &nbsp;·&nbsp; Tier <b>A (69/100)</b> &nbsp;·&nbsp; <code>Route</code> &nbsp;·&nbsp; <code>Square 7x7</code></summary>

- **Asset Path**: `Assets/Levels/MyPuzzles/Bank/3_Confluences/Sleepers_x_Echoes_x_GlassWedge/3W_Sleep-Echo-Glass_A69_Route_Square_118.asset`
- **Score Breakdown**: Trace `24.4` + Mechanics `13.2` + Decision `31.3` = **`69/100`**
- **Solution**: **Par `5`** — turn `(3,2), (5,5)` → Targets `(6,4)` (`4096` arrangements)

```text
. . . . . E .
. . . . . . .
. . a\ . . . .
. a\ Dtr . Ttl . .
. . . . - . .
. . Dbl . a\ Dtl .
. . . . X . .
```

```csharp
new StoryStarterPanel("B118", "Sleepers × Echoes × GlassWedge (3-Way Confluence)", StoryPanelKind.Route,
    "[3W_Sleep-Echo-Glass | Tier A 69/100] Wing: Sleepers × Echoes × GlassWedge (3-Way Confluence) | Shape: Square 7x7 | Par: 5 (turn (3,2),(5,5)) -> (6,4) | Steps: 19 (rev 6)", false,
    ". . . . . E .",
    ". . . . . . .",
    ". . a\\ . . . .",
    ". a\\ Dtr . Ttl . .",
    ". . . . - . .",
    ". . Dbl . a\\ Dtl .",
    ". . . . X . ."),
```
</details>

<details><summary><b>#039 — 3W_Sleep-Echo-Glass_A67_Route_Ring_039</b> &nbsp;·&nbsp; Tier <b>A (67/100)</b> &nbsp;·&nbsp; <code>Route</code> &nbsp;·&nbsp; <code>Ring 7x7</code></summary>

- **Asset Path**: `Assets/Levels/MyPuzzles/Bank/3_Confluences/Sleepers_x_Echoes_x_GlassWedge/3W_Sleep-Echo-Glass_A67_Route_Ring_039.asset`
- **Score Breakdown**: Trace `13.2` + Mechanics `19` + Decision `34.8` = **`67/100`**
- **Solution**: **Par `8`** — turn `(1,1), (1,2), (4,1), (5,1), (5,2)` → Targets `(4,3)` (`4096` arrangements)

```text
. . E . . . .
. Dbr Ttl . . | .
. | . . . . .
. . . _ . . .
. a\ a/ X . . .
. Dtr - a/ . . .
. . . . . . .
```

```csharp
new StoryStarterPanel("B039", "Sleepers × Echoes × GlassWedge (3-Way Confluence)", StoryPanelKind.Route,
    "[3W_Sleep-Echo-Glass | Tier A 67/100] Wing: Sleepers × Echoes × GlassWedge (3-Way Confluence) | Shape: Ring 7x7 | Par: 8 (turn (1,1),(1,2),(4,1),(5,1),(5,2)) -> (4,3) | Steps: 11 (rev 2)", false,
    ". . E . . . .",
    ". Dbr Ttl . . | .",
    ". | . . . . .",
    ". . . _ . . .",
    ". a\\ a/ X . . .",
    ". Dtr - a/ . . .",
    ". . . . . . ."),
```
</details>

<details><summary><b>#054 — 3W_Sleep-Echo-Glass_A67_Route_Square_054</b> &nbsp;·&nbsp; Tier <b>A (67/100)</b> &nbsp;·&nbsp; <code>Route</code> &nbsp;·&nbsp; <code>Square 7x7</code></summary>

- **Asset Path**: `Assets/Levels/MyPuzzles/Bank/3_Confluences/Sleepers_x_Echoes_x_GlassWedge/3W_Sleep-Echo-Glass_A67_Route_Square_054.asset`
- **Score Breakdown**: Trace `21.8` + Mechanics `10.8` + Decision `34.8` = **`67/100`**
- **Solution**: **Par `9`** — turn `(1,3), (2,2), (2,3), (4,2), (4,5)` → Targets `(0,3)` (`4096` arrangements)

```text
. . E X . . .
. . . Dtl . . .
. . a\ Dtl . . .
. . . . Tbl . .
. . Dtl . . - .
. . . . Tbr . .
. . . . . . .
```

```csharp
new StoryStarterPanel("B054", "Sleepers × Echoes × GlassWedge (3-Way Confluence)", StoryPanelKind.Route,
    "[3W_Sleep-Echo-Glass | Tier A 67/100] Wing: Sleepers × Echoes × GlassWedge (3-Way Confluence) | Shape: Square 7x7 | Par: 9 (turn (1,3),(2,2),(2,3),(4,2),(4,5)) -> (0,3) | Steps: 15 (rev 5)", false,
    ". . E X . . .",
    ". . . Dtl . . .",
    ". . a\\ Dtl . . .",
    ". . . . Tbl . .",
    ". . Dtl . . - .",
    ". . . . Tbr . .",
    ". . . . . . ."),
```
</details>

<details><summary><b>#086 — 3W_Sleep-Echo-Glass_A67_Route_Square_086</b> &nbsp;·&nbsp; Tier <b>A (67/100)</b> &nbsp;·&nbsp; <code>Route</code> &nbsp;·&nbsp; <code>Square 8x8</code></summary>

- **Asset Path**: `Assets/Levels/MyPuzzles/Bank/3_Confluences/Sleepers_x_Echoes_x_GlassWedge/3W_Sleep-Echo-Glass_A67_Route_Square_086.asset`
- **Score Breakdown**: Trace `27` + Mechanics `9.6` + Decision `30.5` = **`67/100`**
- **Solution**: **Par `6`** — turn `(1,1), (1,4), (5,4), (5,5)` → Targets `(0,5)` (`1024` arrangements)

```text
. . . . . X . .
. Ttl . . Dbr . . .
. . . . . . . .
. | \ . . . . .
. . . . . . a/ .
. . . a/ / a\ . E
. . . . . . . .
. . . . . . . .
```

```csharp
new StoryStarterPanel("B086", "Sleepers × Echoes × GlassWedge (3-Way Confluence)", StoryPanelKind.Route,
    "[3W_Sleep-Echo-Glass | Tier A 67/100] Wing: Sleepers × Echoes × GlassWedge (3-Way Confluence) | Shape: Square 8x8 | Par: 6 (turn (1,1),(1,4),(5,4),(5,5)) -> (0,5) | Steps: 23 (rev 8)", false,
    ". . . . . X . .",
    ". Ttl . . Dbr . . .",
    ". . . . . . . .",
    ". | \\ . . . . .",
    ". . . . . . a/ .",
    ". . . a/ / a\\ . E",
    ". . . . . . . .",
    ". . . . . . . ."),
```
</details>

<details><summary><b>#062 — 3W_Sleep-Echo-Glass_A66_Route_TShape_062</b> &nbsp;·&nbsp; Tier <b>A (66/100)</b> &nbsp;·&nbsp; <code>Route</code> &nbsp;·&nbsp; <code>TShape 7x7</code></summary>

- **Asset Path**: `Assets/Levels/MyPuzzles/Bank/3_Confluences/Sleepers_x_Echoes_x_GlassWedge/3W_Sleep-Echo-Glass_A66_Route_TShape_062.asset`
- **Score Breakdown**: Trace `13.2` + Mechanics `19` + Decision `34.2` = **`66/100`**
- **Solution**: **Par `6`** — turn `(1,3), (2,3), (4,2)` → Targets `(1,2)` (`2048` arrangements)

```text
_ _ . . . _ _
_ _ X Tbr . _ _
_ _ . Dtl . _ _
_ _ . . . _ _
. . Tbl a\ Ttr . .
. . . - - . .
. . E . . . .
```

```csharp
new StoryStarterPanel("B062", "Sleepers × Echoes × GlassWedge (3-Way Confluence)", StoryPanelKind.Route,
    "[3W_Sleep-Echo-Glass | Tier A 66/100] Wing: Sleepers × Echoes × GlassWedge (3-Way Confluence) | Shape: TShape 7x7 | Par: 6 (turn (1,3),(2,3),(4,2)) -> (1,2) | Steps: 11 (rev 2)", false,
    "_ _ . . . _ _",
    "_ _ X Tbr . _ _",
    "_ _ . Dtl . _ _",
    "_ _ . . . _ _",
    ". . Tbl a\\ Ttr . .",
    ". . . - - . .",
    ". . E . . . ."),
```
</details>

<details><summary><b>#095 — 3W_Sleep-Echo-Glass_A64_Route_TShape_095</b> &nbsp;·&nbsp; Tier <b>A (64/100)</b> &nbsp;·&nbsp; <code>Route</code> &nbsp;·&nbsp; <code>TShape 8x8</code></summary>

- **Asset Path**: `Assets/Levels/MyPuzzles/Bank/3_Confluences/Sleepers_x_Echoes_x_GlassWedge/3W_Sleep-Echo-Glass_A64_Route_TShape_095.asset`
- **Score Breakdown**: Trace `18.1` + Mechanics `13.6` + Decision `32.2` = **`64/100`**
- **Solution**: **Par `6`** — turn `(1,4), (4,4), (4,5), (6,5)` → Targets `(6,7)` (`256` arrangements)

```text
_ _ . . . . _ _
_ _ . . | . _ _
_ _ . . . . _ _
_ _ . . . . _ _
. . . . a/ Tbl . .
. . . . . . . .
. | | . . Dtr . X
. . . . E . . .
```

```csharp
new StoryStarterPanel("B095", "Sleepers × Echoes × GlassWedge (3-Way Confluence)", StoryPanelKind.Route,
    "[3W_Sleep-Echo-Glass | Tier A 64/100] Wing: Sleepers × Echoes × GlassWedge (3-Way Confluence) | Shape: TShape 8x8 | Par: 6 (turn (1,4),(4,4),(4,5),(6,5)) -> (6,7) | Steps: 14 (rev 3)", false,
    "_ _ . . . . _ _",
    "_ _ . . | . _ _",
    "_ _ . . . . _ _",
    "_ _ . . . . _ _",
    ". . . . a/ Tbl . .",
    ". . . . . . . .",
    ". | | . . Dtr . X",
    ". . . . E . . ."),
```
</details>

<details><summary><b>#047 — 3W_Sleep-Echo-Glass_A62_Route_HShape_047</b> &nbsp;·&nbsp; Tier <b>A (62/100)</b> &nbsp;·&nbsp; <code>Route</code> &nbsp;·&nbsp; <code>HShape 7x7</code></summary>

- **Asset Path**: `Assets/Levels/MyPuzzles/Bank/3_Confluences/Sleepers_x_Echoes_x_GlassWedge/3W_Sleep-Echo-Glass_A62_Route_HShape_047.asset`
- **Score Breakdown**: Trace `16.2` + Mechanics `13.6` + Decision `32.2` = **`62/100`**
- **Solution**: **Par `7`** — turn `(1,1), (1,4), (2,2), (2,4)` → Targets `(1,0)` (`256` arrangements)

```text
. . . . E . .
X | . . a/ . .
. . Tbl . Dbl . .
_ _ . . . _ _
. . . . . . .
. . . Tbl . . .
. . . . . . .
```

```csharp
new StoryStarterPanel("B047", "Sleepers × Echoes × GlassWedge (3-Way Confluence)", StoryPanelKind.Route,
    "[3W_Sleep-Echo-Glass | Tier A 62/100] Wing: Sleepers × Echoes × GlassWedge (3-Way Confluence) | Shape: HShape 7x7 | Par: 7 (turn (1,1),(1,4),(2,2),(2,4)) -> (1,0) | Steps: 11 (rev 3)", false,
    ". . . . E . .",
    "X | . . a/ . .",
    ". . Tbl . Dbl . .",
    "_ _ . . . _ _",
    ". . . . . . .",
    ". . . Tbl . . .",
    ". . . . . . ."),
```
</details>

---

## Relay × Clockwork × Prism (3-Way Confluence) (`3W_Relay-Clock-Prism` — 1 Puzzles)

- **Folder**: `Assets/Levels/MyPuzzles/Bank/3_Confluences/Relay_x_Clockwork_x_Prism/` &nbsp;|&nbsp; **Panel Studio Search**: `3W_Relay-Clock-Prism` &nbsp;|&nbsp; **Recommended Gate**: `Relay + Clockwork + Prism`

| ID | Asset Name | Tier / Score | Kind | Shape & Size | Par / Exits | Steps (Rev) | Key Mechanics |
| :---: | :--- | :---: | :---: | :--- | :--- | :---: | :--- |
| `077` | `3W_Relay-Clock-Prism_A67_Predict_Square_077` | **A (`67`)** | `Predict` | `Square` `8x8` | 2 exit(s): `(2,0),(0,5)` | `21` (`2`) | Splitter, CW-Rotator, Teleporter, SelfCrossing |

<details><summary><b>#077 — 3W_Relay-Clock-Prism_A67_Predict_Square_077</b> &nbsp;·&nbsp; Tier <b>A (67/100)</b> &nbsp;·&nbsp; <code>Predict</code> &nbsp;·&nbsp; <code>Square 8x8</code></summary>

- **Asset Path**: `Assets/Levels/MyPuzzles/Bank/3_Confluences/Relay_x_Clockwork_x_Prism/3W_Relay-Clock-Prism_A67_Predict_Square_077.asset`
- **Score Breakdown**: Trace `19.6` + Mechanics `24` + Decision `23.7` = **`67/100`**
- **Simulated Exits**: `(2,0), (0,5)` (`21` steps, `2` revisited cells)

```text
. . . . . . E .
. . . . . t2 . .
. . . t1 . . t2 .
. . \ . . . . .
. . . . . R . .
. t1 . . . S< \ .
. . . . . . . .
. . . . . . . .
```

```csharp
new StoryStarterPanel("B077", "Relay × Clockwork × Prism (3-Way Confluence)", StoryPanelKind.Predict,
    "[3W_Relay-Clock-Prism | Tier A 67/100] Wing: Relay × Clockwork × Prism (3-Way Confluence) | Shape: Square 8x8 | Exits: (2,0),(0,5) | Steps: 21 (rev 2)", false,
    ". . . . . . E .",
    ". . . . . t2 . .",
    ". . . t1 . . t2 .",
    ". . \\ . . . . .",
    ". . . . . R . .",
    ". t1 . . . S< \\ .",
    ". . . . . . . .",
    ". . . . . . . ."),
```
</details>

---

## Relay × Prism × Echoes (3-Way Confluence) (`3W_Relay-Prism-Echo` — 1 Puzzles)

- **Folder**: `Assets/Levels/MyPuzzles/Bank/3_Confluences/Relay_x_Prism_x_Echoes/` &nbsp;|&nbsp; **Panel Studio Search**: `3W_Relay-Prism-Echo` &nbsp;|&nbsp; **Recommended Gate**: `Relay + Prism + Echoes`

| ID | Asset Name | Tier / Score | Kind | Shape & Size | Par / Exits | Steps (Rev) | Key Mechanics |
| :---: | :--- | :---: | :---: | :--- | :--- | :---: | :--- |
| `087` | `3W_Relay-Prism-Echo_A66_Predict_Ring_087` | **A (`66`)** | `Predict` | `Ring` `8x8` | 2 exit(s): `(2,4),(7,1)` | `17` (`3`) | Splitter, Teleporter, SelfCrossing, NonConvex-Ring, InnerCourtyardEdge |

<details><summary><b>#087 — 3W_Relay-Prism-Echo_A66_Predict_Ring_087</b> &nbsp;·&nbsp; Tier <b>A (66/100)</b> &nbsp;·&nbsp; <code>Predict</code> &nbsp;·&nbsp; <code>Ring 8x8</code></summary>

- **Asset Path**: `Assets/Levels/MyPuzzles/Bank/3_Confluences/Relay_x_Prism_x_Echoes/3W_Relay-Prism-Echo_A66_Predict_Ring_087.asset`
- **Score Breakdown**: Trace `20` + Mechanics `19` + Decision `27` = **`66/100`**
- **Simulated Exits**: `(2,4), (7,1)` (`17` steps, `3` revisited cells)

```text
. . E . . . . .
. t2 . . . \ . .
. S> / . . t2 . .
. | . _ _ . . .
. . . _ _ . . .
. . . . . . . .
. . \ . \ . . .
. . . . . . . .
```

```csharp
new StoryStarterPanel("B087", "Relay × Prism × Echoes (3-Way Confluence)", StoryPanelKind.Predict,
    "[3W_Relay-Prism-Echo | Tier A 66/100] Wing: Relay × Prism × Echoes (3-Way Confluence) | Shape: Ring 8x8 | Exits: (2,4),(7,1) | Steps: 17 (rev 3)", false,
    ". . E . . . . .",
    ". t2 . . . \\ . .",
    ". S> / . . t2 . .",
    ". | . _ _ . . .",
    ". . . _ _ . . .",
    ". . . . . . . .",
    ". . \\ . \\ . . .",
    ". . . . . . . ."),
```
</details>

---

## Relay × Prism × GlassWedge (3-Way Confluence) (`3W_Relay-Prism-Glass` — 3 Puzzles)

- **Folder**: `Assets/Levels/MyPuzzles/Bank/3_Confluences/Relay_x_Prism_x_GlassWedge/` &nbsp;|&nbsp; **Panel Studio Search**: `3W_Relay-Prism-Glass` &nbsp;|&nbsp; **Recommended Gate**: `Relay + Prism + GlassWedge`

| ID | Asset Name | Tier / Score | Kind | Shape & Size | Par / Exits | Steps (Rev) | Key Mechanics |
| :---: | :--- | :---: | :---: | :--- | :--- | :---: | :--- |
| `117` | `3W_Relay-Prism-Glass_A69_Predict_HShape_117` | **A (`69`)** | `Predict` | `HShape` `8x8` | 2 exit(s): `(2,7),(2,0)` | `20` (`3`) | Splitter, Teleporter, Triangle, SelfCrossing, NonConvex-HShape |
| `102` | `3W_Relay-Prism-Glass_A68_Predict_LShape_102` | **A (`68`)** | `Predict` | `LShape` `8x8` | 2 exit(s): `(3,0),(5,3)` | `18` (`3`) | Splitter, Teleporter, Directional, SelfCrossing, NonConvex-LShape, Rotated-90deg, InnerCourtyardEdge |
| `109` | `3W_Relay-Prism-Glass_A66_Predict_TShape_109` | **A (`66`)** | `Predict` | `TShape` `8x8` | 2 exit(s): `(2,7),(1,4)` | `21` (`4`) | Splitter, Teleporter, Directional, SelfCrossing, NonConvex-TShape, Rotated-90deg, InnerCourtyardEdge |

<details><summary><b>#117 — 3W_Relay-Prism-Glass_A69_Predict_HShape_117</b> &nbsp;·&nbsp; Tier <b>A (69/100)</b> &nbsp;·&nbsp; <code>Predict</code> &nbsp;·&nbsp; <code>HShape 8x8</code></summary>

- **Asset Path**: `Assets/Levels/MyPuzzles/Bank/3_Confluences/Relay_x_Prism_x_GlassWedge/3W_Relay-Prism-Glass_A69_Predict_HShape_117.asset`
- **Score Breakdown**: Trace `22` + Mechanics `20.9` + Decision `26.2` = **`69/100`**
- **Simulated Exits**: `(2,7), (2,0)` (`20` steps, `3` revisited cells)

```text
. . . _ _ . . .
. t2 . _ _ . Tbl .
. / Ttr . . . t0 .
. . S> . . . . E
. . . \ . . . .
. Tbl t0 . . . . .
. . . _ _ . t2 .
. . . _ _ . . .
```

```csharp
new StoryStarterPanel("B117", "Relay × Prism × GlassWedge (3-Way Confluence)", StoryPanelKind.Predict,
    "[3W_Relay-Prism-Glass | Tier A 69/100] Wing: Relay × Prism × GlassWedge (3-Way Confluence) | Shape: HShape 8x8 | Exits: (2,7),(2,0) | Steps: 20 (rev 3)", false,
    ". . . _ _ . . .",
    ". t2 . _ _ . Tbl .",
    ". / Ttr . . . t0 .",
    ". . S> . . . . E",
    ". . . \\ . . . .",
    ". Tbl t0 . . . . .",
    ". . . _ _ . t2 .",
    ". . . _ _ . . ."),
```
</details>

<details><summary><b>#102 — 3W_Relay-Prism-Glass_A68_Predict_LShape_102</b> &nbsp;·&nbsp; Tier <b>A (68/100)</b> &nbsp;·&nbsp; <code>Predict</code> &nbsp;·&nbsp; <code>LShape 8x8</code></summary>

- **Asset Path**: `Assets/Levels/MyPuzzles/Bank/3_Confluences/Relay_x_Prism_x_GlassWedge/3W_Relay-Prism-Glass_A68_Predict_LShape_102.asset`
- **Score Breakdown**: Trace `20.7` + Mechanics `22.7` + Decision `24.6` = **`68/100`**
- **Simulated Exits**: `(3,0), (5,3)` (`18` steps, `3` revisited cells)

```text
. . . . . . . .
. Dbr . t2 Dtr Sv t3 .
E . . \ . Dbr . .
. . . t2 . . . .
. . . . _ _ _ _
. . t3 . _ _ _ _
. Dbr . . _ _ _ _
. . . . _ _ _ _
```

```csharp
new StoryStarterPanel("B102", "Relay × Prism × GlassWedge (3-Way Confluence)", StoryPanelKind.Predict,
    "[3W_Relay-Prism-Glass | Tier A 68/100] Wing: Relay × Prism × GlassWedge (3-Way Confluence) | Shape: LShape 8x8 | Exits: (3,0),(5,3) | Steps: 18 (rev 3)", false,
    ". . . . . . . .",
    ". Dbr . t2 Dtr Sv t3 .",
    "E . . \\ . Dbr . .",
    ". . . t2 . . . .",
    ". . . . _ _ _ _",
    ". . t3 . _ _ _ _",
    ". Dbr . . _ _ _ _",
    ". . . . _ _ _ _"),
```
</details>

<details><summary><b>#109 — 3W_Relay-Prism-Glass_A66_Predict_TShape_109</b> &nbsp;·&nbsp; Tier <b>A (66/100)</b> &nbsp;·&nbsp; <code>Predict</code> &nbsp;·&nbsp; <code>TShape 8x8</code></summary>

- **Asset Path**: `Assets/Levels/MyPuzzles/Bank/3_Confluences/Relay_x_Prism_x_GlassWedge/3W_Relay-Prism-Glass_A66_Predict_TShape_109.asset`
- **Score Breakdown**: Trace `25.6` + Mechanics `20.2` + Decision `20.5` = **`66/100`**
- **Simulated Exits**: `(2,7), (1,4)` (`21` steps, `4` revisited cells)

```text
_ _ _ _ . . . .
_ _ _ _ . . Dtr .
. . . . t1 Sv / .
. . . . . Dbr . .
. . / . . . . .
. . . . \ . t1 .
_ _ _ _ . . . .
_ _ _ _ . E . .
```

```csharp
new StoryStarterPanel("B109", "Relay × Prism × GlassWedge (3-Way Confluence)", StoryPanelKind.Predict,
    "[3W_Relay-Prism-Glass | Tier A 66/100] Wing: Relay × Prism × GlassWedge (3-Way Confluence) | Shape: TShape 8x8 | Exits: (2,7),(1,4) | Steps: 21 (rev 4)", false,
    "_ _ _ _ . . . .",
    "_ _ _ _ . . Dtr .",
    ". . . . t1 Sv / .",
    ". . . . . Dbr . .",
    ". . / . . . . .",
    ". . . . \\ . t1 .",
    "_ _ _ _ . . . .",
    "_ _ _ _ . E . ."),
```
</details>

---

## Central Singularity Core (4–5 Mechanics) (`4W_Core` — 46 Puzzles)

- **Folder**: `Assets/Levels/MyPuzzles/Bank/4_SingularityCore/` &nbsp;|&nbsp; **Panel Studio Search**: `4W_Core` &nbsp;|&nbsp; **Recommended Gate**: `Relay + Clockwork + Sleepers + GlassWedge`

| ID | Asset Name | Tier / Score | Kind | Shape & Size | Par / Exits | Steps (Rev) | Key Mechanics |
| :---: | :--- | :---: | :---: | :--- | :--- | :---: | :--- |
| `009` | `4W_Core_S97_Predict_Notch_009` | **S (`97`)** | `Predict` | `Notch` `9x9` | 2 exit(s): `(0,6),(8,5)` | `30` (`7`) | Splitter, DualRotator-CW+CCW, SleeperWakeup, Triangle, SelfCrossing, NonConvex-Notch, Rotated-270deg, InnerCourtyardEdge |
| `034` | `4W_Core_S97_Route_HShape_034` | **S (`97`)** | `Route` | `HShape` `9x9` | **Par 7** (`2` exit) | `25` (`4`) | DualTarget-Splitter, CCW-Rotator, SleeperWakeup, Triangle, SelfCrossing, NonConvex-HShape, InnerCourtyardEdge, UniqueOptimal |
| `066` | `4W_Core_S97_Route_TShape_066` | **S (`97`)** | `Route` | `TShape` `8x8` | **Par 6** (`2` exit) | `28` (`15`) | DualTarget-Splitter, CW-Rotator, SleeperWakeup, Triangle, SelfCrossing, NonConvex-TShape, Rotated-270deg, InnerCourtyardEdge, UniqueOptimal |
| `035` | `4W_Core_S95_Route_LShape_035` | **S (`95`)** | `Route` | `LShape` `9x9` | **Par 9** (`1` exit) | `25` (`8`) | CW-Rotator, SleeperWakeup, Teleporter, Triangle, SelfCrossing, NonConvex-LShape, Rotated-180deg, InnerCourtyardEdge, UniqueOptimal |
| `041` | `4W_Core_S95_Route_Notch_041` | **S (`95`)** | `Route` | `Notch` `9x9` | **Par 7** (`2` exit) | `30` (`10`) | DualTarget-Splitter, CW-Rotator, SleeperWakeup, Triangle, SelfCrossing, NonConvex-Notch, Rotated-90deg, InnerCourtyardEdge, UniqueOptimal |
| `081` | `4W_Core_S95_Predict_TShape_081` | **S (`95`)** | `Predict` | `TShape` `9x9` | 2 exit(s): `(0,6),(4,8)` | `26` (`9`) | Splitter, DualRotator-CW+CCW, SleeperPass, Triangle, SelfCrossing, NonConvex-TShape, Rotated-90deg, InnerCourtyardEdge |
| `067` | `4W_Core_S94_Predict_LShape_067` | **S (`94`)** | `Predict` | `LShape` `9x9` | 2 exit(s): `(1,8),(5,0)` | `29` (`7`) | Splitter, CCW-Rotator, SleeperWakeup, Directional, Triangle, SelfCrossing, NonConvex-LShape, Rotated-270deg, InnerCourtyardEdge |
| `073` | `4W_Core_S94_Route_Notch_073` | **S (`94`)** | `Route` | `Notch` `8x8` | **Par 6** (`2` exit) | `21` (`7`) | DualTarget-Splitter, CW-Rotator, SleeperPass, Triangle, SelfCrossing, NonConvex-Notch, Rotated-270deg, InnerCourtyardEdge, UniqueOptimal |
| `114` | `4W_Core_S94_Route_TShape_114` | **S (`94`)** | `Route` | `TShape` `9x9` | **Par 6** (`1` exit) | `25` (`8`) | CCW-Rotator, SleeperWakeup, Teleporter, Directional, Triangle, SelfCrossing, NonConvex-TShape, Rotated-270deg, InnerCourtyardEdge, UniqueOptimal |
| `123` | `4W_Core_S94_Predict_Notch_123` | **S (`94`)** | `Predict` | `Notch` `9x9` | 2 exit(s): `(0,2),(5,3)` | `23` (`7`) | Splitter, CCW-Rotator, SleeperWakeup, Directional, Triangle, SelfCrossing, NonConvex-Notch, Rotated-180deg, InnerCourtyardEdge |
| `036` | `5W_Core_S93_Predict_UShape_036` | **S (`93`)** | `Predict` | `UShape` `9x9` | 2 exit(s): `(8,2),(7,8)` | `25` (`7`) | Splitter, SleeperWakeup, Teleporter, Triangle, SelfCrossing, NonConvex-UShape, Rotated-270deg |
| `090` | `4W_Core_S93_Predict_UShape_090` | **S (`93`)** | `Predict` | `UShape` `9x9` | 2 exit(s): `(5,4),(7,8)` | `21` (`4`) | Splitter, DualRotator-CW+CCW, SleeperWakeup, Triangle, SelfCrossing, NonConvex-UShape, Rotated-90deg, InnerCourtyardEdge |
| `097` | `5W_Core_S93_Predict_Ring_097` | **S (`93`)** | `Predict` | `Ring` `8x8` | 2 exit(s): `(6,7),(1,7)` | `26` (`10`) | Splitter, CW-Rotator, SleeperPass, Teleporter, Triangle, SelfCrossing, NonConvex-Ring |
| `098` | `4W_Core_S93_Route_Notch_098` | **S (`93`)** | `Route` | `Notch` `8x8` | **Par 5** (`2` exit) | `23` (`7`) | DualTarget-Splitter, CW-Rotator, SleeperWakeup, Directional, Triangle, SelfCrossing, NonConvex-Notch, Rotated-270deg, InnerCourtyardEdge, UniqueOptimal |
| `105` | `4W_Core_S93_Predict_UShape_105` | **S (`93`)** | `Predict` | `UShape` `9x9` | 2 exit(s): `(7,0),(0,5)` | `25` (`6`) | Splitter, DualRotator-CW+CCW, SleeperWakeup, Triangle, SelfCrossing, NonConvex-UShape, Rotated-270deg, InnerCourtyardEdge |
| `132` | `4W_Core_S93_Predict_LShape_132` | **S (`93`)** | `Predict` | `LShape` `9x9` | 2 exit(s): `(7,0),(6,8)` | `22` (`5`) | Splitter, DualRotator-CW+CCW, SleeperWakeup, Triangle, SelfCrossing, NonConvex-LShape, Rotated-270deg, InnerCourtyardEdge |
| `001` | `4W_Core_S92_Route_Square_001` | **S (`92`)** | `Route` | `Square` `8x8` | **Par 5** (`1` exit) | `26` (`10`) | CW-Rotator, SleeperWakeup, Teleporter, Directional, Triangle, SelfCrossing, UniqueOptimal |
| `042` | `4W_Core_S92_Route_TShape_042` | **S (`92`)** | `Route` | `TShape` `8x8` | **Par 6** (`1` exit) | `26` (`7`) | CW-Rotator, SleeperWakeup, Teleporter, Triangle, SelfCrossing, NonConvex-TShape, Rotated-270deg, InnerCourtyardEdge |
| `049` | `5W_Core_S92_Predict_TShape_049` | **S (`92`)** | `Predict` | `TShape` `9x9` | 2 exit(s): `(0,3),(6,8)` | `25` (`4`) | Splitter, CW-Rotator, SleeperWakeup, Teleporter, Triangle, SelfCrossing, NonConvex-TShape, Rotated-180deg |
| `058` | `4W_Core_S92_Predict_Notch_058` | **S (`92`)** | `Predict` | `Notch` `9x9` | 2 exit(s): `(0,4),(0,7)` | `23` (`5`) | Splitter, CCW-Rotator, SleeperPass, Directional, Triangle, SelfCrossing, NonConvex-Notch, Rotated-270deg |
| `091` | `4W_Core_S92_Route_Cross_091` | **S (`92`)** | `Route` | `Cross` `8x8` | **Par 6** (`2` exit) | `19` (`4`) | DualTarget-Splitter, CCW-Rotator, SleeperWakeup, Directional, Triangle, SelfCrossing, NonConvex-Cross, InnerCourtyardEdge, UniqueOptimal |
| `002` | `4W_Core_S91_Predict_HShape_002` | **S (`91`)** | `Predict` | `HShape` `9x9` | 2 exit(s): `(0,7),(5,5)` | `23` (`3`) | Splitter, CCW-Rotator, SleeperWakeup, Triangle, SelfCrossing, NonConvex-HShape, InnerCourtyardEdge |
| `059` | `4W_Core_S90_Route_UShape_059` | **S (`90`)** | `Route` | `UShape` `9x9` | **Par 7** (`2` exit) | `19` (`4`) | DualTarget-Splitter, CW-Rotator, SleeperWakeup, Triangle, SelfCrossing, NonConvex-UShape, Rotated-90deg, InnerCourtyardEdge, UniqueOptimal |
| `115` | `4W_Core_S90_Predict_Cross_115` | **S (`90`)** | `Predict` | `Cross` `9x9` | 2 exit(s): `(0,3),(7,6)` | `24` (`4`) | Splitter, CW-Rotator, SleeperWakeup, Directional, Triangle, SelfCrossing, NonConvex-Cross, InnerCourtyardEdge |
| `003` | `4W_Core_S89_Route_TShape_003` | **S (`89`)** | `Route` | `TShape` `9x9` | **Par 4** (`2` exit) | `33` (`8`) | DualTarget-Splitter, CCW-Rotator, SleeperWakeup, Triangle, SelfCrossing, NonConvex-TShape, InnerCourtyardEdge, UniqueOptimal |
| `004` | `4W_Core_S89_Route_UShape_004` | **S (`89`)** | `Route` | `UShape` `8x8` | **Par 6** (`1` exit) | `19` (`5`) | CW-Rotator, SleeperWakeup, Directional, TunnelBounce, SelfCrossing, NonConvex-UShape, InnerCourtyardEdge, UniqueOptimal |
| `074` | `4W_Core_S88_Predict_HShape_074` | **S (`88`)** | `Predict` | `HShape` `9x9` | 2 exit(s): `(2,6),(8,6)` | `19` (`4`) | Splitter, CW-Rotator, SleeperWakeup, Directional, Triangle, SelfCrossing, NonConvex-HShape, Rotated-90deg, InnerCourtyardEdge |
| `083` | `4W_Core_S88_Route_LShape_083` | **S (`88`)** | `Route` | `LShape` `8x8` | **Par 6** (`1` exit) | `25` (`11`) | CCW-Rotator, SleeperWakeup, Teleporter, Directional, Triangle, SelfCrossing, NonConvex-LShape, Rotated-270deg, InnerCourtyardEdge, UniqueOptimal |
| `026` | `4W_Core_S87_Route_Ring_026` | **S (`87`)** | `Route` | `Ring` `8x8` | **Par 4** (`2` exit) | `21` (`8`) | DualTarget-Splitter, CCW-Rotator, SleeperPass, Triangle, SelfCrossing, NonConvex-Ring, InnerCourtyardEdge, UniqueOptimal |
| `068` | `4W_Core_S87_Route_Ring_068` | **S (`87`)** | `Route` | `Ring` `9x9` | **Par 6** (`1` exit) | `19` (`4`) | CCW-Rotator, SleeperWakeup, Teleporter, Directional, Triangle, SelfCrossing, NonConvex-Ring, InnerCourtyardEdge, UniqueOptimal |
| `099` | `4W_Core_S87_Route_HShape_099` | **S (`87`)** | `Route` | `HShape` `8x8` | **Par 7** (`2` exit) | `18` (`3`) | DualTarget-Splitter, CW-Rotator, SleeperWakeup, Triangle, SelfCrossing, NonConvex-HShape, Rotated-90deg, InnerCourtyardEdge, UniqueOptimal |
| `116` | `4W_Core_S87_Route_UShape_116` | **S (`87`)** | `Route` | `UShape` `8x8` | **Par 7** (`2` exit) | `17` (`3`) | DualTarget-Splitter, CCW-Rotator, SleeperWakeup, Directional, Triangle, SelfCrossing, NonConvex-UShape, Rotated-90deg, InnerCourtyardEdge, UniqueOptimal |
| `005` | `4W_Core_S86_Predict_Cross_005` | **S (`86`)** | `Predict` | `Cross` `8x8` | 2 exit(s): `(4,0),(3,7)` | `17` (`5`) | Splitter, CW-Rotator, SleeperWakeup, Teleporter, SelfCrossing, NonConvex-Cross |
| `011` | `4W_Core_S85_Predict_LShape_011` | **S (`85`)** | `Predict` | `LShape` `9x9` | 1 exit(s): `(8,7)` | `36` (`9`) | SingleBeam-Labyrinth, DualRotator-CW+CCW, SleeperWakeup, Teleporter, Triangle, SelfCrossing, NonConvex-LShape, Rotated-270deg |
| `018` | `4W_Core_S85_Predict_Ring_018` | **S (`85`)** | `Predict` | `Ring` `9x9` | 2 exit(s): `(1,0),(3,6)` | `19` (`4`) | Splitter, CCW-Rotator, SleeperWakeup, Triangle, SelfCrossing, NonConvex-Ring, InnerCourtyardEdge |
| `006` | `5W_Core_S83_Predict_Ring_006` | **S (`83`)** | `Predict` | `Ring` `9x9` | 2 exit(s): `(7,8),(1,8)` | `21` (`2`) | Splitter, CW-Rotator, SleeperPass, Teleporter, Directional, SelfCrossing, NonConvex-Ring, InnerCourtyardEdge |
| `043` | `4W_Core_S83_Predict_Ring_043` | **S (`83`)** | `Predict` | `Ring` `8x8` | 2 exit(s): `(2,4),(7,6)` | `14` (`3`) | Splitter, CW-Rotator, SleeperPass, Triangle, SelfCrossing, NonConvex-Ring, InnerCourtyardEdge |
| `019` | `4W_Core_S82_Route_Cross_019` | **S (`82`)** | `Route` | `Cross` `8x8` | **Par 7** (`2` exit) | `15` (`2`) | DualTarget-Splitter, CW-Rotator, Directional, Triangle, SelfCrossing, NonConvex-Cross, InnerCourtyardEdge, UniqueOptimal |
| `084` | `4W_Core_S82_Route_UShape_084` | **S (`82`)** | `Route` | `UShape` `8x8` | **Par 4** (`2` exit) | `22` (`4`) | DualTarget-Splitter, CCW-Rotator, SleeperWakeup, Triangle, SelfCrossing, NonConvex-UShape, Rotated-180deg, UniqueOptimal |
| `020` | `4W_Core_S81_Branch_TShape_020` | **S (`81`)** | `Branch` | `TShape` `8x8` | **Branch** (`3` @ `5/4/3t`) | `20` (`7`) | CW-Rotator, SleeperWakeup, Teleporter, Triangle, SelfCrossing, NonConvex-TShape, Rotated-90deg, InnerCourtyardEdge, 3-WayBranch |
| `028` | `4W_Core_S80_Predict_TShape_028` | **S (`80`)** | `Predict` | `TShape` `8x8` | 2 exit(s): `(0,2),(7,1)` | `17` (`4`) | Splitter, DualRotator-CW+CCW, SleeperWakeup, Triangle, SelfCrossing, NonConvex-TShape, Rotated-270deg |
| `069` | `4W_Core_A73_Predict_Square_069` | **A (`73`)** | `Predict` | `Square` `8x8` | 2 exit(s): `(0,1),(6,0)` | `25` (`3`) | Splitter, CW-Rotator, Teleporter, SelfCrossing |
| `046` | `4W_Core_A66_Predict_Square_046` | **A (`66`)** | `Predict` | `Square` `8x8` | 2 exit(s): `(0,6),(7,6)` | `16` (`1`) | Splitter, CW-Rotator, Directional, TunnelBounce, SelfCrossing |
| `094` | `4W_Core_A66_Predict_Square_094` | **A (`66`)** | `Predict` | `Square` `7x7` | 2 exit(s): `(2,0),(2,6)` | `16` (`3`) | Splitter, CCW-Rotator, Directional, TunnelBounce, SelfCrossing |
| `022` | `4W_Core_A65_Predict_UShape_022` | **A (`65`)** | `Predict` | `UShape` `7x7` | 2 exit(s): `(0,1),(4,2)` | `10` (`0`) | Splitter, DualRotator-CW+CCW, NonConvex-UShape, Rotated-180deg, InnerCourtyardEdge |
| `023` | `4W_Core_A63_Route_HShape_023` | **A (`63`)** | `Route` | `HShape` `7x7` | **Par 4** (`2` exit) | `10` (`0`) | DualTarget-Splitter, DualRotator-CW+CCW, SleeperPass, Triangle, NonConvex-HShape, Rotated-90deg, InnerCourtyardEdge, UniqueOptimal |

<details><summary><b>#009 — 4W_Core_S97_Predict_Notch_009</b> &nbsp;·&nbsp; Tier <b>S (97/100)</b> &nbsp;·&nbsp; <code>Predict</code> &nbsp;·&nbsp; <code>Notch 9x9</code></summary>

- **Asset Path**: `Assets/Levels/MyPuzzles/Bank/4_SingularityCore/4W_Core_S97_Predict_Notch_009.asset`
- **Score Breakdown**: Trace `30` + Mechanics `35` + Decision `32` = **`97/100`**
- **Simulated Exits**: `(0,6), (8,5)` (`30` steps, `7` revisited cells)

```text
_ _ _ . . . . . .
_ _ _ . . a/ r . .
_ _ _ . r . r . .
_ _ _ E . . S< a\ .
_ _ _ . . . a\ . .
. . . . Ttl \ a\ / .
. . Tbl R a/ . / . .
. . / . . Ttl . . .
. . . . . . . . .
```

```csharp
new StoryStarterPanel("B009", "Central Singularity Core (4–5 Mechanics)", StoryPanelKind.Predict,
    "[4W_Core | Tier S 97/100] Wing: Singularity Core (4-Spoke: Clockwork × Prism × Sleepers × GlassWedge) | Shape: Notch 9x9 | Exits: (0,6),(8,5) | Steps: 30 (rev 7)", false,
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
</details>

<details><summary><b>#034 — 4W_Core_S97_Route_HShape_034</b> &nbsp;·&nbsp; Tier <b>S (97/100)</b> &nbsp;·&nbsp; <code>Route</code> &nbsp;·&nbsp; <code>HShape 9x9</code></summary>

- **Asset Path**: `Assets/Levels/MyPuzzles/Bank/4_SingularityCore/4W_Core_S97_Route_HShape_034.asset`
- **Score Breakdown**: Trace `28.2` + Mechanics `35` + Decision `33.5` = **`97/100`**
- **Solution**: **Par `7`** — turn `(3,6), (4,6), (7,1)` → Targets `(2,2), (7,0)` (`1024` arrangements)

```text
. . . _ _ _ . E .
. . . _ _ _ . r .
. \ X _ _ _ . . .
. . . . . . Ttl a/ .
. S^ . . . . Tbr . .
. . \ . . . . . .
. . . _ _ _ . r .
X / . _ _ _ . Tbl .
. . . _ _ _ . . .
```

```csharp
new StoryStarterPanel("B034", "Central Singularity Core (4–5 Mechanics)", StoryPanelKind.Route,
    "[4W_Core | Tier S 97/100] Wing: Singularity Core (4-Spoke: Clockwork × Prism × Sleepers × GlassWedge) | Shape: HShape 9x9 | Par: 7 (turn (3,6),(4,6),(7,1)) -> (2,2),(7,0) | Steps: 25 (rev 4)", false,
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
</details>

<details><summary><b>#066 — 4W_Core_S97_Route_TShape_066</b> &nbsp;·&nbsp; Tier <b>S (97/100)</b> &nbsp;·&nbsp; <code>Route</code> &nbsp;·&nbsp; <code>TShape 8x8</code></summary>

- **Asset Path**: `Assets/Levels/MyPuzzles/Bank/4_SingularityCore/4W_Core_S97_Route_TShape_066.asset`
- **Score Breakdown**: Trace `30` + Mechanics `35` + Decision `32.2` = **`97/100`**
- **Solution**: **Par `6`** — turn `(1,2), (2,1), (6,1), (6,2)` → Targets `(1,3), (2,0)` (`256` arrangements)

```text
. . . . _ _ _ _
. . Ttl X _ _ _ _
X / a\ . . . . .
E R Sv . / . . .
. . . . . . . .
. . . . . . . .
. \ Tbr . _ _ _ _
. . . . _ _ _ _
```

```csharp
new StoryStarterPanel("B066", "Central Singularity Core (4–5 Mechanics)", StoryPanelKind.Route,
    "[4W_Core | Tier S 97/100] Wing: Singularity Core (4-Spoke: Clockwork × Prism × Sleepers × GlassWedge) | Shape: TShape 8x8 | Par: 6 (turn (1,2),(2,1),(6,1),(6,2)) -> (1,3),(2,0) | Steps: 28 (rev 15)", false,
    ". . . . _ _ _ _",
    ". . Ttl X _ _ _ _",
    "X / a\\ . . . . .",
    "E R Sv . / . . .",
    ". . . . . . . .",
    ". . . . . . . .",
    ". \\ Tbr . _ _ _ _",
    ". . . . _ _ _ _"),
```
</details>

<details><summary><b>#035 — 4W_Core_S95_Route_LShape_035</b> &nbsp;·&nbsp; Tier <b>S (95/100)</b> &nbsp;·&nbsp; <code>Route</code> &nbsp;·&nbsp; <code>LShape 9x9</code></summary>

- **Asset Path**: `Assets/Levels/MyPuzzles/Bank/4_SingularityCore/4W_Core_S95_Route_LShape_035.asset`
- **Score Breakdown**: Trace `28.2` + Mechanics `35` + Decision `32.2` = **`95/100`**
- **Solution**: **Par `9`** — turn `(1,6), (2,6), (4,7), (6,7)` → Targets `(1,0)` (`256` arrangements)

```text
. . . . . . . . .
X . . . a\ . Tbl . .
. . . . . . Tbr t0 .
. . . . . . R . .
. . . . . R t0 a/ .
_ _ _ _ . . . . .
_ _ _ _ E . R Tbr .
_ _ _ _ . . . . .
_ _ _ _ . . . . .
```

```csharp
new StoryStarterPanel("B035", "Central Singularity Core (4–5 Mechanics)", StoryPanelKind.Route,
    "[4W_Core | Tier S 95/100] Wing: Singularity Core (4-Spoke: Relay × Clockwork × Sleepers × GlassWedge) | Shape: LShape 9x9 | Par: 9 (turn (1,6),(2,6),(4,7),(6,7)) -> (1,0) | Steps: 25 (rev 8)", false,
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
</details>

<details><summary><b>#041 — 4W_Core_S95_Route_Notch_041</b> &nbsp;·&nbsp; Tier <b>S (95/100)</b> &nbsp;·&nbsp; <code>Route</code> &nbsp;·&nbsp; <code>Notch 9x9</code></summary>

- **Asset Path**: `Assets/Levels/MyPuzzles/Bank/4_SingularityCore/4W_Core_S95_Route_Notch_041.asset`
- **Score Breakdown**: Trace `30` + Mechanics `31.9` + Decision `32.8` = **`95/100`**
- **Solution**: **Par `7`** — turn `(1,7), (2,2), (2,6), (7,2)` → Targets `(1,0), (3,7)` (`512` arrangements)

```text
. . . . . . . . .
X . . . . R Sv Ttr .
. . \ . . . a\ . E
. . . a\ a/ a\ . X .
. . . . . . _ _ _
. . . . . . _ _ _
. . . . . . _ _ _
. R Tbr . . . _ _ _
. . . . . . _ _ _
```

```csharp
new StoryStarterPanel("B041", "Central Singularity Core (4–5 Mechanics)", StoryPanelKind.Route,
    "[4W_Core | Tier S 95/100] Wing: Singularity Core (4-Spoke: Clockwork × Prism × Sleepers × GlassWedge) | Shape: Notch 9x9 | Par: 7 (turn (1,7),(2,2),(2,6),(7,2)) -> (1,0),(3,7) | Steps: 30 (rev 10)", false,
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
</details>

<details><summary><b>#081 — 4W_Core_S95_Predict_TShape_081</b> &nbsp;·&nbsp; Tier <b>S (95/100)</b> &nbsp;·&nbsp; <code>Predict</code> &nbsp;·&nbsp; <code>TShape 9x9</code></summary>

- **Asset Path**: `Assets/Levels/MyPuzzles/Bank/4_SingularityCore/4W_Core_S95_Predict_TShape_081.asset`
- **Score Breakdown**: Trace `28.9` + Mechanics `35` + Decision `31.2` = **`95/100`**
- **Simulated Exits**: `(0,6), (4,8)` (`26` steps, `9` revisited cells)

```text
_ _ _ _ _ . . . .
_ _ _ _ _ . R R .
. . . E . . . . .
. . . . R . r . .
. . / S^ . . . a\ .
. Tbl Tbl . . r Ttr . .
. . . . . a\ . . .
_ _ _ _ _ . . . .
_ _ _ _ _ . . . .
```

```csharp
new StoryStarterPanel("B081", "Central Singularity Core (4–5 Mechanics)", StoryPanelKind.Predict,
    "[4W_Core | Tier S 95/100] Wing: Singularity Core (4-Spoke: Clockwork × Prism × Sleepers × GlassWedge) | Shape: TShape 9x9 | Exits: (0,6),(4,8) | Steps: 26 (rev 9)", false,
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
</details>

<details><summary><b>#067 — 4W_Core_S94_Predict_LShape_067</b> &nbsp;·&nbsp; Tier <b>S (94/100)</b> &nbsp;·&nbsp; <code>Predict</code> &nbsp;·&nbsp; <code>LShape 9x9</code></summary>

- **Asset Path**: `Assets/Levels/MyPuzzles/Bank/4_SingularityCore/4W_Core_S94_Predict_LShape_067.asset`
- **Score Breakdown**: Trace `30` + Mechanics `35` + Decision `29.5` = **`94/100`**
- **Simulated Exits**: `(1,8), (5,0)` (`29` steps, `7` revisited cells)

```text
_ _ _ _ . . . . .
_ _ _ _ . . . Ttl .
_ _ _ _ E . . S< .
_ _ _ _ . . r . .
. . . . . . r r .
. . . r . . . a/ .
. Tbl . Ttl . . . . .
. . . Dtl . . . Dbl .
. . . . . . . . .
```

```csharp
new StoryStarterPanel("B067", "Central Singularity Core (4–5 Mechanics)", StoryPanelKind.Predict,
    "[4W_Core | Tier S 94/100] Wing: Singularity Core (4-Spoke: Clockwork × Prism × Sleepers × GlassWedge) | Shape: LShape 9x9 | Exits: (1,8),(5,0) | Steps: 29 (rev 7)", false,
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
</details>

<details><summary><b>#073 — 4W_Core_S94_Route_Notch_073</b> &nbsp;·&nbsp; Tier <b>S (94/100)</b> &nbsp;·&nbsp; <code>Route</code> &nbsp;·&nbsp; <code>Notch 8x8</code></summary>

- **Asset Path**: `Assets/Levels/MyPuzzles/Bank/4_SingularityCore/4W_Core_S94_Route_Notch_073.asset`
- **Score Breakdown**: Trace `25.6` + Mechanics `35` + Decision `32.8` = **`94/100`**
- **Solution**: **Par `6`** — turn `(1,6), (2,4), (4,5), (4,6)` → Targets `(1,2), (7,5)` (`512` arrangements)

```text
_ _ . . . . . .
_ _ X a/ S> . Ttr .
_ _ . . \ . R E
_ _ . . . . . .
. . . . . \ Ttr .
. . . Ttr . . . .
. . . . . . . .
. . . . . X . .
```

```csharp
new StoryStarterPanel("B073", "Central Singularity Core (4–5 Mechanics)", StoryPanelKind.Route,
    "[4W_Core | Tier S 94/100] Wing: Singularity Core (4-Spoke: Clockwork × Prism × Sleepers × GlassWedge) | Shape: Notch 8x8 | Par: 6 (turn (1,6),(2,4),(4,5),(4,6)) -> (1,2),(7,5) | Steps: 21 (rev 7)", false,
    "_ _ . . . . . .",
    "_ _ X a/ S> . Ttr .",
    "_ _ . . \\ . R E",
    "_ _ . . . . . .",
    ". . . . . \\ Ttr .",
    ". . . Ttr . . . .",
    ". . . . . . . .",
    ". . . . . X . ."),
```
</details>

<details><summary><b>#114 — 4W_Core_S94_Route_TShape_114</b> &nbsp;·&nbsp; Tier <b>S (94/100)</b> &nbsp;·&nbsp; <code>Route</code> &nbsp;·&nbsp; <code>TShape 9x9</code></summary>

- **Asset Path**: `Assets/Levels/MyPuzzles/Bank/4_SingularityCore/4W_Core_S94_Route_TShape_114.asset`
- **Score Breakdown**: Trace `28.2` + Mechanics `35` + Decision `30.2` = **`94/100`**
- **Solution**: **Par `6`** — turn `(4,7), (5,1), (5,6)` → Targets `(4,0)` (`32` arrangements)

```text
. . . . _ _ _ _ _
. . . . _ _ _ _ _
. . . . . . . E .
. . . . . . t2 . .
X . . . . . r a/ .
. Ttl . . . . Dtl t2 .
. . . . . . . . .
. . . . _ _ _ _ _
. . . . _ _ _ _ _
```

```csharp
new StoryStarterPanel("B114", "Central Singularity Core (4–5 Mechanics)", StoryPanelKind.Route,
    "[4W_Core | Tier S 94/100] Wing: Singularity Core (4-Spoke: Relay × Clockwork × Sleepers × GlassWedge) | Shape: TShape 9x9 | Par: 6 (turn (4,7),(5,1),(5,6)) -> (4,0) | Steps: 25 (rev 8)", false,
    ". . . . _ _ _ _ _",
    ". . . . _ _ _ _ _",
    ". . . . . . . E .",
    ". . . . . . t2 . .",
    "X . . . . . r a/ .",
    ". Ttl . . . . Dtl t2 .",
    ". . . . . . . . .",
    ". . . . _ _ _ _ _",
    ". . . . _ _ _ _ _"),
```
</details>

<details><summary><b>#123 — 4W_Core_S94_Predict_Notch_123</b> &nbsp;·&nbsp; Tier <b>S (94/100)</b> &nbsp;·&nbsp; <code>Predict</code> &nbsp;·&nbsp; <code>Notch 9x9</code></summary>

- **Asset Path**: `Assets/Levels/MyPuzzles/Bank/4_SingularityCore/4W_Core_S94_Predict_Notch_123.asset`
- **Score Breakdown**: Trace `27` + Mechanics `35` + Decision `32` = **`94/100`**
- **Simulated Exits**: `(0,2), (5,3)` (`23` steps, `7` revisited cells)

```text
. . . . . . . . .
. . Dbl r . . . . .
. . r Dtl . . . . .
. . S> . \ . . Ttr .
. Dtr Dtl a\ Tbl . . . E
. . . . . . . . .
_ _ _ _ _ . . . .
_ _ _ _ _ . \ . .
_ _ _ _ _ . . . .
```

```csharp
new StoryStarterPanel("B123", "Central Singularity Core (4–5 Mechanics)", StoryPanelKind.Predict,
    "[4W_Core | Tier S 94/100] Wing: Singularity Core (4-Spoke: Clockwork × Prism × Sleepers × GlassWedge) | Shape: Notch 9x9 | Exits: (0,2),(5,3) | Steps: 23 (rev 7)", false,
    ". . . . . . . . .",
    ". . Dbl r . . . . .",
    ". . r Dtl . . . . .",
    ". . S> . \\ . . Ttr .",
    ". Dtr Dtl a\\ Tbl . . . E",
    ". . . . . . . . .",
    "_ _ _ _ _ . . . .",
    "_ _ _ _ _ . \\ . .",
    "_ _ _ _ _ . . . ."),
```
</details>

<details><summary><b>#036 — 5W_Core_S93_Predict_UShape_036</b> &nbsp;·&nbsp; Tier <b>S (93/100)</b> &nbsp;·&nbsp; <code>Predict</code> &nbsp;·&nbsp; <code>UShape 9x9</code></summary>

- **Asset Path**: `Assets/Levels/MyPuzzles/Bank/4_SingularityCore/5W_Core_S93_Predict_UShape_036.asset`
- **Score Breakdown**: Trace `28.2` + Mechanics `35` + Decision `29.5` = **`93/100`**
- **Simulated Exits**: `(8,2), (7,8)` (`25` steps, `7` revisited cells)

```text
. . . . . . . . .
. . . . . . . . .
. . . . . Ttl Sv t2 .
_ _ _ _ . t2 a\ . .
_ _ _ _ . . a\ t3 .
_ _ _ _ . . . R .
. . . . . R . R .
. . t3 . . . . . .
. . . . . . E . .
```

```csharp
new StoryStarterPanel("B036", "Central Singularity Core (4–5 Mechanics)", StoryPanelKind.Predict,
    "[5W_Core | Tier S 93/100] Wing: Singularity Core (5-Spoke: Relay × Clockwork × Prism × Sleepers × GlassWedge) | Shape: UShape 9x9 | Exits: (8,2),(7,8) | Steps: 25 (rev 7)", false,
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
</details>

<details><summary><b>#090 — 4W_Core_S93_Predict_UShape_090</b> &nbsp;·&nbsp; Tier <b>S (93/100)</b> &nbsp;·&nbsp; <code>Predict</code> &nbsp;·&nbsp; <code>UShape 9x9</code></summary>

- **Asset Path**: `Assets/Levels/MyPuzzles/Bank/4_SingularityCore/4W_Core_S93_Predict_UShape_090.asset`
- **Score Breakdown**: Trace `25.6` + Mechanics `35` + Decision `32` = **`93/100`**
- **Simulated Exits**: `(5,4), (7,8)` (`21` steps, `4` revisited cells)

```text
. . . . . . . . .
. Tbr Ttr . . . . . .
. . . . . . . . .
. . . . . _ _ _ _
. . Tbr . . _ _ _ _
. a\ . R . _ _ _ _
. . r . r . E . .
. Tbl . . . R S^ r .
. . . . . . . . .
```

```csharp
new StoryStarterPanel("B090", "Central Singularity Core (4–5 Mechanics)", StoryPanelKind.Predict,
    "[4W_Core | Tier S 93/100] Wing: Singularity Core (4-Spoke: Clockwork × Prism × Sleepers × GlassWedge) | Shape: UShape 9x9 | Exits: (5,4),(7,8) | Steps: 21 (rev 4)", false,
    ". . . . . . . . .",
    ". Tbr Ttr . . . . . .",
    ". . . . . . . . .",
    ". . . . . _ _ _ _",
    ". . Tbr . . _ _ _ _",
    ". a\\ . R . _ _ _ _",
    ". . r . r . E . .",
    ". Tbl . . . R S^ r .",
    ". . . . . . . . ."),
```
</details>

<details><summary><b>#097 — 5W_Core_S93_Predict_Ring_097</b> &nbsp;·&nbsp; Tier <b>S (93/100)</b> &nbsp;·&nbsp; <code>Predict</code> &nbsp;·&nbsp; <code>Ring 8x8</code></summary>

- **Asset Path**: `Assets/Levels/MyPuzzles/Bank/4_SingularityCore/5W_Core_S93_Predict_Ring_097.asset`
- **Score Breakdown**: Trace `28.9` + Mechanics `35` + Decision `28.7` = **`93/100`**
- **Simulated Exits**: `(6,7), (1,7)` (`26` steps, `10` revisited cells)

```text
. . . . E . . .
. Ttl . . S^ . a\ .
. . . . . R . .
. . . _ _ . . .
. R . _ _ . . .
. . . . . . Ttr .
. Ttl . t1 Ttr . t1 .
. . . . . . . .
```

```csharp
new StoryStarterPanel("B097", "Central Singularity Core (4–5 Mechanics)", StoryPanelKind.Predict,
    "[5W_Core | Tier S 93/100] Wing: Singularity Core (5-Spoke: Relay × Clockwork × Prism × Sleepers × GlassWedge) | Shape: Ring 8x8 | Exits: (6,7),(1,7) | Steps: 26 (rev 10)", false,
    ". . . . E . . .",
    ". Ttl . . S^ . a\\ .",
    ". . . . . R . .",
    ". . . _ _ . . .",
    ". R . _ _ . . .",
    ". . . . . . Ttr .",
    ". Ttl . t1 Ttr . t1 .",
    ". . . . . . . ."),
```
</details>

<details><summary><b>#098 — 4W_Core_S93_Route_Notch_098</b> &nbsp;·&nbsp; Tier <b>S (93/100)</b> &nbsp;·&nbsp; <code>Route</code> &nbsp;·&nbsp; <code>Notch 8x8</code></summary>

- **Asset Path**: `Assets/Levels/MyPuzzles/Bank/4_SingularityCore/4W_Core_S93_Route_Notch_098.asset`
- **Score Breakdown**: Trace `27` + Mechanics `35` + Decision `30.6` = **`93/100`**
- **Solution**: **Par `5`** — turn `(6,1), (6,5)` → Targets `(0,5), (4,1)` (`2048` arrangements)

```text
_ _ . . . X . .
_ _ . Tbr . . . .
_ _ . . . . a\ .
_ _ . Tbr . R . .
. X . . . . R .
. . . . . a\ . .
. Ttl . a\ Sv Dbl . .
. . . . E . . .
```

```csharp
new StoryStarterPanel("B098", "Central Singularity Core (4–5 Mechanics)", StoryPanelKind.Route,
    "[4W_Core | Tier S 93/100] Wing: Singularity Core (4-Spoke: Clockwork × Prism × Sleepers × GlassWedge) | Shape: Notch 8x8 | Par: 5 (turn (6,1),(6,5)) -> (0,5),(4,1) | Steps: 23 (rev 7)", false,
    "_ _ . . . X . .",
    "_ _ . Tbr . . . .",
    "_ _ . . . . a\\ .",
    "_ _ . Tbr . R . .",
    ". X . . . . R .",
    ". . . . . a\\ . .",
    ". Ttl . a\\ Sv Dbl . .",
    ". . . . E . . ."),
```
</details>

<details><summary><b>#105 — 4W_Core_S93_Predict_UShape_105</b> &nbsp;·&nbsp; Tier <b>S (93/100)</b> &nbsp;·&nbsp; <code>Predict</code> &nbsp;·&nbsp; <code>UShape 9x9</code></summary>

- **Asset Path**: `Assets/Levels/MyPuzzles/Bank/4_SingularityCore/4W_Core_S93_Predict_UShape_105.asset`
- **Score Breakdown**: Trace `28.2` + Mechanics `35` + Decision `29.5` = **`93/100`**
- **Simulated Exits**: `(7,0), (0,5)` (`25` steps, `6` revisited cells)

```text
. . . . . . . . .
. R . . \ . . . .
. . . . a\ . . . .
_ _ _ _ . . . Ttr .
_ _ _ _ . . . . .
_ _ _ _ . . . R .
. . E . . a\ . . .
. r S^ . . a/ R / .
. . . . . . . . .
```

```csharp
new StoryStarterPanel("B105", "Central Singularity Core (4–5 Mechanics)", StoryPanelKind.Predict,
    "[4W_Core | Tier S 93/100] Wing: Singularity Core (4-Spoke: Clockwork × Prism × Sleepers × GlassWedge) | Shape: UShape 9x9 | Exits: (7,0),(0,5) | Steps: 25 (rev 6)", false,
    ". . . . . . . . .",
    ". R . . \\ . . . .",
    ". . . . a\\ . . . .",
    "_ _ _ _ . . . Ttr .",
    "_ _ _ _ . . . . .",
    "_ _ _ _ . . . R .",
    ". . E . . a\\ . . .",
    ". r S^ . . a/ R / .",
    ". . . . . . . . ."),
```
</details>

<details><summary><b>#132 — 4W_Core_S93_Predict_LShape_132</b> &nbsp;·&nbsp; Tier <b>S (93/100)</b> &nbsp;·&nbsp; <code>Predict</code> &nbsp;·&nbsp; <code>LShape 9x9</code></summary>

- **Asset Path**: `Assets/Levels/MyPuzzles/Bank/4_SingularityCore/4W_Core_S93_Predict_LShape_132.asset`
- **Score Breakdown**: Trace `26.3` + Mechanics `35` + Decision `32` = **`93/100`**
- **Simulated Exits**: `(7,0), (6,8)` (`22` steps, `5` revisited cells)

```text
_ _ _ _ . . . . .
_ _ _ _ . . . . .
_ _ _ _ . . . . .
_ _ _ _ . . . . .
. . E . . Ttr . a\ .
. r . . \ . . / .
. . . . . . / a\ .
. r S^ . a/ . R Tbl .
. . . . . . . . .
```

```csharp
new StoryStarterPanel("B132", "Central Singularity Core (4–5 Mechanics)", StoryPanelKind.Predict,
    "[4W_Core | Tier S 93/100] Wing: Singularity Core (4-Spoke: Clockwork × Prism × Sleepers × GlassWedge) | Shape: LShape 9x9 | Exits: (7,0),(6,8) | Steps: 22 (rev 5)", false,
    "_ _ _ _ . . . . .",
    "_ _ _ _ . . . . .",
    "_ _ _ _ . . . . .",
    "_ _ _ _ . . . . .",
    ". . E . . Ttr . a\\ .",
    ". r . . \\ . . / .",
    ". . . . . . / a\\ .",
    ". r S^ . a/ . R Tbl .",
    ". . . . . . . . ."),
```
</details>

<details><summary><b>#001 — 4W_Core_S92_Route_Square_001</b> &nbsp;·&nbsp; Tier <b>S (92/100)</b> &nbsp;·&nbsp; <code>Route</code> &nbsp;·&nbsp; <code>Square 8x8</code></summary>

- **Asset Path**: `Assets/Levels/MyPuzzles/Bank/4_SingularityCore/4W_Core_S92_Route_Square_001.asset`
- **Score Breakdown**: Trace `28.9` + Mechanics `34.3` + Decision `28.7` = **`92/100`**
- **Solution**: **Par `5`** — turn `(5,4), (5,5), (5,6)` → Targets `(0,5)` (`256` arrangements)

```text
. . . . . X . .
. . . . \ . . .
. / . . . R . .
. . . . . . . .
. . Ttl . . . t0 .
. . t0 R Dbr a/ \ .
. . . . . . . .
. . . . E . . .
```

```csharp
new StoryStarterPanel("B001", "Central Singularity Core (4–5 Mechanics)", StoryPanelKind.Route,
    "[4W_Core | Tier S 92/100] Wing: Singularity Core (4-Spoke: Relay × Clockwork × Sleepers × GlassWedge) | Shape: Square 8x8 | Par: 5 (turn (5,4),(5,5),(5,6)) -> (0,5) | Steps: 26 (rev 10)", false,
    ". . . . . X . .",
    ". . . . \\ . . .",
    ". / . . . R . .",
    ". . . . . . . .",
    ". . Ttl . . . t0 .",
    ". . t0 R Dbr a/ \\ .",
    ". . . . . . . .",
    ". . . . E . . ."),
```
</details>

<details><summary><b>#042 — 4W_Core_S92_Route_TShape_042</b> &nbsp;·&nbsp; Tier <b>S (92/100)</b> &nbsp;·&nbsp; <code>Route</code> &nbsp;·&nbsp; <code>TShape 8x8</code></summary>

- **Asset Path**: `Assets/Levels/MyPuzzles/Bank/4_SingularityCore/4W_Core_S92_Route_TShape_042.asset`
- **Score Breakdown**: Trace `28.9` + Mechanics `35` + Decision `27.9` = **`92/100`**
- **Solution**: **Par `6`** — turn `(3,1), (3,2), (3,3)` → Targets `(6,3)` (`64` arrangements)

```text
. . . . _ _ _ _
. t1 . . _ _ _ _
. R a\ . . . . .
. Ttr Dbl a\ . . . E
. . . . R . . .
. . . . . . . .
. t1 . X _ _ _ _
. . . . _ _ _ _
```

```csharp
new StoryStarterPanel("B042", "Central Singularity Core (4–5 Mechanics)", StoryPanelKind.Route,
    "[4W_Core | Tier S 92/100] Wing: Singularity Core (4-Spoke: Relay × Clockwork × Sleepers × GlassWedge) | Shape: TShape 8x8 | Par: 6 (turn (3,1),(3,2),(3,3)) -> (6,3) | Steps: 26 (rev 7)", false,
    ". . . . _ _ _ _",
    ". t1 . . _ _ _ _",
    ". R a\\ . . . . .",
    ". Ttr Dbl a\\ . . . E",
    ". . . . R . . .",
    ". . . . . . . .",
    ". t1 . X _ _ _ _",
    ". . . . _ _ _ _"),
```
</details>

<details><summary><b>#049 — 5W_Core_S92_Predict_TShape_049</b> &nbsp;·&nbsp; Tier <b>S (92/100)</b> &nbsp;·&nbsp; <code>Predict</code> &nbsp;·&nbsp; <code>TShape 9x9</code></summary>

- **Asset Path**: `Assets/Levels/MyPuzzles/Bank/4_SingularityCore/5W_Core_S92_Predict_TShape_049.asset`
- **Score Breakdown**: Trace `28.2` + Mechanics `35` + Decision `28.7` = **`92/100`**
- **Simulated Exits**: `(0,3), (6,8)` (`25` steps, `4` revisited cells)

```text
_ _ . . . E . _ _
_ _ . . . . . _ _
_ _ . a\ Ttr . . _ _
_ _ . . . . . _ _
_ _ . . . . . _ _
. . Ttr . . . . . .
. Tbr t2 . . S^ . R .
. Tbr a\ t2 . R . . .
. . . . . . . . .
```

```csharp
new StoryStarterPanel("B049", "Central Singularity Core (4–5 Mechanics)", StoryPanelKind.Predict,
    "[5W_Core | Tier S 92/100] Wing: Singularity Core (5-Spoke: Relay × Clockwork × Prism × Sleepers × GlassWedge) | Shape: TShape 9x9 | Exits: (0,3),(6,8) | Steps: 25 (rev 4)", false,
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
</details>

<details><summary><b>#058 — 4W_Core_S92_Predict_Notch_058</b> &nbsp;·&nbsp; Tier <b>S (92/100)</b> &nbsp;·&nbsp; <code>Predict</code> &nbsp;·&nbsp; <code>Notch 9x9</code></summary>

- **Asset Path**: `Assets/Levels/MyPuzzles/Bank/4_SingularityCore/4W_Core_S92_Predict_Notch_058.asset`
- **Score Breakdown**: Trace `27` + Mechanics `33.1` + Decision `32` = **`92/100`**
- **Simulated Exits**: `(0,4), (0,7)` (`23` steps, `5` revisited cells)

```text
_ _ _ . . . . . .
_ _ _ . a\ . r . .
_ _ _ . Ttl r Sv Dbr .
_ _ _ . . . . . .
_ _ _ . . r . . .
. . . . . . . . .
. . . a\ . . . r .
. . a\ . . . . Tbl .
. . . . . . E . .
```

```csharp
new StoryStarterPanel("B058", "Central Singularity Core (4–5 Mechanics)", StoryPanelKind.Predict,
    "[4W_Core | Tier S 92/100] Wing: Singularity Core (4-Spoke: Clockwork × Prism × Sleepers × GlassWedge) | Shape: Notch 9x9 | Exits: (0,4),(0,7) | Steps: 23 (rev 5)", false,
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
</details>

<details><summary><b>#091 — 4W_Core_S92_Route_Cross_091</b> &nbsp;·&nbsp; Tier <b>S (92/100)</b> &nbsp;·&nbsp; <code>Route</code> &nbsp;·&nbsp; <code>Cross 8x8</code></summary>

- **Asset Path**: `Assets/Levels/MyPuzzles/Bank/4_SingularityCore/4W_Core_S92_Route_Cross_091.asset`
- **Score Breakdown**: Trace `24.4` + Mechanics `34.3` + Decision `33.5` = **`92/100`**
- **Solution**: **Par `6`** — turn `(2,4), (3,6), (4,4), (4,6)` → Targets `(2,1), (4,0)` (`1024` arrangements)

```text
_ _ . E . . _ _
_ _ . . . . _ _
. X . . Ttr . . .
. . a\ . . . Tbr .
X r . S^ a\ . Dtl .
. . . . . . . .
_ _ . . Dtl . _ _
_ _ . . . . _ _
```

```csharp
new StoryStarterPanel("B091", "Central Singularity Core (4–5 Mechanics)", StoryPanelKind.Route,
    "[4W_Core | Tier S 92/100] Wing: Singularity Core (4-Spoke: Clockwork × Prism × Sleepers × GlassWedge) | Shape: Cross 8x8 | Par: 6 (turn (2,4),(3,6),(4,4),(4,6)) -> (2,1),(4,0) | Steps: 19 (rev 4)", false,
    "_ _ . E . . _ _",
    "_ _ . . . . _ _",
    ". X . . Ttr . . .",
    ". . a\\ . . . Tbr .",
    "X r . S^ a\\ . Dtl .",
    ". . . . . . . .",
    "_ _ . . Dtl . _ _",
    "_ _ . . . . _ _"),
```
</details>

<details><summary><b>#002 — 4W_Core_S91_Predict_HShape_002</b> &nbsp;·&nbsp; Tier <b>S (91/100)</b> &nbsp;·&nbsp; <code>Predict</code> &nbsp;·&nbsp; <code>HShape 9x9</code></summary>

- **Asset Path**: `Assets/Levels/MyPuzzles/Bank/4_SingularityCore/4W_Core_S91_Predict_HShape_002.asset`
- **Score Breakdown**: Trace `24` + Mechanics `35` + Decision `32` = **`91/100`**
- **Simulated Exits**: `(0,7), (5,5)` (`23` steps, `3` revisited cells)

```text
. . . _ _ _ . . .
. Tbr . _ _ _ . . .
. . . _ _ _ . . .
. . # . . . a/ r .
. a\ . a\ . r r S> .
. . . . . . . \ .
. . . _ _ _ . a/ .
. . . _ _ _ . Ttr .
. E . _ _ _ . . .
```

```csharp
new StoryStarterPanel("B002", "Central Singularity Core (4–5 Mechanics)", StoryPanelKind.Predict,
    "[4W_Core | Tier S 91/100] Wing: Singularity Core (4-Spoke: Clockwork × Prism × Sleepers × GlassWedge) | Shape: HShape 9x9 | Exits: (0,7),(5,5) | Steps: 23 (rev 3)", false,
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
</details>

<details><summary><b>#059 — 4W_Core_S90_Route_UShape_059</b> &nbsp;·&nbsp; Tier <b>S (90/100)</b> &nbsp;·&nbsp; <code>Route</code> &nbsp;·&nbsp; <code>UShape 9x9</code></summary>

- **Asset Path**: `Assets/Levels/MyPuzzles/Bank/4_SingularityCore/4W_Core_S90_Route_UShape_059.asset`
- **Score Breakdown**: Trace `24.4` + Mechanics `35` + Decision `30.9` = **`90/100`**
- **Solution**: **Par `7`** — turn `(2,2), (2,4), (4,2), (7,2)` → Targets `(3,4), (4,4)` (`64` arrangements)

```text
. . . . . . . . .
. . . . . . . . .
. . \ Sv Tbr . . . .
. . . . X _ _ _ _
. . a\ . X _ _ _ _
. . . . . _ _ _ _
. . R . . . . . .
. . Ttr . . . . . .
. . . E . . . . .
```

```csharp
new StoryStarterPanel("B059", "Central Singularity Core (4–5 Mechanics)", StoryPanelKind.Route,
    "[4W_Core | Tier S 90/100] Wing: Singularity Core (4-Spoke: Clockwork × Prism × Sleepers × GlassWedge) | Shape: UShape 9x9 | Par: 7 (turn (2,2),(2,4),(4,2),(7,2)) -> (3,4),(4,4) | Steps: 19 (rev 4)", false,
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
</details>

<details><summary><b>#115 — 4W_Core_S90_Predict_Cross_115</b> &nbsp;·&nbsp; Tier <b>S (90/100)</b> &nbsp;·&nbsp; <code>Predict</code> &nbsp;·&nbsp; <code>Cross 9x9</code></summary>

- **Asset Path**: `Assets/Levels/MyPuzzles/Bank/4_SingularityCore/4W_Core_S90_Predict_Cross_115.asset`
- **Score Breakdown**: Trace `27.6` + Mechanics `35` + Decision `27.1` = **`90/100`**
- **Simulated Exits**: `(0,3), (7,6)` (`24` steps, `4` revisited cells)

```text
_ _ . . . . . _ _
_ _ . . a/ . . _ _
. . . a/ . . . . .
. Ttl R . a\ . . . E
. . . . . . . . .
. . . . . . . R .
. . . . . . Dtl . .
_ _ . Dtr Sv R . _ _
_ _ . . . . . _ _
```

```csharp
new StoryStarterPanel("B115", "Central Singularity Core (4–5 Mechanics)", StoryPanelKind.Predict,
    "[4W_Core | Tier S 90/100] Wing: Singularity Core (4-Spoke: Clockwork × Prism × Sleepers × GlassWedge) | Shape: Cross 9x9 | Exits: (0,3),(7,6) | Steps: 24 (rev 4)", false,
    "_ _ . . . . . _ _",
    "_ _ . . a/ . . _ _",
    ". . . a/ . . . . .",
    ". Ttl R . a\\ . . . E",
    ". . . . . . . . .",
    ". . . . . . . R .",
    ". . . . . . Dtl . .",
    "_ _ . Dtr Sv R . _ _",
    "_ _ . . . . . _ _"),
```
</details>

<details><summary><b>#003 — 4W_Core_S89_Route_TShape_003</b> &nbsp;·&nbsp; Tier <b>S (89/100)</b> &nbsp;·&nbsp; <code>Route</code> &nbsp;·&nbsp; <code>TShape 9x9</code></summary>

- **Asset Path**: `Assets/Levels/MyPuzzles/Bank/4_SingularityCore/4W_Core_S89_Route_TShape_003.asset`
- **Score Breakdown**: Trace `30` + Mechanics `35` + Decision `23.9` = **`89/100`**
- **Solution**: **Par `4`** — turn `(1,4), (1,5), (6,3), (7,4)` → Targets `(0,3), (6,8)` (`64` arrangements)

```text
_ _ . X . . . _ _
_ _ . . \ a/ E _ _
_ _ . . . . . _ _
_ _ . . . . . _ _
_ _ . . . . . _ _
. . . . . . . . .
. . . \ . S^ r r X
. . . . / Ttl . . .
. . . . . . . . .
```

```csharp
new StoryStarterPanel("B003", "Central Singularity Core (4–5 Mechanics)", StoryPanelKind.Route,
    "[4W_Core | Tier S 89/100] Wing: Singularity Core (4-Spoke: Clockwork × Prism × Sleepers × GlassWedge) | Shape: TShape 9x9 | Par: 4 (turn (1,4),(1,5),(6,3),(7,4)) -> (0,3),(6,8) | Steps: 33 (rev 8)", false,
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
</details>

<details><summary><b>#004 — 4W_Core_S89_Route_UShape_004</b> &nbsp;·&nbsp; Tier <b>S (89/100)</b> &nbsp;·&nbsp; <code>Route</code> &nbsp;·&nbsp; <code>UShape 8x8</code></summary>

- **Asset Path**: `Assets/Levels/MyPuzzles/Bank/4_SingularityCore/4W_Core_S89_Route_UShape_004.asset`
- **Score Breakdown**: Trace `24.4` + Mechanics `33.4` + Decision `30.9` = **`89/100`**
- **Solution**: **Par `6`** — turn `(5,1), (5,6), (6,2), (6,4), (6,6)` → Targets `(3,2)` (`64` arrangements)

```text
. . . _ _ . . .
. . . _ _ . . .
. . . _ _ . . .
. . X _ _ . . .
. . . . . . . .
. | R . . . a/ E
. . \ R Dtr . \ .
. . . . . . . .
```

```csharp
new StoryStarterPanel("B004", "Central Singularity Core (4–5 Mechanics)", StoryPanelKind.Route,
    "[4W_Core | Tier S 89/100] Wing: Singularity Core (4-Spoke: Clockwork × Sleepers × Echoes × GlassWedge) | Shape: UShape 8x8 | Par: 6 (turn (5,1),(5,6),(6,2),(6,4),(6,6)) -> (3,2) | Steps: 19 (rev 5)", false,
    ". . . _ _ . . .",
    ". . . _ _ . . .",
    ". . . _ _ . . .",
    ". . X _ _ . . .",
    ". . . . . . . .",
    ". | R . . . a/ E",
    ". . \\ R Dtr . \\ .",
    ". . . . . . . ."),
```
</details>

<details><summary><b>#074 — 4W_Core_S88_Predict_HShape_074</b> &nbsp;·&nbsp; Tier <b>S (88/100)</b> &nbsp;·&nbsp; <code>Predict</code> &nbsp;·&nbsp; <code>HShape 9x9</code></summary>

- **Asset Path**: `Assets/Levels/MyPuzzles/Bank/4_SingularityCore/4W_Core_S88_Predict_HShape_074.asset`
- **Score Breakdown**: Trace `24.4` + Mechanics `35` + Decision `28.7` = **`88/100`**
- **Simulated Exits**: `(2,6), (8,6)` (`19` steps, `4` revisited cells)

```text
. . . . . . . . .
. Ttr . . / . . Dbr .
. . . . a/ R . . .
_ _ _ . . . _ _ _
_ _ _ E S< . _ _ _
_ _ _ . R . _ _ _
. . . R a\ . . . .
. . R . Dbr . / . .
. . . . . . . . .
```

```csharp
new StoryStarterPanel("B074", "Central Singularity Core (4–5 Mechanics)", StoryPanelKind.Predict,
    "[4W_Core | Tier S 88/100] Wing: Singularity Core (4-Spoke: Clockwork × Prism × Sleepers × GlassWedge) | Shape: HShape 9x9 | Exits: (2,6),(8,6) | Steps: 19 (rev 4)", false,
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
</details>

<details><summary><b>#083 — 4W_Core_S88_Route_LShape_083</b> &nbsp;·&nbsp; Tier <b>S (88/100)</b> &nbsp;·&nbsp; <code>Route</code> &nbsp;·&nbsp; <code>LShape 8x8</code></summary>

- **Asset Path**: `Assets/Levels/MyPuzzles/Bank/4_SingularityCore/4W_Core_S88_Route_LShape_083.asset`
- **Score Breakdown**: Trace `28.2` + Mechanics `28.6` + Decision `30.9` = **`88/100`**
- **Solution**: **Par `6`** — turn `(1,5), (1,6), (5,5), (6,1)` → Targets `(2,4)` (`64` arrangements)

```text
_ _ _ _ . . . .
_ _ _ _ . Dbr / .
_ _ _ _ X . t1 .
_ _ _ _ . . . .
. . . . . . . .
. t1 . r . a\ . .
. Tbr . . . . . .
. . . . . E . .
```

```csharp
new StoryStarterPanel("B083", "Central Singularity Core (4–5 Mechanics)", StoryPanelKind.Route,
    "[4W_Core | Tier S 88/100] Wing: Singularity Core (4-Spoke: Relay × Clockwork × Sleepers × GlassWedge) | Shape: LShape 8x8 | Par: 6 (turn (1,5),(1,6),(5,5),(6,1)) -> (2,4) | Steps: 25 (rev 11)", false,
    "_ _ _ _ . . . .",
    "_ _ _ _ . Dbr / .",
    "_ _ _ _ X . t1 .",
    "_ _ _ _ . . . .",
    ". . . . . . . .",
    ". t1 . r . a\\ . .",
    ". Tbr . . . . . .",
    ". . . . . E . ."),
```
</details>

<details><summary><b>#026 — 4W_Core_S87_Route_Ring_026</b> &nbsp;·&nbsp; Tier <b>S (87/100)</b> &nbsp;·&nbsp; <code>Route</code> &nbsp;·&nbsp; <code>Ring 8x8</code></summary>

- **Asset Path**: `Assets/Levels/MyPuzzles/Bank/4_SingularityCore/4W_Core_S87_Route_Ring_026.asset`
- **Score Breakdown**: Trace `25.6` + Mechanics `35` + Decision `26.5` = **`87/100`**
- **Solution**: **Par `4`** — turn `(6,2), (6,6)` → Targets `(0,6), (4,2)` (`1024` arrangements)

```text
. . . . . . X .
. . a\ . . . a\ .
. Tbr . . . . . .
. . . _ _ . S> E
. . X _ _ . . .
. . . . . . . .
. Ttl Ttr . . r Tbl .
. . . . . . . .
```

```csharp
new StoryStarterPanel("B026", "Central Singularity Core (4–5 Mechanics)", StoryPanelKind.Route,
    "[4W_Core | Tier S 87/100] Wing: Singularity Core (4-Spoke: Clockwork × Prism × Sleepers × GlassWedge) | Shape: Ring 8x8 | Par: 4 (turn (6,2),(6,6)) -> (0,6),(4,2) | Steps: 21 (rev 8)", false,
    ". . . . . . X .",
    ". . a\\ . . . a\\ .",
    ". Tbr . . . . . .",
    ". . . _ _ . S> E",
    ". . X _ _ . . .",
    ". . . . . . . .",
    ". Ttl Ttr . . r Tbl .",
    ". . . . . . . ."),
```
</details>

<details><summary><b>#068 — 4W_Core_S87_Route_Ring_068</b> &nbsp;·&nbsp; Tier <b>S (87/100)</b> &nbsp;·&nbsp; <code>Route</code> &nbsp;·&nbsp; <code>Ring 9x9</code></summary>

- **Asset Path**: `Assets/Levels/MyPuzzles/Bank/4_SingularityCore/4W_Core_S87_Route_Ring_068.asset`
- **Score Breakdown**: Trace `24.4` + Mechanics `31.4` + Decision `31.6` = **`87/100`**
- **Solution**: **Par `6`** — turn `(7,1), (7,2), (7,6)` → Targets `(5,2)` (`128` arrangements)

```text
. . . . . . . E .
. . . . . . Dbl . .
. . r . . . . . .
. . . _ _ _ . . .
. . . _ _ _ . . .
. t1 X _ _ _ . t1 .
. r . . . . . . .
. Dtr a\ . . r Tbl . .
. . . . . . . . .
```

```csharp
new StoryStarterPanel("B068", "Central Singularity Core (4–5 Mechanics)", StoryPanelKind.Route,
    "[4W_Core | Tier S 87/100] Wing: Singularity Core (4-Spoke: Relay × Clockwork × Sleepers × GlassWedge) | Shape: Ring 9x9 | Par: 6 (turn (7,1),(7,2),(7,6)) -> (5,2) | Steps: 19 (rev 4)", false,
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
</details>

<details><summary><b>#099 — 4W_Core_S87_Route_HShape_099</b> &nbsp;·&nbsp; Tier <b>S (87/100)</b> &nbsp;·&nbsp; <code>Route</code> &nbsp;·&nbsp; <code>HShape 8x8</code></summary>

- **Asset Path**: `Assets/Levels/MyPuzzles/Bank/4_SingularityCore/4W_Core_S87_Route_HShape_099.asset`
- **Score Breakdown**: Trace `20.7` + Mechanics `35` + Decision `31.6` = **`87/100`**
- **Solution**: **Par `7`** — turn `(1,3), (1,4), (2,4), (4,4)` → Targets `(2,1), (7,3)` (`128` arrangements)

```text
. . . . . . . .
. . R Ttl Ttr R . E
. X . . a\ . . .
_ _ . . . . _ _
_ _ . S^ Tbl . _ _
. . . R . . . .
. R . . . . R .
. . . X . . . .
```

```csharp
new StoryStarterPanel("B099", "Central Singularity Core (4–5 Mechanics)", StoryPanelKind.Route,
    "[4W_Core | Tier S 87/100] Wing: Singularity Core (4-Spoke: Clockwork × Prism × Sleepers × GlassWedge) | Shape: HShape 8x8 | Par: 7 (turn (1,3),(1,4),(2,4),(4,4)) -> (2,1),(7,3) | Steps: 18 (rev 3)", false,
    ". . . . . . . .",
    ". . R Ttl Ttr R . E",
    ". X . . a\\ . . .",
    "_ _ . . . . _ _",
    "_ _ . S^ Tbl . _ _",
    ". . . R . . . .",
    ". R . . . . R .",
    ". . . X . . . ."),
```
</details>

<details><summary><b>#116 — 4W_Core_S87_Route_UShape_116</b> &nbsp;·&nbsp; Tier <b>S (87/100)</b> &nbsp;·&nbsp; <code>Route</code> &nbsp;·&nbsp; <code>UShape 8x8</code></summary>

- **Asset Path**: `Assets/Levels/MyPuzzles/Bank/4_SingularityCore/4W_Core_S87_Route_UShape_116.asset`
- **Score Breakdown**: Trace `20` + Mechanics `33.1` + Decision `34.2` = **`87/100`**
- **Solution**: **Par `7`** — turn `(1,1), (1,2), (3,1), (6,1)` → Targets `(1,7), (3,3)` (`2048` arrangements)

```text
. . . . . E . .
. Tbr Dtl . . S^ r X
. . . . . . . .
. a/ . X _ _ _ _
. . Dtr . _ _ _ _
. . Ttr . . . . .
. Ttl . . . . . .
. . . . . . . .
```

```csharp
new StoryStarterPanel("B116", "Central Singularity Core (4–5 Mechanics)", StoryPanelKind.Route,
    "[4W_Core | Tier S 87/100] Wing: Singularity Core (4-Spoke: Clockwork × Prism × Sleepers × GlassWedge) | Shape: UShape 8x8 | Par: 7 (turn (1,1),(1,2),(3,1),(6,1)) -> (1,7),(3,3) | Steps: 17 (rev 3)", false,
    ". . . . . E . .",
    ". Tbr Dtl . . S^ r X",
    ". . . . . . . .",
    ". a/ . X _ _ _ _",
    ". . Dtr . _ _ _ _",
    ". . Ttr . . . . .",
    ". Ttl . . . . . .",
    ". . . . . . . ."),
```
</details>

<details><summary><b>#005 — 4W_Core_S86_Predict_Cross_005</b> &nbsp;·&nbsp; Tier <b>S (86/100)</b> &nbsp;·&nbsp; <code>Predict</code> &nbsp;·&nbsp; <code>Cross 8x8</code></summary>

- **Asset Path**: `Assets/Levels/MyPuzzles/Bank/4_SingularityCore/4W_Core_S86_Predict_Cross_005.asset`
- **Score Breakdown**: Trace `23` + Mechanics `35` + Decision `28` = **`86/100`**
- **Simulated Exits**: `(4,0), (3,7)` (`17` steps, `5` revisited cells)

```text
_ _ . . . . _ _
_ _ . . / . _ _
. . . t3 . / . .
. . / . t1 Sv R .
. . . a\ / a\ t1 .
. . . . . t3 . .
_ _ . . . . _ _
_ _ . E . . _ _
```

```csharp
new StoryStarterPanel("B005", "Central Singularity Core (4–5 Mechanics)", StoryPanelKind.Predict,
    "[4W_Core | Tier S 86/100] Wing: Singularity Core (4-Spoke: Relay × Clockwork × Prism × Sleepers) | Shape: Cross 8x8 | Exits: (4,0),(3,7) | Steps: 17 (rev 5)", false,
    "_ _ . . . . _ _",
    "_ _ . . / . _ _",
    ". . . t3 . / . .",
    ". . / . t1 Sv R .",
    ". . . a\\ / a\\ t1 .",
    ". . . . . t3 . .",
    "_ _ . . . . _ _",
    "_ _ . E . . _ _"),
```
</details>

<details><summary><b>#011 — 4W_Core_S85_Predict_LShape_011</b> &nbsp;·&nbsp; Tier <b>S (85/100)</b> &nbsp;·&nbsp; <code>Predict</code> &nbsp;·&nbsp; <code>LShape 9x9</code></summary>

- **Asset Path**: `Assets/Levels/MyPuzzles/Bank/4_SingularityCore/4W_Core_S85_Predict_LShape_011.asset`
- **Score Breakdown**: Trace `30` + Mechanics `35` + Decision `20` = **`85/100`**
- **Simulated Exits**: `(8,7)` (`36` steps, `9` revisited cells)

```text
_ _ _ _ . . . . .
_ _ _ _ . . a/ . .
_ _ _ _ . t0 Ttl . .
_ _ _ _ . R . . .
. . . . r . . . .
. Ttl r . \ a\ R / .
. . . . . . a/ r .
. . . . t0 . . r .
. . . . . E . . .
```

```csharp
new StoryStarterPanel("B011", "Central Singularity Core (4–5 Mechanics)", StoryPanelKind.Predict,
    "[4W_Core | Tier S 85/100] Wing: Singularity Core (4-Spoke: Relay × Clockwork × Sleepers × GlassWedge) | Shape: LShape 9x9 | Exits: (8,7) | Steps: 36 (rev 9)", false,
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
</details>

<details><summary><b>#018 — 4W_Core_S85_Predict_Ring_018</b> &nbsp;·&nbsp; Tier <b>S (85/100)</b> &nbsp;·&nbsp; <code>Predict</code> &nbsp;·&nbsp; <code>Ring 9x9</code></summary>

- **Asset Path**: `Assets/Levels/MyPuzzles/Bank/4_SingularityCore/4W_Core_S85_Predict_Ring_018.asset`
- **Score Breakdown**: Trace `24.4` + Mechanics `30.7` + Decision `29.5` = **`85/100`**
- **Simulated Exits**: `(1,0), (3,6)` (`19` steps, `4` revisited cells)

```text
. . . . . E . . .
. r . . . S^ . \ .
. Ttl . . . . . . .
. . . _ _ _ . a/ .
. . . _ _ _ . . .
. r . _ _ _ . . .
. . . . . . . . .
. . . . R . . Tbr .
. . . . . . . . .
```

```csharp
new StoryStarterPanel("B018", "Central Singularity Core (4–5 Mechanics)", StoryPanelKind.Predict,
    "[4W_Core | Tier S 85/100] Wing: Singularity Core (4-Spoke: Clockwork × Prism × Sleepers × GlassWedge) | Shape: Ring 9x9 | Exits: (1,0),(3,6) | Steps: 19 (rev 4)", false,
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
</details>

<details><summary><b>#006 — 5W_Core_S83_Predict_Ring_006</b> &nbsp;·&nbsp; Tier <b>S (83/100)</b> &nbsp;·&nbsp; <code>Predict</code> &nbsp;·&nbsp; <code>Ring 9x9</code></summary>

- **Asset Path**: `Assets/Levels/MyPuzzles/Bank/4_SingularityCore/5W_Core_S83_Predict_Ring_006.asset`
- **Score Breakdown**: Trace `19.6` + Mechanics `30.9` + Decision `32` = **`83/100`**
- **Simulated Exits**: `(7,8), (1,8)` (`21` steps, `2` revisited cells)

```text
. . . . . . . . .
. / t3 . a/ . . . .
. . . . . . a/ . .
. . . _ _ _ . a\ .
. S> E _ _ _ . a/ .
. Dtr . _ _ _ . / .
. Dtr . . . . . . .
. \ . . . t3 R . .
. . . . . . . . .
```

```csharp
new StoryStarterPanel("B006", "Central Singularity Core (4–5 Mechanics)", StoryPanelKind.Predict,
    "[5W_Core | Tier S 83/100] Wing: Singularity Core (5-Spoke: Relay × Clockwork × Prism × Sleepers × GlassWedge) | Shape: Ring 9x9 | Exits: (7,8),(1,8) | Steps: 21 (rev 2)", false,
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
</details>

<details><summary><b>#043 — 4W_Core_S83_Predict_Ring_043</b> &nbsp;·&nbsp; Tier <b>S (83/100)</b> &nbsp;·&nbsp; <code>Predict</code> &nbsp;·&nbsp; <code>Ring 8x8</code></summary>

- **Asset Path**: `Assets/Levels/MyPuzzles/Bank/4_SingularityCore/4W_Core_S83_Predict_Ring_043.asset`
- **Score Breakdown**: Trace `18.1` + Mechanics `35` + Decision `29.5` = **`83/100`**
- **Simulated Exits**: `(2,4), (7,6)` (`14` steps, `3` revisited cells)

```text
. . . . . . . .
. Ttl . . Ttr R Ttr .
. . . . . . S> E
. . . _ _ . a/ .
. . . _ _ . . .
. . . . . . . .
. . . R . Dtl Dbr .
. . . . . . . .
```

```csharp
new StoryStarterPanel("B043", "Central Singularity Core (4–5 Mechanics)", StoryPanelKind.Predict,
    "[4W_Core | Tier S 83/100] Wing: Singularity Core (4-Spoke: Clockwork × Prism × Sleepers × GlassWedge) | Shape: Ring 8x8 | Exits: (2,4),(7,6) | Steps: 14 (rev 3)", false,
    ". . . . . . . .",
    ". Ttl . . Ttr R Ttr .",
    ". . . . . . S> E",
    ". . . _ _ . a/ .",
    ". . . _ _ . . .",
    ". . . . . . . .",
    ". . . R . Dtl Dbr .",
    ". . . . . . . ."),
```
</details>

<details><summary><b>#019 — 4W_Core_S82_Route_Cross_019</b> &nbsp;·&nbsp; Tier <b>S (82/100)</b> &nbsp;·&nbsp; <code>Route</code> &nbsp;·&nbsp; <code>Cross 8x8</code></summary>

- **Asset Path**: `Assets/Levels/MyPuzzles/Bank/4_SingularityCore/4W_Core_S82_Route_Cross_019.asset`
- **Score Breakdown**: Trace `15.8` + Mechanics `35` + Decision `31.6` = **`82/100`**
- **Solution**: **Par `7`** — turn `(2,3), (4,3), (4,5)` → Targets `(1,5), (2,6)` (`128` arrangements)

```text
_ _ . . . . _ _
_ _ . . | X _ _
. . . Ttl R R X .
E . . . . S< . .
. . . Dtl . Dbl . .
. . . . . . . .
_ _ . . . . _ _
_ _ . . . . _ _
```

```csharp
new StoryStarterPanel("B019", "Central Singularity Core (4–5 Mechanics)", StoryPanelKind.Route,
    "[4W_Core | Tier S 82/100] Wing: Singularity Core (4-Spoke: Clockwork × Prism × Echoes × GlassWedge) | Shape: Cross 8x8 | Par: 7 (turn (2,3),(4,3),(4,5)) -> (1,5),(2,6) | Steps: 15 (rev 2)", false,
    "_ _ . . . . _ _",
    "_ _ . . | X _ _",
    ". . . Ttl R R X .",
    "E . . . . S< . .",
    ". . . Dtl . Dbl . .",
    ". . . . . . . .",
    "_ _ . . . . _ _",
    "_ _ . . . . _ _"),
```
</details>

<details><summary><b>#084 — 4W_Core_S82_Route_UShape_084</b> &nbsp;·&nbsp; Tier <b>S (82/100)</b> &nbsp;·&nbsp; <code>Route</code> &nbsp;·&nbsp; <code>UShape 8x8</code></summary>

- **Asset Path**: `Assets/Levels/MyPuzzles/Bank/4_SingularityCore/4W_Core_S82_Route_UShape_084.asset`
- **Score Breakdown**: Trace `26.3` + Mechanics `31.3` + Decision `24.6` = **`82/100`**
- **Solution**: **Par `4`** — turn `(1,1), (1,6), (2,5), (2,6)` → Targets `(0,6), (7,1)` (`128` arrangements)

```text
. . . . . . X .
. / . . . S< Tbr .
E . . r . a\ Tbr .
. . a\ . . . r .
. . . _ _ . . .
. . . _ _ . . .
. . . _ _ . . .
. X . _ _ . . .
```

```csharp
new StoryStarterPanel("B084", "Central Singularity Core (4–5 Mechanics)", StoryPanelKind.Route,
    "[4W_Core | Tier S 82/100] Wing: Singularity Core (4-Spoke: Clockwork × Prism × Sleepers × GlassWedge) | Shape: UShape 8x8 | Par: 4 (turn (1,1),(1,6),(2,5),(2,6)) -> (0,6),(7,1) | Steps: 22 (rev 4)", false,
    ". . . . . . X .",
    ". / . . . S< Tbr .",
    "E . . r . a\\ Tbr .",
    ". . a\\ . . . r .",
    ". . . _ _ . . .",
    ". . . _ _ . . .",
    ". . . _ _ . . .",
    ". X . _ _ . . ."),
```
</details>

<details><summary><b>#020 — 4W_Core_S81_Branch_TShape_020</b> &nbsp;·&nbsp; Tier <b>S (81/100)</b> &nbsp;·&nbsp; <code>Branch</code> &nbsp;·&nbsp; <code>TShape 8x8</code></summary>

- **Asset Path**: `Assets/Levels/MyPuzzles/Bank/4_SingularityCore/4W_Core_S81_Branch_TShape_020.asset`
- **Score Breakdown**: Trace `25` + Mechanics `26.1` + Decision `29.5` = **`81/100`**
- **Branch Targets**: `(2,3), (2,7), (4,7)` (min taps per branch: `5 / 4 / 3`, `128` arrangements)

```text
_ _ _ _ . E . .
_ _ _ _ . . . .
. . . X Tbr . . X
. . . t1 . . . .
. a\ . / Ttr a\ R X
. . . . . . R .
_ _ _ _ . t1 . .
_ _ _ _ . . . .
```

```csharp
new StoryStarterPanel("B020", "Central Singularity Core (4–5 Mechanics)", StoryPanelKind.Branch,
    "[4W_Core | Tier S 81/100] Wing: Singularity Core (4-Spoke: Relay × Clockwork × Sleepers × GlassWedge) | Shape: TShape 8x8 | Branch (3 exits @ 5/4/3t) -> (2,3),(2,7),(4,7) | Steps: 20 (rev 7)", false,
    "_ _ _ _ . E . .",
    "_ _ _ _ . . . .",
    ". . . X Tbr . . X",
    ". . . t1 . . . .",
    ". a\\ . / Ttr a\\ R X",
    ". . . . . . R .",
    "_ _ _ _ . t1 . .",
    "_ _ _ _ . . . ."),
```
</details>

<details><summary><b>#028 — 4W_Core_S80_Predict_TShape_028</b> &nbsp;·&nbsp; Tier <b>S (80/100)</b> &nbsp;·&nbsp; <code>Predict</code> &nbsp;·&nbsp; <code>TShape 8x8</code></summary>

- **Asset Path**: `Assets/Levels/MyPuzzles/Bank/4_SingularityCore/4W_Core_S80_Predict_TShape_028.asset`
- **Score Breakdown**: Trace `23` + Mechanics `35` + Decision `22.1` = **`80/100`**
- **Simulated Exits**: `(0,2), (7,1)` (`17` steps, `4` revisited cells)

```text
. E . . _ _ _ _
. . r . _ _ _ _
. a/ S> . . . . .
. . . . . R . .
. R . . . . . .
. Tbl Ttr . . . . .
. . . . _ _ _ _
. . . . _ _ _ _
```

```csharp
new StoryStarterPanel("B028", "Central Singularity Core (4–5 Mechanics)", StoryPanelKind.Predict,
    "[4W_Core | Tier S 80/100] Wing: Singularity Core (4-Spoke: Clockwork × Prism × Sleepers × GlassWedge) | Shape: TShape 8x8 | Exits: (0,2),(7,1) | Steps: 17 (rev 4)", false,
    ". E . . _ _ _ _",
    ". . r . _ _ _ _",
    ". a/ S> . . . . .",
    ". . . . . R . .",
    ". R . . . . . .",
    ". Tbl Ttr . . . . .",
    ". . . . _ _ _ _",
    ". . . . _ _ _ _"),
```
</details>

<details><summary><b>#069 — 4W_Core_A73_Predict_Square_069</b> &nbsp;·&nbsp; Tier <b>A (73/100)</b> &nbsp;·&nbsp; <code>Predict</code> &nbsp;·&nbsp; <code>Square 8x8</code></summary>

- **Asset Path**: `Assets/Levels/MyPuzzles/Bank/4_SingularityCore/4W_Core_A73_Predict_Square_069.asset`
- **Score Breakdown**: Trace `25.2` + Mechanics `21.5` + Decision `26.2` = **`73/100`**
- **Simulated Exits**: `(0,1), (6,0)` (`25` steps, `3` revisited cells)

```text
. . . . . . . .
. . | t3 . \ | .
. . . | . . . .
. . . . . . . .
. R . . . . . .
. S> . . . t3 . .
. \ . . . . . .
. . . E . . . .
```

```csharp
new StoryStarterPanel("B069", "Central Singularity Core (4–5 Mechanics)", StoryPanelKind.Predict,
    "[4W_Core | Tier A 73/100] Wing: Singularity Core (4-Spoke: Relay × Clockwork × Prism × Echoes) | Shape: Square 8x8 | Exits: (0,1),(6,0) | Steps: 25 (rev 3)", false,
    ". . . . . . . .",
    ". . | t3 . \\ | .",
    ". . . | . . . .",
    ". . . . . . . .",
    ". R . . . . . .",
    ". S> . . . t3 . .",
    ". \\ . . . . . .",
    ". . . E . . . ."),
```
</details>

<details><summary><b>#046 — 4W_Core_A66_Predict_Square_046</b> &nbsp;·&nbsp; Tier <b>A (66/100)</b> &nbsp;·&nbsp; <code>Predict</code> &nbsp;·&nbsp; <code>Square 8x8</code></summary>

- **Asset Path**: `Assets/Levels/MyPuzzles/Bank/4_SingularityCore/4W_Core_A66_Predict_Square_046.asset`
- **Score Breakdown**: Trace `13.4` + Mechanics `23.4` + Decision `28.7` = **`66/100`**
- **Simulated Exits**: `(0,6), (7,6)` (`16` steps, `1` revisited cells)

```text
. . . E . . . .
. . . R . . . .
. . . . . . . .
. . R . . . Dtr .
. | . Dbl . . Sv .
. . Dtr | . . . .
. . . . . . R .
. . . . . . . .
```

```csharp
new StoryStarterPanel("B046", "Central Singularity Core (4–5 Mechanics)", StoryPanelKind.Predict,
    "[4W_Core | Tier A 66/100] Wing: Singularity Core (4-Spoke: Clockwork × Prism × Echoes × GlassWedge) | Shape: Square 8x8 | Exits: (0,6),(7,6) | Steps: 16 (rev 1)", false,
    ". . . E . . . .",
    ". . . R . . . .",
    ". . . . . . . .",
    ". . R . . . Dtr .",
    ". | . Dbl . . Sv .",
    ". . Dtr | . . . .",
    ". . . . . . R .",
    ". . . . . . . ."),
```
</details>

<details><summary><b>#094 — 4W_Core_A66_Predict_Square_094</b> &nbsp;·&nbsp; Tier <b>A (66/100)</b> &nbsp;·&nbsp; <code>Predict</code> &nbsp;·&nbsp; <code>Square 7x7</code></summary>

- **Asset Path**: `Assets/Levels/MyPuzzles/Bank/4_SingularityCore/4W_Core_A66_Predict_Square_094.asset`
- **Score Breakdown**: Trace `19.4` + Mechanics `24.6` + Decision `22.1` = **`66/100`**
- **Simulated Exits**: `(2,0), (2,6)` (`16` steps, `3` revisited cells)

```text
. . . . . . .
. . . . . . .
. . r Sv . r .
. / . Dbr . . E
. - Dbr . . . .
. . . . . . .
. . . . . . .
```

```csharp
new StoryStarterPanel("B094", "Central Singularity Core (4–5 Mechanics)", StoryPanelKind.Predict,
    "[4W_Core | Tier A 66/100] Wing: Singularity Core (4-Spoke: Clockwork × Prism × Echoes × GlassWedge) | Shape: Square 7x7 | Exits: (2,0),(2,6) | Steps: 16 (rev 3)", false,
    ". . . . . . .",
    ". . . . . . .",
    ". . r Sv . r .",
    ". / . Dbr . . E",
    ". - Dbr . . . .",
    ". . . . . . .",
    ". . . . . . ."),
```
</details>

<details><summary><b>#022 — 4W_Core_A65_Predict_UShape_022</b> &nbsp;·&nbsp; Tier <b>A (65/100)</b> &nbsp;·&nbsp; <code>Predict</code> &nbsp;·&nbsp; <code>UShape 7x7</code></summary>

- **Asset Path**: `Assets/Levels/MyPuzzles/Bank/4_SingularityCore/4W_Core_A65_Predict_UShape_022.asset`
- **Score Breakdown**: Trace `6.5` + Mechanics `33` + Decision `25.4` = **`65/100`**
- **Simulated Exits**: `(0,1), (4,2)` (`10` steps, `0` revisited cells)

```text
. . . . . . .
. R . . . a/ .
. S> . . . . E
. r . . Ttr . .
. \ . _ . . .
. . . _ . . .
. . . _ . . .
```

```csharp
new StoryStarterPanel("B022", "Central Singularity Core (4–5 Mechanics)", StoryPanelKind.Predict,
    "[4W_Core | Tier A 65/100] Wing: Singularity Core (4-Spoke: Clockwork × Prism × Sleepers × GlassWedge) | Shape: UShape 7x7 | Exits: (0,1),(4,2) | Steps: 10 (rev 0)", false,
    ". . . . . . .",
    ". R . . . a/ .",
    ". S> . . . . E",
    ". r . . Ttr . .",
    ". \\ . _ . . .",
    ". . . _ . . .",
    ". . . _ . . ."),
```
</details>

<details><summary><b>#023 — 4W_Core_A63_Route_HShape_023</b> &nbsp;·&nbsp; Tier <b>A (63/100)</b> &nbsp;·&nbsp; <code>Route</code> &nbsp;·&nbsp; <code>HShape 7x7</code></summary>

- **Asset Path**: `Assets/Levels/MyPuzzles/Bank/4_SingularityCore/4W_Core_A63_Route_HShape_023.asset`
- **Score Breakdown**: Trace `6.5` + Mechanics `34.2` + Decision `22.6` = **`63/100`**
- **Solution**: **Par `4`** — turn `(5,1), (5,4)` → Targets `(4,1), (6,4)` (`16` arrangements)

```text
. . . E . . .
. r . r . . .
. . . . . . .
_ _ . a\ . _ _
. X . R . . .
. Ttl . S^ / . .
. . . . X . .
```

```csharp
new StoryStarterPanel("B023", "Central Singularity Core (4–5 Mechanics)", StoryPanelKind.Route,
    "[4W_Core | Tier A 63/100] Wing: Singularity Core (4-Spoke: Clockwork × Prism × Sleepers × GlassWedge) | Shape: HShape 7x7 | Par: 4 (turn (5,1),(5,4)) -> (4,1),(6,4) | Steps: 10 (rev 0)", false,
    ". . . E . . .",
    ". r . r . . .",
    ". . . . . . .",
    "_ _ . a\\ . _ _",
    ". X . R . . .",
    ". Ttl . S^ / . .",
    ". . . . X . ."),
```
</details>

