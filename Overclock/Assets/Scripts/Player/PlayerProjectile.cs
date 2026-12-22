using UnityEngine;

// a bullet fired by the player's weapon, it hits one enemy and disappears
public class PlayerProjectile : MonoBehaviour
{
    public float speed = 22f;
    public float damage = 15f;
    public float lifetime = 1f;

    private bool hasHit;

    public void Launch(Vector2 direction)
    {
        Rigidbody2D rb = GetComponent<Rigidbody2D>();
        rb.linearVelocity = direction.normalized * speed;

        // remove it if it misses
        Destroy(gameObject, lifetime);
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (hasHit)
        {
            return;
        }

        EnemyBase enemy = collision.GetComponent<EnemyBase>();
        if (enemy == null || enemy.IsDead())
        {
            return;
        }

        hasHit = true;
        enemy.TakeDamage(damage);
        Destroy(gameObject);
    }
}
