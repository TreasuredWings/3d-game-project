using UnityEngine;

public class EnemyProjectile : MonoBehaviour
{
    // Damage dealt by each projectile
    public int damage = 1;
    public Vector3 MovingDirection {get; set;}

    private bool hasHit;
    

    void Awake()
    {
        MovingDirection = GetComponent<Rigidbody>().linearVelocity;
    }

    void OnTriggerEnter(Collider other)
    {
        // Prevent the same projectile from dealing damage twice
        if (hasHit) return;

        if (other.CompareTag("Player"))
        {
            hasHit = true;

            if (other.TryGetComponent<PlayerController>(out var player) && !player.Dead)
            {
                player.Hurt(damage, MovingDirection);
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