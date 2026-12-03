using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class FoodSourceSlotUI : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    public FoodAllocationManager manager;
    public ItemData itemData;
    public Image foodImage;

    [Header("Drag Look")]
    [Tooltip("1 = same size as the food in the slot, 1.2 = a bit bigger while dragging")]
    public float dragIconScale = 1.15f;
    [Range(0f, 1f)] public float sourceAlphaWhileDragging = 0.4f;

    private Image dragIcon;
    private Color sourceColor = Color.white;

    public ItemData ItemData => itemData;

    private void Awake()
    {
        if (manager == null)
            manager = FindFirstObjectByType<FoodAllocationManager>();

        if (foodImage != null)
            sourceColor = foodImage.color;
    }

    private void OnDisable()
    {
        // don't leave a stuck icon behind if the panel closes mid-drag
        if (dragIcon != null)
            Destroy(dragIcon.gameObject);

        RestoreSource();
    }

    public void Refresh()
    {
        bool hasFood = manager != null && manager.GetAvailableCount(itemData) > 0;

        foodImage.enabled = hasFood;
        foodImage.raycastTarget = hasFood;
        foodImage.preserveAspect = true;

        if (hasFood)
            foodImage.sprite = itemData.icon;
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        if (manager == null || !manager.CanDrag(itemData)) return;

        dragIcon = Instantiate(manager.foodIconPrefab, manager.dragLayer);
        dragIcon.sprite = itemData.icon;
        dragIcon.preserveAspect = true;
        dragIcon.raycastTarget = false; // so the drop zone underneath can receive the drop

        RectTransform rt = dragIcon.rectTransform;
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.SetAsLastSibling(); // draw above everything else

        // match the size of the food in the slot
        if (foodImage != null)
            rt.sizeDelta = foodImage.rectTransform.rect.size * dragIconScale;

        // dim the original so it looks like it's being lifted out
        if (foodImage != null)
        {
            Color c = sourceColor;
            c.a = sourceAlphaWhileDragging;
            foodImage.color = c;
        }

        MoveDragIcon(eventData);
    }

    public void OnDrag(PointerEventData eventData)
    {
        MoveDragIcon(eventData);
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        if (dragIcon != null)
            Destroy(dragIcon.gameObject);

        RestoreSource();
    }

    private void RestoreSource()
    {
        if (foodImage != null)
            foodImage.color = sourceColor;
    }

    private void MoveDragIcon(PointerEventData eventData)
    {
        if (dragIcon == null) return;

        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            manager.dragLayer,
            eventData.position,
            eventData.pressEventCamera,
            out Vector2 localPosition
        );

        dragIcon.rectTransform.localPosition = localPosition;
    }
}