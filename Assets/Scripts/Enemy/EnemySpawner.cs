
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [Header("Enemy Settings")]
    [SerializeField] private EnemyGroup[] groups;
    private EnemyGroup[] zeroCost, oneCost, twoCost, threeCost; 
    [SerializeField] private float spawnRadius = 10f;

    [SerializeField] private float EnemyY = 0f;
    [SerializeField] private int MaxEnemy = 10;

    [SerializeField] private LayerMask groundLayer;

    private Pool[] pools;

    [SerializeField] private float enrageTime;
    [SerializeField] private float enrageHealthMultiplier;

    [SerializeField] private float minSpawnInterval, maxSpawnInterval;

    [SerializeField] private float costGainPerSecond;

    private float costCurrency;
    private float multiplier;
    private void Awake()
    {
        pools = new Pool[Enum.GetNames(typeof(EnemyType)).Length];
    }

    private void Start()
    {
        StartCoroutine(DelaySpawnGroup(zeroCost[0], 1));
    }

    IEnumerator DelaySpawnGroup(EnemyGroup toSpawn, float delayTime)
    {
        yield return new WaitForSeconds(delayTime);
        SpawnEnemyGroup(toSpawn);
    }

    private void SpawnEnemyGroup(EnemyGroup toSpawn)
    {
      
        Vector2 randomPoint = new Vector2(UnityEngine.Random.value, UnityEngine.Random.value).normalized;
        float groupAngle = Vector2.Angle(Vector2.up, randomPoint);
        Vector2 finalPoint = randomPoint  * spawnRadius;

        Vector3 spawnPosition = PlayerScript.instance.transform.position + new Vector3(finalPoint.x, 0f, finalPoint.y);
        for (int i = 0; i < toSpawn.spawns.Length; i++)
        {
            Vector3 newEnemySpawn = toSpawn.spawns[i].localPositionToSpawn;
            float localAngle = Vector3.Angle(Vector3.forward, newEnemySpawn);
            float finalAngle = localAngle + groupAngle;
            newEnemySpawn = spawnPosition + new Vector3(newEnemySpawn.x * Mathf.Cos(groupAngle), 0f, newEnemySpawn.z * Mathf.Sin(groupAngle))  ;

            if (Physics.Raycast(newEnemySpawn + Vector3.up * 50f, Vector3.down, out RaycastHit hit, 100f, groundLayer))
            {
                spawnPosition = new Vector3(hit.point.x, hit.point.y+1, hit.point.z);
                SpawnEnemy(toSpawn.spawns[i].enemy, spawnPosition);
            }
        }
        float nextWaveTIme = minSpawnInterval + (maxSpawnInterval - minSpawnInterval) * (Time.time / enrageTime);
        StartCoroutine(DelaySpawnGroup(GetNextGroup(), nextWaveTIme));

    }

    private void SpawnEnemy(EnemyType enemyType, Vector3 pos)
    {
        int poolIndex = (int)enemyType;
        if (PoolManager.instance == null){return;}
        if (pools[poolIndex] == null){pools[poolIndex] = PoolManager.instance.GetPool(enemyType);}
        if (pools[poolIndex] == null){return;}
        Enemy newEnemy = pools[poolIndex].RequestObject() as Enemy;
        if (newEnemy == null) return;
        newEnemy.GetComponent<Health>().ResetHealth(multiplier);
        newEnemy.transform.position = pos;
        newEnemy.Spawn();
    }

    private EnemyGroup GetNextGroup()
    {
        int actualCurrency = (int)costCurrency;
        if (actualCurrency >= 3)
        {
            costCurrency -= actualCurrency;
            return groups[3];
        }
        else if (actualCurrency > 0)
        {
            costCurrency -= actualCurrency;
            return groups[actualCurrency];
        }
        else
        {
            return groups[0];
        }
    }
}
