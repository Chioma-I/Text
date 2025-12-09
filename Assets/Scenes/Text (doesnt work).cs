using UnityEngine;
public class PoemTrigger : MonoBehaviour
{
    //public GameObject poemObject; // Assign in Inspector
    //public float displayDuration = 10f;
    //private bool triggered = false;

    //private void OnTriggerEnter(Collider other)
    //{
    // Check if the player entered (tag your player as “Player”)
    //if (other.CompareTag("Player") && !triggered)
    //{
    //triggered = true;

    // null check so we don’t crash if nothing is assigned
    //if (poemObject != null)
    //{
    //poemObject.SetActive(true);
    //Invoke(nameof(HidePoem), displayDuration);
    //}
    //else
    //{
    //Debug.LogWarning("PoemTrigger: poemObject is not assigned!");
    //}
    //}
    //}

    //private void HidePoem()
    //{
    // null check again for safety
    //if (poemObject != null)
    //{
    //poemObject.SetActive(false);
    //}
    //}
    //private void OnTriggerEnter(Collider other)
    //{
    //Debug.Log("Hit by: " +other.name + ", tag: " +other.tag);
    //}

    public GameObject poemObject; // Assign in Inspector
    public float displayDuration = 10f;
    private bool triggered = false;

    private void OnTriggerEnter(Collider other)
    {
        // Check if the player entered (tag your player as “Player”)
        if (other.CompareTag("Player") && !triggered)
        {
            triggered = true;
            poemObject.SetActive(true);
            Invoke(nameof(HidePoem), displayDuration);
        }
    }

    private void HidePoem()
    {
        poemObject.SetActive(false);
    }

}