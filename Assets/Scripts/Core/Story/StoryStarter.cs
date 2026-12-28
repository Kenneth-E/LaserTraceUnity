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
                "PLACEHOLDER. BRANCH panel in the Hub: three X exits, any one solves it. Each exit sits on the side of the board facing the door it opens: " +
                "(2,5) on the right edge opens the EAST wing, (4,0) on the left edge opens the WEST wing, (5,3) on the bottom edge opens the secret VAULT to the south. " +
                "Choosing one closes the other two; replay the panel to switch.", true,
                ". . E . . .",
                ". . . . . .",
                ". \\ / . . X",
                ". . . . . .",
                "X \\ . \\ . .",
                ". . . X . ."),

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
                "Branch ramp 1/4 'North Door or East Door' (idea BN1, redrawn so the exits face their doors). The right-edge exit (1,4) opens the EAST vault chamber and shuts the south one; " +
                "the bottom-edge exit (4,1) opens the SOUTH chamber. One tap each (the mirror at (1,2) goes right, the one at (1,1) goes down); replay to switch.", false,
                ". . E . .",
                ". \\ / . X",
                ". . . . .",
                ". . . . .",
                ". X . . ."),

            new StoryStarterPanel("B2", "Central Hub", StoryPanelKind.Branch,
                "Branch ramp 2/4 'The Cog Door and the Plain Door' (idea BN2, redrawn so the exits face their doors). The upper-right exit (1,5) is the plain route and opens the RELAY door (the upper one); " +
                "the lower-right exit (4,5) goes through the rotator, the cog route, and opens the CLOCKWORK door (the lower one). Replay to switch.", false,
                ". . . . . .",
                ". / . . . X",
                "E \\ . . . .",
                ". R . . . .",
                ". \\ . . . X",
                ". . . . . ."),

            // ---------------------------------------------------------------- Annex wing: Sleepers (activated bumpers)
            new StoryStarterPanel("S1", "Annex", StoryPanelKind.Predict,
                "Sleepers 1/4 'Ghost' (idea AS1). An activated bumper is a ghost the first time the beam touches it: the beam goes straight through.", false,
                ". . E . .",
                ". . . . .",
                ". . a/ . .",
                ". . . . .",
                ". . . . ."),

            new StoryStarterPanel("S2", "Annex", StoryPanelKind.Predict,
                "Sleepers 2/4 'Second Lap' (idea AS2). Two ghosts on a square loop: lap one sails through both, lap two bounces off both.", false,
                ". . . . .",
                "E . a/ \\ .",
                ". . . a/ .",
                ". . \\ / .",
                ". . . . ."),

            new StoryStarterPanel("S3", "Annex", StoryPanelKind.Route,
                "Sleepers 3/4 'Wake It Up' (idea AS3). Tap the plain mirror, not the sleepers. Par 1: turn (1,2).", false,
                ". . . . .",
                ". / / . .",
                ". \\ a\\ . .",
                "X . a/ . .",
                ". . E . ."),

            new StoryStarterPanel("S4", "Annex", StoryPanelKind.Predict,
                "Sleepers 4/4 capstone 'Four Wakes' (idea AS4). The same two sleepers met from two directions, asleep then awake.", false,
                ". . . . .",
                ". / \\ . .",
                ". \\ a\\ . .",
                ". . a/ . .",
                ". . E . ."),

            // ---------------------------------------------------------------- Annex wing: One-Way Glass (directional bumpers)
            new StoryStarterPanel("D1", "Annex", StoryPanelKind.Predict,
                "One-Way Glass 1/5 'Half a Mirror' (idea DW1). A directional bumper is a mirror from its long side.", false,
                ". . E . .",
                ". . . . .",
                ". . Dbl . .",
                ". . . . .",
                ". . . . ."),

            new StoryStarterPanel("D2", "Annex", StoryPanelKind.Predict,
                "One-Way Glass 2/5 'The Other Side' (idea DW2). From the solid side the same piece is a window.", false,
                ". . . . .",
                ". . . . .",
                ". . Dbl . .",
                ". . . . .",
                ". . E . ."),

            new StoryStarterPanel("D3", "Annex", StoryPanelKind.Route,
                "One-Way Glass 3/5 'Three Quarters' (idea DW3). Directional bumpers have four states and tapping only goes clockwise. Par 3: turn (2,2) three times.", false,
                ". . E . .",
                ". . . . .",
                ". / Dtl \\ .",
                ". . . . .",
                ". . . X ."),

            new StoryStarterPanel("D4", "Annex", StoryPanelKind.Predict,
                "One-Way Glass 4/5 'Through the Same Door' (idea DW4). A bumper passed through, later bounced from, in the same run.", false,
                ". . . . .",
                ". . . . .",
                ". . / \\ .",
                ". . Dbr Dbr .",
                ". . E . ."),

            new StoryStarterPanel("D5", "Annex", StoryPanelKind.Predict,
                "One-Way Glass 5/5 capstone 'Both Windows' (idea DW5). The beam passes the same one-way piece in two perpendicular directions.", false,
                ". . . . .",
                ". Dtl Dbr . E",
                ". \\ / . .",
                ". . . . .",
                ". . . . ."),

            // ---------------------------------------------------------------- Annex wing: Echoes (tunnels)
            new StoryStarterPanel("K1", "Annex", StoryPanelKind.Predict,
                "Echo 1/5 (idea EC1). A tunnel hit from the side throws the beam back; the one-way glass it crossed now deflects it.", false,
                ". . E . .",
                ". . Dtl . .",
                ". . . . .",
                ". . - . .",
                ". . . . ."),

            new StoryStarterPanel("K2", "Annex", StoryPanelKind.Predict,
                "Echo 2/5 'Second Take' (idea EC2). The same echo with a sleeper: ghost on the way in, mirror on the way back.", false,
                ". . E . .",
                ". . a\\ . .",
                ". . . . .",
                ". . - . .",
                ". . . . ."),

            new StoryStarterPanel("K3", "Annex", StoryPanelKind.Predict,
                "Echo 3/5 'Corridor of Echoes' (idea EC3). Tunnels pass along their axis and echo from the side, in one corridor.", false,
                ". . . . .",
                ". . . . .",
                ". | - a/ E",
                ". . . . .",
                ". . . . ."),

            new StoryStarterPanel("K4", "Annex", StoryPanelKind.Route,
                "Echo 4/5 'Turn the Pipe' (idea EC4). The tunnel is the lever. Par 1: turn (1,2).", false,
                ". . . . .",
                ". . - Dtr .",
                "X . . a/ .",
                ". . . . .",
                ". . . E ."),

            new StoryStarterPanel("K5", "Annex", StoryPanelKind.Predict,
                "Echo 5/5 capstone 'Double Echo' (idea EC5). Two one-way glasses side by side and an echo.", false,
                ". . . . .",
                ". . Dtl Dtr E",
                ". . . . .",
                ". . - . .",
                ". . . . ."),

            // ---------------------------------------------------------------- Annex wing: Cog and Wedge (counter-rotators)
            new StoryStarterPanel("Q1", "Annex", StoryPanelKind.Predict,
                "Cog and Wedge 1/4 'The Cog Turns Right' (idea CR1). A rotator turns a wedge from flat face to diagonal face, clockwise for R.", false,
                ". . E . .",
                ". . R . .",
                ". . Ttr . .",
                ". . . . .",
                ". . . . ."),

            new StoryStarterPanel("Q2", "Annex", StoryPanelKind.Predict,
                "Cog and Wedge 2/4 '...And Left' (idea CR2). The counter-clockwise rotator turns the other way.", false,
                ". . E . .",
                ". . r . .",
                ". . Ttl . .",
                ". . . . .",
                ". . . . ."),

            new StoryStarterPanel("Q3", "Annex", StoryPanelKind.Route,
                "Cog and Wedge 3/4 'Ping-Pong' (idea CR3). The beam bounces between two wedges while the counter-cog turns them. Par 1: turn (2,3).", false,
                ". . . . .",
                ". . . . .",
                ". Ttl r Tbl .",
                ". . . R .",
                ". E . X ."),

            new StoryStarterPanel("Q4", "Annex", StoryPanelKind.Predict,
                "Cog and Wedge 4/4 capstone 'Dead Reckoning' (idea CR4). Track four orientations through three ping-pongs; two decoys are never touched.", false,
                ". . . . .",
                ". . \\ Ttr .",
                ". Ttl r Ttl .",
                ". . . R .",
                ". E . . ."),

            // ---------------------------------------------------------------- Annex wing: Mirror Garden (one room, four questions)
            new StoryStarterPanel("G1", "Annex", StoryPanelKind.Predict,
                "Mirror Garden 1/4 'The Garden' (idea MG1). The base picture: a dense mirror loop that crosses itself twice.", false,
                ". . E . . .",
                ". / \\ \\ . .",
                ". . . . . .",
                ". . . \\ \\ .",
                ". \\ . . / .",
                ". . . . . ."),

            new StoryStarterPanel("G2", "Annex", StoryPanelKind.Route,
                "Mirror Garden 2/4 'One Slash Away' (idea MG2). The same room: turn one mirror to move the exit to the top edge. Par 1: turn (3,4).", false,
                ". . E . X .",
                ". / \\ \\ . .",
                ". . . . . .",
                ". . . \\ \\ .",
                ". \\ . . / .",
                ". . . . . ."),

            new StoryStarterPanel("G3", "Annex", StoryPanelKind.Route,
                "Mirror Garden 3/4 'Back Through the Garden' (idea MG3). Two taps, unique at par: (1,2) and (3,3).", false,
                ". . E . . .",
                ". / \\ \\ . .",
                ". . . . . .",
                ". . . \\ \\ .",
                ". \\ . . / .",
                ". . . X . ."),

            new StoryStarterPanel("G4", "Annex", StoryPanelKind.Branch,
                "Mirror Garden 4/4 capstone 'Pick a Window' (idea MG4). Three exits (1,0), (4,5), (5,1), each one tap away; the choice is the point.", false,
                ". . E . . .",
                "X / \\ \\ . .",
                ". . . . . .",
                ". . . \\ \\ .",
                ". \\ . . / X",
                ". X . . . ."),

            // ---------------------------------------------------------------- Hub Onboarding Primer (protects minute-1 entry before H1 & B2)
            new StoryStarterPanel("HB1", "Central Hub", StoryPanelKind.Predict,
                "Hub Primer 1/3 'One Turn'. Minimal 4x4 single-mirror deflection before any Hub switches.", false,
                ". E . .",
                ". \\ . .",
                ". . . .",
                ". . . ."),

            new StoryStarterPanel("HB2", "Central Hub", StoryPanelKind.Route,
                "Hub Primer 2/3 'Tap to Aim'. Minimal 4x4 Route intro: one mirror, one tap to hit the amber X. Par 1.", false,
                ". E . .",
                ". / . X",
                ". . . .",
                ". . . ."),

            new StoryStarterPanel("HB3", "Central Hub", StoryPanelKind.Branch,
                "Hub Primer 3/3 'Either Target'. Minimal 4x4 pure-mirror Branch intro: hitting EITHER violet X solves it in 1 tap. Par 1.", false,
                ". . E .",
                ". \\ / X",
                "X / . .",
                ". . . ."),

            new StoryStarterPanel("C0", "Central Hub", StoryPanelKind.Predict,
                "Cog Primer 'Spin Before Arrival'. Minimal 4x4 Rotator intro right beside B2 so R is understood before choosing Clockwork vs Relay.", false,
                ". E . .",
                ". R . .",
                ". \\ . .",
                ". . . ."),

            // ---------------------------------------------------------------- South Gallery Micro-Primers (Wall 180-degree, Tunnel pass, Wedge vs Glass, Counter-Cog)
            new StoryStarterPanel("S1B", "Annex", StoryPanelKind.Predict,
                "Sleepers 2/5 'Bounce Back Awake'. Beam passes through asleep a/ (waking it to /), bounces 180-degree off #, and deflects Down off awake /.", false,
                ". . . . .",
                ". . . . .",
                "E . a/ # .",
                ". . . . .",
                ". . . . ."),

            new StoryStarterPanel("K0", "Annex", StoryPanelKind.Route,
                "Echo Primer 'Open Pipe vs Side Wall'. 0 taps bounces 180-degree off flat side of - back into E; 1 tap turns - to | so beam glides through. Par 1.", false,
                ". E . .",
                ". - . .",
                ". \\ . X",
                ". . . ."),

            new StoryStarterPanel("TW1", "Annex", StoryPanelKind.Route,
                "Wedge Primer 1/3 'Flat Face vs Diagonal'. 0 taps bounces 180-degree off flat bottom of Tbl; 1 tap turns to Ttl diagonal to reach X. Par 1.", false,
                ". . . .",
                ". Tbl . X",
                ". . . .",
                ". E . ."),

            new StoryStarterPanel("TW2", "Annex", StoryPanelKind.Predict,
                "Wedge Primer 2/3 'Window vs Steel'. Dtl and Ttl in identical TopLeft pose: passes Dtl flat top, bounces 180-degree off Ttl flat top, deflects Right off Dtl diagonal.", false,
                ". . E . .",
                ". . Dtl . .",
                ". . . . .",
                ". . Ttl . .",
                ". . . . ."),

            new StoryStarterPanel("CR0", "Annex", StoryPanelKind.Predict,
                "Wedge Primer 3/3 'Counter-Cog'. Solo r intro: turns Dtl counter-clockwise to Dbl (Down -> Right), contrasting clockwise R.", false,
                ". . E . .",
                ". . r . .",
                ". . Dtl . .",
                ". . . . .",
                ". . . . ."),

            // ---------------------------------------------------------------- Prism Spoke Micro-Primers (Splitter 2-exit / AND / Overload & Non-Convex Void Cutouts)
            new StoryStarterPanel("SP1", "Prism Spoke", StoryPanelKind.Predict,
                "Prism Primer 1/5 'Split in Two'. Single splitter S^ divides the beam Left and Right; teaches picking BOTH exits on Predict.", false,
                ". . E . .",
                ". . . . .",
                ". . S^ . .",
                ". . . . .",
                ". . . . ."),

            new StoryStarterPanel("SP2", "Prism Spoke", StoryPanelKind.Route,
                "Prism Primer 2/5 'Both Targets Required'. 0 taps hits only bottom X (fails!); 1 tap on (2,3) hits BOTH X targets simultaneously. Par 1.", false,
                ". . E X .",
                ". . . . .",
                ". / S^ \\ .",
                ". . . . .",
                ". X . . ."),

            new StoryStarterPanel("SP3", "Prism Spoke", StoryPanelKind.Route,
                "Prism Primer 3/5 'No Second Pass'. 0 taps loops the right branch back into S^ (SplitterReused overload!); 1 tap on (2,3) clears both exits. Par 1.", false,
                ". . E X .",
                ". . . . .",
                "X . S^ \\ .",
                ". . \\ / .",
                ". . . . ."),

            new StoryStarterPanel("NC1", "Prism Spoke", StoryPanelKind.Predict,
                "Cutout Primer 4/5 'Inner Notch Edge'. Void _ cells carve an inner board edge at (1,3) where the laser exits.", false,
                ". E . _ _",
                ". \\ . . _",
                ". . . . .",
                ". . . . .",
                ". . . . ."),

            new StoryStarterPanel("NC2", "Prism Spoke", StoryPanelKind.Route,
                "Cutout Primer 5/5 'Courtyard Rim'. Center void _ creates an inner rim target X at (3,2). Par 1: turn (3,1).", false,
                ". . . E . . .",
                ". / . / . . .",
                ". . . . . . .",
                ". / X _ . . .",
                ". . . . . . .",
                ". . . . . . .",
                ". . . . . . .")
        };
    }
}