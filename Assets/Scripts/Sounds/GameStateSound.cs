using UnityEngine;

public class GameStateSound : MonoBehaviour
{
    public AudioClip loseSound;
    public AudioClip winSound;

    public AudioSource gameplayMusicSource;
    public AudioSource mainmenuMusicSource;

    private AudioSource audioSource;

    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();
    }

    public void PlayLose()
    {
        Debug.Log("PlayLose Called");

        if (audioSource == null)
        {
            Debug.LogError("AudioSource is NULL!");
            return;
        }

        if (loseSound == null)
        {
            Debug.LogError("Lose Sound is NULL!");
            return;
        }

        Debug.Log("AudioSource: " + audioSource.name);
        Debug.Log("Clip: " + loseSound.name);

        gameplayMusicSource.Stop();

        audioSource.PlayOneShot(loseSound);
    }

    public void PlayWin()
    {
        gameplayMusicSource.Stop();

        audioSource.PlayOneShot(winSound);
    }
}