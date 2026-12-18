using UnityEngine;
using System.Collections;

public class InteractiveObjectB : MonoBehaviour
{
    [SerializeField] private Canvas messageCanvas;
    private bool hasShownHint = false;

    void Start()
    {
        messageCanvas.enabled = false;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player") && !hasShownHint)
        {
            TurnOnMessage();
            hasShownHint = true;
        }
    }

    private void TurnOnMessage()
    {
        messageCanvas.enabled = true;
        // Optionally, hide it automatically after a short delay
        StartCoroutine(HideAfterDelay(3f)); // change 3f to however many seconds you want
    }

    private IEnumerator HideAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
        messageCanvas.enabled = false;
    }

    // OnTriggerExit2D removed — no longer needed, since hint shows only once
}
