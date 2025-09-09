using UnityEngine;

public class DeathBlackHole : MonoBehaviour
{
    public GameObject player; // Reference to the player GameObject
    public float delayBeforeDeath = 1.5f; // Optional delay before the player dies

    private void OnCollisionEnter(Collision collision)
    {
        // Check if the collision occurs on the bottom part of the BreakBrick object
        ContactPoint contact = collision.contacts[0];
        if (Vector3.Dot(contact.normal, Vector3.up) > 0.5f)
        {
            if (collision.gameObject.CompareTag("Mario"))
            {
                PlayerDeath();
            }
        }
    }

    private void PlayerDeath()
    {

        // Optionally, trigger a death animation or other actions
        // For example, you might play a death animation and then destroy the player GameObject after a delay
        player.GetComponent<Animator>().SetTrigger("Die");
        Invoke("DestroyPlayer", delayBeforeDeath);

        // Move the player inside the cube
        Vector3 newPosition = transform.position;
        newPosition.y += player.GetComponent<Collider>().bounds.extents.y;
        player.transform.position = newPosition;
    }

    private void DestroyPlayer()
    {
        // Destroy the player GameObject
        Destroy(player);
    }
}

