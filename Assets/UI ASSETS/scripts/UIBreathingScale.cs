using UnityEngine;

[DisallowMultipleComponent]
[RequireComponent(typeof(RectTransform))]
public class UIBreathingScale : MonoBehaviour
{
    [Header("Breathing Scale")]
    [Min(0.01f)] public float minScale = 1.0f;
    [Min(0.01f)] public float maxScale = 1.1f;

    [Tooltip("Seconds to go from the minimum scale to the maximum scale.")]
    [Min(0.01f)] public float halfCycleDuration = 2.0f;

    [Header("Direction")]
    [Tooltip("Off: grow first. On: shrink first.")]
    public bool startShrinking = false;

    [Tooltip("Keep animating while Time.timeScale is 0.")]
    public bool ignoreTimeScale = false;

    private RectTransform rectTransform;
    private Vector3 originalScale;
    private float elapsed;

    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        originalScale = rectTransform.localScale;
    }

    private void OnEnable()
    {
        elapsed = 0f;
    }

    private void Update()
    {
        elapsed += ignoreTimeScale ? Time.unscaledDeltaTime : Time.deltaTime;

        // Smooth 0 -> 1 -> 0 cycle, without abrupt changes at the ends.
        float phase = elapsed * Mathf.PI / Mathf.Max(0.01f, halfCycleDuration);
        float blend = (1f - Mathf.Cos(phase)) * 0.5f;
        if (startShrinking)
            blend = 1f - blend;

        float scale = Mathf.Lerp(minScale, maxScale, blend);
        rectTransform.localScale = originalScale * scale;
    }

    private void OnValidate()
    {
        minScale = Mathf.Max(0.01f, minScale);
        maxScale = Mathf.Max(minScale, maxScale);
        halfCycleDuration = Mathf.Max(0.01f, halfCycleDuration);
    }
}
