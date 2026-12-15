using UnityEngine;

public class PlayerDying : IPlayerState
{
    public PlayerDying()
    {
        
    }

    public override void StateEnter(PlayerController player)
    {
        // On death, spawn particles, disappear your own mesh, and stop moving or recieving inputs
        // TODO: Spawn particles here
        player.Body.SetActive(false);
    }

    public override void StateCheck(PlayerController player)
    {
        
    }

    public override void StateUpdate(PlayerController player)
    {
        
    }

    public override void StateExit(PlayerController player)
    {
        
    }
}
