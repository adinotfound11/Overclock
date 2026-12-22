using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class EnemyProjectile : MonoBehaviour
{
    public float speed = 5f;
    public float damage = 10f;
    public float lifetime = 5f;

    private bool hasHit;

    public void Launch(Vector2 direction)
    {
        Rigidbody2D rb = GetComponent<Rigidbody2D>();
        rb.linearVelocity = direction.normalized * speed;
        Destroy(gameObject, lifetime);
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (hasHit) return;

        PlayerHealth health = collision.GetComponentInParent<PlayerHealth>();
        if (health == null) return;

        hasHit = true;
        health.TakeDamage(damage);
        Destroy(gameObject);
    }
}
