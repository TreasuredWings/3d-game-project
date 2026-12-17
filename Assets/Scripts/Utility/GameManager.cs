using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.SceneManagement;

public enum GameState {Menu, LevelSelect, Game};

public class GameManager : MonoBehaviour
{
    public static GameManager inst;

    [Header("Static Game Data")]
    public int NumberOfLevels = 10;
    public string LevelPrefix = "Level";
    public AudioMixer Mixer;

    [Header("Scene Names")]
    public string MainMenuSceneName = "MainMenuScene";
    public string EndOfGameSceneName = "CompletedScene";

    [Header("Dynamic Game Data")]
    public int CurrentLevel = 0;

    public GameState State {get; set;} = GameState.Menu;

    // Hidden publics
    // Player options
    

    public void LoadNextLevel()
    {
        string scene;
        int nextLevel = CurrentLevel + 1;
        if (nextLevel == 1 && !PlayerPrefs.HasKey("Progress"))
        {
            // If the player is starting level one and never started, put it in their save file
            PlayerPrefs.SetInt("Progress", 1);
            Debug.Log("Game has begun for this player!");
        }

        if (nextLevel > NumberOfLevels)
        {
            // DO NOT LOAD ANOTHER LEVEL
            // Instead, go to the congratulations screen
            scene = EndOfGameSceneName;
        }
        else
        {
            scene = LevelPrefix + nextLevel.ToString();
        }
        SceneManager.LoadScene(scene);
    }

    public void LoadSpecificLevel(int number)
    {
        if (number < 1 || number > NumberOfLevels)
        {
            // DO NOT LOAD SHIT
            Debug.LogError("Error: GameManager attempted to load a non-existent level! number = " + number.ToString());
            return;
        }
        string scene = LevelPrefix + number.ToString();
        SceneManager.LoadScene(scene);
    }

    public void UnlockLevel(int number)
    {
        if (!PlayerPrefs.HasKey("Progress") || PlayerPrefs.GetInt("Progress") < number)
        {
            PlayerPrefs.SetInt("Progress", number);
            Debug.Log("Level " + number.ToString() + " unlocked!"); 
        }
    }

    public void ReturnToMainMenu()
    {
        State = GameState.Menu;
        CurrentLevel = 0;
        SceneManager.LoadScene(MainMenuSceneName);
    }

    public void ReturnToLevelSelect()
    {
        State = GameState.LevelSelect;
        CurrentLevel = 0;
        SceneManager.LoadScene(MainMenuSceneName);
    }

    public void QuitGame()
    {
        Application.Quit();
    }

    // Options functions

    public void SetMasterVolume(float value)
    {
        
        Mixer.SetFloat("MasterVolume", Mathf.Log10(value) * 20f);
    }

    public void SetMusicVolume(float value)
    {
        Mixer.SetFloat("MusicVolume", Mathf.Log10(value) * 20f);
    }

    public void SetSoundEffectsVolume(float value)
    {
        Mixer.SetFloat("SoundEffectsVolume", Mathf.Log10(value) * 20f);
    }

    // Ensure that there is only one GameManager at a time.
    // If a GameManager attempts to awaken while another GameManager already
    // exists, that GameManager will delete itself.
    void Awake()
    {
        if (inst && inst != this)
        {
            Destroy(gameObject);
            return;
        }

        inst = this;
        DontDestroyOnLoad(gameObject);

        InitializeOptions();
    }

    public void InitializeOptions()
    {
        if (PlayerPrefs.HasKey("MasterVolume"))
        {
            float value = PlayerPrefs.GetFloat("MasterVolume");
            Mixer.SetFloat("MasterVolume", Mathf.Log10(value) * 20f);
        }

        if (PlayerPrefs.HasKey("MusicVolume"))
        {
            float value = PlayerPrefs.GetFloat("MusicVolume");
            Mixer.SetFloat("MusicVolume", Mathf.Log10(value) * 20f);
        }

        if (PlayerPrefs.HasKey("SoundEffectsVolume"))
        {
            float value = PlayerPrefs.GetFloat("SoundEffectsVolume");
            Mixer.SetFloat("SoundEffectsVolume", Mathf.Log10(value) * 20f);
        }

        if (!PlayerPrefs.HasKey("LookSensitivity"))
        {
            PlayerPrefs.SetFloat("LookSensitivity", 400f);
        }
    }
}
