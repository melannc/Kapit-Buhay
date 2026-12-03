using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class FamilyHungerResultUI : MonoBehaviour
{
    public FamilyMemberId familyMember;
    public Slider hungerSlider;
    public TextMeshProUGUI hungerText;

    public void Refresh()
    {
        float hunger = FamilyHungerManager.Instance.GetHunger(familyMember);

        hungerSlider.minValue = 0f;
        hungerSlider.maxValue = 100f;
        hungerSlider.value = hunger;

        if (hungerText != null)
            hungerText.text = $"{hunger:0}/100";
    }
}