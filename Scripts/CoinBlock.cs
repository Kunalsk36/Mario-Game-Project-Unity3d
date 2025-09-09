using System.Collections;
using UnityEngine;

public class CoinBlock : MonoBehaviour
{
    public GameObject coinPrefab;
    public GameObject newCoinBlockPrefab;
    public int numberOfCoins = 1;
    public float coinSpawnDelay = 0.1f;
    private bool isActive = true;
    private int coinsLeft = 6;
    [SerializeField] private AudioSource coinCollectSoundEffect;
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
            if (coinsLeft > 0)
            {
                coinCollectSoundEffect.Play();
                StartCoroutine(SpawnCoins());
                coinsLeft--;

                // Increase the score when a new coin is spawned
                marioMovement.CollectCoin(1);
            }
            else
            {
                Instantiate(newCoinBlockPrefab, transform.position, transform.rotation);
                Destroy(gameObject);
            }
        }
    }

    IEnumerator SpawnCoins()
    {
        for (int i = 0; i < numberOfCoins; i++)
        {
            Vector3 spawnPosition = new Vector3(transform.position.x, transform.position.y, transform.position.z);
            GameObject newCoin = Instantiate(coinPrefab, spawnPosition, coinPrefab.transform.rotation);
            newCoin.GetComponent<Rigidbody>().AddForce(Vector3.up * 5.0f, ForceMode.Impulse);
            Destroy(newCoin, 0.7f);

            yield return new WaitForSeconds(coinSpawnDelay);
        }
    }
}
