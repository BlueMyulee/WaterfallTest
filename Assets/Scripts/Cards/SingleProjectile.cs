using UnityEngine;

[CreateAssetMenu(fileName = "SingleProjectile", menuName = "Scriptable Objects/SingleProjectile")]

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
        BulletPool pool = BulletPoollManager.instance.GetPool(bulletType); //Get Bullet Pool
        Bullet bul = pool.RequestBullet(); //Get Bullet
        if (bul == null) return; //Verify Bullet
        bul.transform.right = PlayerScript.instance.facing;
        bul.SetStats(damage, projectileSpeed); // Set Bullet Values
        bul.Fire(PlayerScript.instance.transform.position, PlayerScript.instance.facing); //Fire Bullet from player
    }
}
