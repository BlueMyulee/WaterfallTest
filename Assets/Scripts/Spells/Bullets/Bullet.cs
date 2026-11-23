using UnityEngine;

[RequireComponent(typeof(Collider))]
public abstract class Bullet : MonoBehaviour, IPoolable
{
    [SerializeField] private protected float lifeTime;
    private protected float damage, projSpeed;
    private protected int pierce;

    private protected Collider hurtbox;
    private protected float age;
    public BulletType bulletType;

    void Awake()
    {
        hurtbox = GetComponent<Collider>();
    }
    public void SetStats(float damage, float projSpeed)
    {
        this.damage = damage;
        this.projSpeed = projSpeed;
        
    }

    private protected virtual void Despawn()
    {
        age = 0;
        gameObject.SetActive(false);
        transform.rotation = Quaternion.identity;
        hurtbox.enabled = false;
    }

    public virtual void Fire(Vector3 startPos, Vector3 direction)
    {

    }

    private protected virtual void HitEffects(Health opponentHealth)
    {
        opponentHealth.TakeDamage((int)damage);
    }

    private void OnTriggerEnter(Collider other)
    {
        Health targetHealth = other.GetComponent<Health>();
        if (targetHealth == null) return;
        HitEffects(targetHealth);
    }

    public void Spawn()
    {
        throw new System.NotImplementedException();
    }

    void IPoolable.Despawn()
    {
        Despawn();
    }

    public int GetTypeIndex()
    {
        return (int)bulletType;
    }
}
