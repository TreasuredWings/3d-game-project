using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class LevelManager : MonoBehaviour
{
    public static LevelManager inst;

    [Header("Debug Toggle")]
    public bool IsTestLevel = false;

    [Header("Level Details")]
    public int LevelNumber = 1;
    public string LevelName = "Default";
    public string LevelDescription = "This is a default description for a level. Good luck!";
    public bool KillAllEnemies = false;
    public bool CollectAllGems = false;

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
    public Goal GoalRef;
    public Timer TimerRef;
    public StyleGrader StyleGraderRef;
    public GameObject StartCanvasObj;
    public GameObject GameHudObj;
    public GameObject EndCanvasObj;
    public GameObject PauseCanvasObj;
    public GameObject DeadCanvasObj;
    public AudioClip Victory;

    // Hidden publics
    public int EnemyCount {get; private set;} = 0;
    public int GemCount {get; private set;} = 0;

    public float BestTime {get; private set;} = 0f;
    public int BestTimeGrade {get; private set;} = 0;
    public int BestScore {get; private set;} = 0;
    public int BestScoreGrade {get; private set;} = 0;
    public int BestFinalGrade {get; private set;} = 0;

    private StartScreen _startScreen;
    private EndScreen _endScreen;

    private string _timeKey;
    private string _timeGradeKey;
    private string _scoreKey;
    private string _scoreGradeKey;
    private string _finalGradeKey;

    // Hide the start screen, unfreeze the game, start the timer
    public void BeginLevel()
    {
        Debug.Log("Was clicked");
        GameManager.inst.State = GameState.Game;
        SetCanvas(1);
        Time.timeScale = 1;
        InputManager.inst.LockCursor();
        Camera.LookEnabled = true;
        Player.EnablePlayer();
        if (TimerRef != null) TimerRef.StartTimer();
        CheckGoal();
    }

    // Stop the timer, freeze the game, show the end screen, grade the player
    public void FinishLevel()
    {
        // End the player's current combo, stop the timer, freeze the game, show the end screen
        GameManager.inst.State = GameState.Menu;
        if (StyleGraderRef != null) StyleGraderRef.ActionPerformed(ScoringActions.Land);
        if (TimerRef != null) TimerRef.EndTimer();
        Player.DisablePlayer();
        Camera.LookEnabled = false;
        InputManager.inst.UnlockCursor();
        Time.timeScale = 0;
        SetCanvas(2);

        // Grading the player
        int finalTimeRank = 4;
        if (TimerRef != null) finalTimeRank = TimerRef.TimeRank;
        int finalStyleRank = 4;
        if (StyleGraderRef != null) finalStyleRank = StyleGraderRef.StyleRank;
        int finalRank = (finalTimeRank + finalStyleRank) / 2;

        // Compare against previous records
        if ( (PlayerPrefs.HasKey(_timeKey) && PlayerPrefs.GetFloat(_timeKey) > TimerRef.CurrentTime) || (!PlayerPrefs.HasKey(_timeKey)) )
        {
            BestTime = TimerRef.CurrentTime;
            BestTimeGrade = finalTimeRank;
            PlayerPrefs.SetFloat(_timeKey, BestTime);
            PlayerPrefs.SetInt(_timeGradeKey, BestTimeGrade);
        }

        if ( (PlayerPrefs.HasKey(_scoreKey) && PlayerPrefs.GetInt(_scoreKey) < StyleGraderRef.GetScoreInt()) || (!PlayerPrefs.HasKey(_scoreKey)) )
        {
            BestScore = StyleGraderRef.GetScoreInt();
            BestScoreGrade = finalStyleRank;
            PlayerPrefs.SetInt(_scoreKey, BestScore);
            PlayerPrefs.SetInt(_scoreGradeKey, BestScoreGrade);
        }

        if ( (PlayerPrefs.HasKey(_finalGradeKey) && PlayerPrefs.GetInt(_finalGradeKey) < finalRank) || (!PlayerPrefs.HasKey(_finalGradeKey)) )
        {
            BestFinalGrade = finalRank;
            PlayerPrefs.SetInt(_finalGradeKey, BestFinalGrade);
        }

        // Tell the end screen script to update itself
        _endScreen.UpdateResults(finalRank);

        // Tell the game manager to unlock the next level
        GameManager.inst.UnlockLevel(LevelNumber + 1);

        if (SoundEffectManager.inst)
        {
            SoundEffectManager.inst.PlaySoundClip(Victory, transform, 1f);
        }
    }

    public void EnemyKilled()
    {
        EnemyCount--;
        if (KillAllEnemies)
        {
            CheckGoal();
        }
    }

    public void GemCollected()
    {
        GemCount--;
        if (CollectAllGems)
        {
            CheckGoal();
        }
    }

    public void CheckGoal()
    {
        if (EnemyCount <= 0 && GemCount <= 0)
        {
            if (GoalRef) GoalRef.OpenGoal();
        }
    }

    public void RestartLevel()
    {
        GameManager.inst.LoadSpecificLevel(LevelNumber);
    }

    public void NextLevel()
    {
        GameManager.inst.LoadNextLevel();
    }

    public void ReturnToLevelSelect()
    {
        GameManager.inst.ReturnToLevelSelect();
    }

    public void PauseGame()
    {
        GameManager.inst.State = GameState.Menu;
        Camera.LookEnabled = false;
        InputManager.inst.UnlockCursor();
        Time.timeScale = 0;
        SetCanvas(3);
    }

    public void ResumeGame()
    {
        GameManager.inst.State = GameState.Game;
        SetCanvas(1);
        Time.timeScale = 1;
        InputManager.inst.LockCursor();
        Camera.LookEnabled = true;
    }

    // Handles the logic for failing the level
    public void Failed()
    {
        GameManager.inst.State = GameState.Menu;
        SetCanvas(4);
        Camera.LookEnabled = false;
        InputManager.inst.UnlockCursor();
    }

    // Change which canvas is active
    private void SetCanvas(int target)
    {
        StartCanvasObj.SetActive(false);
        GameHudObj.SetActive(false);
        EndCanvasObj.SetActive(false);
        PauseCanvasObj.SetActive(false);
        DeadCanvasObj.SetActive(false);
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
            case 3:
                PauseCanvasObj.SetActive(true);
                break;
            case 4:
                DeadCanvasObj.SetActive(true);
                break;
        }
    }

    void Awake()
    {
        inst = this;
    }

    void Start()
    {
        // Warning messages
        if (Player == null)
        {
            Debug.LogError("Error: LevelManager has no reference to a PlayerController!");
        }
        if (TimerRef == null)
        {
            Debug.LogWarning("Warning: LevelManager has no reference to a Timer. This level will not be timed.");
        }
        if (StyleGraderRef == null)
        {
            Debug.LogWarning("Warning: LevelManager has no reference to a StyleGrader. This level will not be scored.");
        }

        GameManager.inst.CurrentLevel = LevelNumber;
        GameManager.inst.State = GameState.Menu;
        
        // Initialize 
        if (IsTestLevel)
        {
            InputManager.inst.LockCursor();
            Camera.LookEnabled = true;
            Player.EnablePlayer();
            GameManager.inst.State = GameState.Game;
            return;
        }

        _startScreen = StartCanvasObj.GetComponent<StartScreen>();
        _endScreen = EndCanvasObj.GetComponent<EndScreen>();

        // Set usable styles
        Player.UsableStyles = EnabledStyles;

        // Checking for level conditions
        if (KillAllEnemies)
        {
            GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemies");
            EnemyCount = enemies.Count();
        }
        
        if (CollectAllGems)
        {
            GameObject[] gems = GameObject.FindGameObjectsWithTag("Gems");
            GemCount = gems.Count();
        }

        // If goal is required, lock the goal
        if (KillAllEnemies || CollectAllGems)
        {
            if (GoalRef) GoalRef.LockGoal();
        }

        // Pull the player's best times if they exist
        bool played = false;
        _timeKey = "Level" + LevelNumber + "Time";
        _scoreKey = "Level" + LevelNumber + "Score";
        _timeGradeKey = "Level" + LevelNumber + "TimeGrade";
        _scoreGradeKey = "Level" + LevelNumber + "ScoreGrade";
        _finalGradeKey = "Level" + LevelNumber + "FinalGrade";
        if (PlayerPrefs.HasKey(_timeKey) && PlayerPrefs.HasKey(_scoreKey))
        {
            played = true;
            BestTime = PlayerPrefs.GetFloat(_timeKey);
            BestTimeGrade = PlayerPrefs.GetInt(_timeGradeKey);
            BestScore = PlayerPrefs.GetInt(_scoreKey);
            BestScoreGrade = PlayerPrefs.GetInt(_scoreGradeKey);
            BestFinalGrade = PlayerPrefs.GetInt(_finalGradeKey);
        }

        SetCanvas(0);
        _startScreen.UpdateIntro(played);
        Camera.LookEnabled = false;
        InputManager.inst.UnlockCursor();
        Time.timeScale = 0;
    }
}
