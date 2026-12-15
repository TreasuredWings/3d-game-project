using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    // Prefab, player, and available buildings
    public GameObject enemyPrefab;
    public Transform player;
    public GameObject[] buildings;
    public int enemyCount = 5;

    // Adjustable spawn safety settings
    public float minimumPlayerDistance = 5f;
    public float spawnCheckRadius = 1.5f;

    void Start()
    {
        // Spawn obstacles first so enemies can avoid them
        ObstacleSpawner obstacles =
            FindAnyObjectByType<ObstacleSpawner>();

        if (obstacles != null)
            obstacles.SpawnObstacles();

        SpawnEnemies();
    }

    // Reset enemies and obstacles when the player respawns
    public void ResetEnemies()
    {
        // Remove all remaining enemies
        foreach (EnemyController enemy in
            FindObjectsByType<EnemyController>())
        {
            enemy.gameObject.SetActive(false);
            Destroy(enemy.gameObject);
        }

        // Clear existing projectiles
        foreach (EnemyProjectile bullet in
            FindObjectsByType<EnemyProjectile>())
        {
            bullet.gameObject.SetActive(false);
            Destroy(bullet.gameObject);
        }

        // Randomize obstacle positions before spawning new enemies
        ObstacleSpawner obstacles =
            FindAnyObjectByType<ObstacleSpawner>();

        if (obstacles != null)
            obstacles.ResetObstacles();

        SpawnEnemies();
    }

    // Spawn enemies at random rooftop positions
    void SpawnEnemies()
    {
        if (enemyPrefab == null || buildings.Length == 0)
            return;

        int spawned = 0;
        int attempts = 0;

        // Limit attempts to avoid an infinite loop
        while (spawned < enemyCount && attempts < 100)
        {
            attempts++;

            GameObject building =
                buildings[Random.Range(0, buildings.Length)];

            if (building == null) continue;

            Collider roof =
                building.GetComponentInChildren<Collider>();

            if (roof == null) continue;

            Bounds bounds = roof.bounds;

            // Calculate a rooftop position away from the edges
            Vector3 spawnPosition = new Vector3(
                Random.Range(bounds.min.x + 2f, bounds.max.x - 2f),
                bounds.max.y + 1f,
                Random.Range(bounds.min.z + 2f, bounds.max.z - 2f)
            );

            // Skip unsafe spawn locations
            if (!IsSafePosition(spawnPosition))
                continue;

            GameObject enemy = Instantiate(
                enemyPrefab, spawnPosition, Quaternion.identity);

            // Assign the player reference to each spawned enemy
            enemy.GetComponent<EnemyController>().player = player;

            // Update physics so the next spawn detects this enemy
            Physics.SyncTransforms();

            spawned++;
        }
    }

    // Prevent enemies from spawning near the player or other hazards
    bool IsSafePosition(Vector3 position)
    {
        if (player != null &&
            Vector3.Distance(position, player.position)
            < minimumPlayerDistance)
        {
            return false;
        }

        // Check nearby colliders, including triggers
        Collider[] nearby = Physics.OverlapSphere(
            position, spawnCheckRadius,
            Physics.AllLayers,
            QueryTriggerInteraction.Collide);

        foreach (Collider col in nearby)
        {
            if (col.GetComponentInParent<ObstacleDamage>() != null ||
                col.GetComponentInParent<EnemyController>() != null)
            {
                return false;
            }
        }

        return true;
    }
}