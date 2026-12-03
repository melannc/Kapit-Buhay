using TMPro;
using UnityEngine;

public class LocalizedText : MonoBehaviour
{
    public TMP_Text target;

    [TextArea(2, 5)] public string english;
    [TextArea(2, 5)] public string tagalog;

    void Awake()
    {
        if (target == null) target = GetComponent<TMP_Text>();
    }

    void OnEnable()
    {
        LanguageSettings.OnChanged += Refresh;
        Refresh();
    }

    void OnDisable()
    {
        LanguageSettings.OnChanged -= Refresh;
    }

    void Refresh()
    {
        if (target == null) return;

        string result = (LanguageSettings.Current == Language.English) ? english : tagalog;

        // if that language is empty, leave the existing text alone so nothing goes blank
        if (!string.IsNullOrEmpty(result))
            target.text = result;
    }
}