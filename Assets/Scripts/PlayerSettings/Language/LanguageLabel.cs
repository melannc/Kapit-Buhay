using TMPro;
using UnityEngine;

public class LanguageLabel : MonoBehaviour
{
    public TMP_Text label;

    void Awake()
    {
        if (label == null) label = GetComponent<TMP_Text>();
    }

    void OnEnable()
    {
        LanguageSettings.OnChanged += Refresh;
        Refresh();   // show the correct language as soon as the menu opens
    }

    void OnDisable()
    {
        LanguageSettings.OnChanged -= Refresh;
    }

    void Refresh()
    {
        label.text = "The subtitles are currently in " + LanguageSettings.Current;
    }
}