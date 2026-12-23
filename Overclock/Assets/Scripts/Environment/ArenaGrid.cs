using UnityEngine;

public class ArenaGrid : MonoBehaviour
{
    public Transform player;

    void Update()
    {
        if (player == null) return;

        transform.position = new Vector3(Mathf.Round(player.position.x), Mathf.Round(player.position.y), 0);
    }
}
