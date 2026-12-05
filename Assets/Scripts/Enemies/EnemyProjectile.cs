using UnityEngine;

public class EnemyProjectile : MonoBehaviour
{
    // Damage dealt by each projectile
    public int damage = 1;

    private bool hasHit;

    void OnTriggerEnter(Collider other)
    {
        // Prevent the same projectile from dealing damage twice
        if (hasHit) return;

        if (other.CompareTag("Player"))
        {
            hasHit = true;

            PlayerHealth health = other.GetComponent<PlayerHealth>();

            if (health != null)
            {
                health.TakeDamage(damage);
            }

            Destroy(gameObject);
        }
        else if (!other.isTrigger)
        {
            // Remove the projectile when it hits a solid surface
            hasHit = true;
            Destroy(gameObject);
        }
    }
}