using UnityEngine;

public class MovingPlatform : MonoBehaviour
{

    public GameObject platform;
    public float speedPlatform;
    private Transform currentPoint;
    public Transform[] points;
    public int pointSelected;
    public bool move; 

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        currentPoint = points[pointSelected];
        move = true; 
    }

    // Update is called once per frame
    void Update()
    {
        if (move)
        {
            platform.transform.position = Vector3.MoveTowards(platform.transform.position, currentPoint.position, Time.deltaTime * speedPlatform);

            if (platform.transform.position == currentPoint.position)
            {
                pointSelected++;
                if (pointSelected == points.Length)
                {
                    pointSelected = 0;
                }
                currentPoint = points[pointSelected];
            }
        }
    }
}
