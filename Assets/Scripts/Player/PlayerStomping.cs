using UnityEngine;

public class PlayerStomping : IPlayerState
{
    public PlayerStomping()
    {
        
    }

    public override void StateEnter(PlayerController player)
    {
        player.StompCount--;
        player.VerticalSpeed = -player.StompSpeed;
        player.CurrentSpeed = 0f;
        player.SetImmunity(true);
        player.SignalScoreAction(ScoringActions.Stomp);
    }

    public override void StateCheck(PlayerController player)
    {
        if (player.JumpActive)
        {
            player.SwitchState(new PlayerJumping());
        }

        if (player.Controller.isGrounded)
        {
            player.SwitchState(new PlayerGrounded());
            return;
        }
    }

    public override void StateUpdate(PlayerController player)
    {
        player.SignalScoreActionPerSecond(ScoringActions.Stomp);
    }

    public override void StateExit(PlayerController player)
    {
        player.SetImmunity(false);
    }
}
