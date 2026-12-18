using UnityEngine;
using UnityEngine.SceneManagement;

public class Target : MonoBehaviour
{

    public int levelToLoad;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.GetComponent<Collider2D>().CompareTag("Player"))
        {
            SceneManager.LoadScene(levelToLoad);
        }
    }
}
