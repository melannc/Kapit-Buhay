using System.Collections;
using UnityEngine;

public class MenuHandler : MonoBehaviour
{
    public static MenuHandler Instance;    // ← add this

    public Animator transition;
    public float transitionTime = 1f;

    void Awake()
    {
        Instance = this;    // ← add this
    }

    // public void StartNewGame()
    // {
    //     AudioManager.Instance.PauseBGM();
    //     StartCoroutine(LoadNextScene());
    // }

    public void StartNewGame()
    {
        AudioManager.Instance.PauseBGM();

        if (GameManager.Instance != null)
            GameManager.Instance.ResetForNewGame();

        StartCoroutine(LoadNextScene());
    }

    public void GoToNext()
    {
        StartCoroutine(LoadNextScene());
    }

    IEnumerator LoadNextScene()
    {
        transition.SetTrigger("Start");
        yield return new WaitForSeconds(transitionTime);
        GameManager.Instance.LoadNextScene();
    }

    public void ExitGame()
    {
        GameManager.Instance.ResetSequence();
        GameManager.Instance.LoadNextScene();
    }
}