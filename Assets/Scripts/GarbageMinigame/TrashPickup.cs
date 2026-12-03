using UnityEngine;

public class TrashPickup : MonoBehaviour
{
    public enum TrashSize { Small, Medium, Large }
    public TrashSize size = TrashSize.Small;
    public int smallValue = 10;
    public int mediumValue = 25;
    public int largeValue = 50;

    [HideInInspector]
    public bool collected = false;

    public int GetSizePoints()
    {
        switch (size)
        {
            case TrashSize.Small: return 5;
            case TrashSize.Medium: return 15;
            case TrashSize.Large: return 30;
            default: return 5;
        }
    }

    public int GetValue()
    {
        switch (size)
        {
            case TrashSize.Small: return smallValue;
            case TrashSize.Medium: return mediumValue;
            case TrashSize.Large: return largeValue;
            default: return smallValue;
        }
    }

    public void OnCollected()
    {
        collected = true;
        gameObject.SetActive(false);
    }
}
