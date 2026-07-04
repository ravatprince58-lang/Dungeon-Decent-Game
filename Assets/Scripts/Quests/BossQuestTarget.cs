using UnityEngine;

public class BossQuestTarget : MonoBehaviour
{
    public QuestManager questManager;

    public void Die()
    {
        Debug.Log("Boss Defeated!");

        if (questManager != null)
        {
            questManager.BossDefeated();
        }

        Destroy(gameObject);
    }
}