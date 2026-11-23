using System.Collections;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Controls CONTINUE and BACK without interfering with PauseMenuDiagonalSlide.
/// Attach to an always-active object OUTSIDE GAMEROOT.
/// </summary>
public class PauseMenuNavigation : MonoBehaviour
{
    [Header("Buttons under GAMEROOT / PauseMenu")]
    [SerializeField] private Button continueButton;
    [SerializeField] private Button backButton;

    [Header("Existing pause animation controller")]
    [SerializeField] private PauseMenuDiagonalSlide pauseController;

    [Header("Scene objects")]
    [SerializeField] private GameObject gameplayRoot;
    [SerializeField] private GameObject startMenu;

    [Header("Back transition")]
    [Min(0f)][SerializeField] private float backDelay = 0.65f;

    private Coroutine backRoutine;
    private StartMenuController startController;

    private void Awake()
    {
        if (startMenu != null)
            startController = startMenu.GetComponent<StartMenuController>();
    }

    private void OnEnable()
    {
        if (continueButton != null) continueButton.onClick.AddListener(ContinueGame);
        if (backButton != null) backButton.onClick.AddListener(BackToMainMenu);
    }

    private void OnDisable()
    {
        if (continueButton != null) continueButton.onClick.RemoveListener(ContinueGame);
        if (backButton != null) backButton.onClick.RemoveListener(BackToMainMenu);
    }

    public void ContinueGame()
    {
        if (backRoutine != null) return;
        if (pauseController == null)
        {
            Debug.LogError("PauseMenuNavigation: Pause Controller is missing.", this);
            return;
        }
        pauseController.ClosePauseMenu();
    }

    public void BackToMainMenu()
    {
        if (backRoutine != null) return;
        if (pauseController == null || startMenu == null || gameplayRoot == null)
        {
            Debug.LogError("PauseMenuNavigation: Assign Pause Controller, Gameplay Root and Start Menu.", this);
            return;
        }
        backRoutine = StartCoroutine(BackRoutine());
    }

    private IEnumerator BackRoutine()
    {
        if (continueButton != null) continueButton.interactable = false;
        if (backButton != null) backButton.interactable = false;

        pauseController.ClosePauseMenu();
        yield return new WaitForSecondsRealtime(backDelay);
        Time.timeScale = 1f;

        // Crucial: reset StartMenuController's internal gameStarted flag.
        if (startController == null)
            startController = startMenu.GetComponent<StartMenuController>();

        if (startController != null)
            startController.ReturnToMainMenu();
        else
        {
            Debug.LogWarning("PauseMenuNavigation: StartMenuController not found on Mainmenu. Check the script location.", this);
            gameplayRoot.SetActive(false);
            startMenu.SetActive(true);
        }

        if (continueButton != null) continueButton.interactable = true;
        if (backButton != null) backButton.interactable = true;
        backRoutine = null;
    }
}
