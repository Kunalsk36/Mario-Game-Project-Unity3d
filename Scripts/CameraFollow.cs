using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform target; // Reference to the player's transform
    public float smoothSpeed = 0.125f; // Speed of camera movement

    void LateUpdate()
    {
        if (target != null)
        {
            // Calculate the target position with no vertical movement
            Vector3 targetPosition = new Vector3(target.position.x, transform.position.y, transform.position.z);

            // Smoothly move the camera towards the target position
            transform.position = Vector3.Lerp(transform.position, targetPosition, smoothSpeed);
        }
    }
}
