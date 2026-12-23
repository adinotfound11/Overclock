using UnityEngine;

public class SoundManager : MonoBehaviour
{
    public static SoundManager instance;

    public AudioClip shootSound;
    public AudioClip enemyDeathSound;
    public AudioClip playerHurtSound;
    public AudioClip pickupSound;
    public AudioClip selectSound;

    public float shootVolume = 0.15f;
    public float enemyDeathVolume = 0.3f;
    public float playerHurtVolume = 0.7f;
    public float pickupVolume = 0.25f;
    public float selectVolume = 0.5f;

    private AudioSource audioSource;
    private float nextDeathSoundTime;

    void Awake()
    {
        instance = this;
        audioSource = GetComponent<AudioSource>();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.M))
        {
            if (AudioListener.volume > 0) AudioListener.volume = 0;
            else AudioListener.volume = 1;
        }
    }

    public void PlayShoot()
    {
        audioSource.PlayOneShot(shootSound, shootVolume);
    }

    public void PlayEnemyDeath()
    {
        if (Time.time < nextDeathSoundTime) return;
        nextDeathSoundTime = Time.time + 0.05f;
        audioSource.PlayOneShot(enemyDeathSound, enemyDeathVolume);
    }

    public void PlayPlayerHurt()
    {
        audioSource.PlayOneShot(playerHurtSound, playerHurtVolume);
    }

    public void PlayPickup()
    {
        audioSource.PlayOneShot(pickupSound, pickupVolume);
    }

    public void PlaySelect()
    {
        audioSource.PlayOneShot(selectSound, selectVolume);
    }

    public void PlayOverheat()
    {
        audioSource.PlayOneShot(enemyDeathSound, playerHurtVolume);
    }
}
