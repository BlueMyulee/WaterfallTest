using UnityEngine;
using UnityEngine.UI;

#if UNITY_EDITOR
using UnityEditor;
#endif

/// <summary>
/// Quit from either the StartMenu or PauseMenu Exit button.
/// Attach this to an object that stays active (e.g. a dedicated GameExitController object).
/// </summary>
public class GameExitController : MonoBehaviour
{
    [Header("Optional Exit Buttons")]
    [SerializeField] private Button startMenuExitButton;
    [SerializeField] private Button pauseMenuExitButton;

    private void OnEnable()
    {
        if (startMenuExitButton != null)
            startMenuExitButton.onClick.AddListener(ExitGame);

        if (pauseMenuExitButton != null && pauseMenuExitButton != startMenuExitButton)
            pauseMenuExitButton.onClick.AddListener(ExitGame);
    }

    private void OnDisable()
    {
        if (startMenuExitButton != null)
            startMenuExitButton.onClick.RemoveListener(ExitGame);

        if (pauseMenuExitButton != null && pauseMenuExitButton != startMenuExitButton)
            pauseMenuExitButton.onClick.RemoveListener(ExitGame);
    }

    // Can also be assigned directly in a Button's On Click() list.
    public void ExitGame()
    {
        Time.timeScale = 1f;

#if UNITY_EDITOR
        EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
