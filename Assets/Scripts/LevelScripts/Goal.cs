using UnityEngine;

public class Goal : MonoBehaviour
{
    public Material OpenGoalMat;
    public Material LockedGoalMat;
    public MeshRenderer Mesh;

    private bool _triggered = false;
    private bool _open = true;

    void OnTriggerEnter(Collider other)
    {
        if (!_triggered && other.gameObject.tag == "Player" && _open)
        {
            // Player reached the goal! End the level!!!
            _triggered = true;
            LevelManager.inst.FinishLevel();
        }
    }

    public void LockGoal()
    {
        _open = false;
        Mesh.material = LockedGoalMat;
    }

    public void OpenGoal()
    {
        _open = true;
        Mesh.material = OpenGoalMat;
    }
}
