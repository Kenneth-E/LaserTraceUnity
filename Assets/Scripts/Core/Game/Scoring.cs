using System;

namespace LaserTrace.Core
{
    /// <summary>
    /// The scoring formulas of the original app (UnifiedGameViewModel), with the star calculation fixed
    /// to use the number of correct sub-levels rather than the time-bonus-inflated score.
    /// </summary>
    public static class ScoringRules
    {
        public const int PointsPerCorrectAnswer = 100;
        /// <summary>Finishing a level in this many seconds or more earns no time bonus.</summary>
        public const int TimeBonusCutoffSeconds = 250;
        public const int TimeBonusPerSecond = 2;

        /// <summary>Challenge mode starts with this many seconds on the clock.</summary>
        public const int ChallengeStartSeconds = 100;
        /// <summary>Seconds added to the challenge clock for a correct answer.</summary>
        public const int ChallengeCorrectBonusSeconds = 5;
        /// <summary>Seconds taken off the challenge clock for a wrong answer.</summary>
        public const int ChallengeWrongPenaltySeconds = 5;
        /// <summary>The challenge clock never holds more than this, so a good run cannot bank time forever.</summary>
        public const int ChallengeMaxSeconds = 150;
        /// <summary>Highest streak multiplier.</summary>
        public const int MaxStreakMultiplier = 5;

        /// <summary>
        /// Challenge points multiplier for a streak of consecutive correct answers (counting the current one):
        /// 1-2 = x1, 3-5 = x2, 6-8 = x3, 9-11 = x4, 12+ = x5.
        /// </summary>
        public static int StreakMultiplier(int streak)
        {
            if (streak <= 0) return 1;
            return Math.Min(MaxStreakMultiplier, 1 + streak / 3);
        }

        public static int TimeBonus(int elapsedSeconds)
        {
            return Math.Max(0, (TimeBonusCutoffSeconds - elapsedSeconds) * TimeBonusPerSecond);
        }

        /// <summary>Points for a finished campaign level: 100 per correct answer plus the time bonus.</summary>
        public static int LevelScore(int correctAnswers, int elapsedSeconds)
        {
            return correctAnswers * PointsPerCorrectAnswer + TimeBonus(elapsedSeconds);
        }

        /// <summary>
        /// Stars (0-3) for a level run: all sub-levels correct = 3, at least 80% = 2, at least 60% = 1.
        /// </summary>
        public static int Stars(int correctSubLevels, int totalSubLevels)
        {
            if (totalSubLevels <= 0 || correctSubLevels <= 0) return 0;
            if (correctSubLevels >= totalSubLevels) return 3;
            if (correctSubLevels * 10 >= totalSubLevels * 8) return 2;
            if (correctSubLevels * 10 >= totalSubLevels * 6) return 1;
            return 0;
        }
    }

    /// <summary>Outcome of one finished campaign level run.</summary>
    public sealed class LevelResult
    {
        public int Level { get; private set; }
        public int CorrectAnswers { get; private set; }
        public int TotalSubLevels { get; private set; }
        public int ElapsedSeconds { get; private set; }
        public int TimeBonus { get; private set; }
        public int Score { get; private set; }
        /// <summary>Stars earned by this run (the saved record keeps the best across runs).</summary>
        public int Stars { get; private set; }

        public LevelResult(int level, int correctAnswers, int totalSubLevels, int elapsedSeconds)
        {
            Level = level;
            CorrectAnswers = correctAnswers;
            TotalSubLevels = totalSubLevels;
            ElapsedSeconds = elapsedSeconds;
            TimeBonus = ScoringRules.TimeBonus(elapsedSeconds);
            Score = ScoringRules.LevelScore(correctAnswers, elapsedSeconds);
            Stars = ScoringRules.Stars(correctAnswers, totalSubLevels);
        }
    }

    /// <summary>Outcome of one challenge-mode run.</summary>
    public sealed class ChallengeResult
    {
        public int Score { get; private set; }
        public int CorrectAnswers { get; private set; }
        public int IncorrectAnswers { get; private set; }
        /// <summary>Challenge level (1-based) the player had reached when time ran out.</summary>
        public int LevelReached { get; private set; }
        public int ElapsedSeconds { get; private set; }
        /// <summary>Longest run of consecutive correct answers.</summary>
        public int BestStreak { get; private set; }

        public ChallengeResult(int score, int correctAnswers, int incorrectAnswers, int levelReached, int elapsedSeconds, int bestStreak = 0)
        {
            Score = score;
            CorrectAnswers = correctAnswers;
            IncorrectAnswers = incorrectAnswers;
            LevelReached = levelReached;
            ElapsedSeconds = elapsedSeconds;
            BestStreak = bestStreak;
        }
    }

    /// <summary>Result of submitting an answer.</summary>
    public sealed class AnswerResult
    {
        public bool IsCorrect { get; private set; }
        /// <summary>The cells the player selected.</summary>
        public System.Collections.Generic.IReadOnlyList<Pos> Selected { get; private set; }
        /// <summary>The cells the laser really leaves through.</summary>
        public System.Collections.Generic.IReadOnlyList<Pos> Exits { get; private set; }

        public AnswerResult(bool isCorrect,
            System.Collections.Generic.IReadOnlyList<Pos> selected,
            System.Collections.Generic.IReadOnlyList<Pos> exits)
        {
            IsCorrect = isCorrect;
            Selected = selected;
            Exits = exits;
        }
    }
}
