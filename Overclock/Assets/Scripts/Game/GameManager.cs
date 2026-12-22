using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    public float runLength = 300f; // survive 5 minutes to win

    public float timer;
    public int kills;
    public bool gameOver;
    public bool playerWon;

    private PlayerHealth playerHealth;

    void Awake()
    {
        instance = this;
    }

    void Start()
    {
        Time.timeScale = 1;
        playerHealth = GameObject.FindWithTag("Player").GetComponent<PlayerHealth>();
    }

    void Update()
    {
        if (gameOver)
        {
            if (Input.GetKeyDown(KeyCode.R))
            {
                Restart();
            }
            return;
        }

        // check for death first, so dying on the very last frame still counts as a loss
        if (playerHealth == null || playerHealth.currentHealth <= 0)
        {
            EndRun(false);
            return;
        }

        timer += Time.deltaTime;
        if (timer >= runLength)
        {
            timer = runLength;
            EndRun(true);
        }
    }

    void EndRun(bool won)
    {
        gameOver = true;
        playerWon = won;
        Time.timeScale = 0; // freezes the enemies, bullets and spawning
    }

    public void Restart()
    {
        Time.timeScale = 1;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
