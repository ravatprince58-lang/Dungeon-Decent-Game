using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    public int maxHealth = 50;
    public int currentHealth;

    public bool isBoss = false;

    public AudioClip deathSound;
    private AudioSource audioSource;
    void Start()
    {
        currentHealth = maxHealth;
        audioSource = GetComponent<AudioSource>();
    }

    public void TakeDamage(int damage)
    {
        currentHealth -= damage;

        if (currentHealth <= 0)
        {
            if (isBoss)
            {
                BossQuestTarget boss = GetComponent<BossQuestTarget>();

                if (boss != null)
                {
                    boss.Die();
                }
                else
                {
                    Debug.LogError("BossQuestTarget not found!");
                }
            }
            else
            {
                Die();
            }
        }
    }

    void Die()
    {
        Debug.Log("Enemy Died");

        EnemyDeathSound sound = GetComponent<EnemyDeathSound>();

        if (sound != null)
        {
            sound.PlaySound();
        }


        Destroy(gameObject, 1f);
    }
}