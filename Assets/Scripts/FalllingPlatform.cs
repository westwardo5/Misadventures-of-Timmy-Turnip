using System.Collections;
using UnityEngine;

public class FalllingPlatform : MonoBehaviour
{
    private Rigidbody2D myRigidbody;
    public float fallDelay;
    private BoxCollider2D myBoxCollider;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        myRigidbody = GetComponent<Rigidbody2D>();
         myBoxCollider = GetComponent<BoxCollider2D>();
    }

    // Update is called once per frame
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if(collision.collider.CompareTag("Player"))
        {
            StartCoroutine(Fall()); 
        }
    }

    IEnumerator Fall()
    {
        yield return new WaitForSeconds(fallDelay); 
        myRigidbody.bodyType = RigidbodyType2D.Dynamic;
        myBoxCollider.isTrigger = true; 
        
    }
}
