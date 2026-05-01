using UnityEngine;

public class TrapDamage : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        // Check if the player stepped into the spikes
        if (other.CompareTag("Player"))
        {
            PlayerHealth health = other.GetComponent<PlayerHealth>();

            if (health != null)
            {
                // Deal 1 damage
                health.TakeDamage(1);

                // Force the player to jump back/up when hit
                ApplyTrapKnockback(other.gameObject);
            }
        }
    }

    void ApplyTrapKnockback(GameObject player)
    {
        Rigidbody2D rb = player.GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            // Reset velocity and pop the player upwards
            rb.linearVelocity = Vector2.zero;
            rb.AddForce(Vector2.up * 8f, ForceMode2D.Impulse);
        }
    }
}
