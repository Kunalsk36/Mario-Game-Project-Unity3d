using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using static Unity.IO.LowLevel.Unsafe.AsyncReadManagerMetrics;

public class MarioMovement : MonoBehaviour
{
    // For running
    public float speed = 5.0f;
    public float rotationSpeed = 1500.0f;
    private Quaternion targetRotation;

    // For jumping
    public float jumpForce = 10.0f;
    public float jumpCooldown = 0.5f;
    public float groundCheckDistance = 0.1f;
    public LayerMask groundLayers;
    private Rigidbody rb;
    private float lastJumpTime;
    private bool isOnGround;
    private bool isJumped;
    [SerializeField] private AudioSource jumpSoundEffect;

    // Animator
    private Animator marioAnimator;
    private bool isDead = false;
    private bool hasWon = false;
    [SerializeField] private AudioSource WinSoundEffect;
    [SerializeField] private AudioSource DeadSoundEffect;


    // For Coins and Score
    public Text coinsText;
    private int coins;
    public Text scoreText;
    public int score;
    [SerializeField] private AudioSource collectCoinsSoundEffect;

    // for flag
    public GameObject flag;
    public float descentSpeed = 2f;

    // Reference to the final score panel
    public GameObject finalScorePanel;
    public float delayTime = 5.0f;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        marioAnimator = GetComponent<Animator>();
        targetRotation = transform.rotation;
        marioAnimator.SetBool("Idle", true);
        coins = 0;
        score = 0;
        setScoreText();
        setCountText();

        // Ensure the final score panel is hidden at the start
        finalScorePanel.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        if (!hasWon && !isDead) // if player not won and also it is not dead then run following code
        { 
            // For running 
            float horizontal = Input.GetAxis("Horizontal");
            transform.position += new Vector3(horizontal, 0, 0) * speed * Time.deltaTime;

            if(horizontal < 0)
            {
                targetRotation = Quaternion.Euler(0, 270, 0);
            }
            else if(horizontal > 0)
            {
                targetRotation = Quaternion.Euler(0, 90, 0);
            }

            if(horizontal != 0)
            {
                marioAnimator.SetBool("Run", true);
                marioAnimator.SetBool("Idle", false);
            }
            else if (isOnGround)
            {
                marioAnimator.SetBool("Idle", true);
                marioAnimator.SetBool("Run", false);
                marioAnimator.SetBool("Jump", false);
            }

            if (isJumped && !isOnGround)
            {
                marioAnimator.SetBool("Jump", true);
            }
            else
            {
                marioAnimator.SetBool("Jump", false);
            }

            transform.rotation = Quaternion.RotateTowards(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);

            // For jumping
            isOnGround = Physics.Raycast(transform.position, Vector3.down, groundCheckDistance, groundLayers);


            if (Input.GetButtonDown("Jump") && Time.time > lastJumpTime + jumpCooldown && isOnGround)
            {
                jumpSoundEffect.Play();
                rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
                lastJumpTime = Time.time;
                StartCoroutine(WaitForJump());
            }

            IEnumerator WaitForJump()
            {
                isJumped = true;
                yield return new WaitForSeconds(1.85f);
                isJumped = false;
            }
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Goomba") || collision.gameObject.CompareTag("Koopa"))
        {
            if (!isDead)
            {
                if (collision.contacts[0].normal.y > 0.5f) // Collision from the top
                {
                    // Mario jumped on the enemys
                    Destroy(collision.gameObject);
                    IncreaseScore(100);
                    setScoreText();
                }
                else
                {
                    // Mario collided from the side
                    Die();
                }
            }
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("DeathMario"))
        {
            Die();
        }
        else if (other.CompareTag("Flag") && !hasWon)
        {
            if (isOnGround)
            {
                Win();
            }
        }

        // Update Coins and Score text : 
        if (other.gameObject.CompareTag("coins"))
        {
            collectCoinsSoundEffect.Play();
            other.gameObject.SetActive(false);
            coins = coins + 1;
            setCountText();
        }
    }

    private void Die()
    {
        if (!isDead)
        {
            isDead = true;
            DeadSoundEffect.Play();
            marioAnimator.SetTrigger("Die");

            PlayerPrefs.SetInt("Score", score);
            PlayerPrefs.SetInt("Coins", coins);
            PlayerPrefs.Save();

            // Show the final score panel
            finalScorePanel.SetActive(true);

            // Invoke the ChangeScene method after a delay of 5 seconds
            Invoke("LostChangeScene", 7f);
        }
    }

    void LostChangeScene()
    {
        // Change to the game over scene
        SceneManager.LoadScene("GameOverScene");
    }
    void WinChangeScene()
    {
        // Change to the game over scene
        SceneManager.LoadScene("WinGameScene");
    }

    private void Win()
    {
        Debug.Log("Mario has won!");
        hasWon = true;
        WinSoundEffect.Play();
        StartCoroutine(MoveFlagDown());
        marioAnimator.SetTrigger("Win");
        PlayerPrefs.SetInt("Score", score);
        PlayerPrefs.SetInt("Coins", coins);
        PlayerPrefs.Save();

        StartCoroutine(DelayedAction());

        // Invoke the ChangeScene method after a delay of 10 seconds
        Invoke("WinChangeScene", 10f);
    }

    // Move the flag downward
    private IEnumerator MoveFlagDown()
    {
        while (flag.transform.position.y > 1.36f)  // Adjust the destination Y position as needed
        {
            flag.transform.Translate(Vector3.down * descentSpeed * Time.deltaTime);
            yield return null;
        }

        
    }

    void setCountText()
    {
        coinsText.text = "Coins : " + coins.ToString();
    }

    public void CollectCoin(int value)
    {
        coins += value;
        setCountText();
    }

    public void IncreaseScore(int amount)
    {
        score += amount;
    }
    
    public void setScoreText()
    {
        scoreText.text = "Score : " + score.ToString();
    }

    IEnumerator DelayedAction()
    {
        // Wait for the specified delay time
        yield return new WaitForSeconds(delayTime);

        // Show the final score panel
        finalScorePanel.SetActive(true);
    }
}
