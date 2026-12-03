using TMPro;
using UnityEngine;

public class MoneyUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI moneyText;

    private int lastMoney = -1;

    void Start()
    {
        UpdateMoneyUI();
    }

    void Update()
    {
        if (GameManager.Instance == null)
            return;

        // Only update when the value changes
        if (GameManager.Instance.money != lastMoney)
        {
            UpdateMoneyUI();
        }
    }

    void UpdateMoneyUI()
    {
        lastMoney = GameManager.Instance.money;

        // Display as 000.00
        moneyText.text = lastMoney.ToString("000") + ".00";
    }
}