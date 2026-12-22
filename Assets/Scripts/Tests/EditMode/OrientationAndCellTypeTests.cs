using System;
using System.Collections.Generic;
using LaserTrace.Core;
using NUnit.Framework;

namespace LaserTrace.Tests
{
    public class OrientationAndCellTypeTests
    {
        private static IEnumerable<Orientation> AllOrientations()
        {
            foreach (Orientation o in Enum.GetValues(typeof(Orientation))) yield return o;
        }

        [Test]
        public void RotateClockwise_And_CounterClockwise_AreInverses()
        {
            foreach (Orientation o in AllOrientations())
            {
                Assert.AreEqual(Normalize(o), Normalize(o.RotateClockwise().RotateCounterClockwise()), o + " cw then ccw");
                Assert.AreEqual(Normalize(o), Normalize(o.RotateCounterClockwise().RotateClockwise()), o + " ccw then cw");
            }
        }

        // UpLeft/DownLeft are visual aliases of DownRight/UpRight: rotation collapses them onto the 2-state toggle.
        private static Orientation Normalize(Orientation o)
        {
            if (o == Orientation.UpLeft) return Orientation.DownRight;
            if (o == Orientation.DownLeft) return Orientation.UpRight;
            return o;
        }

        [Test]
        public void FourClockwiseTurns_ReturnEveryOrientation()
        {
            foreach (Orientation o in AllOrientations())
                Assert.AreEqual(Normalize(o), Normalize(o.RotateClockwise(4)), o.ToString());
        }

        [Test]
        public void NegativeQuarterTurns_RotateTheOtherWay()
        {
            foreach (Orientation o in AllOrientations())
            {
                Assert.AreEqual(Normalize(o.RotateCounterClockwise()), Normalize(o.RotateClockwise(-1)), o + " cw(-1)");
                Assert.AreEqual(Normalize(o.RotateClockwise()), Normalize(o.RotateCounterClockwise(-1)), o + " ccw(-1)");
                Assert.AreEqual(Normalize(o), Normalize(o.RotateClockwise(3).RotateClockwise(-3)), o + " cw(3) cw(-3)");
            }
            Assert.AreEqual(Orientation.TopLeft, Orientation.TopRight.RotateClockwise(-1));
            Assert.AreEqual(Orientation.BottomRight, Orientation.TopRight.RotateCounterClockwise(-1));
        }

        [Test]
        public void CornerOrientations_RotateClockwiseAroundTheSquare()
        {
            Assert.AreEqual(Orientation.BottomRight, Orientation.TopRight.RotateClockwise());
            Assert.AreEqual(Orientation.BottomLeft, Orientation.BottomRight.RotateClockwise());
            Assert.AreEqual(Orientation.TopLeft, Orientation.BottomLeft.RotateClockwise());
            Assert.AreEqual(Orientation.TopRight, Orientation.TopLeft.RotateClockwise());
        }

        [Test]
        public void Tunnel_And_Bumper_ToggleOnEachQuarterTurn()
        {
            Assert.AreEqual(Orientation.Vertical, Orientation.Horizontal.RotateClockwise());
            Assert.AreEqual(Orientation.Horizontal, Orientation.Vertical.RotateClockwise());
            Assert.AreEqual(Orientation.DownRight, Orientation.UpRight.RotateClockwise());
            Assert.AreEqual(Orientation.UpRight, Orientation.DownRight.RotateClockwise());
        }

        [Test]
        public void Splitter_RotatesClockwise()
        {
            Assert.AreEqual(Orientation.SplitterRight, Orientation.SplitterUp.RotateClockwise());
            Assert.AreEqual(Orientation.SplitterDown, Orientation.SplitterRight.RotateClockwise());
            Assert.AreEqual(Orientation.SplitterLeft, Orientation.SplitterDown.RotateClockwise());
            Assert.AreEqual(Orientation.SplitterUp, Orientation.SplitterLeft.RotateClockwise());
        }

        [Test]
        public void None_NeverRotates()
        {
            Assert.AreEqual(Orientation.None, Orientation.None.RotateClockwise());
            Assert.AreEqual(Orientation.None, Orientation.None.RotateCounterClockwise(3));
        }

        [Test]
        public void SplitterFacing_NamesTheSideTheBeamComesFrom()
        {
            Assert.AreEqual(Orientation.SplitterUp, OrientationExtensions.SplitterFacing(Direction.Down));
            Assert.AreEqual(Orientation.SplitterDown, OrientationExtensions.SplitterFacing(Direction.Up));
            Assert.AreEqual(Orientation.SplitterLeft, OrientationExtensions.SplitterFacing(Direction.Right));
            Assert.AreEqual(Orientation.SplitterRight, OrientationExtensions.SplitterFacing(Direction.Left));
        }

        [Test]
        public void Direction_RotationAndOpposites()
        {
            Assert.AreEqual(Direction.Right, Direction.Up.RotateClockwise());
            Assert.AreEqual(Direction.Down, Direction.Right.RotateClockwise());
            Assert.AreEqual(Direction.Left, Direction.Down.RotateClockwise());
            Assert.AreEqual(Direction.Up, Direction.Left.RotateClockwise());
            foreach (Direction d in new[] { Direction.Up, Direction.Down, Direction.Left, Direction.Right })
            {
                Assert.AreEqual(d, d.RotateClockwise().RotateCounterClockwise());
                Assert.AreEqual(d, d.Opposite().Opposite());
                Assert.AreEqual(d.RotateClockwise().RotateClockwise(), d.Opposite());
            }
            Assert.AreEqual(Direction.None, Direction.None.Opposite());
            Assert.AreEqual(Direction.None, Direction.None.RotateClockwise());
        }

        [Test]
        public void Pos_StepsRowsDownAndColumnsRight()
        {
            var p = new Pos(2, 3);
            Assert.AreEqual(new Pos(1, 3), p.Step(Direction.Up));
            Assert.AreEqual(new Pos(3, 3), p.Step(Direction.Down));
            Assert.AreEqual(new Pos(2, 2), p.Step(Direction.Left));
            Assert.AreEqual(new Pos(2, 4), p.Step(Direction.Right));
            Assert.AreEqual(p, p.Step(Direction.None));
            Assert.IsFalse(Pos.Invalid.IsValid);
            Assert.IsTrue(p == new Pos(2, 3));
            Assert.IsTrue(p != new Pos(3, 2));
            Assert.AreEqual(new Pos(2, 3).GetHashCode(), p.GetHashCode());
        }

        [Test]
        public void CellType_Codes_MatchTheLevelFileFormat()
        {
            // These integers are stored in grids.json and by the original app; they must never change.
            Assert.AreEqual(0, (int)CellType.Empty);
            Assert.AreEqual(1, (int)CellType.Entry);
            Assert.AreEqual(2, (int)CellType.Exit);
            Assert.AreEqual(3, (int)CellType.InBallPath);
            Assert.AreEqual(4, (int)CellType.Bumper);
            Assert.AreEqual(5, (int)CellType.Tunnel);
            Assert.AreEqual(6, (int)CellType.Teleporter);
            Assert.AreEqual(7, (int)CellType.ActivatedBumper);
            Assert.AreEqual(8, (int)CellType.DirectionalBumper);
            Assert.AreEqual(9, (int)CellType.RotatorButton);
            Assert.AreEqual(10, (int)CellType.Splitter);
            Assert.AreEqual(11, (int)CellType.Wall);
            Assert.AreEqual(12, (int)CellType.TriangleBumper);
            Assert.AreEqual(13, (int)CellType.CounterRotatorButton);

            Assert.AreEqual(-1, (int)Orientation.None);
            Assert.AreEqual(0, (int)Orientation.DownRight);
            Assert.AreEqual(1, (int)Orientation.UpRight);
            Assert.AreEqual(2, (int)Orientation.Vertical);
            Assert.AreEqual(3, (int)Orientation.Horizontal);
            Assert.AreEqual(4, (int)Orientation.TopRight);
            Assert.AreEqual(5, (int)Orientation.TopLeft);
            Assert.AreEqual(6, (int)Orientation.BottomRight);
            Assert.AreEqual(7, (int)Orientation.BottomLeft);
            Assert.AreEqual(10, (int)Orientation.SplitterUp);
            Assert.AreEqual(13, (int)Orientation.SplitterLeft);
        }

        [Test]
        public void CellType_Classification()
        {
            var placeable = new HashSet<CellType>
            {
                CellType.Bumper, CellType.Tunnel, CellType.Teleporter, CellType.ActivatedBumper,
                CellType.DirectionalBumper, CellType.RotatorButton, CellType.CounterRotatorButton, CellType.Splitter, CellType.Wall,
                CellType.TriangleBumper
            };
            var rotatable = new HashSet<CellType>
            {
                CellType.Bumper, CellType.Tunnel, CellType.ActivatedBumper, CellType.DirectionalBumper,
                CellType.TriangleBumper, CellType.Splitter
            };
            foreach (CellType t in Enum.GetValues(typeof(CellType)))
            {
                Assert.AreEqual(placeable.Contains(t), t.IsPlaceableObject(), t + " placeable");
                Assert.AreEqual(rotatable.Contains(t), t.IsRotatable(), t + " rotatable");
                Assert.IsNotEmpty(t.ViableOrientations(), t + " viable orientations");
            }
        }
    }
}
