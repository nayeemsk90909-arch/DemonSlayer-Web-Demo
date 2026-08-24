using UnityEngine;
using System.Collections.Generic;

public class EnemySpawner : MonoBehaviour
{
    public GameObject[] enemyPrefabs;
    public Transform[] spawnPoints;
    public int baseCount = 5;

    public void SpawnWave(int level)
    {
        int count = baseCount + Mathf.FloorToInt(level * 0.5f);
        for (int i = 0; i < count; i++)
        {
            var prefab = enemyPrefabs[Random.Range(0, enemyPrefabs.Length)];
            var p = spawnPoints[Random.Range(0, spawnPoints.Length)];
            Instantiate(prefab, p.position, Quaternion.identity);
        }
    }

    public void SpawnBoss(GameObject bossPrefab)
    {
        var p = spawnPoints[Random.Range(0, spawnPoints.Length)];
        Instantiate(bossPrefab, p.position, Quaternion.identity);
    }
}
