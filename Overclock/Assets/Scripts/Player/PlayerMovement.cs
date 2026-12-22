using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public float moveSpeed = 8f;
    public float acceleration = 120f;
    public float dashSpeed = 24f;
    public float dashDuration = 0.15f;
    public float dashCooldown = 0.45f;

    private Rigidbody2D rb;
    private Overclock overclock;
    private Vector2 moveInput;
    private Vector2 dashDirection;
    private float dashTimer;
    private float cooldownTimer;
    private float dashPressedTimer;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        overclock = GetComponent<Overclock>();
    }

    void Update()
    {
        moveInput = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical")).normalized;

        if (Input.GetKeyDown(KeyCode.LeftShift)) dashPressedTimer = 0.15f;
    }

    void FixedUpdate()
    {
        if (dashPressedTimer > 0 && cooldownTimer <= 0 && moveInput != Vector2.zero)
        {
            dashDirection = moveInput;
            dashTimer = dashDuration;
            cooldownTimer = dashDuration + dashCooldown;
            dashPressedTimer = 0;
            GetComponent<PlayerHealth>().GrantInvulnerability(dashDuration);
        }

        if (IsDashing())
        {
            rb.linearVelocity = dashDirection * dashSpeed;
        }
        else
        {
            float speed = moveSpeed;
            if (overclock.IsActive()) speed = moveSpeed * overclock.speedBoost;

            Vector2 velocity = Vector2.ClampMagnitude(rb.linearVelocity, speed);
            rb.linearVelocity = Vector2.MoveTowards(velocity, moveInput * speed, acceleration * Time.fixedDeltaTime);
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
