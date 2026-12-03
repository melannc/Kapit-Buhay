using UnityEngine;

public class DemolitionDropoffInteractable : MonoBehaviour, IInteractable
{
    public GameObject promptPanel;
    public WheelbarrowInteractable wheelbarrow;

    public void OnPlayerEnter()
    {
        if (DemolitionInventory.Instance == null) return;

        if (DemolitionInventory.Instance.CarriedPoints > 0 && promptPanel != null)
            promptPanel.SetActive(true);
    }

    public void OnPlayerExit()
    {
        if (promptPanel != null)
            promptPanel.SetActive(false);
    }

    public void Interact()
    {
        if (DemolitionInventory.Instance == null) return;
        if (DemolitionInventory.Instance.CarriedPoints <= 0) return;

        int delivered = DemolitionInventory.Instance.DeliverCarried();

        wheelbarrow?.ClearCargoVisual();

        Debug.Log($"Delivered {delivered} points of debris.");

        if (promptPanel != null)
            promptPanel.SetActive(false);

        if (DemolitionInventory.Instance.IsGoalComplete)
        {
            Debug.Log("Demolition goal reached! (5000+ points banked)");
            // scene completion/transition hook goes here once you're ready for it
        }
    }
}