using System.Collections;
using UnityEngine;

public class HUDTutorialSc : MonoBehaviour
{
    [Header("Fade Settings")]
    [SerializeField] private float fadeInDuration = 3f;
    [SerializeField] private float fadeOutDuration = 1f;

    [Header("Tutorial Canvas")]
    [SerializeField] private GameObject tutorialUI;
    [SerializeField] private float tutorialDelay = 3f;

    private CanvasGroup canvasGroup;
    private int currentPageIndex = 0;

    private void Awake()
    {
        canvasGroup = GetComponent<CanvasGroup>();

        // Start invisible
        canvasGroup.alpha = 0f;
        canvasGroup.interactable = false;
        canvasGroup.blocksRaycasts = false;
    }

    private void Start()
    {
        StartCoroutine(FadeIn());
    }

    private IEnumerator FadeIn()
    {
        float timer = 0f;

        while (timer < fadeInDuration)
        {
            timer += Time.deltaTime;
            canvasGroup.alpha = Mathf.Lerp(0f, 1f, timer / fadeInDuration);
            yield return null;
        }

        canvasGroup.alpha = 1f;
        canvasGroup.interactable = true;
        canvasGroup.blocksRaycasts = true;
    }

    public void CloseTutorial()
    {
        Debug.Log("HUD Tutorial finished!");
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
            timer += Time.deltaTime;
            canvasGroup.alpha = Mathf.Lerp(startAlpha, 0f, timer / fadeOutDuration);
            yield return null;
        }

        canvasGroup.alpha = 0f;

        // Wait 3 seconds
        yield return new WaitForSeconds(3f);

        if (tutorialUI != null)
        {
            tutorialUI.SetActive(true);
        }

        // Finally disable HUD
        gameObject.SetActive(false);
    }
}