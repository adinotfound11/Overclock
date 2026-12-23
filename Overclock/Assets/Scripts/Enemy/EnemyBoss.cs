using UnityEngine;

public class EnemyBoss : EnemyBase
{
    public EnemyProjectile projectilePrefab;
    public float fireInterval = 1f;
    public float bulletSpeed = 7f;

    private float fireTimer = 2f;

    protected override void UpdateAI()
    {
        MoveTowardsPlayer();

        fireTimer -= Time.fixedDeltaTime;
        if (fireTimer > 0) return;

        Vector2 direction = player.position - transform.position;
        Shoot(direction, -20);
        Shoot(direction, 0);
        Shoot(direction, 20);

        fireTimer = fireInterval;
        if (HealthPercent() < 0.5f) fireTimer = fireInterval / 2;
    }

    void Shoot(Vector2 direction, float angle)
    {
        EnemyProjectile bullet = Instantiate(projectilePrefab, transform.position, Quaternion.identity);
        bullet.speed = bulletSpeed;
        bullet.Launch(Quaternion.Euler(0, 0, angle) * direction);
    }
}
