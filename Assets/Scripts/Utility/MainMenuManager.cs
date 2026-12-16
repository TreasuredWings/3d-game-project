using UnityEngine;
using UnityEngine.UI;

public class MainMenuManager : MonoBehaviour
{
    public static MainMenuManager inst;

    [Header("Canvas Objects")]
    public Canvas MainMenuCanvas;
    public Canvas LevelSelectCanvas;
    public Canvas HowToPlayCanvas;
    public Canvas OptionsCanvas;
    public Canvas QuitGameCanvas;
    public Button StartButton;
    public Button LevelSelectButton;

    public void ChangeCanvas(int canvas)
    {
        MainMenuCanvas.gameObject.SetActive(false);
        LevelSelectCanvas.gameObject.SetActive(false);
        HowToPlayCanvas.gameObject.SetActive(false);
        OptionsCanvas.gameObject.SetActive(false);
        QuitGameCanvas.gameObject.SetActive(false);
        switch (canvas)
        {
            default:
            case 0:
                MainMenuCanvas.gameObject.SetActive(true);
                break;
            case 1:
                LevelSelectCanvas.gameObject.SetActive(true);
                break;
            case 2:
                HowToPlayCanvas.gameObject.SetActive(true);
                break;
            case 3:
                OptionsCanvas.gameObject.SetActive(true);
                break;
            case 4:
                QuitGameCanvas.gameObject.SetActive(true);
                break;
        }
    }

    void Awake()
    {
        inst = this;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (GameManager.inst.State == GameState.LevelSelect)
        {
            ChangeCanvas(1);
        }
        else
        {
            ChangeCanvas(0);
        }

        if (PlayerPrefs.HasKey("Progress")) {
            // Show level select instead of start
            LevelSelectButton.gameObject.SetActive(true);
            StartButton.gameObject.SetActive(false);
        }
        else
        {
            Debug.Log("Progress not found.");
            LevelSelectButton.gameObject.SetActive(false);
            StartButton.gameObject.SetActive(true);
        }
    }
}
