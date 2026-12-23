using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    public int[] killsToEndWave = { 25, 40, 60, 80, 100 };

    public float timer;
    public int kills;
    public int wave = 1;
    public int waveKills;
    public bool gameOver;
    public bool playerWon;
    public EnemySpawner spawner;
    public EnemyBase boss;

    private PlayerHealth playerHealth;
    private bool bossSpawned;

    void Awake()
    {
        instance = this;
        Time.timeScale = 1;
    }

    void Start()
    {
        playerHealth = GameObject.FindWithTag("Player").GetComponent<PlayerHealth>();
    }

    void Update()
    {
        if (gameOver)
        {
            if (Input.GetKeyDown(KeyCode.R)) Restart();
            if (Input.GetKeyDown(KeyCode.Escape)) GoToMenu();
            return;
        }

        if (playerHealth == null || playerHealth.currentHealth <= 0)
        {
            EndRun(false);
            return;
        }

        timer += Time.deltaTime;

        int needed = killsToEndWave[wave - 1];
        if (waveKills >= needed && wave == killsToEndWave.Length)
        {
            waveKills = needed;
            if (!bossSpawned)
            {
                bossSpawned = true;
                boss = spawner.SpawnBoss();
            }
            else if (boss == null)
            {
                EndRun(true);
            }
        }
        else if (waveKills >= needed)
        {
            waveKills -= needed;
            wave++;
        }
    }

    void EndRun(bool won)
    {
        gameOver = true;
        playerWon = won;
        Time.timeScale = 0;
    }

    public void Restart()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void GoToMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }
}
