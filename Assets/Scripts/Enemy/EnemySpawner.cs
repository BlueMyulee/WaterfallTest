
using System.Collections.Generic;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [Header("Enemy Settings")]
    [SerializeField] private List<GameObject> enemyPrefabs;
    [SerializeField] private float spawnInterval = 3f;
    [SerializeField] private float spawnRadius = 10f;

    [SerializeField] private float EnemyY = 0f;
    [SerializeField] private int MaxEnemy = 10;

    [SerializeField] private LayerMask groundLayer;

    private float timer;
    private List<GameObject> spawnedEnemies = new List<GameObject>();

    private void Update()
    {
        spawnedEnemies.RemoveAll(enemy => enemy == null);

        if (spawnedEnemies.Count >= MaxEnemy) {return;}

        timer += Time.deltaTime;

        if (timer >= spawnInterval)
        {
            SpawnEnemy();
            timer = 0f;
        }
    }

    private void SpawnEnemy()
    {
        if (enemyPrefabs.Count == 0) {return;}
        GameObject enemy = enemyPrefabs[Random.Range(0, enemyPrefabs.Count)];

        Vector2 randomPosition = Random.insideUnitCircle * spawnRadius;

        Vector3 spawnPosition = PlayerScript.instance.transform.position + new Vector3(randomPosition.x, 0f, randomPosition.y);

        if (Physics.Raycast(spawnPosition + Vector3.up * 50f,
            Vector3.down, out RaycastHit hit, 100f, groundLayer))
        {
            // Enemy Y position
            spawnPosition = new Vector3(hit.point.x, EnemyY, hit.point.z);
            
            GameObject newEnemy = Instantiate(enemy, spawnPosition, Quaternion.identity);
            spawnedEnemies.Add(newEnemy);
        }
    }
}
