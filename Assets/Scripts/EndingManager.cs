using UnityEngine;
using UnityEngine.SceneManagement;

public class EndingManager : MonoBehaviour
{
    [Header("Ending Thresholds")]
    public float goodMoneyThreshold = 500f;
    public float goodMoralityThreshold = 50f;

    [Header("Ending Scene Names")]
    public string GoodMoneyGoodMorality = "[D503.1]GoodMoneyGoodMoral";
    public string GoodMoneyBadMorality  = "[D503.2]GoodMoneyBadMoral";
    public string BadMoneyGoodMorality  = "[D503.3]BadMoneyGoodMoral";
    public string BadMoneyBadMorality   = "[D503.4]BadMoneyBadMoral";

    [Header("Debug")]
    public bool logFinalValues = true;

    public void LoadEnding()
    {
        float money = GameManager.Instance.money;
        float morality = GameManager.Instance.morality;

        if (logFinalValues)
            Debug.Log($"[EndingManager] Final values — Money: {money}, Morality: {morality}");

        bool goodMoney = money >= goodMoneyThreshold;
        bool goodMorality = morality >= goodMoralityThreshold;

        string targetScene;

        if (goodMoney && goodMorality)
            targetScene = GoodMoneyGoodMorality;
        else if (goodMoney && !goodMorality)
            targetScene = GoodMoneyBadMorality;
        else if (!goodMoney && goodMorality)
            targetScene = BadMoneyGoodMorality;
        else
            targetScene = BadMoneyBadMorality;

        Debug.Log($"[EndingManager] Loading ending: {targetScene}");
        SceneManager.LoadScene(targetScene);
    }
}