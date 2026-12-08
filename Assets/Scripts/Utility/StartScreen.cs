using TMPro;
using UnityEngine;

public class StartScreen : MonoBehaviour
{
    [Header("Canvas Object References")]
    public TextMeshProUGUI LevelNumber;
    public TextMeshProUGUI LevelName;
    public TextMeshProUGUI LevelDescription;

    public void UpdateIntro()
    {
        LevelNumber.text = LevelManager.inst.LevelNumber.ToString();
        LevelName.text = LevelManager.inst.LevelName;
        LevelDescription.text = LevelManager.inst.LevelDescription;
    }
}
