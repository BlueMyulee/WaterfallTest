using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Main menu controller. Keeps gameplay disabled until START is pressed.
/// ReturnToMainMenu resets the START guard, allowing another START click.
/// </summary>
public class StartMenuController : MonoBehaviour
{
    [Header("Menu")]
    [SerializeField] private GameObject startMenu;
    [SerializeField] private Button startButton;

    [Header("Disable ALL of these until START")]
    [SerializeField] private GameObject[] gameplayObjects;

    [Header("Optional")]
    [SerializeField] private Button exitButton;

    private bool gameStarted;

    private void Awake()
    {
        if (startMenu == null) startMenu = gameObject;
        Time.timeScale = 1f;
        gameStarted = false;

        SetGameplayActive(false);
        startMenu.SetActive(true);

        if (startButton != null) startButton.onClick.AddListener(StartGame);
        else Debug.LogWarning("StartMenuController: Assign START Button in Inspector.", this);

        if (exitButton != null) exitButton.onClick.AddListener(ExitGame);
    }

    private void SetGameplayActive(bool active)
    {
        if (gameplayObjects == null) return;

        foreach (GameObject target in gameplayObjects)
        {
            if (target == null || target == startMenu) continue;
            // Never disable Mainmenu (or an ancestor containing it).
            if (startMenu.transform.IsChildOf(target.transform) ||
                target.transform.IsChildOf(startMenu.transform)) continue;

            target.SetActive(active);
        }
    }

    public void StartGame()
    {
        if (gameStarted) return;
        gameStarted = true;
        Time.timeScale = 1f;

        SetGameplayActive(true);
        startMenu.SetActive(false);
    }

    /// <summary>Call after the pause menu's closing animation finishes.</summary>
    public void ReturnToMainMenu()
    {
        Time.timeScale = 1f;
        SetGameplayActive(false);
        gameStarted = false; // IMPORTANT: lets the START button work a second time
        startMenu.SetActive(true);
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void ExitGame()
    {
        Time.timeScale = 1f;
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    private void OnDestroy()
    {
        if (startButton != null) startButton.onClick.RemoveListener(StartGame);
        if (exitButton != null) exitButton.onClick.RemoveListener(ExitGame);
    }
}
