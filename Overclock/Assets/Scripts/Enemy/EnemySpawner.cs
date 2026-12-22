using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    public GameObject chaserPrefab;
    public GameObject runnerPrefab;
    public GameObject tankPrefab;
    public GameObject shooterPrefab;

    // one number per wave: seconds between spawns, and the chance (out of 100) of each enemy
    // (whatever chance is left over is for shooters)
    public float[] spawnIntervals = { 0.6f, 0.5f, 0.4f, 0.3f, 0.25f };
    public int[] chaserChance = { 100, 70, 60, 45, 35 };
    public int[] runnerChance = { 0, 30, 25, 25, 30 };
    public int[] tankChance = { 0, 0, 15, 15, 20 };

    public int maxAlive = 80;
    public float minSpawnDistance = 10f;
    public float maxSpawnDistance = 14f;

    private Camera cam;
    private Transform player;
    private float spawnTimer;

    void Start()
    {
        cam = Camera.main;
        player = GameObject.FindWithTag("Player").transform;
    }

    void Update()
    {
        if (player == null || GameManager.instance.gameOver) return;

        // enemies are children of the spawner, so childCount is how many are alive
        spawnTimer -= Time.deltaTime;
        if (spawnTimer > 0 || transform.childCount >= maxAlive) return;

        int wave = GameManager.instance.wave - 1;
        spawnTimer = spawnIntervals[wave];

        GameObject prefab = shooterPrefab;
        int roll = Random.Range(0, 100);
        if (roll < chaserChance[wave]) prefab = chaserPrefab;
        else if (roll < chaserChance[wave] + runnerChance[wave]) prefab = runnerPrefab;
        else if (roll < chaserChance[wave] + runnerChance[wave] + tankChance[wave]) prefab = tankPrefab;

        // try a few random spots around the player and use the first one that is off screen
        for (int i = 0; i < 12; i++)
        {
            Vector2 direction = Random.insideUnitCircle.normalized;
            Vector2 position = (Vector2)player.position + direction * Random.Range(minSpawnDistance, maxSpawnDistance);
            Vector3 view = cam.WorldToViewportPoint(position);
            if (view.x < -0.1f || view.x > 1.1f || view.y < -0.1f || view.y > 1.1f)
            {
                Instantiate(prefab, position, Quaternion.identity, transform);
                return;
            }
        }
    }
}
