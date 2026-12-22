using UnityEngine;

public abstract class EnemyBase : MonoBehaviour
{
    public float moveSpeed = 2f;
    public float maxHealth = 30f;
    public float contactDamage = 10f;

    // how far away enemies push each other, and how hard
    public float separationRadius = 1.5f;
    public float separationStrength = 6f;

    // flashes white when hit, and bursts into bits when killed
    public Material flashMaterial;
    public GameObject deathEffect;

    protected float currentHealth;
    protected Transform player;
    protected Rigidbody2D rb;

    private SpriteRenderer sprite;
    private Material normalMaterial;
    private float flashTimer;

    protected virtual void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        sprite = GetComponent<SpriteRenderer>();
        normalMaterial = sprite.sharedMaterial;
        currentHealth = maxHealth;
    }

    protected virtual void Start()
    {
        GameObject target = GameObject.FindWithTag("Player");
        if (target != null)
        {
            player = target.transform;
        }
    }

    void Update()
    {
        // go back to the normal colour after the hit flash
        if (flashTimer > 0)
        {
            flashTimer -= Time.deltaTime;
            if (flashTimer <= 0)
            {
                sprite.sharedMaterial = normalMaterial;
            }
        }
    }

    void FixedUpdate()
    {
        if (player == null)
        {
            rb.linearVelocity = Vector2.zero;
            return;
        }

        UpdateAI();
        PushAwayFromOtherEnemies();
    }

    // each enemy type can change this to move in its own way
    protected virtual void UpdateAI()
    {
        MoveTowardsPlayer();
    }

    protected void MoveTowardsPlayer()
    {
        Vector2 direction = (player.position - transform.position).normalized;
        rb.linearVelocity = direction * moveSpeed;
    }

    // stops enemies from all clumping together
    void PushAwayFromOtherEnemies()
    {
        Vector2 push = Vector2.zero;
        Collider2D[] nearby = Physics2D.OverlapCircleAll(rb.position, separationRadius);

        foreach (Collider2D other in nearby)
        {
            // skip myself and anything that isn't an enemy
            if (other.attachedRigidbody == rb) continue;
            if (other.GetComponent<EnemyBase>() == null) continue;

            // closer enemies push harder
            Vector2 away = rb.position - other.attachedRigidbody.position;
            push += away.normalized * Mathf.Clamp01(1f - away.magnitude / separationRadius);
        }

        // pushing can change an enemy's direction but never makes it faster
        float maxSpeed = Mathf.Max(moveSpeed, rb.linearVelocity.magnitude);
        rb.linearVelocity = Vector2.ClampMagnitude(rb.linearVelocity + push * separationStrength, maxSpeed);
    }

    public void TakeDamage(float damage)
    {
        if (currentHealth <= 0 || damage <= 0) return;

        currentHealth = Mathf.Max(0, currentHealth - damage);

        if (flashMaterial != null)
        {
            sprite.sharedMaterial = flashMaterial;
            flashTimer = 0.06f;
        }

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    // true once the enemy has no health left (it gets removed at the end of the frame)
    public bool IsDead()
    {
        return currentHealth <= 0;
    }

    void Die()
    {
        if (GameManager.instance != null)
        {
            GameManager.instance.kills++;
        }
        if (deathEffect != null)
        {
            Instantiate(deathEffect, transform.position, Quaternion.identity);
        }
        Destroy(gameObject);
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        DamagePlayer(collision);
    }

    void OnCollisionStay2D(Collision2D collision)
    {
        DamagePlayer(collision);
    }

    void DamagePlayer(Collision2D collision)
    {
        PlayerHealth health = collision.gameObject.GetComponent<PlayerHealth>();
        if (health != null)
        {
            health.TakeDamage(contactDamage);
        }
    }
}
