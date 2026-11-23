using UnityEngine;
[RequireComponent(typeof(Health))]

[RequireComponent(typeof(Rigidbody))]
public abstract class Enemy : MonoBehaviour, IPoolable
{
    [SerializeField] private EnemyType enemyType;
    [SerializeField] private protected float moveSpeed = 3f;
    private protected Health health;

    private protected Rigidbody rb;
    void Awake()
    {
        health = GetComponent<Health>();
        rb = GetComponent<Rigidbody>();
        health.OnDeath += Despawn;
    }
    public virtual void Despawn()
    {
        gameObject.SetActive(false);
    }

    public int GetTypeIndex()
    {
        return (int)enemyType;
    }

    public virtual void Spawn()
    {
        health.Heal(health.MaxHealth - health.CurrentHealth);
        gameObject.SetActive(true);
    }

}
