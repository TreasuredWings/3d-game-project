using TMPro;
using UnityEngine;

public class StartScreen : MonoBehaviour
{
    [Header("Canvas Object References")]
    public TextMeshProUGUI LevelNumber;
    public TextMeshProUGUI LevelName;
    public TextMeshProUGUI LevelDescription;
    public GameObject TimeDisplay;
    public TextMeshProUGUI GoldTime;
    public TextMeshProUGUI SilverTime;
    public TextMeshProUGUI BronzeTime;
    public TextMeshProUGUI BestTime;
    public TextMeshProUGUI BestTimeGrade;
    public GameObject ScoreDisplay;
    public TextMeshProUGUI GoldScore;
    public TextMeshProUGUI SilverScore;
    public TextMeshProUGUI BronzeScore;
    public TextMeshProUGUI BestScore;
    public TextMeshProUGUI BestScoreGrade;
    public GameObject FinalDisplay;
    public TextMeshProUGUI BestFinalGrade;
    public ColorSetSO RankColors;

    private char[] _ranks = {'D','C','B','A','S'};

    public void UpdateIntro(bool showGrades)
    {
        LevelNumber.text = LevelManager.inst.LevelNumber.ToString();
        LevelName.text = LevelManager.inst.LevelName;
        LevelDescription.text = LevelManager.inst.LevelDescription;
        if (showGrades)
        {
            TimeDisplay.SetActive(true);
            ScoreDisplay.SetActive(true);
            FinalDisplay.SetActive(true);
            GoldTime.text = Timer.ConvertToTimeString(LevelManager.inst.TimeRanks[0]);
            SilverTime.text = Timer.ConvertToTimeString(LevelManager.inst.TimeRanks[1]);
            BronzeTime.text = Timer.ConvertToTimeString(LevelManager.inst.TimeRanks[2]);
            BestTime.text = Timer.ConvertToTimeString(LevelManager.inst.BestTime);
            BestTimeGrade.text = _ranks[LevelManager.inst.BestTimeGrade].ToString();
            BestTimeGrade.color = RankColors.Color[LevelManager.inst.BestTimeGrade];
            GoldScore.text = LevelManager.inst.StyleRanks[0].ToString();
            SilverScore.text = LevelManager.inst.StyleRanks[1].ToString();
            BronzeScore.text = LevelManager.inst.StyleRanks[2].ToString();
            BestScore.text = LevelManager.inst.BestScore.ToString();
            BestScoreGrade.text = _ranks[LevelManager.inst.BestScoreGrade].ToString();
            BestScoreGrade.color = RankColors.Color[LevelManager.inst.BestScoreGrade];
            BestFinalGrade.text = _ranks[LevelManager.inst.BestFinalGrade].ToString();
            BestFinalGrade.color = RankColors.Color[LevelManager.inst.BestFinalGrade];
        }
        else
        {
            TimeDisplay.SetActive(false);
            ScoreDisplay.SetActive(false);
            FinalDisplay.SetActive(false);
        }
    }
}
