using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    // put an enemy in the list more than once to make it spawn more often
    public GameObject[] enemyPrefabs;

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
        if (target != null)
        {
            player = target.transform;
        }
    }

    void Update()
    {
        if (player == null || enemyPrefabs.Length == 0)
        {
            return;
        }

        spawnTimer -= Time.deltaTime;

        // enemies are made children of the spawner, so childCount is how many are alive
        if (spawnTimer <= 0 && transform.childCount < maxAlive)
        {
            SpawnEnemy();
            spawnTimer = spawnInterval;
        }
    }

    void SpawnEnemy()
    {
        GameObject prefab = enemyPrefabs[Random.Range(0, enemyPrefabs.Length)];
        Instantiate(prefab, GetSpawnPosition(), Quaternion.identity, transform);
    }

    // picks a random spot just outside the edge of the screen
    Vector2 GetSpawnPosition()
    {
        float halfHeight = cam.orthographicSize + spawnMargin;
        float halfWidth = cam.orthographicSize * cam.aspect + spawnMargin;

        float x;
        float y;
        int side = Random.Range(0, 4);

        if (side == 0) // left
        {
            x = -halfWidth;
            y = Random.Range(-halfHeight, halfHeight);
        }
        else if (side == 1) // right
        {
            x = halfWidth;
            y = Random.Range(-halfHeight, halfHeight);
        }
        else if (side == 2) // bottom
        {
            x = Random.Range(-halfWidth, halfWidth);
            y = -halfHeight;
        }
        else // top
        {
            x = Random.Range(-halfWidth, halfWidth);
            y = halfHeight;
        }

        return new Vector2(cam.transform.position.x + x, cam.transform.position.y + y);
    }
}
