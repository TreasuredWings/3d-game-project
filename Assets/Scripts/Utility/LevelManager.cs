using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelManager : MonoBehaviour
{
    public static LevelManager inst;

    [Header("Level Details")]
    public string LevelNumber = "1";
    public string LevelName = "Default";
    public string LevelDescription = "This is a default description for a level. Good luck!";

    [Header("Time Ranks, from C to S")]
    public float[] TimeRanks = {30f, 20f, 15f, 10f};

    [Header("Style Ranks, from C to S")]
    public int[] StyleRanks = {100, 300, 500, 1000};

    [Header("Player Settings")]
    public bool[] EnabledStyles = {true, true, true, true};
    public bool EnableGroundRefresh = true;

    [Header("Object References")]
    public PlayerController Player;
    public CameraController Camera;
    public GameObject StartCanvasObj;
    public GameObject GameHudObj;
    public GameObject EndCanvasObj;

    // Hide the start screen, unfreeze the game, start the timer
    public void BeginLevel()
    {
        SetCanvas(1);
        Time.timeScale = 1;
        InputManager.inst.LockCursor();
        Camera.LookEnabled = true;
        Player.EnablePlayer();
        Timer.inst.StartTimer();
    }

    // Stop the timer, freeze the game (?), show the end screen, grade the player
    public void FinishLevel()
    {
        // End the player's current combo
        StyleGrader.inst.ActionPerformed(ScoringActions.Land);

        // Stop the timer, freeze the game, show the end screen
        Timer.inst.EndTimer();
        Player.DisablePlayer();
        Camera.LookEnabled = false;
        InputManager.inst.UnlockCursor();
        Time.timeScale = 0;
        SetCanvas(2);

        // Grading the player
        int finalRank = (Timer.inst.TimeRank + StyleGrader.inst.StyleRank) / 2;

        // Tell the end screen script to update itself
        EndScreen.inst.UpdateResults(finalRank);
    }

    public void RestartLevel()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    private void SetCanvas(int target)
    {
        StartCanvasObj.SetActive(false);
        GameHudObj.SetActive(false);
        EndCanvasObj.SetActive(false);
        switch (target)
        {
            case 0:
                StartCanvasObj.SetActive(true);
                break;
            default:
            case 1:
                GameHudObj.SetActive(true);
                break;
            case 2:
                EndCanvasObj.SetActive(true);
                break;
        }
    }

    void Awake()
    {
        inst = this;
    }

    void Start()
    {
        SetCanvas(0);
        StartScreen.inst.UpdateIntro();
        Camera.LookEnabled = false;
        InputManager.inst.UnlockCursor();
        Time.timeScale = 0;
    }
}
