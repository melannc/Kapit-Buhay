using UnityEngine;

public class KaritonInteractableAttach : MonoBehaviour, IInteractable
{
    [Header("Attach Settings")]
    public Transform attachPoint;
    public Vector3 attachedLocalPosition = Vector3.zero;
    public Vector3 attachedLocalRotation = Vector3.zero;

    [Header("Toto")]
    public TotoMovementSc totoMovement;

    [Header("UI")]
    public GameObject promptPanel;

    private bool isAttached = false;
    public bool IsAttached => isAttached;

    public Transform nextObjectiveTarget;

    public void OnPlayerEnter()
    {
        if (isAttached) return;

        if (promptPanel != null)
        {
            promptPanel.SetActive(true);
        }
    }

    public void OnPlayerExit()
    {
        if (promptPanel != null)
        {
            promptPanel.SetActive(false);
        }
    }

    public void Interact()
    {
        if (isAttached) return;

        AttachKaritonToToto();

        if (totoMovement != null)
        {
            totoMovement.isPushingKariton = true;
        }

        if (ObjectiveManager.Instance != null)
        {
            ObjectiveManager.Instance.SetObjective("Go look for job", nextObjectiveTarget);
        }

        if (promptPanel != null)
        {
            promptPanel.SetActive(false);
        }
    }

    private void AttachKaritonToToto()
    {
        isAttached = true;

        if (attachPoint == null)
        {
            Debug.LogWarning("Kariton attach point is missing.");
            return;
        }

        transform.SetParent(attachPoint);
        transform.localPosition = attachedLocalPosition;
        transform.localEulerAngles = attachedLocalRotation;
    }
}