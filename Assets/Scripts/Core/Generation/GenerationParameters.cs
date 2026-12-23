using System;
using System.Collections.Generic;

namespace LaserTrace.Core
{
    /// <summary>
    /// What a generated puzzle must look like: the same four knobs the original app's grids.json used.
    /// </summary>
    public sealed class GenerationParameters
    {
        public int Size { get; private set; }
        /// <summary>Minimum number of objects on the finished board (path objects plus dummies; a teleporter pair counts 2).</summary>
        public int MinObjects { get; private set; }
        public int MaxObjects { get; private set; }
        /// <summary>
        /// Object types the board may use. Every distinct type listed must appear on the finished board.
        /// Listing a type several times makes it proportionally more likely to be picked.
        /// </summary>
        public IReadOnlyList<CellType> ObjectTypes { get; private set; }
        public GridShape Shape { get; private set; }

        public GenerationParameters(int size, int minObjects, int maxObjects, IEnumerable<CellType> objectTypes, GridShape shape = GridShape.Square)
        {
            if (objectTypes == null) throw new ArgumentNullException("objectTypes");
            if (!Enum.IsDefined(typeof(GridShape), shape))
                throw new ArgumentException("Unknown grid shape: " + shape, "shape");

            var types = new List<CellType>();
            foreach (CellType t in objectTypes)
            {
                if (t == CellType.Empty) continue; // the original silently ignored "empty" entries
                if (!t.IsPlaceableObject())
                    throw new ArgumentException("Cell type " + t + " is not a placeable object", "objectTypes");
                types.Add(t);
            }

            if (size < 3) throw new ArgumentOutOfRangeException("size", size, "Grid size must be at least 3");
            if (shape != GridShape.Square && size < 5)
                throw new ArgumentOutOfRangeException("size", size, "Non-convex grid shapes require size at least 5");
            if (types.Count == 0) throw new ArgumentException("At least one object type is required", "objectTypes");
            if (minObjects < 0) throw new ArgumentOutOfRangeException("minObjects", minObjects, "Must not be negative");
            if (maxObjects < minObjects)
                throw new ArgumentException("maxObjects (" + maxObjects + ") must be >= minObjects (" + minObjects + ")", "maxObjects");

            int interiorCells = GridShapes.CountInteriorCells(shape, size);
            if (minObjects > interiorCells)
                throw new ArgumentException("minObjects (" + minObjects + ") cannot exceed the " + interiorCells + " interior cells", "minObjects");

            Size = size;
            MinObjects = minObjects;
            MaxObjects = maxObjects;
            ObjectTypes = types;
            Shape = shape;
        }

        /// <summary>Convenience for data files that store types as integer codes.</summary>
        public static GenerationParameters FromCodes(int size, int minObjects, int maxObjects, IEnumerable<int> typeCodes, GridShape shape = GridShape.Square)
        {
            if (typeCodes == null) throw new ArgumentNullException("typeCodes");
            var types = new List<CellType>();
            foreach (int code in typeCodes) types.Add((CellType)code);
            return new GenerationParameters(size, minObjects, maxObjects, types, shape);
        }

        public override string ToString()
        {
            string s = "size=" + Size + " objects=[" + MinObjects + "," + MaxObjects + "] types=[" + string.Join(",", ObjectTypes) + "]";
            return Shape == GridShape.Square ? s : s + " shape=" + Shape;
        }
    }

    /// <summary>Tuning knobs for the generator. Defaults match the original C++ constants.</summary>
    public sealed class GeneratorSettings
    {
        /// <summary>Attempts before giving up (the original recursed without any limit).</summary>
        public int MaxAttempts = 20000;
        /// <summary>Longest allowed trace (in cells) before the splitter, otherwise the attempt is discarded.</summary>
        public int MaxPathSteps = 30;
        /// <summary>Longest allowed post-split phase, in rounds of one step per beam.</summary>
        public int MaxSplitRounds = 100;
        /// <summary>Teleporter pairs available per board (indices 0..n-1).</summary>
        public int MaxTeleporterPairs = 4;
        /// <summary>
        /// Probability (0..1) that an object about to be placed is drawn from the requested types that are
        /// not on the board yet, when there are any. Every requested type must end up on the board, so
        /// pure uniform picking wastes most attempts on hard levels. Set to 0 for the original's plain
        /// uniform picking (same rules, many more rejected attempts).
        /// </summary>
        public double MissingTypeBias = 0.5;
    }

    /// <summary>Why a generation attempt was thrown away.</summary>
    public enum RejectReason
    {
        None = 0,
        PathTooLong,
        ReturnedToEntry,
        LaserLooped,
        NoRoomForBranch,
        BranchWithoutObjects,
        SplitRoundLimit,
        NestedSplit,
        MissingObjectType,
        TooFewObjects,
        TooManyObjects,
        ExitCountMismatch,
        /// <summary>The verifier disagreed with the generator. Indicates a generator bug; tests assert this never happens.</summary>
        Inconsistent
    }

    /// <summary>Diagnostics for one generation call.</summary>
    public sealed class GenerationStats
    {
        public int Seed { get; internal set; }
        public int Attempts { get; internal set; }
        private readonly int[] _rejections = new int[Enum.GetValues(typeof(RejectReason)).Length];

        public int RejectionCount(RejectReason reason)
        {
            return _rejections[(int)reason];
        }

        internal void Reject(RejectReason reason)
        {
            _rejections[(int)reason]++;
        }

        public override string ToString()
        {
            var parts = new List<string>();
            foreach (RejectReason r in Enum.GetValues(typeof(RejectReason)))
                if (r != RejectReason.None && _rejections[(int)r] > 0) parts.Add(r + "=" + _rejections[(int)r]);
            return "seed=" + Seed + " attempts=" + Attempts + (parts.Count > 0 ? " rejected{" + string.Join(", ", parts) + "}" : "");
        }
    }

    public sealed class PuzzleGenerationException : Exception
    {
        public GenerationStats Stats { get; private set; }

        public PuzzleGenerationException(string message, GenerationStats stats) : base(message)
        {
            Stats = stats;
        }
    }
}
