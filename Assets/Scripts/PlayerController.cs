using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerController : MonoBehaviour
{
    public float moveSpeed;
    private Rigidbody2D myRigidBody;
    public float jumpSpeed;

    private Animator myAnimator;

    public Transform groundCheck;
    public float groundCheckRadius;
    public LayerMask whatIsGround;
    public bool isGrounded;
    public bool isJumping;
    public bool isRunning;
    public float speedFactor;

    public int curHealth;
    public int maxHealth = 5;

    public float knockBack; //power
    public float knockBackLength; //how long we going to get pushed back
    public float knockBackCount;
    public bool knockFromRight;//direction where we going to get pushed

    private LevelManager theLevelManager;

    //Coin
    public int coinValue;

    //Sound

    public AudioClip JumpSound;
    public AudioClip CoinSound;
    public AudioClip HurtSound; 
    private AudioSource source;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        myRigidBody = GetComponent<Rigidbody2D>();
        theLevelManager = FindObjectOfType<LevelManager>();
        myAnimator = GetComponent<Animator>();
        source = GetComponent<AudioSource>();
        curHealth = maxHealth;
        if (SceneManager.GetActiveScene().buildIndex == 1)
        {
            isRunning = true;

        }
        else
        {
            isRunning = false;
        }
    }

    void Update()
    {
        //Jumping 
        Vector2 checkPos = groundCheck != null ? (Vector2)groundCheck.position : Vector2.zero;
        isGrounded = Physics2D.OverlapCircle(checkPos, groundCheckRadius, whatIsGround);

        if (Input.GetButtonDown("Jump"))
        {
            if (isGrounded)
            {
                // Use velocity (correct Rigidbody2D property) to set jump
                myRigidBody.linearVelocity = new Vector2(myRigidBody.linearVelocity.x, jumpSpeed);
                source.PlayOneShot(JumpSound, 1F);
                isJumping = true;
            }
            else if (isJumping)
            {
                myRigidBody.linearVelocity = new Vector2(myRigidBody.linearVelocity.x, jumpSpeed);
                source.PlayOneShot(JumpSound, 1F);
                isJumping = false;
            }
        }

    }
    // Update is called once per frame
    void FixedUpdate()
    {
        Vector2 checkPos = groundCheck != null ? (Vector2)groundCheck.position : Vector2.zero;
        isGrounded = Physics2D.OverlapCircle(checkPos, groundCheckRadius, whatIsGround);
        myAnimator.SetFloat("Speed", Mathf.Abs(myRigidBody.linearVelocity.x));
        myAnimator.SetBool("Grounded", isGrounded);
        if (knockBackCount <= 0)
        {
            if (isRunning)
            {
                //myRigidBody.linearVelocity = new Vector2(moveSpeed * speedFactor, myRigidBody.linearVelocity.y);
                myAnimator.SetFloat("Speed", 1);

               transform.position += Vector3.right * moveSpeed * Time.deltaTime;
            }
            else
            {


                //Add running Powerup and maybe change the animation speed based on wether the character is running or walking
                //Player Moving Right 
                if (Input.GetAxisRaw("Horizontal") > 0f)
                {
                    myRigidBody.linearVelocity = new Vector2(moveSpeed, myRigidBody.linearVelocity.y);
                    transform.localScale = new Vector2(0.1f, 0.1f);

                }
                //PLayer moving left
                else if (Input.GetAxisRaw("Horizontal") < 0f)

                {
                    myRigidBody.linearVelocity = new Vector2(-moveSpeed, myRigidBody.linearVelocity.y);
                    transform.localScale = new Vector2(-0.1f, 0.1f);
                }

                else
                {
                    myRigidBody.linearVelocity = new Vector2(0f, myRigidBody.linearVelocity.y);
                }

            }
        }
        else
        {
            if (knockFromRight)
            {
                myRigidBody.linearVelocity = new Vector2(-knockBack, knockBack);
            }
            if (!knockFromRight)
            {
                myRigidBody.linearVelocity = new Vector2(knockBack, knockBack);
            }
            knockBackCount -= Time.deltaTime;

        }

        if (Input.GetKeyDown(KeyCode.R))
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }

        if (curHealth > maxHealth)
        {
            curHealth = maxHealth;

        }
        if (curHealth <= 0)
        {
            Die();
        }
    }
    


    

    void Die()
    {

        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        curHealth = maxHealth;
    }


    //Player Damage

    public void Damage(int dmg)
    {
        curHealth -= dmg;
        gameObject.GetComponent<Animation>().Play("HurtAnimation");
        source.PlayOneShot(HurtSound, 1F);
        Debug.Log(curHealth);
    }




    //  Parent player to moving platform

    void OnCollisionEnter2D(Collision2D other)
    {
        if (other.transform.tag == "MovingPlatform")
        { 
        transform.parent = other.transform;
            isRunning = false; 
        }

        else if(other.transform.tag == "KillPlane")
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);

        }
    }


    void OnCollisionExit2D(Collision2D other)
    {
        if (other.transform.tag == "MovingPlatform")
        {
            transform.parent = null;
            isRunning = true;
        }
            
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.tag == "KillPlane")
        {

            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);

        }
        else if (other.tag == "Coin")
        {
            theLevelManager.AddSeeds(coinValue);
            source.PlayOneShot(CoinSound, 1F);
            Destroy(other.gameObject);
        }
        else if( other.tag == "PausePoint")
        {
            isRunning = false; 
        }

        else if (other.tag == "UnpausePoint")
        {
            isRunning = true; 
        }
        else if (other.tag == "Farmer")
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }

}

