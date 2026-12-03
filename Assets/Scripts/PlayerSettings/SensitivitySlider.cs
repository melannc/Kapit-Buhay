using TMPro;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Slider))]
public class SensitivitySlider : MonoBehaviour
{
    [Tooltip("Optional: shows the value as a percentage, like 100%")]
    public TextMeshProUGUI valueText;

    private Slider slider;

    void Awake()
    {
        slider = GetComponent<Slider>();
        slider.minValue = SensitivitySettings.Min;
        slider.maxValue = SensitivitySettings.Max;
        slider.wholeNumbers = false;
    }

    void OnEnable()
    {
        // show the saved value whenever the settings panel opens
        slider.SetValueWithoutNotify(SensitivitySettings.Multiplier);
        UpdateText(SensitivitySettings.Multiplier);
        slider.onValueChanged.AddListener(OnChanged);
    }

    void OnDisable()
    {
        slider.onValueChanged.RemoveListener(OnChanged);
        SensitivitySettings.Save(); // write to disk when the panel closes
    }

    void OnChanged(float value)
    {
        SensitivitySettings.Multiplier = value;
        UpdateText(value);
    }

    void UpdateText(float value)
    {
        if (valueText != null)
            valueText.text = Mathf.RoundToInt(value * 100f) + "%";
    }
}