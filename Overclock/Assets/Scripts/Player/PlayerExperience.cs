using UnityEngine;

// the player's xp and level
public class PlayerExperience : MonoBehaviour
{
    public int level = 1;
    public int xp = 0;

    // xp needed for the next level: 5, 8, 11, 14...
    public int XPNeeded()
    {
        return 5 + 3 * (level - 1);
    }

    public void AddXP(int amount)
    {
        xp += amount;
        while (xp >= XPNeeded())
        {
            xp -= XPNeeded();
            level++;
        }
    }
}
