using UnityEngine;
using UnityEngine.SceneManagement;

public class OnEnterNextPhase : MonoBehaviour, IInteractable
{

    public void OnPlayerEnter()
    {
        GameManager.Instance.LoadNextScene();
    }

    public void OnPlayerExit()
    {
        Debug.Log("Exited cylinder");
    }

    public void Interact()
    {
        Debug.Log("Interacted with cylinder");
    }
}