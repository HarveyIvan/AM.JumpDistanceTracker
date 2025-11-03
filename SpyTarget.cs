using UnityEngine;
using UnityEngine.SceneManagement; // <-- needed to load new scenes

public class SpyTarget : MonoBehaviour
{
    public Transform player;            // Player reference
    public float caughtDistance = 2.0f; // How close player must be to "catch" the spy
    private bool isCaught = false;

    void Update()
    {
        if (isCaught || player == null) return;

        // Check how close the player is to the spy
        float distance = Vector3.Distance(transform.position, player.position);

        // When the player gets close enough, catch the spy
        if (distance <= caughtDistance)
        {
            CatchSpy();
        }
    }

    void CatchSpy()
    {
        if (isCaught) return;
        isCaught = true;

        Debug.Log("Player caught the Spy!");

        // Optional: Stop the spy's movement if it has a Rigidbody
        var spyRb = GetComponent<Rigidbody>();
        if (spyRb != null)
        {
            spyRb.velocity = Vector3.zero;
            spyRb.isKinematic = true;
        }

        // Load the new scene called "New Scene"
        SceneManager.LoadScene("New Scene");
    }
}
