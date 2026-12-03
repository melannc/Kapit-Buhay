using UnityEngine;
using UnityEngine.AI;

public class GuardPatrol : MonoBehaviour
{
    public Transform[] waypoints;       // set patrol points in Inspector
    public float waitTime = 2f;         // how long guard waits at each point
    public float patrolSpeed = 2f;
    public float chaseSpeed = 5f;

    [HideInInspector] public bool isChasing = false;
    [HideInInspector] public Transform player;

    private NavMeshAgent agent;
    private int currentWaypoint = 0;
    private float waitTimer = 0f;
    private bool isWaiting = false;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        agent.speed = patrolSpeed;
        GoToNextWaypoint();
    }

    void Update()
    {
        if (isChasing && player != null)
        {
            agent.speed = chaseSpeed;
            agent.SetDestination(player.position);
            return;
        }

        // Patrol logic
        if (!agent.pathPending && agent.remainingDistance < 0.5f)
        {
            if (!isWaiting)
            {
                isWaiting = true;
                waitTimer = waitTime;
            }

            waitTimer -= Time.deltaTime;

            if (waitTimer <= 0f)
            {
                isWaiting = false;
                GoToNextWaypoint();
            }
        }
    }

    void GoToNextWaypoint()
    {
        if (waypoints.Length == 0) return;
        agent.SetDestination(waypoints[currentWaypoint].position);
        currentWaypoint = (currentWaypoint + 1) % waypoints.Length;
    }

    public void StartChasing(Transform target)
    {
        isChasing = true;
        player = target;
        agent.speed = chaseSpeed;
    }

    public void StopChasing()
    {
        isChasing = false;
        player = null;
        agent.speed = patrolSpeed;
        GoToNextWaypoint();
    }
}