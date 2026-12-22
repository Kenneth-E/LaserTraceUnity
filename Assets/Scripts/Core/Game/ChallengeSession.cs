using System;

namespace LaserTrace.Core
{
    /// <summary>
    /// Challenge mode: an endless run of generated puzzles against a countdown. Difficulty follows the catalog's tiers by
    /// challenge level, and every puzzle is followed by the next whether or not it was answered correctly; the run ends when
    /// the clock hits zero (or the player quits).
    ///
    /// Scoring: a correct answer earns 100 x the streak multiplier (consecutive correct answers: 1-2 = x1, 3-5 = x2, ...,
    /// 12+ = x5) and adds 5 s to the clock (capped at 150 s). A wrong answer resets the streak and takes 5 s off the clock,
    /// which can end the run on the spot.
    /// </summary>
    public sealed class ChallengeSession
    {
        private readonly LevelCatalog _catalog;
        private readonly GridGenerator _generator;
        private readonly GameProgress _progress;
        private readonly int _maxSeconds;
        private SecondsAccumulator _clock;

        /// <summary>Current challenge level (1-based): the number of puzzles served so far.</summary>
        public int ChallengeLevel { get; private set; }
        public PuzzleRound Round { get; private set; }
        public int CorrectAnswers { get; private set; }
        public int IncorrectAnswers { get; private set; }
        public int ElapsedSeconds { get; private set; }
        public int TimeRemaining { get; private set; }
        public bool IsGameOver { get; private set; }
        public int Score { get; private set; }

        /// <summary>Consecutive correct answers right now (0 after a wrong answer).</summary>
        public int Streak { get; private set; }
        public int BestStreak { get; private set; }
        /// <summary>The multiplier the next correct answer will earn.</summary>
        public int NextMultiplier { get { return ScoringRules.StreakMultiplier(Streak + 1); } }
        /// <summary>The multiplier the current streak is earning (1 with no streak).</summary>
        public int CurrentMultiplier { get { return ScoringRules.StreakMultiplier(Streak); } }

        /// <summary>Points earned by the last submitted answer (0 for a wrong one).</summary>
        public int LastPoints { get; private set; }
        /// <summary>Change to the clock caused by the last submitted answer, in seconds (after capping).</summary>
        public int LastTimeChange { get; private set; }

        /// <summary>Set when the run ends.</summary>
        public ChallengeResult Result { get; private set; }
        /// <summary>True if the finished run set a new high score (only when a <see cref="GameProgress"/> was supplied).</summary>
        public bool IsNewHighScore { get; private set; }

        public ChallengeSession(LevelCatalog catalog, int seed, GameProgress progress = null,
            int startSeconds = ScoringRules.ChallengeStartSeconds)
        {
            if (catalog == null) throw new ArgumentNullException("catalog");
            if (startSeconds < 1) throw new ArgumentOutOfRangeException("startSeconds");
            _catalog = catalog;
            _generator = new GridGenerator(seed);
            _progress = progress;
            _maxSeconds = Math.Max(ScoringRules.ChallengeMaxSeconds, startSeconds);
            TimeRemaining = startSeconds;
            ChallengeLevel = 0;
            LoadNextPuzzle();
        }

        /// <summary>Counts the clock down in whole seconds. Reaching zero ends the run immediately.</summary>
        public void Tick(float deltaSeconds)
        {
            if (IsGameOver) return;
            int seconds = _clock.Advance(deltaSeconds);
            for (int i = 0; i < seconds && !IsGameOver; i++)
            {
                ElapsedSeconds++;
                TimeRemaining--;
                if (TimeRemaining <= 0) EndRun();
            }
        }

        public bool CanSubmit { get { return !IsGameOver && Round.CanSubmit; } }

        public bool ToggleCell(Pos cell)
        {
            return !IsGameOver && Round.Toggle(cell);
        }

        public AnswerResult Submit()
        {
            if (IsGameOver) throw new InvalidOperationException("Challenge is over");
            AnswerResult answer = Round.Submit();
            int before = TimeRemaining;

            if (answer.IsCorrect)
            {
                CorrectAnswers++;
                Streak++;
                if (Streak > BestStreak) BestStreak = Streak;
                LastPoints = ScoringRules.PointsPerCorrectAnswer * ScoringRules.StreakMultiplier(Streak);
                Score += LastPoints;
                TimeRemaining = Math.Min(_maxSeconds, TimeRemaining + ScoringRules.ChallengeCorrectBonusSeconds);
            }
            else
            {
                IncorrectAnswers++;
                Streak = 0;
                LastPoints = 0;
                TimeRemaining = Math.Max(0, TimeRemaining - ScoringRules.ChallengeWrongPenaltySeconds);
            }

            LastTimeChange = TimeRemaining - before;
            if (TimeRemaining <= 0) EndRun();
            return answer;
        }

        /// <summary>Serves the next, possibly harder, puzzle. Throws if the answer has not been submitted or time is up.</summary>
        public void Advance()
        {
            if (IsGameOver) throw new InvalidOperationException("Challenge is over");
            if (!Round.IsAnswered) throw new InvalidOperationException("Submit an answer before advancing");
            LoadNextPuzzle();
        }

        /// <summary>Ends the run early (e.g. the player quits). No-op if already over.</summary>
        public void Quit()
        {
            if (!IsGameOver) EndRun();
        }

        private void LoadNextPuzzle()
        {
            ChallengeLevel++;
            GenerationParameters p = _catalog.GetChallengeParameters(ChallengeLevel);
            Round = new PuzzleRound(_generator.Generate(p));
        }

        private void EndRun()
        {
            IsGameOver = true;
            Result = new ChallengeResult(Score, CorrectAnswers, IncorrectAnswers, ChallengeLevel, ElapsedSeconds, BestStreak);
            if (_progress != null) IsNewHighScore = _progress.RecordChallengeResult(Result);
        }
    }
}
