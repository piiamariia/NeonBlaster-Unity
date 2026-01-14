using UnityEngine;

/// <summary>
/// Handles spawning enemies at random positions around the spawner.
/// Uses InvokeRepeating to spawn enemies at a fixed interval.
/// </summary>
public class Spawner : MonoBehaviour
{
    [Header("Spawner Settings")]
    [Tooltip("Enemy prefab to spawn")]
    public GameObject enemyPrefab;

    [Tooltip("Time in seconds between each spawn")]
    public float spawnRate = 2f;

    [Tooltip("Radius around the spawner where enemies can appear")]
    public float spawnRadius = 8f;

    void Start()
    {
        /*
         * Start repeatedly spawning enemies.
         * First spawn occurs after 1 second, then repeats every 'spawnRate' seconds.
         */
        InvokeRepeating(nameof(SpawnEnemy), 1f, spawnRate);
    }

    /// <summary>
    /// Spawns a single enemy at a random position within a circle around the spawner.
    /// </summary>
    void SpawnEnemy()
    {
        // Calculate a random position within a circle of radius 'spawnRadius'
        Vector2 spawnPos = (Vector2)transform.position + Random.insideUnitCircle * spawnRadius;

        // Instantiate the enemy prefab at the calculated position with no rotation
        Instantiate(enemyPrefab, spawnPos, Quaternion.identity);
    }
}