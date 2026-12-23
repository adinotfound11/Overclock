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
    public LayerMask enemyLayer;

    private float shotTimer;
    private Overclock overclock;

    void Start()
    {
        overclock = GetComponent<Overclock>();
    }

    void Update()
    {
        if (overclock.IsActive()) shotTimer -= Time.deltaTime * overclock.fireRateBoost;
        else shotTimer -= Time.deltaTime;

        if (shotTimer > 0 || Time.timeScale == 0) return;

        Collider2D target = Physics2D.OverlapCircle(transform.position, 3f, enemyLayer);
        if (target == null) target = Physics2D.OverlapCircle(transform.position, 6f, enemyLayer);
        if (target == null) target = Physics2D.OverlapCircle(transform.position, range, enemyLayer);
        if (target == null) return;

        Vector2 direction = target.transform.position - transform.position;

        if (bulletsPerShot == 1)
        {
            Shoot(direction, 0);
        }
        if (bulletsPerShot == 2)
        {
            Shoot(direction, -spread / 2);
            Shoot(direction, spread / 2);
        }
        if (bulletsPerShot >= 3)
        {
            Shoot(direction, -spread);
            Shoot(direction, 0);
            Shoot(direction, spread);
        }

        SoundManager.instance.PlayShoot();
        shotTimer = shotInterval;
    }

    void Shoot(Vector2 direction, float angle)
    {
        PlayerProjectile bullet = Instantiate(projectilePrefab, transform.position, Quaternion.identity);
        bullet.damage = damage;
        bullet.pierce = pierce;
        bullet.Launch(Quaternion.Euler(0, 0, angle) * direction);
    }
}
