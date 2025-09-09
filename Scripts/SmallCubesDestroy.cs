using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SmallCubesDestroy : MonoBehaviour
{
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Mario"))
        {
            Destroy(gameObject);
        }
    }
}


