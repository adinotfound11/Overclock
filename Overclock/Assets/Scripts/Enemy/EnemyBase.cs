using UnityEngine;

// code that every enemy shares: walking to the player, spreading out, taking damage and dying
public abstract class EnemyBase : MonoBehaviour
{
    public float moveSpeed = 2f;
    public float maxHealth = 30f;
    public float contactDamage = 10f;
    public float separationRadius = 1.5f;
    public float separationStrength = 6f;
    public XPOrb xpOrb;
    public int xpValue = 1;
    public Material flashMaterial;
    public GameObject deathEffect;

    protected Transform player;
    protected Rigidbody2D rb;
    private float health;
    private SpriteRenderer sprite;
    private Material normalMaterial;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        sprite = GetComponent<SpriteRenderer>();
        normalMaterial = sprite.sharedMaterial;
        health = maxHealth;
    }

    protected virtual void Start()
    {
        GameObject target = GameObject.FindWithTag("Player");
        if (target != null) player = target.transform;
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

    // enemy types can change this to move their own way
    protected virtual void UpdateAI()
    {
        MoveTowardsPlayer();
    }

    protected void MoveTowardsPlayer()
    {
        rb.linearVelocity = (player.position - transform.position).normalized * moveSpeed;
    }

    // stops enemies from clumping together, closer ones push harder
    void PushAwayFromOtherEnemies()
    {
        Vector2 push = Vector2.zero;
        foreach (Collider2D other in Physics2D.OverlapCircleAll(rb.position, separationRadius))
        {
            if (other.attachedRigidbody == rb || other.GetComponent<EnemyBase>() == null) continue;
            Vector2 away = rb.position - other.attachedRigidbody.position;
            push += away.normalized * Mathf.Clamp01(1 - away.magnitude / separationRadius);
        }

        // pushing can turn an enemy but never makes it faster
        float maxSpeed = Mathf.Max(moveSpeed, rb.linearVelocity.magnitude);
        rb.linearVelocity = Vector2.ClampMagnitude(rb.linearVelocity + push * separationStrength, maxSpeed);
    }

    public void TakeDamage(float damage)
    {
        if (IsDead()) return;

        health -= damage;
        sprite.sharedMaterial = flashMaterial;
        Invoke("StopFlash", 0.06f);

        if (IsDead()) Die();
    }

    void StopFlash()
    {
        sprite.sharedMaterial = normalMaterial;
    }

    public bool IsDead()
    {
        return health <= 0;
    }

    void Die()
    {
        GameManager.instance.kills++;
        GameManager.instance.waveKills++;
        Instantiate(deathEffect, transform.position, Quaternion.identity);
        XPOrb orb = Instantiate(xpOrb, transform.position, Quaternion.identity);
        orb.value = xpValue;
        Destroy(gameObject);
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        OnCollisionStay2D(collision);
    }

    void OnCollisionStay2D(Collision2D collision)
    {
        PlayerHealth playerHealth = collision.gameObject.GetComponent<PlayerHealth>();
        if (playerHealth != null) playerHealth.TakeDamage(contactDamage);
    }
}
