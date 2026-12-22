using UnityEngine;

public class EnemyShooter : EnemyBase
{
    public float attackRange = 6f;
    public float retreatRange = 4f;
    public float fireInterval = 1.5f;
    public EnemyProjectile projectilePrefab;

    private float fireTimer;

    void Reset()
    {
        moveSpeed = 2.5f;
        maxHealth = 40f;
        contactDamage = 10f;
    }

    protected override void UpdateAI()
    {
        Vector2 direction = player.position - transform.position;
        float distance = direction.magnitude;
        direction.Normalize();

        if (distance > attackRange)
            rb.linearVelocity = direction * moveSpeed;
        else if (distance < retreatRange)
            rb.linearVelocity = -direction * moveSpeed;
        else
            rb.linearVelocity = Vector2.zero;

        fireTimer -= Time.fixedDeltaTime;
        if (distance <= attackRange && fireTimer <= 0)
        {
            Shoot(direction);
            fireTimer = fireInterval;
        }
    }

    void Shoot(Vector2 direction)
    {
        if (projectilePrefab == null || direction == Vector2.zero) return;

        EnemyProjectile projectile = Instantiate(
            projectilePrefab, transform.position, Quaternion.identity);
        projectile.Launch(direction);
    }
}
