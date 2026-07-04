using UnityEngine;

public class RewardSystem : MonoBehaviour
{
    public int gold;

    public void GiveReward(QuestData quest)
    {
        gold += quest.rewardGold;

        Debug.Log("Reward Gold: "+ quest.rewardGold);
    }
}