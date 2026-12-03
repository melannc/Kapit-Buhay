using UnityEngine;
using UnityEngine.EventSystems;

public class HoverEnlarger : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    public float sizeDifferece = 1.05f;
    private Vector2 originalSize;
    private RectTransform rectTransform;
    [SerializeField] Texture2D handCursor;

    void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        originalSize = rectTransform.localScale;
    }
    public void OnPointerEnter(PointerEventData eventData)
    {
        Cursor.SetCursor(handCursor, Vector2.zero, CursorMode.Auto);
        rectTransform.localScale = originalSize * sizeDifferece;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        Cursor.SetCursor(null, Vector2.zero, CursorMode.Auto);
        rectTransform.localScale = originalSize;
    }
}
