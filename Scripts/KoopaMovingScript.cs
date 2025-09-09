using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class KoopaMovingScript : MonoBehaviour
{
    public float moveSpeed = 0.7f;
    public LayerMask groundLayers;
    private bool isMovingRight = true;
    private bool isOnGround;


    // Update is called once per frame
    void Update()
    {
        // check if the Koopa is on the ground
        isOnGround = Physics.Raycast(transform.position, Vector3.down, 0.1f, groundLayers);

        // Move the Koopa left  or right
        float moveX = moveSpeed * (isMovingRight ? 1 : -1) * Time.deltaTime;
        transform.position += new Vector3(moveX, 0, 0);

        // Flip the Koopa's sprite based on its movement direcction
        if (isMovingRight)
        {
            transform.localScale = new Vector3(0.09f, 0.09f, 0.09f);
            transform.rotation = Quaternion.Euler(-25f, 90f, 0f);
        }
        else
        {
            transform.localScale = new Vector3(0.09f, 0.09f, 0.09f);
            transform.rotation = Quaternion.Euler(-25f, 270f, 0f);
        }
    }

    /*private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Mario"))
        {
            if (collision.gameObject.transform.position.y > transform.position.y + 0.5f)
            {
                collision.gameObject.SetActive(false);
            }
            else
            {

            }
        }
    }*/

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Edge"))
        {
            isMovingRight = !isMovingRight;
        }
    }
}
