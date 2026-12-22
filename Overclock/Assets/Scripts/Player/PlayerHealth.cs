using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    public float maxHealth = 100f;
    public float currentHealth;
    public float invulnerabilityTime = 0.75f;

    private float nextDamageTime;

    void Awake()
    {
        currentHealth = maxHealth;
    }

    // the player takes no damage for this many seconds (used when dashing)
    public void GrantInvulnerability(float seconds)
    {
        nextDamageTime = Mathf.Max(nextDamageTime, Time.time + seconds);
    }

    public void TakeDamage(float damage)
    {
        if (damage <= 0 || currentHealth <= 0 || Time.time < nextDamageTime) return;

        currentHealth = Mathf.Max(0, currentHealth - damage);
        nextDamageTime = Time.time + invulnerabilityTime;

        if (currentHealth <= 0)
        {
            Debug.Log("Game Over");
            Destroy(gameObject);
        }
    }
}
