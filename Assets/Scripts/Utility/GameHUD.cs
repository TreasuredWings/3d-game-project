using UnityEngine;
using TMPro;
using System;
using UnityEngine.UI;

public class GameHUD : MonoBehaviour
{
    public string[] StyleNames;

    [Header("Toggles")]
    public bool ShowSpedometer = false;

    [Header("Visual References")]
    public Texture HealthFull;
    public Texture HealthEmpty;
    public ColorSetSO StyleColors;
    public ColorSetSO RankColors;

    [Header("Canvas Object References")]
    public RawImage[] HealthIcons;
    public TextMeshProUGUI StyleIndicator;
    public TextMeshProUGUI EnemyIndicator;
    public TextMeshProUGUI GemIndicator;
    public TextMeshProUGUI TimeRank;
    public TextMeshProUGUI TimeDisplay;
    public TextMeshProUGUI StyleRank;
    public TextMeshProUGUI StylePoints;
    public TextMeshProUGUI Speedometer;

    [Header("Other Object References")]
    public PlayerController Player;
    public Timer TimerRef;
    public StyleGrader StyleGraderRef;

    // Private variables
    private int _displayedStyle = -1;
    private char[] _ranks = {'D','C','B','A','S'};
    private bool _enemiesDone = false;
    private bool _gemsDone = false;

    public void ChangeStyle(int newStyle)
    {
        _displayedStyle = newStyle;
        string newText;
        if (_displayedStyle != -1)
        {
            newText = StyleNames[_displayedStyle];
        }
        else
        {
            newText = "None";
        }
        StyleIndicator.text = newText;
        if (newStyle == -1)
        {
            StyleIndicator.color = Color.black;
        }
        else
        {
            StyleIndicator.color = StyleColors.Color[_displayedStyle + 1];
        }
    }

    public void UpdateStyleDisplay(int newPoints, int newRank)
    {
        StylePoints.text = newPoints.ToString();
        StyleRank.text = _ranks[newRank].ToString();
        StyleRank.color = RankColors.Color[newRank];
    }

    public void UpdateHealthDisplay(int newHealth)
    {
        for (int i = 0; i < 3; i++)
        {
            if (i < newHealth)
            {
                HealthIcons[i].texture = HealthFull;
                HealthIcons[i].color = StyleColors.Color[_displayedStyle + 1];
            }
            else
            {
                HealthIcons[i].texture = HealthEmpty;
            }
        }
    }

    public void UpdateSpeedometer(float speed)
    {
        Speedometer.text = speed.ToString("F2");
    }

    public void UpdateTimeDisplay(TimeSpan newTime, int newRank)
    {
        TimeDisplay.text = newTime.ToString(@"mm\:ss\.fff");
        TimeRank.text = _ranks[newRank].ToString();
        TimeRank.color = RankColors.Color[newRank];
    }

    public void UpdateObjectives(int enemyCount, int gemCount)
    {
        if (_enemiesDone && _gemsDone)
        {
            EnemyIndicator.text = "Exit Open!";
        }

        if (enemyCount <= 0 && !_enemiesDone)
        {
            EnemyIndicator.text = "";
            GemIndicator.rectTransform.position += new Vector3(0, -100, 0);
            _enemiesDone = true;
        }
        else if (!_enemiesDone)
        {
            EnemyIndicator.text = "Enemies: " + enemyCount;
        }

        if (gemCount <= 0 && !_gemsDone)
        {
            GemIndicator.text = "";
            _gemsDone = true;
        }
        else if (!_gemsDone)
        {
            GemIndicator.text = "Gems: " + gemCount;
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (Player.CurrentStyle != _displayedStyle)
        {
            ChangeStyle(Player.CurrentStyle);
        }
        
        UpdateHealthDisplay(Player.Health);
        UpdateObjectives(LevelManager.inst.EnemyCount, LevelManager.inst.GemCount);
        if (ShowSpedometer) UpdateSpeedometer(Player.CurrentSpeed);
        if (StyleGraderRef != null) UpdateStyleDisplay(StyleGraderRef.GetScoreInt(), StyleGraderRef.StyleRank);
        if (TimerRef != null) UpdateTimeDisplay(TimerRef.GetTimeSpan(), TimerRef.TimeRank);
    }

    void Start()
    {
        if (Player == null)
        {
            Debug.LogError("Error: GameHUD has no reference to a PlayerController!");
        }
        if (TimerRef == null)
        {
            Debug.LogWarning("Warning: GameHUD has no reference to a Timer, timer will not update.");
        }
        if (StyleGraderRef == null)
        {
            Debug.LogWarning("Warning: GameHUD has no reference to a StyleGrader, score will not update.");
        }

        Speedometer.gameObject.SetActive(ShowSpedometer);
    }
}
