using UnityEngine;
using System.Collections.Generic;

public class EnemySpawner : MonoBehaviour
{
    [System.Serializable]
    public class EnemySpawnEntry
    {
        public GameObject enemyPrefab;
        public int spawnWeight = 1;
    }

    public List<EnemySpawnEntry> enemiesToSpawn = new List<EnemySpawnEntry>();
    public Transform[] spawnPoints;

    public float spawnInterval = 4f;
    public int maxAliveEnemies = 5;
    public bool spawnOnStart = true;
    public int startSpawnCount = 1;

    private float spawnTimer = 0f;

    void Start()
    {
        if (spawnOnStart)
        {
            for (int i = 0; i < startSpawnCount; i++)
            {
                SpawnEnemy();
            }
        }
    }

    void Update()
    {
        spawnTimer += Time.deltaTime;

        if (spawnTimer >= spawnInterval)
        {
            spawnTimer = 0f;

            if (GetAliveEnemyCount() < maxAliveEnemies)
            {
                SpawnEnemy();
            }
        }
    }

    void SpawnEnemy()
    {
        if (spawnPoints == null || spawnPoints.Length == 0)
        {
            return;
        }

        GameObject enemyPrefab = GetRandomEnemyPrefab();

        if (enemyPrefab == null)
        {
            return;
        }

        Transform spawnPoint = spawnPoints[Random.Range(0, spawnPoints.Length)];

        Instantiate(enemyPrefab, spawnPoint.position, Quaternion.identity);
    }

    GameObject GetRandomEnemyPrefab()
    {
        if (enemiesToSpawn == null || enemiesToSpawn.Count == 0)
        {
            return null;
        }

        int totalWeight = 0;

        for (int i = 0; i < enemiesToSpawn.Count; i++)
        {
            if (enemiesToSpawn[i].enemyPrefab != null)
            {
                totalWeight += enemiesToSpawn[i].spawnWeight;
            }
        }

        if (totalWeight <= 0)
        {
            return null;
        }

        int randomValue = Random.Range(0, totalWeight);
        int runningWeight = 0;

        for (int i = 0; i < enemiesToSpawn.Count; i++)
        {
            if (enemiesToSpawn[i].enemyPrefab == null)
            {
                continue;
            }

            runningWeight += enemiesToSpawn[i].spawnWeight;

            if (randomValue < runningWeight)
            {
                return enemiesToSpawn[i].enemyPrefab;
            }
        }

        return enemiesToSpawn[0].enemyPrefab;
    }

    int GetAliveEnemyCount()
    {
        EnemyController[] enemies = FindObjectsByType<EnemyController>(FindObjectsSortMode.None);

        int count = 0;

        for (int i = 0; i < enemies.Length; i++)
        {
            if (enemies[i] != null && !enemies[i].IsDead())
            {
                count++;
            }
        }

        return count;
    }

    public void SpawnGroup(int amount)
    {
        for (int i = 0; i < amount; i++)
        {
            if (GetAliveEnemyCount() >= maxAliveEnemies)
            {
                return;
            }

            SpawnEnemy();
        }
    }
}