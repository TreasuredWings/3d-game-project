using UnityEngine;

public class PlayerHurt : IPlayerState
{
    private float _time = 0f;
    private Vector3 _incomingDir;

    public PlayerHurt(Vector3 incomingDir)
    {
        _incomingDir = incomingDir;
    }

    public override void StateEnter(PlayerController player)
    {
        player.Immune = true;
        player.RefreshAirUses();
        player.HorizontalMovement = _incomingDir * -1;
        player.CurrentSpeed = -player.HurtKnockback;
        player.VerticalSpeed = Mathf.Sqrt(player.HurtKnockup * 2f * player.FallingGravity);
    }

    public override void StateCheck(PlayerController player)
    {
        if (_time >= player.HurtTime)
        {
            player.SwitchState(new PlayerFalling());
        }
    }

    public override void StateUpdate(PlayerController player)
    {
        player.VerticalSpeed -= player.FallingGravity * Time.deltaTime;
        _time += Time.deltaTime;
    }

    public override void StateExit(PlayerController player)
    {
        player.Immune = false;
    }
}
