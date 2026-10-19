using UnityEngine;

enum SpreadType
{
    Even, Random
}

[CreateAssetMenu(fileName = "MultiProjectile", menuName = "Scriptable Objects/MultiProjectile")]

public class MultiProjectile : SingleProjectile
{
    [SerializeField] private SpreadType spread;
    [Range(0, 15)][SerializeField] private int minCount;
    [Range(0, 15)][SerializeField] private int maxCount;
    [SerializeField] private float spreadDegrees;

    public override void PlayCard()
    {
        if (spread == SpreadType.Even)
        {
            FireEven();
        }
        else  base.PlayCard();


    }

    private void FireEven()
    {

        BulletPool pool = BulletPoollManager.instance.GetPool(bulletType); //Get Bullet Pool

        Vector3 middle = PlayerScript.instance.facing;
        float midAngle = Mathf.Atan2(middle.z, middle.x);
        float boundAngle1 =  (midAngle - (Mathf.Deg2Rad * spreadDegrees / 2));
        float boundAngle2 =  (midAngle + (Mathf.Deg2Rad * spreadDegrees / 2));
        Vector3 spreadBound1 = new Vector3(Mathf.Cos(boundAngle1), 0.0f, Mathf.Sin(boundAngle1));
        Vector3 spreadBound2 = new Vector3(Mathf.Cos(boundAngle2), 0.0f, Mathf.Sin(boundAngle2));
        int bulCount = (int)Random.Range(minCount, maxCount+0.999f);

        for (int i = 0; i < bulCount; i++)
        {
            Bullet bul = pool.RequestBullet(); //Get Bullet
            if (bul == null) return; //Verify Bullet
            bul.transform.right = PlayerScript.instance.facing;
            bul.SetStats(damage, projectileSpeed); // Set Bullet Values
            bul.Fire(PlayerScript.instance.transform.position, Vector3.Slerp(spreadBound1, spreadBound2, (i + 0.5f)/bulCount)); 
        }
    }
}
