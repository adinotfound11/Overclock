using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    public GameObject chaserPrefab;
    public GameObject runnerPrefab;
    public GameObject tankPrefab;
    public GameObject shooterPrefab;
    public GameObject bossPrefab;
    public UIManager ui;

    public float[] spawnIntervals = { 0.7f, 0.8f, 0.8f, 0.9f, 0.9f };
    public int[] groupSize = { 1, 1, 2, 2, 3 };
    public float[] healthMultiplier = { 1f, 1.25f, 1.5f, 1.8f, 2.2f };
    public int[] chaserChance = { 100, 70, 60, 45, 35 };
    public int[] runnerChance = { 0, 30, 25, 25, 30 };
    public int[] tankChance = { 0, 0, 15, 15, 20 };

    public float ambushInterval = 35f;
    public float spawnDistance = 12f;
    public int maxAlive = 80;

    private Transform player;
    private float spawnTimer;
    private float ambushTimer;

    void Start()
    {
        player = GameObject.FindWithTag("Player").transform;
        ambushTimer = ambushInterval;
    }

    void Update()
    {
        if (player == null || GameManager.instance.gameOver || GameManager.instance.boss != null) return;

        int wave = GameManager.instance.wave - 1;

        ambushTimer -= Time.deltaTime;
        if (ambushTimer <= 0)
        {
            ambushTimer = ambushInterval;
            if (wave > 0) Ambush(wave);
        }

        spawnTimer -= Time.deltaTime;
        if (spawnTimer > 0 || transform.childCount >= maxAlive) return;
        spawnTimer = spawnIntervals[wave];

        GameObject prefab = shooterPrefab;
        int roll = Random.Range(0, 100);
        if (roll < chaserChance[wave]) prefab = chaserPrefab;
        else if (roll < chaserChance[wave] + runnerChance[wave]) prefab = runnerPrefab;
        else if (roll < chaserChance[wave] + runnerChance[wave] + tankChance[wave]) prefab = tankPrefab;

        Vector2 position = (Vector2)player.position + Random.insideUnitCircle.normalized * spawnDistance;
        Spawn(prefab, position, wave);

        if (prefab == chaserPrefab || prefab == runnerPrefab)
        {
            if (groupSize[wave] >= 2) Spawn(prefab, position + new Vector2(1, 0), wave);
            if (groupSize[wave] >= 3) Spawn(prefab, position + new Vector2(0, 1), wave);
        }
    }

    void Ambush(int wave)
    {
        Vector2 center = player.position;
        Spawn(chaserPrefab, center + new Vector2(11, 0), wave);
        Spawn(chaserPrefab, center + new Vector2(-11, 0), wave);
        Spawn(chaserPrefab, center + new Vector2(0, 11), wave);
        Spawn(chaserPrefab, center + new Vector2(0, -11), wave);
        Spawn(chaserPrefab, center + new Vector2(8, 8), wave);
        Spawn(chaserPrefab, center + new Vector2(-8, 8), wave);
        Spawn(chaserPrefab, center + new Vector2(8, -8), wave);
        Spawn(chaserPrefab, center + new Vector2(-8, -8), wave);
        ui.ShowBanner("AMBUSH", "Enemies on all sides");
    }

    void Spawn(GameObject prefab, Vector2 position, int wave)
    {
        GameObject enemy = Instantiate(prefab, position, Quaternion.identity, transform);
        enemy.GetComponent<EnemyBase>().ScaleHealth(healthMultiplier[wave]);
    }

    public EnemyBase SpawnBoss()
    {
        Vector2 position = (Vector2)player.position + Random.insideUnitCircle.normalized * spawnDistance;
        GameObject boss = Instantiate(bossPrefab, position, Quaternion.identity, transform);
        ui.ShowBanner("BOSS", "Kill it to win");
        return boss.GetComponent<EnemyBase>();
    }
}
