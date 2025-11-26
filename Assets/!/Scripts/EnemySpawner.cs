using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    public GameObject enemyPrefab;
    public float spawnInterval = 5f;
    public float spawnRadius = 20f;

    private float timer = 0f;

    private int spawnedCount = 0;   // ? how many enemies spawned
    private int maxEnemies = 2;     // ? spawn exactly 2 and stop

    void Update()
    {
        if (spawnedCount >= maxEnemies)
            return;  // ? stop completely after spawning 2

        timer += Time.deltaTime;

        if (timer >= spawnInterval)
        {
            SpawnEnemy();
            spawnedCount++;   // ? count this spawn
            timer = 0f;
        }
    }

    void SpawnEnemy()
    {
        Vector3 randomPos = transform.position + Random.insideUnitSphere * spawnRadius;

        if (Terrain.activeTerrain != null)
            randomPos.y = Terrain.activeTerrain.SampleHeight(randomPos);

        randomPos.y += 0.5f;

        UnityEngine.AI.NavMeshHit hit;
        if (UnityEngine.AI.NavMesh.SamplePosition(randomPos, out hit, 2f, UnityEngine.AI.NavMesh.AllAreas))
        {
            Instantiate(enemyPrefab, hit.position, Quaternion.identity);
        }
    }
}
