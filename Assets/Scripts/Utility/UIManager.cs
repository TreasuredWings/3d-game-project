using UnityEngine;
using TMPro;

public class UIManager : MonoBehaviour
{
    public static UIManager inst;

    public string[] StyleNames;

    [Header("Canvas Object References")]
    public TextMeshProUGUI StyleIndicator;

    public void ChangeStyle(int newStyle)
    {
        int styleNum = newStyle + 1;
        string newText = "Style " + styleNum.ToString() + ": " + StyleNames[newStyle];
        StyleIndicator.text = newText;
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
