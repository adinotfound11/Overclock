using UnityEngine;

// the player's bullet, it hits one enemy and disappears
public class PlayerProjectile : MonoBehaviour
{
    public float speed = 22f;
    public float damage = 15f;
    public float lifetime = 1f;
    public GameObject hitEffect;

    private bool hasHit;

    public void Launch(Vector2 direction)
    {
        GetComponent<Rigidbody2D>().linearVelocity = direction.normalized * speed;
        Destroy(gameObject, lifetime);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        EnemyBase enemy = other.GetComponent<EnemyBase>();
        if (hasHit || enemy == null || enemy.IsDead()) return;

        hasHit = true; // so it can't hit two enemies at once
        enemy.TakeDamage(damage);
        Instantiate(hitEffect, transform.position, Quaternion.identity);
        Destroy(gameObject);
    }
}
