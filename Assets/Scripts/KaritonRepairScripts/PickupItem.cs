using UnityEngine;

public class PickupItem : MonoBehaviour, IInteractable
{
    public string itemName = "Wood";
    public ItemData itemData; // NEW — assigned by KaritonRepairSceneManager when spawned

    private GameObject promptPanel;
    private HighlightOutline highlight;

    private PlayerInventory inventory;
    private bool isCarried = false;

    void Start()
    {
        promptPanel = FindPromptPanel();
        if (promptPanel != null)
            promptPanel.SetActive(false);

        highlight = GetComponent<HighlightOutline>();
    }

    public void OnPlayerEnter()
    {
        if (isCarried) return;

        Debug.Log("OnPlayerEnter called on " + itemName);
        inventory = FindFirstObjectByType<PlayerInventory>();

        if (promptPanel == null)
            promptPanel = FindPromptPanel();

        if (promptPanel != null)
            promptPanel.SetActive(true);
        else
            Debug.LogWarning("InteractPickup object not found in scene.");

        if (highlight != null)
            highlight.SetHighlight(true);
    }

    public void OnPlayerExit()
    {
        if (!isCarried && promptPanel != null)
            promptPanel.SetActive(false);

        inventory = null;

        if (highlight != null)
            highlight.SetHighlight(false);
    }

    public void Interact()
    {
        Debug.Log("Interact called");
        if (inventory == null || !inventory.CanPickUp()) return;

        Vector3 carryingOffset = inventory.GetNextCarryOffset();

        inventory.AddItem(itemName, itemData, gameObject);

        if (promptPanel != null)
            promptPanel.SetActive(false);

        AttachToPlayer(inventory.transform, carryingOffset);
    }

    private GameObject FindPromptPanel()
    {
        GameObject found = GameObject.Find("InteractPickup");
        if (found != null)
            return found;

        foreach (Transform t in Resources.FindObjectsOfTypeAll<Transform>())
        {
            if (t.name == "InteractPickup" && t.gameObject.scene.isLoaded)
                return t.gameObject;
        }

        return null;
    }

    void AttachToPlayer(Transform playerTransform, Vector3 offset)
    {
        isCarried = true;

        if (highlight != null)
            highlight.SetHighlight(false);

        Collider col = GetComponent<Collider>();
        if (col != null) col.enabled = false;

        Rigidbody rb = GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;

            rb.isKinematic = true;
            rb.useGravity = false;
        }

        gameObject.layer = LayerMask.NameToLayer("Ignore Raycast");

        transform.SetParent(playerTransform);
        transform.localPosition = offset;
        transform.localRotation = Quaternion.Euler(0f, 90f, 0f);
    }
}

// using UnityEngine;

// public class PickupItem : MonoBehaviour, IInteractable
// {
//     public string itemName = "Wood";
//     private GameObject promptPanel;
//     private HighlightOutline highlight;

//     private PlayerInventory inventory;
//     private bool isCarried = false;

//     void Start()
//     {
//         promptPanel = FindPromptPanel();
//         if (promptPanel != null)
//             promptPanel.SetActive(false);

//         highlight = GetComponent<HighlightOutline>();
//     }

//     public void OnPlayerEnter()
//     {
//         // 🛑 SAFETY check: If this piece of wood is already being carried, ignore any trigger attempts!
//         if (isCarried) return;

//         Debug.Log("OnPlayerEnter called on " + itemName);
//         inventory = FindFirstObjectByType<PlayerInventory>();

//         if (promptPanel == null)
//             promptPanel = FindPromptPanel();

//         if (promptPanel != null)
//             promptPanel.SetActive(true);
//         else
//             Debug.LogWarning("InteractPickup object not found in scene.");

//         if (highlight != null)
//             highlight.SetHighlight(true);
//     }

//     public void OnPlayerExit()
//     {
//         if (!isCarried && promptPanel != null)
//             promptPanel.SetActive(false);

//         inventory = null;

//         if (highlight != null)
//             highlight.SetHighlight(false);
//     }

//     public void Interact()
//     {
//         Debug.Log("Interact called");
//         if (inventory == null || !inventory.CanPickUp()) return;

//         Vector3 carryingOffset = inventory.GetNextCarryOffset();

//         inventory.AddItem(itemName);

//         if (promptPanel != null)
//             promptPanel.SetActive(false);

//         AttachToPlayer(inventory.transform, carryingOffset);
//     }

//     private GameObject FindPromptPanel()
//     {
//         GameObject found = GameObject.Find("InteractPickup");
//         if (found != null)
//             return found;

//         foreach (Transform t in Resources.FindObjectsOfTypeAll<Transform>())
//         {
//             if (t.name == "InteractPickup" && t.gameObject.scene.isLoaded)
//                 return t.gameObject;
//         }

//         return null;
//     }

//     void AttachToPlayer(Transform playerTransform, Vector3 offset)
//     {
//         isCarried = true;

//         if (highlight != null)
//             highlight.SetHighlight(false);

//         Collider col = GetComponent<Collider>();
//         if (col != null) col.enabled = false;

//         Rigidbody rb = GetComponent<Rigidbody>();
//         if (rb != null)
//         {
//             // 👇 FIXED FOR NEW UNITY VERSION: Use linearVelocity instead of velocity 👇
//             rb.linearVelocity = Vector3.zero;
//             rb.angularVelocity = Vector3.zero;
            
//             rb.isKinematic = true;
//             rb.useGravity = false;
//         }

//         // Change layer to bypass lingering frame triggers completely
//         gameObject.layer = LayerMask.NameToLayer("Ignore Raycast");

//         transform.SetParent(playerTransform);
//         transform.localPosition = offset; 
//         transform.localRotation = Quaternion.Euler(0f, 90f, 0f); 
//     }
// }