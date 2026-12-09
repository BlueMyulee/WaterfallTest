using System;
using UnityEngine;


[CreateAssetMenu(fileName = "EnemyGroup", menuName = "Scriptable Objects/Enemy")]
public class EnemyGroup : ScriptableObject
{
    public int cost;
    public EnemySpawn[] spawns;



    [Serializable]
    public struct EnemySpawn
    {
       public EnemyType enemy;
       public Vector3 localPositionToSpawn;
    }
    
}
