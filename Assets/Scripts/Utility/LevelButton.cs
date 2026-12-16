using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class LevelButton : MonoBehaviour
{
    public int AssignedLevel = 1;
    public string AssignedName = "Test";
    public TextMeshProUGUI Text;
    
    private Button _btn;

    public void Assign(int i, string n)
    {
        AssignedLevel = i;
        AssignedName = n;
        Text.text = " " + i.ToString() + " - " + n;
    }

    public void OnClicked()
    {
        Debug.Log("Button " + AssignedLevel.ToString() + " clicked");
        GameManager.inst.LoadSpecificLevel(AssignedLevel);
    }

    void Awake()
    {
        _btn = GetComponent<Button>();
    }

    void Start()
    {
        Assign(AssignedLevel, AssignedName);
        _btn.interactable = PlayerPrefs.HasKey("Progress") && PlayerPrefs.GetInt("Progress") >= AssignedLevel;
    }
}
