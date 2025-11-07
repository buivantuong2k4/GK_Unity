using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class KillLineController : MonoBehaviour
{

    void OnTriggerEnter2D(Collider2D collision)
    {

        if (collision.gameObject.tag == "Enemy")
        {
            Destroy(collision.gameObject);
        }
        if (collision.gameObject.tag == "star")
        {
            Destroy(collision.gameObject);
        }
    }
}
