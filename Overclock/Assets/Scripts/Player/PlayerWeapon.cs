using UnityEngine;

public class PlayerWeapon : MonoBehaviour
{
    public PlayerProjectile projectilePrefab;
    public float damage = 15f;
    public float shotInterval = 0.25f;
    public float range = 9f;
    public int bulletsPerShot = 1;
    public float spread = 10f;
    public int pierce = 0;

    private float shotTimer;
    private Overclock overclock;

    void Start()
    {
        overclock = GetComponent<Overclock>();
    }

    void Update()
    {
        float speedUp = 1;
        if (overclock.IsActive()) speedUp = overclock.fireRateBoost;
        shotTimer -= Time.deltaTime * speedUp;
        if (shotTimer > 0 || Time.timeScale == 0) return;

        EnemyBase target = FindNearestEnemy();
        if (target == null) return;

        Vector2 direction = target.transform.position - transform.position;
        for (int i = 0; i < bulletsPerShot; i++)
        {
            float angle = (i - (bulletsPerShot - 1) / 2f) * spread;
            PlayerProjectile bullet = Instantiate(projectilePrefab, transform.position, Quaternion.identity);
            bullet.damage = damage;
            bullet.pierce = pierce;
            bullet.Launch(Quaternion.Euler(0, 0, angle) * direction);
        }
        SoundManager.instance.PlayShoot();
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
