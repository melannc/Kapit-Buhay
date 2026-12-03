using UnityEngine;
using UnityEngine.Playables;

public class InteractOldMan : MonoBehaviour, IInteractable
{
    public GameObject interactUI;
    public Camera thirdPOVCam;
    public Camera cutsceneCam; //has cinemachine brain
    [SerializeField] private PlayableDirector playableDirector;

    private void OnEnable()
    {
        if (playableDirector != null)
        {
            // Listen for the timeline finishing
            playableDirector.stopped += OnTimelineFinished;
        }
    }

    private void OnDisable()
    {
        if (playableDirector != null)
        {
            // Clean up the listener to prevent memory leaks
            playableDirector.stopped -= OnTimelineFinished;
        }
    }

    public void OnPlayerEnter() => interactUI.SetActive(true);
    public void OnPlayerExit() => interactUI.SetActive(false);

    public void Interact()
    {
        Debug.Log("Interacted with oldman");
        interactUI.SetActive(false);

        if (playableDirector != null)
        {
            playableDirector.Play();
        }
    }

    // This triggers automatically when the timeline stops
    private void OnTimelineFinished(PlayableDirector director)
    {
        Debug.Log("Timeline ended. Camera re-enabled.");
        GameManager.Instance.LoadNextScene();
    }
}