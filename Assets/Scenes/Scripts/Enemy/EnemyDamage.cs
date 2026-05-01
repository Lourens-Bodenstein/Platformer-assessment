using UnityEngine;

public class EnemyDamage : MonoBehaviour
{
    private void OnCollisionEnter2D(Collision2D collision)
    {
        // Check if we hit the Player
        if (collision.gameObject.CompareTag("Player"))
        {
            // Try to get the Health script from the player
            PlayerHealth health = collision.gameObject.GetComponent<PlayerHealth>();

            if (health != null)
            {
                health.TakeDamage(1);

                // Knock the player back so they don't lose all hearts instantly
                ApplyKnockback(collision.gameObject);
            }
        }
    }

    void ApplyKnockback(GameObject player)
    {
        Rigidbody2D rb = player.GetComponent<Rigidbody2D>();
        Vector2 dir = (player.transform.position - transform.position).normalized;
        rb.AddForce(dir * 5f, ForceMode2D.Impulse);
    }
}