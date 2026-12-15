using UnityEngine;
using UnityEngine.Events;

public class Breakable : MonoBehaviour
{
    private bool _isHit = false;

    void OnTriggerEnter(Collider collision)
    {
        if (_isHit) return;

        Debug.Log("Collision detected");

        GameObject hit = collision.gameObject;

        if (hit.CompareTag("Player"))
        {
            // We know its the player, now we check for the right state
            
            PlayerController player = hit.GetComponent<PlayerController>();
            if (player == null) return;

            IPlayerState state = player.State;
            IPlayerState lastState = player.LastState;
            if (state is PlayerDashing || state is PlayerStomping || lastState is PlayerDashing || lastState is PlayerStomping)
            {
                // The player should break this object
                _isHit = true;

                if (state is PlayerStomping)
                {
                    player.SwitchState(new PlayerGrounded());
                }

                Destroy(gameObject);
            }
        }
    }
}
