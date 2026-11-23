using Unity.VisualScripting;
using UnityEngine;

//AUTHOR: Saturn25
//Pool script, to be put on a gameobject that is a child of the PoolManager script
public class Pool : MonoBehaviour
{
    [SerializeField] private int capacity; //Serialized number of objects to pool
    [SerializeField] private GameObject poolablePrefab; //Poolable object prefab
    private GameObject[] poolables; //list of instantiated bullets
    public int poolableType { private set;  get; } //the type of object this pool holds

    
    void Awake()
    {
        
        IPoolable poolable = poolablePrefab.GetComponent<IPoolable>();

        //Assign bullet type
        if (poolable == null) { Debug.LogError("Serialized poolable prefab is invalid"); return; }
        poolableType = poolable.GetTypeIndex();
        //transform.SetSiblingIndex(poolableType);
        poolables = new GameObject[capacity];

        //Fill pool
        poolables = new GameObject[capacity];
        for (int i = 0; i < capacity; i++)
        {
            poolables[i] = Instantiate(poolablePrefab, transform);
            poolables[i].SetActive(false);
        }
    }


    //Returns a bullet for a different script to edit and fire
    public IPoolable RequestObject()
    {
        int loops = 0;
        int index = 0;
    
        //this isnt a for loop for a reason that I will implemetnt later
        while (loops <= capacity)
        {
            if (!poolables[index].activeInHierarchy)
            {
                poolables[index].SetActive(true);
                return poolables[index].GetComponent<IPoolable>();
            }
            index++;
            loops++;
            if (index >= capacity) index = 0;
        }  
        

        Debug.LogWarning(gameObject.name + " ran out of objects!"); //Log warning if pool is empty
        return null;
        
    }

}
