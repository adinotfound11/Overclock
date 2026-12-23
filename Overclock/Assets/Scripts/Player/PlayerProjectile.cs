using UnityEngine;

public class PlayerProjectile : MonoBehaviour
{
    public float speed = 22f;
    public float damage = 15f;
    public float lifetime = 1f;
    public int pierce = 0;

    public void Launch(Vector2 direction)
    {
        GetComponent<Rigidbody2D>().linearVelocity = direction.normalized * speed;
        Destroy(gameObject, lifetime);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        EnemyBase enemy = other.GetComponent<EnemyBase>();
        if (enemy == null || pierce < 0) return;

        enemy.TakeDamage(damage);
        pierce--;
        if (pierce < 0) Destroy(gameObject);
    }
}
