using TMPro;
using UnityEngine;

public class ObjectiveManager : MonoBehaviour
{
    public static ObjectiveManager Instance;

    [Header("UI")]
    public TMP_Text objectiveText;

    [Header("Quest Marker")]
    public QuestMarker questMarker;

    [Header("Starting Objective")]
    public string startingObjectiveText = "Grab the kariton";
    public Transform startingObjectiveTarget;

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        SetObjective(startingObjectiveText, startingObjectiveTarget);
    }

    public void SetObjective(string newObjectiveText, Transform newTarget)
    {
        if (objectiveText != null)
        {
            objectiveText.text = newObjectiveText;
        }

        if (questMarker != null)
        {
            questMarker.target = newTarget;
        }
    }
}