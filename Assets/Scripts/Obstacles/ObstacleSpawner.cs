using UnityEngine;

public class ObstacleSpawner : MonoBehaviour
{
    // Prefab, player, and available buildings
    public GameObject obstaclePrefab;
    public Transform player;
    public GameObject[] buildings;
    public int obstacleCount = 5;

    // Randomly spawn obstacles before enemies
    public void SpawnObstacles()
    {
        if (obstaclePrefab == null || buildings.Length == 0)
            return;

        int spawned = 0;
        int attempts = 0;

        // Limit attempts to avoid an infinite loop
        while (spawned < obstacleCount && attempts < 100)
        {
            attempts++;

            GameObject building =
                buildings[Random.Range(0, buildings.Length)];

            if (building == null) continue;

            Collider roof =
                building.GetComponentInChildren<Collider>();

            if (roof == null) continue;

            Bounds bounds = roof.bounds;

            // Calculate a random rooftop position away from edges
            Vector3 position = new Vector3(
                Random.Range(bounds.min.x + 2f, bounds.max.x - 2f),
                bounds.max.y + 0.25f,
                Random.Range(bounds.min.z + 2f, bounds.max.z - 2f)
            );

            // Avoid spawning too close to the player
            if (player != null &&
                Vector3.Distance(position, player.position) < 5f)
                continue;

            bool blocked = false;

            // Check for nearby obstacles and enemies
            foreach (Collider col in Physics.OverlapSphere(
                position, 2.5f, Physics.AllLayers,
                QueryTriggerInteraction.Collide))
            {
                if (col.GetComponentInParent<ObstacleDamage>() != null ||
                    col.GetComponentInParent<EnemyController>() != null)
                {
                    blocked = true;
                    break;
                }
            }

            if (blocked) continue;

            // Spawn the obstacle as a child of the spawner
            Instantiate(obstaclePrefab, position,
                Quaternion.identity, transform);

            // Update physics before checking the next position
            Physics.SyncTransforms();
            spawned++;
        }
    }

    // Remove old obstacles and randomize their positions on respawn
    public void ResetObstacles()
    {
        foreach (Transform obstacle in transform)
        {
            obstacle.gameObject.SetActive(false);
            Destroy(obstacle.gameObject);
        }

        SpawnObstacles();
    }
}