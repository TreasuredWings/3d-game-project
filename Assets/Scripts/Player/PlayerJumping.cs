using UnityEngine;

public class PlayerJumping : IPlayerState
{
    public PlayerJumping()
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

        // Apply jump force
        player.VerticalSpeed = Mathf.Sqrt(player.JumpHeight * 2f * player.RisingGravity);

        player.SignalScoreAction(ScoringActions.Jump);
        
        if (SoundEffectManager.inst)
        {
            SoundEffectManager.inst.PlaySoundClip(player.JumpSfx, player.transform, 1f);
        }
    }

    public override void StateCheck(PlayerController player)
    {
        // Check transitions
        // Possible states to switch to:
        // Grounded, Falling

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

        if (player.VerticalSpeed <= 0)
        {
            player.SwitchState(new PlayerFalling());
            return;
        }
    }

    public override void StateUpdate(PlayerController player)
    {
        // Apply gravity
        player.VerticalSpeed += -player.RisingGravity * Time.deltaTime;
    }

    public override void StateExit(PlayerController player)
    {
        
    }
}
