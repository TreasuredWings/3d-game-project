using TMPro;
using UnityEngine;

public class EndScreen : MonoBehaviour
{
    public static EndScreen inst;

    [Header("Canvas Object References")]
    public TextMeshProUGUI FinalTimeRank;
    public TextMeshProUGUI FinalTime;
    public TextMeshProUGUI FinalStyleRank;
    public TextMeshProUGUI FinalPoints;
    public TextMeshProUGUI FinalRank;

    private char[] _ranks = {'D','C','B','A','S'};

    public void UpdateResults(int fRank)
    {
        FinalTimeRank.text = _ranks[Timer.inst.TimeRank].ToString();
        FinalTime.text = Timer.inst.GetTimeString();
        FinalStyleRank.text = _ranks[StyleGrader.inst.StyleRank].ToString();
        FinalPoints.text = StyleGrader.inst.GetScoreInt().ToString();
        FinalRank.text = _ranks[fRank].ToString();
    }

    void Awake()
    {
        inst = this;
    }
}
