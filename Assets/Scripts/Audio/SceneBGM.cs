using UnityEngine;

public class SceneBGM : MonoBehaviour
{
    public AudioClip bgmClip; // leave empty to resume previous BGM

    void Start()
    {
        if (AudioManager.Instance == null) return;

        if (bgmClip != null)
            AudioManager.Instance.FadeInBGM(bgmClip, 1f); // play new clip
        else
            AudioManager.Instance.ResumeBGM(); // resume paused BGM
    }
}