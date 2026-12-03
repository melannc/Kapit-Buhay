using UnityEngine;

public enum Language { English, Filipino }

public static class LanguageSettings
{
    const string Key = "Language";
    static Language? current;

    public static event System.Action OnChanged;   // new

    public static Language Current
    {
        get
        {
            if (current == null)
                current = (Language)PlayerPrefs.GetInt(Key, (int)Language.English);
            return current.Value;
        }
        set
        {
            current = value;
            PlayerPrefs.SetInt(Key, (int)value);
            PlayerPrefs.Save();
            OnChanged?.Invoke();                   // new
        }
    }
}