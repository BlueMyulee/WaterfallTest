using Unity.VisualScripting;
using UnityEngine;

//AUTHOR: Saturn25
//Bullet pool script, to be put on a gameobject that is a child of the BulletPoolManager script
public class BulletPool : MonoBehaviour
{
    [SerializeField] private int capacity; //Serialized number of bullets to pool
    [SerializeField] private GameObject bulletPrefab; //Bullet prefab
    private GameObject[] bullets; //list of instantiated bullets
    public BulletType bulletType { private set;  get; } //the type of bullets this pool holds

    
    void Awake()
    {
        
        Bullet b = bulletPrefab.GetComponent<Bullet>();

        //Assign bullet type
        if (b == null) { Debug.LogError("Serialized bullet prefab is invalid"); return; }
        bulletType = b.bulletType;


        //Fill pool
        bullets = new GameObject[capacity];
        for (int i = 0; i < capacity; i++)
        {
            bullets[i] = Instantiate(bulletPrefab, transform);
            bullets[i].SetActive(false);
        }
    }


    //Returns a bullet for a different script to edit and fire
    public Bullet RequestBullet()
    {
        int loops = 0;
        int index = 0;

        //this isnt a for loop for a reason that I will implemetnt later
        while (loops <= capacity)
        {
            if (!bullets[index].activeInHierarchy)
            {
                bullets[index].SetActive(true);
                return bullets[index].GetComponent<Bullet>();
            }
            index++;
            loops++;
            if (index >= capacity) index = 0;
        }  
        

        Debug.LogWarning(gameObject.name + " ran out of bullets!"); //Log warning if pool is empty
        return null;
        
    }

}
