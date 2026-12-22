using UnityEngine;

public class Overclock : MonoBehaviour
{
    public float maxHeat = 100f;
    public float heatPerSecond = 25f;
    public float coolPerSecond = 15f;
    public float unlockHeat = 30f;
    public float fireRateBoost = 2f;
    public float speedBoost = 1.25f;
    public float heat;
    public bool overheated;

    private bool active;
    private bool waitForRelease;

    void Update()
    {
        if (Time.timeScale == 0)
        {
            active = false;
            return;
        }

        UpdateHeat(Input.GetKey(KeyCode.Space));
    }

    public void UpdateHeat(bool holding)
    {
        if (!holding) waitForRelease = false;
        active = holding && !overheated && !waitForRelease;

        if (active)
        {
            heat += heatPerSecond * Time.deltaTime;
        }
        else
        {
            heat -= coolPerSecond * Time.deltaTime;
        }
        heat = Mathf.Clamp(heat, 0, maxHeat);

        if (heat >= maxHeat)
        {
            overheated = true;
            waitForRelease = true;
            active = false;
        }
        if (overheated && heat <= unlockHeat) overheated = false;
    }

    public bool IsActive()
    {
        return active;
    }
}
