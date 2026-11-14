using UnityEngine;
using UnityEngine.UI;

[DisallowMultipleComponent]
[RequireComponent(typeof(Image))]
public class UIFadePulse : MonoBehaviour
{
    [Header("Opacity Range")]
    [Range(0f, 1f)] [SerializeField] private float minAlpha = 0.2f;
    [Range(0f, 1f)] [SerializeField] private float maxAlpha = 1f;

    [Header("Animation")]
    [Min(0.05f)] [SerializeField] private float halfCycleDuration = 2f;
    [SerializeField] private bool startTransparent = false;
    [SerializeField] private bool ignoreTimeScale = false;

    private Image targetImage;
    private float elapsedTime;

    private void Awake()
    {
        targetImage = GetComponent<Image>();
    }

    private void OnEnable()
    {
        if (targetImage == null)
            targetImage = GetComponent<Image>();

        elapsedTime = 0f;
        SetAlpha(startTransparent ? Mathf.Min(minAlpha, maxAlpha)
                                  : Mathf.Max(minAlpha, maxAlpha));
    }

    private void Update()
    {
        float dt = ignoreTimeScale ? Time.unscaledDeltaTime : Time.deltaTime;
        elapsedTime += dt;

        float duration = Mathf.Max(halfCycleDuration, 0.05f);
        float t = Mathf.PingPong(elapsedTime / duration, 1f);
        t = t * t * (3f - 2f * t); // Smooth ease-in/ease-out

        float low = Mathf.Min(minAlpha, maxAlpha);
        float high = Mathf.Max(minAlpha, maxAlpha);
        float alpha = startTransparent
            ? Mathf.Lerp(low, high, t)
            : Mathf.Lerp(high, low, t);

        SetAlpha(alpha);
    }

    private void SetAlpha(float alpha)
    {
        Color color = targetImage.color;
        color.a = alpha;
        targetImage.color = color;
    }
}
