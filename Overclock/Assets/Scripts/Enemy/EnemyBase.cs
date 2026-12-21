using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public abstract class EnemyBase : MonoBehaviour
{
    [Header("Enemy Stats")]
    public float moveSpeed = 2f;
    public float maxHealth = 30f;
    public float contactDamage = 10f;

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
    }

    // Override this to give an enemy its own behaviour (Runner, Shooter, ...)
    protected virtual void UpdateAI() => MoveTowardsPlayer();

    protected void MoveTowardsPlayer()
    {
        Vector2 direction = (player.position - transform.position).normalized;
        rb.linearVelocity = direction * moveSpeed;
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
