using TMPro;
using UnityEngine;

public class QuestManager : MonoBehaviour
{
    public QuestData currentQuest;

    public TextMeshProUGUI questTitlerText;
    public TextMeshProUGUI objectiveText;

    public int collectedItem;

    public bool bossKilled;
    public bool returnedToBoss;

    public RewardSystem rewardSystem;

    public bool gameWon = false;

    
    public void StartQuest()
    {
        collectedItem = 0;
        bossKilled = false;
        returnedToBoss = false;

        gameWon = false;

        //UpdateUI();
    }
    public void AddItem()
    {
        collectedItem++;

        //UpdateUI();
    }

    public void BossDefeated()
    {
        bossKilled = true;

        Debug.Log("BossKilled = TRUE");

        UpdateUI();
    }

    public void ReturnToBoss()
    {
        returnedToBoss = true;

        Debug.Log("Returned to Boss!");

        UpdateUI();
    }


    public void UpdateUI()
    {
        Debug.Log("Collected: " + collectedItem + "/" + currentQuest.itemRequired);
        Debug.Log("BossKilled: " + bossKilled);
        Debug.Log("ReturnedToBoss: " + returnedToBoss);

        questTitlerText.text = currentQuest.questName;
        objectiveText.text = "Collect: " + collectedItem + "/" + currentQuest.itemRequired;

        if (collectedItem >= currentQuest.itemRequired &&
            bossKilled &&
            returnedToBoss)
        {
            Debug.Log("QUEST COMPLETE");

            rewardSystem.GiveReward(currentQuest);

            GameManager.Instance.OnPlayerSurvive();
        }
    }
}
