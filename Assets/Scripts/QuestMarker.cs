using UnityEngine;
using TMPro;

public class QuestMarker : MonoBehaviour
{
    [Header("References")]
    public Transform target;
    public Transform player;
    public TextMeshProUGUI distanceText;
    public CanvasGroup canvasGroup;

    [Header("Settings")]
    public Vector3 offset = new Vector3(0, 2.5f, 0);
    public float fadeDistance = 5f;
    public float edgeMargin = 60f; // pixels from screen edge to clamp to

    private Camera mainCamera;
    private RectTransform rectTransform;
    private RectTransform canvasRectTransform;

    void Start()
    {
        mainCamera = Camera.main;
        rectTransform = GetComponent<RectTransform>();

        Canvas parentCanvas = GetComponentInParent<Canvas>();
        if (parentCanvas != null)
            canvasRectTransform = parentCanvas.GetComponent<RectTransform>();

        if (canvasGroup == null)
            canvasGroup = GetComponent<CanvasGroup>();
    }

    void LateUpdate()
    {
        Debug.Log($"anchoredPosition: {rectTransform.anchoredPosition}");
        if (mainCamera == null) mainCamera = Camera.main;
        if (target == null || player == null || mainCamera == null || canvasRectTransform == null) return;

        float distance = Vector3.Distance(player.position, target.position);
        if (distanceText != null)
            distanceText.text = Mathf.RoundToInt(distance) + "m";

        Vector3 screenPos = mainCamera.WorldToScreenPoint(target.position + offset);
        Vector3 screenCenter = new Vector3(Screen.width / 2f, Screen.height / 2f, 0f);

        bool isBehind = screenPos.z < 0f;
        if (isBehind)
        {
            // Flip so the clamp pushes the marker to the correct side
            screenPos.x = Screen.width - screenPos.x;
            screenPos.y = Screen.height - screenPos.y;
        }

        bool isOffscreen = isBehind ||
            screenPos.x < 0 || screenPos.x > Screen.width ||
            screenPos.y < 0 || screenPos.y > Screen.height;

        if (isOffscreen)
        {
            Vector3 dir = screenPos - screenCenter;
            dir.z = 0;

            float halfWidth = Screen.width / 2f - edgeMargin;
            float halfHeight = Screen.height / 2f - edgeMargin;

            float scaleX = dir.x != 0 ? halfWidth / Mathf.Abs(dir.x) : float.MaxValue;
            float scaleY = dir.y != 0 ? halfHeight / Mathf.Abs(dir.y) : float.MaxValue;
            float scale = Mathf.Min(scaleX, scaleY);

            screenPos = screenCenter + dir * scale;
        }

        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            canvasRectTransform,
            screenPos,
            null,
            out Vector2 localPoint
        );

        rectTransform.anchoredPosition = localPoint;

        if (!isOffscreen && distance <= fadeDistance)
            canvasGroup.alpha = distance / fadeDistance;
        else
            canvasGroup.alpha = 1f;
    }
}