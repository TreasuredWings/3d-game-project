using System.Collections;
using UnityEngine;

[RequireComponent(typeof(MeshRenderer), typeof(BoxCollider))]
public class ShatteringPlatforms : MonoBehaviour
{
    [Header("Timing Settings")]
    public float timeBeforeShatter = 1.2f; // Seconds after stepping on it
    public float respawnDelay = 4f;        // Seconds before glass reforms
    public bool respawnFlag = true;

    [Header("Shake Settings")]
    public bool shakeBeforeShatter = true;
    public float shakeTime = 1f;
    public float shakeIntensity = 0.05f;

    [Header("Shatter Shard Settings")]
    public int shardCount = 14;            // Number of falling glass pieces
    public float shardLifetime = 2.0f;     // Seconds before shards disappear
    public float explosionForce = 3.5f;    // Outward pop when breaking

    private MeshRenderer meshRenderer;
    private Collider solidCollider;
    private Vector3 originalLocalPos;
    private bool isTriggered = false;

    void Awake()
    {
        meshRenderer = GetComponent<MeshRenderer>();
        solidCollider = GetComponent<BoxCollider>();
        originalLocalPos = transform.localPosition;
    }

    public void TriggerShatter()
    {
        if (!isTriggered)
        {
            StartCoroutine(ShatterRoutine());
        }
    }

    private IEnumerator ShatterRoutine()
    {
        isTriggered = true;

        // 1. Shake the glass to warn the player before it breaks
        float elapsed = 0f;
        while (elapsed < timeBeforeShatter)
        {
            if (shakeBeforeShatter && elapsed >= timeBeforeShatter - shakeTime)
            {
                Vector3 randomOffset = Random.insideUnitSphere * shakeIntensity;
                randomOffset.y = 0f;
                transform.localPosition = originalLocalPos + randomOffset;
            }
            elapsed += Time.deltaTime;
            yield return null;
        }

        // 2. Reset position, hide solid platform, and spawn falling shards
        transform.localPosition = originalLocalPos;
        meshRenderer.enabled = false;
        if (solidCollider != null) solidCollider.enabled = false;

        SpawnGlassShards();

        // 3. Wait to respawn
        if (respawnFlag)
        {
            yield return new WaitForSeconds(respawnDelay);
        }
        else
        {
            Destroy(gameObject);
            yield break;
        }

        // 4. Reform the glass platform
        meshRenderer.enabled = true;
        if (solidCollider != null) solidCollider.enabled = true;
        isTriggered = false;
    }

    private void SpawnGlassShards()
    {
        Bounds bounds = meshRenderer.bounds;

        for (int i = 0; i < shardCount; i++)
        {
            // Create a small cube shard
            GameObject shard = GameObject.CreatePrimitive(PrimitiveType.Cube);
            shard.name = "GlassShard";

            // Remove its collider so shards don't push or trip the player
            Destroy(shard.GetComponent<Collider>());

            // Match the glass platform's transparent material
            shard.GetComponent<MeshRenderer>().sharedMaterial = meshRenderer.sharedMaterial;

            // Randomize shard position across the platform's surface
            float randX = Random.Range(bounds.min.x, bounds.max.x);
            float randY = Random.Range(bounds.min.y, bounds.max.y);
            float randZ = Random.Range(bounds.min.z, bounds.max.z);
            shard.transform.position = new Vector3(randX, randY, randZ);
            shard.transform.rotation = Random.rotation;

            // Give each shard a flat, jagged glass-like scale
            shard.transform.localScale = new Vector3(
                Random.Range(0.15f, 0.45f),
                Random.Range(0.03f, 0.08f),
                Random.Range(0.15f, 0.45f)
            );

            // Add Rigidbody so gravity pulls the shards down and spins them
            Rigidbody rb = shard.AddComponent<Rigidbody>();
            rb.AddExplosionForce(explosionForce, transform.position, bounds.extents.magnitude + 1f);
            rb.AddTorque(Random.insideUnitSphere * 8f, ForceMode.Impulse);

            // Clean up the shard automatically
            Destroy(shard, shardLifetime);
        }
    }
}
