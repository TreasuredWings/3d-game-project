using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SliderUnit : MonoBehaviour
{
    public string Key;
    public float Value;
    public bool Normalize = true;

    public Slider SliderRef;
    public TextMeshProUGUI ValueText;

    public void ValueChanged()
    {
        Value = SliderRef.value;
        PlayerPrefs.SetFloat(Key, Value);
        int newValue = (int) Value;
        ValueText.text = newValue.ToString();
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (PlayerPrefs.HasKey(Key))
        {
            Value = PlayerPrefs.GetFloat(Key);
            SliderRef.value = Value;
            ValueText.text = ( (int) Value ).ToString();
        }
    }
}
