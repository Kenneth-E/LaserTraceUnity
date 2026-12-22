using System;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace LaserTrace.Presentation
{
    /// <summary>First scene: loads the level data and saved progress, then hands over to the menu.</summary>
    public sealed class BootController : MonoBehaviour
    {
        [SerializeField] private TextAsset levelData;
        [SerializeField] private Text statusText;

        private void Start()
        {
            try
            {
                if (levelData == null) throw new InvalidOperationException("No level data assigned to BootController");
                GameContext.Initialize(levelData.text);
            }
            catch (Exception e)
            {
                Debug.LogException(e);
                if (statusText != null) statusText.text = "FAILED TO LOAD LEVELS\n" + e.Message;
                return;
            }
            SceneManager.LoadScene(SceneNames.Menu);
        }
    }
}
