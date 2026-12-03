using UnityEngine;

public class LanguageSelector : MonoBehaviour
{
    public void SetEnglish() => LanguageSettings.Current = Language.English;
    public void SetFilipino() => LanguageSettings.Current = Language.Filipino;
}