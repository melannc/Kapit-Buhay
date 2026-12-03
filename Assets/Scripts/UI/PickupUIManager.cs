using UnityEngine;
using TMPro;
using System.Collections;

public class PickupUIManager : MonoBehaviour
{
    public static PickupUIManager Instance;

    [Header("UI References")]
    public GameObject popupPanel;
    public TextMeshProUGUI popupText;
    public CanvasGroup canvasGroup; 
    public RectTransform popupRect; // Drag the Popup Panel's RectTransform here

    [Header("Timing Settings")]
    public float fadeInTime = 0.2f;
    public float displayTime = 1.5f;
    public float fadeOutTime = 0.4f;
    public float floatUpDistance = 20f; // How far it slides up when fading out

    private Coroutine popupCoroutine;
    private int currentAmount = 0;
    private string currentItemName = "";

    private Vector2 originalPosition;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else
        {
            Destroy(gameObject);
            return;
        }

        if (popupRect != null)
            originalPosition = popupRect.anchoredPosition;
    }

    void Start()
    {
        if (popupPanel != null && canvasGroup != null) 
        {
            canvasGroup.alpha = 0f;
            popupPanel.SetActive(false);
        }
    }

    public void ShowPickup(string itemName, int amount)
    {
        if (popupPanel == null || popupText == null || canvasGroup == null) return;

        // Stack numbers if picking up rapidly
        if (currentItemName == itemName)
        {
            currentAmount += amount;
        }
        else
        {
            currentAmount = amount;
            currentItemName = itemName;
        }

        popupText.text = $"+{currentAmount} {currentItemName}";

        if (popupCoroutine != null)
            StopCoroutine(popupCoroutine);

        popupCoroutine = StartCoroutine(PopupAnimationRoutine());
    }

    private IEnumerator PopupAnimationRoutine()
    {
        popupPanel.SetActive(true);
        popupRect.anchoredPosition = originalPosition;

        // 1. FADE IN & SCALE POP
        float elapsed = 0f;
        float startAlpha = canvasGroup.alpha;
        float startScale = popupRect.localScale.x;

        while (elapsed < fadeInTime)
        {
            elapsed += Time.unscaledDeltaTime;
            float t = elapsed / fadeInTime;
            
            // Smooth fade
            canvasGroup.alpha = Mathf.Lerp(startAlpha, 1f, Mathf.SmoothStep(0f, 1f, t));
            
            // Scale punch effect (1.0 -> 1.1 -> 1.0)
            float scalePunch = 1f + Mathf.Sin(t * Mathf.PI) * 0.1f;
            popupRect.localScale = new Vector3(scalePunch, scalePunch, 1f);

            yield return null;
        }
        canvasGroup.alpha = 1f;
        popupRect.localScale = Vector3.one;

        // 2. WAIT
        yield return new WaitForSecondsRealtime(displayTime);

        // 3. FADE OUT & FLOAT UP
        elapsed = 0f;
        while (elapsed < fadeOutTime)
        {
            elapsed += Time.unscaledDeltaTime;
            float t = elapsed / fadeOutTime;

            // Smooth fade out
            canvasGroup.alpha = Mathf.Lerp(1f, 0f, Mathf.SmoothStep(0f, 1f, t));
            
            // Float upward
            popupRect.anchoredPosition = Vector2.Lerp(originalPosition, originalPosition + Vector2.up * floatUpDistance, t);

            yield return null;
        }

        // Reset
        canvasGroup.alpha = 0f;
        popupPanel.SetActive(false);
        currentItemName = "";
        currentAmount = 0;
    }
}