
using System;
using System.Collections.Generic;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [Header("Enemy Settings")]
    [SerializeField] private EnemyWave[] waves;
    [SerializeField] private float spawnRadius = 10f;

    [SerializeField] private float EnemyY = 0f;
    [SerializeField] private int MaxEnemy = 10;

    [SerializeField] private LayerMask groundLayer;

    private Pool[] pools;
    
    
    private float timer;
    private void Awake()
    {
        pools = new Pool[Enum.GetNames(typeof(EnemyType)).Length];
    }

    private void Start()
    {
        InvokeRepeating("SpawnEnemyGroup", 1, 3);
    }
    private void Update()
    {
    }

    private void SpawnEnemyGroup()
    {
        EnemyWave.EnemyGroup group = waves[0].groups[0];
        Vector2 randomPoint = new Vector2(UnityEngine.Random.value, UnityEngine.Random.value).normalized;
        float groupAngle = Vector2.Angle(Vector2.up, randomPoint);
        Vector2 finalPoint = randomPoint  * spawnRadius;

        Vector3 spawnPosition = PlayerScript.instance.transform.position + new Vector3(finalPoint.x, 0f, finalPoint.y);
        for (int i = 0; i < group.spawns.Length; i++)
        {
            Vector3 newEnemySpawn = group.spawns[i].localPositionToSpawn;
            float localAngle = Vector3.Angle(Vector3.forward, newEnemySpawn);
            float finalAngle = localAngle + groupAngle;
            newEnemySpawn = spawnPosition + new Vector3(newEnemySpawn.x * Mathf.Cos(groupAngle), 0f, newEnemySpawn.z * Mathf.Sin(groupAngle))  ;

            if (Physics.Raycast(newEnemySpawn + Vector3.up * 50f, Vector3.down, out RaycastHit hit, 100f, groundLayer))
            {
                spawnPosition = new Vector3(hit.point.x, hit.point.y+1, hit.point.z);
                SpawnEnemy(group.spawns[i].enemy, spawnPosition);
            }
        }
        


    }

    private void SpawnEnemy(EnemyType enemyType, Vector3 pos)
    {
        int poolIndex = (int)enemyType;
        if (PoolManager.instance == null){return;}
        if (pools[poolIndex] == null){pools[poolIndex] = PoolManager.instance.GetPool(enemyType);}
        if (pools[poolIndex] == null){return;}
        Enemy newEnemy = pools[poolIndex].RequestObject() as Enemy;
        if (newEnemy == null) return;
        newEnemy.transform.position = pos;
        newEnemy.Spawn();
    }

}
