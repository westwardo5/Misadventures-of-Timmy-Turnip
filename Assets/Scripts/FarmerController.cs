using UnityEngine;

public class FarmerController : MonoBehaviour
{
    private PlayerController player;
    public float speedFactor;
    private Rigidbody2D myRigidBody;
    private Animator myAnimator;
    public float moveSpeed;
    public bool playerIsRunning; 


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
       player = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerController>();
       speedFactor = player.speedFactor;
        myRigidBody = GetComponent<Rigidbody2D>();
        myAnimator = GetComponent<Animator>();
        moveSpeed = player.moveSpeed;
    }

    // Update is called once per frame
    void Update()

    {
        playerIsRunning = player.isRunning;
        if (playerIsRunning)
        {
            myRigidBody.linearVelocity = new Vector2(moveSpeed * speedFactor, myRigidBody.linearVelocity.y);
        }
    }
}
