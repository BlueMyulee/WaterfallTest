using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class Health : MonoBehaviour
{
    [Serializable]
    public class TagHealth
    {
        public string tag;
        public int maxHealth;
    }

    [Header("Health per Tag")]
    [SerializeField]
    private List<TagHealth> healthByTag = new List<TagHealth>
    {
        new TagHealth { tag = "Player", maxHealth = 100 },
        new TagHealth { tag = "Enemy1", maxHealth = 50 },
        new TagHealth { tag = "Enemy2", maxHealth = 100 },
        new TagHealth { tag = "Enemy3", maxHealth = 200 },
    };

    [SerializeField] private int defaultMaxHealth = 100;

    [Header("Death")]
    [SerializeField] private bool destroyOnDeath = true;
    [SerializeField] private float destroyDelay = 0f;

    public int CurrentHealth { get; private set; }
    public int MaxHealth { get; private set; }
    public bool IsDead => CurrentHealth <= 0;

    public event Action<int, bool> OnDamaged;
    public event Action<int> OnHealed;
    public event Action<int, int> OnHealthChanged;
    public event Action OnDeath;

    private void Awake()
    {
        MaxHealth = GetHealth(gameObject.tag);
        CurrentHealth = MaxHealth;
    }

    private void Start()
    {
        OnHealthChanged?.Invoke(CurrentHealth, MaxHealth);
    }

    private int GetHealth(string objectTag)
    {
        foreach (TagHealth entry in healthByTag)
        {
            if (entry.tag == objectTag)
                return entry.maxHealth;
        }

        Debug.LogWarning($"[Health] No health set for tag '{objectTag}' on {name}. Using default ({defaultMaxHealth}).", this);
        return defaultMaxHealth;
    }

    public void TakeDamage(int amount, bool isCrit = false)
    {
        if (IsDead || amount <= 0)
            return;

        CurrentHealth = Mathf.Max(CurrentHealth - amount, 0);

        OnDamaged?.Invoke(amount, isCrit);
        OnHealthChanged?.Invoke(CurrentHealth, MaxHealth);

        if (IsDead)
            Die();
    }

    public void Heal(int amount)
    {
        if (IsDead || amount <= 0)
            return;

        int oldHealth = CurrentHealth;
        CurrentHealth = Mathf.Min(CurrentHealth + amount, MaxHealth);
        int healed = CurrentHealth - oldHealth;

        if (healed > 0)
        {
            OnHealed?.Invoke(healed);
            OnHealthChanged?.Invoke(CurrentHealth, MaxHealth);
        }
    }

    public void ResetHealth()
    {
        CurrentHealth = MaxHealth;
        OnHealthChanged?.Invoke(CurrentHealth, MaxHealth);
    }

    public void Die()
    {
        OnDeath?.Invoke();
        Debug.Log($"[Health] {name} ({tag}) died.");

        if (destroyOnDeath)
            Destroy(gameObject, destroyDelay);

        GameObject.FindWithTag("Scora").GetComponent<TextMeshProUGUI>().SetText($"{Convert.ToInt32(GameObject.FindWithTag("Scora").GetComponent<TextMeshProUGUI>().text) + 100}");
    }
}
