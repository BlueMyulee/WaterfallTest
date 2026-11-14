using TMPro;
using UnityEngine;

public class FloatingDamage : MonoBehaviour
{
    [SerializeField] private TMP_Text text;
    [SerializeField] private float lifetime = 1f;
    [SerializeField] private float riseSpeed = 1.5f;

    private float timer;
    private Color startColor;
    private Camera viewCamera;

    private void Awake()
    {
        if (text == null)
            text = GetComponentInChildren<TMP_Text>();
        viewCamera = Camera.main;
    }

    public void Setup(int amount, bool isCrit, Color color, float fontSize)
    {
        if (text == null)
            text = GetComponentInChildren<TMP_Text>();

        text.text = isCrit ? $"{amount}!" : amount.ToString();
        text.color = color;
        text.fontSize = fontSize;
        startColor = color;
    }

    private void Update()
    {
        timer += Time.deltaTime;

        transform.position += Vector3.up * (riseSpeed * Time.deltaTime);

        if (viewCamera != null)
            transform.rotation = viewCamera.transform.rotation;

        Fade();

        if (timer >= lifetime)
            Destroy(gameObject);
    }

    // Start fading halfway through the popup's lifetime.
    private void Fade()
    {
        float halfLife = lifetime / 2f;
        float fade = Mathf.Clamp01((timer - halfLife) / halfLife);
        Color color = startColor;
        color.a = 1f - fade;
        text.color = color;
    }
}
