using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class InGameUIManager : MonoBehaviour
{
    public GameObject pauseUI;
    public GameObject settingsUI;

    [Header("Hunger Bar, Kariton HP, Morality")]
    public Slider hungerBar;
    public Slider karitonHPBar;
    public Slider moralityBar;

    [Header("Audio Settings")]
    public Slider bgmSlider;
    public Slider sfxSlider;
    public Slider voiceSlider;

    private bool isPaused = false;
    private Transform player;
    private TotoMovementSc playerMovement;

    public void Start()
    {
        pauseUI.SetActive(false);
        GameState.IsPaused = false;

        playerMovement = FindFirstObjectByType<TotoMovementSc>();
        if (playerMovement != null) player = playerMovement.transform;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        if (hungerBar != null)
        {
            hungerBar.minValue = 0;
            hungerBar.maxValue = 100;
        }

        if (karitonHPBar != null)
        {
            karitonHPBar.minValue = 0;
            karitonHPBar.maxValue = 100;
        }
        if (moralityBar != null)
        {
            moralityBar.minValue = 0;
            moralityBar.maxValue = 100;
        }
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

    void OnDestroy()
    {
        // never leave the flag stuck on when the scene unloads
        GameState.IsPaused = false;
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape) && !GameState.InputLocked)
            TogglePause();

        if (Time.timeScale == 0) return;

        // Hunger and Kariton HP bars are now driven (smoothly) by PlayerMetersVaklue.
        // Morality is still set directly here.
        if (moralityBar != null && GameManager.Instance != null)
            moralityBar.value = GameManager.Instance.morality;
    }

    // ── Pause ─────────────────────────────────────────────────

    public void TogglePause()
    {
        isPaused = !isPaused;
        GameState.IsPaused = isPaused;

        if (isPaused)
        {
            Time.timeScale = 0;
            pauseUI.SetActive(true);
            settingsUI.SetActive(false);
        }
        else
        {
            Time.timeScale = 1;
            pauseUI.SetActive(false);
            settingsUI.SetActive(false);
        }

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void Continue()
    {
        isPaused = false;
        GameState.IsPaused = false;
        Time.timeScale = 1;
        pauseUI.SetActive(false);
        settingsUI.SetActive(false);
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void Settings()
    {
        settingsUI.SetActive(true);
        pauseUI.SetActive(false);
    }

    public void BackToPause()
    {
        settingsUI.SetActive(false);
        pauseUI.SetActive(true);
    }

    public void GoToMainMenu()
    {
        isPaused = false;
        GameState.IsPaused = false;
        Time.timeScale = 1;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        GameManager.Instance.ResetSequence();
        UnityEngine.SceneManagement.SceneManager.LoadScene("MainScene3");
    }

    public void GoToNextScene()
    {
        GameState.IsPaused = false;
        Time.timeScale = 1;
        GameManager.Instance.LoadNextScene();
    }

    public void GoToPreviousScene()
    {
        GameState.IsPaused = false;
        GameManager.Instance.ReturnFromMinigame();
    }
}

// using System.Collections;
// using UnityEngine;
// using UnityEngine.UI;

// public class InGameUIManager : MonoBehaviour
// {
//     public GameObject pauseUI;
//     public GameObject settingsUI;

//     [Header("Hunger Bar, Kariton HP, Morality")]
//     public Slider hungerBar;
//     public Slider karitonHPBar;
//     public Slider moralityBar;

//     [Header("Audio Settings")]
//     public Slider bgmSlider;
//     public Slider sfxSlider;
//     public Slider voiceSlider;

//     private bool isPaused = false;
//     private Transform player;
//     private TotoMovementSc playerMovement;

//     public void Start()
//     {
//         pauseUI.SetActive(false);

//         playerMovement = FindFirstObjectByType<TotoMovementSc>();
//         if (playerMovement != null) player = playerMovement.transform;

//         Cursor.lockState = CursorLockMode.None;
//         Cursor.visible = true;

//         if (hungerBar != null)
//         {
//             hungerBar.minValue = 0;
//             hungerBar.maxValue = 100;
//         }

//         if (karitonHPBar != null)
//         {
//             karitonHPBar.minValue = 0;
//             karitonHPBar.maxValue = 100;
//         }
//         if (moralityBar != null)
//         {
//             moralityBar.minValue = 0;
//             moralityBar.maxValue = 100;
//         }
//         if (AudioManager.Instance != null)
//         {
//             if (bgmSlider != null)
//             {
//                 bgmSlider.value = AudioManager.Instance.GetBGMVolume();
//                 bgmSlider.onValueChanged.AddListener(AudioManager.Instance.SetBGMVolume);
//             }
//             if (sfxSlider != null)
//             {
//                 sfxSlider.value = AudioManager.Instance.GetSFXVolume();
//                 sfxSlider.onValueChanged.AddListener(AudioManager.Instance.SetSFXVolume);
//             }
//             if (voiceSlider != null)
//             {
//                 voiceSlider.value = AudioManager.Instance.GetVoiceVolume();
//                 voiceSlider.onValueChanged.AddListener(AudioManager.Instance.SetVoiceVolume);
//             }
//         }
//     }

//     void Update()
//     {
//         if (Input.GetKeyDown(KeyCode.Escape))
//             TogglePause();

//         if (Time.timeScale == 0) return;

//         if (hungerBar != null && GameManager.Instance != null)
//             hungerBar.value = GameManager.Instance.hunger;

//         if (karitonHPBar != null && GameManager.Instance != null)
//             karitonHPBar.value = GameManager.Instance.karitonHP;

//         if (moralityBar != null && GameManager.Instance != null)
//             moralityBar.value = GameManager.Instance.morality;
//     }

//     // ── Pause ─────────────────────────────────────────────────

//     public void TogglePause()
//     {
//         isPaused = !isPaused;

//         if (isPaused)
//         {
//             Time.timeScale = 0;
//             pauseUI.SetActive(true);
//             settingsUI.SetActive(false);
//         }
//         else
//         {
//             Time.timeScale = 1;
//             pauseUI.SetActive(false);
//             settingsUI.SetActive(false);
//         }

//         Cursor.lockState = CursorLockMode.None;
//         Cursor.visible = true;
//     }

//     public void Continue()
//     {
//         isPaused = false;
//         Time.timeScale = 1;
//         pauseUI.SetActive(false);
//         settingsUI.SetActive(false);
//         Cursor.lockState = CursorLockMode.None;
//         Cursor.visible = true;
//     }

//     public void Settings()
//     {
//         settingsUI.SetActive(true);
//         pauseUI.SetActive(false);
//     }

//     public void BackToPause()
//     {
//         settingsUI.SetActive(false);
//         pauseUI.SetActive(true);
//     }

//     public void GoToMainMenu()
//     {
//         isPaused = false;
//         Time.timeScale = 1;
//         Cursor.lockState = CursorLockMode.None;
//         Cursor.visible = true;
//         GameManager.Instance.ResetSequence();
//         UnityEngine.SceneManagement.SceneManager.LoadScene("MainScene3");
//     }

//     public void GoToNextScene()
//     {
//         Time.timeScale = 1;
//         GameManager.Instance.LoadNextScene();
//     }

//     public void GoToPreviousScene()
//     {
//         GameManager.Instance.ReturnFromMinigame();
//     }
// }








// //With map, with no cursor when unpaused

// // using System.Collections;
// // using UnityEngine;
// // using UnityEngine.UI;

// // public class InGameUIManager : MonoBehaviour
// // {
// //     public GameObject pauseUI;
// //     public GameObject settingsUI;

// //     [Header("Hunger Bar, Kariton HP, Morality")]
// //     public Slider hungerBar;
// //     public Slider karitonHPBar;
// //     public Slider moralityBar;

// //     [Header("Audio Settings")]
// //     public Slider bgmSlider;
// //     public Slider sfxSlider;
// //     public Slider voiceSlider;

// //     [Header("Map")]
// //     public RectTransform minimapRect;
// //     public RectTransform fullMapRect;
// //     public RectTransform playerMarker;
// //     public Vector2 mapWorldMin = new Vector2(-100f, -100f);
// //     public Vector2 mapWorldMax = new Vector2(100f, 100f);
// //     public Vector2 fullMapSize = new Vector2(600f, 600f);
// //     public float zoomSpeed = 5f;
// //     public float minZoom = 50f;
// //     public float maxZoom = 500f;

// //     private bool isPaused = false;
// //     private bool isMapOpen = false;
// //     private Transform player;
// //     private TotoMovementSc playerMovement;
// //     private Camera minimapCamera;

// //     public void Start()
// //     {
// //         pauseUI.SetActive(false);
// //         if (fullMapRect != null) fullMapRect.gameObject.SetActive(false);

// //         playerMovement = FindFirstObjectByType<TotoMovementSc>();
// //         if (playerMovement != null) player = playerMovement.transform;

// //         MinimapCameraScript minimapCamScript = FindFirstObjectByType<MinimapCameraScript>();
// //         if (minimapCamScript != null) minimapCamera = minimapCamScript.GetComponent<Camera>();

// //         if (hungerBar != null)
// //         {
// //             hungerBar.minValue = 0;
// //             hungerBar.maxValue = 100;
// //         }

// //         if (karitonHPBar != null)
// //         {
// //             karitonHPBar.minValue = 0;
// //             karitonHPBar.maxValue = 100;
// //         }
// //         if (moralityBar != null)
// //         {
// //             moralityBar.minValue = 0;
// //             moralityBar.maxValue = 100;
// //         }
// //         if (AudioManager.Instance != null)
// //         {
// //             if (bgmSlider != null)
// //             {
// //                 bgmSlider.value = AudioManager.Instance.GetBGMVolume();
// //                 bgmSlider.onValueChanged.AddListener(AudioManager.Instance.SetBGMVolume);
// //             }
// //             if (sfxSlider != null)
// //             {
// //                 sfxSlider.value = AudioManager.Instance.GetSFXVolume();
// //                 sfxSlider.onValueChanged.AddListener(AudioManager.Instance.SetSFXVolume);
// //             }
// //             if (voiceSlider != null)
// //             {
// //                 voiceSlider.value = AudioManager.Instance.GetVoiceVolume();
// //                 voiceSlider.onValueChanged.AddListener(AudioManager.Instance.SetVoiceVolume);
// //             }
// //         }
// //     }

// //     void Update()
// //     {
// //         if (Input.GetKeyDown(KeyCode.Escape) && !isMapOpen)
// //             TogglePause();


// //         if (Time.timeScale == 0) return;

// //         if (hungerBar != null && GameManager.Instance != null)
// //             hungerBar.value = GameManager.Instance.hunger;

// //         if (karitonHPBar != null && GameManager.Instance != null)
// //             karitonHPBar.value = GameManager.Instance.karitonHP;

// //         if (moralityBar != null && GameManager.Instance != null)
// //             moralityBar.value = GameManager.Instance.morality;

// //         if (isMapOpen)
// //         {
// //             UpdatePlayerMarker();
// //             HandleZoom();
// //         }
// //     }

// //     // ── Pause ─────────────────────────────────────────────────

// //     public void TogglePause()
// //     {
// //         isPaused = !isPaused;

// //         if (isPaused)
// //         {
// //             Time.timeScale = 0;
// //             Cursor.lockState = CursorLockMode.None;
// //             Cursor.visible = true;
// //             pauseUI.SetActive(true);
// //             settingsUI.SetActive(false);
// //         }
// //         else
// //         {
// //             Time.timeScale = 1;
// //             pauseUI.SetActive(false);
// //             settingsUI.SetActive(false);
// //             StartCoroutine(UnpauseRoutine());
// //         }
// //     }

// //     IEnumerator UnpauseRoutine()
// //     {
// //         yield return new WaitForEndOfFrame();
// //         yield return new WaitForEndOfFrame();
// //         Cursor.lockState = CursorLockMode.Locked;
// //         Cursor.visible = false;
// //     }

// //     public void Continue()
// //     {
// //         isPaused = false;
// //         Time.timeScale = 1;
// //         pauseUI.SetActive(false);
// //         settingsUI.SetActive(false);
// //         StartCoroutine(UnpauseRoutine());
// //     }

// //     public void Settings()
// //     {
// //         settingsUI.SetActive(true);
// //         pauseUI.SetActive(false);
// //     }

// //     public void BackToPause()
// //     {
// //         settingsUI.SetActive(false);
// //         pauseUI.SetActive(true);
// //     }

// //     public void GoToMainMenu()
// //     {
// //         isPaused = false;
// //         Time.timeScale = 1;
// //         Cursor.lockState = CursorLockMode.None;
// //         Cursor.visible = true;
// //         GameManager.Instance.ResetSequence();
// //         UnityEngine.SceneManagement.SceneManager.LoadScene("MainScene3");
// //     }

// //     public void GoToNextScene()
// //     {
// //         Time.timeScale = 1;
// //         GameManager.Instance.LoadNextScene();
// //     }

// //     public void GoToPreviousScene()
// //     {
// //         GameManager.Instance.ReturnFromMinigame();
// //     }

// //     // ── Map ───────────────────────────────────────────────────


// //     void UpdatePlayerMarker()
// //     {
// //         if (player == null || playerMarker == null) return;

// //         float normalizedX = Mathf.InverseLerp(mapWorldMin.x, mapWorldMax.x, player.position.x);
// //         float normalizedY = Mathf.InverseLerp(mapWorldMin.y, mapWorldMax.y, player.position.z);

// //         float markerX = Mathf.Lerp(-fullMapSize.x / 2f, fullMapSize.x / 2f, normalizedX);
// //         float markerY = Mathf.Lerp(-fullMapSize.y / 2f, fullMapSize.y / 2f, normalizedY);

// //         playerMarker.anchoredPosition = new Vector2(markerX, markerY);
// //         playerMarker.rotation = Quaternion.Euler(0, 0, -player.eulerAngles.y);
// //     }

// //     void HandleZoom()
// //     {
// //         if (minimapCamera == null) return;
// //         float scroll = Input.GetAxis("Mouse ScrollWheel");
// //         if (scroll == 0f) return;
// //         minimapCamera.orthographicSize -= scroll * zoomSpeed;
// //         minimapCamera.orthographicSize = Mathf.Clamp(minimapCamera.orthographicSize, minZoom, maxZoom);
// //     }
// // }