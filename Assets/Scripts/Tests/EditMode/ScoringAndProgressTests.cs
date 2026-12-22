using System;
using System.Collections.Generic;
using System.IO;
using LaserTrace.Core;
using NUnit.Framework;

namespace LaserTrace.Tests
{
    public class ScoringRulesTests
    {
        [TestCase(0, 500)]
        [TestCase(1, 498)]
        [TestCase(100, 300)]
        [TestCase(125, 250)]
        [TestCase(249, 2)]
        [TestCase(250, 0)]
        [TestCase(251, 0)]
        [TestCase(10000, 0)]
        public void TimeBonus_MatchesTheOriginalFormula(int seconds, int expected)
        {
            // max(0, (250 - seconds) * 2)
            Assert.AreEqual(expected, ScoringRules.TimeBonus(seconds));
        }

        [TestCase(5, 0, 1000)]
        [TestCase(5, 60, 5 * 100 + 380)]
        [TestCase(3, 300, 300)]
        [TestCase(0, 0, 500)]
        public void LevelScore_IsHundredPerCorrectPlusTimeBonus(int correct, int seconds, int expected)
        {
            Assert.AreEqual(expected, ScoringRules.LevelScore(correct, seconds));
        }

        // total sub-levels, correct, expected stars
        [TestCase(5, 5, 3)]
        [TestCase(5, 4, 2)]   // 80%
        [TestCase(5, 3, 1)]   // 60%
        [TestCase(5, 2, 0)]
        [TestCase(5, 1, 0)]
        [TestCase(5, 0, 0)]
        [TestCase(4, 4, 3)]
        [TestCase(4, 3, 1)]   // 75%
        [TestCase(3, 3, 3)]
        [TestCase(3, 2, 1)]   // 66%
        [TestCase(3, 1, 0)]
        [TestCase(10, 8, 2)]
        [TestCase(10, 7, 1)]
        [TestCase(10, 6, 1)]
        [TestCase(10, 5, 0)]
        [TestCase(1, 1, 3)]
        [TestCase(1, 0, 0)]
        public void Stars_AreBasedOnCorrectSubLevels(int total, int correct, int expected)
        {
            Assert.AreEqual(expected, ScoringRules.Stars(correct, total));
        }

        [TestCase(0, 1)]
        [TestCase(1, 1)]
        [TestCase(2, 1)]
        [TestCase(3, 2)]
        [TestCase(5, 2)]
        [TestCase(6, 3)]
        [TestCase(8, 3)]
        [TestCase(9, 4)]
        [TestCase(11, 4)]
        [TestCase(12, 5)]
        [TestCase(50, 5)]
        public void StreakMultiplier_StepsUpEveryThreeAnswers_CappedAtFive(int streak, int expected)
        {
            Assert.AreEqual(expected, ScoringRules.StreakMultiplier(streak));
        }

        [Test]
        public void Stars_AreNotInflatedByTheTimeBonus()
        {
            // The original derived stars from the score including the time bonus, so 3/5 correct plus a fast run got 3 stars.
            var fastButSloppy = new LevelResult(1, 3, 5, 10);
            Assert.Greater(fastButSloppy.Score, 500, "score is high thanks to the time bonus");
            Assert.AreEqual(1, fastButSloppy.Stars, "but stars only reflect accuracy");
        }

        [Test]
        public void Stars_DegenerateInputs()
        {
            Assert.AreEqual(0, ScoringRules.Stars(3, 0));
            Assert.AreEqual(0, ScoringRules.Stars(-1, 5));
            Assert.AreEqual(3, ScoringRules.Stars(9, 5), "more correct than total still caps at 3");
        }

        [Test]
        public void LevelResult_ComputesEverything()
        {
            var r = new LevelResult(7, 4, 5, 100);
            Assert.AreEqual(7, r.Level);
            Assert.AreEqual(4, r.CorrectAnswers);
            Assert.AreEqual(5, r.TotalSubLevels);
            Assert.AreEqual(100, r.ElapsedSeconds);
            Assert.AreEqual(300, r.TimeBonus);
            Assert.AreEqual(700, r.Score);
            Assert.AreEqual(2, r.Stars);
        }
    }

    public class GameProgressTests
    {
        private static GameProgress NewProgress(IProgressStore store = null)
        {
            return new GameProgress(TestUtil.Catalog, store);
        }

        private static LevelResult Perfect(int level)
        {
            return new LevelResult(level, TestUtil.Catalog.GetLevel(level).SubLevels.Count, TestUtil.Catalog.GetLevel(level).SubLevels.Count, 60);
        }

        [Test]
        public void FreshProgress_FirstSetIsOpen_Others_AreLocked()
        {
            GameProgress progress = NewProgress();
            Assert.AreEqual(3, progress.SetCount, "14 levels in sets of 5");
            for (int level = 1; level <= 5; level++) Assert.IsTrue(progress.IsLevelUnlocked(level), "level " + level);
            for (int level = 6; level <= 14; level++) Assert.IsFalse(progress.IsLevelUnlocked(level), "level " + level);
            Assert.IsTrue(progress.IsSetUnlocked(0));
            Assert.IsFalse(progress.IsSetUnlocked(1));
            Assert.IsFalse(progress.IsSetUnlocked(2));
            Assert.AreEqual(0, progress.GetStars(1));
            Assert.AreEqual(0, progress.GetBestScore(1));
        }

        [Test]
        public void Sets_ContainTheRightLevels()
        {
            GameProgress progress = NewProgress();
            CollectionAssert.AreEqual(new[] { 1, 2, 3, 4, 5 }, progress.LevelsInSet(0));
            CollectionAssert.AreEqual(new[] { 6, 7, 8, 9, 10 }, progress.LevelsInSet(1));
            CollectionAssert.AreEqual(new[] { 11, 12, 13, 14 }, progress.LevelsInSet(2), "the last set is partial");
            Assert.AreEqual(15, progress.MaxStarsForSet(0));
            Assert.AreEqual(12, progress.MaxStarsForSet(2));
            Assert.AreEqual(0, progress.SetOfLevel(5));
            Assert.AreEqual(1, progress.SetOfLevel(6));
            Assert.IsFalse(progress.IsSetUnlocked(3), "no such set");
            Assert.IsFalse(progress.IsSetUnlocked(-1));
        }

        [Test]
        public void NonexistentLevels_AreNeverUnlocked()
        {
            GameProgress progress = NewProgress();
            progress.UnlockAllLevels = true;
            Assert.IsFalse(progress.IsLevelUnlocked(0));
            Assert.IsFalse(progress.IsLevelUnlocked(15));
            Assert.IsFalse(progress.IsLevelUnlocked(24), "the original UI listed 24 levels but only 14 exist");
            Assert.IsTrue(progress.IsLevelUnlocked(14));
        }

        [Test]
        public void SecondSet_UnlocksAtTenStars()
        {
            GameProgress progress = NewProgress();
            // 3 perfect levels = 9 stars: not enough.
            for (int level = 1; level <= 3; level++) progress.RecordLevelCompleted(Perfect(level));
            Assert.AreEqual(9, progress.GetStarsForSet(0));
            Assert.IsFalse(progress.IsSetUnlocked(1));
            Assert.IsFalse(progress.IsLevelUnlocked(6));

            // A fourth level with 1 star = 10 stars.
            progress.RecordLevelCompleted(new LevelResult(4, 3, 5, 100));
            Assert.AreEqual(10, progress.GetStarsForSet(0));
            Assert.IsTrue(progress.IsSetUnlocked(1));
            Assert.IsTrue(progress.IsLevelUnlocked(6), "first level of an unlocked set is open");
            Assert.IsFalse(progress.IsLevelUnlocked(7), "later levels in the set still need the previous level finished");
        }

        [Test]
        public void FinishingALevel_UnlocksTheNextOne_RegardlessOfScore()
        {
            GameProgress progress = NewProgress();
            progress.Data.Levels[1] = new LevelRecord { BestCorrect = 5, BestScore = 900 };
            for (int level = 1; level <= 5; level++)
                progress.Data.Levels[level] = new LevelRecord { BestCorrect = 5, BestScore = 900 };
            Assert.IsTrue(progress.IsSetUnlocked(1));

            Assert.IsFalse(progress.IsLevelUnlocked(7));
            LevelCompletion first = progress.RecordLevelCompleted(new LevelResult(5, 0, 5, 300));
            Assert.AreEqual(6, first.NewlyUnlockedLevel, "finishing level 5 (the highest unlocked) opens 6");
            Assert.AreEqual(6, progress.Data.HighestUnlockedLevel);
            Assert.IsFalse(progress.IsLevelUnlocked(7));

            LevelCompletion second = progress.RecordLevelCompleted(new LevelResult(6, 0, 5, 300));
            Assert.AreEqual(7, second.NewlyUnlockedLevel);
            Assert.IsTrue(progress.IsLevelUnlocked(7), "even a run with every answer wrong unlocks the next level, like the original");

            LevelCompletion replay = progress.RecordLevelCompleted(new LevelResult(3, 5, 5, 100));
            Assert.AreEqual(0, replay.NewlyUnlockedLevel, "replaying an old level unlocks nothing new");
            Assert.AreEqual(7, progress.Data.HighestUnlockedLevel);
        }

        [Test]
        public void BestScore_And_BestStars_OnlyImprove()
        {
            GameProgress progress = NewProgress();

            LevelCompletion run1 = progress.RecordLevelCompleted(new LevelResult(2, 4, 5, 100)); // 400 + 300, 2 stars
            Assert.IsTrue(run1.IsNewBestScore);
            Assert.IsTrue(run1.IsNewBestStars);
            Assert.AreEqual(700, run1.BestScore);
            Assert.AreEqual(2, run1.BestStars);

            LevelCompletion worse = progress.RecordLevelCompleted(new LevelResult(2, 3, 5, 200)); // 300 + 100
            Assert.IsFalse(worse.IsNewBestScore);
            Assert.IsFalse(worse.IsNewBestStars);
            Assert.AreEqual(700, progress.GetBestScore(2));
            Assert.AreEqual(2, progress.GetStars(2));

            // Fewer correct but much faster: higher score, but stars do not drop and do not rise.
            LevelCompletion fastSloppy = progress.RecordLevelCompleted(new LevelResult(2, 3, 5, 0)); // 300 + 500 = 800
            Assert.IsTrue(fastSloppy.IsNewBestScore);
            Assert.IsFalse(fastSloppy.IsNewBestStars);
            Assert.AreEqual(800, progress.GetBestScore(2));
            Assert.AreEqual(2, progress.GetStars(2));

            LevelCompletion perfect = progress.RecordLevelCompleted(new LevelResult(2, 5, 5, 200));
            Assert.IsTrue(perfect.IsNewBestStars);
            Assert.AreEqual(3, progress.GetStars(2));
        }

        [Test]
        public void UnlockAll_OpensEverything_AndCanBeSwitchedOff()
        {
            GameProgress progress = NewProgress();
            Assert.IsFalse(progress.IsLevelUnlocked(13));
            progress.UnlockAllLevels = true;
            for (int level = 1; level <= 14; level++) Assert.IsTrue(progress.IsLevelUnlocked(level), "level " + level);
            Assert.IsTrue(progress.IsSetUnlocked(2));
            progress.UnlockAllLevels = false;
            Assert.IsFalse(progress.IsLevelUnlocked(13));
        }

        [Test]
        public void ChallengeResults_TrackHighScoreAndBestLevel()
        {
            GameProgress progress = NewProgress();
            Assert.IsTrue(progress.RecordChallengeResult(new ChallengeResult(500, 5, 2, 8, 100)));
            Assert.IsFalse(progress.RecordChallengeResult(new ChallengeResult(400, 4, 1, 9, 100)));
            Assert.AreEqual(500, progress.Data.ChallengeHighScore);
            Assert.AreEqual(9, progress.Data.ChallengeBestLevel);
            Assert.IsTrue(progress.RecordChallengeResult(new ChallengeResult(600, 6, 0, 6, 100)));
            Assert.AreEqual(600, progress.Data.ChallengeHighScore);
            Assert.AreEqual(9, progress.Data.ChallengeBestLevel);
        }

        [Test]
        public void ChallengeResults_DoNotTouchCampaignScores()
        {
            // The original wrote challenge results into the campaign level scores.
            GameProgress progress = NewProgress();
            progress.RecordChallengeResult(new ChallengeResult(900, 9, 0, 12, 100));
            Assert.AreEqual(0, progress.Data.Levels.Count);
            for (int level = 1; level <= 14; level++) Assert.AreEqual(0, progress.GetBestScore(level));
        }

        [Test]
        public void Reset_WipesEverything()
        {
            GameProgress progress = NewProgress();
            progress.RecordLevelCompleted(Perfect(1));
            progress.RecordChallengeResult(new ChallengeResult(300, 3, 0, 4, 100));
            progress.Reset();
            Assert.AreEqual(0, progress.GetStars(1));
            Assert.AreEqual(0, progress.Data.ChallengeHighScore);
            Assert.AreEqual(5, progress.Data.HighestUnlockedLevel);
        }

        [Test]
        public void Constructor_Guards()
        {
            Assert.Throws<ArgumentNullException>(() => new GameProgress(null));
            Assert.Throws<ArgumentException>(() => new GameProgress(TestUtil.Catalog, null, new ProgressRules { LevelsPerSet = 0 }));
            Assert.Throws<ArgumentNullException>(() => NewProgress().RecordLevelCompleted(null));
            Assert.Throws<ArgumentNullException>(() => NewProgress().RecordChallengeResult(null));
        }

        [Test]
        public void CustomRules_ChangeSetLayout()
        {
            var rules = new ProgressRules { LevelsPerSet = 7, StarsRequiredPerSet = 3 };
            var progress = new GameProgress(TestUtil.Catalog, null, rules);
            Assert.AreEqual(2, progress.SetCount);
            CollectionAssert.AreEqual(new[] { 8, 9, 10, 11, 12, 13, 14 }, progress.LevelsInSet(1));
            progress.RecordLevelCompleted(Perfect(1));
            Assert.IsTrue(progress.IsSetUnlocked(1), "3 stars is enough with these rules");
        }

        // ------------------------------------------------------------------ persistence

        [Test]
        public void InMemoryStore_RoundTripsProgress()
        {
            var store = new InMemoryProgressStore();
            GameProgress first = NewProgress(store);
            first.RecordLevelCompleted(Perfect(1));
            first.RecordLevelCompleted(new LevelResult(2, 4, 5, 70));
            first.RecordChallengeResult(new ChallengeResult(700, 7, 1, 9, 100));
            first.UnlockAllLevels = true;

            GameProgress second = NewProgress(store);
            Assert.AreEqual(3, second.GetStars(1));
            Assert.AreEqual(2, second.GetStars(2));
            Assert.AreEqual(first.GetBestScore(2), second.GetBestScore(2));
            Assert.AreEqual(700, second.Data.ChallengeHighScore);
            Assert.AreEqual(9, second.Data.ChallengeBestLevel);
            Assert.IsTrue(second.UnlockAllLevels);
            Assert.AreEqual(first.Data.HighestUnlockedLevel, second.Data.HighestUnlockedLevel);
        }

        [Test]
        public void ProgressData_JsonRoundTrip_AndDefaults()
        {
            var data = new ProgressData();
            data.HighestUnlockedLevel = 9;
            data.ChallengeHighScore = 1200;
            data.Levels[4] = new LevelRecord { BestScore = 650, BestCorrect = 4 };
            ProgressData back = ProgressData.FromJson(data.ToJson());
            Assert.AreEqual(9, back.HighestUnlockedLevel);
            Assert.AreEqual(1200, back.ChallengeHighScore);
            Assert.AreEqual(650, back.Levels[4].BestScore);
            Assert.AreEqual(4, back.Levels[4].BestCorrect);

            ProgressData empty = ProgressData.FromJson("{}");
            Assert.AreEqual(ProgressRules.DefaultInitialHighestUnlockedLevel, empty.HighestUnlockedLevel);
            Assert.AreEqual(0, empty.Levels.Count);
            Assert.IsFalse(empty.UnlockAllLevels);

            Assert.Throws<FormatException>(() => ProgressData.FromJson("[1]"));
            Assert.Throws<FormatException>(() => ProgressData.FromJson("nope"));
        }

        [Test]
        public void ProgressData_IgnoresGarbageEntries_AndNegativeValues()
        {
            ProgressData data = ProgressData.FromJson(
                "{\"levels\": {\"3\": {\"bestScore\": -50, \"bestCorrect\": 2}, \"x\": {\"bestScore\": 1}, \"4\": 7}, \"unlockAllLevels\": \"yes\"}");
            Assert.AreEqual(1, data.Levels.Count);
            Assert.AreEqual(0, data.Levels[3].BestScore);
            Assert.AreEqual(2, data.Levels[3].BestCorrect);
            Assert.IsFalse(data.UnlockAllLevels);
        }

        private string _tempDir;

        [SetUp]
        public void SetUp()
        {
            _tempDir = Path.Combine(Path.GetTempPath(), "LaserTraceTests_" + Guid.NewGuid().ToString("N"));
        }

        [TearDown]
        public void TearDown()
        {
            if (_tempDir != null && Directory.Exists(_tempDir)) Directory.Delete(_tempDir, true);
        }

        [Test]
        public void FileStore_SavesAndLoads_CreatingDirectories()
        {
            string path = Path.Combine(_tempDir, "nested", "progress.json");
            var store = new JsonFileProgressStore(path);
            Assert.AreEqual(0, store.Load().Levels.Count, "missing file gives fresh progress");

            GameProgress progress = NewProgress(store);
            progress.RecordLevelCompleted(Perfect(1));
            Assert.IsTrue(File.Exists(path));
            Assert.IsFalse(File.Exists(path + ".tmp"), "temp file must not be left behind");

            // Saving again over an existing file works.
            progress.RecordLevelCompleted(Perfect(2));

            GameProgress reloaded = NewProgress(new JsonFileProgressStore(path));
            Assert.AreEqual(3, reloaded.GetStars(1));
            Assert.AreEqual(3, reloaded.GetStars(2));

            reloaded.Reset();
            Assert.IsFalse(File.Exists(path));
        }

        [Test]
        public void FileStore_SurvivesACorruptFile()
        {
            Directory.CreateDirectory(_tempDir);
            string path = Path.Combine(_tempDir, "progress.json");
            File.WriteAllText(path, "{ this is not json");

            ProgressData data = new JsonFileProgressStore(path).Load();
            Assert.AreEqual(0, data.Levels.Count);
            Assert.IsTrue(File.Exists(path + ".corrupt"), "the bad file is kept for inspection");

            GameProgress progress = NewProgress(new JsonFileProgressStore(path));
            progress.RecordLevelCompleted(Perfect(1));
            Assert.AreEqual(3, NewProgress(new JsonFileProgressStore(path)).GetStars(1));
        }

        [Test]
        public void FileStore_RequiresAPath()
        {
            Assert.Throws<ArgumentException>(() => new JsonFileProgressStore(null));
            Assert.Throws<ArgumentException>(() => new JsonFileProgressStore(""));
        }
    }
}
