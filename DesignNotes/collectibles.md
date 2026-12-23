# RECOMMENDED SYSTEM

## Name: THE SPECTRUM (one collectible: the Prism Shard; one drip: Glints)

**Fiction (no text):** the central prism in the Prism Tower shattered. Its shards are scattered across seven wings, each in its wing colour (the existing `StoryRooms` tints). The hub's Spectrum Wall is the empty frame; filling it brings the facility back to light and song.

### Collectible types (just two)
1. **Prism Shard** (saved): a slow-turning triangle of glass in the wing colour that throws a tiny rainbow on the floor; pickup = bright chime + a short ray flying toward the hub. 30 in total.
2. **Glint** (NOT saved, drip): soft light motes in each room; walking through plays the next note of that room's pentatonic scale (chain resets after ~3 s). Respawn each visit. Zero save cost; makes walking feel good and teaches "stuff in the world is touchable".

### Three layers (+ the mastery pass inside layer 3)
| Layer | What | How hidden | Feels like |
|---|---|---|---|
| Drip | Glints, 3-6 per room | in the open, along walls/cables | Lego studs / Banjo notes: feedback |
| Curiosity | 2 shards per wing: **Nook** (off-path, visible) and **Revealed** (alcove or cable-stub niche that lights/opens when a named panel is solved - `IStoryReactive` + Light2D) | detour + notice cable | Witness: "that cable goes somewhere" |
| Aha + Mastery | 1 **Secret** (varies per wing: Branch-gated alcove / hum / darkroom / secret wall via `requiresChoices`) and 1 **Par prism** (floats over the wing's keystone panel once solved at par; exists in a visible "not yet" state) | knowledge / skill | Animal Well + Celeste |

### Exact counts (30 shards)
| Wing (colour) | Shards | Notes |
|---|---|---|
| Entrance + Hub (white) | 2 | Entrance nook (teaches pickup, 20 s in); Hub Branch-B2 alcove (secret) |
| Tutorial Annex (green) | 3 | nook, revealed, par on T3 - no secret (keep it gentle) |
| Mirror Hall (cyan) | 4 | nook, revealed (M3 cable stub), secret (hum, mirror_3), par on M6 |
| Relay Station (pink) | 4 | nook, revealed, secret (darkroom), par on R4 |
| Clockwork (orange) | 4 | nook, revealed, secret (secret wall), par on C4 |
| Prism Tower (teal) | 4 | nook, revealed, secret (stand-still or reflection later), par on F1 |
| Vault + Vault II (violet) | 4 | nook, revealed, secret = inside the B1 secret vault, par on W4 |
| Gallery (gold) | 5 | one per chamber, each by a different method (Sleeper: nook; OneWay: revealed; Echo: hum; Cog: par; Garden: secret) |
| Total | 30 | wall has 8 columns |

Glints: ~4 per room x ~35 rooms (not counted, not saved). Keystone panels must be Route/Predict (Hidden has no par).

### Tracking (wordless)
- **Spectrum Wall** in the hub: 8 glass columns (white, green, cyan, pink, orange, teal, violet, gold); notches fill, the hub floor brightens with each. THE central display.
- **Map:** filled/hollow wing-coloured triangles in each visited room for shards flagged `showOnMap` (nook, revealed, par visible; secrets never shown). Unvisited rooms show nothing, except 1-2 faint "rumour" triangles at the edge of unexplored wings.
- **Player halo:** one orbiting mini-prism per completed wing (max 7).
- **Wing beacon:** completing a wing lights its corridor lamps and plays a one-shot chord.

### Reward ladder
1. First shard (entrance, ~20 s): chime + ray to hub; next time in the hub the Wall's first notch is lit. Teaches the loop.
2. Each shard: a notch, brighter hub.
3. Wing complete (4/4, or 3/3, 5/5): **shortcut door** opens (e.g. Mirror Hall far end -> hub, Gallery end -> entrance) + corridor lamps + halo prism + a music layer for that wing (phase 2). The real, felt reward: less backtracking in a facility 100 tiles wide.
4. 4 wings complete: **Prism Sight** (hold a key in a panel to ghost-preview the first beam segment; solves with it do not count as par) - phase 3, optional.
5. 7 wings complete: the Tower prism reassembles, the hub floods with rainbow, the facility plays its song; silent, textless ending.
6. 30/30: reveal **Spectrum Annex** (7 hard chambers) - phase 4, optional.

### Build order (minimum viable first)
1. **MVP (~1.5 days):** `StoryFound` save + `GameProgress` API; `StoryShard` + `MakeShard`; 8 shards (entrance nook + nook + revealed in Mirror/Relay/Clockwork/Tower... ~8 total, plus 1 Branch alcove in Hub); Spectrum Wall (basic); map triangles.
2. **+1 day:** par prisms (`StoryPanel.IsFlawless`) + secrets (hum, darkroom, secret wall) -> all 30 placed; wing-complete shortcut via `StoryDoor.requiresFoundWing`.
3. **+1 day:** Glints with scale notes; player halo; corridor lamps.
4. **Later:** music layers, Prism Sight, finale, Annex bonus wing; Studio "star cell" only if community boards become a focus.

### What NOT to do
- No second currency (no lens fragments + shards + data crystals). One medium collectible; everything else is a *hiding method*.
- No text/counters/toasts. Counts must be visible in the world, never "12/30".
- Do not gate the main path or any wing's main door behind shards. Only shortcuts and bonuses are gated.
- Nothing permanently missable or soft-lockable (a Branch alcove is a short stub; both exits stay reachable by re-solving).
- No timers, escort bots, or carry puzzles in v1 (save state, pathing).
- Do not reveal secrets on the map; do not make hum the only cue (sound toggle exists -> add shimmer).
- Do not touch PanelScreen or core puzzle rules in the MVP.
- Do not persist or count Glints: texture, not progress.

### Top 5 ideas (impact x feasibility)
1. Prism Shard + Spectrum Wall
2. Wing-complete shortcut doors
3. Par prism over the kiosk (flawless already computed in PanelScreen)
4. Branch-gated alcove + secret wall via `requiresChoices`
5. Beam-lit alcove / cable-stub niche that opens when a panel is solved

(65 ideas, the cheap-10 with code touchpoints and the full scoring table follow below.)

---

# IDEA LOG

Started 2026-12-22 21:25 (Get-Date). Appended per round.

## ROUND 0 - What the code says (facts that constrain every idea)

- Story state lives in `ProgressData` (`StorySolved` HashSet<string>, `StoryChoices` Dictionary<string,int>, `StoryBest` Dictionary<string,int>, `StoryVisited` HashSet<string>, position). `GameProgress` wraps it with `SolveStoryPanel / SetStoryChoice / RecordStoryBest / VisitStoryRoom`. `StartNewStory()` clears all of those. JSON via `ProgressData.ToJson/FromJson`, `CurrentVersion = 1`. **A new `HashSet<string> StoryFound` is the whole persistence layer** (id strings like `"mirror_1/s2"`); it must be cleared in `StartNewStory` and serialized in ToJson/FromJson (old saves simply lack the field -> empty; verify FromJson tolerates a missing key).
- `StoryWorld.Start()` scans every `MonoBehaviour` for `IStoryReactive` (`Refresh(StoryWorld, bool animate)`) and calls `RefreshAll` after each solve. **Any new world object implementing `IStoryReactive` is refreshed on load and on every solve for free** - the hook for collectibles that appear/vanish/light up depending on state.
- `StoryWorld.Update()` calls `DiscoverRoom()` every frame (`StoryRooms.At(player.Position)`): a per-frame "player is in room X" hook already exists. Pickups can be a tiny `StoryPickup : MonoBehaviour, IStoryReactive` with a trigger collider, or a distance check polled by `StoryWorld`.
- `StoryPlayer` is a Rigidbody2D mover (click-to-walk, WASD). Trigger colliders need no player changes. Click-to-walk means a pickup 1-2 tiles off a path needs a deliberate detour.
- `StoryDoor` opens on `requires` (panels), `requiresSets` (`StorySet`), `requiresChoices` (Branch exit). **Doors are the existing secret-wall mechanic**: a door whose slab looks like wall, keyed by `requiresChoices`.
- `MapScreen.Open` rebuilds UI from `StoryRooms.All` (visited only) + dots per panel + "You". Adding a per-room shard silhouette is ~10 lines with `UiFactory.Panel`. It is deliberately label-free.
- `StoryWorld.Toast(string)` exists, but the wordless rule means collectibles must use sound/light/particles, not toasts.
- Rooms (tint = wing): entrance(warm), hub, mirror_1..3 (cyan), relay (pink), clockwork (orange), tower (teal), vault/vault_east/vault_south (violet), annex_a/b/c (green, T1-T9), gallery_1..5 (Sleeper, OneWay, Echo, Cog, Garden). Facility spans x -77..23, y -23..28. **Colour = wing is a free visual language.**
- Panels (builder): E1, H1, B2, M1-M6, R1-R4, C1-C4, V1, B1, W1-W4, P1-P4+F1, T1-T9, plus gallery chambers. About 45-55 panels. Builder style is procedural (`MakePanel`, `MakeDoor`, `MakeCable`), so a `MakeShard(parent, id, pos, color, sprite)` helper fits.
- Existing reward loop: solve -> cable lights -> door opens; set pips; flawless gold star; secret vault via Branch (B1). Collectibles must add an **optional second channel**, never gate the main path.
- `fun_brainstorm.md` already floated prism collectibles lighting a hub wall, a vault ability and "the facility is a song". This builds a concrete system on top.

## ROUND 1 - (1) COLLECTIBLE TYPES

Format: ID Name - what / look+sound / fiction. WHY: feel. Cost S/M/L. Risk.

**Tiny drips (feedback, frequent)**

1. **Glints (light motes)** - 3-8 soft dust-mote lights drifting along a room's walls and cables; walking through absorbs one and plays the next note of that room's scale (rising pentatonic, chain resets after 3 s). Fiction: stray light leaking from the failing grid. WHY: Lego-stud / Mario-coin feedback for merely walking; turns walking into a tiny melody. S. Risk: clutter; keep soft and few.
2. **Cable sparks** - when a panel is solved the cable pulse leaves a spark at the door end; collect it to "charge" the player's body light a little. WHY: the solve reward becomes physical. S. Risk: redundant with the door opening.
3. **Beam dust** - on the panel screen, motes drift along a solved beam; clicking them collects. WHY: tactile post-solve beat. M (PanelScreen is 22 KB). Risk: breaks solve -> leave flow.
4. **Footstep glow** - once a room's collectibles are all found, it leaves faint glowing footprints behind you. WHY: pure acknowledgement. S. Risk: cosmetic only.

**Medium findables (curiosity)**

5. **Prism shards** - triangular glass shards in wing colours, ~0.5 tile, slowly turning, throwing tiny rainbow lines on the floor. Pickup: bright chime + a short beam flash from the player toward the hub. Fiction: the central prism shattered; shards are scattered across the wings. WHY: the thing you collect IS the game's medium (light). S. Risk: collectible-soup; keep one type central.
6. **Lens fragments** - 4 fragments build one lens (quartered disc); one lens per wing; assembled lens gives an ability. WHY: Zelda heart-piece logic; "3/4" is a pull. M. Risk: inventory art.
7. **Data crystals** - dark crystals that, next to a dusty terminal, project a wordless hologram (a short beam-diagram animation: a hint/solution glimpse). Fiction: researchers' logs, as pictures. WHY: Obra Dinn/Witness audio logs for a wordless game. L. Risk: authoring cost per log; spoilers.
8. **Echoes (beam recordings)** - a faint ghost beam replays in a room; standing in it plays that beam as notes (colour -> pitch, bounces -> rhythm). Collect = stand in it until the replay ends. WHY: audio log without text; beam as music. M. Risk: needs beam-path data per echo (authored waypoint list).
9. **Signal fragments (a scale)** - 7 hidden notes of a scale; each is heard when near; the finished scale plays a melody in the hub. WHY: Banjo-Kazooie notes + "the facility is a song". S/M. Risk: audio quality; only 7.
10. **Lost drones** - tiny maintenance bots stuck in corners/behind doors; approach and their eyes light, they follow a few seconds then ride a cable back to the hub and idle there bobbing. WHY: rescue is emotional (Jinjos, Toads); a living hub. M. Risk: follow AI/pathing in corridors.
11. **Mirror sets** - small mirror charms found in the world, shelved in the hub; each changes mirror skin (brass, crystal, neon) in every panel. WHY: charm-like cosmetic visible in the core game. M. Risk: touches BoardView/CellView.
12. **Restorable lights** - dead ceiling lights in rooms; a floor plate or fuse panel relights them; room fully lit = a pip on the map. WHY: "world that reacts"; Light2D and FlickerLight already exist. M. Risk: per-room light rig tuning.
13. **Dust-covered terminals** - dim terminals; walk near and dust blows away, revealing a one-screen micro-puzzle (2x3 board); solved = shard. WHY: Witness-style panel hunting using existing StoryPanel. M. Risk: puzzle authoring; dilutes main path.
14. **Seed prisms** - carry a seed from one room to a socket in another; it grows into a crystal tree in the hub/garden. WHY: Short Hike carry-and-deliver, spatial memory. M. Risk: carrying state must save/restore.

**Rare secrets (the aha)**

15. **Ghost shard** - exists only where a swept beam from a dormant emitter lights it; a cable stub pointing at a dark patch is the clue. WHY: Witness "that line leads to...". M. Risk: faked with Light2D proximity fade.
16. **Hum shard** - no icon; a low hum rises in volume/pitch as you approach. WHY: pure audio/spatial discovery (Animal Well-ish). S. Risk: sound-off players (SoundPlayer.Toggle exists) -> add a faint shimmer.
17. **Secret-wall shard** - behind a wall slab that opens only when a Branch panel is routed to the "other" exit or two panels are in particular states (`StoryDoor.requiresChoices`). WHY: layered knowledge. S. Risk: must never block the main path.
18. **Teleporter-locked shard** - an island shard reachable only through a world "stasis pad" pair (a pad in one room, exit in a closed closet). WHY: spatial leap, matches the teleporter vocabulary. M. Risk: world teleporter object does not exist in StoryPlayer.
19. **Darkroom shard** - an unlit closet; entering kills the ambient light, the shard glows far away. WHY: tension + spatial memory; a Light2D toggle. S. Risk: keep short.
20. **Cable-stub shard** - a cable runs into a wall; when its source panel is solved the cable lights and a decorative panel at the end slides open revealing a shard. WHY: "follow the cable" is already the visual language. S. Risk: cable endpoint authoring.
21. **Sequence shard** - three floor plates with three tones; step in the order shown by coloured marks on a wall mural. WHY: Gorogoa/Obra Dinn deduction in the world. S. Risk: brute-forceable (acceptable).
22. **Reflection shard** - visible only in a polished floor strip (mirror); its real location is the mirrored point. WHY: on-theme aha. M. Risk: reflected renderer needed.
23. **Idle shard** - appears if you stand still in one specific room ~20 s (the facility "settles"), with a faint pulse as the hint. WHY: Outer Wilds-style waiting. S. Risk: undiscoverable.

**Mastery collectibles**

24. **Par prism** - solving a panel at/below par spawns a shard floating above that kiosk. WHY: Celeste strawberry, spatially tied to the puzzle. S. Risk: duplicates the gold star - make this the star's physical form.
25. **Gold star -> shard** - the flawless gold star itself becomes the pickup. WHY: one currency. S. Risk: keep Levels-mode stars separate.
26. **Streak spark** - 3 flawless panels in a row make the kiosk chain sparkle; temporary speed boost. WHY: Mario star timer. S. Risk: gimmick.
27. **Sealed-run shard** - clear all four W panels without leaving Vault II and a shard drops. WHY: gauntlet. M. Risk: per-room session counter.

ROUND 1: 27 ideas logged. Next: where/how found, tracking, rewards, editor tie-ins.


## ROUND 2 - (2) WHERE and HOW they are found (placement mechanisms)

Verified fact: `ProgressData.FromJson` tolerates missing fields ("Missing fields keep their defaults"); `StoryVisited` is the exact pattern to copy (List<string> in `story.visited`). No version bump needed.

28. **In plain sight, off the path** - a shard in a side nook of a room that the main route doesn't touch (Mario's "red coin in the open"). WHY: teaches the collectible exists; first one in the Entrance. S. Risk: none.
29. **Behind a mirror-puzzle: the Shard Panel** - a mini panel (a regular `StoryPanel` with a tiny Route/Predict asset) in a closet whose solve cable lights a niche. Reuses `MakePanel` + `MakeCable` + a niche `StoryDoor`. WHY: puzzle IS the key; Witness hidden panels. M. Risk: asset authoring.
30. **Beam-visible only** - shard sits in a dark alcove lit only when a given panel is solved (its cable pulse lights a `Light2D`; the shard `IStoryReactive` fades in on `Refresh`). WHY: solving one thing reveals what the next is for. S. Risk: nothing.
31. **Behind Branch exits** - one Branch exit leads to the main door; the other exit opens a different door to a shard alcove (`requiresChoices`). Re-solving the Branch the other way closes the first door - you can only take one per visit, so the player learns Branch panels are re-routable (B2 in the hub, B1 in the vault already do the setup). WHY: reuses the best existing trick; knowledge-gated. S. Risk: soft-lock if door closes behind them in a dead end - alcove must be a short stub.
32. **After par** - solve under par -> kiosk-top shard (idea 24). Tracking: `StoryBest` already exists; the par value per panel needs a source (PuzzleAsset has a "par"/optimal? check `StoryPuzzleAsset` / `Scoring.cs`). WHY: Celeste. S. Risk: par accuracy.
33. **Secret wall via beam** - a wall tile looks like wall but has a faint hairline; the room's cable runs *into* it; when its panel is solved the line flares and the tile opens (a `StoryDoor` skinned as wall). WHY: noticing an anomaly in the visual language. S. Risk: players don't notice -> second hint: a faint sound under it.
34. **Reachable only through a teleporter** - the Gallery wing's Echo chamber (gallery_3) holds a puzzle with teleporters; add a world "stasis pad" pair there (walk onto A, emerge at B in a closet room off the map). Map shows a ghost cell. WHY: spatial hop. M. Risk: new world object + map edge case (room not contiguous).
35. **Inside an unlit room** - tower_corridor/closet unlit; `Light2D` on the player only (radius ~2). Shard has a light "ping" every 4 s. S. Risk: players who skip it - fine.
36. **Requires a sequence of panel states** - e.g. W1 solved at exit 0, then H1 solved, then B2 flipped to exit 1 -> a distant door in the Annex opens. Players must remember a cross-wing relation. WHY: Obra Dinn-style cross-referencing. S (data only). Risk: too opaque; limit to one or two in the whole game, give a visual cue (matching colour wire-marks).
37. **Listening for a hum** - idea 16 placement: distance-attenuated `AudioSource` per shard (volume only when within 8 tiles, pitch rising). S.
38. **Following a cable stub** - idea 20 placement; every wing has at least one orphan cable (grey, unpowered) that is a clue: it lights when a distant panel is solved, and leads to a niche.
39. **Room-clear trigger** - collect 3 Glints in a room within the same chain -> a 4th appears. WHY: chain rewards play (Banjo notes combo-feel). S.
40. **Visible from afar, reachable later** - a shard seen through a window/grating in the hub that you can only reach after an ability (see rewards). WHY: Metroid-like promise; Animal Well. S (place the shard in an unreachable cell; a `StoryDoor`-like barrier gated by ability flag). Risk: needs the ability.
41. **Hidden in the map** - the map screen shows a tiny shape in an *unvisited* region (a rumour), such as a faint cyan triangle at the edge of the Annex wing before you ever entered. WHY: knowledge-as-progress cue; free. S.

## ROUND 3 - (3) TRACKING without text

42. **Spectrum Wall (hub shrine)** - a wall in `hub` with 7 vertical glass slots (one per wing colour) each with 4 notches; each found shard sends a beam from where you picked it up (or just appears) to fill a notch. The wall light spills into the hub floor, so the hub itself brightens as you progress. WHY: the Witness/Outer Wilds "the world is the HUD". S/M (a SpriteRenderer row + Light2D; refresh from `StoryFound`).
43. **Constellation ceiling** - 28 star points in the hub ceiling (or the Tower) light as found; the lines between them (a prism diagram) draw in. WHY: pretty, no UI. M.
44. **Chord that grows** - the hub's ambient drone gains one layer per wing completed (7 voices -> full chord). Walking into the hub on a return trip is the satisfaction. WHY: "the facility is a song" from fun_brainstorm. M. Risk: audio mixing; SoundPlayer must support layers.
45. **Facility lights** - each wing's corridor lamps get brighter per shard found (4 steps). Visible when walking through. S (Light2D intensity from count).
46. **Map silhouettes** - on `MapScreen`, each visited room draws N small triangles: filled = found, hollow = missing; unvisited rooms show nothing (keeps secrets) except the special "rumour" shape (idea 41). S. Touchpoint: MapScreen.Open loop over rooms.
47. **Player drone upgrade** - the little player body (`StoryPlayer.visual`) gains orbiting mini-prisms (one per wing completed, up to 7 forming a rainbow halo). WHY: you carry your progress; visible in every screenshot. S.
48. **Per-wing door emblems** - the wing's entry door slab shows a 4-notch gauge that fills; at a glance, "I'm 3/4 here, come back". S.
49. **Ping on Tab** - hold Tab (map) and nearest missing shard in the *current wing* pulses faintly in a direction ring; a late-game accessibility aid, not default. S. Risk: kills secrets; unlock only after wing's 3rd shard.

## ROUND 4 - (4) WHAT THEY GIVE

50. **Hub rebuild (world changes)** - hub walls grow murals/colour/plants as colour columns fill; at 7/7 the hub floods with rainbow and the ceiling opens. WHY: reward you can SEE every time you cross the hub. M.
51. **Ghost shot (vault ability)** - after wing 3 completes: a *peek* verb at panels - hold a key to preview the first 2 beam segments in Predict panels (a "ghost beam"). WHY: new verb that helps but doesn't trivialize; fun_brainstorm vault ability. M-L (touches `PanelScreen`/board). Risk: affects scoring/flawless -> exclude ghost-shot solves from par credit.
52. **Shortcuts** - complete a wing's 4/4 and a dead-end corridor opens back to the hub (the Mirror Hall's far end links to the hub) - reduces backtracking (the facility is -77..23 wide; walking the Gallery wing and back is a slog). WHY: real utility reward; Dark Souls shortcuts. S (a `StoryDoor` with a shard-count requirement: add `requiresFound` string[]/count).
53. **Hub changes: elevator/light-bridge** - 14 shards opens a bridge in the Prism Tower top. M.
54. **Bonus wing: "Spectrum Annex"** - 28/28 reveals a short 7-chamber wing, each a pure puzzle with each colour's gimmick; the hardest puzzles. WHY: Celeste B-sides: mastery for fans. L (7 puzzles = LevelIdeas pipeline).
55. **Finale ending** - all 7 colours lit -> the central prism in the Tower reassembles, a beam goes up and the facility plays its song; credit-free silent ending (no text). WHY: closure. M.
56. **Palette swaps** - after each wing, a new beam colour/trail for the player's walking light and Levels-mode laser. WHY: cosmetic ownership. S.
57. **Music layers** - each wing's shards add instrument layers to that wing's ambient loop (idea 44 at wing scale). M.
58. **Mirror skins** - idea 11 as reward for wings. M. Risk: touches core rendering.
59. **Companion bots in the hub** - rescued drones populate the hub, each doing a little loop (one polishes the wall, one blinks at the prism). S/M.
60. **Echo replay theatre** - a hub room where collected Echoes (idea 8) play in sequence as a light show. M.

## ROUND 5 - (5) Panel Studio / replay / mastery ties

61. **Studio shard slot** - in the Panel Studio editor, the creator can place one "star cell" on a board: if the player's solved beam passes through that cell (a visual diamond), they earn the creator's star. Stored in the shared level code. WHY: puzzle creators design optional challenges (a path variant: "can you route through the diamond?"). M. Risk: format change of puzzle data; needs the data model + shareable code to carry it.
62. **Collect-3-diamonds boards** - Levels-mode / Studio boards with up to 3 diamonds on cells the beam must cross; flawless + all diamonds = gold. Fits the existing star language. M. Risk: puzzle scoring changes (`Scoring.cs`).
63. **Gallery as showroom** - user-made panels get placed in a "Visitors' Wing" (gallery_6) in the facility and each community panel solved drips a Glint; no shards, to protect the finite count. M/L.
64. **Replay-for-par** - a "shard ghost" appears floating over a solved panel's kiosk only if par was NOT yet beaten; it vanishes when you beat par: a visible "to do" in the world. WHY: Mastery as environmental cue. S. Same as idea 24 but with a before-state.
65. **No-undo/low-effort shard in Hidden/Deduce** - Deduce panels where a flawless (no wrong elimination) solve yields a shard. S. Risk: guess luck - use "fewest probes" as par instead.

ROUND 2-5: ideas 28-65. Total so far 65 (includes variants). Next: cheap-10 with code touchpoints, scoring, then the final system.

## ROUND 6 - (6) THE CHEAPEST 10 (about a day each) with code touchpoints

Verified: `PanelScreen` already computes flawless (`_panel.Best <= par` for Route, `Best == 1` for Predict; Hidden shows no par dots) and `StoryPanel.Best` exists. So "par prism" needs NO new scoring logic: `StoryPanel.IsFlawless` (new 3-line property) + a `StoryShard` that refreshes visible when its keystone panel is flawless.

Common plumbing (do once, ~half a day):
- `ProgressData`: `public readonly HashSet<string> StoryFound = new HashSet<string>();` + `story["found"]` list in `ToJson`, read in `FromJson` exactly like `visited` (lines ~94-96, ~141-144). No version bump.
- `GameProgress`: `HasFoundShard(id)`, `FindShard(id)` (returns true if new, sets `StoryStarted`, mirrors `VisitStoryRoom`), `StoryFoundCount`, `FoundInRoom/ByWing(prefix)`; `StartNewStory()` adds `Data.StoryFound.Clear()`.
- `StoryShard : MonoBehaviour, IStoryReactive` (new file in Presentation/Story): fields `shardId`, `wing` (enum/colour), optional gate (`StoryPanel[] requires`, `StoryPanel flawlessOn`, `StoryChoice[] requiresChoices`, bool `hidden`). `Refresh()` -> shows/hides/dims per gate and found state. `OnTriggerEnter2D(Collider2D)` (tag/Component `StoryPlayer`) -> `world.Progress.FindShard(id)` -> chime + burst + `world.RefreshAll(true)`.
- `LaserTraceSceneBuilder.BuildFacility`: `MakeShard(env.transform, id, pos, colour, gate...)` helper next to `MakePanel/MakeDoor`; sprite via `ProceduralSprites` (already used: `ProceduralSprites.Star`); add a `Light2D` for glow.
- `MapScreen.Open`: after rooms loop, for each `StoryShard` in visited room draw 10x10 px triangle: filled in wing colour if found, outline (dim) if not - and only for shards flagged `showOnMap` (not for rare secrets).
- `StoryWorld`: caches `List<StoryShard>`, passes through `RefreshAll` (already works via IStoryReactive).

The ten:

C1. **Shard pickup (core)** - `StoryShard`, `StoryFound`, trigger pickup, chime (reuse `SoundPlayer`), spawn burst; 1 shard in entrance to teach. S. Risk: low (pattern already in codebase).
C2. **Spectrum Wall in the hub** - 8 columns x notches built by `BuildFacility`; `SpectrumWall : IStoryReactive` fills notches from `StoryFound` (alpha tween on animate), Light2D intensity scales with count. S-M. Risk: composition/art.
C3. **Map triangles** - `MapScreen` filled/hollow triangles per visited room (above). S. Risk: map clutter.
C4. **Player halo** - `StoryPlayer.visual` child ring of up to 7 tiny prisms that appear per completed wing (or per 4 shards). Refresh from `StoryWorld.RefreshAll`. S. Risk: cosmetic only.
C5. **Par prism** - `StoryShard.flawlessOn = panel`; keystone panel per wing. Needs `StoryPanel.IsFlawless(progress)` mirroring PanelScreen logic (Route: Best>0 && Best <= Par; Predict: Best==1). S. Risk: Hidden panels have no par; choose keystones among Route/Predict only.
C6. **Branch-gated alcove** - shard with `requiresChoices` (reuse `StoryChoice`); one in the Hub (B2) and one in Vault (B1 already is the secret vault: put one shard inside it so the secret "pays"). S. Risk: do not close a required door.
C7. **Hum shard** - `AudioSource` (spatial blend 0, volume by distance) in `StoryShard.hum=true`; fallback shimmer. S. Risk: needs a tiny looped tone from `SoundPlayer`/procedural clip (check how SoundPlayer synthesizes).
C8. **Glints** - `StoryGlint : MonoBehaviour` (no save, respawn per scene load), note index from a per-room static scale; builder scatters 3-6 per room from a seeded RNG on room bounds. S. Risk: noise; keep volume low.
C9. **Wing shortcut doors** - extend `StoryDoor` with `requiresFoundWing` (string wing, int count) -> `world.Progress.FoundInWing(wing) >= count`. Mirror Hall far end (x -48..) back to hub, Gallery end back to the entrance. S. Risk: must be additive door; never the only exit.
C10. **Wing-complete flourish** - when `FoundInWing(wing) == total`: corridor lamps brighten (Light2D), column on Spectrum Wall pulses, one-shot chord. `IStoryReactive` listener `WingBeacon`. S-M. Risk: needs a one-shot detection (compare previous count in a field).

## ROUND 7 - SCORING (Impact 1-5, Feasibility 1-5 for THIS codebase)

Legend: I/F. Ideas with an asterisk are in the recommendation.

| ID | Idea | I | F | Note |
|---|---|---|---|---|
| 1 | Glints* | 3 | 5 | drip layer, no save |
| 2 | Cable sparks | 2 | 4 | redundant |
| 3 | Beam dust | 2 | 2 | PanelScreen risk |
| 4 | Footstep glow | 1 | 4 | |
| 5 | Prism shards* | 5 | 5 | the core |
| 6 | Lens fragments | 3 | 3 | second currency, no |
| 7 | Data crystals / holograms | 4 | 1 | spoilers + authoring |
| 8 | Echoes | 4 | 2 | beautiful, later |
| 9 | Signal scale | 4 | 3 | folded into music layers |
| 10 | Lost drones | 4 | 2 | post-MVP charm |
| 11 | Mirror sets | 3 | 2 | rendering |
| 12 | Restorable lights | 4 | 3 | folded into wing flourish |
| 13 | Dusty terminals | 4 | 2 | authoring cost |
| 14 | Seed prisms | 3 | 2 | carry state |
| 15 | Ghost shard | 4 | 3 | variant of 30/35 |
| 16 | Hum shard* | 4 | 5 | |
| 17 | Secret-wall shard* | 5 | 5 | |
| 18 | Teleporter-locked | 4 | 2 | new world object |
| 19 | Darkroom shard* | 4 | 4 | one only |
| 20 | Cable-stub shard* | 5 | 4 | |
| 21 | Sequence shard | 3 | 4 | one maybe |
| 22 | Reflection shard | 5 | 2 | wonderful, later |
| 23 | Idle shard | 2 | 5 | |
| 24 | Par prism* | 5 | 5 | |
| 25 | Star -> shard | 3 | 4 | no, keep both |
| 26 | Streak spark | 1 | 4 | |
| 27 | Sealed-run | 3 | 3 | |
| 28 | Plain-sight nook* | 4 | 5 | |
| 29 | Shard panel (mini puzzle)* | 5 | 3 | one per wing max in phase 2 |
| 30 | Beam-lit alcove* | 5 | 5 | |
| 31 | Branch alcove* | 5 | 5 | |
| 32 | After par | 5 | 5 | = 24 |
| 33 | Secret wall via beam | 4 | 4 | = 17 style |
| 34 | Teleporter pad | 4 | 2 | |
| 35 | Unlit room | 4 | 4 | = 19 |
| 36 | Cross-wing state sequence | 3 | 5 | one only, risky opacity |
| 39 | Glint-chain bonus | 2 | 4 | |
| 40 | Visible-but-later | 4 | 3 | needs ability |
| 41 | Rumour on map | 3 | 5 | one or two |
| 42 | Spectrum Wall* | 5 | 4 | |
| 43 | Constellation ceiling | 4 | 3 | same as 42 variant |
| 44 | Growing chord* | 5 | 3 | phase 2 |
| 45 | Lamps per wing* | 4 | 4 | |
| 46 | Map triangles* | 4 | 5 | |
| 47 | Player halo* | 4 | 5 | |
| 48 | Door gauges | 3 | 4 | |
| 49 | Ping | 2 | 4 | |
| 50 | Hub rebuild | 4 | 3 | = 42 grows |
| 51 | Ghost shot / Prism Sight | 4 | 2 | phase 3 |
| 52 | Shortcuts* | 5 | 5 | real utility |
| 53 | Tower bridge | 2 | 3 | |
| 54 | Spectrum Annex bonus wing | 4 | 2 | phase 4 |
| 55 | Finale prism | 5 | 3 | cheap version = hub flood |
| 56 | Palette swaps | 3 | 4 | |
| 57 | Wing music layers* | 4 | 3 | |
| 58 | Mirror skins | 3 | 2 | |
| 59 | Hub bots | 3 | 3 | |
| 60 | Echo theatre | 3 | 2 | |
| 61 | Studio star cell | 3 | 2 | format change |
| 62 | Collect diamonds | 3 | 2 | |
| 63 | Visitors' wing | 3 | 1 | |
| 64 | Par ghost cue | 4 | 5 | = 24 before-state |
| 65 | Deduce probe-par | 2 | 3 | |

Observations: the highest value x feasibility are all the same family: **one collectible (shard), four ways to hide it, one wall that shows it, one shortcut that pays it.** Everything else (drones, echoes, data crystals, mirror skins, Studio) is either authoring-heavy or splits the currency.

