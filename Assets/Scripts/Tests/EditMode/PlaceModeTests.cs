using System;
using System.Collections.Generic;
using LaserTrace.Core;
using NUnit.Framework;

namespace LaserTrace.Tests
{
    public class PlaceModeTests
    {
        /// <summary>Fills every slot of a round the way the puzzle was built, rotating turnable pieces into place.</summary>
        private static void SolveByHand(PlaceRound round)
        {
            PlacePuzzle puzzle = round.Puzzle;
            for (int s = 0; s < puzzle.Slots.Count; s++)
            {
                Cell want = puzzle.Solution[puzzle.Slots[s]];
                int pick = -1;
                for (int i = 0; i < puzzle.Bag.Count && pick < 0; i++)
                    if (round.SlotOfPiece(i) < 0 && !puzzle.Bag[i].Rotatable && puzzle.Bag[i].Type == want.Type && puzzle.Bag[i].Orientation == want.Orientation) pick = i;
                for (int i = 0; i < puzzle.Bag.Count && pick < 0; i++)
                    if (round.SlotOfPiece(i) < 0 && puzzle.Bag[i].Rotatable && puzzle.Bag[i].Type == want.Type) pick = i;
                Assert.GreaterOrEqual(pick, 0, "a piece exists for slot " + s);
                for (int t = 0; t < 4 && round.OrientationOf(pick) != want.Orientation && puzzle.Bag[pick].Rotatable; t++) round.Rotate(pick);
                Assert.IsTrue(round.Place(pick, s));
            }
        }

        [Test]
        public void EveryLevel_IsBuiltValidAndSolvable()
        {
            for (int level = 1; level <= PlaceLevels.Count; level++)
            {
                PlacePuzzle puzzle = PlaceLevels.ForLevel(TestUtil.Catalog, level);
                Assert.GreaterOrEqual(puzzle.Slots.Count, 1, "level " + level);
                Assert.GreaterOrEqual(puzzle.Bag.Count, puzzle.Slots.Count, "level " + level);
                Assert.IsTrue(puzzle.IsSolvedBy(LaserSimulator.Simulate(puzzle.Solution)), "the intended board solves level " + level);
                Assert.IsFalse(puzzle.IsSolvedBy(LaserSimulator.Simulate(puzzle.Start, PlaceRound.MaxStepsPerBeam)), "the empty board must not solve level " + level);

                var round = new PlaceRound(puzzle);
                SolveByHand(round);
                Assert.IsTrue(round.AllFilled);
                round.Fire();
                Assert.IsTrue(round.IsSolved, "placing the intended pieces solves level " + level);
                Assert.AreEqual(3, round.Stars);
            }
        }

        [Test]
        public void Levels_AreDeterministicAndRampUp()
        {
            Assert.AreEqual(PlaceLevels.ForLevel(TestUtil.Catalog, 5).Start.ToString(), PlaceLevels.ForLevel(TestUtil.Catalog, 5).Start.ToString());
            Assert.AreEqual(1, PlaceLevels.ForLevel(TestUtil.Catalog, 1).Slots.Count);
            Assert.GreaterOrEqual(PlaceLevels.ForLevel(TestUtil.Catalog, PlaceLevels.Count).Slots.Count, 3);
            Assert.Throws<ArgumentOutOfRangeException>(() => PlaceLevels.ForLevel(TestUtil.Catalog, 0));
            Assert.Throws<ArgumentOutOfRangeException>(() => PlaceLevels.ForLevel(TestUtil.Catalog, PlaceLevels.Count + 1));
        }

        [Test]
        public void Round_PlaceSwapRemoveRotateAndReset()
        {
            PlacePuzzle puzzle = PlaceLevels.ForLevel(TestUtil.Catalog, 12);
            Assert.GreaterOrEqual(puzzle.Slots.Count, 2);
            var round = new PlaceRound(puzzle);

            Assert.IsFalse(round.AllFilled);
            Assert.Throws<InvalidOperationException>(() => round.Fire(), "cannot fire with empty slots");

            Assert.IsTrue(round.Place(0, 0));
            Assert.AreEqual(0, round.PieceInSlot(0));
            Assert.AreEqual(0, round.SlotOfPiece(0));
            Assert.AreEqual(puzzle.Bag[0].Type, round.Grid[puzzle.Slots[0]].Type);

            Assert.IsTrue(round.Place(1, 1));
            Assert.IsTrue(round.Place(0, 1), "dropping on an occupied slot swaps");
            Assert.AreEqual(0, round.PieceInSlot(1));
            Assert.AreEqual(1, round.PieceInSlot(0), "the displaced piece takes the vacated slot");

            Assert.IsTrue(round.Remove(0));
            Assert.AreEqual(-1, round.PieceInSlot(0));
            Assert.AreEqual(CellType.Empty, round.Grid[puzzle.Slots[0]].Type);
            Assert.IsFalse(round.Remove(0), "already empty");

            int turnable = -1;
            for (int i = 0; i < puzzle.Bag.Count; i++) if (puzzle.Bag[i].Rotatable) turnable = i;
            if (turnable >= 0)
            {
                Orientation before = round.OrientationOf(turnable);
                Assert.IsTrue(round.Rotate(turnable));
                Assert.AreNotEqual(before, round.OrientationOf(turnable));
            }
            int fixedPiece = -1;
            for (int i = 0; i < puzzle.Bag.Count; i++) if (!puzzle.Bag[i].Rotatable) fixedPiece = i;
            if (fixedPiece >= 0) Assert.IsFalse(round.Rotate(fixedPiece), "fixed pieces cannot turn");

            round.Reset();
            Assert.AreEqual(-1, round.PieceInSlot(1));
            Assert.AreEqual(puzzle.Start.ToString(), round.Grid.ToString());
        }

        [Test]
        public void Scoring_StarsFollowShots()
        {
            Assert.AreEqual(0, PlaceScoring.Stars(false, 1));
            Assert.AreEqual(3, PlaceScoring.Stars(true, 1));
            Assert.AreEqual(2, PlaceScoring.Stars(true, 3));
            Assert.AreEqual(1, PlaceScoring.Stars(true, 4));
        }
    }
}
