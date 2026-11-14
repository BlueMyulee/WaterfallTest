using UnityEngine;

public class Health : MonoBehaviour
{
    [SerializeField] private float maxHealth = 100f;
    public float currentHealth;

    private void Awake()
    {
        currentHealth = maxHealth;
    }

    public void TakeDamage(float damage, GameObject damageSource = null)
    {
        if (currentHealth <= 0 || damage <= 0) { return; }

        // Player wont take dmg from its own spells
        if (CompareTag("Player") && damageSource != null)
        {
            if (damageSource.CompareTag("Player")) { return; }
        }

        currentHealth = Mathf.Max(currentHealth - damage, 0);

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    public void Die()
    {
        Destroy(gameObject);
    }
}