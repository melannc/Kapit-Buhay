using UnityEngine;

public class GarbageMovement : MonoBehaviour
{
    [Header("Movement Settings")]
    public float forwardSpeed = 2f;
    public float rotationSpeed = 10f;

    [Header("Waypoint Route")]
    [Tooltip("Add your 4 map corner Transforms in order (Point 1 -> 2 -> 3 -> 4)")]
    public Transform[] waypoints;
    
    private int currentWaypointIndex = 0;
    private CharacterController controller;

    void Awake()
    {
        controller = GetComponent<CharacterController>();
    }

    void Start()
    {
        // // Initial setup on game start
        // TeleportToStart();
    }

    // --- NEW: RUNS EVERY TIME SCRIPT IS ACTIVATED ---
    void OnEnable()
    {
        TeleportToStart();
    }

    private void TeleportToStart()
    {
        if (waypoints != null && waypoints.Length > 0)
        {
            // 1. Reset our waypoint index tracking back to the first node
            currentWaypointIndex = 0;

            // 2. Temporarily disable the CharacterController so it doesn't fight the teleport
            if (controller != null) controller.enabled = false;

            // 3. Snap POSITION only (keeping current height)
            transform.position = new Vector3(waypoints[0].position.x, transform.position.y, waypoints[0].position.z);

            // REMOVED: transform.rotation = waypoints[0].rotation;
            // Letting go of this hard snap allows the camera to smoothly transition 
            // as Toto automatically steers towards the target in Update()!

            // 4. Re-enable the controller
            if (controller != null) controller.enabled = true;
            
            Debug.Log("Teleported Toto's position safely. Steering will orient the camera smoothly!");
        }
    }

    void Update()
    {
        if (waypoints.Length == 0) return;

        // Get target point location disregarding vertical elevations
        Vector3 targetPos = waypoints[currentWaypointIndex].position;
        targetPos.y = transform.position.y; 

        // Check if player has reached near the point threshold
        if (Vector3.Distance(transform.position, targetPos) < 0.2f)
        {
            // Cycle back to 0 when index exceeds array bounds (Looping Square system)
            currentWaypointIndex = (currentWaypointIndex + 1) % waypoints.Length;
            targetPos = waypoints[currentWaypointIndex].position;
            targetPos.y = transform.position.y;
        }

        // Calculate direction vector heading directly to the target point node
        Vector3 direction = (targetPos - transform.position).normalized;

        // Perform automated steering rotation facing toward the destination waypoints
        if (direction != Vector3.zero)
        {
            Quaternion targetRotation = Quaternion.LookRotation(direction);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
        }

        // Calculate final motion applying basic environment gravity configurations
        Vector3 move = direction * forwardSpeed;
        move.y = -9.81f; // Apply standard vertical down force vector

        if (controller != null && controller.enabled)
        {
            controller.Move(move * Time.deltaTime);
        }
    }
}