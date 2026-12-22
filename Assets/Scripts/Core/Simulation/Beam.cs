using System.Collections.Generic;

namespace LaserTrace.Core
{
    /// <summary>Something notable that happened when a beam entered a cell.</summary>
    public enum StepEvent
    {
        None = 0,
        Entry,
        ReachedEdge,
        ActivatedBumperPassed,
        TeleportDeparture,
        TeleportArrival,
        RotatorTriggered,
        CounterRotatorTriggered,
        Split
    }

    /// <summary>Why a beam stopped (or <see cref="Running"/> if it has not).</summary>
    public enum BeamEnd
    {
        Running = 0,
        ReachedEdge,
        /// <summary>The beam travelled back out through the entry cell (invalid puzzle).</summary>
        ReturnedToEntry,
        /// <summary>The beam hit a splitter and was replaced by two child beams.</summary>
        Split,
        /// <summary>The beam hit a splitter that had already split (invalid puzzle).</summary>
        SplitterReused,
        /// <summary>The beam ran for too many steps, i.e. it is looping (invalid puzzle).</summary>
        StepLimit
    }

    /// <summary>One cell visited by a beam.</summary>
    public readonly struct BeamStep
    {
        public readonly Pos Position;
        /// <summary>Direction of travel when the beam entered the cell.</summary>
        public readonly Direction Incoming;
        /// <summary>Direction of travel after the cell's effect (None when the beam ended or split here).</summary>
        public readonly Direction Outgoing;
        public readonly CellType CellType;
        /// <summary>The cell's orientation as the beam arrived (already includes earlier rotator hits).</summary>
        public readonly Orientation Orientation;
        /// <summary>Net clockwise quarter turns the rotators had applied (across all beams) before this step; counter-clockwise rotators subtract.</summary>
        public readonly int RotationsBefore;
        public readonly StepEvent Event;

        public BeamStep(Pos position, Direction incoming, Direction outgoing, CellType cellType,
            Orientation orientation, int rotationsBefore, StepEvent stepEvent)
        {
            Position = position;
            Incoming = incoming;
            Outgoing = outgoing;
            CellType = cellType;
            Orientation = orientation;
            RotationsBefore = rotationsBefore;
            Event = stepEvent;
        }

        public override string ToString()
        {
            return Position + " " + CellType + " " + Incoming + "->" + Outgoing + (Event != StepEvent.None ? " [" + Event + "]" : "");
        }
    }

    /// <summary>A laser beam: one straight-ish trace from its origin to where it ends.</summary>
    public sealed class Beam
    {
        private readonly List<BeamStep> _steps = new List<BeamStep>();

        public int Id { get; private set; }
        /// <summary>Id of the beam that split to create this one, or -1 for the original beam.</summary>
        public int ParentId { get; private set; }
        public IReadOnlyList<BeamStep> Steps { get { return _steps; } }
        public BeamEnd End { get; internal set; }
        public Pos Position { get; internal set; }
        public Direction Direction { get; internal set; }
        /// <summary>How many objects (anything but empty cells) this beam interacted with.</summary>
        public int ObjectHits { get; internal set; }

        public bool IsRunning { get { return End == BeamEnd.Running; } }
        /// <summary>True when the beam did not split (so it carries an exit or a failure).</summary>
        public bool IsLeaf { get { return End != BeamEnd.Split; } }

        internal Beam(int id, int parentId, Pos position, Direction direction)
        {
            Id = id;
            ParentId = parentId;
            Position = position;
            Direction = direction;
            End = BeamEnd.Running;
        }

        internal void AddStep(BeamStep step)
        {
            _steps.Add(step);
        }

        public override string ToString()
        {
            return "Beam#" + Id + " " + End + " at " + Position + " steps=" + _steps.Count;
        }
    }

    /// <summary>What a single engine step did (used by the generator to decide what to place next).</summary>
    public enum StepKind
    {
        /// <summary>Moved onto an empty cell.</summary>
        Moved,
        /// <summary>Interacted with an object (not a splitter).</summary>
        HitObject,
        /// <summary>Hit a splitter; two child beams now exist.</summary>
        Split,
        /// <summary>The beam stopped; see <see cref="Beam.End"/>.</summary>
        Ended
    }

    public readonly struct StepOutcome
    {
        public readonly StepKind Kind;
        /// <summary>The cell the beam entered (before any teleport jump).</summary>
        public readonly Pos Entered;
        /// <summary>Where the beam is now (the teleporter partner after a jump).</summary>
        public readonly Pos Position;
        /// <summary>Direction of travel after the step.</summary>
        public readonly Direction Direction;
        /// <summary>Type of the cell that was entered.</summary>
        public readonly CellType CellType;

        public StepOutcome(StepKind kind, Pos entered, Pos position, Direction direction, CellType cellType)
        {
            Kind = kind;
            Entered = entered;
            Position = position;
            Direction = direction;
            CellType = cellType;
        }
    }
}
