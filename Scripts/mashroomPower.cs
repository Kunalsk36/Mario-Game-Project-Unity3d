using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class mashroomPower : MonoBehaviour
{
    // Reference to the MarioMovement script
    private MarioMovement marioMovement;
    public int i;
    public Vector3 newScale = new Vector3(25.0f, 25.0f, 25.0f);
    public Vector3 newScale2 = new Vector3(36.0f, 36.0f, 36.0f);
    public float delayTime = 3.0f;

    [SerializeField] private AudioSource powerUpSoundEffect;


    void Start()
    {
        // Get a reference to the MarioMovement script
        marioMovement = FindObjectOfType<MarioMovement>();
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Mario"))
        {
            
            while (i < 2){
                
                // Get the Transform component of the player GameObject
                Transform playerTransform = collision.gameObject.GetComponent<Transform>();
                
                // Increase the scale of the player by scaleFactor
                playerTransform.localScale = newScale;
                StartCoroutine(DelayedAction());
                Transform playerTransform2 = collision.gameObject.GetComponent<Transform>();

                // Increase the scale of the player by scaleFactor
                playerTransform2.localScale = newScale2;

                powerUpSoundEffect.Play();
                i++;

            }
            
            Destroy(gameObject);
        }
    }

    IEnumerator DelayedAction()
    {
        // Wait for the specified delay time
        yield return new WaitForSeconds(delayTime);
    }

}
