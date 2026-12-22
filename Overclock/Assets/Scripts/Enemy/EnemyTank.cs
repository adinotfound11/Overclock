using UnityEngine;

public class EnemyTank : EnemyBase
{
    void Reset()
    {
        moveSpeed = 0.8f;
        maxHealth = 150f;
        contactDamage = 25f;
    }
}
