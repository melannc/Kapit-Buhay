using UnityEngine;

[System.Serializable]
public class SubtitleEntry
{
    public float time;

    [TextArea(2, 5)]
    public string text;      // existing field = Tagalog, untouched

    [TextArea(2, 5)]
    public string english;   // new field

    public string GetText(Language lang)
    {
        if (lang == Language.English && !string.IsNullOrEmpty(english))
            return english;

        // Tagalog selected, or no English written yet -> use the original line
        return text;
    }
}