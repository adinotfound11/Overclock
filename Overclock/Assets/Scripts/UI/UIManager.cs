using UnityEngine;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    public PlayerHealth playerHealth;
    public PlayerExperience playerExperience;
    public Overclock overclock;

    public Image healthBarFill;
    public Text hpText;
    public Image heatBarFill;
    public Text heatText;
    public Image xpBarFill;
    public Text levelText;
    public Text xpText;
    public Text timerText;
    public Text waveText;
    public Text killsText;
    public GameObject bossPanel;
    public Image bossBarFill;

    public CanvasGroup waveBanner;
    public Text waveBannerTitle;
    public Text waveBannerMessage;

    public GameObject resultsScreen;
    public Text resultsTitle;
    public Text resultsTime;
    public Text resultsKills;
    public Text resultsWave;
    public Text resultsLevel;

    private int shownWave;
    private float bannerTimer;

    void Start()
    {
        resultsScreen.SetActive(false);
    }

    void Update()
    {
        GameManager game = GameManager.instance;
        int killsNeeded = game.killsToEndWave[game.wave - 1];

        healthBarFill.fillAmount = playerHealth.currentHealth / playerHealth.maxHealth;
        hpText.text = Mathf.CeilToInt(playerHealth.currentHealth).ToString();

        heatBarFill.fillAmount = overclock.heat / overclock.maxHeat;
        heatText.text = Mathf.FloorToInt(overclock.heat) + "%";
        if (overclock.overheated) heatText.text = "HOT";

        xpBarFill.fillAmount = (float)playerExperience.xp / playerExperience.XPNeeded();
        levelText.text = "LV " + playerExperience.level;
        xpText.text = playerExperience.xp + "/" + playerExperience.XPNeeded();

        timerText.text = TimeText(game.timer);
        waveText.text = "WAVE " + game.wave + "/" + game.killsToEndWave.Length;
        killsText.text = game.waveKills + "/" + killsNeeded;

        bossPanel.SetActive(game.boss != null);
        if (game.boss != null)
        {
            killsText.text = "BOSS";
            bossBarFill.fillAmount = game.boss.HealthPercent();
        }

        if (game.wave != shownWave)
        {
            shownWave = game.wave;
            ShowBanner("WAVE " + game.wave, "Kill " + killsNeeded + " enemies");
        }

        bannerTimer -= Time.deltaTime;
        waveBanner.alpha = Mathf.Clamp01(bannerTimer);
        if (Time.timeScale == 0) waveBanner.alpha = 0;

        if (game.gameOver && !resultsScreen.activeSelf)
        {
            resultsScreen.SetActive(true);
            resultsTitle.text = "GAME OVER";
            if (game.playerWon) resultsTitle.text = "YOU WIN";
            resultsTime.text = TimeText(game.timer);
            resultsKills.text = game.kills.ToString();
            resultsWave.text = game.wave + "/" + game.killsToEndWave.Length;
            resultsLevel.text = playerExperience.level.ToString();
        }
    }

    public void ShowBanner(string title, string message)
    {
        waveBannerTitle.text = title;
        waveBannerMessage.text = message;
        bannerTimer = 3f;
    }

    string TimeText(float seconds)
    {
        int minutes = (int)(seconds / 60);
        int secs = (int)(seconds - minutes * 60);
        return minutes + ":" + secs.ToString("00");
    }
}
