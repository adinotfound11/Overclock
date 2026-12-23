using UnityEngine;

public class EnemyBase : MonoBehaviour
{
    public float moveSpeed = 2f;
    public float maxHealth = 30f;
    public float contactDamage = 10f;
    public XPOrb xpOrb;
    public int xpValue = 1;
    public XPOrb healthOrb;
    public int healthOrbChance = 5;

    protected Transform player;
    protected Rigidbody2D rb;
    private float health;
    private SpriteRenderer sprite;
    private Color normalColor;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        sprite = GetComponent<SpriteRenderer>();
        normalColor = sprite.color;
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
    }

    protected virtual void UpdateAI()
    {
        MoveTowardsPlayer();
    }

    protected void MoveTowardsPlayer()
    {
        rb.linearVelocity = (player.position - transform.position).normalized * moveSpeed;
    }

    public void ScaleHealth(float multiplier)
    {
        maxHealth = maxHealth * multiplier;
        health = maxHealth;
    }

    public float HealthPercent()
    {
        return health / maxHealth;
    }

    public void TakeDamage(float damage)
    {
        if (IsDead()) return;

        health -= damage;
        sprite.color = Color.white;
        Invoke("StopFlash", 0.06f);

        if (IsDead()) Die();
    }

    void StopFlash()
    {
        sprite.color = normalColor;
    }

    public bool IsDead()
    {
        return health <= 0;
    }

    void Die()
    {
        GameManager.instance.kills++;
        GameManager.instance.waveKills++;
        SoundManager.instance.PlayEnemyDeath();

        if (Random.Range(0, 100) < healthOrbChance)
        {
            Instantiate(healthOrb, transform.position, Quaternion.identity);
        }
        else
        {
            XPOrb orb = Instantiate(xpOrb, transform.position, Quaternion.identity);
            orb.value = xpValue;
        }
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
