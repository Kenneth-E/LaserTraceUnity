using System;
using System.Collections.Generic;

namespace LaserTrace.Core
{
    /// <summary>
    /// Board silhouette used during procedural puzzle generation.
    /// Non-convex shapes carve <see cref="CellType.Void"/> cutouts so the playable board forms
    /// crosses, L/T/U/H corridors, notched rooms, or central courtyard rings.
    /// </summary>
    public enum GridShape
    {
        Square = 0,
        Cross = 1,
        LShape = 2,
        TShape = 3,
        UShape = 4,
        HShape = 5,
        Notch = 6,
        Ring = 7,
        RandomNonConvex = 8
    }

    /// <summary>Void-mask builders, interior cell counting, and name parsing for <see cref="GridShape"/>.</summary>
    public static class GridShapes
    {
        private static readonly GridShape[] ConcreteNonConvex =
        {
            GridShape.Cross,
            GridShape.LShape,
            GridShape.TShape,
            GridShape.UShape,
            GridShape.HShape,
            GridShape.Notch,
            GridShape.Ring
        };

        /// <summary>All concrete non-convex shapes (excludes <see cref="GridShape.Square"/> and <see cref="GridShape.RandomNonConvex"/>).</summary>
        public static IReadOnlyList<GridShape> ConcreteNonConvexShapes
        {
            get { return ConcreteNonConvex; }
        }

        /// <summary>
        /// Builds the <c>size x size</c> boolean mask of <see cref="CellType.Void"/> cells for a concrete <paramref name="shape"/>,
        /// rotated clockwise by <paramref name="quarterTurns"/> (90 degrees per turn).
        /// </summary>
        public static bool[,] BuildVoidMask(this GridShape shape, int size, int quarterTurns = 0)
        {
            if (size < 3) throw new ArgumentOutOfRangeException("size", size, "Grid size must be at least 3");
            if (!Enum.IsDefined(typeof(GridShape), shape)) throw new ArgumentException("Unknown grid shape: " + shape, "shape");
            if (shape == GridShape.RandomNonConvex)
                throw new ArgumentException("RandomNonConvex must be resolved to a concrete GridShape before building a void mask", "shape");
            if (shape != GridShape.Square && size < 5)
                throw new ArgumentOutOfRangeException("size", size, "Non-convex grid shapes require size at least 5");

            bool[,] mask = BuildCanonicalMask(shape, size);
            int turns = ((quarterTurns % 4) + 4) % 4;
            if (turns == 0) return mask;
            return RotateMaskClockwise(mask, size, turns);
        }

        /// <summary>
        /// Number of <see cref="PuzzleGrid.IsInterior"/> cells for <paramref name="shape"/> at <paramref name="size"/>.
        /// For <see cref="GridShape.RandomNonConvex"/>, returns the maximum interior count across concrete non-convex shapes
        /// (since <see cref="GenerationAttempt"/> selects among concrete shapes that fit <c>MinObjects</c>).
        /// </summary>
        public static int CountInteriorCells(this GridShape shape, int size)
        {
            if (size < 3) throw new ArgumentOutOfRangeException("size", size, "Grid size must be at least 3");
            if (!Enum.IsDefined(typeof(GridShape), shape)) throw new ArgumentException("Unknown grid shape: " + shape, "shape");
            if (shape == GridShape.Square) return (size - 2) * (size - 2);
            if (size < 5) throw new ArgumentOutOfRangeException("size", size, "Non-convex grid shapes require size at least 5");

            if (shape == GridShape.RandomNonConvex)
            {
                int max = 0;
                for (int i = 0; i < ConcreteNonConvex.Length; i++)
                {
                    int count = CountMaskInterior(BuildCanonicalMask(ConcreteNonConvex[i], size), size);
                    if (count > max) max = count;
                }
                return max;
            }

            return CountMaskInterior(BuildCanonicalMask(shape, size), size);
        }

        /// <summary>Case-insensitive parser supporting short aliases ("l", "t", "u", "h", "donut", "nonconvex", etc.).</summary>
        public static bool TryParse(string name, out GridShape shape)
        {
            shape = GridShape.Square;
            if (string.IsNullOrWhiteSpace(name)) return false;

            string key = name.Trim().Replace("-", "").Replace("_", "").Replace(" ", "").ToLowerInvariant();
            switch (key)
            {
                case "square":
                    shape = GridShape.Square;
                    return true;
                case "cross":
                case "plus":
                    shape = GridShape.Cross;
                    return true;
                case "l":
                case "lshape":
                    shape = GridShape.LShape;
                    return true;
                case "t":
                case "tshape":
                    shape = GridShape.TShape;
                    return true;
                case "u":
                case "ushape":
                    shape = GridShape.UShape;
                    return true;
                case "h":
                case "hshape":
                    shape = GridShape.HShape;
                    return true;
                case "notch":
                case "stepped":
                    shape = GridShape.Notch;
                    return true;
                case "ring":
                case "donut":
                    shape = GridShape.Ring;
                    return true;
                case "nonconvex":
                case "randomnonconvex":
                    shape = GridShape.RandomNonConvex;
                    return true;
                default:
                    return false;
            }
        }

        public static GridShape Parse(string name)
        {
            GridShape shape;
            if (!TryParse(name, out shape))
                throw new FormatException("Unknown grid shape \"" + name + "\"");
            return shape;
        }

        private static int CountMaskInterior(bool[,] mask, int size)
        {
            int count = 0;
            for (int r = 1; r < size - 1; r++)
            {
                for (int c = 1; c < size - 1; c++)
                {
                    if (!mask[r, c] && !mask[r - 1, c] && !mask[r + 1, c] && !mask[r, c - 1] && !mask[r, c + 1])
                        count++;
                }
            }
            return count;
        }

        private static bool[,] RotateMaskClockwise(bool[,] mask, int size, int turns)
        {
            var rotated = new bool[size, size];
            for (int r = 0; r < size; r++)
            {
                for (int c = 0; c < size; c++)
                {
                    if (!mask[r, c]) continue;
                    switch (turns)
                    {
                        case 1:
                            rotated[c, size - 1 - r] = true;
                            break;
                        case 2:
                            rotated[size - 1 - r, size - 1 - c] = true;
                            break;
                        case 3:
                            rotated[size - 1 - c, r] = true;
                            break;
                        default:
                            rotated[r, c] = true;
                            break;
                    }
                }
            }
            return rotated;
        }

        private static bool[,] BuildCanonicalMask(GridShape shape, int size)
        {
            var mask = new bool[size, size];
            switch (shape)
            {
                case GridShape.Square:
                    return mask;

                case GridShape.Cross:
                {
                    if (size <= 6)
                    {
                        CutCornerTriominoTopLeft(mask);
                        CutCornerTriominoTopRight(mask, size);
                        CutCornerTriominoBottomLeft(mask, size);
                        CutCornerTriominoBottomRight(mask, size);
                    }
                    else
                    {
                        int k = size >= 10 ? 3 : 2;
                        FillRect(mask, 0, k, 0, k);
                        FillRect(mask, 0, k, size - k, size);
                        FillRect(mask, size - k, size, 0, k);
                        FillRect(mask, size - k, size, size - k, size);
                    }
                    return mask;
                }

                case GridShape.LShape:
                {
                    int cut = size / 2;
                    FillRect(mask, 0, cut, size - cut, size);
                    return mask;
                }

                case GridShape.TShape:
                {
                    if (size == 5)
                    {
                        CutCornerTriominoBottomLeft(mask, size);
                        CutCornerTriominoBottomRight(mask, size);
                    }
                    else if (size == 6)
                    {
                        CutCornerTriominoBottomLeft(mask, size);
                        CutCornerTriominoBottomRight(mask, size);
                        mask[3, 0] = true;
                        mask[3, size - 1] = true;
                    }
                    else
                    {
                        int barHeight = size / 2;
                        int cutCols = size >= 10 ? 3 : 2;
                        FillRect(mask, barHeight, size, 0, cutCols);
                        FillRect(mask, barHeight, size, size - cutCols, size);
                    }
                    return mask;
                }

                case GridShape.UShape:
                {
                    if (size <= 6)
                    {
                        FillRect(mask, 0, 1, 2, size - 2);
                    }
                    else
                    {
                        int left = 3;
                        int depth = size / 2;
                        FillRect(mask, 0, depth, left, size - left);
                    }
                    return mask;
                }

                case GridShape.HShape:
                {
                    if (size <= 6)
                    {
                        FillRect(mask, 0, 1, 2, size - 2);
                        FillRect(mask, size - 1, size, 2, size - 2);
                    }
                    else
                    {
                        int left = 3;
                        int depth = (size - 3) / 2;
                        FillRect(mask, 0, depth, left, size - left);
                        FillRect(mask, size - depth, size, left, size - left);
                    }
                    return mask;
                }

                case GridShape.Notch:
                {
                    if (size == 5)
                    {
                        CutCornerTriominoTopRight(mask, size);
                    }
                    else
                    {
                        int h = Math.Max(2, size / 3);
                        int w = Math.Min(size - 3, h + (size >= 7 ? 2 : 1));
                        FillRect(mask, 0, h, size - w, size);
                    }
                    return mask;
                }

                case GridShape.Ring:
                {
                    if (size == 5)
                    {
                        CutCornerTriominoTopRight(mask, size);
                        CutCornerTriominoBottomLeft(mask, size);
                    }
                    else if (size == 6)
                    {
                        FillRect(mask, 0, 2, 0, 2);
                        FillRect(mask, 4, 6, 4, 6);
                    }
                    else
                    {
                        int margin = size >= 11 ? 4 : 3;
                        FillRect(mask, margin, size - margin, margin, size - margin);
                    }
                    return mask;
                }

                default:
                    return mask;
            }
        }

        private static void FillRect(bool[,] mask, int r0, int r1, int c0, int c1)
        {
            for (int r = r0; r < r1; r++)
                for (int c = c0; c < c1; c++)
                    mask[r, c] = true;
        }

        private static void CutCornerTriominoTopLeft(bool[,] mask)
        {
            mask[0, 0] = true;
            mask[0, 1] = true;
            mask[1, 0] = true;
        }

        private static void CutCornerTriominoTopRight(bool[,] mask, int size)
        {
            mask[0, size - 1] = true;
            mask[0, size - 2] = true;
            mask[1, size - 1] = true;
        }

        private static void CutCornerTriominoBottomLeft(bool[,] mask, int size)
        {
            mask[size - 1, 0] = true;
            mask[size - 1, 1] = true;
            mask[size - 2, 0] = true;
        }

        private static void CutCornerTriominoBottomRight(bool[,] mask, int size)
        {
            mask[size - 1, size - 1] = true;
            mask[size - 1, size - 2] = true;
            mask[size - 2, size - 1] = true;
        }
    }
}
