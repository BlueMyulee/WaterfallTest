
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [Header("Enemy Settings")]
    [SerializeField] private EnemyGroup[] groups; //All possilbe groups to spawn
    [SerializeField] private float spawnRadius = 10f; //How close enemies spawn to the player

    [SerializeField] private float EnemyY = 0f; //Not entirely sure, used by Saqib
    //[SerializeField] private int MaxEnemy = 10; // Deprecated

    [SerializeField] private LayerMask groundLayer; //Used by Saqib

    private Pool[] pools; //Pools to pull enemies from

    [SerializeField] private float enrageTime; //Time it takes until the difficuly is at its intended peak. This is not a switch the multipliers to health and spawn rate slowly increase to this time
    [SerializeField] private float enrageHealthMultiplier; // Health will have this multiplier when at the enrage time

    [SerializeField] private float minSpawnInterval, maxSpawnInterval; //Spawn intervals for just starting, and at the enrage timer

    [SerializeField] private float costGainPerSecond; 

    private float costCurrency; //Spawning harder waves uses more "currency"

    private void Awake()
    {
        pools = new Pool[Enum.GetNames(typeof(EnemyType)).Length]; //Get the needed enemy pools
    }

    private void Start()
    {
        StartCoroutine(DelaySpawnGroup(groups[0], 1)); //Begin spawning enemies
    }

    private void Update()
    {
        costCurrency += costGainPerSecond * Time.deltaTime; // Gain currency
    }

    //Wait a designated amount of time, then spawn the next wave
    IEnumerator DelaySpawnGroup(EnemyGroup toSpawn, float delayTime)
    {
        yield return new WaitForSeconds(delayTime);
        SpawnEnemyGroup(toSpawn);
    }

    //I made it so that the spawned wave faces the player.. I think, good chance that part doesn't work entirely but its fine
    private void SpawnEnemyGroup(EnemyGroup toSpawn)
    { 

        Vector2 randomPoint = new Vector2(UnityEngine.Random.value, UnityEngine.Random.value).normalized; //Get random point
        float groupAngle = Vector2.Angle(Vector2.up, randomPoint); //Take the angle
        Vector2 finalPoint = randomPoint  * spawnRadius; //Multiply by spawnRadius

        Vector3 spawnPosition = PlayerScript.instance.transform.position + new Vector3(finalPoint.x, 0f, finalPoint.y); //get the true spawn point of the new Group

        //For each enemy in the new group
        for (int i = 0; i < toSpawn.spawns.Length; i++)
        {
            Vector3 newEnemySpawn = toSpawn.spawns[i].localPositionToSpawn; //Get the enemy's local position to the group spawn point

            //I forget and its not important when their cylinders 
            float localAngle = Vector3.Angle(Vector3.forward, newEnemySpawn); 
            float finalAngle = localAngle + groupAngle;
            newEnemySpawn = spawnPosition + new Vector3(newEnemySpawn.x * Mathf.Cos(groupAngle), 0f, newEnemySpawn.z * Mathf.Sin(groupAngle))  ;

            if (Physics.Raycast(newEnemySpawn + Vector3.up * 50f, Vector3.down, out RaycastHit hit, 100f, groundLayer))
            {
                spawnPosition = new Vector3(hit.point.x, hit.point.y+1, hit.point.z);
                SpawnEnemy(toSpawn.spawns[i].enemy, spawnPosition);
            }
        }
        float nextWaveTIme = minSpawnInterval + (maxSpawnInterval - minSpawnInterval) * (Time.time / enrageTime); //Calculate time until next wave
        StartCoroutine(DelaySpawnGroup(GetNextGroup(), nextWaveTIme)); //Start timer for next wave (This function is technically recursive)

    }

    //Take a single enemy from a pool and spawn it at a certain position
    private void SpawnEnemy(EnemyType enemyType, Vector3 pos)
    {
        int poolIndex = (int)enemyType; //Index of pool
        if (PoolManager.instance == null){return;} //Make sure pool manager exists
        if (pools[poolIndex] == null){pools[poolIndex] = PoolManager.instance.GetPool(enemyType);} //Get pool
        if (pools[poolIndex] == null){return;} //Return if pool is null
        Enemy newEnemy = pools[poolIndex].RequestObject() as Enemy; //Request enemy
        if (newEnemy == null) return; //Validate enemy

        //Spawn Enemy
        newEnemy.GetComponent<Health>().ResetHealth(enrageHealthMultiplier); 
        newEnemy.transform.position = pos;
        newEnemy.Spawn();
    }


    //Use "costCurrency" to spawn a new EnemyGroup
    //Far from a perfect system, but it gets the job done (I think)
    //Enemy group difficulty is just determined py their position in the serialized group array, for the sake of time
    private EnemyGroup GetNextGroup()
    {
        int actualCurrency = (int)costCurrency; //Round the currency down 

        //Spawn the toughest wave is possible
        if (actualCurrency >= 3)
        {
            costCurrency -= actualCurrency;
            return groups[3];
        }

        //Either save up currency for a harder wave, or spend what you can now
        else if (actualCurrency > 0 && UnityEngine.Random.value < 0.35f)
        {
            costCurrency -= actualCurrency;
            return groups[actualCurrency];
        }

        //If saving up curreny or currency is at zero
        else
        {
            return groups[0];
        }
    }
}
