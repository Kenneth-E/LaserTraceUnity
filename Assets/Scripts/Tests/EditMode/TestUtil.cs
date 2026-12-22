using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using LaserTrace.Core;

namespace LaserTrace.Tests
{
    /// <summary>Shared helpers for building boards from text and locating the level data.</summary>
    internal static class TestUtil
    {
        private static LevelCatalog _catalog;

        /// <summary>Location of Assets/Levels/grids.json, found relative to this source file so it works in and out of the editor.</summary>
        public static string GridsJsonPath([CallerFilePath] string thisFile = "")
        {
            // .../Assets/Scripts/Tests/EditMode/TestUtil.cs -> .../Assets/Levels/grids.json
            string dir = Path.GetDirectoryName(thisFile);
            string assets = Path.GetFullPath(Path.Combine(dir, "..", "..", ".."));
            return Path.Combine(assets, "Levels", "grids.json");
        }

        public static LevelCatalog Catalog
        {
            get
            {
                if (_catalog == null) _catalog = LevelCatalog.Parse(File.ReadAllText(GridsJsonPath()));
                return _catalog;
            }
        }

        /// <summary>Builds a grid from rows of tokens (see <see cref="GridText"/> for the token list).</summary>
        public static PuzzleGrid Grid(params string[] rows)
        {
            return GridText.Parse(rows);
        }
        public static SimulationResult Run(params string[] rows)
        {
            return LaserSimulator.Simulate(Grid(rows));
        }

        public static List<Pos> Positions(IEnumerable<BeamStep> steps)
        {
            var list = new List<Pos>();
            foreach (BeamStep s in steps) list.Add(s.Position);
            return list;
        }

        public static string Describe(IEnumerable<Pos> positions)
        {
            return string.Join(" ", new List<Pos>(positions));
        }

        /// <summary>Every generated sub-level in the catalog, labelled "L{level}.{sub}".</summary>
        public static List<KeyValuePair<string, GenerationParameters>> AllGenerationConfigs()
        {
            var list = new List<KeyValuePair<string, GenerationParameters>>();
            foreach (LevelDefinition level in Catalog.Levels)
            {
                for (int i = 0; i < level.SubLevels.Count; i++)
                {
                    SubLevelDefinition sub = level.SubLevels[i];
                    if (sub.Kind == SubLevelKind.Generated)
                        list.Add(new KeyValuePair<string, GenerationParameters>("L" + level.Index + "." + (i + 1), sub.Generation));
                }
            }
            for (int i = 0; i < Catalog.ChallengeTiers.Count; i++)
            {
                ChallengeTier tier = Catalog.ChallengeTiers[i];
                list.Add(new KeyValuePair<string, GenerationParameters>("Challenge" + tier.FirstLevel + "-" + tier.LastLevel, tier.Parameters));
            }
            return list;
        }
    }
}
