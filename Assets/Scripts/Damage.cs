using UnityEngine;

public class Damage : MonoBehaviour
{
    [Header("Base Damage")]
    [SerializeField] private int[] baseDamageOptions = { 10, 25, 50 };
    [SerializeField] private int selectedIndex = 0;
    [SerializeField] private bool randomizeBaseDamage = false;

    [Header("Critical Hits")]
    [Range(0f, 1f)]
    [SerializeField] private float critChance = 0.2f;
    [SerializeField] private int minCritRoll = 1;
    [SerializeField] private int maxCritRoll = 5;

    // A crit roll of 1 to 5 gives a multiplier of 1.1 to 1.5.
    public void Attack(Health target)
    {
        if (target.IsDead) return;

        int damage = GetBaseDamage();
        bool isCrit = Random.value < critChance;

        if (isCrit)
        {
            int critRoll = Random.Range(minCritRoll, maxCritRoll + 1);
            damage = Mathf.RoundToInt(damage * (1f + critRoll / 10f));
        }

        Debug.Log($"[Damage] {(isCrit ? "CRIT! " : "")}{damage} -> {target.name}");
        target.TakeDamage(damage, isCrit);
    }

    private int GetBaseDamage()
    {
        int index = randomizeBaseDamage ? Random.Range(0, baseDamageOptions.Length) : selectedIndex;
        return baseDamageOptions[index];
    }

    public void SetBaseDamageIndex(int index)
    {
        selectedIndex = index;
    }
}