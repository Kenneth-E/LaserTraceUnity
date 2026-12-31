using System.Collections.Generic;
using System;
using System.Collections;
using System.IO;
using LaserTrace.Core;
using LaserTrace.Presentation;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UI;

namespace LaserTrace.Tests.PlayMode
{
    public class ScreenshotTests
    {
        private const string OutDir = @"C:\Users\Kenneth\.gemini\antigravity\brain\c4e0d6e7-6947-48be-9249-ad5cf828ac93\scratch\shots4";

        [SetUp]
        public void SetUp()
        {
            Directory.CreateDirectory(OutDir);
            string json = UnityEditor.AssetDatabase.LoadAssetAtPath<TextAsset>("Assets/Levels/grids.json").text;
            GameContext.Initialize(json, new InMemoryProgressStore());
        }

        private static IEnumerator Shot(string name)
        {
            Camera camera = Camera.main;
            var rt = new RenderTexture(1920, 1080, 24, RenderTextureFormat.ARGB32);
            foreach (Canvas canvas in UnityEngine.Object.FindObjectsByType<Canvas>(FindObjectsSortMode.None))
            {
                canvas.renderMode = RenderMode.ScreenSpaceCamera;
                canvas.worldCamera = camera;
                canvas.planeDistance = 1f;
                canvas.sortingOrder = 100;
            }
            Canvas.ForceUpdateCanvases();
            camera.targetTexture = rt;
            camera.Render();
            RenderTexture.active = rt;
            var tex = new Texture2D(1920, 1080, TextureFormat.RGB24, false);
            tex.ReadPixels(new Rect(0, 0, 1920, 1080), 0, 0);
            tex.Apply();
            RenderTexture.active = null;
            camera.targetTexture = null;
            File.WriteAllBytes(Path.Combine(OutDir, name + ".png"), tex.EncodeToPNG());
            UnityEngine.Object.Destroy(tex);
            UnityEngine.Object.Destroy(rt);
            yield return null;
        }

        private static IEnumerator Load(string scene)
        {
            SceneManager.LoadScene(scene);
            yield return null;
            yield return null;
            yield return null;
        }

        private static T Find<T>(string name) where T : Component
        {
            foreach (T c in Resources.FindObjectsOfTypeAll<T>())
                if (c.name == name && c.gameObject.scene == SceneManager.GetActiveScene()) return c;
            Assert.Fail("missing " + name);
            return null;
        }

        [UnityTest]
        public IEnumerator PlaceItScreenshots()
        {
            for (int l = 1; l <= PlaceLevels.Count; l++) PlayerPrefs.DeleteKey("place.stars." + l);
            yield return Load(SceneNames.Menu);
            yield return Shot("40_menu_place_button");
            foreach (Canvas c in UnityEngine.Object.FindObjectsByType<Canvas>(FindObjectsSortMode.None)) c.gameObject.SetActive(false); // the shot helper flattens sort orders
            PlaceScreen screen = PlaceScreen.Open(null, 12);
            yield return null;
            yield return null;
            yield return Shot("41_place_empty");
            PlaceDriver.SolveWithDrags(screen, 2);
            yield return null;
            yield return Shot("42_place_partial");
            PlaceDriver.SolveWithDrags(screen);
            yield return null;
            screen.Fire();
            yield return new WaitForSeconds(1.2f);
            yield return Shot("43_place_firing");
            yield return new WaitUntil(() => !screen.IsBusy);
            yield return Shot("44_place_solved");
            UnityEngine.Object.Destroy(screen.gameObject);
            for (int l = 1; l <= PlaceLevels.Count; l++) PlayerPrefs.DeleteKey("place.stars." + l);
        }

        [UnityTest]
        public IEnumerator StoryScreenshots()
        {
            // 1. Menu
            yield return Load(SceneNames.Menu);
            yield return Shot("1_menu_story");

            // 2. Facility Entrance
            yield return Load(SceneNames.Facility);
            var world = UnityEngine.Object.FindFirstObjectByType<StoryWorld>();
            yield return new WaitUntil(() => world.IsReady);
            yield return Shot("2_facility_entrance");

            // 3. Open E1 panel
            StoryPanel e1 = null;
            foreach (StoryPanel p in world.Panels) if (p.panelId == "E1") e1 = p;
            world.Player.Teleport(new Vector2(0f, -3.3f));
            yield return null;
            world.UsePanel(e1);
            yield return new WaitForSeconds(0.4f);
            yield return Shot("3_facility_panel_screen");

            // 4. Solve E1 and wait for auto-close
            Pos exit = new Pos(4, 2);
            GameObject cellTarget = world.Screen.Board.GetCell(exit).gameObject;
            UnityEngine.EventSystems.ExecuteEvents.Execute(cellTarget, new UnityEngine.EventSystems.PointerEventData(UnityEngine.EventSystems.EventSystem.current), UnityEngine.EventSystems.ExecuteEvents.pointerClickHandler);
            yield return null;
            Find<Button>("ConfirmButton").onClick.Invoke();
            yield return new WaitForSeconds(0.75f);
            yield return Shot("3a_beam_midflight");
            yield return new WaitForSeconds(1.0f);
            yield return Shot("3b_beam_held");
            yield return new WaitForSeconds(3.0f);
            yield return new WaitUntil(() => !world.Screen.IsOpen);
            yield return Shot("4_facility_door_opened");

            // 5. Walk player through opened door into Central Hub
            world.Player.Teleport(new Vector2(0f, 4.6f)); // in front of the hub's central pillar
            Find<CameraFollow>("Main Camera").SnapToTarget();
            yield return null;
            yield return Shot("5_facility_hub");

            // 6. Walk player into Mirror Hall Chamber 1 (between M1 and M2)
            world.Player.Teleport(new Vector2(-16f, 6f));
            Find<CameraFollow>("Main Camera").SnapToTarget();
            yield return null;
            yield return Shot("6_facility_mirror_hall");

            // 7. Pause menu showing Reset Facility button
            world.SetPaused(true);
            yield return null;
            yield return Shot("7_facility_pause_menu");
            world.SetPaused(false);

            // 8. Hub branch panel routed to the vault, then the vault itself
            world.Progress.SolveStoryPanel("H1");
            world.Progress.SetStoryChoice("H1", 2);
            world.RefreshAll(false);
            world.Player.Teleport(new Vector2(2.2f, 6.0f)); // beside the hub pillar (it occupies x -1.3..1.3, y 6.2..8.8)
            Find<CameraFollow>("Main Camera").SnapToTarget();
            yield return null;
            yield return Shot("8_hub_branch_panel");
            world.Player.Teleport(new Vector2(9.5f, -9f));
            Find<CameraFollow>("Main Camera").SnapToTarget();
            yield return null;
            yield return Shot("9_vault");

            // 9. The map (only visited rooms)
            world.Progress.VisitStoryRoom("west_corridor");
            world.Progress.VisitStoryRoom("mirror_1");
            world.Progress.VisitStoryRoom("east_corridor");
            world.Progress.VisitStoryRoom("relay");
            Find<MapScreen>("MapScreen").Open(world);
            yield return null;
            yield return Shot("10_map");
            Find<MapScreen>("MapScreen").Close();

            // The shard pickup: the burst, the gem flying to the collection row, and the Spectrum Wall filling
            foreach (string id in new[] { "S02", "S04", "S07", "S10" }) world.Progress.FindStoryShard(id);
            world.RefreshAll(false);
            StoryShard pickup = null;
            foreach (StoryShard s in world.Shards) if (s.shardId == "S01") pickup = s;
            world.Player.Teleport(new Vector2(-2.7f, -8.4f));
            Find<CameraFollow>("Main Camera").SnapToTarget();
            yield return null;
            yield return Shot("20_shard_before");
            world.Player.Teleport(pickup.Position);
            yield return new WaitForSecondsRealtime(0.45f);
            yield return Shot("21_shard_burst");
            yield return new WaitForSecondsRealtime(0.55f);
            yield return Shot("22_shard_flying");
            yield return new WaitForSecondsRealtime(1.2f);
            yield return Shot("23_shard_slot");
            world.Player.Teleport(new Vector2(-4.5f, 9.2f));
            Find<CameraFollow>("Main Camera").SnapToTarget();
            yield return new WaitForSecondsRealtime(2.5f);
            yield return Shot("24_spectrum_wall");
            // Shortcut gate: shut, then open once the wing's shard is found
            world.Progress.StartNewStory();
            world.RefreshAll(false);
            world.Player.Teleport(new Vector2(-3.2f, -5.0f));
            Find<CameraFollow>("Main Camera").SnapToTarget();
            yield return new WaitForSecondsRealtime(0.5f);
            yield return Shot("30_gate_closed");
            world.Progress.FindStoryShard("S14");
            world.RefreshAll(true);
            yield return new WaitForSecondsRealtime(0.8f);
            yield return Shot("31_gate_open");

            // New areas: Tutorial Annex, Prism Tower, Vault II
            foreach (var spot in new[] { new KeyValuePair<string, Vector2>("15_gallery_sleepers", new Vector2(0f, -24f)), new KeyValuePair<string, Vector2>("16_gallery_echo", new Vector2(17f, -24f)), new KeyValuePair<string, Vector2>("17_gallery_garden", new Vector2(-34f, -24f)), new KeyValuePair<string, Vector2>("12_annex_a", new Vector2(-16f, -7f)), new KeyValuePair<string, Vector2>("13_tower", new Vector2(0f, 22f)), new KeyValuePair<string, Vector2>("14_vault_north", new Vector2(18f, -9.25f)) })
            {
                world.Player.Teleport(spot.Value);
                Find<CameraFollow>("Main Camera").SnapToTarget();
                yield return null;
                yield return Shot(spot.Key);
            }

            // 10. A Route panel (Clockwork 3)
            // 10. A Route panel (Clockwork 3) and the Hub's Branch panel, opened directly so they show regardless of power
            foreach (string id in new[] { "C3", "H1", "R1" })
            {
                StoryPanel target = null;
                foreach (StoryPanel p in world.Panels) if (p.panelId == id) target = p;
                world.Screen.Open(target, x => { }, () => { });
                yield return new WaitForSeconds(0.4f);
                yield return Shot("11_panel_" + id);
                world.Screen.Close();
                yield return new WaitForSeconds(0.3f);
            }
        }
    }
}
