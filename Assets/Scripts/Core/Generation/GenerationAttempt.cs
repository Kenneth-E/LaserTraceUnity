using System;
using System.Collections.Generic;

namespace LaserTrace.Core
{
    /// <summary>
    /// One try at building a board. The laser is simulated live (by <see cref="LaserEngine"/>) while
    /// objects are placed in its path, which guarantees the board is consistent with the physics; the
    /// finished board is then re-simulated from scratch as an independent check.
    ///
    /// Rules carried over from the original generator:
    ///  - entry on a random non-corner edge cell, laser heads inward;
    ///  - an object is placed on a random free cell ahead of the laser, and again after every object
    ///    it hits, until the minimum object count is reached;
    ///  - a teleporter places a partner on any free cell; a rotator rotates all rotatable objects, and
    ///    objects placed afterwards have their start orientation pre-rotated to compensate;
    ///  - hitting a splitter ends the single beam: two beams continue (each must hit at least one
    ///    object) and the board must end up with exactly two distinct exits;
    ///  - afterwards 0..floor(sqrt(freeCells)) dummy objects are scattered on cells the laser never touched;
    ///  - the board is rejected unless every requested type is present and the object count is within range.
    /// </summary>
    internal sealed class GenerationAttempt
    {
        private readonly GenerationParameters _p;
        private readonly GeneratorSettings _s;
        private readonly Random _rng;
        private readonly List<CellType> _types;
        private readonly List<CellType> _typesWithoutSplitter;
        private readonly List<CellType> _dummyTypes;
        private readonly WorkingGrid _g;
        private readonly bool[,] _open;
        private readonly bool[] _teleporterIndexUsed;
        private readonly List<Pos> _scratch = new List<Pos>();
        private readonly List<CellType> _missing = new List<CellType>();
        private readonly int[] _typeCounts = new int[Enum.GetValues(typeof(CellType)).Length];
        private readonly GridShape _resolvedShape;

        private LaserEngine _engine;
        private int _objectsPlaced;
        private bool _splitPhase;

        public RejectReason Reason { get; private set; }

        public GenerationAttempt(GenerationParameters p, GeneratorSettings s, Random rng)
        {
            _p = p;
            _s = s;
            _rng = rng;
            _g = new WorkingGrid(p.Size);
            _open = new bool[p.Size, p.Size];
            _teleporterIndexUsed = new bool[Math.Max(1, s.MaxTeleporterPairs)];

            _types = new List<CellType>(p.ObjectTypes);
            _typesWithoutSplitter = new List<CellType>();
            _dummyTypes = new List<CellType>();
            foreach (CellType t in _types)
            {
                if (t != CellType.Splitter) _typesWithoutSplitter.Add(t);
                // Dummies are decoys: never teleporters (they need partners) or splitters (they need branches).
                if (t != CellType.Teleporter && t != CellType.Splitter) _dummyTypes.Add(t);
            }

            _resolvedShape = ResolveShape(p.Shape, p.Size, p.MinObjects);
            if (_resolvedShape != GridShape.Square)
            {
                int quarterTurns = Next(0, 3);
                bool[,] voidMask = GridShapes.BuildVoidMask(_resolvedShape, p.Size, quarterTurns);
                for (int r = 0; r < p.Size; r++)
                    for (int c = 0; c < p.Size; c++)
                        if (voidMask[r, c]) _g.Types[r, c] = CellType.Void;
            }

            for (int r = 1; r < p.Size - 1; r++)
                for (int c = 1; c < p.Size - 1; c++)
                    _open[r, c] = _g.IsInterior(new Pos(r, c));
        }

        /// <summary>Returns a verified puzzle, or null with <see cref="Reason"/> set.</summary>
        public Puzzle Run()
        {
            Pos entry = RandomEntry();
            _g.Entry = entry;
            _g.EntryDirection = _g.EntryDirectionFor(entry);
            _g.Types[entry.Row, entry.Col] = CellType.Entry;

            _engine = new LaserEngine(_g);
            Beam main = _engine.Beams[0];

            // First object somewhere along the entry ray.
            TryPlaceAhead(entry, _g.EntryDirection, true);

            for (int step = 0; step < _s.MaxPathSteps; step++)
            {
                StepOutcome outcome = _engine.Step(main);
                switch (outcome.Kind)
                {
                    case StepKind.Moved:
                        MarkVisited(outcome.Entered);
                        break;

                    case StepKind.HitObject:
                        TryPlaceAhead(outcome.Position, outcome.Direction, false);
                        break;

                    case StepKind.Split:
                        if (!RunSplitPhase(outcome.Position)) return null;
                        return Finish();

                    case StepKind.Ended:
                        if (main.End == BeamEnd.ReachedEdge) return Finish();
                        return Fail(main.End == BeamEnd.ReturnedToEntry ? RejectReason.ReturnedToEntry : RejectReason.LaserLooped);
                }
            }
            return Fail(RejectReason.PathTooLong);
        }

        // ------------------------------------------------------------------ split phase

        private bool RunSplitPhase(Pos splitter)
        {
            _splitPhase = true;
            int firstChild = _engine.Beams.Count - 2;

            // Every branch gets its own first object right away, regardless of the object budget.
            for (int i = firstChild; i < _engine.Beams.Count; i++)
            {
                Beam child = _engine.Beams[i];
                if (!TryPlaceAhead(splitter, child.Direction, true))
                {
                    Fail(RejectReason.NoRoomForBranch);
                    return false;
                }
            }

            for (int round = 0; round < _s.MaxSplitRounds && !_engine.IsFinished; round++)
            {
                int count = _engine.Beams.Count;
                for (int i = 0; i < count; i++)
                {
                    Beam beam = _engine.Beams[i];
                    if (!beam.IsRunning) continue;

                    StepOutcome outcome = _engine.Step(beam);
                    switch (outcome.Kind)
                    {
                        case StepKind.Moved:
                            MarkVisited(outcome.Entered);
                            break;
                        case StepKind.HitObject:
                            TryPlaceAhead(outcome.Position, outcome.Direction, false);
                            break;
                        case StepKind.Split:
                            Fail(RejectReason.NestedSplit);
                            return false;
                        case StepKind.Ended:
                            if (beam.End == BeamEnd.SplitterReused)
                            {
                                Fail(RejectReason.NestedSplit);
                                return false;
                            }
                            if (beam.End == BeamEnd.ReturnedToEntry)
                            {
                                Fail(RejectReason.ReturnedToEntry);
                                return false;
                            }
                            if (beam.End == BeamEnd.StepLimit)
                            {
                                Fail(RejectReason.LaserLooped);
                                return false;
                            }
                            break;
                    }
                }
            }

            if (!_engine.IsFinished)
            {
                Fail(RejectReason.SplitRoundLimit);
                return false;
            }

            for (int i = firstChild; i < _engine.Beams.Count; i++)
            {
                if (_engine.Beams[i].ObjectHits < 1)
                {
                    Fail(RejectReason.BranchWithoutObjects);
                    return false;
                }
            }
            return true;
        }

        // ------------------------------------------------------------------ placement

        private void MarkVisited(Pos p)
        {
            if (_g.IsInterior(p) && _g.Types[p.Row, p.Col] == CellType.Empty)
            {
                _g.Types[p.Row, p.Col] = CellType.InBallPath;
                _open[p.Row, p.Col] = false;
            }
        }

        /// <summary>
        /// Places an object on a random free cell somewhere ahead of <paramref name="from"/> in
        /// <paramref name="dir"/>, as long as nothing blocks the way to it.
        /// </summary>
        private bool TryPlaceAhead(Pos from, Direction dir, bool force)
        {
            if (!force && _objectsPlaced >= _p.MinObjects) return false;

            _scratch.Clear();
            Pos cur = from.Step(dir);
            while (_g.IsInterior(cur))
            {
                if (_open[cur.Row, cur.Col] && _g.Types[cur.Row, cur.Col] == CellType.Empty) _scratch.Add(cur);
                cur = cur.Step(dir);
            }
            if (_scratch.Count == 0) return false;

            Pos selected = _scratch[Next(0, _scratch.Count - 1)];
            if (!IsRayClear(from, selected, dir)) return false;

            List<CellType> available = _splitPhase ? _typesWithoutSplitter : _types;
            if (available.Count == 0) return false;
            CellType type = PickType(available);

            return PlaceObject(selected, type, dir);
        }

        /// <summary>Uniform pick from <paramref name="candidates"/>, optionally biased toward types not yet on the board.</summary>
        private CellType PickType(List<CellType> candidates)
        {
            if (_s.MissingTypeBias > 0 && _rng.NextDouble() < _s.MissingTypeBias)
            {
                _missing.Clear();
                foreach (CellType t in candidates)
                    if (_typeCounts[(int)t] == 0 && !_missing.Contains(t)) _missing.Add(t);
                if (_missing.Count > 0) return _missing[Next(0, _missing.Count - 1)];
            }
            return candidates[Next(0, candidates.Count - 1)];
        }

        /// <summary>True when every cell after <paramref name="from"/> up to and including <paramref name="target"/> is passable floor.</summary>
        private bool IsRayClear(Pos from, Pos target, Direction dir)
        {
            Pos cur = from.Step(dir);
            while (true)
            {
                if (!_g.IsInterior(cur)) return false;
                CellType t = _g.Types[cur.Row, cur.Col];
                if (t != CellType.Empty && t != CellType.InBallPath) return false;
                if (cur == target) return true;
                cur = cur.Step(dir);
            }
        }

        private bool PlaceObject(Pos pos, CellType type, Direction approachDirection)
        {
            if (type == CellType.Teleporter) return PlaceTeleporterPair(pos);

            Orientation orientation;
            if (type == CellType.Splitter) orientation = OrientationExtensions.SplitterFacing(approachDirection);
            else orientation = RandomOrientation(type);

            _g.PlaceObject(pos, type, orientation, _engine.Rotations);
            _open[pos.Row, pos.Col] = false;
            _typeCounts[(int)type]++;
            _objectsPlaced++;
            return true;
        }

        private bool PlaceTeleporterPair(Pos first)
        {
            int freeIndices = 0;
            for (int i = 0; i < _teleporterIndexUsed.Length; i++)
                if (!_teleporterIndexUsed[i]) freeIndices++;
            if (freeIndices == 0) return false;

            // Partner goes on any other free cell (it need not be on the laser's ray).
            var candidates = new List<Pos>();
            for (int r = 1; r < _p.Size - 1; r++)
                for (int c = 1; c < _p.Size - 1; c++)
                    if (_open[r, c] && _g.IsInterior(new Pos(r, c)) && _g.Types[r, c] == CellType.Empty && !(r == first.Row && c == first.Col))
                        candidates.Add(new Pos(r, c));
            if (candidates.Count == 0) return false;

            int pick = Next(0, freeIndices - 1);
            int index = -1;
            for (int i = 0; i < _teleporterIndexUsed.Length; i++)
            {
                if (_teleporterIndexUsed[i]) continue;
                if (pick-- == 0)
                {
                    index = i;
                    break;
                }
            }

            Pos second = candidates[Next(0, candidates.Count - 1)];
            _teleporterIndexUsed[index] = true;
            foreach (Pos p in new[] { first, second })
            {
                _g.Types[p.Row, p.Col] = CellType.Teleporter;
                _g.TeleIndex[p.Row, p.Col] = index;
                _g.Current[p.Row, p.Col] = Orientation.None;
                _g.Start[p.Row, p.Col] = Orientation.None;
                _open[p.Row, p.Col] = false;
            }
            _g.Partner[first.Row, first.Col] = second;
            _g.Partner[second.Row, second.Col] = first;
            _typeCounts[(int)CellType.Teleporter] += 2;
            _objectsPlaced += 2;
            return true;
        }

        // ------------------------------------------------------------------ finishing

        private Puzzle Finish()
        {
            // Mark the exits.
            var exits = new List<Pos>();
            foreach (Beam beam in _engine.Beams)
            {
                if (beam.End != BeamEnd.ReachedEdge) continue;
                _g.Types[beam.Position.Row, beam.Position.Col] = CellType.Exit;
                if (!exits.Contains(beam.Position)) exits.Add(beam.Position);
            }

            AddDummyObjects();

            // Every requested type must be on the board.
            var present = new HashSet<CellType>();
            int objectCount = 0;
            bool hasSplitter = false;
            for (int r = 0; r < _p.Size; r++)
            {
                for (int c = 0; c < _p.Size; c++)
                {
                    CellType t = _g.Types[r, c];
                    present.Add(t);
                    if (t.IsPlaceableObject()) objectCount++;
                    if (t == CellType.Splitter) hasSplitter = true;
                }
            }
            foreach (CellType required in _types)
                if (!present.Contains(required)) return Fail(RejectReason.MissingObjectType);

            if (objectCount < _p.MinObjects) return Fail(RejectReason.TooFewObjects);
            if (objectCount > _p.MaxObjects) return Fail(RejectReason.TooManyObjects);

            int expectedExits = hasSplitter ? 2 : 1;
            if (exits.Count != expectedExits) return Fail(RejectReason.ExitCountMismatch);

            // Independent verification: replay the finished board from its start state.
            PuzzleGrid grid = _g.ToPuzzleGrid();
            SimulationResult verified = LaserSimulator.Simulate(grid);
            if (!IsConsistent(verified, exits)) return Fail(RejectReason.Inconsistent);

            return new Puzzle(grid, verified);
        }

        private bool IsConsistent(SimulationResult verified, List<Pos> exits)
        {
            if (!verified.IsValid) return false;
            if (verified.Exits.Count != exits.Count) return false;
            for (int i = 0; i < exits.Count; i++)
                if (verified.Exits[i] != exits[i]) return false;

            // Beam-by-beam: the live trace and the replay must visit the same cells with the same headings.
            IReadOnlyList<Beam> live = _engine.Beams;
            if (verified.Beams.Count != live.Count) return false;
            for (int b = 0; b < live.Count; b++)
            {
                IReadOnlyList<BeamStep> a = live[b].Steps;
                IReadOnlyList<BeamStep> v = verified.Beams[b].Steps;
                if (a.Count != v.Count) return false;
                for (int i = 0; i < a.Count; i++)
                {
                    if (a[i].Position != v[i].Position || a[i].Outgoing != v[i].Outgoing) return false;
                }
            }
            return true;
        }

        private void AddDummyObjects()
        {
            var free = new List<Pos>();
            for (int r = 1; r < _p.Size - 1; r++)
                for (int c = 1; c < _p.Size - 1; c++)
                    if (_open[r, c] && _g.IsInterior(new Pos(r, c)) && _g.Types[r, c] == CellType.Empty) free.Add(new Pos(r, c));

            if (_dummyTypes.Count == 0 || free.Count == 0) return;

            int maxDummies = (int)Math.Floor(Math.Sqrt(free.Count));
            int count = Next(0, maxDummies);

            // Partial Fisher-Yates: the first `count` entries become a uniform random sample.
            for (int i = 0; i < count; i++)
            {
                int j = Next(i, free.Count - 1);
                Pos tmp = free[i];
                free[i] = free[j];
                free[j] = tmp;
            }

            for (int i = 0; i < count; i++)
            {
                Pos p = free[i];
                CellType type = PickType(_dummyTypes);
                // The laser never reaches dummies, so their orientation is simply what the player sees.
                _g.PlaceObject(p, type, RandomOrientation(type), 0);
                _open[p.Row, p.Col] = false;
                _typeCounts[(int)type]++;
            }
        }

        // ------------------------------------------------------------------ helpers

        private GridShape ResolveShape(GridShape requested, int size, int minObjects)
        {
            if (requested == GridShape.Square) return GridShape.Square;
            if (requested != GridShape.RandomNonConvex) return requested;

            IReadOnlyList<GridShape> concrete = GridShapes.ConcreteNonConvexShapes;
            var fitting = new List<GridShape>(concrete.Count);
            for (int i = 0; i < concrete.Count; i++)
            {
                if (GridShapes.CountInteriorCells(concrete[i], size) >= minObjects)
                    fitting.Add(concrete[i]);
            }
            if (fitting.Count == 0) return GridShape.Square;
            return fitting[Next(0, fitting.Count - 1)];
        }

        private Pos RandomEntry()
        {
            if (_resolvedShape == GridShape.Square && _p.Shape == GridShape.Square)
            {
                int side = Next(0, 3);
                int along = Next(1, _p.Size - 2);
                switch (side)
                {
                    case 0: return new Pos(0, along);
                    case 1: return new Pos(_p.Size - 1, along);
                    case 2: return new Pos(along, 0);
                    default: return new Pos(along, _p.Size - 1);
                }
            }

            _scratch.Clear();
            for (int r = 0; r < _p.Size; r++)
            {
                for (int c = 0; c < _p.Size; c++)
                {
                    var pos = new Pos(r, c);
                    if (_g.CanBeEntry(pos)) _scratch.Add(pos);
                }
            }
            return _scratch[Next(0, _scratch.Count - 1)];
        }

        private Orientation RandomOrientation(CellType type)
        {
            Orientation[] options = type.ViableOrientations();
            return options[Next(0, options.Length - 1)];
        }

        /// <summary>Uniform integer in [min, max] inclusive.</summary>
        private int Next(int min, int max)
        {
            return _rng.Next(min, max + 1);
        }

        private Puzzle Fail(RejectReason reason)
        {
            Reason = reason;
            return null;
        }
    }
}
