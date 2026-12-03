using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class KaritonWheelSound : MonoBehaviour
{
    public AudioClip rollClip;

    [Header("Volume")]
    [Range(0f, 1f)] public float maxVolume = 0.6f;
    [Tooltip("Below this speed the kariton counts as stopped")]
    public float minSpeed = 0.1f;
    [Tooltip("Speed at which the sound reaches max volume and pitch")]
    public float fullVolumeSpeed = 2f;
    [Tooltip("How fast the sound fades in and out")]
    public float fadeSpeed = 4f;

    [Header("Pitch")]
    public float minPitch = 0.85f;
    public float maxPitch = 1.15f;

    private AudioSource source;
    private KaritonInteractableAttach attach;
    private Vector3 lastPos;
    private float smoothedSpeed;
    private bool wasAttached;

    void Awake()
    {
        source = GetComponent<AudioSource>();
        attach = GetComponent<KaritonInteractableAttach>();

        source.clip = rollClip;
        source.loop = true;
        source.playOnAwake = false;
        source.volume = 0f;

        lastPos = transform.position;
    }

    void Update()
    {
        // no attach script on this object = always active
        bool attached = attach == null || attach.IsAttached;

        // the moment it gets attached it snaps to the player, so don't count that jump as speed
        if (attached && !wasAttached)
        {
            lastPos = transform.position;
            smoothedSpeed = 0f;
        }
        wasAttached = attached;

        float dt = Time.deltaTime;
        float targetVolume = 0f;
        float speedT = 0f;

        // dt is 0 while paused, so the sound just fades out
        if (attached && dt > 0f)
        {
            Vector3 delta = transform.position - lastPos;
            delta.y = 0f; // horizontal movement only

            float speed = delta.magnitude / dt;
            if (speed > 15f) speed = 0f; // ignore teleports

            smoothedSpeed = Mathf.Lerp(smoothedSpeed, speed, 10f * dt);

            if (smoothedSpeed > minSpeed)
            {
                speedT = Mathf.Clamp01(smoothedSpeed / fullVolumeSpeed);
                targetVolume = maxVolume * speedT;
            }
        }

        lastPos = transform.position;

        source.volume = Mathf.MoveTowards(source.volume, targetVolume, fadeSpeed * Time.unscaledDeltaTime);
        source.pitch = Mathf.Lerp(minPitch, maxPitch, speedT);

        if (source.volume > 0.001f && !source.isPlaying)
            source.Play();
        else if (source.volume <= 0.001f && source.isPlaying)
            source.Stop();
    }
}