using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Health : MonoBehaviour
{
    public Image imagur;
    public TextMeshProUGUI texte;
    [SerializeField] private int defaultMaxHealth = 100;

    [Header("Death")]
    [SerializeField] private bool destroyOnDeath = true;
    [SerializeField] private float destroyDelay = 0f;

    public int CurrentHealth = 100;
    public int MaxHealth = 100;
    //public bool IsDead => CurrentHealth <= 0;

    public event Action<int, bool> OnDamaged;
    public event Action<int> OnHealed;
    public event Action<int, int> OnHealthChanged;
    public event Action OnDeath;


    private void Update()
    {
        imagur.fillAmount = CurrentHealth * 0.01f;
        texte.SetText($"{CurrentHealth}/{MaxHealth}");
    }

    private void Start()
    {
        OnHealthChanged?.Invoke(CurrentHealth, MaxHealth);
    }

    public void ResetHealth(float multiplier)
    {
        MaxHealth = (int)(defaultMaxHealth * multiplier);
        CurrentHealth = MaxHealth;
    }

    public void TakeDamage(int amount, bool isCrit = false)
    {
        if (amount <= 0)
            return;

        CurrentHealth = Mathf.Max(CurrentHealth - amount, 0);

        OnDamaged?.Invoke(amount, isCrit);
        OnHealthChanged?.Invoke(CurrentHealth, MaxHealth);

        if (CurrentHealth <= 0)
            Die();
    }

    public void Heal(int amount)
    {
        if (amount <= 0)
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


    public void Die()
    {
        OnDeath?.Invoke();
        Debug.Log($"[Health] {name} ({tag}) died.");

        if (destroyOnDeath)
            Destroy(gameObject, destroyDelay);
    }
}
