using UnityEngine;

// the "Pulse" gun: shoots at the nearest enemy all by itself
public class PlayerWeapon : MonoBehaviour
{
    public PlayerProjectile projectilePrefab;
    public float damage = 15f;
    public float shotInterval = 0.25f;
    public float range = 9f;
    public float projectileSpeed = 22f;
    public float projectileLifetime = 1f;

    private float shotTimer;

    void Update()
    {
        // no shooting once the run is over
        if (GameManager.instance != null && GameManager.instance.gameOver)
        {
            return;
        }

        shotTimer -= Time.deltaTime;
        if (shotTimer > 0)
        {
            return;
        }

        // only shoot if there is an enemy in range (so no shots get wasted)
        EnemyBase target = FindNearestEnemy();
        if (target != null)
        {
            Shoot(target);
            shotTimer = shotInterval;
        }
    }

    EnemyBase FindNearestEnemy()
    {
        EnemyBase nearest = null;
        float nearestDistance = range;

        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, range);
        foreach (Collider2D hit in hits)
        {
            EnemyBase enemy = hit.GetComponent<EnemyBase>();
            if (enemy != null && !enemy.IsDead())
            {
                float distance = Vector2.Distance(transform.position, enemy.transform.position);
                if (distance <= nearestDistance)
                {
                    nearest = enemy;
                    nearestDistance = distance;
                }
            }
        }

        return nearest;
    }

    void Shoot(EnemyBase target)
    {
        Vector2 direction = target.transform.position - transform.position;

        PlayerProjectile projectile = Instantiate(projectilePrefab, transform.position, Quaternion.identity);
        projectile.damage = damage;
        projectile.speed = projectileSpeed;
        projectile.lifetime = projectileLifetime;
        projectile.Launch(direction);
    }
}
