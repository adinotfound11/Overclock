using System.Collections.Generic;
using UnityEngine;

public class PlayerProjectile : MonoBehaviour
{
    public float speed = 22f;
    public float damage = 15f;
    public float lifetime = 1f;
    public int pierce = 0;
    public GameObject hitEffect;

    private List<EnemyBase> alreadyHit = new List<EnemyBase>();

    public void Launch(Vector2 direction)
    {
        GetComponent<Rigidbody2D>().linearVelocity = direction.normalized * speed;
        Destroy(gameObject, lifetime);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        EnemyBase enemy = other.GetComponent<EnemyBase>();
        if (pierce < 0 || enemy == null || enemy.IsDead() || alreadyHit.Contains(enemy)) return;

        alreadyHit.Add(enemy);
        enemy.TakeDamage(damage);
        Instantiate(hitEffect, transform.position, Quaternion.identity);

        pierce--;
        if (pierce < 0) Destroy(gameObject);
    }
}
