using System;
using System.Collections.Generic;

namespace LaserTrace.Core
{
    /// <summary>
    /// The single source of truth for laser physics. The puzzle generator drives it while it builds a
    /// board, and <see cref="LaserSimulator"/> replays the finished board with it to verify (and to
    /// produce the solution traces the UI animates).
    ///
    /// Beams advance one cell per step. When several beams exist they take turns in id order, one cell
    /// each, so the interleaving is deterministic (this matters for rotator buttons).
    /// </summary>
    public sealed class LaserEngine
    {
        /// <summary>Default per-beam step cap; a beam exceeding it is considered to be looping.</summary>
        public const int DefaultMaxStepsPerBeam = 2000;

        private readonly WorkingGrid _grid;
        private readonly List<Beam> _beams = new List<Beam>();
        private readonly bool[,] _splitterUsed;
        private readonly int _maxStepsPerBeam;

        /// <summary>
        /// Net clockwise quarter turns applied so far by rotator buttons (all beams combined). A counter-clockwise
        /// rotator subtracts one, so this can be negative.
        /// </summary>
        public int Rotations { get; private set; }
        public IReadOnlyList<Beam> Beams { get { return _beams; } }

        public LaserEngine(PuzzleGrid grid, int maxStepsPerBeam = DefaultMaxStepsPerBeam)
            : this(WorkingGrid.FromPuzzle(grid), maxStepsPerBeam)
        {
        }

        internal LaserEngine(WorkingGrid grid, int maxStepsPerBeam = DefaultMaxStepsPerBeam)
        {
            if (maxStepsPerBeam < 1) throw new ArgumentOutOfRangeException("maxStepsPerBeam");
            _grid = grid;
            _maxStepsPerBeam = maxStepsPerBeam;
            _splitterUsed = new bool[grid.Size, grid.Size];

            var first = new Beam(0, -1, grid.Entry, grid.EntryDirection);
            first.AddStep(new BeamStep(grid.Entry, grid.EntryDirection, grid.EntryDirection,
                CellType.Entry, Orientation.None, 0, StepEvent.Entry));
            _beams.Add(first);
        }

        public bool IsFinished
        {
            get
            {
                for (int i = 0; i < _beams.Count; i++)
                    if (_beams[i].IsRunning) return false;
                return true;
            }
        }

        /// <summary>Current (rotator-adjusted) orientation of a cell. Useful for animation and tests.</summary>
        public Orientation CurrentOrientation(Pos p)
        {
            return _grid.Current[p.Row, p.Col];
        }

        /// <summary>Advances every running beam by one cell, in id order. Beams created this round wait for the next.</summary>
        public void StepRound()
        {
            int count = _beams.Count;
            for (int i = 0; i < count; i++)
            {
                if (_beams[i].IsRunning) Step(_beams[i]);
            }
        }

        /// <summary>Runs until every beam has ended and returns the full result.</summary>
        public SimulationResult RunToCompletion()
        {
            while (!IsFinished) StepRound();
            return GetResult();
        }

        /// <summary>Summarises the beams so far (call after stepping manually; beams still running count as failures).</summary>
        public SimulationResult GetResult()
        {
            return SimulationResult.From(_beams, Rotations);
        }

        /// <summary>Advances one beam by one cell.</summary>
        public StepOutcome Step(Beam beam)
        {
            if (!beam.IsRunning) throw new InvalidOperationException("Beam " + beam.Id + " has already ended (" + beam.End + ")");

            Direction dir = beam.Direction;

            if (beam.Steps.Count >= _maxStepsPerBeam)
            {
                beam.End = BeamEnd.StepLimit;
                return new StepOutcome(StepKind.Ended, beam.Position, beam.Position, dir, CellType.Empty);
            }

            Pos next = beam.Position.Step(dir);

            if (!_grid.InBounds(next))
            {
                // Cannot happen for beams that start on the board edge and stop at the next edge cell,
                // but never walk off the array if a caller hands us something odd.
                beam.End = BeamEnd.ReachedEdge;
                return new StepOutcome(StepKind.Ended, beam.Position, beam.Position, dir, CellType.Empty);
            }

            CellType type = _grid.TypeAt(next);
            Orientation orientation = _grid.Current[next.Row, next.Col];

            // Reaching any edge cell ends the beam (that cell is the exit, or the entry for a bounce-back).
            if (_grid.IsEdge(next))
            {
                beam.AddStep(new BeamStep(next, dir, Direction.None, type, Orientation.None, Rotations, StepEvent.ReachedEdge));
                beam.Position = next;
                beam.End = next == _grid.Entry ? BeamEnd.ReturnedToEntry : BeamEnd.ReachedEdge;
                return new StepOutcome(StepKind.Ended, next, next, dir, type);
            }

            switch (type)
            {
                case CellType.Teleporter:
                    return StepTeleporter(beam, next, dir, orientation);

                case CellType.Splitter:
                    return StepSplitter(beam, next, dir, orientation);

                case CellType.RotatorButton:
                case CellType.CounterRotatorButton:
                {
                    bool clockwise = type == CellType.RotatorButton;
                    beam.AddStep(new BeamStep(next, dir, dir, type, orientation, Rotations,
                        clockwise ? StepEvent.RotatorTriggered : StepEvent.CounterRotatorTriggered));
                    beam.Position = next;
                    beam.ObjectHits++;
                    RotateAll(clockwise);
                    return new StepOutcome(StepKind.HitObject, next, next, dir, type);
                }

                case CellType.ActivatedBumper:
                {
                    StepEvent evt = StepEvent.None;
                    Direction outgoing;
                    if (!_grid.Activated[next.Row, next.Col])
                    {
                        // First touch: the laser passes straight through and the bumper switches on.
                        _grid.Activated[next.Row, next.Col] = true;
                        outgoing = dir;
                        evt = StepEvent.ActivatedBumperPassed;
                    }
                    else
                    {
                        outgoing = DirectionMaps.Resolve(CellType.ActivatedBumper, orientation, dir);
                    }
                    beam.AddStep(new BeamStep(next, dir, outgoing, type, orientation, Rotations, evt));
                    beam.Position = next;
                    beam.Direction = outgoing;
                    beam.ObjectHits++;
                    return new StepOutcome(StepKind.HitObject, next, next, outgoing, type);
                }

                case CellType.Bumper:
                case CellType.Tunnel:
                case CellType.DirectionalBumper:
                case CellType.TriangleBumper:
                case CellType.Wall:
                {
                    Direction outgoing = DirectionMaps.Resolve(type, orientation, dir);
                    beam.AddStep(new BeamStep(next, dir, outgoing, type, orientation, Rotations, StepEvent.None));
                    beam.Position = next;
                    beam.Direction = outgoing;
                    beam.ObjectHits++;
                    return new StepOutcome(StepKind.HitObject, next, next, outgoing, type);
                }

                default:
                    // Empty, in-ball-path markers (and stray Entry/Exit markers) do nothing.
                    beam.AddStep(new BeamStep(next, dir, dir, type, orientation, Rotations, StepEvent.None));
                    beam.Position = next;
                    return new StepOutcome(StepKind.Moved, next, next, dir, type);
            }
        }

        private StepOutcome StepTeleporter(Beam beam, Pos next, Direction dir, Orientation orientation)
        {
            Pos partner = _grid.Partner[next.Row, next.Col];
            beam.ObjectHits++;
            if (!partner.IsValid)
            {
                // Unpaired teleporter: behaves like an empty cell rather than trapping the laser.
                beam.AddStep(new BeamStep(next, dir, dir, CellType.Teleporter, orientation, Rotations, StepEvent.None));
                beam.Position = next;
                return new StepOutcome(StepKind.HitObject, next, next, dir, CellType.Teleporter);
            }

            beam.AddStep(new BeamStep(next, dir, dir, CellType.Teleporter, orientation, Rotations, StepEvent.TeleportDeparture));
            beam.AddStep(new BeamStep(partner, dir, dir, CellType.Teleporter, _grid.Current[partner.Row, partner.Col],
                Rotations, StepEvent.TeleportArrival));
            beam.Position = partner;
            return new StepOutcome(StepKind.HitObject, next, partner, dir, CellType.Teleporter);
        }

        private StepOutcome StepSplitter(Beam beam, Pos next, Direction dir, Orientation orientation)
        {
            if (_splitterUsed[next.Row, next.Col])
            {
                beam.AddStep(new BeamStep(next, dir, Direction.None, CellType.Splitter, orientation, Rotations, StepEvent.None));
                beam.Position = next;
                beam.End = BeamEnd.SplitterReused;
                return new StepOutcome(StepKind.Ended, next, next, dir, CellType.Splitter);
            }

            _splitterUsed[next.Row, next.Col] = true;
            beam.AddStep(new BeamStep(next, dir, Direction.None, CellType.Splitter, orientation, Rotations, StepEvent.Split));
            beam.Position = next;
            beam.End = BeamEnd.Split;
            beam.ObjectHits++;

            Direction primary, secondary;
            DirectionMaps.SplitDirections(dir, out primary, out secondary);
            _beams.Add(new Beam(_beams.Count, beam.Id, next, primary));
            _beams.Add(new Beam(_beams.Count, beam.Id, next, secondary));
            return new StepOutcome(StepKind.Split, next, next, Direction.None, CellType.Splitter);
        }

        private void RotateAll(bool clockwise)
        {
            Rotations += clockwise ? 1 : -1;
            for (int r = 0; r < _grid.Size; r++)
            {
                for (int c = 0; c < _grid.Size; c++)
                {
                    if (_grid.Types[r, c].IsRotatable())
                        _grid.Current[r, c] = clockwise ? _grid.Current[r, c].RotateClockwise() : _grid.Current[r, c].RotateCounterClockwise();
                }
            }
        }
    }
}
