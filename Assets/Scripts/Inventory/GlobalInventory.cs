using System.Collections.Generic;
using UnityEngine;



public class GlobalInventory : MonoBehaviour
{
    // Add this event to the top of GlobalInventory class:
    public static event System.Action OnInventoryChanged;

    public static GlobalInventory Instance;

    [Header("Starting Inventory")]
    [SerializeField] private ItemData[] startingFoods;
    [SerializeField] private int foodStartingAmount = 4;

    [SerializeField] private ItemData[] startingScraps;
    [SerializeField] private int scrapStartingAmount = 4;

    [SerializeField] private ItemData[] allSavableItems;

    // Dictionary: ItemData → count
    private Dictionary<ItemData, int> inventory = new Dictionary<ItemData, int>();

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);

            InitializeStartingInventory();
        }
        else Destroy(gameObject);
    }

    private void InitializeStartingInventory()
    {
        foreach (ItemData scrap in startingFoods)
        {
            inventory[scrap] = foodStartingAmount;
        }

        foreach (ItemData scrap in startingScraps)
        {
            inventory[scrap] = scrapStartingAmount;
        }
    }

    // ── Add / Remove ──────────────────────────────────────────

    public void AddItem(ItemData item)
    {
        if (item == null) return;

        if (inventory.ContainsKey(item))
            inventory[item]++;
        else
            inventory[item] = 1;

        OnInventoryChanged?.Invoke(); // <--- ADD THIS

        PickupUIManager.Instance.ShowPickup(item.itemName, 1);

        Debug.Log($"Added {item.itemName}. Count: {inventory[item]}");
    }

    public void RemoveItem(ItemData item)
    {
        if (!inventory.ContainsKey(item)) return;

        inventory[item]--;

        if (inventory[item] <= 0)
            inventory.Remove(item);

        OnInventoryChanged?.Invoke(); // <--- ADD THIS

        Debug.Log($"Removed {item.itemName}.");
    }

    public bool HasItem(ItemData item)
    {
        return inventory.ContainsKey(item) && inventory[item] > 0;
    }

    public int GetCount(ItemData item)
    {
        return inventory.ContainsKey(item) ? inventory[item] : 0;
    }

    // ── Get by type ───────────────────────────────────────────

    public List<ItemData> GetFoodItems()
    {
        List<ItemData> food = new List<ItemData>();
        foreach (var kvp in inventory)
        {
            if (kvp.Key.itemType == ItemData.ItemType.Food && kvp.Value > 0)
                food.Add(kvp.Key);
        }
        return food;
    }

    public List<ItemData> GetScrapItems()
    {
        List<ItemData> scraps = new List<ItemData>();
        foreach (var kvp in inventory)
        {
            if (kvp.Key.itemType == ItemData.ItemType.Scrap && kvp.Value > 0)
                scraps.Add(kvp.Key);
        }
        return scraps;
    }

    public Dictionary<ItemData, int> GetAllItems()
    {
        return inventory;
    }

    public void ClearAll()
    {
        inventory.Clear();
    }

    // ── Debug ─────────────────────────────────────────────────

    public void PrintInventory()
    {
        Debug.Log("=== Inventory ===");
        foreach (var kvp in inventory)
            Debug.Log($"{kvp.Key.itemName}: {kvp.Value}");
    }

    public List<SavedItem> GetSaveItems()
    {
        List<SavedItem> savedItems = new List<SavedItem>();

        foreach (var kvp in inventory)
        {
            if (kvp.Key == null) continue;
            savedItems.Add(new SavedItem { itemID = kvp.Key.itemID, count = kvp.Value });
        }

        return savedItems;
    }

    public void LoadSaveItems(List<SavedItem> savedItems)
    {
        inventory.Clear();

        foreach (SavedItem savedItem in savedItems)
        {
            ItemData item = FindItemByID(savedItem.itemID);
            if (item != null) inventory[item] = savedItem.count;
        }
    }

    private ItemData FindItemByID(string itemID)
    {
        foreach (ItemData item in allSavableItems)
            if (item != null && item.itemID == itemID)
                return item;

        return null;
    }

    public void ResetToStartingInventory()
    {
        inventory.Clear();
        InitializeStartingInventory();
        OnInventoryChanged?.Invoke(); // <--- ADD THIS
    }
}