using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    public GameObject chaserPrefab;
    public GameObject runnerPrefab;
    public GameObject tankPrefab;
    public GameObject shooterPrefab;

    // the waves from the design doc, one number per wave
    public float[] waveStartTimes = { 0f, 45f, 90f, 150f, 225f };
    public float[] spawnIntervals = { 0.6f, 0.5f, 0.4f, 0.3f, 0.25f };

    // chance (out of 100) of each enemy type in each wave
    public int[] chaserChance = { 100, 70, 60, 45, 35 };
    public int[] runnerChance = { 0, 30, 25, 25, 30 };
    public int[] tankChance = { 0, 0, 15, 15, 20 };
    public int[] shooterChance = { 0, 0, 0, 15, 15 };

    public int maxAlive = 80;
    public float minSpawnDistance = 10f;
    public float maxSpawnDistance = 14f;

    public int currentWave = 1; // the UI reads this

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
        if (player == null || GameManager.instance.gameOver)
        {
            return;
        }

        // work out which wave it is from the run timer
        float time = GameManager.instance.timer;
        for (int i = 0; i < waveStartTimes.Length; i++)
        {
            if (time >= waveStartTimes[i])
            {
                currentWave = i + 1;
            }
        }

        spawnTimer -= Time.deltaTime;

        // enemies are made children of the spawner, so childCount is how many are alive
        if (spawnTimer <= 0 && transform.childCount < maxAlive)
        {
            SpawnEnemy();
            spawnTimer = spawnIntervals[currentWave - 1];
        }
    }

    void SpawnEnemy()
    {
        // try up to 12 random spots, and skip this spawn if none of them are off screen
        for (int i = 0; i < 12; i++)
        {
            Vector2 direction = Random.insideUnitCircle.normalized;
            float distance = Random.Range(minSpawnDistance, maxSpawnDistance);
            Vector2 position = (Vector2)player.position + direction * distance;

            if (!IsOnScreen(position))
            {
                Instantiate(PickEnemy(), position, Quaternion.identity, transform);
                return;
            }
        }
    }

    // picks an enemy type using this wave's chances
    GameObject PickEnemy()
    {
        int wave = currentWave - 1;
        int roll = Random.Range(0, 100);

        if (roll < chaserChance[wave]) return chaserPrefab;
        roll -= chaserChance[wave];

        if (roll < runnerChance[wave]) return runnerPrefab;
        roll -= runnerChance[wave];

        if (roll < tankChance[wave]) return tankPrefab;

        return shooterPrefab;
    }

    bool IsOnScreen(Vector2 position)
    {
        float halfHeight = cam.orthographicSize + 0.5f; // +0.5 so enemies don't poke in at the edge
        float halfWidth = cam.orthographicSize * cam.aspect + 0.5f;

        float x = position.x - cam.transform.position.x;
        float y = position.y - cam.transform.position.y;

        return Mathf.Abs(x) < halfWidth && Mathf.Abs(y) < halfHeight;
    }
}
