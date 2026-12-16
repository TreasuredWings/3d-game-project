using UnityEngine;

public class PlayerDashing : IPlayerState
{
    private float _distanceDashed = 0f;
    private bool _activatedOnGround = false;

    public PlayerDashing()
    {
        
    }

    public override void StateEnter(PlayerController player)
    {
        if (player.Controller.isGrounded)
        {
            _activatedOnGround = true;
        }

        if (player.MoveInputActive)
        {
            player.transform.forward = player.IncomingMovement;
        }
        player.VerticalSpeed = 0f;
        player.DashCount--;
        player.Immune = true;
        player.SignalScoreAction(ScoringActions.Dash);

        if (SoundEffectManager.inst)
        {
            SoundEffectManager.inst.PlaySoundClip(player.DashSfx, player.transform, 1f);
        }
    }

    public override void StateCheck(PlayerController player)
    {
        // Jump cancel enabled
        if (player.JumpActive && _activatedOnGround)
        {
            player.SwitchState(new PlayerJumping());
            return;
        }

        // If you havent finished the dash, keep dashing
        if (_distanceDashed < player.DashDistance)
        {
            return;
        }

        // We know the dash is finished beyond this point

        // If you are grounded, be grounded
        if (player.Controller.isGrounded)
        {
            player.SwitchState(new PlayerGrounded());
            return;
        }

        // Default to falling
        player.SwitchState(new PlayerFalling());
    }

    public override void StateUpdate(PlayerController player)
    {
        player.CurrentSpeed = player.DashSpeed;
        _distanceDashed += player.DashSpeed * Time.deltaTime;
        player.SignalScoreActionPerSecond(ScoringActions.Dash);
    }

    public override void StateExit(PlayerController player)
    {
        player.Immune = false;
    }
}
