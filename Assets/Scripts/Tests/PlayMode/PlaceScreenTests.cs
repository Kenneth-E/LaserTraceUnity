using System.Collections;
using LaserTrace.Core;
using LaserTrace.Presentation;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.TestTools;

namespace LaserTrace.Tests.PlayMode
{
    /// <summary>Drives the Place it screen through its real drag handlers, the way a pointer would.</summary>
    public static class PlaceDriver
    {
        private static Vector2 Screen(RectTransform rt)
        {
            return RectTransformUtility.WorldToScreenPoint(null, rt.position);
        }

        private static PointerEventData Event(Vector2 at, bool dragging)
        {
            return new PointerEventData(null) { position = at, dragging = dragging };
        }

        public static PieceDragHandle BagHandle(PlaceScreen screen, int piece)
        {
            return screen.transform.Find("Bag/Bag" + piece).GetComponent<PieceDragHandle>();
        }

        public static PieceDragHandle SlotHandle(PlaceScreen screen, int slot)
        {
            return screen.transform.Find("Board/Slots/Slot" + slot).GetComponent<PieceDragHandle>();
        }

        /// <summary>Drag from a handle's centre to a slot's centre and drop.</summary>
        public static void Drag(PieceDragHandle from, PieceDragHandle to)
        {
            Vector2 a = Screen((RectTransform)from.transform);
            Vector2 b = Screen((RectTransform)to.transform);
            from.OnBeginDrag(Event(a, true));
            from.OnDrag(Event(Vector2.Lerp(a, b, 0.5f), true));
            from.OnDrag(Event(b, true));
            from.OnEndDrag(Event(b, true));
        }

        public static void Tap(PieceDragHandle handle)
        {
            handle.OnPointerClick(Event(Screen((RectTransform)handle.transform), false));
        }

        /// <summary>Places the intended piece in every slot (turning rotatable ones first).</summary>
        public static void SolveWithDrags(PlaceScreen screen, int onlyFirst = int.MaxValue)
        {
            PlaceRound round = screen.Round;
            PlacePuzzle puzzle = round.Puzzle;
            for (int s = 0; s < puzzle.Slots.Count && s < onlyFirst; s++)
            {
                if (round.PieceInSlot(s) >= 0) continue;
                Cell want = puzzle.Solution[puzzle.Slots[s]];
                int pick = -1;
                for (int i = 0; i < puzzle.Bag.Count && pick < 0; i++)
                    if (round.SlotOfPiece(i) < 0 && !puzzle.Bag[i].Rotatable && puzzle.Bag[i].Type == want.Type && puzzle.Bag[i].Orientation == want.Orientation) pick = i;
                for (int i = 0; i < puzzle.Bag.Count && pick < 0; i++)
                    if (round.SlotOfPiece(i) < 0 && puzzle.Bag[i].Rotatable && puzzle.Bag[i].Type == want.Type) pick = i;
                Assert.GreaterOrEqual(pick, 0, "a piece for slot " + s);
                for (int t = 0; t < 4 && puzzle.Bag[pick].Rotatable && round.OrientationOf(pick) != want.Orientation; t++) Tap(BagHandle(screen, pick));
                Drag(BagHandle(screen, pick), SlotHandle(screen, s));
                Assert.AreEqual(pick, round.PieceInSlot(s), "dragged piece landed in slot " + s);
            }
        }
    }

    public class PlaceScreenTests
    {
        [SetUp]
        public void SetUp()
        {
            string json = UnityEditor.AssetDatabase.LoadAssetAtPath<TextAsset>("Assets/Levels/grids.json").text;
            GameContext.Initialize(json, new InMemoryProgressStore());
            for (int l = 1; l <= PlaceLevels.Count; l++) PlayerPrefs.DeleteKey("place.stars." + l);
        }

        [TearDown]
        public void TearDown()
        {
            for (int l = 1; l <= PlaceLevels.Count; l++) PlayerPrefs.DeleteKey("place.stars." + l);
            foreach (PlaceScreen s in Object.FindObjectsByType<PlaceScreen>(FindObjectsSortMode.None)) Object.Destroy(s.gameObject);
        }

        [UnityTest]
        public IEnumerator PlaceScreen_DragPiecesIntoSlotsAndSolve()
        {
            PlaceScreen screen = PlaceScreen.Open(null, 1);
            yield return null;
            yield return null;

            Assert.AreEqual(1, screen.Level);
            Assert.AreEqual(screen.Round.Puzzle.Bag.Count, screen.TrayCount);
            Assert.AreEqual(screen.Round.Puzzle.Slots.Count, screen.SlotCount);
            Assert.IsFalse(screen.CanFire, "cannot fire with an empty slot");

            PlaceDriver.SolveWithDrags(screen);
            yield return null;
            Assert.IsTrue(screen.Round.AllFilled);
            Assert.IsTrue(screen.CanFire);

            // Dragging a placed piece away empties its slot again; dropping it back refills it.
            PlaceDriver.Drag(PlaceDriver.SlotHandle(screen, 0), PlaceDriver.BagHandle(screen, 0));
            Assert.IsFalse(screen.Round.AllFilled, "a piece dropped off the board returns to the bag");
            PlaceDriver.Drag(PlaceDriver.BagHandle(screen, 0), PlaceDriver.SlotHandle(screen, 0));
            Assert.IsTrue(screen.Round.AllFilled);

            screen.Fire();
            yield return new WaitUntil(() => !screen.IsBusy);
            Assert.IsTrue(screen.Round.IsSolved);
            Assert.AreEqual(3, PlaceScreen.GetStars(1));
            Assert.IsTrue(PlaceScreen.IsUnlocked(2));
        }

        [UnityTest]
        public IEnumerator PlaceScreen_HarderLevelSolvesWithRotatingPieces()
        {
            PlaceScreen screen = PlaceScreen.Open(null, 1);
            yield return null;
            screen.LoadLevel(9);
            yield return null;
            PlaceRound round = screen.Round;
            Assert.GreaterOrEqual(round.Puzzle.Slots.Count, 2);
            Assert.GreaterOrEqual(round.Puzzle.Bag.Count, round.Puzzle.Slots.Count);

            PlaceDriver.SolveWithDrags(screen);
            Assert.IsTrue(screen.CanFire);
            screen.Fire();
            yield return new WaitUntil(() => !screen.IsBusy);
            Assert.IsTrue(round.IsSolved);
            Assert.GreaterOrEqual(PlaceScreen.GetStars(9), 1);
        }
    }
}
