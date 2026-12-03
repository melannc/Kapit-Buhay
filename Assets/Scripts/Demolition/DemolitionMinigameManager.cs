using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class DemolitionMinigameManager : MonoBehaviour
{
    [Header("Cameras")]
    public GameObject thirdPersonCam;
    public GameObject demolitionCam;

    [Header("World Space Canvas")]
    public Canvas minigameCanvas;       // set this Canvas's Render Mode to World Space
    public Vector3 canvasOffset = new Vector3(0, 1.5f, 0); // fallback only, used if no Collider found
    public float canvasHeightMargin = 0.5f;

    [Header("Phase 1 - Key Sequence UI")]
    public GameObject sequencePanel;
    public List<GameObject> keySlots;
    public List<TextMeshProUGUI> keyTexts;
    public TextMeshProUGUI sequenceTimerText;

    [Header("Phase 1 - Settings (index 0=Small, 1=Medium, 2=Large)")]
    public int[] sequenceLength = { 3, 4, 5 };
    public float[] sequenceTimeLimit = { 8f, 10f, 12f };

    [Header("Phase 1 - Wrong Key Feedback")]
    [Tooltip("ON: a wrong key fails the minigame (after the shake). OFF: it only shakes and the player keeps going.")]
    public bool wrongKeyFailsMinigame = true;
    [Tooltip("How long to let the shake play before failing")]
    public float wrongKeyFailDelay = 0.35f;

    [Header("Phase 2 - Timing Bar UI")]
    public GameObject timingBarPanel;
    public RectTransform barTrack;
    public RectTransform movingSquare;
    public RectTransform targetZoneVisual;

    [Header("Phase 2 - Settings (index 0=Small, 1=Medium, 2=Large)")]
    [Tooltip("The base speed of the bar. We will multiply this based on sequence length.")]
    public float[] baseBarSpeed = { 1.5f, 2f, 2.5f }; 
    public float[] targetZoneWidth = { 80f, 55f, 35f };

    [Header("Phase 2 - Path Tuning")]
    public float pathEdgeMargin = 10f;

    [Header("Result Message UI")]
    public GameObject resultPanel;
    public TextMeshProUGUI resultText;
    public string successMessage = "Success!";
    public string failMessage = "Failed!";
    public float resultDisplayDuration = 1.5f;

    [Header("Pickup Animation")]
    public float pickupAnimationDuration = 1f; // match your picking-up-debris clip length

    [Header("Carried Debris")]
    public Transform debrisHoldPoint;

    private enum Phase { None, KeySequence, TimingBar }
    private Phase currentPhase = Phase.None;

    private DebrisCollectible currentTarget;
    private int currentSizeIndex;
    private bool isRunning = false;
    private bool pendingSuccess = false;

    private List<KeyCode> sequence = new List<KeyCode>();
    private int sequenceIndex = 0;
    private float phase1TimeRemaining;

    private float barTimer = 0f;
    private float currentBarSpeed = 1f; // Calculated dynamically

    // Returns false (and starts nothing) if the debris won't fit in the wheelbarrow
    public bool StartMinigame(DebrisCollectible target)
    {
        // block debris that would push the carried total over the capacity
        if (DemolitionInventory.Instance != null &&
            !DemolitionInventory.Instance.CanFit(target.itemData))
        {
            DemolitionInventory.Instance.ShowFullMessage(
                $"Not enough room! Space left: {DemolitionInventory.Instance.RemainingCapacity}");
            return false;
        }

        currentTarget = target;
        currentSizeIndex = (int)target.itemData.debrisSize;

        if (minigameCanvas != null)
            minigameCanvas.gameObject.SetActive(true);

        if (resultPanel != null) resultPanel.SetActive(false);

        if (thirdPersonCam != null) thirdPersonCam.SetActive(false);
        if (demolitionCam != null) demolitionCam.SetActive(true);

        TotoMovementSc movement = FindFirstObjectByType<TotoMovementSc>();
        if (movement != null)
        {
            movement.enabled = false;

            TotoAnimatorSc animatorScript = movement.GetComponent<TotoAnimatorSc>();
            if (animatorScript != null) animatorScript.enabled = false;

            Animator anim = movement.GetComponent<Animator>();
            if (anim != null) anim.enabled = false;
        }

        StartKeySequencePhase();
        return true;
    }

    private void StartKeySequencePhase()
    {
        currentPhase = Phase.KeySequence;
        isRunning = true;

        sequence.Clear();
        int length = sequenceLength[currentSizeIndex];
        
        for (int i = 0; i < length; i++)
        {
            KeyCode randomKey;
            // Generate A-Z, but skip Q and F
            do
            {
                int randomKeyInt = Random.Range((int)KeyCode.A, (int)KeyCode.Z + 1);
                randomKey = (KeyCode)randomKeyInt;
            } 
            while (randomKey == KeyCode.Q || randomKey == KeyCode.F);

            sequence.Add(randomKey);
        }

        sequenceIndex = 0;
        phase1TimeRemaining = sequenceTimeLimit[currentSizeIndex];

        // CALCULATE BAR SPEED HERE
        // If sequence length is longer, bar speed increases.
        // (e.g., 3 keys = base speed. 4 keys = base + 20%. 5 keys = base + 40%.)
        float speedMultiplier = 1f + ((length - 3) * 0.2f); 
        currentBarSpeed = baseBarSpeed[currentSizeIndex] * speedMultiplier;

        if (sequencePanel != null) sequencePanel.SetActive(true);
        if (timingBarPanel != null) timingBarPanel.SetActive(false);

        UpdateSequenceDisplay();
    }

    void Update()
    {
        // Keep billboarding the canvas as long as it's visible, even during result display
        if (minigameCanvas != null && minigameCanvas.gameObject.activeSelf && demolitionCam != null)
        {
            Camera cam = demolitionCam.GetComponent<Camera>();
            if (cam != null)
            {
                minigameCanvas.transform.rotation =
                    Quaternion.LookRotation(minigameCanvas.transform.position - cam.transform.position);
            }
        }

        if (!isRunning) return;

        if (currentPhase == Phase.KeySequence)
            UpdateKeySequencePhase();
        else if (currentPhase == Phase.TimingBar)
            UpdateTimingBarPhase();
    }

    private void UpdateKeySequencePhase()
    {
        phase1TimeRemaining -= Time.deltaTime;
        if (sequenceTimerText != null)
            sequenceTimerText.text = $"{phase1TimeRemaining:F1}s";

        if (phase1TimeRemaining <= 0f)
        {
            FailMinigame();
            return;
        }

        KeyCode expectedKey = sequence[sequenceIndex];

        // Check A-Z, ignoring Q and F
        if (Input.anyKeyDown)
        {
            for (KeyCode k = KeyCode.A; k <= KeyCode.Z; k++)
            {
                if (k == KeyCode.Q || k == KeyCode.F) continue;

                if (Input.GetKeyDown(k))
                {
                    if (k == expectedKey)
                    {
                        GetFeedback(sequenceIndex)?.PlayCorrect();

                        sequenceIndex++;
                        if (sequenceIndex >= sequence.Count)
                            StartTimingBarPhase();
                        else
                            UpdateSequenceDisplay();
                    }
                    else
                    {
                        GetFeedback(sequenceIndex)?.PlayWrong();

                        if (wrongKeyFailsMinigame)
                            StartCoroutine(FailAfterShake());
                    }
                    break;
                }
            }
        }
    }

    // Lets the shake play for a moment before the minigame fails
    private IEnumerator FailAfterShake()
    {
        isRunning = false; // ignore any more input during the delay
        yield return new WaitForSecondsRealtime(wrongKeyFailDelay);
        FailMinigame();
    }

    private KeyFeedback GetFeedback(int slotIndex)
    {
        if (slotIndex < 0 || slotIndex >= keySlots.Count) return null;
        if (keySlots[slotIndex] == null) return null;

        return keySlots[slotIndex].GetComponentInChildren<KeyFeedback>();
    }

    private void UpdateSequenceDisplay()
    {
        for (int i = 0; i < keySlots.Count; i++)
        {
            bool slotActive = i < sequence.Count;

            if (keySlots[i] != null)
                keySlots[i].SetActive(slotActive);

            if (!slotActive) continue;
            if (i >= keyTexts.Count || keyTexts[i] == null) continue;

            keyTexts[i].text = sequence[i].ToString();

            if (i < sequenceIndex)
                keyTexts[i].color = Color.green;
            else if (i == sequenceIndex)
                keyTexts[i].color = Color.black;
            else
                keyTexts[i].color = Color.white;
        }
    }

    private void StartTimingBarPhase()
    {
        currentPhase = Phase.TimingBar;
        barTimer = 0f;

        if (sequencePanel != null) sequencePanel.SetActive(false);
        if (timingBarPanel != null) timingBarPanel.SetActive(true);

        if (targetZoneVisual != null)
        {
            Vector2 size = targetZoneVisual.sizeDelta;
            size.x = targetZoneWidth[currentSizeIndex];
            targetZoneVisual.sizeDelta = size;
        }
    }

    private void UpdateTimingBarPhase()
    {
        barTimer += Time.deltaTime;

        float halfTrackWidth = barTrack.rect.width / 2f;
        float squareHalfWidth = movingSquare != null ? movingSquare.rect.width / 2f : 0f;
        float usableHalfWidth = halfTrackWidth - squareHalfWidth - pathEdgeMargin;

        // Use the dynamically calculated speed
        float pos = Mathf.Sin(barTimer * currentBarSpeed) * usableHalfWidth;

        if (movingSquare != null)
            movingSquare.anchoredPosition = new Vector2(pos, movingSquare.anchoredPosition.y);

        if (Input.GetKeyDown(KeyCode.Space))
        {
            float distanceFromCenter = Mathf.Abs(pos);
            if (distanceFromCenter <= targetZoneWidth[currentSizeIndex] / 2f)
                WinMinigame();
            else
                FailMinigame();
        }
    }

    private void WinMinigame()
    {
        ShowResult(successMessage, true);
    }

    private void FailMinigame()
    {
        ShowResult(failMessage, false);
    }

    private void ShowResult(string message, bool success)
    {
        isRunning = false;
        currentPhase = Phase.None;
        pendingSuccess = success;

        if (sequencePanel != null) sequencePanel.SetActive(false);
        if (timingBarPanel != null) timingBarPanel.SetActive(false);

        if (resultPanel != null) resultPanel.SetActive(true);
        if (resultText != null) resultText.text = message;

        CancelInvoke(nameof(FinishMinigameResult));
        Invoke(nameof(FinishMinigameResult), resultDisplayDuration);
    }

    private void FinishMinigameResult()
    {
        if (resultPanel != null) resultPanel.SetActive(false);

        if (GameManager.Instance != null)
            GameManager.Instance.DrainHunger(2f);

        if (pendingSuccess)
        {
            StartCoroutine(PlayPickupThenCollect(currentTarget));
        }
        else
        {
            EndMinigame();
            currentTarget?.OnMinigameFail();
        }

        currentTarget = null;
    }

    private IEnumerator PlayPickupThenCollect(DebrisCollectible target)
    {
        TotoMovementSc movement = FindFirstObjectByType<TotoMovementSc>();

        if (movement != null)
        {
            movement.ClearBufferedJump();
            movement.isPickingDebris = true;

            EndMinigame(); // enables Animator and returns to third-person camera

            yield return new WaitForSeconds(pickupAnimationDuration);

            movement.ClearBufferedJump();
            movement.isPickingDebris = false;
            movement.isCarryingDebris = true;
            movement.carriedDebris = target;
        }

        target?.OnMinigameSuccess(debrisHoldPoint);
    }

    private void EndMinigame()
    {
        if (minigameCanvas != null) minigameCanvas.gameObject.SetActive(false);

        if (demolitionCam != null) demolitionCam.SetActive(false);
        if (thirdPersonCam != null) thirdPersonCam.SetActive(true);

        TotoMovementSc movement = FindFirstObjectByType<TotoMovementSc>();
        if (movement != null)
        {
            movement.enabled = true;

            TotoAnimatorSc animatorScript = movement.GetComponent<TotoAnimatorSc>();
            if (animatorScript != null) animatorScript.enabled = true;

            Animator anim = movement.GetComponent<Animator>();
            if (anim != null) anim.enabled = true;
        }
    }
}

// using System.Collections;
// using System.Collections.Generic;
// using UnityEngine;
// using TMPro;

// public class DemolitionMinigameManager : MonoBehaviour
// {
//     [Header("Cameras")]
//     public GameObject thirdPersonCam;
//     public GameObject demolitionCam;

//     [Header("World Space Canvas")]
//     public Canvas minigameCanvas;       // set this Canvas's Render Mode to World Space
//     public Vector3 canvasOffset = new Vector3(0, 1.5f, 0); // fallback only, used if no Collider found
//     public float canvasHeightMargin = 0.5f;

//     [Header("Phase 1 - Key Sequence UI")]
//     public GameObject sequencePanel;
//     public List<GameObject> keySlots;
//     public List<TextMeshProUGUI> keyTexts;
//     public TextMeshProUGUI sequenceTimerText;

//     [Header("Phase 1 - Settings (index 0=Small, 1=Medium, 2=Large)")]
//     public int[] sequenceLength = { 3, 4, 5 };
//     public float[] sequenceTimeLimit = { 8f, 10f, 12f };

//     [Header("Phase 1 - Wrong Key Feedback")]
//     [Tooltip("ON: a wrong key fails the minigame (after the shake). OFF: it only shakes and the player keeps going.")]
//     public bool wrongKeyFailsMinigame = true;
//     [Tooltip("How long to let the shake play before failing")]
//     public float wrongKeyFailDelay = 0.35f;

//     [Header("Phase 2 - Timing Bar UI")]
//     public GameObject timingBarPanel;
//     public RectTransform barTrack;
//     public RectTransform movingSquare;
//     public RectTransform targetZoneVisual;

//     [Header("Phase 2 - Settings (index 0=Small, 1=Medium, 2=Large)")]
//     public float[] barSpeed = { 1.5f, 2f, 2.5f };
//     public float[] targetZoneWidth = { 80f, 55f, 35f };

//     [Header("Phase 2 - Path Tuning")]
//     public float pathEdgeMargin = 10f;

//     [Header("Result Message UI")]
//     public GameObject resultPanel;
//     public TextMeshProUGUI resultText;
//     public string successMessage = "Success!";
//     public string failMessage = "Failed!";
//     public float resultDisplayDuration = 1.5f;

//     [Header("Pickup Animation")]
//     public float pickupAnimationDuration = 1f; // match your picking-up-debris clip length

//     [Header("Carried Debris")]
//     public Transform debrisHoldPoint;

//     private static readonly KeyCode[] possibleKeys =
//         { KeyCode.H, KeyCode.J, KeyCode.K, KeyCode.L };

//     private enum Phase { None, KeySequence, TimingBar }
//     private Phase currentPhase = Phase.None;

//     private DebrisCollectible currentTarget;
//     private int currentSizeIndex;
//     private bool isRunning = false;
//     private bool pendingSuccess = false;

//     private List<KeyCode> sequence = new List<KeyCode>();
//     private int sequenceIndex = 0;
//     private float phase1TimeRemaining;

//     private float barTimer = 0f;

//     // Returns false (and starts nothing) if the debris won't fit in the wheelbarrow
//     public bool StartMinigame(DebrisCollectible target)
//     {
//         // block debris that would push the carried total over the capacity
//         if (DemolitionInventory.Instance != null &&
//             !DemolitionInventory.Instance.CanFit(target.itemData))
//         {
//             DemolitionInventory.Instance.ShowFullMessage(
//                 $"Not enough room! Space left: {DemolitionInventory.Instance.RemainingCapacity}");
//             return false;
//         }

//         currentTarget = target;
//         currentSizeIndex = (int)target.itemData.debrisSize;

//         if (minigameCanvas != null)
//             minigameCanvas.gameObject.SetActive(true);

//         if (resultPanel != null) resultPanel.SetActive(false);

//         if (thirdPersonCam != null) thirdPersonCam.SetActive(false);
//         if (demolitionCam != null) demolitionCam.SetActive(true);

//         TotoMovementSc movement = FindFirstObjectByType<TotoMovementSc>();
//         if (movement != null)
//         {
//             movement.enabled = false;

//             TotoAnimatorSc animatorScript = movement.GetComponent<TotoAnimatorSc>();
//             if (animatorScript != null) animatorScript.enabled = false;

//             Animator anim = movement.GetComponent<Animator>();
//             if (anim != null) anim.enabled = false;
//         }

//         StartKeySequencePhase();
//         return true;
//     }

//     private void StartKeySequencePhase()
//     {
//         currentPhase = Phase.KeySequence;
//         isRunning = true;

//         sequence.Clear();
//         int length = sequenceLength[currentSizeIndex];
//         for (int i = 0; i < length; i++)
//             sequence.Add(possibleKeys[Random.Range(0, possibleKeys.Length)]);

//         sequenceIndex = 0;
//         phase1TimeRemaining = sequenceTimeLimit[currentSizeIndex];

//         if (sequencePanel != null) sequencePanel.SetActive(true);
//         if (timingBarPanel != null) timingBarPanel.SetActive(false);

//         UpdateSequenceDisplay();
//     }

//     void Update()
//     {
//         // Keep billboarding the canvas as long as it's visible, even during result display
//         if (minigameCanvas != null && minigameCanvas.gameObject.activeSelf && demolitionCam != null)
//         {
//             Camera cam = demolitionCam.GetComponent<Camera>();
//             if (cam != null)
//             {
//                 minigameCanvas.transform.rotation =
//                     Quaternion.LookRotation(minigameCanvas.transform.position - cam.transform.position);
//             }
//         }

//         if (!isRunning) return;

//         if (currentPhase == Phase.KeySequence)
//             UpdateKeySequencePhase();
//         else if (currentPhase == Phase.TimingBar)
//             UpdateTimingBarPhase();
//     }

//     private void UpdateKeySequencePhase()
//     {
//         phase1TimeRemaining -= Time.deltaTime;
//         if (sequenceTimerText != null)
//             sequenceTimerText.text = $"{phase1TimeRemaining:F1}s";

//         if (phase1TimeRemaining <= 0f)
//         {
//             FailMinigame();
//             return;
//         }

//         KeyCode expectedKey = sequence[sequenceIndex];

//         foreach (KeyCode key in possibleKeys)
//         {
//             if (Input.GetKeyDown(key))
//             {
//                 if (key == expectedKey)
//                 {
//                     // flash the slot that was just completed green
//                     GetFeedback(sequenceIndex)?.PlayCorrect();

//                     sequenceIndex++;
//                     if (sequenceIndex >= sequence.Count)
//                         StartTimingBarPhase();
//                     else
//                         UpdateSequenceDisplay();
//                 }
//                 else
//                 {
//                     // shake + red tint on the slot the player was supposed to hit
//                     GetFeedback(sequenceIndex)?.PlayWrong();

//                     if (wrongKeyFailsMinigame)
//                         StartCoroutine(FailAfterShake());
//                 }
//                 break;
//             }
//         }
//     }

//     // Lets the shake play for a moment before the minigame fails
//     private IEnumerator FailAfterShake()
//     {
//         isRunning = false; // ignore any more input during the delay
//         yield return new WaitForSecondsRealtime(wrongKeyFailDelay);
//         FailMinigame();
//     }

//     private KeyFeedback GetFeedback(int slotIndex)
//     {
//         if (slotIndex < 0 || slotIndex >= keySlots.Count) return null;
//         if (keySlots[slotIndex] == null) return null;

//         return keySlots[slotIndex].GetComponentInChildren<KeyFeedback>();
//     }

//     private void UpdateSequenceDisplay()
//     {
//         for (int i = 0; i < keySlots.Count; i++)
//         {
//             bool slotActive = i < sequence.Count;

//             if (keySlots[i] != null)
//                 keySlots[i].SetActive(slotActive);

//             if (!slotActive) continue;
//             if (i >= keyTexts.Count || keyTexts[i] == null) continue;

//             keyTexts[i].text = sequence[i].ToString();

//             if (i < sequenceIndex)
//                 keyTexts[i].color = Color.green;
//             else if (i == sequenceIndex)
//                 keyTexts[i].color = Color.black;
//             else
//                 keyTexts[i].color = Color.white;
//         }
//     }

//     private void StartTimingBarPhase()
//     {
//         currentPhase = Phase.TimingBar;
//         barTimer = 0f;

//         if (sequencePanel != null) sequencePanel.SetActive(false);
//         if (timingBarPanel != null) timingBarPanel.SetActive(true);

//         if (targetZoneVisual != null)
//         {
//             Vector2 size = targetZoneVisual.sizeDelta;
//             size.x = targetZoneWidth[currentSizeIndex];
//             targetZoneVisual.sizeDelta = size;
//         }
//     }

//     private void UpdateTimingBarPhase()
//     {
//         barTimer += Time.deltaTime;

//         float halfTrackWidth = barTrack.rect.width / 2f;
//         float squareHalfWidth = movingSquare != null ? movingSquare.rect.width / 2f : 0f;
//         float usableHalfWidth = halfTrackWidth - squareHalfWidth - pathEdgeMargin;

//         float pos = Mathf.Sin(barTimer * barSpeed[currentSizeIndex]) * usableHalfWidth;

//         if (movingSquare != null)
//             movingSquare.anchoredPosition = new Vector2(pos, movingSquare.anchoredPosition.y);

//         if (Input.GetKeyDown(KeyCode.Space))
//         {
//             float distanceFromCenter = Mathf.Abs(pos);
//             if (distanceFromCenter <= targetZoneWidth[currentSizeIndex] / 2f)
//                 WinMinigame();
//             else
//                 FailMinigame();
//         }
//     }

//     private void WinMinigame()
//     {
//         ShowResult(successMessage, true);
//     }

//     private void FailMinigame()
//     {
//         ShowResult(failMessage, false);
//     }

//     private void ShowResult(string message, bool success)
//     {
//         isRunning = false;
//         currentPhase = Phase.None;
//         pendingSuccess = success;

//         if (sequencePanel != null) sequencePanel.SetActive(false);
//         if (timingBarPanel != null) timingBarPanel.SetActive(false);

//         if (resultPanel != null) resultPanel.SetActive(true);
//         if (resultText != null) resultText.text = message;

//         CancelInvoke(nameof(FinishMinigameResult));
//         Invoke(nameof(FinishMinigameResult), resultDisplayDuration);
//     }

//     private void FinishMinigameResult()
//     {
//         if (resultPanel != null) resultPanel.SetActive(false);

//         if (GameManager.Instance != null)
//             GameManager.Instance.DrainHunger(2f);

//         if (pendingSuccess)
//         {
//             StartCoroutine(PlayPickupThenCollect(currentTarget));
//         }
//         else
//         {
//             EndMinigame();
//             currentTarget?.OnMinigameFail();
//         }

//         currentTarget = null;
//     }

//     private IEnumerator PlayPickupThenCollect(DebrisCollectible target)
//     {
//         TotoMovementSc movement = FindFirstObjectByType<TotoMovementSc>();

//         if (movement != null)
//         {
//             movement.ClearBufferedJump();
//             movement.isPickingDebris = true;

//             EndMinigame(); // enables Animator and returns to third-person camera

//             yield return new WaitForSeconds(pickupAnimationDuration);

//             movement.ClearBufferedJump();
//             movement.isPickingDebris = false;
//             movement.isCarryingDebris = true;
//             movement.carriedDebris = target;
//         }

//         target?.OnMinigameSuccess(debrisHoldPoint);
//     }

//     private void EndMinigame()
//     {
//         if (minigameCanvas != null) minigameCanvas.gameObject.SetActive(false);

//         if (demolitionCam != null) demolitionCam.SetActive(false);
//         if (thirdPersonCam != null) thirdPersonCam.SetActive(true);

//         TotoMovementSc movement = FindFirstObjectByType<TotoMovementSc>();
//         if (movement != null)
//         {
//             movement.enabled = true;

//             TotoAnimatorSc animatorScript = movement.GetComponent<TotoAnimatorSc>();
//             if (animatorScript != null) animatorScript.enabled = true;

//             Animator anim = movement.GetComponent<Animator>();
//             if (anim != null) anim.enabled = true;
//         }
//     }
// }