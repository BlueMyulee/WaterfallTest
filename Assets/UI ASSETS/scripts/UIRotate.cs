
using UnityEngine;

[RequireComponent(typeof(RectTransform))]
public class UIRotate : MonoBehaviour
{
    [Header("Rotation Settings")]
    [SerializeField] private float rotationSpeed = 30f;

    [SerializeField] private bool clockwise = true;

    [SerializeField] private bool ignoreTimeScale = false;

    private RectTransform rectTransform;

    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
    }

    private void Update()
    {
        float deltaTime = ignoreTimeScale
            ? Time.unscaledDeltaTime
            : Time.deltaTime;

        float direction = clockwise ? -1f : 1f;

        rectTransform.Rotate(
            0f,
            0f,
            direction * rotationSpeed * deltaTime,
            Space.Self
        );
    }
}
