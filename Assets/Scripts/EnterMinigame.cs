using UnityEngine;
using UnityEngine.SceneManagement;

public class EnterMinigame : MonoBehaviour, IInteractable
{
    public GameObject interactUI;
    public string minigameScene;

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
        GameManager.Instance.GoToMinigame(minigameScene);
    }
}
