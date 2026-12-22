using System;

namespace LaserTrace.Core
{
    /// <summary>Replays the laser through a finished board.</summary>
    public static class LaserSimulator
    {
        public static SimulationResult Simulate(PuzzleGrid grid, int maxStepsPerBeam = LaserEngine.DefaultMaxStepsPerBeam)
        {
            if (grid == null) throw new ArgumentNullException("grid");
            return new LaserEngine(grid, maxStepsPerBeam).RunToCompletion();
        }
    }
}
