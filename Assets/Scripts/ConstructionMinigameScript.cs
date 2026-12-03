using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ConstructionMinigameScript : MonoBehaviour
{
    [Header("Sequence Settings")]
    public KeyCode[] keySequence = { KeyCode.A, KeyCode.S, KeyCode.D, KeyCode.F, KeyCode.G };
    public int totalRounds = 2;

    [Header("Timer Settings")]
    public float phase1TimeLimit = 3f;

    [Header("Slider Settings")]
    public float sliderSpeed = 2f;
    public float speedIncreasePerRound = 0.5f;
    public float sweetSpotSize = 0.2f;
    public float sweetSpotVisualWidth = 100f;

    [Header("UI — Phase 1")]
    public GameObject phase1Panel;
    public List<TextMeshProUGUI> keyTexts;
    public TextMeshProUGUI timerText; // assign a TMP text for the timer

    [Header("UI — Phase 2")]
    public GameObject phase2Panel;
    public RectTransform sliderTrack;
    public RectTransform sweetSpotRect;
    public RectTransform circleRect;

    [Header("UI — General")]
    public GameObject minigamePanel;
    public GameObject resultPanel;
    public TextMeshProUGUI resultText;
    public TextMeshProUGUI roundText;

    private enum Phase { Phase1, Phase2 }
    private Phase currentPhase;

    private struct SequenceStep
    {
        public KeyCode key;
    }

    private List<SequenceStep> sequence;
    private int currentStepIndex;
    private int currentRound;

    private float sliderValue = 0f;
    private float sliderDirection = 1f;
    private float currentSliderSpeed;
    private float timeRemaining;

    private bool isRunning = false;

    public void StartMinigame()
    {
        TotoMovementSc movement = FindFirstObjectByType<TotoMovementSc>();
        if (movement != null)
        {
            movement.enabled = false;
            Animator anim = movement.GetComponent<Animator>();
            if (anim != null) anim.enabled = false;
        }

        minigamePanel.SetActive(true);
        currentRound = 0;
        StartRound();
    }

    void StartRound()
    {
        currentRound++;
        roundText.text = $"Round {currentRound} / {totalRounds}";
        resultPanel.SetActive(false);
        StartPhase1();
    }

    // -------------------------------------------------------
    // PHASE 1
    // -------------------------------------------------------

    void StartPhase1()
    {
        currentPhase = Phase.Phase1;

        sequence = new List<SequenceStep>();
        List<KeyCode> keys = new List<KeyCode>(keySequence);

        // Shuffle
        for (int i = keys.Count - 1; i > 0; i--)
        {
            int rand = Random.Range(0, i + 1);
            KeyCode temp = keys[i];
            keys[i] = keys[rand];
            keys[rand] = temp;
        }

        foreach (KeyCode key in keys)
            sequence.Add(new SequenceStep { key = key });

        currentStepIndex = 0;
        timeRemaining = phase1TimeLimit;

        phase1Panel.SetActive(true);
        phase2Panel.SetActive(false);

        isRunning = true;
        UpdatePhase1UI();

        Debug.Log($"Round {currentRound} — Phase 1 started");
    }

    void UpdatePhase1UI()
    {
        for (int i = 0; i < keyTexts.Count; i++)
        {
            if (i >= sequence.Count) break;

            if (i < currentStepIndex)
            {
                keyTexts[i].text = sequence[i].key.ToString();
                keyTexts[i].color = Color.gray;
            }
            else if (i == currentStepIndex)
            {
                keyTexts[i].text = sequence[i].key.ToString();
                keyTexts[i].color = Color.white;
            }
            else
            {
                keyTexts[i].text = sequence[i].key.ToString();
                keyTexts[i].color = new Color(1f, 1f, 1f, 0.3f);
            }
        }
    }

    void HandlePhase1Input()
    {
        // Countdown timer
        timeRemaining -= Time.deltaTime;

        if (timerText != null)
            timerText.text = $"{timeRemaining:F1}s";

        if (timeRemaining <= 0f)
        {
            Debug.Log("Time's up! Fail.");
            Fail();
            return;
        }

        foreach (KeyCode key in keySequence)
        {
            if (!Input.GetKeyDown(key)) continue;

            if (key == sequence[currentStepIndex].key)
            {
                currentStepIndex++;

                if (currentStepIndex >= sequence.Count)
                {
                    Debug.Log("Phase 1 complete — starting Phase 2");
                    StartPhase2();
                    return;
                }

                UpdatePhase1UI();
            }
            else
            {
                Debug.Log($"Wrong key! Pressed {key}, expected {sequence[currentStepIndex].key}");
                Fail();
                return;
            }
        }
    }

    // -------------------------------------------------------
    // PHASE 2
    // -------------------------------------------------------

    void StartPhase2()
    {
        currentPhase = Phase.Phase2;
        phase1Panel.SetActive(false);
        phase2Panel.SetActive(true);

        if (timerText != null)
            timerText.text = "";

        sliderValue = 0f;
        sliderDirection = 1f;
        currentSliderSpeed = sliderSpeed + (speedIncreasePerRound * (currentRound - 1));

        sweetSpotRect.sizeDelta = new Vector2(sweetSpotVisualWidth, sliderTrack.rect.height);
        sweetSpotRect.anchoredPosition = Vector2.zero;

        Debug.Log($"Round {currentRound} — Phase 2 started, speed: {currentSliderSpeed}");
    }

    void HandlePhase2()
    {
        sliderValue += sliderDirection * currentSliderSpeed * Time.deltaTime;

        if (sliderValue >= 1f) { sliderValue = 1f; sliderDirection = -1f; }
        else if (sliderValue <= 0f) { sliderValue = 0f; sliderDirection = 1f; }

        float trackWidth = sliderTrack.rect.width;
        float posX = Mathf.Lerp(-trackWidth / 2f, trackWidth / 2f, sliderValue);
        circleRect.anchoredPosition = new Vector2(posX, 0f);

        if (Input.GetKeyDown(KeyCode.Space))
        {
            float sweetSpotMin = 0.5f - sweetSpotSize / 2f;
            float sweetSpotMax = 0.5f + sweetSpotSize / 2f;

            if (sliderValue >= sweetSpotMin && sliderValue <= sweetSpotMax)
            {
                Debug.Log("Perfect timing!");
                CompleteRound();
            }
            else
            {
                Debug.Log("Missed!");
                Fail();
            }
        }
    }

    // -------------------------------------------------------
    // ROUND / GAME FLOW
    // -------------------------------------------------------

    void CompleteRound()
    {
        isRunning = false;
        phase2Panel.SetActive(false);

        if (currentRound >= totalRounds)
            ShowResult("Minigame Complete!", true);
        else
            Invoke(nameof(StartRound), 1.5f);
    }

    void Fail()
    {
        isRunning = false;
        phase1Panel.SetActive(false);
        phase2Panel.SetActive(false);
        ShowResult("Failed! Try Again.", false);
    }

    void ShowResult(string message, bool won)
    {
        resultPanel.SetActive(true);
        resultText.text = message;

        if (won)
            Invoke(nameof(FinishMinigame), 2f);
        else
            Invoke(nameof(ExitMinigame), 2f);
    }

    public void RestartMinigame()
    {
        currentRound = 0;
        StartRound();
    }

    void ExitMinigame()
    {
        resultPanel.SetActive(false);
        minigamePanel.SetActive(false);

        TotoMovementSc movement = FindFirstObjectByType<TotoMovementSc>();
        if (movement != null)
        {
            movement.enabled = true;
            Animator anim = movement.GetComponent<Animator>();
            if (anim != null) anim.enabled = true;
        }

        Debug.Log("Exited minigame after fail");
    }

    void FinishMinigame()
    {
        resultPanel.SetActive(false);
        minigamePanel.SetActive(false);

        TotoMovementSc movement = FindFirstObjectByType<TotoMovementSc>();
        if (movement != null)
        {
            movement.enabled = true;
            Animator anim = movement.GetComponent<Animator>();
            if (anim != null) anim.enabled = true;
        }

        Debug.Log("Minigame fully completed!");
        GameManager.Instance.Work(25);
    }

    void Update()
    {
        if (!isRunning) return;

        if (currentPhase == Phase.Phase1)
            HandlePhase1Input();
        else if (currentPhase == Phase.Phase2)
            HandlePhase2();

        // DEV ONLY — press Escape to instantly exit
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            CancelInvoke();
            ExitMinigame();
        }
    }
}