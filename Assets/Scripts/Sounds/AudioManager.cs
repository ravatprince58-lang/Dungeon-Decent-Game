using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;

    [Header("Sources")]
    public AudioSource musicSource;
    public AudioSource sfxSource;

    [Header("Music")]
    public AudioClip menuMusic;
    public AudioClip gameplayMusic;
    public AudioClip bossMusic;

    [Header("SFX")]
    public AudioClip buttonClick;
    public AudioClip gunShot;
    public AudioClip pickup;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
            return;
        }
    }

    public void PlayMenuMusic()
    {
        if (musicSource == null || menuMusic == null) return;

        if (musicSource.clip == menuMusic && musicSource.isPlaying)
            return;

        musicSource.Stop();
        musicSource.clip = menuMusic;
        musicSource.loop = true;
        musicSource.Play();
    }

    public void PlayGameplayMusic()
    {
        if (musicSource == null || gameplayMusic == null) return;

        if (musicSource.clip == gameplayMusic && musicSource.isPlaying)
            return;

        musicSource.Stop();
        musicSource.clip = gameplayMusic;
        musicSource.loop = true;
        musicSource.Play();
    }

    public void PlayBossMusic()
    {
        if (musicSource == null || bossMusic == null) return;

        if (musicSource.clip == bossMusic && musicSource.isPlaying)
            return;

        musicSource.Stop();
        musicSource.clip = bossMusic;
        musicSource.loop = true;
        musicSource.Play();
    }

    public void StopMusic()
    {
        if (musicSource != null)
        {
            musicSource.Stop();
        }
    }

    public void PlayButtonClick()
    {
        if (sfxSource == null || buttonClick == null) return;

        sfxSource.PlayOneShot(buttonClick);
    }

    public void PlayGunShot()
    {
        if (sfxSource == null || gunShot == null) return;

        sfxSource.PlayOneShot(gunShot);
    }

    public void PlayPickup()
    {
        if (sfxSource == null || pickup == null) return;

        sfxSource.PlayOneShot(pickup);
    }
}