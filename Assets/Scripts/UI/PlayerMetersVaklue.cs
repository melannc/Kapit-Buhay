using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PlayerMetersVaklue : MonoBehaviour
{
    [Header("Text")]
    public TextMeshProUGUI hungerValueText;
    public TextMeshProUGUI karitonHPValueText;

    [Header("Bars (optional, auto-found from InGameUIManager if empty)")]
    public Slider hungerSlider;
    public Image hungerFillImage;      // Image Type must be "Filled"
    public Slider karitonHPSlider;
    public Image karitonHPFillImage;   // Image Type must be "Filled"

    [Header("Smoothing")]
    [Tooltip("Higher = snappier. 4 is slow and soft, 12 is quick.")]
    public float smoothSpeed = 6f;

    private float displayedHunger;
    private float displayedHP;
    private bool initialized;
    private InGameUIManager uiManager;

    void Update()
    {
        if (GameManager.Instance == null) return;

        FindBarsIfMissing();

        float targetHunger = GameManager.Instance.hunger;
        float targetHP = GameManager.Instance.karitonHP;

        // start at the real values so the bars don't slide up from 0
        if (!initialized)
        {
            displayedHunger = targetHunger;
            displayedHP = targetHP;
            initialized = true;
        }

        // frame-rate independent ease, unscaled so it still finishes while paused
        float t = 1f - Mathf.Exp(-smoothSpeed * Time.unscaledDeltaTime);
        displayedHunger = Mathf.Lerp(displayedHunger, targetHunger, t);
        displayedHP = Mathf.Lerp(displayedHP, targetHP, t);

        // snap when basically there so it doesn't crawl forever
        if (Mathf.Abs(displayedHunger - targetHunger) < 0.05f) displayedHunger = targetHunger;
        if (Mathf.Abs(displayedHP - targetHP) < 0.05f) displayedHP = targetHP;

        if (hungerValueText != null)
            hungerValueText.text = Mathf.RoundToInt(displayedHunger).ToString("00") + "/100";

        if (karitonHPValueText != null)
            karitonHPValueText.text = Mathf.RoundToInt(displayedHP).ToString("00") + "/100";

        SetBar(hungerSlider, hungerFillImage, displayedHunger);
        SetBar(karitonHPSlider, karitonHPFillImage, displayedHP);
    }

    // Pulls the sliders from InGameUIManager when they're empty (or destroyed by a scene change)
    void FindBarsIfMissing()
    {
        if (hungerSlider != null && karitonHPSlider != null) return;

        if (uiManager == null)
            uiManager = FindFirstObjectByType<InGameUIManager>();

        if (uiManager == null) return;

        if (hungerSlider == null) hungerSlider = uiManager.hungerBar;
        if (karitonHPSlider == null) karitonHPSlider = uiManager.karitonHPBar;
    }

    void SetBar(Slider slider, Image fillImage, float value)
    {
        if (slider != null)
            slider.value = value / 100f * (slider.maxValue - slider.minValue) + slider.minValue;

        if (fillImage != null)
            fillImage.fillAmount = value / 100f;
    }
}