using UnityEngine;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    // (these still keep their last numbers after the player is destroyed)
    public PlayerHealth playerHealth;
    public PlayerExperience playerExperience;
    public CanvasScaler canvasScaler;

    // top bar
    public Image healthBarFill;
    public Image healthBarLag; // white part that slowly shrinks after a hit
    public Image heartIcon;
    public Text hpText;
    public Text timerText;
    public Text waveText;
    public Text killsText;

    // xp bar
    public Image xpBarFill;
    public Text levelText;
    public Text xpText;
    public CanvasGroup levelUpPopup;

    // the big "WAVE 2" message
    public CanvasGroup waveBanner;
    public Text waveBannerTitle;
    public Text waveBannerMessage;
    public string[] waveMessages = { "Enemies incoming", "Runners incoming", "Tanks incoming", "Shooters incoming", "Final wave" };

    // end screen
    public GameObject resultsScreen;
    public Text resultsTitle;
    public Text resultsTime;
    public Text resultsKills;
    public Text resultsWave;
    public Text resultsLevel;

    public Color healthyColor = new Color(0f, 0.96f, 1f);
    public Color hurtColor = new Color(1f, 0.72f, 0f);
    public Color dangerColor = new Color(1f, 0.13f, 0.43f);
    public Color victoryColor = new Color(0.22f, 1f, 0.53f);

    private int shownWave;
    private int shownLevel = 1;
    private float bannerTimer;
    private float levelUpTimer;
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

        // the UI is about 216 pixels tall, scaled up by a whole number so it stays sharp
        canvasScaler.scaleFactor = Mathf.Max(1, Mathf.Min(Screen.height / 216, Screen.width / 320));

        // health bar: cyan, amber when below half, pink when below a quarter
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
        timerText.text = FormatTime(game.timer);
        waveText.text = "WAVE " + game.wave + "/" + game.killsToEndWave.Length;
        killsText.text = game.waveKills + "/" + killsNeeded;
        xpBarFill.fillAmount = WholePixels(xpBarFill, (float)playerExperience.xp / xpNeeded);
        levelText.text = "LV " + playerExperience.level;
        xpText.text = playerExperience.xp + "/" + xpNeeded;

        // popups: "WAVE 2" for 3 seconds and "LEVEL UP" for 1.5 seconds, both fade out at the end
        if (game.wave != shownWave)
        {
            shownWave = game.wave;
            waveBannerTitle.text = "WAVE " + shownWave;
            waveBannerMessage.text = waveMessages[shownWave - 1] + " - kill " + killsNeeded;
            bannerTimer = 3f;
        }
        if (playerExperience.level != shownLevel)
        {
            shownLevel = playerExperience.level;
            levelUpTimer = 1.5f;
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

            // hide the popups (time is frozen now, so they would never fade)
            bannerTimer = 0;
            levelUpTimer = 0;
        }

        bannerTimer -= Time.deltaTime;
        levelUpTimer -= Time.deltaTime;
        waveBanner.alpha = Mathf.Clamp01(bannerTimer);
        levelUpPopup.alpha = Mathf.Clamp01(levelUpTimer * 2);
    }

    // rounds a bar up to whole pixels so its edge never looks blurry
    float WholePixels(Image bar, float amount)
    {
        float width = bar.rectTransform.rect.width;
        return Mathf.Ceil(amount * width) / width;
    }

    // turns 168 seconds into "02:48"
    string FormatTime(float seconds)
    {
        int minutes = (int)seconds / 60;
        int secs = (int)seconds % 60;
        return minutes.ToString("00") + ":" + secs.ToString("00");
    }
}
