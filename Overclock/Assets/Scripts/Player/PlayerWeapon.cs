using UnityEngine;

// the "Pulse" gun, it shoots at the nearest enemy by itself
public class PlayerWeapon : MonoBehaviour
{
    public PlayerProjectile projectilePrefab;
    public float damage = 15f;
    public float shotInterval = 0.25f;
    public float range = 9f;

    private float shotTimer;

    void Update()
    {
        shotTimer -= Time.deltaTime;
        if (shotTimer > 0 || GameManager.instance.gameOver) return;

        // only shoot when an enemy is in range, so no shots get wasted
        EnemyBase target = FindNearestEnemy();
        if (target == null) return;

        PlayerProjectile bullet = Instantiate(projectilePrefab, transform.position, Quaternion.identity);
        bullet.damage = damage;
        bullet.Launch(target.transform.position - transform.position);
        shotTimer = shotInterval;
    }

    EnemyBase FindNearestEnemy()
    {
        EnemyBase nearest = null;
        float nearestDistance = range;
        foreach (Collider2D hit in Physics2D.OverlapCircleAll(transform.position, range))
        {
            EnemyBase enemy = hit.GetComponent<EnemyBase>();
            if (enemy == null || enemy.IsDead()) continue;

            float distance = Vector2.Distance(transform.position, enemy.transform.position);
            if (distance <= nearestDistance)
            {
                nearest = enemy;
                nearestDistance = distance;
            }
        }
        return nearest;
    }
}
