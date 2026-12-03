using UnityEngine;

public class ReturnToMinigame : MonoBehaviour
{
    private bool isPlayerNearby = false;

    [Header("UI Prompt (Optional)")]
    [Tooltip("An optional canvas or text object that says 'Press F to start collecting'")]
    public GameObject interactPromptUI;

    void Start()
    {
        if (interactPromptUI != null) interactPromptUI.SetActive(false);
    }

    void Update()
    {
        // When the player is inside the zone and presses F, put them back on the rails!
        if (isPlayerNearby && Input.GetKeyDown(KeyCode.F))
        {
            if (GarbageMinigameManager.Instance != null)
            {
                // Turn 1st Person POV and auto-movement back ON
                GarbageMinigameManager.Instance.SetGameplayMode(true);
                
                // Hide the prompt since they are back in the minigame loop
                if (interactPromptUI != null) interactPromptUI.SetActive(false);
                
                Debug.Log("Re-entered the garbage collection track loop!");
            }
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            isPlayerNearby = true;
            if (interactPromptUI != null) interactPromptUI.SetActive(true);
            
            Debug.Log("At track entrance. Press [F] to grab the kariton and start the loop!");
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            isPlayerNearby = false;
            if (interactPromptUI != null) interactPromptUI.SetActive(false);
        }
    }
}