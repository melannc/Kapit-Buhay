using UnityEngine;
using UnityEngine.UI;

public class RadialHoldFill : MonoBehaviour
{
    [SerializeField] private Image radialImage;

    private void Awake()
    {
        Hide();
    }

    public void Show()
    {
        gameObject.SetActive(true);
        radialImage.fillAmount = 0f;
    }

    public void Hide()
    {
        radialImage.fillAmount = 0f;
        gameObject.SetActive(false);
    }

    public void SetProgress(float progress)
    {
        radialImage.fillAmount = Mathf.Clamp01(progress);
    }
}