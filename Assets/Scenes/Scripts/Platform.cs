using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class MovingPlatform : MonoBehaviour
{
    [Header("Movement Settings")]
    public Transform posA;
    public Transform posB;
    public float speed = 2.0f;

    private Rigidbody2D rb;
    private Vector2 targetPos;
    public Vector2 Velocity { get; private set; }
    private Vector2 lastPosition;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Kinematic; // Ensures it moves via script, not gravity
        targetPos = posB.position;
        lastPosition = rb.position;
    }

    void FixedUpdate()
    {
        // 1. Determine direction
        if (Vector2.Distance(rb.position, posA.position) < 0.1f) targetPos = posB.position;
        if (Vector2.Distance(rb.position, posB.position) < 0.1f) targetPos = posA.position;

        // 2. Calculate next position
        Vector2 newPos = Vector2.MoveTowards(rb.position, targetPos, speed * Time.fixedDeltaTime);

        // 3. Move via Physics (This allows it to "carry" the player)
        rb.MovePosition(newPos);

        // 4. Calculate actual velocity for the Player script to read
        Velocity = (newPos - lastPosition) / Time.fixedDeltaTime;
        lastPosition = newPos;
    }
}