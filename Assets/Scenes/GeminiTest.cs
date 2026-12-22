using UnityEngine;
using System.Collections.Generic;
using System.Threading.Tasks;
using Uralstech.UGemini;
using Uralstech.UGemini.Models;
using Uralstech.UGemini.Models.Content;
using Uralstech.UGemini.Models.Generation.Chat; // Ensure this matches your UGemini version

public class GeminiTest : MonoBehaviour
{
    private List<GeminiContent> _chatHistory = new();

    // Call this from a UI Button or another script
    public async void Start()
    {
        Debug.Log("Sending request to Gemini...");
        string reply = await OnChat("Hello, are you connected to Unity?");
        Debug.Log("Gemini says: " + reply);
    }

    public async Task<string> OnChat(string text)
    {
        // 1. Add the user's message to the history
        _chatHistory.Add(GeminiContent.GetContent(text, GeminiRole.User));

        // 2. Set up the request (Passing the Model ID)
        var request = new GeminiChatRequest(new GeminiModelId("gemini-3.8-flash"))
        {
            Contents = _chatHistory.ToArray()
        };

        // 3. Await the response
        GeminiChatResponse response = await GeminiManager.Instance.Request<GeminiChatResponse>(request);

        // 4. Save the AI's response to the history so it remembers the conversation
        GeminiContent responseContent = response.Candidates[0].Content;
        _chatHistory.Add(responseContent);

        // 5. Return the text (Nested under Candidates -> Content -> Parts)
        return responseContent.Parts[0].Text;
    }
}