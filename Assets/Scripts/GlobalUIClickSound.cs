using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class GlobalUIClickSound : MonoBehaviour
{
    public static GlobalUIClickSound Instance;

    public AudioClip clickSound;
    [Range(0f, 1f)] public float volume = 1f;

    [Header("What counts as a clickable")]
    [Tooltip("Sliders play a click when you grab them")]
    public bool includeSliders = false;

    private readonly List<RaycastResult> results = new List<RaycastResult>();
    private PointerEventData pointerData;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this); // only one of these should exist
            return;
        }
        Instance = this;
    }

    void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    void Update()
    {
        if (!Input.GetMouseButtonDown(0)) return;
        if (EventSystem.current == null) return;

        if (pointerData == null || pointerData.currentInputModule != null)
            pointerData = new PointerEventData(EventSystem.current);

        pointerData.position = Input.mousePosition;

        results.Clear();
        EventSystem.current.RaycastAll(pointerData, results);

        // results are sorted front to back, so the first hit is what the player actually sees
        if (results.Count == 0) return;

        Selectable selectable = results[0].gameObject.GetComponentInParent<Selectable>();
        if (selectable == null || !selectable.IsInteractable()) return;

        if (IsClickable(selectable))
            AudioManager.Instance?.PlaySFX(clickSound, volume);
    }

    bool IsClickable(Selectable s)
    {
        if (s is Slider) return includeSliders;

        return s is Button
            || s is Toggle
            || s is Dropdown
            || s is TMP_Dropdown;
    }
}