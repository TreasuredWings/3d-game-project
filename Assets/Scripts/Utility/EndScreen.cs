using TMPro;
using UnityEngine;

public class EndScreen : MonoBehaviour
{
    [Header("Canvas Object References")]
    public TextMeshProUGUI FinalTimeRank;
    public TextMeshProUGUI FinalTime;
    public TextMeshProUGUI FinalStyleRank;
    public TextMeshProUGUI FinalPoints;
    public TextMeshProUGUI FinalRank;
    public TextMeshProUGUI BestTime;
    public TextMeshProUGUI BestTimeGrade;
    public TextMeshProUGUI BestScore;
    public TextMeshProUGUI BestScoreGrade;
    public TextMeshProUGUI BestFinalGrade;
    public ColorSetSO RankColors;

    private char[] _ranks = {'D','C','B','A','S'};

    public void UpdateResults(int fRank)
    {
        FinalTimeRank.text = _ranks[Timer.inst.TimeRank].ToString();
        FinalTimeRank.color = RankColors.Color[Timer.inst.TimeRank];
        FinalTime.text = Timer.inst.GetTimeString();
        FinalStyleRank.text = _ranks[StyleGrader.inst.StyleRank].ToString();
        FinalStyleRank.color = RankColors.Color[StyleGrader.inst.StyleRank];
        FinalPoints.text = StyleGrader.inst.GetScoreInt().ToString();
        FinalRank.text = _ranks[fRank].ToString();
        FinalRank.color = RankColors.Color[fRank];

        BestTime.text = Timer.ConvertToTimeString(LevelManager.inst.BestTime);
        BestTimeGrade.text = _ranks[LevelManager.inst.BestTimeGrade].ToString();
        BestTimeGrade.color = RankColors.Color[LevelManager.inst.BestTimeGrade];
        BestScore.text = LevelManager.inst.BestScore.ToString();
        BestScoreGrade.text = _ranks[LevelManager.inst.BestScoreGrade].ToString();
        BestScoreGrade.color = RankColors.Color[LevelManager.inst.BestScoreGrade];
        BestFinalGrade.text = _ranks[LevelManager.inst.BestFinalGrade].ToString();
        BestFinalGrade.color = RankColors.Color[LevelManager.inst.BestFinalGrade];
    }
}
