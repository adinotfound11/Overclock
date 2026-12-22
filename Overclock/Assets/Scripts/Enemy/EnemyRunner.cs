using UnityEngine;

// walks at the player, and every few seconds charges straight at them
public class EnemyRunner : EnemyBase
{
    public float chargeSpeed = 14f;
    public float chargeDuration = 0.4f;
    public float chargeInterval = 2f;

    private float chargeTimer;
    private float cooldown;
    private Vector2 chargeDirection;

    protected override void Start()
    {
        base.Start();
        cooldown = chargeInterval;
    }

    protected override void UpdateAI()
    {
        cooldown -= Time.fixedDeltaTime;
        if (cooldown <= 0)
        {
            chargeDirection = (player.position - transform.position).normalized;
            chargeTimer = chargeDuration;
            cooldown = chargeDuration + chargeInterval;
        }

        if (chargeTimer > 0)
        {
            rb.linearVelocity = chargeDirection * chargeSpeed;
        }
        else
        {
            MoveTowardsPlayer();
        }
        chargeTimer -= Time.fixedDeltaTime;
    }
}
