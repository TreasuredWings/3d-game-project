using UnityEngine;

public class PlayerIdle : IPlayerState
{
    public PlayerIdle()
    {
        // Initialization
    }

    public override void StateEnter(PlayerController player)
    {
        // Do animation calls
        //Debug.Log("PlayerIdle state entered");
    }

    public override void StateCheck(PlayerController player)
    {
        // If the left stick is tilted
        // Go to the moving state
        if (player.MoveInputActive)
        {
            player.SwitchSubState(new PlayerRunning());
            return;
        }
    }

    public override void StateUpdate(PlayerController player)
    {
        // By default, apply deceleration to speed
        float _appliedAccel = -player.Deceleration;
        // If the player is in the air, do not decelerate them
        if (!player.Controller.isGrounded)
        {
            _appliedAccel = 0;
        }
        player.CurrentSpeed += _appliedAccel * Time.deltaTime;
        player.CurrentSpeed = Mathf.Max(player.CurrentSpeed, 0f);
    }

    public override void StateExit(PlayerController player)
    {
        // Not sure what to do here
    }
}
