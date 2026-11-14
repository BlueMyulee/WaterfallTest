using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Attach to StartMenu (or another object that remains active until Start is clicked).
/// Assign Start Button (a UI Image with a Button component), Start Menu and Gameplay Root.
/// Gameplay is kept inactive until the player clicks Start.
/// </summary>
public class StartMenuController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private GameObject startMenu;
    [SerializeField] private GameObject gameplayRoot;
    [SerializeField] private Button startButton;

    [Header("Options")]
    [SerializeField] private bool showStartMenuOnLaunch = true;
    [SerializeField] private bool unlockCursorWhenInMenu = true;
    [SerializeField] private bool lockCursorDuringGameplay = false;

    private bool started;

    private void Awake()
    {
        if (startMenu == null)
            startMenu = gameObject;

        if (gameplayRoot == null)
        {
            Debug.LogError("StartMenuController: Please assign Gameplay Root in the Inspector.", this);
            enabled = false;
            return;
        }

        // Prevent Gameplay from being interacted with before the Start button is clicked.
        gameplayRoot.SetActive(false);
        if (showStartMenuOnLaunch)
            startMenu.SetActive(true);

        if (unlockCursorWhenInMenu)
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }

        if (startButton == null)
        {
            Debug.LogError("StartMenuController: Assign Start Button (Image + Button component).", this);
            enabled = false;
            return;
        }

        startButton.onClick.AddListener(StartGame);
    }

    public void StartGame()
    {
        if (started) return;
        started = true;

        // Restore normal game speed in case a previous menu left it paused.
        Time.timeScale = 1f;
        gameplayRoot.SetActive(true);

        Cursor.lockState = lockCursorDuringGameplay
            ? CursorLockMode.Locked
            : CursorLockMode.None;
        Cursor.visible = !lockCursorDuringGameplay;

        // Hide the title screen last so this script can finish switching states.
        startMenu.SetActive(false);
    }

    private void OnDestroy()
    {
        if (startButton != null)
            startButton.onClick.RemoveListener(StartGame);
    }
}
