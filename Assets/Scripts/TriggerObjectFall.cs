using UnityEngine;

public class TriggerObjectFall : MonoBehaviour
{
    public Transform objectToFall;  // the object that will fall when the player enters the trigger collider
    public float destroyTime = 10f; // the time (in seconds) after which the object should be destroyed

    private bool hasFallen = false;  // flag to keep track of whether the object has already fallen or not

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player") && !hasFallen)
        {
            hasFallen = true;

            Rigidbody2D rb = objectToFall.GetComponent<Rigidbody2D>();
            if (rb != null)
            {
                rb.gravityScale = 1f;
                rb.isKinematic = false;
            }

            Destroy(objectToFall.gameObject, destroyTime);
        }
    }
}
