using UnityEngine;

public class CylinderInteractable : MonoBehaviour, IInteractable
{
    public GameObject interactUI;
    public string minigameSceneName;

    [Header("Task Flag")]
    public string taskFlag; // type "hasEaten" or "karitonRepaired" in Inspector

    void Start()
    {
        if (GameManager.Instance == null) return;

        // Disable if task already done
        if (taskFlag == "hasEaten" && GameManager.Instance.hasEaten)
            gameObject.SetActive(false);

        if (taskFlag == "karitonRepaired" && GameManager.Instance.karitonRepaired)
            gameObject.SetActive(false);
    }

    public void OnPlayerEnter()
    {
        interactUI.SetActive(true);
    }

    public void OnPlayerExit()
    {
        interactUI.SetActive(false);
    }

    public void Interact()
    {
        Debug.Log("Interacted with cylinder");
        interactUI.SetActive(false);
        GameManager.Instance.GoToMinigame(minigameSceneName);
    }
}