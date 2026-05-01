using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

public class PlayerController : MonoBehaviour
{
    public Rigidbody2D rb;
    public Animator anim;
    public GameObject interactPrompt;
    public float speed;
    private bool isDead = false;

    [Header("Jumping")]
    public float jumpForce;
    public int maxJumps;
    public float jumpCutMultiplier = 0.5f;

    [Header("Grounding")]
    public float grounCheckRadius;
    public Transform groundCheck;
    public LayerMask groundLayer;

    private int jumpsRemaining;
    private int facingDirection = 1;
    private float horizontal;
    private MovingPlatform activePlatform;

    void Start()
    {
        jumpsRemaining = maxJumps;
    }
    // Update is called once per frame
    void Update()
    {
        // Stop all input/logic if dead
        if (isDead) return;

        // Capture Input
        horizontal = Input.GetAxisRaw("Horizontal");
        anim.SetFloat("horizontal", Mathf.Abs(horizontal));

        // Handle Flipping
        if (horizontal > .1f && facingDirection < 0 || horizontal < -.1f && facingDirection > 0)
        {
            Flip();
        }

        // Reset Jumps
        if (IsGrounded() && rb.linearVelocity.y <= 0.1f)
        {
            jumpsRemaining = maxJumps;
            anim.ResetTrigger("Jump");
            anim.ResetTrigger("DoubleJump");
        }

        // Jump Logic
        if (Input.GetButtonDown("Jump") && jumpsRemaining > 0)
        {
            if (jumpsRemaining == maxJumps)
            {
                anim.SetTrigger("Jump");
            }
            else
            {
                anim.SetTrigger("DoubleJump");
            }
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
            jumpsRemaining--;
        }
        if (Input.GetButtonUp("Jump") && rb.linearVelocity.y > 0)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, rb.linearVelocity.y * jumpCutMultiplier);
        }
        anim.SetBool("isGrounded", IsGrounded());

    }
    public void TakeDamage()
    {
        if (isDead) return;

        isDead = true;
        rb.linearVelocity = Vector2.zero; // Stop the player in place
        rb.simulated = false;            // Physics won't move them anymore

        anim.SetTrigger("Player_Die");  // Play the "Die" animation

        // Call the restart with a delay
        Invoke("RestartLevel", 1.5f);    // Adjust 1.5f to match your animation length
    }
    void RestartLevel()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    // Character Movement
    void FixedUpdate()
    {
        float platformX = (activePlatform != null) ? activePlatform.Velocity.x : 0f;

        rb.linearVelocity = new Vector2((horizontal * speed) + platformX, rb.linearVelocity.y);
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.TryGetComponent(out MovingPlatform platform))
        {
            activePlatform = platform;
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.TryGetComponent(out MovingPlatform platform))
        {
            activePlatform = null;
        }
    }
    bool IsGrounded()
    {
        return Physics2D.OverlapCircle(groundCheck.position, grounCheckRadius, groundLayer);
    }

    void Flip()
    {
        facingDirection *= -1;

        Vector3 scale = transform.localScale;
        scale.x *= -1;
        transform.localScale = scale;

        if (interactPrompt != null)
        {
            Vector3 promptScale = interactPrompt.transform.localScale;
            interactPrompt.transform.localScale = new Vector3(transform.localScale.x, promptScale.y, promptScale.z);
        }
    }


}
