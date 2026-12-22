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

    private PlayerHealth playerHealth;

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
            EndRun(true);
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
}
