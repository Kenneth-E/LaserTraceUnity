using System;
using System.Collections.Generic;

namespace LaserTrace.Core
{
    /// <summary>
    /// The player's guess for one puzzle: which edge cells they have tapped, and the verdict once submitted.
    /// Selection rules follow the original: only edge cells other than the entry can be tapped; tapping a
    /// selected cell deselects it; with a single exit a new tap replaces the old choice, while puzzles with
    /// several exits (splitters) keep every tapped cell. A guess can be submitted once it has exactly as many
    /// cells as the puzzle has exits.
    /// </summary>
    public sealed class PuzzleRound
    {
        private readonly List<Pos> _selection = new List<Pos>();

        public Puzzle Puzzle { get; private set; }
        public IReadOnlyList<Pos> Selection { get { return _selection; } }
        public bool IsAnswered { get { return Answer != null; } }
        /// <summary>The verdict after <see cref="Submit"/>, otherwise null.</summary>
        public AnswerResult Answer { get; private set; }

        public PuzzleRound(Puzzle puzzle)
        {
            if (puzzle == null) throw new ArgumentNullException("puzzle");
            Puzzle = puzzle;
        }

        public bool CanSubmit
        {
            get { return !IsAnswered && _selection.Count == Puzzle.ExitCount; }
        }

        /// <summary>Taps a cell. Returns false if the tap was ignored (not selectable, or already answered).</summary>
        public bool Toggle(Pos cell)
        {
            if (IsAnswered || !Puzzle.IsSelectable(cell)) return false;

            if (_selection.Remove(cell)) return true;

            if (Puzzle.ExitCount == 1) _selection.Clear();
            _selection.Add(cell);
            return true;
        }

        public void ClearSelection()
        {
            if (!IsAnswered) _selection.Clear();
        }

        public AnswerResult Submit()
        {
            if (IsAnswered) throw new InvalidOperationException("This puzzle has already been answered");
            if (!CanSubmit)
                throw new InvalidOperationException("Select exactly " + Puzzle.ExitCount + " cell(s) before submitting (have " + _selection.Count + ")");

            Answer = new AnswerResult(Puzzle.IsCorrectAnswer(_selection), new List<Pos>(_selection), Puzzle.Exits);
            return Answer;
        }
    }

    /// <summary>Counts whole seconds out of arbitrary frame deltas.</summary>
    internal struct SecondsAccumulator
    {
        private double _carry;

        public int Advance(double deltaSeconds)
        {
            if (deltaSeconds <= 0) return 0;
            _carry += deltaSeconds;
            int whole = (int)_carry;
            _carry -= whole;
            return whole;
        }
    }
}
