using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class FamilyPlateDropZoneUI : MonoBehaviour, IDropHandler
{
    public FoodAllocationManager manager;
    public FamilyMemberId familyMember;
    public RectTransform[] foodSlots;

    private readonly List<Image> spawnedFoodIcons = new();
    public Vector2 spawnedFoodIconSize = new Vector2(70f, 70f);

    private void Awake()
    {
        if (manager == null)
            manager = FindFirstObjectByType<FoodAllocationManager>();
    }

    public void OnDrop(PointerEventData eventData)
    {
        FoodSourceSlotUI source = eventData.pointerDrag.GetComponent<FoodSourceSlotUI>();
        if (source == null) return;

        if (spawnedFoodIcons.Count >= foodSlots.Length) return;

        bool allocated = manager.TryAllocate(familyMember, source.ItemData);
        if (!allocated) return;

        SpawnFoodIcon(source.ItemData);
    }

    private void SpawnFoodIcon(ItemData item)
    {
        int slotIndex = spawnedFoodIcons.Count;

        Image icon = Instantiate(manager.foodIconPrefab, foodSlots[slotIndex]);
        icon.sprite = item.icon;
        icon.preserveAspect = true;
        icon.raycastTarget = false;

        RectTransform rect = icon.rectTransform;
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = Vector2.zero;
        rect.sizeDelta = spawnedFoodIconSize;
        rect.localRotation = Quaternion.identity;
        rect.localScale = Vector3.one;

        spawnedFoodIcons.Add(icon);
    }
}