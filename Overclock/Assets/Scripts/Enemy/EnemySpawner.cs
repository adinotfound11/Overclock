using UnityEngine;

[System.Serializable]
public class EnemySpawnEntry
{
    public EnemyBase prefab;
    public float weight = 1f; // higher = spawns more often
}

public class EnemySpawner : MonoBehaviour
{
    [Header("Enemies")]
    public EnemySpawnEntry[] enemies;

    [Header("Spawning")]
    public float spawnInterval = 1.5f;
    public int maxAlive = 30;
    public float spawnMargin = 1f;

    private Camera cam;
    private Transform player;
    private float spawnTimer;

    void Start()
    {
        cam = Camera.main;

        GameObject target = GameObject.FindWithTag("Player");
        if (target != null) player = target.transform;
    }

    void Update()
    {
        if (player == null || enemies.Length == 0) return;

        spawnTimer -= Time.deltaTime;

        // Enemies are parented to the spawner, so childCount is the number alive
        if (spawnTimer > 0 || transform.childCount >= maxAlive) return;

        SpawnEnemy();
        spawnTimer = spawnInterval;
    }

    void SpawnEnemy()
    {
        Instantiate(PickEnemy(), GetSpawnPosition(), Quaternion.identity, transform);
    }

    // Weighted random pick: an enemy with weight 4 is twice as likely as one with weight 2
    EnemyBase PickEnemy()
    {
        float totalWeight = 0f;
        foreach (EnemySpawnEntry entry in enemies) totalWeight += entry.weight;

        float roll = Random.Range(0f, totalWeight);
        foreach (EnemySpawnEntry entry in enemies)
        {
            if (roll < entry.weight) return entry.prefab;
            roll -= entry.weight;
        }

        return enemies[enemies.Length - 1].prefab;
    }

    // Random point on a rectangle just outside the camera view
    Vector2 GetSpawnPosition()
    {
        float halfHeight = cam.orthographicSize + spawnMargin;
        float halfWidth = cam.orthographicSize * cam.aspect + spawnMargin;

        float angle = Random.Range(0f, Mathf.PI * 2f);
        Vector2 direction = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));

        float distanceToEdge = Mathf.Min(
            halfWidth / Mathf.Max(Mathf.Abs(direction.x), 0.0001f),
            halfHeight / Mathf.Max(Mathf.Abs(direction.y), 0.0001f)
        );

        return (Vector2)cam.transform.position + direction * distanceToEdge;
    }
}
