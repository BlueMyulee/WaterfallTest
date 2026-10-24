// Some of the code here contains AI cuz i had NO idea wtf i was doing

using UnityEngine;

public class Damage : MonoBehaviour
{
    [Header("Base Damage")]
    [SerializeField] private int[] baseDamageOptions = { 10, 25, 50 };
    [Tooltip("Which entry of the array is used when 'Randomize Base Damage' is off.")]
    [SerializeField] private int selectedIndex = 0;
    [Tooltip("Pick a random base damage (10/25/50) on every hit.")]
    [SerializeField] private bool randomizeBaseDamage = false;

    [Header("Critical Hits")]
    [Range(0f, 1f)]
    [SerializeField] private float critChance = 0.2f;
    [SerializeField] private int minCritRoll = 1;
    [SerializeField] private int maxCritRoll = 5;

    [Header("Debug")]
    [SerializeField] private bool enableDebug = true;
    [Tooltip("Target for the debug keys.")]
    [SerializeField] private Health debugTarget;
    [SerializeField] private int debugHealAmount = 25;
    [SerializeField] private KeyCode attackKey = KeyCode.Space;
    [SerializeField] private KeyCode healKey = KeyCode.H;
    [SerializeField] private KeyCode resetKey = KeyCode.R;

    // A roll of 1 to 5 gives a critical multiplier of 1.1 to 1.5.
    public void Attack(Health target)
        {
            if (target == null || target.IsDead) return;
    
            int baseDamage = GetBaseDamage();
            bool isCrit = Random.value < critChance;
            int finalDamage = baseDamage;
    
            if (isCrit)
            {
                int critRoll = Random.Range(minCritRoll, maxCritRoll + 1); // max is exclusive for ints
                float multiplier = 1f + critRoll / 10f;                    // roll 4 -> 1.4
                finalDamage = Mathf.RoundToInt(baseDamage * multiplier);
    
                Debug.Log($"[Damage] CRIT! {baseDamage} x {multiplier:0.0} = {finalDamage} -> {target.name}");
            }
            else
            {
                Debug.Log($"[Damage] {finalDamage} -> {target.name}");
            }
    
            target.TakeDamage(finalDamage, isCrit);
        }

    private int GetBaseDamage()
    {
        if (baseDamageOptions == null || baseDamageOptions.Length == 0)
            return 10;

        if (randomizeBaseDamage)
            return baseDamageOptions[Random.Range(0, baseDamageOptions.Length)];

        return baseDamageOptions[Mathf.Clamp(selectedIndex, 0, baseDamageOptions.Length - 1)];
    }

    public void SetBaseDamageIndex(int index)
    {
        selectedIndex = Mathf.Clamp(index, 0, baseDamageOptions.Length - 1);
        Debug.Log($"[Damage] Base damage set to {baseDamageOptions[selectedIndex]}");
    }

    private void Update()
    {
        if (!enableDebug || debugTarget == null)
            return;

        if (Input.GetKeyDown(attackKey))
            Attack(debugTarget);
        if (Input.GetKeyDown(healKey))
            DebugHeal();
        if (Input.GetKeyDown(resetKey))
            DebugResetHealth();

        if (Input.GetKeyDown(KeyCode.Alpha1))
            SetBaseDamageIndex(0);
        if (Input.GetKeyDown(KeyCode.Alpha2))
            SetBaseDamageIndex(1);
        if (Input.GetKeyDown(KeyCode.Alpha3))
            SetBaseDamageIndex(2);
    }

    [ContextMenu("Debug/Heal")]
    public void DebugHeal()
    {
        if (debugTarget == null)
            return;
        debugTarget.Heal(debugHealAmount);
        Debug.Log($"[Debug] Healed {debugTarget.name} by {debugHealAmount} ({debugTarget.CurrentHealth}/{debugTarget.MaxHealth})");
    }

    [ContextMenu("Debug/Reset Health")]
    public void DebugResetHealth()
    {
        if (debugTarget == null)
            return;
        debugTarget.ResetHealth();
        Debug.Log($"[Debug] Reset {debugTarget.name} to {debugTarget.MaxHealth}");
    }
}
