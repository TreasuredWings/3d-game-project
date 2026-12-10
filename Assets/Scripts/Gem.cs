using UnityEngine;

public class Gem : MonoBehaviour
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

            LevelManager.inst.GemCollected();
            Destroy(gameObject);
        }
    }
}
