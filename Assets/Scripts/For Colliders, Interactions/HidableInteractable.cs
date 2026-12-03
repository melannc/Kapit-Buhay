using UnityEngine;

public class HidableInteractable : MonoBehaviour, IInteractable
{
    public GameObject hideInteractUI;
    public GameObject unhideInteractUI;
    public Transform hidePosition;
    public Transform player;

    public CameraController cameraController;   // drag camera here in Inspector

    private bool playerHiding = false;
    private Vector3 exitPosition;
    [SerializeField] private PlayerHideState playerHideState;

    public void OnPlayerEnter()
    {
        if (!playerHiding)
            hideInteractUI.SetActive(true);
    }

    public void OnPlayerExit()
    {
        // ignore trigger exit when player is hiding inside
        if (!playerHiding)
            hideInteractUI.SetActive(false);
    }

    public void Interact()
    {
        if (!playerHiding)
            Hide();
        else
            ExitHide();
    }

    void Hide()
    {
        exitPosition = player.position;
        SetPlayerVisible(false);

        CharacterController cc = player.GetComponent<CharacterController>();
        cc.enabled = false;
        player.position = hidePosition.position;
        cc.enabled = true;

        playerHiding = true;

        if (playerHideState != null)
            playerHideState.SetHidden(true);

        hideInteractUI.SetActive(false);
        unhideInteractUI.SetActive(true);
        player.GetComponent<TotoMovementSc>().enabled = false;

        // Lock so OnTriggerExit doesn't clear the interactable
        player.GetComponentInChildren<PlayerTriggerDetector>().LockInteractable();
        player.GetComponentInChildren<PlayerTriggerDetector>().ForceSetInteractable(this);

        Debug.Log("Player is hiding!");
        cameraController.ZoomOut();
    }

    void ExitHide()
    {
        CharacterController cc = player.GetComponent<CharacterController>();
        cc.enabled = false;
        player.position = exitPosition;
        cc.enabled = true;

        SetPlayerVisible(true);

        playerHiding = false;

        if (playerHideState != null)
            playerHideState.SetHidden(false);   

        unhideInteractUI.SetActive(false);
        player.GetComponent<TotoMovementSc>().enabled = true;

        // Unlock so triggers work normally again
        player.GetComponentInChildren<PlayerTriggerDetector>().UnlockInteractable();

        Debug.Log("Player exited hiding spot!");
        cameraController.ZoomIn();
    }

    private void SetPlayerVisible(bool visible)
    {
        Renderer[] renderers = player.GetComponentsInChildren<Renderer>(true);

        foreach (Renderer r in renderers)
        {
            r.enabled = visible;
        }
    }
}