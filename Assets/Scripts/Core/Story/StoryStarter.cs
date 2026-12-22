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

            // ---------------------------------------------------------------- placeholders for the other wings
            new StoryStarterPanel("R1", "Relay Station", StoryPanelKind.Predict,
                "PLACEHOLDER. Relay Station teaches teleporters. Replace with the wing's sequence.", true,
                ". E . . .",
                ". . . . .",
                ". t0 . t0 .",
                ". . . . .",
                ". . . . ."),

            new StoryStarterPanel("C1", "Clockwork", StoryPanelKind.Predict,
                "PLACEHOLDER. Clockwork teaches rotators: the mirror turns before the laser reaches it.", true,
                ". E . . .",
                ". R . . .",
                ". / . . .",
                ". . . . .",
                ". . . . ."),

            new StoryStarterPanel("R2", "Relay Station", StoryPanelKind.Predict,
                "PLACEHOLDER. Second Relay panel: same teleporter idea, mirrored. Replace with something that twists it.", true,
                ". . . E .",
                ". . . . .",
                ". t0 . t0 .",
                ". . . . .",
                ". . . . ."),

            new StoryStarterPanel("C2", "Clockwork", StoryPanelKind.Predict,
                "PLACEHOLDER. Second Clockwork panel: a rotator ahead of a mirror, one column over. Replace with a harder timing puzzle.", true,
                ". . . E .",
                ". . . R .",
                ". . . / .",
                ". . . . .",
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

            new StoryStarterPanel("F1", "Prism Tower", StoryPanelKind.Route,
                "PLACEHOLDER. Final panel: should combine every wing's idea.", true,
                ". . E . . .",
                ". . . . . .",
                ". . / . t0 .",
                ". . . . . .",
                ". t0 . . . X",
                ". . . . . .")
        };
    }
}
