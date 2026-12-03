using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class FoodHUD : MonoBehaviour
{
    [System.Serializable]
    public class FoodSlot
    {
        public ItemData itemData;        // Drag your Apple, BBQ, Fish, Chicken ItemData here
        public Image iconImage;          // The UI Image for the icon
        public TextMeshProUGUI countText; // The UI Text for the number
    }

    [Header("UI Slots (Max 4)")]
    public FoodSlot[] slots = new FoodSlot[4];

    private void OnEnable()
    {
        GlobalInventory.OnInventoryChanged += UpdateUI;
    }

    private void OnDisable()
    {
        GlobalInventory.OnInventoryChanged -= UpdateUI;
    }

    private void Start()
    {
        UpdateUI();
    }

    private void UpdateUI()
    {
        if (GlobalInventory.Instance == null) return;

        foreach (FoodSlot slot in slots)
        {
            if (slot.itemData == null) continue;

            int count = GlobalInventory.Instance.GetCount(slot.itemData);

            // Update the text number
            if (slot.countText != null)
            {
                slot.countText.text = count.ToString();
            }

            // Optional: Fade out the icon if the player has 0
            if (slot.iconImage != null)
            {
                Color c = slot.iconImage.color;
                c.a = count > 0 ? 1f : 0.3f; // 100% opacity if > 0, 30% if 0
                slot.iconImage.color = c;
            }
        }
    }
}