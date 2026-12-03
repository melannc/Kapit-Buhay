using System.Collections;
using UnityEngine;

[RequireComponent(typeof(CanvasGroup))]
public class InteractableObjectInfoAnim : MonoBehaviour
{
    [SerializeField] private float showDelay = 1f;
    [SerializeField, Min(0f)] private float fadeInDuration = 0.3f;
    [SerializeField, Min(0f)] private float fadeOutDuration = 0.3f; 

    private CanvasGroup canvasGroup;
    private Coroutine fadeRoutine;

    void Awake()
    {
        canvasGroup = GetComponent<CanvasGroup>();
        canvasGroup.alpha = 0f;
        canvasGroup.interactable = false;
        canvasGroup.blocksRaycasts = false;
    }

    public void Show()
    {
        gameObject.SetActive(true);

        CancelFade();
        fadeRoutine = StartCoroutine(FadeTo(1f, showDelay));
    }

    public void Hide()
    {
        if (!gameObject.activeInHierarchy)
            return;

        CancelFade();
        fadeRoutine = StartCoroutine(FadeTo(0f, 0f));
    }

    private void CancelFade()
    {
        if (fadeRoutine != null)
        {
            StopCoroutine(fadeRoutine);
            fadeRoutine = null;
        }
    }

    private IEnumerator FadeTo(float targetAlpha, float delay)
    {
        if (delay > 0f)
            yield return new WaitForSecondsRealtime(delay);

        float duration = targetAlpha > 0f
            ? fadeInDuration
            : fadeOutDuration;

        float startAlpha = canvasGroup.alpha;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.unscaledDeltaTime;

            canvasGroup.alpha = Mathf.Lerp(
                startAlpha,
                targetAlpha,
                Mathf.Clamp01(elapsed / duration)
            );

            yield return null;
        }

        canvasGroup.alpha = targetAlpha;
        fadeRoutine = null;

        if (targetAlpha == 0f)
            gameObject.SetActive(false);
    }

    void OnDisable()
    {
        CancelFade();

        if (canvasGroup != null)
            canvasGroup.alpha = 0f;
    }
}