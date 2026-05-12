using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    public GameObject enemyPrefab;
    public Transform spawnPoint;
    public float spawnRate = 5f;

    public float timer;
    private void Update()
    {
        if (enemyPrefab == null || spawnPoint == null) return;

        timer += Time.deltaTime;

        if (timer >= spawnRate)
        {
            timer = 0f;

            // 65% chance to spawn
            if (Random.value <= 0.65f)
            {
                SpawnEnemy();
            }
            
        }
    }

    public void SpawnEnemy()
    {
        Instantiate(enemyPrefab, spawnPoint.position, Quaternion.identity);
    }
}