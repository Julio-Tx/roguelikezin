using UnityEngine;
using System.Collections;

public class EnemySpawner : MonoBehaviour
{
    [Header("Spawn Settings")]
    public GameObject enemyPrefab; // Made public for easy debugging
    public float spawnInterval = 2f;
    public float minSpawnRadius = 8f; // Back to normal distance
    public float maxSpawnRadius = 15f; // Larger spawn area since we only shoot visible enemies
    public bool isSpawning = true; // Toggle for testing

    private Transform player;

    private void Start()
    {
        // Find the player
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        
        if (playerObj == null)
        {
            Debug.LogError("EnemySpawner: Player not found! Make sure it has the 'Player' tag!");
            return;
        }
        
        // Get the Transform component from the player GameObject
        player = playerObj.transform;

        if (enemyPrefab == null)
        {
            Debug.LogError("EnemySpawner: Enemy Prefab is not assigned!");
            return;
        }

        // Start spawning
        Debug.Log("EnemySpawner: Starting spawn routine...");
        StartCoroutine(SpawnRoutine());
    }

    private IEnumerator SpawnRoutine()
    {
        Debug.Log("EnemySpawner: Spawn routine started");
        
        // Wait for a second before starting to spawn
        yield return new WaitForSeconds(1f);

        while (isSpawning)
        {
            SpawnEnemy();
            yield return new WaitForSeconds(spawnInterval);
        }
    }

    private void SpawnEnemy()
    {
        if (player == null || enemyPrefab == null) return;

        // Get random angle
        float randomAngle = Random.Range(0f, 360f);
        Vector3 spawnDirection = Quaternion.Euler(0f, 0f, randomAngle) * Vector3.right;
        
        // Random distance between min and max spawn radius
        float randomDistance = Random.Range(minSpawnRadius, maxSpawnRadius);
        Vector3 spawnPosition = player.position + (spawnDirection * randomDistance);

        // Spawn enemy and log
        GameObject newEnemy = Instantiate(enemyPrefab, spawnPosition, Quaternion.identity);
        Debug.Log($"EnemySpawner: Spawned enemy at position {spawnPosition}, distance: {randomDistance}");
    }

    // Visualize spawn radius in editor
    private void OnDrawGizmos()
    {
        if (player != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(player.position, minSpawnRadius);
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(player.position, maxSpawnRadius);
        }
    }
}