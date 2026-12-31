# Known Bugs & Gaps

Running list of known issues and unfinished edges. Add new entries at the top of the relevant section; move to **Resolved** (with the commit) once fixed.

## Open

### Gameplay / UX
- **Intro demo replay has no keyboard shortcut.** The "?" replay button on tutorial panels (see `StoryDemos.cs`) is mouse/touch only.
- **Panels can't be closed while an intro demo is playing.** `PanelScreen.Close()` is blocked while `_busy`; the demo lasts a few seconds. Consider letting a tap/Esc skip the demo.
- **Rotator (`R`/`r`) mental load.** Boards with many cogs, or a Splitter plus cogs on a Predict board (e.g. `XCP1`), require tracking whole-board state. Proposed fixes (rotation preview, no multi-beam cog races on Predict, per-board cog cap) are not yet implemented.

### Content
- **Procedural fallback art still ambiguous.** Splitter T-sprite doesn't reflect that splitting ignores orientation; One-Way Glass (`D`) and Solid Wedge (`T`) glyphs look too similar; teleporters differ only by hue.
- **Unity scenes need a rebuild after builder changes.** Run `LaserTrace > Build MVP Scenes` to bake new panels/gates into `Facility.unity`.

### Verification
- **PlayMode tests not run in the sandbox.** Headless Unity can't license here; only EditMode logic and compilation have been verified outside the Unity Editor.

## Resolved
- Exposed Gemini API key removed from the repo and git history (key must still be revoked at Google).
