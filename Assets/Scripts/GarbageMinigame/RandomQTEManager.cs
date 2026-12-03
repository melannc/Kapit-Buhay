using UnityEngine;
using TMPro;
using System.Collections;

public class RandomQTEManager : MonoBehaviour
{
    [Header("UI")]
    public GameObject qtePanel;
    public TextMeshProUGUI qteEventText;
    public TextMeshProUGUI qteKeyText;
    public TextMeshProUGUI qteTimerText;

    [Header("Events")]
    public string[] qteEvents =
    {
        "There's a rock underneath the Kariton! Avoid it!",
        "A deep pothole is ahead! Steer clear!",
        "Loose trash is blocking the road! Dodge it!",
        "The load is tipping over! Stabilize the Kariton!",
        "A stray animal crossed the path! React quickly!"
    };

    [Header("Timing")]
    public float minIntervalBetweenQTEs = 15f;
    public float maxIntervalBetweenQTEs = 30f;
    public float qteTimeLimit = 2.5f;

    [Header("Penalty")]
    public float damageOnFail = 10f;

    [Header("Input")]
    public KeyCode[] possibleKeys = { KeyCode.W, KeyCode.A, KeyCode.S, KeyCode.D };

    private KeyCode currentKey;
    private bool qteActive;
    private float qteTimeRemaining;
    private float previousTimeScale = 1f;

    void Start()
    {
        if (qtePanel != null)
            qtePanel.SetActive(false);

        StartCoroutine(WaitAndTrigger());
    }

    IEnumerator WaitAndTrigger()
    {
        while (true)
        {
            float wait = Random.Range(minIntervalBetweenQTEs, maxIntervalBetweenQTEs);
            yield return new WaitForSeconds(wait);

            if (GarbageMinigameManager.Instance == null || qteActive)
                continue;

            // Do not interrupt an active trash-key sequence.
            if (IsTrashSequenceActive())
                continue;

            TriggerQTE();
        }
    }

    bool IsTrashSequenceActive()
    {
        Trash[] trashItems = FindObjectsByType<Trash>(FindObjectsSortMode.None);

        foreach (Trash trash in trashItems)
        {
            if (trash.IsSequenceActive)
                return true;
        }

        return false;
    }

    void TriggerQTE()
    {
        currentKey = possibleKeys[Random.Range(0, possibleKeys.Length)];
        qteTimeRemaining = qteTimeLimit;
        qteActive = true;

        if (qteEventText != null && qteEvents.Length > 0)
            qteEventText.text = qteEvents[Random.Range(0, qteEvents.Length)];

        if (qteKeyText != null)
            qteKeyText.text = $"Press {currentKey}!";

        previousTimeScale = Time.timeScale;
        Time.timeScale = 0f;

        if (qtePanel != null)
            qtePanel.SetActive(true);
    }

    void Update()
    {
        if (!qteActive) return;

        qteTimeRemaining -= Time.unscaledDeltaTime;

        if (qteTimerText != null)
            qteTimerText.text = $"{qteTimeRemaining:F1}s";

        if (Input.GetKeyDown(currentKey))
        {
            EndQTE(true);
            return;
        }

        foreach (KeyCode key in possibleKeys)
        {
            if (key != currentKey && Input.GetKeyDown(key))
            {
                EndQTE(false);
                return;
            }
        }

        if (qteTimeRemaining <= 0f)
            EndQTE(false);
    }

    void EndQTE(bool success)
    {
        Time.timeScale = previousTimeScale;
        qteActive = false;

        if (qtePanel != null)
            qtePanel.SetActive(false);

        if (!success && GarbageMinigameManager.Instance != null)
        {
            GarbageMinigameManager.Instance.DamageKariton(damageOnFail);
            Debug.Log($"QTE failed! Kariton took {damageOnFail} damage.");
        }
        else
        {
            Debug.Log("QTE succeeded!");
        }
    }

    void OnDisable()
    {
        if (!qteActive) return;

        Time.timeScale = previousTimeScale;
        qteActive = false;
    }
}