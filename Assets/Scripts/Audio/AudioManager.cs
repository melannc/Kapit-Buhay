using UnityEngine;
using UnityEngine.Audio;
using System.Collections;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;

    [Header("Audio Mixer")]
    public AudioMixer audioMixer;

    [Header("Audio Sources")]
    public AudioSource bgmSource;
    public AudioSource sfxSource;
    public AudioSource voiceSource;

    [Header("Loudness Boost (dB added on top of the slider)")]
    [Range(-20f, 20f)] public float masterBoostDb = 0f;
    [Range(-20f, 20f)] public float bgmBoostDb = 0f;
    [Range(-20f, 20f)] public float sfxBoostDb = 20f;
    [Range(-20f, 20f)] public float voiceBoostDb = 20f;

    private const string MASTER_KEY = "MasterVolume";
    private const string BGM_KEY = "BGMVolume";
    private const string SFX_KEY = "SFXVolume";
    private const string VOICE_KEY = "VoiceVolume";

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        // Lock local component audio streams safely to max line volume
        // The mixer handles the actual scaling down!
        bgmSource.volume = 1f;
        sfxSource.volume = 1f;
        voiceSource.volume = 1f;

        LoadVolumes();
    }

    public void PlayBGM(AudioClip clip, bool loop = true)
    {
        if (clip == null || bgmSource.clip == clip) return;
        bgmSource.clip = clip;
        bgmSource.loop = loop;
        bgmSource.Play();
    }

    public void StopBGM() => bgmSource.Stop();
    public void PauseBGM() => bgmSource.Pause();
    public void ResumeBGM() => bgmSource.UnPause();

    // volume is a per-sound scale (0-1), handy for making one clip quieter
    public void PlaySFX(AudioClip clip, float volume = 1f)
    {
        if (clip == null) return;
        sfxSource.PlayOneShot(clip, Mathf.Clamp01(volume));
    }

    public void PlayVoice(AudioClip clip)
    {
        if (clip == null) return;
        voiceSource.Stop();
        voiceSource.clip = clip;
        voiceSource.Play();
    }

    public void StopVoice() => voiceSource.Stop();

    // -------------------------------------------------------
    // MIXER VOLUME CONTROLS
    // -------------------------------------------------------

    // slider value (0-1) -> decibels, plus the boost. The mixer caps at +20 dB.
    private float ToDb(float value, float boostDb)
    {
        value = Mathf.Clamp01(value);
        if (value <= 0.0001f) return -80f; // true silence at the bottom of the slider

        float db = Mathf.Log10(value) * 20f + boostDb;
        return Mathf.Clamp(db, -80f, 20f);
    }

    private float GetBoostDb(string exposedParam)
    {
        switch (exposedParam)
        {
            case "Master": return masterBoostDb;
            case "BGM": return bgmBoostDb;
            case "SFX": return sfxBoostDb;
            case "Voice": return voiceBoostDb;
            default: return 0f;
        }
    }

    public void SetMasterVolume(float value)
    {
        value = Mathf.Clamp01(value);
        audioMixer.SetFloat("Master", ToDb(value, masterBoostDb));
        PlayerPrefs.SetFloat(MASTER_KEY, value);
    }

    public void SetBGMVolume(float value)
    {
        value = Mathf.Clamp01(value);
        audioMixer.SetFloat("BGM", ToDb(value, bgmBoostDb));
        PlayerPrefs.SetFloat(BGM_KEY, value);
    }

    public void SetSFXVolume(float value)
    {
        value = Mathf.Clamp01(value);
        audioMixer.SetFloat("SFX", ToDb(value, sfxBoostDb));
        PlayerPrefs.SetFloat(SFX_KEY, value);
    }

    public void SetVoiceVolume(float value)
    {
        value = Mathf.Clamp01(value);
        audioMixer.SetFloat("Voice", ToDb(value, voiceBoostDb));
        PlayerPrefs.SetFloat(VOICE_KEY, value);
    }

    public float GetMasterVolume() => PlayerPrefs.GetFloat(MASTER_KEY, 0.5f);
    public float GetBGMVolume() => PlayerPrefs.GetFloat(BGM_KEY, 0.5f);
    public float GetSFXVolume() => PlayerPrefs.GetFloat(SFX_KEY, 0.5f);
    public float GetVoiceVolume() => PlayerPrefs.GetFloat(VOICE_KEY, 0.5f);

    void LoadVolumes()
    {
        SetMasterVolume(PlayerPrefs.GetFloat(MASTER_KEY, 0.5f));
        SetBGMVolume(PlayerPrefs.GetFloat(BGM_KEY, 0.5f));
        SetSFXVolume(PlayerPrefs.GetFloat(SFX_KEY, 0.5f));
        SetVoiceVolume(PlayerPrefs.GetFloat(VOICE_KEY, 0.5f));
    }

    // -------------------------------------------------------
    // SMART FADING CONTROLS (USING MIXER CHANNELS)
    // -------------------------------------------------------

    public void FadeOutBGM(float duration = 1f)
    {
        StopAllCoroutines();
        StartCoroutine(FadeMixerGroup("BGM", 0f, duration, true));
    }

    public void FadeInBGM(AudioClip clip, float duration = 1f)
    {
        StopAllCoroutines();
        bgmSource.clip = clip;
        bgmSource.Play();
        StartCoroutine(FadeMixerGroup("BGM", GetBGMVolume(), duration, false));
    }

    private IEnumerator FadeMixerGroup(string exposedParam, float targetVolumeValue, float duration, bool stopSourceOnComplete)
    {
        float boost = GetBoostDb(exposedParam);
        float currentVolumeValue = exposedParam == "BGM" ? GetBGMVolume() : 0.5f;

        // If fading out, we read current mixer value to sink it down smoothly
        if (targetVolumeValue == 0f)
        {
            audioMixer.GetFloat(exposedParam, out float currentDb);
            // Convert dB back into standard 0-1 float space (without the boost)
            currentVolumeValue = Mathf.Pow(10f, (currentDb - boost) / 20f);
        }

        float currentTime = 0f;

        while (currentTime < duration)
        {
            currentTime += Time.unscaledDeltaTime;
            float newVol = Mathf.Lerp(currentVolumeValue, targetVolumeValue, currentTime / duration);

            audioMixer.SetFloat(exposedParam, ToDb(newVol, boost));
            yield return null;
        }

        // Force snap final values cleanly
        audioMixer.SetFloat(exposedParam, ToDb(targetVolumeValue, boost));

        if (stopSourceOnComplete)
        {
            bgmSource.Stop();
            // Restore default mixer settings for next playback sequences
            SetBGMVolume(GetBGMVolume());
        }
    }
}