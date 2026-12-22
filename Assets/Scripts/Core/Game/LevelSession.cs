using System;

namespace LaserTrace.Core
{
    /// <summary>
    /// Plays one campaign level: its sub-levels in order, one puzzle at a time. Every sub-level is played
    /// exactly once whatever the answer (a wrong answer just earns nothing). Finishing the last sub-level
    /// scores the run and, if a <see cref="GameProgress"/> was supplied, records it.
    ///
    /// The session never touches Unity: drive it with <see cref="Tick"/> from Update (the original kept the
    /// clock running through answer animations, so just keep ticking), call <see cref="Submit"/> when the
    /// player confirms and <see cref="Advance"/> once the feedback has been shown.
    /// </summary>
    public sealed class LevelSession
    {
        private readonly LevelDefinition _level;
        private readonly GridGenerator _generator;
        private readonly GameProgress _progress;
        private SecondsAccumulator _clock;

        public int LevelIndex { get { return _level.Index; } }
        /// <summary>Zero-based index of the current sub-level.</summary>
        public int SubLevelIndex { get; private set; }
        public int SubLevelCount { get { return _level.SubLevels.Count; } }
        public PuzzleRound Round { get; private set; }

        public int CorrectAnswers { get; private set; }
        public int IncorrectAnswers { get; private set; }
        public int ElapsedSeconds { get; private set; }
        public bool IsComplete { get; private set; }
        /// <summary>Set once the last sub-level has been advanced past.</summary>
        public LevelResult Result { get; private set; }
        /// <summary>Set when a <see cref="GameProgress"/> was supplied and the run was recorded.</summary>
        public LevelCompletion Completion { get; private set; }

        /// <summary>Running score shown during play (100 per correct answer); the final score adds the time bonus.</summary>
        public int Score
        {
            get { return IsComplete ? Result.Score : CorrectAnswers * ScoringRules.PointsPerCorrectAnswer; }
        }

        public bool IsLastSubLevel { get { return SubLevelIndex >= SubLevelCount - 1; } }

        public LevelSession(LevelCatalog catalog, int levelIndex, int seed, GameProgress progress = null)
        {
            if (catalog == null) throw new ArgumentNullException("catalog");
            _level = catalog.GetLevel(levelIndex);
            _generator = new GridGenerator(seed);
            _progress = progress;

            if (progress != null && !progress.IsLevelUnlocked(levelIndex))
                throw new InvalidOperationException("Level " + levelIndex + " is locked");

            LoadSubLevel(0);
        }

        /// <summary>Advances the level clock (whole seconds, like the original timer). Ignored once complete.</summary>
        public void Tick(float deltaSeconds)
        {
            if (IsComplete) return;
            ElapsedSeconds += _clock.Advance(deltaSeconds);
        }

        public bool CanSubmit { get { return !IsComplete && Round.CanSubmit; } }

        /// <summary>Taps a cell on the current puzzle (see <see cref="PuzzleRound.Toggle"/>).</summary>
        public bool ToggleCell(Pos cell)
        {
            return !IsComplete && Round.Toggle(cell);
        }

        /// <summary>Locks in the current guess and updates the tallies.</summary>
        public AnswerResult Submit()
        {
            if (IsComplete) throw new InvalidOperationException("Level is already complete");
            AnswerResult answer = Round.Submit();
            if (answer.IsCorrect) CorrectAnswers++;
            else IncorrectAnswers++;
            return answer;
        }

        /// <summary>
        /// Moves on after an answer: loads the next sub-level (returns true) or, after the last one,
        /// finishes the level (returns false).
        /// </summary>
        public bool Advance()
        {
            if (IsComplete) throw new InvalidOperationException("Level is already complete");
            if (!Round.IsAnswered) throw new InvalidOperationException("Submit an answer before advancing");

            if (!IsLastSubLevel)
            {
                LoadSubLevel(SubLevelIndex + 1);
                return true;
            }

            Result = new LevelResult(LevelIndex, CorrectAnswers, SubLevelCount, ElapsedSeconds);
            IsComplete = true;
            if (_progress != null) Completion = _progress.RecordLevelCompleted(Result);
            return false;
        }

        /// <summary>The cell the first two tutorial puzzles point at, or null when no hint should show.</summary>
        public Pos? TutorialHint
        {
            get
            {
                if (IsComplete || LevelIndex != 1 || SubLevelIndex > 1 || Round.IsAnswered) return null;
                Pos exit = Round.Puzzle.Exits[0];
                foreach (Pos p in Round.Selection)
                    if (p == exit) return null;
                return exit;
            }
        }

        private void LoadSubLevel(int index)
        {
            SubLevelIndex = index;
            Round = new PuzzleRound(PuzzleFactory.Create(_level.SubLevels[index], _generator));
        }
    }
}
