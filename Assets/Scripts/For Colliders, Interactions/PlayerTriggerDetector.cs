using UnityEngine;

public class PlayerTriggerDetector : MonoBehaviour
{
    private IInteractable currentInteractable;
    private bool locked = false;    // when locked, ignore trigger exit

    void OnTriggerEnter(Collider other)
    {
        IInteractable interactable = other.GetComponent<IInteractable>();
        if (interactable != null)
        {
            currentInteractable = interactable;
            currentInteractable.OnPlayerEnter();
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (locked) return;

        IInteractable interactable = other.GetComponent<IInteractable>();
        if (interactable != null && currentInteractable != null)
        {
            currentInteractable.OnPlayerExit();
            currentInteractable = null;
        }
    }

    public void ForceSetInteractable(IInteractable interactable)
    {
        currentInteractable = interactable;
    }

    public void LockInteractable()
    {
        locked = true;
    }

    public void UnlockInteractable()
    {
        locked = false;
        currentInteractable = null;
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.F) && currentInteractable != null)
        {
            currentInteractable.Interact();
        }
    }
}