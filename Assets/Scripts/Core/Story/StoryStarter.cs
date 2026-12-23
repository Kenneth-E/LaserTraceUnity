using System.Collections.Generic;

namespace LaserTrace.Core
{
    /// <summary>One authored panel in the starter content.</summary>
    public sealed class StoryStarterPanel
    {
        public string Id { get; private set; }
        public string Wing { get; private set; }
        public StoryPanelKind Kind { get; private set; }
        public string[] Rows { get; private set; }
        /// <summary>Designer note shown in the editor (what the panel is meant to teach).</summary>
        public string Note { get; private set; }
        /// <summary>True for stand-ins the designer is expected to replace.</summary>
        public bool Placeholder { get; private set; }

        public StoryStarterPanel(string id, string wing, StoryPanelKind kind, string note, bool placeholder, params string[] rows)
        {
            Id = id;
            Wing = wing;
            Kind = kind;
            Note = note;
            Placeholder = placeholder;
            Rows = rows;
        }

        public StoryPanelSpec ToSpec()
        {
            return new StoryPanelSpec(Kind, Rows);
        }
    }

    /// <summary>
    /// The first slice of the story: the Entrance, the Mirror Hall wing (implemented) and placeholder panels for the Relay Station,
    /// the Clockwork and the Prism Tower. The editor turns these into puzzle assets the first time the facility is built; after that
    /// the assets are the source of truth and can be edited freely.
    /// </summary>
    public static class StoryStarter
    {
        public static readonly IReadOnlyList<StoryStarterPanel> Panels = new List<StoryStarterPanel>
        {
            // ---------------------------------------------------------------- Entrance
            new StoryStarterPanel("E1", "Entrance", StoryPanelKind.Predict,
                "First panel. Nothing in the way: the laser runs straight across. Teaches 'pick where it leaves'.", false,
                ". . E . .",
                ". . . . .",
                ". . . . .",
                ". . . . .",
                ". . . . ."),

            // ---------------------------------------------------------------- Mirror Hall
            new StoryStarterPanel("M1", "Mirror Hall", StoryPanelKind.Predict,
                "One mirror. The laser turns.", false,
                ". . . . .",
                ". . . . .",
                "E . / . .",
                ". . . . .",
                ". . . . ."),

            new StoryStarterPanel("M2", "Mirror Hall", StoryPanelKind.Predict,
                "Two mirrors: the turns chain. The exit ends up next to the entry, which surprises people.", false,
                ". E . . .",
                ". . . . .",
                ". \\ . / .",
                ". . . . .",
                ". . . . ."),

            new StoryStarterPanel("M3", "Mirror Hall", StoryPanelKind.Route,
                "First Route panel: one mirror to flip so the laser reaches the orange target. Teaches tapping.", false,
                ". . E . .",
                ". . . . .",
                ". . / . X",
                ". . . . .",
                ". . . . ."),

            new StoryStarterPanel("M4", "Mirror Hall", StoryPanelKind.Route,
                "Two mirrors to flip, plus one decoy that never matters.", false,
                ". . . . . .",
                "E . / . . .",
                ". . . . / .",
                ". . . . . .",
                ". . / . . X",
                ". . . . . ."),

            new StoryStarterPanel("M5", "Mirror Hall", StoryPanelKind.Predict,
                "The path crosses itself: the laser passes a cell it already went through.", false,
                ". . . . . .",
                ". . . . / .",
                ". . . . . .",
                ". / . . \\ .",
                ". . . . / .",
                ". E . . . ."),

            new StoryStarterPanel("M6", "Mirror Hall", StoryPanelKind.Route,
                "Wing finale: three mirrors to set, two decoys. Lights the Mirror Hall conduit to the tower.", false,
                ". E . . . .",
                ". . . . \\ X",
                ". / . . \\ .",
                ". . . . . .",
                ". / . . \\ .",
                ". . . . . ."),

            // ---------------------------------------------------------------- Relay Station (teleporters)
            new StoryStarterPanel("R1", "Relay Station", StoryPanelKind.Predict,
                "Relay 1/4 'Hop'. A teleporter swallows the beam and lets it out of its twin, still travelling the same way. Straight across is wrong. (Idea RS1)", false,
                ". . . . .",
                ". . . . .",
                "E t0 . . .",
                ". . . t0 .",
                ". . . . ."),

            new StoryStarterPanel("R2", "Relay Station", StoryPanelKind.Predict,
                "Relay 2/4 'Over the Wall'. A teleport skips everything between the pads, even a wall that would bounce the beam home. (Idea RS2)", false,
                ". . . . .",
                ". . . . .",
                "E t0 # t0 .",
                ". . . . .",
                ". . . . ."),

            new StoryStarterPanel("R3", "Relay Station", StoryPanelKind.Route,
                "Relay 3/4 'Round the Back'. Aim the beam INTO a pad to reach the bottom edge. Both mirrors start wrong; par 2. (Idea RS3)", false,
                ". . E . .",
                ". t0 \\ . .",
                ". . . . .",
                ". \\ . t0 .",
                ". X . . ."),

            new StoryStarterPanel("R4", "Relay Station", StoryPanelKind.Predict,
                "Relay 4/4 capstone 'Out the Way You Came In'. Pads are doors, not chutes: the beam passes the same pad twice. (Idea RS4)", false,
                ". . . . .",
                "E t0 . \\ .",
                ". . . . .",
                ". t0 . / .",
                ". . . . ."),

            // ---------------------------------------------------------------- Clockwork (rotators)
            new StoryStarterPanel("C1", "Clockwork", StoryPanelKind.Predict,
                "Clockwork 1/4 'The Mirror Changes Its Mind'. The rotator turns the mirror BEFORE the beam gets there. (Idea CW1)", false,
                ". E . . .",
                ". R . . .",
                ". . . . .",
                ". \\ . . .",
                ". . . . ."),

            new StoryStarterPanel("C2", "Clockwork", StoryPanelKind.Predict,
                "Clockwork 2/4 'Action at a Distance'. A rotator turns EVERY mirror on the board, far ones too. (Idea CW2)", false,
                ". . . . .",
                "E \\ . . .",
                ". R . . .",
                ". / . \\ .",
                ". . . . ."),

            new StoryStarterPanel("C3", "Clockwork", StoryPanelKind.Route,
                "Clockwork 3/4 'Looks Solved'. Set the mirrors for the state they will have AFTER the flip; par 2, the far mirror is a decoy. (Idea CW3)", false,
                ". . . . .",
                "E / . . .",
                ". R . . .",
                "X / . \\ .",
                ". . . . ."),

            new StoryStarterPanel("C4", "Clockwork", StoryPanelKind.Predict,
                "Clockwork 4/4 capstone 'Come Round Again'. The beam passes the same rotator twice; the second pass undoes the first. (Idea CW4)", false,
                ". . . . .",
                "E \\ . . .",
                ". R . / .",
                ". / . \\ .",
                ". . . . ."),

            // ---------------------------------------------------------------- the Hub's branch panel and the secret vault
            new StoryStarterPanel("H1", "Central Hub", StoryPanelKind.Branch,
                "PLACEHOLDER. BRANCH panel in the Hub: three X exits, any one solves it. Exit order is top-to-bottom, left-to-right: " +
                "(2,5) opens the EAST wing, (4,0) opens the WEST wing, (4,5) opens the secret VAULT. Choosing one closes the other two; replay the panel to switch.", true,
                ". . E . . .",
                ". . . . . .",
                ". \\ / . . X",
                ". . . . . .",
                "X \\ . . . X",
                ". . . . . ."),

            new StoryStarterPanel("V1", "Vault", StoryPanelKind.Predict,
                "PLACEHOLDER. Secret vault, reached only by choosing the third exit on H1. Reward panel: put something special here.", true,
                ". E . . .",
                ". . . . .",
                ". \\ . . .",
                ". . . . .",
                ". . . . ."),

            // ---------------------------------------------------------------- Prism Tower
            new StoryStarterPanel("P1", "Prism Tower", StoryPanelKind.Predict,
                "Five Floors 1/5 'Skip the Cog' (idea PM1). A pad jumps over everything between its two cells, even a rotator: the mirror below is NOT flipped.", false,
                ". E . . . .",
                ". t0 . . . .",
                ". R . . . .",
                ". t0 . . . .",
                ". / . . . .",
                ". . . . . ."),

            new StoryStarterPanel("P2", "Prism Tower", StoryPanelKind.Route,
                "Five Floors 2/5 'Through the Cog Twice' (idea PM2). The beam passes the cog twice, which restores the mirrors. Par 1: turn (2,2).", false,
                ". . X . . .",
                ". t0 R . / .",
                ". . \\ . \\ .",
                ". . . . . .",
                ". . / . t0 .",
                ". . E . . ."),

            new StoryStarterPanel("P3", "Prism Tower", StoryPanelKind.Route,
                "Five Floors 3/5 'Looks Solved, Part Two' (idea PM3). The cog is the first thing the beam meets, so the mirror that already points at the X is exactly wrong. Par 1: turn (1,2).", false,
                ". . . . . .",
                "X . \\ . / .",
                ". t0 . / . .",
                ". . . . . .",
                ". / R . t0 .",
                ". . E . . ."),

            new StoryStarterPanel("P4", "Prism Tower", StoryPanelKind.Predict,
                "Five Floors 4/5 'Hall of Echoes' (idea PM4). The same pad and the same cog twice; track every mirror in both states.", false,
                ". E . . . .",
                ". . . \\ t0 .",
                ". t0 . R / .",
                ". . \\ / . .",
                ". . . . . .",
                ". . . . . ."),

            new StoryStarterPanel("F1", "Prism Tower", StoryPanelKind.Branch,
                "Finale, Five Floors 5/5 'Four Compass Endings' (idea PM5). Branch: four exits in reading order (0,3) north, (3,0) west, (4,5) east, (5,1) south; each is a different single tap.", false,
                ". . . X . .",
                ". . . \\ R E",
                ". . . t0 t0 .",
                "X \\ . . . .",
                ". / . . \\ X",
                ". X . . . ."),

            // ---------------------------------------------------------------- Tutorial Annex (mirrors only, three sets of three)
            new StoryStarterPanel("T1", "Tutorial Annex", StoryPanelKind.Predict,
                "Bounce 1/3 'One Turn' (idea BA1). A backslash sends a beam travelling down off to the right.", false,
                ". . E . .",
                ". . . . .",
                ". . \\ . .",
                ". . . . .",
                ". . . . ."),

            new StoryStarterPanel("T2", "Tutorial Annex", StoryPanelKind.Predict,
                "Bounce 2/3 'Two Turns' (idea BA2). Turns chain: the second mirror turns the beam the first one sent; it leaves the same side it entered.", false,
                ". E . . .",
                ". \\ . / .",
                ". . . . .",
                ". . . . .",
                ". . . . ."),

            new StoryStarterPanel("T3", "Tutorial Annex", StoryPanelKind.Predict,
                "Bounce 3/3 'Zig-Zag' (idea BA3). Four mirrors in a staircase, every one on the path; the beam ends under where it entered.", false,
                ". E . . .",
                ". \\ . \\ .",
                ". / . / .",
                ". . . . .",
                ". . . . ."),

            new StoryStarterPanel("T4", "Tutorial Annex", StoryPanelKind.Predict,
                "Read the Room 1/3 'Mirrors That Do Nothing' (idea BB1). Two mirrors the beam never enters: ignore decoys.", false,
                ". . . . .",
                ". . . / .",
                "E . . . .",
                ". \\ . . .",
                ". . . . ."),

            new StoryStarterPanel("T5", "Tutorial Annex", StoryPanelKind.Predict,
                "Read the Room 2/3 'One On The Line' (idea BB2). One mirror is on the beam's line, the one beside it is a decoy.", false,
                ". . . . .",
                ". . . . .",
                ". . \\ / .",
                ". . . . .",
                ". . . E ."),

            new StoryStarterPanel("T6", "Tutorial Annex", StoryPanelKind.Predict,
                "Read the Room 3/3 'Cross Your Own Path' (idea BB3). The beam crosses a cell it already passed; beams do not block each other.", false,
                ". . . . .",
                "E . . \\ .",
                ". . . . .",
                ". \\ . / .",
                ". . . . ."),

            new StoryStarterPanel("T7", "Tutorial Annex", StoryPanelKind.Route,
                "Tap 1/3 'Turn It Down' (idea BC1). One mirror, one tap; the X is straight below the mirror. Par 1.", false,
                ". . . . .",
                ". . . . .",
                "E . / . .",
                ". . . . .",
                ". . X . ."),

            new StoryStarterPanel("T8", "Tutorial Annex", StoryPanelKind.Route,
                "Tap 2/3 'Only the Right One' (idea BC2). One mirror on the path needs a tap, the other is never entered. Par 1: turn (1,1).", false,
                ". E . . .",
                ". / . \\ .",
                ". / . . .",
                ". . . . .",
                ". . . X ."),

            new StoryStarterPanel("T9", "Tutorial Annex", StoryPanelKind.Route,
                "Tap 3/3 'Two Taps' (idea BC3). Same room as T8 but the second mirror is wrong too. Par 2: turn (1,1) and (1,3).", false,
                ". E . . .",
                ". / . / .",
                ". / . . .",
                ". . . . .",
                ". . . X ."),

            // ---------------------------------------------------------------- Vault II (behind V1)
            new StoryStarterPanel("W1", "Vault II", StoryPanelKind.Predict,
                "Vault II 1/4 'Two Pairs, One Cog' (idea VB1). Two pad pairs, a cog hit twice (net zero), mirrors read in two states.", false,
                ". . . . . . .",
                ". . . . . . .",
                ". . \\ t1 . t0 .",
                ". . t1 . . R E",
                ". . . t0 . . .",
                ". . . / . / .",
                ". . . . . . ."),

            new StoryStarterPanel("W2", "Vault II", StoryPanelKind.Predict,
                "Vault II 2/4 'Pad Maze' (idea VB2). Two pad pairs chained; the beam only meets the cog at the very end.", false,
                ". . E . . . .",
                ". . . . / t0 .",
                ". . . . . . .",
                ". t1 / . . . .",
                ". R . . t0 t1 .",
                ". \\ . . . . .",
                ". . . . . . ."),

            new StoryStarterPanel("W3", "Vault II", StoryPanelKind.Route,
                "Vault II 3/4 'The Last Mirror' (idea VB3). Same room as W1; the one tap that works is the last mirror (5,3). Par 1.", false,
                ". . . . . X .",
                ". . . . . . .",
                ". . \\ t1 . t0 .",
                ". . t1 . . R E",
                ". . . t0 . . .",
                ". . . / . / .",
                ". . . . . . ."),

            new StoryStarterPanel("W4", "Vault II", StoryPanelKind.Predict,
                "Vault II 4/4 capstone 'The Long Way Round' (idea VB4). A self-resetting loop through two pad pairs and the cog twice.", false,
                ". . . . . . .",
                ". . t0 \\ t1 . .",
                "E . . t0 R . .",
                ". . . . . . .",
                ". . . . . . .",
                ". . t1 . \\ / .",
                ". . . . . . ."),

            // ---------------------------------------------------------------- Branch ramp (world choices)
            new StoryStarterPanel("B1", "Vault", StoryPanelKind.Branch,
                "Branch ramp 1/4 'North Door or East Door' (idea BN1). Exit 0 (0,1) opens the NORTH vault chamber and shuts the south one; exit 1 (2,4) opens the SOUTH chamber. One tap each; replay to switch.", false,
                ". X E . .",
                ". . . . .",
                ". / / . X",
                ". . . . .",
                ". . . . ."),

            new StoryStarterPanel("B2", "Central Hub", StoryPanelKind.Branch,
                "Branch ramp 2/4 'The Cog Door and the Plain Door' (idea BN2). Exit 0 (5,1) is the cog route and opens the CLOCKWORK wing; exit 1 (5,4) is the plain route and opens the RELAY wing. Replay to switch.", false,
                ". . . E . .",
                ". / R / \\ .",
                ". . . . . .",
                ". . . . . .",
                ". . . . . .",
                ". X . . X .")
        };
    }
}