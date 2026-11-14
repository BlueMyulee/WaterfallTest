using UnityEngine;
using UnityEngine.EventSystems;

/// <summary>
/// Attach to any UI Image with Raycast Target enabled.
/// Smoothly enlarges on pointer enter and returns to original scale on exit.
/// Uses unscaled time so it also works on paused menus.
/// </summary>
[RequireComponent(typeof(RectTransform))]
public class UIHoverScale : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [Header("Hover Animation")]
    [Min(1f)] [SerializeField] private float hoverMultiplier = 1.12f;
    [Min(0.01f)] [SerializeField] private float animationDuration = 0.16f;

    private RectTransform rect;
    private Vector3 normalScale;
    private Vector3 fromScale;
    private Vector3 toScale;
    private float elapsed;
    private bool animating;

    private void Awake()
    {
        rect = GetComponent<RectTransform>();
        normalScale = rect.localScale;
        fromScale = toScale = normalScale;
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        AnimateTo(normalScale * hoverMultiplier);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        AnimateTo(normalScale);
    }

    private void AnimateTo(Vector3 target)
    {
        fromScale = rect.localScale;
        toScale = target;
        elapsed = 0f;
        animating = true;
    }

    private void Update()
    {
        if (!animating) return;

        elapsed += Time.unscaledDeltaTime;
        float t = Mathf.Clamp01(elapsed / animationDuration);
        t = t * t * (3f - 2f * t); // Smoothstep easing
        rect.localScale = Vector3.LerpUnclamped(fromScale, toScale, t);
        if (elapsed >= animationDuration)
        {
            rect.localScale = toScale;
            animating = false;
        }
    }

    private void OnDisable()
    {
        if (rect != null)
            rect.localScale = normalScale;
        animating = false;
    }
}
