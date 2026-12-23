using System;
using System.Collections.Generic;
using System.Globalization;

namespace LaserTrace.Core
{
    /// <summary>Reads the original grids.json schema into a <see cref="LevelCatalog"/>.</summary>
    internal static class LevelCatalogParser
    {
        public static LevelCatalog Parse(string json)
        {
            object root;
            try
            {
                root = MiniJson.Parse(json);
            }
            catch (FormatException e)
            {
                throw new LevelFormatException(e.Message);
            }

            var rootDict = AsDict(root, "root");
            Dictionary<string, Cell> tokens = ParseCellTypes(Require(rootDict, "cellTypes", "root"));

            var levels = new List<LevelDefinition>();
            var levelsDict = AsDict(Require(rootDict, "levels", "root"), "levels");
            foreach (KeyValuePair<string, object> kv in levelsDict)
            {
                int levelIndex = ParseKey(kv.Key, "levels");
                levels.Add(ParseLevel(levelIndex, kv.Value, tokens));
            }

            var tiers = new List<ChallengeTier>();
            object challenge;
            if (rootDict.TryGetValue("challengeMode", out challenge))
                tiers = ParseChallenge(challenge);

            var routeTiers = new List<RouteTier>();
            int routeCount = 0;
            object route;
            if (rootDict.TryGetValue("routeMode", out route))
                routeTiers = ParseRoute(route, out routeCount);

            var hiddenTiers = new List<HiddenTier>();
            int hiddenCount = 0;
            object hidden;
            if (rootDict.TryGetValue("hiddenMode", out hidden))
                hiddenTiers = ParseHidden(hidden, out hiddenCount);

            return new LevelCatalog(levels, tiers, routeTiers, routeCount, hiddenTiers, hiddenCount);
        }

        // ------------------------------------------------------------------ cell tokens

        private static Dictionary<string, Cell> ParseCellTypes(object node)
        {
            var result = new Dictionary<string, Cell>();
            foreach (KeyValuePair<string, object> kv in AsDict(node, "cellTypes"))
            {
                var list = kv.Value as List<object>;
                if (list != null)
                {
                    result[kv.Key] = ParseCellCode(list, "cellTypes." + kv.Key);
                    continue;
                }

                // e.g. "bumper": { "upRight": [4, 1], "downRight": [4, 0] }
                foreach (KeyValuePair<string, object> sub in AsDict(kv.Value, "cellTypes." + kv.Key))
                    result[kv.Key + ":" + sub.Key] = ParseCellCode(AsList(sub.Value, "cellTypes." + kv.Key + "." + sub.Key),
                        "cellTypes." + kv.Key + "." + sub.Key);
            }
            if (!result.ContainsKey("void")) result["void"] = new Cell(CellType.Void, Orientation.None, -1);
            if (!result.ContainsKey("_")) result["_"] = new Cell(CellType.Void, Orientation.None, -1);
            return result;
        }

        private static Cell ParseCellCode(List<object> pair, string context)
        {
            if (pair.Count != 2) throw new LevelFormatException(context + ": expected [type, orientation]");
            int type = AsInt(pair[0], context);
            int orientation = AsInt(pair[1], context);
            if (!Enum.IsDefined(typeof(CellType), type)) throw new LevelFormatException(context + ": unknown cell type " + type);
            if (!Enum.IsDefined(typeof(Orientation), orientation)) throw new LevelFormatException(context + ": unknown orientation " + orientation);
            return new Cell((CellType)type, (Orientation)orientation, -1);
        }

        // ------------------------------------------------------------------ levels

        private static LevelDefinition ParseLevel(int levelIndex, object node, Dictionary<string, Cell> tokens)
        {
            string context = "levels." + levelIndex;
            var subLevelsDict = AsDict(Require(AsDict(node, context), "subLevels", context), context + ".subLevels");

            var ordered = new SortedDictionary<int, SubLevelDefinition>();
            foreach (KeyValuePair<string, object> kv in subLevelsDict)
            {
                int subIndex = ParseKey(kv.Key, context + ".subLevels");
                ordered[subIndex] = ParseSubLevel(kv.Value, tokens, context + ".subLevels." + subIndex);
            }

            var subLevels = new List<SubLevelDefinition>(ordered.Values);
            for (int i = 0; i < subLevels.Count; i++)
                if (!ordered.ContainsKey(i + 1))
                    throw new LevelFormatException(context + ": sub-levels must be numbered 1..n without gaps (missing " + (i + 1) + ")");

            try
            {
                return new LevelDefinition(levelIndex, subLevels);
            }
            catch (ArgumentException e)
            {
                throw new LevelFormatException(context + ": " + e.Message);
            }
        }

        private static SubLevelDefinition ParseSubLevel(object node, Dictionary<string, Cell> tokens, string context)
        {
            var dict = AsDict(node, context);
            string type = AsString(Require(dict, "type", context), context + ".type");

            if (type == "generated")
            {
                var p = AsDict(Require(dict, "parameters", context), context + ".parameters");
                GridShape shape = p.ContainsKey("shape")
                    ? ParseOptionalShape(p, context + ".parameters")
                    : ParseOptionalShape(dict, context);
                try
                {
                    return SubLevelDefinition.ForGenerated(GenerationParameters.FromCodes(
                        AsInt(Require(p, "size", context + ".parameters"), context),
                        AsInt(Require(p, "minObjects", context + ".parameters"), context),
                        AsInt(Require(p, "maxObjects", context + ".parameters"), context),
                        AsIntList(Require(p, "objectTypes", context + ".parameters"), context),
                        shape));
                }
                catch (ArgumentException e)
                {
                    throw new LevelFormatException(context + ": " + e.Message);
                }
            }

            if (type == "manual")
                return SubLevelDefinition.ForManual(ParseManual(dict, tokens, context));

            throw new LevelFormatException(context + ": unknown sub-level type \"" + type + "\"");
        }

        private static ManualGridData ParseManual(Dictionary<string, object> dict, Dictionary<string, Cell> tokens, string context)
        {
            var rows = AsList(Require(dict, "grid", context), context + ".grid");
            if (rows.Count == 0) throw new LevelFormatException(context + ".grid is empty");

            int size = rows.Count;
            var cells = new Cell[size, size];
            var teleporters = new List<Pos>();

            for (int r = 0; r < size; r++)
            {
                var row = AsList(rows[r], context + ".grid[" + r + "]");
                if (row.Count != size)
                    throw new LevelFormatException(context + ".grid is not square (row " + r + " has " + row.Count + " cells, expected " + size + ")");
                for (int c = 0; c < size; c++)
                {
                    string token = AsString(row[c], context + ".grid[" + r + "][" + c + "]");
                    Cell cell;
                    if (!tokens.TryGetValue(token, out cell))
                        throw new LevelFormatException(context + ".grid[" + r + "][" + c + "]: unknown cell \"" + token + "\"");
                    cells[r, c] = cell;
                    if (cell.Type == CellType.Teleporter) teleporters.Add(new Pos(r, c));
                }
            }

            // Teleporters are paired in reading order: 1st with 2nd, 3rd with 4th, ...
            for (int i = 0; i < teleporters.Count; i++)
            {
                Pos p = teleporters[i];
                cells[p.Row, p.Col] = new Cell(CellType.Teleporter, Orientation.None, i / 2);
            }

            var exits = new List<Pos>();
            object single;
            if (dict.TryGetValue("exitPosition", out single)) exits.Add(ParsePos(single, context + ".exitPosition"));
            object many;
            if (dict.TryGetValue("exitPositions", out many))
                foreach (object e in AsList(many, context + ".exitPositions")) exits.Add(ParsePos(e, context + ".exitPositions"));

            var paths = new List<IReadOnlyList<Pos>>();
            object onePath;
            if (dict.TryGetValue("path", out onePath)) paths.Add(ParsePath(onePath, context + ".path"));
            object manyPaths;
            if (dict.TryGetValue("paths", out manyPaths))
                foreach (object p in AsList(manyPaths, context + ".paths")) paths.Add(ParsePath(p, context + ".paths"));

            return new ManualGridData(cells, exits, paths);
        }

        private static IReadOnlyList<Pos> ParsePath(object node, string context)
        {
            var path = new List<Pos>();
            foreach (object p in AsList(node, context)) path.Add(ParsePos(p, context));
            return path;
        }

        private static Pos ParsePos(object node, string context)
        {
            var dict = AsDict(node, context);
            return new Pos(AsInt(Require(dict, "row", context), context), AsInt(Require(dict, "col", context), context));
        }

        // ------------------------------------------------------------------ challenge

        private static List<ChallengeTier> ParseChallenge(object node)
        {
            var tiers = new List<ChallengeTier>();
            var list = AsList(Require(AsDict(node, "challengeMode"), "difficultyProgression", "challengeMode"), "difficultyProgression");
            for (int i = 0; i < list.Count; i++)
            {
                string context = "challengeMode.difficultyProgression[" + i + "]";
                var d = AsDict(list[i], context);
                var range = AsList(Require(d, "levelRange", context), context + ".levelRange");
                if (range.Count != 2) throw new LevelFormatException(context + ".levelRange must be [first, last]");
                GridShape shape = ParseOptionalShape(d, context);
                try
                {
                    var parameters = GenerationParameters.FromCodes(
                        AsInt(Require(d, "gridSize", context), context),
                        AsInt(Require(d, "minObjects", context), context),
                        AsInt(Require(d, "maxObjects", context), context),
                        AsIntList(Require(d, "objectTypes", context), context),
                        shape);
                    tiers.Add(new ChallengeTier(AsInt(range[0], context), AsInt(range[1], context), parameters));
                }
                catch (ArgumentException e)
                {
                    throw new LevelFormatException(context + ": " + e.Message);
                }
            }
            return tiers;
        }

        // ------------------------------------------------------------------ route

        private static List<RouteTier> ParseRoute(object node, out int levelCount)
        {
            var dict = AsDict(node, "routeMode");
            levelCount = AsInt(Require(dict, "levelCount", "routeMode"), "routeMode.levelCount");
            if (levelCount < 1) throw new LevelFormatException("routeMode.levelCount must be at least 1");

            var tiers = new List<RouteTier>();
            var list = AsList(Require(dict, "difficultyProgression", "routeMode"), "routeMode.difficultyProgression");
            int expectedFirst = 1;
            for (int i = 0; i < list.Count; i++)
            {
                string context = "routeMode.difficultyProgression[" + i + "]";
                var d = AsDict(list[i], context);
                var range = AsList(Require(d, "levelRange", context), context + ".levelRange");
                if (range.Count != 2) throw new LevelFormatException(context + ".levelRange must be [first, last]");
                int first = AsInt(range[0], context), last = AsInt(range[1], context);
                if (first != expectedFirst) throw new LevelFormatException(context + ": tiers must cover the levels in order without gaps (expected to start at " + expectedFirst + ")");
                expectedFirst = last + 1;
                GridShape shape = ParseOptionalShape(d, context);
                try
                {
                    var parameters = GenerationParameters.FromCodes(
                        AsInt(Require(d, "gridSize", context), context),
                        AsInt(Require(d, "minObjects", context), context),
                        AsInt(Require(d, "maxObjects", context), context),
                        AsIntList(Require(d, "objectTypes", context), context),
                        shape);
                    tiers.Add(new RouteTier(first, last, parameters, AsInt(Require(d, "scramble", context), context)));
                }
                catch (ArgumentException e)
                {
                    throw new LevelFormatException(context + ": " + e.Message);
                }
            }
            if (tiers.Count == 0) throw new LevelFormatException("routeMode.difficultyProgression is empty");
            if (expectedFirst - 1 < levelCount) throw new LevelFormatException("routeMode tiers stop at level " + (expectedFirst - 1) + " but levelCount is " + levelCount);
            return tiers;
        }

        // ------------------------------------------------------------------ hidden block (deduce it)

        private static List<HiddenTier> ParseHidden(object node, out int levelCount)
        {
            var dict = AsDict(node, "hiddenMode");
            levelCount = AsInt(Require(dict, "levelCount", "hiddenMode"), "hiddenMode.levelCount");
            if (levelCount < 1) throw new LevelFormatException("hiddenMode.levelCount must be at least 1");

            var tiers = new List<HiddenTier>();
            var list = AsList(Require(dict, "difficultyProgression", "hiddenMode"), "hiddenMode.difficultyProgression");
            int expectedFirst = 1;
            for (int i = 0; i < list.Count; i++)
            {
                string context = "hiddenMode.difficultyProgression[" + i + "]";
                var d = AsDict(list[i], context);
                var range = AsList(Require(d, "levelRange", context), context + ".levelRange");
                if (range.Count != 2) throw new LevelFormatException(context + ".levelRange must be [first, last]");
                int first = AsInt(range[0], context), last = AsInt(range[1], context);
                if (first != expectedFirst) throw new LevelFormatException(context + ": tiers must cover the levels in order without gaps (expected to start at " + expectedFirst + ")");
                expectedFirst = last + 1;
                var block = AsList(Require(d, "blockSize", context), context + ".blockSize");
                if (block.Count != 2) throw new LevelFormatException(context + ".blockSize must be [rows, cols]");
                GridShape shape = ParseOptionalShape(d, context);
                try
                {
                    var parameters = GenerationParameters.FromCodes(
                        AsInt(Require(d, "gridSize", context), context),
                        AsInt(Require(d, "minObjects", context), context),
                        AsInt(Require(d, "maxObjects", context), context),
                        AsIntList(Require(d, "objectTypes", context), context),
                        shape);
                    tiers.Add(new HiddenTier(first, last, parameters, AsInt(block[0], context), AsInt(block[1], context)));
                }
                catch (ArgumentException e)
                {
                    throw new LevelFormatException(context + ": " + e.Message);
                }
            }
            if (tiers.Count == 0) throw new LevelFormatException("hiddenMode.difficultyProgression is empty");
            if (expectedFirst - 1 < levelCount) throw new LevelFormatException("hiddenMode tiers stop at level " + (expectedFirst - 1) + " but levelCount is " + levelCount);
            return tiers;
        }

        // ------------------------------------------------------------------ typed accessors

        private static GridShape ParseOptionalShape(Dictionary<string, object> dict, string context)
        {
            object node;
            if (!dict.TryGetValue("shape", out node) || node == null) return GridShape.Square;
            string raw = AsString(node, context + ".shape");
            GridShape shape;
            if (!GridShapes.TryParse(raw, out shape))
                throw new LevelFormatException(context + ".shape: unknown grid shape \"" + raw + "\"");
            return shape;
        }

        private static object Require(Dictionary<string, object> dict, string key, string context)
        {
            object value;
            if (!dict.TryGetValue(key, out value)) throw new LevelFormatException(context + ": missing \"" + key + "\"");
            return value;
        }

        private static Dictionary<string, object> AsDict(object node, string context)
        {
            var dict = node as Dictionary<string, object>;
            if (dict == null) throw new LevelFormatException(context + ": expected an object");
            return dict;
        }

        private static List<object> AsList(object node, string context)
        {
            var list = node as List<object>;
            if (list == null) throw new LevelFormatException(context + ": expected an array");
            return list;
        }

        private static string AsString(object node, string context)
        {
            var s = node as string;
            if (s == null) throw new LevelFormatException(context + ": expected a string");
            return s;
        }

        private static int AsInt(object node, string context)
        {
            if (node is double)
            {
                double d = (double)node;
                if (d == Math.Floor(d) && d >= int.MinValue && d <= int.MaxValue) return (int)d;
            }
            throw new LevelFormatException(context + ": expected an integer");
        }

        private static List<int> AsIntList(object node, string context)
        {
            var result = new List<int>();
            foreach (object item in AsList(node, context)) result.Add(AsInt(item, context));
            return result;
        }

        private static int ParseKey(string key, string context)
        {
            int value;
            if (!int.TryParse(key, NumberStyles.Integer, CultureInfo.InvariantCulture, out value))
                throw new LevelFormatException(context + ": key \"" + key + "\" is not a number");
            return value;
        }
    }
}
