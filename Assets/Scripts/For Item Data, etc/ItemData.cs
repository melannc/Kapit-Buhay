using UnityEngine;

[CreateAssetMenu(fileName = "NewItem", menuName = "Inventory/Item Data")]
public class ItemData : ScriptableObject
{
    [Header("Item Info")]
    public string itemID;
    public string itemName;
    public Sprite icon;
    public GameObject worldPrefab; 

    [Header("Item Type")]
    public ItemType itemType;

    [Header("Food Settings")]
    public float hungerRestoreAmount; // only used if itemType == Food

    [Header("Trash Settings")]
    public TrashSize trashSize;
    public int capacityCost;
    public int cashValue;

    [Header("Debris Settings")]
    public DebrisSize debrisSize;     // only used if itemType == Debris
    public int debrisPoints;          // reward for this rock's size, set per-asset

    public enum ItemType { Food, Scrap, Trash, Debris }
    public enum TrashSize { Small, Medium, Large }
    public enum DebrisSize { Small, Medium, Large }
}