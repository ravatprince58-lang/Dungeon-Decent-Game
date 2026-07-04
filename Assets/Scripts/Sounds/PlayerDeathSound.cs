using UnityEngine;

public class PlayerDeathSound : MonoBehaviour
{
    public AudioClip deathSound;
    private AudioSource audioSource;

    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();

        if (audioSource == null)
        {
            Debug.LogError("No AudioSource found on Player!");
        }
    }
    //private void Update()
    //{
    //    if (Input.GetKeyDown(KeyCode.P))
    //    {
    //        PlayDeathSound();
    //    }
    //}

    public void PlayDeathSound()
    {
        Debug.Log("PlayDeathSound() Called");

        if (deathSound == null)
        {
            Debug.LogError("Death Sound is NOT assigned!");
            return;
        }

        audioSource.PlayOneShot(deathSound);
    }
}