using UnityEngine;
using TMPro;

public class LevelInfoPanel : MonoBehaviour
{
    public int AssignedLevel = 1;
    public TextMeshProUGUI BestTime;
    public TextMeshProUGUI BestTimeGrade;
    public TextMeshProUGUI BestScore;
    public TextMeshProUGUI BestScoreGrade;
    public TextMeshProUGUI BestFinalGrade;
    public ColorSetSO RankColors;

    private char[] _ranks = {'D','C','B','A','S'};

    private string _timeKey;
    private string _timeGradeKey;
    private string _scoreKey;
    private string _scoreGradeKey;
    private string _finalGradeKey;

    public void UpdateRecords()
    {
        BestTime.text = Timer.ConvertToTimeString(PlayerPrefs.GetFloat(_timeKey));
        BestTimeGrade.text = _ranks[PlayerPrefs.GetInt(_timeGradeKey)].ToString();
        BestTimeGrade.color = RankColors.Color[PlayerPrefs.GetInt(_timeGradeKey)];
        BestScore.text = PlayerPrefs.GetInt(_scoreKey).ToString();
        BestScoreGrade.text = _ranks[PlayerPrefs.GetInt(_scoreGradeKey)].ToString();
        BestScoreGrade.color = RankColors.Color[PlayerPrefs.GetInt(_scoreGradeKey)];
        BestFinalGrade.text = _ranks[PlayerPrefs.GetInt(_finalGradeKey)].ToString();
        BestFinalGrade.color = RankColors.Color[PlayerPrefs.GetInt(_finalGradeKey)];
    }

    void Start()
    {
        _timeKey = "Level" + AssignedLevel + "Time";
        _scoreKey = "Level" + AssignedLevel + "Score";
        _timeGradeKey = "Level" + AssignedLevel + "TimeGrade";
        _scoreGradeKey = "Level" + AssignedLevel + "ScoreGrade";
        _finalGradeKey = "Level" + AssignedLevel + "FinalGrade";

        if (!PlayerPrefs.HasKey(_timeKey))
        {
            gameObject.SetActive(false);
            return;
        }

        UpdateRecords();
    }
}
