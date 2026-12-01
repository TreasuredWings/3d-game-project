using System;
using UnityEngine;

public class PlayerRunning : IPlayerState
{
    public PlayerRunning()
    {
        
    }

    public override void StateEnter(PlayerController player)
    {
        //Debug.Log("PlayerRunning state entered");
    }

    public override void StateCheck(PlayerController player)
    {
        if (!player.MoveInputActive)
        {
            player.SwitchSubState(new PlayerIdle());
            return;
        }
    }

    public override void StateUpdate(PlayerController player)
    {
        // Rotate to face stick direction
        player.HorizontalMovement = player.IncomingMovement;
        // By default, accelerate
        float _appliedAccel = player.Acceleration;
        // If you are above the speed limit AND in the air, dont add acceleration
        if (player.CurrentSpeed > player.TopSpeed && !player.Controller.isGrounded)
        {
            _appliedAccel = -player.AirDeceleration;
        }
        // If you are above the speed limit, slow down to the speed limit
        else if (player.CurrentSpeed > player.TopSpeed)
        {
            _appliedAccel = -player.Deceleration;
        }
        player.CurrentSpeed += _appliedAccel * Time.deltaTime;
    }

    public override void StateExit(PlayerController player)
    {
        
    }
}