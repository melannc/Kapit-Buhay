using UnityEngine;

public class WorldItem : MonoBehaviour, IInteractable
{
    public ItemData itemData;
    private GameObject promptPanel;
    private HighlightOutline highlight;

    void Start()
    {
        promptPanel = FindPromptPanel();
        if (promptPanel != null)
            promptPanel.SetActive(false);

        highlight = GetComponent<HighlightOutline>();
    }

    public void OnPlayerEnter()
    {
        if (!this.enabled) return;
        Debug.Log($"Player entered trigger for {itemData.itemName}");

        if (promptPanel == null)
            promptPanel = FindPromptPanel();

        if (promptPanel != null)
        {
            promptPanel.SetActive(true);
        }
        else
        {
            Debug.LogWarning("InteractPickup object not found in scene.");
        }

        if (highlight != null)
            highlight.SetHighlight(true);
    }

    private GameObject FindPromptPanel()
    {
        GameObject found = GameObject.Find("InteractPickup");
        if (found != null)
            return found;

        foreach (Transform t in Resources.FindObjectsOfTypeAll<Transform>())
        {
            if (t.name == "InteractPickup" && t.gameObject.scene.isLoaded)
                return t.gameObject;
        }

        return null;
    }

    public void OnPlayerExit()
    {
        Debug.Log($"Player exited trigger for {itemData.itemName}");
        if (!this.enabled) return;
        if (promptPanel != null)
            promptPanel.SetActive(false);

        if (highlight != null)
            highlight.SetHighlight(false);
    }

    public void Interact()
    {
        if (!this.enabled) return;
        if (itemData == null)
        {
            Debug.LogWarning("No ItemData assigned!");
            return;
        }

        GlobalInventory.Instance.AddItem(itemData);
        Debug.Log($"Picked up {itemData.itemName}");

        if (promptPanel != null)
            promptPanel.SetActive(false);

        // Clear detector reference before destroying
        PlayerTriggerDetector detector = FindFirstObjectByType<PlayerTriggerDetector>();
        if (detector != null) detector.UnlockInteractable();

        Destroy(gameObject);
    }
}