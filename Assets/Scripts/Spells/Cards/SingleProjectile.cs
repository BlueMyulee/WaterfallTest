using UnityEngine;

[CreateAssetMenu(fileName = "SingleProjectile", menuName = "Scriptable Objects/Cards/SingleProjectile")]

//AUTHOR: Saturn25
//This Card fires a single projectile in the direction the player is facing.
public class SingleProjectile : Card
{
    [Header("Projectile Stats")]
    [SerializeField] private protected BulletType bulletType;
    [SerializeField] private protected float damage = 5;
    [SerializeField] private protected float projectileSpeed = 11;
    
    //PlayCard() override
    public override void PlayCard()
    {
        base.PlayCard();
        Pool pool = PoolManager.instance.GetPool(bulletType); //Get Bullet Pool
        Bullet bul = (Bullet)pool.RequestObject(); //Get Bullet
        if (bul == null) return; //Verify Bullet
        bul.SetStats(damage, projectileSpeed); // Set Bullet Values
        bul.Fire(PlayerScript.instance.transform.position, PlayerScript.instance.facing); //Fire Bullet from player
    }
}
