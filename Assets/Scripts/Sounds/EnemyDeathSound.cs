using UnityEngine;

public class EnemyDeathSound : MonoBehaviour
{
    public AudioClip deathSound;
    private AudioSource audioSource;

    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();
    }

    public void PlaySound()
    {
        Debug.Log("Death Sound Played");
        if (audioSource != null && deathSound != null)
        {
            audioSource.PlayOneShot(deathSound);
        }
    }
}