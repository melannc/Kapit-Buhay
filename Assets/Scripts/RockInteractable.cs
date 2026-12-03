using UnityEngine;

public class RockInteractable : MonoBehaviour, IInteractable
{
    public GameObject promptPanel;

    public void OnPlayerEnter()
    {
        Debug.Log("Rock nearby");
        if (promptPanel != null)
            promptPanel.SetActive(true);
    }

    public void OnPlayerExit()
    {
        if (promptPanel != null)
            promptPanel.SetActive(false);
    }

    public void Interact()
    {
        Debug.Log("Rock interacted — starting minigame");

        if (promptPanel != null)
            promptPanel.SetActive(false);

        FindFirstObjectByType<TotoMovementSc>().enabled = false;
        FindFirstObjectByType<ConstructionMinigameScript>().StartMinigame();
    }
}