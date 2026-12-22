using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public float moveSpeed = 8f;
    public float acceleration = 120f; // bigger number = snappier starts and stops

    public float dashSpeed = 24f;
    public float dashDuration = 0.15f;
    public float dashCooldown = 0.45f;

    private Rigidbody2D rb;
    private PlayerHealth health;
    private Vector2 moveInput;
    private Vector2 dashDirection;

    private float dashTimer;
    private float cooldownTimer;
    private float dashPressedTimer;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        health = GetComponent<PlayerHealth>();
    }

    void Update()
    {
        moveInput.x = Input.GetAxisRaw("Horizontal");
        moveInput.y = Input.GetAxisRaw("Vertical");
        moveInput = moveInput.normalized;

        // remember the dash button for a moment, so pressing it a bit early still works
        if (Input.GetKeyDown(KeyCode.LeftShift))
        {
            dashPressedTimer = 0.15f;
        }
    }

    void FixedUpdate()
    {
        // start a dash
        if (dashPressedTimer > 0 && cooldownTimer <= 0 && moveInput != Vector2.zero)
        {
            dashDirection = moveInput;
            dashTimer = dashDuration;
            cooldownTimer = dashDuration + dashCooldown;
            dashPressedTimer = 0;
            health.GrantInvulnerability(dashDuration);
        }

        if (IsDashing())
        {
            rb.linearVelocity = dashDirection * dashSpeed;
        }
        else
        {
            // speed up or slow down a little each step, and never go faster than moveSpeed
            Vector2 velocity = Vector2.ClampMagnitude(rb.linearVelocity, moveSpeed);
            Vector2 targetVelocity = moveInput * moveSpeed;
            rb.linearVelocity = Vector2.MoveTowards(velocity, targetVelocity, acceleration * Time.fixedDeltaTime);
        }

        dashTimer -= Time.fixedDeltaTime;
        cooldownTimer -= Time.fixedDeltaTime;
        dashPressedTimer -= Time.fixedDeltaTime;
    }

    public bool IsDashing()
    {
        return dashTimer > 0;
    }
}
