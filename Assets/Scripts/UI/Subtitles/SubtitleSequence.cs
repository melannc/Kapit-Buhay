using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class SubtitleSequence : MonoBehaviour
{
    public TMP_Text subtitleText;

    public List<SubtitleEntry> subtitles =
        new List<SubtitleEntry>();

    private void Start()
    {
        StartCoroutine(PlaySubtitles());
    }

    IEnumerator PlaySubtitles()
    {
        foreach (SubtitleEntry subtitle in subtitles)
        {
            subtitleText.text = subtitle.GetText(LanguageSettings.Current);

            yield return new WaitForSeconds(subtitle.time);
        }

        subtitleText.text = "";
    }
}