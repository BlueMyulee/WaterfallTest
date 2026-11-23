using System;
using UnityEngine;


[CreateAssetMenu(fileName = "EnemyWave", menuName = "Scriptable Objects/EnemyWave")]
public class EnemyWave : ScriptableObject
{
    public EnemyGroup[] groups;
    public float spawnInterval;

    [Serializable]
    public struct EnemyGroup
    {
        public EnemySpawn[] spawns;

        [Serializable]
        public struct EnemySpawn
        {
            public EnemyType enemy;
            public Vector3 localPositionToSpawn;
        }
    }
}
