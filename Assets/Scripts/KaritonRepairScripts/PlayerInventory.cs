using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class PlayerInventory : MonoBehaviour
{
    public int maxCarryLimit = 1;
    public List<string> heldItems = new List<string>();
    private List<ItemData> heldItemData = new List<ItemData>();
    private List<GameObject> heldObjects = new List<GameObject>();

    [Header("Carry Positions")]
    public Vector3 firstItemOffset = new Vector3(-0.5f, 1f, 0.5f);
    public Vector3 secondItemOffset = new Vector3(0.5f, 1f, 1.5f);

    [Header("UI")]
    public TextMeshProUGUI fullInventoryText;

    void Start()
    {
        if (fullInventoryText != null)
            fullInventoryText.gameObject.SetActive(false);
    }

    public bool CanPickUp()
    {
        return heldItems.Count < maxCarryLimit;
    }

    public Vector3 GetNextCarryOffset()
    {
        return new Vector3(0f, 0.5f, 0.1f);
    }

    public void AddItem(string itemName, ItemData itemData, GameObject carriedObject)
    {
        if (!CanPickUp())
        {
            ShowFullMessage();
            return;
        }

        heldItems.Add(itemName);
        heldItemData.Add(itemData);
        heldObjects.Add(carriedObject);

        Debug.Log($"Picked up {itemName}. Holding {heldItems.Count}/{maxCarryLimit}");
    }

    public bool HasItem()
    {
        return heldItemData.Count > 0;
    }

    public ItemData GetHeldItemData()
    {
        return heldItemData.Count > 0 ? heldItemData[0] : null;
    }

    // Removes the first held item AND destroys its carried visual object
    public void RemoveHeldItem()
    {
        if (heldObjects.Count > 0 && heldObjects[0] != null)
            Destroy(heldObjects[0]);

        if (heldItems.Count > 0) heldItems.RemoveAt(0);
        if (heldItemData.Count > 0) heldItemData.RemoveAt(0);
        if (heldObjects.Count > 0) heldObjects.RemoveAt(0);

        if (fullInventoryText != null)
            fullInventoryText.gameObject.SetActive(false);
    }

    public void ClearAll()
    {
        foreach (var obj in heldObjects)
            if (obj != null) Destroy(obj);

        heldItems.Clear();
        heldItemData.Clear();
        heldObjects.Clear();

        if (fullInventoryText != null)
            fullInventoryText.gameObject.SetActive(false);
    }

    void ShowFullMessage()
    {
        if (fullInventoryText == null) return;
        fullInventoryText.text = "Inventory is full!";
        fullInventoryText.gameObject.SetActive(true);
        CancelInvoke(nameof(HideFullMessage));
        Invoke(nameof(HideFullMessage), 2f);
    }

    void HideFullMessage()
    {
        if (fullInventoryText != null)
            fullInventoryText.gameObject.SetActive(false);
    }
}

// using System.Collections.Generic;
// using UnityEngine;
// using TMPro;

// public class PlayerInventory : MonoBehaviour
// {
//     public int maxCarryLimit = 1;
//     public List<string> heldItems = new List<string>();

//     [Header("Carry Positions")]
//     public Vector3 firstItemOffset = new Vector3(-0.5f, 1f, 0.5f);
//     public Vector3 secondItemOffset = new Vector3(0.5f, 1f, 1.5f);

//     [Header("UI")]
//     public TextMeshProUGUI fullInventoryText;

//     void Start()
//     {
//         if (fullInventoryText != null)
//             fullInventoryText.gameObject.SetActive(false);
//     }

//     public bool CanPickUp()
//     {
//         return heldItems.Count < maxCarryLimit;
//     }

//     public Vector3 GetNextCarryOffset()
//     {
//         // X = 0f (Perfect center line - eliminates the left/right gap!)
//         // Y = 1.0f (Chest/hand level height - adjust up or down if needed)
//         // Z = 0.4f (Snug and close in front of Toto's chest)
//         return new Vector3(0f, 0.5f, 0.1f);
//     }

//     public void AddItem(string itemName)
//     {
//         if (!CanPickUp())
//         {
//             ShowFullMessage();
//             return;
//         }
//         heldItems.Add(itemName);
//         Debug.Log($"Picked up {itemName}. Holding {heldItems.Count}/{maxCarryLimit}");
//     }

//     public void RemoveItem(string itemName)
//     {
//         if (heldItems.Contains(itemName))
//         {
//             heldItems.Remove(itemName);
//             if (fullInventoryText != null)
//                 fullInventoryText.gameObject.SetActive(false);
//         }
//     }

//     public void ClearAll()
//     {
//         heldItems.Clear();
//         if (fullInventoryText != null)
//             fullInventoryText.gameObject.SetActive(false);
//     }

//     void ShowFullMessage()
//     {
//         if (fullInventoryText == null) return;
//         fullInventoryText.text = "Inventory is full!";
//         fullInventoryText.gameObject.SetActive(true);
//         CancelInvoke(nameof(HideFullMessage));
//         Invoke(nameof(HideFullMessage), 2f);
//     }

//     void HideFullMessage()
//     {
//         if (fullInventoryText != null)
//             fullInventoryText.gameObject.SetActive(false);
//     }
// }