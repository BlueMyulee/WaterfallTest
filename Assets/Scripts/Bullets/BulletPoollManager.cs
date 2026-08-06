using UnityEngine;

// AUTHOR: SATURN25
//Singleton that manages every BulletPool child in the inspector
public class BulletPoollManager : MonoBehaviour
{

    public static BulletPoollManager instance; //Singleton
    BulletPool[] pools; //List of bullet pools

    void Awake()
    {
        instance = this;
        pools = GetComponentsInChildren<BulletPool>();
    }

    //Returns the bullet pool that corresponds to the given type
    public BulletPool GetPool(BulletType poolType)
    {
        for (int i = 0; i < pools.Length; i++)
        {
            if (pools[i].bulletType == poolType) return pools[i];
        }

        Debug.LogError("Unable to find BulletPool of type: " + poolType.ToString());
        return null;
    }
}
