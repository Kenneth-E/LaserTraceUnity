using System;
using System.Collections.Generic;
using System.IO;
using LaserTrace.Core;
using LaserTrace.Presentation;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;

namespace LaserTrace.EditorTools
{
    /// <summary>
    /// Builds the three MVP scenes (Boot, Menu, Game) from code: <b>LaserTrace > Build MVP Scenes</b>.
    /// Re-running it regenerates the scenes from scratch, so tweak the layout here (or edit the scenes and stop re-running it).
    /// Headless: <c>Unity -batchmode -projectPath ... -executeMethod LaserTrace.EditorTools.LaserTraceSceneBuilder.BuildAllBatch -quit</c>
    /// </summary>
    public static class LaserTraceSceneBuilder
    {
        private const string ScenesFolder = "Assets/Scenes";
        private const string BootPath = ScenesFolder + "/Boot.unity";
        private const string MenuPath = ScenesFolder + "/Menu.unity";
        private const string FacilityPath = ScenesFolder + "/Facility.unity";
        private const string GamePath = ScenesFolder + "/Game.unity";
        private const string PuzzlesFolder = "Assets/Levels/StoryPuzzles";
        private const string FontPath = "Assets/Art/Fonts/VCR_OSD_MONO.ttf";
        private const string LevelsPath = "Assets/Levels/grids.json";
        private const string InputActionsPath = "Assets/InputSystem_Actions.inputactions";
        private const string SpritesFolder = "Assets/Art/Sprites";
        private const string NotesFolder = "Assets/Audio/SynthNotes";
        private const string GameAssetsPath = "Assets/Resources/GameAssets.asset";

        // Ascending pitch, exactly the order the original app played them in.
        private static readonly string[] NoteNames =
        {
            "C3_Synth", "C3_Sharp_Synth", "D3_Synth", "D3_Sharp_Synth", "E3_Synth", "F3_Synth", "F3_Sharp_Synth",
            "G3_Synth", "G3_Sharp_Synth", "A3_Synth", "A3_Sharp_Synth", "B3_Synth", "C4_Synth"
        };

        private static readonly Vector2 Center = new Vector2(0.5f, 0.5f);

        [MenuItem("LaserTrace/Build MVP Scenes")]
        public static void BuildAllMenu()
        {
            bool exists = File.Exists(BootPath) || File.Exists(MenuPath) || File.Exists(GamePath);
            if (exists && !EditorUtility.DisplayDialog("Build MVP scenes",
                    "This regenerates Boot, Menu and Game from scratch and overwrites any edits you made to them. Continue?", "Rebuild", "Cancel"))
                return;
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            BuildAll();
            EditorUtility.DisplayDialog("Build MVP scenes", "Done. Open Assets/Scenes/Boot.unity and press Play.", "OK");
        }

        [MenuItem("LaserTrace/Rebuild Game Assets")]
        public static void RebuildGameAssetsMenu()
        {
            AssetDatabase.Refresh();
            BuildGameAssets();
            EditorUtility.DisplayDialog("Game assets", "Sprites and sounds are wired into Resources/GameAssets.", "OK");
        }

        /// <summary>Batch-mode entry point (no dialogs).</summary>
        public static void BuildAllBatch()
        {
            BuildAll();
        }

        public static void BuildAll()
        {
            Directory.CreateDirectory(ScenesFolder);
            AssetDatabase.Refresh();

            Font font = AssetDatabase.LoadAssetAtPath<Font>(FontPath);
            if (font == null)
            {
                Debug.LogWarning("Font not found at " + FontPath + "; using Unity's built-in font.");
                font = UiFactory.FallbackFont();
            }

            var levels = AssetDatabase.LoadAssetAtPath<TextAsset>(LevelsPath);
            if (levels == null) throw new FileNotFoundException("Level data not found at " + LevelsPath);

            BuildGameAssets();
            BuildBoot(font, levels);
            BuildMenu(font);
            BuildFacility(font);
            BuildGame(font);

            EditorBuildSettings.scenes = new[]
            {
                new EditorBuildSettingsScene(BootPath, true),
                new EditorBuildSettingsScene(MenuPath, true),
                new EditorBuildSettingsScene(FacilityPath, true),
                new EditorBuildSettingsScene(GamePath, true)
            };
            AssetDatabase.SaveAssets();
            Debug.Log("LaserTrace: built Boot, Menu and Game scenes.");
        }

        // ------------------------------------------------------------------ art and sound

        /// <summary>Makes the ported PNGs import as sprites, then (re)builds Resources/GameAssets pointing at sprites and sounds.</summary>
        private static void BuildGameAssets()
        {
            ConfigureSprites();

            Directory.CreateDirectory("Assets/Resources");
            var assets = AssetDatabase.LoadAssetAtPath<GameAssets>(GameAssetsPath);
            if (assets == null)
            {
                assets = ScriptableObject.CreateInstance<GameAssets>();
                AssetDatabase.CreateAsset(assets, GameAssetsPath);
            }

            assets.cellCenter = LoadSprite("Grid_Cell_Center");
            assets.cellEdge = LoadSprite("Grid_Cell_Edge");
            assets.cellStart = LoadSprite("Grid_Cell_Start");
            assets.bumper = LoadSprite("Bumper");
            assets.activatedBumperInactive = LoadSprite("Activated_Bumper_1");
            assets.activatedBumperActive = LoadSprite("Activated_Bumper_2");
            assets.directionalBumper = LoadSprite("Directional_Bumper");
            assets.triangleBumper = LoadSprite("Triangle_Bumper");
            assets.tunnel = LoadSprite("Tunnel");
            assets.rotator = LoadSprite("Rotator");
            assets.counterRotator = LoadSprite("Rotator_Counter");
            assets.splitter = LoadSprite("Splitter");
            assets.wall = LoadSprite("Wall");
            assets.teleporters = new[]
            {
                LoadSprite("Teleporter_One"), LoadSprite("Teleporter_Two"), LoadSprite("Teleporter_Three"),
                LoadSprite("Teleporter_Four"), LoadSprite("Teleporter_Five")
            };

            assets.synthNotes = new AudioClip[NoteNames.Length];
            for (int i = 0; i < NoteNames.Length; i++)
            {
                string path = NotesFolder + "/" + NoteNames[i] + ".mp3";
                assets.synthNotes[i] = AssetDatabase.LoadAssetAtPath<AudioClip>(path);
                if (assets.synthNotes[i] == null) throw new FileNotFoundException("Missing sound " + path);
            }

            EditorUtility.SetDirty(assets);
            AssetDatabase.SaveAssets();
            Debug.Log("LaserTrace: game assets ready (tile art: " + assets.HasTileArt + ", notes: " + assets.synthNotes.Length + ").");
        }

        private static void ConfigureSprites()
        {
            foreach (string guid in AssetDatabase.FindAssets("t:Texture2D", new[] { SpritesFolder }))
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                var importer = AssetImporter.GetAtPath(path) as TextureImporter;
                if (importer == null) continue;

                bool changed = false;
                if (importer.textureType != TextureImporterType.Sprite) { importer.textureType = TextureImporterType.Sprite; changed = true; }
                if (importer.spriteImportMode != SpriteImportMode.Single) { importer.spriteImportMode = SpriteImportMode.Single; changed = true; }
                if (importer.mipmapEnabled) { importer.mipmapEnabled = false; changed = true; }
                if (!importer.alphaIsTransparency) { importer.alphaIsTransparency = true; changed = true; }
                if (importer.filterMode != FilterMode.Bilinear) { importer.filterMode = FilterMode.Bilinear; changed = true; }
                bool isFloorOrGrid = path.Contains("Env_Floor") || path.Contains("Env_VoidGrid");
                bool isWall = path.Contains("Env_Wall");
                if (isFloorOrGrid || isWall || path.Contains("Env_Door") || path.Contains("Env_Cable"))
                {
                    float targetPpu = isFloorOrGrid ? 64f : (isWall ? 80f : importer.spritePixelsToUnits);
                    var settings = new TextureImporterSettings();
                    importer.ReadTextureSettings(settings);
                    settings.spriteMeshType = SpriteMeshType.FullRect;
                    settings.wrapMode = TextureWrapMode.Repeat;
                    importer.SetTextureSettings(settings);
                    importer.wrapMode = TextureWrapMode.Repeat;
                    importer.filterMode = FilterMode.Point;
                    if (Mathf.Abs(importer.spritePixelsToUnits - targetPpu) > 0.01f)
                        importer.spritePixelsToUnits = targetPpu;
                    changed = true;
                }
                if (changed) importer.SaveAndReimport();
            }
        }

        private static Sprite LoadSprite(string name)
        {
            string path = SpritesFolder + "/" + name + ".png";
            var sprite = AssetDatabase.LoadAssetAtPath<Sprite>(path);
            if (sprite == null) throw new FileNotFoundException("Missing sprite " + path + " (is it imported as a Sprite?)");
            return sprite;
        }

        // ------------------------------------------------------------------ Boot

        private static void BuildBoot(Font font, TextAsset levels)
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            MakeCamera();
            Canvas canvas = MakeCanvas();

            Text status = UiFactory.Label(canvas.transform, "StatusText", "LOADING...", 56, Theme.Yellow, font, Center, Vector2.zero, new Vector2(1600f, 300f), TextAnchor.MiddleCenter, true);

            var boot = new GameObject("Boot").AddComponent<BootController>();
            Wire(boot, "levelData", levels);
            Wire(boot, "statusText", status);

            EditorSceneManager.SaveScene(scene, BootPath);
        }

        // ------------------------------------------------------------------ Menu

        private static void BuildMenu(Font font)
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            MakeCamera();
            Canvas canvas = MakeCanvas();
            MakeEventSystem();

            // ---- main panel (Facility-focused Home screen: Continue, New Game, Archive, Quit; no subtitle slogan)
            RectTransform main = UiFactory.Stretch(UiFactory.Create("MainPanel", canvas.transform));

            Text title = UiFactory.Label(main, "Title", "LASER TRACE", 150, Theme.Yellow, font, Center, new Vector2(0f, 300f), new Vector2(1700f, 200f));
            UiFactory.AddGlow(title, new Color(1f, 0.5f, 0.1f, 0.7f));

            Text lContinue, lNewGame, lArchive, lQuit;
            Button continueBtn = UiFactory.MakeButton(main, "ContinueButton", "CONTINUE", font, 46, Theme.ButtonGreen, Center, new Vector2(0f, 85f), new Vector2(560f, 94f), out lContinue);
            Button newGameBtn = UiFactory.MakeButton(main, "NewGameButton", "NEW GAME", font, 46, Theme.ButtonBlue, Center, new Vector2(0f, -25f), new Vector2(560f, 94f), out lNewGame);
            Button archiveBtn = UiFactory.MakeButton(main, "ArchiveButton", "ARCHIVE", font, 40, new Color(0.32f, 0.24f, 0.58f, 1f), Center, new Vector2(0f, -135f), new Vector2(560f, 86f), out lArchive);
            Button quit = UiFactory.MakeButton(main, "QuitButton", "QUIT", font, 38, Theme.ButtonRed, Center, new Vector2(0f, -240f), new Vector2(560f, 78f), out lQuit);

            // Dev shortcut: opens the Panel Studio level editor (only shown when playing inside the Unity Editor)
            Text lEditor;
            Button levelEditor = UiFactory.MakeButton(main, "LevelEditorButton", "LEVEL EDITOR", font, 28, new Color(0.35f, 0.22f, 0.65f, 1f),
                new Vector2(1f, 1f), new Vector2(-40f, -40f), new Vector2(340f, 64f), out lEditor);
            ((RectTransform)levelEditor.transform).pivot = new Vector2(1f, 1f);
            Text lSound;
            Button sound = UiFactory.MakeButton(main, "SoundButton", "SOUND: ON", font, 26, Theme.ButtonGrey,
                new Vector2(1f, 0f), new Vector2(-40f, 40f), new Vector2(360f, 64f), out lSound);
            ((RectTransform)sound.transform).pivot = new Vector2(1f, 0f);

            // ---- archive panel (all non-Facility arcade game modes)
            RectTransform archive = UiFactory.Stretch(UiFactory.Create("ArchivePanel", canvas.transform));
            Text archTitle = UiFactory.Label(archive, "Title", "ARCHIVE", 110, Theme.Yellow, font, Center, new Vector2(0f, 340f), new Vector2(1500f, 150f));
            UiFactory.AddGlow(archTitle, new Color(1f, 0.5f, 0.1f, 0.7f));

            Text l1, l2, l4, lr, lh, lArchBack;
            Button campaign = UiFactory.MakeButton(archive, "CampaignButton", "CAMPAIGN", font, 38, Theme.ButtonBlue, Center, new Vector2(-185f, 95f), new Vector2(340f, 92f), out l1);
            Button route = UiFactory.MakeButton(archive, "RouteButton", "ROUTE IT", font, 38, new Color(0.45f, 0.20f, 0.60f, 1f), Center, new Vector2(185f, 95f), new Vector2(340f, 92f), out lr);
            Button challenge = UiFactory.MakeButton(archive, "ChallengeButton", "CHALLENGE", font, 38, Theme.ButtonGreen, Center, new Vector2(-185f, -20f), new Vector2(340f, 92f), out l2);
            Button hidden = UiFactory.MakeButton(archive, "HiddenButton", "DEDUCE IT", font, 38, new Color(0.30f, 0.25f, 0.62f, 1f), Center, new Vector2(185f, -20f), new Vector2(340f, 92f), out lh);
            Text best = UiFactory.Label(archive, "ChallengeBest", "", 28, Theme.Cyan, font, Center, new Vector2(0f, -125f), new Vector2(1400f, 40f));
            Button unlock = UiFactory.MakeButton(archive, "UnlockAllButton", "UNLOCK ALL LEVELS: OFF", font, 26, Theme.ButtonGrey,
                Center, new Vector2(0f, -205f), new Vector2(540f, 68f), out l4);
            Button archiveBack = UiFactory.MakeButton(archive, "ArchiveBackButton", "BACK", font, 44, Theme.ButtonRed, Center, new Vector2(0f, -330f), new Vector2(420f, 92f), out lArchBack);
            archive.gameObject.SetActive(false);

            // ---- level select panel
            RectTransform select = UiFactory.Stretch(UiFactory.Create("LevelSelectPanel", canvas.transform));
            Text selectTitle = UiFactory.Label(select, "Title", "SELECT LEVEL", 100, Theme.Yellow, font, Center, new Vector2(0f, 410f), new Vector2(1700f, 130f));
            UiFactory.AddGlow(selectTitle, new Color(1f, 0.5f, 0.1f, 0.7f));
            Text setText = UiFactory.Label(select, "SetText", "SET 1 OF 3", 48, Theme.Yellow, font, Center, new Vector2(0f, 320f), new Vector2(1200f, 60f));
            Text starsText = UiFactory.Label(select, "StarsText", "", 36, Theme.White, font, Center, new Vector2(0f, 265f), new Vector2(1200f, 50f));
            Text hintText = UiFactory.Label(select, "HintText", "", 30, Theme.Orange, font, Center, new Vector2(0f, 215f), new Vector2(1700f, 50f));

            RectTransform container = UiFactory.Place(UiFactory.Create("LevelContainer", select), Center, new Vector2(0f, -30f), new Vector2(1560f, 380f));

            Text lp, ln, lb;
            Button previous = UiFactory.MakeButton(select, "PreviousSet", "<", font, 80, Theme.ButtonBlue, Center, new Vector2(-860f, -30f), new Vector2(120f, 160f), out lp);
            Button next = UiFactory.MakeButton(select, "NextSet", ">", font, 80, Theme.ButtonBlue, Center, new Vector2(860f, -30f), new Vector2(120f, 160f), out ln);
            Button back = UiFactory.MakeButton(select, "BackButton", "BACK", font, 48, Theme.ButtonRed, Center, new Vector2(0f, -360f), new Vector2(420f, 100f), out lb);
            select.gameObject.SetActive(false);

            var menu = new GameObject("Menu").AddComponent<MenuController>();
            Wire(menu, "mainPanel", main.gameObject);
            Wire(menu, "continueButton", continueBtn);
            Wire(menu, "continueButtonLabel", lContinue);
            Wire(menu, "newGameButton", newGameBtn);
            Wire(menu, "newGameButtonLabel", lNewGame);
            Wire(menu, "archiveButton", archiveBtn);
            Wire(menu, "archivePanel", archive.gameObject);
            Wire(menu, "archiveBackButton", archiveBack);
            Wire(menu, "campaignButton", campaign);
            Wire(menu, "challengeButton", challenge);
            Wire(menu, "routeButton", route);
            Wire(menu, "hiddenButton", hidden);
            Wire(menu, "levelSelectTitle", selectTitle);
            Wire(menu, "quitButton", quit);
            Wire(menu, "levelEditorButton", levelEditor);
            Wire(menu, "unlockAllButton", unlock);
            Wire(menu, "unlockAllLabel", l4);
            Wire(menu, "soundButton", sound);
            Wire(menu, "soundLabel", lSound);
            Wire(menu, "challengeBestText", best);
            Wire(menu, "levelSelectPanel", select.gameObject);
            Wire(menu, "levelContainer", container);
            Wire(menu, "setText", setText);
            Wire(menu, "starsText", starsText);
            Wire(menu, "hintText", hintText);
            Wire(menu, "previousSetButton", previous);
            Wire(menu, "nextSetButton", next);
            Wire(menu, "backButton", back);
            Wire(menu, "font", font);

            EditorSceneManager.SaveScene(scene, MenuPath);
        }

        // ------------------------------------------------------------------ Facility (The Witness Exploration Mode)

        private static Dictionary<string, StoryPuzzleAsset> EnsureStarterPuzzleAssets()
        {
            Directory.CreateDirectory(PuzzlesFolder);
            var result = new Dictionary<string, StoryPuzzleAsset>(StringComparer.OrdinalIgnoreCase);
            foreach (StoryStarterPanel starter in StoryStarter.Panels)
            {
                string path = PuzzlesFolder + "/" + starter.Id + ".asset";
                var asset = AssetDatabase.LoadAssetAtPath<StoryPuzzleAsset>(path);
                if (asset == null)
                {
                    asset = ScriptableObject.CreateInstance<StoryPuzzleAsset>();
                    asset.kind = starter.Kind;
                    asset.note = starter.Note;
                    asset.rows = (string[])starter.Rows.Clone();
                    AssetDatabase.CreateAsset(asset, path);
                }
                else if (!starter.Placeholder && asset.note != null && (asset.note.StartsWith("PLACEHOLDER", StringComparison.Ordinal) || asset.note.StartsWith("Finale 'Prism' (idea PT1)", StringComparison.Ordinal)))
                {
                    // The starter content has since been authored for real; upgrade an untouched placeholder asset.
                    // (Assets you have edited and re-noted are never overwritten.)
                    asset.kind = starter.Kind;
                    asset.note = starter.Note;
                    asset.rows = (string[])starter.Rows.Clone();
                    EditorUtility.SetDirty(asset);
                }
                result[starter.Id] = asset;
            }
            AssetDatabase.SaveAssets();
            return result;
        }

        private static GameObject MakeFloor(Transform parent, string name, Vector2 pos, Vector2 size, Sprite sprite, Color? tint = null)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.position = new Vector3(pos.x, pos.y, 0f);
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = sprite;
            sr.color = tint ?? Color.white;
            sr.drawMode = SpriteDrawMode.Tiled;
            sr.tileMode = SpriteTileMode.Continuous;
            sr.size = size;
            sr.sortingOrder = 1;
            return go;
        }

        private static GameObject MakeWall(Transform parent, string name, Vector2 pos, Vector2 size, Sprite sprite)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.position = new Vector3(pos.x, pos.y, 0f);
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = sprite;
            sr.color = Color.white;
            sr.drawMode = SpriteDrawMode.Tiled;
            sr.tileMode = SpriteTileMode.Continuous;
            sr.size = size;
            sr.sortingOrder = 3;
            var col = go.AddComponent<BoxCollider2D>();
            col.size = size;
            return go;
        }

        /// <summary>Flat coloured floor marker (order 1, z slightly in front of the floor tiles).</summary>
        private static GameObject MakeFloorMark(Transform parent, string name, Vector2 pos, Vector2 size, Sprite white, Color color)
        {
            GameObject go = MakeFloor(parent, name, pos, size, white, color);
            go.transform.position = new Vector3(pos.x, pos.y, -0.002f);
            return go;
        }

        /// <summary>B5 "aha" spot: a floor ring (bright rim, dark centre, white dot) where the panels / cables of a set line up.</summary>
        private static void MakeAhaRing(Transform parent, string name, Vector2 pos)
        {
            Sprite circle = LoadSprite("Circle");
            Action<string, float, Color, float> disc = (n, diameter, color, z) =>
            {
                var go = new GameObject(n);
                go.transform.SetParent(parent, false);
                go.transform.position = new Vector3(pos.x, pos.y, z);
                float s = diameter / Mathf.Max(0.01f, circle.bounds.size.x);
                go.transform.localScale = new Vector3(s, s, 1f);
                var sr = go.AddComponent<SpriteRenderer>();
                sr.sprite = circle;
                sr.color = color;
                sr.sortingOrder = 1;
            };
            disc(name + "_Rim", 1.7f, new Color(0.85f, 0.95f, 1f, 0.34f), -0.002f);
            disc(name + "_Core", 1.35f, new Color(0.04f, 0.06f, 0.10f, 0.55f), -0.003f);
            disc(name + "_Dot", 0.2f, new Color(1f, 1f, 1f, 0.7f), -0.004f);
        }

        /// <summary>B2 window: an opening in a wall. The glass is decor only; a separate invisible blocker keeps the room closed.</summary>
        private static void MakeWindow(Transform parent, string name, Vector2 pos, Vector2 size, Sprite white, Color glass)
        {
            var glassGo = new GameObject(name + "_Glass");
            glassGo.transform.SetParent(parent, false);
            glassGo.transform.position = new Vector3(pos.x, pos.y, 0f);
            var sr = glassGo.AddComponent<SpriteRenderer>();
            sr.sprite = white;
            sr.drawMode = SpriteDrawMode.Sliced;
            sr.size = size;
            sr.color = glass;
            sr.sortingOrder = 4;
            var blocker = new GameObject(name + "_Blocker");
            blocker.transform.SetParent(parent, false);
            blocker.transform.position = new Vector3(pos.x, pos.y, 0f);
            blocker.AddComponent<BoxCollider2D>().size = size;
            bool horizontal = size.x >= size.y;
            Color frame = new Color(0.55f, 0.65f, 0.75f, 1f);
            for (int side = -1; side <= 1; side += 2)
            {
                var bar = new GameObject(name + "_Frame" + (side < 0 ? "A" : "B"));
                bar.transform.SetParent(parent, false);
                Vector2 off = horizontal ? new Vector2(side * (size.x * 0.5f), 0f) : new Vector2(0f, side * (size.y * 0.5f));
                bar.transform.position = new Vector3(pos.x + off.x, pos.y + off.y, 0f);
                var bsr = bar.AddComponent<SpriteRenderer>();
                bsr.sprite = white;
                bsr.drawMode = SpriteDrawMode.Sliced;
                bsr.size = horizontal ? new Vector2(0.14f, size.y) : new Vector2(size.x, 0.14f);
                bsr.color = frame;
                bsr.sortingOrder = 4;
            }
        }

        private static StoryPanel MakePanel(Transform parent, string id, string wing, Vector2 pos, StoryPuzzleAsset puzzle, StoryPanel[] poweredBy, Sprite kioskSprite, Sprite screenSprite)
        {
            var go = new GameObject("Panel_" + id);
            go.transform.SetParent(parent, false);
            go.transform.position = new Vector3(pos.x, pos.y, 0f);

            var frameSr = go.AddComponent<SpriteRenderer>();
            frameSr.sprite = kioskSprite;
            frameSr.color = Color.white;
            frameSr.sortingOrder = 5;

            var col = go.AddComponent<BoxCollider2D>();
            col.size = new Vector2(0.46f, 0.36f);
            col.offset = new Vector2(0f, -0.10f);

            var trimGo = new GameObject("ModeTrim");
            trimGo.transform.SetParent(go.transform, false);
            trimGo.transform.localPosition = new Vector3(0f, 0.15f, 0f);
            var trimSr = trimGo.AddComponent<SpriteRenderer>();
            trimSr.sprite = screenSprite;
            trimSr.drawMode = SpriteDrawMode.Sliced;
            trimSr.size = new Vector2(0.75f, 0.55f);
            trimSr.color = StoryPanel.ColorForKind(puzzle != null ? puzzle.kind : StoryPanelKind.Predict);
            trimSr.sortingOrder = 6;

            var screenGo = new GameObject("Screen");
            screenGo.transform.SetParent(go.transform, false);
            screenGo.transform.localPosition = new Vector3(0f, 0.15f, 0f);
            var screenSr = screenGo.AddComponent<SpriteRenderer>();
            screenSr.sprite = screenSprite;
            screenSr.drawMode = SpriteDrawMode.Sliced;
            screenSr.size = new Vector2(0.65f, 0.45f);
            screenSr.color = StoryPanel.OffColor;
            screenSr.sortingOrder = 7;

            var prevGo = new GameObject("Preview");
            prevGo.transform.SetParent(go.transform, false);
            prevGo.transform.localPosition = new Vector3(0f, 0.15f, 0f);
            var prevSr = prevGo.AddComponent<SpriteRenderer>();
            prevSr.sortingOrder = 8;

            var glowGo = new GameObject("Glow");
            glowGo.transform.SetParent(go.transform, false);
            glowGo.transform.localPosition = new Vector3(0f, 0.15f, 0f);
            var glowLight = glowGo.AddComponent<Light2D>();
            glowLight.lightType = Light2D.LightType.Point;
            glowLight.pointLightOuterRadius = 3.5f;
            glowLight.pointLightInnerRadius = 0.5f;
            glowLight.intensity = 1.2f;
            glowLight.color = StoryPanel.ColorForKind(puzzle != null ? puzzle.kind : StoryPanelKind.Predict);

            var panel = go.AddComponent<StoryPanel>();
            panel.panelId = id;
            panel.wing = wing;
            panel.puzzle = puzzle;
            panel.poweredBy = poweredBy ?? new StoryPanel[0];
            panel.interactRange = 1.35f;

            Wire(panel, "screen", screenSr);
            Wire(panel, "preview", prevSr);
            Wire(panel, "glow", glowLight);
            Wire(panel, "modeTrim", trimSr);

            return panel;
        }

        /// <summary>A button that shows only a white icon (tinted by the button colour) and no text at all.</summary>
        private static Button MakeIconButton(Transform parent, string name, Sprite icon, Color background, Vector2 position, Vector2 size, float iconScale, out Image iconImage)
        {
            Text label;
            Button button = UiFactory.MakeButton(parent, name, "", null, 20, background, Center, position, size, out label);
            UnityEngine.Object.DestroyImmediate(label.gameObject);
            float side = Mathf.Min(size.x, size.y) * iconScale;
            RectTransform rt = UiFactory.Place(UiFactory.Create("Icon", button.transform), Center, Vector2.zero, new Vector2(side, side));
            iconImage = UiFactory.AddImage(rt, Color.white, icon);
            return button;
        }

        /// <summary>A group of related panels with a row of small lights on the wall (one per member) that fill in as they are solved.</summary>
        private static StorySet MakeSet(Transform parent, string name, string title, StoryPanel[] members, Vector2 pipOrigin, Color lit, Sprite pipSprite)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.position = new Vector3(pipOrigin.x, pipOrigin.y, 0f);
            var set = go.AddComponent<StorySet>();
            set.title = title;
            set.members = members;
            set.litColor = lit;

            var pips = new SpriteRenderer[members.Length];
            for (int i = 0; i < members.Length; i++)
            {
                var pipGo = new GameObject("Pip_" + i);
                pipGo.transform.SetParent(go.transform, false);
                pipGo.transform.localPosition = new Vector3(i * 0.42f, 0f, 0f);
                var sr = pipGo.AddComponent<SpriteRenderer>();
                sr.sprite = pipSprite;
                sr.drawMode = SpriteDrawMode.Sliced;
                sr.size = new Vector2(0.28f, 0.28f);
                sr.color = StorySet.PipOffColor;
                sr.sortingOrder = 5;
                pips[i] = sr;
                members[i].set = set;
            }

            var so = new SerializedObject(set);
            SerializedProperty prop = so.FindProperty("pips");
            prop.arraySize = pips.Length;
            for (int i = 0; i < pips.Length; i++) prop.GetArrayElementAtIndex(i).objectReferenceValue = pips[i];
            so.ApplyModifiedPropertiesWithoutUndo();
            return set;
        }

        private static StoryDoor MakeDoor(Transform parent, string name, Vector2 pos, Vector2 size, StoryPanel[] requires, Sprite doorSprite)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.position = new Vector3(pos.x, pos.y, 0f);

            var door = go.AddComponent<StoryDoor>();
            door.requires = requires ?? new StoryPanel[0];

            var slabGo = new GameObject("Slab");
            slabGo.transform.SetParent(go.transform, false);
            var slabSr = slabGo.AddComponent<SpriteRenderer>();
            slabSr.sprite = doorSprite;
            slabSr.drawMode = SpriteDrawMode.Tiled;
            slabSr.tileMode = SpriteTileMode.Continuous;
            slabSr.size = size;
            slabSr.color = Color.white;
            slabSr.sortingOrder = 7;

            var col = slabGo.AddComponent<BoxCollider2D>();
            col.size = size;

            var indGo = new GameObject("Indicator");
            indGo.transform.SetParent(go.transform, false);
            indGo.transform.localPosition = new Vector3(0f, 0f, 0f);
            var indLight = indGo.AddComponent<Light2D>();
            indLight.lightType = Light2D.LightType.Point;
            indLight.pointLightOuterRadius = 3f;
            indLight.pointLightInnerRadius = 0.5f;
            indLight.intensity = 1.5f;
            indLight.color = new Color(1f, 0.2f, 0.2f);

            Wire(door, "slab", slabSr);
            Wire(door, "blocker", col);
            Wire(door, "indicator", indLight);

            return door;
        }

        /// <summary>Right-angle route between two zigzag panels: drop straight to the next panel's row, then run along it (no diagonals, no crossings).</summary>
        private static Vector2[] Elbow(Vector2 from, Vector2 to)
        {
            if (Mathf.Approximately(from.y, to.y) || Mathf.Approximately(from.x, to.x)) return new[] { from, to };
            return new[] { from, new Vector2(from.x, to.y), to };
        }

        private static StoryCable MakeCable(Transform parent, string name, StoryPanel source, Vector2[] waypoints, Sprite cableSprite, Light2D endLight = null)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var cable = go.AddComponent<StoryCable>();
            cable.source = source;

            var segments = new List<SpriteRenderer>();
            const float step = 0.7f;
            for (int i = 0; i < waypoints.Length - 1; i++)
            {
                Vector2 a = waypoints[i];
                Vector2 b = waypoints[i + 1];
                float dist = Vector2.Distance(a, b);
                int count = Mathf.Max(1, Mathf.RoundToInt(dist / step));
                Vector2 dir = (b - a).normalized;
                float segLen = dist / count;
                float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;

                for (int s = 0; s < count; s++)
                {
                    Vector2 p = a + dir * ((s + 0.5f) * segLen);
                    var segGo = new GameObject("Seg_" + segments.Count);
                    segGo.transform.SetParent(go.transform, false);
                    segGo.transform.position = new Vector3(p.x, p.y, 0f);
                    segGo.transform.rotation = Quaternion.Euler(0f, 0f, angle);

                    var sr = segGo.AddComponent<SpriteRenderer>();
                    sr.sprite = cableSprite;
                    sr.drawMode = SpriteDrawMode.Sliced;
                    sr.size = new Vector2(segLen * 0.95f, 0.22f);
                    sr.color = StoryCable.OffColor;
                    sr.sortingOrder = 2;
                    segments.Add(sr);
                }
            }

            var so = new SerializedObject(cable);
            var prop = so.FindProperty("segments");
            prop.arraySize = segments.Count;
            for (int i = 0; i < segments.Count; i++)
            {
                prop.GetArrayElementAtIndex(i).objectReferenceValue = segments[i];
            }
            if (endLight != null)
            {
                var lightProp = so.FindProperty("endLight");
                if (lightProp != null) lightProp.objectReferenceValue = endLight;
            }
            so.ApplyModifiedPropertiesWithoutUndo();

            return cable;
        }

        private static StoryPlayer MakeStoryPlayer(Vector2 pos, Sprite playerSprite, Sprite whiteSprite)
        {
            var go = new GameObject("Player");
            go.transform.position = new Vector3(pos.x, pos.y, 0f);

            var rb = go.AddComponent<Rigidbody2D>();
            rb.bodyType = RigidbodyType2D.Dynamic;
            rb.gravityScale = 0f;
            rb.linearDamping = 8f;
            rb.freezeRotation = true;
            rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;

            var col = go.AddComponent<CircleCollider2D>();
            col.radius = 0.4f;

            var player = go.AddComponent<StoryPlayer>();
            player.speed = 4.5f;

            var visualGo = new GameObject("Visual");
            visualGo.transform.SetParent(go.transform, false);

            var bodySr = visualGo.AddComponent<SpriteRenderer>();
            bodySr.sprite = playerSprite;
            bodySr.color = Color.white;
            bodySr.sortingOrder = 12;
            visualGo.transform.localScale = Vector3.one;

            var lightGo = new GameObject("PlayerLantern");
            lightGo.transform.SetParent(go.transform, false);
            var light = lightGo.AddComponent<Light2D>();
            light.lightType = Light2D.LightType.Point;
            light.pointLightOuterRadius = 6.0f;
            light.pointLightInnerRadius = 1.0f;
            light.intensity = 1.2f;
            light.color = new Color(0.9f, 0.95f, 1f);

            Wire(player, "visual", visualGo.transform);

            return player;
        }

        private static Light2D MakePointLight(Transform parent, string name, Vector2 pos, float radius, float intensity, Color color, bool flicker = false)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.position = new Vector3(pos.x, pos.y, 0f);
            var light = go.AddComponent<Light2D>();
            light.lightType = Light2D.LightType.Point;
            light.pointLightOuterRadius = radius;
            light.pointLightInnerRadius = radius * 0.2f;
            light.intensity = intensity;
            light.color = color;
            if (flicker)
            {
                var fl = go.AddComponent<FlickerLight>();
                fl.brokenness = 0.4f;
            }
            return light;
        }

        /// <summary>Adds a kiosk for every placement saved by Panel Studio. Panels are powered by the ids listed in "poweredBy".</summary>
        private static void AddCustomPanels(Transform parent, Sprite kioskSprite, Sprite whiteSprite)
        {
            CustomPanelPlacements placements = CustomPanelPlacements.Load();
            if (placements == null || placements.entries.Count == 0) return;

            var byId = new Dictionary<string, StoryPanel>(StringComparer.Ordinal);
            foreach (StoryPanel existing in parent.GetComponentsInChildren<StoryPanel>(true)) byId[existing.panelId] = existing;

            foreach (CustomPanelPlacements.Entry entry in placements.entries)
            {
                if (entry.puzzle == null || string.IsNullOrWhiteSpace(entry.panelId)) continue;
                string id = entry.panelId.Trim();
                if (byId.ContainsKey(id))
                {
                    Debug.LogWarning("Panel Studio: panel id '" + id + "' is already used; skipping '" + entry.puzzle.name + "'. Give it a unique id.");
                    continue;
                }

                var powered = new List<StoryPanel>();
                if (!string.IsNullOrWhiteSpace(entry.poweredBy))
                {
                    foreach (string raw in entry.poweredBy.Split(new[] { ',', ' ', ';' }, StringSplitOptions.RemoveEmptyEntries))
                    {
                        StoryPanel source;
                        if (byId.TryGetValue(raw.Trim(), out source)) powered.Add(source);
                        else Debug.LogWarning("Panel Studio: '" + id + "' is powered by unknown panel '" + raw + "'; ignoring that dependency.");
                    }
                }
                string wing = string.IsNullOrWhiteSpace(entry.wing) ? "MY PANELS" : entry.wing.ToUpperInvariant();
                byId[id] = MakePanel(parent, id, wing, entry.position, entry.puzzle, powered.ToArray(), kioskSprite, whiteSprite);
            }
        }

        /// <summary>
        /// The South Gallery crossbar south of the Entrance: five chambers symmetrically balanced across x = 0 at y = -24:
        ///   - Center (0, -24): Sleepers (S1..S4) — entered straight south from Entrance via Door_Gallery (requires Set_Mirror1).
        ///   - West Branch: One-Way Glass (-17, -24, D1..D5) -> Mirror Garden (-34, -24, G1..G4).
        ///   - East Branch: Echoes (+17, -24, K1..K5) -> Cog and Wedge (+34, -24, Q1..Q4).
        /// Completing Sleepers opens both West and East gallery branches simultaneously.
        /// </summary>
        private static void BuildAnnexWing(Transform parent, Dictionary<string, StoryPuzzleAsset> assets, StoryPanel gateSource, StorySet gateSet,
            Sprite floorSprite, Sprite wallN, Sprite wallS, Sprite wallW, Sprite wallE, Sprite doorSprite, Sprite kioskSprite, Sprite cableSprite, Sprite white)
        {
            const float cy = -24f;
            const float panelY = -26.1f; // south-niche row (zigzag: panels alternate between the north and south wall niches)
            const float panelYN = -21.9f; // north-niche row
            Func<int, bool, float> zig = (idx, startNorth) => ((idx % 2 == 0) == startNorth) ? panelYN : panelY;
            Func<Color, Color> tintOf = c => Color.Lerp(Color.white, c, 0.4f);

            // Central entry corridor from Entrance (0, -11.25) down to Sleepers (0, -20)
            MakeFloor(parent, "Floor_GalleryCorr", new Vector2(0f, -15.5f), new Vector2(4f, 9f), floorSprite, tintOf(StoryRooms.SleeperTint));
            MakeWall(parent, "Wall_GalleryCorr_W", new Vector2(-1.9f, -15.5f), new Vector2(0.8f, 8.5f), wallW);
            MakeWall(parent, "Wall_GalleryCorr_E", new Vector2(1.9f, -15.5f), new Vector2(0.8f, 8.5f), wallE);
            StoryDoor gate = MakeDoor(parent, "Door_Gallery", new Vector2(0f, -11.25f), new Vector2(3f, 0.6f), null, doorSprite);
            gate.requiresSets = new[] { gateSet };

            // Helper to build one 12x8 gallery chamber at (cx, -24) with configurable N/S/W/E doorway gaps (width 3.0)
            Action<string, float, Color, bool, float?, bool, bool> buildChamberShell = (tag, cx, rawTint, gapNorth, southGapX, gapWest, gapEast) =>
            {
                MakeFloor(parent, "Floor_Gallery" + tag, new Vector2(cx, cy), new Vector2(12f, 8f), floorSprite, tintOf(rawTint));
                MakePointLight(parent, "Light_Gallery" + tag, new Vector2(cx, cy), 8f, 0.85f, rawTint, false);

                // North wall (y = -19.75)
                if (gapNorth)
                {
                    MakeWall(parent, "Wall_Gallery" + tag + "_NW", new Vector2(cx - 3.875f, -19.75f), new Vector2(4.75f, 0.8f), wallN);
                    MakeWall(parent, "Wall_Gallery" + tag + "_NE", new Vector2(cx + 3.875f, -19.75f), new Vector2(4.75f, 0.8f), wallN);
                }
                else
                {
                    MakeWall(parent, "Wall_Gallery" + tag + "_N", new Vector2(cx, -19.75f), new Vector2(12.5f, 0.8f), wallN);
                }

                // South wall (y = -28.25), optional 3.0-wide gap centered at southGapX
                if (southGapX.HasValue)
                {
                    float gx = southGapX.Value;
                    float leftMin = cx - 6.25f;
                    float leftMax = gx - 1.5f;
                    float rightMin = gx + 1.5f;
                    float rightMax = cx + 6.25f;
                    if (leftMax > leftMin)
                        MakeWall(parent, "Wall_Gallery" + tag + "_S_W", new Vector2((leftMin + leftMax) * 0.5f, -28.25f), new Vector2(leftMax - leftMin, 0.8f), wallS);
                    if (rightMax > rightMin)
                        MakeWall(parent, "Wall_Gallery" + tag + "_S_E", new Vector2((rightMin + rightMax) * 0.5f, -28.25f), new Vector2(rightMax - rightMin, 0.8f), wallS);
                }
                else
                {
                    MakeWall(parent, "Wall_Gallery" + tag + "_S", new Vector2(cx, -28.25f), new Vector2(12.5f, 0.8f), wallS);
                }

                // West wall (cx - 6.25), optional doorway at y = -24 ([-25.5 .. -22.5])
                float wx = cx - 6.25f;
                if (gapWest)
                {
                    MakeWall(parent, "Wall_Gallery" + tag + "_WN", new Vector2(wx, -21.125f), new Vector2(0.8f, 2.75f), wallW);
                    MakeWall(parent, "Wall_Gallery" + tag + "_WS", new Vector2(wx, -26.875f), new Vector2(0.8f, 2.75f), wallW);
                }
                else
                {
                    MakeWall(parent, "Wall_Gallery" + tag + "_W", new Vector2(wx, cy), new Vector2(0.8f, 8.5f), wallW);
                }

                // East wall (cx + 6.25), optional doorway at y = -24 ([-25.5 .. -22.5])
                float ex = cx + 6.25f;
                if (gapEast)
                {
                    MakeWall(parent, "Wall_Gallery" + tag + "_EN", new Vector2(ex, -21.125f), new Vector2(0.8f, 2.75f), wallE);
                    MakeWall(parent, "Wall_Gallery" + tag + "_ES", new Vector2(ex, -26.875f), new Vector2(0.8f, 2.75f), wallE);
                }
                else
                {
                    MakeWall(parent, "Wall_Gallery" + tag + "_E", new Vector2(ex, cy), new Vector2(0.8f, 8.5f), wallE);
                }
            };

            Action<string, float, Color> buildHorizCorr = (name, corrX, rawTint) =>
            {
                MakeFloor(parent, name, new Vector2(corrX, cy), new Vector2(5f, 4f), floorSprite, tintOf(rawTint));
                MakeWall(parent, name + "_N", new Vector2(corrX, cy + 1.9f), new Vector2(4.5f, 0.8f), wallN);
                MakeWall(parent, name + "_S", new Vector2(corrX, cy - 1.9f), new Vector2(4.5f, 0.8f), wallS);
            };

            // 1. Center Chamber: Sleepers (0, -24) — 5-panel ramp (S1 -> S1B [# 180° + wake falsifier] -> S2 -> S3 -> S4)
            buildChamberShell("Sleepers", 0f, StoryRooms.SleeperTint, true, 0f, true, true);
            string[] sIds = { "S1", "S1B", "S2", "S3", "S4" };
            float[] sXs = { -4.4f, -2.2f, 0f, 2.2f, 4.4f };
            var sPanels = new StoryPanel[5];
            for (int i = 0; i < 5; i++)
                sPanels[i] = MakePanel(parent, sIds[i], "ANNEX", new Vector2(sXs[i], zig(i, false)), assets[sIds[i]], i > 0 ? new[] { sPanels[i - 1] } : null, kioskSprite, white);
            sPanels[0].poweredBySets = new[] { gateSet };
            StorySet setSleepers = MakeSet(parent, "Set_GallerySleepers", "Sleepers", sPanels, new Vector2(-4.2f, -20.55f), StoryRooms.SleeperTint, white);
            MakeCable(parent, "Cable_Gallery_In", gateSource, new[] { new Vector2(0f, -11.25f), new Vector2(0f, -23.2f), new Vector2(-4.4f, -23.2f), new Vector2(-4.4f, zig(0, false)) }, cableSprite);
            for (int i = 0; i < 4; i++)
                MakeCable(parent, "Cable_" + sIds[i] + "_" + sIds[i + 1], sPanels[i], Elbow(new Vector2(sXs[i], zig(i, false)), new Vector2(sXs[i + 1], zig(i + 1, false))), cableSprite);
            StoryPanel sLast = sPanels[4];

            // Corridors branching West (One-Way Glass first) and East (Echoes, unlocked once BOTH Sleepers and One-Way Glass are learned!)
            buildHorizCorr("Floor_GalleryCorr1", -8.5f, StoryRooms.OneWayTint);
            buildHorizCorr("Floor_GalleryCorr3", 8.5f, StoryRooms.EchoTint);
            MakeDoor(parent, "Door_Gallery_Sleepers", new Vector2(-6.25f, cy), new Vector2(0.6f, 3f), sPanels, doorSprite);
            MakeCable(parent, "Cable_S4_DoorW", sLast, new[] { new Vector2(4.4f, zig(4, false)), new Vector2(4.4f, -23.8f), new Vector2(-6.25f, -23.8f) }, cableSprite);

            // 2. Inner-West Chamber: One-Way Glass (-17, -24) — gaps E (from Sleepers), W (to Garden), S at x=-18 (Sleepers x Glass)
            buildChamberShell("OneWay", -17f, StoryRooms.OneWayTint, false, -18f, true, true);
            string[] dIds = { "D1", "D2", "D3", "D4", "D5" };
            var dPanels = new StoryPanel[5];
            var dXs = new float[5];
            for (int i = 0; i < 5; i++)
            {
                dXs[i] = -12.6f - i * 2.2f;
                dPanels[i] = MakePanel(parent, dIds[i], "ANNEX", new Vector2(dXs[i], zig(i, true)), assets[dIds[i]], new[] { i > 0 ? dPanels[i - 1] : sLast }, kioskSprite, white);
            }
            StorySet setOneWay = MakeSet(parent, "Set_GalleryOneWay", "One-Way Glass", dPanels, new Vector2(-17.84f, -20.55f), StoryRooms.OneWayTint, white);
            MakeCable(parent, "Cable_GalleryOneWay_In", sLast, new[] { new Vector2(-6.25f, cy), new Vector2(dXs[0], cy), new Vector2(dXs[0], zig(0, true)) }, cableSprite);
            for (int i = 0; i < 4; i++)
                MakeCable(parent, "Cable_" + dIds[i] + "_" + dIds[i + 1], dPanels[i], Elbow(new Vector2(dXs[i], zig(i, true)), new Vector2(dXs[i + 1], zig(i + 1, true))), cableSprite);
            buildHorizCorr("Floor_GalleryCorr2", -25.5f, StoryRooms.GardenTint);
            MakeDoor(parent, "Door_Gallery_OneWay", new Vector2(-23.25f, cy), new Vector2(0.6f, 3f), dPanels, doorSprite);
            MakeCable(parent, "Cable_D5_Door", dPanels[4], new[] { new Vector2(dXs[4], zig(4, true)), new Vector2(dXs[4], cy), new Vector2(-23.25f, cy) }, cableSprite);

            // East Gallery gate into Echoes: requires BOTH Sleepers and One-Way Glass because K1..K5 combine tunnels with One-Way Glass (D) and Sleepers (a/)!
            StoryDoor dEchoGate = MakeDoor(parent, "Door_Gallery_SleepersE", new Vector2(6.25f, cy), new Vector2(0.6f, 3f), null, doorSprite);
            dEchoGate.requiresSets = new[] { setSleepers, setOneWay };
            MakeCable(parent, "Cable_S4_DoorE", sLast, new[] { new Vector2(4.4f, zig(4, false)), new Vector2(4.4f, cy), new Vector2(6.25f, cy) }, cableSprite);
            MakeCable(parent, "Cable_D5_DoorE", dPanels[4], new[] { new Vector2(dXs[4], zig(4, true)), new Vector2(dXs[4], -27.0f), new Vector2(6.25f, -27.0f), new Vector2(6.25f, cy) }, cableSprite);

            // 3. Outer-West Chamber: Mirror Garden (-34, -24) — gap E (from One-Way Glass)
            buildChamberShell("Garden", -34f, StoryRooms.GardenTint, false, null, false, true);
            string[] gIds = { "G1", "G2", "G3", "G4" };
            var gPanels = new StoryPanel[4];
            var gXs = new float[4];
            for (int i = 0; i < 4; i++)
            {
                gXs[i] = -30.1f - i * 2.6f;
                gPanels[i] = MakePanel(parent, gIds[i], "ANNEX", new Vector2(gXs[i], zig(i, true)), assets[gIds[i]], new[] { i > 0 ? gPanels[i - 1] : dPanels[4] }, kioskSprite, white);
            }
            MakeSet(parent, "Set_GalleryGarden", "Mirror Garden", gPanels, new Vector2(-34.63f, -20.55f), StoryRooms.GardenTint, white);
            MakeCable(parent, "Cable_GalleryGarden_In", dPanels[4], new[] { new Vector2(-23.25f, cy), new Vector2(gXs[0], cy), new Vector2(gXs[0], zig(0, true)) }, cableSprite);
            for (int i = 0; i < 3; i++)
                MakeCable(parent, "Cable_" + gIds[i] + "_" + gIds[i + 1], gPanels[i], Elbow(new Vector2(gXs[i], zig(i, true)), new Vector2(gXs[i + 1], zig(i + 1, true))), cableSprite);

            // 4. Inner-East Chamber: Echoes (+17, -24) — starts with K0 (axial pipe pass vs side bounce) before K1..K5!
            buildChamberShell("Echo", 17f, StoryRooms.EchoTint, false, 18f, true, true);
            StoryPanel k0 = MakePanel(parent, "K0", "ANNEX", new Vector2(13.0f, -22.5f), assets["K0"], null, kioskSprite, white);
            k0.poweredBySets = new[] { setSleepers, setOneWay };
            string[] kIds = { "K1", "K2", "K3", "K4", "K5" };
            var kPanels = new StoryPanel[5];
            var kXs = new float[5];
            for (int i = 0; i < 5; i++)
            {
                kXs[i] = 12.6f + i * 2.2f;
                kPanels[i] = MakePanel(parent, kIds[i], "ANNEX", new Vector2(kXs[i], zig(i, false)), assets[kIds[i]], new[] { i > 0 ? kPanels[i - 1] : k0 }, kioskSprite, white);
            }
            var allEchoPanels = new[] { k0, kPanels[0], kPanels[1], kPanels[2], kPanels[3], kPanels[4] };
            MakeSet(parent, "Set_GalleryEcho", "Echoes", allEchoPanels, new Vector2(15.95f, -20.55f), StoryRooms.EchoTint, white);
            MakeCable(parent, "Cable_GalleryEcho_In", dPanels[4], new[] { new Vector2(6.25f, cy), new Vector2(13.0f, cy), new Vector2(13.0f, -22.5f) }, cableSprite);
            MakeCable(parent, "Cable_K0_K1", k0, new[] { new Vector2(13.0f, -22.5f), new Vector2(kXs[0], -22.5f), new Vector2(kXs[0], zig(0, false)) }, cableSprite);
            for (int i = 0; i < 4; i++)
                MakeCable(parent, "Cable_" + kIds[i] + "_" + kIds[i + 1], kPanels[i], Elbow(new Vector2(kXs[i], zig(i, false)), new Vector2(kXs[i + 1], zig(i + 1, false))), cableSprite);
            buildHorizCorr("Floor_GalleryCorr4", 25.5f, StoryRooms.CogTint);
            MakeDoor(parent, "Door_Gallery_Echo", new Vector2(23.25f, cy), new Vector2(0.6f, 3f), allEchoPanels, doorSprite);
            MakeCable(parent, "Cable_K5_Door", kPanels[4], new[] { new Vector2(kXs[4], zig(4, false)), new Vector2(kXs[4], cy), new Vector2(23.25f, cy) }, cableSprite);

            // 5. Outer-East Chamber: Cog and Wedge (+34, -24) — 3-panel Wedge & Counter-Cog Primer (TW1 -> TW2 -> CR0) before Q1..Q4!
            buildChamberShell("Cog", 34f, StoryRooms.CogTint, false, null, true, false);
            StoryPanel tw1 = MakePanel(parent, "TW1", "ANNEX", new Vector2(30.5f, -22.4f), assets["TW1"], new[] { kPanels[4] }, kioskSprite, white);
            StoryPanel tw2 = MakePanel(parent, "TW2", "ANNEX", new Vector2(34.0f, -22.4f), assets["TW2"], new[] { tw1 }, kioskSprite, white);
            StoryPanel cr0 = MakePanel(parent, "CR0", "ANNEX", new Vector2(37.5f, -22.4f), assets["CR0"], new[] { tw2 }, kioskSprite, white);
            MakeSet(parent, "Set_WedgePrimer", "Wedge Primer", new[] { tw1, tw2, cr0 }, new Vector2(31.2f, -20.55f), StoryRooms.CogTint, white);

            string[] qIds = { "Q1", "Q2", "Q3", "Q4" };
            var qPanels = new StoryPanel[4];
            var qXs = new float[4];
            for (int i = 0; i < 4; i++)
            {
                qXs[i] = 30.1f + i * 2.6f;
                qPanels[i] = MakePanel(parent, qIds[i], "ANNEX", new Vector2(qXs[i], (i % 2 == 0) ? -25.0f : -26.6f), assets[qIds[i]], new[] { i > 0 ? qPanels[i - 1] : cr0 }, kioskSprite, white);
            }
            MakeSet(parent, "Set_GalleryCog", "Cog and Wedge", qPanels, new Vector2(35.2f, -20.55f), StoryRooms.CogTint, white);
            MakeCable(parent, "Cable_GalleryCog_In", kPanels[4], new[] { new Vector2(23.25f, cy), new Vector2(30.5f, cy), new Vector2(30.5f, -22.4f) }, cableSprite);
            MakeCable(parent, "Cable_TW1_TW2", tw1, new[] { new Vector2(30.5f, -22.4f), new Vector2(34.0f, -22.4f) }, cableSprite);
            MakeCable(parent, "Cable_TW2_CR0", tw2, new[] { new Vector2(34.0f, -22.4f), new Vector2(37.5f, -22.4f) }, cableSprite);
            MakeCable(parent, "Cable_CR0_Q1", cr0, new[] { new Vector2(37.5f, -22.4f), new Vector2(37.5f, -24.2f), new Vector2(qXs[0], -24.2f), new Vector2(qXs[0], -25.0f) }, cableSprite);
            for (int i = 0; i < 3; i++)
                MakeCable(parent, "Cable_" + qIds[i] + "_" + qIds[i + 1], qPanels[i], new[] { new Vector2(qXs[i], (i % 2 == 0) ? -25.0f : -26.6f), new Vector2(qXs[i + 1], (i % 2 == 0) ? -26.6f : -25.0f) }, cableSprite);
        }

        private static StoryPuzzleAsset LoadBankPuzzle(string assetPath)
        {
            var asset = AssetDatabase.LoadAssetAtPath<StoryPuzzleAsset>(assetPath);
            if (asset == null) throw new FileNotFoundException("Missing Sinking Star bank puzzle at " + assetPath);
            return asset;
        }

        /// <summary>
        /// Symmetrical physical "Order of the Sinking Star" intersecting rooms:
        /// 1. North Crown & East Wing Extension (mirroring Mirror Hall & framing Prism Tower):
        ///    - North-East Crown (+17, 22): Pure Prism Spoke (XP1..XP3)
        ///    - North-West Crown (-17, 22): Clockwork x Prism (XCP1..XCP3)
        ///    - East Inner (+29, 6): Relay x Clockwork (XRC1..XRC3, mirroring Mirror 2 at -29, 6)
        ///    - East Outer (+42, 6): Relay x Prism (XRP1..XRP3, mirroring Mirror 3 at -42, 6)
        ///    - North Apex (0, 38): Singularity Core Sanctum (XC1..XC4, centered above Prism Tower)
        /// 2. South Gallery Lattice (symmetrically centered below the 5-chamber South Gallery):
        ///    - South-West (-18.5, -36.5): Sleepers x Glass (SG1..SG3)
        ///    - South-Center (0, -36.5): Echoes x Glass (EG1..EG3)
        ///    - South-East (+18.5, -36.5): Clockwork x Echoes (CE1..CE3)
        ///    - South Apex (0, -48.5): South 3-Way Confluence (ST1..ST3)
        /// </summary>
        private static void BuildSinkingStarWings(Transform parent, Dictionary<string, StoryPuzzleAsset> assets, StorySet setRelay, StorySet setClock,
            StoryPanel r4, StoryPanel c4, StoryPanel p4,
            Sprite floorSprite, Sprite wallN, Sprite wallS, Sprite wallW, Sprite wallE,
            Sprite doorSprite, Sprite kioskSprite, Sprite cableSprite, Sprite white)
        {
            Func<Color, Color> floorTint = c => Color.Lerp(Color.white, c, 0.42f);

            var setsByName = new Dictionary<string, StorySet>(StringComparer.Ordinal);
            foreach (StorySet s in parent.GetComponentsInChildren<StorySet>(true)) setsByName[s.name] = s;
            var panelsById = new Dictionary<string, StoryPanel>(StringComparer.Ordinal);
            foreach (StoryPanel p in parent.GetComponentsInChildren<StoryPanel>(true)) panelsById[p.panelId] = p;

            StorySet setSleep = setsByName["Set_GallerySleepers"];
            StorySet setOneWay = setsByName["Set_GalleryOneWay"];
            StorySet setEcho = setsByName["Set_GalleryEcho"];
            StorySet setCog = setsByName["Set_GalleryCog"];
            StoryPanel s4 = panelsById["S4"];
            StoryPanel d5 = panelsById["D5"];
            StoryPanel k5 = panelsById["K5"];
            StoryPanel q4 = panelsById["Q4"];

            // ================================================================
            // CLUSTER 1: NORTH CROWN & SYMMETRICAL EAST ARM
            // ================================================================

            // ---- 1A. Pure Prism Spoke (+17, 22), 10x10 [x: 12..22, y: 17..27] (NE of Prism Tower, N of Relay)
            MakeFloor(parent, "Floor_StarPrismCorrW", new Vector2(9f, 22f), new Vector2(6f, 4f), floorSprite, floorTint(StoryRooms.PrismSpokeTint));
            MakeWall(parent, "Wall_StarPrismCorrW_N", new Vector2(9f, 23.9f), new Vector2(5.5f, 0.8f), wallN);
            MakeWall(parent, "Wall_StarPrismCorrW_S", new Vector2(9f, 20.1f), new Vector2(5.5f, 0.8f), wallS);
            StoryDoor dPrismTower = MakeDoor(parent, "Door_Star_PrismFromTower", new Vector2(9f, 22f), new Vector2(0.6f, 3f), null, doorSprite);
            dPrismTower.requiresSets = new[] { setRelay };

            MakeFloor(parent, "Floor_StarPrismCorrS", new Vector2(16f, 16.5f), new Vector2(4f, 1f), floorSprite, floorTint(StoryRooms.PrismSpokeTint));
            MakeWall(parent, "Wall_StarPrismCorrS_W", new Vector2(14.1f, 16.5f), new Vector2(0.8f, 1.3f), wallW);
            MakeWall(parent, "Wall_StarPrismCorrS_E", new Vector2(17.9f, 16.5f), new Vector2(0.8f, 1.3f), wallE);
            StoryDoor dPrismRelay = MakeDoor(parent, "Door_Star_PrismFromRelay", new Vector2(16f, 16.5f), new Vector2(3f, 0.6f), null, doorSprite);
            dPrismRelay.requiresSets = new[] { setRelay };

            MakeFloor(parent, "Floor_StarPrism", new Vector2(17f, 22f), new Vector2(10f, 10f), floorSprite, floorTint(StoryRooms.PrismSpokeTint));
            MakePointLight(parent, "Light_StarPrism", new Vector2(17f, 22f), 8f, 0.95f, StoryRooms.PrismSpokeTint, false);
            MakeWall(parent, "Wall_StarPrism_N", new Vector2(17f, 27.25f), new Vector2(10.5f, 0.8f), wallN);
            MakeWall(parent, "Wall_StarPrism_SW", new Vector2(13.125f, 16.75f), new Vector2(2.75f, 0.8f), wallS);
            MakeWall(parent, "Wall_StarPrism_SE", new Vector2(19.875f, 16.75f), new Vector2(4.75f, 0.8f), wallS);
            MakeWall(parent, "Wall_StarPrism_WN", new Vector2(11.75f, 25.375f), new Vector2(0.8f, 3.75f), wallW);
            MakeWall(parent, "Wall_StarPrism_WS", new Vector2(11.75f, 18.625f), new Vector2(0.8f, 3.75f), wallW);
            MakeWall(parent, "Wall_StarPrism_E", new Vector2(22.25f, 22f), new Vector2(0.8f, 10.5f), wallE);

            // 5-panel Splitter & Non-Convex Cutout Primer (SP1 -> SP2 -> SP3 -> NC1 -> NC2) before the 9x9 bank trials XP1..XP3!
            StoryPanel sp1 = MakePanel(parent, "SP1", "PRISM SPOKE", new Vector2(13.6f, 18.8f), assets["SP1"], null, kioskSprite, white);
            sp1.poweredBySets = new[] { setRelay };
            StoryPanel sp2 = MakePanel(parent, "SP2", "PRISM SPOKE", new Vector2(16.0f, 18.8f), assets["SP2"], new[] { sp1 }, kioskSprite, white);
            StoryPanel sp3 = MakePanel(parent, "SP3", "PRISM SPOKE", new Vector2(18.4f, 18.8f), assets["SP3"], new[] { sp2 }, kioskSprite, white);
            StoryPanel nc1 = MakePanel(parent, "NC1", "PRISM SPOKE", new Vector2(20.4f, 18.8f), assets["NC1"], new[] { sp3 }, kioskSprite, white);
            StoryPanel nc2 = MakePanel(parent, "NC2", "PRISM SPOKE", new Vector2(20.4f, 21.6f), assets["NC2"], new[] { nc1 }, kioskSprite, white);
            StorySet setPrismPrimer = MakeSet(parent, "Set_PrismPrimer", "Splitters & Cutouts", new[] { sp1, sp2, sp3, nc1, nc2 }, new Vector2(13.6f, 26.45f), StoryRooms.PrismSpokeTint, white);

            StoryPanel xp1 = MakePanel(parent, "XP1", "PRISM SPOKE", new Vector2(13.8f, 24.8f),
                LoadBankPuzzle("Assets/Levels/MyPuzzles/Bank/1_PureSpokes/Prism/1W_Prism_A65_Predict_Notch_148.asset"), null, kioskSprite, white);
            xp1.poweredBySets = new[] { setPrismPrimer };
            StoryPanel xp2 = MakePanel(parent, "XP2", "PRISM SPOKE", new Vector2(16.4f, 24.8f),
                LoadBankPuzzle("Assets/Levels/MyPuzzles/Bank/1_PureSpokes/Prism/1W_Prism_A73_Route_Cross_147.asset"), new[] { xp1 }, kioskSprite, white);
            StoryPanel xp3 = MakePanel(parent, "XP3", "PRISM SPOKE", new Vector2(18.8f, 24.8f),
                LoadBankPuzzle("Assets/Levels/MyPuzzles/Bank/1_PureSpokes/Prism/1W_Prism_A74_Route_TShape_149.asset"), new[] { xp2 }, kioskSprite, white);
            StorySet setStarPrism = MakeSet(parent, "Set_StarPrism", "Prism Spoke", new[] { xp1, xp2, xp3 }, new Vector2(18.4f, 26.45f), StoryRooms.PrismSpokeTint, white);

            MakeCable(parent, "Cable_R4_SP1", r4, new[] { new Vector2(13.2f, 7.4f), new Vector2(16f, 7.4f), new Vector2(16f, 18.0f), new Vector2(13.6f, 18.0f), new Vector2(13.6f, 18.8f) }, cableSprite);
            MakeCable(parent, "Cable_P4_PrismDoor", p4, new[] { new Vector2(-3.6f, 24.2f), new Vector2(5.8f, 24.2f), new Vector2(5.8f, 22f), new Vector2(9f, 22f) }, cableSprite);
            MakeCable(parent, "Cable_SP1_SP2", sp1, new[] { new Vector2(13.6f, 18.8f), new Vector2(16.0f, 18.8f) }, cableSprite);
            MakeCable(parent, "Cable_SP2_SP3", sp2, new[] { new Vector2(16.0f, 18.8f), new Vector2(18.4f, 18.8f) }, cableSprite);
            MakeCable(parent, "Cable_SP3_NC1", sp3, new[] { new Vector2(18.4f, 18.8f), new Vector2(20.4f, 18.8f) }, cableSprite);
            MakeCable(parent, "Cable_NC1_NC2", nc1, new[] { new Vector2(20.4f, 18.8f), new Vector2(20.4f, 21.6f) }, cableSprite);
            MakeCable(parent, "Cable_NC2_XP1", nc2, new[] { new Vector2(20.4f, 21.6f), new Vector2(13.8f, 21.6f), new Vector2(13.8f, 24.8f) }, cableSprite);
            MakeCable(parent, "Cable_XP1_XP2", xp1, new[] { new Vector2(13.8f, 24.8f), new Vector2(16.4f, 24.8f) }, cableSprite);
            MakeCable(parent, "Cable_XP2_XP3", xp2, new[] { new Vector2(16.4f, 24.8f), new Vector2(18.8f, 24.8f) }, cableSprite);

            // ---- 1B. Clockwork x Prism Intersection (-17, 22), 10x10 [x: -22..-12, y: 17..27] (Exact NW mirror of Pure Prism Spoke!)
            MakeFloor(parent, "Floor_StarCPCorr", new Vector2(-9f, 22f), new Vector2(6f, 4f), floorSprite, floorTint(StoryRooms.ClockPrismTint));
            MakeWall(parent, "Wall_StarCPCorr_N", new Vector2(-9f, 23.9f), new Vector2(5.5f, 0.8f), wallN);
            MakeWall(parent, "Wall_StarCPCorr_S", new Vector2(-9f, 20.1f), new Vector2(5.5f, 0.8f), wallS);
            StoryDoor dStarCP = MakeDoor(parent, "Door_Star_CP", new Vector2(-9f, 22f), new Vector2(0.6f, 3f), null, doorSprite);
            dStarCP.requiresSets = new[] { setStarPrism, setClock };

            MakeFloor(parent, "Floor_StarCP", new Vector2(-17f, 22f), new Vector2(10f, 10f), floorSprite, floorTint(StoryRooms.ClockPrismTint));
            MakePointLight(parent, "Light_StarCP", new Vector2(-17f, 22f), 8f, 0.9f, StoryRooms.ClockPrismTint, false);
            MakeWall(parent, "Wall_StarCP_N", new Vector2(-17f, 27.25f), new Vector2(10.5f, 0.8f), wallN);
            MakeWall(parent, "Wall_StarCP_S", new Vector2(-17f, 16.75f), new Vector2(10.5f, 0.8f), wallS);
            MakeWall(parent, "Wall_StarCP_W", new Vector2(-22.25f, 22f), new Vector2(0.8f, 10.5f), wallW);
            MakeWall(parent, "Wall_StarCP_EN", new Vector2(-11.75f, 25.375f), new Vector2(0.8f, 3.75f), wallE);
            MakeWall(parent, "Wall_StarCP_ES", new Vector2(-11.75f, 18.625f), new Vector2(0.8f, 3.75f), wallE);

            StoryPanel xcp1 = MakePanel(parent, "XCP1", "CLOCKWORK x PRISM", new Vector2(-14.5f, 24.5f),
                LoadBankPuzzle("Assets/Levels/MyPuzzles/Bank/2_Intersections/Clockwork_x_Prism/2W_Clock-Prism_S81_Predict_LShape_182.asset"), null, kioskSprite, white);
            xcp1.poweredBySets = new[] { setStarPrism, setClock };
            StoryPanel xcp2 = MakePanel(parent, "XCP2", "CLOCKWORK x PRISM", new Vector2(-19.5f, 24.5f),
                LoadBankPuzzle("Assets/Levels/MyPuzzles/Bank/2_Intersections/Clockwork_x_Prism/2W_Clock-Prism_S81_Route_Ring_181.asset"), new[] { xcp1 }, kioskSprite, white);
            StoryPanel xcp3 = MakePanel(parent, "XCP3", "CLOCKWORK x PRISM", new Vector2(-19.5f, 19.5f),
                LoadBankPuzzle("Assets/Levels/MyPuzzles/Bank/2_Intersections/Clockwork_x_Prism/2W_Clock-Prism_S82_Route_Cross_183.asset"), new[] { xcp2 }, kioskSprite, white);
            StorySet setStarCP = MakeSet(parent, "Set_Star_CP", "Clockwork x Prism", new[] { xcp1, xcp2, xcp3 }, new Vector2(-17.42f, 26.45f), StoryRooms.ClockPrismTint, white);

            MakeCable(parent, "Cable_XP3_CP", xp3, new[] { new Vector2(19.5f, 22f), new Vector2(9f, 22f), new Vector2(-9f, 22f), new Vector2(-14.5f, 22f), new Vector2(-14.5f, 24.5f) }, cableSprite);
            MakeCable(parent, "Cable_C4_CP", c4, new[] { new Vector2(14f, -2.4f), new Vector2(11.4f, -2.4f), new Vector2(11.4f, 6f), new Vector2(0f, 6f), new Vector2(0f, 21.4f), new Vector2(-14.5f, 21.4f), new Vector2(-14.5f, 24.5f) }, cableSprite);
            MakeCable(parent, "Cable_XCP1_XCP2", xcp1, new[] { new Vector2(-14.5f, 24.5f), new Vector2(-19.5f, 24.5f) }, cableSprite);
            MakeCable(parent, "Cable_XCP2_XCP3", xcp2, new[] { new Vector2(-19.5f, 24.5f), new Vector2(-19.5f, 19.5f) }, cableSprite);
            MakeAhaRing(parent, "Aha_StarCP", new Vector2(-14.5f, 19.5f)); // B5: XCP1 stands straight north, XCP3 straight west of this spot

            // ---- 1C. Relay x Clockwork Intersection (+29, 6), 10x10 [x: 24..34, y: 1..11] (Exact East mirror of Mirror 2!)
            MakeFloor(parent, "Floor_StarRCCorrN", new Vector2(22.5f, 8.5f), new Vector2(3f, 3f), floorSprite, floorTint(StoryRooms.RelayClockTint));
            MakeWall(parent, "Wall_StarRCCorrN_N", new Vector2(22.5f, 9.9f), new Vector2(2.5f, 0.8f), wallN);
            MakeWall(parent, "Wall_StarRCCorrN_S", new Vector2(22.5f, 7.1f), new Vector2(2.5f, 0.8f), wallS);
            StoryDoor dStarRCN = MakeDoor(parent, "Door_Star_RC_N", new Vector2(22.5f, 8.5f), new Vector2(0.6f, 2.0f), null, doorSprite);
            dStarRCN.requiresSets = new[] { setRelay, setClock };

            MakeFloor(parent, "Floor_StarRCCorrS", new Vector2(22.5f, 3.5f), new Vector2(3f, 3f), floorSprite, floorTint(StoryRooms.RelayClockTint));
            MakeWall(parent, "Wall_StarRCCorrS_N", new Vector2(22.5f, 4.9f), new Vector2(2.5f, 0.8f), wallN);
            MakeWall(parent, "Wall_StarRCCorrS_S", new Vector2(22.5f, 2.1f), new Vector2(2.5f, 0.8f), wallS);
            StoryDoor dStarRCS = MakeDoor(parent, "Door_Star_RC_S", new Vector2(22.5f, 3.5f), new Vector2(0.6f, 2.0f), null, doorSprite);
            dStarRCS.requiresSets = new[] { setRelay, setClock };

            MakeFloor(parent, "Floor_StarRC", new Vector2(29f, 6f), new Vector2(10f, 10f), floorSprite, floorTint(StoryRooms.RelayClockTint));
            MakePointLight(parent, "Light_StarRC", new Vector2(29f, 6f), 8f, 0.9f, StoryRooms.RelayClockTint, false);
            MakeWall(parent, "Wall_StarRC_N", new Vector2(29f, 11.25f), new Vector2(10.5f, 0.8f), wallN);
            MakeWall(parent, "Wall_StarRC_S", new Vector2(29f, 0.75f), new Vector2(10.5f, 0.8f), wallS);
            // West wall split at y = 8.5 ([7.5..9.5]) and y = 3.5 ([2.5..4.5]); East wall split at y = 6 ([4.5..7.5] -> Relay x Prism)
            MakeWall(parent, "Wall_StarRC_W_Top", new Vector2(23.75f, 10.375f), new Vector2(0.8f, 1.75f), wallW);
            MakeWall(parent, "Wall_StarRC_W_Mid", new Vector2(23.75f, 6.0f), new Vector2(0.8f, 3.0f), wallW);
            MakeWall(parent, "Wall_StarRC_W_Bot", new Vector2(23.75f, 1.625f), new Vector2(0.8f, 1.75f), wallW);
            MakeWall(parent, "Wall_StarRC_EN", new Vector2(34.25f, 9.375f), new Vector2(0.8f, 3.75f), wallE);
            MakeWall(parent, "Wall_StarRC_ES", new Vector2(34.25f, 2.625f), new Vector2(0.8f, 3.75f), wallE);

            StoryPanel xrc1 = MakePanel(parent, "XRC1", "RELAY x CLOCKWORK", new Vector2(26.5f, 8.5f),
                LoadBankPuzzle("Assets/Levels/MyPuzzles/Bank/2_Intersections/Relay_x_Clockwork/2W_Relay-Clock_A65_Route_Square_166.asset"), null, kioskSprite, white);
            xrc1.poweredBySets = new[] { setRelay, setClock };
            StoryPanel xrc2 = MakePanel(parent, "XRC2", "RELAY x CLOCKWORK", new Vector2(31.5f, 6.0f),
                LoadBankPuzzle("Assets/Levels/MyPuzzles/Bank/2_Intersections/Relay_x_Clockwork/2W_Relay-Clock_A70_Route_Cross_163.asset"), new[] { xrc1 }, kioskSprite, white);
            StoryPanel xrc3 = MakePanel(parent, "XRC3", "RELAY x CLOCKWORK", new Vector2(26.5f, 3.5f),
                LoadBankPuzzle("Assets/Levels/MyPuzzles/Bank/2_Intersections/Relay_x_Clockwork/2W_Relay-Clock_S76_Predict_LShape_167.asset"), new[] { xrc2 }, kioskSprite, white);
            StorySet setStarRC = MakeSet(parent, "Set_Star_RC", "Relay x Clockwork", new[] { xrc1, xrc2, xrc3 }, new Vector2(28.58f, 10.35f), StoryRooms.RelayClockTint, white);

            MakeCable(parent, "Cable_R4_RC", r4, new[] { new Vector2(13.2f, 7.4f), new Vector2(19.6f, 7.4f), new Vector2(19.6f, 8.7f), new Vector2(26.5f, 8.7f), new Vector2(26.5f, 8.5f) }, cableSprite);
            MakeCable(parent, "Cable_C4_RC", c4, new[] { new Vector2(14f, -2.4f), new Vector2(19.6f, -2.4f), new Vector2(19.6f, 3.3f), new Vector2(25.2f, 3.3f), new Vector2(25.2f, 8.5f), new Vector2(26.5f, 8.5f) }, cableSprite);
            MakeCable(parent, "Cable_XRC1_XRC2", xrc1, new[] { new Vector2(26.5f, 8.5f), new Vector2(31.5f, 8.5f), new Vector2(31.5f, 6.0f) }, cableSprite);
            MakeCable(parent, "Cable_XRC2_XRC3", xrc2, new[] { new Vector2(31.5f, 6.0f), new Vector2(31.5f, 3.5f), new Vector2(26.5f, 3.5f) }, cableSprite);
            MakeAhaRing(parent, "Aha_StarRC", new Vector2(26.5f, 6.0f)); // B5: XRC1 straight north, XRC3 straight south, XRC2 straight east

            // ---- 1D. Relay x Prism Intersection (+42, 6), 12x12 [x: 36..48, y: 0..12] (Exact East mirror of Mirror 3!)
            MakeFloor(parent, "Floor_StarRPCorr", new Vector2(35f, 6f), new Vector2(2f, 4f), floorSprite, floorTint(StoryRooms.RelayPrismTint));
            MakeWall(parent, "Wall_StarRPCorr_N", new Vector2(35f, 7.9f), new Vector2(1.5f, 0.8f), wallN);
            MakeWall(parent, "Wall_StarRPCorr_S", new Vector2(35f, 4.1f), new Vector2(1.5f, 0.8f), wallS);
            StoryDoor dStarRP = MakeDoor(parent, "Door_Star_RP", new Vector2(35f, 6f), new Vector2(0.6f, 3f), null, doorSprite);
            dStarRP.requiresSets = new[] { setStarPrism, setRelay };

            MakeFloor(parent, "Floor_StarRP", new Vector2(42f, 6f), new Vector2(12f, 12f), floorSprite, floorTint(StoryRooms.RelayPrismTint));
            MakePointLight(parent, "Light_StarRP", new Vector2(42f, 6f), 9.5f, 0.95f, StoryRooms.RelayPrismTint, false);
            MakeWall(parent, "Wall_StarRP_N", new Vector2(42f, 12.25f), new Vector2(12.5f, 0.8f), wallN);
            MakeWall(parent, "Wall_StarRP_S", new Vector2(42f, -0.25f), new Vector2(12.5f, 0.8f), wallS);
            MakeWall(parent, "Wall_StarRP_E", new Vector2(48.25f, 6f), new Vector2(0.8f, 12.5f), wallE);
            MakeWall(parent, "Wall_StarRP_WN", new Vector2(35.75f, 9.875f), new Vector2(0.8f, 4.75f), wallW);
            MakeWall(parent, "Wall_StarRP_WS", new Vector2(35.75f, 2.125f), new Vector2(0.8f, 4.75f), wallW);

            StoryPanel xrp1 = MakePanel(parent, "XRP1", "RELAY x PRISM", new Vector2(39.2f, 9.0f),
                LoadBankPuzzle("Assets/Levels/MyPuzzles/Bank/2_Intersections/Relay_x_Prism/2W_Relay-Prism_A72_Predict_Cross_169.asset"), null, kioskSprite, white);
            xrp1.poweredBySets = new[] { setStarPrism, setRelay };
            StoryPanel xrp2 = MakePanel(parent, "XRP2", "RELAY x PRISM", new Vector2(39.2f, 3.0f),
                LoadBankPuzzle("Assets/Levels/MyPuzzles/Bank/2_Intersections/Relay_x_Prism/2W_Relay-Prism_S75_Route_Cross_168.asset"), new[] { xrp1 }, kioskSprite, white);
            StoryPanel xrp3 = MakePanel(parent, "XRP3", "RELAY x PRISM", new Vector2(44.8f, 6.0f),
                LoadBankPuzzle("Assets/Levels/MyPuzzles/Bank/2_Intersections/Relay_x_Prism/2W_Relay-Prism_S79_Predict_LShape_171.asset"), new[] { xrp2 }, kioskSprite, white);
            StorySet setStarRP = MakeSet(parent, "Set_Star_RP", "Relay x Prism", new[] { xrp1, xrp2, xrp3 }, new Vector2(41.58f, 11.35f), StoryRooms.RelayPrismTint, white);

            MakeCable(parent, "Cable_XP3_RP", xp3, new[] { new Vector2(19.5f, 22f), new Vector2(19.5f, 17.5f), new Vector2(16f, 17.5f), new Vector2(16f, 8.7f), new Vector2(35f, 8.7f), new Vector2(35f, 6f), new Vector2(39.2f, 6f), new Vector2(39.2f, 9.0f) }, cableSprite);
            MakeCable(parent, "Cable_R4_RP", r4, new[] { new Vector2(13.2f, 7.4f), new Vector2(19.6f, 7.4f), new Vector2(19.6f, 8.7f), new Vector2(33.5f, 8.7f), new Vector2(33.5f, 6f), new Vector2(39.2f, 6f), new Vector2(39.2f, 9.0f) }, cableSprite);
            MakeCable(parent, "Cable_XRP1_XRP2", xrp1, new[] { new Vector2(39.2f, 9.0f), new Vector2(39.2f, 3.0f) }, cableSprite);
            MakeCable(parent, "Cable_XRP2_XRP3", xrp2, new[] { new Vector2(39.2f, 3.0f), new Vector2(44.8f, 3.0f), new Vector2(44.8f, 6.0f) }, cableSprite);
            MakeAhaRing(parent, "Aha_StarRP", new Vector2(39.2f, 6.0f)); // B5: XRP1 straight north, XRP2 straight south, XRP3 straight east

            // ---- 1E. North Apex: Singularity Core Sanctum (0, 38), 14x12 [x: -7..7, y: 32..44] (Centered above Prism Tower!)
            MakeFloor(parent, "Floor_StarCoreCorr", new Vector2(0f, 30f), new Vector2(4f, 4f), floorSprite, floorTint(StoryRooms.SingularityTint));
            MakeWall(parent, "Wall_StarCoreCorr_W", new Vector2(-1.9f, 30f), new Vector2(0.8f, 3.5f), wallW);
            MakeWall(parent, "Wall_StarCoreCorr_E", new Vector2(1.9f, 30f), new Vector2(0.8f, 3.5f), wallE);
            // Final requiresSets (including Set_Star_SouthTriad) is wired below once the South Confluence set is created.
            StoryDoor dSingularity = MakeDoor(parent, "Door_Star_Singularity", new Vector2(0f, 30f), new Vector2(3f, 0.6f), null, doorSprite);

            MakeFloor(parent, "Floor_StarCore", new Vector2(0f, 38f), new Vector2(14f, 12f), floorSprite, floorTint(StoryRooms.SingularityTint));
            MakePointLight(parent, "Light_StarCore", new Vector2(0f, 38f), 11f, 1.25f, StoryRooms.SingularityTint, false);
            MakeWall(parent, "Wall_StarCore_N", new Vector2(0f, 44.25f), new Vector2(14.5f, 0.8f), wallN);
            MakeWall(parent, "Wall_StarCore_SW", new Vector2(-4.575f, 31.75f), new Vector2(6.15f, 0.8f), wallS);
            MakeWall(parent, "Wall_StarCore_SE", new Vector2(4.575f, 31.75f), new Vector2(6.15f, 0.8f), wallS);
            MakeWall(parent, "Wall_StarCore_W", new Vector2(-7.25f, 38f), new Vector2(0.8f, 12.5f), wallW);
            MakeWall(parent, "Wall_StarCore_E", new Vector2(7.25f, 38f), new Vector2(0.8f, 12.5f), wallE);
            // C2 cross-shaped sanctum: 2.4 x 2.4 solid blocks in the four corners leave a plus (panels sit in its four inner corners)
            MakeWall(parent, "Wall_StarCore_Block_SW", new Vector2(-5.65f, 33.35f), new Vector2(2.4f, 2.4f), wallN);
            MakeWall(parent, "Wall_StarCore_Block_SE", new Vector2(5.65f, 33.35f), new Vector2(2.4f, 2.4f), wallN);
            MakeWall(parent, "Wall_StarCore_Block_NW", new Vector2(-5.65f, 42.65f), new Vector2(2.4f, 2.4f), wallN);
            MakeWall(parent, "Wall_StarCore_Block_NE", new Vector2(5.65f, 42.65f), new Vector2(2.4f, 2.4f), wallN);

            StoryPanel xc1 = MakePanel(parent, "XC1", "SINGULARITY CORE", new Vector2(-3.8f, 35.2f),
                LoadBankPuzzle("Assets/Levels/MyPuzzles/Bank/3_Confluences/Clockwork_x_Prism_x_GlassWedge/3W_Clock-Prism-Glass_S100_Route_HShape_121.asset"), null, kioskSprite, white);
            xc1.poweredBySets = new[] { setStarCP, setStarRP, setStarRC };
            StoryPanel xc2 = MakePanel(parent, "XC2", "SINGULARITY CORE", new Vector2(3.8f, 35.2f),
                LoadBankPuzzle("Assets/Levels/MyPuzzles/Bank/4_SingularityCore/4W_Core_S97_Predict_Notch_009.asset"), new[] { xc1 }, kioskSprite, white);
            StoryPanel xc3 = MakePanel(parent, "XC3", "SINGULARITY CORE", new Vector2(-3.8f, 40.5f),
                LoadBankPuzzle("Assets/Levels/MyPuzzles/Bank/3_Confluences/Clockwork_x_Sleepers_x_GlassWedge/3W_Clock-Sleep-Glass_S98_Branch_Ring_122.asset"), new[] { xc2 }, kioskSprite, white);
            StoryPanel xc4 = MakePanel(parent, "XC4", "SINGULARITY CORE", new Vector2(3.8f, 40.5f),
                LoadBankPuzzle("Assets/Levels/MyPuzzles/Bank/4_SingularityCore/5W_Core_S93_Predict_Ring_097.asset"), new[] { xc3 }, kioskSprite, white);
            MakeSet(parent, "Set_Star_Core", "Sinking Star Core", new[] { xc1, xc2, xc3, xc4 }, new Vector2(-0.63f, 43.35f), StoryRooms.SingularityTint, white);

            MakeCable(parent, "Cable_XCP3_Core", xcp3, new[] { new Vector2(-19.5f, 19.5f), new Vector2(-19.5f, 22f), new Vector2(-0.6f, 22f), new Vector2(-0.6f, 30f) }, cableSprite);
            MakeCable(parent, "Cable_XRP3_Core", xrp3, new[] { new Vector2(44.8f, 6f), new Vector2(29f, 6f), new Vector2(16f, 6f), new Vector2(0.6f, 6f), new Vector2(0.6f, 30f) }, cableSprite);
            MakeCable(parent, "Cable_XRC3_Core", xrc3, new[] { new Vector2(26.5f, 3.5f), new Vector2(16f, 3.5f), new Vector2(16f, 6f), new Vector2(0f, 6f), new Vector2(0f, 35.2f), new Vector2(-3.8f, 35.2f) }, cableSprite);
            MakeCable(parent, "Cable_XC1_XC2", xc1, new[] { new Vector2(-3.8f, 35.2f), new Vector2(3.8f, 35.2f) }, cableSprite);
            MakeCable(parent, "Cable_XC2_XC3", xc2, new[] { new Vector2(3.8f, 35.2f), new Vector2(3.8f, 37.8f), new Vector2(-3.8f, 37.8f), new Vector2(-3.8f, 40.5f) }, cableSprite);
            MakeCable(parent, "Cable_XC3_XC4", xc3, new[] { new Vector2(-3.8f, 40.5f), new Vector2(3.8f, 40.5f) }, cableSprite);

            // ================================================================
            // CLUSTER 2: SYMMETRICAL SOUTH GALLERY INTERSECTION LATTICE
            // ================================================================

            Func<string, float, Color, StorySet[], StoryDoor> makeSouthDrop = (tag, x, tint, reqSets) =>
            {
                MakeFloor(parent, "Floor_Star" + tag + "Corr", new Vector2(x, -30f), new Vector2(4f, 4f), floorSprite, floorTint(tint));
                MakeWall(parent, "Wall_Star" + tag + "Corr_W", new Vector2(x - 1.9f, -30f), new Vector2(0.8f, 3.5f), wallW);
                MakeWall(parent, "Wall_Star" + tag + "Corr_E", new Vector2(x + 1.9f, -30f), new Vector2(0.8f, 3.5f), wallE);
                StoryDoor d = MakeDoor(parent, "Door_Star_" + tag, new Vector2(x, -30f), new Vector2(3f, 0.6f), null, doorSprite);
                d.requiresSets = reqSets;
                return d;
            };

            // ---- 2A. South-West: Sleepers x Glass (-18, -36), 14x8 [x: -25..-11, y: -40..-32]
            makeSouthDrop("SG", -18f, StoryRooms.SleepGlassTint, new[] { setSleep, setOneWay });
            MakeFloor(parent, "Floor_StarSG", new Vector2(-18f, -36f), new Vector2(14f, 8f), floorSprite, floorTint(StoryRooms.SleepGlassTint));
            MakePointLight(parent, "Light_StarSG", new Vector2(-18f, -36f), 8.5f, 0.9f, StoryRooms.SleepGlassTint, false);
            MakeWall(parent, "Wall_StarSG_NW", new Vector2(-22.575f, -31.75f), new Vector2(6.15f, 0.8f), wallN);
            MakeWall(parent, "Wall_StarSG_NE", new Vector2(-13.425f, -31.75f), new Vector2(6.15f, 0.8f), wallN);
            MakeWall(parent, "Wall_StarSG_S", new Vector2(-18f, -40.25f), new Vector2(14.5f, 0.8f), wallS);
            MakeWall(parent, "Wall_StarSG_W", new Vector2(-25.25f, -36f), new Vector2(0.8f, 8.5f), wallW);
            // East wall split around y = -36 ([-37.5..-34.5]) for horizontal bridge to Echoes x Glass
            MakeWall(parent, "Wall_StarSG_EN", new Vector2(-10.75f, -33.125f), new Vector2(0.8f, 2.75f), wallE);
            MakeWall(parent, "Wall_StarSG_ES", new Vector2(-10.75f, -38.875f), new Vector2(0.8f, 2.75f), wallE);

            StoryPanel sg1 = MakePanel(parent, "SG1", "SLEEPERS x GLASS", new Vector2(-14.5f, -36.7f),
                LoadBankPuzzle("Assets/Levels/MyPuzzles/Bank/2_Intersections/Sleepers_x_GlassWedge/2W_Sleep-Glass_A69_Branch_HShape_085.asset"), null, kioskSprite, white);
            sg1.poweredBySets = new[] { setSleep, setOneWay };
            StoryPanel sg2 = MakePanel(parent, "SG2", "SLEEPERS x GLASS", new Vector2(-18.0f, -36.7f),
                LoadBankPuzzle("Assets/Levels/MyPuzzles/Bank/2_Intersections/Sleepers_x_GlassWedge/2W_Sleep-Glass_A69_Branch_Cross_101.asset"), new[] { sg1 }, kioskSprite, white);
            StoryPanel sg3 = MakePanel(parent, "SG3", "SLEEPERS x GLASS", new Vector2(-21.5f, -36.7f),
                LoadBankPuzzle("Assets/Levels/MyPuzzles/Bank/2_Intersections/Sleepers_x_GlassWedge/2W_Sleep-Glass_A73_Branch_UShape_133.asset"), new[] { sg2 }, kioskSprite, white);
            StorySet setStarSG = MakeSet(parent, "Set_Star_SG", "Sleepers x Glass", new[] { sg1, sg2, sg3 }, new Vector2(-22.0f, -32.55f), StoryRooms.SleepGlassTint, white);

            MakeCable(parent, "Cable_S4_SG", s4, new[] { s4.Position, new Vector2(0f, -25.5f), new Vector2(-17.7f, -25.5f), new Vector2(-17.7f, -36.7f), new Vector2(-14.5f, -36.7f) }, cableSprite);
            MakeCable(parent, "Cable_D5_SG", d5, new[] { d5.Position, new Vector2(-18.3f, -25.5f), new Vector2(-18.3f, -36.7f), new Vector2(-14.5f, -36.7f) }, cableSprite);
            MakeCable(parent, "Cable_SG1_SG2", sg1, new[] { new Vector2(-14.5f, -36.7f), new Vector2(-18.0f, -36.7f) }, cableSprite);
            MakeCable(parent, "Cable_SG2_SG3", sg2, new[] { new Vector2(-18.0f, -36.7f), new Vector2(-21.5f, -36.7f) }, cableSprite);

            // ---- 2B. South-Center: Echoes x Glass (0, -36), 14x8 [x: -7..7, y: -40..-32]
            makeSouthDrop("EG", 0f, StoryRooms.EchoGlassTint, new[] { setOneWay, setEcho });
            MakeFloor(parent, "Floor_StarEG", new Vector2(0f, -36f), new Vector2(14f, 8f), floorSprite, floorTint(StoryRooms.EchoGlassTint));
            MakePointLight(parent, "Light_StarEG", new Vector2(0f, -36f), 8.5f, 0.9f, StoryRooms.EchoGlassTint, false);
            MakeWall(parent, "Wall_StarEG_NW", new Vector2(-4.575f, -31.75f), new Vector2(6.15f, 0.8f), wallN);
            MakeWall(parent, "Wall_StarEG_NE", new Vector2(4.575f, -31.75f), new Vector2(6.15f, 0.8f), wallN);
            MakeWall(parent, "Wall_StarEG_SW", new Vector2(-4.575f, -40.25f), new Vector2(6.15f, 0.8f), wallS);
            MakeWall(parent, "Wall_StarEG_SE", new Vector2(4.575f, -40.25f), new Vector2(6.15f, 0.8f), wallS);
            MakeWall(parent, "Wall_StarEG_WN", new Vector2(-7.25f, -33.125f), new Vector2(0.8f, 2.75f), wallW);
            MakeWall(parent, "Wall_StarEG_WS", new Vector2(-7.25f, -38.875f), new Vector2(0.8f, 2.75f), wallW);
            MakeWall(parent, "Wall_StarEG_EN", new Vector2(7.25f, -33.125f), new Vector2(0.8f, 2.75f), wallE);
            MakeWall(parent, "Wall_StarEG_ES", new Vector2(7.25f, -38.875f), new Vector2(0.8f, 2.75f), wallE);

            StoryPanel eg1 = MakePanel(parent, "EG1", "ECHOES x GLASS", new Vector2(-3.8f, -34.7f),
                LoadBankPuzzle("Assets/Levels/MyPuzzles/Bank/2_Intersections/Echoes_x_GlassWedge/2W_Echo-Glass_A59_Route_LShape_208.asset"), null, kioskSprite, white);
            eg1.poweredBySets = new[] { setOneWay, setEcho };
            StoryPanel eg2 = MakePanel(parent, "EG2", "ECHOES x GLASS", new Vector2(3.8f, -34.7f),
                LoadBankPuzzle("Assets/Levels/MyPuzzles/Bank/2_Intersections/Echoes_x_GlassWedge/2W_Echo-Glass_A60_Predict_UShape_206.asset"), new[] { eg1 }, kioskSprite, white);
            StoryPanel eg3 = MakePanel(parent, "EG3", "ECHOES x GLASS", new Vector2(3.8f, -38.0f),
                LoadBankPuzzle("Assets/Levels/MyPuzzles/Bank/2_Intersections/Echoes_x_GlassWedge/2W_Echo-Glass_A63_Route_Cross_205.asset"), new[] { eg2 }, kioskSprite, white);
            StorySet setStarEG = MakeSet(parent, "Set_Star_EG", "Echoes x Glass", new[] { eg1, eg2, eg3 }, new Vector2(-4.8f, -32.55f), StoryRooms.EchoGlassTint, white);

            MakeCable(parent, "Cable_D5_EG", d5, new[] { d5.Position, new Vector2(-17f, -27.2f), new Vector2(-0.5f, -27.2f), new Vector2(-0.5f, -34.7f), new Vector2(-3.8f, -34.7f) }, cableSprite);
            MakeCable(parent, "Cable_K5_EG", k5, new[] { k5.Position, new Vector2(17f, -27.2f), new Vector2(0.5f, -27.2f), new Vector2(0.5f, -34.7f), new Vector2(-3.8f, -34.7f) }, cableSprite);
            MakeCable(parent, "Cable_EG1_EG2", eg1, new[] { new Vector2(-3.8f, -34.7f), new Vector2(3.8f, -34.7f) }, cableSprite);
            MakeCable(parent, "Cable_EG2_EG3", eg2, new[] { new Vector2(3.8f, -34.7f), new Vector2(3.8f, -38.0f) }, cableSprite);

            // ---- 2C. South-East: Clockwork x Echoes (+18, -36), 14x8 [x: 11..25, y: -40..-32] (Exact East mirror of Sleepers x Glass!)
            makeSouthDrop("CE", 18f, StoryRooms.ClockEchoTint, new[] { setEcho, setCog });
            MakeFloor(parent, "Floor_StarCE", new Vector2(18f, -36f), new Vector2(14f, 8f), floorSprite, floorTint(StoryRooms.ClockEchoTint));
            MakePointLight(parent, "Light_StarCE", new Vector2(18f, -36f), 8.5f, 0.9f, StoryRooms.ClockEchoTint, false);
            MakeWall(parent, "Wall_StarCE_NW", new Vector2(13.425f, -31.75f), new Vector2(6.15f, 0.8f), wallN);
            MakeWall(parent, "Wall_StarCE_NE", new Vector2(22.575f, -31.75f), new Vector2(6.15f, 0.8f), wallN);
            MakeWall(parent, "Wall_StarCE_S", new Vector2(18f, -40.25f), new Vector2(14.5f, 0.8f), wallS);
            MakeWall(parent, "Wall_StarCE_E", new Vector2(25.25f, -36f), new Vector2(0.8f, 8.5f), wallE);
            MakeWall(parent, "Wall_StarCE_WN", new Vector2(10.75f, -33.125f), new Vector2(0.8f, 2.75f), wallW);
            MakeWall(parent, "Wall_StarCE_WS", new Vector2(10.75f, -38.875f), new Vector2(0.8f, 2.75f), wallW);

            StoryPanel ce1 = MakePanel(parent, "CE1", "CLOCKWORK x ECHOES", new Vector2(14.5f, -36.7f),
                LoadBankPuzzle("Assets/Levels/MyPuzzles/Bank/2_Intersections/Clockwork_x_Echoes/2W_Clock-Echo_A58_Predict_UShape_189.asset"), null, kioskSprite, white);
            ce1.poweredBySets = new[] { setEcho, setCog };
            StoryPanel ce2 = MakePanel(parent, "CE2", "CLOCKWORK x ECHOES", new Vector2(18.0f, -36.7f),
                LoadBankPuzzle("Assets/Levels/MyPuzzles/Bank/2_Intersections/Clockwork_x_Echoes/2W_Clock-Echo_A71_Route_Notch_191.asset"), new[] { ce1 }, kioskSprite, white);
            StoryPanel ce3 = MakePanel(parent, "CE3", "CLOCKWORK x ECHOES", new Vector2(21.5f, -36.7f),
                LoadBankPuzzle("Assets/Levels/MyPuzzles/Bank/2_Intersections/Clockwork_x_Echoes/2W_Clock-Echo_A72_Route_Cross_188.asset"), new[] { ce2 }, kioskSprite, white);
            StorySet setStarCE = MakeSet(parent, "Set_Star_CE", "Clockwork x Echoes", new[] { ce1, ce2, ce3 }, new Vector2(21.0f, -32.55f), StoryRooms.ClockEchoTint, white);

            MakeCable(parent, "Cable_K5_CE", k5, new[] { k5.Position, new Vector2(17.7f, -25.5f), new Vector2(17.7f, -36.7f), new Vector2(14.5f, -36.7f) }, cableSprite);
            MakeCable(parent, "Cable_Q4_CE", q4, new[] { q4.Position, new Vector2(18.3f, -25.5f), new Vector2(18.3f, -36.7f), new Vector2(14.5f, -36.7f) }, cableSprite);
            MakeCable(parent, "Cable_CE1_CE2", ce1, new[] { new Vector2(14.5f, -36.7f), new Vector2(18.0f, -36.7f) }, cableSprite);
            MakeCable(parent, "Cable_CE2_CE3", ce2, new[] { new Vector2(18.0f, -36.7f), new Vector2(21.5f, -36.7f) }, cableSprite);

            // Symmetrical horizontal corridors linking Sleepers x Glass <-> Echoes x Glass <-> Clockwork x Echoes
            MakeFloor(parent, "Floor_StarSGEGCorr", new Vector2(-9f, -36f), new Vector2(4f, 4f), floorSprite, floorTint(StoryRooms.EchoGlassTint));
            MakeWall(parent, "Wall_StarSGEGCorr_N", new Vector2(-9f, -34.1f), new Vector2(3.5f, 0.8f), wallN);
            MakeWall(parent, "Wall_StarSGEGCorr_S", new Vector2(-9f, -37.9f), new Vector2(3.5f, 0.8f), wallS);
            StoryDoor dSGEG = MakeDoor(parent, "Door_Star_SG_EG", new Vector2(-9f, -36f), new Vector2(0.6f, 3f), null, doorSprite);
            dSGEG.requiresSets = new[] { setStarSG, setStarEG };

            MakeFloor(parent, "Floor_StarCEEGCorr", new Vector2(9f, -36f), new Vector2(4f, 4f), floorSprite, floorTint(StoryRooms.EchoGlassTint));
            MakeWall(parent, "Wall_StarCEEGCorr_N", new Vector2(9f, -34.1f), new Vector2(3.5f, 0.8f), wallN);
            MakeWall(parent, "Wall_StarCEEGCorr_S", new Vector2(9f, -37.9f), new Vector2(3.5f, 0.8f), wallS);
            StoryDoor dCEEG = MakeDoor(parent, "Door_Star_CE_EG", new Vector2(9f, -36f), new Vector2(0.6f, 3f), null, doorSprite);
            dCEEG.requiresSets = new[] { setStarCE, setStarEG };

            // ---- 2D. South Apex: South 3-Way Confluence (0, -48), 16x8 [x: -8..8, y: -52..-44]
            MakeFloor(parent, "Floor_StarSouthCorr", new Vector2(0f, -42f), new Vector2(4f, 4f), floorSprite, floorTint(StoryRooms.SouthTriadTint));
            MakeWall(parent, "Wall_StarSouthCorr_W", new Vector2(-1.9f, -42f), new Vector2(0.8f, 3.5f), wallW);
            MakeWall(parent, "Wall_StarSouthCorr_E", new Vector2(1.9f, -42f), new Vector2(0.8f, 3.5f), wallE);
            StoryDoor dSouthTriad = MakeDoor(parent, "Door_Star_SouthTriad", new Vector2(0f, -42f), new Vector2(3f, 0.6f), null, doorSprite);
            dSouthTriad.requiresSets = new[] { setStarSG, setStarEG, setStarCE };

            MakeFloor(parent, "Floor_StarSouthTriad", new Vector2(0f, -48f), new Vector2(16f, 8f), floorSprite, floorTint(StoryRooms.SouthTriadTint));
            MakePointLight(parent, "Light_StarSouthTriad", new Vector2(0f, -48f), 9.5f, 1.05f, StoryRooms.SouthTriadTint, false);
            MakeWall(parent, "Wall_StarSouth_NW", new Vector2(-5.075f, -43.75f), new Vector2(7.15f, 0.8f), wallN);
            MakeWall(parent, "Wall_StarSouth_NE", new Vector2(5.075f, -43.75f), new Vector2(7.15f, 0.8f), wallN);
            MakeWall(parent, "Wall_StarSouth_S", new Vector2(0f, -52.25f), new Vector2(16.5f, 0.8f), wallS);
            MakeWall(parent, "Wall_StarSouth_W", new Vector2(-8.25f, -48f), new Vector2(0.8f, 8.5f), wallW);
            MakeWall(parent, "Wall_StarSouth_E", new Vector2(8.25f, -48f), new Vector2(0.8f, 8.5f), wallE);

            StoryPanel st1 = MakePanel(parent, "ST1", "SOUTH CONFLUENCE", new Vector2(-4.5f, -48f),
                LoadBankPuzzle("Assets/Levels/MyPuzzles/Bank/3_Confluences/Sleepers_x_Echoes_x_GlassWedge/3W_Sleep-Echo-Glass_A70_Route_UShape_071.asset"), null, kioskSprite, white);
            st1.poweredBySets = new[] { setStarSG, setStarEG, setStarCE };
            StoryPanel st2 = MakePanel(parent, "ST2", "SOUTH CONFLUENCE", new Vector2(0f, -48f),
                LoadBankPuzzle("Assets/Levels/MyPuzzles/Bank/3_Confluences/Clockwork_x_Sleepers_x_GlassWedge/3W_Clock-Sleep-Glass_S98_Route_Ring_130.asset"), new[] { st1 }, kioskSprite, white);
            StoryPanel st3 = MakePanel(parent, "ST3", "SOUTH CONFLUENCE", new Vector2(4.5f, -48f),
                LoadBankPuzzle("Assets/Levels/MyPuzzles/Bank/3_Confluences/Clockwork_x_Sleepers_x_GlassWedge/3W_Clock-Sleep-Glass_S100_Branch_Notch_065.asset"), new[] { st2 }, kioskSprite, white);
            StorySet setSouthTriad = MakeSet(parent, "Set_Star_SouthTriad", "South Confluence", new[] { st1, st2, st3 }, new Vector2(-4.8f, -44.55f), StoryRooms.SouthTriadTint, white);

            // Require South Confluence for Singularity Core too, since XC1..XC4 combine South Gallery pieces (Sleepers, Glass, Wedges, Counter-Cogs) with North/East mechanics!
            dSingularity.requiresSets = new[] { setStarCP, setStarRP, setStarRC, setSouthTriad };
            xc1.poweredBySets = new[] { setStarCP, setStarRP, setStarRC, setSouthTriad };
            MakeCable(parent, "Cable_ST3_Core", st3, new[] { new Vector2(4.5f, -48f), new Vector2(0f, -48f), new Vector2(0f, 30f) }, cableSprite);

            MakeCable(parent, "Cable_SG3_Triad", sg3, new[] { new Vector2(-21.5f, -36.7f), new Vector2(-21.5f, -36.0f), new Vector2(-0.5f, -36.0f), new Vector2(-0.5f, -42.0f) }, cableSprite);
            MakeCable(parent, "Cable_EG3_Triad", eg3, new[] { new Vector2(3.8f, -38.0f), new Vector2(0f, -38.0f), new Vector2(0f, -46.3f), new Vector2(-4.5f, -46.3f), new Vector2(-4.5f, -48.0f) }, cableSprite);
            MakeCable(parent, "Cable_CE3_Triad", ce3, new[] { new Vector2(21.5f, -36.7f), new Vector2(21.5f, -36.0f), new Vector2(0.5f, -36.0f), new Vector2(0.5f, -42.0f) }, cableSprite);
            MakeCable(parent, "Cable_ST1_ST2", st1, new[] { new Vector2(-4.5f, -48f), new Vector2(0f, -48f) }, cableSprite);
            MakeCable(parent, "Cable_ST2_ST3", st2, new[] { new Vector2(0f, -48f), new Vector2(4.5f, -48f) }, cableSprite);
        }

        private static void BuildFacility(Font font)
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            Dictionary<string, StoryPuzzleAsset> puzzleAssets = EnsureStarterPuzzleAssets();

            // Camera with follow - placed at z = -10 so 2D world sprites are clearly visible
            var camGo = new GameObject("Main Camera") { tag = "MainCamera" };
            camGo.transform.position = new Vector3(0f, -8f, -10f);
            var cam = camGo.AddComponent<Camera>();
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0.08f, 0.10f, 0.14f, 1f);
            cam.orthographic = true;
            cam.orthographicSize = 6.0f;
            cam.nearClipPlane = 0.1f;
            cam.farClipPlane = 50f;
            camGo.AddComponent<AudioListener>();
            var follow = camGo.AddComponent<CameraFollow>();
            follow.smoothTime = 0.12f;
            follow.cameraZ = -10f;

            // Global ambient light: bright and crisp so the facility environment is immediately clear
            var globalLightGo = new GameObject("Global Light 2D");
            var globalLight = globalLightGo.AddComponent<Light2D>();
            globalLight.lightType = Light2D.LightType.Global;
            globalLight.color = new Color(0.65f, 0.72f, 0.85f, 1f);
            globalLight.intensity = 0.75f;

            Sprite white = LoadSprite("White");
            Sprite circle = LoadSprite("Circle");
            Sprite floorSprite = LoadSprite("Env_Floor");
            Sprite wallSpriteN = LoadSprite("Env_Wall");
            Sprite wallSpriteS = LoadSprite("Env_Wall_S");
            Sprite wallSpriteW = LoadSprite("Env_Wall_W");
            Sprite wallSpriteE = LoadSprite("Env_Wall_E");
            Sprite doorSprite = LoadSprite("Env_Door");
            Sprite kioskSprite = LoadSprite("Env_Kiosk");
            Sprite cableSprite = LoadSprite("Env_Cable");
            Sprite playerSprite = LoadSprite("Env_Player");

            var env = new GameObject("Environment");

            // Zone tints: each wing has its own colour so you always know where you are.
            Color mirrorTint = new Color(0.78f, 0.92f, 1f, 1f);
            Color relayTint = new Color(1f, 0.82f, 0.96f, 1f);
            Color clockTint = new Color(1f, 0.92f, 0.74f, 1f);
            Color towerTint = new Color(0.80f, 1f, 0.96f, 1f);
            Color vaultTint = new Color(0.90f, 0.80f, 1f, 1f);

            // Floors (all snapped to exact integer min/max bounds so 1x1 floor tiles align seamlessly across rooms & corridors)
            MakeFloor(env.transform, "Floor_Ent", new Vector2(0f, -6f), new Vector2(10f, 10f), floorSprite);
            MakeFloor(env.transform, "Floor_Corr1", new Vector2(0f, 1f), new Vector2(4f, 4f), floorSprite);
            MakeFloor(env.transform, "Floor_Hub", new Vector2(0f, 7.5f), new Vector2(12f, 9f), floorSprite);
            MakeFloor(env.transform, "Floor_MCorr1", new Vector2(-8.5f, 6f), new Vector2(5f, 4f), floorSprite, mirrorTint);
            MakeFloor(env.transform, "Floor_M12", new Vector2(-16f, 6f), new Vector2(10f, 10f), floorSprite, mirrorTint);
            MakeFloor(env.transform, "Floor_MCorr2", new Vector2(-22.5f, 6f), new Vector2(3f, 4f), floorSprite, mirrorTint);
            MakeFloor(env.transform, "Floor_M34", new Vector2(-29f, 6f), new Vector2(10f, 10f), floorSprite, mirrorTint);
            MakeFloor(env.transform, "Floor_MCorr3", new Vector2(-35f, 6f), new Vector2(2f, 4f), floorSprite, mirrorTint);
            MakeFloor(env.transform, "Floor_M56", new Vector2(-42f, 6f), new Vector2(12f, 12f), floorSprite, mirrorTint);
            MakeFloor(env.transform, "Floor_EastCorr", new Vector2(8.5f, 6f), new Vector2(5f, 6f), floorSprite);
            MakeFloor(env.transform, "Floor_Relay", new Vector2(16f, 11f), new Vector2(10f, 10f), floorSprite, relayTint);
            MakeFloor(env.transform, "Floor_Clockwork", new Vector2(16f, 1f), new Vector2(10f, 10f), floorSprite, clockTint);
            MakeFloor(env.transform, "Floor_TowerCorr", new Vector2(0f, 14f), new Vector2(4f, 4f), floorSprite, towerTint);
            MakeFloor(env.transform, "Floor_Tower", new Vector2(0f, 22f), new Vector2(12f, 12f), floorSprite, towerTint);
            MakeFloor(env.transform, "Floor_Vault", new Vector2(9.5f, -9f), new Vector2(9f, 6f), floorSprite, vaultTint);

            // Vault II: an east chamber (via Door_VaultN) and a south chamber (via Door_VaultS), chosen with branch panel B1
            MakeFloor(env.transform, "Floor_VaultN", new Vector2(18.5f, -9f), new Vector2(9f, 6f), floorSprite, vaultTint);
            MakeFloor(env.transform, "Floor_VaultS", new Vector2(9.5f, -15f), new Vector2(9f, 6f), floorSprite, vaultTint);

            // Tutorial Annex: three chambers aligned directly beneath Mirror Hall (-16, -29, -42)
            Color tutorialTint = new Color(0.82f, 1f, 0.82f, 1f);
            MakeFloor(env.transform, "Floor_AnnexCorr0", new Vector2(-8f, -6f), new Vector2(6f, 4f), floorSprite, tutorialTint);
            MakeFloor(env.transform, "Floor_AnnexA", new Vector2(-16f, -7f), new Vector2(10f, 8f), floorSprite, tutorialTint);
            MakeFloor(env.transform, "Floor_AnnexCorr1", new Vector2(-22.5f, -6f), new Vector2(3f, 4f), floorSprite, tutorialTint);
            MakeFloor(env.transform, "Floor_AnnexB", new Vector2(-29f, -7f), new Vector2(10f, 8f), floorSprite, tutorialTint);
            MakeFloor(env.transform, "Floor_AnnexCorr2", new Vector2(-35.5f, -6f), new Vector2(3f, 4f), floorSprite, tutorialTint);
            MakeFloor(env.transform, "Floor_AnnexC", new Vector2(-42f, -7f), new Vector2(10f, 8f), floorSprite, tutorialTint);

            // Perimeter Walls with Colliders (all uniform 0.8-thick = exact 1.0 wall tile at PPU=80, flush at every corner)
            // Entrance
            // South wall has a gap (x -1.5 .. 1.5) for Door_Gallery, the way into the South Gallery wing
            MakeWall(env.transform, "Wall_Ent_S_W", new Vector2(-3.575f, -11.25f), new Vector2(4.15f, 0.8f), wallSpriteS);
            MakeWall(env.transform, "Wall_Ent_S_E", new Vector2(3.575f, -11.25f), new Vector2(4.15f, 0.8f), wallSpriteS);
            // West wall is split to leave a gap for Door_Annex (y -7.5 .. -4.5), the way into the Tutorial Annex.
            MakeWall(env.transform, "Wall_Ent_W_N", new Vector2(-5.25f, -2.625f), new Vector2(0.8f, 3.75f), wallSpriteW);
            MakeWall(env.transform, "Wall_Ent_W_S", new Vector2(-5.25f, -9.375f), new Vector2(0.8f, 3.75f), wallSpriteW);
            // East wall has a gap (y -10.5 .. -7.5) for Door_Vault
            MakeWall(env.transform, "Wall_Ent_E_N", new Vector2(5.25f, -4.125f), new Vector2(0.8f, 6.75f), wallSpriteE);
            MakeWall(env.transform, "Wall_Ent_E_S", new Vector2(5.25f, -11.375f), new Vector2(0.8f, 1.75f), wallSpriteE);
            MakeWall(env.transform, "Wall_Ent_NW", new Vector2(-3.575f, -0.75f), new Vector2(4.15f, 0.8f), wallSpriteN);
            MakeWall(env.transform, "Wall_Ent_NE", new Vector2(3.575f, -0.75f), new Vector2(4.15f, 0.8f), wallSpriteN);

            // Secret vault east of the Entrance (reached through Door_Vault)
            MakeWall(env.transform, "Wall_Vault_N", new Vector2(9.75f, -5.75f), new Vector2(9.0f, 0.8f), wallSpriteN);
            // South wall has a gap (x 6.7 .. 9.7) for Door_VaultS
            MakeWall(env.transform, "Wall_Vault_S_W", new Vector2(5.975f, -12.0f), new Vector2(1.45f, 0.8f), wallSpriteS);
            // B2 window: W3/W4 glow can be seen from the vault through this glass (the blocker keeps the chambers separate)
            MakeWall(env.transform, "Wall_Vault_S_E1", new Vector2(10.5f, -12.0f), new Vector2(1.6f, 0.8f), wallSpriteS);
            MakeWall(env.transform, "Wall_Vault_S_E2", new Vector2(13.675f, -12.0f), new Vector2(1.15f, 0.8f), wallSpriteS);
            MakeWindow(env.transform, "Window_Vault", new Vector2(12.2f, -12.0f), new Vector2(1.8f, 0.8f), white, new Color(0.6f, 0.85f, 1f, 0.35f));
            // East wall has a gap (y -10.5 .. -7.5) for Door_VaultN
            MakeWall(env.transform, "Wall_Vault_E_N", new Vector2(14.0f, -6.625f), new Vector2(0.8f, 1.75f), wallSpriteE);
            MakeWall(env.transform, "Wall_Vault_E_S", new Vector2(14.0f, -11.375f), new Vector2(0.8f, 1.75f), wallSpriteE);

            // Corr 1
            MakeWall(env.transform, "Wall_Corr1_W", new Vector2(-1.9f, 1f), new Vector2(0.8f, 3.5f), wallSpriteW);
            MakeWall(env.transform, "Wall_Corr1_E", new Vector2(1.9f, 1f), new Vector2(0.8f, 3.5f), wallSpriteE);

            // Hub (y: 3 .. 12, x: -6 .. 6)
            MakeWall(env.transform, "Wall_Hub_SW", new Vector2(-4.075f, 2.75f), new Vector2(5.15f, 0.8f), wallSpriteS);
            // B1 alcove (south wall, x 3.4..5.4): holds B2. Wall pieces: stub, two side walls, back wall, stub.
            MakeWall(env.transform, "Wall_Hub_SE", new Vector2(2.05f, 2.75f), new Vector2(1.1f, 0.8f), wallSpriteS);
            MakeWall(env.transform, "Wall_Hub_SE2", new Vector2(6.425f, 2.75f), new Vector2(0.45f, 0.8f), wallSpriteS);
            MakeWall(env.transform, "Wall_Hub_Alc_B2_L", new Vector2(3.0f, 2.05f), new Vector2(0.8f, 2.2f), wallSpriteW);
            MakeWall(env.transform, "Wall_Hub_Alc_B2_R", new Vector2(5.8f, 2.05f), new Vector2(0.8f, 2.2f), wallSpriteE);
            MakeWall(env.transform, "Wall_Hub_Alc_B2_Back", new Vector2(4.4f, 1.35f), new Vector2(3.6f, 0.8f), wallSpriteS);
            // C1 ring hub: a central 2.6 x 2.6 pillar; HB1-3 sit around it, H1 on the far (east) side
            MakeWall(env.transform, "Wall_Hub_Pillar", new Vector2(0f, 7.5f), new Vector2(2.6f, 2.6f), wallSpriteN);
            MakeWall(env.transform, "Wall_Hub_WS", new Vector2(-6.25f, 3.625f), new Vector2(0.8f, 1.75f), wallSpriteW);
            MakeWall(env.transform, "Wall_Hub_WN", new Vector2(-6.25f, 9.875f), new Vector2(0.8f, 4.75f), wallSpriteW);
            MakeWall(env.transform, "Wall_Hub_ES", new Vector2(6.25f, 3.025f), new Vector2(0.8f, 0.55f), wallSpriteE);
            MakeWall(env.transform, "Wall_Hub_EN", new Vector2(6.25f, 10.475f), new Vector2(0.8f, 3.55f), wallSpriteE);
            MakeWall(env.transform, "Wall_Hub_NW", new Vector2(-4.075f, 12.25f), new Vector2(5.15f, 0.8f), wallSpriteN);
            // B1 alcove (north wall, x 3.4..5.4): holds C0.
            MakeWall(env.transform, "Wall_Hub_NE", new Vector2(2.05f, 12.25f), new Vector2(1.1f, 0.8f), wallSpriteN);
            MakeWall(env.transform, "Wall_Hub_NE2", new Vector2(6.425f, 12.25f), new Vector2(0.45f, 0.8f), wallSpriteN);
            MakeWall(env.transform, "Wall_Hub_Alc_C0_L", new Vector2(3.0f, 12.75f), new Vector2(0.8f, 1.8f), wallSpriteW);
            MakeWall(env.transform, "Wall_Hub_Alc_C0_R", new Vector2(5.8f, 12.75f), new Vector2(0.8f, 1.8f), wallSpriteE);
            MakeWall(env.transform, "Wall_Hub_Alc_C0_Back", new Vector2(4.4f, 13.25f), new Vector2(3.6f, 0.8f), wallSpriteN);

            // Mirror Hall Corr 1
            MakeWall(env.transform, "Wall_MCorr1_N", new Vector2(-8.5f, 7.9f), new Vector2(4.5f, 0.8f), wallSpriteN);
            MakeWall(env.transform, "Wall_MCorr1_S", new Vector2(-8.5f, 4.1f), new Vector2(4.5f, 0.8f), wallSpriteS);

            // Chamber 1 (M1, M2)
            MakeWall(env.transform, "Wall_M1_N", new Vector2(-16f, 11.25f), new Vector2(10.5f, 0.8f), wallSpriteN);
            MakeWall(env.transform, "Wall_M1_S", new Vector2(-16f, 0.75f), new Vector2(10.5f, 0.8f), wallSpriteS);
            MakeWall(env.transform, "Wall_M1_EN", new Vector2(-10.75f, 9.375f), new Vector2(0.8f, 3.75f), wallSpriteE);
            MakeWall(env.transform, "Wall_M1_ES", new Vector2(-10.75f, 2.625f), new Vector2(0.8f, 3.75f), wallSpriteE);
            MakeWall(env.transform, "Wall_M1_WN", new Vector2(-21.25f, 9.375f), new Vector2(0.8f, 3.75f), wallSpriteW);
            MakeWall(env.transform, "Wall_M1_WS", new Vector2(-21.25f, 2.625f), new Vector2(0.8f, 3.75f), wallSpriteW);

            // Mirror Hall Corr 2
            MakeWall(env.transform, "Wall_MCorr2_N", new Vector2(-22.5f, 7.9f), new Vector2(2.5f, 0.8f), wallSpriteN);
            MakeWall(env.transform, "Wall_MCorr2_S", new Vector2(-22.5f, 4.1f), new Vector2(2.5f, 0.8f), wallSpriteS);

            // Chamber 2 (M3, M4)
            MakeWall(env.transform, "Wall_M2_N", new Vector2(-29f, 11.25f), new Vector2(10.5f, 0.8f), wallSpriteN);
            MakeWall(env.transform, "Wall_M2_S", new Vector2(-29f, 0.75f), new Vector2(10.5f, 0.8f), wallSpriteS);
            MakeWall(env.transform, "Wall_M2_EN", new Vector2(-23.75f, 9.375f), new Vector2(0.8f, 3.75f), wallSpriteE);
            MakeWall(env.transform, "Wall_M2_ES", new Vector2(-23.75f, 2.625f), new Vector2(0.8f, 3.75f), wallSpriteE);
            MakeWall(env.transform, "Wall_M2_WN", new Vector2(-34.25f, 9.375f), new Vector2(0.8f, 3.75f), wallSpriteW);
            MakeWall(env.transform, "Wall_M2_WS", new Vector2(-34.25f, 2.625f), new Vector2(0.8f, 3.75f), wallSpriteW);

            // Mirror Hall Corr 3
            MakeWall(env.transform, "Wall_MCorr3_N", new Vector2(-35f, 7.9f), new Vector2(1.5f, 0.8f), wallSpriteN);
            MakeWall(env.transform, "Wall_MCorr3_S", new Vector2(-35f, 4.1f), new Vector2(1.5f, 0.8f), wallSpriteS);

            // Chamber 3 (M5, M6)
            MakeWall(env.transform, "Wall_M3_N", new Vector2(-42f, 12.25f), new Vector2(12.5f, 0.8f), wallSpriteN);
            MakeWall(env.transform, "Wall_M3_S", new Vector2(-42f, -0.25f), new Vector2(12.5f, 0.8f), wallSpriteS);
            MakeWall(env.transform, "Wall_M3_EN", new Vector2(-35.75f, 9.875f), new Vector2(0.8f, 4.75f), wallSpriteE);
            MakeWall(env.transform, "Wall_M3_ES", new Vector2(-35.75f, 2.125f), new Vector2(0.8f, 4.75f), wallSpriteE);
            MakeWall(env.transform, "Wall_M3_W", new Vector2(-48.25f, 6f), new Vector2(0.8f, 12.5f), wallSpriteW);
            // B3 partition: M5 stands behind this free-standing wall; walk round it (the door row y = 6 leads straight at it)
            MakeWall(env.transform, "Wall_M3_Div", new Vector2(-44.6f, 6f), new Vector2(0.8f, 4.0f), wallSpriteW);

            // East Corr & Wings (y: 3 .. 9 so both Door_Clockwork and Door_Relay sit inside the corridor)
            MakeWall(env.transform, "Wall_EastCorr_N", new Vector2(8.5f, 9.1f), new Vector2(4.5f, 0.8f), wallSpriteN);
            MakeWall(env.transform, "Wall_EastCorr_S", new Vector2(8.5f, 2.9f), new Vector2(4.5f, 0.8f), wallSpriteS);

            // Relay: North gap at x = 16 ([14.5, 17.5] -> Pure Prism Spoke), East gap at y = 8.5 ([7.5, 9.5] -> Relay x Clockwork)
            MakeWall(env.transform, "Wall_Relay_NW", new Vector2(12.625f, 16.25f), new Vector2(3.75f, 0.8f), wallSpriteN);
            MakeWall(env.transform, "Wall_Relay_NE", new Vector2(19.375f, 16.25f), new Vector2(3.75f, 0.8f), wallSpriteN);
            MakeWall(env.transform, "Wall_Relay_E_Top", new Vector2(21.25f, 12.875f), new Vector2(0.8f, 6.75f), wallSpriteE);
            MakeWall(env.transform, "Wall_Relay_E_Bot", new Vector2(21.25f, 6.75f), new Vector2(0.8f, 1.5f), wallSpriteE);
            MakeWall(env.transform, "Wall_Relay_W", new Vector2(10.75f, 12.475f), new Vector2(0.8f, 7.55f), wallSpriteW);
            // B3 partition: R2 stands on the far side of this free-standing wall
            MakeWall(env.transform, "Wall_Relay_Div", new Vector2(17.2f, 12.2f), new Vector2(0.8f, 3.6f), wallSpriteW);

            // Clockwork: East gap at y = 3.5 ([2.5, 4.5] -> Relay x Clockwork)
            MakeWall(env.transform, "Wall_Clock_S", new Vector2(16f, -4.25f), new Vector2(10.5f, 0.8f), wallSpriteS);
            MakeWall(env.transform, "Wall_Clock_E_Top", new Vector2(21.25f, 5.25f), new Vector2(0.8f, 1.5f), wallSpriteE);
            MakeWall(env.transform, "Wall_Clock_E_Bot", new Vector2(21.25f, -0.875f), new Vector2(0.8f, 6.75f), wallSpriteE);
            MakeWall(env.transform, "Wall_Clock_W", new Vector2(10.75f, -0.475f), new Vector2(0.8f, 7.55f), wallSpriteW);
            // Free-standing partition: C3 / C4 are around the corner from the door
            MakeWall(env.transform, "Wall_Clock_Div", new Vector2(16.2f, 0.8f), new Vector2(4.0f, 0.8f), wallSpriteN);

            // Tower Corr & Chamber (Symmetrical doorways: West y=22 -> Clockwork x Prism, East y=22 -> Pure Prism Spoke, North x=0 -> Singularity Core)
            MakeWall(env.transform, "Wall_TowerCorr_W", new Vector2(-1.9f, 14f), new Vector2(0.8f, 3.5f), wallSpriteW);
            MakeWall(env.transform, "Wall_TowerCorr_E", new Vector2(1.9f, 14f), new Vector2(0.8f, 3.5f), wallSpriteE);

            MakeWall(env.transform, "Wall_Tower_SW", new Vector2(-4.075f, 15.75f), new Vector2(5.15f, 0.8f), wallSpriteS);
            MakeWall(env.transform, "Wall_Tower_SE", new Vector2(4.075f, 15.75f), new Vector2(5.15f, 0.8f), wallSpriteS);
            MakeWall(env.transform, "Wall_Tower_W_Top", new Vector2(-6.25f, 25.875f), new Vector2(0.8f, 4.75f), wallSpriteW);
            MakeWall(env.transform, "Wall_Tower_W_Bot", new Vector2(-6.25f, 18.125f), new Vector2(0.8f, 4.75f), wallSpriteW);
            MakeWall(env.transform, "Wall_Tower_E_Top", new Vector2(6.25f, 25.875f), new Vector2(0.8f, 4.75f), wallSpriteE);
            MakeWall(env.transform, "Wall_Tower_E_Bot", new Vector2(6.25f, 18.125f), new Vector2(0.8f, 4.75f), wallSpriteE);
            MakeWall(env.transform, "Wall_Tower_NW", new Vector2(-4.075f, 28.25f), new Vector2(5.15f, 0.8f), wallSpriteN);
            MakeWall(env.transform, "Wall_Tower_NE", new Vector2(4.075f, 28.25f), new Vector2(5.15f, 0.8f), wallSpriteN);
            // C2 cross-shaped tower: 2.4 x 2.4 solid corner blocks leave a plus (arms: x -3.45..3.45 and y 18.55..25.45)
            MakeWall(env.transform, "Wall_Tower_Block_SW", new Vector2(-4.65f, 17.35f), new Vector2(2.4f, 2.4f), wallSpriteN);
            MakeWall(env.transform, "Wall_Tower_Block_SE", new Vector2(4.65f, 17.35f), new Vector2(2.4f, 2.4f), wallSpriteN);
            MakeWall(env.transform, "Wall_Tower_Block_NW", new Vector2(-4.65f, 26.65f), new Vector2(2.4f, 2.4f), wallSpriteN);
            MakeWall(env.transform, "Wall_Tower_Block_NE", new Vector2(4.65f, 26.65f), new Vector2(2.4f, 2.4f), wallSpriteN);

            // Vault II chambers
            MakeWall(env.transform, "Wall_VaultN_N", new Vector2(18.95f, -5.75f), new Vector2(9.4f, 0.8f), wallSpriteN);
            MakeWall(env.transform, "Wall_VaultN_S", new Vector2(18.825f, -12.25f), new Vector2(9.65f, 0.8f), wallSpriteS);
            MakeWall(env.transform, "Wall_VaultN_E", new Vector2(23.25f, -9f), new Vector2(0.8f, 6.5f), wallSpriteE);
            MakeWall(env.transform, "Wall_VaultS_W", new Vector2(5.25f, -15.125f), new Vector2(0.8f, 6.25f), wallSpriteW);
            MakeWall(env.transform, "Wall_VaultS_E", new Vector2(14.25f, -15.125f), new Vector2(0.8f, 6.25f), wallSpriteE);
            MakeWall(env.transform, "Wall_VaultS_S", new Vector2(9.75f, -18.25f), new Vector2(9.8f, 0.8f), wallSpriteS);

            // Relay / Clockwork divider: branch panel B2 decides which wing is reachable. B2 window: the other wing's panels glow through the glass.
            MakeWall(env.transform, "Wall_RelayClock_Mid_W", new Vector2(12.775f, 6f), new Vector2(4.05f, 0.8f), wallSpriteN);
            MakeWall(env.transform, "Wall_RelayClock_Mid_E", new Vector2(19.225f, 6f), new Vector2(4.05f, 0.8f), wallSpriteN);
            MakeWindow(env.transform, "Window_RelayClock", new Vector2(16f, 6f), new Vector2(2.4f, 0.8f), white, new Color(1f, 0.85f, 0.6f, 0.35f));

            // Tutorial Annex walls (corridor 0, chamber A at -16, corridor 1, chamber B at -29, corridor 2, chamber C at -42)
            MakeWall(env.transform, "Wall_AnnexCorr0_N", new Vector2(-8f, -4.1f), new Vector2(5.5f, 0.8f), wallSpriteN);
            MakeWall(env.transform, "Wall_AnnexCorr0_S", new Vector2(-8f, -7.9f), new Vector2(5.5f, 0.8f), wallSpriteS);
            MakeWall(env.transform, "Wall_AnnexA_N", new Vector2(-16f, -2.75f), new Vector2(10.5f, 0.8f), wallSpriteN);
            MakeWall(env.transform, "Wall_AnnexA_S", new Vector2(-16f, -11.25f), new Vector2(10.5f, 0.8f), wallSpriteS);
            MakeWall(env.transform, "Wall_AnnexA_EN", new Vector2(-10.75f, -3.625f), new Vector2(0.8f, 1.75f), wallSpriteE);
            MakeWall(env.transform, "Wall_AnnexA_ES", new Vector2(-10.75f, -9.375f), new Vector2(0.8f, 3.75f), wallSpriteE);
            MakeWall(env.transform, "Wall_AnnexA_WN", new Vector2(-21.25f, -3.625f), new Vector2(0.8f, 1.75f), wallSpriteW);
            MakeWall(env.transform, "Wall_AnnexA_WS", new Vector2(-21.25f, -9.375f), new Vector2(0.8f, 3.75f), wallSpriteW);
            MakeWall(env.transform, "Wall_AnnexCorr1_N", new Vector2(-22.5f, -4.1f), new Vector2(2.5f, 0.8f), wallSpriteN);
            MakeWall(env.transform, "Wall_AnnexCorr1_S", new Vector2(-22.5f, -7.9f), new Vector2(2.5f, 0.8f), wallSpriteS);
            MakeWall(env.transform, "Wall_AnnexB_N", new Vector2(-29f, -2.75f), new Vector2(10.5f, 0.8f), wallSpriteN);
            MakeWall(env.transform, "Wall_AnnexB_S", new Vector2(-29f, -11.25f), new Vector2(10.5f, 0.8f), wallSpriteS);
            MakeWall(env.transform, "Wall_AnnexB_EN", new Vector2(-23.75f, -3.625f), new Vector2(0.8f, 1.75f), wallSpriteE);
            MakeWall(env.transform, "Wall_AnnexB_ES", new Vector2(-23.75f, -9.375f), new Vector2(0.8f, 3.75f), wallSpriteE);
            MakeWall(env.transform, "Wall_AnnexB_WN", new Vector2(-34.25f, -3.625f), new Vector2(0.8f, 1.75f), wallSpriteW);
            MakeWall(env.transform, "Wall_AnnexB_WS", new Vector2(-34.25f, -9.375f), new Vector2(0.8f, 3.75f), wallSpriteW);
            MakeWall(env.transform, "Wall_AnnexCorr2_N", new Vector2(-35.5f, -4.1f), new Vector2(2.5f, 0.8f), wallSpriteN);
            MakeWall(env.transform, "Wall_AnnexCorr2_S", new Vector2(-35.5f, -7.9f), new Vector2(2.5f, 0.8f), wallSpriteS);
            MakeWall(env.transform, "Wall_AnnexC_N", new Vector2(-42f, -2.75f), new Vector2(10.5f, 0.8f), wallSpriteN);
            MakeWall(env.transform, "Wall_AnnexC_S", new Vector2(-42f, -11.25f), new Vector2(10.5f, 0.8f), wallSpriteS);
            MakeWall(env.transform, "Wall_AnnexC_EN", new Vector2(-36.75f, -3.625f), new Vector2(0.8f, 1.75f), wallSpriteE);
            MakeWall(env.transform, "Wall_AnnexC_ES", new Vector2(-36.75f, -9.375f), new Vector2(0.8f, 3.75f), wallSpriteE);
            MakeWall(env.transform, "Wall_AnnexC_W", new Vector2(-47.25f, -7f), new Vector2(0.8f, 8.5f), wallSpriteW);

            // Mood Lights
            MakePointLight(env.transform, "Light_Entrance", new Vector2(0f, -6f), 7f, 0.9f, new Color(1f, 0.82f, 0.6f), false);
            MakePointLight(env.transform, "Light_Corr1", new Vector2(0f, 1f), 5f, 0.75f, new Color(0.7f, 0.85f, 1f), true);
            MakePointLight(env.transform, "Light_Hub", new Vector2(0f, 7.5f), 9.5f, 1.0f, new Color(0.85f, 0.92f, 1f), false);
            MakePointLight(env.transform, "Light_Chamber1", new Vector2(-16f, 6f), 7.5f, 0.85f, new Color(0.3f, 0.75f, 0.95f), false);
            MakePointLight(env.transform, "Light_Chamber2", new Vector2(-29f, 6f), 7.5f, 0.85f, new Color(0.8f, 0.6f, 1f), true);
            MakePointLight(env.transform, "Light_Chamber3", new Vector2(-42f, 6f), 9.5f, 1.2f, new Color(0.3f, 1f, 0.7f), false);
            MakePointLight(env.transform, "Light_Relay", new Vector2(16f, 11f), 7.5f, 0.85f, new Color(0.95f, 0.5f, 0.8f), false);
            MakePointLight(env.transform, "Light_Clockwork", new Vector2(16f, 1f), 7.5f, 0.85f, new Color(1f, 0.7f, 0.3f), false);
            MakePointLight(env.transform, "Light_Tower", new Vector2(0f, 22f), 10f, 1.3f, new Color(0.4f, 1f, 0.9f), false);
            MakePointLight(env.transform, "Light_Vault", new Vector2(9.5f, -9f), 6f, 0.9f, StoryRooms.VaultTint, true);
            MakePointLight(env.transform, "Light_VaultN", new Vector2(18.5f, -9f), 6.5f, 0.9f, StoryRooms.VaultTint, false);
            MakePointLight(env.transform, "Light_VaultS", new Vector2(9.5f, -15f), 6f, 0.9f, StoryRooms.VaultTint, true);
            MakePointLight(env.transform, "Light_AnnexA", new Vector2(-16f, -7f), 7f, 0.85f, StoryRooms.TutorialTint, false);
            MakePointLight(env.transform, "Light_AnnexB", new Vector2(-29f, -7f), 7f, 0.85f, StoryRooms.TutorialTint, false);
            MakePointLight(env.transform, "Light_AnnexC", new Vector2(-42f, -7f), 7f, 0.85f, StoryRooms.TutorialTint, false);

            // Spawn Point
            var spawn = new GameObject("SpawnPoint");
            spawn.transform.position = new Vector3(0f, -8f, 0f);

            // Panels
            StoryPanel e1 = MakePanel(env.transform, "E1", "ENTRANCE", new Vector2(0f, -2.5f), puzzleAssets["E1"], null, kioskSprite, white);

            // Central Hub 3-panel onboarding primer (HB1 Predict -> HB2 Route -> HB3 Branch) right in front of the entrance corridor, powering H1
            StoryPanel hb1 = MakePanel(env.transform, "HB1", "CENTRAL HUB", new Vector2(-3.0f, 5.0f), puzzleAssets["HB1"], new[] { e1 }, kioskSprite, white);
            StoryPanel hb2 = MakePanel(env.transform, "HB2", "CENTRAL HUB", new Vector2(-3.6f, 8.0f), puzzleAssets["HB2"], new[] { hb1 }, kioskSprite, white);
            StoryPanel hb3 = MakePanel(env.transform, "HB3", "CENTRAL HUB", new Vector2(-2.2f, 10.2f), puzzleAssets["HB3"], new[] { hb2 }, kioskSprite, white);
            MakeSet(env.transform, "Set_HubPrimer", "First Steps", new[] { hb1, hb2, hb3 }, new Vector2(2.4f, 11.45f), StoryRooms.HubTint, white);

            StoryPanel h1 = MakePanel(env.transform, "H1", "CENTRAL HUB", new Vector2(3.4f, 7.5f), puzzleAssets["H1"], new[] { hb3 }, kioskSprite, white);
            StoryPanel m1 = MakePanel(env.transform, "M1", "MIRROR HALL", new Vector2(-16f, 9.6f), puzzleAssets["M1"], new[] { e1 }, kioskSprite, white);
            StoryPanel m2 = MakePanel(env.transform, "M2", "MIRROR HALL", new Vector2(-16f, 2.4f), puzzleAssets["M2"], new[] { m1 }, kioskSprite, white);
            StoryPanel m3 = MakePanel(env.transform, "M3", "MIRROR HALL", new Vector2(-29f, 9.6f), puzzleAssets["M3"], new[] { m2 }, kioskSprite, white);
            StoryPanel m4 = MakePanel(env.transform, "M4", "MIRROR HALL", new Vector2(-29f, 2.4f), puzzleAssets["M4"], new[] { m3 }, kioskSprite, white);
            StoryPanel m5 = MakePanel(env.transform, "M5", "MIRROR HALL", new Vector2(-46.5f, 6.0f), puzzleAssets["M5"], new[] { m4 }, kioskSprite, white);
            StoryPanel m6 = MakePanel(env.transform, "M6", "MIRROR HALL", new Vector2(-42f, 10.6f), puzzleAssets["M6"], new[] { m5 }, kioskSprite, white);
            StoryPanel r1 = MakePanel(env.transform, "R1", "RELAY STATION", new Vector2(13.2f, 14.6f), puzzleAssets["R1"], new[] { e1 }, kioskSprite, white);
            StoryPanel r2 = MakePanel(env.transform, "R2", "RELAY STATION", new Vector2(19.2f, 12.4f), puzzleAssets["R2"], new[] { r1 }, kioskSprite, white);
            StoryPanel r3 = MakePanel(env.transform, "R3", "RELAY STATION", new Vector2(18.8f, 7.4f), puzzleAssets["R3"], new[] { r2 }, kioskSprite, white);
            StoryPanel r4 = MakePanel(env.transform, "R4", "RELAY STATION", new Vector2(13.2f, 7.4f), puzzleAssets["R4"], new[] { r3 }, kioskSprite, white);
            StoryPanel c1 = MakePanel(env.transform, "C1", "CLOCKWORK", new Vector2(14f, 4.6f), puzzleAssets["C1"], new[] { e1 }, kioskSprite, white);
            StoryPanel c2 = MakePanel(env.transform, "C2", "CLOCKWORK", new Vector2(18.8f, 4.6f), puzzleAssets["C2"], new[] { c1 }, kioskSprite, white);
            StoryPanel c3 = MakePanel(env.transform, "C3", "CLOCKWORK", new Vector2(18.8f, -2.4f), puzzleAssets["C3"], new[] { c2 }, kioskSprite, white);
            StoryPanel c4 = MakePanel(env.transform, "C4", "CLOCKWORK", new Vector2(14f, -2.4f), puzzleAssets["C4"], new[] { c3 }, kioskSprite, white);
            StoryPanel v1 = MakePanel(env.transform, "V1", "VAULT", new Vector2(11.5f, -8f), puzzleAssets["V1"], new[] { e1 }, kioskSprite, white);
            StoryPanel p1 = MakePanel(env.transform, "P1", "PRISM TOWER", new Vector2(-3.6f, 19.8f), puzzleAssets["P1"], null, kioskSprite, white);
            StoryPanel p2 = MakePanel(env.transform, "P2", "PRISM TOWER", new Vector2(3.6f, 19.8f), puzzleAssets["P2"], new[] { p1 }, kioskSprite, white);
            StoryPanel p3 = MakePanel(env.transform, "P3", "PRISM TOWER", new Vector2(3.6f, 24.2f), puzzleAssets["P3"], new[] { p2 }, kioskSprite, white);
            StoryPanel p4 = MakePanel(env.transform, "P4", "PRISM TOWER", new Vector2(-3.6f, 24.2f), puzzleAssets["P4"], new[] { p3 }, kioskSprite, white);
            StoryPanel f1 = MakePanel(env.transform, "F1", "PRISM TOWER", new Vector2(0f, 26.5f), puzzleAssets["F1"], new[] { p4 }, kioskSprite, white);

            // East Hub alcove: C0 teaches Rotator (R) on a 4x4 Predict board right before B2 uses R to split Relay vs Clockwork!
            StoryPanel c0 = MakePanel(env.transform, "C0", "CENTRAL HUB", new Vector2(4.4f, 12.3f), puzzleAssets["C0"], new[] { h1 }, kioskSprite, white);
            StoryPanel b2 = MakePanel(env.transform, "B2", "CENTRAL HUB", new Vector2(4.4f, 2.5f), puzzleAssets["B2"], new[] { c0 }, kioskSprite, white);

            // Vault: branch B1 (idea BN1) picks the north or south Vault II chamber
            StoryPanel b1 = MakePanel(env.transform, "B1", "VAULT", new Vector2(8.2f, -9.25f), puzzleAssets["B1"], new[] { e1 }, kioskSprite, white);
            StoryPanel w1 = MakePanel(env.transform, "W1", "VAULT II", new Vector2(16.8f, -9.25f), puzzleAssets["W1"], new[] { b1 }, kioskSprite, white);
            StoryPanel w2 = MakePanel(env.transform, "W2", "VAULT II", new Vector2(20.5f, -9.25f), puzzleAssets["W2"], new[] { w1 }, kioskSprite, white);
            StoryPanel w3 = MakePanel(env.transform, "W3", "VAULT II", new Vector2(8.2f, -15.6f), puzzleAssets["W3"], new[] { b1 }, kioskSprite, white);
            StoryPanel w4 = MakePanel(env.transform, "W4", "VAULT II", new Vector2(11.4f, -15.6f), puzzleAssets["W4"], new[] { w3 }, kioskSprite, white);

            // Tutorial Annex: three sets of three mirror-only panels aligned beneath Mirror Hall (-16, -29, -42)
            StoryPanel t1 = MakePanel(env.transform, "T1", "TUTORIAL", new Vector2(-13f, -8.5f), puzzleAssets["T1"], new[] { e1 }, kioskSprite, white);
            StoryPanel t2 = MakePanel(env.transform, "T2", "TUTORIAL", new Vector2(-16f, -8.5f), puzzleAssets["T2"], new[] { t1 }, kioskSprite, white);
            StoryPanel t3 = MakePanel(env.transform, "T3", "TUTORIAL", new Vector2(-19f, -8.5f), puzzleAssets["T3"], new[] { t2 }, kioskSprite, white);
            StoryPanel t4 = MakePanel(env.transform, "T4", "TUTORIAL", new Vector2(-26f, -8.5f), puzzleAssets["T4"], new[] { t3 }, kioskSprite, white);
            StoryPanel t5 = MakePanel(env.transform, "T5", "TUTORIAL", new Vector2(-29f, -8.5f), puzzleAssets["T5"], new[] { t4 }, kioskSprite, white);
            StoryPanel t6 = MakePanel(env.transform, "T6", "TUTORIAL", new Vector2(-32f, -8.5f), puzzleAssets["T6"], new[] { t5 }, kioskSprite, white);
            StoryPanel t7 = MakePanel(env.transform, "T7", "TUTORIAL", new Vector2(-39f, -8.5f), puzzleAssets["T7"], new[] { t6 }, kioskSprite, white);
            StoryPanel t8 = MakePanel(env.transform, "T8", "TUTORIAL", new Vector2(-42f, -8.5f), puzzleAssets["T8"], new[] { t7 }, kioskSprite, white);
            StoryPanel t9 = MakePanel(env.transform, "T9", "TUTORIAL", new Vector2(-45f, -8.5f), puzzleAssets["T9"], new[] { t8 }, kioskSprite, white);

            // Sets: related panels grouped together; a row of lights on the wall shows progress
            StorySet setM1 = MakeSet(env.transform, "Set_Mirror1", "Mirror Turns", new[] { m1, m2 }, new Vector2(-13.4f, 10.45f), StoryRooms.MirrorTint, white);
            StorySet setM2 = MakeSet(env.transform, "Set_Mirror2", "Route It", new[] { m3, m4 }, new Vector2(-26.4f, 10.45f), StoryRooms.MirrorTint, white);
            StorySet setM3 = MakeSet(env.transform, "Set_Mirror3", "Inner Sanctum", new[] { m5, m6 }, new Vector2(-38.5f, 11.5f), StoryRooms.MirrorTint, white);
            StorySet setRelay = MakeSet(env.transform, "Set_Relay", "Relay", new[] { r1, r2, r3, r4 }, new Vector2(15.2f, 15.45f), StoryRooms.RelayTint, white);
            StorySet setClock = MakeSet(env.transform, "Set_Clockwork", "Clockwork", new[] { c1, c2, c3, c4 }, new Vector2(15.4f, -3.55f), StoryRooms.ClockworkTint, white);
            // The finale has no power until all three wings are finished (in any order).
            p1.poweredBySets = new[] { setM3, setRelay, setClock };
            MakeSet(env.transform, "Set_Tower", "Five Floors", new[] { p1, p2, p3, p4, f1 }, new Vector2(-4.8f, 27.55f), StoryRooms.TowerTint, white);
            MakeSet(env.transform, "Set_Bounce", "Bounce", new[] { t1, t2, t3 }, new Vector2(-16.4f, -3.55f), StoryRooms.TutorialTint, white);
            MakeSet(env.transform, "Set_ReadTheRoom", "Read the Room", new[] { t4, t5, t6 }, new Vector2(-29.4f, -3.55f), StoryRooms.TutorialTint, white);
            MakeSet(env.transform, "Set_Tap", "Tap", new[] { t7, t8, t9 }, new Vector2(-42.4f, -3.55f), StoryRooms.TutorialTint, white);
            MakeSet(env.transform, "Set_VaultII", "Vault II", new[] { w1, w2, w3, w4 }, new Vector2(8.0f, -6.9f), StoryRooms.VaultTint, white);

            // Doors
            StoryDoor dEnt = MakeDoor(env.transform, "Door_Entrance", new Vector2(0f, -0.75f), new Vector2(3f, 0.6f), new[] { e1 }, doorSprite);
            StoryDoor dM12 = MakeDoor(env.transform, "Door_M12", new Vector2(-21.25f, 6f), new Vector2(0.6f, 3f), new[] { m1, m2 }, doorSprite);
            StoryDoor dM34 = MakeDoor(env.transform, "Door_M34", new Vector2(-34.25f, 6f), new Vector2(0.6f, 3f), new[] { m3, m4 }, doorSprite);
            StoryDoor dTower = MakeDoor(env.transform, "Door_Tower", new Vector2(0f, 12.25f), new Vector2(3f, 0.6f), null, doorSprite);
            dTower.requiresSets = new[] { setM3, setRelay, setClock };

            // The Hub's branch panel H1 routes the laser to one of three exits; each opens a different way and closes the others.
            StoryDoor dEast = MakeDoor(env.transform, "Door_East", new Vector2(8.5f, 6f), new Vector2(0.6f, 5.4f), null, doorSprite);
            dEast.requiresChoices = new[] { new StoryChoice { panel = h1, exit = 0 } };
            StoryDoor dWest = MakeDoor(env.transform, "Door_West", new Vector2(-8.5f, 6f), new Vector2(0.6f, 3f), null, doorSprite);
            dWest.requiresChoices = new[] { new StoryChoice { panel = h1, exit = 1 } };
            StoryDoor dVault = MakeDoor(env.transform, "Door_Vault", new Vector2(5.25f, -9f), new Vector2(0.6f, 3f), null, doorSprite);
            dVault.requiresChoices = new[] { new StoryChoice { panel = h1, exit = 2 } };

            // Vault II doors: B1's right-edge exit (0) opens the east chamber, its bottom-edge exit (1) the south one
            StoryDoor dVaultN = MakeDoor(env.transform, "Door_VaultN", new Vector2(14.0f, -9f), new Vector2(0.6f, 3f), null, doorSprite);
            dVaultN.requiresChoices = new[] { new StoryChoice { panel = b1, exit = 0 } };
            StoryDoor dVaultS = MakeDoor(env.transform, "Door_VaultS", new Vector2(8.2f, -12.0f), new Vector2(3f, 0.6f), null, doorSprite);
            dVaultS.requiresChoices = new[] { new StoryChoice { panel = b1, exit = 1 } };

            // Relay / Clockwork doors: B2's upper-right exit (0, the plain route) opens the Relay door above; its lower-right exit (1, through the rotator) opens the Clockwork door below
            StoryDoor dClock = MakeDoor(env.transform, "Door_Clockwork", new Vector2(10.75f, 4.45f), new Vector2(0.6f, 2.3f), null, doorSprite);
            dClock.requiresChoices = new[] { new StoryChoice { panel = b2, exit = 1 } };
            StoryDoor dRelay = MakeDoor(env.transform, "Door_Relay", new Vector2(10.75f, 7.55f), new Vector2(0.6f, 2.3f), null, doorSprite);
            dRelay.requiresChoices = new[] { new StoryChoice { panel = b2, exit = 0 } };

            // Tutorial Annex doors: the way in opens with E1; each chamber's exit opens when its set is complete
            MakeDoor(env.transform, "Door_Annex", new Vector2(-5.25f, -6f), new Vector2(0.6f, 3f), new[] { e1 }, doorSprite);
            MakeDoor(env.transform, "Door_AnnexA", new Vector2(-21.25f, -6f), new Vector2(0.6f, 3f), new[] { t1, t2, t3 }, doorSprite);
            MakeDoor(env.transform, "Door_AnnexB", new Vector2(-34.25f, -6f), new Vector2(0.6f, 3f), new[] { t4, t5, t6 }, doorSprite);

            // Cables
            MakeCable(env.transform, "Cable_E1_Door", e1, new[] { new Vector2(0f, -2.5f), new Vector2(0f, -0.75f) }, cableSprite);
            MakeCable(env.transform, "Cable_D1_Hub", e1, new[] { new Vector2(0f, -0.75f), new Vector2(0f, 4.0f), new Vector2(-3.0f, 4.0f), new Vector2(-3.0f, 5.0f) }, cableSprite);
            MakeCable(env.transform, "Cable_HB1_HB2", hb1, new[] { new Vector2(-3.0f, 5.0f), new Vector2(-3.6f, 5.0f), new Vector2(-3.6f, 8.0f) }, cableSprite);
            MakeCable(env.transform, "Cable_HB2_HB3", hb2, new[] { new Vector2(-3.6f, 8.0f), new Vector2(-3.6f, 10.2f), new Vector2(-2.2f, 10.2f) }, cableSprite);
            MakeCable(env.transform, "Cable_HB3_H1", hb3, new[] { new Vector2(-2.2f, 10.2f), new Vector2(3.4f, 10.2f), new Vector2(3.4f, 7.5f) }, cableSprite);
            MakeCable(env.transform, "Cable_H1_C0", h1, new[] { new Vector2(3.4f, 7.5f), new Vector2(3.8f, 7.5f), new Vector2(3.8f, 11.7f), new Vector2(4.4f, 11.7f), new Vector2(4.4f, 12.3f) }, cableSprite);
            MakeCable(env.transform, "Cable_C0_B2", c0, new[] { new Vector2(4.4f, 12.3f), new Vector2(5.0f, 12.3f), new Vector2(5.0f, 2.5f), new Vector2(4.4f, 2.5f) }, cableSprite);
            MakeCable(env.transform, "Cable_Hub_M1", hb3, new[] { new Vector2(-8.5f, 6f), new Vector2(-16f, 6f), new Vector2(-16f, 9.6f) }, cableSprite);
            MakeCable(env.transform, "Cable_M1_M2", m1, new[] { new Vector2(-16f, 9.6f), new Vector2(-12f, 9.6f), new Vector2(-12f, 2.4f), new Vector2(-16f, 2.4f) }, cableSprite);
            MakeCable(env.transform, "Cable_M2_DM12", m2, new[] { new Vector2(-16f, 2.4f), new Vector2(-21.25f, 2.4f), new Vector2(-21.25f, 6f) }, cableSprite);
            MakeCable(env.transform, "Cable_DM12_M3", m2, new[] { new Vector2(-21.25f, 6f), new Vector2(-29f, 6f), new Vector2(-29f, 9.6f) }, cableSprite);
            MakeCable(env.transform, "Cable_M3_M4", m3, new[] { new Vector2(-29f, 9.6f), new Vector2(-25f, 9.6f), new Vector2(-25f, 2.4f), new Vector2(-29f, 2.4f) }, cableSprite);
            MakeCable(env.transform, "Cable_M4_DM34", m4, new[] { new Vector2(-29f, 2.4f), new Vector2(-34.25f, 2.4f), new Vector2(-34.25f, 6f) }, cableSprite);
            MakeCable(env.transform, "Cable_DM34_M5", m4, new[] { new Vector2(-34.25f, 6f), new Vector2(-46.5f, 6f) }, cableSprite);
            MakeCable(env.transform, "Cable_M5_M6", m5, new[] { new Vector2(-46.5f, 6f), new Vector2(-46.5f, 10.6f), new Vector2(-42f, 10.6f) }, cableSprite);
            // B5 aha spots: standing on the ring, the two kiosks of the set stand exactly north and south of you (a faint guide line joins them)
            MakeFloorMark(env.transform, "Aha_Line_M1", new Vector2(-16f, 6f), new Vector2(0.1f, 6.4f), white, new Color(0.85f, 0.95f, 1f, 0.16f));
            MakeAhaRing(env.transform, "Aha_M1", new Vector2(-16f, 6f));
            MakeFloorMark(env.transform, "Aha_Line_M2", new Vector2(-29f, 6f), new Vector2(0.1f, 6.4f), white, new Color(0.85f, 0.95f, 1f, 0.16f));
            MakeAhaRing(env.transform, "Aha_M2", new Vector2(-29f, 6f));
            MakeCable(env.transform, "Cable_M6_Tower", m6, new[] { new Vector2(-42f, 10.6f), new Vector2(-34.25f, 10.6f), new Vector2(-21.25f, 10.6f), new Vector2(0f, 10.6f), new Vector2(0f, 11.8f) }, cableSprite);
            MakeCable(env.transform, "Cable_R1_R2", r1, new[] { new Vector2(13.2f, 14.6f), new Vector2(19.2f, 14.6f), new Vector2(19.2f, 12.4f) }, cableSprite);
            MakeCable(env.transform, "Cable_R2_R3", r2, new[] { new Vector2(19.2f, 12.4f), new Vector2(19.2f, 7.4f), new Vector2(18.8f, 7.4f) }, cableSprite);
            MakeCable(env.transform, "Cable_R3_R4", r3, new[] { new Vector2(18.8f, 7.4f), new Vector2(13.2f, 7.4f) }, cableSprite);
            MakeCable(env.transform, "Cable_C1_C2", c1, new[] { new Vector2(14f, 4.6f), new Vector2(18.8f, 4.6f) }, cableSprite);
            MakeCable(env.transform, "Cable_C2_C3", c2, new[] { new Vector2(18.8f, 4.6f), new Vector2(18.8f, -2.4f) }, cableSprite);
            MakeCable(env.transform, "Cable_C3_C4", c3, new[] { new Vector2(18.8f, -2.4f), new Vector2(14f, -2.4f) }, cableSprite);

            // H1's three conduits: only the one for the chosen exit is live.
            StoryCable cEast = MakeCable(env.transform, "Cable_H1_East", h1, new[] { new Vector2(3.4f, 7.5f), new Vector2(8.5f, 7.5f) }, cableSprite);
            cEast.onlyWhenExit = 0;
            StoryCable cWest = MakeCable(env.transform, "Cable_H1_West", h1, new[] { new Vector2(3.4f, 7.5f), new Vector2(3.4f, 9.6f), new Vector2(-4.6f, 9.6f), new Vector2(-4.6f, 7.4f), new Vector2(-8.5f, 7.4f) }, cableSprite);
            cWest.onlyWhenExit = 1;
            StoryCable cVault = MakeCable(env.transform, "Cable_H1_Vault", h1, new[] { new Vector2(3.4f, 7.5f), new Vector2(3.4f, 4.2f), new Vector2(1f, 4.2f), new Vector2(1f, -5f), new Vector2(4.6f, -5f), new Vector2(4.6f, -9f), new Vector2(5.25f, -9f) }, cableSprite);
            cVault.onlyWhenExit = 2;

            // Vault II: B1's two conduits (only the chosen chamber is live) and the in-chamber chains
            StoryCable cVaultN = MakeCable(env.transform, "Cable_B1_North", b1, new[] { new Vector2(8.2f, -9.25f), new Vector2(16.8f, -9.25f) }, cableSprite);
            cVaultN.onlyWhenExit = 0;
            StoryCable cVaultS = MakeCable(env.transform, "Cable_B1_South", b1, new[] { new Vector2(8.2f, -9.25f), new Vector2(8.2f, -15.6f) }, cableSprite);
            cVaultS.onlyWhenExit = 1;
            MakeCable(env.transform, "Cable_W1_W2", w1, new[] { new Vector2(16.8f, -9.25f), new Vector2(20.5f, -9.25f) }, cableSprite);
            MakeCable(env.transform, "Cable_W3_W4", w3, new[] { new Vector2(8.2f, -15.6f), new Vector2(11.4f, -15.6f) }, cableSprite);

            // B2's two conduits through the east corridor to the Clockwork / Relay doors
            StoryCable cClock = MakeCable(env.transform, "Cable_B2_Clockwork", b2, new[] { new Vector2(4.4f, 2.5f), new Vector2(4.4f, 4.8f), new Vector2(10.4f, 4.8f), new Vector2(10.4f, 4.45f), new Vector2(10.75f, 4.45f) }, cableSprite);
            cClock.onlyWhenExit = 1;
            StoryCable cRelay = MakeCable(env.transform, "Cable_B2_Relay", b2, new[] { new Vector2(4.4f, 2.5f), new Vector2(4.4f, 6f), new Vector2(10.4f, 6f), new Vector2(10.4f, 7.5f), new Vector2(10.75f, 7.5f) }, cableSprite);
            cRelay.onlyWhenExit = 0;

            // Prism Tower chain: P1 -> P2 -> P3 -> P4 -> F1
            MakeCable(env.transform, "Cable_P1_P2", p1, new[] { new Vector2(-3.6f, 19.8f), new Vector2(3.6f, 19.8f) }, cableSprite);
            MakeCable(env.transform, "Cable_P2_P3", p2, new[] { new Vector2(3.6f, 19.8f), new Vector2(3.6f, 24.2f) }, cableSprite);
            MakeCable(env.transform, "Cable_P3_P4", p3, new[] { new Vector2(3.6f, 24.2f), new Vector2(-3.6f, 24.2f) }, cableSprite);
            MakeCable(env.transform, "Cable_P4_F1", p4, new[] { new Vector2(-3.6f, 24.2f), new Vector2(-2.0f, 24.2f), new Vector2(-2.0f, 26.5f), new Vector2(0f, 26.5f) }, cableSprite);

            // Tutorial Annex: E1 powers T1; each set's last panel opens the next door and powers the next chamber
            MakeCable(env.transform, "Cable_E1_Annex", e1, new[] { new Vector2(0f, -2.5f), new Vector2(-3f, -2.5f), new Vector2(-3f, -6f), new Vector2(-13f, -6f), new Vector2(-13f, -8.5f) }, cableSprite);
            MakeCable(env.transform, "Cable_T1_T2", t1, new[] { new Vector2(-13f, -8.5f), new Vector2(-16f, -8.5f) }, cableSprite);
            MakeCable(env.transform, "Cable_T2_T3", t2, new[] { new Vector2(-16f, -8.5f), new Vector2(-19f, -8.5f) }, cableSprite);
            MakeCable(env.transform, "Cable_T3_DoorA", t3, new[] { new Vector2(-19f, -8.5f), new Vector2(-19f, -6f), new Vector2(-21.25f, -6f) }, cableSprite);
            MakeCable(env.transform, "Cable_DoorA_T4", t3, new[] { new Vector2(-21.25f, -6f), new Vector2(-26f, -6f), new Vector2(-26f, -8.5f) }, cableSprite);
            MakeCable(env.transform, "Cable_T4_T5", t4, new[] { new Vector2(-26f, -8.5f), new Vector2(-29f, -8.5f) }, cableSprite);
            MakeCable(env.transform, "Cable_T5_T6", t5, new[] { new Vector2(-29f, -8.5f), new Vector2(-32f, -8.5f) }, cableSprite);
            MakeCable(env.transform, "Cable_T6_DoorB", t6, new[] { new Vector2(-32f, -8.5f), new Vector2(-32f, -6f), new Vector2(-34.25f, -6f) }, cableSprite);
            MakeCable(env.transform, "Cable_DoorB_T7", t6, new[] { new Vector2(-34.25f, -6f), new Vector2(-39f, -6f), new Vector2(-39f, -8.5f) }, cableSprite);
            MakeCable(env.transform, "Cable_T7_T8", t7, new[] { new Vector2(-39f, -8.5f), new Vector2(-42f, -8.5f) }, cableSprite);
            MakeCable(env.transform, "Cable_T8_T9", t8, new[] { new Vector2(-42f, -8.5f), new Vector2(-45f, -8.5f) }, cableSprite);

            // Annex wing south of the Entrance (Sleepers, One-Way Glass, Echoes, Cog and Wedge, Mirror Garden): gated on the first Mirror set
            BuildAnnexWing(env.transform, puzzleAssets, m2, setM1, floorSprite, wallSpriteN, wallSpriteS, wallSpriteW, wallSpriteE, doorSprite, kioskSprite, cableSprite, white);
            // Order of the Sinking Star Intersecting Chambers (East Star Ring + Singularity Sanctum & South Gallery Intersection Lattice)
            BuildSinkingStarWings(env.transform, puzzleAssets, setRelay, setClock, r4, c4, p4,
                floorSprite, wallSpriteN, wallSpriteS, wallSpriteW, wallSpriteE, doorSprite, kioskSprite, cableSprite, white);
            // Panels you placed with Panel Studio (LaserTrace > Panel Studio)
            AddCustomPanels(env.transform, kioskSprite, white);
            FacilityShards.Add(env.transform);
            FacilityShortcuts.Add(env.transform);
            FacilitySetVisuals.Apply(env.transform, white, cableSprite); // set frames, inlay, chevrons, dais, altar, doorway pips (room_layouts A1-A8)
            FacilityDecor.Apply(env.transform, cam); // visual polish: wall shadows, corner caps, floor decals, vignette (DesignNotes/overworld_visuals.md)

            // Player
            StoryPlayer player = MakeStoryPlayer(spawn.transform.position, playerSprite, white);
            follow.target = player.transform;

            // UI Canvas
            Canvas canvas = MakeCanvas(false);
            MakeEventSystem();

            // HUD
            Text promptText = UiFactory.Label(canvas.transform, "PromptText", "", 40, Theme.Cyan, font, Center, new Vector2(0f, -440f), new Vector2(1200f, 60f));
            UiFactory.AddGlow(promptText, new Color(0f, 0.8f, 1f, 0.6f));
            Text toastText = UiFactory.Label(canvas.transform, "ToastText", "", 52, Theme.Yellow, font, Center, new Vector2(0f, 430f), new Vector2(1600f, 80f));
            UiFactory.AddGlow(toastText, new Color(1f, 0.5f, 0f, 0.7f));
            Text controlsHint = UiFactory.Label(canvas.transform, "ControlsHint", "WASD  MOVE      SHIFT  SPRINT      E  USE      TAB  MAP      ESC  PAUSE", 24, Theme.Grey, font, Center, new Vector2(0f, -505f), new Vector2(1400f, 36f));

            // PanelScreen
            RectTransform panelOverlay = UiFactory.Stretch(UiFactory.Create("PanelScreenOverlay", canvas.transform));
            UiFactory.AddImage(panelOverlay, new Color(0.03f, 0.04f, 0.07f, 0.90f), null, true);

            // Wordless panel layout: just the board, centred. A row of dots on top (the panel's set), icon buttons underneath,
            // a row of tap dots below the board, and a big tick/cross that pops over the board after a shot.
            Image panelFrame = UiFactory.Panel(panelOverlay, "BoardFrame", new Color(0.05f, 0.07f, 0.11f, 0.92f), Center, new Vector2(0f, 10f), new Vector2(820f, 820f));
            AddOutline(panelFrame.gameObject);
            RectTransform cells = UiFactory.Place(UiFactory.Create("Cells", panelFrame.transform), Center, Vector2.zero, new Vector2(780f, 780f));
            RectTransform laser = UiFactory.Place(UiFactory.Create("Laser", panelFrame.transform), Center, Vector2.zero, new Vector2(780f, 780f));
            var board = panelFrame.gameObject.AddComponent<BoardView>();
            Wire(board, "cellsRoot", cells);
            Wire(board, "laserRoot", laser);

            Transform ps = panelOverlay;
            RectTransform headerRoot = UiFactory.Place(UiFactory.Create("HeaderDots", ps), Center, new Vector2(0f, 480f), new Vector2(700f, 36f));
            RectTransform statusRoot = UiFactory.Place(UiFactory.Create("StatusDots", ps), Center, new Vector2(0f, -428f), new Vector2(700f, 40f));
            Image feedbackIcon = UiFactory.AddImage(UiFactory.Place(UiFactory.Create("FeedbackIcon", ps), Center, new Vector2(0f, 10f), new Vector2(260f, 260f)), Theme.Green, ProceduralSprites.IconCheck);
            feedbackIcon.enabled = false;

            Image confirmIcon, clearIcon, closeIcon;
            Button confirmBtn = MakeIconButton(ps, "ConfirmButton", ProceduralSprites.IconCheck, Theme.ButtonGreen, new Vector2(120f, -486f), new Vector2(180f, 72f), 0.5f, out confirmIcon);
            Button clearBtn = MakeIconButton(ps, "ClearButton", ProceduralSprites.RotatorCounter, Theme.ButtonGrey, new Vector2(-120f, -486f), new Vector2(180f, 72f), 0.55f, out clearIcon);
            Button closeBtn = MakeIconButton(ps, "CloseButton", ProceduralSprites.IconCross, Theme.ButtonGrey, new Vector2(900f, 500f), new Vector2(56f, 56f), 0.55f, out closeIcon);
            var screenHost = new GameObject("PanelScreen");
            screenHost.transform.SetParent(canvas.transform, false);
            var panelScreen = screenHost.AddComponent<PanelScreen>();
            Wire(panelScreen, "root", panelOverlay.gameObject);
            Wire(panelScreen, "board", board);
            Wire(panelScreen, "confirmButton", confirmBtn);
            Wire(panelScreen, "confirmIcon", confirmIcon);
            Wire(panelScreen, "clearButton", clearBtn);
            Wire(panelScreen, "clearIcon", clearIcon);
            Wire(panelScreen, "closeButton", closeBtn);
            Wire(panelScreen, "feedbackIcon", feedbackIcon);
            Wire(panelScreen, "headerRoot", headerRoot);
            Wire(panelScreen, "statusRoot", statusRoot);
            panelOverlay.gameObject.SetActive(false);

            // Map (Tab): shows only rooms the player has visited
            RectTransform mapOverlay = UiFactory.Stretch(UiFactory.Create("MapOverlay", canvas.transform));
            UiFactory.AddImage(mapOverlay, new Color(0.03f, 0.04f, 0.07f, 0.96f), null, true);
            RectTransform mapContent = UiFactory.Place(UiFactory.Create("MapContent", mapOverlay), Center, Vector2.zero, new Vector2(1500f, 900f));
            var mapHost = new GameObject("MapScreen");
            mapHost.transform.SetParent(canvas.transform, false);
            var mapScreen = mapHost.AddComponent<MapScreen>();
            Wire(mapScreen, "root", mapOverlay.gameObject);
            Wire(mapScreen, "content", mapContent);
            mapOverlay.gameObject.SetActive(false);

            // Pause Menu
            RectTransform pauseOverlay = UiFactory.Stretch(UiFactory.Create("PauseOverlay", canvas.transform));
            UiFactory.AddImage(pauseOverlay, Theme.Dim, null, true);
            Image pauseWin = UiFactory.Panel(pauseOverlay, "PauseWindow", Theme.Panel, Center, Vector2.zero, new Vector2(700f, 620f));
            AddOutline(pauseWin.gameObject);
            Transform pw = pauseWin.transform;

            Text pauseTitle = UiFactory.Label(pw, "Title", "FACILITY PAUSED", 64, Theme.Yellow, font, Center, new Vector2(0f, 220f), new Vector2(650f, 80f));
            UiFactory.AddGlow(pauseTitle, new Color(1f, 0.5f, 0f, 0.6f));
            Text lRes, lSnd, lRst, lMen;
            Button resumeBtn = UiFactory.MakeButton(pw, "ResumeButton", "RESUME", font, 44, Theme.ButtonGreen, Center, new Vector2(0f, 110f), new Vector2(520f, 80f), out lRes);
            Button soundBtn = UiFactory.MakeButton(pw, "SoundButton", "SOUND: ON", font, 36, Theme.ButtonGrey, Center, new Vector2(0f, 15f), new Vector2(520f, 75f), out lSnd);
            Button resetBtn = UiFactory.MakeButton(pw, "ResetButton", "RESET FACILITY", font, 36, Theme.ButtonRed, Center, new Vector2(0f, -80f), new Vector2(520f, 75f), out lRst);
            Button menuBtn = UiFactory.MakeButton(pw, "MenuButton", "QUIT TO MENU", font, 36, Theme.ButtonGrey, Center, new Vector2(0f, -175f), new Vector2(520f, 75f), out lMen);
            pauseOverlay.gameObject.SetActive(false);

            // StoryWorld Scene Controller
            var worldGo = new GameObject("StoryWorld");
            var world = worldGo.AddComponent<StoryWorld>();
            Wire(world, "player", player);
            Wire(world, "spawnPoint", spawn.transform);
            Wire(world, "cameraFollow", follow);
            Wire(world, "panelScreen", panelScreen);
            Wire(world, "promptText", promptText);
            Wire(world, "toastText", toastText);
            Wire(world, "controlsHint", controlsHint);
            Wire(world, "mapScreen", mapScreen);
            Wire(world, "pauseMenu", pauseOverlay.gameObject);
            Wire(world, "resumeButton", resumeBtn);
            Wire(world, "soundButton", soundBtn);
            Wire(world, "soundLabel", lSnd);
            Wire(world, "resetButton", resetBtn);
            Wire(world, "menuButton", menuBtn);

            EditorSceneManager.SaveScene(scene, FacilityPath);
        }

        // ------------------------------------------------------------------ Game

        private static void BuildGame(Font font)
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            MakeCamera();
            Canvas canvas = MakeCanvas();
            MakeEventSystem();

            // ---- board (left)
            Image frame = UiFactory.Panel(canvas.transform, "BoardFrame", Theme.Panel, new Vector2(0f, 0.5f), new Vector2(60f, 0f), new Vector2(960f, 960f));
            ((RectTransform)frame.transform).pivot = new Vector2(0f, 0.5f);
            AddOutline(frame.gameObject);
            RectTransform cells = UiFactory.Place(UiFactory.Create("Cells", frame.transform), Center, Vector2.zero, new Vector2(920f, 920f));
            RectTransform laser = UiFactory.Place(UiFactory.Create("Laser", frame.transform), Center, Vector2.zero, new Vector2(920f, 920f));
            var board = frame.gameObject.AddComponent<BoardView>();
            Wire(board, "cellsRoot", cells);
            Wire(board, "laserRoot", laser);

            // ---- sidebar (right)
            Image side = UiFactory.Panel(canvas.transform, "Sidebar", Theme.Panel, new Vector2(1f, 0.5f), new Vector2(-60f, 0f), new Vector2(780f, 960f));
            ((RectTransform)side.transform).pivot = new Vector2(1f, 0.5f);
            AddOutline(side.gameObject);
            Transform s = side.transform;

            Text levelText = UiFactory.Label(s, "LevelText", "LEVEL 1", 64, Theme.Yellow, font, Center, new Vector2(0f, 395f), new Vector2(720f, 90f));
            UiFactory.AddGlow(levelText, new Color(1f, 0.5f, 0.1f, 0.6f));
            Text progressText = UiFactory.Label(s, "ProgressText", "PUZZLE 1 / 5", 42, Theme.Cyan, font, Center, new Vector2(0f, 320f), new Vector2(720f, 60f));
            Text scoreText = UiFactory.Label(s, "ScoreText", "SCORE 0", 46, Theme.White, font, Center, new Vector2(0f, 245f), new Vector2(720f, 60f));
            Text timeText = UiFactory.Label(s, "TimeText", "TIME 0s", 46, Theme.White, font, Center, new Vector2(0f, 185f), new Vector2(720f, 60f));
            Text streakText = UiFactory.Label(s, "StreakText", "", 40, Theme.Grey, font, Center, new Vector2(0f, 125f), new Vector2(720f, 56f));
            Text instruction = UiFactory.Label(s, "InstructionText", "", 34, new Color(0.78f, 0.84f, 0.95f, 1f), font, Center, new Vector2(0f, 35f), new Vector2(680f, 120f), TextAnchor.MiddleCenter, true);
            Text feedback = UiFactory.Label(s, "FeedbackText", "", 84, Theme.Green, font, Center, new Vector2(0f, -85f), new Vector2(720f, 120f));
            UiFactory.AddGlow(feedback, new Color(0f, 0f, 0f, 0.8f));

            Text lc, lcl, lq, lsnd;
            Button confirm = UiFactory.MakeButton(s, "ConfirmButton", "CONFIRM", font, 52, Theme.ButtonGreen, Center, new Vector2(0f, -195f), new Vector2(640f, 100f), out lc);
            Button clear = UiFactory.MakeButton(s, "ClearButton", "CLEAR", font, 38, Theme.ButtonBlue, Center, new Vector2(-170f, -300f), new Vector2(300f, 80f), out lcl);
            Button quit = UiFactory.MakeButton(s, "QuitButton", "QUIT", font, 38, Theme.ButtonRed, Center, new Vector2(170f, -300f), new Vector2(300f, 80f), out lq);
            Button sound = UiFactory.MakeButton(s, "SoundButton", "SOUND: ON", font, 30, Theme.ButtonGrey, Center, new Vector2(0f, -385f), new Vector2(640f, 64f), out lsnd);
            UiFactory.Label(s, "KeysText", "ENTER CONFIRM   BKSP CLEAR   M SOUND   ESC QUIT", 20, Theme.Grey, font, Center, new Vector2(0f, -446f), new Vector2(740f, 36f));

            // ---- result overlay
            RectTransform overlay = UiFactory.Stretch(UiFactory.Create("ResultPanel", canvas.transform));
            UiFactory.AddImage(overlay, Theme.Dim, null, true);
            Image window = UiFactory.Panel(overlay, "Window", Theme.Panel, Center, Vector2.zero, new Vector2(1150f, 780f));
            AddOutline(window.gameObject);
            Transform w = window.transform;

            Text rTitle = UiFactory.Label(w, "Title", "LEVEL COMPLETE", 96, Theme.Green, font, Center, new Vector2(0f, 290f), new Vector2(1100f, 120f));
            UiFactory.AddGlow(rTitle, new Color(0f, 0f, 0f, 0.8f));
            Text rLine1 = UiFactory.Label(w, "Line1", "", 52, Theme.Yellow, font, Center, new Vector2(0f, 175f), new Vector2(1100f, 70f));
            Text rLine2 = UiFactory.Label(w, "Line2", "", 36, Theme.White, font, Center, new Vector2(0f, 110f), new Vector2(1100f, 55f));
            Text rLine3 = UiFactory.Label(w, "Line3", "", 40, Theme.Cyan, font, Center, new Vector2(0f, 50f), new Vector2(1100f, 55f));
            RectTransform stars = UiFactory.Place(UiFactory.Create("Stars", w), Center, new Vector2(0f, -85f), new Vector2(520f, 120f));

            Text lp, ls, lt;
            Button primary = UiFactory.MakeButton(w, "PrimaryButton", "NEXT LEVEL", font, 36, Theme.ButtonGreen, Center, new Vector2(-370f, -270f), new Vector2(340f, 105f), out lp);
            Button secondary = UiFactory.MakeButton(w, "SecondaryButton", "REPLAY", font, 36, Theme.ButtonBlue, Center, new Vector2(0f, -270f), new Vector2(340f, 105f), out ls);
            Button tertiary = UiFactory.MakeButton(w, "TertiaryButton", "LEVEL SELECT", font, 36, Theme.ButtonGrey, Center, new Vector2(370f, -270f), new Vector2(340f, 105f), out lt);
            overlay.gameObject.SetActive(false);

            var game = new GameObject("Game").AddComponent<GameController>();
            Wire(game, "board", board);
            Wire(game, "levelText", levelText);
            Wire(game, "progressText", progressText);
            Wire(game, "scoreText", scoreText);
            Wire(game, "timeText", timeText);
            Wire(game, "streakText", streakText);
            Wire(game, "confirmLabel", lc);
            Wire(game, "clearLabel", lcl);
            Wire(game, "instructionText", instruction);
            Wire(game, "feedbackText", feedback);
            Wire(game, "confirmButton", confirm);
            Wire(game, "clearButton", clear);
            Wire(game, "quitButton", quit);
            Wire(game, "quitLabel", lq);
            Wire(game, "soundButton", sound);
            Wire(game, "soundLabel", lsnd);
            Wire(game, "resultPanel", overlay.gameObject);
            Wire(game, "resultTitle", rTitle);
            Wire(game, "resultLine1", rLine1);
            Wire(game, "resultLine2", rLine2);
            Wire(game, "resultLine3", rLine3);
            Wire(game, "starsRoot", stars);
            Wire(game, "primaryButton", primary);
            Wire(game, "primaryLabel", lp);
            Wire(game, "secondaryButton", secondary);
            Wire(game, "secondaryLabel", ls);
            Wire(game, "tertiaryButton", tertiary);
            Wire(game, "tertiaryLabel", lt);

            EditorSceneManager.SaveScene(scene, GamePath);
        }

        // ------------------------------------------------------------------ shared pieces

        private static void MakeCamera()
        {
            var go = new GameObject("Main Camera") { tag = "MainCamera" };
            var camera = go.AddComponent<Camera>();
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = Theme.Background;
            camera.orthographic = true;
            go.AddComponent<AudioListener>();
        }

        private static Canvas MakeCanvas(bool withBackground = true)
        {
            var go = new GameObject("Canvas", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            go.layer = 5;
            var canvas = go.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 100;

            var scaler = go.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.matchWidthOrHeight = 0.5f;

            if (withBackground)
            {
                RectTransform background = UiFactory.Stretch(UiFactory.Create("Background", go.transform));
                UiFactory.AddImage(background, Theme.Background, null, false);
            }
            return canvas;
        }

        /// <summary>
        /// EventSystem with the Input System UI module: mouse, touch and pen all arrive as pointer clicks.
        /// It is wired to the UI map of the project's own Assets/InputSystem_Actions asset. (Input System's
        /// AssignDefaultActions() cannot be used here: it creates runtime-only actions that a scene cannot store.)
        /// </summary>
        private static void MakeEventSystem()
        {
            var go = new GameObject("EventSystem", typeof(EventSystem));
            var module = go.AddComponent<InputSystemUIInputModule>();

            var asset = AssetDatabase.LoadAssetAtPath<InputActionAsset>(InputActionsPath);
            InputActionReference point = Reference(asset, "Point"), click = Reference(asset, "Click"), move = Reference(asset, "Navigate"),
                submit = Reference(asset, "Submit"), cancel = Reference(asset, "Cancel"), right = Reference(asset, "RightClick"),
                middle = Reference(asset, "MiddleClick"), scroll = Reference(asset, "ScrollWheel"),
                trackedPosition = Reference(asset, "TrackedDevicePosition"), trackedOrientation = Reference(asset, "TrackedDeviceOrientation");

            if (asset != null && point != null && click != null)
            {
                module.actionsAsset = asset;
                module.point = point;
                module.leftClick = click;
                module.move = move;
                module.submit = submit;
                module.cancel = cancel;
                module.rightClick = right;
                module.middleClick = middle;
                module.scrollWheel = scroll;
                module.trackedDevicePosition = trackedPosition;
                module.trackedDeviceOrientation = trackedOrientation;
            }
            else
            {
                Debug.LogWarning("Could not find the UI actions in " + InputActionsPath + "; the EventSystem will fall back to Input System's default actions at runtime.");
            }

            go.AddComponent<UiInputGuard>();
        }

        private static InputActionReference Reference(InputActionAsset asset, string actionName)
        {
            if (asset == null) return null;
            foreach (UnityEngine.Object sub in AssetDatabase.LoadAllAssetsAtPath(AssetDatabase.GetAssetPath(asset)))
            {
                var reference = sub as InputActionReference;
                if (reference != null && reference.action != null && reference.action.actionMap != null &&
                    reference.action.actionMap.name == "UI" && reference.action.name == actionName)
                    return reference;
            }
            return null;
        }
        private static void AddOutline(GameObject go)
        {
            var outline = go.AddComponent<Outline>();
            outline.effectColor = new Color(0.25f, 0.9f, 1f, 0.35f);
            outline.effectDistance = new Vector2(3f, -3f);
        }

        /// <summary>Assigns a serialized (private) field; fails loudly if the field name is wrong.</summary>
        private static void Wire(Component target, string field, UnityEngine.Object value)
        {
            var so = new SerializedObject(target);
            SerializedProperty property = so.FindProperty(field);
            if (property == null) throw new InvalidOperationException(target.GetType().Name + " has no serialized field '" + field + "'");
            if (value == null) throw new InvalidOperationException(target.GetType().Name + "." + field + " would be assigned null");
            property.objectReferenceValue = value;
            so.ApplyModifiedPropertiesWithoutUndo();
        }
    }
}
