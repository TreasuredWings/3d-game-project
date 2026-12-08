using UnityEngine;

public class Goal : MonoBehaviour
{
    private bool _triggered = false;

    void OnTriggerEnter(Collider other)
    {
        if (!_triggered && other.gameObject.tag == "Player")
        {
            // Player reached the goal! End the level!!!
            _triggered = true;
            LevelManager.inst.FinishLevel();
        }
    }
}
