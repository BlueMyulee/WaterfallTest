// This part is also contains AI assisted code

using UnityEngine;

[RequireComponent(typeof(Health))]
public class DamageNumberSpawner : MonoBehaviour
{
    [SerializeField] private FloatingDamage floatingTextPrefab;
    [SerializeField] private Vector3 spawnOffset = new Vector3(0f, 2f, 0f);
    [SerializeField] private float randomXOffset = 0.4f;

    [Header("Look")]
    [SerializeField] private Color normalColor = Color.white;
    [SerializeField] private Color critColor = Color.red;
    [SerializeField] private float normalFontSize = 5f;
    [SerializeField] private float critFontSize = 8f;

    private Health health;

    private void Awake()
    {
        health = GetComponent<Health>();
    }

    private void OnEnable()
    {
        health.OnDamaged += SpawnNumber;
    }

    private void OnDisable()
    {
        health.OnDamaged -= SpawnNumber;
    }

    private void SpawnNumber(int amount, bool isCrit)
    {
        if (floatingTextPrefab == null)
            return;

        Vector3 position = transform.position + spawnOffset;
        position.x += Random.Range(-randomXOffset, randomXOffset);

        FloatingDamage number = Instantiate(floatingTextPrefab, position, Quaternion.identity);
        Color color = normalColor;
        float size = normalFontSize;

        if (isCrit)
        {
            color = critColor;
            size = critFontSize;
        }

        number.Setup(amount, isCrit, color, size);
    }
}
