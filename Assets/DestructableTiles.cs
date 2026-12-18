using UnityEngine;
using UnityEngine.Tilemaps;

public class DestructableTiles : MonoBehaviour
{
    Tilemap myTilemap;

    private PlayerController player;
    public float speedFactor;
    private Rigidbody2D myRigidBody;
    private Animator myAnimator;
    public float moveSpeed;
      

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
        player = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerController>();
        speedFactor = player.speedFactor * (float) 0.1;
        myRigidBody = GetComponent<Rigidbody2D>();
        myAnimator = GetComponent<Animator>();
        moveSpeed = player.moveSpeed; 

    }

    void FixedUpdate()
    {
        myRigidBody.linearVelocity = new Vector2(-moveSpeed* speedFactor, 0);
}

    // Update is called once per frame
    /* void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Farmer"))
        {
            // Get Farmer’s collider bounds
            Bounds farmerBounds = collision.collider.bounds;

            // Convert bounds to tilemap cells
            Vector3Int minCell = myTilemap.WorldToCell(farmerBounds.min);
            Vector3Int maxCell = myTilemap.WorldToCell(farmerBounds.max);

            // Loop through all cells inside Farmer’s bounds
            for (int x = minCell.x; x <= maxCell.x; x++)
            {
                for (int y = minCell.y; y <= maxCell.y; y++)
                {
                    Vector3Int cellPos = new Vector3Int(x, y, 0);
                    if (myTilemap.HasTile(cellPos))
                    {
                        myTilemap.SetTile(cellPos, null);
                    }
                }
            }

        }
    }
    */
}
