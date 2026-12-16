using UnityEngine;

public class PlayerStomping : IPlayerState
{
    private bool _landed = false;

    public PlayerStomping()
    {
        
    }

    public override void StateEnter(PlayerController player)
    {
        player.StompCount--;
        player.VerticalSpeed = -player.StompSpeed;
        player.CurrentSpeed = 0f;
        player.Immune = true;
        player.SignalScoreAction(ScoringActions.Stomp);
        
        if (SoundEffectManager.inst)
        {
            SoundEffectManager.inst.PlaySoundClip(player.StompSfx, player.transform, 1f);
        }
    }

    public override void StateCheck(PlayerController player)
    {
        if (player.JumpActive)
        {
            player.SwitchState(new PlayerJumping());
            return;
        }

        if (player.Controller.isGrounded)
        {
            _landed = true;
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
        player.Immune = false;
        if (_landed)
        {
            player.SpawnObject(player.StompWave);
            if (SoundEffectManager.inst)
            {
                SoundEffectManager.inst.PlaySoundClip(player.StompLandSfx, player.transform, 1f);
            }
        }
    }
}
