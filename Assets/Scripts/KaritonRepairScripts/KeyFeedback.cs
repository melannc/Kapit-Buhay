using System.Collections;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Image))]
public class KeyFeedback : MonoBehaviour
{
    [Header("Colors")]
    public Color correctColor = new Color(0.45f, 1f, 0.45f);
    public Color wrongColor = new Color(1f, 0.4f, 0.4f);

    [Header("Timing")]
    public float flashDuration = 0.25f;

    [Header("Shake")]
    public float shakeStrength = 12f;   // in UI units; world space canvas may need a smaller value
    public float shakeDuration = 0.25f;

    private Image image;
    private RectTransform rect;
    private Color baseColor;
    private Vector2 basePos;
    private bool captured;
    private Coroutine running;

    void Capture()
    {
        if (captured) return;
        image = GetComponent<Image>();
        rect = (RectTransform)transform;
        baseColor = image.color;
        basePos = rect.anchoredPosition;
        captured = true;
    }

    void Awake() { Capture(); }

    void OnDisable()
    {
        // restore if the panel gets hidden mid-effect
        if (!captured) return;
        image.color = baseColor;
        rect.anchoredPosition = basePos;
        running = null;
    }

    public void PlayCorrect()
    {
        Capture();
        Restart(Flash(correctColor, false));
    }

    public void PlayWrong()
    {
        Capture();
        Restart(Flash(wrongColor, true));
    }

    void Restart(IEnumerator routine)
    {
        if (!gameObject.activeInHierarchy) return;

        if (running != null)
        {
            StopCoroutine(running);
            image.color = baseColor;
            rect.anchoredPosition = basePos;
        }
        running = StartCoroutine(routine);
    }

    IEnumerator Flash(Color tint, bool shake)
    {
        float duration = Mathf.Max(flashDuration, shake ? shakeDuration : 0f);
        float timer = 0f;

        while (timer < duration)
        {
            timer += Time.unscaledDeltaTime;

            // tint fades back to the original color
            float t = Mathf.Clamp01(timer / flashDuration);
            image.color = Color.Lerp(tint, baseColor, t);

            // shake loses strength over time
            if (shake && timer < shakeDuration)
            {
                float falloff = 1f - timer / shakeDuration;
                rect.anchoredPosition = basePos + Random.insideUnitCircle * shakeStrength * falloff;
            }
            else
            {
                rect.anchoredPosition = basePos;
            }

            yield return null;
        }

        image.color = baseColor;
        rect.anchoredPosition = basePos;
        running = null;
    }
}