using System;
using System.Collections.Generic;
using LaserTrace.Core;
using NUnit.Framework;

namespace LaserTrace.Tests
{
    public class LevelSessionTests
    {
        private static LevelSession Start(int level, int seed = 1, GameProgress progress = null)
        {
            return new LevelSession(TestUtil.Catalog, level, seed, progress);
        }

        private static void AnswerCorrectly(LevelSession s)
        {
            foreach (Pos exit in s.Round.Puzzle.Exits) Assert.IsTrue(s.ToggleCell(exit), "exit " + exit + " should be tappable");
            Assert.IsTrue(s.CanSubmit);
            Assert.IsTrue(s.Submit().IsCorrect);
        }

        private static void AnswerWrongly(LevelSession s)
        {
            // Pick an edge cell that is neither the entry nor an exit.
            PuzzleGrid g = s.Round.Puzzle.Grid;
            for (int i = 1; i < g.Size - 1; i++)
            {
                var candidate = new Pos(0, i);
                if (s.Round.Puzzle.IsSelectable(candidate) && !new List<Pos>(s.Round.Puzzle.Exits).Contains(candidate))
                {
                    s.ToggleCell(candidate);
                    break;
                }
            }
            // Splitter puzzles need two cells.
            for (int i = 1; i < g.Size - 1 && !s.CanSubmit; i++)
            {
                var candidate = new Pos(g.Size - 1, i);
                if (s.Round.Puzzle.IsSelectable(candidate) && !new List<Pos>(s.Round.Puzzle.Exits).Contains(candidate)) s.ToggleCell(candidate);
            }
            Assert.IsTrue(s.CanSubmit);
            Assert.IsFalse(s.Submit().IsCorrect);
        }

        [Test]
        public void Level1_StartsWithTheManualTutorialPuzzle()
        {
            LevelSession s = Start(1);
            Assert.AreEqual(1, s.LevelIndex);
            Assert.AreEqual(0, s.SubLevelIndex);
            Assert.AreEqual(5, s.SubLevelCount);
            CollectionAssert.AreEqual(new[] { new Pos(4, 2) }, s.Round.Puzzle.Exits);
            Assert.AreEqual(new Pos(0, 2), s.Round.Puzzle.Entry);
            Assert.IsFalse(s.IsComplete);
            Assert.AreEqual(0, s.Score);
        }

        [Test]
        public void PerfectRun_ScoresAFullHouse()
        {
            var progress = new GameProgress(TestUtil.Catalog);
            LevelSession s = Start(1, 7, progress);
            s.Tick(10f);

            int answered = 0;
            while (true)
            {
                AnswerCorrectly(s);
                answered++;
                Assert.AreEqual(answered * 100, s.Score, "running score is 100 per correct answer");
                if (!s.Advance()) break;
            }

            Assert.AreEqual(5, answered);
            Assert.IsTrue(s.IsComplete);
            Assert.AreEqual(5, s.CorrectAnswers);
            Assert.AreEqual(0, s.IncorrectAnswers);
            Assert.AreEqual(500 + 480, s.Result.Score, "500 for answers + (250-10)*2 time bonus");
            Assert.AreEqual(s.Result.Score, s.Score);
            Assert.AreEqual(3, s.Result.Stars);
            Assert.IsNotNull(s.Completion);
            Assert.AreEqual(3, progress.GetStars(1));
            Assert.AreEqual(980, progress.GetBestScore(1));
            Assert.AreEqual(5, progress.Data.HighestUnlockedLevel, "level 5 is the highest open one; level 1 does not move it");
        }

        [Test]
        public void WrongAnswers_AreCounted_AndTheLevelStillMovesOn()
        {
            LevelSession s = Start(1, 3);
            AnswerWrongly(s);
            Assert.AreEqual(1, s.IncorrectAnswers);
            Assert.AreEqual(0, s.Score);
            Assert.IsTrue(s.Advance());
            Assert.AreEqual(1, s.SubLevelIndex);

            AnswerCorrectly(s);
            s.Advance();
            AnswerCorrectly(s);
            s.Advance();
            AnswerWrongly(s);
            s.Advance();
            AnswerCorrectly(s);
            Assert.IsFalse(s.Advance());

            Assert.AreEqual(3, s.CorrectAnswers);
            Assert.AreEqual(2, s.IncorrectAnswers);
            Assert.AreEqual(1, s.Result.Stars, "3 of 5 = 60%");
            Assert.AreEqual(300 + 500, s.Result.Score, "no time passed, so the full 500 bonus");
        }

        [Test]
        public void NoStarsWhenMostAnswersAreWrong()
        {
            LevelSession s = Start(1, 4);
            AnswerWrongly(s); s.Advance();
            AnswerWrongly(s); s.Advance();
            AnswerWrongly(s); s.Advance();
            AnswerCorrectly(s); s.Advance();
            AnswerCorrectly(s);
            s.Advance();
            Assert.AreEqual(0, s.Result.Stars);
        }

        [Test]
        public void Selection_FollowsTheOriginalRules()
        {
            LevelSession s = Start(1); // entry (0,2), single exit (4,2)
            Assert.IsFalse(s.ToggleCell(new Pos(0, 2)), "entry cell cannot be selected");
            Assert.IsFalse(s.ToggleCell(new Pos(2, 2)), "interior cells cannot be selected");
            Assert.IsFalse(s.ToggleCell(new Pos(9, 9)), "off the board");
            Assert.IsFalse(s.CanSubmit);

            Assert.IsFalse(s.ToggleCell(new Pos(4, 0)), "corners are not selectable (the original never drew them)");
            Assert.IsTrue(s.ToggleCell(new Pos(4, 3)));
            CollectionAssert.AreEqual(new[] { new Pos(4, 3) }, s.Round.Selection, "a new tap replaces the old choice when there is a single exit");

            Assert.IsTrue(s.ToggleCell(new Pos(4, 3)));
            Assert.IsEmpty(s.Round.Selection, "tapping a selected cell deselects it");
            Assert.IsFalse(s.CanSubmit);
        }

        [Test]
        public void Submit_Guards()
        {
            LevelSession s = Start(1);
            Assert.Throws<InvalidOperationException>(() => s.Submit(), "nothing selected");
            Assert.Throws<InvalidOperationException>(() => s.Advance(), "not answered yet");

            s.ToggleCell(new Pos(4, 2));
            s.Submit();
            Assert.Throws<InvalidOperationException>(() => s.Submit(), "already answered");
            Assert.IsFalse(s.ToggleCell(new Pos(4, 3)), "no changing an answer after submitting");
            s.Round.ClearSelection();
            Assert.AreEqual(1, s.Round.Selection.Count, "selection is frozen once answered");
        }

        [Test]
        public void SplitterPuzzle_NeedsBothExits()
        {
            LevelSession s = Start(12);
            Assert.AreEqual(2, s.Round.Puzzle.ExitCount);

            Assert.IsTrue(s.ToggleCell(new Pos(2, 0)));
            Assert.IsFalse(s.CanSubmit, "one of two");
            Assert.IsTrue(s.ToggleCell(new Pos(2, 4)));
            Assert.IsTrue(s.CanSubmit);

            Assert.IsTrue(s.ToggleCell(new Pos(1, 4)));
            Assert.AreEqual(3, s.Round.Selection.Count, "with several exits taps accumulate");
            Assert.IsFalse(s.CanSubmit, "three cells for two exits");
            Assert.IsTrue(s.ToggleCell(new Pos(1, 4)));
            Assert.IsTrue(s.CanSubmit);

            AnswerResult answer = s.Submit();
            Assert.IsTrue(answer.IsCorrect);
            CollectionAssert.AreEquivalent(new[] { new Pos(2, 0), new Pos(2, 4) }, answer.Exits);
        }

        [Test]
        public void SplitterPuzzle_OneRightOneWrongIsWrong()
        {
            LevelSession s = Start(12);
            s.ToggleCell(new Pos(2, 0));
            s.ToggleCell(new Pos(4, 1));
            Assert.IsTrue(s.CanSubmit);
            Assert.IsFalse(s.Submit().IsCorrect);
        }

        [Test]
        public void Clock_CountsWholeSeconds_AndStopsWhenComplete()
        {
            LevelSession s = Start(1);
            s.Tick(0.4f);
            s.Tick(0.4f);
            Assert.AreEqual(0, s.ElapsedSeconds);
            s.Tick(0.4f);
            Assert.AreEqual(1, s.ElapsedSeconds);
            s.Tick(2.5f);
            Assert.AreEqual(3, s.ElapsedSeconds);
            s.Tick(-5f);
            s.Tick(0f);
            Assert.AreEqual(3, s.ElapsedSeconds, "negative or zero deltas are ignored");

            for (int i = 0; i < 4; i++)
            {
                AnswerCorrectly(s);
                s.Advance();
            }
            AnswerCorrectly(s);
            s.Advance();
            int final = s.ElapsedSeconds;
            s.Tick(100f);
            Assert.AreEqual(final, s.ElapsedSeconds, "the clock stops at completion");
        }

        [Test]
        public void TimeBonus_ShrinksAsTheClockRuns_AndBottomsOutAtZero()
        {
            LevelSession slow = Start(1);
            slow.Tick(300f);
            for (int i = 0; i < 5; i++)
            {
                AnswerCorrectly(slow);
                slow.Advance();
            }
            Assert.AreEqual(0, slow.Result.TimeBonus);
            Assert.AreEqual(500, slow.Result.Score);
        }

        [Test]
        public void SameSeed_PlaysTheSamePuzzles()
        {
            LevelSession a = Start(2, 123);
            LevelSession b = Start(2, 123);
            for (int i = 0; i < 5; i++)
            {
                Assert.AreEqual(a.Round.Puzzle.Grid.ToString(), b.Round.Puzzle.Grid.ToString(), "sub-level " + i);
                AnswerCorrectly(a);
                AnswerCorrectly(b);
                a.Advance();
                b.Advance();
            }
        }

        [Test]
        public void DifferentSeeds_PlayDifferentGeneratedPuzzles()
        {
            var seen = new HashSet<string>();
            for (int seed = 0; seed < 10; seed++) seen.Add(Start(2, seed).Round.Puzzle.Grid.ToString());
            Assert.Greater(seen.Count, 5);
        }

        [Test]
        public void LockedLevels_CannotBeStarted_WhenProgressIsTracked()
        {
            var progress = new GameProgress(TestUtil.Catalog);
            Assert.Throws<InvalidOperationException>(() => Start(6, 1, progress));
            Assert.DoesNotThrow(() => Start(5, 1, progress));
            Assert.DoesNotThrow(() => Start(6, 1), "without progress tracking every level can be started");
            Assert.Throws<ArgumentOutOfRangeException>(() => Start(99));
            Assert.Throws<ArgumentNullException>(() => new LevelSession(null, 1, 1));
        }

        [Test]
        public void CompletingTheLastUnlockedLevel_UnlocksTheNext()
        {
            var progress = new GameProgress(TestUtil.Catalog);
            for (int level = 1; level <= 4; level++)
                progress.Data.Levels[level] = new LevelRecord { BestCorrect = 5, BestScore = 900 };

            LevelSession s = Start(5, 2, progress);
            for (int i = 0; i < 5; i++)
            {
                AnswerCorrectly(s);
                s.Advance();
            }
            Assert.AreEqual(6, s.Completion.NewlyUnlockedLevel);
            Assert.IsTrue(s.Completion.IsNewBestStars);
            Assert.IsTrue(progress.IsSetUnlocked(1), "4 perfect levels + this one clear the 10-star bar");
            Assert.IsTrue(progress.IsLevelUnlocked(6));
        }

        [Test]
        public void AfterCompletion_NothingMoreCanHappen()
        {
            LevelSession s = Start(1);
            for (int i = 0; i < 5; i++)
            {
                AnswerCorrectly(s);
                s.Advance();
            }
            Assert.IsTrue(s.IsComplete);
            Assert.IsFalse(s.CanSubmit);
            Assert.IsFalse(s.ToggleCell(new Pos(4, 2)));
            Assert.Throws<InvalidOperationException>(() => s.Submit());
            Assert.Throws<InvalidOperationException>(() => s.Advance());
        }

        [Test]
        public void AbandoningALevel_LeavesProgressAlone()
        {
            // The original wiped the level's best score when you quit part-way; here quitting is simply not recording anything.
            var progress = new GameProgress(TestUtil.Catalog);
            progress.RecordLevelCompleted(new LevelResult(1, 5, 5, 50));
            int before = progress.GetBestScore(1);

            LevelSession s = Start(1, 9, progress);
            AnswerWrongly(s);
            s.Advance();
            // ... the player walks away; the session is simply dropped.
            Assert.AreEqual(before, progress.GetBestScore(1));
            Assert.AreEqual(3, progress.GetStars(1));
        }

        [Test]
        public void TutorialHint_PointsAtTheExitUntilItIsSelected()
        {
            LevelSession s = Start(1);
            Assert.AreEqual(new Pos(4, 2), s.TutorialHint);

            s.ToggleCell(new Pos(4, 3));
            Assert.AreEqual(new Pos(4, 2), s.TutorialHint, "a wrong tap keeps the hint");
            s.ToggleCell(new Pos(4, 2));
            Assert.IsNull(s.TutorialHint, "selecting the exit hides it");
            s.ToggleCell(new Pos(4, 2));
            Assert.AreEqual(new Pos(4, 2), s.TutorialHint, "deselecting brings it back");

            s.ToggleCell(new Pos(4, 2));
            s.Submit();
            Assert.IsNull(s.TutorialHint, "no hint once answered");
            s.Advance();
            Assert.IsNotNull(s.TutorialHint, "the second tutorial puzzle also has a hint");
            AnswerCorrectly(s);
            s.Advance();
            Assert.IsNull(s.TutorialHint, "only the first two sub-levels of level 1");

            Assert.IsNull(Start(2).TutorialHint, "only level 1");
        }

        [Test]
        public void EveryLevel_CanBePlayedToTheEnd()
        {
            foreach (LevelDefinition level in TestUtil.Catalog.Levels)
            {
                LevelSession s = Start(level.Index, level.Index);
                int count = 0;
                do
                {
                    AnswerCorrectly(s);
                    count++;
                }
                while (s.Advance());
                Assert.AreEqual(level.SubLevels.Count, count, "level " + level.Index);
                Assert.AreEqual(3, s.Result.Stars, "level " + level.Index);
            }
        }
    }

    public class ChallengeSessionTests
    {
        private static ChallengeSession Start(int seed = 1, GameProgress progress = null, int seconds = 100)
        {
            return new ChallengeSession(TestUtil.Catalog, seed, progress, seconds);
        }

        private static void AnswerCorrectly(ChallengeSession s)
        {
            foreach (Pos exit in s.Round.Puzzle.Exits) s.ToggleCell(exit);
            Assert.IsTrue(s.Submit().IsCorrect);
        }

        private static void AnswerWrongly(ChallengeSession s)
        {
            PuzzleGrid g = s.Round.Puzzle.Grid;
            var exits = new List<Pos>(s.Round.Puzzle.Exits);
            int wanted = s.Round.Puzzle.ExitCount;
            for (int i = 1; i < g.Size - 1 && s.Round.Selection.Count < wanted; i++)
            {
                foreach (Pos candidate in new[] { new Pos(0, i), new Pos(g.Size - 1, i), new Pos(i, 0), new Pos(i, g.Size - 1) })
                {
                    if (s.Round.Selection.Count < wanted && s.Round.Puzzle.IsSelectable(candidate) && !exits.Contains(candidate))
                        s.ToggleCell(candidate);
                }
            }
            Assert.IsTrue(s.CanSubmit);
            Assert.IsFalse(s.Submit().IsCorrect);
        }

        [Test]
        public void StartsWithAFullClockAndTheFirstPuzzle()
        {
            ChallengeSession s = Start();
            Assert.AreEqual(100, s.TimeRemaining);
            Assert.AreEqual(1, s.ChallengeLevel);
            Assert.AreEqual(5, s.Round.Puzzle.Grid.Size);
            Assert.IsFalse(s.IsGameOver);
            Assert.AreEqual(0, s.Score);
        }

        [Test]
        public void ClockRunningOut_EndsTheRun()
        {
            ChallengeSession s = Start();
            s.Tick(99.4f);
            Assert.AreEqual(1, s.TimeRemaining);
            Assert.IsFalse(s.IsGameOver);
            s.Tick(0.6f);
            Assert.AreEqual(0, s.TimeRemaining);
            Assert.IsTrue(s.IsGameOver);
            Assert.IsNotNull(s.Result);
            Assert.AreEqual(100, s.Result.ElapsedSeconds);
        }

        [Test]
        public void HugeTick_EndsTheRunOnceWithoutGoingNegative()
        {
            ChallengeSession s = Start();
            s.Tick(10000f);
            Assert.IsTrue(s.IsGameOver);
            Assert.AreEqual(0, s.TimeRemaining);
            Assert.AreEqual(100, s.ElapsedSeconds);
            ChallengeResult first = s.Result;
            s.Tick(5f);
            Assert.AreSame(first, s.Result);
            Assert.AreEqual(0, s.TimeRemaining);
        }

        [Test]
        public void CorrectAnswersScoreHundredEach_AndWrongOnesDoNotEndTheRun()
        {
            ChallengeSession s = Start(5);
            AnswerCorrectly(s);
            s.Advance();
            AnswerWrongly(s);
            s.Advance();
            AnswerCorrectly(s);
            Assert.AreEqual(2, s.CorrectAnswers);
            Assert.AreEqual(1, s.IncorrectAnswers);
            Assert.AreEqual(200, s.Score);
            Assert.IsFalse(s.IsGameOver);
        }

        [Test]
        public void EveryPuzzleIsFollowedByTheNextOne_RegardlessOfTheAnswer()
        {
            ChallengeSession s = Start(6);
            Assert.AreEqual(1, s.ChallengeLevel);
            AnswerWrongly(s);
            s.Advance();
            Assert.AreEqual(2, s.ChallengeLevel);
            AnswerCorrectly(s);
            s.Advance();
            Assert.AreEqual(3, s.ChallengeLevel);
        }

        [Test]
        public void DifficultyFollowsTheTiers()
        {
            ChallengeSession s = Start(11);
            var sizes = new Dictionary<int, int>();
            for (int level = 1; level <= 16; level++)
            {
                Assert.AreEqual(level, s.ChallengeLevel);
                sizes[level] = s.Round.Puzzle.Grid.Size;
                AnswerCorrectly(s);
                if (level < 16) s.Advance();
            }
            for (int level = 1; level <= 3; level++) Assert.AreEqual(5, sizes[level], "level " + level);
            for (int level = 4; level <= 6; level++) Assert.AreEqual(6, sizes[level], "level " + level);
            for (int level = 7; level <= 10; level++) Assert.AreEqual(7, sizes[level], "level " + level);
            for (int level = 11; level <= 14; level++) Assert.AreEqual(8, sizes[level], "level " + level);
            for (int level = 15; level <= 16; level++) Assert.AreEqual(9, sizes[level], "level " + level);
        }

        [Test]
        public void Guards_AroundAdvancingAndEnding()
        {
            ChallengeSession s = Start();
            Assert.Throws<InvalidOperationException>(() => s.Advance(), "answer first");
            Assert.Throws<InvalidOperationException>(() => s.Submit(), "nothing selected");

            s.Tick(200f);
            Assert.IsTrue(s.IsGameOver);
            Assert.IsFalse(s.ToggleCell(s.Round.Puzzle.Exits[0]));
            Assert.IsFalse(s.CanSubmit);
            Assert.Throws<InvalidOperationException>(() => s.Submit());
            Assert.Throws<InvalidOperationException>(() => s.Advance());
            Assert.DoesNotThrow(() => s.Quit(), "quitting a finished run is a no-op");
        }

        [Test]
        public void Quit_EndsTheRunEarlyAndKeepsTheScore()
        {
            ChallengeSession s = Start(3);
            AnswerCorrectly(s);
            s.Advance();
            AnswerCorrectly(s);
            s.Tick(12f);
            s.Quit();
            Assert.IsTrue(s.IsGameOver);
            Assert.AreEqual(200, s.Result.Score);
            Assert.AreEqual(2, s.Result.CorrectAnswers);
            Assert.AreEqual(2, s.Result.LevelReached);
            Assert.AreEqual(12, s.Result.ElapsedSeconds);
        }

        [Test]
        public void FinishedRun_IsRecordedAsAHighScore_NotAsACampaignScore()
        {
            var progress = new GameProgress(TestUtil.Catalog);
            ChallengeSession first = Start(8, progress);
            for (int i = 0; i < 3; i++)
            {
                AnswerCorrectly(first);
                first.Advance();
            }
            first.Tick(1000f);
            Assert.IsTrue(first.IsNewHighScore);
            Assert.AreEqual(400, progress.Data.ChallengeHighScore, "100 + 100 + 200 (the third in a row is x2)");
            Assert.AreEqual(3, progress.Data.ChallengeBestStreak);

            ChallengeSession second = Start(9, progress);
            AnswerCorrectly(second);
            second.Quit();
            Assert.IsFalse(second.IsNewHighScore);
            Assert.AreEqual(400, progress.Data.ChallengeHighScore);

            Assert.AreEqual(0, progress.Data.Levels.Count, "challenge mode must not write into campaign level scores");
        }

        [Test]
        public void CustomStartTime_AndGuards()
        {
            Assert.AreEqual(30, Start(1, null, 30).TimeRemaining);
            Assert.Throws<ArgumentOutOfRangeException>(() => Start(1, null, 0));
            Assert.Throws<ArgumentNullException>(() => new ChallengeSession(null, 1));
        }

        [Test]
        public void Streak_BuildsTheMultiplier_AndAWrongAnswerResetsIt()
        {
            ChallengeSession s = Start(13, null, 140);
            int[] expected = { 100, 100, 200, 200, 200, 300 };
            int total = 0;
            for (int i = 0; i < expected.Length; i++)
            {
                Assert.AreEqual(ScoringRules.StreakMultiplier(i + 1), s.NextMultiplier, "before answer " + (i + 1));
                AnswerCorrectly(s);
                total += expected[i];
                Assert.AreEqual(expected[i], s.LastPoints, "points for answer " + (i + 1));
                Assert.AreEqual(total, s.Score);
                Assert.AreEqual(i + 1, s.Streak);
                s.Advance();
            }
            Assert.AreEqual(3, s.CurrentMultiplier);

            AnswerWrongly(s);
            Assert.AreEqual(0, s.Streak);
            Assert.AreEqual(0, s.LastPoints);
            Assert.AreEqual(total, s.Score, "a wrong answer costs time, not points");
            Assert.AreEqual(1, s.CurrentMultiplier);
            Assert.AreEqual(6, s.BestStreak, "the best streak survives the reset");
            s.Advance();

            AnswerCorrectly(s);
            Assert.AreEqual(100, s.LastPoints, "back to x1");
        }

        [Test]
        public void CorrectAnswersAddTime_WrongAnswersTakeItAway()
        {
            ChallengeSession s = Start(14);
            s.Tick(30f);
            Assert.AreEqual(70, s.TimeRemaining);

            AnswerCorrectly(s);
            Assert.AreEqual(75, s.TimeRemaining);
            Assert.AreEqual(5, s.LastTimeChange);
            s.Advance();

            AnswerWrongly(s);
            Assert.AreEqual(70, s.TimeRemaining);
            Assert.AreEqual(-5, s.LastTimeChange);
        }

        [Test]
        public void TimeBonus_IsCappedAt150Seconds()
        {
            ChallengeSession s = Start(15, null, 148);
            AnswerCorrectly(s);
            Assert.AreEqual(150, s.TimeRemaining);
            Assert.AreEqual(2, s.LastTimeChange, "only the time that fits under the cap is reported");
            s.Advance();
            AnswerCorrectly(s);
            Assert.AreEqual(150, s.TimeRemaining);
            Assert.AreEqual(0, s.LastTimeChange);
        }

        [Test]
        public void AWrongAnswerCanEndTheRunOnTheSpot()
        {
            var progress = new GameProgress(TestUtil.Catalog);
            ChallengeSession s = Start(16, progress, 20);
            AnswerCorrectly(s);
            s.Advance();
            s.Tick(21f);
            Assert.AreEqual(4, s.TimeRemaining);
            AnswerWrongly(s);
            Assert.IsTrue(s.IsGameOver, "5 seconds off a clock showing 4 ends the run");
            Assert.AreEqual(0, s.TimeRemaining);
            Assert.AreEqual(100, s.Result.Score);
            Assert.AreEqual(1, s.Result.BestStreak);
            Assert.AreEqual(100, progress.Data.ChallengeHighScore);
            Assert.Throws<InvalidOperationException>(() => s.Advance());
        }

        [Test]
        public void SameSeed_ServesTheSamePuzzles()
        {
            ChallengeSession a = Start(42);
            ChallengeSession b = Start(42);
            for (int i = 0; i < 6; i++)
            {
                Assert.AreEqual(a.Round.Puzzle.Grid.ToString(), b.Round.Puzzle.Grid.ToString(), "puzzle " + i);
                AnswerCorrectly(a);
                AnswerCorrectly(b);
                a.Advance();
                b.Advance();
            }
        }
    }
}
