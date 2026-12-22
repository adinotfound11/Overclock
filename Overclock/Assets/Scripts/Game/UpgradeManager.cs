using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

// when the player levels up, the game pauses and shows 3 random upgrades to pick from
public class UpgradeManager : MonoBehaviour
{
    public PlayerExperience playerExperience;
    public PlayerHealth playerHealth;
    public PlayerMovement playerMovement;
    public PlayerWeapon playerWeapon;

    // the upgrade screen and its 3 cards
    public GameObject upgradeScreen;
    public GameObject[] cards;
    public Text[] cardNames;
    public Text[] cardTexts;
    public Text[] cardLevels;

    // every upgrade, in the same order in each list:
    // 0 amplifier, 1 rapid pulse, 2 velocity core, 3 multishot, 4 repair kit, 5 piercing pulse
    public string[] upgradeNames = { "AMPLIFIER", "RAPID PULSE", "VELOCITY CORE", "MULTISHOT", "REPAIR KIT", "PIERCING PULSE" };
    public string[] upgradeTexts = { "+20% damage", "Shoot 10% faster", "Move 10% faster", "+1 bullet per shot", "Heal 25 HP", "Bullets go through +1 enemy" };
    public int[] maxPicks = { 5, 5, 4, 2, 99, 2 };

    private int[] picks;
    private int[] cardUpgrade = new int[3]; // which upgrade each card is showing
    private int levelsDone = 1;
    private float openTime;
    private float baseDamage;
    private float baseShotInterval;
    private float baseMoveSpeed;

    void Start()
    {
        picks = new int[upgradeNames.Length];
        baseDamage = playerWeapon.damage;
        baseShotInterval = playerWeapon.shotInterval;
        baseMoveSpeed = playerMovement.moveSpeed;
        upgradeScreen.SetActive(false);
    }

    void Update()
    {
        if (GameManager.instance.gameOver) return;

        if (!upgradeScreen.activeSelf && playerExperience.level > levelsDone) ShowChoices();

        // the number keys pick a card too
        if (Input.GetKeyDown(KeyCode.Alpha1)) Pick(0);
        if (Input.GetKeyDown(KeyCode.Alpha2)) Pick(1);
        if (Input.GetKeyDown(KeyCode.Alpha3)) Pick(2);
    }

    void ShowChoices()
    {
        // every upgrade that can still be picked (no repair kit at full health)
        List<int> choices = new List<int>();
        for (int i = 0; i < upgradeNames.Length; i++)
        {
            bool fullHealth = i == 4 && playerHealth.currentHealth >= playerHealth.maxHealth;
            if (picks[i] < maxPicks[i] && !fullHealth) choices.Add(i);
        }

        // nothing left to pick, so skip this level
        if (choices.Count == 0)
        {
            levelsDone++;
            return;
        }

        // put up to 3 different random upgrades on the cards
        for (int card = 0; card < 3; card++)
        {
            cards[card].SetActive(choices.Count > 0);
            if (choices.Count > 0)
            {
                int random = Random.Range(0, choices.Count);
                int upgrade = choices[random];
                choices.RemoveAt(random);

                cardUpgrade[card] = upgrade;
                cardNames[card].text = upgradeNames[upgrade];
                cardTexts[card].text = upgradeTexts[upgrade];
                cardLevels[card].text = "";
                if (maxPicks[upgrade] < 99) cardLevels[card].text = "LV " + (picks[upgrade] + 1) + "/" + maxPicks[upgrade];
            }
        }

        // pause the game until a card is picked
        upgradeScreen.SetActive(true);
        Time.timeScale = 0;
        openTime = Time.unscaledTime;
    }

    // the card buttons call this with 0, 1 or 2
    public void Pick(int card)
    {
        // ignore it for a moment after the screen opens, so a double click can't pick twice
        if (!upgradeScreen.activeSelf || !cards[card].activeSelf || Time.unscaledTime < openTime + 0.3f) return;

        int upgrade = cardUpgrade[card];
        picks[upgrade]++;
        levelsDone++;

        if (upgrade == 0) playerWeapon.damage = baseDamage * (1 + 0.2f * picks[0]);
        if (upgrade == 1) playerWeapon.shotInterval = baseShotInterval * (1 - 0.1f * picks[1]);
        if (upgrade == 2) playerMovement.moveSpeed = baseMoveSpeed * (1 + 0.1f * picks[2]);
        if (upgrade == 3) playerWeapon.bulletsPerShot = 1 + picks[3];
        if (upgrade == 4) playerHealth.currentHealth = Mathf.Min(playerHealth.maxHealth, playerHealth.currentHealth + 25);
        if (upgrade == 5) playerWeapon.pierce = picks[5];

        // carry on playing, or show the next choice straight away if more level ups are waiting
        upgradeScreen.SetActive(false);
        Time.timeScale = 1;
        if (playerExperience.level > levelsDone) ShowChoices();
    }
}
