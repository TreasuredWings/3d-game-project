using UnityEngine;

public class PlayerGrounded : IPlayerState
{
    public PlayerGrounded()
    {
        // Constructor if needed
    }

    public override void StateEnter(PlayerController player)
    {
        // Reset all style uses
        player.DashCount = player.AirUses;
        player.GlideTime = player.GlideMaxDuration;

        // Set new substate
        if (player.MoveInputActive)
        {
            player.SwitchSubState(new PlayerRunning());
        }
        else
        {
            player.SwitchSubState(new PlayerIdle());
        }
        
        Debug.Log("PlayerGrounded state entered");
    }

    public override void StateCheck(PlayerController player)
    {
        // Check transitions
        // Possible states to switch to:
        // Jumping, Falling

        if (player.JumpActive)
        {
            player.SwitchState(new PlayerJumping());
            return;
        }

        if (player.CurrentStyle == 0 && player.StyleActionPressed && player.DashCount >= 1)
        {
            player.SwitchState(new PlayerDashing());
            return;
        }
        if (player.CurrentStyle == 1 && player.StyleActionHeld && player.GlideTime > 0)
        {
            // Gliding, dont do any changes
        }
        if (player.CurrentStyle == 2)
        {
            // Grapple hook
        }
        if (player.CurrentStyle == 3)
        {
            // Wallrun
        }

        if (!player.Controller.isGrounded)
        {
            player.SwitchState(new PlayerFalling());
            return;
        }
    }

    public override void StateUpdate(PlayerController player)
    {
        // Apply gravity
        player.VerticalSpeed = -10f;
    }

    public override void StateExit(PlayerController player)
    {
        
    }
}
