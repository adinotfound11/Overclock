using UnityEngine;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    public PlayerHealth playerHealth;
    public PlayerExperience playerExperience;
    public Overclock overclock;
    public CanvasScaler canvasScaler;

    public Image healthBarFill;
    public Image healthBarLag;
    public Image heartIcon;
    public Text hpText;
    public Text timerText;
    public Text waveText;
    public Text killsText;

    public Image heatBarFill;
    public Image heatIcon;
    public Text heatText;

    public Image xpBarFill;
    public Text levelText;
    public Text xpText;

    public CanvasGroup waveBanner;
    public Text waveBannerTitle;
    public Text waveBannerMessage;
    public string[] waveMessages = { "Enemies incoming", "Runners incoming", "Tanks incoming", "Shooters incoming", "Final wave" };

    public GameObject resultsScreen;
    public Text resultsTitle;
    public Text resultsTime;
    public Text resultsKills;
    public Text resultsWave;
    public Text resultsLevel;

    public Color healthyColor = new Color(0f, 0.96f, 1f);
    public Color coolColor = new Color(0.9f, 0.92f, 0.96f);
    public Color hurtColor = new Color(1f, 0.72f, 0f);
    public Color dangerColor = new Color(1f, 0.13f, 0.43f);
    public Color victoryColor = new Color(0.22f, 1f, 0.53f);

    private int shownWave;
    private float bannerTimer;
    private float lagAmount = 1f;

    void Start()
    {
        resultsScreen.SetActive(false);
    }

    void Update()
    {
        GameManager game = GameManager.instance;
        int killsNeeded = game.killsToEndWave[game.wave - 1];
        int xpNeeded = playerExperience.XPNeeded();

        canvasScaler.scaleFactor = Mathf.Max(1, Mathf.Min(Screen.height / 216, Screen.width / 320));

        float health = playerHealth.currentHealth / playerHealth.maxHealth;
        Color color = healthyColor;
        if (health <= 0.5f) color = hurtColor;
        if (health <= 0.25f) color = dangerColor;
        healthBarFill.color = color;
        heartIcon.color = color;
        healthBarFill.fillAmount = WholePixels(healthBarFill, health);

        lagAmount = Mathf.MoveTowards(lagAmount, health, 0.5f * Time.deltaTime);
        if (lagAmount < health) lagAmount = health;
        healthBarLag.fillAmount = WholePixels(healthBarLag, lagAmount);

        hpText.text = Mathf.CeilToInt(playerHealth.currentHealth).ToString();

        float heat = overclock.heat / overclock.maxHeat;
        Color heatColor = coolColor;
        if (heat > 0.7f) heatColor = hurtColor;
        heatText.text = Mathf.FloorToInt(heat * 100) + "%";
        if (overclock.overheated)
        {
            heatText.text = "HOT";
            heatColor = hurtColor;
            if ((int)(Time.unscaledTime * 6) % 2 == 0) heatColor = dangerColor;
        }
        heatBarFill.color = heatColor;
        heatIcon.color = heatColor;
        heatBarFill.fillAmount = WholePixels(heatBarFill, heat);

        timerText.text = FormatTime(game.timer);
        waveText.text = "WAVE " + game.wave + "/" + game.killsToEndWave.Length;
        killsText.text = game.waveKills + "/" + killsNeeded;
        xpBarFill.fillAmount = WholePixels(xpBarFill, (float)playerExperience.xp / xpNeeded);
        levelText.text = "LV " + playerExperience.level;
        xpText.text = playerExperience.xp + "/" + xpNeeded;

        if (game.wave != shownWave)
        {
            shownWave = game.wave;
            waveBannerTitle.text = "WAVE " + shownWave;
            waveBannerMessage.text = waveMessages[shownWave - 1] + " - kill " + killsNeeded;
            bannerTimer = 3f;
        }

        if (game.gameOver && !resultsScreen.activeSelf)
        {
            resultsScreen.SetActive(true);
            resultsTitle.text = "DEFEAT";
            resultsTitle.color = dangerColor;
            if (game.playerWon)
            {
                resultsTitle.text = "VICTORY";
                resultsTitle.color = victoryColor;
            }
            resultsTime.text = FormatTime(game.timer);
            resultsKills.text = game.kills.ToString();
            resultsWave.text = game.wave + "/" + game.killsToEndWave.Length;
            resultsLevel.text = playerExperience.level.ToString();
        }

        bannerTimer -= Time.deltaTime;
        waveBanner.alpha = Mathf.Clamp01(bannerTimer);
        if (Time.timeScale == 0) waveBanner.alpha = 0;
    }

    float WholePixels(Image bar, float amount)
    {
        float width = bar.rectTransform.rect.width;
        return Mathf.Ceil(amount * width) / width;
    }

    string FormatTime(float seconds)
    {
        int minutes = (int)seconds / 60;
        int secs = (int)seconds % 60;
        return minutes.ToString("00") + ":" + secs.ToString("00");
    }
}
