using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    public float maxHealth = 100f;
    public float currentHealth;
    public float invulnerabilityTime = 0.75f;
    public float blinksPerSecond = 6f;
    public Material flashMaterial;

    private float nextDamageTime;
    private float hitTime = -10f;
    private SpriteRenderer sprite;
    private Material normalMaterial;

    void Awake()
    {
        currentHealth = maxHealth;
        sprite = GetComponent<SpriteRenderer>();
        normalMaterial = sprite.sharedMaterial;
    }

    void Update()
    {
        float timeSinceHit = Time.unscaledTime - hitTime;
        if (timeSinceHit < invulnerabilityTime)
        {
            sprite.enabled = (int)(timeSinceHit * blinksPerSecond * 2) % 2 == 0;
        }
        else
        {
            sprite.enabled = true;
        }
    }

    public void GrantInvulnerability(float seconds)
    {
        nextDamageTime = Mathf.Max(nextDamageTime, Time.time + seconds);
    }

    public void TakeDamage(float damage)
    {
        if (currentHealth <= 0 || Time.time < nextDamageTime) return;

        currentHealth = Mathf.Max(0, currentHealth - damage);
        nextDamageTime = Time.time + invulnerabilityTime;
        hitTime = Time.unscaledTime;

        sprite.sharedMaterial = flashMaterial;
        Invoke("StopFlash", 0.1f);
        Camera.main.GetComponent<CameraFollow>().Shake(0.15f, 0.25f);
        Camera.main.GetComponent<RetroScreen>().Glitch();
        SoundManager.instance.PlayPlayerHurt();

        if (currentHealth <= 0) Destroy(gameObject);
    }

    void StopFlash()
    {
        sprite.sharedMaterial = normalMaterial;
    }
}
