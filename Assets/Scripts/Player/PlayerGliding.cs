using UnityEngine;

public class PlayerGliding : IPlayerState
{
    public PlayerGliding()
    {
        
    }

    public override void StateEnter(PlayerController player)
    {
        // Set new substate
        if (player.MoveInputActive)
        {
            player.SwitchSubState(new PlayerRunning());
        }
        else
        {
            player.SwitchSubState(new PlayerIdle());
        }
        
        Debug.Log("PlayerGliding state entered");
    }

    public override void StateCheck(PlayerController player)
    {
        // If the player's glide time ends mid air, OR the player switches styles mid air, OR they let go of the style button mid air
        if ( ( player.GlideTime <= 0 || player.CurrentStyle != 1 || !player.StyleActionHeld ) && !player.Controller.isGrounded)
        {
            // Start falling
            player.SwitchState(new PlayerFalling());
        }

        // When the player touches the ground
        if (player.Controller.isGrounded)
        {
            // Turn off the glide
            player.SwitchState(new PlayerGrounded());
        }
    }

    public override void StateUpdate(PlayerController player)
    {
        player.VerticalSpeed = -player.GlideGravity;
        player.GlideTime -= Time.deltaTime;
    }

    public override void StateExit(PlayerController player)
    {
        
    }
}
