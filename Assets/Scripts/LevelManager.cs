using TMPro;
using UnityEngine;

public class LevelManager : MonoBehaviour
{

    private PlayerController player;
    private int seedCount;
    public TextMeshProUGUI seedText;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        player = FindObjectOfType<PlayerController>();
    }

    // Update is called once per frame
    void Update()
    {
        seedText.text = "Seeds:" + seedCount; 
    }

    public void AddSeeds(int SeedsToAdd)
    {
        seedCount = seedCount + SeedsToAdd;
        seedText.text = "Seeds: " + seedCount;
    }

}

