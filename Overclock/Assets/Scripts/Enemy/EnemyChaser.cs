using UnityEngine;

public class EnemyChaser : EnemyBase
{
    void Reset()
    {
        moveSpeed = 2f;
        maxHealth = 30f;
        contactDamage = 10f;
    }
}
