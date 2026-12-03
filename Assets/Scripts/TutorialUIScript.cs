using System.Collections;
using UnityEngine;
using UnityEngine.Playables;

public class TutorialUIScript : MonoBehaviour
{
    public GameObject[] panels;
    public GameObject mainPanel;
    public UIManagerScript UIManagerScript;

    public float fadeDuration = 1f;

    private int currentIndex = 0;
    private CanvasGroup canvasGroup;
    [SerializeField] private PlayableDirector timelineAfterTutorial;
    [SerializeField] private GameObject foodAllocationCanvas;

    void Awake()
    {
        Time.timeScale = 0;
        canvasGroup = GetComponent<CanvasGroup>();
    }

    void Start()
    {
        OpenTutorial();
    }

    void OnEnable()
    {
        if (Application.isPlaying && canvasGroup != null)
        {
            OpenTutorial();
        }
    }

    void OpenTutorial()
    {
        Time.timeScale = 0f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        currentIndex = 0;
        ShowPanel(currentIndex);

        StopAllCoroutines();
        StartCoroutine(FadeIn());
    }

    public void ShowTutorialCanvas()
    {
        gameObject.SetActive(true);

        OpenTutorial();
    }

    IEnumerator FadeIn()
    {
        canvasGroup.alpha = 0f;

        float timer = 0f;

        while (timer < fadeDuration)
        {
            timer += Time.unscaledDeltaTime; // works even when paused
            canvasGroup.alpha = timer / fadeDuration;
            yield return null;
        }

        canvasGroup.alpha = 1f;
    }

    public void NextPanel()
    {
        if (currentIndex < panels.Length - 1)
        {
            currentIndex++;
            ShowPanel(currentIndex);
        }
        else
        {
            Time.timeScale = 1f;
        
            gameObject.SetActive(false);
            if (mainPanel != null)
            {
                mainPanel.SetActive(false);
            }

            if (UIManagerScript != null)
            {
                UIManagerScript.BackPressed();
            }

            if (timelineAfterTutorial != null)
            {
                timelineAfterTutorial.Play();
                Time.timeScale = 0f;
            }
        }
    }

    public void PreviousPanel()
    {
        if (currentIndex > 0)
        {
            currentIndex--;
            ShowPanel(currentIndex);
        }
    }

    void ShowPanel(int index)
    {
        for (int i = 0; i < panels.Length; i++)
            panels[i].SetActive(i == index);
    }

    public void ResumeGameplay()
    {
        Time.timeScale = 1f;
    }
    public void StartFoodAllocation()
    {
        if (foodAllocationCanvas != null)
            foodAllocationCanvas.SetActive(true);

        Time.timeScale = 1f;
    }
}