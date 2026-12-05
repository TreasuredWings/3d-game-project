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
        
        if (player.GrappleLine != null)
        {
            player.GrappleLine.positionCount = 2;
        }

        StyleGrader.inst.ActionPerformed(ScoringActions.Grapple);
    }

    public override void StateCheck(PlayerController player)
    {
        float distance = Vector3.Distance(player.transform.position, _grapplePoint);

        // Release if button is let go or if we reached the target point
        if (!player.StyleActionHeld || distance <= player.GrappleStopDistance)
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

        StyleGrader.inst.PointsPerSecond(ScoringActions.Grapple);
    }

    public override void StateExit(PlayerController player)
    {
        if (player.GrappleLine != null)
        {
            player.GrappleLine.positionCount = 0;
        }

        if (_hasReleased)
        {
            player.LaunchVelocity = _currentGrappleDir * player.GrappleSpeed * player.MomentumCarryMultiplier;
            //player.VerticalSpeed = _currentGrappleDir.y * player.GrappleSpeed * player.MomentumCarryMultiplier;
        }
    }
}
