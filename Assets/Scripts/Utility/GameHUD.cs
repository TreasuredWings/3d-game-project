using UnityEngine;
using TMPro;
using System;

public class GameHUD : MonoBehaviour
{
    public string[] StyleNames;

    [Header("Canvas Object References")]
    public TextMeshProUGUI StyleIndicator;
    public TextMeshProUGUI TimeRank;
    public TextMeshProUGUI TimeDisplay;
    public TextMeshProUGUI StyleRank;
    public TextMeshProUGUI StylePoints;
    public TextMeshProUGUI Speedometer;

    [Header("Other Object References")]
    public PlayerController Player;

    // Private variables
    private int _displayedStyle = -1;
    private char[] _ranks = {'D','C','B','A','S'};

    public void ChangeStyle(int newStyle)
    {
        _displayedStyle = newStyle;
        int styleNum = _displayedStyle + 1;
        string newText = "Style " + styleNum.ToString() + ": ";
        if (_displayedStyle != -1)
        {
            newText += StyleNames[_displayedStyle];
        }
        else
        {
            newText += "None";
        }
        StyleIndicator.text = newText;
    }

    public void UpdateStyleDisplay(int newPoints, int newRank)
    {
        StylePoints.text = newPoints.ToString();
        StyleRank.text = _ranks[newRank].ToString();
    }

    public void UpdateSpeedometer(float speed)
    {
        Speedometer.text = speed.ToString("F2");
    }

    public void UpdateTimeDisplay(TimeSpan newTime, int newRank)
    {
        TimeDisplay.text = newTime.ToString(@"mm\:ss\.fff");
        TimeRank.text = _ranks[newRank].ToString();
    }

    // Update is called once per frame
    void Update()
    {
        if (Player.CurrentStyle != _displayedStyle)
        {
            ChangeStyle(Player.CurrentStyle);
        }
        
        //UpdateHealthDisplay (?)
        UpdateSpeedometer(Player.CurrentSpeed);
        UpdateStyleDisplay(StyleGrader.inst.GetScoreInt(), StyleGrader.inst.StyleRank);
        UpdateTimeDisplay(Timer.inst.GetTimeSpan(), Timer.inst.TimeRank);
    }
}
