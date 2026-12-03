using System.Collections;
using UnityEngine;
using UnityEngine.AI;

public class NPCRoam : MonoBehaviour
{
    [Header("Waypoints")]
    [SerializeField] private Transform[] points;

    [Header("Settings")]
    [SerializeField] private float waitTime = 2f;

    [Header("End-of-Path Pause")]
    [SerializeField] private float endLoopWaitTime = 30f;

    private Animator _animator;

    private NavMeshAgent agent;
    private int currentIndex;

    private bool isWaiting;
    private bool isPaused;
    private Coroutine moveRoutine;

    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        _animator = GetComponent<Animator>();

        agent.speed = 2f;
        agent.angularSpeed = 0f;
        agent.updateRotation = false;
    }

    private void Start()
    {
        if (points.Length == 0) return;
        MoveToPoint(currentIndex);
    }

    private void Update()
    {
        if (_animator != null)
        {
            if (isPaused || isWaiting)
            {
                _animator.SetFloat("Speed", 0f);
                return;
            }

            float speedPercent = (isPaused || isWaiting) 
                ? 0f 
                : agent.velocity.magnitude / agent.speed;

            if (speedPercent < 0.05f)
                speedPercent = 0f;

            _animator.SetFloat("Speed", speedPercent);
        }

        if (isPaused || isWaiting || points.Length == 0)
            return;

        if (!agent.pathPending && agent.remainingDistance <= 0.5f)
        {
            if (moveRoutine == null)
                moveRoutine = StartCoroutine(WaitThenMove());
        }

        if (!isPaused && !isWaiting && agent.velocity.sqrMagnitude > 0.1f)
        {
            Vector3 dir = agent.velocity.normalized;
            Quaternion targetRotation = Quaternion.LookRotation(dir);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, Time.deltaTime * 6f);
        }
    }

    private IEnumerator WaitThenMove()
    {
        isWaiting = true;
        HardStop();

        bool isLastPoint = currentIndex == points.Length - 1;

        yield return new WaitForSeconds(waitTime);

        if (isLastPoint)
        {
            yield return new WaitForSeconds(endLoopWaitTime);
            currentIndex = 0;
        }
        else
        {
            currentIndex++;
        }

        agent.isStopped = false;
        MoveToPoint(currentIndex);

        isWaiting = false;
        moveRoutine = null;
    }

    private void MoveToPoint(int index)
    {
        if (points.Length == 0) return;

        agent.SetDestination(points[index].position);
    }

    // =========================
    // EXTERNAL CONTROL
    // =========================

    public void PauseRoam()
    {
        isPaused = true;

        if (moveRoutine != null)
        {
            StopCoroutine(moveRoutine);
            moveRoutine = null;
        }

        isWaiting = false;

        if (agent != null)
        {
            HardStop();
        }
    }

    public void ResumeRoam()
    {
        isPaused = false;

        if (agent != null)
            agent.isStopped = false;

        MoveToPoint(currentIndex);
    }

    public void StopMovingAnimation()
    {
        if (_animator != null)
            _animator.SetFloat("Speed", 0f);
    }

    public void EnterInteractionMode()
    {
        isPaused = true;

        if (moveRoutine != null)
        {
            StopCoroutine(moveRoutine);
            moveRoutine = null;
        }

        HardStop();
    }

    private void HardStop()
    {
        agent.isStopped = true;
        agent.ResetPath();
        agent.velocity = Vector3.zero; // MUST be after ResetPath

        if (_animator != null)
            _animator.SetFloat("Speed", 0f);
    }
}