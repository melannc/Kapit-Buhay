using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class FoodAllocationManager : MonoBehaviour
{
    [Header("Panels")]
    public GameObject allocationPanel;
    public GameObject resultPanel;

    [Header("Drag")]
    public RectTransform dragLayer;
    public Image foodIconPrefab;

    [Header("Rules")]
    public int maxFoodPerFamilyMember = 5;

    [Header("UI")]
    public FoodSourceSlotUI[] foodSources;
    public FamilyHungerResultUI[] resultRows;

    private readonly Dictionary<ItemData, int> pendingCounts = new();
    private readonly Dictionary<FamilyMemberId, List<ItemData>> allocations = new();
    [SerializeField] private PlateFoodInteractor plateFoodInteractor;

    private void Start()
    {
        allocations[FamilyMemberId.NanayMaribel] = new List<ItemData>();
        allocations[FamilyMemberId.Ange] = new List<ItemData>();
        allocations[FamilyMemberId.JunJun] = new List<ItemData>();

        if (resultPanel != null)
            resultPanel.SetActive(false);

        if (plateFoodInteractor != null)
        {
            plateFoodInteractor.enabled = false;
        }

        RefreshFoodSources();
    }

    public int GetAvailableCount(ItemData item)
    {
        if (item == null || GlobalInventory.Instance == null) return 0;

        int inventoryCount = GlobalInventory.Instance.GetCount(item);
        int pendingCount = pendingCounts.ContainsKey(item) ? pendingCounts[item] : 0;

        return inventoryCount - pendingCount;
    }

    public bool CanDrag(ItemData item)
    {
        return GetAvailableCount(item) > 0;
    }

    public bool TryAllocate(FamilyMemberId member, ItemData item)
    {
        if (!CanDrag(item)) return false;
        if (!allocations.ContainsKey(member)) return false;
        if (allocations[member].Count >= maxFoodPerFamilyMember) return false;

        allocations[member].Add(item);

        if (!pendingCounts.ContainsKey(item))
            pendingCounts[item] = 0;

        pendingCounts[item]++;

        RefreshFoodSources();
        return true;
    }

    public void OnLetsEatClicked()
    {
        foreach (var pair in allocations)
        {
            FamilyMemberId member = pair.Key;

            foreach (ItemData food in pair.Value)
            {
                GlobalInventory.Instance.RemoveItem(food);
                FamilyHungerManager.Instance.RestoreHunger(member, food.hungerRestoreAmount);
            }
        }

        if (GameManager.Instance != null)
            GameManager.Instance.hasEaten = true;

        if (allocationPanel != null)
            allocationPanel.SetActive(false);

        if (resultPanel != null)
            resultPanel.SetActive(true);

        RefreshResults();
    }

    public void ContinueToEatingMinigame()
    {
        FoodSpawner foodSpawner = FindFirstObjectByType<FoodSpawner>();

        if (foodSpawner != null)
            foodSpawner.RefreshFoodsFromInventory();

        if (resultPanel != null)
            resultPanel.SetActive(false);

        if (plateFoodInteractor != null)
        {
            plateFoodInteractor.enabled = true;
        }
    }

    private void RefreshFoodSources()
    {
        foreach (FoodSourceSlotUI source in foodSources)
            source.Refresh();
    }

    private void RefreshResults()
    {
        foreach (FamilyHungerResultUI row in resultRows)
            row.Refresh();
    }
}