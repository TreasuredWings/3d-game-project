using UnityEngine;
using TMPro;

public class UIManager : MonoBehaviour
{
    public static UIManager inst;

    public string[] StyleNames;

    [Header("Canvas Object References")]
    public PlayerController Player;
    public TextMeshProUGUI StyleIndicator;
    public TextMeshProUGUI StyleRank;
    public TextMeshProUGUI StylePoints;
    public TextMeshProUGUI Speedometer;

    // Private variables
    private int _displayedStyle = -1;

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

    public void UpdateStyleMeter(int newPoints, string newRank)
    {
        StylePoints.text = newPoints.ToString();
        StyleRank.text = newRank;
    }

    public void UpdateSpeedometer(float speed)
    {
        Speedometer.text = speed.ToString("F2");
    }

    void Awake()
    {
        inst = this;
    }

    // Update is called once per frame
    void Update()
    {
        if (Player.CurrentStyle != _displayedStyle)
        {
            ChangeStyle(Player.CurrentStyle);
        }

        UpdateSpeedometer(Player.CurrentSpeed);
    }
}
