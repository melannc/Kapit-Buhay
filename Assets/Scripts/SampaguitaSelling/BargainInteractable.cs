using UnityEngine;

public class BargainInteractable : MonoBehaviour, IInteractable
{
    [Header("NPC Info")]
    public string npcName = "Aling Rosa";

    [Header("Price Range")]
    public float minAcceptablePrice = 20f;
    public float maxAcceptablePrice = 50f;

    [Header("Slider Range")]
    public float sliderMin = 20f;
    public float sliderMax = 50f;

    [Header("NPC Responses (Tagalog)")]
    [TextArea(2, 5)]
    public string negativeResponse1;

    [TextArea(2, 5)]
    public string negativeResponse2;

    [TextArea(2, 5)]
    public string negativeResponse3;

    [TextArea(2, 5)]
    public string positiveResponse;

    [Header("NPC Responses (English)")]
    [TextArea(2, 5)]
    public string negativeResponse1English;

    [TextArea(2, 5)]
    public string negativeResponse2English;

    [TextArea(2, 5)]
    public string negativeResponse3English;

    [TextArea(2, 5)]
    public string positiveResponseEnglish;

    [Header("UI")]
    public GameObject promptPanel;

    public Transform cameraAnchor;

    public NPCRoam roam;
    private Animator animator;

    private bool hasBeenSoldTo = false;
    public bool HasBeenSoldTo => hasBeenSoldTo; // lets BargainMinigame check this externally

    private void Awake()
    {
        roam = GetComponent<NPCRoam>();
        animator = GetComponent<Animator>();
    }

    public void OnPlayerEnter()
    {
        if (hasBeenSoldTo) return; // no prompt for NPCs already sold to

        if (promptPanel != null)
            promptPanel.SetActive(true);
    }

    public void OnPlayerExit()
    {
        if (promptPanel != null)
            promptPanel.SetActive(false);
    }

    public void Interact()
    {
        if (hasBeenSoldTo) return; // block re-entry entirely

        if (promptPanel != null)
            promptPanel.SetActive(false);

        if (roam != null)
            roam.PauseRoam();

        FindFirstObjectByType<TotoMovementSc>().enabled = false;

        FindFirstObjectByType<BargainMinigame>().StartMinigame(
            minAcceptablePrice,
            maxAcceptablePrice,
            sliderMin,
            sliderMax,
            transform
        );
    }

    public string GetResponse(int attemptNumber, bool isSuccessful)
    {
        if (isSuccessful)
            return Pick(positiveResponse, positiveResponseEnglish);

        if (attemptNumber == 1)
            return Pick(negativeResponse1, negativeResponse1English);

        if (attemptNumber == 2)
            return Pick(negativeResponse2, negativeResponse2English);

        return Pick(negativeResponse3, negativeResponse3English);
    }

    // English if selected and filled in, otherwise the original (Tagalog) line
    private string Pick(string tagalog, string english)
    {
        if (LanguageSettings.Current == Language.English && !string.IsNullOrEmpty(english))
            return english;

        return tagalog;
    }

    public void PlayReaction(int attemptNumber, bool success)
    {
        if (animator == null)
            return;

        if (success)
        {
            animator.SetTrigger("Pos1");
            return;
        }

        switch (attemptNumber)
        {
            case 1:
                animator.SetTrigger("Neg1");
                break;

            case 2:
                animator.SetTrigger("Neg2");
                break;

            default:
                animator.SetTrigger("Neg3");
                break;
        }
    }

    // called by BargainMinigame once this NPC's sale succeeds
    public void MarkAsSold()
    {
        hasBeenSoldTo = true;

        if (promptPanel != null)
            promptPanel.SetActive(false);
    }
}