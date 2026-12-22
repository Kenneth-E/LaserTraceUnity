using System;

namespace LaserTrace.Core
{
    /// <summary>
    /// Generates solvable laser puzzles. Deterministic for a given seed, so a puzzle can be
    /// reproduced from <c>(parameters, seed)</c> alone.
    /// </summary>
    public sealed class GridGenerator
    {
        private readonly GeneratorSettings _settings;
        private readonly Random _rng;
        private readonly int _seed;

        /// <summary>Uses a time-based seed.</summary>
        public GridGenerator() : this(Environment.TickCount)
        {
        }

        public GridGenerator(int seed, GeneratorSettings settings = null)
        {
            _seed = seed;
            _rng = new Random(seed);
            _settings = settings ?? new GeneratorSettings();
        }

        /// <summary>Generates one puzzle, throwing <see cref="PuzzleGenerationException"/> if the attempt budget runs out.</summary>
        public Puzzle Generate(GenerationParameters parameters)
        {
            Puzzle puzzle;
            GenerationStats stats;
            if (!TryGenerate(parameters, out puzzle, out stats))
            {
                throw new PuzzleGenerationException(
                    "Could not generate a puzzle for [" + parameters + "] in " + stats.Attempts + " attempts (" + stats + ")", stats);
            }
            return puzzle;
        }

        /// <summary>Generates one puzzle and reports how many attempts it took.</summary>
        public Puzzle Generate(GenerationParameters parameters, out GenerationStats stats)
        {
            Puzzle puzzle;
            if (!TryGenerate(parameters, out puzzle, out stats))
            {
                throw new PuzzleGenerationException(
                    "Could not generate a puzzle for [" + parameters + "] in " + stats.Attempts + " attempts (" + stats + ")", stats);
            }
            return puzzle;
        }

        public bool TryGenerate(GenerationParameters parameters, out Puzzle puzzle, out GenerationStats stats)
        {
            if (parameters == null) throw new ArgumentNullException("parameters");

            stats = new GenerationStats { Seed = _seed };
            puzzle = null;

            for (int attempt = 1; attempt <= _settings.MaxAttempts; attempt++)
            {
                stats.Attempts = attempt;
                var run = new GenerationAttempt(parameters, _settings, _rng);
                Puzzle result = run.Run();
                if (result != null)
                {
                    puzzle = result;
                    return true;
                }
                stats.Reject(run.Reason);
            }
            return false;
        }

        /// <summary>One-shot helper: the same (parameters, seed) always yields the same puzzle.</summary>
        public static Puzzle Generate(GenerationParameters parameters, int seed)
        {
            return new GridGenerator(seed).Generate(parameters);
        }
    }
}
