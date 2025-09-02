using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpawnManager : MonoBehaviour
{
    public GameObject enemyPrefab;
    public float spawnInterval = 3f;

    public Vector2 xRange = new Vector2(-20f, 20f);
    public Vector2 zRange = new Vector2(-40f, -25f);
    public float yPos = -3.59f;

    private float spawnTimer;

    public int enemyCount;

    public static SpawnManager Instance { get; private set; }

    void Start()
    {
        if (Instance != null && Instance != this) Destroy(this.gameObject);
        Instance = this;
    }
    void Update()
    {
        spawnTimer -= Time.deltaTime;
        if (spawnTimer <= 0 && enemyCount < 6)
        {
            SpawnEnemy();
            enemyCount++;
            spawnTimer = spawnInterval;
        }
    }

    void SpawnEnemy()
    {
        float randomX = Random.Range(xRange.x, xRange.y);
        float randomZ = Random.Range(zRange.x, zRange.y);
        Vector3 spawnPos = new Vector3(randomX, yPos, randomZ);

        Instantiate(enemyPrefab, spawnPos, Quaternion.identity);
    }
}
