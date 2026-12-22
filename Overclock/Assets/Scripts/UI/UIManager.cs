using UnityEngine;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    public PlayerHealth playerHealth;
    public EnemySpawner spawner;
    public CanvasScaler canvasScaler;

    // health (top left)
    public Image healthBarFill;
    public Image healthBarLag; // white part that slowly shrinks after you get hit
    public Image heartIcon;
    public Text hpText;

    // timer and wave (top middle), kills (top right)
    public Text timerText;
    public Text waveText;
    public Text killsText;

    // the big "WAVE 2" message
    public CanvasGroup waveBanner;
    public Text waveBannerTitle;
    public Text waveBannerMessage;
    public string[] waveMessages = { "Survive for 5 minutes", "Runners incoming", "Tanks incoming", "Shooters incoming", "Final wave" };

    // end of run screen
    public GameObject resultsScreen;
    public Text resultsTitle;
    public Text resultsTime;
    public Text resultsKills;
    public Text resultsWave;

    // colours
    public Color healthyColor = new Color(0f, 0.96f, 1f);    // cyan
    public Color hurtColor = new Color(1f, 0.72f, 0f);       // amber
    public Color dangerColor = new Color(1f, 0.13f, 0.43f);  // pink
    public Color victoryColor = new Color(0.22f, 1f, 0.53f); // green

    private int shownWave = 0;
    private float bannerTimer;
    private float lagAmount = 1f;

    void Start()
    {
        resultsScreen.SetActive(false);
        waveBanner.alpha = 0;
    }

    void Update()
    {
        GameManager game = GameManager.instance;
        int waveCount = spawner.waveStartTimes.Length;

        // the UI is drawn on a small pixel grid (about 216 pixels tall) and scaled up by a whole number
        // so the pixel font and the panels always stay sharp
        int scale = Screen.height / 216;
        int scaleFromWidth = Screen.width / 320;
        if (scaleFromWidth < scale)
        {
            scale = scaleFromWidth;
        }
        if (scale < 1)
        {
            scale = 1;
        }
        canvasScaler.scaleFactor = scale;

        UpdateHealth();

        timerText.text = FormatTime(game.timer);
        waveText.text = "WAVE " + spawner.currentWave + "/" + waveCount;
        killsText.text = game.kills.ToString();

        // show the banner for 3 seconds when a new wave starts (it fades out in the last second)
        if (spawner.currentWave != shownWave)
        {
            shownWave = spawner.currentWave;
            waveBannerTitle.text = "WAVE " + shownWave;
            waveBannerMessage.text = waveMessages[shownWave - 1];
            bannerTimer = 3f;
        }
        bannerTimer -= Time.deltaTime;
        waveBanner.alpha = Mathf.Clamp01(bannerTimer);

        // end of run screen
        if (game.gameOver && !resultsScreen.activeSelf)
        {
            resultsScreen.SetActive(true);
            bannerTimer = 0; // hide the wave banner (time is frozen, so it would never fade on its own)
            waveBanner.alpha = 0;

            if (game.playerWon)
            {
                resultsTitle.text = "VICTORY";
                resultsTitle.color = victoryColor;
            }
            else
            {
                resultsTitle.text = "DEFEAT";
                resultsTitle.color = dangerColor;
            }

            resultsTime.text = FormatTime(game.timer);
            resultsKills.text = game.kills.ToString();
            resultsWave.text = spawner.currentWave + "/" + waveCount;
        }
    }

    void UpdateHealth()
    {
        float health = 0;
        if (playerHealth != null)
        {
            health = playerHealth.currentHealth / playerHealth.maxHealth;
        }
        if (health < 0)
        {
            health = 0;
        }

        // fill the bar in whole pixels so it never looks blurry
        float barWidth = healthBarFill.rectTransform.rect.width;
        healthBarFill.fillAmount = Mathf.Ceil(health * barWidth) / barWidth;

        // the white part catches up slowly so you can see how much you just lost
        if (lagAmount > healthBarFill.fillAmount)
        {
            lagAmount = Mathf.MoveTowards(lagAmount, healthBarFill.fillAmount, 0.5f * Time.deltaTime);
        }
        else
        {
            lagAmount = healthBarFill.fillAmount;
        }
        healthBarLag.fillAmount = Mathf.Ceil(lagAmount * barWidth) / barWidth;

        // cyan when healthy, amber when hurt, pink when almost dead
        Color color = healthyColor;
        if (health <= 0.25f)
        {
            color = dangerColor;
        }
        else if (health <= 0.5f)
        {
            color = hurtColor;
        }
        healthBarFill.color = color;
        heartIcon.color = color;

        if (playerHealth != null)
        {
            hpText.text = Mathf.CeilToInt(playerHealth.currentHealth).ToString();
        }
        else
        {
            hpText.text = "0";
        }
    }

    // turns 168 seconds into "02:48"
    string FormatTime(float seconds)
    {
        int minutes = (int)(seconds / 60);
        int secs = (int)(seconds % 60);
        return minutes.ToString("00") + ":" + secs.ToString("00");
    }
}
