using UnityEngine;

public class Sawblade : MonoBehaviour
{
    public Transform[] points; // Drag Point A, B, and C here
    public float speed = 5f;

    private int currentIndex = 0;
    private bool movingForward = true;

    void Update()
    {
        if (points.Length < 2) return;

        // 1. Move towards the current target point
        Transform target = points[currentIndex];
        transform.position = Vector2.MoveTowards(transform.position, target.position, speed * Time.deltaTime);

        // 2. Check if we reached the target
        if (Vector2.Distance(transform.position, target.position) < 0.1f)
        {
            UpdateIndex();
        }

        // Bonus: Make the saw spin while moving
        transform.Rotate(0, 0, 500 * Time.deltaTime);
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            // Find the Player script and call TakeDamage
            collision.GetComponent<PlayerController>().TakeDamage();
        }
    }
    void UpdateIndex()
    {
        if (movingForward)
        {
            currentIndex++;
            // If we reached Point C (last index), start moving back
            if (currentIndex >= points.Length)
            {
                currentIndex = points.Length - 2; // Move to Point B
                movingForward = false;
            }
        }
        else
        {
            currentIndex--;
            // If we reached Point A (index 0), start moving forward again
            if (currentIndex < 0)
            {
                currentIndex = 1; // Move to Point B
                movingForward = true;
            }
        }
    }
}
