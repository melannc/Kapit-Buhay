using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SaveSlotPanelUI : MonoBehaviour
{
    public enum PanelMode { Save, Load }

    [SerializeField] private PanelMode mode;
    [SerializeField] private Button[] slotButtons = new Button[3];
    [SerializeField] private TMP_Text[] nameTexts = new TMP_Text[3];
    [SerializeField] private TMP_Text[] dateTexts = new TMP_Text[3];
    [SerializeField] private Button[] deleteButtons = new Button[3];
    [SerializeField] private bool closeAfterChoosing = true;

    void Awake()
    {
        for (int i = 0; i < slotButtons.Length; i++)
        {
            int slot = i + 1;
            if (slotButtons[i] != null)
                slotButtons[i].onClick.AddListener(() => ChooseSlot(slot));

            if (deleteButtons[i] != null)
                deleteButtons[i].onClick.AddListener(() => DeleteSlot(slot));
        }
    }

    void OnEnable()
    {
        RefreshSlots();
    }

    public void RefreshSlots()
    {
        for (int i = 0; i < 3; i++)
        {
            int slot = i + 1;
            SaveData info = SaveSystem.GetSaveInfo(slot);
            bool hasSave = info != null;
            bool isAutosaveSlot = slot == SaveSystem.AutosaveSlot;
            string slotLabel = isAutosaveSlot ? "Autosave" : $"Slot {slot}";

            if (nameTexts[i] != null)
                nameTexts[i].text = hasSave ? $"{slotLabel}: Day {info.currentDay} - {info.currentPhase}" : $"{slotLabel}: Empty";

            if (dateTexts[i] != null)
                dateTexts[i].text = hasSave ? info.savedAt : "No Save";

            if (slotButtons[i] != null)
                slotButtons[i].interactable = mode == PanelMode.Save ? !isAutosaveSlot : hasSave;
            
            if (deleteButtons[i] != null)
                deleteButtons[i].gameObject.SetActive(hasSave && !isAutosaveSlot);     
        }
    }

    void ChooseSlot(int slot)
    {
        if (mode == PanelMode.Save)
        {
            if (slot == SaveSystem.AutosaveSlot) return;

            SaveSystem.SaveGame(slot);
            RefreshSlots();
        }
        else
        {
            SaveSystem.LoadGame(slot);
        }

        if (closeAfterChoosing)
            gameObject.SetActive(false);
    }

    void DeleteSlot(int slot)
    {
        if (slot == SaveSystem.AutosaveSlot) return;

        SaveSystem.DeleteSave(slot);
        RefreshSlots();
    }

    public void Close()
    {
        gameObject.SetActive(false);
    }
}
