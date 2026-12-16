using UnityEngine;

public class PlayerFalling : IPlayerState
{
    public PlayerFalling()
    {
        // Constructor if needed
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

        // Reset falling speed
        if (player.VerticalSpeed <= 0)
        {
            player.VerticalSpeed = 0f;
        }
    }

    public override void StateCheck(PlayerController player)
    {
        // Check transitions
        // Possible states to switch to:
        // Grounded
        // NOTE: The player can't jump again, no transition needed

        if (player.CurrentStyle == 0 && player.StyleActionHeld && player.SuperJumpCount > 0)
        {
            // Super jump
            player.SwitchState(new PlayerSuperJumping());
            return;
        }
        if (player.CurrentStyle == 1 && player.StyleActionPressed && player.DashCount > 0)
        {
            player.SwitchState(new PlayerDashing());
            return;
        }
        if (player.CurrentStyle == 2 && player.StyleActionPressed && player.StompCount > 0)
        {
            // Stomp
            player.SwitchState(new PlayerStomping());
            return;
        }
        if (player.CurrentStyle == 3 && player.StyleActionPressed && player.GrappleCount > 0)
        {
            // Grapple hook
            Vector3 hitVector = player.TryStartGrapple();
            if (!Equals(hitVector, Vector3.zero))
            {
                player.SwitchState(new PlayerGrappling(hitVector));
                return;
            }
        }

        if (player.Controller.isGrounded)
        {
            player.SwitchState(new PlayerGrounded());
            return;
        }
    }

    public override void StateUpdate(PlayerController player)
    {
        // Apply gravity
        player.VerticalSpeed += -player.FallingGravity * Time.deltaTime;
        player.VerticalSpeed = Mathf.Clamp(player.VerticalSpeed, -player.TerminalVelocity, 0f);
    }

    public override void StateExit(PlayerController player)
    {
        
    }
}
