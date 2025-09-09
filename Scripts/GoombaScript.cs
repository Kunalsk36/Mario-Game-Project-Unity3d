using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GoombaScript : MonoBehaviour
{
    public float moveSpeed = 1.5f;
    public LayerMask groundLayers;
    private bool isMovingRight = true;
    private bool isOnGround;
    // Reference to the MarioMovement script
    private MarioMovement marioMovement;

    void Start()
    {
        // Get a reference to the MarioMovement script
        marioMovement = FindObjectOfType<MarioMovement>();
    }

    // Update is called once per frame
    void Update()
    {
        // check if the goomba is on the ground
        isOnGround = Physics.Raycast(transform.position, Vector3.down, 0.1f, groundLayers);

        // Move the Goomba left  or right
        float moveX = moveSpeed * (isMovingRight ? 1 : -1) * Time.deltaTime;
        transform.position += new Vector3(moveX, 0, 0);

        // Flip the goomba's sprite based on its movement direcction
        if(isMovingRight)
        {
            transform.localScale = new Vector3(0.2f, 0.2f, 0.2f);
            transform.rotation = Quaternion.Euler(0f, 90f, 0f);
        }
        else
        {
            transform.localScale = new Vector3(0.2f, 0.2f, 0.2f);
            transform.rotation = Quaternion.Euler(0f, 270f, 0f);
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Mario"))
        {
            if(collision.gameObject.transform.position.y > transform.position.y + 0.5f)
            {
                collision.gameObject.SetActive(false);
                DefeatGoomba();

            }
            else
            {

            }
        }
    }

    private void DefeatGoomba()
    {
        // Update the score by 100 when the Goomba is defeated
        marioMovement.IncreaseScore(100);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Edge"))
        {
            isMovingRight = !isMovingRight;
        }
    }
}
