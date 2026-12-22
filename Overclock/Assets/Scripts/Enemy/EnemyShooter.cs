using UnityEngine;

// keeps its distance from the player and shoots at them
public class EnemyShooter : EnemyBase
{
    public float attackRange = 6f;
    public float retreatRange = 4f;
    public float fireInterval = 1.5f;
    public EnemyProjectile projectilePrefab;

    private float fireTimer;

    protected override void UpdateAI()
    {
        Vector2 direction = player.position - transform.position;
        float distance = direction.magnitude;
        direction.Normalize();

        if (distance > attackRange) rb.linearVelocity = direction * moveSpeed;
        else if (distance < retreatRange) rb.linearVelocity = -direction * moveSpeed;
        else rb.linearVelocity = Vector2.zero;

        fireTimer -= Time.fixedDeltaTime;
        if (distance <= attackRange && fireTimer <= 0)
        {
            EnemyProjectile bullet = Instantiate(projectilePrefab, transform.position, Quaternion.identity);
            bullet.Launch(direction);
            fireTimer = fireInterval;
        }
    }
}
