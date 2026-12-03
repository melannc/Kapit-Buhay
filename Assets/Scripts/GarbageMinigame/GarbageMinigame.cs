using UnityEngine;
using System.Collections;

public class Trash : MonoBehaviour
{
    [Header("Cart Visual")]
    public GameObject cartVisualPrefab;

    [Header("Item Configuration")]
    public ItemData trashData;

    [Header("Settings")]
    public int sequenceLength = 3;
    public float collectFeedbackDelay = 0.2f;

    [Header("Fumble Settings")]
    [Range(0f, 1f)]
    public float fumbleChance = 0.2f;
    public string fumbleMessage = "The plastic broke!";
    public float fumbleMessageDuration = 1.5f;

    [Header("SFX")]
    public AudioClip collectSuccessSFX;
    public AudioClip fumbleSFX;

    private KeyCode[] sequence;
    private int currentIndex = 0;
    private int failCount = 0;

    private bool playerInside = false;   
    private bool hasClaim = false;       
    private bool isCollecting = false;

    private TrashHighlight highlight;

    // Used by RandomQTEManager to prevent QTEs during trash input.
    public bool IsSequenceActive => hasClaim && !isCollecting;

    void Awake()
    {
        // use one already on the prefab, or add it automatically
        highlight = GetComponentInChildren<TrashHighlight>(true);
        if (highlight == null)
            highlight = gameObject.AddComponent<TrashHighlight>();
    }

    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;
        playerInside = true;
    }

    void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        playerInside = false;

        // if it's already collecting, let that finish
        if (!isCollecting)
            Release();
    }

    void OnDestroy()
    {
        Release();
    }

    void Update()
    {
        bool autoActive = GarbageMinigameManager.Instance != null &&
                          GarbageMinigameManager.Instance.IsAutoLoopActive;

        // switched back to manual walking (Q, timeout, etc.): give the panel up
        if (hasClaim && !autoActive && !isCollecting)
        {
            Release();
            return;
        }

        // not the owner yet: try to claim the panel (first one in wins)
        if (!hasClaim)
        {
            if (playerInside && autoActive && !isCollecting)
                TryClaim();
            return;
        }

        if (isCollecting) return;

                // Check for ANY letter key press (A-Z)
        if (Input.anyKeyDown)
        {
            for (KeyCode k = KeyCode.A; k <= KeyCode.Z; k++)
            {
                // Ignore Q (Exit) and F (Interact)
                if (k == KeyCode.Q || k == KeyCode.F) continue;

                if (Input.GetKeyDown(k))
                {
                    HandleInput(k);
                    break;
                }
            }
        }
    }

    void TryClaim()
    {
        if (TrashSequenceUI.Instance == null) return;

        GenerateSequence();

        if (TrashSequenceUI.Instance.TryClaim(this, sequence))
        {
            hasClaim = true;
            currentIndex = 0;

            if (highlight != null)
                highlight.Set(true);
        }
    }

    void Release()
    {
        if (hasClaim && TrashSequenceUI.Instance != null)
            TrashSequenceUI.Instance.Release(this);

        if (highlight != null)
            highlight.Set(false);

        hasClaim = false;
        currentIndex = 0;
    }

    void GenerateSequence()
    {
        sequence = new KeyCode[sequenceLength];

        for (int i = 0; i < sequenceLength; i++)
        {
            KeyCode randomKey;
            
            // Keep picking a random letter until it's NOT Q and NOT F
            do
            {
                int randomKeyInt = Random.Range((int)KeyCode.A, (int)KeyCode.Z + 1);
                randomKey = (KeyCode)randomKeyInt;
            } 
            while (randomKey == KeyCode.Q || randomKey == KeyCode.F);

            sequence[i] = randomKey;
        }
    }

    void HandleInput(KeyCode key)
    {
        if (sequence == null || currentIndex >= sequence.Length) return;

        if (key == sequence[currentIndex])
        {
            TrashSequenceUI.Instance?.MarkCorrect(currentIndex);
            currentIndex++;

            if (currentIndex >= sequenceLength)
                StartCoroutine(CollectAfterFeedback());
        }
        else
        {
            TrashSequenceUI.Instance?.MarkWrong(currentIndex);
            failCount++;
            currentIndex = 0;
        }
    }

    IEnumerator CollectAfterFeedback()
    {
        isCollecting = true;
        yield return new WaitForSeconds(collectFeedbackDelay);

        if (Random.value < fumbleChance)
            StartCoroutine(ShowFumbleAndDestroy());
        else
            Collect();
    }

    IEnumerator ShowFumbleAndDestroy()
    {
        Release();

        AudioManager.Instance?.PlaySFX(fumbleSFX);

        if (GarbageMinigameManager.Instance != null)
        {
            GarbageMinigameManager.Instance.ShowFumbleMessage(
                fumbleMessage,
                fumbleMessageDuration
            );
        }

        yield return new WaitForSeconds(fumbleMessageDuration);
        Destroy(gameObject);
    }

    void Collect()
    {
        AudioManager.Instance?.PlaySFX(collectSuccessSFX);

        if (GarbageMinigameManager.Instance != null && trashData != null)
        {
            GarbageMinigameManager.Instance.AddTrashItem(trashData);

            if (cartVisualPrefab != null)
                GarbageMinigameManager.Instance.DropTrashIntoKariton(cartVisualPrefab);
        }

        Release();
        Destroy(gameObject);
    }
}