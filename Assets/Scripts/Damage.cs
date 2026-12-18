using Unity.Cinemachine;
using UnityEngine;

public class Damage : MonoBehaviour
{
    private PlayerController player; 
    public MovingPlatform movingPlatform;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerController>();
    }

    // Update is called once per frame
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            
            player.Damage(1);
            
            player.knockBackCount = player.knockBackLength; 

            if (collision.transform.position.x < transform.position.x)
            {
                player.knockFromRight = true;
            }
            else
            {
                player.knockFromRight = false;
            }
            if (this.tag == "Enemy")
            {
                movingPlatform.move = false; 
            }
            
        }
    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        movingPlatform.move = true;
    }
}
