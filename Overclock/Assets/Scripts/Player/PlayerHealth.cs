using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    public float maxHealth = 100f;
    public float currentHealth;
    public float invulnerabilityTime = 0.75f;
    public float blinkSpeed = 0.08f;

    private float nextDamageTime;
    private float blinkUntil;
    private float blinkTimer;
    private SpriteRenderer sprite;

    void Awake()
    {
        currentHealth = maxHealth;
        sprite = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        if (Time.time < blinkUntil && Time.timeScale > 0)
        {
            blinkTimer -= Time.deltaTime;
            if (blinkTimer <= 0)
            {
                sprite.enabled = !sprite.enabled;
                blinkTimer = blinkSpeed;
            }
        }
        else
        {
            sprite.enabled = true;
        }
    }

    public void GrantInvulnerability(float seconds)
    {
        if (Time.time + seconds > nextDamageTime) nextDamageTime = Time.time + seconds;
    }

    public void Heal(float amount)
    {
        currentHealth = currentHealth + amount;
        if (currentHealth > maxHealth) currentHealth = maxHealth;
    }

    public void TakeDamage(float damage)
    {
        if (currentHealth <= 0 || Time.time < nextDamageTime) return;

        currentHealth = currentHealth - damage;
        if (currentHealth < 0) currentHealth = 0;
        nextDamageTime = Time.time + invulnerabilityTime;
        blinkUntil = Time.time + invulnerabilityTime;
        SoundManager.instance.PlayPlayerHurt();

        if (currentHealth <= 0) Destroy(gameObject);
    }
}
