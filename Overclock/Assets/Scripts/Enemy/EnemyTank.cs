using UnityEngine;

public class EnemyTank : EnemyBase
{
    void Reset()
    {
        moveSpeed = 1.6f;
        maxHealth = 150f;
        contactDamage = 25f;
    }
}
