using System;
using System.Collections.Generic;
using LaserTrace.Core;
using NUnit.Framework;

namespace LaserTrace.Tests
{
    /// <summary>
    /// Checks the redirect tables against independent geometry (mirror reflection formulas), not against
    /// a copy of the tables themselves.
    /// </summary>
    public class DirectionMapsTests
    {
        private static readonly Direction[] AllDirections = { Direction.Up, Direction.Down, Direction.Left, Direction.Right };

        /// <summary>Reflection off a "/" mirror: (dr, dc) -> (-dc, -dr).</summary>
        private static Direction ReflectSlash(Direction d)
        {
            return FromDelta(-d.ColDelta(), -d.RowDelta());
        }

        /// <summary>Reflection off a "\" mirror: (dr, dc) -> (dc, dr).</summary>
        private static Direction ReflectBackslash(Direction d)
        {
            return FromDelta(d.ColDelta(), d.RowDelta());
        }

        private static Direction FromDelta(int dr, int dc)
        {
            if (dr == -1 && dc == 0) return Direction.Up;
            if (dr == 1 && dc == 0) return Direction.Down;
            if (dr == 0 && dc == -1) return Direction.Left;
            if (dr == 0 && dc == 1) return Direction.Right;
            throw new ArgumentException("Not a unit step: " + dr + "," + dc);
        }

        [Test]
        public void ReflectionHelpers_MatchIntuition()
        {
            // Moving up into "/" bounces right; moving right into "/" bounces up.
            Assert.AreEqual(Direction.Right, ReflectSlash(Direction.Up));
            Assert.AreEqual(Direction.Up, ReflectSlash(Direction.Right));
            // Moving down into "\" bounces right; moving left into "\" bounces up.
            Assert.AreEqual(Direction.Right, ReflectBackslash(Direction.Down));
            Assert.AreEqual(Direction.Up, ReflectBackslash(Direction.Left));
        }

        [TestCase(CellType.Bumper)]
        [TestCase(CellType.ActivatedBumper)]
        public void Bumper_ReflectsLikeAMirror(CellType type)
        {
            foreach (Direction d in AllDirections)
            {
                Assert.AreEqual(ReflectSlash(d), DirectionMaps.Resolve(type, Orientation.UpRight, d), type + " UpRight from " + d);
                Assert.AreEqual(ReflectSlash(d), DirectionMaps.Resolve(type, Orientation.DownLeft, d), type + " DownLeft from " + d);
                Assert.AreEqual(ReflectBackslash(d), DirectionMaps.Resolve(type, Orientation.DownRight, d), type + " DownRight from " + d);
                Assert.AreEqual(ReflectBackslash(d), DirectionMaps.Resolve(type, Orientation.UpLeft, d), type + " UpLeft from " + d);
            }
        }

        [Test]
        public void Tunnel_PassesAlongAxisAndBouncesFromTheSide()
        {
            foreach (Direction d in AllDirections)
            {
                bool horizontalTravel = !d.IsVertical();
                Assert.AreEqual(horizontalTravel ? d : d.Opposite(), DirectionMaps.Resolve(CellType.Tunnel, Orientation.Horizontal, d), "Horizontal tunnel, from " + d);
                Assert.AreEqual(horizontalTravel ? d.Opposite() : d, DirectionMaps.Resolve(CellType.Tunnel, Orientation.Vertical, d), "Vertical tunnel, from " + d);
            }
        }

        [Test]
        public void Wall_ReversesTheLaser()
        {
            foreach (Direction d in AllDirections)
                Assert.AreEqual(d.Opposite(), DirectionMaps.Resolve(CellType.Wall, Orientation.None, d));
        }

        [TestCase(CellType.Empty)]
        [TestCase(CellType.InBallPath)]
        [TestCase(CellType.Teleporter)]
        [TestCase(CellType.RotatorButton)]
        [TestCase(CellType.CounterRotatorButton)]
        public void NeutralCells_LetTheLaserPass(CellType type)
        {
            foreach (Direction d in AllDirections)
                Assert.AreEqual(d, DirectionMaps.Resolve(type, Orientation.None, d));
        }

        // Corner-style objects: the right angle sits in a corner; the hypotenuse is a diagonal mirror.
        private static bool HypotenuseIsSlash(Orientation corner)
        {
            return corner == Orientation.TopLeft || corner == Orientation.BottomRight;
        }

        /// <summary>True when a beam travelling in <paramref name="d"/> is heading toward the right-angle corner (and so hits the hypotenuse).</summary>
        private static bool HitsHypotenuse(Orientation corner, Direction d)
        {
            bool top = corner == Orientation.TopLeft || corner == Orientation.TopRight;
            bool left = corner == Orientation.TopLeft || corner == Orientation.BottomLeft;
            return d == (top ? Direction.Up : Direction.Down) || d == (left ? Direction.Left : Direction.Right);
        }

        private static readonly Orientation[] Corners =
        {
            Orientation.TopLeft, Orientation.TopRight, Orientation.BottomLeft, Orientation.BottomRight
        };

        [Test]
        public void DirectionalBumper_DeflectsOffTheDiagonalAndPassesElsewhere()
        {
            foreach (Orientation corner in Corners)
            {
                foreach (Direction d in AllDirections)
                {
                    Direction expected = HitsHypotenuse(corner, d)
                        ? (HypotenuseIsSlash(corner) ? ReflectSlash(d) : ReflectBackslash(d))
                        : d;
                    Assert.AreEqual(expected, DirectionMaps.Resolve(CellType.DirectionalBumper, corner, d), "Directional " + corner + " from " + d);
                }
            }
        }

        [Test]
        public void TriangleBumper_DeflectsOffTheDiagonalAndBouncesOffTheFlatSides()
        {
            foreach (Orientation corner in Corners)
            {
                foreach (Direction d in AllDirections)
                {
                    Direction expected = HitsHypotenuse(corner, d)
                        ? (HypotenuseIsSlash(corner) ? ReflectSlash(d) : ReflectBackslash(d))
                        : d.Opposite();
                    Assert.AreEqual(expected, DirectionMaps.Resolve(CellType.TriangleBumper, corner, d), "Triangle " + corner + " from " + d);
                }
            }
        }

        [Test]
        public void Resolve_IsEquivariantUnderRotation()
        {
            // Rotating an object 90 degrees clockwise and the incoming beam 90 degrees clockwise
            // must rotate the outgoing beam 90 degrees clockwise too.
            var cases = new List<KeyValuePair<CellType, Orientation>>();
            foreach (Orientation o in new[] { Orientation.UpRight, Orientation.DownRight, Orientation.UpLeft, Orientation.DownLeft })
            {
                cases.Add(new KeyValuePair<CellType, Orientation>(CellType.Bumper, o));
                cases.Add(new KeyValuePair<CellType, Orientation>(CellType.ActivatedBumper, o));
            }
            foreach (Orientation o in new[] { Orientation.Horizontal, Orientation.Vertical })
                cases.Add(new KeyValuePair<CellType, Orientation>(CellType.Tunnel, o));
            foreach (Orientation o in Corners)
            {
                cases.Add(new KeyValuePair<CellType, Orientation>(CellType.DirectionalBumper, o));
                cases.Add(new KeyValuePair<CellType, Orientation>(CellType.TriangleBumper, o));
            }

            foreach (KeyValuePair<CellType, Orientation> c in cases)
            {
                foreach (Direction d in AllDirections)
                {
                    Direction before = DirectionMaps.Resolve(c.Key, c.Value, d);
                    Direction after = DirectionMaps.Resolve(c.Key, c.Value.RotateClockwise(), d.RotateClockwise());
                    Assert.AreEqual(before.RotateClockwise(), after, c.Key + " " + c.Value + " from " + d);
                }
            }
        }

        [Test]
        public void TryResolve_ReportsMissingEntries_AndResolveFallsBackToPassThrough()
        {
            Direction outgoing;
            Assert.IsFalse(DirectionMaps.TryResolve(CellType.TriangleBumper, Orientation.None, Direction.Up, out outgoing));
            Assert.AreEqual(Direction.Up, outgoing);
            Assert.AreEqual(Direction.Left, DirectionMaps.Resolve(CellType.TriangleBumper, Orientation.None, Direction.Left));
            Assert.IsFalse(DirectionMaps.TryResolve(CellType.Bumper, Orientation.UpRight, Direction.None, out outgoing));
            Assert.IsTrue(DirectionMaps.TryResolve(CellType.Bumper, Orientation.UpRight, Direction.Up, out outgoing));
        }

        [Test]
        public void SplitDirections_ArePerpendicularToTheIncomingBeam()
        {
            Direction primary, secondary;
            foreach (Direction d in AllDirections)
            {
                DirectionMaps.SplitDirections(d, out primary, out secondary);
                Assert.AreNotEqual(primary, secondary);
                Assert.AreNotEqual(d.IsVertical(), primary.IsVertical(), "primary should be perpendicular for " + d);
                Assert.AreEqual(primary.Opposite(), secondary);
            }

            DirectionMaps.SplitDirections(Direction.Down, out primary, out secondary);
            Assert.AreEqual(Direction.Left, primary);
            Assert.AreEqual(Direction.Right, secondary);
            DirectionMaps.SplitDirections(Direction.Right, out primary, out secondary);
            Assert.AreEqual(Direction.Up, primary);
            Assert.AreEqual(Direction.Down, secondary);

            Assert.Throws<ArgumentException>(() => DirectionMaps.SplitDirections(Direction.None, out primary, out secondary));
        }

        [Test]
        public void EveryViableOrientation_HasACompleteMapping()
        {
            foreach (CellType type in new[] { CellType.Bumper, CellType.ActivatedBumper, CellType.Tunnel, CellType.DirectionalBumper, CellType.TriangleBumper })
            {
                foreach (Orientation o in type.ViableOrientations())
                {
                    Assert.AreNotEqual(Orientation.None, o, type + " must not generate an orientation-less object");
                    foreach (Direction d in AllDirections)
                    {
                        Direction outgoing;
                        Assert.IsTrue(DirectionMaps.TryResolve(type, o, d, out outgoing), type + " " + o + " has no entry for " + d);
                    }
                }
            }
        }
    }
}
