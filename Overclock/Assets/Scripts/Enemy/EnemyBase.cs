using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public abstract class EnemyBase : MonoBehaviour
{
    [Header("Enemy Stats")]
    public float moveSpeed = 2f;
    public float maxHealth = 30f;
    public float contactDamage = 10f;

    [Header("Separation")]
    public float separationRadius = 1.5f;
    public float separationStrength = 6f;

    private static readonly List<Collider2D> nearby = new List<Collider2D>();

    protected float currentHealth;
    protected Transform player;
    protected Rigidbody2D rb;

    protected virtual void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        currentHealth = maxHealth;
    }

    protected virtual void Start()
    {
        GameObject target = GameObject.FindWithTag("Player");
        if (target != null) player = target.transform;
    }

    protected void FixedUpdate()
    {
        if (player == null)
        {
            rb.linearVelocity = Vector2.zero;
            return;
        }

        UpdateAI();
        ApplySeparation();
    }

    // Override this to give an enemy its own behaviour (Runner, Shooter, ...)
    protected virtual void UpdateAI() => MoveTowardsPlayer();

    protected void MoveTowardsPlayer()
    {
        Vector2 direction = (player.position - transform.position).normalized;
        rb.linearVelocity = direction * moveSpeed;
    }

    // Steers away from nearby enemies so a swarm spreads out instead of clumping
    private void ApplySeparation()
    {
        Vector2 push = Vector2.zero;
        ContactFilter2D solidOnly = new ContactFilter2D { useTriggers = false };
        Physics2D.OverlapCircle(rb.position, separationRadius, solidOnly, nearby);

        foreach (Collider2D other in nearby)
        {
            if (other.attachedRigidbody == rb || !other.TryGetComponent(out EnemyBase _)) continue;

            // Closer neighbours push harder
            Vector2 away = rb.position - other.attachedRigidbody.position;
            push += away.normalized * Mathf.Clamp01(1f - away.magnitude / separationRadius);
        }

        // Separation changes direction but never makes an enemy faster
        float maxSpeed = Mathf.Max(moveSpeed, rb.linearVelocity.magnitude);
        rb.linearVelocity = Vector2.ClampMagnitude(
            rb.linearVelocity + push * separationStrength, maxSpeed);
    }

    public void TakeDamage(float damage)
    {
        if (currentHealth <= 0 || damage <= 0) return;

        currentHealth = Mathf.Max(0, currentHealth - damage);
        if (currentHealth <= 0) Die();
    }

    protected virtual void Die() => Destroy(gameObject);

    protected void OnCollisionEnter2D(Collision2D collision) => DamagePlayer(collision);
    protected void OnCollisionStay2D(Collision2D collision) => DamagePlayer(collision);

    private void DamagePlayer(Collision2D collision)
    {
        PlayerHealth health = collision.gameObject.GetComponentInParent<PlayerHealth>();
        if (health != null) health.TakeDamage(contactDamage);
    }
}
