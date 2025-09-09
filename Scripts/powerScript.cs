using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class powerScript : MonoBehaviour
{

    public GameObject mashroomPower;
    public GameObject newMashroomPowerPrefab;
    public int numberOfPowerM = 1;
    public float powerSpawnDelay = 0.5f;
    private bool isActive = true;
    private int powerLeft = 1;
    public float fallDelay = 10.0f;

    // Reference to the MarioMovement script
    private MarioMovement marioMovement;

    void Start()
    {
        // Get a reference to the MarioMovement script
        marioMovement = FindObjectOfType<MarioMovement>();
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Mario") && isActive)
        {
            if (powerLeft > 0)
            {
                StartCoroutine(SpawnCoins());
                powerLeft--;
            }
            else
            {
                Instantiate(newMashroomPowerPrefab, transform.position, transform.rotation);
                Destroy(gameObject);
            }
        }
    }

    IEnumerator SpawnCoins()
    {
        for (int i = 0; i < numberOfPowerM; i++)
        {
            Vector3 spawnPosition = new Vector3(transform.position.x, transform.position.y, transform.position.z);
            GameObject newCoin = Instantiate(mashroomPower, spawnPosition, mashroomPower.transform.rotation);
            yield return new WaitForSeconds(fallDelay);
            newCoin.GetComponent<Rigidbody>().AddForce(Vector3.up * 10.0f, ForceMode.Impulse);
            yield return new WaitForSeconds(powerSpawnDelay);
        }
    }
}