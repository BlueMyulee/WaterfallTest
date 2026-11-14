using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Attach to Mainmenu (an object that stays active until Start is clicked).
/// Assign every gameplay system/root in Gameplay Objects, including spawners and HUD.
/// Keep EventSystem and Mainmenu outside those roots.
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

        if (gameplayObjects != null)
        {
            foreach (GameObject target in gameplayObjects)
            {
                if (target != null && target != startMenu &&
                    !startMenu.transform.IsChildOf(target.transform) &&
                    !target.transform.IsChildOf(startMenu.transform))
                {
                    target.SetActive(false);
                }
            }
        }

        startMenu.SetActive(true);
        if (startButton != null) startButton.onClick.AddListener(StartGame);
        else Debug.LogWarning("StartMenuController: Assign START Button in the Inspector.", this);
        if (exitButton != null) exitButton.onClick.AddListener(ExitGame);
    }

    public void StartGame()
    {
        if (gameStarted) return;
        gameStarted = true;
        Time.timeScale = 1f;
        if (gameplayObjects != null)
        {
            foreach (GameObject target in gameplayObjects)
            {
                if (target != null && target != startMenu)
                    target.SetActive(true);
            }
        }
        startMenu.SetActive(false);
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
