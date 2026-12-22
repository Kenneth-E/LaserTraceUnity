using UnityEngine;
using UnityEditor;
using System.IO;
using System.Threading.Tasks;
using Uralstech.UGemini;
using Uralstech.UGemini.Models;
using Uralstech.UGemini.Models.Content;
using Uralstech.UGemini.Models.Generation.Chat;

public class GeminiCLI : EditorWindow
{
    private string prompt = "Write a C# script for a 3D player controller...";
    private string scriptName = "PlayerController";
    private string generatedCode = "";
    private Vector2 scrollPos;

    // This creates a new menu item at the top of the Unity Editor
    [MenuItem("Tools/Gemini Script Writer")]
    public static void ShowWindow()
    {
        GetWindow<GeminiCLI>("Gemini Script Writer");
    }

    // This draws the actual UI window in the editor
    private async void OnGUI()
    {
        GUILayout.Label("1. What do you want the AI to write?", EditorStyles.boldLabel);
        prompt = EditorGUILayout.TextArea(prompt, GUILayout.Height(60));
        
        GUILayout.Label("2. Name the file (No .cs needed)", EditorStyles.boldLabel);
        scriptName = EditorGUILayout.TextField("File Name:", scriptName);

        EditorGUILayout.Space();

        if (GUILayout.Button("Generate Code", GUILayout.Height(30)))
        {
            generatedCode = "Generating code... Please wait...";
            generatedCode = await GenerateScriptFromGemini(prompt);
            Repaint(); // Refreshes the UI to show the code
        }

        // Show a preview of the generated code
        scrollPos = EditorGUILayout.BeginScrollView(scrollPos);
        generatedCode = EditorGUILayout.TextArea(generatedCode, GUILayout.ExpandHeight(true));
        EditorGUILayout.EndScrollView();

        if (GUILayout.Button("Save and Compile Script", GUILayout.Height(30)))
        {
            SaveScript(scriptName, generatedCode);
        }
    }

    private async Task<string> GenerateScriptFromGemini(string prompt)
    {
        // Notice the System Instruction: We force it to ONLY output raw code so it doesn't break compilation
        var request = new GeminiChatRequest(new GeminiModelId("gemini-1.5-flash"))
        {
            Contents = new[] { GeminiContent.GetContent(prompt, GeminiRole.User) },
            SystemInstruction = GeminiContent.GetContent("You are an expert Unity C# programmer. Output ONLY raw C# code. Do NOT include markdown formatting, backticks (```), or explanations. Just return the valid C# script.")
        };

        var response = await GeminiManager.Instance.Request<GeminiChatResponse>(request);
        return response.Candidates[0].Content.Parts[0].Text;
    }

    private void SaveScript(string name, string code)
    {
        // 1. Set the path to save directly into your Assets folder
        string path = Application.dataPath + $"/{name}.cs";
        
        // 2. Write the file to your hard drive
        File.WriteAllText(path, code);
        
        // 3. Force Unity to refresh and compile the new script immediately!
        AssetDatabase.Refresh(); 
        
        Debug.Log($"Successfully created and compiled {name}.cs!");
    }
}