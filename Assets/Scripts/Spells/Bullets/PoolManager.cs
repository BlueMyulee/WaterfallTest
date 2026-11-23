using UnityEngine;

// AUTHOR: SATURN25
//Singleton that manages every Pool child in the inspector
public class PoolManager : MonoBehaviour
{

    public static PoolManager instance; //Singleton
    [SerializeField] private GameObject bulletPoolParent, enemyPoolParent;
    Pool[] bulletPools; //List of bullet pools
    Pool[] enemyPools; //List of emeny pools

    void Awake()
    {
        instance = this;
        bulletPools = bulletPoolParent.GetComponentsInChildren<Pool>();
        enemyPools = enemyPoolParent.GetComponentsInChildren<Pool>();
    }

    //Returns the bullet pool that corresponds to the given type
    public Pool GetPool(BulletType poolType)
    {
        for (int i = 0; i < bulletPools.Length; i++)
        {
            if (bulletPools[i].poolableType == ((int)poolType)) return bulletPools[i];
        }

        Debug.LogError("Unable to find BulletPool of type: " + poolType.ToString());
        return null;
    }

    public Pool GetPool(EnemyType poolType)
    {
        for (int i = 0; i < enemyPools.Length; i++)
        {
            if (enemyPools[i].poolableType == ((int)poolType)) return enemyPools[i];
        }

        Debug.LogError("Unable to find EnemyPool of type: " + poolType.ToString());
        return null;
    }
}
