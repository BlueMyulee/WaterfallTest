using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

/// <summary>
/// Unity 6 uGUI pause menu controller.
/// Attach to an ALWAYS ACTIVE scene object (Gameplay Canvas is fine).
/// PauseMenu may be a SCENE ROOT SIBLING of Gameplay; it does NOT need
/// a RectTransform or Canvas on itself. Final image positions are read in Awake.
/// </summary>
public class PauseMenuDiagonalSlide : MonoBehaviour
{
    [Header("Scene references")]
    [SerializeField] private GameObject pauseMenu;

    [Header("Optional Image References (drag from Hierarchy if needed)")]
    [SerializeField] private RectTransform bg1Image;
    [SerializeField] private RectTransform bg11Image;
    [SerializeField] private RectTransform quitImage;
    [SerializeField] private RectTransform bg2Image;
    [SerializeField] private RectTransform bg21Image;
    [SerializeField] private RectTransform continueImage;

    [Header("Diagonal entrance - minimum Canvas units")]
    [SerializeField] private Vector2 leftGroupOffset = new Vector2(-1100f, -650f);
    [SerializeField] private Vector2 rightGroupOffset = new Vector2(1100f, 650f);
    [SerializeField, Min(0f)] private float offscreenPadding = 60f;

    [Header("Animation")]
    [SerializeField, Min(0.05f)] private float openDuration = 0.85f;
    [SerializeField, Min(0.05f)] private float closeDuration = 0.55f;
    [SerializeField, Range(0f, 0.3f)] private float stagger = 0.08f;
    [SerializeField] private bool matchPairedRotation = true;

    [Header("Gameplay fog overlay")]
    [SerializeField] private Color fogColor = new Color(0.22f, 0.29f, 0.37f, 1f);
    [SerializeField, Range(0f, 1f)] private float fogOpacity = 0.65f;
    [SerializeField] private int fogSortingOrder = 3000;

    [Header("Controls")]
    [SerializeField] private bool listenForEscape = true;
    [SerializeField] private bool pauseGame = true;
    [SerializeField] private bool keepMenuAnimationsRunning = true;

    private class SlideItem
    {
        public RectTransform rect;
        public CanvasGroup group;
        public Vector2 target;
        public float delay;
        public bool left;
        public int followIndex = -1;
        public Vector2 offscreenOffset;
    }

    private readonly List<SlideItem> items = new List<SlideItem>();
    private Canvas menuCanvas;
    private CanvasGroup fogCanvasGroup;
    private GameObject fogObject;
    private GameObject generatedMenuCanvas;
    private RectTransform viewport;
    private float progress;
    private bool open;
    private bool ready;
    private bool pausedByThis;
    private float savedTimeScale = 1f;

    private void Awake()
    {
        // The top "UI*" entry in Unity's Hierarchy can be a SCENE name,
        // not a Canvas GameObject. Never require a Canvas on this component.
        if (!ResolveScenePauseMenu())
        {
            Debug.LogError("PauseMenuDiagonalSlide: Can't find the SCENE object named PauseMenu. " +
                           "Drag it from Hierarchy into Pause Menu (not from Project).", this);
            enabled = false;
            return;
        }

        // Use PauseMenu's own canvas when present. Otherwise put the existing
        // PauseMenu under an automatically created root Overlay Canvas.
        PrepareMenuCanvas();
        if (menuCanvas == null)
        {
            Debug.LogError("PauseMenuDiagonalSlide: Could not create the menu Canvas.", this);
            enabled = false;
            return;
        }

        PrepareItems();
        if (items.Count == 0)
        {
            Debug.LogError("PauseMenuDiagonalSlide: No usable UI Image RectTransforms were found under PauseMenu.", this);
            enabled = false;
            return;
        }

        // Do NOT disable the entire pause controller if one child is missing.
        // The available Images still animate and the fog still initializes.
        if (items.Count != 6)
            Debug.LogWarning("PauseMenuDiagonalSlide: Found " + items.Count +
                "/6 Images. Check the specific 'not found' warning above, or drag the missing " +
                "Image into the Optional Image References section.", this);

        if (keepMenuAnimationsRunning)
            EnableUnscaledTimeOnExistingEffects();

        PrepareFogCanvas();

        // Temporarily ensure active RectTransforms are laid out before getting
        // their actual bounds, including large existing image Scales.
        pauseMenu.SetActive(true);
        Canvas.ForceUpdateCanvases();
        ComputeOffscreenOffsets();

        progress = 0f;
        open = false;
        ready = true;
        ApplyState();
        pauseMenu.SetActive(false);
        if (fogObject != null) fogObject.SetActive(false);
    }

    private bool ResolveScenePauseMenu()
    {
        if (pauseMenu != null && pauseMenu.scene.IsValid() && pauseMenu.scene.isLoaded)
            return true;

        // First try a sibling (e.g. script on Gameplay, PauseMenu beside it).
        if (transform.parent != null)
        {
            Transform sibling = transform.parent.Find("PauseMenu");
            if (sibling != null) { pauseMenu = sibling.gameObject; return true; }
        }

        Transform child = transform.Find("PauseMenu");
        if (child != null) { pauseMenu = child.gameObject; return true; }

        // Finally inspect scene roots and their inactive descendants.
        Scene scene = gameObject.scene;
        if (!scene.IsValid()) scene = SceneManager.GetActiveScene();
        foreach (GameObject root in scene.GetRootGameObjects())
        {
            if (root.name == "PauseMenu") { pauseMenu = root; return true; }
            foreach (Transform t in root.GetComponentsInChildren<Transform>(true))
            {
                if (t.name == "PauseMenu") { pauseMenu = t.gameObject; return true; }
            }
        }
        return false;
    }

    private CanvasScaler FindGameplayScaler()
    {
        // This is generally the Gameplay Canvas in the user's scene.
        CanvasScaler result = GetComponent<CanvasScaler>();
        if (result != null) return result;
        Canvas c = GetComponentInParent<Canvas>();
        if (c != null) return c.GetComponent<CanvasScaler>();
        return null;
    }

    private void CopyScaler(CanvasScaler destination)
    {
        CanvasScaler reference = FindGameplayScaler();
        if (reference != null)
        {
            destination.uiScaleMode = reference.uiScaleMode;
            destination.referenceResolution = reference.referenceResolution;
            destination.screenMatchMode = reference.screenMatchMode;
            destination.matchWidthOrHeight = reference.matchWidthOrHeight;
            destination.referencePixelsPerUnit = reference.referencePixelsPerUnit;
        }
        else
        {
            destination.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            destination.referenceResolution = new Vector2(1920, 1080);
            destination.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            destination.matchWidthOrHeight = 0.5f;
        }
    }

    private void PrepareMenuCanvas()
    {
        menuCanvas = pauseMenu.GetComponent<Canvas>();
        if (menuCanvas == null)
        {
            generatedMenuCanvas = new GameObject("PauseMenu_RuntimeCanvas",
                typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler),
                typeof(GraphicRaycaster));

            menuCanvas = generatedMenuCanvas.GetComponent<Canvas>();
            CopyScaler(generatedMenuCanvas.GetComponent<CanvasScaler>());
            menuCanvas.renderMode = RenderMode.ScreenSpaceOverlay;

            // Existing menu's own local transforms/child anchored positions stay
            // unchanged. The canvas sits at the scene root, not inside Gameplay.
            pauseMenu.transform.SetParent(generatedMenuCanvas.transform, false);
        }
        else
        {
            // Existing root menu Canvas: keep its own scaler/layout.
            if (menuCanvas.GetComponent<GraphicRaycaster>() == null)
                menuCanvas.gameObject.AddComponent<GraphicRaycaster>();
            menuCanvas.renderMode = RenderMode.ScreenSpaceOverlay;
        }

        menuCanvas.overrideSorting = true;
        menuCanvas.sortingOrder = fogSortingOrder + 1;
        viewport = menuCanvas.rootCanvas.GetComponent<RectTransform>();
    }

    private void PrepareItems()
    {
        items.Clear();

        // Slots match the exact six-object order in the user's Hierarchy.
        // Explicit Inspector references have priority, then exact name,
        // then a tolerant name check, then an Image in the expected slot.
        Add("bg1", 0, true, 0f, bg1Image);
        Add("bg1.1", 1, true, 0f, bg11Image, "bg1");
        Add("quit", 2, true, stagger * 2f, quitImage);
        Add("bg2", 3, false, 0f, bg2Image);
        Add("bg2.1", 4, false, 0f, bg21Image, "bg2");
        Add("continue", 5, false, stagger * 2f, continueImage);
    }

    private static string SimplifyName(string value)
    {
        return (value ?? string.Empty).Trim().Replace(" ", "")
            .Replace("_", "").ToLowerInvariant();
    }

    private RectTransform FindImage(string name, int slot, RectTransform assigned)
    {
        if (assigned != null)
        {
            if (!assigned.IsChildOf(pauseMenu.transform))
                Debug.LogWarning("PauseMenuDiagonalSlide: Assigned " + name +
                    " is not under PauseMenu. Check the Hierarchy reference.", assigned);
            return assigned;
        }

        // Direct iteration includes inactive children, unlike default
        // GetComponentsInChildren<T>() which filters inactive descendants.
        for (int i = 0; i < pauseMenu.transform.childCount; i++)
        {
            Transform candidate = pauseMenu.transform.GetChild(i);
            if (candidate.name == name)
                return candidate.GetComponent<RectTransform>();
        }

        // Tolerate accidental spaces, capitalization, or underscores.
        for (int i = 0; i < pauseMenu.transform.childCount; i++)
        {
            Transform candidate = pauseMenu.transform.GetChild(i);
            if (SimplifyName(candidate.name) == SimplifyName(name))
                return candidate.GetComponent<RectTransform>();
        }

        // Last fallback: the displayed six objects are in a known order.
        // Only use the slot if it is actually a UI Image.
        if (slot < pauseMenu.transform.childCount)
        {
            Transform candidate = pauseMenu.transform.GetChild(slot);
            RectTransform r = candidate.GetComponent<RectTransform>();
            if (r != null && candidate.GetComponent<Image>() != null)
            {
                Debug.LogWarning("PauseMenuDiagonalSlide: Expected '" + name +
                    "' but used child " + slot + " named '" + candidate.name + "'.", this);
                return r;
            }
        }
        return null;
    }

    private int GetItemIndex(string name)
    {
        for (int i = 0; i < items.Count; i++)
            if (items[i].rect.name == name) return i;
        return -1;
    }

    private void Add(string childName, int slot, bool fromLeft, float delay,
        RectTransform assigned, string followName = null)
    {
        RectTransform r = FindImage(childName, slot, assigned);
        if (r == null)
        {
            string found = "";
            for (int i = 0; i < pauseMenu.transform.childCount; i++)
            {
                Transform t = pauseMenu.transform.GetChild(i);
                found += (i == 0 ? "" : ", ") + t.name +
                    " (" + (t.GetComponent<RectTransform>() != null ? "UI" : "no RectTransform") + ")";
            }
            Debug.LogWarning("PauseMenuDiagonalSlide: Image '" + childName +
                "' not found. Actual direct children: " + found +
                ". If it is present, drag it into the Optional Image References field.", this);
            return;
        }

        int followIndex = followName == null ? -1 : GetItemIndex(followName);
        if (followIndex >= 0)
        {
            RectTransform leader = items[followIndex].rect;
            r.anchorMin = leader.anchorMin;
            r.anchorMax = leader.anchorMax;
            r.pivot = leader.pivot;
            r.anchoredPosition = leader.anchoredPosition;
            if (matchPairedRotation) r.localRotation = leader.localRotation;
            // Preserve each Image's scale (including UIBreathingScale animation).
        }

        CanvasGroup group = r.GetComponent<CanvasGroup>();
        if (group == null) group = r.gameObject.AddComponent<CanvasGroup>();
        items.Add(new SlideItem
        {
            rect = r,
            group = group,
            target = r.anchoredPosition,
            delay = delay,
            left = fromLeft,
            followIndex = followIndex
        });
    }

    private void PrepareFogCanvas()
    {
        fogObject = new GameObject("PauseMenu_FogOverlay", typeof(RectTransform),
            typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster), typeof(CanvasGroup));

        Canvas fogCanvas = fogObject.GetComponent<Canvas>();
        fogCanvas.renderMode = RenderMode.ScreenSpaceOverlay;
        fogCanvas.overrideSorting = true;
        fogCanvas.sortingOrder = fogSortingOrder;
        CopyScaler(fogObject.GetComponent<CanvasScaler>());
        fogCanvasGroup = fogObject.GetComponent<CanvasGroup>();
        fogCanvasGroup.alpha = 0f;
        fogCanvasGroup.interactable = false;
        fogCanvasGroup.blocksRaycasts = false;

        GameObject tint = new GameObject("FullScreenTint", typeof(RectTransform), typeof(Image));
        tint.transform.SetParent(fogObject.transform, false);
        RectTransform rt = tint.GetComponent<RectTransform>();
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;
        rt.localScale = Vector3.one;
        Image img = tint.GetComponent<Image>();
        img.color = new Color(fogColor.r, fogColor.g, fogColor.b, 1f);
        img.raycastTarget = true; // Prevent clicks reaching Gameplay during pause.
    }

    private void ComputeOffscreenOffsets()
    {
        // Work in the menu's Canvas-local coordinates, then transform the
        // offset back to each Image parent's local coordinates.
        if (viewport == null) viewport = menuCanvas.GetComponent<RectTransform>();
        if (viewport == null) return;

        Rect view = viewport.rect;
        Bounds leftBounds = new Bounds();
        Bounds rightBounds = new Bounds();
        bool hasLeft = false, hasRight = false;

        foreach (SlideItem item in items)
        {
            Bounds bounds = RectTransformUtility.CalculateRelativeRectTransformBounds(
                viewport, item.rect);
            if (item.left)
            {
                if (!hasLeft) { leftBounds = bounds; hasLeft = true; }
                else leftBounds.Encapsulate(bounds);
            }
            else
            {
                if (!hasRight) { rightBounds = bounds; hasRight = true; }
                else rightBounds.Encapsulate(bounds);
            }
        }

        Vector2 leftCanvasOffset = new Vector2(
            Mathf.Min(leftGroupOffset.x, view.xMin - offscreenPadding - leftBounds.max.x),
            Mathf.Min(leftGroupOffset.y, view.yMin - offscreenPadding - leftBounds.max.y));
        Vector2 rightCanvasOffset = new Vector2(
            Mathf.Max(rightGroupOffset.x, view.xMax + offscreenPadding - rightBounds.min.x),
            Mathf.Max(rightGroupOffset.y, view.yMax + offscreenPadding - rightBounds.min.y));

        foreach (SlideItem item in items)
        {
            Vector2 canvasOffset = item.left ? leftCanvasOffset : rightCanvasOffset;
            Vector3 worldOffset = viewport.TransformVector(
                new Vector3(canvasOffset.x, canvasOffset.y, 0f));
            Vector3 localOffset = item.rect.parent.InverseTransformVector(worldOffset);
            item.offscreenOffset = new Vector2(localOffset.x, localOffset.y);
        }
    }

    private void EnableUnscaledTimeOnExistingEffects()
    {
        // Compatible with the previously supplied UIBreathingScale,
        // UIFadePulse and UIRotate scripts' serialized field names.
        foreach (SlideItem item in items)
        {
            foreach (MonoBehaviour component in item.rect.GetComponents<MonoBehaviour>())
            {
                if (component == null) continue;
                string type = component.GetType().Name;
                if (type != "UIBreathingScale" && type != "UIFadePulse" && type != "UIRotate")
                    continue;

                FieldInfo field = component.GetType().GetField("ignoreTimeScale",
                    BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
                if (field != null && field.FieldType == typeof(bool))
                    field.SetValue(component, true);
            }
        }
    }

    private void Update()
    {
        if (!ready) return;
        if (listenForEscape && EscapePressed()) TogglePauseMenu();
        if (!open && progress <= 0f) return;

        float duration = open ? openDuration : closeDuration;
        float goal = open ? 1f : 0f;
        progress = Mathf.MoveTowards(progress, goal,
            Time.unscaledDeltaTime / Mathf.Max(0.05f, duration));
        ApplyState();

        if (!open && progress <= 0f)
        {
            pauseMenu.SetActive(false);
            if (fogObject != null) fogObject.SetActive(false);
            RestoreTimeScale();
        }
    }

    private static bool EscapePressed()
    {
        bool pressed = false;
#if ENABLE_INPUT_SYSTEM
        pressed |= Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame;
#endif
#if ENABLE_LEGACY_INPUT_MANAGER
        pressed |= Input.GetKeyDown(KeyCode.Escape);
#endif
        return pressed;
    }

    public void OpenPauseMenu() { SetMenuOpen(true); }
    public void ClosePauseMenu() { SetMenuOpen(false); }
    public void TogglePauseMenu() { SetMenuOpen(!open); }

    private void SetMenuOpen(bool value)
    {
        if (!ready || value == open) return;
        open = value;
        if (value)
        {
            if (pauseGame && !pausedByThis)
            {
                savedTimeScale = Time.timeScale;
                Time.timeScale = 0f;
                pausedByThis = true;
            }
            if (fogObject != null) fogObject.SetActive(true);
            pauseMenu.SetActive(true);
            ApplyState();
        }
        // For closing, stay active until the reverse animation has finished.
    }

    private void ApplyState()
    {
        for (int i = 0; i < items.Count; i++)
        {
            SlideItem item = items[i];
            if (item.followIndex >= 0)
            {
                SlideItem leader = items[item.followIndex];
                item.rect.anchoredPosition = leader.rect.anchoredPosition;
                item.group.alpha = leader.group.alpha;
            }
            else
            {
                float t = Mathf.Clamp01((progress - item.delay) /
                    Mathf.Max(0.01f, 1f - item.delay));
                float eased = t * t * (3f - 2f * t);
                item.rect.anchoredPosition = Vector2.LerpUnclamped(
                    item.target + item.offscreenOffset, item.target, eased);
                item.group.alpha = eased;
            }

            bool clickable = open && progress >= 0.999f;
            item.group.interactable = clickable;
            item.group.blocksRaycasts = clickable;
        }

        if (fogCanvasGroup != null)
        {
            float smooth = progress * progress * (3f - 2f * progress);
            fogCanvasGroup.alpha = smooth * fogOpacity;
            fogCanvasGroup.blocksRaycasts = progress > 0.001f;
        }
    }

    private void RestoreTimeScale()
    {
        if (!pausedByThis) return;
        Time.timeScale = savedTimeScale;
        pausedByThis = false;
    }

    private void OnDisable()
    {
        RestoreTimeScale();
        if (ready && pauseMenu != null)
        {
            // Avoid leaving the menu or fog stuck if the controller is disabled.
            pauseMenu.SetActive(false);
            if (fogObject != null) fogObject.SetActive(false);
        }
    }

    private void OnDestroy()
    {
        RestoreTimeScale();
        if (fogObject != null) Destroy(fogObject);
        // The generated root Canvas is intentionally owned by this scene;
        // Unity destroys it together with its reparented PauseMenu on scene unload.
    }
}
