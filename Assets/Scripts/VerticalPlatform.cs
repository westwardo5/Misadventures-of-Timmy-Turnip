using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class VerticalPlatform : MonoBehaviour
{
    private PlatformEffector2D effector;
    public float waitTime;
    private bool playerIsColliding = false; // Added to track if the player is colliding.

    void Start()
    {
        effector = GetComponent<PlatformEffector2D>();
    }

    void Update()
    {
        // If player is colliding with the platform.
        if (playerIsColliding)
        {
            if (Input.GetKeyUp(KeyCode.DownArrow))
            {
                waitTime = 0.5f;
            }

            if (Input.GetKey(KeyCode.DownArrow))
            {
                if (waitTime <= 0)
                {
                    effector.rotationalOffset = 180f;
                    waitTime = 0.5f;
                }
                else
                {
                    waitTime -= Time.deltaTime;
                }
            }
        }

        // If you jump, reset the rotation of effector.
        if (Input.GetKey(KeyCode.Space))
        {
            effector.rotationalOffset = 0;
        }
    }

    // Detect when the player collides with the platform.
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player")) 
        {
            playerIsColliding = true;
        }
    }

    // Detect when the player leaves the platform.
    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player")) 
        {
            playerIsColliding = false;
        }
    }
}
