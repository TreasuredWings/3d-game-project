using UnityEngine;

public class PlayerSuperJumping : IPlayerState
{
    public PlayerSuperJumping()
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
        player.VerticalSpeed = Mathf.Sqrt(player.SuperJumpHeight * 2f * player.RisingGravity);

        player.SuperJumpCount--;

        player.SignalScoreAction(ScoringActions.Ascend);

        if (SoundEffectManager.inst)
        {
            SoundEffectManager.inst.PlaySoundClip(player.SuperJumpSfx, player.transform, 1f);
        }
    }

    public override void StateCheck(PlayerController player)
    {
        // Check transitions
        // Possible states to switch to:
        // Grounded, Falling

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

        player.SignalScoreActionPerSecond(ScoringActions.Ascend);
    }

    public override void StateExit(PlayerController player)
    {
        
    }
}
