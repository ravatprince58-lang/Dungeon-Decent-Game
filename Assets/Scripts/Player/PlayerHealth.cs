using System;
using TMPro;
using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    public int maxHealth = 100;
    public int currenHealth;

    public bool isDeath = false;

    public TextMeshProUGUI healthUI;
    void Start()
    {
        currenHealth = maxHealth;

        EventBus.OnHealthChanged?.Invoke(currenHealth);
    }

    public void TakeDamage(int damage)
    {
        if(isDeath) return;
        currenHealth -= damage;

        Debug.Log("Player Damaged. Health = " + currenHealth);
        EventBus.OnHealthChanged?.Invoke(currenHealth);

        if(currenHealth <= 0)
        {          
            currenHealth = 0;
            isDeath = true;

            GetComponent<PlayerDeathSound>().PlayDeathSound();


            Debug.Log("Player Died");
            EventBus.OnDied?.Invoke();
        }
    }
    
    public int GetHealth()
    {
        return currenHealth;
    }

    // This method is called when the player takes damage. It reduces the current health by the specified amount and checks if the player has died.
    public void Heal(int amount)
    {
        currenHealth += amount;

        // Clamp the current health to ensure it does not exceed the maximum health or drop below zero
        currenHealth = Mathf.Clamp(currenHealth, 0, maxHealth);

        Debug.Log("Player Healed:" + currenHealth);

        EventBus.OnHealthChanged?.Invoke(currenHealth);

    }


}
