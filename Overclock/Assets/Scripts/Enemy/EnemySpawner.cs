using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [Header("Enemies")]
    public EnemyBase[] enemyPrefabs;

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
        if (player == null || enemyPrefabs.Length == 0) return;

        spawnTimer -= Time.deltaTime;

        // Enemies are parented to the spawner, so childCount is the number alive
        if (spawnTimer > 0 || transform.childCount >= maxAlive) return;

        SpawnEnemy();
        spawnTimer = spawnInterval;
    }

    void SpawnEnemy()
    {
        EnemyBase prefab = enemyPrefabs[Random.Range(0, enemyPrefabs.Length)];
        Instantiate(prefab, GetSpawnPosition(), Quaternion.identity, transform);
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
