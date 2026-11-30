using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Rendering;
using UnityEngine.Rendering.HighDefinition;
using UnityEngine.UI;

/// <summary>
/// Unity 6 / HDRP settings UI using existing Images as horizontal draggable handles.
/// Attach to the SettingsMenu or another enabled GameObject.
/// Assign 4 bar RectTransforms and 4 handle RectTransforms from the scene.
/// For HDRP contrast/brightness, assign a GLOBAL Volume with a Color Adjustments override.
/// </summary>
public class SettingsMenuController : MonoBehaviour
{
    [System.Serializable]
    public class SettingRow
    {
        public RectTransform bar;
        public RectTransform spot;
        [Min(0)] public float leftInset = 0f;
        [Min(0)] public float rightInset = 0f;
    }

    [Header("1. Drag your existing bar and spot Images")]
    [SerializeField] private SettingRow volume = new SettingRow();
    [SerializeField] private SettingRow contrast = new SettingRow();
    [SerializeField] private SettingRow brightness = new SettingRow();
    [SerializeField] private SettingRow uiOpacity = new SettingRow();

    [Header("2. Targets")]
    [Tooltip("Global Volume in the gameplay scene, with HDRP Color Adjustments. If empty, tries to find a global Volume.")]
    [SerializeField] private Volume hdrpGlobalVolume;
    [Tooltip("Gameplay/HUD root CanvasGroup. Do NOT use the SettingsMenu CanvasGroup itself.")]
    [SerializeField] private CanvasGroup gameplayUIGroup;

    [Header("3. Settings ranges")]
    [SerializeField] private Vector2 contrastRange = new Vector2(-50f, 50f);
    [SerializeField] private Vector2 exposureRange = new Vector2(-2f, 2f);
    [Range(0f, 1f)] [SerializeField] private float minimumUIOpacity = 0.25f;
    [SerializeField] private bool saveToPlayerPrefs = true;

    private const string KeyVolume = "Radiant.Settings.Volume";
    private const string KeyContrast = "Radiant.Settings.Contrast";
    private const string KeyBrightness = "Radiant.Settings.Brightness";
    private const string KeyUIOpacity = "Radiant.Settings.UIOpacity";

    private float[] values = new float[4];
    private ColorAdjustments colorAdjustments;
    private float lastVolumeApply = -1f;
    private bool warnedAboutVolume;

    private void Awake()
    {
        values[0] = GetSaved(KeyVolume, 1f);
        values[1] = GetSaved(KeyContrast, 0.5f);
        values[2] = GetSaved(KeyBrightness, 0.5f);
        values[3] = GetSaved(KeyUIOpacity, 1f);

        InstallRow(volume, 0);
        InstallRow(contrast, 1);
        InstallRow(brightness, 2);
        InstallRow(uiOpacity, 3);

        ApplyAll();
    }

    private void OnEnable()
    {
        // Awake is invoked first. Refresh positions if menu layout changes while inactive.
        if (values != null && values.Length == 4) RefreshHandlePositions();
    }

    private void LateUpdate()
    {
        // Global volume may only become active when GAMEROOT is enabled after START.
        // Also reapply positions after CanvasScaler/layout changes.
        if (colorAdjustments == null && Time.unscaledTime - lastVolumeApply > 1.0f)
        {
            lastVolumeApply = Time.unscaledTime;
            ApplyColorAdjustments();
        }
    }

    private float GetSaved(string key, float fallback)
    {
        return saveToPlayerPrefs ? Mathf.Clamp01(PlayerPrefs.GetFloat(key, fallback)) : fallback;
    }

    private void InstallRow(SettingRow row, int index)
    {
        if (row == null || row.bar == null || row.spot == null)
        {
            Debug.LogWarning($"SettingsMenuController: Row {index} is missing Bar or Spot RectTransform.", this);
            return;
        }

        // Ensure both clicking the track and dragging the knob work.
        AttachReceiver(row.bar.gameObject, index);
        AttachReceiver(row.spot.gameObject, index);
        MoveSpot(row, values[index]);
    }

    private void AttachReceiver(GameObject go, int index)
    {
        SettingsMenuDragReceiver receiver = go.GetComponent<SettingsMenuDragReceiver>();
        if (receiver == null) receiver = go.AddComponent<SettingsMenuDragReceiver>();
        receiver.Initialize(this, index);
        Image img = go.GetComponent<Image>();
        if (img != null) img.raycastTarget = true;
    }

    public void DragAtScreenPosition(int index, Vector2 screenPosition, Camera eventCamera)
    {
        SettingRow row = GetRow(index);
        if (row == null || row.bar == null) return;

        if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(
                row.bar, screenPosition, eventCamera, out Vector2 localPoint)) return;

        Rect r = row.bar.rect;
        float xMin = r.xMin + row.leftInset;
        float xMax = r.xMax - row.rightInset;
        if (xMax <= xMin + 0.01f) return;
        SetNormalized(index, Mathf.InverseLerp(xMin, xMax, localPoint.x), true);
    }

    private SettingRow GetRow(int index)
    {
        switch (index)
        {
            case 0: return volume;
            case 1: return contrast;
            case 2: return brightness;
            case 3: return uiOpacity;
            default: return null;
        }
    }

    public void SetNormalized(int index, float value, bool persist = true)
    {
        if (index < 0 || index >= 4) return;
        values[index] = Mathf.Clamp01(value);
        MoveSpot(GetRow(index), values[index]);
        ApplySetting(index);
        if (persist && saveToPlayerPrefs)
        {
            PlayerPrefs.SetFloat(GetKey(index), values[index]);
            // Flush when leaving the menu instead of writing to disk on every pointer movement.
        }
    }

    private string GetKey(int index)
    {
        switch (index)
        {
            case 0: return KeyVolume;
            case 1: return KeyContrast;
            case 2: return KeyBrightness;
            default: return KeyUIOpacity;
        }
    }

    private void MoveSpot(SettingRow row, float normalized)
    {
        if (row == null || row.bar == null || row.spot == null) return;
        Rect r = row.bar.rect;
        float x = Mathf.Lerp(r.xMin + row.leftInset,
                             r.xMax - row.rightInset, normalized);
        // Position in world space, regardless of spot's current stretched anchors,
        // original scale, and whether spot and track have the same parent.
        Vector3 world = row.bar.TransformPoint(new Vector3(x, r.center.y, 0f));
        row.spot.position = world;
    }

    public void RefreshHandlePositions()
    {
        for (int i = 0; i < 4; i++) MoveSpot(GetRow(i), values[i]);
    }

    private void ApplyAll()
    {
        for (int i = 0; i < 4; i++) ApplySetting(i);
    }

    private void ApplySetting(int index)
    {
        switch (index)
        {
            case 0:
                AudioListener.volume = values[0];
                break;
            case 1:
            case 2:
                ApplyColorAdjustments();
                break;
            case 3:
                if (gameplayUIGroup != null)
                    gameplayUIGroup.alpha = Mathf.Lerp(minimumUIOpacity, 1f, values[3]);
                break;
        }
    }

    private void ApplyColorAdjustments()
    {
        if (hdrpGlobalVolume == null)
        {
            Volume[] volumes = FindObjectsByType<Volume>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            foreach (Volume v in volumes)
            {
                if (v != null && v.isGlobal)
                {
                    hdrpGlobalVolume = v;
                    break;
                }
            }
        }

        if (hdrpGlobalVolume == null)
        {
            if (!warnedAboutVolume)
            {
                Debug.LogWarning("SettingsMenuController: Set HDRP Global Volume to enable Contrast/Brightness. Volume and UI Opacity already work.", this);
                warnedAboutVolume = true;
            }
            return;
        }

        // volume.profile creates a scene-local runtime copy; sharedProfile asset is not modified.
        VolumeProfile profile = hdrpGlobalVolume.profile;
        if (profile == null) return;
        if (!profile.TryGet(out colorAdjustments))
            colorAdjustments = profile.Add<ColorAdjustments>(true);

        colorAdjustments.active = true;
        colorAdjustments.contrast.overrideState = true;
        colorAdjustments.postExposure.overrideState = true;
        colorAdjustments.contrast.value = Mathf.Lerp(contrastRange.x, contrastRange.y, values[1]);
        colorAdjustments.postExposure.value = Mathf.Lerp(exposureRange.x, exposureRange.y, values[2]);
    }

    public void ResetToDefaults()
    {
        SetNormalized(0, 1f);
        SetNormalized(1, 0.5f);
        SetNormalized(2, 0.5f);
        SetNormalized(3, 1f);
        SaveSettings();
    }

    public void SaveSettings()
    {
        if (saveToPlayerPrefs) PlayerPrefs.Save();
    }

    private void OnDisable() { SaveSettings(); }
    private void OnApplicationQuit() { SaveSettings(); }
}

/// <summary>
/// Automatically attached to bar/spot Images at runtime; no manual component setup needed.
/// </summary>
public class SettingsMenuDragReceiver : MonoBehaviour, IPointerDownHandler, IDragHandler
{
    private SettingsMenuController controller;
    private int rowIndex;

    public void Initialize(SettingsMenuController owner, int index)
    {
        controller = owner;
        rowIndex = index;
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        controller?.DragAtScreenPosition(rowIndex, eventData.position, eventData.pressEventCamera);
    }

    public void OnDrag(PointerEventData eventData)
    {
        controller?.DragAtScreenPosition(rowIndex, eventData.position, eventData.pressEventCamera);
    }
}
