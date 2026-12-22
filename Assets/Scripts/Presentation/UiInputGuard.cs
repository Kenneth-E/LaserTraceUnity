using UnityEngine;

namespace LaserTrace.Presentation
{
    /// <summary>
    /// Sits on the EventSystem. The scene builder assigns the Input System UI module's default actions, but if that
    /// reference ever comes back empty (e.g. after a package change) this restores it so mouse and touch keep working.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class UiInputGuard : MonoBehaviour
    {
        private void Awake()
        {
            var module = GetComponent<UnityEngine.InputSystem.UI.InputSystemUIInputModule>();
            if (module != null && module.actionsAsset == null) module.AssignDefaultActions();
        }
    }
}
