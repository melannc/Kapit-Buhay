using System.Collections;
using UnityEngine;

public enum EnemyState
{
    Patrolling,
    Warning,
    Following
}

public class TanodPatrol : MonoBehaviour
{
    private static readonly int IsWalking = Animator.StringToHash("IsWalking");

    [Header("References")]
    [SerializeField] private Transform player;
    [SerializeField] private Transform[] patrolPoints;
    private ScrapMinigameTimer scrapMinigameTimer;

    [Header("Settings")]
    [SerializeField] private float patrolSpeed = 2f;
    [SerializeField] private float chaseSpeed = 4f;
    [SerializeField] private float patrolWaitTime = 2f;
    [SerializeField] private float stopAtDistance = 0.5f;
    [SerializeField] private float detectionRange = 5f;
    [SerializeField] private float viewAngle = 90f;
    [SerializeField] private float losePlayerTime = 3f;
    [SerializeField] private float turnSpeed = 360f;
    [SerializeField] private float chaseStoppingDistance = 1.5f; 

    [Header("Capture Settings")]
    [SerializeField] private float captureDistance = 0.5f; 
    private bool _canCapture = true; 

    private float _stuckTimer = 0f;
    private float _confusedTimer = 0f; // NEW: Timer for when he loses the player
    private Vector3 _lastPosition;

    private Animator _animator;
    private EnemyState _state = EnemyState.Patrolling;
    private int _currentPatrolIndex;
    private bool _isWaiting;
    private float _timeSinceLostPlayer;
    
    private Vector3 _currentVelocity;

    [Header("Warning System")]
    [SerializeField] private GameObject exclamationUI;
    [SerializeField] private float warningDuration = 4f;
    [SerializeField] private Transform playerRespawnPoint;

    private float _warningTimer;
    private int _warningCount;

    [Header("Game Over")]
    [SerializeField] private GameObject gameOverUI;
    
    private void Awake()
    {
        _animator = GetComponent<Animator>();
        scrapMinigameTimer = FindFirstObjectByType<ScrapMinigameTimer>();
    }

    private void Start()
    {
        GoToNextPatrolPoint();
    }

    private void Update()
    {
        // --- CONFUSED FREEZE STATE ---
        // If he just lost the player, stand perfectly still for a moment
        if (_confusedTimer > 0f)
        {
            _confusedTimer -= Time.deltaTime;
            _currentVelocity = Vector3.zero;
            UpdateAnimations(); // Forces the walk animation to stop
            return; // Skip the rest of the Update loop!
        }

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
                HandleWarning();
                break;

            case EnemyState.Following:
                FollowPlayer();

                // Check distance for capture
                if (_canCapture && Vector3.Distance(transform.position, player.position) <= captureDistance)
                {
                    CapturePlayer();
                }

                if (!CanSeePlayer())
                {
                    _timeSinceLostPlayer += Time.deltaTime;
                    if (_timeSinceLostPlayer >= losePlayerTime) StopChase();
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
        if (_isWaiting) return;

        float distanceToPlayer = Vector3.Distance(transform.position, player.position);

        if (distanceToPlayer <= chaseStoppingDistance)
        {
            _currentVelocity = Vector3.zero;
            return;
        }

        Vector3 direction = (player.position - transform.position).normalized;
        direction.y = 0; 
        
        direction = AvoidObstacles(direction);

        transform.position += direction * chaseSpeed * Time.deltaTime;
        _currentVelocity = direction * chaseSpeed;
    }

    private void Patrol()
    {
        if (_isWaiting || patrolPoints.Length == 0) return;

        if (_currentVelocity.sqrMagnitude > 0.1f)
        {
            if (Vector3.Distance(transform.position, _lastPosition) < 0.05f)
            {
                _stuckTimer += Time.deltaTime;
                if (_stuckTimer > 2f) 
                {
                    Debug.Log("NPC got stuck! Skipping to next patrol point.");
                    GoToNextPatrolPoint();
                    _stuckTimer = 0f;
                }
            }
            else
            {
                _stuckTimer = 0f;
                _lastPosition = transform.position;
            }
        }

        Vector3 targetPoint = patrolPoints[_currentPatrolIndex].position;
        Vector3 direction = (targetPoint - transform.position);
        direction.y = 0;

        if (direction.magnitude > stopAtDistance)
        {
            Vector3 moveDir = direction.normalized;
            moveDir = AvoidObstacles(moveDir);

            transform.position += moveDir * patrolSpeed * Time.deltaTime;
            _currentVelocity = moveDir * patrolSpeed;
        }
        else
        {
            _currentVelocity = Vector3.zero;
            StartCoroutine(WaitAtPatrolPoint());
        }
    }

    private Vector3 AvoidObstacles(Vector3 desiredDirection)
    {
        float rayDistance = 1.5f;
        int layerMask = ~LayerMask.GetMask("Player", "Environment"); 

        if (Physics.Raycast(transform.position + Vector3.up * 0.5f, desiredDirection, out RaycastHit hit, rayDistance, layerMask)){
            Vector3 wallNormal = hit.normal;
            Vector3 slideDirection = Vector3.ProjectOnPlane(desiredDirection, wallNormal).normalized;
            
            if (slideDirection.sqrMagnitude < 0.1f)
            {
                slideDirection = Vector3.Cross(desiredDirection, Vector3.up).normalized;
            }

            return slideDirection;
        }

        return desiredDirection;
    }

    private IEnumerator WaitAtPatrolPoint()
    {
        _isWaiting = true;
        yield return new WaitForSeconds(patrolWaitTime);
        GoToNextPatrolPoint();
        _isWaiting = false;
    }

    private void GoToNextPatrolPoint()
    {
        if (patrolPoints.Length == 0) return;
        _currentPatrolIndex = (_currentPatrolIndex + 1) % patrolPoints.Length;
    }

    private void GoToClosestPatrolPoint()
    {
        if (patrolPoints.Length == 0) return;
        var closestIndex = 0;
        var closestDistance = float.MaxValue;

        for (var i = 0; i < patrolPoints.Length; i++)
        {
            var distance = Vector3.Distance(transform.position, patrolPoints[i].position);
            if (distance < closestDistance)
            {
                closestDistance = distance;
                closestIndex = i;
            }
        }
        _currentPatrolIndex = closestIndex;
    }

    private void UpdateRotation()
    {
        Vector3 direction;

        if (_state == EnemyState.Warning || _state == EnemyState.Following)
        {
            direction = player.position - transform.position;
        }
        else
        {
            direction = _currentVelocity;
        }

        direction.y = 0f;
        if (direction.sqrMagnitude <= 0.001f) return;

        var targetRotation = Quaternion.LookRotation(direction.normalized);
        transform.rotation = Quaternion.RotateTowards(transform.rotation, targetRotation, turnSpeed * Time.deltaTime);
    }

    private void UpdateAnimations()
    {
        bool isWalking = _currentVelocity.sqrMagnitude > 0.1f;
        _animator.SetBool(IsWalking, isWalking);
    }

    private bool CanSeePlayer()
    {
        float distance = Vector3.Distance(transform.position, player.position);
        return distance <= detectionRange && IsFacingPlayer() && HasClearPathToPlayer();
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
        if (Physics.Raycast(transform.position + Vector3.up * 0.5f, dirToPlayer.normalized, out RaycastHit hit, dirToPlayer.magnitude))
        {
            return hit.transform == player;
        }
        return true;
    }

    private void StartWarning()
    {
        _state = EnemyState.Warning;
        _warningTimer = warningDuration;
        _currentVelocity = Vector3.zero;

        if (exclamationUI != null) exclamationUI.SetActive(true);
    }

    private void HandleWarning()
    {
        if (!CanSeePlayer())
        {
            CancelWarning();
            return;
        }

        _warningTimer -= Time.deltaTime;
        if (_warningTimer <= 0f) StartChase();
    }

    private void CancelWarning()
    {
        _state = EnemyState.Patrolling;
        if (exclamationUI != null) exclamationUI.SetActive(false);
        GoToClosestPatrolPoint();
    }

    private void StartChase()
    {
        _state = EnemyState.Following;
        if (exclamationUI != null) exclamationUI.SetActive(false);
    }

    private void StopChase()
    {
        _state = EnemyState.Patrolling;
        _timeSinceLostPlayer = 0f;
        _stuckTimer = 0f;
        
        // NEW: Freeze the NPC in place for 2 seconds
        _confusedTimer = 2f; 

        GoToClosestPatrolPoint();
    }

    private void CapturePlayer()
    {
        if (!_canCapture) return; 

        _warningCount++;

        if (_warningCount == 1)
        {
            Debug.Log("FIRST CAPTURE! Respawning player.");
            
            _canCapture = false; 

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
            
            StopChase();
            Invoke(nameof(ResetCapture), 3f);
        }
        else
        {
            GameOver();
        }
    }

    private void ResetCapture()
    {
        _canCapture = true;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Vector3 left = Quaternion.Euler(0, -viewAngle / 2, 0) * transform.forward;
        Vector3 right = Quaternion.Euler(0, viewAngle / 2, 0) * transform.forward;
        Gizmos.DrawRay(transform.position, left * detectionRange);
        Gizmos.DrawRay(transform.position, right * detectionRange);
        Gizmos.DrawWireSphere(transform.position, detectionRange);
    }

    private void GameOver()
    {
        Time.timeScale = 0;
        if (scrapMinigameTimer != null) scrapMinigameTimer.EndMinigame();
        if (gameOverUI != null) gameOverUI.SetActive(true);
    }
}

// using System.Collections;
// using Unity.VisualScripting;
// using UnityEngine;
// using UnityEngine.AI;

// public enum EnemyState
// {
//     Patrolling,
//     Warning,
//     Following
// }

// public class TanodPatrol : MonoBehaviour
// {
//     private static readonly int IsWalking = Animator.StringToHash("IsWalking");

//     [Header("References")]
//     [SerializeField] private Transform player;
//     [SerializeField] private Transform[] patrolPoints;
//     private ScrapMinigameTimer scrapMinigameTimer;

//     [Header("Settings")]
//     [SerializeField] private float patrolWaitTime = 2f;
//     [SerializeField] private float stopAtDistance = 0.5f;
//     [SerializeField] private float detectionRange = 5f;
//     [SerializeField] private float viewAngle = 90f;
//     [SerializeField] private float losePlayerTime = 3f;
//     [SerializeField] private float turnSpeed = 360f;
//     [SerializeField] private float turnBeforeMovingAngle = 5f;

//     private NavMeshAgent _agent;
//     private Animator _animator;
//     private EnemyState _state = EnemyState.Patrolling;/////here
//     private int _currentPatrolIndex;
//     private bool _isWaiting;
//     private bool _isTurningBeforePatrol;
//     private Coroutine _turnBeforePatrolRoutine;
//     private float _timeSinceLostPlayer;

//     [Header("Warning System")]
//     [SerializeField] private GameObject exclamationUI;
//     [SerializeField] private float warningDuration = 4f;
//     [SerializeField] private Transform playerRespawnPoint;

//     private float _warningTimer;
//     private int _warningCount;

//     [Header("Game Over")]
//     [SerializeField] private GameObject gameOverUI;
//     [SerializeField] private MonoBehaviour playerMovementScript;
//     [SerializeField] private Animator totoAnimator;
    

//     private void Awake()
//     {
//         _agent = GetComponent<NavMeshAgent>();
//         _animator = GetComponent<Animator>();
//         scrapMinigameTimer = FindFirstObjectByType<ScrapMinigameTimer>();
//         _agent.updateRotation = false;
//     }

//     private void Start()
//     {
//         GoToNextPatrolPoint();
//     }

//     private void Update()
//     {
//         var distanceToPlayer = Vector3.Distance(player.position, transform.position);

//         switch (_state)
//         {
//             case EnemyState.Patrolling:

//                 Patrol();

//                 if (CanSeePlayer())
//                 {
//                     StartWarning();
//                 }

//                 break;

//             case EnemyState.Warning:

//                 HandleWarning();

//                 break;

//             case EnemyState.Following:

//                 FollowPlayer();

//                 if (!CanSeePlayer())
//                 {
//                     _timeSinceLostPlayer += Time.deltaTime;

//                     if (_timeSinceLostPlayer >= losePlayerTime)
//                     {
//                         StopChase();
//                     }
//                 }
//                 else
//                 {
//                     _timeSinceLostPlayer = 0f;
//                 }

//                 break;
//         }

//         UpdateRotation();
//         UpdateAnimations();
//     }

//     private void FollowPlayer()
//     {
//         _agent.SetDestination(player.position);
//     }

//     private void Patrol()
//     {
//         if(_isWaiting || _isTurningBeforePatrol) return;
//         if(!_agent.pathPending && _agent.remainingDistance <= stopAtDistance)
//         {
//             StartCoroutine(WaitAtPatrolPoint());
//         }

//     }
//     private IEnumerator WaitAtPatrolPoint()
//     {
//         _isWaiting = true;
//         _agent.isStopped = true;

//         yield return new WaitForSeconds(patrolWaitTime);

//         _agent.isStopped = false;
//         GoToNextPatrolPoint();
//         _isWaiting = false;
//     }

//     private void GoToClosestPatrolPoint()
//     {
//         if (patrolPoints.Length == 0) return;

//         var closestIndex = 0;
//         var closestDistance = float.MaxValue;

//         for (var i = 0; i < patrolPoints.Length; i++)
//         {
//             var distance =  Vector3.Distance(transform.position, patrolPoints[i].position);
//             if (distance < closestDistance)
//             {
//                 closestDistance = distance;
//                 closestIndex = i;
//             }
//         }

//         _currentPatrolIndex = closestIndex;
//         TurnBeforePatrolMove(patrolPoints[_currentPatrolIndex].position);
//     }
//     private void GoToNextPatrolPoint()
//     {
//         if(patrolPoints.Length == 0) return;

//         TurnBeforePatrolMove(patrolPoints[_currentPatrolIndex].position);
//         _currentPatrolIndex = (_currentPatrolIndex + 1) % patrolPoints.Length;
//     }

//     private void TurnBeforePatrolMove(Vector3 destination)
//     {
//         StopPatrolTurn();
//         _turnBeforePatrolRoutine = StartCoroutine(TurnBeforePatrolMoveRoutine(destination));
//     }

//     private IEnumerator TurnBeforePatrolMoveRoutine(Vector3 destination)
//     {
//         _isTurningBeforePatrol = true;
//         _agent.isStopped = true;
//         _agent.ResetPath();
//         _agent.velocity = Vector3.zero;

//         var direction = destination - transform.position;
//         direction.y = 0f;

//         while (direction.sqrMagnitude > 0.001f
//                && Vector3.Angle(transform.forward, direction.normalized) > turnBeforeMovingAngle)
//         {
//             RotateTowards(direction);
//             yield return null;

//             direction = destination - transform.position;
//             direction.y = 0f;
//         }

//         _agent.isStopped = false;
//         _agent.SetDestination(destination);
//         _isTurningBeforePatrol = false;
//         _turnBeforePatrolRoutine = null;
//     }

//     private void StopPatrolTurn()
//     {
//         if (_turnBeforePatrolRoutine == null) return;

//         StopCoroutine(_turnBeforePatrolRoutine);
//         _turnBeforePatrolRoutine = null;
//         _isTurningBeforePatrol = false;
//     }

//     private void UpdateRotation()
//     {
//         if (_isTurningBeforePatrol) return;

//         Vector3 direction;

//         if (_state == EnemyState.Warning)
//         {
//             direction = player.position - transform.position;
//         }
//         else if (_state == EnemyState.Following)
//         {
//             direction = _agent.desiredVelocity.sqrMagnitude > 0.01f
//                 ? _agent.desiredVelocity
//                 : player.position - transform.position;
//         }
//         else
//         {
//             direction = _agent.desiredVelocity;
//         }

//         RotateTowards(direction);
//     }

//     private void RotateTowards(Vector3 direction)
//     {
//         direction.y = 0f;
//         if (direction.sqrMagnitude <= 0.001f) return;

//         var targetRotation = Quaternion.LookRotation(direction.normalized);
//         transform.rotation = Quaternion.RotateTowards(
//             transform.rotation,
//             targetRotation,
//             turnSpeed * Time.deltaTime);
//     }

//     private void UpdateAnimations()
//     {
//         var isWalking = !_isTurningBeforePatrol && _agent.velocity.sqrMagnitude > 0.01f;
//         _animator.SetBool(IsWalking, isWalking);
//     }

//     private bool CanSeePlayer()
//     {
//         float distance = Vector3.Distance(transform.position, player.position);

//         return distance <= detectionRange
//             && IsFacingPlayer()
//             && HasClearPathToPlayer();
//     }

//     private bool IsFacingPlayer()
//     {
//         var dirToPlayer = (player.position - transform.position).normalized;
//         var angle = Vector3.Angle(transform.forward, dirToPlayer);
//         return angle <= viewAngle / 2f;
//     }

//     private bool HasClearPathToPlayer()
//     {
//         var dirToPlayer = player.position - transform.position;
//         if (Physics.Raycast(transform.position, dirToPlayer.normalized, out RaycastHit hit, dirToPlayer.magnitude))
//         {
//             return hit.transform == player;
//         }

//         return true;
//     }

//     private void StartWarning()
//     {
//         Debug.Log("WARNING STARTED");

//         _state = EnemyState.Warning;
//         StopPatrolTurn();

//         _warningTimer = warningDuration;

//         if (exclamationUI != null)
//         {
//             Debug.Log("SHOWING UI");
//             exclamationUI.SetActive(true);
//         }

//         _agent.isStopped = true;
//         _agent.ResetPath();
//     }

//     private void HandleWarning()
//     {
//         Debug.Log($"Warning Timer: {_warningTimer}");

//         if (!CanSeePlayer())
//         {
//             Debug.Log("Player escaped");
//             CancelWarning();
//             return;
//         }

//         _warningTimer -= Time.deltaTime;

//         if (_warningTimer <= 0f)
//         {
//             Debug.Log("CHASE START");
//             StartChase();
//         }
//     }

//     private void CancelWarning()
//     {
//         _state = EnemyState.Patrolling;

//         if (exclamationUI != null)
//             exclamationUI.SetActive(false);

//         _agent.isStopped = false;

//         GoToClosestPatrolPoint();
//     }

//     private void StartChase()
//     {
//         _state = EnemyState.Following;
//         StopPatrolTurn();

//         if (exclamationUI != null)
//             exclamationUI.SetActive(false);

//         _agent.isStopped = false;
//     }

//     private void StopChase()
//     {
//         _state = EnemyState.Patrolling;

//         _timeSinceLostPlayer = 0f;

//         _agent.isStopped = false;
//         _agent.ResetPath();

//         GoToClosestPatrolPoint();
//     }

//     private void OnTriggerEnter(Collider other)
//     {
//         if (!other.CompareTag("Player"))
//             return;

//         if (_state != EnemyState.Following)
//             return;

//         CapturePlayer();
//     }

//     private void CapturePlayer()
//     {
//         _warningCount++;

//         if (_warningCount == 1)
//         {
//             Debug.Log("FIRST WARNING");

//             CharacterController cc = player.GetComponent<CharacterController>();

//             if (cc != null)
//             {
//                 cc.enabled = false;
//                 player.position = playerRespawnPoint.position;
//                 cc.enabled = true;
//             }
//             else
//             {
//                 player.position = playerRespawnPoint.position;
//             }

//             StopChase();
//         }
//         else
//         {
//             GameOver();
//         }
//     }

//     private void OnDrawGizmosSelected()
//     {
//         Gizmos.color = Color.yellow;

//         Vector3 left =
//             Quaternion.Euler(0, -viewAngle / 2, 0) *
//             transform.forward;

//         Vector3 right =
//             Quaternion.Euler(0, viewAngle / 2, 0) *
//             transform.forward;

//         Gizmos.DrawRay(transform.position, left * detectionRange);
//         Gizmos.DrawRay(transform.position, right * detectionRange);

//         Gizmos.DrawWireSphere(transform.position, detectionRange);
//     }

//     private void GameOver()
//     {
//         Debug.Log("GAME OVER");

//         Time.timeScale = 0;

//         if (scrapMinigameTimer != null)
//         {
//             scrapMinigameTimer.EndMinigame();
//         }

//         // if (playerMovementScript != null)
//         //     playerMovementScript.enabled = false;

//         // _agent.isStopped = true;
//         // _agent.ResetPath();
//         // _agent.velocity = Vector3.zero;

//         // _animator.SetBool(IsWalking, false);

//         // if (totoAnimator != null)
//         // {
//         //     totoAnimator.Rebind();
//         //     totoAnimator.Update(0f);
//         // }

//         if (gameOverUI != null)
//             gameOverUI.SetActive(true);
//     }
// }
