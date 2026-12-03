using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [Header("References")]
    public Transform target; // The car's transform to follow

    [Header("Settings")]
    public float distance = 10f;       // Distance behind the car
    public float height = 5f;          // Height above the ground
    public float smoothTime = 0.3f;    // Smoothing factor for camera movement
    public float lookAheadDistance = 5f; // How far ahead of the car to look

    private Vector3 velocity = Vector3.zero;
    private Vector3 desiredPosition;
    private Vector3 currentLookAt;

    void LateUpdate()
    {
        if (target == null) return;

        // Calculate desired position behind and above the car
        Vector3 carForward = target.forward;
        desiredPosition = target.position - (carForward * distance) + (Vector3.up * height);

        // Smoothly move the camera to the desired position
        transform.position = Vector3.SmoothDamp(transform.position, desiredPosition, ref velocity, smoothTime);

        // Calculate where the camera should look (ahead of the car)
        Vector3 lookTarget = target.position + (carForward * lookAheadDistance);
        currentLookAt = Vector3.Lerp(currentLookAt, lookTarget, Time.deltaTime / smoothTime);
        transform.LookAt(currentLookAt);
    }
}
