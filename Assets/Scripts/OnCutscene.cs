using UnityEngine;

public class OnCutscene : MonoBehaviour
{
    [Header("Transition Mode")]
    [Tooltip("Check this if the cutscene is part of the required main story line. Uncheck if it's for a specific minigame.")]
    public bool isMainStorySequence = true;

    [Header("Minigame Target (Only if isMainStorySequence is UNCHECKED)")]
    [Tooltip("The exact name of the minigame scene to jump to.")]
    public string minigameSceneName;

    void Start()
    {
        if (AudioManager.Instance != null) AudioManager.Instance.PauseBGM();
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    // Call this at the end of your Timeline or Animation Event!
    public void OnCutsceneFinished()
    {
        if (GameManager.Instance == null)
        {
            Debug.LogError("No GameManager found in the scene!");
            return;
        }

        if (isMainStorySequence)
        {
            // Option 1: It moves the story sequence forward automatically
            GameManager.Instance.LoadNextScene();
            Debug.Log("Cutscene ended. Loading next required sequence scene.");
        }
        else
        {
            // Option 2: It forces a detour to a specific minigame map
            if (!string.IsNullOrEmpty(minigameSceneName))
            {
                GameManager.Instance.GoToMinigame(minigameSceneName);
                Debug.Log($"Cutscene ended. Taking detour to minigame: {minigameSceneName}");
            }
            else
            {
                Debug.LogWarning("You forgot to type a minigame scene name in the Inspector!");
            }
        }
    }
}