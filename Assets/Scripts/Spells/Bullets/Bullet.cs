using UnityEngine;

[RequireComponent(typeof(Collider))]
public abstract class Bullet : MonoBehaviour
{
    [SerializeField] private protected float lifeTime;
    private protected float damage, projSpeed;

    private Collider hurtbox;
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

    private protected void Despawn()
    {
        age = 0;
        gameObject.SetActive(false);
        transform.rotation = Quaternion.identity;
    }

    public virtual void Fire(Vector3 startPos, Vector3 direction)
    {

    }
}
