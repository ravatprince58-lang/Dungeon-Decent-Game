using UnityEngine;

[CreateAssetMenu(menuName = "Quest System/Quest Data")]
public class QuestData : ScriptableObject
{
    public string questName;
    public int itemRequired;
    public int rewardGold;
    public int rewaredHealth;
}
