using System;
using System.Collections;
using System.Collections.Generic;
using LaserTrace.Core;
using LaserTrace.Presentation;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UI;

namespace LaserTrace.Tests.PlayMode
{
    /// <summary>
    /// End-to-end smoke tests: load the real scenes (build them first with LaserTrace > Build MVP Scenes), drive the UI
    /// the way a player would (pointer clicks on cells, the Confirm button) and check the game responds.
    /// Progress is kept in memory so these never touch the real save file.
    /// </summary>
    public class GameFlowTests
    {
        private const float Timeout = 40f;

        [SetUp]
        public void SetUp()
        {
            string json;
#if UNITY_EDITOR
            json = UnityEditor.AssetDatabase.LoadAssetAtPath<TextAsset>("Assets/Levels/grids.json").text;
#else
            json = null;
#endif
            GameContext.Initialize(json, new InMemoryProgressStore());
        }

        // ------------------------------------------------------------------ helpers

        private static IEnumerator LoadScene(string name)
        {
            SceneManager.LoadScene(name);
            yield return null;
            yield return null;
            Assert.AreEqual(name, SceneManager.GetActiveScene().name);
        }

        private static GameObject Find(string name)
        {
            foreach (Transform t in Resources.FindObjectsOfTypeAll<Transform>())
                if (t.name == name && t.gameObject.scene.IsValid() && t.gameObject.scene == SceneManager.GetActiveScene()) return t.gameObject;
            Assert.Fail("No object named '" + name + "' in scene " + SceneManager.GetActiveScene().name);
            return null;
        }

        private static IEnumerator WaitUntil(Func<bool> condition, string what)
        {
            float start = Time.realtimeSinceStartup;
            while (!condition())
            {
                if (Time.realtimeSinceStartup - start > Timeout) Assert.Fail("Timed out waiting for: " + what);
                yield return null;
            }
        }

        private static void Click(Pos cell, BoardView board)
        {
            GameObject target = board.GetCell(cell).gameObject;
            ExecuteEvents.Execute(target, new PointerEventData(EventSystem.current), ExecuteEvents.pointerClickHandler);
        }

        private static void Press(string buttonName)
        {
            Button button = Find(buttonName).GetComponent<Button>();
            Assert.IsTrue(button.interactable, buttonName + " should be clickable");
            button.onClick.Invoke();
        }

        private static string TextOf(string name)
        {
            return Find(name).GetComponent<Text>().text;
        }

        /// <summary>Answers the puzzle on screen correctly and waits for the game to move on.</summary>
        private static IEnumerator AnswerCurrentPuzzle(BoardView board, bool correct = true)
        {
            Puzzle puzzle = board.Puzzle;
            if (correct)
            {
                foreach (Pos exit in puzzle.Exits) Click(exit, board);
            }
            else
            {
                // First selectable edge cell that is not an exit.
                var exits = new List<Pos>(puzzle.Exits);
                int needed = puzzle.ExitCount;
                for (int i = 1; i < puzzle.Grid.Size - 1 && needed > 0; i++)
                {
                    var candidate = new Pos(0, i);
                    if (puzzle.IsSelectable(candidate) && !exits.Contains(candidate))
                    {
                        Click(candidate, board);
                        needed--;
                    }
                }
            }
            yield return null;
            Press("ConfirmButton");
        }

        // ------------------------------------------------------------------ tests

        [UnityTest]
        public IEnumerator Boot_LoadsTheCatalogAndShowsTheMenu()
        {
            SceneManager.LoadScene(SceneNames.Boot); // Boot hands over to Menu within a frame or two, so do not assert it stays active
            yield return WaitUntil(() => SceneManager.GetActiveScene().name == SceneNames.Menu, "Boot to hand over to Menu");
            Assert.IsTrue(GameContext.IsInitialized);
            Assert.AreEqual(14, GameContext.Catalog.LevelCount);
            Assert.IsTrue(Find("MainPanel").activeSelf);
            Assert.IsFalse(Find("LevelSelectPanel").activeSelf);
        }

        [UnityTest]
        public IEnumerator Menu_CampaignOpensLevelSelect_WithOnlyTheFirstSetUnlocked()
        {
            yield return LoadScene(SceneNames.Menu);
            Press("ArchiveButton");
            yield return null;
            Assert.IsTrue(Find("ArchivePanel").activeSelf);
            Press("CampaignButton");
            yield return null;

            Assert.IsTrue(Find("LevelSelectPanel").activeSelf);
            Assert.AreEqual("SET 1 OF 3", TextOf("SetText"));
            for (int level = 1; level <= 5; level++)
                Assert.IsTrue(Find("Level" + level).GetComponent<Button>().interactable, "level " + level + " should be open");

            Press("NextSet");
            yield return null;
            Assert.AreEqual("SET 2 OF 3", TextOf("SetText"));
            StringAssert.Contains("NEED 10 MORE STARS", TextOf("HintText"));
            Assert.IsFalse(Find("Level7").GetComponent<Button>().interactable);

            Press("BackButton");
            yield return null;
            Assert.IsTrue(Find("ArchivePanel").activeSelf);
            Press("ArchiveBackButton");
            yield return null;
            Assert.IsTrue(Find("MainPanel").activeSelf);
        }

        [UnityTest]
        public IEnumerator Menu_UnlockAllOpensEveryLevel()
        {
            yield return LoadScene(SceneNames.Menu);
            Press("ArchiveButton");
            yield return null;
            Press("UnlockAllButton");
            Press("CampaignButton");
            yield return null;
            Assert.AreEqual("SET 3 OF 3", TextOf("SetText"), "the menu opens on the last open set");
            Press("PreviousSet");
            yield return null;
            Assert.IsTrue(Find("Level7").GetComponent<Button>().interactable);
        }

        [UnityTest]
        public IEnumerator Campaign_Level1_CanBePlayedToCompletion_AndIsRecorded()
        {
            GameContext.StartCampaign(1);
            yield return LoadScene(SceneNames.Game);
            BoardView board = Find("BoardFrame").GetComponent<BoardView>();
            yield return WaitUntil(() => board.Puzzle != null, "first puzzle");

            Assert.AreEqual("LEVEL 1", TextOf("LevelText"));
            Assert.AreEqual("PUZZLE 1 / 5", TextOf("ProgressText"));
            Assert.IsFalse(Find("ConfirmButton").GetComponent<Button>().interactable, "nothing selected yet");

            for (int i = 0; i < 5; i++)
            {
                Puzzle current = board.Puzzle;
                Assert.AreEqual(current.Grid.Size * current.Grid.Size, board.transform.Find("Cells").childCount, "one view per cell");
                yield return AnswerCurrentPuzzle(board);

                if (i < 4)
                {
                    yield return WaitUntil(() => board.Puzzle != current, "next puzzle after puzzle " + (i + 1));
                    Assert.AreEqual("PUZZLE " + (i + 2) + " / 5", TextOf("ProgressText"));
                }
            }

            yield return WaitUntil(() => Find("ResultPanel").activeSelf, "the result panel");
            Assert.AreEqual("LEVEL COMPLETE", TextOf("Title"));
            Assert.AreEqual(3, GameContext.Progress.GetStars(1));
            Assert.Greater(GameContext.Progress.GetBestScore(1), 500);
        }

        [UnityTest]
        public IEnumerator Campaign_WrongAnswerIsMarkedAndTheLevelStillContinues()
        {
            GameContext.StartCampaign(1);
            yield return LoadScene(SceneNames.Game);
            BoardView board = Find("BoardFrame").GetComponent<BoardView>();
            yield return WaitUntil(() => board.Puzzle != null, "first puzzle");

            Puzzle first = board.Puzzle;
            yield return AnswerCurrentPuzzle(board, false);
            yield return WaitUntil(() => TextOf("FeedbackText") == "INCORRECT", "incorrect feedback");
            yield return WaitUntil(() => board.Puzzle != first, "next puzzle after a wrong answer");
            Assert.AreEqual("PUZZLE 2 / 5", TextOf("ProgressText"));
            Assert.AreEqual("SCORE 0", TextOf("ScoreText"));
        }

        [UnityTest]
        public IEnumerator Campaign_SelectionCanBeClearedAndConfirmNeedsASelection()
        {
            GameContext.StartCampaign(1);
            yield return LoadScene(SceneNames.Game);
            BoardView board = Find("BoardFrame").GetComponent<BoardView>();
            yield return WaitUntil(() => board.Puzzle != null, "first puzzle");

            Button confirm = Find("ConfirmButton").GetComponent<Button>();
            Button clear = Find("ClearButton").GetComponent<Button>();
            yield return null;
            Assert.IsFalse(confirm.interactable);
            Assert.IsFalse(clear.interactable);

            Click(board.Puzzle.Exits[0], board);
            yield return null;
            Assert.IsTrue(confirm.interactable);
            Assert.IsTrue(clear.interactable);

            clear.onClick.Invoke();
            yield return null;
            Assert.IsFalse(confirm.interactable);
        }

        [UnityTest]
        public IEnumerator Challenge_CanBePlayedAndEnded()
        {
            GameContext.StartChallenge();
            yield return LoadScene(SceneNames.Game);
            BoardView board = Find("BoardFrame").GetComponent<BoardView>();
            yield return WaitUntil(() => board.Puzzle != null, "first puzzle");

            Assert.AreEqual("CHALLENGE", TextOf("LevelText"));
            StringAssert.StartsWith("TIME LEFT", TextOf("TimeText"));

            Puzzle first = board.Puzzle;
            yield return AnswerCurrentPuzzle(board);
            yield return WaitUntil(() => board.Puzzle != first, "second challenge puzzle");
            Assert.AreEqual("LEVEL 2", TextOf("ProgressText"));
            Assert.AreEqual("SCORE 100", TextOf("ScoreText"));

            Press("QuitButton");
            yield return null;
            Assert.IsTrue(Find("ResultPanel").activeSelf);
            Assert.AreEqual("TIME UP", TextOf("Title"));
            Assert.AreEqual(100, GameContext.Progress.Data.ChallengeHighScore);
            Assert.AreEqual(0, GameContext.Progress.Data.Levels.Count, "challenge must not touch campaign scores");
        }

        [UnityTest]
        public IEnumerator Art_IsPortedFromTheOriginalApp_AndTheBoardUsesIt()
        {
            GameAssets assets = GameAssets.Instance;
            Assert.IsNotNull(assets, "Resources/GameAssets is missing - run LaserTrace > Build MVP Scenes");
            Assert.IsTrue(assets.HasTileArt);
            Assert.AreEqual(5, assets.teleporters.Length);
            Assert.AreEqual(13, assets.synthNotes.Length);

            GameContext.StartCampaign(1);
            yield return LoadScene(SceneNames.Game);
            BoardView board = Find("BoardFrame").GetComponent<BoardView>();
            yield return WaitUntil(() => board.Puzzle != null, "first puzzle");

            Assert.AreSame(assets.cellCenter, board.GetCell(new Pos(1, 1)).GetComponent<Image>().sprite, "interior floor tile");
            Assert.AreSame(assets.cellEdge, board.GetCell(new Pos(0, 1)).GetComponent<Image>().sprite, "edge floor tile");
            Image entry = board.GetCell(board.Puzzle.Entry).transform.Find("Object").GetComponent<Image>();
            Assert.AreSame(assets.cellStart, entry.sprite, "entry marker");
            Assert.AreEqual(180f, entry.rectTransform.localEulerAngles.z, 0.01f,
                "the start tile points up, so it is turned half way round on the top edge");
        }

        [UnityTest]
        public IEnumerator Sound_CanBeToggledFromMenuAndGame_AndSilencesPlayback()
        {
            bool before = SoundPlayer.Enabled;
            try
            {
                SoundPlayer.Enabled = true;
                yield return LoadScene(SceneNames.Menu);
                Assert.AreEqual("SOUND: ON", Find("SoundButton").GetComponentInChildren<Text>().text);

                int count = SoundPlayer.PlayCount;
                SoundPlayer.PlayAnswer(true);
                Assert.Greater(SoundPlayer.PlayCount, count, "a sound plays while enabled (the answer flourish is several notes)");

                Press("SoundButton");
                Assert.IsFalse(SoundPlayer.Enabled);
                Assert.AreEqual("SOUND: OFF", Find("SoundButton").GetComponentInChildren<Text>().text);
                count = SoundPlayer.PlayCount;
                SoundPlayer.PlayAnswer(true);
                SoundPlayer.PlayAnswer(false);
                SoundPlayer.PlayHit(new Pos(1, 1));
                Assert.AreEqual(count, SoundPlayer.PlayCount, "nothing plays while muted");

                // The Game scene shows and changes the same setting.
                GameContext.StartCampaign(1);
                yield return LoadScene(SceneNames.Game);
                Assert.AreEqual("SOUND: OFF", Find("SoundButton").GetComponentInChildren<Text>().text);
                Press("SoundButton");
                Assert.IsTrue(SoundPlayer.Enabled);
                Assert.AreEqual("SOUND: ON", Find("SoundButton").GetComponentInChildren<Text>().text);
            }
            finally
            {
                SoundPlayer.Enabled = before;
            }
        }

        [UnityTest]
        public IEnumerator Laser_LeavesALastingBeam_ButNoStrayPelletsOrFlashes()
        {
            GameContext.StartCampaign(1);
            yield return LoadScene(SceneNames.Game);
            BoardView board = Find("BoardFrame").GetComponent<BoardView>();
            yield return WaitUntil(() => board.Puzzle != null, "first puzzle");

            // A long board whose laser path revisits cells.
            GenerationParameters hard = GameContext.Catalog.GetLevel(14).SubLevels[4].Generation;
            Puzzle puzzle = null;
            for (int seed = 1; seed < 200; seed++)
            {
                puzzle = GridGenerator.Generate(hard, seed);
                int steps = 0;
                foreach (Beam beam in puzzle.Solution.Beams) steps += beam.Steps.Count;
                if (steps >= 24) break;
            }
            board.Show(puzzle);
            yield return null;

            Transform laser = board.transform.Find("Laser");
            var answer = new AnswerResult(true, puzzle.Exits, puzzle.Exits);
            bool done = false;
            int most = 0;
            board.StartCoroutine(RunThen(board.PlayLaser(answer), () => done = true));
            while (!done)
            {
                most = Mathf.Max(most, laser.childCount);
                yield return null;
            }

            // The beam is laid as straight runs (not one object per hop), so the count stays proportional to the path.
            int totalSteps = 0;
            foreach (Beam beam in puzzle.Solution.Beams) totalSteps += beam.Steps.Count;
            Assert.LessOrEqual(most, 2 * totalSteps + 12, "laser objects alive at once");

            // After the run the pellets and flashes are gone, but the finished beam stays lit so the player can admire the path...
            yield return new WaitForSeconds(1.0f);
            int pellets = 0, beamRuns = 0, flashes = 0;
            foreach (Transform child in laser)
            {
                if (child.name == "Pellet") pellets++;
                else if (child.name == "Beam") beamRuns++;
                else if (child.name == "Flash" || child.name == "Charge") flashes++;
            }
            Assert.AreEqual(0, pellets, "pellets fade away");
            Assert.AreEqual(0, flashes, "flashes clean themselves up");
            Assert.Greater(beamRuns, 0, "the finished beam stays lit");

            // ...until the board is rebuilt.
            board.Show(puzzle);
            yield return null;
            Assert.AreEqual(0, laser.childCount, "rebuilding the board clears the beam");
        }

        [UnityTest]
        public IEnumerator CounterRotator_TurnsObjectsTheOtherWayOnScreen()
        {
            GameContext.StartCampaign(1);
            yield return LoadScene(SceneNames.Game);
            BoardView board = Find("BoardFrame").GetComponent<BoardView>();
            yield return WaitUntil(() => board.Puzzle != null, "first puzzle");

            var cells = new Cell[5, 5];
            cells[0, 1] = new Cell(CellType.Entry);
            cells[1, 1] = new Cell(CellType.CounterRotatorButton);
            cells[2, 1] = new Cell(CellType.DirectionalBumper, Orientation.TopLeft);
            Puzzle puzzle = Puzzle.Create(new PuzzleGrid(cells));
            board.Show(puzzle);
            yield return null;

            CellView bumper = board.GetCell(new Pos(2, 1));
            float before = bumper.ObjectAngle;
            yield return board.PlayLaser(new AnswerResult(true, puzzle.Exits, puzzle.Exits));
            Assert.AreEqual(before + 90f, bumper.ObjectAngle, 0.01f, "counter-clockwise is +90 degrees on screen");

            // And the clockwise one goes the other way.
            cells[1, 1] = new Cell(CellType.RotatorButton);
            puzzle = Puzzle.Create(new PuzzleGrid(cells));
            board.Show(puzzle);
            yield return null;
            bumper = board.GetCell(new Pos(2, 1));
            before = bumper.ObjectAngle;
            yield return board.PlayLaser(new AnswerResult(true, puzzle.Exits, puzzle.Exits));
            Assert.AreEqual(before - 90f, bumper.ObjectAngle, 0.01f, "clockwise is -90 degrees on screen");
        }

        // ------------------------------------------------------------------ route it

        /// <summary>Clicks each scrambled piece until it is back in its solution orientation.</summary>
        private static int RestoreRoute(BoardView board, RoutePuzzle puzzle)
        {
            int taps = 0;
            foreach (Pos p in puzzle.Scrambled)
            {
                Orientation o = puzzle.Start[p].Orientation;
                while (o != puzzle.Solution[p].Orientation)
                {
                    Click(p, board);
                    o = o.RotateClockwise();
                    taps++;
                }
            }
            return taps;
        }

        private static IEnumerator StartRouteLevel(int level)
        {
            GameContext.StartRoute(level);
            yield return LoadScene(SceneNames.Game);
            BoardView board = Find("BoardFrame").GetComponent<BoardView>();
            yield return WaitUntil(() => board.Grid != null, "route board");
        }

        [UnityTest]
        public IEnumerator Route_FromTheMenu_SolvedInPar_IsThreeStars_AndUnlocksTheNext()
        {
            yield return LoadScene(SceneNames.Menu);
            Press("ArchiveButton");
            yield return null;
            Press("RouteButton");
            yield return null;
            Assert.IsTrue(Find("LevelSelectPanel").activeSelf);
            Assert.AreEqual("ROUTE IT", Find("LevelSelectPanel").transform.Find("Title").GetComponent<Text>().text);
            Assert.IsTrue(Find("Level1").GetComponent<Button>().interactable);
            Assert.IsFalse(Find("Level2").GetComponent<Button>().interactable);

            Press("Level1");
            yield return WaitUntil(() => SceneManager.GetActiveScene().name == SceneNames.Game, "game scene");
            yield return null;
            yield return null;
            BoardView board = Find("BoardFrame").GetComponent<BoardView>();
            yield return WaitUntil(() => board.Grid != null, "route board");

            RoutePuzzle puzzle = RouteGenerator.ForLevel(GameContext.Catalog, 1);
            Assert.AreEqual(puzzle.Start.ToString(), board.Grid.ToString(), "the board shows the scrambled start");
            Assert.AreEqual("ROUTE 1", TextOf("LevelText"));
            Assert.AreEqual("FIRE", Find("ConfirmButton").GetComponentInChildren<Text>().text);
            Assert.AreEqual("RESET", Find("ClearButton").GetComponentInChildren<Text>().text);
            foreach (Pos t in puzzle.Targets) Assert.IsTrue(board.GetCell(t).IsTarget, "target " + t + " is marked");
            foreach (Pos p in puzzle.Scrambled) Assert.IsTrue(board.GetCell(p).HasBadge, "scrambled piece " + p + " shows the rotate badge");
            Assert.IsFalse(board.GetCell(puzzle.Start.Entry).HasBadge);

            // Edge cells do nothing in this mode.
            Click(puzzle.Targets[0], board);
            yield return null;
            Assert.AreEqual("TAPS 0", TextOf("ScoreText"));

            int taps = RestoreRoute(board, puzzle);
            yield return null;
            Assert.AreEqual("TAPS " + taps, TextOf("ScoreText"));
            Press("ConfirmButton");

            yield return WaitUntil(() => Find("ResultPanel").activeSelf, "route result");
            Assert.AreEqual("ROUTED!", TextOf("Title"));
            Assert.AreEqual(3, GameContext.Progress.GetRouteStars(1));
            Assert.IsTrue(GameContext.Progress.IsRouteLevelUnlocked(2));
            Assert.IsTrue(Find("PrimaryButton").activeSelf, "NEXT ROUTE is offered");
        }

        [UnityTest]
        public IEnumerator Route_AMissShowsWhereTheLaserWent_AndYouCanTryAgain()
        {
            yield return StartRouteLevel(1);
            BoardView board = Find("BoardFrame").GetComponent<BoardView>();
            RoutePuzzle puzzle = RouteGenerator.ForLevel(GameContext.Catalog, 1);

            Press("ConfirmButton");
            yield return WaitUntil(() => TextOf("FeedbackText") == "MISSED" || TextOf("FeedbackText") == "LASER LOST", "miss feedback");
            yield return WaitUntil(() => Find("ConfirmButton").GetComponent<Button>().interactable, "back to playing");
            Assert.AreEqual("SHOTS 1", TextOf("TimeText"));
            Assert.AreEqual(puzzle.Start.ToString(), board.Grid.ToString(), "a miss leaves the arrangement alone");

            RestoreRoute(board, puzzle);
            yield return null;
            Press("ConfirmButton");
            yield return WaitUntil(() => Find("ResultPanel").activeSelf, "route result");
            Assert.AreEqual(2, GameContext.Progress.GetRouteStars(1), "solved on the second shot");
        }

        [UnityTest]
        public IEnumerator Route_ResetPutsThePiecesBack()
        {
            yield return StartRouteLevel(1);
            BoardView board = Find("BoardFrame").GetComponent<BoardView>();
            RoutePuzzle puzzle = RouteGenerator.ForLevel(GameContext.Catalog, 1);
            Button reset = Find("ClearButton").GetComponent<Button>();
            yield return null;
            Assert.IsFalse(reset.interactable, "nothing to reset yet");

            Pos piece = puzzle.Scrambled[0];
            float startAngle = board.GetCell(piece).ObjectAngle;
            Click(piece, board);
            yield return null;
            Assert.AreEqual("TAPS 1", TextOf("ScoreText"));
            Assert.AreEqual(startAngle - 90f, board.GetCell(piece).ObjectAngle, 0.01f, "the tapped piece turns a quarter clockwise on screen");
            Assert.IsTrue(reset.interactable);

            Press("ClearButton");
            yield return null;
            Assert.AreEqual("TAPS 0", TextOf("ScoreText"));
            Assert.AreEqual(startAngle, board.GetCell(piece).ObjectAngle, 0.01f, "reset turns it back");
            Assert.AreEqual(puzzle.Start.ToString(), board.Grid.ToString(), "the board is rebuilt from the starting arrangement");
        }

        [UnityTest]
        public IEnumerator Route_QuitReturnsToRouteSelect()
        {
            yield return StartRouteLevel(1);
            Press("QuitButton");
            yield return WaitUntil(() => SceneManager.GetActiveScene().name == SceneNames.Menu, "menu");
            yield return null;
            Assert.IsTrue(Find("LevelSelectPanel").activeSelf);
            Assert.AreEqual("ROUTE IT", Find("LevelSelectPanel").transform.Find("Title").GetComponent<Text>().text);
        }

        // ------------------------------------------------------------------ challenge streaks

        [UnityTest]
        public IEnumerator Challenge_StreakAndTimeBonusShowOnTheHud()
        {
            GameContext.StartChallenge();
            yield return LoadScene(SceneNames.Game);
            BoardView board = Find("BoardFrame").GetComponent<BoardView>();
            yield return WaitUntil(() => board.Puzzle != null, "first puzzle");
            StringAssert.StartsWith("STREAK 0", TextOf("StreakText"));

            for (int i = 0; i < 3; i++)
            {
                Puzzle current = board.Puzzle;
                yield return AnswerCurrentPuzzle(board);
                if (i == 2)
                {
                    yield return WaitUntil(() => TextOf("FeedbackText") == "+200", "x2 points on the third correct answer");
                    StringAssert.Contains("(+5)", TextOf("TimeText"));
                }
                yield return WaitUntil(() => board.Puzzle != current, "next challenge puzzle");
            }

            Assert.AreEqual("STREAK 3   x2", TextOf("StreakText"));
            Assert.AreEqual("SCORE 400", TextOf("ScoreText"));

            yield return AnswerCurrentPuzzle(board, false);
            yield return WaitUntil(() => TextOf("FeedbackText") == "INCORRECT", "wrong answer");
            StringAssert.Contains("(-5)", TextOf("TimeText"));
            Assert.AreEqual("STREAK 0   x1", TextOf("StreakText"));
        }

        private static IEnumerator RunThen(IEnumerator inner, Action onDone)
        {
            yield return inner;
            onDone();
        }

        [UnityTest]
        public IEnumerator Campaign_QuitReturnsToLevelSelect()
        {
            GameContext.StartCampaign(2);
            yield return LoadScene(SceneNames.Game);
            BoardView board = Find("BoardFrame").GetComponent<BoardView>();
            yield return WaitUntil(() => board.Puzzle != null, "first puzzle");

            Press("QuitButton");
            yield return WaitUntil(() => SceneManager.GetActiveScene().name == SceneNames.Menu, "menu after quitting");
            yield return null;
            Assert.IsTrue(Find("LevelSelectPanel").activeSelf, "quitting a level lands on level select");
            Assert.AreEqual(0, GameContext.Progress.GetStars(2));
        }

        [UnityTest]
        public IEnumerator Campaign_SplitterLevelNeedsTwoExits()
        {
            GameContext.Progress.UnlockAllLevels = true;
            GameContext.StartCampaign(12);
            yield return LoadScene(SceneNames.Game);
            BoardView board = Find("BoardFrame").GetComponent<BoardView>();
            yield return WaitUntil(() => board.Puzzle != null, "first puzzle");

            Assert.AreEqual(2, board.Puzzle.ExitCount);
            StringAssert.Contains("splits", TextOf("InstructionText"));
            Click(board.Puzzle.Exits[0], board);
            yield return null;
            Assert.IsFalse(Find("ConfirmButton").GetComponent<Button>().interactable, "one of two exits is not enough");
            Click(board.Puzzle.Exits[1], board);
            yield return null;
            Assert.IsTrue(Find("ConfirmButton").GetComponent<Button>().interactable);
        }

        [UnityTest]
        public IEnumerator Menu_ExploreFacilityButton_LoadsFacility()
        {
            yield return LoadScene(SceneNames.Menu);
            Assert.IsFalse(Find("ContinueButton").GetComponent<Button>().interactable);
            Press("NewGameButton");
            yield return WaitUntil(() => SceneManager.GetActiveScene().name == SceneNames.Facility, "facility scene to load");
            Assert.AreEqual(SceneNames.Facility, SceneManager.GetActiveScene().name);
        }

        [UnityTest]
        public IEnumerator Facility_PlayerCanEnter_InteractAndSolvePanel()
        {
            yield return LoadScene(SceneNames.Facility);
            var world = UnityEngine.Object.FindFirstObjectByType<StoryWorld>();
            Assert.IsNotNull(world, "StoryWorld in scene");
            yield return WaitUntil(() => world.IsReady, "StoryWorld is ready");

            StoryPlayer player = world.Player;
            Assert.IsNotNull(player, "StoryPlayer");

            StoryPanel e1 = null;
            foreach (StoryPanel p in world.Panels) if (p.panelId == "E1") e1 = p;
            Assert.IsNotNull(e1, "E1 panel");
            Assert.IsTrue(e1.IsPowered, "E1 should be powered at start");
            Assert.IsFalse(e1.IsSolved, "E1 should not be solved at start");

            // Test opening and manual cancel via CloseButton
            player.Teleport(new Vector2(0f, -2.5f) + Vector2.down * 0.8f);
            yield return null;
            world.UsePanel(e1);
            yield return null;
            Assert.IsTrue(world.Screen.IsOpen, "PanelScreen opened");

            Press("CloseButton");
            yield return null;
            Assert.IsFalse(world.Screen.IsOpen, "PanelScreen closed via CloseButton");

            // Reopen and solve
            world.UsePanel(e1);
            yield return null;
            Assert.IsTrue(world.Screen.IsOpen, "PanelScreen reopened");
            BoardView board = world.Screen.Board;
            Assert.IsNotNull(board, "BoardView on screen");

            Pos exit = new Pos(4, 2);
            Click(exit, board);
            yield return null;

            Press("ConfirmButton");
            yield return WaitUntil(() => !world.Screen.IsBusy, "laser finishes");
            yield return WaitUntil(() => world.Progress.IsStorySolved("E1"), "E1 recorded as solved");

            Assert.IsTrue(world.Progress.IsStorySolved("E1"));
            Assert.IsTrue(e1.IsSolved);
            Assert.IsFalse(world.Screen.IsOpen, "PanelScreen auto-closed after fanfare");

            var doors = UnityEngine.Object.FindObjectsByType<StoryDoor>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            StoryDoor entranceDoor = null;
            foreach (StoryDoor d in doors) if (d.name == "Door_Entrance") entranceDoor = d;
            Assert.IsNotNull(entranceDoor, "Door_Entrance exists");
            Assert.IsTrue(entranceDoor.IsOpen, "Door_Entrance opened after E1 solved");

            // Test Pause Menu and Reset Facility button
            world.SetPaused(true);
            yield return null;
            Assert.IsTrue(world.IsPaused, "Pause menu opened");
            Press("ResetButton");
            yield return null;
            Assert.IsFalse(world.IsPaused, "Pause menu closed after reset");
            Assert.IsFalse(world.Progress.IsStorySolved("E1"), "E1 reset in progress");
            Assert.IsFalse(e1.IsSolved, "E1 panel reset to unsolved");
            Assert.IsFalse(entranceDoor.IsOpen, "Door_Entrance closed after reset");
            Assert.AreEqual(new Vector2(0f, -8f), player.Position, "Player teleported to spawn");
        }

        [UnityTest]
        public IEnumerator Facility_BranchPanelPicksTheOpenDoor_AndSolvedPanelsReplay()
        {
            yield return LoadScene(SceneNames.Facility);
            var world = UnityEngine.Object.FindFirstObjectByType<StoryWorld>();
            yield return WaitUntil(() => world.IsReady, "StoryWorld is ready");
            Assert.IsTrue(world.Progress.HasVisitedStoryRoom("entrance"), "the entrance is discovered on arrival");

            var doors = new System.Collections.Generic.Dictionary<string, StoryDoor>();
            foreach (StoryDoor d in UnityEngine.Object.FindObjectsByType<StoryDoor>(FindObjectsInactive.Include, FindObjectsSortMode.None)) doors[d.name] = d;

            // H1 routed to exit 1: only the west door is open.
            world.Progress.StartNewStory();
            world.Progress.SolveStoryPanel("E1");
            world.Progress.SolveStoryPanel("H1");
            world.Progress.SetStoryChoice("H1", 1);
            world.RefreshAll(false);
            yield return null;
            Assert.IsTrue(doors["Door_West"].IsOpen, "west open");
            Assert.IsFalse(doors["Door_East"].IsOpen, "east closed");
            Assert.IsFalse(doors["Door_Vault"].IsOpen, "vault closed");

            // Re-routing to the vault closes the west door again.
            world.Progress.SetStoryChoice("H1", 2);
            world.RefreshAll(false);
            yield return null;
            Assert.IsFalse(doors["Door_West"].IsOpen, "west closed again");
            Assert.IsTrue(doors["Door_Vault"].IsOpen, "vault open");

            // The finale stays dark until every wing set is done.
            StoryPanel f1 = null;
            foreach (StoryPanel p in world.Panels) if (p.panelId == "F1") f1 = p;
            Assert.IsFalse(f1.IsPowered, "F1 needs all three wings");

            // A solved panel can be played again, and replaying records a best without un-solving anything.
            StoryPanel e1 = null;
            foreach (StoryPanel p in world.Panels) if (p.panelId == "E1") e1 = p;
            Assert.IsTrue(e1.IsSolved);
            world.Player.Teleport(new Vector2(0f, -3.3f));
            yield return null;
            world.UsePanel(e1);
            yield return null;
            Assert.IsTrue(world.Screen.IsOpen, "solved panel reopens for replay");
            Click(new Pos(4, 2), world.Screen.Board);
            yield return null;
            Press("ConfirmButton");
            yield return WaitUntil(() => !world.Screen.IsOpen, "replay finishes");
            Assert.IsTrue(world.Screen.ResultWasReplay);
            Assert.IsTrue(world.Progress.IsStorySolved("E1"));
            Assert.AreEqual(1, world.Progress.GetStoryBest("E1"), "solved first try");
        }

        [UnityTest]
        public IEnumerator Facility_PrismShards_ArePickedUpByWalkingIntoThem_Saved_AndGatedByPanels()
        {
            yield return LoadScene(SceneNames.Facility);
            var world = UnityEngine.Object.FindFirstObjectByType<StoryWorld>();
            yield return WaitUntil(() => world.IsReady, "StoryWorld is ready");
            world.Progress.StartNewStory();
            world.RefreshAll(false);

            Func<string, StoryShard> shardNamed = id =>
            {
                foreach (StoryShard s in world.Shards) if (s.shardId == id) return s;
                Assert.Fail("no shard " + id);
                return null;
            };
            Assert.GreaterOrEqual(world.Shards.Count, 10, "shards are placed around the facility");
            StoryShard first = shardNamed("S01");
            StoryShard needs = shardNamed("S05");
            StoryShard par = shardNamed("S06");
            Assert.IsTrue(first.Available && !first.Collected, "an ordinary shard is just lying there");
            Assert.IsFalse(needs.Available, "a hidden shard waits for its panel (shown as an outline)");
            Assert.IsFalse(par.Available, "a par prism waits for a flawless solve");

            // Walking into a shard picks it up, saves it, and then it never comes back.
            world.Player.Teleport(first.Position);
            yield return WaitUntil(() => first.Collected, "the shard is collected");
            Assert.IsTrue(world.Progress.HasFoundShard("S01"));
            Assert.AreEqual(1, world.Progress.FoundShardCount);
            yield return new WaitForSecondsRealtime(0.4f);
            Assert.AreEqual(1f, Time.timeScale, 0.001f, "the pickup hit-stop always ends");
            Assert.AreEqual(1, world.Progress.FoundShardCount, "it is only collected once");

            // Solving the panel it waits for wakes the hidden shard; the par prism needs a first-try / par solve.
            world.Progress.SolveStoryPanel("M4");
            world.RefreshAll(false);
            Assert.IsTrue(needs.Available);
            world.Progress.SolveStoryPanel("M6");
            world.Progress.RecordStoryBest("M6", 9);
            world.RefreshAll(false);
            Assert.IsFalse(par.Available, "solved, but not flawlessly");
            world.Progress.RecordStoryBest("M6", 3); // M6's par is 3 taps
            world.RefreshAll(false);
            Assert.IsTrue(par.Available, "a par solve wakes the prism");

            // Resetting the facility puts everything back.
            world.ResetFacility();
            yield return null;
            Assert.IsFalse(first.Collected);
            Assert.AreEqual(0, world.Progress.FoundShardCount);
            Assert.IsFalse(par.Available);
        }

        [UnityTest]
        public IEnumerator Facility_Sprint_IsFasterThanWalking()
        {
            yield return LoadScene(SceneNames.Facility);
            var world = UnityEngine.Object.FindFirstObjectByType<StoryWorld>();
            yield return WaitUntil(() => world.IsReady, "StoryWorld is ready");
            StoryPlayer player = world.Player;

            // Distance covered in a fixed time is robust against the physics damping between steps.
            Func<bool, IEnumerator> run = null;
            float walked = 0f, sprinted = 0f;

            player.SprintOverride = false;
            player.Teleport(new Vector2(-1f, -8f));
            player.WalkTo(new Vector2(4.5f, -8f));
            yield return new WaitForSeconds(0.15f);
            Vector2 a = player.Position;
            yield return new WaitForSeconds(0.45f);
            walked = Vector2.Distance(a, player.Position);
            Assert.IsFalse(player.IsSprinting);

            player.SprintOverride = true;
            player.Teleport(new Vector2(-1f, -8f));
            player.WalkTo(new Vector2(4.5f, -8f));
            yield return new WaitForSeconds(0.15f);
            Vector2 b = player.Position;
            yield return new WaitForSeconds(0.35f);
            sprinted = Vector2.Distance(b, player.Position) * (0.45f / 0.35f); // normalise to the same time window
            Assert.IsTrue(player.IsSprinting);

            Assert.Greater(walked, 1.2f, "the player actually walked");
            Assert.Greater(sprinted, walked * 1.35f, "sprinting covers clearly more ground in the same time");
            Assert.Less(sprinted, walked * (player.sprintMultiplier + 0.35f), "but not absurdly more");
            player.SprintOverride = null;
        }
        [UnityTest]
        public IEnumerator Facility_ShortcutGates_OpenWithTheirShards_AndCarryThePlayerBothWays()
        {
            yield return LoadScene(SceneNames.Facility);
            var world = UnityEngine.Object.FindFirstObjectByType<StoryWorld>();
            yield return WaitUntil(() => world.IsReady, "StoryWorld is ready");
            world.Progress.StartNewStory();
            world.RefreshAll(false);

            StoryShortcut far = null, near = null;
            foreach (StoryShortcut g in world.Shortcuts)
            {
                if (g.name == "Shortcut_Gallery_Far") far = g;
                if (g.name == "Shortcut_Gallery_Near") near = g;
            }
            Assert.IsNotNull(far, "far gate exists");
            Assert.IsNotNull(near, "near gate exists");
            Assert.AreSame(near, far.partner);
            Assert.IsFalse(far.IsOpen || near.IsOpen, "closed until the wing's shard is found");

            // A closed gate does nothing when you walk into it.
            world.Player.Teleport(far.Position);
            yield return new WaitForSeconds(0.4f);
            Assert.Less(Vector2.Distance(world.Player.Position, far.Position), 0.6f, "a closed gate does not carry you anywhere");

            world.Progress.FindStoryShard("S14");
            world.RefreshAll(true);
            Assert.IsTrue(far.IsOpen && near.IsOpen, "both ends open together");

            // Far -> near
            world.Player.Teleport(far.Position + new Vector2(0f, -1.5f));
            yield return null;
            world.Player.Teleport(far.Position);
            yield return WaitUntil(() => Vector2.Distance(world.Player.Position, near.ExitPoint) < 0.4f, "carried to the near gate");
            Assert.Greater(Vector2.Distance(world.Player.Position, near.Position), 1f, "you land beside the gate, not inside it");
            yield return new WaitForSecondsRealtime(1.2f);
            Assert.IsFalse(world.IsTravelling);

            // Near -> far
            world.Player.Teleport(near.Position);
            yield return WaitUntil(() => Vector2.Distance(world.Player.Position, far.ExitPoint) < 0.4f, "carried back to the far gate");
        }

        [UnityTest]
        public IEnumerator Facility_TutorialProgression_GatesAdvancedMechanicsBehindPrimers()
        {
            yield return LoadScene(SceneNames.Facility);
            var world = UnityEngine.Object.FindFirstObjectByType<StoryWorld>();
            Assert.IsNotNull(world, "StoryWorld in scene");
            yield return WaitUntil(() => world.IsReady, "StoryWorld is ready");

            world.Progress.StartNewStory();
            world.RefreshAll(false);
            yield return null;

            var panels = new Dictionary<string, StoryPanel>();
            foreach (StoryPanel p in world.Panels) panels[p.panelId] = p;

            var doors = new Dictionary<string, StoryDoor>();
            foreach (StoryDoor d in UnityEngine.Object.FindObjectsByType<StoryDoor>(FindObjectsInactive.Include, FindObjectsSortMode.None))
                doors[d.name] = d;

            var sets = new Dictionary<string, StorySet>();
            foreach (StorySet s in UnityEngine.Object.FindObjectsByType<StorySet>(FindObjectsInactive.Include, FindObjectsSortMode.None))
                sets[s.name] = s;

            Action<string[]> solveAll = ids =>
            {
                foreach (string id in ids) world.Progress.SolveStoryPanel(id);
                world.RefreshAll(false);
            };

            // 1. Minute-1 Central Hub ramp: E1 -> HB1 -> HB2 -> HB3 -> H1, and H1 -> C0 -> B2.
            Assert.IsFalse(panels["HB1"].IsPowered, "HB1 waits for E1");
            Assert.IsFalse(panels["H1"].IsPowered, "H1 unpowered at start");
            solveAll(new[] { "E1" });
            Assert.IsTrue(panels["HB1"].IsPowered, "E1 powers HB1");
            Assert.IsFalse(panels["HB2"].IsPowered, "HB2 waits for HB1");
            Assert.IsFalse(panels["H1"].IsPowered, "H1 waits for HB1..HB3");

            solveAll(new[] { "HB1", "HB2" });
            Assert.IsTrue(panels["HB3"].IsPowered, "HB3 powered after HB2");
            Assert.IsFalse(panels["H1"].IsPowered, "H1 still unpowered until HB3 is solved");

            // Visual Route (AND) vs Branch (OR) target signifiers on HB2 vs HB3.
            world.Screen.Open(panels["HB2"], x => { }, () => { });
            yield return null;
            Assert.IsFalse(world.Screen.Board.TargetsAlternate, "Route targets pulse in unison (AND)");
            Assert.AreEqual(StoryPanel.RouteColor, world.Screen.Board.GetCell(new Pos(1, 3)).TargetColor, "Route targets use amber-orange");
            world.Screen.Close();
            yield return null;

            world.Screen.Open(panels["HB3"], x => { }, () => { });
            yield return null;
            Assert.IsTrue(world.Screen.Board.TargetsAlternate, "Branch targets pulse alternately (OR)");
            Assert.AreEqual(StoryPanel.BranchColor, world.Screen.Board.GetCell(new Pos(1, 3)).TargetColor, "Branch targets use royal violet");
            world.Screen.Close();
            yield return null;

            solveAll(new[] { "HB3" });
            Assert.IsTrue(sets["Set_HubPrimer"].IsComplete(world.Progress), "Set_HubPrimer complete");
            Assert.IsTrue(panels["H1"].IsPowered, "H1 powered once HB1..HB3 are solved");
            Assert.IsFalse(panels["C0"].IsPowered, "C0 waits for H1");
            Assert.IsFalse(panels["B2"].IsPowered, "B2 waits for C0");

            solveAll(new[] { "H1" });
            Assert.IsTrue(panels["C0"].IsPowered, "C0 powered by H1");
            Assert.IsFalse(panels["B2"].IsPowered, "B2 still unpowered until Rotator primer C0 is solved");
            solveAll(new[] { "C0" });
            Assert.IsTrue(panels["B2"].IsPowered, "B2 powered once C0 is solved");

            // 2. South Gallery gating: Sleepers (including S1B) opens West One-Way Glass, while East Echoes (Door_Gallery_SleepersE + K0)
            //    waits for BOTH Set_GallerySleepers AND Set_GalleryOneWay; Cog & Wedge Q1 waits for TW1 -> TW2 -> CR0.
            solveAll(new[] { "M1", "M2", "S1", "S2", "S3", "S4" });
            Assert.IsFalse(sets["Set_GallerySleepers"].IsComplete(world.Progress), "Set_GallerySleepers requires S1B too");
            Assert.IsFalse(doors["Door_Gallery_Sleepers"].IsOpen, "West gallery door waits for S1B");
            solveAll(new[] { "S1B" });
            Assert.IsTrue(sets["Set_GallerySleepers"].IsComplete(world.Progress), "Set_GallerySleepers complete with S1B");
            Assert.IsTrue(doors["Door_Gallery_Sleepers"].IsOpen, "One-Way Glass door opens after Sleepers");
            Assert.IsFalse(doors["Door_Gallery_SleepersE"].IsOpen, "Echoes door still waits for Set_GalleryOneWay");
            Assert.IsFalse(panels["K0"].IsPowered, "K0 still unpowered until One-Way Glass is also complete");

            solveAll(new[] { "D1", "D2", "D3", "D4", "D5" });
            Assert.IsTrue(sets["Set_GalleryOneWay"].IsComplete(world.Progress));
            Assert.IsTrue(doors["Door_Gallery_SleepersE"].IsOpen, "Door_Gallery_SleepersE opens once both Sleepers and One-Way Glass are complete");
            Assert.IsTrue(panels["K0"].IsPowered, "K0 powered once both Sleepers and One-Way Glass are complete");
            Assert.IsFalse(panels["K1"].IsPowered, "K1 waits for tunnel primer K0");
            solveAll(new[] { "K0", "K1", "K2", "K3", "K4", "K5" });
            Assert.IsTrue(doors["Door_Gallery_Echo"].IsOpen);
            Assert.IsTrue(panels["TW1"].IsPowered, "TW1 powered after K5");
            Assert.IsFalse(panels["Q1"].IsPowered, "Q1 waits for Set_WedgePrimer (TW1 -> TW2 -> CR0)");
            solveAll(new[] { "TW1", "TW2", "CR0" });
            Assert.IsTrue(sets["Set_WedgePrimer"].IsComplete(world.Progress));
            Assert.IsTrue(panels["Q1"].IsPowered, "Q1 powered once TW1..CR0 are solved");

            // 3. Pure Prism Spoke gating: 9x9 XP1 waits for 5-panel Set_PrismPrimer (SP1 -> SP2 -> SP3 -> NC1 -> NC2).
            solveAll(new[] { "R1", "R2", "R3", "R4" });
            Assert.IsTrue(panels["SP1"].IsPowered, "SP1 powered once Relay is complete");
            Assert.IsFalse(panels["XP1"].IsPowered, "XP1 unpowered until Set_PrismPrimer is complete");
            solveAll(new[] { "SP1", "SP2", "SP3", "NC1" });
            Assert.IsFalse(panels["XP1"].IsPowered, "XP1 still waits for NC2");
            solveAll(new[] { "NC2" });
            Assert.IsTrue(sets["Set_PrismPrimer"].IsComplete(world.Progress));
            Assert.IsTrue(panels["XP1"].IsPowered, "XP1 powered once Set_PrismPrimer is complete");

            // 4. Grand Finale gating: Singularity Core (Door_Star_Singularity + XC1) waits for Set_Star_SouthTriad as well as North/East sets.
            solveAll(new[] { "XCP1", "XCP2", "XCP3", "XRP1", "XRP2", "XRP3", "XRC1", "XRC2", "XRC3" });
            Assert.IsFalse(doors["Door_Star_Singularity"].IsOpen, "Door_Star_Singularity stays closed until Set_Star_SouthTriad is complete");
            Assert.IsFalse(panels["XC1"].IsPowered, "XC1 stays unpowered until Set_Star_SouthTriad is complete");

            solveAll(new[] { "ST1", "ST2", "ST3" });
            Assert.IsTrue(sets["Set_Star_SouthTriad"].IsComplete(world.Progress));
            Assert.IsTrue(doors["Door_Star_Singularity"].IsOpen, "Door_Star_Singularity opens once all 4 confluence/intersection sets are complete");
            Assert.IsTrue(panels["XC1"].IsPowered, "XC1 powers up once Set_Star_SouthTriad is also complete");
        }
    }
}
