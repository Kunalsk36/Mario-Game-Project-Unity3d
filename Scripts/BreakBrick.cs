using System.Collections;
using UnityEngine;

public class BreakBrick : MonoBehaviour
{
    public GameObject smallCube;
    public int numberOfCubes = 10;
    [SerializeField] private AudioSource breakBrickSoundEffect;

    // Reference to the MarioMovement script
    private MarioMovement marioMovement;

    void Start()
    {
        // Get a reference to the MarioMovement script
        marioMovement = FindObjectOfType<MarioMovement>();
    }

    private void OnCollisionEnter(Collision collision)
    {
        // Check if the collision occurs on the bottom part of the BreakBrick object
        ContactPoint contact = collision.contacts[0];
        if (Vector3.Dot(contact.normal, Vector3.up) > 0.5f)
        {
            if (collision.gameObject.CompareTag("Mario"))
            {
                Break();
            }
        }
    }

    private void Break()
    {
        // Update the score by 100 when the brick is broken
        marioMovement.IncreaseScore(100);

        // Play the sound effect
        breakBrickSoundEffect.Play();

        // Update the score text in the MarioMovement script
        marioMovement.setScoreText();

        for (int i = 0; i < numberOfCubes; i++)
        {
            Vector3 spawnPosition = transform.position + Random.insideUnitSphere;
            GameObject cube = Instantiate(smallCube, spawnPosition, Quaternion.identity);
            cube.GetComponent<Rigidbody>().AddExplosionForce(100.0f, transform.position, 10.0f);
            Destroy(cube, 1f);
        }

        Destroy(gameObject);
    }
}
