using UnityEngine;

public class EnemySpawner2D : MonoBehaviour
{
    public GameObject enemyPrefab;
    public float spawnInterval = 2f;
    public float spawnOffsetX = 10f;
    public float spawnY = -3.5f;

    private float timer;

    void Update()
    {
        if (Time.timeScale == 0f || enemyPrefab == null) return;

        timer += Time.deltaTime;
        if (timer >= spawnInterval)
        {
            SpawnEnemy();
            timer = 0f;
        }
    }

    void SpawnEnemy()
    {

        float side = Random.value < 0.5f ? -1f : 1f;
        Vector2 spawnPos = new Vector2(side * spawnOffsetX, spawnY);

        Instantiate(enemyPrefab, spawnPos, Quaternion.identity);
    }
}