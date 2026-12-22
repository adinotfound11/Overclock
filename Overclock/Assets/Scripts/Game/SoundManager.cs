using System.Collections.Generic;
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
    public float overheatVolume = 0.6f;
    public float minTimeBetween = 0.05f;

    private AudioSource[] sources = new AudioSource[12];
    private int nextSource;
    private Dictionary<AudioClip, float> lastPlayed = new Dictionary<AudioClip, float>();

    void Awake()
    {
        instance = this;
        for (int i = 0; i < sources.Length; i++)
        {
            sources[i] = gameObject.AddComponent<AudioSource>();
            sources[i].playOnAwake = false;
        }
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
        Play(shootSound, shootVolume, Random.Range(0.95f, 1.05f));
    }

    public void PlayEnemyDeath()
    {
        Play(enemyDeathSound, enemyDeathVolume, Random.Range(0.9f, 1.1f));
    }

    public void PlayPlayerHurt()
    {
        Play(playerHurtSound, playerHurtVolume, 1f);
    }

    public void PlayPickup()
    {
        Play(pickupSound, pickupVolume, Random.Range(0.95f, 1.1f));
    }

    public void PlaySelect()
    {
        Play(selectSound, selectVolume, 1f);
    }

    public void PlayLevelUp()
    {
        Play(selectSound, selectVolume, 1.3f);
    }

    public void PlayOverheat()
    {
        Play(enemyDeathSound, overheatVolume, 0.5f);
    }

    void Play(AudioClip clip, float volume, float pitch)
    {
        if (clip == null) return;
        if (lastPlayed.ContainsKey(clip) && Time.unscaledTime < lastPlayed[clip] + minTimeBetween) return;
        lastPlayed[clip] = Time.unscaledTime;

        AudioSource source = sources[nextSource];
        nextSource = (nextSource + 1) % sources.Length;
        source.clip = clip;
        source.volume = volume;
        source.pitch = pitch;
        source.Play();
    }
}
