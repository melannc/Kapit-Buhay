using UnityEngine;

public class VisionConeDetector : MonoBehaviour
{
    public float detectionAngle = 45f;
    public float detectionRange = 10f;
    public LayerMask obstacleMask;

    [Header("Cone Visual")]
    public Material coneMaterial;   // drag a transparent material here in Inspector

    [Header("Warning System")]
    public float warningRange = 5f;         // how close before cone appears
    public Color warningColor = new Color(1f, 1f, 0f, 0.3f);   // yellow = getting close
    public Color detectedColor = new Color(1f, 0f, 0f, 0.5f);  // red = spotted

    private GuardPatrol guard;
    private Mesh coneMesh;
    private MeshFilter meshFilter;
    private MeshRenderer meshRenderer;

    // Detection states
    private enum DetectionState { None, Warning, Detected }
    private DetectionState currentState = DetectionState.None;

    void Start()
    {
        guard = GetComponentInParent<GuardPatrol>();
        SetupConeMesh();
        meshRenderer.enabled = false;   // hidden by default
    }

    void SetupConeMesh()
    {
        meshFilter = gameObject.AddComponent<MeshFilter>();
        meshRenderer = gameObject.AddComponent<MeshRenderer>();

        // Just use the dragged material directly
        meshRenderer.material = coneMaterial;

        coneMesh = new Mesh();
        meshFilter.mesh = coneMesh;
        BuildConeMesh();
    }

    void BuildConeMesh()
    {
        int segments = 20;
        Vector3[] vertices = new Vector3[segments + 2];
        int[] triangles = new int[segments * 3];

        vertices[0] = Vector3.zero;

        for (int i = 0; i <= segments; i++)
        {
            float angle = -detectionAngle + (detectionAngle * 2f / segments) * i;
            float rad = angle * Mathf.Deg2Rad;
            vertices[i + 1] = new Vector3(Mathf.Sin(rad), 0, Mathf.Cos(rad)) * detectionRange;
        }

        for (int i = 0; i < segments; i++)
        {
            triangles[i * 3] = 0;
            triangles[i * 3 + 1] = i + 1;
            triangles[i * 3 + 2] = i + 2;
        }

        coneMesh.vertices = vertices;
        coneMesh.triangles = triangles;
        coneMesh.RecalculateNormals();
    }

    void Update()
    {
        DetectPlayer();
    }

    void DetectPlayer()
    {
        GameObject player = GameObject.FindWithTag("Player");
        if (player == null) return;

        Vector3 dirToPlayer = (player.transform.position - transform.position).normalized;
        float angle = Vector3.Angle(transform.forward, dirToPlayer);
        float distance = Vector3.Distance(transform.position, player.transform.position);

        bool inAngle = angle < detectionAngle;
        bool inRange = distance < detectionRange;
        bool inWarningRange = distance < warningRange;
        bool wallBlocking = Physics.Raycast(transform.position, dirToPlayer, distance, obstacleMask);

        if (inAngle && inRange && !wallBlocking)
        {
            // Fully detected
            SetState(DetectionState.Detected);
            guard.StartChasing(player.transform);
        }
        else if (inAngle && inWarningRange && !wallBlocking)
        {
            // Player is close but not fully in range — show warning
            SetState(DetectionState.Warning);
            guard.StopChasing();
        }
        else
        {
            // Nothing — hide cone
            SetState(DetectionState.None);
            guard.StopChasing();
        }
    }

    void SetState(DetectionState state)
    {
        if (currentState == state) return;
        currentState = state;

        switch (state)
        {
            case DetectionState.None:
                meshRenderer.enabled = false;
                break;
            case DetectionState.Warning:
                meshRenderer.enabled = true;
                meshRenderer.material.color = warningColor;  // yellow
                break;
            case DetectionState.Detected:
                meshRenderer.enabled = true;
                meshRenderer.material.color = detectedColor; // red
                break;
        }
    }
}