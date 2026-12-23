using UnityEngine;

public class XPOrb : MonoBehaviour
{
    public int value = 1;
    public float heal = 0f;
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
            if (heal > 0) player.GetComponent<PlayerHealth>().Heal(heal);
            else player.AddXP(value);
            SoundManager.instance.PlayPickup();
            Destroy(gameObject);
        }
        else if (distance < magnetRadius)
        {
            transform.position = Vector2.MoveTowards(transform.position, player.transform.position, pullSpeed * Time.deltaTime);
        }
    }
}
