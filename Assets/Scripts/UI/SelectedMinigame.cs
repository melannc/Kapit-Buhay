using UnityEngine;

public class SelectedMinigame : MonoBehaviour
{
    public GameObject minigameSelectionUI;
    public GameObject selectedMinigameAssets;

    void Awake()
    {
        selectedMinigameAssets.SetActive(false);
    }
    public void EnableMarkerQuest()
    {
        Debug.Log("Selected a minigame");
        minigameSelectionUI.SetActive(false);
        selectedMinigameAssets.SetActive(true);
    }
}
