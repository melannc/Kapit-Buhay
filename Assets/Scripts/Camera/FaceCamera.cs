using UnityEngine;

public class FaceCamera : MonoBehaviour
{
    public Camera cam;

    void Update()
    {
        transform.LookAt(transform.position + cam.transform.rotation * Vector3.forward,
                         cam.transform.rotation * Vector3.up);
    }
}