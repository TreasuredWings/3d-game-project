using UnityEngine;
using TMPro;

public class UIManager : MonoBehaviour
{
    public static UIManager inst;

    public string[] StyleNames;

    [Header("Canvas Object References")]
    public TextMeshProUGUI StyleIndicator;
    public TextMeshProUGUI StyleRank;
    public TextMeshProUGUI StylePoints;
    public TextMeshProUGUI Speedometer;

    public void ChangeStyle(int newStyle)
    {
        int styleNum = newStyle + 1;
        string newText = "Style " + styleNum.ToString() + ": " + StyleNames[newStyle];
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
        
    }
}
