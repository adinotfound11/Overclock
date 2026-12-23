using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class UpgradeManager : MonoBehaviour
{
    public PlayerExperience playerExperience;
    public PlayerHealth playerHealth;
    public PlayerMovement playerMovement;
    public PlayerWeapon playerWeapon;
    public Overclock overclock;

    public GameObject upgradeScreen;
    public Text[] cardNames;
    public Text[] cardTexts;
    public Text[] cardLevels;

    public string[] upgradeNames = { "AMPLIFIER", "RAPID PULSE", "VELOCITY CORE", "MULTISHOT", "REPAIR KIT", "PIERCING PULSE", "HEAT SINK" };
    public string[] upgradeTexts = { "+20% damage", "Shoot 10% faster", "Move 10% faster", "+1 bullet per shot", "Heal 25 HP", "Bullets go through +1 enemy", "Cool down 20% faster" };
    public int[] maxPicks = { 5, 5, 4, 2, 99, 2, 3 };

    private int[] picks = new int[7];
    private int[] cardUpgrade = new int[3];
    private int levelsDone = 1;
    private float openTime;
    private float baseDamage;
    private float baseShotInterval;
    private float baseMoveSpeed;
    private float baseCooling;

    void Start()
    {
        baseDamage = playerWeapon.damage;
        baseShotInterval = playerWeapon.shotInterval;
        baseMoveSpeed = playerMovement.moveSpeed;
        baseCooling = overclock.coolPerSecond;
        upgradeScreen.SetActive(false);
    }

    void Update()
    {
        if (GameManager.instance.gameOver) return;

        if (!upgradeScreen.activeSelf && playerExperience.level > levelsDone) ShowChoices();

        if (Input.GetKeyDown(KeyCode.Alpha1)) Pick(0);
        if (Input.GetKeyDown(KeyCode.Alpha2)) Pick(1);
        if (Input.GetKeyDown(KeyCode.Alpha3)) Pick(2);
    }

    void ShowChoices()
    {
        int first = Random.Range(0, 7);
        SetCard(0, first);
        SetCard(1, (first + 1) % 7);
        SetCard(2, (first + 2) % 7);

        upgradeScreen.SetActive(true);
        SoundManager.instance.PlaySelect();
        Time.timeScale = 0;
        openTime = Time.unscaledTime;
    }

    void SetCard(int card, int upgrade)
    {
        cardUpgrade[card] = upgrade;
        cardNames[card].text = upgradeNames[upgrade];
        cardTexts[card].text = upgradeTexts[upgrade];
        cardLevels[card].text = "LV " + (picks[upgrade] + 1) + "/" + maxPicks[upgrade];

        if (upgrade == 4) cardLevels[card].text = "";
        if (picks[upgrade] >= maxPicks[upgrade])
        {
            cardLevels[card].text = "MAX";
            cardTexts[card].text = "Already maxed";
        }
    }

    public void Pick(int card)
    {
        if (!upgradeScreen.activeSelf || Time.unscaledTime < openTime + 0.3f) return;

        int upgrade = cardUpgrade[card];
        if (picks[upgrade] < maxPicks[upgrade])
        {
            picks[upgrade]++;
            if (upgrade == 0) playerWeapon.damage = baseDamage * (1 + 0.2f * picks[0]);
            if (upgrade == 1) playerWeapon.shotInterval = baseShotInterval * (1 - 0.1f * picks[1]);
            if (upgrade == 2) playerMovement.moveSpeed = baseMoveSpeed * (1 + 0.1f * picks[2]);
            if (upgrade == 3) playerWeapon.bulletsPerShot = 1 + picks[3];
            if (upgrade == 4) playerHealth.Heal(25);
            if (upgrade == 5) playerWeapon.pierce = picks[5];
            if (upgrade == 6) overclock.coolPerSecond = baseCooling * (1 + 0.2f * picks[6]);
        }

        levelsDone++;
        SoundManager.instance.PlaySelect();
        EventSystem.current.SetSelectedGameObject(null);
        upgradeScreen.SetActive(false);
        Time.timeScale = 1;
    }
}
