using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 5f;

    [Header("Dash")]
    public float dashSpeed = 15f;
    public float dashDuration = 0.2f;
    public float dashCooldown = 1.5f;

    private Rigidbody2D rb;
    private Vector2 movement;
    private Vector2 dashDirection;

    private float dashTimer;
    private float cooldownTimer;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        movement.x = Input.GetAxisRaw("Horizontal");
        movement.y = Input.GetAxisRaw("Vertical");
        movement = movement.normalized;

        dashTimer -= Time.deltaTime;
        cooldownTimer -= Time.deltaTime;

        if (Input.GetKeyDown(KeyCode.LeftShift) &&
            cooldownTimer <= 0 &&
            dashTimer <= 0 &&
            movement != Vector2.zero)
        {
            dashDirection = movement;

            dashTimer = dashDuration;
            cooldownTimer = dashDuration + dashCooldown;
        }
    }

    void FixedUpdate()
    {
        if (dashTimer > 0)
        {
            rb.linearVelocity = dashDirection * dashSpeed;
        }
        else
        {
            rb.linearVelocity = movement * moveSpeed;
        }
    }
}