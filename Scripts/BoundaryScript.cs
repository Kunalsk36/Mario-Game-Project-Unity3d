using UnityEngine;

public class BoundaryScript : MonoBehaviour
{
    // This method is called when something enters the collider attached to this GameObject
    private void OnTriggerEnter(Collider other)
    {
        // Check if the object entering the collider is the player (you can tag your player GameObject)
        if (other.CompareTag("Mario"))
        {
            // Prevent the player from passing the boundary
            Debug.Log("Player reached the boundary. Stopping player movement.");
            // Add any additional actions or logic here, such as stopping player movement, displaying a message, etc.
        }
    }
}
