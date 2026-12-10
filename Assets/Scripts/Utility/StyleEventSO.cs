using UnityEngine;
using UnityEngine.Events;

[CreateAssetMenu(fileName = "StyleEventSO", menuName = "Scriptable Objects/StyleEventSO")]
public class StyleEventSO : ScriptableObject
{
    public UnityEvent<ScoringActions> ActionPerformed = new UnityEvent<ScoringActions>();
    public UnityEvent<ScoringActions> PointsPerSecond = new UnityEvent<ScoringActions>();

    public void SignalAction(ScoringActions action)
    {
        ActionPerformed?.Invoke(action);
    }

    public void SignalPerSecond(ScoringActions action)
    {
        PointsPerSecond?.Invoke(action);
    }
}
