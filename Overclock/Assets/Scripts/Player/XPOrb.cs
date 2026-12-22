using UnityEngine;

// dropped by enemies, flies to the player when they get close and gives xp
public class XPOrb : MonoBehaviour
{
    public int value = 1;
    public float magnetRadius = 2.5f;
    public float pullSpeed = 12f;
    public float pickupRadius = 0.5f;

    private PlayerExperience player;

    void Start()
    {
        player = FindAnyObjectByType<PlayerExperience>();
    }

    void Update()
    {
        if (player == null) return;

        float distance = Vector2.Distance(transform.position, player.transform.position);
        if (distance < pickupRadius)
        {
            player.AddXP(value);
            Destroy(gameObject);
        }
        else if (distance < magnetRadius)
        {
            transform.position = Vector2.MoveTowards(transform.position, player.transform.position, pullSpeed * Time.deltaTime);
        }
    }
}
