using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class KoopaScript : MonoBehaviour
{
    public float moveSpeed = 2.0f;
    public float patrolRadius = 4.0f;
    public Transform patrolCenter;
    public LayerMask groundLayers;
    private Vector3 patrolDestination;
    private bool isMovingRight = true;
    private bool isOnGround;
    void Start()
    {
        patrolDestination = GetPatrolDestination();
    }

    // Update is called once per frame
    void Update()
    {
        isOnGround = Physics.Raycast(transform.position, Vector3.down, 0.1f, groundLayers);
        float step = moveSpeed*Time.deltaTime;
        transform.position = Vector3.MoveTowards(transform.position, patrolDestination, step);

        // check if the koopa has reached the patrol destination
        if(Vector3.Distance(transform.position, patrolDestination) < 0.1f)
        {
            isMovingRight = !isMovingRight;
            patrolDestination = GetPatrolDestination();
        }

        // flips the koopa's sprite based on its movement direction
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
    private Vector3 GetPatrolDestination()
    {
        // chose a new patrol destination withing the patrol radius
        Vector3 destination = patrolCenter.position + new Vector3(patrolRadius * (isMovingRight ? 1 : -1), 0, 0);
        return destination;

    }
    //private void OnCollisionEnter(Collision collision)
    //{
      //  if (collision.gameObject.CompareTag("Mario"))
        //{
          //  Destroy(gameObject);
            //if(collision.gameObject.transform.position.y > transform.position.y + 0.5f)
            //{
              //  gameObject.SetActive(false);
            //}
            //else
            //{

//            }
 //       }
 //   }
}
