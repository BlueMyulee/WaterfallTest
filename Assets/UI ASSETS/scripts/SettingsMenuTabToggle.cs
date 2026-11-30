using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

/// <summary>
/// Attach to an always-active GameObject outside SettingsMenu.
/// Press Tab to show/hide SettingsMenu without affecting its sliders.
/// </summary>
public class SettingsMenuTabToggle : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private GameObject settingsMenu;

    [Header("Options")]
    [SerializeField] private bool hideOnStart = true;
    [SerializeField] private bool pauseGameWhileOpen = false;

    private float previousTimeScale = 1f;
    private bool pausedByThis;

    private void Start()
    {
        if (settingsMenu == null)
        {
            Debug.LogError("SettingsMenuTabToggle: Assign SettingsMenu in Inspector.", this);
            enabled = false;
            return;
        }

        if (hideOnStart)
            settingsMenu.SetActive(false);
    }

    private void Update()
    {
        bool tabPressed = false;
#if ENABLE_INPUT_SYSTEM
        tabPressed |= Keyboard.current != null && Keyboard.current.tabKey.wasPressedThisFrame;
#endif
#if ENABLE_LEGACY_INPUT_MANAGER
        tabPressed |= Input.GetKeyDown(KeyCode.Tab);
#endif
        if (tabPressed)
            ToggleMenu();
    }

    public void ToggleMenu()
    {
        if (settingsMenu != null)
            SetMenuVisible(!settingsMenu.activeSelf);
    }

    public void SetMenuVisible(bool show)
    {
        if (settingsMenu == null) return;
        if (show && !settingsMenu.activeInHierarchy && settingsMenu.transform.parent != null &&
            !settingsMenu.transform.parent.gameObject.activeInHierarchy)
        {
            Debug.LogWarning("SettingsMenuTabToggle: SettingsMenu parent is inactive; enable its parent first.", this);
            return;
        }

        settingsMenu.SetActive(show);

        if (!pauseGameWhileOpen) return;
        if (show && !pausedByThis)
        {
            previousTimeScale = Time.timeScale;
            Time.timeScale = 0f;
            pausedByThis = true;
        }
        else if (!show)
            RestoreTimeScale();
    }

    private void RestoreTimeScale()
    {
        if (!pausedByThis) return;
        Time.timeScale = previousTimeScale;
        pausedByThis = false;
    }

    private void OnDisable()
    {
        RestoreTimeScale();
    }
}
