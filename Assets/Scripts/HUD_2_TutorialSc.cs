using System.Collections;
using UnityEngine;

public class HUD_2_TutorialSc : MonoBehaviour
{
    [Header("Fade Settings")]
    [SerializeField] private float fadeInDuration = 3f;
    [SerializeField] private float fadeOutDuration = 1f;

    [Header("Tutorial Canvas")]
    [SerializeField] private GameObject tutorialUI;
    [SerializeField] private float tutorialDelay = 3f;

    [Header("HUD Tutorial Pages")]
    [SerializeField] private GameObject[] hudPages;

    private CanvasGroup canvasGroup;
    private int currentPageIndex = 0;

    private void Awake()
    {
        canvasGroup = GetComponent<CanvasGroup>();

        canvasGroup.alpha = 0f;
        canvasGroup.interactable = false;
        canvasGroup.blocksRaycasts = false;

        HideAllPages();
    }

    private void Start()
    {
        Time.timeScale = 0f;

        ShowPage(0);
        StartCoroutine(FadeIn());
    }

    private IEnumerator FadeIn()
    {
        float timer = 0f;

        while (timer < fadeInDuration)
        {
            timer += Time.unscaledDeltaTime;
            canvasGroup.alpha = Mathf.Lerp(0f, 1f, timer / fadeInDuration);
            yield return null;
        }

        canvasGroup.alpha = 1f;
        canvasGroup.interactable = true;
        canvasGroup.blocksRaycasts = true;
    }

    public void ContinueHUDTutorial()
    {
        currentPageIndex++;

        if (currentPageIndex < hudPages.Length)
        {
            ShowPage(currentPageIndex);
        }
        else
        {
            CloseTutorial();
        }
    }

    public void CloseTutorial()
    {
        //Debug.Log("HUD Tutorial finished!");
        StartCoroutine(FadeOut());
    }

    private IEnumerator FadeOut()
    {
        canvasGroup.interactable = false;
        canvasGroup.blocksRaycasts = false;

        float timer = 0f;
        float startAlpha = canvasGroup.alpha;

        while (timer < fadeOutDuration)
        {
            timer += Time.unscaledDeltaTime;
            canvasGroup.alpha = Mathf.Lerp(startAlpha, 0f, timer / fadeOutDuration);
            yield return null;
        }

        canvasGroup.alpha = 0f;

        yield return new WaitForSecondsRealtime(tutorialDelay);

        if (tutorialUI != null)
        {
            tutorialUI.SetActive(true);
        }

        Time.timeScale = 1f;

        gameObject.SetActive(false);
    }

    private void ShowPage(int index)
    {
        HideAllPages();

        if (index >= 0 && index < hudPages.Length && hudPages[index] != null)
        {
            hudPages[index].SetActive(true);
        }
    }

    private void HideAllPages()
    {
        foreach (GameObject page in hudPages)
        {
            if (page != null)
            {
                page.SetActive(false);
            }
        }
    }
}