using UnityEngine;

public class ObstacleDamage : MonoBehaviour
{
    // Adjustable damage and cooldown settings
    public int damage = 1;
    public float damageInterval = 1f;

    private float nextDamageTime;

    // Deal damage while the player remains inside the obstacle
    void OnTriggerStay(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        // Prevent damage from being applied every physics update
        if (Time.time < nextDamageTime) return;

        PlayerHealth health = other.GetComponent<PlayerHealth>();

        if (health != null)
        {
            // Reset the damage cooldown and reduce player health
            nextDamageTime = Time.time + damageInterval;
            health.TakeDamage(damage);
        }
    }
}