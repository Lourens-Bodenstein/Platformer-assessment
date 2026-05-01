using UnityEngine;

public partial class PlayerStomp : MonoBehaviour
{
    private Rigidbody2D rb;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }
    private void OnTriggerEnter2D(Collider2D other)
    {
        Debug.Log("Trigger detected with: " + other.gameObject.name);

        // Check if the object we hit is the enemy's head
        if (other.CompareTag("EnemyHead"))
        {
            if (rb.linearVelocity.y < 0 && transform.position.y > other.transform.position.y)
            {
                // Destroy the actual enemy object (the parent)
                Destroy(other.transform.parent.gameObject);

                // Add a small bounce so the player jumps up after the kill
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, 10f);
            }
        }
    }
}