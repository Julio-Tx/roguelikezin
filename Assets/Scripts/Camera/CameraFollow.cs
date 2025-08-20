using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [Header("Target Settings")]
    [SerializeField] private Transform target; // This will be our player
    [SerializeField] private Vector3 offset = new Vector3(0f, 0f, -10f); // Camera offset from player
    
    [Header("Follow Settings")]
    [SerializeField] private float smoothSpeed = 5f; // How smoothly the camera follows
    [SerializeField] private Vector2 minPosition; // Minimum position boundaries
    [SerializeField] private Vector2 maxPosition; // Maximum position boundaries
    [SerializeField] private bool useBoundaries = false; // Whether to use position boundaries

    private void LateUpdate()
    {
        if (target == null)
            return;

        // Calculate desired position
        Vector3 desiredPosition = target.position + offset;
        
        // Clamp to boundaries if enabled
        if (useBoundaries)
        {
            desiredPosition.x = Mathf.Clamp(desiredPosition.x, minPosition.x, maxPosition.x);
            desiredPosition.y = Mathf.Clamp(desiredPosition.y, minPosition.y, maxPosition.y);
        }

        // Smoothly move camera
        Vector3 smoothedPosition = Vector3.Lerp(transform.position, desiredPosition, smoothSpeed * Time.deltaTime);
        transform.position = smoothedPosition;
    }

    public void SetTarget(Transform newTarget)
    {
        target = newTarget;
    }
}