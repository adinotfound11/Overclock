using UnityEngine;

public class EnemyChaser : EnemyBase
{
    void Reset()
    {
        moveSpeed = 4f;
        maxHealth = 30f;
        contactDamage = 10f;
    }
}
