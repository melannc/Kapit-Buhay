using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class TrashSequenceUI : MonoBehaviour
{
    public static TrashSequenceUI Instance { get; private set; }

    [Header("References")]
    public GameObject panel;            // child object that shows/hides
    public RectTransform slotContainer; // has a Horizontal Layout Group
    public GameObject slotPrefab;       // one key slot (see setup)

    [Header("Letter Colors")]
    public Color pendingColor = Color.white;
    public Color doneColor = new Color(0.45f, 1f, 0.45f);

    private class Slot
    {
        public GameObject root;
        public TextMeshProUGUI text;
        public KeyFeedback feedback;
    }

    private readonly List<Slot> slots = new List<Slot>();
    private Trash owner;

    void Awake()
    {
        Instance = this;
        if (panel != null) panel.SetActive(false);
    }

    void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    // The first basura to claim the panel keeps it until it releases it.
    public bool TryClaim(Trash trash, KeyCode[] sequence)
    {
        if (owner != null && owner != trash) return false;

        owner = trash;
        Build(sequence);
        if (panel != null) panel.SetActive(true);
        return true;
    }

    public void Release(Trash trash)
    {
        if (owner != trash) return;

        owner = null;
        ClearSlots();
        if (panel != null) panel.SetActive(false);
    }

    public void MarkCorrect(int index)
    {
        if (index < 0 || index >= slots.Count) return;

        slots[index].text.color = doneColor;
        slots[index].feedback?.PlayCorrect();
    }

    // Wrong key: shake the slot the player should have hit, and restart the sequence.
    public void MarkWrong(int index)
    {
        foreach (Slot s in slots)
            s.text.color = pendingColor;

        if (index >= 0 && index < slots.Count)
            slots[index].feedback?.PlayWrong();
    }

    private void Build(KeyCode[] sequence)
    {
        ClearSlots();

        foreach (KeyCode key in sequence)
        {
            GameObject go = Instantiate(slotPrefab, slotContainer);

            Slot slot = new Slot
            {
                root = go,
                text = go.GetComponentInChildren<TextMeshProUGUI>(true),
                feedback = go.GetComponentInChildren<KeyFeedback>(true)
            };

            slot.text.text = key.ToString();
            slot.text.color = pendingColor;
            slots.Add(slot);
        }
    }

    private void ClearSlots()
    {
        foreach (Slot s in slots)
        {
            if (s.root == null) continue;
            s.root.SetActive(false); // so the layout ignores it right away
            Destroy(s.root);
        }
        slots.Clear();
    }
}