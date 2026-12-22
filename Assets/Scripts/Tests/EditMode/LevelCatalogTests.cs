using System;
using System.Collections.Generic;
using System.IO;
using LaserTrace.Core;
using NUnit.Framework;

namespace LaserTrace.Tests
{
    public class MiniJsonTests
    {
        [Test]
        public void Parse_ReadsAllValueTypes()
        {
            var root = (Dictionary<string, object>)MiniJson.Parse(
                "{ \"s\": \"hi\", \"n\": -12.5, \"i\": 7, \"e\": 1e3, \"t\": true, \"f\": false, \"z\": null, \"a\": [1, 2, [3]], \"o\": {\"k\": \"v\"} }");
            Assert.AreEqual("hi", root["s"]);
            Assert.AreEqual(-12.5, (double)root["n"]);
            Assert.AreEqual(7.0, (double)root["i"]);
            Assert.AreEqual(1000.0, (double)root["e"]);
            Assert.AreEqual(true, root["t"]);
            Assert.AreEqual(false, root["f"]);
            Assert.IsNull(root["z"]);
            var list = (List<object>)root["a"];
            Assert.AreEqual(3, list.Count);
            Assert.AreEqual(3.0, (double)((List<object>)list[2])[0]);
            Assert.AreEqual("v", ((Dictionary<string, object>)root["o"])["k"]);
        }

        [Test]
        public void Parse_HandlesEscapesAndEmptyContainers()
        {
            var root = (Dictionary<string, object>)MiniJson.Parse("{\"s\": \"a\\\"b\\\\c\\n\\t\\u0041\\/\", \"a\": [], \"o\": {}}");
            Assert.AreEqual("a\"b\\c\n\tA/", root["s"]);
            Assert.AreEqual(0, ((List<object>)root["a"]).Count);
            Assert.AreEqual(0, ((Dictionary<string, object>)root["o"]).Count);
        }

        [TestCase("")]
        [TestCase("{")]
        [TestCase("{\"a\" 1}")]
        [TestCase("{\"a\": 1,}")]
        [TestCase("[1, 2")]
        [TestCase("[1,]")]
        [TestCase("\"unterminated")]
        [TestCase("tru")]
        [TestCase("{\"a\": 1} extra")]
        [TestCase("\"bad \\q escape\"")]
        [TestCase("-")]
        public void Parse_RejectsMalformedInput(string json)
        {
            Assert.Throws<FormatException>(() => MiniJson.Parse(json));
        }

        [Test]
        public void ErrorMessages_IncludeLineAndColumn()
        {
            FormatException ex = Assert.Throws<FormatException>(() => MiniJson.Parse("{\n  \"a\": ?\n}"));
            StringAssert.Contains("line 2", ex.Message);
        }

        [Test]
        public void Serialize_RoundTrips()
        {
            var data = new Dictionary<string, object>();
            data["name"] = "x \"quoted\"\n";
            data["count"] = 3;
            data["ratio"] = 0.25;
            data["flag"] = true;
            data["nothing"] = null;
            data["list"] = new List<object> { 1, "two", false };
            data["nested"] = new Dictionary<string, object> { { "k", 5L } };

            foreach (bool indented in new[] { false, true })
            {
                var back = (Dictionary<string, object>)MiniJson.Parse(MiniJson.Serialize(data, indented));
                Assert.AreEqual("x \"quoted\"\n", back["name"]);
                Assert.AreEqual(3.0, (double)back["count"]);
                Assert.AreEqual(0.25, (double)back["ratio"]);
                Assert.AreEqual(true, back["flag"]);
                Assert.IsNull(back["nothing"]);
                Assert.AreEqual(3, ((List<object>)back["list"]).Count);
                Assert.AreEqual(5.0, (double)((Dictionary<string, object>)back["nested"])["k"]);
            }
        }

        [Test]
        public void Serialize_RejectsUnsupportedValues()
        {
            Assert.Throws<ArgumentException>(() => MiniJson.Serialize(new object()));
            Assert.Throws<ArgumentException>(() => MiniJson.Serialize(double.NaN));
        }
    }

    public class LevelCatalogTests
    {
        private const string MinimalCellTypes =
            "\"cellTypes\": {\"empty\": [0,-1], \"entry\": [1,-1], \"exit\": [2,-1], \"inBallPath\": [3,-1], \"teleporter\": [6,-1]," +
            " \"bumper\": {\"upRight\": [4,1], \"downRight\": [4,0]}, \"splitter\": {\"splitterUp\": [10,10]}}";

        private static string Wrap(string levels, string extra = "")
        {
            return "{" + MinimalCellTypes + ", \"levels\": {" + levels + "}" + extra + "}";
        }

        // ------------------------------------------------------------------ the real data file

        [Test]
        public void GridsJson_HasTheExpectedShape()
        {
            LevelCatalog catalog = TestUtil.Catalog;
            Assert.AreEqual(14, catalog.LevelCount);
            Assert.AreEqual(14, catalog.HighestLevelIndex);
            for (int i = 1; i <= 14; i++)
            {
                Assert.IsTrue(catalog.HasLevel(i), "level " + i);
                Assert.AreEqual(5, catalog.GetLevel(i).SubLevels.Count, "level " + i + " sub-levels");
            }
            Assert.IsFalse(catalog.HasLevel(0));
            Assert.IsFalse(catalog.HasLevel(15));
            Assert.Throws<ArgumentOutOfRangeException>(() => catalog.GetLevel(15));
        }

        [Test]
        public void GridsJson_Level1_BeginsWithTheTwoManualTutorialPuzzles()
        {
            LevelDefinition level1 = TestUtil.Catalog.GetLevel(1);
            Assert.AreEqual(SubLevelKind.Manual, level1.SubLevels[0].Kind);
            Assert.AreEqual(SubLevelKind.Manual, level1.SubLevels[1].Kind);
            Assert.AreEqual(SubLevelKind.Generated, level1.SubLevels[2].Kind);

            GenerationParameters p = level1.SubLevels[2].Generation;
            Assert.AreEqual(5, p.Size);
            Assert.AreEqual(2, p.MinObjects);
            Assert.AreEqual(2, p.MaxObjects);
            CollectionAssert.AreEqual(new[] { CellType.Bumper }, p.ObjectTypes);
        }

        [Test]
        public void GridsJson_EveryManualLevel_SimulatesToItsDeclaredExits()
        {
            int manual = 0;
            foreach (LevelDefinition level in TestUtil.Catalog.Levels)
            {
                for (int i = 0; i < level.SubLevels.Count; i++)
                {
                    SubLevelDefinition sub = level.SubLevels[i];
                    if (sub.Kind != SubLevelKind.Manual) continue;
                    manual++;
                    string id = "L" + level.Index + "." + (i + 1);

                    Assert.IsNotEmpty(sub.Manual.DeclaredExits, id + " declares no exits");
                    Puzzle puzzle = null;
                    try
                    {
                        puzzle = PuzzleFactory.CreateManual(sub.Manual);
                    }
                    catch (Exception e)
                    {
                        Assert.Fail(id + ": " + e.Message);
                    }
                    CollectionAssert.AreEquivalent(sub.Manual.DeclaredExits, puzzle.Exits, id);
                }
            }
            Assert.AreEqual(10, manual, "the data file has 10 manual sub-levels");
        }

        [Test]
        public void GridsJson_DeclaredPaths_MatchTheSimulatedLaserPaths()
        {
            foreach (LevelDefinition level in TestUtil.Catalog.Levels)
            {
                for (int i = 0; i < level.SubLevels.Count; i++)
                {
                    SubLevelDefinition sub = level.SubLevels[i];
                    if (sub.Kind != SubLevelKind.Manual) continue;
                    string id = "L" + level.Index + "." + (i + 1);

                    Puzzle puzzle = PuzzleFactory.CreateManual(sub.Manual);
                    List<List<Pos>> simulated = puzzle.Solution.GetFullPositionPaths();
                    Assert.AreEqual(sub.Manual.DeclaredPaths.Count, simulated.Count, id + " path count");
                    for (int p = 0; p < simulated.Count; p++)
                        CollectionAssert.AreEqual(sub.Manual.DeclaredPaths[p], simulated[p],
                            id + " path " + p + "\n declared: " + TestUtil.Describe(sub.Manual.DeclaredPaths[p]) + "\n simulated: " + TestUtil.Describe(simulated[p]));
                }
            }
        }

        [Test]
        public void GridsJson_GeneratedParameters_AreAllSatisfiable()
        {
            foreach (KeyValuePair<string, GenerationParameters> config in TestUtil.AllGenerationConfigs())
            {
                GenerationStats stats;
                Puzzle puzzle = new GridGenerator(3).Generate(config.Value, out stats);
                Assert.IsNotNull(puzzle, config.Key);
            }
        }

        [Test]
        public void GridsJson_ChallengeTiers_CoverLevels1To50WithoutGaps()
        {
            LevelCatalog catalog = TestUtil.Catalog;
            Assert.AreEqual(6, catalog.ChallengeTiers.Count);
            int expectedNext = 1;
            foreach (ChallengeTier tier in catalog.ChallengeTiers)
            {
                Assert.AreEqual(expectedNext, tier.FirstLevel);
                expectedNext = tier.LastLevel + 1;
            }
            Assert.AreEqual(51, expectedNext);
        }

        [TestCase(1, 5)]
        [TestCase(3, 5)]
        [TestCase(4, 6)]
        [TestCase(6, 6)]
        [TestCase(7, 7)]
        [TestCase(10, 7)]
        [TestCase(11, 8)]
        [TestCase(14, 8)]
        [TestCase(15, 9)]
        [TestCase(50, 9)]
        public void ChallengeParameters_FollowTheDifficultyTiers(int challengeLevel, int expectedGridSize)
        {
            Assert.AreEqual(expectedGridSize, TestUtil.Catalog.GetChallengeParameters(challengeLevel).Size);
        }

        [Test]
        public void ChallengeParameters_ClampOutsideTheConfiguredRange()
        {
            LevelCatalog catalog = TestUtil.Catalog;
            Assert.AreSame(catalog.GetChallengeParameters(1), catalog.GetChallengeParameters(0));
            Assert.AreSame(catalog.GetChallengeParameters(1), catalog.GetChallengeParameters(-5));
            // The original fell over past level 50; the hardest tier simply continues.
            Assert.AreSame(catalog.GetChallengeParameters(50), catalog.GetChallengeParameters(51));
            Assert.AreSame(catalog.GetChallengeParameters(50), catalog.GetChallengeParameters(500));
        }

        [Test]
        public void GridsJson_CellTypeTable_MatchesTheBuiltInEnums()
        {
            // Parse a manual grid that uses every token in the real cellTypes table.
            string json = File.ReadAllText(TestUtil.GridsJsonPath());
            var root = (Dictionary<string, object>)MiniJson.Parse(json);
            var cellTypes = (Dictionary<string, object>)root["cellTypes"];
            int checkedTokens = 0;
            foreach (KeyValuePair<string, object> kv in cellTypes)
            {
                var pairs = new List<KeyValuePair<string, List<object>>>();
                var direct = kv.Value as List<object>;
                if (direct != null) pairs.Add(new KeyValuePair<string, List<object>>(kv.Key, direct));
                else
                    foreach (KeyValuePair<string, object> sub in (Dictionary<string, object>)kv.Value)
                        pairs.Add(new KeyValuePair<string, List<object>>(kv.Key + ":" + sub.Key, (List<object>)sub.Value));

                foreach (KeyValuePair<string, List<object>> pair in pairs)
                {
                    Assert.IsTrue(Enum.IsDefined(typeof(CellType), (int)(double)pair.Value[0]), pair.Key);
                    Assert.IsTrue(Enum.IsDefined(typeof(Orientation), (int)(double)pair.Value[1]), pair.Key);
                    checkedTokens++;
                }
            }
            Assert.AreEqual(26, checkedTokens);
        }

        // ------------------------------------------------------------------ parsing behaviour

        [Test]
        public void Parse_ManualLevel_PairsTeleportersInReadingOrder()
        {
            LevelCatalog catalog = LevelCatalog.Parse(Wrap(
                "\"1\": {\"subLevels\": {\"1\": {\"type\": \"manual\", \"grid\": [" +
                "[\"empty\",\"entry\",\"empty\",\"empty\",\"empty\"]," +
                "[\"empty\",\"teleporter\",\"empty\",\"teleporter\",\"empty\"]," +
                "[\"empty\",\"teleporter\",\"empty\",\"teleporter\",\"empty\"]," +
                "[\"empty\",\"empty\",\"empty\",\"empty\",\"empty\"]," +
                "[\"empty\",\"empty\",\"empty\",\"empty\",\"empty\"]]," +
                "\"exitPosition\": {\"row\": 4, \"col\": 1}}}}"));
            Cell[,] cells = catalog.GetLevel(1).SubLevels[0].Manual.Cells;
            Assert.AreEqual(0, cells[1, 1].TeleporterIndex);
            Assert.AreEqual(0, cells[1, 3].TeleporterIndex);
            Assert.AreEqual(1, cells[2, 1].TeleporterIndex);
            Assert.AreEqual(1, cells[2, 3].TeleporterIndex);
        }

        [Test]
        public void Parse_ReadsBothSingleAndMultiplePathAndExitForms()
        {
            LevelCatalog catalog = LevelCatalog.Parse(Wrap(
                "\"1\": {\"subLevels\": {" +
                "\"1\": {\"type\": \"manual\", \"grid\": [[\"empty\",\"empty\",\"entry\",\"empty\",\"empty\"],[\"empty\",\"empty\",\"empty\",\"empty\",\"empty\"],[\"empty\",\"empty\",\"splitter:splitterUp\",\"empty\",\"empty\"],[\"empty\",\"empty\",\"empty\",\"empty\",\"empty\"],[\"empty\",\"empty\",\"empty\",\"empty\",\"empty\"]]," +
                "\"exitPositions\": [{\"row\":2,\"col\":0},{\"row\":2,\"col\":4}]," +
                "\"paths\": [[{\"row\":0,\"col\":2}],[{\"row\":0,\"col\":2}]]}," +
                "\"2\": {\"type\": \"generated\", \"parameters\": {\"size\": 5, \"minObjects\": 1, \"maxObjects\": 2, \"objectTypes\": [4]}}}}"));
            ManualGridData manual = catalog.GetLevel(1).SubLevels[0].Manual;
            Assert.AreEqual(2, manual.DeclaredExits.Count);
            Assert.AreEqual(2, manual.DeclaredPaths.Count);
            Assert.AreEqual(CellType.Splitter, manual.Cells[2, 2].Type);
            Assert.AreEqual(SubLevelKind.Generated, catalog.GetLevel(1).SubLevels[1].Kind);
        }

        [Test]
        public void Parse_SortsLevelsAndSubLevelsNumerically()
        {
            string sub = "{\"type\": \"generated\", \"parameters\": {\"size\": 5, \"minObjects\": 1, \"maxObjects\": 2, \"objectTypes\": [4]}}";
            LevelCatalog catalog = LevelCatalog.Parse(Wrap(
                "\"10\": {\"subLevels\": {\"1\": " + sub + "}}, " +
                "\"2\": {\"subLevels\": {\"2\": " + sub + ", \"1\": " + sub + "}}"));
            Assert.AreEqual(2, catalog.Levels[0].Index);
            Assert.AreEqual(10, catalog.Levels[1].Index);
            Assert.AreEqual(2, catalog.Levels[0].SubLevels.Count);
        }

        [Test]
        public void Parse_RejectsBadData()
        {
            Assert.Throws<LevelFormatException>(() => LevelCatalog.Parse("not json"));
            Assert.Throws<LevelFormatException>(() => LevelCatalog.Parse("[]"));
            Assert.Throws<LevelFormatException>(() => LevelCatalog.Parse("{\"levels\": {}}"), "missing cellTypes");
            Assert.Throws<LevelFormatException>(() => LevelCatalog.Parse("{" + MinimalCellTypes + "}"), "missing levels");

            // Unknown sub-level type.
            Assert.Throws<LevelFormatException>(() => LevelCatalog.Parse(Wrap("\"1\": {\"subLevels\": {\"1\": {\"type\": \"mystery\"}}}")));
            // Non-square manual grid.
            Assert.Throws<LevelFormatException>(() => LevelCatalog.Parse(Wrap(
                "\"1\": {\"subLevels\": {\"1\": {\"type\": \"manual\", \"grid\": [[\"entry\",\"empty\"],[\"empty\"]]}}}")));
            // Unknown cell token.
            Assert.Throws<LevelFormatException>(() => LevelCatalog.Parse(Wrap(
                "\"1\": {\"subLevels\": {\"1\": {\"type\": \"manual\", \"grid\": [[\"banana\"]]}}}")));
            // Invalid generation parameters (max < min).
            Assert.Throws<LevelFormatException>(() => LevelCatalog.Parse(Wrap(
                "\"1\": {\"subLevels\": {\"1\": {\"type\": \"generated\", \"parameters\": {\"size\": 5, \"minObjects\": 5, \"maxObjects\": 2, \"objectTypes\": [4]}}}}")));
            // Gap in sub-level numbering.
            string sub = "{\"type\": \"generated\", \"parameters\": {\"size\": 5, \"minObjects\": 1, \"maxObjects\": 2, \"objectTypes\": [4]}}";
            Assert.Throws<LevelFormatException>(() => LevelCatalog.Parse(Wrap("\"1\": {\"subLevels\": {\"1\": " + sub + ", \"3\": " + sub + "}}")));
            // Level key that is not a number.
            Assert.Throws<LevelFormatException>(() => LevelCatalog.Parse(Wrap("\"one\": {\"subLevels\": {\"1\": " + sub + "}}")));
            // Fractional integer.
            Assert.Throws<LevelFormatException>(() => LevelCatalog.Parse(Wrap(
                "\"1\": {\"subLevels\": {\"1\": {\"type\": \"generated\", \"parameters\": {\"size\": 5.5, \"minObjects\": 1, \"maxObjects\": 2, \"objectTypes\": [4]}}}}")));
        }

        [Test]
        public void Parse_ErrorsNameTheOffendingLocation()
        {
            LevelFormatException ex = Assert.Throws<LevelFormatException>(() => LevelCatalog.Parse(Wrap(
                "\"4\": {\"subLevels\": {\"2\": {\"type\": \"manual\", \"grid\": [[\"banana\"]]}}}")));
            StringAssert.Contains("levels.4.subLevels.2", ex.Message);
            StringAssert.Contains("banana", ex.Message);
        }

        [Test]
        public void CatalogWithoutChallengeMode_HasNoTiers()
        {
            string sub = "{\"type\": \"generated\", \"parameters\": {\"size\": 5, \"minObjects\": 1, \"maxObjects\": 2, \"objectTypes\": [4]}}";
            LevelCatalog catalog = LevelCatalog.Parse(Wrap("\"1\": {\"subLevels\": {\"1\": " + sub + "}}"));
            Assert.AreEqual(0, catalog.ChallengeTiers.Count);
            Assert.Throws<InvalidOperationException>(() => catalog.GetChallengeParameters(1));
        }

        // ------------------------------------------------------------------ puzzle factory

        [Test]
        public void PuzzleFactory_RejectsManualLevelsWhoseDeclaredExitsAreWrong()
        {
            LevelCatalog catalog = LevelCatalog.Parse(Wrap(
                "\"1\": {\"subLevels\": {\"1\": {\"type\": \"manual\", \"grid\": [" +
                "[\"empty\",\"entry\",\"empty\",\"empty\",\"empty\"]," +
                "[\"empty\",\"empty\",\"empty\",\"empty\",\"empty\"]," +
                "[\"empty\",\"empty\",\"empty\",\"empty\",\"empty\"]," +
                "[\"empty\",\"empty\",\"empty\",\"empty\",\"empty\"]," +
                "[\"empty\",\"empty\",\"empty\",\"empty\",\"empty\"]]," +
                "\"exitPosition\": {\"row\": 4, \"col\": 3}}}}"));
            LevelFormatException ex = Assert.Throws<LevelFormatException>(() => PuzzleFactory.CreateManual(catalog.GetLevel(1).SubLevels[0].Manual));
            StringAssert.Contains("(4,1)", ex.Message);
            StringAssert.Contains("(4,3)", ex.Message);
        }

        [Test]
        public void PuzzleFactory_BuildsBothKinds()
        {
            LevelDefinition level = TestUtil.Catalog.GetLevel(1);
            var generator = new GridGenerator(1);
            Puzzle manual = PuzzleFactory.Create(level.SubLevels[0], generator);
            Puzzle generated = PuzzleFactory.Create(level.SubLevels[2], generator);
            Assert.AreEqual(new Pos(4, 2), manual.Exits[0]);
            Assert.AreEqual(5, generated.Grid.Size);

            // Manual puzzles do not need (or use) a generator.
            Assert.IsNotNull(PuzzleFactory.Create(level.SubLevels[0], null));
            Assert.Throws<ArgumentNullException>(() => PuzzleFactory.Create(level.SubLevels[2], null));
            Assert.Throws<ArgumentNullException>(() => PuzzleFactory.Create(null, generator));
        }

        [Test]
        public void PuzzleCreate_RejectsBrokenGrids()
        {
            PuzzleGrid looping = TestUtil.Grid(
                ". E . . .",
                ". Dtl . \\ .",
                ". . . . .",
                ". \\ . / .",
                ". . . . .");
            Assert.Throws<ArgumentException>(() => Puzzle.Create(looping));

            PuzzleGrid unpaired = TestUtil.Grid(
                ". E . . .",
                ". . . . .",
                ". t0 . . .",
                ". . . . .",
                ". . . . .");
            Assert.Throws<ArgumentException>(() => Puzzle.Create(unpaired));
            Assert.Throws<ArgumentNullException>(() => Puzzle.Create(null));
        }
    }
}
