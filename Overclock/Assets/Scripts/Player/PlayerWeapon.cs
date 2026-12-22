using UnityEngine;

// the "Pulse" gun, it shoots at the nearest enemy by itself
public class PlayerWeapon : MonoBehaviour
{
    public PlayerProjectile projectilePrefab;
    public float damage = 15f;
    public float shotInterval = 0.25f;
    public float range = 9f;
    public int bulletsPerShot = 1; // goes up with the Multishot upgrade
    public float spread = 10f;     // degrees between the bullets of one shot
    public int pierce = 0;         // extra enemies each bullet goes through (Piercing Pulse upgrade)

    private float shotTimer;

    void Update()
    {
        // no shooting while the game is paused or over
        shotTimer -= Time.deltaTime;
        if (shotTimer > 0 || Time.timeScale == 0) return;

        // only shoot when an enemy is in range, so no shots get wasted
        EnemyBase target = FindNearestEnemy();
        if (target == null) return;

        // the bullets go out in a small fan around the target
        Vector2 direction = target.transform.position - transform.position;
        for (int i = 0; i < bulletsPerShot; i++)
        {
            float angle = (i - (bulletsPerShot - 1) / 2f) * spread;
            PlayerProjectile bullet = Instantiate(projectilePrefab, transform.position, Quaternion.identity);
            bullet.damage = damage;
            bullet.pierce = pierce;
            bullet.Launch(Quaternion.Euler(0, 0, angle) * direction);
        }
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
