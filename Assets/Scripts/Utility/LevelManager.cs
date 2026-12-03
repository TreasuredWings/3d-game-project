using UnityEngine;

public class LevelManager : MonoBehaviour
{
    [Header("Level Details")]
    public int LevelNumber = 1;
    public string LevelName = "Default";

    [Header("Speed Ranks")]
    public float BronzeTime = 30f;
    public float SilverTime = 20f;
    public float GoldTime = 10f;
    public float SecretTime = 5f;

    [Header("Style Ranks")]
    public int BronzeStyle = 100;
    public int SilverStyle = 300;
    public int GoldStyle = 500;
    public int SecretStyle = 1000;

    [Header("Player Settings")]
    public bool[] EnabledStyles = {true, true, true, true};
    public bool EnableGroundRefresh = true;

    [Header("Component Refrences")]
    // Timer
    // Style grader
    // Start canvas
    // End canvas

    private float _bestTime = float.MaxValue;
    private int _timeGrade = 0;
    private int _styleGrade = 0;
    private int _finalGrade = 0;

    // Hide the start screen, unfreeze the game, start the timer
    public void BeginLevel()
    {
        
    }

    // Stop the timer, freeze the game (?), show the end screen, grade the player
    public void FinishLevel()
    {
        // Grading the player

    }

}
