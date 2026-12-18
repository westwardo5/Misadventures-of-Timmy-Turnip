using UnityEngine;

using UnityEngine.Tilemaps;

public class TileDestroyer : MonoBehaviour
{
    public Tilemap targetTilemap;

    void OnTriggerStay2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Ground")) // tag your Tilemap object
        {
            Bounds triggerBounds = GetComponent<Collider2D>().bounds;

            Vector3Int minCell = targetTilemap.WorldToCell(triggerBounds.min);
            Vector3Int maxCell = targetTilemap.WorldToCell(triggerBounds.max);

            for (int x = minCell.x; x <= maxCell.x; x++)
            {
                for (int y = minCell.y; y <= maxCell.y; y++)
                {
                    Vector3Int cellPos = new Vector3Int(x, y, 0);
                    if (targetTilemap.HasTile(cellPos))
                    {
                        targetTilemap.SetTile(cellPos, null);
                    }
                }
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.gameObject.CompareTag("MovingPlatform"))
        {
           
                Destroy(collision.gameObject);
            
        }
         if (collision.gameObject.CompareTag("PausePoint"))
        {
            Destroy(collision.gameObject);
        }
        if (collision.gameObject.CompareTag("UnpausePoint"))
        {
            Destroy(collision.gameObject);
        }
    }
}