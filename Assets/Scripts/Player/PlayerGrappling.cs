using UnityEngine;

public class PlayerGrappling : IPlayerState
{
    private Vector3 _grapplePoint;
    private Vector3 _currentGrappleDir;
    private bool _hasReleased = false;

    public PlayerGrappling(Vector3 grapplePoint)
    {
        _grapplePoint = grapplePoint;
    }

    public override void StateEnter(PlayerController player)
    {
        _currentGrappleDir = (_grapplePoint - player.transform.position).normalized;
        
        player.CurrentSpeed = 0f;
        player.VerticalSpeed = 0f;
        player.LaunchVelocity = Vector3.zero;
        player.GrappleCount--;
        player.Immune = true;
        
        if (player.GrappleLine != null)
        {
            player.GrappleLine.enabled = true;
            player.GrappleLine.positionCount = 2;
        }

        player.SignalScoreAction(ScoringActions.Grapple);

        if (SoundEffectManager.inst)
        {
            SoundEffectManager.inst.PlaySoundClip(player.JumpSfx, player.transform, 1f);
        }
    }

    public override void StateCheck(PlayerController player)
    {
        float distance = Vector3.Distance(player.transform.position, _grapplePoint);

        // Allow cancelling the grapple by jumping
        if (player.JumpActive)
        {
            _hasReleased = true;
            player.SwitchState(new PlayerFalling());
            return;
        }

        if (player.CurrentStyle == 0 && player.StyleActionHeld && player.SuperJumpCount > 0)
        {
            // Super jump
            _hasReleased = true;
            player.SwitchState(new PlayerSuperJumping());
            return;
        }
        if (player.CurrentStyle == 1 && player.StyleActionPressed && player.DashCount > 0)
        {
            _hasReleased = true;
            player.SwitchState(new PlayerDashing());
            return;
        }
        if (player.CurrentStyle == 2 && player.StyleActionPressed && player.StompCount > 0)
        {
            // Stomp
            player.SwitchState(new PlayerStomping());
            return;
        }

        // Release if we reached the target point
        if (distance <= player.GrappleStopDistance)
        {
            _hasReleased = true;

            player.SwitchState(new PlayerJumping());
            return;
        }
    }

    public override void StateUpdate(PlayerController player)
    {
        _currentGrappleDir = (_grapplePoint - player.transform.position).normalized;

        // Move toward grapple point
        player.Controller.Move(_currentGrappleDir * player.GrappleSpeed * Time.deltaTime);

        // Update visual rope
        if (player.GrappleLine != null)
        {
            player.GrappleLine.SetPosition(0, player.transform.position);
            player.GrappleLine.SetPosition(1, _grapplePoint);
        }

        player.SignalScoreActionPerSecond(ScoringActions.Grapple);
    }

    public override void StateExit(PlayerController player)
    {
        if (player.GrappleLine != null)
        {
            player.GrappleLine.positionCount = 0;
            player.GrappleLine.enabled = true;
        }

        if (_hasReleased)
        {
            player.LaunchVelocity = _currentGrappleDir * player.GrappleSpeed * player.MomentumCarryMultiplier;
            //player.VerticalSpeed = _currentGrappleDir.y * player.GrappleSpeed * player.MomentumCarryMultiplier;
        }

        player.Immune = false;
    }
}
