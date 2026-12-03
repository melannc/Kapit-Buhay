using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class RepairMinigameScript : MonoBehaviour
{
    [Header("Sequence")]
    public float timeLimit = 15f;

    [Header("Hunger Cost")]
    public float hungerDrainOnWin = 5f;
    public float hungerDrainOnLose = 5f;

    [Header("UI")]
    public GameObject minigamePanel;
    public TextMeshProUGUI currentKeyText;
    public TextMeshProUGUI pressCountText;
    public TextMeshProUGUI timerText;
    public TextMeshProUGUI resultText;

    [Header("Key Feedback")]
    [Tooltip("The KeyFeedback component on CurrentKeyBG")]
    public KeyFeedback keyFeedback;

    [Header("SFX")]
    public AudioClip karitonFixSFX;

    // --- NEW: CAMERA GAME OBJECT REFERENCES ---
    [Header("Cameras")]
    [Tooltip("Drag your 3rdPOVCam GameObject from the hierarchy here")]
    public GameObject thirdPersonCam;
    [Tooltip("Drag your RepairCam GameObject from the hierarchy here")]
    public GameObject repairCam;

    [Header("Dev")]
    [Tooltip("ON: Escape exits the minigame (for testing). OFF: Escape does nothing here.")]
    public bool allowEscapeExit = false;

    private struct SequenceStep
    {
        public KeyCode key;
        public int requiredPresses;
    }

    private List<SequenceStep> sequence;
    private int currentStepIndex = 0;
    private int currentPressCount = 0;
    private float timeRemaining;
    private bool isRunning = false;

    private Animator totoAnim;
    private TotoMovementSc totoMove;
    private TotoAnimatorSc totoAnimatorScript;

    public void StartMinigame()
    {
        sequence = new List<SequenceStep>();

        // How many steps in the sequence? (You can make this a variable, but 4 is good)
        int totalSteps = 4; 

        for (int i = 0; i < totalSteps; i++)
        {
            // Generate a random letter from A to Z
            // (int)KeyCode.A is 97, (int)KeyCode.Z is 122
            int randomKeyInt = Random.Range((int)KeyCode.A, (int)KeyCode.Z + 1);
            KeyCode randomKey = (KeyCode)randomKeyInt;

            sequence.Add(new SequenceStep
            {
                key = randomKey,
                requiredPresses = Random.Range(3, 6)
            });
        }

        currentStepIndex = 0;
        currentPressCount = 0;
        timeRemaining = timeLimit;
        isRunning = true;

        minigamePanel.SetActive(true);
        resultText.gameObject.SetActive(false);
        UpdateUI();

        // --- CAMERA SWITCHING ---
        if (thirdPersonCam != null) thirdPersonCam.SetActive(false);
        if (repairCam != null) repairCam.SetActive(true);

        GameState.InputLocked = true;

        totoMove = FindFirstObjectByType<TotoMovementSc>();
        if (totoMove != null)
        {
            totoMove.enabled = false; 

            totoAnimatorScript = totoMove.GetComponent<TotoAnimatorSc>();
            if (totoAnimatorScript != null)
                totoAnimatorScript.enabled = false;

            totoAnim = totoMove.GetComponent<Animator>();
            if (totoAnim != null)
            {
                totoAnim.SetBool("IsRepairing", true); 
            }
        }

        Debug.Log("Kariton repair minigame started with random letters!");
    }

    void OnDestroy()
    {
        // never leave controls locked if the scene unloads mid-minigame
        GameState.InputLocked = false;
    }

    void Update()
    {
        if (!isRunning) return;

        timeRemaining -= Time.deltaTime;
        timerText.text = $"{timeRemaining:F1}s";

        if (timeRemaining <= 0f)
        {
            EndMinigame(false);
            return;
        }

        SequenceStep step = sequence[currentStepIndex];

        if (Input.GetKeyDown(step.key))
        {
            currentPressCount++;
            AudioManager.Instance?.PlaySFX(karitonFixSFX);

            if (keyFeedback != null)
                keyFeedback.PlayCorrect();

            UpdateUI();

            if (currentPressCount >= step.requiredPresses)
            {
                currentStepIndex++;
                currentPressCount = 0;

                if (currentStepIndex >= sequence.Count)
                {
                    EndMinigame(true);
                    return;
                }

                UpdateUI();
            }
        }
        else if (WasWrongKeyPressed(step.key))
        {
            if (keyFeedback != null)
                keyFeedback.PlayWrong();
        }

        // DEV — escape to exit (only if enabled in the Inspector)
        if (allowEscapeExit && Input.GetKeyDown(KeyCode.Escape))
        {
            CancelInvoke();
            isRunning = false;
            FinishUp();
        }
    }

    // True if any letter key other than the expected one was pressed this frame.
    // Only A-Z are checked, so Escape, Shift, mouse buttons, etc. are ignored.
        // True if any letter key (A-Z) other than the expected one was pressed this frame.
    bool WasWrongKeyPressed(KeyCode expected)
    {
        if (!Input.anyKeyDown) return false;

        for (KeyCode k = KeyCode.A; k <= KeyCode.Z; k++)
        {
            // If the player pressed a letter, and it's NOT the one we want
            if (k != expected && Input.GetKeyDown(k))
                return true;
        }

        return false;
    }

    void UpdateUI()
    {
        SequenceStep step = sequence[currentStepIndex];
        currentKeyText.text = $"{step.key}";
        pressCountText.text = $"{currentPressCount} / {step.requiredPresses}";
    }

    void EndMinigame(bool won)
    {
        isRunning = false;
        resultText.gameObject.SetActive(true);

        //   FIX: FIRE THIS IMMEDIATELY WHEN THE RESULT IS DECIDED! 
        if (ScreenOverlayFX.Instance != null)
        {
            // Firing this right away gives it the full 2-second window 
            // while the results text is active on screen!
            ScreenOverlayFX.Instance.TriggerFlash(won, 2.0f); 
        }

        if (won)
        {
            resultText.text = "Kariton Fixed!";
            GameManager.Instance.CompleteKaritonRepair();
            FindFirstObjectByType<KaritonRepairSceneManager>().ConsumeScrapsMaterials();
            Debug.Log("Kariton repair WON");
        }
        else
        {
            resultText.text = "Failed! Try again.";
            GameManager.Instance.DrainHunger(hungerDrainOnLose);
            FindFirstObjectByType<KaritonRepairSceneManager>().ConsumeScrapsMaterials();
            Debug.Log("Kariton repair LOST");
        }

        
        // REMOVE the old duplicate ScreenOverlayFX block that was down here!

        Invoke(nameof(FinishUp), 2f);
    }

    void FinishUp()
    {
        if (totoAnim != null)
        {
            totoAnim.SetBool("IsRepairing", false); // Smoothly breaks out of the loop
        }

        // give Toto his controls and animations back
        if (totoAnimatorScript != null)
            totoAnimatorScript.enabled = true;

        if (totoMove != null)
            totoMove.enabled = true;

        GameState.InputLocked = false;

        // --- NEW: RESTORE CAMERAS ON EXIT ---
        if (repairCam != null) repairCam.SetActive(false);
        if (thirdPersonCam != null) thirdPersonCam.SetActive(true);

        minigamePanel.SetActive(false);
        FindFirstObjectByType<FirstPersonCamera>().ExitFirstPerson();
    }
}