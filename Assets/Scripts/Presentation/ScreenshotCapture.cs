using System;
using System.IO;
using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Press F12 during play mode to save a screenshot to the "Screenshots" folder
/// in the project root. Persists across scenes.
/// </summary>
public class ScreenshotCapture : MonoBehaviour
{
    private static ScreenshotCapture instance;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void AutoCreate()
    {
        if (instance != null) return;
        var go = new GameObject("ScreenshotCapture");
        instance = go.AddComponent<ScreenshotCapture>();
        DontDestroyOnLoad(go);
    }

    private void Update()
    {
        var kb = Keyboard.current;
        if (kb == null || !kb.f12Key.wasPressedThisFrame) return;

        string dir = Path.Combine(Directory.GetParent(Application.dataPath).FullName, "Screenshots");
        Directory.CreateDirectory(dir);
        string path = Path.Combine(dir, $"Screenshot_{DateTime.Now:yyyyMMdd_HHmmss}.png");
        ScreenCapture.CaptureScreenshot(path);
        Debug.Log($"Screenshot saved: {path}");
    }
}
