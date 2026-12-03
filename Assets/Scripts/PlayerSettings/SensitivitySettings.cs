using UnityEngine;

public static class SensitivitySettings
{
    const string Key = "MouseSensitivity";

    public const float Min = 0.2f;
    public const float Max = 3f;

    static float? current;

    // 1 = your normal sensitivity, 0.5 = half speed, 2 = double
    public static float Multiplier
    {
        get
        {
            if (current == null)
                current = Mathf.Clamp(PlayerPrefs.GetFloat(Key, 1f), Min, Max);
            return current.Value;
        }
        set
        {
            current = Mathf.Clamp(value, Min, Max);
            PlayerPrefs.SetFloat(Key, current.Value);
        }
    }

    public static void Save()
    {
        PlayerPrefs.Save();
    }
}