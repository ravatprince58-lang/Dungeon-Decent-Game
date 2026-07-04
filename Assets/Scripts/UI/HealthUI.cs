using TMPro;
using UnityEngine;

public class HealthUI : MonoBehaviour
{
    public TextMeshProUGUI healthText;
    

    private void OnEnable()
    {
        EventBus.OnHealthChanged += UpdateHealth;
    }

    private void OnDisable()
    {
        EventBus.OnHealthChanged -= UpdateHealth;
    }

    void UpdateHealth(int health)
    {
        healthText.text = "Health:" + health;
    }
}
