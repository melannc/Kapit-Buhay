using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.UI;
using UnityEngine.AI;

public class DogInteractUI : MonoBehaviour
{
    [Header("Dog Interaction")]
    [SerializeField] private GameObject dogInteractionUI;
    [SerializeField] private Camera dogCamera;
    [SerializeField] private Camera thirdPOVCamera;

    [Header("Player Control")]
    [SerializeField] private TotoMovementSc TotoMovementSc;

    [Header("Timing")]
    [SerializeField] private float interactionDuration = 0.5f;
    [SerializeField] private Slider timerSlider;

    [Header("Buttons")]
    [SerializeField] private Button stealButton;
    [SerializeField] private Button giveFoodButton;
    [SerializeField] private Button walkAwayButton;

    [Header("Steal")]
    [SerializeField] private PlayerInteractor playerInteractor;
    [SerializeField] private GameObject stealableFood;

    [Header("Give Food")]
    [SerializeField] private Transform foodSpawnPoint;
    [SerializeField] private bool parentSpawnedFoodToDog = true;

    [Header("Dog Chase")]
    [SerializeField] private Animator dogAnimator;
    [SerializeField] private NavMeshAgent dogAgent;
    [SerializeField] private Transform player;
    [SerializeField] private float growlDuration = 1f;
    [SerializeField] private string growlingStateName = "Growling";
    [SerializeField] private float growlingTransitionDuration = 0.1f;

    [Header("Dog Audio")]
    [SerializeField] private float audioRange = 10f;
    [SerializeField] private AudioSource sleepingAudioSource;
    [SerializeField] private AudioClip sleepingClip;
    [SerializeField] private AudioSource growlingAudioSource;
    [SerializeField] private AudioClip growlingClip;
    [SerializeField] private AudioSource barkingAudioSource;
    [SerializeField] private AudioClip barkingClip;

    [Header("Dog Vision")]
    [SerializeField] private float detectionRange = 8f;
    [SerializeField] private float viewAngle = 120f;
    [SerializeField] private float losePlayerTime = 4f;

    [Header("Dog Chase Detection")]
    [SerializeField] private float chaseRange = 12f;
    [SerializeField] private float closeRange = 4f;
    [SerializeField, Range(0.1f, 1f)] private float crouchChaseRangeMultiplier = 0.8f;
    [SerializeField, Range(0.1f, 1f)] private float crouchCloseRangeMultiplier = 0.8f;
    [SerializeField] private LayerMask lineOfSightMask = ~0;

    [Header("Player Hidden State")]
    [SerializeField] private PlayerHideState playerHideState;
    [SerializeField] private PlayerStealthState playerStealthState;

    [Header("Tanod Alert")]
    [SerializeField] private float tanodAlertRadius = 12f;
    [SerializeField] private float tanodAlertInterval = 1f;
    [SerializeField] private LayerMask tanodAlertMask = ~0;

    private float timeSinceLostPlayer;
    private float tanodAlertTimer;
    private Collider interactionRadiusCollider;

    private bool playerInsideRadius;
    private bool stealChosen;
    private bool isChasing;

    private static readonly int IsGrowling = Animator.StringToHash("IsGrowling");
    private static readonly int IsRunning = Animator.StringToHash("IsRunning");

    private bool interactionRunning;
    private bool playerHasExited = true;
    private bool stealAlreadyChosen;
    private bool shouldChaseAfterTimer;
    private bool isGrowlingState;
    private Coroutine lostPlayerGrowlRoutine;

    private void Awake()
    {
        interactionRadiusCollider = GetComponent<Collider>();
        CachePlayerStealthState();
        SetDogCanvas(false);
        SetDogCamera(false);
        PlaySleepingAudio();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player"))
            return;

        playerInsideRadius = true;

        if (interactionRunning)
            return;

        if (isChasing)
            return; 

        if (!playerHasExited)
            return;

        if (playerHideState != null && playerHideState.IsHidden)
            return;

        playerHasExited = false;

        StartCoroutine(DogInteractionTimer());
    }

    private void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag("Player"))
            return;

        playerInsideRadius = false;
        playerHasExited = true;
    }
    private IEnumerator DogInteractionTimer()
    {
        interactionRunning = true;
        stealChosen = false;
        shouldChaseAfterTimer = true;

        SetDogInteraction(true);
        SetPlayerMovement(false);

        UpdateStealButtonState();
        UpdateGiveFoodButtonState();

        float elapsed = 0f;

        if (timerSlider != null)
            timerSlider.value = 1f;
        
        if (playerInteractor != null)
            playerInteractor.enabled = false;

        while (elapsed < interactionDuration)
        {
            elapsed += Time.deltaTime;

            if (timerSlider != null)
                timerSlider.value = 1f - Mathf.Clamp01(elapsed / interactionDuration);

            yield return null;
        }

        if (timerSlider != null)
            timerSlider.value = 0f;
        
        if (shouldChaseAfterTimer && IsPlayerInsideDogRadius() && !IsPlayerHidden())
        {
            StartChase();
        }

        if (!stealChosen && playerInteractor != null)
        {
            playerInteractor.SetInteractionCamera(thirdPOVCamera);
            playerInteractor.enabled = true;
        }

        SetDogCanvas(false);

        if (!stealChosen)
            SetDogCamera(false);

        SetPlayerMovement(true);

        interactionRunning = false;
    }

    private void SetDogInteraction(bool active)
    {
        if (dogInteractionUI != null)
            dogInteractionUI.SetActive(active);

        if (dogCamera != null)
            dogCamera.gameObject.SetActive(active);

        if (thirdPOVCamera != null)
            thirdPOVCamera.gameObject.SetActive(!active);
    }

    private void SetDogCanvas(bool active)
    {
        if (dogInteractionUI != null)
            dogInteractionUI.SetActive(active);
    }

    private void SetPlayerMovement(bool active)
    {
        TotoMovementSc.enabled = active;
    }

    public void OnStealPressed()
    {
        if (stealAlreadyChosen)
        return;

        stealAlreadyChosen = true;  
        stealChosen = true;
        shouldChaseAfterTimer = true;
        SubtractMorality();

        SetDogCanvas(false);
        SetDogCamera(true);
        SetPlayerMovement(true);

        if (playerInteractor != null)
        {
            playerInteractor.SetInteractionCamera(dogCamera);
            playerInteractor.enabled = true;
        }

        SetFoodHighlight(true);
    }

    public void OnGiveFoodPressed()
    {
        if (!TryGiveRandomFood())
        {
            UpdateGiveFoodButtonState();
            return;
        }

        AddMorality();

        stealChosen = false;
        shouldChaseAfterTimer = false;

        SetDogCanvas(false);
        SetDogCamera(false);
        SetPlayerMovement(true);

        if (playerInteractor != null)
        {
            playerInteractor.SetInteractionCamera(thirdPOVCamera);
            playerInteractor.enabled = true;
        }
    }

    public void OnWalkAwayPressed()
    {
        stealChosen = false;
        shouldChaseAfterTimer = false;

        SetDogCanvas(false);
        SetDogCamera(false);
        SetPlayerMovement(true);

        if (playerInteractor != null)
        {
            playerInteractor.SetInteractionCamera(thirdPOVCamera);
            playerInteractor.enabled = true;
        }
    }

    private void SetFoodHighlight(bool active)
    {
        if (stealableFood == null)
            return;

        Renderer[] renderers = stealableFood.GetComponentsInChildren<Renderer>();
        Color color = active ? Color.yellow : Color.black;

        foreach (Renderer r in renderers)
        {
            foreach (Material mat in r.materials)
            {
                if (mat.HasProperty("_EmissionColor"))
                {
                    mat.EnableKeyword("_EMISSION");
                    mat.SetColor("_EmissionColor", color * 3f);
                }
                else if (mat.HasProperty("_EMISSION_COLOR"))
                {
                    mat.SetColor("_EMISSION_COLOR", color * 3f);
                }
            }
        }
    }

    private void OnEnable()
    {
        if (stealButton != null)
            stealButton.onClick.AddListener(OnStealPressed);

        if (giveFoodButton != null)
            giveFoodButton.onClick.AddListener(OnGiveFoodPressed);

        if (walkAwayButton != null)
            walkAwayButton.onClick.AddListener(OnWalkAwayPressed);

        if (playerInteractor != null)
            playerInteractor.FoodCollected += OnFoodCollected;
    }

    private void OnDisable()
    {
        if (stealButton != null)
            stealButton.onClick.RemoveListener(OnStealPressed);

        if (giveFoodButton != null)
            giveFoodButton.onClick.RemoveListener(OnGiveFoodPressed);

        if (walkAwayButton != null)
            walkAwayButton.onClick.RemoveListener(OnWalkAwayPressed);

        if (playerInteractor != null)
            playerInteractor.FoodCollected -= OnFoodCollected;
    }

    private void OnFoodCollected(FoodItem food)
    {
        if (!stealChosen)
            return;

        stealChosen = false;
        SetFoodHighlight(false);

        SetDogCamera(false);

        if (playerInteractor != null)
        {
            playerInteractor.SetInteractionCamera(thirdPOVCamera);
            playerInteractor.enabled = true;
        }

        StartCoroutine(GrowlThenChaseRoutine());
    }

    private IEnumerator GrowlThenChaseRoutine()
    {
        isGrowlingState = true;
        StopSleepingAudio();
        PlayOneShot(growlingAudioSource, growlingClip);

        if (dogAnimator != null)
        {
            dogAnimator.SetBool(IsGrowling, true);
            PlayGrowlingAnimation();
        }

        yield return new WaitForSeconds(growlDuration);

        if (dogAnimator != null)
            dogAnimator.SetBool(IsGrowling, false);

        isGrowlingState = false;

        if (!IsPlayerHidden())
            StartChase();
    }

    private void Update()
    {
        UpdateAudioByDistance();
        UpdateTanodAlert();
        CachePlayerStealthState();

        if (!isChasing || dogAgent == null || player == null)
            return;

        if (IsPlayerHidden())
        {
            StopChase();
            return;
        }

        if (CanKeepChasingPlayer())
        {
            timeSinceLostPlayer = 0f;

            if (dogAgent.isStopped)
                dogAgent.isStopped = false;

            dogAgent.SetDestination(player.position);
        }
        else
        {
            timeSinceLostPlayer += Time.deltaTime;

            if (timeSinceLostPlayer >= losePlayerTime)
            {
                StopChase();
            }
        }
    }

    private bool CanKeepChasingPlayer()
    {
        float distance = Vector3.Distance(transform.position, player.position);

        if (distance <= CurrentCloseRange())
            return true;

        if (distance > CurrentChaseRange())
            return false;

        return HasClearPathToPlayer();
    }

    private void StartChase()
    {
        if (IsPlayerHidden())
            return;

        StopLostPlayerGrowl();

        isChasing = true;
        StopSleepingAudio();
        StopAudio(growlingAudioSource);
        PlayLooping(barkingAudioSource, barkingClip, "barking");

        if (dogAgent != null)
            dogAgent.isStopped = false;

        if (dogAnimator != null)
        {
            dogAnimator.SetBool(IsGrowling, false);
            dogAnimator.SetBool(IsRunning, true);
        }
    }

    private void SetDogCamera(bool active)
    {
        if (dogCamera != null)
            dogCamera.gameObject.SetActive(active);

        if (thirdPOVCamera != null)
            thirdPOVCamera.gameObject.SetActive(!active);
    }

    private bool CanSeePlayer()
    {
        float distance = Vector3.Distance(transform.position, player.position);

        return distance <= detectionRange
            && IsFacingPlayer()
            && HasClearPathToPlayer();
    }

    private bool IsFacingPlayer()
    {
        Vector3 directionToPlayer = (player.position - transform.position).normalized;
        float angle = Vector3.Angle(transform.forward, directionToPlayer);

        return angle <= viewAngle / 2f;
    }

    private bool HasClearPathToPlayer()
    {
        Vector3 dogEyePosition = transform.position + Vector3.up * 1.2f;
        Vector3 playerTargetPosition = player.position + Vector3.up * 1.0f;

        Vector3 direction = playerTargetPosition - dogEyePosition;
        float distance = direction.magnitude;

        if (Physics.Raycast(dogEyePosition, direction.normalized, out RaycastHit hit, distance, lineOfSightMask))
        {
            return hit.transform == player || hit.transform.IsChildOf(player);
        }

        return true;
    }

    private void StopChase()
    {
        isChasing = false;
        timeSinceLostPlayer = 0f;
        StopAudio(barkingAudioSource);
        StopSleepingAudio();

        if (dogAgent != null)
        {
            dogAgent.isStopped = true;
            dogAgent.ResetPath();
        }

        if (dogAnimator != null)
        {
            dogAnimator.SetBool(IsRunning, false);
        }

        StartLostPlayerGrowl();
    }

    private void UpdateStealButtonState()
    {
        if (stealButton != null)
            stealButton.gameObject.SetActive(!stealAlreadyChosen);
    }

    private void UpdateGiveFoodButtonState()
    {
        if (giveFoodButton != null)
            giveFoodButton.interactable = HasFoodInInventory();
    }

    private bool IsPlayerHidden()
    {
        return playerHideState != null && playerHideState.IsHidden;
    }

    private bool IsPlayerCrouching()
    {
        return playerStealthState != null && playerStealthState.IsCrouching;
    }

    private float CurrentChaseRange()
    {
        return IsPlayerCrouching()
            ? chaseRange * crouchChaseRangeMultiplier
            : chaseRange;
    }

    private float CurrentCloseRange()
    {
        return IsPlayerCrouching()
            ? closeRange * crouchCloseRangeMultiplier
            : closeRange;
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

    private bool IsPlayerInsideDogRadius()
    {
        if (player == null)
            return playerInsideRadius;

        if (interactionRadiusCollider is SphereCollider sphereCollider)
        {
            Vector3 center = sphereCollider.transform.TransformPoint(sphereCollider.center);
            Vector3 scale = sphereCollider.transform.lossyScale;
            float maxScale = Mathf.Max(Mathf.Abs(scale.x), Mathf.Abs(scale.y), Mathf.Abs(scale.z));
            float radius = sphereCollider.radius * maxScale;

            return Vector3.Distance(center, player.position) <= radius;
        }

        if (interactionRadiusCollider != null)
            return interactionRadiusCollider.bounds.Contains(player.position);

        return playerInsideRadius;
    }

    private bool HasFoodInInventory()
    {
        if (GlobalInventory.Instance == null)
            return false;

        return GlobalInventory.Instance.GetFoodItems().Count > 0;
    }

    private bool TryGiveRandomFood()
    {
        if (GlobalInventory.Instance == null)
        {
            Debug.LogWarning("Cannot give dog food because GlobalInventory was not found.");
            return false;
        }

        List<ItemData> foods = GlobalInventory.Instance.GetFoodItems();

        if (foods.Count == 0)
        {
            Debug.Log("Cannot give dog food because the player has no food.");
            return false;
        }

        if (foodSpawnPoint == null)
        {
            Debug.LogWarning("Cannot give dog food because Food Spawn Point is not assigned.");
            return false;
        }

        ItemData food = foods[Random.Range(0, foods.Count)];

        if (food == null || food.worldPrefab == null)
        {
            Debug.LogWarning("Cannot give dog food because the selected food has no world prefab.");
            return false;
        }

        Transform parent = parentSpawnedFoodToDog ? foodSpawnPoint : null;
        Instantiate(food.worldPrefab, foodSpawnPoint.position, foodSpawnPoint.rotation, parent);
        GlobalInventory.Instance.RemoveItem(food);
        UpdateGiveFoodButtonState();

        return true;
    }

    private void AddMorality()
    {
        if (GameManager.Instance == null)
        {
            Debug.LogWarning("Cannot add morality because GameManager was not found.");
            return;
        }

        GameManager.Instance.addMorality();
        Debug.Log($"Gave food to dog. +1 morality. Morality: {GameManager.Instance.morality}");
    }

    private void SubtractMorality()
    {
        if (GameManager.Instance == null)
        {
            Debug.LogWarning("Cannot subtract morality because GameManager was not found.");
            return;
        }

        GameManager.Instance.subMorality();
        Debug.Log($"Stole from dog. -1 morality. Morality: {GameManager.Instance.morality}");
    }

    private void PlaySleepingAudio()
    {
        PlayLooping(sleepingAudioSource, sleepingClip, "sleeping");
    }

    private void StopSleepingAudio()
    {
        StopAudio(sleepingAudioSource);
    }

    private void PlayLooping(AudioSource source, AudioClip clip, string soundName)
    {
        if (source == null)
        {
            Debug.LogWarning($"Dog {soundName} audio source is not assigned.");
            return;
        }

        if (clip == null)
        {
            Debug.LogWarning($"Dog {soundName} audio clip is not assigned.");
            return;
        }

        if (!IsPlayerCloseEnoughForAudio())
            return;

        if (source.clip != clip)
        {
            source.Stop();
            source.clip = clip;
        }

        source.loop = true;

        if (!source.isPlaying)
            source.Play();
    }

    private void PlayOneShot(AudioSource source, AudioClip clip)
    {
        if (source == null || clip == null || !IsPlayerCloseEnoughForAudio())
            return;

        source.PlayOneShot(clip);
    }

    private void StopAudio(AudioSource source)
    {
        if (source != null && source.isPlaying)
            source.Stop();
    }

    private void UpdateAudioByDistance()
    {
        if (!IsPlayerCloseEnoughForAudio())
        {
            StopSleepingAudio();
            StopAudio(growlingAudioSource);
            StopAudio(barkingAudioSource);
            return;
        }

        if (isChasing)
        {
            StopSleepingAudio();
            PlayLooping(barkingAudioSource, barkingClip, "barking");
            return;
        }

        if (isGrowlingState)
        {
            StopSleepingAudio();
            PlayLooping(growlingAudioSource, growlingClip, "growling");
            return;
        }

        PlaySleepingAudio();
    }

    private bool IsPlayerCloseEnoughForAudio()
    {
        if (player == null)
            return false;

        return Vector3.Distance(transform.position, player.position) <= audioRange;
    }

    private void StartLostPlayerGrowl()
    {
        StopLostPlayerGrowl();
        lostPlayerGrowlRoutine = StartCoroutine(LostPlayerGrowlRoutine());
    }

    private void StopLostPlayerGrowl()
    {
        if (lostPlayerGrowlRoutine == null)
            return;

        StopCoroutine(lostPlayerGrowlRoutine);
        lostPlayerGrowlRoutine = null;

        if (dogAnimator != null)
            dogAnimator.SetBool(IsGrowling, false);

        isGrowlingState = false;
        StopAudio(growlingAudioSource);
    }

    private IEnumerator LostPlayerGrowlRoutine()
    {
        isGrowlingState = true;
        StopSleepingAudio();
        PlayLooping(growlingAudioSource, growlingClip, "growling");

        if (dogAnimator != null)
        {
            dogAnimator.SetBool(IsRunning, false);
            dogAnimator.SetBool(IsGrowling, false);
            yield return null;
            dogAnimator.SetBool(IsGrowling, true);
            PlayGrowlingAnimation();
        }

        yield return new WaitForSeconds(growlDuration);

        if (dogAnimator != null)
            dogAnimator.SetBool(IsGrowling, false);

        isGrowlingState = false;
        StopAudio(growlingAudioSource);
        PlaySleepingAudio();

        lostPlayerGrowlRoutine = null;
    }

    private void PlayGrowlingAnimation()
    {
        if (dogAnimator == null || string.IsNullOrWhiteSpace(growlingStateName))
            return;

        dogAnimator.CrossFade(growlingStateName, growlingTransitionDuration);
    }

    private void UpdateTanodAlert()
    {
        if (!isChasing && !isGrowlingState)
            return;

        tanodAlertTimer -= Time.deltaTime;

        if (tanodAlertTimer > 0f)
            return;

        tanodAlertTimer = tanodAlertInterval;
        AlertNearbyTanods();
    }

    private void AlertNearbyTanods()
    {
        if (player == null)
            return;

        Collider[] hits = Physics.OverlapSphere(transform.position, tanodAlertRadius, tanodAlertMask);

        foreach (Collider hit in hits)
        {
            FSTanodPatrol tanod = hit.GetComponentInParent<FSTanodPatrol>();

            if (tanod != null)
                tanod.AlertByDog(player);
        }
    }
}
