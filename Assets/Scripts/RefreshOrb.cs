using UnityEngine;
using UnityEngine.Events;

public class RefreshOrb : MonoBehaviour
{
    private bool _isHit = false;

    void OnTriggerEnter(Collider other)
    {
        if (_isHit) return;

        GameObject hit = other.gameObject;
        if (hit.CompareTag("Player"))
        {
            // We hit the player, give them a refresh and delete yourself
            PlayerController player = hit.GetComponent<PlayerController>();
            if (player == null) return;

            _isHit = true;
            player.RefreshAirUses();

            Destroy(gameObject);
        }
    }
}
