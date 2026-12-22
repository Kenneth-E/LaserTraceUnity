using System.Collections.Generic;
using System.Text;

namespace LaserTrace.Core
{
    /// <summary>Outcome of running the laser through a finished board.</summary>
    public sealed class SimulationResult
    {
        private readonly List<Beam> _beams;
        private readonly List<Beam> _leaves = new List<Beam>();
        private readonly List<Pos> _exits = new List<Pos>();

        public IReadOnlyList<Beam> Beams { get { return _beams; } }
        /// <summary>Beams that did not split, in creation order (primary before secondary).</summary>
        public IReadOnlyList<Beam> LeafBeams { get { return _leaves; } }
        /// <summary>Distinct edge cells the laser leaves through, in leaf-beam order.</summary>
        public IReadOnlyList<Pos> Exits { get { return _exits; } }
        /// <summary>Net clockwise quarter turns applied by rotator buttons over the whole run.</summary>
        public int Rotations { get; private set; }
        public bool HasSplit { get; private set; }
        /// <summary>False when a beam looped, bounced back out of the entry, or hit a used splitter.</summary>
        public bool IsValid { get; private set; }
        /// <summary>Human-readable reason when <see cref="IsValid"/> is false (else null).</summary>
        public string Failure { get; private set; }

        private SimulationResult(List<Beam> beams)
        {
            _beams = beams;
        }

        internal static SimulationResult From(IReadOnlyList<Beam> beams, int rotations)
        {
            var result = new SimulationResult(new List<Beam>(beams));
            result.Rotations = rotations;
            result.IsValid = true;

            for (int i = 0; i < beams.Count; i++)
            {
                Beam b = beams[i];
                if (b.End == BeamEnd.Split)
                {
                    result.HasSplit = true;
                    continue;
                }

                result._leaves.Add(b);
                switch (b.End)
                {
                    case BeamEnd.ReachedEdge:
                        if (!result._exits.Contains(b.Position)) result._exits.Add(b.Position);
                        break;
                    case BeamEnd.ReturnedToEntry:
                        result.Fail("Beam " + b.Id + " returned to the entry cell");
                        break;
                    case BeamEnd.SplitterReused:
                        result.Fail("Beam " + b.Id + " hit a splitter that had already split");
                        break;
                    case BeamEnd.StepLimit:
                        result.Fail("Beam " + b.Id + " exceeded the step limit (looping?)");
                        break;
                    default:
                        result.Fail("Beam " + b.Id + " did not finish");
                        break;
                }
            }
            return result;
        }

        private void Fail(string message)
        {
            if (IsValid) Failure = message;
            IsValid = false;
        }

        /// <summary>
        /// Steps from the entry cell to the end of <paramref name="leaf"/>, including the shared
        /// pre-split trace of its ancestors (the splitter appears once, as the last shared step).
        /// </summary>
        public List<BeamStep> GetFullPath(Beam leaf)
        {
            var chain = new List<Beam>();
            Beam current = leaf;
            while (current != null)
            {
                chain.Add(current);
                current = current.ParentId >= 0 ? _beams[current.ParentId] : null;
            }

            var path = new List<BeamStep>();
            for (int i = chain.Count - 1; i >= 0; i--)
                path.AddRange(chain[i].Steps);
            return path;
        }

        /// <summary>Visited positions for each leaf beam (entry to exit), one list per leaf.</summary>
        public List<List<Pos>> GetFullPositionPaths()
        {
            var paths = new List<List<Pos>>();
            for (int i = 0; i < _leaves.Count; i++)
            {
                var positions = new List<Pos>();
                foreach (BeamStep step in GetFullPath(_leaves[i])) positions.Add(step.Position);
                paths.Add(positions);
            }
            return paths;
        }

        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append(IsValid ? "valid" : "INVALID(" + Failure + ")");
            sb.Append(" exits=[");
            for (int i = 0; i < _exits.Count; i++)
            {
                if (i > 0) sb.Append(' ');
                sb.Append(_exits[i]);
            }
            sb.Append("] beams=").Append(_beams.Count).Append(" rotations=").Append(Rotations);
            return sb.ToString();
        }
    }
}
