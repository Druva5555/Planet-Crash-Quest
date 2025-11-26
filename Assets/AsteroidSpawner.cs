using UnityEngine;

public class AsteroidSpawner : MonoBehaviour
{
    public GameObject[] asteroidPrefabs;

    public void SpawnOnce()
    {
        if (asteroidPrefabs.Length == 0) return;

        int index = Random.Range(0, asteroidPrefabs.Length);
        GameObject chosen = asteroidPrefabs[index];

        GameObject asteroid = Instantiate(chosen, transform.position, Quaternion.identity);

        if (PlayerTarget.Instance != null)
        {
            asteroid.GetComponent<Asteroid>().Initialize(PlayerTarget.Instance.position);
        }
    }
}
