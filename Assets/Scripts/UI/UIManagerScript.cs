using UnityEngine;
using UnityEngine.UI;

public class UIManagerScript : MonoBehaviour
{
    [Header("Main Menu Panels")]
    public GameObject MainMenuPanel;
    public GameObject SettingsPanel;
    public GameObject CreditsPanel;

    [Header("Settings Panels")]
    public GameObject AudioPanel;
    public GameObject ControlsPanel;
    public GameObject SubtitlesPanel;
    public GameObject GuidePanel;

    [Header("Audio Sliders")]
    public Slider bgmSlider;
    public Slider sfxSlider;
    public Slider voiceSlider;

    [Header("F2 Toggle Buttons")]
    public GameObject[] toggleButtons; // drag your 4 buttons here in the Inspector
    private bool buttonsVisible = false;

    void Start()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        
        if (MainMenuPanel != null) MainMenuPanel.SetActive(true);
        if (SettingsPanel != null) SettingsPanel.SetActive(false);
        if (CreditsPanel != null) CreditsPanel.SetActive(false);

        if (AudioManager.Instance != null)
        {
            if (bgmSlider != null)
            {
                bgmSlider.value = AudioManager.Instance.GetBGMVolume();
                bgmSlider.onValueChanged.AddListener(AudioManager.Instance.SetBGMVolume);
            }
            if (sfxSlider != null)
            {
                sfxSlider.value = AudioManager.Instance.GetSFXVolume();
                sfxSlider.onValueChanged.AddListener(AudioManager.Instance.SetSFXVolume);
            }
            if (voiceSlider != null)
            {
                voiceSlider.value = AudioManager.Instance.GetVoiceVolume();
                voiceSlider.onValueChanged.AddListener(AudioManager.Instance.SetVoiceVolume);
            }
        }
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.F2))
        {
            buttonsVisible = !buttonsVisible;

            foreach (GameObject button in toggleButtons)
            {
                if (button != null) button.SetActive(buttonsVisible);
            }
        }
    }

    public void SettingsPressed()
    {
        if (SettingsPanel != null) SettingsPanel.SetActive(true);
        if (MainMenuPanel != null) MainMenuPanel.SetActive(false);
    }

    public void AudioPressed()
    {
        if (AudioPanel != null) AudioPanel.SetActive(true);
        if (ControlsPanel != null) ControlsPanel.SetActive(false);
        if (SubtitlesPanel != null) SubtitlesPanel.SetActive(false);
        if (GuidePanel != null) GuidePanel.SetActive(false);
    }

    public void ControlsPressed()
    {
        if (AudioPanel != null) AudioPanel.SetActive(false);
        if (ControlsPanel != null) ControlsPanel.SetActive(true);
        if (SubtitlesPanel != null) SubtitlesPanel.SetActive(false);
        if (GuidePanel != null) GuidePanel.SetActive(false);
    }

    public void SubtitlesPressed()
    {
        if (AudioPanel != null) AudioPanel.SetActive(false);
        if (ControlsPanel != null) ControlsPanel.SetActive(false);
        if (SubtitlesPanel != null) SubtitlesPanel.SetActive(true);
        if (GuidePanel != null) GuidePanel.SetActive(false);
    }

    public void GuidePressed()
    {
        if (AudioPanel != null) AudioPanel.SetActive(false);
        if (ControlsPanel != null) ControlsPanel.SetActive(false);
        if (SubtitlesPanel != null) SubtitlesPanel.SetActive(false);
        if (GuidePanel != null) GuidePanel.SetActive(true);
    }

    public void CreditsPressed()
    {
        if (CreditsPanel != null) CreditsPanel.SetActive(true);
        if (MainMenuPanel != null) MainMenuPanel.SetActive(false);
    }

    public void BackPressed()
    {
        if (SettingsPanel != null) SettingsPanel.SetActive(false);
        if (CreditsPanel != null) CreditsPanel.SetActive(false);
        if (MainMenuPanel != null) MainMenuPanel.SetActive(true);
    }

    public void GoToScene(int sceneIndex)
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.GoToSceneIndex(sceneIndex);
        }
    }

    public void QuitPressed()
    {
        Application.Quit();
    }
}