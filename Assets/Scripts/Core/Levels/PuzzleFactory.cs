using System;
using System.Collections.Generic;

namespace LaserTrace.Core
{
    /// <summary>Turns sub-level definitions into verified, playable puzzles.</summary>
    public static class PuzzleFactory
    {
        /// <summary>
        /// Builds the puzzle for a sub-level. Generated sub-levels draw from <paramref name="generator"/>;
        /// manual ones are simulated and their declared exits (if any) must match the simulation.
        /// </summary>
        public static Puzzle Create(SubLevelDefinition subLevel, GridGenerator generator)
        {
            if (subLevel == null) throw new ArgumentNullException("subLevel");

            if (subLevel.Kind == SubLevelKind.Generated)
            {
                if (generator == null) throw new ArgumentNullException("generator");
                return generator.Generate(subLevel.Generation);
            }

            return CreateManual(subLevel.Manual);
        }

        public static Puzzle CreateManual(ManualGridData data)
        {
            if (data == null) throw new ArgumentNullException("data");
            Puzzle puzzle = Puzzle.Create(new PuzzleGrid(data.Cells));

            if (data.DeclaredExits.Count > 0)
            {
                var declared = new HashSet<Pos>(data.DeclaredExits);
                var actual = new HashSet<Pos>(puzzle.Exits);
                if (!declared.SetEquals(actual))
                    throw new LevelFormatException("Manual level declares exits [" + Join(data.DeclaredExits) +
                        "] but the laser actually leaves through [" + Join(puzzle.Exits) + "]");
            }
            return puzzle;
        }

        private static string Join(IEnumerable<Pos> positions)
        {
            var parts = new List<string>();
            foreach (Pos p in positions) parts.Add(p.ToString());
            return string.Join(" ", parts);
        }
    }
}
