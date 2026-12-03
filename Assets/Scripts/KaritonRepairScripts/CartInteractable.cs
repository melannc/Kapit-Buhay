using UnityEngine;

public class CartInteractable : MonoBehaviour, IInteractable
{
    public GameObject promptPanel;
    private PlayerInventory playerInventory;

    void Start()
    {
        playerInventory = FindFirstObjectByType<PlayerInventory>();
    }

    public void OnPlayerEnter()
    {
        if (playerInventory == null)
            playerInventory = FindFirstObjectByType<PlayerInventory>();

        if (playerInventory == null) return;

        if (playerInventory.HasItem())
        {
            Debug.Log("Player approached cart with materials");
            if (promptPanel != null)
                promptPanel.SetActive(true);
        }
        else
        {
            Debug.Log("Player approached cart with empty hands");
        }
    }

    public void OnPlayerExit()
    {
        if (promptPanel != null)
            promptPanel.SetActive(false);
    }

    public void Interact()
    {
        if (playerInventory == null || !playerInventory.HasItem())
        {
            Debug.Log("No scrap being carried.");
            return;
        }

        ItemData scrap = playerInventory.GetHeldItemData();
        if (scrap == null)
        {
            Debug.Log("Held scrap is null.");
            return;
        }

        KaritonRepairSceneManager sceneManager = FindFirstObjectByType<KaritonRepairSceneManager>();
        if (sceneManager != null)
            sceneManager.SetDepositedScrap(scrap);

        playerInventory.RemoveHeldItem(); // also destroys the carried visual

        if (promptPanel != null)
            promptPanel.SetActive(false);

        FindFirstObjectByType<RepairMinigameScript>().StartMinigame();
    }
}

// using UnityEngine;

// public class CartInteractable : MonoBehaviour, IInteractable
// {
//     public GameObject promptPanel;
//     [SerializeField] private RepairCarryManager carryManager;

//     public void OnPlayerEnter()
//     {
//         if (carryManager == null)
//             return;

//         if (carryManager.HasItem())
//         {
//             Debug.Log("Player approached cart with materials");

//             if (promptPanel != null)
//                 promptPanel.SetActive(true);
//         }
//         else
//         {
//             Debug.Log("Player approached cart with empty hands");
//         }
//     }

//     public void OnPlayerExit()
//     {
//         if (promptPanel != null)
//             promptPanel.SetActive(false);
//     }

//     public void Interact()
//     {
//         if (carryManager == null)
//             return;

//         if (!carryManager.HasItem())
//         {
//             Debug.Log("No scrap being carried.");
//             return;
//         }

//         ItemData scrap =
//             carryManager.GetHeldScrap();

//         if (scrap == null)
//         {
//             Debug.Log("Held scrap is null.");
//             return;
//         }

//         // Send scrap to repair manager
//         KaritonRepairSceneManager sceneManager =
//             FindFirstObjectByType<KaritonRepairSceneManager>();

//         if (sceneManager != null)
//             sceneManager.SetDepositedScrap(scrap);

//         // Remove from hand (destroy visual object)
//         carryManager.DestroyHeldScrap();

//         if (promptPanel != null)
//             promptPanel.SetActive(false);

//         // Start minigame
//         FindFirstObjectByType<RepairMinigameScript>()
//             .StartMinigame();
//     }
// }