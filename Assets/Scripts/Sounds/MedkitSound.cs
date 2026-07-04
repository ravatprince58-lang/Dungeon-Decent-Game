using UnityEngine;

public class MedkitSound : MonoBehaviour
{
    public AudioClip pickupSound;
    private AudioSource audioSource;

    private bool hasPlayed = false;

    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();
    }

    public void PlayPickupSound()
    {
        if (hasPlayed) return;

        hasPlayed = true;   

        if (pickupSound != null)
        {
            audioSource.PlayOneShot(pickupSound);
        }
    }
}