using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class NotebookUI : MonoBehaviour
{
    [Header("Notebook Panel")]
    public GameObject opennotebookPanel;
    public GameObject closednotebookPanel;

    [Header("Text Fields")]
    public TextMeshProUGUI foodText;
    public TextMeshProUGUI scrapsText;

    [Header("Family Hunger")]
    public FamilyHungerResultUI[] familyHungerRows;

    [Header("SFX")]
    public AudioClip openSFX;
    public AudioClip closeSFX;
    private float openVolume = 0.3f;
    private float closeVolume = 0.3f;

    private bool isOpen = false;

    void Update()
    {
        // ignore B while the pause menu is open
        if (GameState.IsPaused) return;

        if (Input.GetKeyDown(KeyCode.B))
            ToggleNotebook();
    }

    void ToggleNotebook()
    {
        isOpen = !isOpen;
        opennotebookPanel.SetActive(isOpen);
        closednotebookPanel.SetActive(!isOpen);

        if (isOpen)
        {
            AudioManager.Instance?.PlaySFX(openSFX, openVolume);

            Time.timeScale = 0;
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            UpdateNotebook();
        }
        else
        {
            AudioManager.Instance?.PlaySFX(closeSFX, closeVolume);

            Time.timeScale = 1;
            //Cursor.lockState = CursorLockMode.Locked;
            //Cursor.visible = false;
        }
    }

    void UpdateNotebook()
    {
        if (GlobalInventory.Instance == null) return;

        // Food section
        List<ItemData> food = GlobalInventory.Instance.GetFoodItems();
        if (food.Count == 0)
        {
            foodText.text = "None";
        }
        else
        {
            string foodList = "";
            foreach (ItemData item in food)
                foodList += $"{item.itemName} x{GlobalInventory.Instance.GetCount(item)}\n";
            foodText.text = foodList;
        }

        // Scraps section
        List<ItemData> scraps = GlobalInventory.Instance.GetScrapItems();
        if (scraps.Count == 0)
        {
            scrapsText.text = "None";
        }
        else
        {
            string scrapList = "";
            foreach (ItemData item in scraps)
                scrapList += $"{item.itemName} x{GlobalInventory.Instance.GetCount(item)}\n";
            scrapsText.text = scrapList;
        }

        UpdateFamilyHungerRows();
    }

    void UpdateFamilyHungerRows()
    {
        if (FamilyHungerManager.Instance == null)
            return;

        foreach (FamilyHungerResultUI row in familyHungerRows)
        {
            if (row != null)
                row.Refresh();
        }
    }

    public void CloseNotebook()
    {
        // only play the sound if it was actually open
        if (isOpen)
            AudioManager.Instance?.PlaySFX(closeSFX, closeVolume);

        isOpen = false;
        opennotebookPanel.SetActive(false);
        closednotebookPanel.SetActive(true);
        Time.timeScale = 1;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }
}