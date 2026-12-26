# LaserTrace — Facility World & Gameplay Themes Chronicle

> [!NOTE]
> Generated directly from live codebase inspection of `StoryRooms.cs`, `LaserTraceSceneBuilder.cs`, `StoryStarter.cs`, `level_bank.json`, `FacilityShards.cs`, `FacilityShortcuts.cs`, `FacilityDecor.cs`, `SpectrumWall.cs`, `LaserEngine.cs`, `DirectionMaps.cs`, and `GridShape.cs`.

---

## 1. High-Level Architectural Overview & Symmetrical Overworld Map

The `Facility.unity` overworld (`StoryWorld`) is an interconnected, wordless, *The Witness*-meets-*Order of the Sinking Star* puzzle cathedral spanning **`x ∈ [-48.0, +48.0]`** (96 units wide) and **`y ∈ [-52.5, +44.0]`** (96.5 units tall). It comprises **55 walkable `StoryRoom` bounding boxes**, **24 `StorySet` wall-pip progress trackers** (plus **3 standalone non-set rooms**), **87 playable puzzle kiosks** (59 hand-authored starter panels + 28 high-scoring Sinking Star bank panels), **20 Prism Shards (`S01..S20`)**, **1 Spectrum Wall**, and **4 bidirectional Shortcut Gate pairs**.

### The Symmetrical Diamond-Cathedral Axes

1. **Central Vertical Spine (`x = 0`, `y: -52.5 .. +44.0`)**  
   Forms the ceremonial axis of the entire Facility from South Apex to North Apex:
   - **South Apex (`0, -48.5`)**: *South 3-Way Confluence* (`ST1..ST3`)
   - **South-Center Lattice (`0, -36.5`)**: *Echoes × Glass* (`EG1..EG3`)
   - **South Gallery Center (`0, -24.0`)**: *Sleepers* (`S1..S4`)
   - **Origin / Spawn (`0, -6.0`, spawn at `0, -8.0`)**: *Entrance* (`E1`)
   - **Crossroads (`0, +6.0`)**: *Central Hub* (`H1`, `B2`, *Spectrum Wall*)
   - **Inner Finale (`0, +22.0`)**: *Prism Tower — Five Floors* (`P1..P4`, `F1`)
   - **North Apex (`0, +38.0`)**: *Singularity Core Sanctum* (`XC1..XC4`)

2. **Main Crossbar (`y = +6.0`, `x: -48.0 .. +48.0`)**  
   Perfect bilateral massing across the Central Hub (`0, +6`):
   - **West Arm — Mirror Hall (`-16`, `-29`, `-42`)**: Three sequential chambers (`10×10` → `10×10` → `12×12`) progressing from pure reflection prediction (`M1..M2`) to active routing (`M3..M4`) to self-crossing sanctum mastery (`M5..M6`).
   - **East Arm — Relay/Clockwork & Star Intersections (`+16`, `+29`, `+42`)**: Twin vertically stacked `10×10` primary wings at `x = +16` (*Relay Station* at `y = +11`, *Clockwork* at `y = +1`) converge eastward into *Relay × Clockwork* (`+29, +6`, `10×10`, mirroring `mirror_2`) and culminate at *Relay × Prism* (`+42, +6`, `12×12`, mirroring `mirror_3`).

3. **North Crown (`y = +22.0` & `+38.0`, `x: -22.0 .. +22.0`)**  
   - **Center (`0, +22`)**: *Prism Tower* (`12×12`), flanked symmetrically by two `10×10` Sinking Star chambers:
   - **North-East Crown (`+17, +22`)**: *Pure Prism Spoke* (`XP1..XP3`), accessible both from *Relay Station* to the south and *Prism Tower* to the west.
   - **North-West Crown (`-17, +22`)**: *Clockwork × Prism* (`XCP1..XCP3`), branching west from *Prism Tower*.
   - **North Apex (`0, +38`)**: *Singularity Core Sanctum* (`14×12`), unlocked only via a **3-set `AND`-gate** requiring `Set_Star_CP ∧ Set_Star_RC ∧ Set_Star_RP`.

4. **Lower Crossbar (`y = -7.0` / `-9.25`, `x: -47.0 .. +23.0`)**  
   - **West — Tutorial Annex (`-16`, `-29`, `-42` at `y = -7`)**: Three `10×8` mirror-fundamentals chambers aligned directly beneath the three Mirror Hall chambers (*Bounce* `T1..T3` → *Read the Room* `T4..T6` → *Tap* `T7..T9`).
   - **East — Secret Vault & Vault II (`+9.5, -9.25` branching to `+18.5, -9.25` & `+9.5, -15.1`)**: Hidden behind the secret 3rd exit of Hub `Branch` panel `H1`, containing its own internal `Branch` switch (`B1`) that toggles mutually exclusively between the East (`W1..W2`) and South (`W3..W4`) *Vault II* chambers.

5. **South Gallery Crossbar (`y = -24.0`, `x: -40.0 .. +40.0`)**  
   Five `12×8` chambers arranged symmetrically across `x = 0`:
   - **Center (`0, -24`)**: *Sleepers* (`S1..S4`), unlocked south of Entrance once `Set_Mirror1` is completed. Solving `S1..S4` opens **both** lateral gallery doors simultaneously:
   - **West Gallery Arm**: *One-Way Glass* (`-17, -24`, `D1..D5`) → *Mirror Garden* (`-34, -24`, `G1..G4`).
   - **East Gallery Arm**: *Echoes* (`+17, -24`, `K1..K5`) → *Cog and Wedge* (`+34, -24`, `Q1..Q4`).

6. **South Intersection Lattice (`y = -36.5` & `-48.5`, `x: -25.0 .. +25.0`)**  
   - **Three Pairwise `13×8` Intersections at `y = -36.5`**:
     - **South-West (`-18.5, -36.5`)**: *Sleepers × Glass* (`SG1..SG3`), `AND`-gated by `Sleepers ∧ One-Way Glass`.
     - **South-Center (`0, -36.5`)**: *Echoes × Glass* (`EG1..EG3`), `AND`-gated by `One-Way Glass ∧ Echoes`.
     - **South-East (`+18.5, -36.5`)**: *Clockwork × Echoes* (`CE1..CE3`), `AND`-gated by `Echoes ∧ Cog and Wedge`.
     - Horizontal lattice doors connect `SG ↔ EG` and `EG ↔ CE` when both adjacent intersection sets are complete.
   - **South Apex (`0, -48.5`)**: *South 3-Way Confluence* (`16×8`, `ST1..ST3`), unlocked via a **3-set `AND`-gate** requiring `Set_Star_SG ∧ Set_Star_EG ∧ Set_Star_CE`.

---

### Facility Overworld Topology, Gating & Shortcut Diagram

```mermaid
flowchart TD
    %% Central Spine & Lower Crossbar
    ENT["Entrance (0, -6) | Panel E1 | Shard S01"]
    HUB["Central Hub (0, +6) | Branch H1 & B2 | Shard S02 + Spectrum Wall"]

    ENT -->|"Solve E1 (Door_Entrance)"| HUB
    ENT -->|"Solve E1 (Door_Annex)"| ANX_A

    %% Tutorial Annex
    subgraph TUT["West Lower Crossbar: Tutorial Annex (y = -7)"]
        ANX_A["Annex A: Bounce (-16, -7) | T1..T3 | Shard S03"]
        ANX_B["Annex B: Read the Room (-29, -7) | T4..T6"]
        ANX_C["Annex C: Tap (-42, -7) | T7..T9"]
        ANX_A -->|"Solve T1..T3"| ANX_B
        ANX_B -->|"Solve T4..T6"| ANX_C
    end

    %% Secret Vault
    subgraph VLT["East Lower Crossbar: Secret Vault (y = -9.25 .. -15.1)"]
        VAULT["Secret Vault (9.5, -9.25) | V1, Branch B1 | Secret Shard S13"]
        VAULT_E["Vault II East (18.5, -9.25) | W1..W2"]
        VAULT_S["Vault II South (9.5, -15.1) | W3..W4"]
        VAULT ==>|"B1 Exit 0 (Right)"| VAULT_E
        VAULT ==>|"B1 Exit 1 (Bottom)"| VAULT_S
    end

    HUB ==>|"H1 Exit 2 (Bottom) -> Door_Vault"| VAULT

    %% West Main Arm: Mirror Hall
    subgraph MIR["West Main Crossbar: Mirror Hall (y = +6)"]
        M_CH1["Mirror 1: Mirror Turns (-16, +6) | M1..M2 | Shard S04"]
        M_CH2["Mirror 2: Route It (-29, +6) | M3..M4 | Shard S05 (needs M4)"]
        M_CH3["Mirror 3: Inner Sanctum (-42, +6) | M5..M6 | Shard S06 (par M6)"]
        M_CH1 -->|"Solve M1..M2"| M_CH2
        M_CH2 -->|"Solve M3..M4"| M_CH3
    end

    HUB ==>|"H1 Exit 1 (Left) -> Door_West"| M_CH1

    %% East Main Arm: Relay & Clockwork + Sinking Star East
    subgraph EAST["East Main Crossbar: Relay, Clockwork & Intersections (y = +1 .. +11)"]
        ECORR["East Corridor (8.25, +6)"]
        RELAY["Relay Station (+16, +11) | R1..R4 | Shards S07, S08 (needs R2), S09 (par R3)"]
        CLOCK["Clockwork (+16, +1) | C1..C4 | Shards S10, S11 (par C3)"]
        STAR_RC["Relay x Clockwork (+29, +6) | XRC1..XRC3 | Shard S17 (par XRC2)"]
        STAR_RP["Relay x Prism (+42, +6) | XRP1..XRP3 | Shard S16 (needs XRP2)"]
    end

    HUB ==>|"H1 Exit 0 (Right) -> Door_East"| ECORR
    ECORR ==>|"B2 Exit 0 (Plain) -> Door_Relay"| RELAY
    ECORR ==>|"B2 Exit 1 (Cog) -> Door_Clockwork"| CLOCK
    RELAY & CLOCK -->|"AND-Gate: Set_Relay + Set_Clockwork"| STAR_RC

    %% North Crown & Apex
    subgraph NORTH["North Crown & Singularity Apex (y = +22 .. +38)"]
        TOWER["Prism Tower: Five Floors (0, +22) | P1..P4, Branch F1 | Shard S12"]
        STAR_PRISM["Pure Prism Spoke (+17, +22) | XP1..XP3 | Shard S15 (par XP3)"]
        STAR_CP["Clockwork x Prism (-17, +22) | XCP1..XCP3"]
        CORE["Singularity Core Sanctum (0, +38) | XC1..XC4 | Shard S18 (par XC1)"]
    end

    M_CH3 & RELAY & CLOCK -->|"3-Way AND: Set_Mirror3 + Set_Relay + Set_Clockwork"| TOWER
    RELAY -->|"Set_Relay (South Door)"| STAR_PRISM
    TOWER -->|"Set_Relay (West Door)"| STAR_PRISM
    STAR_PRISM & RELAY -->|"AND-Gate: Set_StarPrism + Set_Relay"| STAR_RP
    STAR_PRISM & CLOCK -->|"AND-Gate: Set_StarPrism + Set_Clockwork (via Tower)"| STAR_CP
    STAR_CP & STAR_RC & STAR_RP -->|"3-Way AND: Set_Star_CP + Set_Star_RC + Set_Star_RP"| CORE

    %% South Gallery Crossbar
    subgraph GAL["South Gallery Crossbar (y = -24)"]
        GAL_S["Sleepers (0, -24) | S1..S4 | Shard S14"]
        GAL_D["One-Way Glass (-17, -24) | D1..D5"]
        GAL_G["Mirror Garden (-34, -24) | G1..G4"]
        GAL_K["Echoes (+17, -24) | K1..K5"]
        GAL_Q["Cog and Wedge (+34, -24) | Q1..Q4"]
        GAL_S -->|"Solve S1..S4 (West Door)"| GAL_D
        GAL_D -->|"Solve D1..D5"| GAL_G
        GAL_S -->|"Solve S1..S4 (East Door)"| GAL_K
        GAL_K -->|"Solve K1..K5"| GAL_Q
    end

    ENT -->|"Set_Mirror1 Complete (Door_Gallery)"| GAL_S

    %% South Intersection Lattice & Confluence
    subgraph SLAT["South Intersection Lattice & Confluence (y = -36.5 .. -48.5)"]
        STAR_SG["Sleepers x Glass (-18.5, -36.5) | SG1..SG3 | Shard S19 (needs SG2)"]
        STAR_EG["Echoes x Glass (0, -36.5) | EG1..EG3"]
        STAR_CE["Clockwork x Echoes (+18.5, -36.5) | CE1..CE3"]
        TRIAD["South 3-Way Confluence (0, -48.5) | ST1..ST3 | Shard S20 (par ST3)"]
    end

    GAL_S & GAL_D -->|"AND-Gate: Sleepers + One-Way Glass"| STAR_SG
    GAL_D & GAL_K -->|"AND-Gate: One-Way Glass + Echoes"| STAR_EG
    GAL_K & GAL_Q -->|"AND-Gate: Echoes + Cog and Wedge"| STAR_CE
    STAR_SG <-->|"AND: SG + EG"| STAR_EG
    STAR_EG <-->|"AND: EG + CE"| STAR_CE
    STAR_SG & STAR_EG & STAR_CE -->|"3-Way AND: Set_Star_SG + Set_Star_EG + Set_Star_CE"| TRIAD

    %% Bidirectional Shortcuts
    M_CH3 -.-|"Shortcut: Mirror (Shards S04, S05, S06)"| HUB
    GAL_G -.-|"Shortcut: Gallery (Shard S14)"| ENT
    ANX_C -.-|"Shortcut: Annex (Shard S03)"| ENT
    CORE -.-|"Shortcut: Star Axis Bridge (Shards S15, S19)"| TRIAD
```

---

## 2. Global Visual, Audio & Environmental Storytelling Systems

Before diving room-by-room, `FacilityDecor.cs`, `SpectrumWall.cs`, `StoryShard.cs`, and `FacilityShortcuts.cs` establish a cohesive visual language across all 55 rooms:

- **Sorting & Rendering Contract**:
  - `VoidGrid` blueprint backdrop (`Env_VoidGrid`) sits at `z = +0.5`, sorting order `-10`, extending 30 units past the facility bounds in every direction so non-walkable space reads like an optical drafting table.
  - Floors render at sorting order `1`, overlaid at `z = -0.003` by **7 distinct per-wing geometric floor patterns** (`Env_FloorPat_*`): `Mirror`, `Relay`, `Clockwork`, `Tower`, `Vault`, `Annex`, and `Gallery`, plus deterministic wear decals (`FloorCrack_A/B`, `FloorStain_A/B`, `FloorScuff`, `FloorGrate`).
  - Power conduits (`StoryCable`) sit at order `2` (glowing live when their source panel/exit is active); walls & corner caps at order `3` with `0.75`-unit inner `WallShade` gradients; kiosks at orders `4–6`; doors at orders `7–8` framed by `DoorPost` + glowing `DoorLamp` pairs; shards at orders `8–9`; and the player (`StoryPlayer`, speed `4.5`, `PlayerLantern` outer radius `6.0`) at order `10`.
- **Environmental Props & Overgrowth Storytelling**:
  - Every full-sized chamber receives deterministic wall-aligned set-pieces (`Decor_Console`, `Decor_Spool`, `Decor_Shelf`, `Decor_Lamp`; 1 in standard rooms, 2 in rooms `≥ 110` sq. units) and corner/edge props (`CrateA/B`, `Puddle`, `Debris`, `BrokenDrone`, `Plant`).
  - **Overgrown Wings**: Any floor whose name contains `Annex`, `Tower`, or `Gallery` is flagged `overgrown = true`, doubling corner botanical growth probability from **22% to 45%**—visually contrasting the lush, reclaimed lower/vertical sanctuary wings against the crisp industrial labs of the Main Crossbar and Sinking Star intersections.
- **Breathing & Flickering Lighting**:
  - Global `Light2D` provides cool slate visibility (`RGB(0.65, 0.72, 0.85)`, intensity `0.75`), framed by camera `AmbientVignette` and floating `AmbientDust`.
  - Every wing's `Light_*` point light gently pulses via `AmbientLightBreath` (`amount = 0.07`, boosted to `0.12` in `Light_Tower`).
  - Four liminal/hidden spaces use `FlickerLight` (`brokenness = 0.40`): `Light_Corr1` (Entrance-to-Hub threshold), `Light_Chamber2` (Mirror Hall 2), `Light_Vault` (Secret Vault anteroom), and `Light_VaultS` (Vault II South).
- **The Spectrum Wall & Prism Shards (`S01..S20`)**:
  - Mounted on the Hub's north wall left of the Tower door (`-4.0, 10.9`), `SpectrumWall` groups all 20 scene shards by room tint hue into vertical glass columns that animate upward with shimmering white caps and brighten the Hub (`WallGlow` intensity `0.1 → 1.1`) as shards are collected.
  - Three shard types exist: **Plain Shards** (immediately solid), **Panel-Woken Shards** (`needs`: faint ghost outline until a specific panel is solved, waking with a chime and expanding ring), and **Par Prisms** (`par`: ghost outline until a keystone panel is solved *flawlessly*—first try on `Predict`, or optimal par taps on `Route`/`Branch`).

---

## 3. Optical Piece & Panel Grammar Reference

| Token(s) | Piece Name | Optical Physics (`LaserEngine` & `DirectionMaps`) | Rotatable by Player / Cogs? |
| :--- | :--- | :--- | :--- |
| `E` / `X` | Entry / Exit Marker | Beam enters from non-corner edge `E` heading inward; stops upon reaching any edge cell (`X` marks targets in `Route`/`Branch`). | No |
| `_` / `#` | Void / Wall | `_` carves non-convex board silhouettes (creates inner courtyard edges!). `#` reflects a beam `180°` back the way it came. | No |
| `/`, `\` | Plain Mirror (Bumper) | `90°` diagonal reflection from both sides (`2` states). | Yes (2-state) |
| `t0..t4` | Teleporter Pad Pair | Beam enters pad `tN` and emerges from its twin `tN` **preserving direction**, skipping all intermediate cells (including walls & cogs). Reusable bidirectional doors. | No |
| `R` / `r` | Clockwise / CCW Rotator | Beam passes straight through, then **immediately rotates every rotatable piece on the entire board** by `+90°` (`R`) or `-90°` (`r`). | No |
| `a/`, `a\` | Sleeper (Activated Bumper) | **Stateful**: Asleep (ghost) on 1st hit—beam passes straight through and wakes it; acts as a normal `/` or `\` mirror on 2nd+ hits. | Yes (2-state) |
| `Dtl, Dtr, Dbl, Dbr` | One-Way Glass (Directional Bumper) | **Asymmetric**: Hypotenuse (diagonal face) reflects `90°`; the two solid/open orthogonal backs act as transparent windows (pass-through). | Yes (4-state CW) |
| `-`, `|` | Echo Pipe (Tunnel) | **Axis-selective**: Passes straight through along its open axis; reflects `180°` straight back ("echoes") when struck broadside. | Yes (2-state) |
| `Ttl, Ttr, Tbl, Tbr` | Wedge (Triangle Bumper) | **3-face reflector**: Hypotenuse deflects `90°`; the two flat legs reflect `180°` straight back. | Yes (4-state CW) |
| `S^, Sv, S<, S>` | Prism (Beam Splitter) | **Bifurcator**: Destroys incoming parent beam and spawns **two perpendicular child beams** (vertical arrival → Left + Right; horizontal arrival → Up + Down). Child beams step in deterministic ID order. If a beam hits an already-used splitter (`SplitterReused`), the run fails! | No (in current puzzles; acts as fixed prism) |

**Panel Kinds (`StoryPanelKind`)**:
- **`Predict`**: Board is locked; trace mentally and click the exact edge exit cell(s) (both exits required when a Splitter bifurcates the beam).
- **`Route`**: Tap rotatable pieces to steer the beam(s) into all marked `X` edge cell(s) (tracks tap count against optimal `Par`).
- **`Branch`**: A `Route` panel with 2–4 marked `X` exits where reaching **any single `X`** solves the panel; your chosen exit index (`0`-based in reading order: top-to-bottom, left-to-right) is saved to world state to physically switch doors and conduits!

---

## 4. Area-by-Area Deep Dive (Every Zone & Chamber)

---

### A. Central Vertical Spine & Crossroads (`x = 0`)

#### 1. Entrance Chamber
- **Location & Room ID**: Center `(0, -6)`, `10×10` (`entrance`: `x: [-5, 5], y: [-11, -1]`). Player spawns at `(0, -8)`. Connected north via `corridor` (`x: [-2, 2], y: [-1.5, 3]`).
- **Visual Identity**: Warm amber `EntranceTint` `RGB(1.00, 0.82, 0.60)`, unpatterned clean stone floor, steady warm point light (`Light_Entrance`, radius `7`, intensity `0.9`), while the northern threshold corridor (`Light_Corr1`) flickers (`brokenness = 0.4`) in cool blue.
- **How You Enter**: Starting room (`SpawnPoint`).
- **Core Gameplay Theme & Cognitive Skill**: **Zero-friction onboarding**. `E1` is the **only** panel in the entire game with `showHints = true`; every subsequent panel in the 87-panel cathedral teaches purely through structural constraint. Teaches the fundamental `Predict` loop: see `E` on the top edge, project a straight ray across empty `.` cells, and pick the opposite edge cell.
- **Panels, Sets, Shards & Shortcuts**:
  - **Panel**: `E1` (`Predict`, `5×5` Square, empty board) at `(0, -2.5)`. Solving `E1` opens `Door_Entrance` (north to Hub) and `Door_Annex` (west to Tutorial Annex), and supplies base power to `H1`, `B2`, `M1`, `R1`, `C1`, `V1`, `B1`, and `T1`.
  - **Shard**: **`S01`** at `(-4.0, -9.8)` — **Plain** shard tucked in the SW corner, teaching collectible discovery within seconds of spawning.
  - **Shortcuts**:
    - `Shortcut_Gallery_Near` at `(-3.2, -3.0)` (exit offset `(0, -1.4)`, links to Mirror Garden, requires `S14`).
    - `Shortcut_Annex_Near` at `(+3.2, -3.0)` (exit offset `(0, -1.4)`, links to Tutorial Annex C, requires `S03`).

#### 2. Central Hub
- **Location & Room ID**: Center `(0, +6)`, `12×12` (`hub`: `x: [-6, 6], y: [0, 12]`, floor centered at `(0, 6)` with south wall at `y = 2.75` and north wall at `y = 12.25`), plus `east_corridor` (`x: [0, 11], y: [4, 8]`).
- **Visual Identity**: Crisp sky-white `HubTint` `RGB(0.80, 0.88, 1.00)`, steady bright `Light_Hub` (radius `9.5`, intensity `1.0`), dominated along the NW wall by the multi-column glowing **`SpectrumWall`** at `(-4.0, 10.9)`.
- **How You Unlock / Enter**: `Door_Entrance` at `(0, -1.25)` — requires solving **`E1`**.
- **Core Gameplay Theme & Cognitive Skill**: **The Board IS the Overworld Map (`Branch` spatial isomorphism)**.
  - **`H1`** (`Branch`, `6×6` Square, *placeholder-flagged starter*) has three `X` targets positioned on the exact edges corresponding to the three physical world doors it controls: Exit `0` at `(2,5)` (right edge) powers `Cable_H1_East` → opens `Door_East` (`8.5, 6`); Exit `1` at `(4,0)` (left edge) powers `Cable_H1_West` → opens `Door_West` (`-8.5, 6`); Exit `2` at `(5,3)` (bottom edge) snakes `Cable_H1_Vault` all the way south behind the Entrance wall to open `Door_Vault` (`5.25, -9.25`). Choosing one closes the other two!
  - **`B2`** (`Branch`, `6×6` Square, *"The Cog Door and the Plain Door"*) sits at `(3.3, 5.0)` near the East Corridor mouth and foreshadows the East Wing's two mechanics before you ever enter them: Exit `0` `(1,5)` (upper-right, plain mirror route) opens `Door_Relay` (`10.75, 7.525`); Exit `1` `(4,5)` (lower-right, routed *through* rotator `R`) opens `Door_Clockwork` (`10.75, 4.475`).
- **Panels, Sets, Shards & Shortcuts**:
  - **Panels**: `H1` (`Branch`), `B2` (`Branch`) — standalone (no `StorySet`).
  - **Shard**: **`S02`** at `(-5.0, 3.9)` — **Plain** shard in the SW corner of the Hub.
  - **Shortcut**: `Shortcut_Mirror_Near` at `(-3.2, 4.0)` (exit offset `(0, 1.4)`, links to Mirror Hall 3, requires `S04, S05, S06`).

---

### B. West Lower Crossbar: Tutorial Annex (`y = -7`, `x: -47 .. -5`)

Three `10×8` overgrown green chambers aligned directly beneath Mirror Hall (`x = -16, -29, -42`), using `TutorialTint` `RGB(0.55, 0.92, 0.55)`, `Env_FloorPat_Annex` floor tiles, 45% botanical overgrowth, and steady green point lights (`intensity 0.85`). Strictly uses **plain mirrors (`/`, `\`) on `5×5` Square boards** as an optional mastery school for anyone wanting gentle scaffolding before or alongside Mirror Hall.

#### 3. Tutorial Annex A — *"Bounce"* (`Set_Bounce`)
- **Location & Room IDs**: `annex_corridor_1` (`[-11, -5] × [-8, -4]`) → `annex_a` (`[-21, -11] × [-11, -3]`, center `-16, -7`).
- **Unlock Condition**: `Door_Annex` (`-5.25, -6`) — requires **`E1`**.
- **Gameplay Theme**: **Chaining `90°` reflections (`Predict`)**. `T1` (*One Turn*): single `\`; `T2` (*Two Turns*): U-turn back out the entry edge; `T3` (*Zig-Zag*): 4-mirror staircase where every piece is active.
- **Panels, Sets & Shards**: `Set_Bounce` ("Bounce": `T1, T2, T3` at `y = -8.5`). **`S03`** at `(-19.5, -10.3)` — **Plain** shard.

#### 4. Tutorial Annex B — *"Read the Room"* (`Set_ReadTheRoom`)
- **Location & Room IDs**: `annex_corridor_2` (`[-24, -21] × [-8, -4]`) → `annex_b` (`[-34, -24] × [-11, -3]`, center `-29, -7`).
- **Unlock Condition**: `Door_AnnexA` (`-21.25, -6`) — requires **`T1, T2, T3`**.
- **Gameplay Theme**: **Filtering signal from noise & self-intersection (`Predict`)**. `T4` (*Mirrors That Do Nothing*): 2 off-line decoys; `T5` (*One On The Line*): adjacent mirror + decoy; `T6` (*Cross Your Own Path*): teaches that laser beams cross their own prior cells freely without self-blocking.
- **Panels & Sets**: `Set_ReadTheRoom` ("Read the Room": `T4, T5, T6`). No shards.

#### 5. Tutorial Annex C — *"Tap"* (`Set_Tap`)
- **Location & Room IDs**: `annex_corridor_3` (`[-37, -34] × [-8, -4]`) → `annex_c` (`[-47, -37] × [-11, -3]`, center `-42, -7`).
- **Unlock Condition**: `Door_AnnexB` (`-34.25, -6`) — requires **`T4, T5, T6`**.
- **Gameplay Theme**: **Minimal-tap `Route` isolation**. `T7` (*Turn It Down*, Par 1): 1 mirror, 1 tap; `T8` (*Only the Right One*, Par 1): ignore off-path decoy mirror; `T9` (*Two Taps*, Par 2): identical geometry to `T8` but now both path mirrors start wrong.
- **Panels, Sets & Shortcuts**: `Set_Tap` ("Tap": `T7, T8, T9`). **`Shortcut_Annex_Far`** at `(-38.5, -5.0)` (exit offset `(0, -1.4)`, opens once `S03` is collected, warping back to Entrance).

---

### C. East Lower Crossbar: Secret Vault & Vault II (`y = -9.25 .. -15.1`, `x: +5 .. +23`)

#### 6. Secret Vault Anteroom & Vault II (`Set_VaultII`)
- **Location & Room IDs**:
  - Anteroom `vault` (`[5, 13.5] × [-12, -6.5]`, floor `8×5.5` at `9.5, -9.25`).
  - East wing `vault_east` (`[13.5, 23] × [-12, -6.5]`, floor `9×5.5` at `18.5, -9.25`).
  - South wing `vault_south` (`[5.5, 13.5] × [-18.2, -12]`, floor `8×6.2` at `9.5, -15.1`).
- **Visual Identity**: Deep amethyst `VaultTint` `RGB(0.72, 0.55, 1.00)`, `Env_FloorPat_Vault` floor pattern, eerie flickering lights (`brokenness = 0.4`) in the anteroom (`Light_Vault`) and south chamber (`Light_VaultS`) contrasted with steady violet illumination in `Light_VaultN`.
- **How You Unlock / Enter**:
  - **Anteroom (`Door_Vault` at `5.25, -9.25`)**: Hidden along the Entrance's east wall! Requires Hub `Branch` panel **`H1` routed to Exit `2`** (bottom edge `(5,3)`). Because `H1` closes `Door_West` and `Door_East` when set to Exit `2`, players must notice the orange conduit snaking south out of the Hub into the Entrance!
  - **Vault II East (`Door_VaultN` at `13.9, -9.25`)**: Requires Vault `Branch` panel **`B1` routed to Exit `0`** (right edge `(1,4)`).
  - **Vault II South (`Door_VaultS` at `8.2, -12.4`)**: Requires Vault `Branch` panel **`B1` routed to Exit `1`** (bottom edge `(4,1)`).
- **Core Gameplay Theme & Cognitive Skill**: **Multi-teleporter (`t0` + `t1`) + double-pass rotator (`R`) invariants on `7×7` boards**.
  - Anteroom holds `V1` (`Predict`, `5×5` placeholder reward) and `B1` (`Branch`, `5×5`, 1-tap directional switch teaching world-door toggling).
  - Inside *Vault II*, `Set_VaultII` spans **two mutually exclusive rooms** (its 4 wall pips sit in the anteroom at `(8.0, -6.9)` so you must toggle `B1` to complete all 4!):
    - `W1` (`Predict`, `7×7`, *Two Pairs, One Cog*): Two teleporter pairs (`t0, t1`) + rotator `R` traversed **twice** (net zero final rotation, requiring dual-state tracking mid-flight).
    - `W2` (`Predict`, `7×7`, *Pad Maze*): Chained `t0 → t1` jumps where `R` is only hit at the very end.
    - `W3` (`Route`, `7×7`, *The Last Mirror*, Par 1): Reuses `W1`'s exact board; teaches backwards causal reasoning—only flipping the final mirror `(5,3)` avoids breaking the self-resetting cog loop!
    - `W4` (`Predict`, `7×7`, *The Long Way Round*): Capstone self-resetting `t0/t1/R×2` closed-Feeling labyrinth.
- **Shards**: **`S13`** at `(12.5, -11.2)` — **The Facility's Only Secret Off-Map Shard (`showOnMap = false`)**, hidden in the SE corner of the Vault anteroom.

---

### D. West Main Crossbar: Mirror Hall (`y = +6`, `x: -48 .. -6`)

All three chambers share `MirrorTint` `RGB(0.30, 0.75, 0.95)`, `Env_FloorPat_Mirror`, and pure diagonal bumpers (`/`, `\`) on `5×5` and `6×6` Square grids. Completing Mirror Hall's first chamber unlocks the South Gallery (`Door_Gallery`), and completing its third chamber lights 1 of the 3 main conduits to `Door_Tower`.

#### 7. Mirror Hall 1 — *"Mirror Turns"* (`Set_Mirror1`)
- **Location & Room IDs**: `west_corridor` (`[-11, 0] × [4, 8]`) → `mirror_1` (`[-21, -11] × [1, 11]`, `10×10` centered at `-16, +6`). Steady cyan `Light_Chamber1`.
- **Unlock Condition**: `Door_West` (`-8.5, +6`) — requires Hub **`H1` routed to Exit `1`** (left edge `(4,0)`).
- **Gameplay Theme**: **Counter-intuitive pure reflection (`Predict`, `5×5`)**. `M1` introduces a single `/` mirror; `M2` chains `\` and `/` so the beam exits right beside `E` (subverting players who expect beams to exit far away). Completing `Set_Mirror1` immediately unlocks `Door_Gallery` back in the Entrance!
- **Panels, Sets & Shards**: `Set_Mirror1` ("Mirror Turns": `M1, M2`). **`S04`** at `(-19.8, 9.8)` — **Plain** shard in NW corner.

#### 8. Mirror Hall 2 — *"Route It"* (`Set_Mirror2`)
- **Location & Room IDs**: `mirror_corridor_2` (`[-26, -21] × [4, 8]`) → `mirror_2` (`[-34, -24] × [1, 11]`, `10×10` centered at `-29, +6`). Lit by flickering violet-tinted `Light_Chamber2` (`brokenness = 0.4`).
- **Unlock Condition**: `Door_M12` (`-21.25, +6`) — requires **`M1, M2`**.
- **Gameplay Theme**: **Transition from passive observer (`Predict`) to active optical engineer (`Route`)**. `M3` (`5×5`, Par 1) is the primary campaign's first `Route` panel (tap `/` to `\`, hit `X`). `M4` (`6×6`, Par 2) scales up to 2 required flips + 1 unreachable decoy.
- **Panels, Sets & Shards**: `Set_Mirror2` ("Route It": `M3, M4`). **`S05`** at `(-31.5, 8.2)` — **Panel-Woken Shard (`needs: M4`)**.

#### 9. Mirror Hall 3 — *"Inner Sanctum"* (`Set_Mirror3`)
- **Location & Room IDs**: `mirror_corridor_3` (`[-39, -34] × [4, 8]`) → `mirror_3` (`[-48, -36] × [0, 12]`, grand `12×12` sanctum centered at `-42, +6`). Bright emerald-cyan `Light_Chamber3` (`intensity 1.2`).
- **Unlock Condition**: `Door_M34` (`-34.25, +6`) — requires **`M3, M4`**.
- **Gameplay Theme**: **Self-intersecting trajectories & multi-decoy pruning (`6×6`)**. `M5` (`Predict`) forces the beam through a loop that crosses an already-visited cell; `M6` (`Route`, Par 3) is the wing keystone with 3 active mirrors and 2 decoys, energizing `Cable_M6_Tower` all the way back to the Hub's north door.
- **Panels, Sets, Shards & Shortcuts**:
  - `Set_Mirror3` ("Inner Sanctum": `M5, M6`).
  - **`S06`** at `(-42.0, 9.2)` — **Par Prism (`par: M6`)**, requiring optimal tap solve of `M6`.
  - **`Shortcut_Mirror_Far`** at `(-38.0, 2.2)` (exit offset `(0, 1.4)`, opens once all 3 Mirror shards `S04, S05, S06` are collected, linking directly to Hub SW).

---

### E. East Main Crossbar: Primary Spokes & East Intersections (`x: +11 .. +48`)

#### 10. Relay Station — *"Relay"* (`Set_Relay`)
- **Location & Room ID**: `relay` (`[11, 21] × [6, 16]`, `10×10` centered at `+16, +11`). Divided from Clockwork below by `Wall_RelayClock_Mid` (`y = 6`).
- **Visual Identity**: Magenta-rose `RelayTint` `RGB(0.95, 0.50, 0.80)`, `Env_FloorPat_Relay`, steady `Light_Relay` (`intensity 0.85`).
- **Unlock Condition**: `Door_East` (`H1` Exit `0`) **AND** `Door_Relay` (`10.75, 7.525`, **`B2` Exit `0`** — upper-right plain route).
- **Gameplay Theme**: **Non-local spatial folding (`t0` Teleporters, `5×5` Square)**.
  - `R1` (*Hop*, `Predict`): Beam enters `t0` and exits twin `t0` preserving direction.
  - `R2` (*Over the Wall*, `Predict`): `E t0 # t0 .` — teleportation skips intermediate obstacles (`#`) completely.
  - `R3` (*Round the Back*, `Route`, Par 2): Using mirrors to fire *into* a pad from a perpendicular vector to reach a blocked edge.
  - `R4` (*Out the Way You Came In*, `Predict`): Capstone insight—teleporters are **bidirectional doors, not one-way chutes**; the beam traverses the exact same `t0` pair twice along different axes!
- **Panels, Sets & Shards**: `Set_Relay` ("Relay": `R1, R2, R3, R4`). **3 Shards**: **`S07`** (`19.9, 11.0`, Plain), **`S08`** (`16.0, 11.0`, `needs: R2`), and **`S09`** (`18.8, 9.0`, `par: R3`).

#### 11. Clockwork — *"Clockwork"* (`Set_Clockwork`)
- **Location & Room ID**: `clockwork` (`[11, 21] × [-4, 6]`, `10×10` centered at `+16, +1`).
- **Visual Identity**: Warm amber-gold `ClockworkTint` `RGB(1.00, 0.70, 0.30)`, `Env_FloorPat_Clockwork`, steady `Light_Clockwork` (`intensity 0.85`).
- **Unlock Condition**: `Door_East` (`H1` Exit `0`) **AND** `Door_Clockwork` (`10.75, 4.475`, **`B2` Exit `1`** — lower-right rotator route).
- **Gameplay Theme**: **Temporal state mutation & global side-effects (`R` CW Rotators, `5×5` Square)**.
  - `C1` (*The Mirror Changes Its Mind*, `Predict`): Hitting `R` flips `\` to `/` *before* the beam reaches it.
  - `C2` (*Action at a Distance*, `Predict`): `R` mutates **every** rotatable piece on the board simultaneously, even distant ones.
  - `C3` (*Looks Solved*, `Route`, Par 2): Cognitive trap—a mirror that *currently* points at `X` will be rotated *away* when the beam crosses `R`; you must pre-compensate for future time!
  - `C4` (*Come Round Again*, `Predict`): Traversing `R` twice in one loop (`+90°` then `+90°` = `180°`, restoring 2-state `/` & `\` mirrors to their initial orientation!).
- **Panels, Sets & Shards**: `Set_Clockwork` ("Clockwork": `C1, C2, C3, C4`). **2 Shards**: **`S10`** (`12.4, 0.5`, Plain) and **`S11`** (`18.8, -0.9`, `par: C3`).

#### 12. East Inner Intersection — *"Relay × Clockwork"* (`Set_Star_RC`)
- **Location & Room IDs**: Twin entry corridors `star_rc_corr_n` (`[21, 24] × [7.2, 10.2]` from Relay) & `star_rc_corr_s` (`[21, 24] × [1.8, 4.8]` from Clockwork) → `star_relay_clock` (`[24, 34] × [1, 11]`, `10×10` centered at `+29, +6` — exact geometric East mirror of `mirror_2`!).
- **Visual Identity**: Coral-peach blend `RelayClockTint` `RGB(0.98, 0.60, 0.55)`, `Env_FloorPat_Clockwork`, steady `Light_StarRC` (`intensity 0.90`).
- **Unlock Condition**: Dual doors `Door_Star_RC_N` (`22.5, 8.7`) and `Door_Star_RC_S` (`22.5, 3.3`), both gated by **2-Set `AND`-Gate: `Set_Relay ∧ Set_Clockwork`** (also physically bridges Relay and Clockwork once both are solved, bypassing `B2`!).
- **Gameplay Theme**: **Spacetime Folding (`t0..t3` + `R` & `r` Dual Rotators + Non-Convex Courtyards)**. Teleporters jump beams *over* cogs to prevent unwanted global rotations—or drop beams *onto* cogs mid-flight from unexpected angles while `R` (`+90°`) and `r` (`-90°`) battle for parity:
  - `XRC1` (`2W_Relay-Clock_A65_Route_Square_166`): Tier A (`65/100`), `Route`, `9×9` `Square`, Par 3 (`t0, t1, t3` + `R, r`).
  - `XRC2` (`2W_Relay-Clock_A70_Route_Cross_163`): Tier A (`70/100`), `Route`, `9×9` **`Cross`**, Par 3 (inner courtyard edge target).
  - `XRC3` (`2W_Relay-Clock_S76_Predict_LShape_167`): Tier S (`76/100`), `Predict`, `9×9` **`LShape` (rotated 90°)**, 26 steps (6 revisited cells).
- **Panels, Sets & Shards**: `Set_Star_RC` ("Relay x Clockwork": `XRC1, XRC2, XRC3`). **`S17`** at `(32.2, 9.4)` — **Par Prism (`par: XRC2`)**.

#### 13. East Outer Intersection — *"Relay × Prism"* (`Set_Star_RP`)
- **Location & Room IDs**: `star_rp_corr` (`[34, 36] × [4, 8]`) → `star_relay_prism` (`[36, 48] × [0, 12]`, `12×12` centered at `+42, +6` — exact geometric East mirror of `mirror_3`!).
- **Visual Identity**: Orchid-magenta `RelayPrismTint` `RGB(0.95, 0.46, 0.92)`, `Env_FloorPat_Relay`, bright `Light_StarRP` (radius `9.5`, intensity `0.95`).
- **Unlock Condition**: `Door_Star_RP` (`35.0, +6.0`, entered from `star_relay_clock`) — **2-Set `AND`-Gate: `Set_StarPrism ∧ Set_Relay`** (note: reaching the door physically also requires entering `star_relay_clock`, so `Set_Clockwork` is naturally completed too).
- **Gameplay Theme**: **Entangled Twin Beams across Wormholes (`S< / S>` Splitters + `t0..t3` Multi-Pair Teleporters)**. After a Prism splits the laser into two simultaneous child beams, both branches leap through shared or separate teleporter networks (`t0, t1, t2, t3`) across non-convex `8×8` silhouettes without colliding back into the used splitter (`SplitterReused` hazard!):
  - `XRP1` (`2W_Relay-Prism_A72_Predict_Cross_169`): Tier A (`72/100`), `Predict`, `8×8` **`Cross`**, dual exits `(3,0)` & `(3,7)`.
  - `XRP2` (`2W_Relay-Prism_S75_Route_Cross_168`): Tier S (`75/100`), `Route`, `8×8` **`Cross`**, Par 3, dual-target splitter routing (`28` steps, `7` revisited).
  - `XRP3` (`2W_Relay-Prism_S79_Predict_LShape_171`): Tier S (`79/100`), `Predict`, `8×8` **`LShape` (90°)**, inner courtyard edge exit `(6,3)`.
- **Panels, Sets & Shards**: `Set_Star_RP` ("Relay x Prism": `XRP1, XRP2, XRP3`). **`S16`** at `(45.8, 9.8)` — **Panel-Woken Shard (`needs: XRP2`)**.

---

### F. North Crown & Singularity Apex (`y = +22 .. +38`, `x: -22 .. +22`)

All four rooms in the North Crown use `Env_FloorPat_Tower` floor tiles, framing the upper cathedral peak.

#### 14. Prism Tower — *"Five Floors"* (`Set_Tower`)
- **Location & Room IDs**: `tower_corridor` (`[-2, 2] × [12, 17]`) → `tower` (`[-6, 6] × [16, 28]`, `12×12` centered at `0, +22`).
- **Visual Identity**: Radiant aquamarine `TowerTint` `RGB(0.40, 1.00, 0.90)`, `Env_FloorPat_Tower`, **45% botanical overgrowth**, and the strongest breathing light in the base game (`Light_Tower`, radius `10`, intensity `1.3`, `AmbientLightBreath = 0.12`).
- **Unlock Condition**: `Door_Tower` (`0, 12.25`) — **3-Set `AND`-Gate: `Set_Mirror3 ∧ Set_Relay ∧ Set_Clockwork`** (`P1` is likewise `poweredBySets` on all three).
- **Gameplay Theme**: **First Synthesis Exam (Mirrors + `t0` Teleporters + `R` Rotators on `6×6` Square)**. Despite the room's name ("Prism Tower"), the base campaign finale synthesizes the three Main Crossbar wings:
  - `P1` (*Skip the Cog*, `Predict`): `t0` jumps straight over `R`, leaving the mirror unflipped.
  - `P2` (*Through the Cog Twice*, `Route`, Par 1): Beam hits `R` twice to self-restore mirror parity.
  - `P3` (*Looks Solved, Part Two*, `Route`, Par 1): `R` is hit immediately, invalidating the bait mirror aimed at `X`.
  - `P4` (*Hall of Echoes*, `Predict`): Traverses *both* the same `t0` pad and the same `R` cog twice.
  - `F1` (*Four Compass Endings*, `Branch`, Par 1): Symbolic 4-way compass finale (`(0,3)` N, `(3,0)` W, `(4,5)` E, `(5,1)` S), where each cardinal world direction is reachable in a different single tap!
- **Panels, Sets & Shards**: `Set_Tower` ("Five Floors": `P1, P2, P3, P4, F1`). **`S12`** at `(-5.0, 27.0)` — **Plain** shard in NW corner.

#### 15. North-East Crown — *"Pure Prism Spoke"* (`Set_StarPrism`)
- **Location & Room IDs**: Dual corridors `star_prism_corr_w` (`[6, 12] × [20, 24]` from Prism Tower) & `star_prism_corr_s` (`[14, 18] × [15.5, 17.5]` from Relay Station) → `star_prism` (`[12, 22] × [17, 27]`, `10×10` centered at `+17, +22`).
- **Visual Identity**: Electric violet-magenta `PrismSpokeTint` `RGB(0.92, 0.42, 1.00)`, `Env_FloorPat_Tower`, `Light_StarPrism` (`intensity 0.95`).
- **Unlock Condition**: Accessible via **either** `Door_Star_PrismFromRelay` (`16.0, 16.5`) **OR** `Door_Star_PrismFromTower` (`9.0, 22.0`) — both require **`Set_Relay`** (so players can enter straight from Relay even before unlocking `Door_Tower`!).
- **Gameplay Theme**: **True Beam Bifurcation (`S^ / Sv / S>` Splitters) & Non-Convex Architecture (`Notch`, `Cross`, `TShape`)**. Introduces the 6th Sinking Star spoke mechanic: one beam becomes two simultaneous rays! Every `Predict` panel now demands identifying **two** exits; every `Route` panel demands satisfying **two `X` targets simultaneously** where flipping a shared upstream/downstream mirror affects one or both branches, and `_` void cutouts create **inner courtyard edges** where beams terminate mid-board:
  - `XP1` (`1W_Prism_A65_Predict_Notch_148`): Tier A (`65/100`), `Predict`, `9×9` **`Notch` (90°)**, `Sv` splitter → exits `(8,1)` & `(0,3)` (29 steps).
  - `XP2` (`1W_Prism_A73_Route_Cross_147`): Tier A (`73/100`), `Route`, `8×8` **`Cross`**, Par 6 (`S^` dual-target routing, unique optimal).
  - `XP3` (`1W_Prism_A74_Route_TShape_149`): Tier A (`74/100`), `Route`, `9×9` **`TShape` (270°)**, Par 5 (`S>` dual-target routing, inner courtyard exit `(3,6)`).
- **Panels, Sets & Shards**: `Set_StarPrism` ("Prism Spoke": `XP1, XP2, XP3`). **`S15`** at `(20.4, 25.4)` — **Par Prism (`par: XP3`)**, also required to unlock the North-South `Star` Apex Shortcut!

#### 16. North-West Crown — *"Clockwork × Prism"* (`Set_Star_CP`)
- **Location & Room IDs**: `star_cp_corr` (`[-12, -6] × [20, 24]` west of Prism Tower) → `star_clock_prism` (`[-22, -12] × [17, 27]`, `10×10` centered at `-17, +22` — exact West mirror of Pure Prism Spoke!).
- **Visual Identity**: Crimson-rose blend `ClockPrismTint` `RGB(0.96, 0.56, 0.68)`, `Env_FloorPat_Tower`, `Light_StarCP` (`intensity 0.90`).
- **Unlock Condition**: `Door_Star_CP` (`-9.0, 22.0`, inside Prism Tower's west wall) — **2-Set `AND`-Gate: `Set_StarPrism ∧ Set_Clockwork`** (and physically entered through Prism Tower, meaning `Set_Mirror3 ∧ Set_Relay ∧ Set_Clockwork` are also complete).
- **Gameplay Theme**: **Asynchronous Parallel-Beam Race Conditions (`S` Splitters + `R`/`r` Rotators)**. The deepest mechanical mind-bender in `LaserEngine`: when a splitter spawns two beams (`Beam 1` and `Beam 2`), **they step concurrently one cell per round in ID order**! When `Beam 1` steps onto a rotator `R`, it **mutates the mirrors in front of `Beam 2` mid-flight** at that exact step count! Players must track synchronized step-by-step interleaving around `LShape`, `Ring` (central donut courtyard!), and `Cross` boards:
  - `XCP1` (`2W_Clock-Prism_S81_Predict_LShape_182`): Tier S (`81/100`), `Predict`, `9×9` **`LShape` (180°)**, `Sv` + dual `R` & `r` cogs.
  - `XCP2` (`2W_Clock-Prism_S81_Route_Ring_181`): Tier S (`81/100`), `Route`, `9×9` **`Ring`** (3×3 central courtyard cutout!), Par 5 (`Sv` + `R`, inner courtyard exit `(6,3)`).
  - `XCP3` (`2W_Clock-Prism_S82_Route_Cross_183`): Tier S (`82/100`), `Route`, `9×9` **`Cross`**, Par 4 (symmetrical `S>` + twin `R` cogs → dual exits `(7,2),(7,6)`).
- **Panels & Sets**: `Set_Star_CP` ("Clockwork x Prism": `XCP1, XCP2, XCP3`). No shards.

#### 17. North Apex — *"Singularity Core Sanctum"* (`Set_Star_Core`)
- **Location & Room IDs**: `star_core_corr` (`[-2, 2] × [28, 32]`) → `star_singularity` (`[-7, 7] × [32, 44]`, monumental `14×12` apex chamber centered at `0, +38`).
- **Visual Identity**: Radiant solar gold `SingularityTint` `RGB(1.00, 0.92, 0.48)`, `Env_FloorPat_Tower`, blazing golden `Light_StarCore` (radius `11`, intensity `1.25`). Three long power conduits converge visibly up the spine from `XCP3`, `XRC3`, and `XRP3`.
- **Unlock Condition**: `Door_Star_Singularity` (`0, 30.0`, north wall of Prism Tower) — **3-Set `AND`-Gate: `Set_Star_CP ∧ Set_Star_RP ∧ Set_Star_RC`**.
- **Gameplay Theme**: **3-Spoke, 4-Spoke & 5-Spoke Grand Unification (Tier S `93–100/100`)**. Combines North/East mechanics (Splitters, Dual Cogs, Teleporters) with South Gallery mechanics (Sleepers, One-Way Glass, Triangle Wedges) across rotated non-convex courtyards (`HShape`, `Notch`, `Ring`):
  - `XC1` (`3W_Clock-Prism-Glass_S100_Route_HShape_121`): **Perfect `100/100` Tier S**, `Route`, `8×8` **`HShape` (90°)**, Par 7 (`Sv` + `R` + `Dtl/Dtr/Dbl` + `Tbl`, 27 steps, 11 revisited cells).
  - `XC2` (`4W_Core_S97_Predict_Notch_009`): **Tier S (`97/100`)**, `Predict`, `9×9` **`Notch` (270°)**, **4-Spoke** (`Clockwork × Prism × Sleepers × GlassWedge`: `S<` + `R` + `r` + `a/, a\` + `Ttl, Tbl`, 32,768 arrangements, 30 steps).
  - `XC3` (`3W_Clock-Sleep-Glass_S98_Branch_Ring_122`): **Tier S (`98/100`)**, `Branch` (4 exits at 4/4/4/5 taps), `8×8` **`Ring`**, Par 4 (30 steps, **14 revisited cells** orbiting the central courtyard).
  - `XC4` (`5W_Core_S93_Predict_Ring_097`): **Tier S (`93/100`)**, `Predict`, `8×8` **`Ring`**, **5-Spoke Ultimate Capstone** (`Relay × Clockwork × Prism × Sleepers × GlassWedge`: `S^` + `R` + `t1` + `a\` + `Ttl, Ttr` simultaneously on a donut ring!).
- **Panels, Sets, Shards & Shortcuts**:
  - `Set_Star_Core` ("Sinking Star Core": `XC1, XC2, XC3, XC4`).
  - **`S18`** at `(-5.4, 42.4)` — **Apex Par Prism (`par: XC1`)**, requiring a flawless `Par 7` solve of the `100/100` `HShape` dual-splitter puzzle `XC1`!
  - **`Shortcut_Star_Far`** at `(0.0, 41.8)` (exit offset `(0, -1.5)`, links directly across the entire 92-unit vertical spine to the South Apex `star_south_triad` once `S15` and `S19` are collected).

---

### G. South Gallery Crossbar (`y = -24`, `x: -40 .. +40`)

Five symmetrical `12×8` chambers centered at `x = -34, -17, 0, +17, +34` (`y = -24`), all dressed with `Env_FloorPat_Gallery` and **45% botanical overgrowth**. Each chamber introduces a brand-new tactical piece rule or spatial perspective via crisp `5×5` (and `6×6` in Mirror Garden) hand-authored starter sets.

#### 18. South Gallery Center — *"Sleepers"* (`Set_GallerySleepers`)
- **Location & Room IDs**: `gallery_corridor` (`[-2, 2] × [-20, -10.9]`) → `gallery_1` (`[-6, 6] × [-28, -20]`, `12×8` at `0, -24`). Lavender `SleeperTint` `RGB(0.70, 0.66, 0.95)`.
- **Unlock Condition**: `Door_Gallery` (`0, -11.25`, south wall of Entrance) — requires **`Set_Mirror1`** (`M1, M2`).
- **Gameplay Theme**: **Stateful Pass-Then-Bounce Memory (`a/`, `a\` Activated Bumpers, `5×5`)**.
  - `S1` (*Ghost*, `Predict`): First hit passes straight through `a/` and wakes it.
  - `S2` (*Second Lap*, `Predict`): Square loop with two sleepers—Lap 1 ghosts through both; Lap 2 reflects off both!
  - `S3` (*Wake It Up*, `Route`, Par 1): Turn the plain mirror (not the sleepers) to orchestrate wake order.
  - `S4` (*Four Wakes*, `Predict`): Two sleepers struck twice each from different directions (asleep → awake).
  - Solving `S1..S4` opens **both** `Door_Gallery_Sleepers` (`-6.25, -24` West) and `Door_Gallery_SleepersE` (`+6.25, -24` East) simultaneously!
- **Panels, Sets & Shards**: `Set_GallerySleepers` ("Sleepers": `S1, S2, S3, S4`). **`S14`** at `(4.4, -21.4)` — **Plain** shard (unlocks the `Gallery` shortcut).

#### 19. South Gallery Inner-West — *"One-Way Glass"* (`Set_GalleryOneWay`)
- **Location & Room IDs**: `gallery_corridor_1` (`[-11, -6] × [-26, -22]`) → `gallery_2` (`[-23, -11] × [-28, -20]`, `12×8` at `-17, -24`). Ice-blue `OneWayTint` `RGB(0.60, 0.85, 1.00)`.
- **Unlock Condition**: `Door_Gallery_Sleepers` (`-6.25, -24`) — requires **`S1..S4`**.
- **Gameplay Theme**: **Directional Asymmetry & 4-State Clockwise Tap Arithmetic (`Dtl, Dtr, Dbl, Dbr`, `5×5`)**.
  - `D1` (*Half a Mirror*, `Predict`) vs `D2` (*The Other Side*, `Predict`): Identical `Dbl` piece reflects from its diagonal face (`D1`) but acts as a window from its solid orthogonal back (`D2`).
  - `D3` (*Three Quarters*, `Route`, **Par 3**): Crucial par lesson—4-state pieces rotate *clockwise only*, so reaching `-90°` costs **3 taps**!
  - `D4` (*Through the Same Door*, `Predict`) & `D5` (*Both Windows*, `Predict`): Passing through a piece's window face first, then looping back to bounce off its mirror face (or passing both windows orthogonally).
- **Panels & Sets**: `Set_GalleryOneWay` ("One-Way Glass": `D1..D5`). No shards.

#### 20. South Gallery Outer-West — *"Mirror Garden"* (`Set_GalleryGarden`)
- **Location & Room IDs**: `gallery_corridor_2` (`[-28, -23] × [-26, -22]`) → `gallery_5` (`[-40, -28] × [-28, -20]`, `12×8` at `-34, -24`). Mint-emerald `GardenTint` `RGB(0.55, 0.95, 0.65)`.
- **Unlock Condition**: `Door_Gallery_OneWay` (`-23.25, -24`) — requires **`D1..D5`**.
- **Gameplay Theme**: **"One Room, Four Questions" — Deep Sensitivity Analysis (`6×6` Pure Mirrors)**. All four panels `G1..G4` share the **exact same 8-mirror `6×6` board**!
  - `G1` (*The Garden*, `Predict`): Trace the dense double-self-crossing baseline loop.
  - `G2` (*One Slash Away*, `Route`, Par 1): Which single mirror flip moves the exit to `(0,4)`?
  - `G3` (*Back Through the Garden*, `Route`, Par 2): Unique 2-tap reroute to `(5,3)`.
  - `G4` (*Pick a Window*, `Branch`, Par 1): 3 exits `(1,0), (4,5), (5,1)`, each reachable via a different single tap—celebrating complete mental ownership of the invariant board.
- **Panels, Sets & Shortcuts**: `Set_GalleryGarden` ("Mirror Garden": `G1..G4`). **`Shortcut_Gallery_Far`** at `(-37.5, -21.8)` (exit offset `(0, -1.4)`, opens with `S14`, warping straight back to Entrance).

#### 21. South Gallery Inner-East — *"Echoes"* (`Set_GalleryEcho`)
- **Location & Room IDs**: `gallery_corridor_3` (`[6, 11] × [-26, -22]`) → `gallery_3` (`[11, 23] × [-28, -20]`, `12×8` at `+17, -24` — exact East mirror of *One-Way Glass*). Pale gold `EchoTint` `RGB(0.95, 0.85, 0.55)`.
- **Unlock Condition**: `Door_Gallery_SleepersE` (`+6.25, -24`) — requires **`S1..S4`**.
- **Gameplay Theme**: **`180°` Retro-Reflection & Round-Trip State Reversal (`-`, `|` Tunnels + One-Way Glass & Sleepers, `5×5`)**. Tunnels pass beams along their bore, but bounce beams **`180°` straight back along their exact incoming line** when struck broadside! That retro-reflection immediately activates latent asymmetries on the return trip:
  - `K1` (`Predict`): Beam passes *down* through `Dtl`'s window, hits `-` broadside, echoes *up*, and now hits `Dtl`'s diagonal mirror face!
  - `K2` (*Second Take*, `Predict`): Same echo through sleeper `a\`—ghost on the way down, mirror on the way back up!
  - `K3` (*Corridor of Echoes*, `Predict`): 1D linear interferometer (`| - a/ E`) combining pass-through and broadside bounce in a single row.
  - `K4` (*Turn the Pipe*, `Route`, Par 1): Rotating the tunnel `-` to `|` switches it between retro-reflector and open conduit.
  - `K5` (*Double Echo*, `Predict`): Twin one-way glasses (`Dtl Dtr`) paired with `-`.
- **Panels & Sets**: `Set_GalleryEcho` ("Echoes": `K1..K5`). No shards.

#### 22. South Gallery Outer-East — *"Cog and Wedge"* (`Set_GalleryCog`)
- **Location & Room IDs**: `gallery_corridor_4` (`[23, 28] × [-26, -22]`) → `gallery_4` (`[28, 40] × [-28, -20]`, `12×8` at `+34, -24` — exact East mirror of *Mirror Garden*). Terracotta-apricot `CogTint` `RGB(1.00, 0.62, 0.45)`.
- **Unlock Condition**: `Door_Gallery_Echo` (`+23.25, -24`) — requires **`K1..K5`**.
- **Gameplay Theme**: **Opposing Rotators (`R` vs `r`) & 4-State `180°/90°` Wedges (`Ttl, Ttr, Tbl, Tbr`, `5×5`)**. Unlike 2-state `/` mirrors (where `+90°` and `-90°` do the exact same thing!), **4-state Triangle Wedges distinguish `R` (CW) from `r` (CCW)**, rotating between `90°`-deflecting diagonal faces and `180°`-bouncing flat legs!
  - `Q1` (*The Cog Turns Right*, `Predict`) vs `Q2` (*...And Left*, `Predict`): Contrasts `R` vs `r` turning a wedge between flat bounce and diagonal turn.
  - `Q3` (*Ping-Pong*, `Route`, Par 1): Beam ping-pongs *back and forth across `r`* between two wedges (`Ttl r Tbl`), mutating both wedges on every pass until one switches from flat bounce to diagonal escape!
  - `Q4` (*Dead Reckoning*, `Predict`): Capstone 3-oscillation ping-pong tracking 4-state wedge orientations across `r` and `R` while ignoring 2 untouched decoys.
- **Panels & Sets**: `Set_GalleryCog` ("Cog and Wedge": `Q1..Q4`). No shards.

---

### H. South Intersection Lattice & South Apex (`y = -36.5 .. -48.5`, `x: -25 .. +25`)

Dropping south out of `One-Way Glass` (`x = -18.5`), `Sleepers` (`x = 0`), and `Echoes` (`x = +18.5`), three symmetrical `13×8` chambers form an interconnected horizontal lattice at `y = -36.5` (`Door_Star_SG_EG` at `-9.25, -36.5` opens on `Set_Star_SG ∧ Set_Star_EG`; `Door_Star_CE_EG` at `+9.25, -36.5` opens on `Set_Star_CE ∧ Set_Star_EG`), converging south into the `16×8` South 3-Way Confluence at `(0, -48.5)`.

#### 23. South-West Lattice — *"Sleepers × Glass"* (`Set_Star_SG`)
- **Location & Room IDs**: `star_sg_corr` (`[-20.5, -16.5] × [-32.5, -28]`) → `star_sleep_glass` (`[-25, -12] × [-40.5, -32.5]`, `13×8` at `-18.5, -36.5`). Periwinkle `SleepGlassTint` `RGB(0.65, 0.76, 0.98)`, `Env_FloorPat_Gallery`.
- **Unlock Condition**: `Door_Star_SG` (`-18.5, -30.25`, south wall of One-Way Glass) — **2-Set `AND`-Gate: `Set_GallerySleepers ∧ Set_GalleryOneWay`**.
- **Gameplay Theme**: **All-`Branch` Multi-Exit Mastery with Asymmetric Glass, Wedges & Sleepers (`7×7` & `8×8` Non-Convex)**. Uniquely, **all three panels in this room are 4-exit `Branch` puzzles**, testing whether players can spot the lowest-tap escape route among four competing courtyard/outer exits when wedges bounce beams `180°` back across woken sleepers and one-way windows:
  - `SG1` (`2W_Sleep-Glass_A69_Branch_HShape_085`): Tier A (`69/100`), `Branch` (4 exits @ 5/3/4/3 taps, Par 3), `7×7` **`HShape` (90°)**.
  - `SG2` (`2W_Sleep-Glass_A69_Branch_Cross_101`): Tier A (`69/100`), `Branch` (4 exits @ 3/2/2/5 taps, Par 2), `8×8` **`Cross`**.
  - `SG3` (`2W_Sleep-Glass_A73_Branch_UShape_133`): Tier A (`73/100`), `Branch` (4 exits @ 6/7/6/7 taps, Par 6), `7×7` **`UShape` (90°)**.
- **Panels, Sets & Shards**: `Set_Star_SG` ("Sleepers x Glass": `SG1, SG2, SG3`). **`S19`** at `(-23.2, -34.0)` — **Panel-Woken Shard (`needs: SG2`)**, also required (alongside `S15`) to open the `Star` North-South Apex Shortcut!

#### 24. South-Center Lattice — *"Echoes × Glass"* (`Set_Star_EG`)
- **Location & Room IDs**: `star_eg_corr` (`[-2, 2] × [-32.5, -28]`) → `star_echo_glass` (`[-6.5, 6.5] × [-40.5, -32.5]`, `13×8` at `0, -36.5`), plus lateral bridges `star_sg_eg_corr` and `star_ce_eg_corr`. Sage-celadon `EchoGlassTint` `RGB(0.78, 0.86, 0.78)`, `Env_FloorPat_Gallery`.
- **Unlock Condition**: `Door_Star_EG` (`0, -30.25`, south wall of Sleepers) — **2-Set `AND`-Gate: `Set_GalleryOneWay ∧ Set_GalleryEcho`**.
- **Gameplay Theme**: **Optical Diodes & Resonant Cavities (`- / |` Tunnels + `D` One-Way Glass + `T` Wedges + `#` Wall Cavities)**. Expands `K1`'s basic echo trick into full 2D non-convex `LShape`, `UShape`, and `Cross` optical resonators where broadside pipes and wall cavities (`# - #`) fold beams back into one-way glass arrays:
  - `EG1` (`2W_Echo-Glass_A59_Route_LShape_208`): Tier A (`59/100`), `Route`, `9×9` **`LShape`**, Par 4 (`# - #` wall cavity + `Dbr, Dtl`).
  - `EG2` (`2W_Echo-Glass_A60_Predict_UShape_206`): Tier A (`60/100`), `Predict`, `9×9` **`UShape` (90°)**, 24 steps (8 revisited cells).
  - `EG3` (`2W_Echo-Glass_A63_Route_Cross_205`): Tier A (`63/100`), `Route`, `8×8` **`Cross`**, Par 6 (`Dtr×3` row + `-` & `|` pipes, unique optimal).
- **Panels & Sets**: `Set_Star_EG` ("Echoes x Glass": `EG1, EG2, EG3`). No shards.

#### 25. South-East Lattice — *"Clockwork × Echoes"* (`Set_Star_CE`)
- **Location & Room IDs**: `star_ce_corr` (`[16.5, 20.5] × [-32.5, -28]`) → `star_clock_echo` (`[12, 25] × [-40.5, -32.5]`, `13×8` at `+18.5, -36.5` — exact East mirror of `star_sleep_glass`). Warm honey-amber `ClockEchoTint` `RGB(0.98, 0.74, 0.50)`, `Env_FloorPat_Clockwork`.
- **Unlock Condition**: `Door_Star_CE` (`+18.5, -30.25`, south wall of Echoes) — **2-Set `AND`-Gate: `Set_GalleryEcho ∧ Set_GalleryCog`**.
- **Gameplay Theme**: **Rotating Valves (`R` & `r` Cogs flipping `-` ↔ `|` Tunnels mid-flight!)**. In *Echoes*, pipes were static during flight; here, every hit on `R` or `r` flips **every tunnel on the board by `90°`**, dynamically turning an open bore into a `180°` broadside wall (or opening a sealed pipe just before the echoed beam returns!):
  - `CE1` (`2W_Clock-Echo_A58_Predict_UShape_189`): Tier A (`58/100`), `Predict`, `9×9` **`UShape` (90°)** (`R, r` + `|, -`).
  - `CE2` (`2W_Clock-Echo_A71_Route_Notch_191`): Tier A (`71/100`), `Route`, `8×8` **`Notch` (90°)**, Par 4 (`R×3, r×2` + `|×2`, inner courtyard exit `(5,5)`).
  - `CE3` (`2W_Clock-Echo_A72_Route_Cross_188`): Tier A (`72/100`), `Route`, `8×8` **`Cross`**, Par 5 (`R` + `|, -`, unique optimal).
- **Panels & Sets**: `Set_Star_CE` ("Clockwork x Echoes": `CE1, CE2, CE3`). No shards.

#### 26. South Apex — *"South 3-Way Confluence"* (`Set_Star_SouthTriad`)
- **Location & Room IDs**: `star_south_triad_corr` (`[-2, 2] × [-44.5, -40.5]`) → `star_south_triad` (`[-8, 8] × [-52.5, -44.5]`, grand `16×8` southern sanctum at `0, -48.5`).
- **Visual Identity**: Royal orchid-violet `SouthTriadTint` `RGB(0.82, 0.72, 0.96)`, `Env_FloorPat_Vault` (echoing the hidden arcane masonry of the Vault), bright `Light_StarSouthTriad` (radius `9.5`, intensity `1.05`). Three power conduits converge from `SG3`, `EG3`, and `CE3`.
- **Unlock Condition**: `Door_Star_SouthTriad` (`0, -42.5`, south wall of Echoes × Glass) — **3-Set `AND`-Gate: `Set_Star_SG ∧ Set_Star_EG ∧ Set_Star_CE`**.
- **Gameplay Theme**: **Single-Beam Stateful Labyrinth Mastery (Tier A `70` → Tier S `98` → Perfect `100/100` Tier S)**. Whereas the North Apex (*Singularity Core*) tests multi-beam Prism bifurcation, the South Apex pushes **single-beam stateful mutation** (Sleepers waking + Cogs rotating 4-state Wedges & One-Way Glass + Echo pipes) to the absolute theoretical limit (10–12 revisited cells on a single beam!):
  - `ST1` (`3W_Sleep-Echo-Glass_A70_Route_UShape_071`): Tier A (`70/100`), `Route`, `7×7` **`UShape` (180°)**, Par 7 (`|` + `a\` + `Dbl, Dtr, Dbr` + `Tbl` → inner courtyard exit `(4,4)`).
  - `ST2` (`3W_Clock-Sleep-Glass_S98_Route_Ring_130`): **Tier S (`98/100`)**, `Route`, `9×9` **`Ring`**, Par 6 (`R, r` + `a\, a/` + `Dtr` + `Ttl, Ttr`, 28 steps, **10 revisited cells**).
  - `ST3` (`3W_Clock-Sleep-Glass_S100_Branch_Notch_065`): **Perfect `100/100` Tier S**, `Branch` (4 exits @ 4/5/6/4 taps), `8×8` **`Notch` (180°)**, Par 4 (`R` + `a\` + `Dbr` + `Ttl, Tbl×2`, 29 steps, **12 revisited cells**).
- **Panels, Sets, Shards & Shortcuts**:
  - `Set_Star_SouthTriad` ("South Confluence": `ST1, ST2, ST3`).
  - **`S20`** at `(6.2, -50.8)` — **South Apex Par Prism (`par: ST3`)**, requiring an optimal `Par 4` solve of the `100/100` `Branch` capstone `ST3`!
  - **`Shortcut_Star_Near`** at `(-6.2, -50.8)` (exit offset `(1.5, 0)`, links directly across the vertical spine to `Singularity Core Sanctum` `(0, 41.8)` once `S15` and `S19` are collected).

---

## 5. Complete Prism Shards (`S01..S20`) & Shortcut Bridges Reference

### All 20 Prism Shards (`FacilityShards.cs`)

| Shard ID | Coordinates `(x, y)` | Room ID & Zone | Wake Condition | Map Visibility | Shortcut Dependency |
| :--- | :--- | :--- | :--- | :--- | :--- |
| **`S01`** | `(-4.0, -9.8)` | `entrance` (Entrance SW) | Plain (always awake) | Shown | — |
| **`S02`** | `(-5.0, +3.9)` | `hub` (Central Hub SW) | Plain (always awake) | Shown | — |
| **`S03`** | `(-19.5, -10.3)` | `annex_a` (Tutorial Annex A) | Plain (always awake) | Shown | Unlocks **`Annex`** shortcut |
| **`S04`** | `(-19.8, +9.8)` | `mirror_1` (Mirror Hall 1) | Plain (always awake) | Shown | Unlocks **`Mirror`** shortcut (1/3) |
| **`S05`** | `(-31.5, +8.2)` | `mirror_2` (Mirror Hall 2) | **Needs `M4`** solved | Shown | Unlocks **`Mirror`** shortcut (2/3) |
| **`S06`** | `(-42.0, +9.2)` | `mirror_3` (Mirror Hall 3) | **Par Prism: `M6`** flawless | Shown | Unlocks **`Mirror`** shortcut (3/3) |
| **`S07`** | `(+19.9, +11.0)` | `relay` (Relay Station E) | Plain (always awake) | Shown | — |
| **`S08`** | `(+16.0, +11.0)` | `relay` (Relay Station Center) | **Needs `R2`** solved | Shown | — |
| **`S09`** | `(+18.8, +9.0)` | `relay` (Relay Station SE) | **Par Prism: `R3`** flawless (Par 2) | Shown | — |
| **`S10`** | `(+12.4, +0.5)` | `clockwork` (Clockwork W) | Plain (always awake) | Shown | — |
| **`S11`** | `(+18.8, -0.9)` | `clockwork` (Clockwork SE) | **Par Prism: `C3`** flawless (Par 2) | Shown | — |
| **`S12`** | `(-5.0, +27.0)` | `tower` (Prism Tower NW) | Plain (always awake) | Shown | — |
| **`S13`** | `(+12.5, -11.2)` | `vault` (Secret Vault SE) | Plain (behind `H1` Exit 2) | **Hidden (`false`)** | — |
| **`S14`** | `(+4.4, -21.4)` | `gallery_1` (Sleepers NE) | Plain (always awake) | Shown | Unlocks **`Gallery`** shortcut |
| **`S15`** | `(+20.4, +25.4)` | `star_prism` (Pure Prism Spoke NE) | **Par Prism: `XP3`** flawless (Par 5) | Shown | Unlocks **`Star`** shortcut (1/2) |
| **`S16`** | `(+45.8, +9.8)` | `star_relay_prism` (Relay × Prism NE) | **Needs `XRP2`** solved | Shown | — |
| **`S17`** | `(+32.2, +9.4)` | `star_relay_clock` (Relay × Clockwork NE) | **Par Prism: `XRC2`** flawless (Par 3) | Shown | — |
| **`S18`** | `(-5.4, +42.4)` | `star_singularity` (Singularity Core NW) | **Par Prism: `XC1`** flawless (Par 7, 100/100) | Shown | — |
| **`S19`** | `(-23.2, -34.0)` | `star_sleep_glass` (Sleepers × Glass NW) | **Needs `SG2`** solved | Shown | Unlocks **`Star`** shortcut (2/2) |
| **`S20`** | `(+6.2, -50.8)` | `star_south_triad` (South Confluence SE) | **Par Prism: `ST3`** flawless (Par 4, 100/100) | Shown | — |

### All 4 Bidirectional Shortcut Pairs (`FacilityShortcuts.cs`)

| Pair Name | Far Endpoint `(x, y)` + Exit Offset | Near Endpoint `(x, y)` + Exit Offset | Required Shard IDs | World Traversal Saved |
| :--- | :--- | :--- | :--- | :--- |
| **`Mirror`** | `mirror_3` `(-38.0, +2.2)`, exit `(0, +1.4)` | `hub` `(-3.2, +4.0)`, exit `(0, +1.4)` | `S04`, `S05`, `S06` | Bypasses `H1` choice lock (`Door_West`) & 3 Mirror chambers |
| **`Gallery`** | `gallery_5` `(-37.5, -21.8)`, exit `(0, -1.4)` | `entrance` `(-3.2, -3.0)`, exit `(0, -1.4)` | `S14` | Links outer-west Mirror Garden directly to Entrance |
| **`Annex`** | `annex_c` `(-38.5, -5.0)`, exit `(0, -1.4)` | `entrance` `(+3.2, -3.0)`, exit `(0, -1.4)` | `S03` | Links outer-west Tutorial Annex C directly to Entrance |
| **`Star`** | `star_singularity` `(0.0, +41.8)`, exit `(0, -1.5)` | `star_south_triad` `(-6.2, -50.8)`, exit `(+1.5, 0)` | `S15`, `S19` | Bridges the **entire 92.6-unit vertical axis** between North Apex & South Apex! |

---

## 6. Reserve Level Bank (`level_bank.json`) & Future Intersection Mapping

`Assets/Levels/MyPuzzles/level_bank.json` (`taxonomy: "OrderOfTheSinkingStar-6Spoke"`, `version: 2`, 18 batches) holds **208 validated procedural levels** organized around the **6 Sinking Star Spokes**: `Relay`, `Clockwork`, `Prism`, `Sleepers`, `Echoes`, and `GlassWedge` (which unifies One-Way Glass `D*` + Triangle Wedges `T*`).

Currently **28 bank puzzles** are wired into the 9 Sinking Star rooms in `BuildSinkingStarWings`, leaving **180 reserve puzzles** ready for future expansion chords or alternate difficulties:

| Bank Tier / Folder | Total in Bank | Wired in Facility | Reserve Count | Score Range | How Reserve Maps to Future / Unbuilt Intersections |
| :--- | :---: | :---: | :---: | :---: | :--- |
| **`0_PureMirrors`** | 2 | 0 | 2 | `44–63` | Extra non-convex pure-mirror challengers for *Mirror Garden* / *Mirror Hall*. |
| **`1_PureSpokes/*`** (`Prism`, `Relay`, `Clockwork`, `Sleepers`, `Echoes`, `GlassWedge`) | 24 (4 each) | 3 (`Prism`) | 21 | `40–83` | `Prism` uses 3 of 4 (`147, 148, 149`). The other 5 spokes (`Relay`, `Clockwork`, `Sleepers`, `Echoes`, `GlassWedge`) each have 4 non-convex `7×7–9×9` advanced challenges ready as "Mastery Annexes" for existing primary wings. |
| **`2_Intersections` (Wired 6 Pairs)**: `Clock×Prism` (5), `Relay×Clock` (5), `Relay×Prism` (4), `Sleep×Glass` (9), `Echo×Glass` (5), `Clock×Echo` (4) | 32 | 18 (3 each) | 14 | `40–82` | Direct drop-in expansions (e.g., expanding 3-panel intersection rooms to 4–5 panels). |
| **`2_Intersections` (Unbuilt 9 Cross-Hemisphere Pairs!)**:<br>• `Clockwork × GlassWedge` (5, **`81–95` Tier S**)<br>• `Prism × Sleepers` (5, **`72–84`**)<br>• `Relay × Sleepers` (4, **`65–80`**)<br>• `Clockwork × Sleepers` (4, **`63–80`**)<br>• `Prism × GlassWedge` (4, **`74–78`**)<br>• `Relay × GlassWedge` (9, `61–73`)<br>• `Prism × Echoes` (4, `57–70`)<br>• `Relay × Echoes` (4, `41–57`)<br>• `Sleepers × Echoes` (13, `40–48`) | 52 | 0 | **52** | `40–95` | **North-to-South Cross-Hemisphere Bridges!** Currently, North/East wings (`Relay, Clockwork, Prism`) and South Gallery wings (`Sleepers, Echoes, GlassWedge`) only meet at the 3W/4W/5W Apexes (plus `Clockwork × Echoes` via `Cog & Wedge`). These 9 reserve folders provide exact **East/West Lateral Chord Chambers** (`y ≈ -15 .. -2` on East `[+24..+48]` and West `[-48..-24]`) bridging North & South hemispheres! |
| **`3_Confluences` (Wired 3 Triads)**: `Clock×Prism×Glass` (9, up to `100`), `Clock×Sleep×Glass` (20, up to `100`), `Sleep×Echo×Glass` (8) | 37 | 5 (`XC1, XC3, ST1, ST2, ST3`) | 32 | `62–100` | Deep bench of Tier-S (`90–100`) 3-way confluences for extended endgame gauntlets. |
| **`3_Confluences` (Unbuilt 7 Triads)**:<br>`Relay×Clock×Glass` (3, **`80–95`**), `Relay×Sleep×Glass` (3), `Clock×Prism×Echo` (3), `Relay×Prism×Glass` (3), `Relay×Clock×Prism` (1, *Pure North Triad!*), `Relay×Prism×Echo` (1), `Clock×Sleep×Echo` (1) | 15 | 0 | **15** | `62–95` | `Relay × Clockwork × Prism` is the pure **East/North Triad**; `Relay × Clockwork × GlassWedge` (`80–95`) and `Clockwork × Prism × Echoes` bridge the East Crossbar to the South-East Gallery. |
| **`4_SingularityCore` (4-Spoke & 5-Spoke)** | 46 (42× `4W`, 4× `5W`) | 2 (`XC2`, `XC4`) | **44** | `63–97` | Includes 28 `Clock×Prism×Sleep×Glass` levels, 8 `Relay×Clock×Sleep×Glass` levels (`81–95`), and 3 reserve `5W` (`Relay×Clock×Prism×Sleep×Glass`) rings—leaving room for a true **6-Spoke (`6W`) Ultimate Panel** adding `Echoes` (`- / |`) to the 5-Spoke core! |

---

## 7. Master Summary Table (All 27 Facility Zones / `StorySet`s at a Glance)

| # | Zone / `StorySet` (`Title`) | Center `(x, y)` & Size | Room ID(s) | Panel IDs & Kinds | Piece Palette & Board Shapes | Door Unlock Condition | Shards & Shortcuts |
| :-: | :--- | :--- | :--- | :--- | :--- | :--- | :--- |
| 1 | **Entrance** *(no Set)* | `(0, -6)` `10×10` | `entrance`, `corridor` | `E1` (`Predict`, hints on) | Empty `5×5` Square | Open at spawn `(0, -8)` | **`S01`** (Plain); `Gallery_Near` & `Annex_Near` gates |
| 2 | **Central Hub** *(no Set)* | `(0, +6)` `12×12` | `hub`, `east_corridor` | `H1` (`Branch` 3-way), `B2` (`Branch` 2-way) | `/ \`, `R` (`6×6` Square) | `Door_Entrance`: **`E1`** | **`S02`** (Plain); `SpectrumWall`; `Mirror_Near` gate |
| 3 | **`Set_Bounce`** (*"Bounce"*) | `(-16, -7)` `10×8` | `annex_corridor_1`, `annex_a` | `T1, T2, T3` (`Predict` ×3) | `/ \` (`5×5` Square) | `Door_Annex`: **`E1`** | **`S03`** (Plain) |
| 4 | **`Set_ReadTheRoom`** (*"Read the Room"*) | `(-29, -7)` `10×8` | `annex_corridor_2`, `annex_b` | `T4, T5, T6` (`Predict` ×3) | `/ \` + decoys (`5×5` Square) | `Door_AnnexA`: **`T1..T3`** | — |
| 5 | **`Set_Tap`** (*"Tap"*) | `(-42, -7)` `10×8` | `annex_corridor_3`, `annex_c` | `T7, T8, T9` (`Route` ×3) | `/ \` (`5×5` Square, Par 1–2) | `Door_AnnexB`: **`T4..T6`** | `Annex_Far` gate (needs `S03`) |
| 6 | **Secret Vault** *(no Set)* | `(9.5, -9.25)` `8×5.5` | `vault` | `V1` (`Predict`), `B1` (`Branch` 2-way) | `/ \` (`5×5` Square) | `Door_Vault`: **`H1` Exit `2`** (Bottom) | **`S13`** (**Secret**, `showOnMap: false`) |
| 7 | **`Set_VaultII`** (*"Vault II"*) | East `(18.5, -9.25)` `9×5.5`<br>South `(9.5, -15.1)` `8×6.2` | `vault_east`, `vault_south` | East: `W1, W2` (`Predict`)<br>South: `W3` (`Route`), `W4` (`Predict`) | `/ \`, `t0, t1`, `R` (`7×7` Square) | `Door_VaultN`: **`B1` Exit `0`**<br>`Door_VaultS`: **`B1` Exit `1`** | — |
| 8 | **`Set_Mirror1`** (*"Mirror Turns"*) | `(-16, +6)` `10×10` | `west_corridor`, `mirror_1` | `M1, M2` (`Predict` ×2) | `/ \` (`5×5` Square) | `Door_West`: **`H1` Exit `1`** (Left) | **`S04`** (Plain) |
| 9 | **`Set_Mirror2`** (*"Route It"*) | `(-29, +6)` `10×10` | `mirror_corridor_2`, `mirror_2` | `M3, M4` (`Route` ×2) | `/ \` (`5×5, 6×6` Square) | `Door_M12`: **`M1, M2`** | **`S05`** (`needs: M4`) |
| 10 | **`Set_Mirror3`** (*"Inner Sanctum"*) | `(-42, +6)` `12×12` | `mirror_corridor_3`, `mirror_3` | `M5` (`Predict`), `M6` (`Route`) | `/ \` (`6×6` Square) | `Door_M34`: **`M3, M4`** | **`S06`** (`par: M6`); `Mirror_Far` gate (`S04..S06`) |
| 11 | **`Set_Relay`** (*"Relay"*) | `(+16, +11)` `10×10` | `relay` | `R1, R2` (`Predict`), `R3` (`Route`), `R4` (`Predict`) | `/ \`, `#`, `t0` (`5×5` Square) | `Door_East` (**`H1` Exit `0`**) ∧ `Door_Relay` (**`B2` Exit `0`**) | **`S07`** (Plain), **`S08`** (`needs: R2`), **`S09`** (`par: R3`) |
| 12 | **`Set_Clockwork`** (*"Clockwork"*) | `(+16, +1)` `10×10` | `clockwork` | `C1, C2` (`Predict`), `C3` (`Route`), `C4` (`Predict`) | `/ \`, `R` (`5×5` Square) | `Door_East` (**`H1` Exit `0`**) ∧ `Door_Clockwork` (**`B2` Exit `1`**) | **`S10`** (Plain), **`S11`** (`par: C3`) |
| 13 | **`Set_Tower`** (*"Five Floors"*) | `(0, +22)` `12×12` | `tower_corridor`, `tower` | `P1` (`Pred`), `P2, P3` (`Route`), `P4` (`Pred`), `F1` (`Branch` 4-way) | `/ \`, `t0`, `R` (`6×6` Square) | `Door_Tower`: **3-Way `AND`** (`Set_Mirror3 ∧ Set_Relay ∧ Set_Clockwork`) | **`S12`** (Plain) |
| 14 | **`Set_StarPrism`** (*"Prism Spoke"*) | `(+17, +22)` `10×10` | `star_prism_corr_w`, `star_prism_corr_s`, `star_prism` | `XP1` (`Predict`), `XP2, XP3` (`Route`) | `/ \`, `S^ Sv S>` (`8×8–9×9` `Notch, Cross, TShape`) | `Door_Star_PrismFromRelay` OR `FromTower`: **`Set_Relay`** | **`S15`** (`par: XP3`) |
| 15 | **`Set_Star_CP`** (*"Clockwork x Prism"*) | `(-17, +22)` `10×10` | `star_cp_corr`, `star_clock_prism` | `XCP1` (`Predict`), `XCP2, XCP3` (`Route`) | `/ \`, `R, r`, `Sv S>` (`9×9` `LShape, Ring, Cross`) | `Door_Star_CP`: **2-Way `AND`** (`Set_StarPrism ∧ Set_Clockwork`) | — |
| 16 | **`Set_Star_RC`** (*"Relay x Clockwork"*) | `(+29, +6)` `10×10` | `star_rc_corr_n/s`, `star_relay_clock` | `XRC1, XRC2` (`Route`), `XRC3` (`Predict`) | `/ \`, `t0..t3`, `R, r` (`9×9` `Square, Cross, LShape`) | `Door_Star_RC_N/S`: **2-Way `AND`** (`Set_Relay ∧ Set_Clockwork`) | **`S17`** (`par: XRC2`) |
| 17 | **`Set_Star_RP`** (*"Relay x Prism"*) | `(+42, +6)` `12×12` | `star_rp_corr`, `star_relay_prism` | `XRP1` (`Predict`), `XRP2` (`Route`), `XRP3` (`Predict`) | `/ \`, `t0..t3`, `S< S>` (`8×8` `Cross, LShape`) | `Door_Star_RP`: **2-Way `AND`** (`Set_StarPrism ∧ Set_Relay`) | **`S16`** (`needs: XRP2`) |
| 18 | **`Set_Star_Core`** (*"Sinking Star Core"*) | `(0, +38)` `14×12` | `star_core_corr`, `star_singularity` | `XC1` (`Route`), `XC2` (`Pred`), `XC3` (`Branch`), `XC4` (`Pred`) | 3W/4W/5W: `S`, `R/r`, `t1`, `a`, `D`, `T` (`8×8–9×9` `HShape, Notch, Ring`) | `Door_Star_Singularity`: **3-Way `AND`** (`Set_Star_CP ∧ Set_Star_RP ∧ Set_Star_RC`) | **`S18`** (`par: XC1`); `Star_Far` gate (`S15, S19`) |
| 19 | **`Set_GallerySleepers`** (*"Sleepers"*) | `(0, -24)` `12×8` | `gallery_corridor`, `gallery_1` | `S1, S2` (`Predict`), `S3` (`Route`), `S4` (`Predict`) | `/ \`, `a/ a\` (`5×5` Square) | `Door_Gallery`: **`Set_Mirror1`** | **`S14`** (Plain) |
| 20 | **`Set_GalleryOneWay`** (*"One-Way Glass"*) | `(-17, -24)` `12×8` | `gallery_corridor_1`, `gallery_2` | `D1, D2` (`Pred`), `D3` (`Route`), `D4, D5` (`Pred`) | `/ \`, `Dtl Dtr Dbl Dbr` (`5×5` Square) | `Door_Gallery_Sleepers`: **`S1..S4`** | — |
| 21 | **`Set_GalleryGarden`** (*"Mirror Garden"*) | `(-34, -24)` `12×8` | `gallery_corridor_2`, `gallery_5` | `G1` (`Pred`), `G2, G3` (`Route`), `G4` (`Branch` 3-way) | Dense invariant `/ \` loop (`6×6` Square) | `Door_Gallery_OneWay`: **`D1..D5`** | `Gallery_Far` gate (needs `S14`) |
| 22 | **`Set_GalleryEcho`** (*"Echoes"*) | `(+17, -24)` `12×8` | `gallery_corridor_3`, `gallery_3` | `K1..K3` (`Pred`), `K4` (`Route`), `K5` (`Pred`) | `- |`, `D*`, `a*` (`5×5` Square) | `Door_Gallery_SleepersE`: **`S1..S4`** | — |
| 23 | **`Set_GalleryCog`** (*"Cog and Wedge"*) | `(+34, -24)` `12×8` | `gallery_corridor_4`, `gallery_4` | `Q1, Q2` (`Predict`), `Q3` (`Route`), `Q4` (`Predict`) | `R, r`, `Ttl Ttr Tbl`, `\` (`5×5` Square) | `Door_Gallery_Echo`: **`K1..K5`** | — |
| 24 | **`Set_Star_SG`** (*"Sleepers x Glass"*) | `(-18.5, -36.5)` `13×8` | `star_sg_corr`, `star_sleep_glass` | `SG1, SG2, SG3` (`Branch` 4-way ×3) | `/ \`, `a*`, `D*`, `T*` (`7×7–8×8` `HShape, Cross, UShape`) | `Door_Star_SG`: **2-Way `AND`** (`Sleepers ∧ One-Way Glass`) | **`S19`** (`needs: SG2`) |
| 25 | **`Set_Star_EG`** (*"Echoes x Glass"*) | `(0, -36.5)` `13×8` | `star_eg_corr`, `star_echo_glass`, lateral corrs | `EG1` (`Route`), `EG2` (`Predict`), `EG3` (`Route`) | `/ \`, `#`, `- |`, `D*`, `T*` (`8×8–9×9` `LShape, UShape, Cross`) | `Door_Star_EG`: **2-Way `AND`** (`One-Way Glass ∧ Echoes`) | — |
| 26 | **`Set_Star_CE`** (*"Clockwork x Echoes"*) | `(+18.5, -36.5)` `13×8` | `star_ce_corr`, `star_clock_echo` | `CE1` (`Predict`), `CE2, CE3` (`Route`) | `/ \`, `R, r`, `- |` (`8×8–9×9` `UShape, Notch, Cross`) | `Door_Star_CE`: **2-Way `AND`** (`Echoes ∧ Cog and Wedge`) | — |
| 27 | **`Set_Star_SouthTriad`** (*"South Confluence"*) | `(0, -48.5)` `16×8` | `star_south_triad_corr`, `star_south_triad` | `ST1, ST2` (`Route`), `ST3` (`Branch` 4-way) | 3W: `R/r`, `a*`, `|`, `D*`, `T*` (`7×7–9×9` `UShape, Ring, Notch`) | `Door_Star_SouthTriad`: **3-Way `AND`** (`Set_Star_SG ∧ Set_Star_EG ∧ Set_Star_CE`) | **`S20`** (`par: ST3`); `Star_Near` gate (`S15, S19`) |
