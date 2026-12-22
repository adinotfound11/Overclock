using UnityEngine;

public class EnemyRunner : EnemyBase
{
    public float chargeSpeed = 8f;
    public float chargeDuration = 0.4f;
    public float chargeInterval = 3f;

    private float chargeTimer;
    private float cooldown;
    private Vector2 chargeDirection;

    void Reset()
    {
        moveSpeed = 3.5f;
        maxHealth = 15f;
        contactDamage = 15f;
    }

    protected override void Start()
    {
        base.Start();
        cooldown = chargeInterval;
    }

    protected override void UpdateAI()
    {
        if (chargeTimer > 0)
        {
            rb.linearVelocity = chargeDirection * chargeSpeed;
            chargeTimer -= Time.fixedDeltaTime;
            return;
        }

        cooldown -= Time.fixedDeltaTime;
        if (cooldown <= 0)
        {
            chargeDirection = (player.position - transform.position).normalized;
            chargeTimer = chargeDuration;
            cooldown = chargeInterval;
            rb.linearVelocity = chargeDirection * chargeSpeed;
            chargeTimer -= Time.fixedDeltaTime;
            return;
        }

        MoveTowardsPlayer();
    }
}
