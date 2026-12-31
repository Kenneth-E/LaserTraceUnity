using System.Collections.Generic;

namespace LaserTrace.Presentation
{
    /// <summary>
    /// The tutorial panels that introduce a new mechanic. Opening one for the first time auto-plays a wordless demo on the real
    /// board (the answer is shown being solved); afterwards the demo is available on demand from the panel's replay button.
    /// </summary>
    public static class StoryDemos
    {
        private static readonly HashSet<string> IntroPanels = new HashSet<string>
        {
            "HB1",  // mirror
            "HB2",  // tap-to-rotate (Route)
            "HB3",  // either-target (Branch)
            "C0",   // rotator
            "R1",   // teleporter
            "S1",   // sleeper (activated bumper)
            "S1B",  // wall + sleeper waking
            "D1",   // one-way glass
            "K0",   // tunnel
            "TW1",  // solid wedge
            "TW2",  // glass vs wedge
            "CR0",  // counter-rotator
            "SP1",  // splitter
            "SP2",  // two targets (AND)
            "SP3",  // splitter single use
            "NC1"   // void cutout
        };

        public static bool Has(string panelId)
        {
            return !string.IsNullOrEmpty(panelId) && IntroPanels.Contains(panelId);
        }
    }
}
