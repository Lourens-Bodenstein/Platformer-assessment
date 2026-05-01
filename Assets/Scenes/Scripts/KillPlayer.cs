using UnityEngine;
using UnityEngine.SceneManagement;

public class KillPlayer : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            // 1. Get the Animator from the player and trigger the "Die" animation
            Animator anim = collision.GetComponent<Animator>();
            if (anim != null)
            {
                anim.SetTrigger("Die"); // Make sure your trigger name matches exactly!
            }

            // 2. Disable the player's movement script so they stop moving immediately
            var movement = collision.GetComponent<MonoBehaviour>();
            if (movement != null) movement.enabled = false;

            // 3. Stop the player from falling through the floor or sliding
            Rigidbody2D rb = collision.GetComponent<Rigidbody2D>();
            if (rb != null) rb.linearVelocity = Vector2.zero;

            // 4. Wait for the animation to finish before reloading
            Invoke("ReloadScene", 1.0f); // Adjust this time to match your animation length
        }
    }

    void ReloadScene()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}