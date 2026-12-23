using System;
using System.Collections.Generic;

namespace LaserTrace.Core
{
    public enum SubLevelKind
    {
        /// <summary>Hand-authored grid.</summary>
        Manual,
        /// <summary>Generated on the fly from parameters.</summary>
        Generated
    }

    /// <summary>Authored data for a manual sub-level.</summary>
    public sealed class ManualGridData
    {
        /// <summary>Cells as written in the level file (teleporter indices already paired up).</summary>
        public Cell[,] Cells { get; private set; }
        /// <summary>Exit cells the level author declared (empty if none were declared).</summary>
        public IReadOnlyList<Pos> DeclaredExits { get; private set; }
        /// <summary>Laser paths the author declared, if any. Informational: the simulator is the source of truth.</summary>
        public IReadOnlyList<IReadOnlyList<Pos>> DeclaredPaths { get; private set; }

        public ManualGridData(Cell[,] cells, IReadOnlyList<Pos> declaredExits, IReadOnlyList<IReadOnlyList<Pos>> declaredPaths)
        {
            Cells = cells;
            DeclaredExits = declaredExits;
            DeclaredPaths = declaredPaths;
        }
    }

    public sealed class SubLevelDefinition
    {
        public SubLevelKind Kind { get; private set; }
        /// <summary>Set when <see cref="Kind"/> is Generated.</summary>
        public GenerationParameters Generation { get; private set; }
        /// <summary>Set when <see cref="Kind"/> is Manual.</summary>
        public ManualGridData Manual { get; private set; }

        private SubLevelDefinition()
        {
        }

        public static SubLevelDefinition ForGenerated(GenerationParameters parameters)
        {
            if (parameters == null) throw new ArgumentNullException("parameters");
            return new SubLevelDefinition { Kind = SubLevelKind.Generated, Generation = parameters };
        }

        public static SubLevelDefinition ForManual(ManualGridData data)
        {
            if (data == null) throw new ArgumentNullException("data");
            return new SubLevelDefinition { Kind = SubLevelKind.Manual, Manual = data };
        }
    }

    /// <summary>A numbered level made of consecutive sub-levels (puzzles).</summary>
    public sealed class LevelDefinition
    {
        public int Index { get; private set; }
        public IReadOnlyList<SubLevelDefinition> SubLevels { get; private set; }

        public LevelDefinition(int index, IReadOnlyList<SubLevelDefinition> subLevels)
        {
            if (subLevels == null || subLevels.Count == 0) throw new ArgumentException("A level needs at least one sub-level", "subLevels");
            Index = index;
            SubLevels = subLevels;
        }
    }

    /// <summary>Challenge-mode difficulty for a range of challenge levels (inclusive).</summary>
    public sealed class ChallengeTier
    {
        public int FirstLevel { get; private set; }
        public int LastLevel { get; private set; }
        public GenerationParameters Parameters { get; private set; }

        public ChallengeTier(int firstLevel, int lastLevel, GenerationParameters parameters)
        {
            if (lastLevel < firstLevel) throw new ArgumentException("Tier range is backwards: " + firstLevel + ".." + lastLevel);
            FirstLevel = firstLevel;
            LastLevel = lastLevel;
            Parameters = parameters;
        }

        public bool Contains(int challengeLevel)
        {
            return challengeLevel >= FirstLevel && challengeLevel <= LastLevel;
        }
    }

    /// <summary>Route-it difficulty for a range of route levels (inclusive): generation parameters plus how many pieces to scramble.</summary>
    public sealed class RouteTier
    {
        public int FirstLevel { get; private set; }
        public int LastLevel { get; private set; }
        public GenerationParameters Parameters { get; private set; }
        public int Scramble { get; private set; }

        public RouteTier(int firstLevel, int lastLevel, GenerationParameters parameters, int scramble)
        {
            if (lastLevel < firstLevel) throw new ArgumentException("Tier range is backwards: " + firstLevel + ".." + lastLevel);
            if (parameters == null) throw new ArgumentNullException("parameters");
            if (scramble < 1) throw new ArgumentOutOfRangeException("scramble", scramble, "Scramble at least one piece");
            FirstLevel = firstLevel;
            LastLevel = lastLevel;
            Parameters = parameters;
            Scramble = scramble;
        }

        public bool Contains(int level)
        {
            return level >= FirstLevel && level <= LastLevel;
        }
    }

    /// <summary>Deduce-it difficulty for a range of levels (inclusive): generation parameters plus the size of the covered block.</summary>
    public sealed class HiddenTier
    {
        public int FirstLevel { get; private set; }
        public int LastLevel { get; private set; }
        public GenerationParameters Parameters { get; private set; }
        public int BlockRows { get; private set; }
        public int BlockCols { get; private set; }

        public HiddenTier(int firstLevel, int lastLevel, GenerationParameters parameters, int blockRows, int blockCols)
        {
            if (lastLevel < firstLevel) throw new ArgumentException("Tier range is backwards: " + firstLevel + ".." + lastLevel);
            if (parameters == null) throw new ArgumentNullException("parameters");
            if (blockRows < 1 || blockCols < 1) throw new ArgumentOutOfRangeException("blockRows", "The hidden block needs at least one cell");
            FirstLevel = firstLevel;
            LastLevel = lastLevel;
            Parameters = parameters;
            BlockRows = blockRows;
            BlockCols = blockCols;
        }

        public bool Contains(int level)
        {
            return level >= FirstLevel && level <= LastLevel;
        }
    }

    public sealed class LevelFormatException : Exception
    {
        public LevelFormatException(string message) : base(message)
        {
        }
    }

    /// <summary>All levels and the challenge progression, loaded from grids.json.</summary>
    public sealed class LevelCatalog
    {
        private readonly Dictionary<int, LevelDefinition> _byIndex = new Dictionary<int, LevelDefinition>();
        private readonly List<LevelDefinition> _levels;
        private readonly List<ChallengeTier> _tiers;
        private readonly List<RouteTier> _routeTiers;
        private readonly List<HiddenTier> _hiddenTiers;

        public IReadOnlyList<LevelDefinition> Levels { get { return _levels; } }
        public IReadOnlyList<ChallengeTier> ChallengeTiers { get { return _tiers; } }
        public IReadOnlyList<RouteTier> RouteTiers { get { return _routeTiers; } }
        /// <summary>Number of route-it levels (0 when the catalog has no route mode).</summary>
        public int RouteLevelCount { get; private set; }
        public IReadOnlyList<HiddenTier> HiddenTiers { get { return _hiddenTiers; } }
        /// <summary>Number of deduce-it levels (0 when the catalog has no hidden-block mode).</summary>
        public int HiddenLevelCount { get; private set; }
        public int LevelCount { get { return _levels.Count; } }
        /// <summary>Largest level number present (0 if none).</summary>
        public int HighestLevelIndex { get { return _levels.Count == 0 ? 0 : _levels[_levels.Count - 1].Index; } }

        public LevelCatalog(IEnumerable<LevelDefinition> levels, IEnumerable<ChallengeTier> challengeTiers,
            IEnumerable<RouteTier> routeTiers = null, int routeLevelCount = 0,
            IEnumerable<HiddenTier> hiddenTiers = null, int hiddenLevelCount = 0)
        {
            _levels = new List<LevelDefinition>(levels);
            _levels.Sort((a, b) => a.Index.CompareTo(b.Index));
            foreach (LevelDefinition level in _levels)
            {
                if (_byIndex.ContainsKey(level.Index)) throw new ArgumentException("Duplicate level " + level.Index);
                _byIndex[level.Index] = level;
            }

            _tiers = new List<ChallengeTier>(challengeTiers ?? new ChallengeTier[0]);
            _tiers.Sort((a, b) => a.FirstLevel.CompareTo(b.FirstLevel));

            _routeTiers = new List<RouteTier>(routeTiers ?? new RouteTier[0]);
            _routeTiers.Sort((a, b) => a.FirstLevel.CompareTo(b.FirstLevel));
            if (routeLevelCount < 0) throw new ArgumentOutOfRangeException("routeLevelCount");
            RouteLevelCount = _routeTiers.Count == 0 ? 0 : routeLevelCount;

            _hiddenTiers = new List<HiddenTier>(hiddenTiers ?? new HiddenTier[0]);
            _hiddenTiers.Sort((a, b) => a.FirstLevel.CompareTo(b.FirstLevel));
            if (hiddenLevelCount < 0) throw new ArgumentOutOfRangeException("hiddenLevelCount");
            HiddenLevelCount = _hiddenTiers.Count == 0 ? 0 : hiddenLevelCount;
        }

        public bool HasHiddenLevel(int level)
        {
            return level >= 1 && level <= HiddenLevelCount;
        }

        /// <summary>Hidden-block tier for a deduce-it level (1-based); levels past the last tier keep the hardest one.</summary>
        public HiddenTier GetHiddenTier(int level)
        {
            if (_hiddenTiers.Count == 0) throw new InvalidOperationException("Catalog has no deduce-it mode");
            foreach (HiddenTier tier in _hiddenTiers)
                if (tier.Contains(level)) return tier;
            return level < _hiddenTiers[0].FirstLevel ? _hiddenTiers[0] : _hiddenTiers[_hiddenTiers.Count - 1];
        }

        public bool HasRouteLevel(int level)
        {
            return level >= 1 && level <= RouteLevelCount;
        }

        /// <summary>Route tier for a route level (1-based); levels past the last tier keep the hardest one.</summary>
        public RouteTier GetRouteTier(int level)
        {
            if (_routeTiers.Count == 0) throw new InvalidOperationException("Catalog has no route mode");
            foreach (RouteTier tier in _routeTiers)
                if (tier.Contains(level)) return tier;
            return level < _routeTiers[0].FirstLevel ? _routeTiers[0] : _routeTiers[_routeTiers.Count - 1];
        }

        public bool HasLevel(int index)
        {
            return _byIndex.ContainsKey(index);
        }

        public LevelDefinition GetLevel(int index)
        {
            LevelDefinition level;
            if (!_byIndex.TryGetValue(index, out level)) throw new ArgumentOutOfRangeException("index", index, "No such level");
            return level;
        }

        /// <summary>
        /// Generation parameters for a challenge level (1-based). Levels past the last tier keep using
        /// the hardest tier; levels before the first use the first.
        /// </summary>
        public GenerationParameters GetChallengeParameters(int challengeLevel)
        {
            if (_tiers.Count == 0) throw new InvalidOperationException("Catalog has no challenge tiers");
            foreach (ChallengeTier tier in _tiers)
                if (tier.Contains(challengeLevel)) return tier.Parameters;
            return challengeLevel < _tiers[0].FirstLevel ? _tiers[0].Parameters : _tiers[_tiers.Count - 1].Parameters;
        }

        public static LevelCatalog Parse(string json)
        {
            return LevelCatalogParser.Parse(json);
        }
    }
}
