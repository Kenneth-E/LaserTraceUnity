# Overworld visuals polish log

## Re-run
- Sprites: `powershell -ExecutionPolicy Bypass -File Tools\GenEnvDecor.ps1` (deterministic; writes Assets/Art/Sprites/Decor_* and Env_ShadeEdge).
- Placement: `FacilityDecor.Apply(env, cam)` (Assets/Editor/FacilityDecor.cs), called from `BuildFacility` after panels are added. Rebuild the facility scene to apply.

## Batch 1
- Wall inner shadows: soft gradient strip (Env_ShadeEdge) on the floor beside every wall; side derived from the wall sprite (N/S/W/E). Order 1, z -0.01.
- Wall corner caps (Decor_WallCap): steel post with cyan LED where a horizontal and vertical wall both end at each other. Order 3, z -0.02.
- Floor variety: seeded scatter (~1 per 11 sq units) of cracks, stains, scuffs, grates (Decor_Floor*), avoiding kiosks. Order 1, z -0.005 (floor tile stays order 1; ties broken by camera-ward z).
- Vignette: `AmbientVignette` (Presentation/Story) child of Main Camera, procedural radial texture, order 60.

## Batch 2
- `Tools\GenEnvProps.ps1` -> Decor_CrateA/B, Decor_Plant, Decor_Puddle, Decor_Debris, Decor_BrokenDrone (baked soft shadows).
- `FacilityDecor.AddProps`: per room (floor >= 8x8) 8 candidate spots (corners + mid-edges), seeded; skips spots near cables/doors/kiosks (renderer bounds). Plants favoured in Annex/Tower/Gallery. Props order 1-2, no colliders.
- `AmbientDust` (runtime, 36 camera-wrapped lit motes, order 9) and `AmbientLightBreath` (slow intensity sine on all Light_* without FlickerLight).

## Batch 3
- `Tools\GenEnvWings.ps1` -> Env_FloorPat_{Mirror,Relay,Clockwork,Tower,Vault,Gallery,Annex} (seamless 64px alpha overlays), Env_VoidGrid (256px blueprint grid), Decor_DoorPost/DoorLamp, set-pieces Decor_Console/Spool/Shelf/Lamp.
- `FacilityDecor.AddFloorPatterns`: tiled overlay per wing floor (by floor name prefix), order 1, z -0.003, under decals. Patterns: mirror=diagonal polished diamonds, relay=magenta circuit traces, clockwork=brass trim+gear, tower=prism facets, vault=violet plating, gallery=wood planks+brass, annex=green dashed guides.
- `AddVoidGrid`: one big tiled blueprint grid behind everything (order -10) covering all floors +30 units.
- `AddDoorFrames`: steel post + amber lamp at each end of every Door_* slab (order 8, visual only; independent of door state).
- Props: density ~1.4x; 1-2 set-pieces per room (>=8x8) against a wall, rotated back-to-wall, avoiding cables/doors/kiosks.

## Known issues / to check
- Door lamps are static amber (do not follow open/closed state).
- Pattern alpha values are subtle; tweak alphas in GenEnvWings.ps1 if too faint/strong. Void grid is lit by the global light only.
- Decals rely on z offset for ordering vs. floor (same sorting order).
