using UnityEngine;

public class EatingScript : MonoBehaviour
{
    [Header("Cooldown Settings")]
    public float cooldownTime = 1.0f;
    private float nextAllowableClickTime = 0f;

    [Header("Food Settings")]
    public float hungerRestoreAmount = 10f;
    public int maxClicks = 3; // number of times player can eat
    private int clickCount = 0;

    void Start()
    {
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
        Time.timeScale = 1;
    }

    void Update()
    {
        if (Input.GetMouseButtonDown(0) && Time.time > nextAllowableClickTime)
        {
            nextAllowableClickTime = Time.time + cooldownTime;

            GameManager.Instance.CompleteEating(hungerRestoreAmount);
            clickCount++;

            Debug.Log($"Ate food. Hunger now: {GameManager.Instance.hunger}. Clicks: {clickCount}/{maxClicks}");

            if (clickCount >= maxClicks)
            {
                Debug.Log("Done eating — returning to previous scene");
                GameManager.Instance.ReturnFromMinigame();
            }
        }
    }
}