using UnityEngine;

public class AOESpell : MonoBehaviour
{

    [SerializeField] private protected float lifeTime;

    [Tooltip("Whether effects of the AOE should be repeated multiple times to affected targets")]
    [SerializeField] private protected bool lingeringEffects;
    [SerializeField] private protected float lingerInterval;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
