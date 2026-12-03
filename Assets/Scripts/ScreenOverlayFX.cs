using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class ScreenOverlayFX : MonoBehaviour
{
    public static ScreenOverlayFX Instance;

    [Header("UI Reference")]
    [Tooltip("Drag your Screen Overlay Image component here")]
    public Image overlayImage;

    [Header("Overlay Textures")]
    [Tooltip("Drag your pre-baked Win/Success PNG sprite here")]
    public Sprite winSprite;
    [Tooltip("Drag your pre-baked Fail/Damage PNG sprite here")]
    public Sprite failSprite;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        
        // Ensure the overlay is invisible and clean when the game boots
        if (overlayImage != null)
        {
            Color c = overlayImage.color;
            c.a = 0f;
            overlayImage.color = c;
        }
    }

    // --- CALL THIS FOR EITHER WIN OR FAIL ---
    public void TriggerFlash(bool isWin, float duration = 0.5f)
    {
        if (overlayImage == null) return;

        // Assign the correct external sprite asset based on win/lose
        Sprite targetSprite = isWin ? winSprite : failSprite;

        if (targetSprite == null)
        {
            Debug.LogWarning($"Missing overlay texture for {(isWin ? "Win" : "Lose")} assignment!");
            return;
        }

        overlayImage.sprite = targetSprite;

        // Fire the smooth fade sequence
        StopAllCoroutines();
        StartCoroutine(FlashSequence(duration));
    }

    private IEnumerator FlashSequence(float totalDuration)
    {
        float peakAlpha = 1f; 
        float halfDuration = totalDuration / 2f;
        float elapsed = 0f;

        Color currentColor = overlayImage.color;
        currentColor.a = 0f;
        overlayImage.color = currentColor;

        // 1. Fade In
        while (elapsed < halfDuration)
        {
            elapsed += Time.deltaTime;
            currentColor.a = Mathf.Lerp(0f, peakAlpha, elapsed / halfDuration);
            overlayImage.color = currentColor;
            yield return null;
        }

        elapsed = 0f;

        // 2. Fade Out
        while (elapsed < halfDuration)
        {
            elapsed += Time.deltaTime;
            currentColor.a = Mathf.Lerp(peakAlpha, 0f, elapsed / halfDuration);
            overlayImage.color = currentColor;
            yield return null;
        }

        // Lock back to invisible
        currentColor.a = 0f;
        overlayImage.color = currentColor;
    }
}