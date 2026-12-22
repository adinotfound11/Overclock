using System.Collections.Generic;
using UnityEngine;

// the player's bullet, it hits an enemy and disappears (or goes through it with the Piercing Pulse upgrade)
public class PlayerProjectile : MonoBehaviour
{
    public float speed = 22f;
    public float damage = 15f;
    public float lifetime = 1f;
    public int pierce = 0; // how many more enemies it can go through
    public GameObject hitEffect;

    private List<EnemyBase> alreadyHit = new List<EnemyBase>();

    public void Launch(Vector2 direction)
    {
        GetComponent<Rigidbody2D>().linearVelocity = direction.normalized * speed;
        Destroy(gameObject, lifetime);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        // never hit the same enemy twice
        EnemyBase enemy = other.GetComponent<EnemyBase>();
        if (pierce < 0 || enemy == null || enemy.IsDead() || alreadyHit.Contains(enemy)) return;

        alreadyHit.Add(enemy);
        enemy.TakeDamage(damage);
        Instantiate(hitEffect, transform.position, Quaternion.identity);

        // used up, unless it can still go through more enemies
        pierce--;
        if (pierce < 0) Destroy(gameObject);
    }
}
