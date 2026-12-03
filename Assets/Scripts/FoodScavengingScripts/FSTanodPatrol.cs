using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.AI;

public class FSTanodPatrol : MonoBehaviour
{
    private static readonly int IsWalking = Animator.StringToHash("IsWalking");

    [Header("References")]
    [SerializeField] private Transform player;
    [SerializeField] private Transform[] patrolPoints;
    [SerializeField] private PlayerHideState playerHideState;
    [SerializeField] private PlayerStealthState playerStealthState;
    private ScrapMinigameTimer scrapMinigameTimer;

    [Header("Settings")]
    [SerializeField] private float patrolWaitTime = 2f;
    [SerializeField] private float stopAtDistance = 0.5f;
    [SerializeField] private float detectionRange = 5f;
    [SerializeField, Range(0.1f, 1f)] private float crouchDetectionRangeMultiplier = 0.5f;
    [SerializeField] private float viewAngle = 90f;
    [SerializeField] private float losePlayerTime = 3f;
    [SerializeField] private float turnSpeed = 360f;
    [SerializeField] private float turnBeforeMovingAngle = 5f;

    private NavMeshAgent _agent;
    private Animator _animator;
    private EnemyState _state = EnemyState.Patrolling;/////here
    private int _currentPatrolIndex;
    private bool _isWaiting;
    private bool _isTurningBeforePatrol;
    private Coroutine _turnBeforePatrolRoutine;
    private float _timeSinceLostPlayer;

    [Header("Warning System")]
    [SerializeField] private GameObject exclamationUI;
    [SerializeField] private float warningDuration = 4f;
    [SerializeField] private float dogAlertWarningDuration = 3f;
    [SerializeField] private float dogAlertDetectionRange = 25f;
    [SerializeField] private Transform playerRespawnPoint;

    private float _warningTimer;
    private int _warningCount;
    private bool _dogAlertWarning;
    private float _defaultDetectionRange;

    [Header("Game Over")]
    [SerializeField] private GameObject gameOverUI;
    [SerializeField] private MonoBehaviour playerMovementScript;
    [SerializeField] private Animator totoAnimator;

    [Header("Capture Sequence")]
    [SerializeField] private GameObject firstCatchCanvas;
    [SerializeField] private GameObject secondCatchCanvas;

    [SerializeField] private AudioSource tanodVoice;
    [SerializeField] private AudioClip firstCatchDialogue;
    [SerializeField] private AudioClip secondCatchDialogue;
    [SerializeField] private AudioClip warningSFX;

    [SerializeField] private Animator tanodAnimator;

    [SerializeField] private float captureDelay = 3f;
    private bool _isCapturing = false;
    

    private void Awake()
    {
        _agent = GetComponent<NavMeshAgent>();
        _animator = GetComponent<Animator>();
        scrapMinigameTimer = FindFirstObjectByType<ScrapMinigameTimer>();
        _agent.updateRotation = false;
        _defaultDetectionRange = detectionRange;
        CachePlayerHideState();
        CachePlayerStealthState();
    }

    private void Start()
    {
        GoToNextPatrolPoint();
    }

    private void Update()
    {
        CachePlayerHideState();
        CachePlayerStealthState();

        switch (_state)
        {
            case EnemyState.Patrolling:

                Patrol();

                if (CanSeePlayer())
                {
                    StartWarning();
                }

                break;

            case EnemyState.Warning:

                if (IsPlayerHidden())
                {
                    CancelWarning();
                    break;
                }

                HandleWarning();

                break;

            case EnemyState.Following:

                if (IsPlayerHidden())
                {
                    StopChase();
                    break;
                }

                FollowPlayer();

                if (!CanSeePlayer())
                {
                    _timeSinceLostPlayer += Time.deltaTime;

                    if (_timeSinceLostPlayer >= losePlayerTime)
                    {
                        StopChase();
                    }
                }
                else
                {
                    _timeSinceLostPlayer = 0f;
                }

                break;
        }

        UpdateRotation();
        UpdateAnimations();
    }

    private void FollowPlayer()
    {
        _agent.SetDestination(player.position);
    }

    private void Patrol()
    {
        if(_isWaiting || _isTurningBeforePatrol) return;
        if(!_agent.pathPending && _agent.remainingDistance <= stopAtDistance)
        {
            StartCoroutine(WaitAtPatrolPoint());
        }

    }
    private IEnumerator WaitAtPatrolPoint()
    {
        _isWaiting = true;
        _agent.isStopped = true;

        yield return new WaitForSeconds(patrolWaitTime);

        _agent.isStopped = false;
        GoToNextPatrolPoint();
        _isWaiting = false;
    }

    private void GoToClosestPatrolPoint()
    {
        if (patrolPoints.Length == 0) return;

        var closestIndex = 0;
        var closestDistance = float.MaxValue;

        for (var i = 0; i < patrolPoints.Length; i++)
        {
            var distance =  Vector3.Distance(transform.position, patrolPoints[i].position);
            if (distance < closestDistance)
            {
                closestDistance = distance;
                closestIndex = i;
            }
        }

        _currentPatrolIndex = closestIndex;
        TurnBeforePatrolMove(patrolPoints[_currentPatrolIndex].position);
    }
    private void GoToNextPatrolPoint()
    {
        if(patrolPoints.Length == 0) return;

        TurnBeforePatrolMove(patrolPoints[_currentPatrolIndex].position);
        _currentPatrolIndex = (_currentPatrolIndex + 1) % patrolPoints.Length;
    }

    private void TurnBeforePatrolMove(Vector3 destination)
    {
        StopPatrolTurn();
        _turnBeforePatrolRoutine = StartCoroutine(TurnBeforePatrolMoveRoutine(destination));
    }

    private IEnumerator TurnBeforePatrolMoveRoutine(Vector3 destination)
    {
        _isTurningBeforePatrol = true;
        _agent.isStopped = true;
        _agent.ResetPath();
        _agent.velocity = Vector3.zero;

        var direction = destination - transform.position;
        direction.y = 0f;

        while (direction.sqrMagnitude > 0.001f
               && Vector3.Angle(transform.forward, direction.normalized) > turnBeforeMovingAngle)
        {
            RotateTowards(direction);
            yield return null;

            direction = destination - transform.position;
            direction.y = 0f;
        }

        _agent.isStopped = false;
        _agent.SetDestination(destination);
        _isTurningBeforePatrol = false;
        _turnBeforePatrolRoutine = null;
    }

    private void StopPatrolTurn()
    {
        if (_turnBeforePatrolRoutine == null) return;

        StopCoroutine(_turnBeforePatrolRoutine);
        _turnBeforePatrolRoutine = null;
        _isTurningBeforePatrol = false;
    }

    private void UpdateRotation()
    {
        if (_isTurningBeforePatrol) return;

        Vector3 direction;

        if (_state == EnemyState.Warning)
        {
            direction = player.position - transform.position;
        }
        else if (_state == EnemyState.Following)
        {
            direction = _agent.desiredVelocity.sqrMagnitude > 0.01f
                ? _agent.desiredVelocity
                : player.position - transform.position;
        }
        else
        {
            direction = _agent.desiredVelocity;
        }

        RotateTowards(direction);
    }

    private void RotateTowards(Vector3 direction)
    {
        direction.y = 0f;
        if (direction.sqrMagnitude <= 0.001f) return;

        var targetRotation = Quaternion.LookRotation(direction.normalized);
        transform.rotation = Quaternion.RotateTowards(
            transform.rotation,
            targetRotation,
            turnSpeed * Time.deltaTime);
    }

    private void UpdateAnimations()
    {
        var isWalking = !_isTurningBeforePatrol && _agent.velocity.sqrMagnitude > 0.01f;
        _animator.SetBool(IsWalking, isWalking);
    }

    private bool CanSeePlayer()
    {
        if (IsPlayerHidden())
            return false;

        float distance = Vector3.Distance(transform.position, player.position);

        return distance <= CurrentDetectionRange()
            && IsFacingPlayer()
            && HasClearPathToPlayer();
    }

    private bool IsPlayerInDetectionRange()
    {
        if (player == null || IsPlayerHidden())
            return false;

        return Vector3.Distance(transform.position, player.position) <= CurrentDetectionRange();
    }

    private bool IsPlayerHidden()
    {
        return playerHideState != null && playerHideState.IsHidden;
    }

    private bool IsPlayerCrouching()
    {
        return playerStealthState != null && playerStealthState.IsCrouching;
    }

    private float CurrentDetectionRange()
    {
        return IsPlayerCrouching()
            ? detectionRange * crouchDetectionRangeMultiplier
            : detectionRange;
    }

    private void CachePlayerHideState()
    {
        if (playerHideState != null || player == null)
            return;

        playerHideState = player.GetComponent<PlayerHideState>();

        if (playerHideState == null)
            playerHideState = player.GetComponentInParent<PlayerHideState>();

        if (playerHideState == null)
            playerHideState = player.GetComponentInChildren<PlayerHideState>();
    }

    private void CachePlayerStealthState()
    {
        if (playerStealthState != null || player == null)
            return;

        playerStealthState = player.GetComponent<PlayerStealthState>();

        if (playerStealthState == null)
            playerStealthState = player.GetComponentInParent<PlayerStealthState>();

        if (playerStealthState == null)
            playerStealthState = player.GetComponentInChildren<PlayerStealthState>();
    }

    private bool IsFacingPlayer()
    {
        var dirToPlayer = (player.position - transform.position).normalized;
        var angle = Vector3.Angle(transform.forward, dirToPlayer);
        return angle <= viewAngle / 2f;
    }

    private bool HasClearPathToPlayer()
    {
        var dirToPlayer = player.position - transform.position;
        if (Physics.Raycast(transform.position, dirToPlayer.normalized, out RaycastHit hit, dirToPlayer.magnitude))
        {
            return hit.transform == player;
        }

        return true;
    }

    private void StartWarning()
    {
        Debug.Log("WARNING STARTED");

        _state = EnemyState.Warning;
        _dogAlertWarning = false;
        StopPatrolTurn();

        _warningTimer = warningDuration;

        if (exclamationUI != null)
        {
            Debug.Log("SHOWING UI");
            exclamationUI.SetActive(true);
        }

        // Play voice (Using .Play() so we can stop it later)
        if (tanodVoice != null && warningSFX != null)
        {
            tanodVoice.clip = warningSFX;
            tanodVoice.loop = true; // Loop it so it doesn't go silent if it's a short clip
            tanodVoice.Play();
        }

        _agent.isStopped = true;
        _agent.ResetPath();
    }

    public void AlertByDog(Transform alertTarget)
    {
        if (_state != EnemyState.Patrolling)
            return;

        if (alertTarget != null)
        {
            player = alertTarget;
            CachePlayerHideState();
            CachePlayerStealthState();
        }

        if (IsPlayerHidden())
            return;

        if (player == null || !IsPlayerInDetectionRange())
            return;

        Debug.Log("DOG ALERT WARNING STARTED");

        _state = EnemyState.Warning;
        _dogAlertWarning = true;
        detectionRange = dogAlertDetectionRange;
        StopPatrolTurn();

        _warningTimer = dogAlertWarningDuration;

        if (exclamationUI != null)
            exclamationUI.SetActive(true);

        _agent.isStopped = true;
        _agent.ResetPath();
    }

    private void HandleWarning()
    {
        Debug.Log($"Warning Timer: {_warningTimer}");

        bool playerStillDetected = _dogAlertWarning
            ? IsPlayerInDetectionRange()
            : CanSeePlayer();

        if (!playerStillDetected)
        {
            Debug.Log("Player escaped");
            CancelWarning();
            return;
        }

        _warningTimer -= Time.deltaTime;

        if (_warningTimer <= 0f)
        {
            Debug.Log("CHASE START");
            StartChase();
        }
    }

    private void CancelWarning()
    {
        _state = EnemyState.Patrolling;
        _dogAlertWarning = false;
        RestoreDefaultDetectionRange();

        if (exclamationUI != null)
            exclamationUI.SetActive(false);

        // CUT THE SFX HERE
        if (tanodVoice != null && tanodVoice.isPlaying)
            tanodVoice.Stop();

        _agent.isStopped = false;

        GoToClosestPatrolPoint();
    }

    private void StartChase()
    {
        _state = EnemyState.Following;
        _dogAlertWarning = false;
        RestoreDefaultDetectionRange();
        StopPatrolTurn();

        if (exclamationUI != null)
            exclamationUI.SetActive(false);

        // CUT THE SFX HERE TOO
        if (tanodVoice != null && tanodVoice.isPlaying)
            tanodVoice.Stop();

        _agent.isStopped = false;
    }

    private void StopChase()
    {
        _state = EnemyState.Patrolling;
        _dogAlertWarning = false;
        RestoreDefaultDetectionRange();

        _timeSinceLostPlayer = 0f;

        _agent.isStopped = false;
        _agent.ResetPath();

        _isCapturing = false;

        GoToClosestPatrolPoint();
    }

    private void RestoreDefaultDetectionRange()
    {
        detectionRange = _defaultDetectionRange;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player"))
            return;

        if (IsPlayerHidden())
            return;

        if (_state != EnemyState.Following)
            return;

        CapturePlayer();
    }

    private void CapturePlayer()
    {
        if (_isCapturing)
            return;

        _isCapturing = true;
        Debug.Log("CapturePlayer called");
        StartCoroutine(CaptureSequence());
    }

    private IEnumerator CaptureSequence()
    {
        _warningCount++;

        // Stop everything
        _agent.isStopped = true;
        _agent.ResetPath();

        if (playerMovementScript != null)
            playerMovementScript.enabled = false;

        if (_warningCount == 1)
        {
            // Show UI
            if (firstCatchCanvas != null)
                firstCatchCanvas.SetActive(true);

            // Play voice
            if (tanodVoice != null && firstCatchDialogue != null)
                tanodVoice.PlayOneShot(firstCatchDialogue);

            // Play animation
            if (tanodAnimator != null)
                tanodAnimator.SetTrigger("FirstCatch");

            yield return new WaitForSeconds(captureDelay);

            if (firstCatchCanvas != null)
                firstCatchCanvas.SetActive(false);

            // Teleport player
            CharacterController cc = player.GetComponent<CharacterController>();

            if (cc != null)
            {
                cc.enabled = false;
                player.position = playerRespawnPoint.position;
                cc.enabled = true;
            }
            else
            {
                player.position = playerRespawnPoint.position;
            }

            if (playerMovementScript != null)
                playerMovementScript.enabled = true;

            StopChase();

            _isCapturing = false;
        }
        else
        {
            if (secondCatchCanvas != null)
                secondCatchCanvas.SetActive(true);

            if (tanodVoice != null && secondCatchDialogue != null)
                tanodVoice.PlayOneShot(secondCatchDialogue);

            if (tanodAnimator != null)
                tanodAnimator.SetTrigger("SecondCatch");

            yield return new WaitForSeconds(captureDelay);

            GameOver();
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;

        Vector3 left =
            Quaternion.Euler(0, -viewAngle / 2, 0) *
            transform.forward;

        Vector3 right =
            Quaternion.Euler(0, viewAngle / 2, 0) *
            transform.forward;

        Gizmos.DrawRay(transform.position, left * detectionRange);
        Gizmos.DrawRay(transform.position, right * detectionRange);

        Gizmos.DrawWireSphere(transform.position, detectionRange);
    }

    private void GameOver()
    {
        Debug.Log("GAME OVER");

        Time.timeScale = 0;

        if (scrapMinigameTimer != null)
        {
            scrapMinigameTimer.EndMinigame();
        }

        // if (playerMovementScript != null)
        //     playerMovementScript.enabled = false;

        // _agent.isStopped = true;
        // _agent.ResetPath();
        // _agent.velocity = Vector3.zero;

        // _animator.SetBool(IsWalking, false);

        // if (totoAnimator != null)
        // {
        //     totoAnimator.Rebind();
        //     totoAnimator.Update(0f);
        // }

        if (gameOverUI != null)
            gameOverUI.SetActive(true);
    }
}
