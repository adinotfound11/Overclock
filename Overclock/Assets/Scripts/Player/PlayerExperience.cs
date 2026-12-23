using UnityEngine;

public class PlayerExperience : MonoBehaviour
{
    public int level = 1;
    public int xp = 0;

    public int XPNeeded()
    {
        return 5 + 6 * (level - 1);
    }

    public void AddXP(int amount)
    {
        xp = xp + amount;
        if (xp >= XPNeeded())
        {
            xp = xp - XPNeeded();
            level++;
        }
    }
}
