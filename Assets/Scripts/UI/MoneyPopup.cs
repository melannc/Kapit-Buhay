using System.Collections;
using TMPro;
using UnityEngine;

[RequireComponent(typeof(CanvasGroup))]
public class MoneyPopup : MonoBehaviour
{
    public TextMeshProUGUI text;

    [Header("Animation")]
    public float lifetime = 1.2f;       // keep under 2s, the minigame closes at 2s
    public float riseDistance = 60f;    // pixels it floats upward
    public float popScale = 1.25f;      // quick "pop" at the start

    public void Show(string message)
    {
        if (text == null) text = GetComponentInChildren<TextMeshProUGUI>();
        text.text = message;
        StartCoroutine(Animate());
    }

    IEnumerator Animate()
    {
        RectTransform rt = (RectTransform)transform;
        CanvasGroup group = GetComponent<CanvasGroup>();

        Vector2 startPos = rt.anchoredPosition;
        float timer = 0f;

        while (timer < lifetime)
        {
            timer += Time.unscaledDeltaTime;
            float t = Mathf.Clamp01(timer / lifetime);

            // ease-out rise: fast at first, slows down
            float eased = 1f - (1f - t) * (1f - t);
            rt.anchoredPosition = startPos + Vector2.up * (riseDistance * eased);

            // pop in, then settle to normal size
            float scale = Mathf.Lerp(popScale, 1f, Mathf.Clamp01(t * 4f));
            rt.localScale = Vector3.one * scale;

            // fully visible for the first 60%, then fade out
            group.alpha = t < 0.6f ? 1f : 1f - (t - 0.6f) / 0.4f;

            yield return null;
        }

        Destroy(gameObject);
    }
}