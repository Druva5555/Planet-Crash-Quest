using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpawnerManager : MonoBehaviour
{
    public AsteroidSpawner[] spawners;
    public float spawnInterval = 2f;
    public int minSpawnsPerWave = 1;
    public int maxSpawnsPerWave = 3;

    void Awake()
    {
        if (spawners.Length == 0)
        {
            spawners = GetComponentsInChildren<AsteroidSpawner>();
        }
    }

    void Start()
    {
        StartCoroutine(SpawnerRoutine());
    }

    IEnumerator SpawnerRoutine()
    {
        while (true)
        {
            TriggerRandomSpawners();
            yield return new WaitForSeconds(spawnInterval);
        }
    }

    void TriggerRandomSpawners()
    {
        int count = Random.Range(minSpawnsPerWave, maxSpawnsPerWave + 1);

        count = Mathf.Clamp(count, 1, spawners.Length);

        List<AsteroidSpawner> available = new List<AsteroidSpawner>(spawners);

        for (int i = 0; i < count; i++)
        {
            int index = Random.Range(0, available.Count);
            available[index].SpawnOnce();
            available.RemoveAt(index);
        }
    }
}
