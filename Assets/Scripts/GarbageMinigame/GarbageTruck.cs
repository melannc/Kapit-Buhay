using UnityEngine;

public class GarbageTruck : MonoBehaviour
{
    public GameObject promptUI;
    private bool isPlayerNearby = false;

    void Update()
    {
        // When next to the truck in manual mode, tap 'E' to dump the cargo load
        if (isPlayerNearby && Input.GetKeyDown(KeyCode.E))
        {
            if (GarbageMinigameManager.Instance != null)
            {
                GarbageMinigameManager.Instance.UnloadAtTruck();
            }
        }
    }

    void OnTriggerEnter(Collider other)
    {
        // Checks if the object entering the trigger zone is tagged as "Player"
        if (other.CompareTag("Player"))
        {
            isPlayerNearby = true;
            promptUI.SetActive(true);
            Debug.Log("Near Garbage Truck. Press [F] to dump cargo and secure your cash payload!");
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            promptUI.SetActive(false);
            isPlayerNearby = false;
            Debug.Log("Walked away from the Garbage Truck.");
        }
    }
}